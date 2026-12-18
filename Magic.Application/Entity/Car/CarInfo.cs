using System;
using SqlSugar;
using System.ComponentModel;
using MiniExcelLibs.Attributes;
using static Magic.Core.Extensions;
using System.Text.Json.Serialization;
using System.ComponentModel.DataAnnotations;
using Magic.Core.Entity;

namespace Magic.Application.Entity
{
    /// <summary>
    /// 车辆信息
    /// </summary>
    [SugarTable("carinfo")]
    [Description("车辆信息")]
    public class CarInfo  : DEntityDataTenant<long>
    {
        /// <summary>
        /// 车牌号码
        /// </summary>
        [Required, MaxLength(20)]
        [ExcelColumnName("车牌号码")]
        [SugarColumn(Length = 20)]
        public string CarNumber { get; set; }
        /// <summary>
        /// 车辆用途
        /// </summary>
        [Required, MaxLength(20)]
        [ExcelColumnName("车辆用途")]
        [SugarColumn(Length = 20)]
        public string UseType { get; set; }
        /// <summary>
        /// 培训车型
        /// </summary>
        [ExcelColumnName("培训车型")]
        [SugarColumn(Length = 20, IsNullable = true)]
        public string ExamType { get; set; }
        /// <summary>
        /// 驾校分店ID
        /// </summary>
        [ExcelIgnore]
        [Required]
        [SugarColumn(IsNullable = true)]
        public long? OrgId { get; set; }
        /// <summary>
        /// 车辆品牌
        /// </summary>
        [ExcelColumnName("车辆品牌")]
        [SugarColumn(Length = 20, IsNullable = true)]
        public string Brand { get; set; }
        /// <summary>
        /// 教学科目
        /// </summary>
        [ExcelIgnore]
        [SugarColumn(IsNullable = true)]
        public virtual Subject? Subject { get; set; }
        /// <summary>
        /// 车辆型号
        /// </summary>
        [ExcelColumnName("车辆型号")]
        [SugarColumn(Length = 30, IsNullable = true)]
        public string Model { get; set; }
        /// <summary>
        /// 车辆类型
        /// </summary>
        [Required]
        [ExcelColumnName("车辆类型")]
        [SugarColumn(Length = 20, IsNullable = true)]
        public string CarType { get; set; }
        /// <summary>
        /// 车座位数
        /// </summary>
        [Required]
        [ExcelColumnName("车座位数")]
        public int SeatNumber { get; set; }
        /// <summary>
        /// 车辆状态
        /// </summary>
        [Required]
        [ExcelColumnName("车辆状态")]
        [SugarColumn(Length = 10, IsNullable = true)]
        public string State { get; set; }
        /// <summary>
        /// 车牌颜色
        /// </summary>
        [ExcelColumnName("车牌颜色")]
        [SugarColumn(Length = 10, IsNullable = true)]
        public string CarNumberColor { get; set; }
        /// <summary>
        /// 车架号
        /// </summary>
        [ExcelColumnName("车架号")]
        [SugarColumn(Length = 30, IsNullable = true)]
        public string VIN { get; set; }
        /// <summary>
        /// 机动车所有人
        /// </summary>
        [ExcelColumnName("机动车所有人")]
        [SugarColumn(Length = 30, IsNullable = true)]
        public string Owner { get; set; }
        /// <summary>
        /// 所有人住址
        /// </summary>
        [ExcelColumnName("所有人住址")]
        [SugarColumn(ColumnDataType = "text", IsNullable = true)]
        public string OwnerAddress { get; set; }
        /// <summary>
        /// 发动机号
        /// </summary>
        [ExcelColumnName("发动机号")]
        [SugarColumn(Length = 30, IsNullable = true)]
        public string EngineNo { get; set; }
        /// <summary>
        /// 生产厂家
        /// </summary>
        [ExcelColumnName("生产厂家")]
        [SugarColumn(Length = 50, IsNullable = true)]
        public string Manufacturer { get; set; }
        /// <summary>
        /// 购买时间
        /// </summary>
        [JsonConverter(typeof(DateOnlyConverter))]
        [ExcelColumnName("购买时间")]
        public DateTime BuyTime { get; set; }
        /// <summary>
        /// 出厂时间
        /// </summary>
        [JsonConverter(typeof(DateOnlyConverter))]
        [ExcelColumnName("出厂时间")]
        public DateTime DeliveryTime { get; set; }
        /// <summary>
        /// 登记时间
        /// </summary>
        [ExcelColumnName("登记时间")]
        public DateTime RegistTime { get; set; }
        /// <summary>
        /// 教练车证件号
        /// </summary>
        [ExcelColumnName("教练车证件号")]
        [SugarColumn(Length = 50, IsNullable = true)]
        public string CoachNumber { get; set; }
        /// <summary>
        /// 公里数
        /// </summary>
        [ExcelColumnName("公里数")]
        [SugarColumn(ColumnDataType = "decimal(8,2)")]
        public decimal Mileage { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        [ExcelColumnName("备注")]
        [SugarColumn(ColumnDataType = "text", IsNullable = true)]
        public string Remark { get; set; }
        /// <summary>
        /// 驾驶证到期
        /// </summary>
        [ExcelColumnName("驾驶证到期")]
        [JsonConverter(typeof(DateOnlyConverter))]
        [SugarColumn(IsNullable = true)]
        public DateTime? JiaZhaoDate { get; set; }
        /// <summary>
        /// 保养时间
        /// </summary>
        [ExcelColumnName("保养时间")]
        [JsonConverter(typeof(DateOnlyConverter))]
        [SugarColumn(IsNullable = true)]
        public DateTime? BaoYangDate { get; set; }
        /// <summary>
        /// 年审到期时间
        /// </summary>
        [ExcelColumnName("年审到期时间")]
        [JsonConverter(typeof(DateOnlyConverter))]
        [SugarColumn(IsNullable = true)]
        public DateTime? NianShenDate { get; set; }
        /// <summary>
        /// 商业险到期时间
        /// </summary>
        [ExcelColumnName("商业险到期时间")]
        [JsonConverter(typeof(DateOnlyConverter))]
        [SugarColumn(IsNullable = true)]
        public DateTime? ShangYeXianDate { get; set; }
        /// <summary>
        /// 交强险到期时间
        /// </summary>
        [ExcelColumnName("交强险到期时间")]
        [JsonConverter(typeof(DateOnlyConverter))]
        [SugarColumn(IsNullable = true)]
        public DateTime? JiaoQiangXianDate { get; set; }
        /// <summary>
        /// 报废到期时间
        /// </summary>
        [ExcelColumnName("报废到期时间")]
        [JsonConverter(typeof(DateOnlyConverter))]
        [SugarColumn(IsNullable = true)]
        public DateTime? BaoFeiDate { get; set; }
        /// <summary>
        /// 车辆保养到期时间
        /// </summary>
        [ExcelColumnName("车辆保养到期时间")]
        [JsonConverter(typeof(DateOnlyConverter))]
        [SugarColumn(IsNullable = true)]
        public DateTime? BaoYangLastDate { get; set; }
        /// <summary>
        /// 保养到期预警时间
        /// </summary>
        [ExcelColumnName("保养到期预警时间")]
        [JsonConverter(typeof(DateOnlyConverter))]
        [SugarColumn(IsNullable = true)]
        public DateTime? BaoYangYuJingDate { get; set; }
    }
}