using Magic.Application.Enum;
using MiniExcelLibs.Attributes;
using SqlSugar;
using System;

namespace Magic.Application.Entity.Feedback
{
    ///<summary>
    ///意见反馈表
    ///</summary>
    [SugarTable("feedback", "意见反馈表")]
    public partial class Feedback  : DEntityDataTenant<long>
    {
        /// <summary>
        /// 姓名
        /// </summary>           
        [ExcelColumnName("姓名")]
        [SugarColumn(Length = 20, IsNullable = true)]
        public string Name { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>           
        [ExcelColumnName("手机号")]
        [SugarColumn(Length = 20, IsNullable = true)]
        public string Phone { get; set; }

        /// <summary>
        /// 人员类型
        /// </summary>  
        [ExcelIgnore]
        public int PersonType { get; set; }

        /// <summary>
        /// 人员类型
        /// </summary>           
        [SugarColumn(IsIgnore = true)]
        [ExcelColumnName("人员类型")]
        public PersonTypeEnum PersonTypeText { get; set; }

        /// <summary>
        /// 意见类型
        /// </summary>           
        [ExcelColumnName("意见类型")]
        [SugarColumn(Length = 20, IsNullable = true)]
        public string OpinionType { get; set; }

        /// <summary>
        /// 意见
        /// </summary>           
        [ExcelColumnName("问题与意见")]
        [SugarColumn(Length = 200, IsNullable = true)]
        public string Opinion { get; set; }

        /// <summary>
        /// 图片Id
        /// </summary>           
        [ExcelIgnore]
        [SugarColumn(Length = 200, IsNullable = true)]
        public string Image { get; set; }

        /// <summary>
        /// 处理状态
        /// </summary>  
        [ExcelIgnore]
        public int Status { get; set; }

        /// <summary>
        /// 处理状态
        /// </summary>  
        [SugarColumn(IsIgnore = true)]
        [ExcelColumnName("处理状态")]
        public FeedbackStatusEnum StatusText { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [ExcelColumnName("反馈时间")]
        [SugarColumn(IsNullable = true)]
        public new DateTime? CreatedTime { get; set; }
    }
}