using MiniExcelLibs.Attributes;

namespace Magic.Application.Entity
{
    ///<summary>
    ///计时日志表
    ///</summary>
    [SugarTable("jishi_log", "计时日志表")]
    public class JiShiLog : DEntityDataTenant<long>
    {
        /// <summary>
        /// 学员ID
        /// </summary>
        [ExcelColumnName("学员ID")]
        public long StudentId { get; set; }

        /// <summary>
        /// 科目（2:科二, 3:科三）
        /// </summary>
        [ExcelColumnName("科目")]
        public int Subject { get; set; }

        ///// <summary>
        ///// 开始培训时间
        ///// </summary>
        //public DateTime StartTime { get; set; }

        ///// <summary>
        ///// 结束培训时间
        ///// </summary>
        //public DateTime EndTime { get; set; }

        /// <summary>
        /// 开始培训时间（Unix timestamp毫秒）
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public long? StartTicks { get; set; }

        /// <summary>
        /// 结束培训时间（Unix timestamp毫秒）
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public long? EndTicks { get; set; }

        /// <summary>
        /// 培训照片，多个英文逗号隔开
        /// </summary>
        [SugarColumn(IsNullable = true, ColumnDataType = "text")]
        public string SignList { get; set; }

        /// <summary>
        /// 设备ID
        /// </summary>
        [ExcelColumnName("设备ID")]
        public long DeviceId { get; set; }

        /// <summary>
        /// 经度（模拟器位置，使用网络定位，6位小数）
        /// </summary>
        [ExcelColumnName("经度")]
        public double Longitude { get; set; }

        /// <summary>
        /// 纬度（模拟器位置，使用网络定位，6位小数）
        /// </summary>
        [ExcelColumnName("纬度")]
        public double Latitude { get; set; }

        /// <summary>
        /// 培训里程（模拟里程，单位：m）
        /// </summary>
        [ExcelColumnName("培训里程")]
        public int TrainMileage { get; set; }

        /// <summary>
        /// 培训分钟学时数据文件地址ID
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public long? DetailId { get; set; }

        /// <summary>
        /// 上传状态（0未上传/1已上传/2上传失败）
        /// </summary>
        [ExcelColumnName("上传状态")]
        public int Status { get; set; }

        /// <summary>
        /// jwt签发时间
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public int? Iat { get; set; }
    }
}