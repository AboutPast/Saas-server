using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Magic.Core.Service.OAuth.Dto
{
    public class SysOauthServiceInput
    {
        public string Openid { get; set; }
        public string Unionid { get; set; }
        public int UserType { get; set; }
        public long? UserId { get; set; }
        public bool IsGetPhone { get; set; }
    }
    public class GetOpenidInput
    {
        public string Code { get; set; }
    }

    public class GetOpenidOutput
    {
        public string Openid { get; set; }
        public bool IsGetPhone { get; set; }
    }
    public class PhoneInput
    {

        #region 用Code换电话
        /// <summary>
        /// 电话的code
        /// </summary>
        public string Code { get; set; }
        #endregion

        /// <summary>
        /// OpenId
        /// </summary>
        public string OpenId { get; set; }

        #region 解密参数
        public string EncryptedDataStr { get; set; }
        public string Iv { get; set; }
        #endregion
    }
    public class Code2SessionModel1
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

    public class WechatLoginInput
    {
        /// <summary>
        /// OpenId
        /// </summary>
        public string OpenId { get; set; }
    }

    public class WechatLoginOutput
    {
        public int UserType { get; set; }
        public long? UserId { get; set; }
        public string Phone { get; set; }
    }
}
