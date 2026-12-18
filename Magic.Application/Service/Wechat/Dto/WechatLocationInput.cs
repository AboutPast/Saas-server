using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Magic.Application.Service.Wechat.Dto
{
    public class GetWechatSiteInput
    {
        /// <summary>
        /// 街镇id
        /// </summary>
        public long Id { get; set; }
    }

    public class WechatLocationInput
    {
        /// <summary>
        /// 用户Id
        /// </summary>
        public long UserId { get; set; }

        /// <summary>
        /// 街镇id
        /// </summary>
        public long StreetTown_Id { get; set; }

        /// <summary>
        /// 街镇
        /// </summary>
        public string StreetTown { get; set; }

        /// <summary>
        /// 站点id
        /// </summary>
        public long Site_Id { get; set; }

        /// <summary>
        /// 站点
        /// </summary>
        public string Site { get; set; }

        /// <summary>
        /// 上车地点
        /// </summary>
        public string PickupLocation { get; set; }
    }

    public class QueryWechatLocationInput
    {
        /// <summary>
        /// 用户Id
        /// </summary>
        public long UserId { get; set; }
    }
}
