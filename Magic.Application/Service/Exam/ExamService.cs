using Magic.Application;
using Magic.Application.Entity;
using Magic.Application.Service.Exam;
using Magic.Application.Service.Exam.Dto;
using Microsoft.AspNetCore.Authorization;

/// <summary>
/// 考试管理
/// </summary>
[ApiDescriptionSettings("Application", Name = "exam", Order = 100)]
public class ExamService : IExamService, IDynamicApiController, ITransient
{
    private readonly SqlSugarRepository<Exam> _examRep;
    private readonly SqlSugarRepository<Student> _studentRep;
    private readonly SqlSugarRepository<Accesspersonsync> _accesspersonsyncRep;
    //private readonly ISysNoticeService _sysNoticeService;
    private readonly IZJYDFacialAccessService _zJYDFacialAccessService;
    public ExamService(SqlSugarRepository<Exam> examRep, SqlSugarRepository<Student> studentRep,
        SqlSugarRepository<Accesspersonsync> accesspersonsyncRep,
        //ISysNoticeService sysNoticeService,
        IZJYDFacialAccessService zJYDFacialAccessService)
    {
        _examRep = examRep;
        _studentRep = studentRep;
        _accesspersonsyncRep = accesspersonsyncRep;
        //_sysNoticeService = sysNoticeService;
        _zJYDFacialAccessService = zJYDFacialAccessService;
    }
    /// <summary>
    /// 新增考试记录
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("exam/add")]
    public async Task AddExam(AddExamInput input)
    {
        var exam = input.Adapt<Exam>();
        exam.Audits = ExamAuditEnum.已审核;
        await _examRep.InsertAsync(exam);
    }
    /// <summary>
    /// 删除考试记录
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/exam/delete")]
    public async Task DeleteExam(DeleteExamInput input)
    {
        var exam = await _examRep.FirstOrDefaultAsync(u => u.Id == input.Id);
        await _examRep.DeleteAsync(exam);
    }
    /// <summary>
    /// 导出考试信息
    /// </summary>
    /// <returns></returns>
    [HttpPost("/exam/export")]
    public async Task<IActionResult> ExportExam(QueryExamListInput input)
    {
        var exams = await _examRep.Context
            .Queryable<Student>()
            .InnerJoin<Exam>((s, e) => s.Id == e.StudentId)
            .InnerJoin<SysOrg>((s, e, o) => o.Id == s.OrgId)
            .WhereIF(!string.IsNullOrEmpty(input.ExamType), (s, e, o) => s.ExamType == input.ExamType)
            .WhereIF(!string.IsNullOrEmpty(input.SearchValue), (s, e, o) => s.Name.Contains(input.SearchValue) || s.CardId.Contains(input.SearchValue) || s.Phone.Contains(input.SearchValue))
            .WhereIF(input.Subject != null && input.Subject.Count() != 0, (s, e, o) => input.Subject.Contains(e.Subject))
            .WhereIF(input.State != null, (s, e, o) => e.State == input.State)
            .WhereIF(input.SignDates != null && input.SignDates.Length == 2, (s, e, o) => s.SignDate >= input.SignDates[0] && s.SignDate <= input.SignDates[1])
            .WhereIF(input.ExamDates != null && input.ExamDates.Length == 2, (s, e, o) => e.ExamDate >= input.ExamDates[0] && e.ExamDate <= input.ExamDates[1])
            .Select((s, e, o) => new QueryExamListOutput()
            {
                State = e.State,
                Org = o.Name,
                Count = SqlFunc.Subqueryable<Exam>().Where(u => u.StudentId == e.StudentId && u.Subject == e.Subject && u.ExamDate <= e.ExamDate && u.State != ExamState.取消约考).Count(),
            }, true)
            .ToListAsync();
        if (!exams.Any())
            throw Oops.Bah("没有数据");
        var memoryStream = new MemoryStream();
        memoryStream.SaveAs(exams);
        memoryStream.Seek(0, SeekOrigin.Begin);
        return await Task.FromResult(new FileStreamResult(memoryStream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")
        {
            FileDownloadName = "考试记录.xlsx"
        });
    }
    /// <summary>
    /// 获取考试信息
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("/exam/detail")]
    public async Task<dynamic> GetExamData([FromQuery] QueryExamInput input)
    {
        return await _examRep.FirstOrDefaultAsync(u => u.Id == input.Id);
    }
    /// <summary>
    /// 导入考试信息
    /// </summary>
    /// <param name="file"></param>
    /// <returns></returns>
    [HttpPost("/exam/import")]
    public async Task ImportExam(IFormFile file)
    {
        var path = Path.Combine(Path.GetTempPath(), $"{YitIdHelper.NextId()}.xlsx");
        using (var stream = System.IO.File.Create(path))
        {
            await file.CopyToAsync(stream);
        }

        var rows = MiniExcel.Query<QueryExamListOutput>(path).Distinct().ToList(); // 解析
        List<FailedFiveTime> failedFiveTimes = new();
        List<long> graduate = new();
        List<QueryExamListOutput> importList = new();
        List<string> failList = new();

        for (int i = 0; i < rows.Count; i++)
        {
            var currentRow = rows[i];
            if (string.IsNullOrEmpty(currentRow.CardId) && string.IsNullOrEmpty(currentRow.ExamType) && string.IsNullOrEmpty(currentRow.Phone)) continue;
            if (string.IsNullOrEmpty(currentRow.CardId))
            {
                //failList.Add($"第{i + 2}行数据错误，身份证号码错误");
                //continue;
                throw Oops.Bah($"第{i + 2}行数据错误，身份证号码错误");
            };

            var student = await _studentRep
                .Where(u => u.CardId == currentRow.CardId && u.IsDeleted == false)
                .Where(u => u.ExamType == currentRow.ExamType)
                .Select(u => new { u.Id, u.ExamType, u.CreatedTime, u.State, u.SignDate })
                .OrderByDescending(u => u.CreatedTime)
                .FirstAsync();
            if (student is null)
            {
                //failList.Add($"第{i + 2}行数据错误，后台无{currentRow.Name}-{currentRow.Phone}学生或学生{currentRow.Name}考试类型错误");
                //continue;
                throw Oops.Bah($"第{i + 2}行数据错误，后台无{currentRow.Name}-{currentRow.Phone}学生或学生{currentRow.Name}考试类型错误");
            }

            currentRow.StudentId = student.Id;
            currentRow.Audits = ExamAuditEnum.已审核;

            if (currentRow.State == ExamState.不合格 && (currentRow.Subject == Subject.科目二 || currentRow.Subject == Subject.科目三))
            {
                failedFiveTimes.Add(new FailedFiveTime { StudentId = currentRow.StudentId, Subject = currentRow.Subject, SignTime = student.SignDate});
            }

            if (currentRow.State == ExamState.合格 && currentRow.Subject == Subject.科目四)
            {
                graduate.Add(currentRow.StudentId);
            }
            importList.Add(currentRow);
        }

        var loginUser = UserManager.GetLoginUser();
        //await _examRep.Context.Insertable(rows.Adapt<List<Exam>>()).ExecuteCommandAsync();
        await DataSynchronization(new DataSynchronizationInput
        {
            ImportList = importList,
            UserId = loginUser.UserId,
            Name = loginUser.Name,
            FileName = file.FileName,
            FailedFiveTimes = failedFiveTimes,
            Graduate = graduate,
            FailList = failList,
        });
    }

    /// <summary>
    /// 五次不过处理
    /// </summary>
    /// <param name="failedFiveTimes"></param>
    private async Task FailedFiveTimes(List<FailedFiveTime> failedFiveTimes)
    {
        if (!failedFiveTimes.Any()) return;
        List<long> failedFiveList = new();
        foreach (var item in failedFiveTimes)
        {
            var examCount = await _examRep
                .Where(u => u.StudentId == item.StudentId && u.Subject == item.Subject && u.State == ExamState.不合格)
                .Where(u=> u.ExamDate > item.SignTime)
                .CountAsync();
            if (examCount >= 5) failedFiveList.Add(item.StudentId);
        }
        await UpateStudnentState(failedFiveList, StudentState.五次不过);
    }

    /// <summary>
    /// 修改学生状态
    /// </summary>
    /// <param name="studentList"></param>
    /// <param name="studentState"></param>
    /// <returns></returns>
    private async Task UpateStudnentState(List<long> studentList, StudentState studentState)
    {
        if (!studentList.Any()) return;
        var student = await _studentRep
            .Where(u => studentList.Contains(u.Id))
            .Select<Student>()
            .ToListAsync();
        foreach (var item in student)
        {
            item.State = studentState;
        }
        await _studentRep.UpdateAsync(student);
    }

    /// <summary>
    /// 数据同步
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    private async Task DataSynchronization(DataSynchronizationInput input)
    {
        var isSucceed = true;
        _examRep.Ado.CommandTimeOut = 120;
        try
        {
            _examRep.Ado.BeginTran();
            var x = await _examRep.Context.Storageable(input.ImportList.Adapt<List<Exam>>())
                 .WhereColumns(it => new { it.StudentId, it.ExamDate, it.Subject })//指定非主键为条件（这一列数据库要唯一，多个new {it.id,it.name}）
                 .ToStorageAsync();//将数据进行分组 

            await x.AsInsertable.ExecuteCommandAsync();
            //重点看这一行更新要过滤掉实体主键 
            await x.AsUpdateable.IgnoreColumns(r => r.Id).IgnoreColumns(ignoreAllNullColumns: true).ExecuteCommandAsync();
            _examRep.Ado.CommitTran();
        }
        catch (Exception)
        {
            _examRep.Ado.RollbackTran();
            //await _sysNoticeService.FeedbackNotification(new FeedbackNotificationInput
            //{
            //    UserId = input.UserId,
            //    Title = "【导入失败】",
            //    Content = $"{input.FileName}导入失败，导入数据过多"
            //});
            isSucceed = false;    
        }

        if (isSucceed)
        {

            #region 五次不过处理
            await FailedFiveTimes(input.FailedFiveTimes);
            #endregion

            //毕业学生状态修改
            await UpateStudnentState(input.Graduate, StudentState.毕业);
            //await _zJYDFacialAccessService.DeleteZJYDFacialAccess(new DeleteZJYDFacialAccessInput { list = input.Graduate, Operator = UserManager.Name });

            //var causeOfFail = input.FailList.Count == 0 ? "" : $"{input.FailList.Count}条数据导入失败。\n失败原因：{string.Join("\n", input.FailList)}";
            ////发通知
            //await _sysNoticeService.FeedbackNotification(new FeedbackNotificationInput
            //{
                
            //    UserId = input.UserId,
            //    Title = $"【{input.FileName}同步完成】",
            //    Content = $"{input.ImportList.Count}条数据成功导入。" + causeOfFail

            //});
        }
    }


    /// <summary>
    /// 获取考试列表
    /// </summary>
    /// <param name="input"></param>
    [HttpPost("/exam/list")]
    public async Task<object> QueryExamPageList(ExamInput input)
    {
        var exam = await _examRep.Context.Queryable<Student>()
           .IgnoreColumns("Face")
           .WhereIF(!string.IsNullOrEmpty(input.Name), s => s.Name.Contains(input.Name))
           .WhereIF(!string.IsNullOrEmpty(input.ExamType), s => s.ExamType == input.ExamType)
           .WhereIF(System.Enum.IsDefined(typeof(Subject), input.Subject) && input.Subject == Subject.科目一, s => s.ExamOneState != true || s.ExamOneState == null)
           .WhereIF(System.Enum.IsDefined(typeof(Subject), input.Subject) && input.Subject == Subject.科目二, s => s.ExamTwoState != true || s.ExamTwoState == null)
           .WhereIF(System.Enum.IsDefined(typeof(Subject), input.Subject) && input.Subject == Subject.科目三, s => s.ExamThreeState != true || s.ExamThreeState == null)
           .WhereIF(System.Enum.IsDefined(typeof(Subject), input.Subject) && input.Subject == Subject.科目四, s => s.ExamFourState != true || s.ExamFourState == null)
           .WhereIF(input.SignDates != null && input.SignDates.Length == 2, s => s.SignDate >= input.SignDates[0] && s.SignDate <= input.SignDates[1])
           .OrderByDescending(u => u.Id).ToPagedListAsync(input.PageNo, input.PageSize);
        return exam.XnPagedResult();
    }


    /// <summary>
    /// 导出考试列表
    /// </summary>
    /// <param name="input"></param>
    [HttpPost("/exam/exportCollect")]
    public async Task<IActionResult> ExportExamPageList(ExamInput input)
    {
        var exam = await _examRep.Context.Queryable<Student>()
            .LeftJoin<SysOrg>((st, or) => or.Id == st.OrgId)
           .WhereIF(!string.IsNullOrEmpty(input.Name), (st, or) => st.Name.Contains(input.Name))
           .WhereIF(!string.IsNullOrEmpty(input.ExamType), (st, or) => st.ExamType == input.ExamType)
           .WhereIF(System.Enum.IsDefined(typeof(Subject), input.Subject) && input.Subject == Subject.科目一, (st, or) => st.ExamOneState != true || st.ExamOneState == null)
           .WhereIF(System.Enum.IsDefined(typeof(Subject), input.Subject) && input.Subject == Subject.科目二, (st, or) => st.ExamTwoState != true || st.ExamTwoState == null)
           .WhereIF(System.Enum.IsDefined(typeof(Subject), input.Subject) && input.Subject == Subject.科目三, (st, or) => st.ExamThreeState != true || st.ExamThreeState == null)
           .WhereIF(System.Enum.IsDefined(typeof(Subject), input.Subject) && input.Subject == Subject.科目四, (st, or) => st.ExamFourState != true || st.ExamFourState == null)
           .WhereIF(input.SignDates != null && input.SignDates.Length == 2, (st, or) => st.SignDate >= input.SignDates[0] && st.SignDate <= input.SignDates[1])
           .OrderByDescending(u => u.Id)
           .Select((st, or) => new ExportList() 
           { 
               Name = st.Name,
               CardId = st.CardId,
               Phone = st.Phone,
               ExamType = st.ExamType,
               SysOrgName = or.Name,
               Subject1Count = SqlFunc.Subqueryable<Exam>().Where(u=>u.StudentId == st.Id&& u.Subject == Subject.科目一 && u.State != ExamState.取消约考).Count(),
               Subject2Count = SqlFunc.Subqueryable<Exam>().Where(u => u.StudentId == st.Id && u.Subject == Subject.科目二 && u.State != ExamState.取消约考).Count(),
               Subject3Count = SqlFunc.Subqueryable<Exam>().Where(u => u.StudentId == st.Id && u.Subject == Subject.科目三 && u.State != ExamState.取消约考).Count(),
               Subject4Count = SqlFunc.Subqueryable<Exam>().Where(u => u.StudentId == st.Id && u.Subject == Subject.科目四 && u.State != ExamState.取消约考).Count(),
           })
            .ToListAsync();
        if (!exam.Any())
            throw Oops.Bah("没有数据");
        var memoryStream = new MemoryStream();
        memoryStream.SaveAs(exam);
        memoryStream.Seek(0, SeekOrigin.Begin);
        return await Task.FromResult(new FileStreamResult(memoryStream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")
        {
            FileDownloadName = "考试记录.xlsx"
        });
    }

    /// <summary>
    /// 获取考试列表明细
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/exam/examlist")]
    public async Task<object> QueryExamList(QueryExamListInput input)
    {
        var exam = await _examRep.Context.Queryable<Exam>()
           .InnerJoin<Student>((e, s) => e.StudentId == s.Id)
           .InnerJoin<SysOrg>((e, s, o) => o.Id == s.OrgId)
           .WhereIF(!string.IsNullOrEmpty(input.SearchValue), (e, s, o) => s.Name.Contains(input.SearchValue) || s.CardId.Contains(input.SearchValue) || s.Phone.Contains(input.SearchValue))
           .WhereIF(!string.IsNullOrEmpty(input.ExamType), (e, s, o) => s.ExamType == input.ExamType)
           .WhereIF(input.Subject != null && input.Subject.Count() != 0, (e, s, o) => input.Subject.Contains(e.Subject))
           .WhereIF(input.State != null, (e, s, o) => e.State == input.State)
           .WhereIF(input.SignDates != null && input.SignDates.Length == 2, (e, s, o) => s.SignDate >= input.SignDates[0] && s.SignDate <= input.SignDates[1])
           .WhereIF(input.ExamDates != null && input.ExamDates.Length == 2, (e, s, o) => e.ExamDate >= input.ExamDates[0] && e.ExamDate <= input.ExamDates[1])
           .WhereIF(input.Audits == ExamAuditEnum.未审核, (e, s, o) => e.Audits == ExamAuditEnum.未审核)
           .WhereIF(input.Audits == ExamAuditEnum.已审核, (e, s, o) => e.Audits == ExamAuditEnum.已审核)
           .Select((e, s, o) => new QueryExamListOutput()
           {
               State = e.State,
               Org = o.Name,
               Count = SqlFunc.Subqueryable<Exam>().Where(u=>u.StudentId == e.StudentId && u.Subject == e.Subject && u.ExamDate <= e.ExamDate && u.State!= ExamState.取消约考).Count(),
           }, true)
           .OrderByDescending((e) => e.ExamDate)
           .ToPagedListAsync(input.PageNo, input.PageSize);
        return exam.XnPagedResult();
    }

    /// <summary>
    /// 获取单个学生的考试列表
    /// </summary>
    /// <param name="studentid"></param>
    [HttpGet("/exam/studentExamList")]
    public async Task<object> QueryStudentExamList([FromQuery] long studentid)
    {
        var student = await _studentRep.FirstOrDefaultAsync(r => r.Id == studentid);
        var examlist = await _examRep.Where(r => r.StudentId == studentid).ToListAsync();
        var result = new
        {
            student =
            new
            {
                Name = student.Name,
                Id = student.Id,
                ExamType = student.ExamType,
                Subject1Count = examlist.Where(r => r.Subject == Subject.科目一).Where(r => r.State != ExamState.取消约考).Count(),
                Subject2Count = examlist.Where(r => r.Subject == Subject.科目二).Where(r => r.State != ExamState.取消约考).Count(),
                Subject3Count = examlist.Where(r => r.Subject == Subject.科目三).Where(r => r.State != ExamState.取消约考).Count(),
                Subject4Count = examlist.Where(r => r.Subject == Subject.科目四).Where(r => r.State != ExamState.取消约考).Count()
            }
            ,
            examList = examlist
        };
        return result;
    }
    /// <summary>
    /// 更新考试信息
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/exam/edit")]
    public async Task UpdateExam(UpdateExamInput input)
    {
        var isExist = await _examRep.AnyAsync(u => u.Id == input.Id);
        if (!isExist) throw Oops.Bah(ErrorCode.A0001);


        var exam = input.Adapt<Exam>();
        await _examRep.AsUpdateable(exam)
            .IgnoreColumns(r => new { r.CreatedTime, r.CreatedUserId, r.CreatedUserName, r.TenantId })
            .IgnoreColumns(ignoreAllNullColumns: true)
            .ExecuteCommandAsync();
    }
    /// <summary>
    /// 考试记录批量保存
    /// </summary>
    /// <returns></returns>
    [HttpPost("/exam/savelist")]
    public void SaveExamList(ExamListSave input)
    {
        var updateList = input.examList.Where(r => r.Type == 1).ToList().Adapt<List<Exam>>();
        var insertList = input.examList.Where(r => r.Type == 2).ToList().Adapt<List<Exam>>();
        var deleteList = input.examList.Where(r => r.Type == 3).ToList().Adapt<List<Exam>>();
        foreach (var update in updateList)
        {
            update.Audits = ExamAuditEnum.已审核;
        };
        foreach (var insert in insertList)
        {
            insert.Audits = ExamAuditEnum.已审核;
        };
        _examRep.Context.Deleteable(deleteList).ExecuteCommand();
        _examRep.Context.Insertable(insertList).ExecuteCommand();
        _examRep.Context.Updateable(updateList).IgnoreColumns(r => new { r.CreatedTime, r.CreatedUserId, r.CreatedUserName, r.TenantId }).ExecuteCommand();
    }
    /// <summary>
    /// 更新学员冗余字段(未完成)
    /// </summary>
    /// <returns></returns>
    public async Task UpdateStudentState(List<long> studentIdList)
    {
        foreach (var studentid in studentIdList)
        {
            var student = await _studentRep.FirstOrDefaultAsync(r => r.Id == studentid);
            //student.ExamOneState = await _examRep.FirstOrDefaultAsync();
            //_studentRep.Update
        }
    }

    /// <summary>
    /// 考试审核
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/exam/examAudits")]
    public async Task ExamAudits(ExamAuditsInput input)
    {
        var examlist = await _examRep.Where(u => u.Audits == ExamAuditEnum.未审核).ToListAsync();
        List<Exam> examAuditsList = new List<Exam>();
        List<long> studentId = new List<long>();
        List<FailedFiveTime> failedFiveTimes = new();
        foreach (var Id in input.Id)
        {
            var exam = examlist.Where(u => u.Id == Id).FirstOrDefault();
            if (exam == null) continue;
            exam.Audits = ExamAuditEnum.已审核;
            if (exam.Subject == Subject.科目四 && exam.State == ExamState.合格) studentId.Add(exam.StudentId);
            if (exam.State == ExamState.不合格)
            {
                failedFiveTimes.Add(new FailedFiveTime { StudentId = exam.StudentId, Subject = exam.Subject });
            }
            examAuditsList.Add(exam);
        }
        #region 科四合格处理
        if (studentId.Any())
        {
            await UpateStudnentState(studentId, StudentState.毕业);
            //await _zJYDFacialAccessService.DeleteZJYDFacialAccess(new DeleteZJYDFacialAccessInput { list = studentId, Operator = UserManager.Name });
        }
        #endregion

        #region 五次不过处理
        await FailedFiveTimes(failedFiveTimes);
        #endregion
        await _examRep.UpdateAsync(examAuditsList);
    }

    /// <summary>
    /// 检测学员状态
    /// </summary>
    /// <returns></returns>
    [HttpGet("/exam/upateStudnentState")]
    [AllowAnonymous]
    public async Task UpateStudnentState()
    {
        #region 检验学员停训状态
        var stopTraining = await _examRep.Context.Queryable<Exam, Student>((ex, st) => st.Id == ex.StudentId)
            .Where((ex, st) => ex.Subject == Subject.科目一 && ex.State == ExamState.合格 && ex.ExamDate <= DateTime.Now.Date.AddYears(-3))
            .Where((ex, st) => st.State == StudentState.在训)
            .Select<Student>()
            .ToListAsync();
        if (stopTraining.Count > 0)
        {
            foreach (var item in stopTraining)
            {
                item.State = StudentState.停训;
            }
            await _studentRep.UpdateAsync(stopTraining);
        }
        #endregion

        #region 检验学员档案是否到期
 /*       var student = await _studentRep.Context.Queryable<Student>()
            .Where(u => u.State == StudentState.在训)
            .Where(u => u.SignDate.Date <= DateTime.Now.Date.AddYears(-3))
            .ToListAsync();
        if (student.Count > 0)
        {
            var studentId = new List<long>();
            foreach (var item in student)
            {
                studentId.Add(item.Id);
            }

            var examList = await _examRep.Context.Queryable<Exam>()
                .Where(u => studentId.Contains(u.StudentId))
                .Where(u => u.Subject == Subject.科目一)
                .Select(u => u.StudentId)
                .ToListAsync();

            List<Student> updatestudents = new();
            foreach (var item in student)
            {
                if (examList.Contains(item.Id)) continue;
                item.State = StudentState.档案到期;
                updatestudents.Add(item);
            }
            await _studentRep.UpdateAsync(updatestudents);
        }*/

        var students = await _studentRep.Context.Queryable<Student>()
            .Where(u => u.State == StudentState.在训 && u.SignDate <= DateTime.Now.Date.AddYears(-3))
            .ToListAsync();
        if (students.Count > 0)
        {
            // 使用LINQ的Select方法获取所有学生的ID  
            var studentIds = students.Select(s => s.Id).ToList();
            // 查询参加过“科目一”的学生ID  
            var examIds = await _examRep.Context.Queryable<Exam>()
                .Where(u => u.Subject == Subject.科目一 && u.State == ExamState.合格 && studentIds.Contains(u.StudentId))
                .Select(u => u.StudentId)
                .ToListAsync();
            // 使用LINQ的Except方法找出没有参加过“科目一”的学生ID 
            var idsToUpdate = studentIds.Except(examIds).ToList();
            List<Student> updatestudents = new();
            foreach (var item in students)
            {
                if (idsToUpdate.Contains(item.Id))
                {
                    item.State = StudentState.档案到期;
                    updatestudents.Add(item);
                }
            }
            await _studentRep.UpdateAsync(updatestudents);
        }
        #endregion
    }

    /// <summary>
    /// 批量删除考试信息
    /// </summary>
    /// <returns></returns>
    [HttpPost("/exam/deleteRange")]
    public async Task DeleteExamRange(DeleteExamRangeInput input)
    {
        var exams = await _examRep.Context
            .Queryable<Exam>()
            .Where(e => input.Id.Contains(e.Id))
            .ToListAsync();
        _examRep.Context.Deleteable(exams).ExecuteCommand();
    }
}

