using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace APRR_PAPOLAVARAM.Views
{
    /// <summary>
    /// Summary description for PdfHandler
    /// </summary>
    public class PdfHandler : IHttpHandler
    {

        public void ProcessRequest(HttpContext context)
        {

            byte[] bytes = null;
            string filepath = context.Request.QueryString["filepath"];
            // string prname = context.Request.QueryString["prname"];
            context.Response.ContentType = "application/pdf";
            //context.Response.AddHeader("Content-Disposition", "attachment;filename=Test.pdf");
            bytes = FileToByteArray(filepath);
            context.Response.BinaryWrite(bytes);
        }
        public byte[] FileToByteArray(string fileName)
        {
            byte[] fileContent = null;
            System.IO.FileStream fs = new System.IO.FileStream(fileName, System.IO.FileMode.Open, System.IO.FileAccess.Read);
            System.IO.BinaryReader binaryReader = new System.IO.BinaryReader(fs);
            long byteLength = new System.IO.FileInfo(fileName).Length;
            fileContent = binaryReader.ReadBytes((Int32)byteLength);
            fs.Close();
            fs.Dispose();
            binaryReader.Close();
            return fileContent;


        }

        public bool IsReusable
        {
            get
            {
                return false;
            }
        }
    }
}