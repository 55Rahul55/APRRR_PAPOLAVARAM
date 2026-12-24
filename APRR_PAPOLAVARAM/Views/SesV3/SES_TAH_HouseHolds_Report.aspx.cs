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
    public partial class SES_TAH_HouseHolds_Report : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Get_TAH_HHS_Report();
            }
        }

        public void Get_TAH_HHS_Report()
        {
            try
            {
                UsersBAL objbal = new UsersBAL();
                DataTable dt = objbal.Get_Tah_HHS_Report();
                gdvTahHHReport.DataSource = dt;
                gdvTahHHReport.DataBind();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        int totalhousehold = 0;
        int totalmembers = 0;
        int transfered = 0;
        int addressed = 0;
        int pspendingHHS = 0;
        int pspendingmembers = 0;
        int tahapprovedpdfcount = 0;
        int totalpdfcnt = 0;
        int pendingpdfcnt = 0;
        int pdfreceivedcnt = 0;
        int rroapprovedcnt = 0;
        int pendingpdfsarrrocnt = 0;
        int rrorejectedcnt = 0;
        int tahineligiblecnt = 0;
        int rroineligiblecnt = 0;
        protected void gdvTahHHReport_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    totalhousehold += Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "Total_NoOf_HouseHolds"));
                    totalmembers += Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "Total_Family_Members"));
                    transfered += Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "PS_Transferd_Tah_Households"));
                    addressed += Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "PS_Addressed_Family_Members"));
                    pspendingHHS += Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "Pending_HouseHolds_PS"));
                    pspendingmembers += Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "Pending_FamilyMember_PS"));
                    tahapprovedpdfcount += Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "TahApprovedPdfCount"));
                    totalpdfcnt += Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "TotalPdfCount"));
                    pendingpdfcnt += Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "PendingPDFs"));
                    pdfreceivedcnt += Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "PdfReceivedfromtah"));
                    rroapprovedcnt += Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "RROApproved"));

                    rrorejectedcnt += Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "RRORejected"));
                    pendingpdfsarrrocnt += Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "PendingPDFsarRRO"));

                    tahineligiblecnt += Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "TahIneligiblePdfCount"));
                    rroineligiblecnt += Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "RROineligible"));
                }
                if (e.Row.RowType == DataControlRowType.Footer)
                {
                    Label lblhouseholdcnt = (Label)e.Row.FindControl("lblNoofHouseHoldsfooter");
                    lblhouseholdcnt.Text = totalhousehold.ToString();
                    Label lbltotalmembers = (Label)e.Row.FindControl("lbltotalfamMembersfooter");
                    lbltotalmembers.Text = totalmembers.ToString();
                    Label lblTransferedcnt = (Label)e.Row.FindControl("lblPsTransferedHHSfooter");
                    lblTransferedcnt.Text = transfered.ToString();
                    Label lblAddressedcnt = (Label)e.Row.FindControl("lblTahAddressedfooter");
                    lblAddressedcnt.Text = addressed.ToString();
                    Label lblPSPendinghhscnt = (Label)e.Row.FindControl("lblPSPendingHHSfooter");
                    lblPSPendinghhscnt.Text = pspendingHHS.ToString();
                    Label lblPSPendingmemberscnt = (Label)e.Row.FindControl("lblPSPendingMembersfooter");
                    lblPSPendingmemberscnt.Text = pspendingmembers.ToString();
                    Label llblTahApprovedcnt = (Label)e.Row.FindControl("llblTahApprovedfooter");
                    llblTahApprovedcnt.Text = tahapprovedpdfcount.ToString();
                    Label lbltotalgeneratepdfcnt = (Label)e.Row.FindControl("llblTotalpdfcountfooter");
                    lbltotalgeneratepdfcnt.Text = totalpdfcnt.ToString();
                    Label lblpendingpdfcnt = (Label)e.Row.FindControl("lbltotalpendingpdffooter");
                    lblpendingpdfcnt.Text = pendingpdfcnt.ToString();
                    Label lblpdfreceivedcnt = (Label)e.Row.FindControl("lbltotalpdfreceivedfromtahfooter");
                    lblpdfreceivedcnt.Text = pdfreceivedcnt.ToString();
                    Label lblrroapprovedcnt = (Label)e.Row.FindControl("lbltotalrroapprovedfooter");
                    lblrroapprovedcnt.Text = rroapprovedcnt.ToString();
                    Label lblrrorejectedcnt = (Label)e.Row.FindControl("lbltotalrrorejectedfooter");
                    lblrrorejectedcnt.Text = rrorejectedcnt.ToString();
                    Label lblpendingpdfsarrrocnt = (Label)e.Row.FindControl("lbltotalpendingpdfsarrrofooter");
                    lblpendingpdfsarrrocnt.Text = pendingpdfsarrrocnt.ToString();


                    Label llblTahIneligiblefooter = (Label)e.Row.FindControl("llblTahIneligiblefooter");
                    llblTahIneligiblefooter.Text = tahineligiblecnt.ToString();
                    Label lbltotalrroeligiblefooter = (Label)e.Row.FindControl("lbltotalrroeligiblefooter");
                    lbltotalrroeligiblefooter.Text = rroineligiblecnt.ToString();

                }
            }
            catch (Exception Ex)
            {

                throw Ex;
            }
        }

        protected void gdvTahHHReport_PreRender(object sender, EventArgs e)
        {
            if (gdvTahHHReport.Rows.Count > 0)
            {
                gdvTahHHReport.UseAccessibleHeader = true;
                gdvTahHHReport.HeaderRow.TableSection = TableRowSection.TableHeader;
                gdvTahHHReport.FooterRow.TableSection = TableRowSection.TableFooter;

            }
        }
    }
}