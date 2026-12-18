using System.ComponentModel;

namespace Models
{
    ///<summary>
    ///门禁人员同步记录表
    ///</summary>
    [SugarTable("accesspersonsync")]
    [Description("门禁人员同步记录表")]
    public partial class Accesspersonsync : DEntityBase<long>
    {
        /// <summary>
        /// 来源：学员，员工
        /// </summary>           
        public int Source { get; set; }

        /// <summary>
        /// 来源Id
        /// </summary>           
        public long SourceId { get; set; }

        /// <summary>
        /// 设备编码
        /// </summary>           
        [SugarColumn(Length = 50, IsNullable = true)]
        public string DeviceId { get; set; }

        /// <summary>
        /// 权限开始时间
        /// </summary>           
        [SugarColumn(IsNullable = true)]
        public DateTime? StartTime { get; set; }

        /// <summary>
        /// 权限结束时间
        /// </summary>           
        [SugarColumn(IsNullable = true)]
        public DateTime? EndTime { get; set; }

        /// <summary>
        /// 1启用，0禁用（值为空，则默认启用）
        /// </summary>           
        public int IsValid { get; set; }
    }
}