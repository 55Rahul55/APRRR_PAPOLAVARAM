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
    public partial class PA_Browndatadashboardhabitationwise : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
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

                        if (portalUser != null)
                        {
                            hfname.Value = portalUser.UserName.ToString();
                            hfdesignation.Value = portalUser.Designation.ToString();
                            hfuserid.Value = portalUser.UserID.ToString();
                            hfrole.Value = portalUser.RoleID.ToString();

                            hdnvillage.Value = portalUser.Village_ID.ToString();

                            if (Request.QueryString["?enc"] != "")
                            {
                                //string clusterid = string.Empty;
                                //string userid = string.Empty;

                                string encryptedqstring = Request.QueryString["?enc"].Replace(" ", "+");
                                string path = QStringEncDecrypt.Decrypt(encryptedqstring);


                                if (path.Contains("HHSNAME") && path.Contains("distname") && path.Contains("mandal"))
                                {

                                    string[] QueryStringparameters = path.Split(new char[] { '&' });
                                    if (QueryStringparameters != null)
                                    {
                                        txtHabitation.Text = QueryStringparameters[0].Split('=')[1].ToString().Trim();
                                        hdnhabitation.Value = QueryStringparameters[0].Split('=')[1].ToString().Trim();
                                        string DistrictId = QueryStringparameters[1].Split('=')[1].ToString().Trim();
                                        string MandalId = QueryStringparameters[2].Split('=')[1].ToString().Trim();
                                        BindDistrcts();
                                        ddlDistrictName.Items.FindByText(DistrictId).Selected = true;
                                        Bindmandals();
                                        ddlMandal.Items.FindByText(MandalId).Selected = true;
                                        Bindtoken();
                                        Bindgrid();

                                    }

                                }
                            }
                            
                        }

                    }
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }


        public void BindDocsGridView()
        {
            try
            {
                DataTable dtBG = ViewState["Docs"] as DataTable;
                gvDocs.DataSource = dtBG;
                gvDocs.DataBind();

                hfDocsCount.Value = (dtBG != null) ? dtBG.Rows.Count.ToString() : "0";
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void DeleteDocDetails(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = ViewState["Docs"] as DataTable;
                LinkButton lnk = (LinkButton)sender;
                GridViewRow gvr = (GridViewRow)lnk.NamingContainer;
                int index = gvr.RowIndex;

                if (dt != null && index >= 0 && index < dt.Rows.Count)
                {
                    dt.Rows.RemoveAt(index);
                    dt.AcceptChanges();
                    ViewState["Docs"] = dt;
                    BindDocsGridView();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public void Bindtoken()
        {
            SignBAL sbal = new SignBAL();
            UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];

            if (portalUser.Sign_Flag == "Y")
            {
                hfSignEnable.Value = "Y";
            }
            else
            {
                hfSignEnable.Value = "N";
            }
            //  hfSignEnable.Value = ConfigurationManager.AppSettings["SignEnable"].ToString();
            DataTable dt = sbal.ValidateSign(hfuserid.Value, "");
            if (dt.Rows.Count > 0)
            {
                hdntokentype.Value = dt.Rows[0]["TokenType"].ToString();
            }
            else
            {
                hdntokentype.Value = "";
            }
        }
        public void BindDistrcts()
        {
            sesDropdownBal obj = new sesDropdownBal();
            DataTable dt = new DataTable();
            try
            {
                dt = obj.Get_DistrictMaster();
                if (dt.Rows.Count > 0)
                {
                    ddlDistrictName.DataSource = dt;
                    ddlDistrictName.DataTextField = "DistName";
                    ddlDistrictName.DataValueField = "DistID";
                    ddlDistrictName.DataBind();

                }
                ddlDistrictName.Items.Insert(0, new ListItem("---Select---", "00"));

            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
        public void Bindmandals()
        {
            sesDropdownBal sesDropdownBal = new sesDropdownBal();
            DataTable dtMandals = new DataTable();
            try
            {
                ddlMandal.Items.Clear();
                //ddlVillage.Items.Clear();

                dtMandals = sesDropdownBal.Get_MandalMaster_PA(int.Parse(ddlDistrictName.SelectedValue.ToString()));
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
        public void Bindgrid()
        {
            UsersBAL usersBAL = new UsersBAL();
            DataSet dt = usersBAL.Get_BrownEntryData_HabitaionsWise_PA(hdnhabitation.Value);
            if (dt.Tables[0].Rows.Count > 0)
            {
                grdReqReport.DataSource = dt;
                grdReqReport.DataBind();
            }
            else
            {
                grdReqReport.DataSource = dt;
                grdReqReport.DataBind();
                grdReqReport.UseAccessibleHeader = true;
                grdReqReport.HeaderRow.TableSection = TableRowSection.TableHeader;
            }


            if (dt.Tables[1].Rows.Count > 0)
            {
                gvDocs.DataSource = dt.Tables[1];
                gvDocs.DataBind();
                                
                txtpncutoffdate.Text = dt.Tables[1].Rows[0]["PN_CutOfDate"].ToString();
                txtremarks.Text = dt.Tables[1].Rows[0]["Remarks"].ToString();
                txtpncutoffdate.Enabled = false;
                txtremarks.Enabled = false;

                if (dt.Tables[1].Rows[0]["PA_Finel_Submited"].ToString() == "Y")
                {
                    btnaccept.Text = "Approved";
                    btnaccept.Enabled = false;
                    txtPA_Remarks.Enabled = false;

                    txtPA_Remarks.Text = dt.Tables[1].Rows[0]["PA_Finel_Remarks"].ToString();
                    hdn_PA_Final_Submit.Value = dt.Tables[1].Rows[0]["PA_Finel_Submited"].ToString();

                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "disableDeleteBtn",
             "setTimeout(function() { showhidebutton('hide'); disableDeleteButton(); }, 100);", true);

                }
                else
                {
                    btnaccept.Text = "Sign & Approve";
                    btnaccept.Enabled = true;
                    txtPA_Remarks.Enabled = true;
                    btnaccept.Enabled = true;
                    txtpncutoffdate.Enabled = true;
                    txtremarks.Enabled = true;
                    //ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "disableDeleteBtn",
                    //        "setTimeout(function() { showhidebutton('show'); disableDeleteButton(); }, 100);", true);

                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "enableDeleteBtn",
       "setTimeout(function() { showhidebutton('show'); }, 100);", true);

                }             

            }
            else
            {
                divRRO_FileSection.Visible = false;
            }
        }
        protected void grdReqReport_PreRender(object sender, EventArgs e)
        {
            if (grdReqReport.Rows.Count > 0)
            {
                grdReqReport.UseAccessibleHeader = true;
                grdReqReport.HeaderRow.TableSection = TableRowSection.TableHeader;
                grdReqReport.FooterRow.TableSection = TableRowSection.TableFooter;
            }
        }

        protected void grdReqReport_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "viewrow")
            {
                GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
                string aadhano = (row.FindControl("lblAadharNo") as Label).Text;
                string rowid = (row.FindControl("hdnrowid") as HiddenField).Value;
                string Url = "~/Views/SesV3/PA_BrownDataForRandRModule.aspx?" + QStringEncDecrypt.Encrypt("HHSNAME=" + txtHabitation.Text + "&distname=" + ddlDistrictName.SelectedItem.Text + "&mandal=" + ddlMandal.SelectedItem.Text + "&aadharno=" + aadhano + "&rowid=" + rowid + "&paFinalSubmitStatus=" + hdn_PA_Final_Submit.Value);
                Response.Redirect(Url, true);
            }
        }
        protected void gvDocs_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {

                    Label lblAward = (Label)e.Row.FindControl("lblRRAward_FilePath");
                    HyperLink hyAward = (HyperLink)e.Row.FindControl("Hyawards");
                    if (!string.IsNullOrEmpty(lblAward.Text))
                    {
                        hyAward.NavigateUrl = lblAward.Text;
                        hyAward.Visible = true;
                    }
                    else
                    {
                        hyAward.Visible = false;
                    }

                    Label lblUpload_Colony_Map = (Label)e.Row.FindControl("lblUpload_Colony_Map");
                    HyperLink hycolonylayout = (HyperLink)e.Row.FindControl("hycolonylayout");
                    if (!string.IsNullOrEmpty(lblUpload_Colony_Map.Text))
                    {
                        hycolonylayout.NavigateUrl = lblUpload_Colony_Map.Text;
                        hycolonylayout.Visible = true;
                    }
                    else
                    {
                        hycolonylayout.Visible = false;
                    }

                    Label lblUpload_PDFList = (Label)e.Row.FindControl("lblUpload_PDFList");
                    HyperLink HyApprovedPDF = (HyperLink)e.Row.FindControl("HyApprovedPDF");
                    if (!string.IsNullOrEmpty(lblUpload_PDFList.Text))
                    {
                        HyApprovedPDF.NavigateUrl = lblUpload_PDFList.Text;
                        HyApprovedPDF.Visible = true;
                    }
                    else
                    {
                        HyApprovedPDF.Visible = false;
                    }

                    Label lblRR_Sechema_FilePath = (Label)e.Row.FindControl("lblRR_Sechema_FilePath");
                    HyperLink Hyrandrscheme = (HyperLink)e.Row.FindControl("Hyrandrscheme");
                    if (!string.IsNullOrEmpty(lblRR_Sechema_FilePath.Text))
                    {
                        Hyrandrscheme.NavigateUrl = lblRR_Sechema_FilePath.Text;
                        Hyrandrscheme.Visible = true;
                    }
                    else
                    {
                        Hyrandrscheme.Visible = false;
                    }


                    Label lblAnnuexurs_FilePath = (Label)e.Row.FindControl("lblAnnuexurs_FilePath");
                    HyperLink Hyannesures = (HyperLink)e.Row.FindControl("Hyannesures");
                    if (!string.IsNullOrEmpty(lblAnnuexurs_FilePath.Text))
                    {
                        Hyannesures.NavigateUrl = lblAnnuexurs_FilePath.Text;
                        Hyannesures.Visible = true;
                    }
                    else
                    {
                        Hyannesures.Visible = false;
                    }

                    Label lblSeven_Tables_FilePath = (Label)e.Row.FindControl("lblSeven_Tables_FilePath");
                    HyperLink Hy7tables = (HyperLink)e.Row.FindControl("Hy7tables");
                    if (!string.IsNullOrEmpty(lblSeven_Tables_FilePath.Text))
                    {
                        Hy7tables.NavigateUrl = lblSeven_Tables_FilePath.Text;
                        Hy7tables.Visible = true;
                    }
                    else
                    {
                        Hy7tables.Visible = false;
                    }

                    Label lblOthers = (Label)e.Row.FindControl("lblOthers");
                    HyperLink hyOthers = (HyperLink)e.Row.FindControl("hyOthers");
                    if (!string.IsNullOrEmpty(lblOthers.Text))
                    {
                        hyOthers.NavigateUrl = lblOthers.Text;
                        hyOthers.Visible = true;
                    }
                    else
                    {
                        hyOthers.Visible = false;
                    }
                }

            }
            catch (Exception)
            {
                throw;
            }
        }

        protected void grdReqReport_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        }
        protected void btnback_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Views/SesV3/PA_BrownDataDashboard.aspx");
        }

        public string SaveFile(string filetype, string habitation, FileUpload file)
        {
            try
            {

                string path = ConfigurationManager.AppSettings["APRRPackagesLMDPR"] + "\\" + "PA_BrowndataHabitationWiseUploads" + "\\" + habitation + "/" + filetype;
                string FinalSavePath = string.Empty;
                string pathsave = string.Empty;
                string AccessPath = "https://elarrm.ap.gov.in/APRRPAKDOCS/";
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }
                //string[] filepaths = Directory.GetFiles(path);
                string timestp = DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss");
                //int filecount = filepaths.Length + 1;
                string fileName = string.Empty;
                if (file.FileName != "")
                {
                    fileName = Path.GetFileNameWithoutExtension(file.FileName);
                    fileName = Regex.Replace(fileName.Trim(), "[^A-Za-z0-9_. ]+", "");
                    String ret = habitation;
                    pathsave = path + "\\" + fileName + timestp + Path.GetExtension(file.FileName);
                    file.SaveAs(pathsave);
                    FinalSavePath = AccessPath + "/" + "PA_BrowndataHabitationWiseUploads" + "/" + habitation + "/" + filetype + "/" + fileName + timestp + Path.GetExtension(file.FileName);
                }

                return FinalSavePath;
            }
            catch (Exception)
            {

                return "";
            }
        }


        protected void btnaccept_Click(object sender, EventArgs e)
        {

            UsersBAL objDal = new UsersBAL();            
            string habitation = txtHabitation.Text.Trim();
            string remarks = txtremarks.Text.Trim();
            string tokenid = "", KeyID = "", signedtxt = "", hash = "";
            string pncutoffdate = "";


            try
            {
                if (!string.IsNullOrWhiteSpace(txtPA_Remarks.Text))
                {
                    if (hfSignEnable.Value == "Y")
                    {
                        tokenid = hdntokenID.Value;
                        KeyID = hdnKeyID.Value;
                        signedtxt = txtpncutoffdate.Text + txtremarks.Text + hfuserid.Value;
                        hash = hdnsignedData.Value;
                        habitation = txtHabitation.Text;
                        DataTable dt = objDal.PA_FinalSubmited_Details(habitation, tokenid, KeyID, signedtxt, hash, hfuserid.Value, txtPA_Remarks.Text);
                        if (dt.Rows.Count > 0)
                        {
                            if (dt.Rows[0]["ID"].ToString() == "1")
                            {
                               
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", @"Swal.fire({
                            title: 'Success!',
                            text: 'Signed & Approved Successfully',
                            icon: 'success'
            
                        }).then((value) => {
                            window.location ='/APRRPACK/Views/SesV3/PA_BrownDataDashboard.aspx';
                        });", true);

                            }
                            else
                            {
                                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Message", $"Message('Error','Failed to Sign & Approve','error')", true);
                            }
                        }
                        else
                            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Message", $"Message('Error','Technical Error Occured While Signing & Approving','error')", true);


                    }
                    else
                    {
                        habitation = txtHabitation.Text;
                        signedtxt = txtpncutoffdate.Text + txtremarks.Text + hfuserid.Value;
                        DataTable dt = objDal.PA_FinalSubmited_Details(habitation, tokenid, KeyID, signedtxt, hash, hfuserid.Value, txtPA_Remarks.Text);
                        if (dt.Rows.Count > 0)
                        {
                            if (dt.Rows[0]["ID"].ToString() == "1")
                            {
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", @"Swal.fire({
                            title: 'Success!',
                            text: 'Signed & Approved Successfully',
                            icon: 'success'
            
                        }).then((value) => {
                            window.location ='/APRRPACK/Views/SesV3/PA_BrownDataDashboard.aspx';
                        });", true);
                            }
                            else
                            {
                                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Message", $"Message('Error','Failed to Sign & Approve','error')", true);
                            }
                        }
                        else
                            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Message", $"Message('Error','Technical Error Occured While Signing & Approving','error')", true);
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Message", $"Message('Error','Please Enter Remarks','error')", true);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}

