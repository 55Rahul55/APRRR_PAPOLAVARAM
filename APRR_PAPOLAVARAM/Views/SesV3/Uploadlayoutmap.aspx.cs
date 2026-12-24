using BAL;
using DAL;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace APRR_PAPOLAVARAM.Views.SesV3
{
    public partial class Uploadlayoutmap : System.Web.UI.Page
    {
        sesDropdownBal obj = new sesDropdownBal();
        protected void Page_Load(object sender, EventArgs e)

        {
            {
                //pcomponent.Visible = false;
                try
                {
                    Page.MaintainScrollPositionOnPostBack = true;
                    if (Session["LoginUserName"] == null)
                    {
                        Response.Redirect("/APRRPACK/Views/Login.aspx");
                    }
                    else
                    {
                        if (!IsPostBack)
                        {
                            UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
                            string userId = "";
                            string habitationid = "";

                            if (portalUser != null)
                            {
                                userId = portalUser.UserID.ToString();
                                //  habitationid = portalUser.Habitation_ID.ToString();
                                //   hdnhabitationid.Value = habitationid;
                            }
                            Get_DistrictMaster();

                         
                        }
                    }
                }
                catch (Exception ex)
                {
                    ex.Message.ToString();
                    //throw ex;
                }
            }
        }


        public string savefile()
        {
            string dt = DateTime.Now.ToString("dd_MM_yyyy_hh_mm_ss_tt");
            string FinalSavePath = string.Empty;

            string pathsave = string.Empty;
            System.Web.UI.WebControls.FileUpload file = layoutfileupload;
          //  string AccessPath = "https://elarrm.ap.gov.in/APRRPAKDOCS/HHSDocuments";

            string path = ConfigurationManager.AppSettings["APRRPackagesDocs"] + "\\Layoutmaps\\";
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            //string[] filepaths = Directory.GetFiles(Server.MapPath("~/APRR_PAPOLAVARAMPackagesDocs/"));


            string fileName = string.Empty;
            if (file.FileName != "")
            {
                fileName = Path.GetFileNameWithoutExtension(file.FileName);
                String ret = Regex.Replace(txtcname.Text.Trim(), "[^A-Za-z0-9_. ]+", "");

                pathsave = path + "\\" + ret + "_" + dt + Path.GetExtension(file.FileName);
                file.SaveAs(pathsave);
               
            }
            return pathsave;
        }
        public void Get_DistrictMaster()
        {
            DataTable dtDistricts = new DataTable();
            try
            {

                dtDistricts = obj.Get_DistrictMaster();
                if (dtDistricts.Rows.Count > 0)
                {
                    ddldistricts.DataSource = dtDistricts;
                    ddldistricts.DataTextField = "DistName"; //RRComponentID	RRComponentName
                    ddldistricts.DataValueField = "DistID";
                    ddldistricts.DataBind();
                }
                ddldistricts.Items.Insert(0, new ListItem("---Select---", ""));

            }
            catch (Exception ex)
            {
                // throw ex;
                ex.Message.ToString();


            }
            //dt = obj.Get_RRComponent();
            //grdData1.DataSource = dt;
            //grdData1.DataBind();
        }
        protected void ddldistricts_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataTable dtMandals = new DataTable();
            try
            {

                dtMandals = obj.Get_MandalMaster(ddldistricts.SelectedValue.ToString());
                if (dtMandals.Rows.Count > 0)
                {
                    ddlmandal.DataSource = dtMandals;
                    ddlmandal.DataTextField = "MandalName";
                    ddlmandal.DataValueField = "MandalID";
                    ddlmandal.DataBind();
                }
                ddlmandal.Items.Insert(0, new ListItem("---Select---", ""));

            }
            catch (Exception ex)
            {
                throw ex;


            }
        }
        //Villages
        protected void ddlmandal_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataTable dtvillages = new DataTable();
            try
            {

                dtvillages = obj.Get_VillageMaster(ddldistricts.SelectedValue.ToString(), ddlmandal.SelectedValue.ToString());
                if (dtvillages.Rows.Count > 0)
                {

                    ddlhabitation.DataSource = dtvillages;
                    ddlhabitation.DataTextField = "VillageName";
                    ddlhabitation.DataValueField = "VillageID";
                    ddlhabitation.DataBind();
                }
                ddlhabitation.Items.Insert(0, new ListItem("---Select---", ""));

            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        protected void btnupload_Click(object sender, EventArgs e)
        {
            try
            {
                UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
                string coloyname = txtcname.Text;
                string dist = ddldistricts.SelectedValue.ToString();
                string mandal = ddlmandal.SelectedValue.ToString();
                string habitation = ddlhabitation.SelectedValue.ToString();
                string filepath = savefile();
                string userid = portalUser.UserID.ToString();
                if (layoutfileupload.HasFile)
                {
                   DataTable dt= obj.Insertlayoutmap(coloyname, dist, mandal, habitation, filepath, userid);
                    if (dt.Rows.Count>0)
                    {
                        if (dt.Rows[0][0].ToString()=="1")
                        {
                            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Saved!','Details Saved Successfully','success');", true);
                            clear();
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error!','Faile to Save Details','error');", true);
                            clear();
                        }
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error!','Please Upload Layout Map','error');", true);
                }
               
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        public void clear()
        {
            ddldistricts.ClearSelection();
            ddlmandal.Items.Clear();
            ddlhabitation.Items.Clear();
            layoutfileupload.Dispose();
            txtcname.Text = "";
        }

        protected void btnclear_Click(object sender, EventArgs e)
        {
            Response.Redirect(Request.RawUrl);
        }
    }
}