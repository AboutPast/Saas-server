using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Net.Http;
using System.Security.Cryptography;

namespace Magic.Application.Plugins.Dxjd
{
    /// <summary>
    /// 大象驾到sign生成方法
    /// </summary>
    public static class DxjdSignUtil
    {
        private const string Chars = "0123456789abcdef";

        /// <summary>
        /// 生成请求头
        /// </summary>
        public static void GenerateDxjdHeaders(this HttpClient httpClient, object body, string accessKeyId)
        {
            var headers = new Dictionary<string, string>
            {
                { "accessKeyId", accessKeyId },
                { "nonce", Guid.NewGuid().ToString("N") },
                { "signType", "202" },
                { "timestamp", DateTimeOffset.UtcNow.ToUnixTimeMilliseconds().ToString() },
                { "version", "v1.0" }
            };
            var sign = GenerateSign(headers, body);
            headers.Add("sign", sign);

            foreach (var header in headers)
            {
                httpClient.DefaultRequestHeaders.TryAddWithoutValidation(header.Key, header.Value);
            }
        }

        /// <summary>
        /// 生成sign
        /// </summary>
        /// <param name="header"></param>
        /// <param name="body"></param>
        /// <returns></returns>
        public static string GenerateSign(Dictionary<string, string> header, object body)
        {
            // 1. body -> dictionary
            var map = JsonConvert.DeserializeObject<Dictionary<string, object>>(
                JsonConvert.SerializeObject(body)
            );

            // 2. 过滤 null
            foreach (var key in map.Keys.ToList())
            {
                if (map[key] == null)
                {
                    map.Remove(key);
                    continue;
                }

                if (map[key] is JObject || map[key] is JArray)
                {
                    map[key] = "object";
                }
            }

            foreach (var item in header)
            {
                map.Add(item.Key, item.Value);
            }

            // 5. key 排序（忽略大小写）
            var sortedKeys = map.Keys
                .OrderBy(k => k, StringComparer.OrdinalIgnoreCase)
                .ToArray();

            // 6. 拼接 source
            var builder = new StringBuilder();
            for (int i = 0; i < sortedKeys.Length; i++)
            {
                var key = sortedKeys[i];
                builder.Append(",");
                builder.Append(key);
                builder.Append("=");
                builder.Append(map[key].ToString());
            }

            var source = builder.ToString().Substring(1);
            //var logger = App.GetRequiredService<ILogger<IOrderService>>();
            //logger.LogDebug(source);

            // 7. 计算 sign
            using var hash = SHA1.Create();
            var bytes = Encoding.UTF8.GetBytes(source);
            var hashBytes = hash.ComputeHash(bytes);
            return ConvertToHex(hashBytes);
        }

        private static string ConvertToHex(ReadOnlySpan<byte> bytes)
        {
            var result = new char[bytes.Length * 2];

            for (int i = 0; i < bytes.Length; i++)
            {
                var j = i * 2;
                result[j] = Chars[bytes[i] >> 4];
                result[j + 1] = Chars[bytes[i] & 0xF];
            }

            return new string(result);
        }
    }
}