using SqlSugar;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
namespace Magic.Core.Entity;

/// <summary>
/// 组织机构表
/// </summary>
[SugarTable("sys_org")]
[Description("组织机构表")]
public class SysOrg : DEntityBase<long>
{
    /// <summary>
    /// 父Id
    /// </summary>
    public long Pid { get; set; }

    /// <summary>
    /// 父Ids
    /// </summary>
    [SugarColumn(Length = 1000, IsNullable = true)]
    public string Pids { get; set; }

    /// <summary>
    /// 名称
    /// </summary>
    [Required, MaxLength(30)]
    [SugarColumn(Length = 30)]
    public string Name { get; set; }

    /// <summary>
    /// 编码
    /// </summary>
    [Required, MaxLength(50)]
    [SugarColumn(Length = 50)]
    public string Code { get; set; }

    /// <summary>
    /// 联系人
    /// </summary>
    [MaxLength(20)]
    [SugarColumn(Length = 20, IsNullable = true)]
    public string Contacts { get; set; }

    /// <summary>
    /// 电话
    /// </summary>
    [MaxLength(20)]
    [SugarColumn(Length = 20, IsNullable = true)]
    public string Tel { get; set; }

    /// <summary>
    /// 排序
    /// </summary>
    public int Sort { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    [MaxLength(100)]
    [SugarColumn(Length = 100, IsNullable = true)]
    public string Remark { get; set; }

    /// <summary>
    /// 地址
    /// </summary>
    [SugarColumn(Length = 100, IsNullable = true)]
    public string Address { get; set; }

    /// <summary>
    /// 状态（字典 0正常 1停用 2删除）
    /// </summary>
    public CommonStatus Status { get; set; } = CommonStatus.ENABLE;
}