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
using System.Xml;
using System.Net;
using System.Web.Services;
using BAL;
using DAL;
using System.Diagnostics;
using APRR_PAPOLAVARAM.Utillities;
using Newtonsoft.Json;

namespace APRR_PAPOLAVARAM.Views.SesV3
{
    public partial class RRO_Viewfamily_V3 : System.Web.UI.Page
    {
        string HHSId = "";
        string PDFId = "";
        string PAFId = "";
        string RValue = "";
        sesDropdownBal obj = new sesDropdownBal();
        protected void Page_Load(object sender, EventArgs e)
        {

            if (!IsPostBack)
            {

                if (Request.QueryString["?enc"] != "")
                {
                    string encryptedqstring = Request.QueryString["?enc"].Replace(" ", "+");
                    string path = QStringEncDecrypt.Decrypt(encryptedqstring);


                    //if (path.Contains("HHSID") && path.Contains("PDFID") && path.Contains("RValue")) // com by LM
                    if (path.Contains("HHSID") && path.Contains("PDFID"))
                    {

                        string[] QueryStringparameters = path.Split(new char[] { '&' });
                        if (QueryStringparameters != null)
                        {
                            HHSId = QueryStringparameters[0].Split('=')[1].ToString().Trim();
                            PDFId = QueryStringparameters[1].Split('=')[1].ToString().Trim();
                            //  RValue= QueryStringparameters[2].Split('=')[1].ToString().Trim(); // com by LM
                            hhId.Value = HHSId;
                            hpdfid.Value = PDFId;



                            // ddlpdflist.DataTextField = PDFId;

                        }
                        //divgrid.Visible = true;
                        //divlanddetails.Visible = false;

                        divgrid.Visible = true;
                        divPAF.Visible = false;
                        BindFamilyDetails(HHSId);
                        getPdfids(HHSId);

                    }

                    else if (path.Contains("HHSID") && path.Contains("PAFID"))
                    {
                        string[] QueryStringparameters = path.Split(new char[] { '&' });
                        if (QueryStringparameters != null)
                        {
                            HHSId = QueryStringparameters[0].Split('=')[1].ToString().Trim();
                            PAFId = QueryStringparameters[1].Split('=')[1].ToString().Trim();
                            hhId.Value = HHSId;
                            hpafid.Value = PAFId;
                        }
                        divgrid.Visible = false;
                        divPAF.Visible = true;
                        BindFamilyDetailsPAF(HHSId);
                        getPafids(HHSId);

                    }

                }

            }

            ////pdflink.Text= hpdfid.Value;
            //pdfremarkshistoryLink.Text = hpdfid.Value;

            Bindtoken();

        }
        public void Bindtoken()
        {
            UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
            if (portalUser != null)
            {
                hfuserid.Value = portalUser.UserID.ToString();
            }
            else
            {
                hfuserid.Value = "";
            }
            SignBAL sbal = new SignBAL();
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

        public void getPdfids(string HHSID)
        {
            DataTable dtannuity = obj.getPdfids(HHSID);
            ddlpdflist.Items.Clear();
            try
            {
                if (dtannuity.Rows.Count > 0)
                {
                    ddlpdflist.DataSource = dtannuity;
                    ddlpdflist.DataTextField = "PDFID";
                    ddlpdflist.DataValueField = "PDFID";
                    ddlpdflist.DataBind();
                    ddlpdflist.Items.FindByText(hpdfid.Value).Selected = true;
                    ddlpdflist.Enabled = false;
                    Bind_PDFwiseDetails();
                }

                ddlpdflist.Items.Insert(0, new ListItem("select", "0"));
            }
            catch (Exception ex)
            {

                ex.Message.ToString();
            }
        }

        public void getPafids(string HHSID)
        {
            DataTable dtannuity = obj.getPdfids(HHSID);
            ddlpaflist.Items.Clear();
            try
            {
                if (dtannuity.Rows.Count > 0)
                {
                    ddlpaflist.DataSource = dtannuity;
                    ddlpaflist.DataTextField = "PDFID";
                    ddlpaflist.DataValueField = "PDFID";
                    ddlpaflist.DataBind();
                    ddlpaflist.Items.FindByText(hpafid.Value).Selected = true;
                    ddlpaflist.Enabled = false;
                    Bind_PAFwiseDetails();
                }

                ddlpaflist.Items.Insert(0, new ListItem("select", "0"));
            }
            catch (Exception ex)
            {

                ex.Message.ToString();
            }
        }

        public void BindFamilyDetails(string Houseid)
        {
            try
            {
                DataTable dtfamily = new DataTable();

                dtfamily = obj.Get_HHSWiseData(Houseid);
                if (dtfamily.Rows.Count > 0)
                {

                    hdnrowcount.Value = dtfamily.Rows.Count.ToString();

                    foreach (DataRow drf in dtfamily.Rows)
                    {
                        if (drf["RELATION"].ToString().ToUpper() == "SELF")
                        {
                            lblhhsid.Text = drf["HOSEHOLD_ID"].ToString();
                            lblFamilyheadname.Text = drf["Name"].ToString();


                        }
                    }
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public void BindFamilyDetailsPAF(string Houseid)
        {
            try
            {
                DataTable dtfamily = new DataTable();

                dtfamily = obj.Get_HHSWiseData(Houseid);
                if (dtfamily.Rows.Count > 0)
                {

                    hdnrowcount.Value = dtfamily.Rows.Count.ToString();

                    foreach (DataRow drf in dtfamily.Rows)
                    {
                        if (drf["RELATION"].ToString().ToUpper() == "SELF")
                        {
                            lblhhid.Text = drf["HOSEHOLD_ID"].ToString();
                            lblheadname.Text = drf["Name"].ToString();

                        }
                    }
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        protected void grddisplay_PreRender(object sender, EventArgs e)
        {
            if (grddisplay.Rows.Count > 0)
            {
                grddisplay.UseAccessibleHeader = true;
                grddisplay.HeaderRow.TableSection = TableRowSection.TableHeader;
                grddisplay.FooterRow.TableSection = TableRowSection.TableFooter;
            }
        }
        protected void GridPAF_PreRender(object sender, EventArgs e)
        {
            if (GridPAF.Rows.Count > 0)
            {
                GridPAF.UseAccessibleHeader = true;
                GridPAF.HeaderRow.TableSection = TableRowSection.TableHeader;
                GridPAF.FooterRow.TableSection = TableRowSection.TableFooter;
            }
        }

        protected void btnback_Click(object sender, EventArgs e)
        {
            //Response.Redirect("~/Views/SeSV3/RRO_List_V3.aspx");
            // code added by Uday for adding query string as per new logical flow -- sep 7 23
            string HabitationId = Session["TAH_HabitationID"].ToString();
            string Habitationname = Session["TAH_HabitaionName"].ToString();

            string Url = "~/Views/SesV3/RRO_List_V3.aspx?" + QStringEncDecrypt.Encrypt("HHSID=" + HabitationId + "&HHSNAME=" + Habitationname);
            Response.Redirect(Url, true);

        }

        protected void grddisplay_RowCommand(object sender, GridViewCommandEventArgs e)
        {

            try
            {

                if (e.CommandName == "view")
                {
                    GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
                    string rowid = e.CommandArgument.ToString();
                    //  string hhsId = hhId.Value;
                    string PdfId = hpdfid.Value;

                    Response.Redirect("~/Views/SesV3/RROView_V3.aspx?" + QStringEncDecrypt.Encrypt("ROWID=" + rowid + "&PDFID=" + PdfId));
                }
                if (e.CommandName == "Update")
                {
                    GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
                    string rowid = e.CommandArgument.ToString();
                    string hid = lblhhsid.Text;
                    //string name = lblFamilyheadname.Text;                                       
                    Response.Redirect("~/Views/SesV3/SESUnavailableDataEntryRRO.aspx?" + QStringEncDecrypt.Encrypt("ROWID=" + rowid));


                    //  Response.Redirect("~/Views/SesV2/sesHHDetailsView.aspx?" + QStringEncDecrypt.Encrypt("ROWID=" + rowid + "&ProjectName=" + hhpname.Value.Trim() + "&PNID=" + hhpid.Value.Trim()));
                }
            }
            catch (Exception ex)
            {

                ex.Message.ToString();
            }

        }

        protected void GridPAF_RowCommand(object sender, GridViewCommandEventArgs e)
        {

            try
            {

                if (e.CommandName == "viewPAF")
                {
                    GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
                    string rowid = e.CommandArgument.ToString();
                    //  string hhsId = hhId.Value;
                    string PafId = hpafid.Value;
                    Response.Redirect("~/Views/SesV2/RROView.aspx?" + QStringEncDecrypt.Encrypt("ROWID=" + rowid + "&PAFID=" + PafId));
                }
                
            }
            catch (Exception ex)
            {

                ex.Message.ToString();
            }

        }
        public void Bind_Date()
        {
            DataTable dtDate = new DataTable();

            dtDate = obj.Get_PDFWisefamilydetails(ddlpdflist.SelectedValue.ToString());
            if (dtDate.Rows.Count > 0)
            {
                string dtime = dtDate.Rows[0]["RRO_Conformation_Date"].ToString();
                lbldatetime.Text = dtime;
            }
        }

        public void Bind_DatePaf()
        {
            DataTable dtDate = new DataTable();

            dtDate = obj.Get_PDFWisefamilydetails(ddlpaflist.SelectedValue.ToString());
            if (dtDate.Rows.Count > 0)
            {
                string dtime = dtDate.Rows[0]["RRO_Conformation_Date"].ToString();
                lblstatus1.Text = dtime;
            }
        }
        public void Bind_PDFwiseDetails()
        {
            DataTable dtfamily = new DataTable();

            dtfamily = obj.Get_PDFWisefamilydetails(ddlpdflist.SelectedValue.ToString());
            if (dtfamily.Rows.Count > 0)
            {

                string flagMRO = dtfamily.Rows[0]["MRO_Status"].ToString();
                string flagRRO = dtfamily.Rows[0]["RRO_Status"].ToString();
                string RRORemarks = dtfamily.Rows[0]["RRO_Remarks"].ToString();
                string RROConfirmDate = dtfamily.Rows[0]["RRO_Conformation_Date"].ToString();

                hdnrowcount.Value = dtfamily.Rows.Count.ToString();
                grddisplay.DataSource = dtfamily;

                //First Grid pdf data  ViewState["DisplayData"]
                ViewState["DisplayData"] = dtfamily;
                grddisplay.DataBind();
                BindFamilyDetails(HHSId);
                divgrid.Visible = true;
                btnreject.Visible = true;

                lblmroremarks.Text = dtfamily.Rows[0]["MRO_Remarks1"].ToString();


                if (flagMRO == "Y" && flagRRO == "Y")
                {
                    btnapprove.Visible = false;
                    btnreject.Visible = false;
                    lblremarks1.Text = RRORemarks;
                    lblststus.Text = "Approved";
                    lbldate.Text = RROConfirmDate;
                    txtremarks.Visible = false;
                    lblremarks.Visible = false;
                    btnhold.Visible = false;

                    //txtremarks.Text = RRORemarks;
                    //lbldatetime.Text = RROConfirmDate;
                    //txtremarks.Enabled = false;
                }

                else if (flagRRO == "N")
                {
                    btnapprove.Visible = false;
                    btnreject.Visible = false;
                    lblremarks1.Text = RRORemarks;
                    lblststus.Text = "Rejected";
                    lbldate.Text = RROConfirmDate;
                    txtremarks.Visible = false;
                    lblremarks.Visible = false;
                    btnhold.Visible = false;
                    //if (flagMRO == "Y")
                    //{
                    //    btnapprove.Visible = true;
                    //    btnreject.Visible = true;

                    //    txtremarks.Visible = true;
                    //    lblremarks.Visible = true;

                    //}
                    //txtremarks.Text = RRORemarks;
                    //lbldatetime.Text = RROConfirmDate;
                    //txtremarks.Enabled = false;
                }

                else
                {
                    btnapprove.Visible = true;
                    btnreject.Visible = true;
                    txtremarks.Visible = true;
                    lblremarks.Visible = true;
                    afterapproval.Visible = false;
                    btnhold.Visible = true;
                }

            }
        }

        public void Bind_PAFwiseDetails()
        {
            DataTable dtfamily = new DataTable();

            dtfamily = obj.Get_PDFWisefamilydetails(ddlpaflist.SelectedValue.ToString());
            if (dtfamily.Rows.Count > 0)
            {

                string flagMRO = dtfamily.Rows[0]["MRO_Status"].ToString();
                string flagRRO = dtfamily.Rows[0]["RRO_Status"].ToString();
                string RRORemarks = dtfamily.Rows[0]["RRO_Remarks"].ToString();
                string RROConfirmDate = dtfamily.Rows[0]["RRO_Conformation_Date"].ToString();

                hdnrowcount.Value = dtfamily.Rows.Count.ToString();
                GridPAF.DataSource = dtfamily;

                //First Grid pdf data  ViewState["DisplayData"]
                ViewState["DisplayData"] = dtfamily;
                GridPAF.DataBind();
                BindFamilyDetailsPAF(HHSId);
                divgrid.Visible = false;
                btnreject.Visible = true;

                if (flagMRO == "Y" && flagRRO == "Y")
                {
                    Div6.Visible = true;
                    btnapprove2.Visible = false;
                    btnreject2.Visible = false;
                    lblremarksPaf.Text = RRORemarks;
                    lblstatus1.Text = "Approved";
                    lbldatepaf.Text = RROConfirmDate;

                    lblremarksPaf.Visible = true;
                    lbldatepaf.Visible = true;
                    lblstatus1.Visible = true;
                    lblremarks2.Visible = false;
                    txtremarks2.Visible = false;
                    //txtremarks.Text = RRORemarks;
                    //lbldatetime.Text = RROConfirmDate;
                    //txtremarks.Enabled = false;
                }

                else
                {
                    Div6.Visible = false;
                    btnapprove2.Visible = true;
                    btnreject2.Visible = true;
                    txtremarks2.Visible = true;
                    lblremarks2.Visible = true;
                    afterapproval.Visible = false;
                    lblremarksPaf.Visible = false;
                    lbldatepaf.Visible = false;
                    lblstatus1.Visible = false;
                }

            }
        }
        protected void ddlpdflist_SelectedIndexChanged(object sender, EventArgs e)
        {

            DataTable dtfamily = new DataTable();

            dtfamily = obj.Get_PDFWisefamilydetails(ddlpdflist.SelectedValue.ToString());
            if (dtfamily.Rows.Count > 0)
            {
                hdnrowcount.Value = dtfamily.Rows.Count.ToString();
                grddisplay.DataSource = dtfamily;
                //First Grid pdf data  ViewState["DisplayData"]
                ViewState["DisplayData"] = dtfamily;
                grddisplay.DataBind();
                // BindFamilyDetails(hhId.Value);
                BindFamilyDetails(HHSId);
                divgrid.Visible = true;
                btnapprove.Visible = true;
                btnreject.Visible = true;

                //if(dtfamily.Rows[0]["MRO_Status"].ToString()=="Y")
                //{
                //    //APPROVED

                //}

            }
        }

        protected void ddlpaflist_SelectedIndexChanged(object sender, EventArgs e)
        {

            DataTable dtfamily = new DataTable();

            dtfamily = obj.Get_PDFWisefamilydetails(ddlpaflist.SelectedValue.ToString());
            if (dtfamily.Rows.Count > 0)
            {
                hdnrowcount.Value = dtfamily.Rows.Count.ToString();
                GridPAF.DataSource = dtfamily;
                //First Grid pdf data  ViewState["DisplayData"]
                ViewState["DisplayData"] = dtfamily;
                GridPAF.DataBind();
                // BindFamilyDetails(hhId.Value);
                BindFamilyDetails(HHSId);
                divgrid.Visible = true;
                btnapprove.Visible = true;
                btnreject.Visible = true;

                //if(dtfamily.Rows[0]["MRO_Status"].ToString()=="Y")
                //{
                //    //APPROVED

                //}

            }
        }
        //record delete code with out DB
        protected void lblaction_Click(object sender, EventArgs e)
        {
            GridViewRow row = (sender as LinkButton).NamingContainer as GridViewRow;
            DataTable dtdelete = ViewState["DisplayData"] as DataTable;
            dtdelete.Rows.RemoveAt(row.RowIndex);
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success','Deleted Successfully','success');", true);
            grddisplay.DataSource = dtdelete;
            grddisplay.DataBind();
        }

        protected void grddisplay_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                #region constructiontypebegin
                sesDropdownBal obj = new sesDropdownBal();
                DataTable dt = obj.GetRelations(); //obj.GetEntitlement_Master();
                // DropDownList ddlrelation = (e.Row.FindControl("ddlrelation") as DropDownList);
                HiddenField hdnMRO_Status = (e.Row.FindControl("hdnMRO_Status") as HiddenField);
                HiddenField hdnRRO_Status = (e.Row.FindControl("hdnrro_status") as HiddenField);
                HiddenField hdnRelationtoPDFHead = (e.Row.FindControl("hdnRelationtoPDFHead") as HiddenField);
                LinkButton lblaction = (e.Row.FindControl("lblaction") as LinkButton);

                //ddlrelation.Items.Clear();
                try
                {
                    if (dt.Rows.Count > 0)
                    {
                        //ddlrelation.DataSource = dt;
                        //ddlrelation.DataTextField = "RelationDesc";// "Entitlement_Description";
                        //ddlrelation.DataValueField = "RelationID"; //"Entitlement_OptionID";
                        //ddlrelation.DataBind();
                    }


                    // ddlrelation.Items.Insert(0, new ListItem("select", "0"));
                }
                catch (Exception ex)
                {

                    ex.Message.ToString();
                }


                if (hdnMRO_Status.Value == "Y")
                {
                    lblaction.Visible = false;
                    //ddlrelation.SelectedValue = hdnRelationtoPDFHead.Value;
                    //ddlrelation.Enabled = false;
                    //btnapprove.Enabled = false;
                    //btnreject.Enabled = false;
                }
                else
                {
                    lblaction.Visible = true;
                    //ddlrelation.Enabled = true;
                    //ddlrelation.Enabled = true;
                    //btnapprove.Enabled = true;
                    //btnreject.Enabled = true;
                }
                // pdf Label Head logic by RR
                HiddenField hdnPdfHead = (e.Row.FindControl("hdnPDFHead") as HiddenField);
                Label lblPdfHead = (e.Row.FindControl("lblPDFHead") as Label);
                if (hdnPdfHead.Value.ToLower() == "y")
                {
                    lblPdfHead.Visible = true;
                    lblPdfHead.Text = "PDF Head";
                    lblPdfHead.BackColor = System.Drawing.Color.Green;
                    lblPdfHead.ForeColor = System.Drawing.Color.White;
                }
                else
                {
                    lblPdfHead.Visible = false;
                }
                #endregion

            }
        }

        protected void GridPAF_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                #region constructiontypebegin
                sesDropdownBal obj = new sesDropdownBal();
                DataTable dt = obj.GetRelations();
                HiddenField hdnMRO_Status = (e.Row.FindControl("hdnMRO_Status1") as HiddenField);
                HiddenField hdnRelationtoPDFHead = (e.Row.FindControl("hdnRelationtoPDFHead1") as HiddenField);
                LinkButton lblaction = (e.Row.FindControl("lblaction1") as LinkButton);
                //ddlrelation.Items.Clear();
                try
                {
                    if (dt.Rows.Count > 0)
                    {
                        //ddlrelation.DataSource = dt;
                        //ddlrelation.DataTextField = "RelationDesc";// "Entitlement_Description";
                        //ddlrelation.DataValueField = "RelationID"; //"Entitlement_OptionID";
                        //ddlrelation.DataBind();
                    }

                    // ddlrelation.Items.Insert(0, new ListItem("select", "0"));
                }
                catch (Exception ex)
                {

                    ex.Message.ToString();
                }


                if (hdnMRO_Status.Value == "Y")
                {
                    lblaction.Visible = false;
                    //ddlrelation.SelectedValue = hdnRelationtoPDFHead.Value;
                    //ddlrelation.Enabled = false;
                    //btnapprove.Enabled = false;
                    //btnreject.Enabled = false;
                }
                else
                {
                    lblaction.Visible = true;
                    //ddlrelation.Enabled = true;
                    //ddlrelation.Enabled = true;
                    //btnapprove.Enabled = true;
                    //btnreject.Enabled = true;
                }
                #endregion

            }
        }

        protected void lnkview_Click(object sender, EventArgs e)
        {

        }

        //protected void ddlanyland_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    if (ddlanyland.SelectedValue.ToString() == "1")
        //    {
        //        divlandetailsentry.Visible = true;
        //        divlanddetails.Visible = true;
        //        BindGrid();
        //    }
        //    else
        //    {
        //        divlandetailsentry.Visible = false;
        //        divlanddetails.Visible = false;
        //        Grdlanddetails.Visible = false;
        //    }
        //}
        protected void BindGrid()
        {
            try
            {   //Second Grid Any land data ViewState["Mrodetails"]
                Grdlanddetails.DataSource = (DataTable)ViewState["Mrodetails"];
                Grdlanddetails.DataBind();
            }
            catch (Exception ex)
            {
                throw ex;
            }


        }

        protected void btnadd_Click(object sender, EventArgs e)
        {

            if (ViewState["Mrodetails"] == null)
            {
                DataTable dataMRO = new DataTable();
                dataMRO.Columns.AddRange(new DataColumn[2] { new DataColumn("Survey Number"), new DataColumn("Area") });
                ViewState["Mrodetails"] = dataMRO;
            }
            DataTable dt = (DataTable)ViewState["Mrodetails"];
            dt.Rows.Add(txtsurveynumber.Text, txtarea.Text);
            ViewState["Mrodetails"] = dt;
            Grdlanddetails.DataSource = dt;
            Grdlanddetails.DataBind();
            ClearControls();
            divlanddetails.Visible = true;

        }

        protected void btnedit_Click(object sender, EventArgs e)
        {
            string pdfid = ddlpdflist.SelectedValue.ToString();
            // Session["RRO_PDFID"] = pdfid;            
            string Url = "~/Views/SesV3/EditPDFHeadDetails.aspx?" + QStringEncDecrypt.Encrypt("PDFID=" + pdfid);
            Response.Redirect(Url, true);
        }
        public void ClearControls()
        {
            // ddlanyland.SelectedIndex = 0;
            txtsurveynumber.Text = "";
            txtarea.Text = "";

        }

        protected void Grdlanddetails_PreRender(object sender, EventArgs e)
        {
            if (Grdlanddetails.Rows.Count > 0)
            {
                Grdlanddetails.UseAccessibleHeader = true;
                Grdlanddetails.HeaderRow.TableSection = TableRowSection.TableHeader;
                Grdlanddetails.FooterRow.TableSection = TableRowSection.TableFooter;

            }
        }

        protected void btndelete_Click(object sender, EventArgs e)
        {
            GridViewRow row = (sender as Button).NamingContainer as GridViewRow;
            DataTable dtdelete = ViewState["Mrodetails"] as DataTable;
            dtdelete.Rows.RemoveAt(row.RowIndex);
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success','Deleted Successfully','success');", true);
            Grdlanddetails.DataSource = dtdelete;
            Grdlanddetails.DataBind();

        }

        protected void btnreject_Click(object sender, EventArgs e)
        {
            UpdateRROStatus("N");
        }

        protected void btnreject2_Click(object sender, EventArgs e)
        {
            UpdateRROStatusPAF("N");
        }

        protected void btnapprove1_Click(object sender, EventArgs e)
        {

            // int count = 0;
            foreach (GridViewRow row in grddisplay.Rows)
            {
                Label lblPDFID = (Label)row.FindControl("lblPDFID");
                Label lblhhsid = (Label)row.FindControl("lblhhsid");
                //DropDownList ddlrelation = (DropDownList)row.FindControl("ddlrelation"); ddlrelation.SelectedValue.ToString()
                // DropDownList ddlrelation = "99";
                HiddenField hdnrowid = (HiddenField)row.FindControl("hdnrowid");

                //DataTable dtstatus = new DataTable();
                //dtstatus = obj.Update_MRO_PDF_Family_Relations(lblhhsid.Text.ToString(), lblPDFID.Text.ToString(), hdnrowid.Value, "99");
                //if (dtstatus.Rows.Count > 0)
                //{
                //    if (dtstatus.Rows[0]["ID"].ToString() == "1")
                //    {
                //        count = count + 1;
                //    }
                //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success!','" + dtstatus.Rows[0]["Msg"].ToString() + "','success');", true);
                //    btnapprove.Visible = false;
                //    btnreject.Visible = false;
                //    txtremarks.Enabled = false;
                //}

                //else
                //{

                //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error','Error....','error');", true);

                //}

            }
            //if (count == grddisplay.Rows.Count)
            //{
            UpdateRROStatus("Y");
            Bind_Date();
            //}
            //else
            //{
            //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error','Error Occured while Relations Updation. Please check','error');", true);
            //}
        }


        protected void btnapprove2_Click(object sender, EventArgs e)
        {

            //int count = 0;
            foreach (GridViewRow row in GridPAF.Rows)
            {
                Label lblPDFID = (Label)row.FindControl("lblPDFID1");
                Label lblhhsid = (Label)row.FindControl("lblhhsid1");
                //DropDownList ddlrelation = (DropDownList)row.FindControl("ddlrelation"); ddlrelation.SelectedValue.ToString()
                // DropDownList ddlrelation = "99";
                HiddenField hdnrowid = (HiddenField)row.FindControl("hdnrowid1");
                hfPAFHHSID.Value = lblhhsid.Text;

                //    DataTable dtstatus = new DataTable();
                //    dtstatus = obj.Update_MRO_PDF_Family_Relations(lblhhsid.Text.ToString(), lblPDFID.Text.ToString(), hdnrowid.Value, "99");
                //    if (dtstatus.Rows.Count > 0)
                //    {
                //        if (dtstatus.Rows[0]["ID"].ToString() == "1")
                //        {
                //            count = count + 1;
                //        }
                //        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success!','" + dtstatus.Rows[0]["Msg"].ToString() + "','success');", true);
                //        btnapprove2.Visible = false;
                //        btnreject2.Visible = false;
                //        txtremarks2.Enabled = false;
                //    }

                //    else
                //    {

                //        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error','Error....','error');", true);

                //    }

            }
            //if (count == GridPAF.Rows.Count)
            //{
            UpdateRROStatusPAF("Y");
            Bind_DatePaf();
            //}
            //else
            //{
            //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error','Error Occured while Relations Updation. Please check','error');", true);
            //}
        }
        public string UpdateRROStatus(string Flag)
        {
            UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
            string UserID = portalUser.UserID.ToString().Trim();
            string response = string.Empty;
            DataTable dtstatus = new DataTable();
            dtstatus = obj.Update_RRO_PDF_Family_Status(lblhhsid.Text.ToString(), ddlpdflist.SelectedValue.ToString(), Flag.ToString(), txtremarks.Text.ToString(), UserID);
            if (dtstatus.Rows.Count > 0)
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success!','" + dtstatus.Rows[0]["Msg"].ToString() + "','success');", true);
                Bind_Date();
            }
            else
            {

                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error','Error....','error');", true);
            }
            return response;
        }

        public string UpdateRROStatusPAF(string Flag)
        {
            UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
            string UserID = portalUser.UserID.ToString().Trim();
            string response = string.Empty;
            DataTable dtstatus = new DataTable();
            dtstatus = obj.Update_RRO_PDF_Family_Status(hfPAFHHSID.Value.Trim(), ddlpaflist.SelectedValue.ToString(), Flag.ToString(), txtremarks2.Text.ToString(), UserID);
            if (dtstatus.Rows.Count > 0)
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success!','" + dtstatus.Rows[0]["Msg"].ToString() + "','success');", true);
                Bind_DatePaf();
            }
            else
            {

                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error','Error....','error');", true);
            }
            return response;
        }
        [WebMethod]
        public static string rrosign(string projectID, string PDFID, string tokenid, string Digitaltokenkeyid, string siginingtext, string hashcode, string createdby)
        {


            string jsonResult = "";
            try
            {
                sesDropdownBal obj = new sesDropdownBal();
                DataTable dt = obj.Insert_Hashdata_OnSign_new(projectID, PDFID, tokenid, Digitaltokenkeyid, siginingtext, hashcode, createdby);
                if (dt.Rows.Count > 0)
                {

                    string ID = dt.Rows[0]["ID"].ToString();
                    string succ = dt.Rows[0]["Msg"].ToString();
                    //if (ID == "1")
                    //{

                    jsonResult = JsonConvert.SerializeObject(ID);
                    jsonResult.Replace(@"\", string.Empty);
                    //}
                }
            }
            catch (Exception ex)
            {
                jsonResult = JsonConvert.SerializeObject(ex.Message.ToString());
                jsonResult.Replace(@"\", string.Empty);
            }
            return jsonResult;
        }
        protected void btnapprovemain_Click(object sender, EventArgs e)
        {
            UpdateRROStatus("Y");
            Bind_Date();
        }

        protected void btnrejectmain_Click(object sender, EventArgs e)
        {
            UpdateRROStatus("N");
        }
        #region Modal popup 
        //developed by anand     date:20-09-2023//
        protected void pdfremarkshistoryLink_Click(object sender, EventArgs e)
        {
            string pdfid = hpdfid.Value; // pdfremarkshistoryLink.Text;
            Get_PDFWiseOfficerRemarks(pdfid);
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "ModalShow", "$('#pdfwisehistorymodal').modal('show');", true);
        }

        public void Get_PDFWiseOfficerRemarks(string pdfid)
        {
            try
            {
                UsersBAL objbal = new UsersBAL();
                DataTable dt = objbal.Get_PDFWiseOfficerRemarks(pdfid);
                grdpdfwiseofficerremarkshistory.DataSource = dt;
                grdpdfwiseofficerremarkshistory.DataBind();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        #endregion

        protected void btnhold_Click(object sender, EventArgs e)
        {
            UpdateRROStatus("W");
        }

        protected void btnineligiblemain_Click(object sender, EventArgs e)
        {
            UpdateRROStatus("W");
        }
    }
}