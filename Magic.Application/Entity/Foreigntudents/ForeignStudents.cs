using Magic.Core.Attributes;
using Magic.Core.Entity;
using MiniExcelLibs.Attributes;
using SqlSugar;
using System;
using System.Linq;
using System.Text;

namespace Magic.Application.Entity.Foreigntudents
{
    ///<summary>
    ///外校学员表
    ///</summary>
    [SugarTable("foreign_students", "外校学员表")]
    public partial class ForeignStudents : DEntityDataTenant<long>
    {

        /// <summary>
        /// 姓名
        /// </summary>      
        [ExcelColumnName("姓名")]
        [SugarColumn(Length = 20, IsNullable = true)]
        public string Name { get; set; }

        /// <summary>
        /// 性别
        /// </summary>      
        [ExcelColumnName("性别")]
        [SugarColumn(Length = 10, IsNullable = true)]
        public string Sex { get; set; }

        /// <summary>
        /// 证件号
        /// </summary>       
        [ExcelColumnName("身份证号")]
        [SugarColumn(Length = 50, IsNullable = true)]
        public string CardId { get; set; }

        /// <summary>
        /// 地址
        /// </summary>    
        [ExcelColumnName("学员住址")]
        [SugarColumn(Length = 50, IsNullable = true)]
        public string Address { get; set; }

        /// <summary>
        /// 日期
        /// </summary>   
        [ExcelColumnName("报名日期")]
        [SugarColumn(IsNullable = true)]
        public DateTime? RegistrationDate { get; set; }

        /// <summary>
        /// 身份证照片
        /// </summary> 
        [ExcelColumnName("身份证照片")]
        public long CardPhoto { get; set; }

        /// <summary>
        /// 审核状态
        /// </summary>  
        [ExcelIgnore]
        [SugarColumn(IsNullable = true)]
        public int? Audit { get; set; }

        /// <summary>
        /// 审核状态
        /// </summary>    
        [SugarColumn(IsIgnore = true)]
        [ExcelColumnName("审核状态")]
        public string AuditText { get; set; }

        /// <summary>
        /// 缴费状态
        /// </summary>  
        [ExcelIgnore]
        public int Payment { get; set; }

        /// <summary>
        /// 缴费状态
        /// </summary>      
        [SugarColumn(IsIgnore = true)]
        [ExcelColumnName("缴费状态")]
        public string PaymentText { get; set; }

        /// <summary>
        /// 有效日期
        /// </summary>     
        [ExcelColumnName("有效日期")]
        [SugarColumn(IsNullable = true)]
        public DateTime? EffectiveDate { get; set; }
    }
}