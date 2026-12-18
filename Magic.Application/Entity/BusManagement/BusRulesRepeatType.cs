namespace Magic.Application.Entity.BusManagement
{
    ///<summary>
    ///大巴规则重复类型表
    ///</summary>
    [SugarTable("bus_rules_repeattype", "大巴规则重复类型表")]
    public partial class BusRulesRepeatType
    {
        /// <summary>
        /// Id
        /// </summary>   
        [SugarColumn(IsPrimaryKey = true)]
        public long Id { get; set; }

        /// <summary>
        /// 名称
        /// </summary>   
        [SugarColumn(Length = 20)]
        public string RepeatTypeName { get; set; }

        /// <summary>
        /// 周一
        /// </summary>           
        public int Mon { get; set; }

        /// <summary>
        /// 周二
        /// </summary>           
        public int Tue { get; set; }

        /// <summary>
        /// 周三
        /// </summary>           
        public int Wed { get; set; }

        /// <summary>
        /// 周四
        /// </summary>           
        public int Thu { get; set; }

        /// <summary>
        /// 周五
        /// </summary>           
        public int Fri { get; set; }

        /// <summary>
        /// 周六
        /// </summary>           
        public int Sat { get; set; }

        /// <summary>
        /// 周日
        /// </summary>           
        public int Sun { get; set; }
    }
}