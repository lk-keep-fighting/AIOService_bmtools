using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace AIOService.Utilities
{
  public class DESCryptoService
    {
        #region 加解密
        /// <summary>
        /// 加密
        /// </summary>
        /// <param name="MingWen"></param>
        /// <param name="KeyString">密钥</param>
        /// <returns></returns>
        public static string Encrypt(string MingWen, string KeyString)
        {
            byte[] bytes = Encoding.Default.GetBytes(MingWen);
            byte[] original = Encoding.Default.GetBytes(KeyString);
            TripleDESCryptoServiceProvider provider = new TripleDESCryptoServiceProvider();
            provider.Key = MakeMD5(original);
            provider.Mode = CipherMode.ECB;
            return Convert.ToBase64String(provider.CreateEncryptor().TransformFinalBlock(bytes, 0, bytes.Length));
        }

        /// <summary>
        /// 解密
        /// </summary>
        /// <param name="MiWen"></param>
        /// <param name="KeyString">密钥</param>
        /// <returns></returns>
        public static string Decrypt(string MiWen, string KeyString)
        {
            try
            {
                byte[] inputBuffer = Convert.FromBase64String(MiWen);
                byte[] bytes = Encoding.Default.GetBytes(KeyString);
                TripleDESCryptoServiceProvider provider = new TripleDESCryptoServiceProvider();
                provider.Key = MakeMD5(bytes);
                provider.Mode = CipherMode.ECB;
                return Encoding.Default.GetString(provider.CreateDecryptor().TransformFinalBlock(inputBuffer, 0, inputBuffer.Length));
            }
            catch (Exception ex)
            {
                return "error";
            }
        }
        private static byte[] MakeMD5(byte[] original)
        {
            byte[] buffer = new MD5CryptoServiceProvider().ComputeHash(original);
            return buffer;
        }
        #endregion
    }
}
