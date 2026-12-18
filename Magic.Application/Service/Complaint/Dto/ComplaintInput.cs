using System.ComponentModel.DataAnnotations;

namespace Magic.Application.Service.Complaint.Dto
{
    public class GetComplaintInput : PageInputBase
    {
        /// <summary>
        /// 学员ID
        /// </summary>
        public long StudentId { get; set; }

        /// <summary>
        /// 联系电话
        /// </summary>
        public string ContactPhone { get; set; }

        /// <summary>
        /// 投诉类型
        /// </summary>
        public ComplaintTypeEnum? ComplaintType { get; set; }

        /// <summary>
        /// 处理状态
        /// </summary>
        public ComplaintStatusEnum? Status { get; set; }

        /// <summary>
        /// 投诉时间
        /// </summary>
        public DateTime? DateTime { get; set; }
    }

    public class ComplaintOutput
    {
        public long Id { get; set; }
        public long StudentId { get; set; }
        public string ContactPhone { get; set; }
        public ComplaintTypeEnum ComplaintType { get; set; }
        public string ComplaintContent { get; set; }
        public string Images { get; set; }
        public int? ServiceRating { get; set; }
        public ComplaintStatusEnum Status { get; set; }
        public string TreatmentRecord { get; set; }
        public DateTime? CreatedTime { get; set; }
        public long? TenantId { get; set; }
    }

    public class AddComplaintInput
    {
        ///// <summary>
        ///// 学员ID
        ///// </summary>
        //public long StudentId { get; set; }

        ///// <summary>
        ///// 联系电话
        ///// </summary>
        //public string ContactPhone { get; set; }

        /// <summary>
        /// 投诉类型
        /// </summary>
        public ComplaintTypeEnum ComplaintType { get; set; }

        /// <summary>
        /// 投诉内容
        /// </summary>
        public string ComplaintContent { get; set; }

        /// <summary>
        /// 上传图片（逗号分隔）
        /// </summary>
        public string Images { get; set; }
    }

    public class ComplaintServiceRatingInput
    {
        [Range(1, long.MaxValue)]
        public long Id { get; set; }
        /// <summary>
        /// 服务评级 1-5颗星
        /// </summary>
        [Range(1, 5)]
        public int ServiceRating { get; set; }
    }

    public class DeleteComplaintInput
    {
        public long Id { get; set; }
    }

    public class ComplaintDetailInput
    {
        public long Id { get; set; }
    }

    public class UpdateComplaintInput
    {
        public long Id { get; set; }
        /// <summary>
        /// 处理状态
        /// </summary>
        public ComplaintStatusEnum Status { get; set; }
        /// <summary>
        /// 回复投诉
        /// </summary>
        [Required, MaxLength(200)]
        public string Treatment { get; set; }
    }

    public class TreatmentComplaint
    {
        /// <summary>
        /// 处理时间
        /// </summary>
        public DateTime AddTime { get; set; }
        /// <summary>
        /// 处理记录
        /// </summary>
        public string Treatment { get; set; }
    }

    public class ExportComplaintInput
    {
        /// <summary>
        /// 学员ID
        /// </summary>
        public long StudentId { get; set; }

        /// <summary>
        /// 联系电话
        /// </summary>
        public string ContactPhone { get; set; }

        /// <summary>
        /// 投诉类型
        /// </summary>
        public ComplaintTypeEnum? ComplaintType { get; set; }

        /// <summary>
        /// 处理状态
        /// </summary>
        public ComplaintStatusEnum? Status { get; set; }

        /// <summary>
        /// 投诉时间
        /// </summary>
        public DateTime? DateTime { get; set; }

        /// <summary>
        /// 导出Id
        /// </summary>
        public List<long> Id { get; set; }
    }
}