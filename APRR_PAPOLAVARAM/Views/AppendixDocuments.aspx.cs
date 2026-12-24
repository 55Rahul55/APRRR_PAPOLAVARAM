using APRR_PAPOLAVARAM.Utillities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace APRR_PAPOLAVARAM.Views
{
    public partial class AppendixDocuments : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                try
                {
                    if (Session["LoginUserName"] == null)
                    {
                        Response.Redirect("/APRR/Views/Login.aspx");
                    }
                    else
                    {
                        //  if (Request.QueryString["t"]!="" && Request.QueryString["t"]!=null)
                        //  {

                        //    //  string tid = Session["AppendixID"].ToString();// "122775808HID1292463";
                        //      string type = Request.QueryString["t"];
                        //      string tid = Decrypted.DecryptIt(type);
                        //      //string benid = "122775808HID1292463";
                        //      byte[] bytes = null;
                        //      string path = GeneratePdfs(tid);
                        //      if (File.Exists(path))
                        //      {
                        //          //bytes = FileToByteArray(path);
                        //          //DataSet ds = rbal.GetRequestsByid(tid);
                        //          //if (ds.Tables[0].Rows.Count > 0)
                        //          //{

                        //          //    //  bytes = (byte[])dtBenDetails.Rows[0]["PDFDOC"];
                        //          //    bytes = FileToByteArray(ds.Tables[0].Rows[0]["File_Path"].ToString());
                        //          //}

                        //          //Response.ContentType = "application/pdf";
                        //          //Response.AddHeader("Content-disposition", "inline");
                        //          //Response.BinaryWrite(bytes.ToArray());
                        //          iframe1.Attributes["src"] = ResolveUrl("PdfHandler.ashx?filepath=" + path);
                        //      }

                        //      //Response.WriteFile("Document.pdf");
                        //  }
                        //else  
                        if (Request.QueryString["?enc"] != "")
                        {
                            string encryptedqstring = Request.QueryString["?enc"].Replace(" ", "+");
                            string path = QStringEncDecrypt.Decrypt(encryptedqstring);
                            if (path.Contains("col"))
                            {
                                string[] QueryStringparameters = path.Split(new char[] { '&' });

                                if (QueryStringparameters != null)
                                {
                                    path = QueryStringparameters[0].Split('=')[1].ToString().Trim();

                                }

                                if (path != "")
                                {
                                    if (File.Exists(path))
                                    {
                                        iframe1.Attributes["src"] = ResolveUrl("PdfHandler.ashx?filepath=" + path);
                                    }
                                }


                            }
                            else if (path.Contains("CRR"))
                            {
                                string tid = "";
                                string[] QueryStringparameters = path.Split(new char[] { '&' });
                                if (QueryStringparameters != null)
                                {
                                    tid = QueryStringparameters[0].Split('=')[1].ToString().Trim();

                                }
                              
                            }

                        }

                    }

                }
                catch (Exception)
                {

                    throw;
                }
            }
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
            //string[] stringParts = fileName.Split(new char[] { '.' });
            //string strType = stringParts[1];
            //Response.Clear();
            //Response.ClearContent();
            //Response.ClearHeaders();
            //Response.AddHeader("content-disposition", "attachment; filename=test.pdf");
            ////Set the content type as file extension type  
            //Response.ContentType = strType;
            ////Write the file content  
            //this.Response.BinaryWrite(fileContent);
            //this.Response.End();

            //string base64String = Convert.ToBase64String(fileContent, 0, fileContent.Length);
            //var pdfUrl = "data:application/pdf;base64," + base64String;
            //if1.Attributes.Add("src", pdfUrl);

        }

     
    }
}