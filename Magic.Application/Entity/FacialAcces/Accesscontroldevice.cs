using SqlSugar;
using System;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Magic.Application.Entity.FacialAcces
{
    ///<summary>
    ///门禁设备表
    ///</summary>
    [SugarTable("accesscontroldevice")]
    [Description("门禁设备表")]
    public class Accesscontroldevice : DEntityBase<long>
    {

        /// <summary>
        /// 设备类型
        /// </summary>           
        public int DeviceType { get; set; }

        /// <summary>
        /// 设备名称
        /// </summary>           
        [SugarColumn(Length = 100, IsNullable = true)]
        public string DeviceName { get; set; }

        /// <summary>
        /// 设备Id
        /// </summary>           
        public long DeviceId { get; set; }

        /// <summary>
        /// 设备编号
        /// </summary>           
        [SugarColumn(Length = 100, IsNullable = true)]
        public string DeviceNo { get; set; }

        /// <summary>
        /// 分店Id
        /// </summary>           
        [SugarColumn(IsNullable = true)]
        public long? OrgId { get; set; }
    }
}