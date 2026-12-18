using Magic.Core;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Magic.Application.Service.Student.Dto
{
    public class PassItemBaseInput : PageInputBase
    {
        public virtual long Id { get; set; }
        public long TenantId { get; set; }
        /// <summary>
        /// 项目所属大类
        /// </summary>
        public virtual string ProjectCategory { get; set; }
        /// <summary>
        /// 通关项目名称
        /// </summary>
        public virtual string ProjectName { get; set; }
        /// <summary>
        /// 顺序号
        /// </summary>
        public virtual int Sort { get; set; }
        /// <summary>
        /// 是否所属大类最后一项
        /// </summary>
        public bool IsEnd { get; set; }
        /// <summary>
        /// C2是否不需要练习
        /// </summary>
        public bool C2NotNeedPass { get; set; }
        /// <summary>
        /// 通过次数
        /// </summary>
        public int PassCount { get; set; }
        /// <summary>
        /// 合格分数
        /// </summary>
        public decimal PassScore { get; set; }
    }
    public class AddPassItemInput : PassItemBaseInput
    {
        [Required(ErrorMessage = "项目所属大类不能为空")]
        public override string ProjectCategory { get; set; }
    }
    public class UpdatePassItemInput : AddPassItemInput
    { 
    
    }
    public class DeletePassItemInput
    {
        [Required(ErrorMessage = "Id不能为空")]
        public long Id { get; set; }
    }
    public class QueryPassItemInput : DeletePassItemInput
    { 
    
    }
}
