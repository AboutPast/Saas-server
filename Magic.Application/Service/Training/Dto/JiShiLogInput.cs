using Magic.Application.Entity;
using Magic.Application.Plugins.Dxjd.Dto;
using MiniExcelLibs.Attributes;
using System.ComponentModel.DataAnnotations;

namespace Magic.Application.Service.Training.Dto
{
    /// <summary>
    /// 获取计时日志列表输入
    /// </summary>
    public class GetJiShiLogInput : PageInputBase
    {
        /// <summary>
        /// 学员ID/姓名/手机
        /// </summary>
        public string StudentName { get; set; }

        /// <summary>
        /// 科目（2:科二, 3:科三）
        /// </summary>
        public int? Subject { get; set; }

        /// <summary>
        /// 上传状态（0未上传/1已上传/2上传失败）
        /// </summary>
        [ExcelColumnName("上传状态")]
        public int? Status { get; set; }

        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime? DateTime { get; set; }
    }

    /// <summary>
    /// 添加计时日志输入
    /// </summary>
    public class AddJiShiLogInput
    {
        /// <summary>
        /// 科目（2:科二, 3:科三）
        /// </summary>
        [Required(ErrorMessage = "科目不能为空")]
        public int Subject { get; set; }

        /// <summary>
        /// 开始训练时间
        /// </summary>
        public DateTime StartTime { get; set; }

        /// <summary>
        /// 结束训练时间
        /// </summary>
        public DateTime EndTime { get; set; }

        /// <summary>
        /// 培训照片，多个英文逗号隔开，存文件ID即可
        /// </summary>
        public string SignList { get; set; }

        /// <summary>
        /// 经度（模拟器位置，使用网络定位，6位小数）
        /// </summary>
        [Required(ErrorMessage = "经度不能为空")]
        public double Longitude { get; set; }

        /// <summary>
        /// 纬度（模拟器位置，使用网络定位，6位小数）
        /// </summary>
        [Required(ErrorMessage = "纬度不能为空")]
        public double Latitude { get; set; }

        /// <summary>
        /// 培训里程（模拟里程，单位：m）
        /// </summary>
        [Required(ErrorMessage = "培训里程不能为空")]
        public int TrainMileage { get; set; }

        /// <summary>
        /// 上传状态（0未上传/1已上传/2上传失败）
        /// </summary>
        [ExcelColumnName("上传状态")]
        public int Status { get; set; }
    }

    ///// <summary>
    ///// 更新计时日志输入
    ///// </summary>
    //public class UpdateJiShiLogInput
    //{
    //    /// <summary>
    //    /// 日志ID
    //    /// </summary>
    //    [Required(ErrorMessage = "日志ID不能为空")]
    //    public string Id { get; set; }

    //    /// <summary>
    //    /// 学员ID（计时平台ID）
    //    /// </summary>
    //    public string StudentId { get; set; }

    //    /// <summary>
    //    /// 科目（2:科二, 3:科三）
    //    /// </summary>
    //    public int? Subject { get; set; }

    //    /// <summary>
    //    /// 开始培训时间（Unix timestamp毫秒）
    //    /// </summary>
    //    public long? StartTicks { get; set; }

    //    /// <summary>
    //    /// 结束培训时间（Unix timestamp毫秒）
    //    /// </summary>
    //    public long? EndTicks { get; set; }

    //    /// <summary>
    //    /// 设备IMEI号
    //    /// </summary>
    //    public string Imei { get; set; }

    //    /// <summary>
    //    /// 经度（模拟器位置，使用网络定位，6位小数）
    //    /// </summary>
    //    public double? Longitude { get; set; }

    //    /// <summary>
    //    /// 纬度（模拟器位置，使用网络定位，6位小数）
    //    /// </summary>
    //    public double? Latitude { get; set; }

    //    /// <summary>
    //    /// 培训里程（模拟里程，单位：m）
    //    /// </summary>
    //    public int? TrainMileage { get; set; }
    //}

    /// <summary>
    /// 删除计时日志输入
    /// </summary>
    public class DeleteJiShiLogInput
    {
        /// <summary>
        /// 日志ID
        /// </summary>
        public long Id { get; set; }
    }

    /// <summary>
    /// 导出计时日志输入
    /// </summary>
    public class ExportJiShiLogInput : GetJiShiLogInput
    {
        /// <summary>
        /// ID列表
        /// </summary>
        public List<long> Ids { get; set; }
    }

    /// <summary>
    /// 计时日志输出
    /// </summary>
    public class JiShiLogOutput : JiShiLog
    {
        /// <summary>
        /// 计时平台的日志
        /// </summary>
        public TeachingLogItem JsLog { get; set; }

        /// <summary>
        /// 设备名称
        /// </summary>
        public string DeviceName { get; set; }

        /// <summary>
        /// 开始培训时间
        /// </summary>
        public DateTime StartTime { get; set; }

        /// <summary>
        /// 结束培训时间
        /// </summary>
        public DateTime EndTime { get; set; }
    }

    /// <summary>
    /// 添加计时分钟数据输入
    /// </summary>
    public class AddJiShiMinuteInput
    {
        /// <summary>
        /// 设备IMEI号
        /// </summary>
        [Required(ErrorMessage = "设备IMEI号不能为空")]
        [StringLength(16, ErrorMessage = "设备IMEI号长度不能超过16个字符")]
        public string Imei { get; set; }

        /// <summary>
        /// 开始培训时间（Unix timestamp毫秒）
        /// </summary>
        [Required(ErrorMessage = "开始培训时间不能为空")]
        public long StartTicks { get; set; }

        /// <summary>
        /// 数据版本（1:实休数据）
        /// </summary>
        [Required(ErrorMessage = "数据版本不能为空")]
        public int DataVersion { get; set; }

        /// <summary>
        /// 分钟学时记录
        /// </summary>
        [Required(ErrorMessage = "分钟学时记录不能为空")]
        public List<TrainDetailDto> TrainDetail { get; set; }
    }

    /// <summary>
    /// 分钟学时结构DTO
    /// </summary>
    public class TrainDetailDto
    {
        /// <summary>
        /// 记录产生时间（培训满1分钟时的Unix毫秒级时间戳）
        /// </summary>
        [Required(ErrorMessage = "记录产生时间不能为空")]
        public long gt { get; set; }

        /// <summary>
        /// 最大速度（1分钟内车辆达到的最大行驶速度，单位：m/h）
        /// </summary>
        [Required(ErrorMessage = "最大速度不能为空")]
        public int ms { get; set; }

        /// <summary>
        /// 行驶里程（车辆1分钟内行驶的总里程，单位：m）
        /// </summary>
        [Required(ErrorMessage = "行驶里程不能为空")]
        public int ml { get; set; }

        /// <summary>
        /// ACC状态（0:关, 1:开）
        /// </summary>
        [Required(ErrorMessage = "ACC状态不能为空")]
        public int ac { get; set; }

        /// <summary>
        /// 行驶速度（单位：m/h）
        /// </summary>
        [Required(ErrorMessage = "行驶速度不能为空")]
        public int sp { get; set; }

        /// <summary>
        /// 方向（0~359，正北为0，顺时针）
        /// </summary>
        [Required(ErrorMessage = "方向不能为空")]
        public int dr { get; set; }

        /// <summary>
        /// 总里程（里程表读数，单位：m）
        /// </summary>
        public int? em { get; set; }

        /// <summary>
        /// 油量（油量表读数，单位：0.1L）
        /// </summary>
        public int? eo { get; set; }

        /// <summary>
        /// 海拔高度（单位：m）
        /// </summary>
        public int? eh { get; set; }

        /// <summary>
        /// 发动机转速
        /// </summary>
        [Required(ErrorMessage = "发动机转速不能为空")]
        public int es { get; set; }
    }

    public class GetRuleDataInput
    {
        /// <summary>
        /// 计时平台学员id
        /// </summary>
        [Required]
        public string PlatId { get; set; }

        /// <summary>
        /// 计时平台学员所属驾校id
        /// </summary>
        [Required]
        public string PlatSchoolId { get; set; }
    }
}