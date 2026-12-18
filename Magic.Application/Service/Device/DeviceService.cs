using Furion;
using Furion.DependencyInjection;
using Furion.DynamicApiController;
using Furion.FriendlyException;
using Magic.Application.Entity.Device;
using Magic.Application.Service.Device;
using Magic.Core;
using Magic.Core.Entity;
using Magic.Core.Service;
using Mapster;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MiniExcelLibs;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using Yitter.IdGenerator;

/// <summary>
/// 设备管理
/// </summary>
[ApiDescriptionSettings("Application", Name = "device", Order = 100)]
public class DeviceService : IDeviceService, IDynamicApiController, ITransient
{
    private readonly SqlSugarRepository<Device> _deviceRep;  // 设备表仓储 
    private readonly SqlSugarRepository<SysOrg> _sysOrgRep;
    private readonly SysDictTypeService _sysDictTypeService;
    private readonly ISysOrgService _sysOrgService;

    public DeviceService(SqlSugarRepository<Device> deviceRep,
        SqlSugarRepository<SysOrg> sysOrgRep,
        SysDictTypeService sysDictTypeService,
        ISysOrgService sysOrgService)
    {
        _deviceRep = deviceRep;
        _sysOrgRep = sysOrgRep;
        _sysDictTypeService = sysDictTypeService;
        _sysOrgService = sysOrgService;
    }
    /// <summary>
    /// 增加设备
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/device/add")]
    public async Task AddDevice(AddDeviceInput input)
    {
        // 排除自己并且判断与其他是否相同
        var isExist = await _deviceRep.AnyAsync(u => u.DeviceNo == input.DeviceNo);
        if (isExist) throw Oops.Bah(ErrorCode.A0002);
        var device = input.Adapt<Device>();
        await _deviceRep.InsertAsync(device);
    }
    /// <summary>
    /// 删除设备
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/device/delete")]
    public async Task DeleteDevice(DeleteDeviceInput input)
    {
        var device = await _deviceRep.FirstOrDefaultAsync(u => u.Id == input.Id);
        await _deviceRep.DeleteAsync(device);
    }
    /// <summary>
    /// 获取设备信息
    /// </summary>
    /// <param name="input"></param>
    [HttpGet("/device/detail")]
    public async Task<dynamic> GetDeviceData([FromQuery] QueryDeviceInput input)
    {
        return await _deviceRep.FirstOrDefaultAsync(u => u.Id == input.Id);
    }
    /// <summary>
    /// 获取设备列表
    /// </summary>
    /// <returns></returns>
    [HttpGet("/device/list")]
    public async Task<object> QueryDevicePageList([FromQuery] DeviceInput input)
    {
        var devices = await _deviceRep.Context.Queryable<Device, SysOrg>((d, s) => new JoinQueryInfos(JoinType.Left, s.Id == d.OrgId))
             .WhereIF(!string.IsNullOrEmpty(input.DeviceName), (d, s) => d.DeviceName.Contains(input.DeviceName))
             .WhereIF(input.DeviceType != null, (d, s) => d.DeviceType == input.DeviceType)
             .WhereIF(!string.IsNullOrEmpty(input.DeviceNo), (d, s) => d.DeviceNo.Contains(input.DeviceNo))
             .WhereIF(!string.IsNullOrEmpty(input.System), (d, s) => d.System.Contains(input.System))
             .WhereIF(input.OrgId != null, (d, s) => d.OrgId == input.OrgId || s.Pids.Contains(input.OrgId.ToString()))
             //.WhereIF(input.StartTime != DateTime.MinValue, (d, s) => d.StartTime == input.StartTime.Date)
             //.WhereIF(input.EndTime != DateTime.MinValue, (d, s) => d.EndTime == input.EndTime.Date.AddDays(1))
             .ToPagedListAsync(input.PageNo, input.PageSize);
        return devices.XnPagedResult();
    }

    /// <summary>
    /// 更新设备信息
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/device/edit")]
    public async Task UpdateDevice(UpdateDeviceInput input)
    {
        var isExist = await _deviceRep.AnyAsync(u => u.Id == input.Id);
        if (!isExist) throw Oops.Bah(ErrorCode.A0001);
        var device = input.Adapt<Device>();
        await _deviceRep.AsUpdateable(device).IgnoreColumns(ignoreAllNullColumns: true).ExecuteCommandAsync();
    }

    ///// <summary>
    ///// 导出设备信息
    ///// </summary>
    ///// <param name="input"></param>
    ///// <returns></returns>
    //[HttpGet("/device/export")]
    //public async Task<dynamic> ExportDevice([FromQuery] ExportDeviceInput input)
    //{
    //    var deviceTypeDict = _sysDictTypeService.GetDictDataList("device_type");
    //    var device = await _deviceRep.Context
    //        .Queryable<Device>()
    //        .LeftJoin<SysOrg>((d, s) => s.Id == d.OrgId)
    //        .WhereIF(!string.IsNullOrEmpty(input.DeviceName), (d, s) => d.DeviceName.Contains(input.DeviceName))
    //        .WhereIF(input.DeviceType != null, (d, s) => d.DeviceType == input.DeviceType)
    //        .WhereIF(!string.IsNullOrEmpty(input.DeviceNo), (d, s) => d.DeviceName.Contains(input.DeviceNo))
    //        .WhereIF(!string.IsNullOrEmpty(input.System), (d, s) => d.DeviceName.Contains(input.System))
    //        .WhereIF(input.OrgId != null, (d, s) => d.OrgId == input.OrgId || s.Pids.Contains(input.OrgId.ToString()))
    //        .WhereIF(input.StartTime != DateTime.MinValue, (d, s) => d.StartTime.Date == input.StartTime.Date)
    //        .WhereIF(input.EndTime != DateTime.MinValue, (d,  s) => d.EndTime.Date == input.EndTime.Date.AddDays(1))
    //        .Select((d, s) => new ExportDeviceOutput()
    //        {
    //            OrgName = s.Name,
    //            DeviceName=d.DeviceName.SelectAll()
    //        })
    //        .ToListAsync();
    //    foreach (var item in device)
    //    {
    //        item.DeviceTypeName = deviceTypeDict.FirstOrDefault(u => u.Code == item.DeviceType.ToString())?.Value;
    //    }
    //    var memoryStream = new MemoryStream();
    //    memoryStream.SaveAs(device);
    //    memoryStream.Seek(0, SeekOrigin.Begin);
    //    return await Task.FromResult(new FileStreamResult(memoryStream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")
    //    {
    //        FileDownloadName = "设备信息.xlsx"
    //    });
    //}

    /// <summary>
    /// 导入设备信息
    /// </summary>
    /// <param name="file"></param>
    /// <returns></returns>
    [HttpPost("/device/import")]
    public async Task ImportDevice(IFormFile file)
    {
        var deviceTypeDict = _sysDictTypeService.GetDictDataList("device_type");
        var path = Path.Combine(Path.GetTempPath(), $"{YitIdHelper.NextId()}.xlsx");
        using (var stream = File.Create(path))
        {
            await file.CopyToAsync(stream);
        }

        var rows = MiniExcel.Query<ExportDeviceOutput>(path).ToList(); // 解析


        for (int i = 0; i < rows.Count; i++)
        {
            //此处若导入报错，请检查导入Excel类型与数据库字段类型是否一致
            var org = await _sysOrgRep.FirstOrDefaultAsync(r => r.Name == rows[0].OrgName);
            if (org == null)
            {
                throw Oops.Bah($"第{i+1}行不存在门店名【{rows[i].OrgName}】");
            }
            rows[i].OrgId = org.Id;
            int deviceType;
            bool isParseDeviceType= int.TryParse(deviceTypeDict.FirstOrDefault(r => r.Value == rows[i].DeviceTypeName).Code,out deviceType);
            if (!isParseDeviceType)
            {
                throw Oops.Bah($"第{i+1}行设备类型有误：【{rows[i].DeviceTypeName}】");
            }
            rows[i].DeviceType = deviceType;
            if (string.IsNullOrEmpty(rows[i].DeviceNo) || string.IsNullOrEmpty(rows[i].DeviceName))
            {
                throw Oops.Bah($"第{i + 2}行设备编号不能为空");
            }
        }
        var s = rows.Adapt<List<Device>>();
        var x = _deviceRep.Context.Storageable(s)
          .WhereColumns(it => it.DeviceNo)//指定非主键为条件（这一列数据库要唯一，多个new {it.id,it.name}）
          .ToStorage();//将数据进行分组 

        x.AsInsertable.ExecuteCommand();
        //重点看这一行更新要过滤掉实体主键 
        x.AsUpdateable.IgnoreColumns(z => z.Id).ExecuteCommand();
    }

    /// <summary>
    /// 导入模板下载
    /// </summary>
    /// <returns></returns>
    [HttpGet("/device/downloadtemplate")]
    public IActionResult DownLoadTemplate()
    {
        var filePath = Path.Combine(App.WebHostEnvironment.WebRootPath, CommonConst.IMPORTFILE_DIR, "设备信息导入模板.xlsx");
        var fileName = HttpUtility.UrlEncode("设备信息导入模板.xlsx", Encoding.GetEncoding("UTF-8"));
        var result = new FileStreamResult(new FileStream(filePath, FileMode.Open), "application/octet-stream") { FileDownloadName = fileName };
        return result;
    }

}

