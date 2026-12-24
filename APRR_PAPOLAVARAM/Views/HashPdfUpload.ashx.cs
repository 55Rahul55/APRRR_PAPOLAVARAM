using System;
using System.Configuration;
using System.IO;
using System.Net;
using System.Web;
using System.Web.Script.Serialization;


namespace APRR_PAPOLAVARAM.Views
{
    /// <summary>
    /// Summary description for HashPdfUpload
    /// </summary>
    public class HashPdfUpload : IHttpHandler
    {

        public void ProcessRequest(HttpContext context)
        {
            string dt = DateTime.Now.ToString("dd-MM-yyyy");
            //Check if Request is to Upload the File.
            if (context.Request.Files.Count > 0)
            {
                //Fetch the Uploaded File.
                HttpPostedFile postedFile = context.Request.Files[0];
               
                //Set the Folder Path.
                string folderPath = ConfigurationManager.AppSettings["PdfInputPath"] ;
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }
                //Set the File Name.
                string fileName = Path.GetFileName(postedFile.FileName);
                string path = folderPath + "\\" + dt + '_' + fileName;
                //Save the File in Folder.
                postedFile.SaveAs(path);

                //Send File details in a JSON Response.
                string json = new JavaScriptSerializer().Serialize(
                    new
                    {
                        name = fileName
                    });
                context.Response.StatusCode = (int)HttpStatusCode.OK;
                context.Response.ContentType = "text/json";
                context.Response.Write(json);
                context.Response.End();
                
            }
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