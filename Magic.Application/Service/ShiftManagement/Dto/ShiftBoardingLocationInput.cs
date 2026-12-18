using Magic.Application.Entity.ShiftManagement;
using Magic.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Magic.Application.Service.ShiftManagement.Dto
{
    public class AddShiftStreetTowmInput
    {
        /// <summary>
        /// 街镇名
        /// </summary>           
        public string Name { get; set; }

        /// <summary>
        /// 状态
        /// </summary>           
        public int Status { get; set; }
    }
    public class DeleteShiftStreetTowmInput
    {
        /// <summary>
        /// 街镇id
        /// </summary>
        public long Id { get; set; }
    }
    public class GetDate : PageInputBase
    {

    }
    public class GetShiftSiteDate : PageInputBase
    {

        /// <summary>
        /// 街镇id
        /// </summary>
        public long Id { get; set; }
    }
    public class ShiftStreetTowmDetailInput : DeleteShiftStreetTowmInput
    {

    }
    public class UpdateShiftStreetTowmInput : AddShiftStreetTowmInput
    {
        /// <summary>
        /// 街镇id
        /// </summary>
        public long Id { get; set; }
    }
    public class AddShiftSiteInput
    {
        /// <summary>
        /// 街镇id
        /// </summary>
        public long StreetTown_Id { get; set; }

        /// <summary>
        /// 站点名称
        /// </summary>
        public string Name { get; set; }
    }
    public class DeleteShiftSiteInput
    {
        /// <summary>
        /// 站点id
        /// </summary>
        public long Id { get; set; }
    }

    public class GetAllDate : DeleteShiftStreetTowmInput
    {

    }

    public class UpdateShiftSiteInput : ShiftSite
    {
    }
}
