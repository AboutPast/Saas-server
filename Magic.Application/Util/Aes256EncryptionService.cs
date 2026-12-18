using System.IO.Compression;
using System.Security.Cryptography;

namespace Magic.Application.Util
{
    public class Aes256GcmGzipEncryptionService
    {
        private readonly byte[] _key;

        public Aes256GcmGzipEncryptionService(string base64Key)
        {
            _key = Convert.FromBase64String(base64Key);

            if (_key.Length != 32)
                throw new ArgumentException("密钥必须是 32 字节 (256位)");
        }

        private const int IvLength = 12;
        private const int TagLength = 16;

        /* ======================
           GZIP 压缩
        ====================== */
        private byte[] Compress(byte[] data)
        {
            using var ms = new MemoryStream();
            using var gzip = new GZipStream(ms, CompressionLevel.Optimal);
            gzip.Write(data, 0, data.Length);
            gzip.Close();
            return ms.ToArray();
        }

        /* ======================
           GZIP 解压
        ====================== */
        private byte[] Decompress(byte[] data)
        {
            using var ms = new MemoryStream(data);
            using var gzip = new GZipStream(ms, CompressionMode.Decompress);
            using var output = new MemoryStream();
            gzip.CopyTo(output);
            return output.ToArray();
        }

        /* ======================
           加密：压缩 + AES-GCM
           输出格式：[IV][Ciphertext+Tag]
        ====================== */
        public byte[] CompressAndEncrypt(string json)
        {
            var jsonBytes = Encoding.UTF8.GetBytes(json);
            var compressed = Compress(jsonBytes);
            return Encrypt(compressed);
        }

        /* ======================
           解密：AES-GCM + 解压
        ====================== */
        public string DecryptAndUncompress(byte[] encryptedData)
        {
            var decrypted = Decrypt(encryptedData);
            var decompressed = Decompress(decrypted);
            return Encoding.UTF8.GetString(decompressed);
        }

        /* ======================
           加密：压缩 + AES-GCM
           输出格式：[IV][Ciphertext+Tag]
        ====================== */
        public byte[] Encrypt(byte[] bytes)
        {
            var iv = RandomNumberGenerator.GetBytes(IvLength);
            var tag = new byte[TagLength];
            var ciphertext = new byte[bytes.Length];

            using var aesGcm = new AesGcm(_key);

            // ⚠️ 关键点：C# 单独出 tag
            aesGcm.Encrypt(iv, bytes, ciphertext, tag);

            // 合并 ciphertext + tag（Java 风格）
            var cipherWithTag = new byte[ciphertext.Length + tag.Length];
            Buffer.BlockCopy(ciphertext, 0, cipherWithTag, 0, ciphertext.Length);
            Buffer.BlockCopy(tag, 0, cipherWithTag, ciphertext.Length, tag.Length);

            // 最终输出
            var result = new byte[IvLength + cipherWithTag.Length];
            Buffer.BlockCopy(iv, 0, result, 0, IvLength);
            Buffer.BlockCopy(cipherWithTag, 0, result, IvLength, cipherWithTag.Length);

            return result;
        }

        /* ======================
           加密：压缩 + AES-GCM
           输出格式：[IV][Ciphertext+Tag]
        ====================== */
        public byte[] Encrypt(string json)
        {
            var jsonBytes = Encoding.UTF8.GetBytes(json);
            return Encrypt(jsonBytes);
        }

        public byte[] Decrypt(byte[] encryptedData)
        {
            if (encryptedData.Length < IvLength + TagLength)
                throw new ArgumentException("数据长度非法");

            var iv = new byte[IvLength];
            Buffer.BlockCopy(encryptedData, 0, iv, 0, IvLength);

            var cipherWithTag = new byte[encryptedData.Length - IvLength];
            Buffer.BlockCopy(encryptedData, IvLength, cipherWithTag, 0, cipherWithTag.Length);

            var ciphertextLength = cipherWithTag.Length - TagLength;
            var ciphertext = new byte[ciphertextLength];
            var tag = new byte[TagLength];

            Buffer.BlockCopy(cipherWithTag, 0, ciphertext, 0, ciphertextLength);
            Buffer.BlockCopy(cipherWithTag, ciphertextLength, tag, 0, TagLength);

            var decrypted = new byte[ciphertextLength];

            using var aesGcm = new AesGcm(_key);
            aesGcm.Decrypt(iv, ciphertext, tag, decrypted);
            return decrypted;
        }
    }
}