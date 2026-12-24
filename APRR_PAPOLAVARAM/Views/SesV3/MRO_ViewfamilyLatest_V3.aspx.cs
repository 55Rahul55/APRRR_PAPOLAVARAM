using APRR_PAPOLAVARAM.Utillities;
using BAL;
using DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace APRR_PAPOLAVARAM.Views.SesV3
{
    public partial class MRO_ViewfamilyLatest_V3 : System.Web.UI.Page
    {
        sesDropdownBal obj = new sesDropdownBal();
        protected void Page_Load(object sender, EventArgs e)
        {
            string HHSId = "";//"HH79404776673620200229071248753";
            hhId.Value = HHSId;
            hhId.Value = HHSId;
            string PDFId = "";// "PDF225235";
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
                            hhId.Value = HHSId;
                            hpdfid.Value = PDFId;
                            // Session["Rvalue"]= QueryStringparameters[2].Split('=')[1].ToString().Trim();
                        }

                        divgrid.Visible = true;

                        BindFamilyDetails(HHSId);
                        getPdfids(HHSId);

                    }


                }
               
                //divgrid.Visible = true;

                //BindFamilyDetails(HHSId);
                //getPdfids(HHSId);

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
        public void Bind_PDFwiseDetails()
        {
            DataTable dtfamily = new DataTable();

            dtfamily = obj.Get_PDFWisefamilydetails(ddlpdflist.SelectedValue.ToString());
            if (dtfamily.Rows.Count > 0)
            {
                string flag = dtfamily.Rows[0]["MRO_Status"].ToString();
                string MRORemarks = dtfamily.Rows[0]["MRO_Remarks"].ToString();
                string dtime = dtfamily.Rows[0]["MRO_Confirmation_Date"].ToString();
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
                    btnapprove.Visible = false;
                    btnreject.Visible = false;
                    lblremarks1.Text = MRORemarks;
                    lblststus.Text = "Approved";
                    lbldatetime.Text = dtime;
                    txtremarks.Visible = false;
                    lblremarks.Visible = false;
                }
                else if (flag == "N" || flag == "NULL")
                {
                    btnapprove.Visible = false;
                    btnreject.Visible = false;
                    lblremarks1.Text = MRORemarks;
                    lblststus.Text = "Rejected";
                    lbldatetime.Text = dtime;
                    txtremarks.Visible = false;
                    lblremarks.Visible = false;

                }
                else
                {
                    btnapprove.Visible = true;
                    btnreject.Visible = true;
                    txtremarks.Visible = true;
                    lblremarks.Visible = true;
                    afterapproval.Visible = false;
                }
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
                //BindFamilyDetails(hhId.Value);
                divgrid.Visible = true;
                btnapprove.Visible = true;
                btnreject.Visible = true;

                //if(dtfamily.Rows[0]["MRO_Status"].ToString()=="Y")
                //{
                //    //APPROVED

                //}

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
       
        protected void lblaction_Click(object sender, EventArgs e)
        {
            GridViewRow row = (sender as LinkButton).NamingContainer as GridViewRow;
            DataTable dtdelete = ViewState["DisplayData"] as DataTable;
            dtdelete.Rows.RemoveAt(row.RowIndex);
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success','Deleted Successfully','success');", true);
            grddisplay.DataSource = dtdelete;
            grddisplay.DataBind();
        }         
        public string UpdateMROStatus(string Flag)
        {

            UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
            string UserID = portalUser.UserID.ToString().Trim();
            string response = string.Empty;
            DataTable dtstatus = new DataTable();
            if (txtremarks.Text == "")
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error','Please Enter Remarks','error');", true);
                
            }
            dtstatus = obj.Update_MRO_PDF_Family_Status(lblhhsid.Text.ToString(), ddlpdflist.SelectedValue.ToString(), Flag.ToString(), txtremarks.Text.ToString(), UserID);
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
        protected void btnback_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Views/SesV3/MRO_list_V3.aspx");
        }
        protected void btnapprove_Click(object sender, EventArgs e)
        {
            UpdateMROStatus("Y");
            Bind_Date();
            Bind_PDFwiseDetails();
        }
        protected void btnreject_Click(object sender, EventArgs e)
        {
           
                UpdateMROStatus("N");
            
           
           
        }
    }
}