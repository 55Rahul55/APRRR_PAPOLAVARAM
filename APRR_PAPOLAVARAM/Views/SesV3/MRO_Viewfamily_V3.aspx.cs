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
    public partial class MRO_Viewfamily_V3 : System.Web.UI.Page
    {


        sesDropdownBal obj = new sesDropdownBal();
        protected void Page_Load(object sender, EventArgs e)
        {
            string HHSId = "";
            hhId.Value = HHSId;
            hhId.Value = HHSId;
            string PDFId = "";
            string PAFId = "";

            string Rbvalue = "";
            if (!IsPostBack)
            {

                if (Request.QueryString["?enc"] != "")
                {
                    string encryptedqstring = Request.QueryString["?enc"].Replace(" ", "+");
                    string path = QStringEncDecrypt.Decrypt(encryptedqstring);
                    hrbvalue.Value = Rbvalue;

                    if (path.Contains("HHSID") && path.Contains("PDFID"))

                    {

                        string[] QueryStringparameters = path.Split(new char[] { '&' });
                        if (QueryStringparameters != null)
                        {
                            HHSId = QueryStringparameters[0].Split('=')[1].ToString().Trim();
                            PDFId = QueryStringparameters[1].Split('=')[1].ToString().Trim();
                            Session["Rvalue"] = QueryStringparameters[2].Split('=')[1].ToString().Trim();
                            string familymemberid = QueryStringparameters[3].Split('=')[1].ToString().Trim();
                            Session["familymemberid"] = familymemberid;
                            Session["HHSID"] = HHSId;
                            hhId.Value = HHSId;
                            hpdfid.Value = PDFId;
                            // Session["Rvalue"]= QueryStringparameters[2].Split('=')[1].ToString().Trim();
                        }

                        divgrid.Visible = true;
                        DivPAF.Visible = false;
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
                            string rowid = QueryStringparameters[3].Split('=')[1].ToString().Trim();
                            Session["rowid"] = rowid;
                            hhId.Value = HHSId;
                            hpafid.Value = PAFId;
                        }
                        divgrid.Visible = false;
                        DivPAF.Visible = true;
                        BindFamilyDetailsPAF(HHSId);
                        getPafids(hhId.Value);

                    }

                }
                //pdflink.Text= hpdfid.Value;
                //pdfremarksLink.Text = "Remarks History"; //hpdfid.Value;
                //pdfremarksLink.BackColor = System.Drawing.Color.Blue;

                Bindtoken();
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
        #region  BindEvents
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
                            lblhhname.Text = drf["Name"].ToString();

                        }
                    }
                }

            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public void Bind_Date()
        {
            DataTable dtDate = new DataTable();

            dtDate = obj.Get_PDFWisefamilydetails(ddlpdflist.SelectedValue.ToString());
            if (dtDate.Rows.Count > 0)
            {
                string dtime = dtDate.Rows[0]["MRO_Confirmation_Date"].ToString();
                lbldatetime.Text = dtime;
            }
        }
        public void Bind_DatePaf()
        {
            DataTable dtDate = new DataTable();

            dtDate = obj.Get_PDFWisefamilydetails(ddlpaflist.SelectedValue.ToString());
            if (dtDate.Rows.Count > 0)
            {
                string dtime = dtDate.Rows[0]["MRO_Confirmation_Date"].ToString();
                lbldatepafbefore.Text = dtime;
            }
        }
        public void Bind_PDFwiseDetails()
        {


            DataTable dtfamily = new DataTable();
            dtfamily = obj.Get_PDFWisefamilydetails(ddlpdflist.SelectedValue.ToString());
            if (dtfamily.Rows.Count > 0)
            {
                string flag = dtfamily.Rows[0]["MRO_Status"].ToString();
                string MRORemarks = dtfamily.Rows[0]["MRO_Remarks"].ToString();
                string PYSRemarks = dtfamily.Rows[0]["PS_Remarks"].ToString();
                string dtime = dtfamily.Rows[0]["MRO_Confirmation_Date"].ToString();

                string RROflag = dtfamily.Rows[0]["RRO_Status"].ToString();
                string RRORemarks = dtfamily.Rows[0]["RRO_Remarks"].ToString();
                string RROAddressedtime = dtfamily.Rows[0]["RRO_Conformation_Date"].ToString();

                txtremarks.Text = MRORemarks;

                hdnrowcount.Value = dtfamily.Rows.Count.ToString();
                grddisplay.DataSource = dtfamily;
                //First Grid pdf data  ViewState["DisplayData"]
                ViewState["DisplayData"] = dtfamily;
                grddisplay.DataBind();
                BindFamilyDetails(hhId.Value);
                divgrid.Visible = true;
                if (flag == "Y")
                {
                    afterapproval.Visible = true;
                    btnapprove.Visible = false;
                    btnreject.Visible = false;
                    lblremarks1.Text = MRORemarks;
                    lblststus.Text = "Approved";
                    lbldate.Text = dtime;
                    lbl_PYSStatus.Text = PYSRemarks;
                    txtremarks.Visible = false;
                    lblremarks.Visible = false;
                    btnhold.Visible = false;
                    if (RROflag == "N" || RROflag == "Y")
                    {
                        divRROApproval.Visible = true;
                        lblRROStatus.Text = RROflag == "Y" ? "Approved" : "Rejected";
                        lblRRORemarks.Text = RRORemarks;
                        lblRROAddressedDate.Text = RROAddressedtime;
                    }
                    if (RROflag == "N")
                    {
                        btnapprove.Visible = true;
                        btnreject.Visible = true;
                        txtremarks.Visible = true;
                        lblremarks.Visible = true;
                    }
                }
                else if (flag == "N" || flag == "NULL")
                {
                    btnapprove.Visible = false;
                    btnreject.Visible = false;
                    lblremarks1.Text = MRORemarks;
                    lblststus.Text = "Rejected";
                    lbldate.Text = dtime;
                    txtremarks.Visible = false;
                    lblremarks.Visible = false;
                    divRROApproval.Visible = false;
                    btnhold.Visible = false;

                }
                else
                {
                    btnapprove.Visible = true;
                    btnreject.Visible = true;
                    txtremarks.Visible = true;
                    lblremarks.Visible = true;
                    afterapproval.Visible = false;
                    divRROApproval.Visible = false;
                    lbl_PYSStatus.Text = PYSRemarks;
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
                string flag = dtfamily.Rows[0]["MRO_Status"].ToString();
                string MRORemarks = dtfamily.Rows[0]["MRO_Remarks"].ToString();
                string dtime = dtfamily.Rows[0]["MRO_Confirmation_Date"].ToString();
                txtremarksbefore.Text = MRORemarks;
                hdnrowcount.Value = dtfamily.Rows.Count.ToString();
                GridPaf.DataSource = dtfamily;
                //First Grid pdf data  ViewState["DisplayData"]
                ViewState["DisplayData"] = dtfamily;
                GridPaf.DataBind();
                BindFamilyDetailsPAF(hhId.Value);
                divgrid.Visible = false;
                if (flag == "Y")
                {
                    btnapprovePaf.Visible = false;
                    btnrejectPaf.Visible = false;
                    lblremarkspaf.Text = MRORemarks;
                    lblstatuspaf.Text = "Approved";
                    lbldatepaf.Text = dtime;
                    txtremarksbefore.Visible = false;
                    lblremarkspafbefore.Visible = false;
                }
                else
                {
                    btnapprovePaf.Visible = true;
                    btnrejectPaf.Visible = true;
                    txtremarksbefore.Visible = true;
                    lblremarkspafbefore.Visible = true;
                    afterapprovalpaf.Visible = false;
                }
            }
        }
        #endregion
        #region DropdownEvents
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
                BindFamilyDetails(hhId.Value);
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
                GridPaf.DataSource = dtfamily;
                //First Grid pdf data  ViewState["DisplayData"]
                ViewState["DisplayData"] = dtfamily;
                GridPaf.DataBind();
                // BindFamilyDetails(hhId.Value);
                BindFamilyDetails(hhId.Value);
                divgrid.Visible = false;
                btnapprove.Visible = true;
                btnreject.Visible = true;

                //if(dtfamily.Rows[0]["MRO_Status"].ToString()=="Y")
                //{
                //    //APPROVED

                //}

            }
        }
        #endregion
        #region PostBackEvents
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

            UpdateMROStatusN("N");

        }
        protected void btnrejectPaf_Click(object sender, EventArgs e)
        {

            UpdateMROStatusPaf("N");


        }





        protected void btnapprovePaf_Click(object sender, EventArgs e)
        {

            //int count = 0;
            foreach (GridViewRow row in GridPaf.Rows)
            {
                Label lblPAFID = (Label)row.FindControl("lblPAFID");
                Label lblhhsid1 = (Label)row.FindControl("lblhhsid1");
                //DropDownList ddlrelation = (DropDownList)row.FindControl("ddlrelation"); ddlrelation.SelectedValue.ToString()
                // DropDownList ddlrelation = "99";
                HiddenField hdnrowid = (HiddenField)row.FindControl("hdnrowid");

                //DataTable dtstatus = new DataTable();
                //dtstatus = obj.Update_MRO_PDF_Family_Relations(lblhhsid1.Text.ToString(), lblPAFID.Text.ToString(), hdnrowid.Value, "99");
                //if (dtstatus.Rows.Count > 0)
                //{
                //    if (dtstatus.Rows[0]["ID"].ToString() == "1")
                //    {
                //        count = count + 1;
                //    }
                //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success!','" + dtstatus.Rows[0]["Msg"].ToString() + "','success');", true);
                //    btnapprovePaf.Visible = false;
                //    btnrejectPaf.Visible = false;
                //    txtremarksbefore.Enabled = false;


                //}


                //else
                //{

                //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error','Error....','error');", true);

                //}
            }
            //if (count == GridPaf.Rows.Count)
            //{
            if (hdnesignsucces.Value == "S")
            {
                UpdateMROStatusPaf("Y");
                Bind_DatePaf();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error','Error....Please try again','error');", true);
            }
            // }
            // else
            //{
            // ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error','Error Occured while Relations Updation. Please check','error');", true);
            // }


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
        protected void btnback_Click(object sender, EventArgs e)
        {
            //string rvalue = Session["Rvalue"].ToString();
            Response.Redirect("~/Views/SesV3/MRO_list_V3.aspx");
            //Response.Redirect("~/Views/Ses/MRO_list.aspx?" + QStringEncDecrypt.Encrypt("Rvalue="+ rvalue.Trim()));
        }
        protected void lnkview_Click(object sender, EventArgs e)
        {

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

        #endregion
        #region UpdateEvents
        public string UpdateMROStatus(string Flag)
        {
            //Session["rowid"]

            string fammemberid = Session["familymemberid"].ToString();
            UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
            string UserID = portalUser.UserID.ToString().Trim();
            string response = string.Empty;

            DataTable dtstatus = new DataTable();
            dtstatus = obj.Update_MRO_PDF_Family_Status(lblhhsid.Text.ToString(), ddlpdflist.SelectedValue.ToString(), Flag.ToString(), txtremarks.Text.ToString(), fammemberid, UserID);
            if (dtstatus.Rows[0]["ID"].ToString() == "1")
            {
                //string MRORemarks = dtstatus.Rows[0]["MRO_Remarks"].ToString();Update_MRO_PDF_Family_Status
                //string dtime = dtstatus.Rows[0]["MRO_Confirmation_Date"].ToString();
                //txtremarksbefore.Text = MRORemarks;
                //ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success!','" + dtstatus.Rows[0]["Msg"].ToString() + "','success');", true);
                btnapprove.Visible = false;
                btnreject.Visible = false;
                // txtremarksbefore.Text = "Rejected";

                response = dtstatus.Rows[0]["ID"].ToString();
            }
            else
            {

                //ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error','Error....','error');", true);

                response = dtstatus.Rows[0]["ID"].ToString();
            }
            return response;
        }
        public string UpdateMROStatusPaf(string Flag)
        {
            string fammemberid = Session["familymemberid"].ToString();

            UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
            string UserID = portalUser.UserID.ToString().Trim();
            string response = string.Empty;
            DataTable dtstatus = new DataTable();
            dtstatus = obj.Update_MRO_PDF_Family_Status(lblhhid.Text.ToString(), ddlpaflist.SelectedValue.ToString(), Flag.ToString(), txtremarksbefore.Text.ToString(), fammemberid, UserID);
            if (dtstatus.Rows.Count > 0)
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success!','" + dtstatus.Rows[0]["Msg"].ToString() + "','success');", true);

            }
            else
            {

                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error','Error....','error');", true);
            }
            return response;
        }
        public string UpdateMROStatusN(string Flag)
        {
            string fammemberid = Session["familymemberid"].ToString();
            UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
            string UserID = portalUser.UserID.ToString().Trim();
            string response = string.Empty;
            DataTable dtstatus = new DataTable();
            dtstatus = obj.Update_MRO_PDF_Family_Status(lblhhsid.Text.ToString(), ddlpdflist.SelectedValue.ToString(), Flag.ToString(), txtremarks.Text.ToString(), fammemberid, UserID);
            if (dtstatus.Rows.Count > 0)
            {
                //string MRORemarks = dtstatus.Rows[0]["MRO_Remarks"].ToString();
                //string dtime = dtstatus.Rows[0]["MRO_Confirmation_Date"].ToString();
                //txtremarksbefore.Text = MRORemarks;

                btnapprove.Visible = false;
                btnreject.Visible = false;
                Bind_PDFwiseDetails();
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success!','Reject Successful','success');", true);
                // txtremarksbefore.Text = "Rejected";


            }
            else
            {

                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error','Error....','error');", true);


            }
            return response;
        }
        #endregion
        #region GridViewEvents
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
        protected void Grdlanddetails_PreRender(object sender, EventArgs e)
        {
            if (Grdlanddetails.Rows.Count > 0)
            {
                Grdlanddetails.UseAccessibleHeader = true;
                Grdlanddetails.HeaderRow.TableSection = TableRowSection.TableHeader;
                Grdlanddetails.FooterRow.TableSection = TableRowSection.TableFooter;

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

        protected void GridPaf_PreRender(object sender, EventArgs e)
        {
            if (GridPaf.Rows.Count > 0)
            {
                GridPaf.UseAccessibleHeader = true;
                GridPaf.HeaderRow.TableSection = TableRowSection.TableHeader;
                GridPaf.FooterRow.TableSection = TableRowSection.TableFooter;
            }

        }
        protected void grddisplay_RowCommand(object sender, GridViewCommandEventArgs e)
        {

            try
            {

                if (e.CommandName == "view")
                {
                    GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
                    string rowid = e.CommandArgument.ToString();

                    // Response.Redirect("~/Views/SesV2/MROConfirmation.aspx?" + QStringEncDecrypt.Encrypt("ROWID=" + rowid));
                    string PdfId = hpdfid.Value;

                    Response.Redirect("~/Views/SesV3/MROConfirmation_V3.aspx?" + QStringEncDecrypt.Encrypt("ROWID=" + rowid + "&PDFID=" + PdfId));
                }
            }
            catch (Exception ex)
            {

                ex.Message.ToString();
            }

        }

        protected void GridPaf_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {

                if (e.CommandName == "viewpaf")
                {
                    GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
                    string rowid = e.CommandArgument.ToString();

                    // Response.Redirect("~/Views/SesV2/MROConfirmation.aspx?" + QStringEncDecrypt.Encrypt("ROWID=" + rowid));
                    string pafid = hpafid.Value;

                    Response.Redirect("~/Views/SesV3/MROConfirmation_V3.aspx?" + QStringEncDecrypt.Encrypt("ROWID=" + rowid + "&PAFID=" + pafid));
                }
            }
            catch (Exception ex)
            {

                ex.Message.ToString();
            }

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
                    lblaction.Visible = false;
                    //ddlrelation.Enabled = true;
                    //ddlrelation.Enabled = true;
                    //btnapprove.Enabled = true;
                    //btnreject.Enabled = true;
                }

                // pdf Label Head logic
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
        #endregion
        public void ClearControls()
        {
            // ddlanyland.SelectedIndex = 0;
            txtsurveynumber.Text = "";
            txtarea.Text = "";

        }




        [WebMethod]
        public static string mrosign(string projectID, string PDFID, string tokenid, string Digitaltokenkeyid, string siginingtext, string hashcode, string createdby)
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


        [WebMethod]
        public static string mroApprove()
        {
            MRO_Viewfamily_V3 classobj = new MRO_Viewfamily_V3();
            //classobj.BindGrid();


            string jsonResult = "";
            try
            {

                string res = classobj.UpdateMROStatus("Y");
                if (res == "1")
                {
                    classobj.Bind_Date();
                    jsonResult = JsonConvert.SerializeObject(res);
                    jsonResult.Replace(@"\", string.Empty);
                }


            }
            catch (Exception ex)
            {
                jsonResult = JsonConvert.SerializeObject(ex.Message.ToString());
                jsonResult.Replace(@"\", string.Empty);
            }
            return jsonResult;
        }

        protected void btnapprove_Click(object sender, EventArgs e)
        {
            // int count = 0;
            // foreach (GridViewRow row in grddisplay.Rows)
            //{
            // Label lblPDFID = (Label)row.FindControl("lblPDFID");
            // Label lblhhsid = (Label)row.FindControl("lblhhsid");
            //DropDownList ddlrelation = (DropDownList)row.FindControl("ddlrelation"); ddlrelation.SelectedValue.ToString()
            // DropDownList ddlrelation = "99";
            // HiddenField hdnrowid = (HiddenField)row.FindControl("hdnrowid");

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
            // }
            //if (count == grddisplay.Rows.Count)
            //{
            //ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "ApprovePDFPAF(event);", true);
            string res = UpdateMROStatus("Y");
            if (res == "1")
            {

                Bind_Date();

                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success!','Approve successful','Success');", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error','Error....Please try again','error');", true);
            }

            //}
            //else
            //{
            //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error','Error Occured while Relations Updation. Please check','error');", true);
            //}

        }

        protected void btnapprovemain_Click(object sender, EventArgs e)
        {
            string res = UpdateMROStatus("Y");
            if (res == "1")
            {

                Bind_Date();

                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success!','Approve successful','Success');", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error','Error....Please try again','error');", true);
            }

        }

        protected void btnrejectmain_Click(object sender, EventArgs e)
        {
            UpdateMROStatusN("N");
        }
        protected void btnhold_Click(object sender, EventArgs e)
        {
            UpdateMROStatusN("W");
        }

        protected void btnedit_Click(object sender, EventArgs e)
        {
            string pdfid = ddlpdflist.SelectedValue.ToString();
            // Session["RRO_PDFID"] = pdfid;            
            string Url = "~/Views/SesV3/EditPDFHeadDetails.aspx?" + QStringEncDecrypt.Encrypt("PDFID=" + pdfid);
            Response.Redirect(Url, true);
        }
        #region Modal popup 
        //developed by Anand   19-09-2023//
        protected void pdfremarksLink_Click(object sender, EventArgs e)
        {
            string pdfid = hpdfid.Value; // pdfremarksLink.Text;
            Get_PDFWiseOfficerRemarks(pdfid);
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "ModalShow", "$('#pdfwisemodal').modal('show');", true);

        }
        public void Get_PDFWiseOfficerRemarks(string pdfid)
        {
            try
            {
                UsersBAL objbal = new UsersBAL();
                DataTable dt = objbal.Get_PDFWiseOfficerRemarks(pdfid);
                grdpdfwiseofficerremarks.DataSource = dt;
                grdpdfwiseofficerremarks.DataBind();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void btnineligiblemain_Click(object sender, EventArgs e)
        {
            UpdateMROStatusN("W");
        }


        #endregion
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
    }
}