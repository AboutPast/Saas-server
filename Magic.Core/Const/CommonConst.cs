using System;
using System.Collections.Generic;

namespace Magic.Core;

/// <summary>
/// 存放一些常量
/// </summary>
public static class CommonConst
{
    #region 缓存

    /// <summary>
    /// 缓存2小时
    /// </summary>
    public const int CacheHour2 = 7200;

    /// <summary>
    /// 缓存1天
    /// </summary>
    public const int CacheDay1 = 86400;

    /// <summary>
    /// 缓存7天
    /// </summary>
    public const int CacheDay7 = 604800;

    /// <summary>
    /// 缓存30天
    /// </summary>
    public const int CacheDay30 = 2592000;

    /// <summary>
    /// Redis缓存统一前缀
    /// </summary>
    public const string CachePrefix = "yjx:";

    /// <summary>
    /// 排班信息缓存前缀
    /// </summary>
    public const string CacheShiftRecordsPrefix = "ShiftRecords:";

    /// <summary>
    /// 获取排班信息缓存KEY
    /// </summary>
    /// <param name="startTime"></param>
    /// <param name="streetTownId"></param>
    /// <param name="shiftType"></param>
    /// <returns></returns>
    public static string CacheShiftRecordsKey(DateTime startTime, long streetTownId, int shiftType) => $"{CacheShiftRecordsPrefix}{startTime.ToShortDateString()}_{streetTownId}_{shiftType}";

    /// <summary>
    /// 菜单缓存统一前缀
    /// </summary>
    public const string CacheMenuPrefix = "menu:";

    /// <summary>
    /// 获取用户的菜单缓存
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="appCode">应用唯一编码</param>
    /// <returns></returns>
    public static string CacheMenuKey(long userId, string appCode) => $"{CacheMenuPrefix}{userId}{appCode}";

    /// <summary>
    /// 权限缓存统一前缀
    /// </summary>
    public const string CachePermissionPrefix = "permission:";

    /// <summary>
    /// 获取用户的权限缓存Key
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <returns></returns>
    public static string CachePermissionKey(long userId) => $"{CachePermissionPrefix}{userId}";

    /// <summary>
    /// 获取用户的最大数据权限类型
    /// </summary>
    public static string CacheMaxDataScopeType(long userId) => $"maxDataScopeType:{userId}";
    
    /// <summary>
    /// 机构缓存
    /// </summary>
    public const string CacheAllDataScopePrefix = "allDataScope:";

    /// <summary>
    /// 获取用户有权限的所有数据权限(门店ID列表)
    /// </summary>
    public static string CacheAllDataScope(long userId) => $"{CacheAllDataScopePrefix}{userId}";

    /// <summary>
    /// 用户数据范围缓存前缀（用户id集合）
    /// </summary>
    public const string CacheUsersDataScopePrefix = "usersDataScope:";

    /// <summary>
    /// 获取用户数据范围缓存（用户id集合）Key
    /// </summary>
    public static string CacheUsersDataScope(long userId) => $"{CacheUsersDataScopePrefix}{userId}";

    /// <summary>
    /// 获取计时缓存数据
    /// </summary>
    public static string CacheJishiKey(LoginUser loginUser) => $"JiShi:{loginUser.UserId}{loginUser.iat}";

    /// <summary>
    /// 获取计时图片缓存数据
    /// </summary>
    public static string CacheJishiImageKey(LoginUser loginUser) => $"JiShiImg:{loginUser.UserId}{loginUser.iat}";

    /// <summary>
    /// 验证码缓存KEY
    /// </summary>
    public const string CacheCode = "vercode_";

    /// <summary>
    /// 库表实体信息缓存KEY
    /// </summary>
    public const string CacheEntityInfo = "tableentity";

    /// <summary>
    /// 所有权限缓存KEY
    /// </summary>
    public const string CacheAllPermission = "allpermission";

    #endregion

    /// <summary>
    /// 时间格式
    /// </summary>
    public const string DateTimeFormat = "yyyy-MM-dd HH:mm:ss";

    /// <summary>
    /// 时间存文件格式
    /// </summary>
    public const string DateTimeFileFormat = "yyyyMMddHHmmss";

    /// <summary>
    /// 时间日期格式
    /// </summary>
    public const string DateFormat = "yyyy-MM-dd";

    /// <summary>
    /// 程序集
    /// </summary>
    public static string[] ENTITY_ASSEMBLY_NAME = new string[] { "Magic.Core", "Magic.Application" };
    /// <summary>
    /// 删除字段
    /// </summary>
    public const string DELETE_FIELD = "IsDeleted";
    /// <summary>
    /// 导入模板存放文件夹
    /// </summary>
    public const string IMPORTFILE_DIR = "ImportFile";

    #region 字典
    /// <summary>
    /// 学员类型
    /// </summary>
    public const string DICT_STUDENTTYPE = "student_type";
    /// <summary>
    /// 考试类型
    /// </summary>
    public const string DICT_EXAMTYPE = "exam_type";
    /// <summary>
    /// 学费类型
    /// </summary>
    public const string DICT_TUITIONTYPE = "tuition_type";
    public const string DICT_TEACHCOURSE = "teach_course";
    #endregion

    /// <summary>
    /// 租户ID的Cookie的key值
    /// </summary>
    public const string CookieTenant = "X-Tenant-ID";

    /// <summary>
    /// 默认数据库的库名
    /// </summary>
    public const string DefaultDbName = "magic";

    /// <summary>
    /// 只有超级管理员能看到的应用 平台管理
    /// </summary>
    public const string OnlySuperApp = "system";

    /// <summary>
    /// 学员手机号加密密钥
    /// </summary>
    public static string AesKey => Furion.App.Configuration["TrainingEncryption:AesKey"]
        ?? throw new InvalidOperationException("TrainingEncryption:AesKey is not configured.");

    /// <summary>
    /// 培训分钟学时加密密钥
    /// </summary>
    public static string JiShiAesKey => Furion.App.Configuration["TrainingEncryption:JiShiAesKey"]
        ?? throw new InvalidOperationException("TrainingEncryption:JiShiAesKey is not configured.");

    /// <summary>
    /// 本站点API接口的Host
    /// </summary>
    public static string ApiHost;

    /// <summary>
    /// 滁州景皓代理站点后台的Host
    /// </summary>
    public static List<long> JingHaoTenantIds;

    /// <summary>
    /// 滁州景皓代理站点后台的Host
    /// </summary>
    public static string JingHaoBgHost;

    /// <summary>
    /// 本站点后台的Host
    /// </summary>
    public static string BgHost;

    /// <summary>
    /// 星唯驾训商户id
    /// </summary>
    public const string MarketStoreXwjx = "KS260511003";

    /// <summary>
    /// 测试账号手机
    /// </summary>
    public static List<string> TestPhones;

    /// <summary>
    /// 星唯驾训租户id
    /// </summary>
    public const long TenantIdXwjx = 788210657988677;

    /// <summary>
    /// 大象驾到资金系统HttpClient名称
    /// </summary>
    public const string DxjdFundsHttpClientName = "DxjdFundsClient";

    /// <summary>
    /// 大象驾到计时平台HttpClient名称
    /// </summary>
    public const string DxjdJiShiHttpClientName = "DxjdJiShiClient";

    /// <summary>
    /// 大象驾到APP的HttpClient名称
    /// </summary>
    public const string DxjdAppHttpClientName = "DxjdAppClient";
}