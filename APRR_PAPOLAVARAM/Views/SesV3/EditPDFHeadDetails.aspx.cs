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
    public partial class EditPDFHeadDetails : System.Web.UI.Page
    {
        sesDropdownBal obj = new sesDropdownBal();
        protected void Page_Load(object sender, EventArgs e)
        {
            UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
            if (portalUser != null)
            {
                string UserId = string.Empty;

                UserId = portalUser.UserID.ToString();
                hdnuserid.Value = UserId;

            }
           
            if (!IsPostBack)
            {
                //query string session values coming from MRO_Viewfamily_V3.aspx page
                if (Request.QueryString["?enc"] != "")
                {
                    string encryptedqstring = Request.QueryString["?enc"].Replace(" ", "+");
                    string path = QStringEncDecrypt.Decrypt(encryptedqstring);
                    if (path.Contains("PDFID"))
                    {

                        string[] QueryStringparameters = path.Split(new char[] { '&' });
                        if (QueryStringparameters != null)
                        {
                            Session["PDFID"] = QueryStringparameters[0].Split('=')[1].ToString().Trim();
                            hdnpdfid.Value = Session["PDFID"].ToString();

                        }

                    }
                }
                BindPdfFamilydetails();
                BindPDFNames(hdnpdfid.Value);
            }
        }
        //Bind grid(grdpdfdetails) by sending pdfid as parameter which is coming from session  
        public void BindPdfFamilydetails()
        {
            try
            {
                DataTable dtfamily = new DataTable();
                dtfamily = obj.Get_PDFWisefamilydetails(hdnpdfid.Value);
                grdpdfdetails.DataSource = dtfamily;
                grdpdfdetails.DataBind();

            }
            catch(Exception ex)
            {
                throw ex;
            }
        }
        //PDF Head Dropdown(pdfheadddl) binding by sending pdfid as parameter
        public void BindPDFNames(string pdfid)
        {
            try
            {
              
                DataTable dthabitations = obj.Get_PDFWisefamilydetails(pdfid);
                if (dthabitations.Rows.Count > 0)
                {
                    pdfheadddl.DataSource = dthabitations;
                    pdfheadddl.DataTextField = "NAME";
                    pdfheadddl.DataValueField = "FamilymemberID";
                    //pdfheadddl.DataSource = "Age";
                    pdfheadddl.DataBind();
                    for(int i=0; i< pdfheadddl.Items.Count; i++)
                    {
                        ListItem item = pdfheadddl.Items[i];
                        item.Attributes["Age"] = dthabitations.Rows[i]["As On PNDate"].ToString();
                    }
                }
                pdfheadddl.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "00"));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

       
        //Update button which sends pdfid(coming from sessions),pdfhead(selected item in dropdown),userid(coming from portal user)
        protected void btnsubmit_Click(object sender, EventArgs e)
        {
            try
            {
                UsersBAL objBal = new UsersBAL();
                objBal.Update_SES_PDFHead_Details(hdnpdfid.Value, pdfheadddl.SelectedItem.Value, hdnuserid.Value);
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success','Update PDF Head Details Successfully','success');", true);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void btnback_Click(object sender, EventArgs e)
        {
            UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
            if (portalUser != null && portalUser.UserID.ToUpper().Contains("TAH"))
            {
                Response.Redirect("~/Views/SeSV3/MRO_Viewfamily_V3.aspx?" + QStringEncDecrypt.Encrypt("HHSID=" + Session["HHSID"].ToString() + "&PDFID=" + Session["PDFID"].ToString() + "&Rvalue=PDF&RowID=" + Session["Rvalue"].ToString()));
            }

            if (portalUser != null && portalUser.UserID.ToUpper().Contains("RRO"))
           {
                Response.Redirect("~/Views/SeSV3/RRO_Viewfamily_V3.aspx?" + QStringEncDecrypt.Encrypt("HHSID=" + Session["HHSID"] + "&PDFID=" + Session["PDFID"].ToString()));

            }
        

        }

        // pdf Label Head logic by RR
        protected void grdpdfdetails_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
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
            }
        }
    }
}