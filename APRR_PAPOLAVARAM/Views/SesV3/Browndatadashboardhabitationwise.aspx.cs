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
    public partial class Browndatadashboardhabitationwise : System.Web.UI.Page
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
                ddlDistrictName.Items.Insert(0, new ListItem("---Select---", ""));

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

                dtMandals = sesDropdownBal.Get_MandalMaster(ddlDistrictName.SelectedValue.ToString());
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
            DataSet dt = usersBAL.Getbrowndatahabitationwise(hdnhabitation.Value,ddlMandal.SelectedValue.ToString());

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
                hdnisfinalsubmitcompleted.Value = dt.Tables[1].Rows[0][0].ToString();
            }
            else
            {
                hdnisfinalsubmitcompleted.Value = "N";
            }

            if (dt.Tables[2].Rows.Count > 0)
            {
                //  ViewState["Docs"] = dt.Tables[2];

                gvDocs.DataSource = dt.Tables[2];
                gvDocs.DataBind();

                txtpncutoffdate.Text = dt.Tables[2].Rows[0]["PN_CutOfDate"].ToString();
                txtremarks.Text = dt.Tables[2].Rows[0]["Remarks"].ToString();
                txtpncutoffdate.Enabled = false;
                txtremarks.Enabled = false;

                btnadd.Enabled = false;
                btnaccept.Enabled = false;
                btnUpload.Enabled = false;     
                btnUpload.CssClass = "btn btn-primary";

                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "disableDeleteBtn",
         "setTimeout(function() { showhidebutton('hide'); disableDeleteButton(); }, 100);", true);


                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "hideSubmitBtn",
          "setTimeout(function() { showhidebutton('hide'); }, 100);", true);
            }
            else
            {
                // ViewState["Docs"] = new DataTable();

                btnadd.Enabled = true;
                btnaccept.Enabled = true;
                txtpncutoffdate.Enabled = true;
                txtremarks.Enabled = true;

                btnUpload.Enabled = true;
                btnUpload.CssClass = "btn btn-primary";

                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "enableDeleteBtn",
         "setTimeout(function() { showhidebutton('show'); }, 100);", true);

                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "showSubmitBtn",
                            "setTimeout(function() { showhidebutton('show'); }, 100);", true);
            }


            txtspecify.Text = "";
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
                string Url = "~/Views/SesV3/BrownDataForRandRModule.aspx?" + QStringEncDecrypt.Encrypt("HHSNAME=" + txtHabitation.Text + "&distname=" + ddlDistrictName.SelectedItem.Text + "&mandal=" + ddlMandal.SelectedItem.Text + "&aadharno=" + aadhano + "&rowid=" + rowid);
                Response.Redirect(Url, true);
            }
        }

        protected void btnadd_Click(object sender, EventArgs e)
        {
            string Url = "~/Views/SesV3/BrownDataForRandRModule.aspx?" + QStringEncDecrypt.Encrypt("HHSNAME=" + txtHabitation.Text + "&distname=" + ddlDistrictName.SelectedItem.Text + "&mandal=" + ddlMandal.SelectedItem.Text);
            Response.Redirect(Url, true);
        }

        protected void btnback_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Views/SesV3/BrownDataDashboard.aspx");
        }

        protected void btnaccept_Click(object sender, EventArgs e)
        {
            string habitation = txtHabitation.Text.Trim();
            string remarks = txtremarks.Text.Trim();
            string tokenid = "", KeyID = "", signedtxt = "", hash = "";
            string pncutoffdate = "";

            try
            {
                if (hfSignEnable.Value == "Y")
                {
                    if (hdnsignedData.Value != "")
                    {
                        tokenid = hdntokenID.Value;
                        KeyID = hdnKeyID.Value;
                        signedtxt = txtpncutoffdate.Text + txtremarks.Text + hfuserid.Value;
                        hash = hdnsignedData.Value;
                        habitation = txtHabitation.Text;

                        string pncutoff = txtpncutoffdate.Text;


                        if (!string.IsNullOrWhiteSpace(pncutoff))
                        {
                            string[] pncutoffarr = pncutoff.Split('/');
                            if (pncutoffarr.Length == 3)
                                pncutoffdate = pncutoffarr[2] + "-" + pncutoffarr[1] + "-" + pncutoffarr[0];
                        }


                        DataTable dtView = ViewState["Docs"] as DataTable;

                        if (dtView == null || dtView.Rows.Count == 0)
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "Message('Validation','Please upload at least one document before submitting.','warning');", true);
                            return;
                        }

                        DataTable tvpData = new DataTable();
                        tvpData.Columns.Add("PN_CutOfDate", typeof(string));
                        tvpData.Columns.Add("RRAward_FilePath", typeof(string));
                        tvpData.Columns.Add("AwardNo", typeof(string));
                        tvpData.Columns.Add("AwardDate", typeof(string));
                        tvpData.Columns.Add("RR_Sechema_FilePath", typeof(string));
                        tvpData.Columns.Add("Seven_Tables_FilePath", typeof(string));
                        tvpData.Columns.Add("Annuexurs_FilePath", typeof(string));
                        tvpData.Columns.Add("Remarks", typeof(string));
                        tvpData.Columns.Add("CreatedBy", typeof(string));
                        tvpData.Columns.Add("Tokenid", typeof(string));
                        tvpData.Columns.Add("keyid", typeof(string));
                        tvpData.Columns.Add("signedtext", typeof(string));
                        tvpData.Columns.Add("hashcode", typeof(string));
                        tvpData.Columns.Add("Upload_Colony_Map", typeof(string));
                        tvpData.Columns.Add("Upload_PDFList", typeof(string));                      

                        tvpData.Columns.Add("Others_Filepath", typeof(string));
                        tvpData.Columns.Add("Others_Filepath_Name", typeof(string));

                        foreach (DataRow row in dtView.Rows)
                        {
                            string award = row["AwardNo"].ToString();
                            string awardDateStr = row["AwardDate"].ToString();
                            string awarddtoff = "";

                            if (!string.IsNullOrWhiteSpace(awardDateStr))
                            {
                                string[] adArr = awardDateStr.Split('/');
                                if (adArr.Length == 3)
                                    awarddtoff = adArr[2] + "-" + adArr[1] + "-" + adArr[0];
                            }
                            tvpData.Rows.Add(
                                pncutoffdate,
                                row["RRAward_FilePath"].ToString(),
                                award,
                                awarddtoff,
                                row["RR_Sechema_FilePath"].ToString(),
                                row["Seven_Tables_FilePath"].ToString(),
                                row["Annuexurs_FilePath"].ToString(),
                                remarks,
                                hfuserid.Value,
                                tokenid,
                                KeyID,
                                signedtxt,
                                hash,
                                 row["Upload_Colony_Map"].ToString(),
                                row["Upload_PDFList"].ToString(),
                                row["Others_Filepath"].ToString(),
                                row["Others_Filepath_Name"].ToString()
                            );
                        }

                        UsersBAL usersBAL = new UsersBAL();
                        DataTable dt = usersBAL.Insertcutoffdetails1(habitation, tvpData);

                        if (dt.Rows.Count > 0 && dt.Rows[0]["ID"].ToString() == "1")
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", @"Swal.fire({
                title: 'Success!',
                text: 'All documents submitted to PA successfully',
                icon: 'success'
            }).then((value) => {
                window.location ='/APRRPACK/Views/SesV3/BrownDataDashboard.aspx';
            });", true);
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error!','Insertion Failed!','error');", true);
                        }
                    }
                }
                else
                {
                    tokenid = "";
                    KeyID = "";
                    signedtxt = "";
                    hash = "";
                    habitation = txtHabitation.Text;

                    string pncutoff = txtpncutoffdate.Text;

                    if (!string.IsNullOrWhiteSpace(pncutoff))
                    {
                        string[] pncutoffarr = pncutoff.Split('/');
                        if (pncutoffarr.Length == 3)
                            pncutoffdate = pncutoffarr[2] + "-" + pncutoffarr[1] + "-" + pncutoffarr[0];
                    }

                    DataTable dtView = ViewState["Docs"] as DataTable;

                    if (dtView == null || dtView.Rows.Count == 0)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "Message('Validation','Please upload at least one document before submitting.','warning');", true);
                        return;
                    }

                    DataTable tvpData = new DataTable();
                    tvpData.Columns.Add("PN_CutOfDate", typeof(string));
                    tvpData.Columns.Add("RRAward_FilePath", typeof(string));
                    tvpData.Columns.Add("AwardNo", typeof(string));
                    tvpData.Columns.Add("AwardDate", typeof(string));
                    tvpData.Columns.Add("RR_Sechema_FilePath", typeof(string));                                                                            
                    tvpData.Columns.Add("Seven_Tables_FilePath", typeof(string));
                    tvpData.Columns.Add("Annuexurs_FilePath", typeof(string));
                    tvpData.Columns.Add("Remarks", typeof(string));
                    tvpData.Columns.Add("CreatedBy", typeof(string));
                    tvpData.Columns.Add("Tokenid", typeof(string));
                    tvpData.Columns.Add("keyid", typeof(string));
                    tvpData.Columns.Add("signedtext", typeof(string));
                    tvpData.Columns.Add("hashcode", typeof(string));
                    tvpData.Columns.Add("Upload_Colony_Map", typeof(string));
                    tvpData.Columns.Add("Upload_PDFList", typeof(string));
                    tvpData.Columns.Add("Others_Filepath", typeof(string));
                    tvpData.Columns.Add("Others_Filepath_Name", typeof(string));

                    foreach (DataRow row in dtView.Rows)
                    {
                        string award = row["AwardNo"].ToString();
                        string awardDateStr = row["AwardDate"].ToString();
                        string awarddtoff = "";

                        if (!string.IsNullOrWhiteSpace(awardDateStr))
                        {
                            string[] adArr = awardDateStr.Split('/');
                            if (adArr.Length == 3)
                                awarddtoff = adArr[2] + "-" + adArr[1] + "-" + adArr[0];
                        }

                        tvpData.Rows.Add(
                            pncutoffdate,
                            row["RRAward_FilePath"].ToString(),
                            award,
                            awarddtoff,
                            row["RR_Sechema_FilePath"].ToString(),
                            row["Seven_Tables_FilePath"].ToString(),
                            row["Annuexurs_FilePath"].ToString(),
                            remarks,
                            hfuserid.Value,
                            tokenid,
                            KeyID,
                            signedtxt,
                            hash,
                            row["Upload_Colony_Map"].ToString(),
                            row["Upload_PDFList"].ToString(),
                            row["Others_Filepath"].ToString(),
                            row["Others_Filepath_Name"].ToString()
                        );
                    }


                    UsersBAL usersBAL = new UsersBAL();
                    DataTable dt = usersBAL.Insertcutoffdetails1(habitation, tvpData);

                    if (dt.Rows.Count > 0 && dt.Rows[0]["ID"].ToString() == "1")
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", @"Swal.fire({
                title: 'Success!',
                text: 'All documents submitted to PA successfully',
                icon: 'success'
            }).then((value) => {
                window.location ='/APRRPACK/Views/SesV3/BrownDataDashboard.aspx';
            });", true);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error!','Insertion Failed!','error');", true);
                    }

                }
            }

            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", $"Message('Exception','{ex.Message}','error');", true);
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

        protected void btnUpload_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dt2 = ViewState["Docs"] as DataTable;

                if (dt2 == null)
                {
                    DataTable dt1 = new DataTable();
                    dt1 = new DataTable();
                    dt1.Columns.AddRange(new DataColumn[10] {
                new DataColumn("AwardNo"),
                new DataColumn("AwardDate"),
                new DataColumn("RRAward_FilePath"),
                new DataColumn("Upload_Colony_Map"),
                new DataColumn("Upload_PDFList"),
                new DataColumn("RR_Sechema_FilePath"),
                new DataColumn("Annuexurs_FilePath"),
                new DataColumn("Seven_Tables_FilePath"),
                new DataColumn("Others_Filepath"),
                new DataColumn("Others_Filepath_Name")

                    });

                    ViewState["Docs"] = dt1;
                }

                DataTable dtspace = new DataTable();
                DataTable dt = (DataTable)ViewState["Docs"];
                if (dt != null && dt.Rows.Count > 0)
                {
                    bool itemExists = false;
                    if (dt != null && dt.Rows.Count > 0)
                    {
                        for (int intdex = 0; intdex < dt.Rows.Count; intdex++)
                        {
                            if (dt.Rows[intdex]["AwardNo"].ToString().Trim().ToUpper() == txtawrdno.Text.Trim().ToUpper())
                            {
                                itemExists = true;
                                break;
                            }
                        }
                    }

                    if (itemExists)
                    {
                        string script = "alert('Document Already Uploaded');";
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "ServerControlScript", script, true);
                    }
                    else
                    {
                        string Awrddate = "", docpath = "", docColonyLayout = "", docPDFList = "", docpadocRRSchemedocth = "", docAnnexuresdoc = "", docSevenTablesschemedoc = "", docfileothers = "";

                        if (!string.IsNullOrEmpty(txtAwrddate.Text))
                        {
                            Awrddate = txtAwrddate.Text;
                        }

                        if (flDoc.HasFile)
                        {
                            docpath = SaveFile("UploadAward", txtawrdno.Text, flDoc);
                        }
                        if (ColonyLayout.HasFile)
                        {
                            docColonyLayout = SaveFile("ColonyLayout", txtawrdno.Text, ColonyLayout);
                        }
                        if (PDFList.HasFile)
                        {
                            docPDFList = SaveFile("PDFList", txtawrdno.Text, PDFList);
                        }
                        if (RRSchemedoc.HasFile)
                        {
                            docpadocRRSchemedocth = SaveFile("RRSchemedocth", txtawrdno.Text, RRSchemedoc);
                        }
                        if (Annexuresdoc.HasFile)
                        {
                            docAnnexuresdoc = SaveFile("Annexuresdoc", txtawrdno.Text, Annexuresdoc);
                        }
                        if (SevenTablesschemedoc.HasFile)
                        {
                            docSevenTablesschemedoc = SaveFile("SevenTablesschemedoc", txtawrdno.Text, SevenTablesschemedoc);
                        }

                        if (fileothers.HasFile)
                        {
                            docfileothers = SaveFile("fileothers", txtawrdno.Text, fileothers);
                        }

                        dt.Rows.Add(txtawrdno.Text, Awrddate, docpath, docColonyLayout, docPDFList, docpadocRRSchemedocth, docAnnexuresdoc, docSevenTablesschemedoc, docfileothers, txtspecify.Text);

                        ViewState["Docs"] = dt;
                        gvDocs.DataSource = dt;
                        gvDocs.DataBind();
                    }
                }
                else
                {
                    string Awrddate = "", docpath = "", docColonyLayout = "", docPDFList = "", docpadocRRSchemedocth = "", docAnnexuresdoc = "", docSevenTablesschemedoc = "", docfileothers = "";

                    if (!string.IsNullOrEmpty(txtAwrddate.Text))
                    {
                        Awrddate = txtAwrddate.Text;
                    }

                    if (flDoc.HasFile)
                    {
                        docpath = SaveFile("UploadAward", txtawrdno.Text, flDoc);
                    }
                    if (ColonyLayout.HasFile)
                    {
                        docColonyLayout = SaveFile("ColonyLayout", txtawrdno.Text, ColonyLayout);
                    }
                    if (PDFList.HasFile)
                    {
                        docPDFList = SaveFile("PDFList", txtawrdno.Text, PDFList);
                    }
                    if (RRSchemedoc.HasFile)
                    {
                        docpadocRRSchemedocth = SaveFile("RRSchemedocth", txtawrdno.Text, RRSchemedoc);
                    }
                    if (Annexuresdoc.HasFile)
                    {
                        docAnnexuresdoc = SaveFile("Annexuresdoc", txtawrdno.Text, Annexuresdoc);
                    }
                    if (SevenTablesschemedoc.HasFile)
                    {
                        docSevenTablesschemedoc = SaveFile("SevenTablesschemedoc", txtawrdno.Text, SevenTablesschemedoc);
                    }

                    if (fileothers.HasFile)
                    {
                        docfileothers = SaveFile("fileothers", txtawrdno.Text, fileothers);
                    }

                    dt.Rows.Add(txtawrdno.Text, Awrddate, docpath, docColonyLayout, docPDFList, docpadocRRSchemedocth, docAnnexuresdoc, docSevenTablesschemedoc, docfileothers, txtspecify.Text);
                    ViewState["Docs"] = dt;
                    BindDocsGridView();
                }

                txtawrdno.Text = "";
                txtAwrddate.Text = "";
                txtspecify.Text = "";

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

                string path = ConfigurationManager.AppSettings["APRRPackagesLMDPR"] + "\\" + "BrowndataHabitationWiseUploads" + "\\" + habitation + "/" + filetype;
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
                    FinalSavePath = AccessPath + "/" + "BrowndataHabitationWiseUploads" + "/" + habitation + "/" + filetype + "/" + fileName + timestp + Path.GetExtension(file.FileName);
                }

                return FinalSavePath;
            }
            catch (Exception)
            {

                return "";
            }
        }

    }
}