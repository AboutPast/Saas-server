using Magic.Application.Entity;
using Magic.Core;
using MiniExcelLibs.Attributes;
using SqlSugar;
using System;
using System.ComponentModel.DataAnnotations;

namespace Magic.Application.Service.Car.Dto
{
    public class CarInput: PageInputBase
    {
        /// <summary>
        /// Id
        /// </summary>
        public virtual long Id { get; set; }
        /// <summary>
        /// 车牌号码
        /// </summary>
        public virtual string CarNumber { get; set; }
        /// <summary>
        /// 车辆用途
        /// </summary>
        public string UseType { get; set; }
        /// <summary>
        /// 培训车型
        /// </summary>
        public string ExamType { get; set; }
        /// <summary>
        /// 驾校分店ID
        /// </summary>
        public virtual long OrgId { get; set; }
        /// <summary>
        /// 车辆品牌
        /// </summary>
        public string Brand { get; set; }
        /// <summary>
        /// 教学科目
        /// </summary>
        public virtual Subject Subject { get; set; }
        /// <summary>
        /// 车辆型号
        /// </summary>
        public string Model { get; set; }
        /// <summary>
        /// 车辆类型
        /// </summary>
        public string CarType { get; set; }
        /// <summary>
        /// 车座位数
        /// </summary>
        public int SeatNumber { get; set; }
        /// <summary>
        /// 车辆状态
        /// </summary>
        public string State { get; set; }
        /// <summary>
        /// 车牌颜色
        /// </summary>
        public string CarNumberColor { get; set; }
        /// <summary>
        /// 车架号
        /// </summary>
        public string VIN { get; set; }
        /// <summary>
        /// 机动车所有人
        /// </summary>
        public string Owner { get; set; }
        /// <summary>
        /// 所有人住址
        /// </summary>
        public string OwnerAddress { get; set; }
        /// <summary>
        /// 发动机号
        /// </summary>
        public string EngineNo { get; set; }
        /// <summary>
        /// 生产厂家
        /// </summary>
        public string Manufacturer { get; set; }
        /// <summary>
        /// 购买时间
        /// </summary>
        public DateTime BuyTime { get; set; }
        /// <summary>
        /// 出厂时间
        /// </summary>
        public DateTime DeliveryTime { get; set; }
        /// <summary>
        /// 登记时间
        /// </summary>
        public DateTime RegistTime { get; set; }
        /// <summary>
        /// 教练车证件号
        /// </summary>
        public string CoachNumber { get; set; }
        /// <summary>
        /// 公里数
        /// </summary>
        public decimal Mileage { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }
        /// <summary>
        /// 驾驶证到期
        /// </summary>
        public DateTime? JiaZhaoDate { get; set; }
        /// <summary>
        /// 保养时间
        /// </summary>
        public DateTime? BaoYangDate { get; set; }
        /// <summary>
        /// 年审到期时间
        /// </summary>
        public DateTime? NianShenDate { get; set; }
        /// <summary>
        /// 商业险到期时间
        /// </summary>
        public DateTime? ShangYeXianDate { get; set; }
        /// <summary>
        /// 交强险到期时间
        /// </summary>
        public DateTime? JiaoQiangXianDate { get; set; }
        /// <summary>
        /// 报废到期时间
        /// </summary>
        public DateTime? BaoFeiDate { get; set; }
        /// <summary>
        /// 车辆保养到期时间
        /// </summary>
        public DateTime? BaoYangLastDate { get; set; }
        /// <summary>
        /// 保养到期预警时间
        /// </summary>
        public DateTime? BaoYangYuJingDate { get; set; }
    }
    public class AddCarInput : CarInput
    {
        /// <summary>
        /// 车牌号码
        /// </summary>
        [Required(ErrorMessage = "车牌号码不能为空")]
        public override string CarNumber { get; set; }
    }

    public class DeleteCarInput
    {
        /// <summary>
        /// Id
        /// </summary>
        [Required(ErrorMessage = "Id不能为空")]
        public long Id { get; set; }
    }

    public class UpdateCarInput : AddCarInput
    {
        /// <summary>
        /// Id
        /// </summary>
        [Required(ErrorMessage = "Id不能为空")]
        public override long Id { get; set; }

        /// <summary>
        /// 教学科目
        /// </summary>
        public new Subject? Subject { get; set; }
    }

    public class QueryCarInput : DeleteCarInput
    {

    }

    public class CarExportInput 
    {
        /// <summary>
        /// 车牌号码
        /// </summary>
        public virtual string CarNumber { get; set; }
        /// <summary>
        /// 车辆用途
        /// </summary>
        public string UseType { get; set; }
        /// <summary>
        /// 培训车型
        /// </summary>
        public string ExamType { get; set; }
        /// <summary>
        /// 驾校分店ID
        /// </summary>
        public long? OrgId { get; set; }

        /// <summary>
        /// 教学科目
        /// </summary>
        public string Subject { get; set; }

        /// <summary>
        /// 车辆类型
        /// </summary>
        public string CarType { get; set; }
 
        /// <summary>
        /// 车辆状态
        /// </summary>
        public string State { get; set; }
        /// <summary>
        /// 机动车所有人
        /// </summary>
        public string Owner { get; set; }
    }

    public class CarExportOutput : CarInfo
    {
        /// <summary>
        /// 所属门店
        /// </summary>
        [ExcelColumnName("所属门店")]
        public string OrgName { get; set; } 
        /// <summary>
        /// 教学科目
        /// </summary>
        [ExcelColumnName("教学科目")]
        public new Subject? Subject { get; set; }
    }
    public class CarImportInput : CarInfo
    {
        /// <summary>
        /// 所属门店
        /// </summary>
        [ExcelColumnName("所属门店")]
        public string OrgName { get; set; }
        public string SubjectText { get; set; }
    }
}
