using Magic.Core;

namespace Magic.Application.Service.BusManagement.Dto
{
    public class AddBusSchedulingInput
    {
        /// <summary>
        /// 教练id
        /// </summary>           
        public long Coach_Id { get; set; }

        /// <summary>
        /// 车id
        /// </summary>           
        public long Car_Id { get; set; }

        /// <summary>
        /// 大巴规则id
        /// </summary>           
        public long Rules_Id { get; set; }

        /// <summary>
        /// 大巴路线Id
        /// </summary>           
        public long Routes_Id { get; set; }

        /// <summary>
        /// 状态
        /// </summary>           
        public int Status { get; set; }
    }

    public class DeleteBusSchedulingInput
    {
        /// <summary>
        /// 排班id
        /// </summary>
        public long Id { get; set; }
    }

    public class GetBusSchedulingInput : PageInputBase
    {
        /// <summary>
        /// 名称
        /// </summary>           
        public string RulesName { get; set; }

        /// <summary>
        /// 车牌号码
        /// </summary>
        public string CarNumber { get; set; }

        /// <summary>
        /// 路线名称
        /// </summary>           
        public string RouteName { get; set; }

        /// <summary>
        /// 接送类型
        /// </summary>           
        public int? BusType { get; set; }

        /// <summary>
        /// 状态
        /// </summary>           
        public int? Status { get; set; }
    }

    public class GetBusSchedulingOutput
    {

    }

    public class BusSchedulingDetailInput : DeleteBusSchedulingInput
    {

    }

    public class UpdateBusSchedulingInput : AddBusSchedulingInput
    {
        /// <summary>
        /// 排班id
        /// </summary>
        public long Id { get; set; }
    }
}
