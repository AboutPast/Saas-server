using System.Text.Json.Serialization;

namespace Magic.Core;

/// <summary>
/// AccessToken参数
/// </summary>
public class TokenModel
{
    /// <summary>
    /// AccessToken
    /// </summary>
    [JsonPropertyName("access_token")]
    public string AccessToken { get; set; }
    /// <summary>
    /// AccessToken 过期时间
    /// </summary>
    [JsonPropertyName("expires_in")]
    public dynamic ExpiresIn { get; set; }
}

//public static class AccessTokenModelModelExtensions
//{
//    /// <summary>
//    /// 获取的Token是否包含错误
//    /// </summary>
//    /// <param name="accessTokenModel"></param>
//    /// <returns></returns>
//    public static bool HasError(this TokenModel accessTokenModel)
//    {
//        return accessTokenModel == null ||
//               string.IsNullOrEmpty(accessTokenModel.AccessToken);
//    }
//}
public class Code2SessionModel
{
    /// <summary>
    /// 会话密钥
    /// </summary>
    [JsonPropertyName("session_key")]
    public string SessionKey { get; set; }
    /// <summary>
    /// 用户在开放平台的唯一标识符
    /// </summary>
    [JsonPropertyName("unionid")]
    public string Unionid { get; set; }
    /// <summary>
    /// 错误信息
    /// </summary>
    [JsonPropertyName("errmsg")]
    public string Errmsg { get; set; }
    /// <summary>
    /// 用户唯一标识
    /// </summary>
    [JsonPropertyName("openid")]
    public string OpenId { get; set; }
    /// <summary>
    /// 错误码
    /// </summary>
        [JsonPropertyName("errcode")]
    public int Errcode { get; set; }
}
//public static class Code2SessionModelModelExtensions
//{
//    /// <summary>
//    /// 获取的Token是否包含错误
//    /// </summary>
//    /// <param name="code2SessionModel"></param>
//    /// <returns></returns>
//    public static bool HasError(this Code2SessionModel code2SessionModel)
//    {
//        return code2SessionModel == null ||
//               string.IsNullOrEmpty(code2SessionModel.SessionKey)||
//               string.IsNullOrEmpty(code2SessionModel.Errmsg);
//    }
//}
public class Phone
{
    /// <summary>
    ///错误码
    /// </summary>
    [JsonPropertyName("errcode")]
    public int Errcode { get; set; }
    /// <summary>
    /// 错误的详细描述
    /// </summary>
    [JsonPropertyName("errmsg")]
    public string Errmsg { get; set; }
    /// <summary>
    /// 用户手机号信息
    /// </summary>
    [JsonPropertyName("phone_info")]
    public PhoneInfo PhoneInfo { get; set; }
}
public class PhoneInfo
{
    [JsonPropertyName("phoneNumber")]
    public string PhoneNumber {get; set; }
    [JsonPropertyName("purePhoneNumber")]
    public string PurePhoneNumber { get; set; }
    [JsonPropertyName("countryCode")]
    public string CountryCode { get; set; }
    [JsonPropertyName("watermark")]
    public Watermark Watermark { get; set; }
}
public class Watermark
{
    [JsonPropertyName("timestamp")]
    public int Timestamp { get; set; }
    [JsonPropertyName("appid")]
    public string Appid { get; set; }
}