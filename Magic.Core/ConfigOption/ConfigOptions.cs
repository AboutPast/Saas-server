using Furion.ConfigurableOptions;
using System.Collections.Generic;

namespace Magic.Core;

/// <summary>
/// 雪花Id配置
/// </summary>
public class SnowIdOptions : IConfigurableOptions
{
    /// <summary>
    /// 取值范围0~63,默认1
    /// </summary>
    public string WorkerId { get; set; } = "1";
}
/// <summary>
/// 第三方配置
/// </summary>
public class OAuthOptions : IConfigurableOptions
{
    /// <summary>
    ///微信
    /// </summary>
    public ThirdParty Wechat { get; set; }
}
/// <summary>
/// 上传文件
/// </summary>
public class UploadFileOptions : IConfigurableOptions
{
    ///// <summary>
    ///// 阿里云
    ///// </summary>
    //public FileDescription Aliyun { get; set; }
    ///// <summary>
    ///// 头像
    ///// </summary>
    //public FileDescription Avatar { get; set; }
    ///// <summary>
    ///// 学员头像
    ///// </summary>
    //public FileDescription StudentAvatar { get; set; }
    ///// <summary>
    ///// 商品
    ///// </summary>
    //public FileDescription Goods { get; set; }
    /// <summary>
    /// 文档
    /// </summary>
    public FileDescription Document { get; set; }
    ///// <summary>
    ///// 商店
    ///// </summary>
    //public FileDescription Shop { get; set; }
    ///// <summary>
    ///// 编辑器
    ///// </summary>
    //public FileDescription Editor { get; set; }
    /// <summary>
    /// 默认
    /// </summary>
    public FileDescription Default { get; set; }
    ///// <summary>
    ///// 反馈图片
    ///// </summary>
    //public FileDescription MiniProgramImage { get; set; }
    ///// <summary>
    ///// 投诉图片
    ///// </summary>
    //public FileDescription Complaint { get; set; }
}
/// <summary>
/// JWT配置
/// </summary>
public class JWTSettingsOptions : IConfigurableOptions
{
    /// <summary>
    /// 是否验证密钥
    /// </summary>
    public bool ValidateIssuerSigningKey { get; set; }
    /// <summary>
    /// 密钥
    /// </summary>
    public string IssuerSigningKey { get; set; }
    /// <summary>
    /// 是否验证签发方
    /// </summary>
    public bool ValidateIssuer { get; set; }
    /// <summary>
    /// 签发方
    /// </summary>
    public string ValidIssuer { get; set; }
    /// <summary>
    /// 是否验证签收方
    /// </summary>
    public bool ValidateAudience { get; set; }
    /// <summary>
    /// 签收方
    /// </summary>
    public string ValidAudience { get; set; }
    /// <summary>
    /// 是否验证过期时间
    /// </summary>
    public bool ValidateLifetime { get; set; }
    /// <summary>
    /// 过期时间
    /// </summary>
    public long ExpiredTime { get; set; }
    /// <summary>
    /// 过期时间容错值
    /// </summary>
    public long ClockSkew { get; set; }
}
///// <summary>
///// 数据库参数
///// </summary>
//public class DbConfig
//{
//    /// <summary>
//    /// 数据库编号
//    /// </summary>
//    public string DbNumber { get; set; }
//    /// <summary>
//    /// 数据库类型
//    /// </summary>
//    public string DbType { get; set; }
//    /// <summary>
//    /// 数据库连接字符串
//    /// </summary>

//    public string DbString { get; set; }
//}
/// <summary>
/// 文件参数
/// </summary>
public class FileDescription
{
    /// <summary>
    /// 路径
    /// </summary>
    public string path { get; set; }
    /// <summary>
    /// 大小
    /// </summary>
    public long maxSize { get; set; }
    /// <summary>
    /// 类型
    /// </summary>
    public string[] contentType { get; set; }
}
/// <summary>
/// 第三方参数
/// </summary>
public class ThirdParty
{
    /// <summary>
    /// id
    /// </summary>
    public string app_id { get; set; }
    /// <summary>
    /// key
    /// </summary>
    public string app_key { get; set; }
}
public class ExtendApi : IConfigurableOptions
{
    public ZHTAccess ZHTAccess { get; set; }
}
public class ZHTAccess
{
    public string apiurl { get; set; }
    public string appkey { get; set; }
    public string secret { get; set; }
}
