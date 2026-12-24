using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;

namespace APRR_PAPOLAVARAM.Utillities
{
    public class Encrypted
    {
        //1024 bit Encryption method for getting encrypted string
        public static string EncyptIt(string encryptData)
        {
            try
            {
                byte[] data = ASCIIEncoding.ASCII.GetBytes(encryptData);
                byte[] rgbkey = ASCIIEncoding.ASCII.GetBytes("12345678");
                byte[] rgbIV = ASCIIEncoding.ASCII.GetBytes("87654321");

                //1024-bit encryption
                MemoryStream memoryStream = new MemoryStream(1024);
                DESCryptoServiceProvider desCryptoServiceProvider = new DESCryptoServiceProvider();
                CryptoStream cryptoStream = new CryptoStream(memoryStream, desCryptoServiceProvider.CreateEncryptor(rgbkey, rgbIV), CryptoStreamMode.Write);
                cryptoStream.Write(data, 0, data.Length);
                cryptoStream.FlushFinalBlock();
                byte[] result = new byte[(int)memoryStream.Length];
                memoryStream.Position = 0;
                memoryStream.Read(result, 0, result.Length);
                cryptoStream.Close();
                memoryStream.Dispose();
                return Convert.ToBase64String(result);
            }
            catch (Exception ex)
            {
                return null;
            }
        }
    }
}