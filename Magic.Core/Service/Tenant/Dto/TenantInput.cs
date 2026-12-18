using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Magic.Core.Service;

public class AddTenantInput
{
    /// <summary>
    /// 电话号码
    /// </summary>
    public string Phone { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Remark { get; set; }

    /// <summary>
    /// 公司名称
    /// </summary>
    [Required(ErrorMessage = "公司名称")]
    public string Name { get; set; }

    /// <summary>
    /// 管理员名称
    /// </summary>
    [Required(ErrorMessage = "管理员名称")]
    public string AdminName { get; set; }

    /// <summary>
    /// 主机名称
    /// </summary>
    public string Host { get; set; }

    /// <summary>
    /// 数据库库名，如yjx_guangzhou
    /// </summary>
    [Required(ErrorMessage = "数据库库名")]
    public string Connection { get; set; }

    /// <summary>
    /// 电子邮箱
    /// </summary>
    [Required(ErrorMessage = "电子邮箱")]
    public string Email { get; set; }

    /// <summary>
    /// 新人赠送模拟器训练分钟
    /// </summary>
    public int? NewTrainTime { get; set; }

    /// <summary>
    /// 模拟器登录方式 1APP扫码 2微信扫码
    /// </summary>
    public int? TrainLoginType { get; set; }

    /// <summary>
    /// 限时免费训练至
    /// </summary>
    public DateTime? TrainTempFree { get; set; }

    /// <summary>
    /// 自动发放库存
    /// </summary>
    public bool AutoOpenTrain { get; set; }

    /// <summary>
    /// 计时平台关联驾校Id
    /// </summary>
    public string PlatSchoolId { get; set; }

    /// <summary>
    /// 租户类型
    /// </summary>
    public TenantTypeEnum Type { get; set; }
}

/// <summary>
/// 添加模拟库存
/// </summary>
public class AddTrainInventoryInput
{
    /// <summary>
    /// 租户ID
    /// </summary>
    public long TenantId { get; set; }

    /// <summary>
    /// 租户名称
    /// </summary>
    public string TenantName { get; set; }

    /// <summary>
    /// 添加库存量
    /// </summary>
    [Required, Range(1, int.MaxValue)]
    public int TrainInventory { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Remark { get; set; }

    /// <summary>
    /// 培训时长
    /// </summary>
    public int TrainMinute { get; set; }
}

public class DeleteTenantInput
{
    /// <summary>
    /// 租户Id
    /// </summary>
    [Required(ErrorMessage = "租户Id不能为空")]
    public long Id { get; set; }
}

public class UpdateTenantInput
{
    /// <summary>
    /// 公司名称
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// 管理员名称
    /// </summary>
    public string AdminName { get; set; }

    /// <summary>
    /// 主机
    /// </summary>
    public string Host { get; set; }

    /// <summary>
    /// 电子邮箱
    /// </summary>
    public string Email { get; set; }

    /// <summary>
    /// 电话号码
    /// </summary>
    public string Phone { get; set; }

    ///// <summary>
    ///// 模式
    ///// </summary>
    //public string Schema { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Remark { get; set; }

    /// <summary>
    /// 租户Id
    /// </summary>
    [Required(ErrorMessage = "租户Id不能为空")]
    public long Id { get; set; }

    /// <summary>
    /// 新人赠送模拟器训练分钟
    /// </summary>
    public int? NewTrainTime { get; set; }

    /// <summary>
    /// 模拟器登录方式 1APP扫码 2微信扫码
    /// </summary>
    public int? TrainLoginType { get; set; }

    /// <summary>
    /// 限时免费训练至
    /// </summary>
    public DateTime? TrainTempFree { get; set; }

    /// <summary>
    /// 发放库存
    /// </summary>
    public bool AutoOpenTrain { get; set; }

    /// <summary>
    /// 计时平台关联驾校Id
    /// </summary>
    public string PlatSchoolId { get; set; }
}

public class QueryTenantInput : PageInputBase
{
    /// <summary>
    /// 公司名称
    /// </summary>
    public string Name { get; set; }

    ///// <summary>
    ///// 管理员名称
    ///// </summary>
    //public virtual string AdminName { get; set; }

    ///// <summary>
    ///// 主机
    ///// </summary>
    //public virtual string Host { get; set; }

    ///// <summary>
    ///// 电子邮箱
    ///// </summary>
    //public virtual string Email { get; set; }

    ///// <summary>
    ///// 电话号码
    ///// </summary>
    //public string Phone { get; set; }

    /// <summary>
    /// 租户类型
    /// </summary>
    public TenantTypeEnum? Type { get; set; }

    /// <summary>
    /// 仅有库存
    /// </summary>
    public bool OnlyInventory { get; set; }
}

/// <summary>
/// 设置代理有权限的租户
/// </summary>
public class SetAgentTenantInput
{
    /// <summary>
    /// 用户Id
    /// </summary>
    [Required(ErrorMessage = "租户Id不能为空")]
    public long UserId { get; set; }

    /// <summary>
    /// 租户Id
    /// </summary>
    public List<long> TenantIds { get; set; }
}