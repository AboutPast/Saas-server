using MiniExcelLibs.Attributes;
using SqlSugar;
using System;
using System.ComponentModel;

namespace Magic.Application.Entity.Device
{
    /// <summary>
    /// 设备信息
    /// </summary>
    [SugarTable("device")]
    [Description("设备信息")]
    public class Device : DEntityDataTenant<long>
    {
        /// <summary>
        /// 设备类型
        /// </summary>
        [ExcelIgnore]
        public int DeviceType { get; set; }
        /// <summary>
        /// 设备名称
        /// </summary>
        [ExcelColumnName("设备名称")]
        [SugarColumn(Length = 100, IsNullable = true)]
        public string DeviceName { get; set; }
        /// <summary>
        /// 设备编号
        /// </summary>
        [ExcelColumnName("设备编号")]
        [SugarColumn(Length = 100, IsNullable = true)]
        public string DeviceNo { get; set; }
        /// <summary>
        /// 设备使用开始时间
        /// </summary>
        [ExcelColumnName("设备使用开始时间")]
        public DateTime StartTime { get; set; }
        /// <summary>
        /// 设备使用结束时间
        /// </summary>
        [ExcelColumnName("设备使用结束时间")]
        public DateTime EndTime { get; set; }
        /// <summary>
        /// 设备使用系统
        /// </summary>
        [ExcelColumnName("设备使用系统")]
        [SugarColumn(Length = 100, IsNullable = true)]
        public string System { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        [ExcelColumnName("备注")]
        [SugarColumn(ColumnDataType = "text", IsNullable = true)]
        public string Remark { get; set; }
        /// <summary>
        /// 分店Id
        /// </summary>           
        [ExcelIgnore]
        [SugarColumn(IsNullable = true)]
        public long? OrgId { get; set; }
        ///// <summary>
        ///// 是否在线
        ///// </summary>           
        //[ExcelIgnore]
        //public bool Online { get; set; }
        /// <summary>
        /// 最后在线学员
        /// </summary>
        [ExcelIgnore]
        [SugarColumn(IsNullable = true)]
        public string LoginStudent { get; set; }
        /// <summary>
        /// 能否计时
        /// </summary>           
        [SugarColumn(IsNullable = true)]
        public bool CanJiShi { get; set; }
    }
}