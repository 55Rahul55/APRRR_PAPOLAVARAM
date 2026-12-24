using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.IO;
using System.Net;
using System.Reflection;
using System.Web.Script.Serialization;
using System.Net.Http;
using System.Net.Http.Headers;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Net.Security;
using System.Data.SqlClient;
using System.Threading;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Web.UI;
using System.Web;


namespace APRR_PAPOLAVARAM.Views.SesV2
{
    public partial class IntegrationTestonDocuments : System.Web.UI.Page
    {
        public int count = 0;
        public int succcount = 0;
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        private string GenerateRandomCode()
        {
            Random r = new Random();
            string s = "";
            for (int j = 0; j < 5; j++)
            {
                int i = r.Next(3);
                int ch;
                switch (i)
                {
                    case 1:
                        ch = r.Next(0, 9);
                        s = s + ch.ToString();
                        break;
                    case 2:
                        ch = r.Next(0, 9);
                        //ch = r.Next(65, 90);
                        s = s + ch.ToString();
                        //s = s + Convert.ToChar(ch).ToString();
                        break;
                    case 3:
                        ch = r.Next(0, 9);
                        //ch = r.Next(97, 122);
                        s = s + ch.ToString();
                        //s = s + Convert.ToChar(ch).ToString();
                        break;
                    default:
                        ch = r.Next(0, 9);
                        //ch = r.Next(97, 122);
                        s = s + ch.ToString();
                        //s = s + Convert.ToChar(ch).ToString();
                        break;
                }
                r.NextDouble();
                r.Next(1, 99999999);
            }
            return s;
        }
        //public string SaveImage(string base64string, string HHSID, string FamilymemberID, string DocumentID)
        //{

        //    string filepath = string.Empty;
        //    string AddPath = "https://uat-apcrda.aptonline.in:8443/APRR_PAPOLAVARAMPAKDOCS/HHSDocuments";
        //    byte[] imgbytes = Convert.FromBase64String(base64string);
        //    MemoryStream ms = new MemoryStream(imgbytes, 0, imgbytes.Length);
        //    ms.Write(imgbytes, 0, imgbytes.Length);
        //    Image img = Image.FormStream(ms, true);

        //    string path = ConfigurationManager.AppSettings["APRR_PAPOLAVARAMPackagesDocs"] + "\\" + HHSID + "\\" + FamilymemberID + "\\" + DocumentID + "\\";//+ id+".jpg"
        //    if (!Directory.Exists(path))
        //    {
        //        Directory.CreateDirectory(path);
        //    }
        //    // string[] filepaths = Directory.GetFiles(@"E:\APRR_PAPOLAVARAMPackagesDocs\" + HHSID + "\\" + FamilymemberID + "\\" + DocumentID);
        //    //int filecount = filepaths.Length + 1;
        //    string ran_num = GenerateRandomCode();
        //    img.Save(path + HHSID + "_" + FamilymemberID + "_" + DocumentID + "_" + ran_num + ".jpg");
        //    // filepath = path + HHSID + "_" + FamilymemberID + "_" + DocumentID + ".jpg";
        //    filepath = AddPath + "/" + HHSID + "/" + FamilymemberID + "/" + DocumentID + "/" + HHSID + "_" + FamilymemberID + "_" + DocumentID + "_" + ran_num + ".jpg";
        //    return filepath;

        //}



    }
}