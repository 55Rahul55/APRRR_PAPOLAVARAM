using APRR_PAPOLAVARAM.Utillities;
using System;
using System.Data;
using BAL;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DAL;
using System.Web.Services;

namespace APRR_PAPOLAVARAM.Views.SesV3
{
    public partial class AbstractofhabitationsocialstatusBenificaryEdit_V3 : System.Web.UI.Page
    {
       
        protected void Page_Load(object sender, EventArgs e)
        {
           

            if (!IsPostBack)
            {
                if (Request.QueryString["?enc"] != "")
                {
                    string HHSId = string.Empty;
                    string PDFId = string.Empty;
                    string PAFId = string.Empty;
                    string Aadhar = string.Empty;
                    string encryptedqstring = Request.QueryString["?enc"].Replace(" ", "+");
                    string path = QStringEncDecrypt.Decrypt(encryptedqstring);


                    if (path.Contains("HHSID") && path.Contains("PDFID"))
                    {

                        string[] QueryStringparameters = path.Split(new char[] { '&' });
                        if (QueryStringparameters != null)
                        {
                            HHSId = QueryStringparameters[0].Split('=')[1].ToString().Trim();
                            PDFId = QueryStringparameters[1].Split('=')[1].ToString().Trim();
                            Aadhar = QueryStringparameters[2].Split('=')[1].ToString().Trim();

                            hdnHHSID.Value = HHSId;
                            hdnPDFID.Value = PDFId;
                            hdnAdhar.Value = Aadhar;

                        }

                    }

                }
                GetPAFDetails();
            }
        }

        #region Data Binding Methods
        private void GetPAFDetails()
        {
            try
            {
                UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
                string UserID = portalUser.UserID.ToString();
                sesDropdownBal obj = new sesDropdownBal();
                DataTable dtpdfDetails = obj.GetPDFDetails(hdnPDFID.Value);
                DataTable dtColonyDetails = obj.Get_ColonyDetails(UserID);
                if (dtpdfDetails != null && dtpdfDetails.Rows.Count > 0)
                {
                    // binding to gridview
                    grdPDFDetails.DataSource = dtpdfDetails;
                    grdPDFDetails.DataBind();
                }

                //binding the colony details ColonyID ,ColonyFullName
                if (dtColonyDetails != null && dtColonyDetails.Rows.Count > 0)
                {
                    ddlColonyDetails.DataSource = dtColonyDetails;
                    ddlColonyDetails.DataTextField = "ColonyFullName";
                    ddlColonyDetails.DataValueField = "ColonyID";
                    ddlColonyDetails.DataBind();
                    ddlColonyDetails.Items.Insert(0, new ListItem("--  Select  --", ""));
                }

                // binding the Plot Details & bank & benefit details 
                foreach (DataRow dr in dtpdfDetails.Rows)
                {
                    if (dr["RelationDesc"].ToString().ToLower() == "self")
                    {
                        txtAccoutNo.Text = dr["BANK_ACCOUNT"].ToString();
                        txtBankName.Text = dr["NameOfTheBank"].ToString();
                        txtIFSC.Text = dr["IFSC"].ToString();
                        txtBranchName.Text = dr["NAME_OF_BANK_BRANCH"].ToString();

                        txtPLotID.Text = dr["PlotID"].ToString();
                        txtEast.Text = dr["East"].ToString();
                        txtWest.Text = dr["West"].ToString();
                        txtNorth.Text = dr["North"].ToString();
                        txtSouth.Text = dr["South"].ToString();
                        ddlColonyDetails.SelectedValue = dr["ColonyName"].ToString();

                        txtCattlePayment.Text = dr["cattle_payment"].ToString();
                        txtonetimeAllowance.Text = dr["PDF_Allowance"].ToString();
                        txtorResettlement.Text = dr["PDF_Resetellment"].ToString();
                        txtTransportAllowance.Text = dr["PDF_Transport"].ToString();
                        txtAnnuity.Text = dr["PDF_Annuity"].ToString();
                        txtScstAllowance.Text = dr["SCST_allowance"].ToString();
                        txtTraderAmount.Text = dr["PDF_Traders"].ToString();
                        txtTotalAmount.Text = dr["TotalBenefits"].ToString();
                        hdnTotalAmount.Value = txtTotalAmount.Text;

                        txtRemarks.Text = !string.IsNullOrEmpty(dr["RRO_Remarks"].ToString()) ? dr["RRO_Remarks"].ToString() : "";
                        divGenerateFormX.Visible = dr["RRO_Status"].ToString() == "Y" ? true : false;

                    }
                }


            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region Postback Events
       
        protected void btnback_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Views/SeSV3/AbstractofhabitationsocialstatusLatest_V3.aspx");
        }
        protected void lnkdelete_Click(object sender, EventArgs e)
        {
            try
            {
                UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
                string UserID = portalUser.UserID.ToString();
                GridViewRow row = (GridViewRow)((LinkButton)sender).NamingContainer;
                string remarks = (row.FindControl("txtRemarks") as TextBox).Text;
                hdnPDFID.Value = (row.FindControl("PDFID") as Label).Text;
                string familymember = (row.FindControl("FamilyMemberID") as HiddenField).Value;// "186506";
                if (string.IsNullOrEmpty(remarks))
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error','Please enter the remarks in order to remove','error');", true);
                }
                else
                {
                    sesDropdownBal obj = new sesDropdownBal();
                    DataTable dtpdfDetails = obj.UpdatePDFRROConfirmation(hdnPDFID.Value, familymember, remarks, UserID);
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success','Member Removed Successfully','success');", true);
                    GetPAFDetails();
                }


            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void btnRROapprove_Click(object sender, EventArgs e)
        {
            try
            {
                sesRROApproveParams objsesRROApproveParams = new sesRROApproveParams();
                UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
                string UserID = portalUser.UserID.ToString();

                if (!string.IsNullOrEmpty(txtRemarks.Text))
                {
                    objsesRROApproveParams.HHSID = hdnHHSID.Value;
                    objsesRROApproveParams.PDFID = hdnPDFID.Value;
                    // Bank Details
                    objsesRROApproveParams.Bank_Name = txtBankName.Text;
                    objsesRROApproveParams.BranchName = txtBranchName.Text;
                    objsesRROApproveParams.IFSC_Code = txtIFSC.Text;
                    objsesRROApproveParams.AccountNo = txtAccoutNo.Text;
                    // Plot Details
                    objsesRROApproveParams.PlotID = txtPLotID.Text;
                    objsesRROApproveParams.ColonyName = ddlColonyDetails.SelectedItem.Value;
                    objsesRROApproveParams.East = txtEast.Text;
                    objsesRROApproveParams.West = txtWest.Text;
                    objsesRROApproveParams.North = txtNorth.Text;
                    objsesRROApproveParams.South = txtSouth.Text;
                    //Other Benefit Details
                    objsesRROApproveParams.PaymentOfCattleAndPrettyShops = hdnIsCattle.Value == "1" ? txtCattlePayment.Text : "0";
                    objsesRROApproveParams.OneTimeAssistanceAllowance = hdnIsAssitance.Value == "1" ? txtonetimeAllowance.Text : "0";
                    objsesRROApproveParams.TransportationAllowance = hdnIsTransport.Value == "1" ? txtTransportAllowance.Text : "0";
                    objsesRROApproveParams.OneTimeResettlementAllowance = hdnIsResettlement.Value == "1" ? txtorResettlement.Text : "0";
                    objsesRROApproveParams.ChoiceOfAnnuity = hdnIsAnnuity.Value == "1" ? txtAnnuity.Text : "0";
                    objsesRROApproveParams.SpecialProvisionForSCOrST = hdndelprovisionforscst.Value == "1" ? txtScstAllowance.Text : "0";
                    objsesRROApproveParams.PaymentToArtisansAndSmallTraders = hdnIsTraderAmount.Value == "1" ? txtTraderAmount.Text : "0";
                    objsesRROApproveParams.TotalBenefitAmount = hdnTotalAmount.Value;

                    objsesRROApproveParams.Remarks = txtRemarks.Text;
                    objsesRROApproveParams.CreatedBy = UserID;

                    // Saving the details
                    sesDropdownBal obj = new sesDropdownBal();
                    DataTable dtpdfDetails = obj.updatePDFRROApprovedetails(objsesRROApproveParams);
                    if (dtpdfDetails != null && dtpdfDetails.Rows.Count > 0)
                    {
                        if (dtpdfDetails.Rows[0]["ID"].ToString() == "1")
                        {
                            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success','Submitted successfully','success');", true);
                        }
                        else if (dtpdfDetails.Rows[0]["ID"].ToString() == "2")
                        {
                            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Warning','PDF Details not found','warning');", true);
                        }
                        else if (dtpdfDetails.Rows[0]["ID"].ToString() == "0")
                        {
                            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Error('Success','Error Occured while Processing ur request','error');", true);
                        }
                    }
                    //ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success','Submitted successfully','success');", true);

                }
                else
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error','Please Enter Remarks','error');", true);
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void btnGenerateFormX_Click(object sender, EventArgs e)
        {
            try
            {
                string url = "../XFormGenaration.aspx?" + QStringEncDecrypt.Encrypt("aadhar=" + hdnAdhar.Value);
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "window.open('" + url + "','_blank')", true);

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        #endregion

        #region Grid View Events

        protected void grdPDFDetails_PreRender(object sender, EventArgs e)
        {
            if (grdPDFDetails.Rows.Count > 0)
            {
                grdPDFDetails.UseAccessibleHeader = true;
                grdPDFDetails.HeaderRow.TableSection = TableRowSection.TableHeader;
                grdPDFDetails.FooterRow.TableSection = TableRowSection.TableFooter;

            }
        }

        protected void grdPDFDetails_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        }
        #endregion

    }
}
