using Magic.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Magic.Application.Service.FacialAccess.Dto
{
    public class AddZJYDFacialAccessInput
    {
        /// <summary>
        /// 来源：学员，员工
        /// </summary>           
        public int Source { get; set; }

        /// <summary>
        /// 学员Id
        /// </summary>
        public virtual List<long> Id { get; set; }

        /// <summary>
        /// 权限开始时间
        /// </summary>           
        public DateTime? StartTime { get; set; }

        /// <summary>
        /// 权限结束时间
        /// </summary>           
        public DateTime? EndTime { get; set; }

        /// <summary>
        /// 门id
        /// </summary>
        public List<long> DeviceId { get; set; }
    }

    public class AddZHTFacialAccessInput
    {
        public string Operator { get; set; }
        /// <summary>
        /// 门id
        /// </summary>
        public List<long> DoorIdList { get; set; }

        public List<Acrms> list { get; set; }

        /// <summary>
        /// 学员Id
        /// </summary>
        public List<long> Id { get; set; }
    }

    public class DeleteZJYDFacialAccessInput
    {
        public string Operator { get; set; }
        public List<long> list { get; set; }
    }

    public class QueryZJYDFacialAccessInput: PageInputBase
    {
        public string Name { get; set; }
        public string Phone { get; set; }
    }

    public class QueryZJYDFacialAccessOutput
    {
        public string Name { get; set; }
        public string CardId { get; set; }
        public string Phone { get; set; }
        public long Id { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public long SourceId { get; set; }
        public string DeviceName { get; set; }
        public int? IsValid { get; set; }
    }

    public class ZJYFFacialAccessDetailInput
    {
        public long Id { get; set; }
    }

    public class UpdateZJYDFacialAccessInput : AddZJYDFacialAccessInput
    {
        public new long Id {  get; set; }

        /// <summary>
        /// 1启用，0禁用（值为空，则默认启用）
        /// </summary>           
        public int IsValid { get; set; }
    }
}