using MiniExcelLibs.Attributes;

namespace Magic.Application.Entity
{
    ///<summary>
    ///投诉表
    ///</summary>
    [SugarTable("complaint", "投诉表")]
    [SugarIndex("IX_StudentId", nameof(StudentId), OrderByType.Asc)]
    public partial class Complaint : DEntityDataTenant<long>
    {
        /// <summary>
        /// 学员ID
        /// </summary>           
        [ExcelColumnName("学员ID")]
        public long StudentId { get; set; }

        /// <summary>
        /// 联系电话
        /// </summary>           
        [ExcelColumnName("联系电话")]
        [SugarColumn(Length = 20, IsNullable = true)]
        public string ContactPhone { get; set; }

        /// <summary>
        /// 投诉类型
        /// </summary>           
        [ExcelColumnName("投诉类型")]
        public ComplaintTypeEnum ComplaintType { get; set; }

        /// <summary>
        /// 投诉内容
        /// </summary>           
        [ExcelColumnName("投诉内容")]
        [SugarColumn(ColumnDataType = "text", IsNullable = true)]
        public string ComplaintContent { get; set; }

        /// <summary>
        /// 上传图片
        /// </summary>           
        [ExcelIgnore]
        [SugarColumn(ColumnDataType = "text", IsNullable = true)]
        public string Images { get; set; }

        /// <summary>
        /// 服务评级
        /// </summary>           
        [ExcelColumnName("服务评级")]
        [SugarColumn(IsNullable = true)]
        public int? ServiceRating { get; set; }

        /// <summary>
        /// 处理状态
        /// </summary>  
        [ExcelIgnore]
        public ComplaintStatusEnum Status { get; set; }

        /// <summary>
        /// 处理状态
        /// </summary>  
        [SugarColumn(IsIgnore = true)]
        [ExcelColumnName("处理状态")]
        public string StatusText { get; set; }

        /// <summary>
        /// 处理记录
        /// </summary>           
        [ExcelColumnName("处理记录")]
        [SugarColumn(ColumnDataType = "text", IsNullable = true)]
        public string TreatmentRecord { get; set; }
    }
}
