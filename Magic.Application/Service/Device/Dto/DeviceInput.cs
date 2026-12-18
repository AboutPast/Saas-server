using Magic.Application.Entity.Device;
using Magic.Core;
using MiniExcelLibs.Attributes;
using System;
using System.ComponentModel.DataAnnotations;


public class DeviceInput : PageInputBase
{
    /// <summary>
    /// Id
    /// </summary>
    public virtual long Id { get; set; }
    /// <summary>
    /// 设备类型
    /// </summary>
    public virtual int? DeviceType { get; set; }
    /// <summary>
    /// 设备名称
    /// </summary>
    public virtual string DeviceName { get; set; }
    /// <summary>
    /// 设备编号
    /// </summary>
    public virtual string DeviceNo { get; set; }
    ///// <summary>
    ///// 设备使用开始时间
    ///// </summary>
    //public virtual DateTime StartTime { get; set; }
    ///// <summary>
    ///// 设备使用结束时间
    ///// </summary>
    //public virtual DateTime EndTime { get; set; }
    /// <summary>
    /// 设备使用系统
    /// </summary>
    public virtual string System { get; set; }
    /// <summary>
    /// 备注
    /// </summary>
    public virtual string Remark { get; set; }
    /// <summary>
    /// 分店Id
    ///     /// </summary>           
    public long? OrgId { get; set; }
}

public class AddDeviceInput
{
    /// <summary>
    /// Id
    /// </summary>
    public virtual long Id { get; set; }
    /// <summary>
    /// 设备类型
    /// </summary>
    public virtual int? DeviceType { get; set; }

    /// <summary>
    /// 设备编号
    /// </summary>
    [Required(ErrorMessage = "设备名不能为空")]
    public virtual string DeviceNo { get; set; }
    /// <summary>
    /// 设备使用开始时间
    /// </summary>
    public virtual DateTime StartTime { get; set; }
    ///// <summary>
    ///// 设备使用结束时间
    ///// </summary>
    //public virtual DateTime EndTime { get; set; }
    /// <summary>
    /// 设备使用系统
    /// </summary>
    public virtual string System { get; set; }
    /// <summary>
    /// 备注
    /// </summary>
    public virtual string Remark { get; set; }
    /// <summary>
    /// 分店Id
    ///     /// </summary>           
    public long? OrgId { get; set; }
    /// <summary>
    /// 姓名
    /// </summary>
    [Required(ErrorMessage = "设备名不能为空")]
    public string DeviceName { get; set; }

    /// <summary>
    /// 能否计时
    /// </summary>           
    public bool CanJiShi { get; set; }
}

public class DeleteDeviceInput
{
    /// <summary>
    /// Id
    /// </summary>
    [Required(ErrorMessage = "Id不能为空")]
    public long Id { get; set; }
}

public class UpdateDeviceInput : AddDeviceInput
{
    /// <summary>
    /// Id
    /// </summary>
    [Required(ErrorMessage = "Id不能为空")]
    public override long Id { get; set; }
}

public class QueryDeviceInput : DeleteDeviceInput
{

}

public class ExportDeviceInput : DeviceInput
{

}
public class ExportDeviceOutput : Device
{
    [ExcelColumnName("分店")]
    public string OrgName { get; set; }
    [ExcelColumnName("设备类型")]
    public string DeviceTypeName { get; set; }
}
  

