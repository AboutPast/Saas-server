using Magic.Application.Enum;
using SqlSugar;
using System.ComponentModel;
namespace Magic.Core.Entity;

/// <summary>
/// Oauth登录用户表
/// </summary>
[SugarTable("sys_oauth_user")]
[Description("Oauth登录用户表")]
[SugarIndex("IX_Openid", nameof(Openid), OrderByType.Asc)] // 单字段索引
[SugarIndex("IX_UserId", nameof(UserId), OrderByType.Asc)] // 单字段索引
public class SysOauthUser : DEntityBase<long>
{

    /// <summary>
    /// 用户的唯一标识(openid)
    ///     /// </summary>           
    [SugarColumn(Length = 36, IsNullable = true)]
    public string Openid { get; set; }

    /// <summary>
    /// unionid
    ///     /// </summary>           
    [SugarColumn(Length = 36, IsNullable = true)]
    public string Unionid { get; set; }
    /// <summary>
    /// 会话密钥
    ///     /// </summary>           
    [SugarColumn(Length = 50, IsNullable = true)]
    public string SessionKey { get; set; }

    /// <summary>
    /// 昵称
    ///     /// </summary>           
    [SugarColumn(Length = 20, IsNullable = true)]
    public string NickName { get; set; }

    /// <summary>
    /// 头像
    ///     /// </summary>           
    [SugarColumn(Length = 1000, IsNullable = true)]
    public string Avatar { get; set; }

    /// <summary>
    /// 性别
    ///     /// </summary>           
    [SugarColumn(Length = 5, IsNullable = true)]
    public string Gender { get; set; }

    /// <summary>
    /// 备注
    ///     /// </summary>           
    [SugarColumn(Length = 100, IsNullable = true)]
    public string Remark { get; set; }

    /// <summary>
    /// 电话
    ///     /// </summary>           
    [SugarColumn(Length = 20, IsNullable = true)]
    public string Phone { get; set; }

    /// <summary>
    /// 用户类型（0游客，1学员，2教练）
    ///     /// </summary>           
    public int UserType { get; set; }

    /// <summary>
    /// 0 可用, 1 禁用, 2 注销
    ///     /// </summary>           
    public int Status { get; set; }

    /// <summary>
    /// 员工Id
    ///     /// </summary>           
    [SugarColumn(IsNullable = true)]
    public long? UserId { get; set; }

    /// <summary>
    /// 上车街镇Id
    ///     /// </summary>           
    public long StreetTown_Id { get; set; }

    /// <summary>
    /// 上车站点Id
    ///     /// </summary>           
    public long Site_Id { get; set; }

    /// <summary>
    /// 上车地点
    ///     /// </summary>           
    [SugarColumn(Length = 50, IsNullable = true)]
    public string PickupLocation { get; set; }

    /// <summary>
    /// 是否接送
    /// </summary>
    public TransferEnum IsTransfer { get; set; }

    /// <summary>
    /// 是否登录
    /// </summary>
    public BoolEnum IsLogin { get; set; }
}