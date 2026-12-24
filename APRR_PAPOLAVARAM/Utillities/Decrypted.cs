using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;

namespace APRR_PAPOLAVARAM.Utillities
{
    public class Decrypted
    {
        //1024 bit string key for getting original string
        public static string DecryptIt(string toDecrypt)
        {
            string decrypted = string.Empty;
            try
            {
                byte[] data = Convert.FromBase64String(toDecrypt);
                byte[] rgbkey = ASCIIEncoding.ASCII.GetBytes("12345678");
                byte[] rgbIV = ASCIIEncoding.ASCII.GetBytes("87654321");

                //1024-bit decryption
                MemoryStream memoryStream = new MemoryStream(data.Length);
                DESCryptoServiceProvider desCryptoServiceProvider = new DESCryptoServiceProvider();
                ICryptoTransform x = desCryptoServiceProvider.CreateDecryptor(rgbkey, rgbIV);
                CryptoStream cryptoStream = new CryptoStream(memoryStream, x, CryptoStreamMode.Read);
                memoryStream.Write(data, 0, data.Length);
                memoryStream.Position = 0;
                decrypted = new StreamReader(cryptoStream).ReadToEnd();
                cryptoStream.Close();
                memoryStream.Dispose();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return decrypted;
        }
    }
}