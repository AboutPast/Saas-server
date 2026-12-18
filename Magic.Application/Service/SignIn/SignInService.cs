using Furion.InstantMessaging;
using Furion.LinqBuilder;
using Magic.Application.Entity;
using Magic.Application.Entity.SignIn;
using Magic.Application.Service.SignIn.Dto;
using Magic.Application.Service.Student;

namespace Magic.Application.Service.SignIn;

/// <summary>
/// 签到管理
/// </summary>
[ApiDescriptionSettings("Application", Name = "SignIn")]
public class SignInService : IDynamicApiController, ITransient
{
    private readonly BaiduFace _baiduFace;
    private readonly StudentService _studentService;
    private readonly SqlSugarRepository<Entity.Student.Student> _studentRep;
    private readonly SqlSugarRepository<Entity.SignIn.SignIn> _signInRep;
    private readonly SqlSugarRepository<Entity.Exam> _examRep;
    public SignInService(BaiduFace baiduFace, StudentService studentService,
        SqlSugarRepository<Entity.SignIn.SignIn> signInRep,
        SqlSugarRepository<Entity.Student.Student> studentRep,
        SqlSugarRepository<Entity.Exam> examRep
        )
    {
        _baiduFace = baiduFace;
        _studentService = studentService;
        _signInRep = signInRep;
        _studentRep = studentRep;
        _examRep = examRep;
    }

    [HttpPost("SignIn/Face")]
    public async Task<dynamic> Face([FromBody] FaceSignInInput input)
    {
        int commaIndex = input.Img.IndexOf(',') + 1;
        string pureBase64 = input.Img.Substring(commaIndex);
        var studentId = await _baiduFace.SearchAsync(pureBase64, "BASE64", "studentFace");
        if (studentId == null) throw Oops.Bah("人脸识别失败，请重试");
        long id = studentId.ParseToLong();
        var student = await _studentService.GetStudentData(new QueryStudentInput { Id = id });
        var examInfo = await _examRep.Context.Queryable<Entity.Exam>()
            .Where(u => u.StudentId == id && u.Subject == Subject.科目二 && u.State != ExamState.取消约考)
            .OrderByDescending(u => u.ExamDate)
            .FirstAsync();
        var signInRecord = await _signInRep.Context.Queryable<Entity.SignIn.SignIn>()
            .Where(u => u.StudentId == id)
            .OrderByDescending(u => u.SignInTime)
            .ToListAsync();
        var faceSignInOutput = new FaceSignInOutput()
        {
            Id = student.Id,
            Name = student.Name,
            RegistrationDate = student.SignDate?.ToString("D"),
            CarType = student.ExamType,
            Subject1Pass = student.ExamOneState == null ? "" : ((bool)student.ExamOneState ? "及格" : "不及格"),
            Subject2ExamStatus = examInfo.IsNullOrZero() ? "" : examInfo.ExamDate.ToString("D") + " " + examInfo.State.ToString(),
            Subject2PracticeTimes = signInRecord.WhereIF(!examInfo.IsNullOrZero(), u=> u.SignInTime >= examInfo.ExamDate).Count(),
            LastPracticeDate = signInRecord.Count > 0 ? signInRecord?.First().SignInTime.ToString("D") : "",
            Subject2Base = signInRecord.Count >= 1 ? "通过" : "未通过"
        };
        return faceSignInOutput;
    }

    [HttpPost("SignIn")]
    public async Task SignIn(SingInInput input)
    {
        var temp = input.Adapt<Entity.SignIn.SignIn>();
        temp.SignInTime = DateTime.Now.Date;
        var x = await _signInRep.Context.Storageable(temp)
         .WhereColumns(it => new { it.StudentId, it.SignInTime.Date, it.Type })//指定非主键为条件（这一列数据库要唯一，多个new {it.id,it.name}）
         .ToStorageAsync();//将数据进行分组 
        await x.AsInsertable.ExecuteCommandAsync();
        //重点看这一行更新要过滤掉实体主键 
        await x.AsUpdateable.IgnoreColumns(r => r.Id).IgnoreColumns(ignoreAllNullColumns: true).ExecuteCommandAsync();
    }

    [HttpPost("SignIn/Get")]
    public async Task<dynamic> SignInRecord(SignInRecordInput input)
    {
        var signInRecord = await _signInRep.Context.Queryable<Entity.SignIn.SignIn>()
            .LeftJoin<Entity.Student.Student>((si, st) => st.Id == si.StudentId)
            .LeftJoin<SysOrg>((si, st, or) => or.Id == st.OrgId)
            .WhereIF(!input.SearchValue.IsNullOrEmpty(), (si, st, or) => st.Name.Contains(input.SearchValue) || st.CardId.Contains(input.SearchValue) || st.Phone.Contains(input.SearchValue))
            .WhereIF(input.SignInTime != null && input.SignInTime.Length == 2, (si, st, or) => si.SignInTime >= input.SignInTime[0] && si.SignInTime <= input.SignInTime[1])
            .WhereIF(input.Type !=0, (si, st, or) => si.Type == input.Type)
            .Select((si, st, or) => new SignInRecordOutput
            {
                Id = si.Id,
                StudentId = si.StudentId,
                SignInTime = si.SignInTime.Date,
                Name = st.Name,
                CardId = st.CardId,
                Phone = st.Phone,
                Type = si.Type,
                Org = or.Name,
            })
            .ToPagedListAsync(input.PageNo, input.PageSize);
        return signInRecord.XnPagedResult();
    }

    [HttpPost("SignIn/Import")]
    public async Task ImportRecord(IFormFile file)
    {
        var path = Path.Combine(Path.GetTempPath(), $"{YitIdHelper.NextId()}.xlsx");
        using (var stream = System.IO.File.Create(path))
        {
            await file.CopyToAsync(stream);
        }
        var rows = MiniExcel.Query<SignInRecordExport>(path).Distinct().ToList(); // 解析
        var temp = new List<Entity.SignIn.SignIn>();
        for (int i = 0; i < rows.Count; i++)
        {
            var currentRow = rows[i];
            if (string.IsNullOrEmpty(currentRow.CardId))
            {
                //failList.Add($"第{i + 2}行数据错误，身份证号码错误");
                //continue;
                throw Oops.Bah($"第{i + 2}行数据错误，身份证号码错误");
            };

            var student = await _studentRep.Context.Queryable<Entity.Student.Student>()
                .Where(u => u.CardId == currentRow.CardId && u.IsDeleted == false)
                .Select(u => new { u.Id })
                .FirstAsync();
            var signInRecord = currentRow.Adapt<Entity.SignIn.SignIn>();
            signInRecord.StudentId = student.Id;
            temp.Add(signInRecord);
        }

        _signInRep.Ado.CommandTimeOut = 120;
        try
        {
            _signInRep.Ado.BeginTran();
            var x = await _signInRep.Context.Storageable(temp)
                 .WhereColumns(it => new { it.StudentId, it.SignInTime.Date, it.Type})//指定非主键为条件（这一列数据库要唯一，多个new {it.id,it.name}）
                 .ToStorageAsync();//将数据进行分组 

            await x.AsInsertable.ExecuteCommandAsync();
            //重点看这一行更新要过滤掉实体主键 
            await x.AsUpdateable.IgnoreColumns(r => r.Id).IgnoreColumns(ignoreAllNullColumns: true).ExecuteCommandAsync();
            _signInRep.Ado.CommitTran();
        }
        catch (Exception)
        {
            _signInRep.Ado.RollbackTran();
        }
    }
    [HttpPost("SignIn/Export")]
    public async Task<IActionResult> ExportRecord(SignInRecordInput input)
    {
        var signInRecord = await _signInRep.Context.Queryable<Entity.SignIn.SignIn>()
            .LeftJoin<Entity.Student.Student>((si, st) => st.Id == si.StudentId)
            .LeftJoin<SysOrg>((si, st, or) => or.Id == st.OrgId)
            .WhereIF(!input.SearchValue.IsNullOrEmpty(), (si, st, or) => st.Name.Contains(input.SearchValue) || st.CardId.Contains(input.SearchValue) || st.Phone.Contains(input.SearchValue))
            .WhereIF(input.SignInTime != null && input.SignInTime.Length == 2, (si, st, or) => si.SignInTime >= input.SignInTime[0] && si.SignInTime <= input.SignInTime[1])
            .WhereIF(input.Type != 0, (si, st, or) => si.Type == input.Type)
            .Select((si, st, or) => new SignInRecordOutput
            {
                Id = si.Id,
                StudentId = si.StudentId,
                SignInTime = si.SignInTime.Date,
                Name = st.Name,
                CardId = st.CardId,
                Phone = st.Phone,
                TypeText = si.Type == 1? "模拟器":"实车",
                Org = or.Name,
            })
            .ToListAsync();
        if (!signInRecord.Any())
            throw Oops.Bah("没有数据");
        var memoryStream = new MemoryStream();
        memoryStream.SaveAs(signInRecord);
        memoryStream.Seek(0, SeekOrigin.Begin);
        return await Task.FromResult(
            new FileStreamResult(
                memoryStream,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
            )
            {
                FileDownloadName = "签到记录.xlsx"
            }
        );
    }
}