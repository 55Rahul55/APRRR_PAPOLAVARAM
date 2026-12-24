using BAL;
using DAL;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace APRR_PAPOLAVARAM.Views.SesV3
{
    public partial class TAH_FamilyMembers_FileUploads : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];

                if (!IsPostBack)
                {
                    string clusterid = string.Empty;
                    if (portalUser != null)
                    {
                        clusterid = "10491263002";//portalUser.Cluster_ID;
                        GetHouseHoldId(portalUser.Habitation_ID);
                    }
                    else
                    {
                        Response.Redirect("/APRRPACK/Views/Login.aspx");
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        #region Data bind Methods

        public void GetHouseHoldId(string habitationID)
        {
            try
            {
                UsersBAL objbal = new UsersBAL();
                DataTable dt = objbal.Get_HouseHoldID_Cluster(habitationID);
                if (dt != null && dt.Rows.Count > 0)
                {
                    ddlHHSIDList.DataSource = dt;
                    ddlHHSIDList.DataValueField = "HOUSEHOLD_ID";
                    ddlHHSIDList.DataTextField = "HouseholdHeadName";
                    ddlHHSIDList.DataBind();
                    ddlHHSIDList.Items.Insert(0, new ListItem("Select", "0"));
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        #endregion

        protected void ddlHHSIDList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
                UsersBAL objbal = new UsersBAL();
                DataTable dt = objbal.Get_HouseHoldID_Members(portalUser.Habitation_ID, ddlHHSIDList.SelectedItem.Value);
                if (dt != null && dt.Rows.Count > 0)
                {
                    ddlMembersList.DataSource = dt;
                    ddlMembersList.DataValueField = "FamilyMemberID";
                    ddlMembersList.DataTextField = "NameandDetails";
                    ddlMembersList.DataBind();
                    ddlMembersList.Items.Insert(0, new ListItem("Select", "0"));
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void btnget_Click(object sender, EventArgs e)
        {
            try
            {
                UsersBAL objbal = new UsersBAL();
                DataSet dt = objbal.Get_HouseHoldID_Members_Documents(ddlHHSIDList.SelectedItem.Value, ddlMembersList.SelectedItem.Value);
                if (dt != null && dt.Tables.Count > 0)
                {
                    if (dt.Tables[1] != null && dt.Tables[1].Rows.Count > 0)
                    {
                        hdnRowID.Value = dt.Tables[0].Rows[0]["ROWID"].ToString().Trim();
                    }

                    //ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('success','DATA Retrived','alert');", true);
                    gdvDocuments.DataSource = dt.Tables[1];
                    gdvDocuments.DataBind();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void gdvDocuments_PreRender(object sender, EventArgs e)
        {
            try
            {
                if (gdvDocuments.Rows.Count > 0)
                {
                    gdvDocuments.UseAccessibleHeader = true;
                    gdvDocuments.HeaderRow.TableSection = TableRowSection.TableHeader;
                    gdvDocuments.FooterRow.TableSection = TableRowSection.TableFooter;

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void gdvDocuments_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                UsersBAL objBal = new UsersBAL();
                int rowindex = Convert.ToInt32(e.CommandArgument);
                string createdtime = string.Empty;
                GridViewRow gRow = gdvDocuments.Rows[rowindex];
                if (e.CommandName == "Upload")
                {
                    HiddenField ColumnID = (HiddenField)gRow.FindControl("hdnColumnID");
                    FileUpload docUpload = (FileUpload)gRow.FindControl("fuDocumentFile");
                    Label createddatetime = (Label)gRow.FindControl("lblCreatedDate");
                    if (createddatetime != null && DateTime.TryParse(createddatetime.Text, out DateTime createdtimevalue))
                    {
                        createdtime = createdtimevalue.ToString("hh:mm:ss").Replace(":", "_");
                    }

                    UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];

                    string hhsid = ddlHHSIDList.SelectedItem.Value;

                    string FinalSavePath = string.Empty;
                    if (docUpload.HasFile)
                    {
                        string fileextension = Path.GetExtension(docUpload.FileName);
                        long filesize = docUpload.PostedFile.ContentLength;
                        if (fileextension.ToLower() != ".pdf")
                        {
                            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error','Please Upload PDF File','error');", true);
                            return;
                        }
                        if (filesize > (3 * 1024 * 1024))
                        {
                            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error','Supporting File Size Should be Less Than or Equal to 3MB','error');", true);
                            return;
                        }
                        try
                        {
                            //string path = ConfigurationManager.AppSettings["APRRPackagesDocs"] + "\\" + hhsid + "\\HHS_PendingDocs";
                            string path = ConfigurationManager.AppSettings["APRRPackagesDocs"] + "\\" + hhsid + "\\" + hdnRowID.Value + "\\" + ColumnID.Value;
                            string pathsave = string.Empty;
                            string AccessPath = "https://elarrm.ap.gov.in/APRRPAKDOCS/HHSDocuments";
                            //https://uat-apcrda.aptonline.in:8443/APRR_PAPOLAVARAMPAKDOCS/222/55/55.jpg  //rowID/AAdhar(column ID)/filename(columnID.jpg)
                            if (!Directory.Exists(path))
                            {
                                Directory.CreateDirectory(path);
                            }
                            string[] filepaths = Directory.GetFiles(path);
                            //@"E://APRR_PAPOLAVARAMPackages"
                            int filecount = filepaths.Length + 1;
                            string fileName = string.Empty;
                            if (docUpload.FileName != "")
                            {
                                fileName = Path.GetFileNameWithoutExtension(docUpload.FileName);
                                //String ret = Regex.Replace(fileName.Trim(), "[^A-Za-z0-9_. ]+", "");
                                string ret = ColumnID.Value;
                                pathsave = path + "\\" + ret + "_" + createdtime + Path.GetExtension(docUpload.FileName);
                                docUpload.SaveAs(pathsave);
                                //FinalSavePath = AccessPath + "/" + hhsid + "/" + "HHS_PendingDocs/" + "HHS_PendingDocs" + "_" + filecount.ToString() + Path.GetExtension(docUpload.FileName);
                                FinalSavePath = AccessPath + "/" + hhsid + "/" + hdnRowID.Value + "/" + ColumnID.Value + "/" + ColumnID.Value + "_" + createdtime + Path.GetExtension(docUpload.FileName);

                                // Need to write the code for the saving the link in the db
                                sesDropdownBal objbal = new sesDropdownBal();

                                DataTable dt_sesdetailsupdate = new DataTable();
                                dt_sesdetailsupdate = objbal.updateSESdetails(hdnRowID.Value, ColumnID.Value, FinalSavePath, portalUser.UserID, hhsid);
                                if (dt_sesdetailsupdate.Rows.Count > 0)
                                {
                                    int res = Convert.ToInt32(dt_sesdetailsupdate.Rows[0]["ID"].ToString().Trim());
                                    if (res > 0)
                                    {
                                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success','File Uploaded Successfully','success');", true);
                                    }
                                    else
                                    {
                                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error','Error Occured while Processing Request','error');", true);
                                    }
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            throw ex;
                        }
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error','Please Upload the Supporting File','error');", true);
                        return;
                    }

                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        protected void gdvDocuments_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                LinkButton viewfile = (LinkButton)e.Row.FindControl("filepathlink");
                Label lblText = (Label)e.Row.FindControl("lblFilePath");
                Button btnUpload = (Button)e.Row.FindControl("btnUpload");
                string filepath = DataBinder.Eval(e.Row.DataItem, "FilePath") as string;
                if (filepath != null && filepath != string.Empty)
                {
                    viewfile.Visible = true;
                    lblText.Visible = false;
                    //btnUpload.Enabled = false;
                }
                else
                {
                    viewfile.Visible = false;
                    lblText.Visible = true;
                    //btnUpload.Enabled = true;
                }
            }
        }

        protected void btnreport_Click(object sender, EventArgs e)
        {
            string Url = "~/Views/SesV3/Ses_HHS_Pending_Docs_Report.aspx";
            Response.Redirect(Url, true);
        }
    }
}