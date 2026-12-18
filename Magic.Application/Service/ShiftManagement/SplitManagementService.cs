using Magic.Application.Entity;
using Magic.Application.Entity.ShiftManagement;
using Magic.Application.Service.ShiftManagement;
using Magic.Application.Service.ShiftManagement.Dto;
using System.ComponentModel.DataAnnotations;

/// <summary>
/// 分车
/// </summary>
[ApiDescriptionSettings("Application", Name = "SplitManagement")]
public class SplitManagementService : ISplitManagementService, IDynamicApiController, ITransient
{
    private readonly SqlSugarRepository<ShiftSchedulingRecords> _shiftSchedulingRecordsRep;
    private readonly SqlSugarRepository<ShiftAppointmentRecords> _shiftAppointmentRecordsRep;
    private readonly SqlSugarRepository<Student> _studentRep;

    public SplitManagementService(SqlSugarRepository<ShiftSchedulingRecords> shiftSchedulingRecordsRep,
        SqlSugarRepository<ShiftAppointmentRecords> shiftAppointmentRecordsRep,
        SqlSugarRepository<Student> studentRep)
    {
        _shiftSchedulingRecordsRep = shiftSchedulingRecordsRep;
        _shiftAppointmentRecordsRep = shiftAppointmentRecordsRep;
        _studentRep = studentRep;
    }

    /// <summary>
    /// 获取未分车的学生
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("/splitManagement/get")]
    public async Task<dynamic> GetAppointmentRecord([FromQuery] GetAppointmentRecordInput input)
    {
        var appointmentRecord = await _shiftAppointmentRecordsRep.Context
            .Queryable<ShiftAppointmentRecords, Student>((sa, st) => st.Id == sa.Student_Id)
            .LeftJoin<ShiftStreetTown>((sa, st, ss) => ss.Id == sa.StreetTown_Id)
            .LeftJoin< ShiftSite>((sa, st, ss, sh) => sh.Id == sa.Site_Id)
            .WhereIF(!string.IsNullOrEmpty(input.Destination), (sa, st, ss, sh) => sa.Destination.Contains(input.Destination))
            .WhereIF(input.AppointmentDate != DateTime.MinValue, (sa, st, ss, sh) => sa.AppointmentDate == input.AppointmentDate)
            .WhereIF(input.AppointmentTime != DateTime.MinValue, (sa, st, ss, sh) => sa.AppointmentTime == input.AppointmentTime)
            .WhereIF(input.StreetTown_Id != null, (sa, st, ss, sh) => ss.Id == input.StreetTown_Id)
            .WhereIF(input.Site_Id != null, (sa, st, ss, sh) => sh.Id == input.Site_Id)
            .WhereIF(input.TransferType != null, (sa, st, ss, sh) => sa.TransferType == input.TransferType)
            .Where((sa, st, ss, sh) => sa.Records_Id == 0)
            .Where((sa, st, ss, sh) => sa.Status == (int)PickupEnum.Booking)
        //.OrderBy((sa, st, ss, sh) => new { sa.AppointmentDate, AppointmentTime = SqlFunc.Asc(sa.AppointmentTime) })
            .OrderByDescending((sa, st, ss, sh) => sa.Id)
            //.OrderByIF(!string.IsNullOrEmpty(input.SortField) && !string.IsNullOrEmpty(input.SortOrder), PageInputOrder.OrderBuilder(input))
            .Select((sa, st, ss, sh) => new
            {
                sa.Id,
                st.Name,
                st.Phone,
                sa.TransferType,
                AppointmentDate = sa.AppointmentDate.ToString(CommonConst.DateFormat),
                AppointmentTime = sa.AppointmentTime.ToString("HH:mm:ss"),
                StreetTownName = ss.Name,
                SiteName = sh.Name,
                sa.Destination,
                sa.PickupLocation,
            })
            .ToPagedListAsync(input.PageNo, input.PageSize);
        return appointmentRecord.XnPagedResult();

    }

    /// <summary>
    /// 导出接送预约记录
    /// </summary>
    /// <returns></returns>
    [HttpGet("/splitManagement/export")]
    public async Task<IActionResult> ExportAppointmentRecord([FromQuery] GetAppointmentRecordInput input)
    {
        var appointmentRecord = await _shiftAppointmentRecordsRep.Context
            .Queryable<ShiftAppointmentRecords, Student>((sa, st) => st.Id == sa.Student_Id)
            .LeftJoin<ShiftStreetTown>((sa, st, ss) => ss.Id == sa.StreetTown_Id)
            .LeftJoin<ShiftSite>((sa, st, ss, sh) => sh.Id == sa.Site_Id)
            .WhereIF(!string.IsNullOrEmpty(input.Destination), (sa, st, ss, sh) => sa.Destination.Contains(input.Destination))
            .WhereIF(input.AppointmentDate != DateTime.MinValue, (sa, st, ss, sh) => sa.AppointmentDate == input.AppointmentDate)
            .WhereIF(input.AppointmentTime != DateTime.MinValue, (sa, st, ss, sh) => sa.AppointmentTime == input.AppointmentTime)
            .WhereIF(input.StreetTown_Id != null, (sa, st, ss, sh) => ss.Id == input.StreetTown_Id)
            .WhereIF(input.Site_Id != null, (sa, st, ss, sh) => sh.Id == input.Site_Id)
            .WhereIF(input.TransferType != null, (sa, st, ss, sh) => sa.TransferType == input.TransferType)
            .Where((sa, st, ss, sh) => sa.Records_Id == 0)
            .Where((sa, st, ss, sh) => sa.Status == (int)PickupEnum.Booking)
        //.OrderBy((sa, st, ss, sh) => new { sa.AppointmentDate, AppointmentTime = SqlFunc.Asc(sa.AppointmentTime) })
            .OrderByDescending((sa, st, ss, sh) => sa.Id)
            //.OrderByIF(!string.IsNullOrEmpty(input.SortField) && !string.IsNullOrEmpty(input.SortOrder), PageInputOrder.OrderBuilder(input))
            .Select((sa, st, ss, sh) => new ExportOutput
            {
                Name = st.Name,
                Phone = st.Phone,
                TransferType = sa.TransferType== 0 ? "接" : "送",
                AppointmentDate = sa.AppointmentDate.ToString(CommonConst.DateFormat),
                AppointmentTime = sa.AppointmentTime.ToString("HH:mm"),
                StreetTownName = ss.Name,
                SiteName = sh.Name,
                Destination = sa.Destination,
                PickupLocation = sa.PickupLocation,
            })
            .ToListAsync();
        if (!appointmentRecord.Any())
            throw Oops.Bah("没有数据");
        var memoryStream = new MemoryStream();
        memoryStream.SaveAs(appointmentRecord);
        memoryStream.Seek(0, SeekOrigin.Begin);
        return await Task.FromResult(new FileStreamResult(memoryStream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")
        {
            FileDownloadName = "接送预约记录.xlsx"
        });
    }

    /// <summary>
    /// 获取未分车日期
    /// </summary>
    /// <returns></returns>
    [HttpGet("/splitManagement/getSplitDate")]
    public async Task<dynamic> GetSplitDate()
    {
        var firstDateTime = await _shiftAppointmentRecordsRep.Context.Queryable<ShiftAppointmentRecords>()
            .Where(sa => sa.Records_Id == 0 && sa.Status == (int)PickupEnum.Booking)
            .OrderByDescending(sa => sa.AppointmentDate)
            .Distinct()
            .Select(sa => new
            {
                AppointmentDate = sa.AppointmentDate.ToString(CommonConst.DateFormat),
            })
            .ToListAsync();
        return firstDateTime;
    }

    /// <summary>
    /// 获取未分车时间
    /// </summary>
    /// <returns></returns>
    [HttpGet("/splitManagement/getSplitTime")]
    public async Task<dynamic> GetSplitTime([FromQuery] GetSplitTimeInput input)
    {
        var firstDateTime = await _shiftAppointmentRecordsRep.Context.Queryable<ShiftAppointmentRecords>()
            .Where(sa => sa.Records_Id == 0)
            .WhereIF(input.AppointmentDate != DateTime.MinValue, sa => sa.AppointmentDate == input.AppointmentDate)
            .OrderByDescending(sa => sa.AppointmentTime)
            .Distinct()
            .Select(sa => new
            {
                AppointmentTime = sa.AppointmentTime.ToString("HH:mm"),
            })
            .ToListAsync();
        return firstDateTime;
    }

    /// <summary>
    /// 获取排班信息
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("/splitManagement/getSchedulingRecords")]
    public async Task<dynamic> GetSchedulingRecords([FromQuery] GetSchedulingRecordsInput input)
    {
        int Status = 1;
        var appointmentRecords = await _shiftSchedulingRecordsRep.Context
            .Queryable<ShiftSchedulingRecords, SysUser, CarInfo>
            ((sr, s, c) => s.Id == sr.Coach_Id && c.Id == sr.Car_Id)
            .WhereIF(!string.IsNullOrEmpty(input.CarNumber), (sr, s, c) => c.CarNumber.Contains(input.CarNumber))
            .WhereIF(!string.IsNullOrEmpty(input.Name), (sr, s, c) => s.Name.Contains(input.Name))
            .Select((sr, s, c) => new
            {
                sr.Id,
                c.CarNumber,
                s.Name,
                s.Phone,
                PickUpSurpus = c.SeatNumber - SqlFunc.Subqueryable<ShiftAppointmentRecords>().Where(u => u.Status == Status
                && u.TransferType == 0
                && u.Records_Id == sr.Id && u.AppointmentDate == input.AppointmentDate
                && u.AppointmentTime == input.AppointmentTime
                ).Count() - 1,
                SendSurpus = c.SeatNumber - SqlFunc.Subqueryable<ShiftAppointmentRecords>().Where(u => u.Status == Status
                && u.TransferType == 1
                && u.Records_Id == sr.Id && u.AppointmentDate == input.AppointmentDate
                && u.AppointmentTime == input.AppointmentTime
                ).Count() - 1,
            })
            .ToPagedListAsync(input.PageNo, input.PageSize);
        return appointmentRecords.XnPagedResult();
    }

    /// <summary>
    /// 分车
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/splitManagement/splitCar")]
    public async Task SplitCar([Required] SplitCarInput input)
    {
        int status = 1;
        var studentRecords = await _shiftAppointmentRecordsRep.Context.Queryable<ShiftAppointmentRecords>().Where(u => input.AppointmentId.Contains(u.Id)).ToListAsync();
        if (studentRecords.Any())
        {
            var studentGroups = studentRecords.GroupBy(u => new { u.AppointmentDate, u.AppointmentTime, u.TransferType }).ToList();
            List<ShiftAppointmentRecords> update = new();
            foreach (var group in studentGroups)
            {
                var appointmentRecord = await _shiftSchedulingRecordsRep.Context
                    .Queryable<ShiftSchedulingRecords, CarInfo>
                    ((sr, c) => sr.Id == input.Records_Id && c.Id == sr.Car_Id)
                    .Select((sr, c) => new
                    {
                        Surpus = c.SeatNumber - SqlFunc.Subqueryable<ShiftAppointmentRecords>()
                        .Where(u => u.Status == status && u.Records_Id == sr.Id
                        && u.TransferType == group.Key.TransferType
                        && u.AppointmentDate == group.Key.AppointmentDate
                        && u.AppointmentTime == group.Key.AppointmentTime)
                        .Count() - 1,
                    })
                    .FirstAsync();
                if (group.Count() > appointmentRecord.Surpus) { throw Oops.Bah($"{group.Key.AppointmentDate.ToLongDateString()}{group.Key.AppointmentTime.ToLongTimeString()}车辆超载"); }              
                foreach (var person in group)
                {
                    person.Records_Id = input.Records_Id;
                    update.Add(person);
                }   
            }
            await _shiftAppointmentRecordsRep.UpdateAsync(update);
        }
    }

    /// <summary>
    /// 获取车上学生信息
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/splitManagement/detail")]
    public async Task<dynamic> AppointmentRecordsDetail([Required] AppointmentRecordsDetailInput input)
    {
        var appointmentRecord = await _shiftAppointmentRecordsRep.Context
            .Queryable<ShiftAppointmentRecords, Student>((sa, st) => st.Id == sa.Student_Id)
            .LeftJoin<ShiftStreetTown>((sa, st, ss) => ss.Id == sa.StreetTown_Id)
            .LeftJoin<ShiftSite>((sa, st, ss, sh) => sh.Id == sa.Site_Id)
            .Where((sa, st, ss, sh) => sa.Records_Id == input.Records_Id && sa.AppointmentDate == input.AppointmentDate
            && sa.AppointmentTime == input.AppointmentTime)
            .Select((sa, st, ss, sh) => new
            {
                st.Name,
                st.Phone,
                sa.TransferType,
                AppointmentDate = sa.AppointmentDate.ToString(CommonConst.DateFormat),
                AppointmentTime = sa.AppointmentTime.ToString("HH:mm:ss"),
                StreetTownName = ss.Name,
                SiteName = sh.Name,
                sa.Destination,
                sa.PickupLocation,
            })
            .ToListAsync();
        return appointmentRecord;
    }

    /// <summary>
    /// 取消分车
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/splitManagement/cancelSplit")]
    public async Task CancelSplit(CancelSplitInput input)
    {
        var shiftAppointment = await _shiftAppointmentRecordsRep.Context.Queryable<ShiftAppointmentRecords>()
            .Where(u => input.AppointmentId.Contains(u.Id))
            .ToListAsync();
        List<ShiftAppointmentRecords> updateRecords = new();
        foreach (var item in shiftAppointment)
        {
            if (item.AppointmentDate.Date < DateTime.Now.Date) throw Oops.Bah("禁止修改");
            item.Records_Id = 0;
            updateRecords.Add(item);
        }
        await _shiftAppointmentRecordsRep.UpdateAsync(updateRecords);
    }
}