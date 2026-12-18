using SqlSugar;
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
namespace Magic.Core.Entity;

/// <summary>
/// 租户表
/// </summary>
[SugarTable("sys_tenant")]
[Description("租户表")]
public class SysTenant : DEntityBase<long>
{
    /// <summary>
    /// 公司名称
    /// </summary>
    [Required, MaxLength(30)]
    [SugarColumn(Length = 30)]
    public string Name { get; set; }

    /// <summary>
    /// 管理员名称
    /// </summary>
    [Required, MaxLength(20)]
    [SugarColumn(Length = 20)]
    public string AdminName { get; set; }

    /// <summary>
    /// 主机
    /// </summary>
    [MaxLength(100)]
    [SugarColumn(Length = 100, IsNullable = true)]
    public string Host { get; set; }

    /// <summary>
    /// 电子邮箱
    /// </summary>
    [MaxLength(20)]
    [RegularExpression(@"^[\w\.-]+@[\w\.-]+\.\w+$", ErrorMessage = "邮箱格式不正确")]
    [SugarColumn(Length = 20, IsNullable = true)]
    public string Email { get; set; }

    /// <summary>
    /// 电话
    /// </summary>
    [Required, MaxLength(30)]
    [RegularExpression(@"^1[3-9]\d{9}$", ErrorMessage = "手机号格式不正确")]
    [SugarColumn(Length = 20, IsNullable = true)]
    public string Phone { get; set; }

    /// <summary>
    /// 数据库库名，如yjx_guangzhou
    /// </summary>
    [MaxLength(50)]
    [SugarColumn(Length = 50, IsNullable = true)]
    public string Connection { get; set; }

    ///// <summary>
    ///// 架构
    ///// </summary>
    //[MaxLength(50)]
    //public string Schema { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    [MaxLength(100)]
    [SugarColumn(Length = 100, IsNullable = true)]
    public string Remark { get; set; }

    /// <summary>
    /// 新人赠送模拟器训练分钟
    /// </summary>
    [SugarColumn(IsNullable = true)]
    public int? NewTrainTime { get; set; }

    /// <summary>
    /// 模拟器登录方式 1APP扫码 2微信扫码 3微信扫码-无校验
    /// </summary>
    [SugarColumn(IsNullable = true)]
    public int? TrainLoginType { get; set; }

    /// <summary>
    /// 模拟库存
    /// </summary>
    public int TrainInventory { get; set; }

    /// <summary>
    /// 限时免费训练至
    /// </summary>
    [SugarColumn(IsNullable = true)]
    public DateTime? TrainTempFree { get; set; }

    /// <summary>
    /// 自动发放库存
    /// </summary>
    public bool AutoOpenTrain { get; set; }

    /// <summary>
    /// 租户类型
    /// </summary>
    public TenantTypeEnum Type { get; set; }

    /// <summary>
    /// 计时平台关联驾校Id
    /// </summary>
    [SugarColumn(IsNullable = true, Length = 100)]
    public string PlatSchoolId { get; set; }
}

/// <summary>
/// 代理有权限的租户
/// </summary>
[SugarTable("agent_tenant")]
[Description("代理有权限的租户")]
public class AgentTenant
{
    /// <summary>
    /// 代理用户Id
    /// </summary>
    [SugarColumn(IsPrimaryKey = true)]
    public long UserId { get; set; }

    /// <summary>
    /// 代理有权限管理的租户
    /// </summary>
    [SugarColumn(IsPrimaryKey = true)]
    public long TenantId { get; set; }
}