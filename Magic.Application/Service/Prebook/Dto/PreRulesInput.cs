namespace Magic.Application.Service.Prebook.Dto
{
    public class PreRulesInput
    {
        /// <summary>
        /// 提前开放时间
        /// </summary>           
        public int OpeningDate { get; set; } = 1;

        /// <summary>
        /// 提前预约时间
        /// </summary>           
        public float CanAppointmentTime { get; set; }

        /// <summary>
        /// 取消预约时间
        /// </summary>           
        public float CancelAppointmentTime { get; set; }

        /// <summary>
        /// 爽约次数
        /// </summary>           
        public int NoShowNumber { get; set; } 

        /// <summary>
        /// 禁用天数
        /// </summary>           
        public int DisabledNumber { get; set; }    

        /// <summary>
        /// 可预约天数
        /// </summary>           
        public int CanAppointmentDate { get; set; } 

        /// <summary>
        /// 当天预约次数
        /// </summary>           
        public int DayAppointmentNumber { get; set; } 

        /// <summary>
        /// 状态
        /// </summary>           
        public int Status { get; set; }
    }

    public class AddPreRulesInput : PreRulesInput
    {

    }

    public class GetPreRulesOutput : PreRulesInput
    {
        /// <summary>
        /// 预约练车规则Id
        /// </summary>
        public long? Id { get; set; }
    }

    public class UpdatePreRulesInput : GetPreRulesOutput
    { 

    }
}
