using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Web;
namespace APRR_PAPOLAVARAM.Utillities
{
    public class LogException
    {
        public void Log(string Source, string ErrorCode, string Exc)
        {
            try
            {
                string Dirctry = ConfigurationManager.AppSettings["APRR_PAPOLAVARAMLOG"] + "/Logfiles";
                if (!Directory.Exists(Dirctry))
                    Directory.CreateDirectory(Dirctry);
                string logFile = Dirctry + "/Log_" + DateTime.Now.Month + "_" + DateTime.Now.Year + ".txt";
                StreamWriter sw = new StreamWriter(logFile, true);
                sw.WriteLine("********** {0} **********", DateTime.Now);
                sw.Write("\nERROR CODE: " + ErrorCode);
                sw.WriteLine("");
                sw.WriteLine("\nSOURCE: " + Source);
                sw.WriteLine("\nEXCEPTION: " + Exc);
                sw.WriteLine("\nException Logged in DB : " + Convert.ToString(false));
                sw.WriteLine("\n********** X **********");
                sw.WriteLine("\n");
                sw.Close();
            }
            catch (Exception ex)
            {

            }
        }
    }
}