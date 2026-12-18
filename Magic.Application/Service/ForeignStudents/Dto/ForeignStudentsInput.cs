using Magic.Core;
using MiniExcelLibs.Attributes;
using System;
using System.Text.Json.Serialization;
using static Magic.Core.Extensions;

namespace Magic.Application.Service.ForeignStudents.Dto
{
    public class ForeignStudentsInput
    {
        /// <summary>
        /// 姓名
        /// </summary>           
        public string Name { get; set; }

        /// <summary>
        /// 性别
        /// </summary>      
        public string Sex { get; set; }

        /// <summary>
        /// 证件号
        /// </summary>           
        public string CardId { get; set; }

        /// <summary>
        /// 地址
        /// </summary>           
        public string Address { get; set; }

        /// <summary>
        /// 报名日期
        /// </summary>           
        public DateTime? RegistrationDate { get; set; }

        /// <summary>
        /// 身份证照片
        /// </summary>           
        public long CardPhoto { get; set; }

        /// <summary>
        /// 审核状态
        /// </summary>           
        public int? Audit { get; set; }

        /// <summary>
        /// 缴费状态
        /// </summary>           
        public int Payment { get; set; }

        /// <summary>
        /// 有效日期
        /// </summary>           
        public DateTime? EffectiveDate { get; set; }
    }

    public class AddForeignStudentsInput : ForeignStudentsInput
    {

    }

    public class DeleteForeignStudentsInput
    {
        /// <summary>
        /// 学员Id
        /// </summary>        
        public long Id { get; set; }
    }

    public class GetForeignStudentsInput : PageInputBase
    {
        /// <summary>
        /// 姓名
        /// </summary>           
        public string Name { get; set; }

        /// <summary>
        /// 证件号
        /// </summary>           
        public string CardId { get; set; }
    }

    public class GetForeignStudentsOutput : ForeignStudentsInput
    {
        /// <summary>
        /// 学员Id
        /// </summary>        
        public long Id { get; set; }
    }

    public class ForeignStudentsDetailInput : DeleteForeignStudentsInput
    {

    }

    public class UpdateForeignStudentsInput : GetForeignStudentsOutput
    {

    }

    public class ExportForeignStudentsInput
    {

    }

    public class ExortForeignStudentsOutput
    {
        public string 姓名 { get; set; }
        public string 性别 { get; set; }
        public string 身份证号 { get; set; }
        public string 学员住址 { get; set; }
        [JsonConverter(typeof(DateOnlyConverter))]
        public DateTime? 报名日期 { get; set; }
        public string 审核状态 { get; set; }
        public string 缴费状态 { get; set; }
        [JsonConverter(typeof(DateOnlyConverter))]
        public DateTime? 有效日期 { get; set; }
    }
}
