using BAL;
using DAL;
using System;
using System.Configuration;
using System.Data;
using System.IO;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace APRR_PAPOLAVARAM.Views.SesV3
{
    public partial class UploadRandRSchemes : System.Web.UI.Page
    {
        sesDropdownBal obj = new sesDropdownBal();
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                string ProjectID = "";
                string distid = "", mandalid = "", villageid = "";

                Page.MaintainScrollPositionOnPostBack = true;
                if (Session["LoginUserName"] == null)
                {
                    Response.Redirect("/APRR/Views/Login.aspx");
                }
                else
                {
                    if (!IsPostBack)
                    {
                        UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
                        if (portalUser != null)
                        {
                            ProjectID = portalUser.ProjectID.ToString();
                            distid = portalUser.District_ID.ToString();
                            mandalid = portalUser.Mandal_ID.ToString();
                            villageid = portalUser.Village_ID.ToString();
                        }
                        hdnuserid.Value = portalUser.UserID.ToString();
                        BindDistrcts();
                    }
                    Get_randrSchemes_Details();

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        protected void ddldistricts_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataTable dtMandals = new DataTable();
            try
            {

                dtMandals = obj.Get_MandalMaster(ddlDistict.SelectedValue.ToString());
                if (dtMandals.Rows.Count > 0)
                {
                    ddlMandal.DataSource = dtMandals;
                    ddlMandal.DataTextField = "MandalName";
                    ddlMandal.DataValueField = "MandalID";
                    ddlMandal.DataBind();
                }
                ddlMandal.Items.Insert(0, new ListItem("---Select---", "00"));

            }
            catch (Exception ex)
            {
                throw ex;


            }
        }

        public void BindDistrcts()
        {
            DataTable dt = new DataTable();
            try
            {
                dt = obj.Get_DistrictMaster();
                if (dt.Rows.Count > 0)
                {
                    ddlDistict.DataSource = dt;
                    ddlDistict.DataTextField = "DistName";
                    ddlDistict.DataValueField = "DistID";
                    ddlDistict.DataBind();

                }
                ddlDistict.Items.Insert(0, new ListItem("---Select---", "00"));

            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        protected void btnDetails_Click(object sender, EventArgs e)
        {
            string uploadflist = "", habitation = "", Distict = "", ProjectName = "", Mandal = "", CreatedBy = "", Subject = "";

            try
            {
                   habitation = ddlHabitation.SelectedValue;
                     Distict = ddlDistict.SelectedValue;
                    Mandal = ddlMandal.SelectedValue;
                ProjectName = txtProjectName.Text;
                  CreatedBy = hdnuserid.Value;
                Subject = txtSubject.Text;

                if (Upload_FilePath.HasFile)
                {
                    uploadflist = SaveFile("UploadRandRScheme", habitation, Upload_FilePath);
                }
                else
                {
                    uploadflist = "";
                }

                UsersBAL usersBAL = new UsersBAL();
                DataTable dt = usersBAL.uploadSchemesDetails(habitation, Distict, Mandal, ProjectName, uploadflist, CreatedBy, Subject);
                if (dt.Rows.Count > 0)
                {
                    if (dt.Rows[0]["ID"].ToString() == "1")
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "Message('Success !','R&R Scheme Submitted Successfully','success');", true);

                        ClearFields();
                        Get_randrSchemes_Details();

                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error !','Insertion Failed!','error');", true);
                    }

                }
                else
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error !','Insertion Faild!','error');", true);
                }
            }
            catch (Exception ex)
            {
                throw ex;

            }
        }

        public string SaveFile(string filetype, string habitation, FileUpload file)
        {
            try
            {

                string path = ConfigurationManager.AppSettings["APRRPackagesLMDPR"] + "\\" + "RandRSchemesUploads" + "\\" + habitation + "/" + filetype;
                string FinalSavePath = string.Empty;
                string pathsave = string.Empty;
                string AccessPath = "https://elarrm.ap.gov.in/APRRPAKDOCS/";
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }

                string timestp = DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss");

                string fileName = string.Empty;
                if (file.FileName != "")
                {
                    fileName = Path.GetFileNameWithoutExtension(file.FileName);
                    fileName = Regex.Replace(fileName.Trim(), "[^A-Za-z0-9_. ]+", "");
                    String ret = habitation;
                    pathsave = path + "\\" + fileName + timestp + Path.GetExtension(file.FileName);
                    file.SaveAs(pathsave);
                    FinalSavePath = AccessPath + "/" + "RandRSchemesUploads" + "/" + habitation + "/" + filetype + "/" + fileName + timestp + Path.GetExtension(file.FileName);
                }

                return FinalSavePath;
            }
            catch (Exception)
            {

                return "";
            }
        }

        public void Get_randrSchemes_Details()
        {
            try
            {
                UsersBAL objbal = new UsersBAL();
                DataTable dt = objbal.uploadGetSchemesDetails(hdnuserid.Value);
                randrgrid.DataSource = dt;
                randrgrid.DataBind();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void ddlMandal_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataTable dthab = new DataTable();
            try
            {
                ddlHabitation.Items.Clear();
                dthab = obj.Get_HabitationMaster(ddlDistict.SelectedValue.ToString(), ddlMandal.SelectedValue.ToString());
                if (dthab.Rows.Count > 0)
                {

                    ddlHabitation.DataSource = dthab;
                    ddlHabitation.DataTextField = "HABITATION_NAME";
                    ddlHabitation.DataValueField = "HABITATION_ID";
                    ddlHabitation.DataBind();
                }
                ddlHabitation.Items.Insert(0, new ListItem("---Select---", "00"));

            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        protected void randrgrid_PreRender(object sender, EventArgs e)
        {
            if (randrgrid.Rows.Count > 0)
            {
                randrgrid.UseAccessibleHeader = true;
                randrgrid.HeaderRow.TableSection = TableRowSection.TableHeader;


            }
        }

        protected void randrgrid_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "DeleteRow")
            {
                GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);

                string rowid = (row.FindControl("hdnrowid") as HiddenField).Value;

                int RowID = Convert.ToInt32(rowid);

                UsersBAL objbal = new UsersBAL();

                bool deleted = objbal.DeleteProject(RowID);

                if (deleted)
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success !','Record deleted successfully','success');", true);
                    BindGrid();
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error !','Failed to delete the record','error');", true);
                }


            }
        }

        private void BindGrid()
        {
            UsersBAL objbal = new UsersBAL();
            randrgrid.DataSource = objbal.uploadGetSchemesDetails(hdnuserid.Value);
            randrgrid.DataBind();
        }

        private void ClearFields()
        {
            txtSubject.Text = string.Empty;
            ddlDistict.SelectedValue = "00";
            ddlMandal.SelectedValue = "00";
            ddlHabitation.SelectedValue = "00";
        }

    }
}


