using BAL;
using DAL;
using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using APRR_PAPOLAVARAM.Utillities;
using System.Configuration;
using System.IO;
using System.Text.RegularExpressions;
using System.Web.Services;
using Newtonsoft.Json;
using System.Web.Script.Serialization;

namespace APRR_PAPOLAVARAM.Views.SesV2
{
    /// <summary>
    /// Summary description for SESFileUpload
    /// </summary>
    public class SESFileUpload : IHttpHandler, System.Web.SessionState.IRequiresSessionState
    {

        public void ProcessRequest(HttpContext context)
        {
            string msg = string.Empty;

            try
            {
                if (context.Request.Files.Count > 0)
                {
                    string RowId = context.Session["RowID"].ToString();
                    string HHSID = context.Session["HHSID"].ToString();

                    UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
                    string Userid = portalUser.UserID.ToString().Trim();

                    string columnID = context.Request["ColumnID"].ToString();
                    

                    HttpFileCollection filecollection = context.Request.Files;
                    HttpPostedFile file = filecollection.Get(0);


                    string path = ConfigurationManager.AppSettings["APRRPackagesDocs"] + "\\"+ HHSID+ "\\" + RowId + "\\" + columnID;
                    string FinalSavePath = string.Empty;
                    string pathsave = string.Empty;
                    string AccessPath = "https://elarrm.ap.gov.in/APRRPAKDOCS/HHSDocuments";
                    //https://uat-apcrda.aptonline.in:8443/APRR_PAPOLAVARAMPAKDOCS/222/55/55.jpg  //rowID/AAdhar(column ID)/filename(columnID.jpg)



                    if (!Directory.Exists(path))
                    {
                        Directory.CreateDirectory(path);
                    }

                    //string[] filepaths = Directory.GetFiles(context.Server.MapPath("~/APRR_PAPOLAVARAMPackagesDocs/" + RowId + "/" + columnID));
                    //string[] filepaths = Directory.GetFiles(@"E:\APRRPackagesDocs\HHSDocuments\"+ HHSID+"\\" + RowId + "\\" + columnID);
                    string[] filepaths = Directory.GetFiles(path);
                    //@"E://APRR_PAPOLAVARAMPackages"
                    int filecount = filepaths.Length + 1;
                    string fileName = string.Empty;
                    if (file.FileName != "")
                    {
                        fileName = Path.GetFileNameWithoutExtension(file.FileName);
                        //String ret = Regex.Replace(fileName.Trim(), "[^A-Za-z0-9_. ]+", "");
                        String ret = columnID;
                        pathsave = path + "\\" + ret + "_" + filecount.ToString() + Path.GetExtension(file.FileName);
                        file.SaveAs(pathsave);
                        FinalSavePath = AccessPath + "/" + HHSID+ "/" + RowId + "/" + columnID + "/" + columnID + "_" + filecount.ToString() + Path.GetExtension(file.FileName);
                    }

                    sesDropdownBal objbal = new sesDropdownBal();

                    DataTable dt_sesdetailsupdate = new DataTable();
                    dt_sesdetailsupdate = objbal.updateSESdetails(RowId, columnID, FinalSavePath, Userid, HHSID);
                    if (dt_sesdetailsupdate.Rows.Count > 0)
                    {
                        msg = dt_sesdetailsupdate.Rows[0]["Msg"].ToString().Trim();
                    }
                }

                context.Response.ContentType = "text/plain";
                context.Response.Write(msg);
            }
            catch (Exception ex)
            {
                context.Response.ContentType = "text/plain";
                context.Response.Write(ex.Message.ToString());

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