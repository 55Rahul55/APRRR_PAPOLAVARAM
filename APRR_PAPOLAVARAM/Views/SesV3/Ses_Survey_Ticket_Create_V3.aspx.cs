using APRR_PAPOLAVARAM.Utillities;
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
    public partial class Ses_Survey_Ticket_Create_V3 : System.Web.UI.Page
    {

        string createdby = "";
        UsersBAL objbal = new UsersBAL();

        protected void Page_Load(object sender, EventArgs e)
        {
            UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];

            if (portalUser != null)
            {
                createdby = portalUser.UserID.ToString();

            }
            if (!IsPostBack)
            {
                BindIssueCategory();
            }
        }


        public void BindIssueCategory()
        {
            try
            {
                DataTable dtIssueCategory = new DataTable();
                dtIssueCategory = objbal.Get_Issue_Category();
                if (dtIssueCategory.Rows.Count > 0)
                {
                    ddlissuecategory.DataSource = dtIssueCategory;
                    ddlissuecategory.DataTextField = "Issue_CategoryName"; //SachivalayamID SachivalayamName
                    ddlissuecategory.DataValueField = "Issue_CategoryID";
                    ddlissuecategory.DataBind();
                }
                ddlissuecategory.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "00"));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public string savefile()
        {
            string dt = DateTime.Now.ToString("dd_MM_yyyy_hh_mm_ss_tt");
            string FinalSavePath = string.Empty;

            string pathsave = string.Empty;
            System.Web.UI.WebControls.FileUpload file = txtUploadDocument;
            string AccessPath = "https://elarrm.ap.gov.in/APRRPAKDOCS/HHSDocuments";

            string path = ConfigurationManager.AppSettings["APRRPackagesDocs"] + "\\Tickets\\";
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            //string[] filepaths = Directory.GetFiles(Server.MapPath("~/APRR_PAPOLAVARAMPackagesDocs/"));


            string fileName = string.Empty;
            if (file.FileName != "")
            {
                fileName = Path.GetFileNameWithoutExtension(file.FileName);
                //String ret = Regex.Replace(fileName.Trim(), "[^A-Za-z0-9_. ]+", "");

                pathsave = path + "\\" + createdby + "_" + dt + Path.GetExtension(file.FileName);
                file.SaveAs(pathsave);
                FinalSavePath = AccessPath + "/" + "Tickets" + "/" + createdby + "_" + dt + Path.GetExtension(file.FileName);
            }
            return FinalSavePath;
        }


        public void Get__Survey_Ticket_Details(string createdby)
        {
            try
            {
                UsersBAL objbal = new UsersBAL();
                DataTable dt = objbal.Get__Survey_Ticket_Details(createdby);
                SesSurveyTicketCreatedatagrid.DataSource = dt;
                SesSurveyTicketCreatedatagrid.DataBind();

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        protected void btnadd_Click1(object sender, EventArgs e)
        {
            try
            {
                UsersBAL balobj = new UsersBAL();
                string IssueCategory = ddlissuecategory.SelectedItem.Value;
                if (IssueCategory == "00")
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "EmptyIssueCategoryAlert", "Message('Error','Please Select Issue Category.','error');", true);
                    return;
                }
                //string number = txtnumber.Text;

                //if (string.IsNullOrEmpty(number))
                //{
                //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "EmptyNumberAlert", "Message('Error','Please Enter Mobile Number.','error');", true);
                //    return;
                //}


                //Regex regex = new Regex("^[6-9][0-9]+$");
                //if (!regex.IsMatch(number))
                //{
                //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "InvalidNumberAlert", "Message('Error','Please Enter Mobile No start with 6, 7, 8, 9.','error');", true);
                //    return;
                //}

                if (txtnumber.Text == "" || txtnumber.Text == null)
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error','Please Enter Phone Number','error');", true);
                    return;
                }
                else if (txtnumber.Text.Length != 10 || txtnumber.Text.StartsWith("0") || txtnumber.Text.StartsWith("1") || txtnumber.Text.StartsWith("2") || txtnumber.Text.StartsWith("3")
                    || txtnumber.Text.StartsWith("4") || txtnumber.Text.StartsWith("5"))
                {

                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error','Please Enter Valid Phone Number','error');", true);
                    txtnumber.Text = "";
                    return;
                }

                string Issue = txtIssuedescription.Text;
                if (string.IsNullOrEmpty(Issue))
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "EmptyNameAlert", "Message('Error','Please Enter Issue Description.','error');", true);
                    return;
                }

                string FinalSavePath = savefile();
                DataTable dtsurveyticketdetails = balobj.Insert_Survey_Ticket_Details(IssueCategory, txtnumber.Text, txtIssuedescription.Text, FinalSavePath, createdby);
                if (dtsurveyticketdetails.Rows.Count > 0)
                {
                    string ID = dtsurveyticketdetails.Rows[0]["ID"].ToString();
                    if (ID == "1")
                    {
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success','Data Submitted Successfully','success');", true);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Script", "Message('Error','Failed.','error');", true);

                    }
                }
                Get__Survey_Ticket_Details(createdby);

                Clear();

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void Clear()
        {
            txtIssuedescription.Text = "";
            txtnumber.Text = "";
        }

        protected void SesSurveyTicketCreatedatagrid_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName == "viewdet")
                {
                    //string url = "~/Views/SesV3/Cluster_Details_Report.aspx?" + QStringEncDecrypt.Encrypt("");
                    string url = e.CommandArgument.ToString();
                    GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
                    System.Web.UI.ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "openModal", "window.open('" + url + "' ,'_blank');", true);
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
        }

    }
}