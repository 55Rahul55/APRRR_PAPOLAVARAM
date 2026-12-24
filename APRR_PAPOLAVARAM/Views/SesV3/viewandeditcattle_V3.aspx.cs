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
using System.Web.Script.Services;

namespace APRR_PAPOLAVARAM.Views.SesV3
{
    public partial class viewandeditcattle_V3 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["PortalUser"] == null)
            {
                Response.Redirect("/APRRPACK/Views/Login.aspx");
            }
            else
            {
                if (!IsPostBack)
                {
                    string HHSID = string.Empty;

                    if (Request.QueryString["?enc"] != "")
                    {
                        string encryptedqstring = Request.QueryString["?enc"].Replace(" ", "+");
                        string path = QStringEncDecrypt.Decrypt(encryptedqstring);


                        if (path.Contains("HHSID"))
                        // if (path.Contains("ROWID") && path.Contains("ProjectName") && path.Contains("PNID"))
                        {

                            string[] QueryStringparameters = path.Split(new char[] { '&' });
                            if (QueryStringparameters != null)
                            {
                                HHSID = QueryStringparameters[0].Split('=')[1].ToString().Trim();
                                Session["HHSID"] = HHSID;

                            }
                        }
                    }
                    BindCattle("99", HHSID);
                   
                }

            }




        }


        private void BindCattle(string Rowid, string hhsid)
        {
            sesDropdownBal obj = new sesDropdownBal();
            DataTable dt = obj.GetCattleDetails(Rowid, hhsid);
            try
            {
                if (dt.Rows.Count > 0)
                {
                    grdCattle.DataSource = dt;
                    grdCattle.DataBind();
                }
                else
                {

                    grdCattle.DataSource = null;
                    grdCattle.DataBind();
                }
            }
            catch (Exception ex)
            {

                ex.Message.ToString();
            }



        }
        //private void BindTrees(string Rowid)
        //{
        //    sesDropdownBal obj = new sesDropdownBal();
        //    DataTable dt = obj.GetTreesDetails(Rowid);
        //    try
        //    {
        //        if (dt.Rows.Count > 0)
        //        {
        //            grdtrees.DataSource = dt;
        //            grdtrees.DataBind();
        //        }
        //        else
        //        {
        //            grdtrees.DataSource = null;
        //            grdtrees.DataBind();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ex.Message.ToString();
        //    }
        //}

        [WebMethod]
        public static string UpdateCattleCount(CattleCountParams inputparamJSON)
        {
            string jsonResult = "";

            string hhsid = HttpContext.Current.Session["HHSID"].ToString();
            try
            {
                string Userid = string.Empty;

                //string RowId = 

                UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];




                JavaScriptSerializer js = new JavaScriptSerializer();
                string json = js.Serialize(inputparamJSON);
                CattleCountParams cattledetails = new System.Web.Script.Serialization.JavaScriptSerializer().Deserialize<CattleCountParams>(json);

                sesDropdownBal objbal = new sesDropdownBal();


                DataTable dt_cattledetailsupdate = new DataTable();
                if (portalUser != null)
                {
                    Userid = portalUser.UserID.ToString().Trim();
                    dt_cattledetailsupdate = objbal.UpdateCattleCount("99", cattledetails.CattleID, cattledetails.CattleCount, Userid, hhsid);
                    if (dt_cattledetailsupdate.Rows.Count > 0)
                    {

                        string msg = dt_cattledetailsupdate.Rows[0]["MSG"].ToString().Trim();
                        string ID = dt_cattledetailsupdate.Rows[0]["ID"].ToString().Trim();

                        jsonResult = JsonConvert.SerializeObject(ID);
                        jsonResult.Replace(@"\", string.Empty);

                    }

                }

            }
            catch (Exception ex)
            {
                jsonResult = JsonConvert.SerializeObject(ex.Message.ToString());
                jsonResult.Replace(@"\", string.Empty);
            }
            return jsonResult;
        }

        [WebMethod]
        public static string UpdateTreeCount(TreeCountParams inputparamJSON)
        {
            string rowid = HttpContext.Current.Session["RowID"].ToString();
            string hhsid = HttpContext.Current.Session["HHSID"].ToString();
            string jsonResult = "";
            try
            {
                string Userid = string.Empty;
                //string RowId = 
                UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
                JavaScriptSerializer js = new JavaScriptSerializer();
                string json = js.Serialize(inputparamJSON);
                TreeCountParams Treedetails = new System.Web.Script.Serialization.JavaScriptSerializer().Deserialize<TreeCountParams>(json);
                sesDropdownBal objbal = new sesDropdownBal();
                DataTable dt_Treedetailsupdate = new DataTable();
                if (portalUser != null)
                {
                    Userid = portalUser.UserID.ToString().Trim();
                    dt_Treedetailsupdate = objbal.UpdateTreeCount(rowid, Treedetails.TreeID, Treedetails.TreeCount, Userid);
                    if (dt_Treedetailsupdate.Rows.Count > 0)
                    {
                        string msg = dt_Treedetailsupdate.Rows[0]["MSG"].ToString().Trim();
                        string ID = dt_Treedetailsupdate.Rows[0]["ID"].ToString().Trim();
                        jsonResult = JsonConvert.SerializeObject(ID);
                        jsonResult.Replace(@"\", string.Empty);
                    }
                }
            }
            catch (Exception ex)
            {
                jsonResult = JsonConvert.SerializeObject(ex.Message.ToString());
                jsonResult.Replace(@"\", string.Empty);
            }
            return jsonResult;
        }

        protected void btnback_Click(object sender, EventArgs e)
        {
            string hhsid = Session["HHSID"].ToString();

            //string sesprojectname = hhpname.Value;
            //string sespid = hhpid.Value;
            //Response.Redirect("~/Views/SesV2/HHSfamilyConformation.aspx?" + QStringEncDecrypt.Encrypt("HHSID=" + HHSID + "&ProjectName=" + sesprojectname + "&PNID=" + sespid));
            Response.Redirect("~/Views/SesV3/HHSfamilyConformation_V3.aspx?" + QStringEncDecrypt.Encrypt("HHSID=" + hhsid));
            //string Url = "~/Views/ViewSESSurveyData.aspx";
            //Response.Redirect(Url, true);
        }

    }
}