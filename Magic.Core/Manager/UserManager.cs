using Furion;

namespace Magic.Core;

/// <summary>
/// 用户管理
/// </summary>
public static class UserManager
{
    /// <summary>
    /// 获取jwt里的登录用户
    /// </summary>
    /// <returns></returns>
    public static LoginUser GetLoginUser()
    {
        var user = new LoginUser();
        var claims = App.User;
        if (claims == null) return user;

        foreach (var claim in claims.Claims)
        {
            switch (claim.Type)
            {
                case ClaimConst.CLAINM_USERID:
                    user.UserId = long.Parse(claim.Value); 
                    break;
                case ClaimConst.CLAINM_DeviceId:
                    long.TryParse(claim.Value, out var deviceId);
                    user.DeviceId = deviceId;
                    break;
                case ClaimConst.CLAINM_OrgId:
                    long.TryParse(claim.Value, out var orgId);
                    user.OrgId = orgId;
                    break;
                case ClaimConst.TENANT_ID:
                    user.TenantId = long.Parse(claim.Value);
                    break;
                case ClaimConst.CLAINM_NAME:
                    user.Name = claim.Value;
                    break;
                case ClaimConst.CLAINM_TENANT_NAME:
                    user.TenantName = claim.Value;
                    break;
                case ClaimConst.CLAINM_ADMINTYPE:
                    var adminType = int.Parse(claim.Value);
                    user.AdminType = (AdminType)adminType;
                    break;
                case ClaimConst.CLAINM_ACCOUNT:
                    user.Account = claim.Value;
                    break;
                case "iat":
                    user.iat = int.Parse(claim.Value);
                    break;
            }
        }

        return user;
    }
}

public class LoginUser
{
    /// <summary>
    /// 用户ID
    /// </summary>
    public long UserId { get; set; }

    /// <summary>
    /// 用户ID
    /// </summary>
    public string Account { get; set; }

    /// <summary>
    /// 用户名称
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// 租户名称
    /// </summary>
    public string TenantName { get; set; }

    /// <summary>
    /// 用户类型
    /// </summary>
    public AdminType AdminType { get; set; }

    /// <summary>
    /// 租户ID
    /// </summary>
    public long TenantId { get; set; }

    /// <summary>
    /// 门店ID
    /// </summary>
    public long OrgId { get; set; }

    /// <summary>
    /// 设备ID
    /// </summary>
    public long DeviceId { get; set; }

    /// <summary>
    /// jwt签发时间
    /// </summary>
    public int iat { get; set; }

    public bool IsSuperAdmin
    {
        get
        {
            return AdminType == AdminType.SuperAdmin;
        }
    }

    public bool IsNotAdmin
    {
        get
        {
            return AdminType != AdminType.SuperAdmin;
        }
    }

    public bool IsStudent
    {
        get
        {
            return AdminType == AdminType.Student;
        }
    }
}