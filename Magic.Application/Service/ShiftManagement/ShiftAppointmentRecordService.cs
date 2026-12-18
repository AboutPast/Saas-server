using Magic.Application.Entity;
using Magic.Application.Entity.ShiftManagement;
using Magic.Application.Service.ShiftManagement;
using Magic.Application.Service.ShiftManagement.Dto;

/// <summary>
/// 预约管理
/// </summary>
[ApiDescriptionSettings("Application", Name = "ShiftAppointment")]
public class ShiftAppointmentRecordService : IShiftAppointmentRecordService, IDynamicApiController, ITransient
{
    private readonly SqlSugarRepository<ShiftAppointmentRecords> _shiftAppointmentRecordRep;
    private readonly SqlSugarRepository<ShiftTime> _shiftTimeRep;
    private readonly SqlSugarRepository<Student> _studentRep;
    private readonly SqlSugarRepository<ShiftManagement> _shiftManagementRep;
    private readonly SqlSugarRepository<ShiftManagementStreetTown> _shiftManagementStreetTownRep;
    private readonly SqlSugarRepository<SysOauthUser> _sysOauthUserRep;
    private readonly IStudentAddressService _studentAddressService;

    public ShiftAppointmentRecordService(
        SqlSugarRepository<ShiftAppointmentRecords> shiftAppointmentRecordRep,
        SqlSugarRepository<ShiftTime> shiftTimeRep,
        SqlSugarRepository<Student> studentRep,
        SqlSugarRepository<ShiftManagement> shiftManagementRep,
        SqlSugarRepository<ShiftManagementStreetTown> shiftManagementStreetTownRep,
        SqlSugarRepository<SysOauthUser> sysOauthUserRep,
        IStudentAddressService studentAddressService)
    {
        _shiftAppointmentRecordRep = shiftAppointmentRecordRep;
        _shiftTimeRep = shiftTimeRep;
        _studentRep = studentRep;
        _shiftManagementRep = shiftManagementRep;
        _shiftManagementStreetTownRep = shiftManagementStreetTownRep;
        _sysOauthUserRep = sysOauthUserRep;
        _studentAddressService = studentAddressService;
    }

    /// <summary>
    /// 增加预约
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/shiftAppointment/add")]
    public async Task AddShiftAppointmentRecord(AddShiftAppointmentRecordInput input)
    {
        int status = 1;
        var isExist = await _shiftAppointmentRecordRep
            .AnyAsync(u => u.Student_Id == input.Student_Id && u.Status == status
            && u.AppointmentTime == input.AppointmentTime && u.AppointmentDate == input.AppointmentDate);
        if (isExist) throw Oops.Bah(ErrorCode.A0002);
        if (input.StreetTown_Id == 0 || input.Site_Id == 0 || input.Rules_Id == 0)
        {
            throw Oops.Bah("请填完整数据！");
        }
        var shiftAppointmentRecord = input.Adapt<ShiftAppointmentRecords>();
        await _shiftAppointmentRecordRep.InsertAsync(shiftAppointmentRecord);
    }

    /// <summary>
    /// 删除预约
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/shiftAppointment/delete")]
    public async Task DeleteShiftAppointmentRecord(DeleteShiftAppointmentRecordInput input)
    {
        var shiftAppointmentRecord = await _shiftAppointmentRecordRep.FirstOrDefaultAsync(u => u.Id == input.Id);
        await _shiftAppointmentRecordRep.DeleteAsync(shiftAppointmentRecord);
    }

    /// <summary>
    /// 获取预约列表
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("/shiftAppointment/get")]
    public async Task<dynamic> GetShiftAppointmentRecord([FromQuery] ShiftAppointmentRecordInput input)
    {
        var list = await _shiftAppointmentRecordRep.Context
            .Queryable<ShiftAppointmentRecords>()
            .LeftJoin<ShiftSchedulingRecords>((sa, sr) => sr.Id == sa.Records_Id)
            .LeftJoin<Student>((sa, sr, st) => st.Id == sa.Student_Id)
            .LeftJoin<SysUser>((sa, sr, st, s) => s.Id == sr.Coach_Id)
            .LeftJoin<CarInfo>((sa, sr, st, s, c) => c.Id == sr.Car_Id)
            .LeftJoin<ShiftStreetTown>((sa, sr, st, s, c, sst) => sst.Id == sa.StreetTown_Id)
            .LeftJoin<ShiftSite>((sa, sr, st, s, c, sst, ss) => ss.Id == sa.Site_Id)
            .WhereIF(!string.IsNullOrEmpty(input.QueryStudent), (sa, sr, st, s, c, sst, ss) => st.Name.Contains(input.QueryStudent) || st.CardId.Contains(input.QueryStudent) || st.Phone.Contains(input.QueryStudent))
            .WhereIF(input.StartAppointmentDate != DateTime.MinValue && input.EndAppointmentDate != DateTime.MinValue,
            (sa, sr, st, s, c, sst, ss) => sa.AppointmentDate.Date >= input.StartAppointmentDate.Date && sa.AppointmentDate.Date <= input.EndAppointmentDate.Date)
            .WhereIF(!string.IsNullOrEmpty(input.QueryCoach), (sa, sr, st, s, c, sst, ss) => s.Name.Contains(input.QueryCoach) || s.CardId.Contains(input.QueryCoach) || s.Phone.Contains(input.QueryCoach))
            .WhereIF(!input.Status.IsEmpty(), (sa, sr, st, s, c, sst, ss) => sa.Status == input.Status)
            .OrderByDescending((sa, sr, st, s, c, sst, ss) => sa.AppointmentDate)
            .Select((sa, sr, st, s, c, sst, ss) => new GetRecordOutput
            {
                Id = sa.Id,
                Student_Id = st.Id,
                Record_Id = sr.Id,
                Name = st.Name,
                CardId = st.CardId,
                Phone = st.Phone,
                AppointmentDate = sa.AppointmentDate.ToString(CommonConst.DateFormat),
                AppointmentTime = sa.AppointmentTime.ToString("HH:mm:ss"),
                CarNumber = c.CarNumber,
                CoachName = s.Name,
                CoachPhone = s.Phone,
                Status = sa.Status,
                TransferType = sa.TransferType,
                //PickupLocation = ss.Name == "无" ? $"{sst.Name}{sa.PickupLocation}" : $"{sst.Name}{ss.Name}{sa.PickupLocation}",
                PickupLocation = SqlFunc.IIF(ss.Name == "无", sst.Name+sa.PickupLocation, sst.Name+ss.Name+sa.PickupLocation),
            })
            .ToPagedListAsync(input.PageNo, input.PageSize);
        return list;

    }

    /// <summary>
    /// 学生id和班次id获取信息,暂时不可以用
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("/shiftAppointment/detail")]
    public async Task<dynamic> ShiftAppointmentRecordDetail([FromQuery] ShiftAppointmentRecordDetailInput input)
    {
        if (input.Id == 0 || input.Records_Id == 0) throw Oops.Bah("请填完整查询条件");
        var shiftAppointmentRecord = await _shiftAppointmentRecordRep
            .Context.Queryable<ShiftAppointmentRecords>()
            .Where(sa => sa.Records_Id == input.Records_Id && sa.Student_Id == input.Id)
            .LeftJoin<ShiftSchedulingRecords>((sa, sr) => sr.Id == sa.Records_Id)
            .Select((sa, sr) => new ShiftAppointmentRecordDetailOutput
            {
                Id = sa.Id,
                Records_Id = sa.Records_Id,
                ShiftTime_Id = sa.ShiftTime_Id,
                Status = sa.Status,
            })
            .ToListAsync();
        return shiftAppointmentRecord;
    }

    /// <summary>
    /// 查询排班情况
    /// </summary>
    /// <returns></returns>
    [HttpGet("/shiftAppointment/queryRecords")]
    public async Task<object> QueryRecords([FromQuery] QueryRecordInput input)
    {
        var status = 1;
        var shiftmanagement = await _shiftManagementStreetTownRep.Where(u => u.StreetTown_Id == input.StreetTown_Id && u.ShiftType == input.TransferType).FirstAsync();
        var week = input.AppointmentDate.ToString("ddd");
        var shiftWeekPlans = await _shiftManagementRep.Context
            .Queryable<ShiftManagement>()
            .Where(sm => sm.Id == shiftmanagement.Management_Id)
            .WhereIF(input.TransferType != null, sm => sm.ShiftType == input.TransferType)
            .LeftJoin<ShiftWeekPlan>((sm, sw) => sw.Management_Id == sm.Id && sw.WeekPlanStatus == status && sw.Name == week)
            .Select((sm, sw) => new
            {
                sw.Id,
                sm.Rules_Id
            })
            .ToListAsync();
        List<QueryWeekPlan> weekPlans = new();
        List<QueryShiftTime> startTimes = new();
        foreach (var shiftWeekPlan in shiftWeekPlans)
        {
            var shiftTimes = await _shiftTimeRep.Where(s => s.WeekPlan_Id == shiftWeekPlan.Id).ToArrayAsync();
            foreach (var shiftTime in shiftTimes)
            {
                var qeryShiftTime = new QueryShiftTime()
                {
                    Id = shiftTime.Id,
                    StartTime = shiftTime.StartTime.ToString("HH:mm:ss"),
                };
                startTimes.Add(qeryShiftTime);
            }
        }
        QueryWeekPlan queryWeekPlan = new()
        {
            Name = week,
            Rules_Id = shiftWeekPlans[0].Rules_Id,
            ShiftTimes = startTimes.GroupBy(s => s.StartTime).Select(s => s.FirstOrDefault()).ToList(),
        };
        weekPlans.Add(queryWeekPlan);
        return weekPlans;
    }

    /// <summary>
    /// 获取学员信息
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("/shiftAppointment/shiftQueryStudent")]
    public async Task<dynamic> ShiftQueryStudent([FromQuery] ShiftQueryStudentInput input)
    {
        var Studentdetail = await _studentRep.Context.Queryable<Student>()
            .WhereIF(!string.IsNullOrEmpty(input.StudentNum), s => s.StudentNum == input.StudentNum)
            .WhereIF(!string.IsNullOrEmpty(input.Name), s => s.Name == input.Name)
            .WhereIF(!string.IsNullOrEmpty(input.CardId), s => s.CardId == input.CardId)
            .WhereIF(!string.IsNullOrEmpty(input.Phone), s => s.Phone == input.Phone)
            .WhereIF(input.IsTransfer != null, s => s.IsTransfer == input.IsTransfer)
            .Where(s => s.State == StudentState.在训)
            .Select(s => new { s.StudentNum, s.Name, s.Phone, s.Id })
            .ToListAsync();
        return Studentdetail;
    }

    /// <summary>
    /// 获取学生地址
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/shiftAppointment/shiftQueryStudentAddress")]
    public async Task<dynamic> ShiftQueryStudentAddress(ShiftQueryStudentAddressInput input)
    {
        /*        var address = await _sysOauthUserRep.Context.Queryable<SysOauthUser>()
                    .Where(u => u.UserId == input.Id)
                    .Where(u => u.IsDeleted == false)
                    .Select(u => new
                    {
                        u.StreetTown_Id,
                        u.Site_Id,
                        u.PickupLocation
                    })
                    .FirstAsync();
                return address;*/
        var address = await _studentAddressService.GetStudentAddress(new GetStudentAddressInput { StudentId = input.Id });
        var shiftQueryStudentAddressoutput = new ShiftQueryStudentAddressoutput()
        {
            Site_Id = (long)address.SiteId,
            StreetTown_Id = (long)address.StreetTownId,
            PickupLocation = address.PickupLocation,
        };
        return shiftQueryStudentAddressoutput;
    }

    /// <summary>
    /// 更新预约状态
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/shiftAppointment/updateStatus")]
    public async Task UpdateAppointmentStatus(UpdateStatusInput input)
    {
        var shiftAppointmentRecord = input.Adapt<ShiftAppointmentRecords>();
        await _shiftAppointmentRecordRep.AsUpdateable(shiftAppointmentRecord)
           .UpdateColumns(u => new
           {
               u.Status,
               u.UpdatedTime,
               u.UpdatedUserId,
               u.UpdatedUserName
           })
           .Where(u => u.Id == input.Id)
           .ExecuteCommandAsync();
    }

    /// <summary>
    /// 获取教练车接送预约规则
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("/shiftAppointment/getShifRules")]
    public async Task<dynamic> GetShifRules([FromQuery] GetShifRulesInput input)
    {
        var shiftmanagementStreetTown = await _shiftManagementStreetTownRep
            .Where(u => u.StreetTown_Id == input.StreetTown_Id && u.ShiftType == input.TransferType)
            .FirstAsync();
        var rule = await _shiftManagementRep.Context
            .Queryable<ShiftManagement, ShiftAppointmentRules>((sm, sa) => sa.Id == sm.Rules_Id)
            .Where((sm, sa) => sm.Id == shiftmanagementStreetTown.Management_Id && sm.Status == 1)
            .Where((sm, sa) => sm.IsDeleted == false)
            .Select((sm, sa) => new { sa.CanAppointmentDate })
            .ToListAsync();
        return rule;
    }

    /// <summary>
    /// 导出接送数据
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("/shiftAppointment/Export")]
    public async Task<dynamic> ExportShiftAppointmentRecord([FromQuery] ShiftAppointmentRecordInput input)
    {
        var list = await _shiftAppointmentRecordRep.Context
            .Queryable<ShiftAppointmentRecords>()
            .InnerJoin<ShiftSchedulingRecords>((sa, sr) => sr.Id == sa.Records_Id)
            .InnerJoin<Student>((sa, sr, st) => st.Id == sa.Student_Id)
            .InnerJoin<SysUser>((sa, sr, st, s) => s.Id == sr.Coach_Id)
            .InnerJoin<CarInfo>((sa, sr, st, s, c) => c.Id == sr.Car_Id)
            .LeftJoin<ShiftStreetTown>((sa, sr, st, s, c, sst) => sst.Id == sa.StreetTown_Id)
            .LeftJoin<ShiftSite>((sa, sr, st, s, c, sst, ss) => ss.Id == sa.Site_Id)
            .WhereIF(!string.IsNullOrEmpty(input.QueryStudent), (sa, sr, st, s, c, sst, ss) => st.Name.Contains(input.QueryStudent) || st.CardId.Contains(input.QueryStudent) || st.Phone.Contains(input.QueryStudent))
            .WhereIF(input.StartAppointmentDate != DateTime.MinValue && input.EndAppointmentDate != DateTime.MinValue,
            (sa, sr, st, s, c, sst, ss) => sa.AppointmentDate.Date >= input.StartAppointmentDate.Date && sa.AppointmentDate.Date <= input.EndAppointmentDate.Date)
            .WhereIF(!string.IsNullOrEmpty(input.QueryCoach), (sa, sr, st, s, c, sst, ss) => s.Name.Contains(input.QueryCoach) || s.CardId.Contains(input.QueryCoach) || s.Phone.Contains(input.QueryCoach))
            .WhereIF(!input.Status.IsEmpty(), (sa, sr, st, s, c, sst, ss) => sa.Status == input.Status)
            .OrderByDescending((sa, sr, st, s, c, sst, ss) => sa.AppointmentDate)
            .Select((sa, sr, st, s, c, sst, ss) => new
            {
                姓名 = st.Name,
                身份证号 = st.CardId,
                电话 = st.Phone,
                预约日期 = sa.AppointmentDate.ToString(CommonConst.DateFormat),
                预约时间 = sa.AppointmentTime.ToString("HH:mm:ss"),
                车牌号 = c.CarNumber,
                司机名字 = s.Name,
                司机电话 = s.Phone,
                预约状态 = (PickupEnum)sa.Status, //sa.Status,
                接送类型 = sa.TransferType == 0 ? "接" : "送",
                接送地址 = sst.Name + ss.Name + sa.PickupLocation,
            })
            .ToListAsync();
        var memoryStream = new MemoryStream();
        memoryStream.SaveAs(list);
        memoryStream.Seek(0, SeekOrigin.Begin);
        return await Task.FromResult(new FileStreamResult(memoryStream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")
        {
            FileDownloadName = "接送分车记录.xlsx"
        });

    }
}
