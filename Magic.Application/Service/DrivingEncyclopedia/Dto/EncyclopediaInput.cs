using Magic.Core;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Magic.Application.Service.DrivingEncyclopedia.Dto
{
    public class Encyclopedia
    {
        /// <summary>
        /// 父Id
        /// </summary>           
        public virtual long Pid { get; set; }

        /// <summary>
        /// 名称
        /// </summary>           
        public virtual string Name { get; set; }

        /// <summary>
        /// 类型
        /// </summary>           
        public int Type { get; set; }

        /// <summary>
        /// 答案
        /// </summary>           
        public string Answer { get; set; }

        /// <summary>
        /// 状态
        /// </summary>           
        public int Status { get; set; }
    }

    public class GetEncyclopediaOutput : Encyclopedia, ITreeNode
    {
        /// <summary>
        /// Id
        /// </summary>           
        public long Id { get; set; }

        /// <summary>
        /// 子节点
        /// </summary>
        public List<GetEncyclopediaOutput> Children { get; set; } = new List<GetEncyclopediaOutput>();

        public long GetId()
        {
            return Id;
        }

        public long GetPid()
        {
            return Pid;
        }

        public void SetChildren(IList children)
        {
            Children = (List<GetEncyclopediaOutput>)children;
        }
    }

    public class AddEncyclopediaInput : Encyclopedia
    {

    }

    public class DeleteEncyclopediaInput
    {
        /// <summary>
        /// 百科Id
        /// </summary>
        [Required(ErrorMessage = "百科Id不能为空")]
        public long Id { get; set; }
    }

    public class UpdateEncyclopediaInput : AddEncyclopediaInput
    {
        /// <summary>
        /// 菜单Id
        /// </summary>
        [Required(ErrorMessage = "百科Id不能为空")]
        public long Id { get; set; }

        /// <summary>
        /// 父Id
        /// </summary>DeleteMenuInput
        [Required(ErrorMessage = "父级百科Id不能为空")]
        public override long Pid { get; set; }

        /// <summary>
        /// 名称
        /// </summary>           
        public override string Name { get; set; }
    }

    public class EncyclopediaDetailInput
    {
        /// <summary>
        /// 菜单Id
        /// </summary>
        public long Id { get; set; }
    }

    public class GetEncyclopediaTypeOutput : ITreeNode
    {
        /// <summary>
        /// 主键
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// 父Id
        /// </summary>
        public long ParentId { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 子节点
        /// </summary>
        public List<GetEncyclopediaTypeOutput> Children { get; set; } = new List<GetEncyclopediaTypeOutput>();

        public long GetId()
        {
            return Id;
        }

        public long GetPid()
        {
            return ParentId;
        }

        public void SetChildren(IList children)
        {
            Children = (List<GetEncyclopediaTypeOutput>)children;
        }
    }

    public class QueryEncyclopediaInput
    {
        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }
    }
}
