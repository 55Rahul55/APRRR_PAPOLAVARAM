using System;
using System.Collections.Generic;
using System.Linq;
using BAL;
using DAL;
using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using APRR_PAPOLAVARAM.Utillities;
using System.Configuration;
using System.IO;
using System.Text.RegularExpressions;
using iTextSharp.text;
using iTextSharp.text.html.simpleparser;
using iTextSharp.text.pdf;
using Newtonsoft.Json;

namespace APRR_PAPOLAVARAM.Views.SesV3
{
    public partial class DownloadSchemaproforma_V3 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

            DataTable dtprint = Session["Habitationsocialstatus"] as DataTable;
            gvhabitationSS.DataSource = dtprint;
            gvhabitationSS.DataBind();
             DataTable dtprint2 = Session["RRSchemeproforma"] as DataTable;
            grdschemeproforma.DataSource = dtprint2;
            grdschemeproforma.DataBind();
        }

        #region Grid View Events
        decimal TotalPDF_SC = 0;
        decimal TotalPDF_ST = 0;
        decimal TotalPDF_Others = 0;
        decimal TotalPAF_SC = 0;
        decimal TotalPAF_ST = 0;
        decimal TotalPAF_Others = 0;
        protected void gvhabitationSS_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    TotalPDF_SC += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "PDF_SC"));
                    TotalPDF_ST += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "PDF_St"));
                    TotalPDF_Others += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "PDF_OTHERPDF"));

                    TotalPAF_SC += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "PAF_SC"));
                    TotalPAF_ST += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "PAF_St"));
                    TotalPAF_Others += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "PAF_OTHERPAF"));
                }
                if (e.Row.RowType == DataControlRowType.Footer)
                {
                    Label lbltotalpdfsc = (Label)e.Row.FindControl("lbltotalpdfsc");
                    lbltotalpdfsc.Text = TotalPDF_SC.ToString();
                    Label lbltotalpdfst = (Label)e.Row.FindControl("lbltotalpdfst");
                    lbltotalpdfst.Text = TotalPDF_ST.ToString();
                    Label lbltotalpdfothers = (Label)e.Row.FindControl("lbltotalpdfothers");
                    lbltotalpdfothers.Text = TotalPDF_Others.ToString();



                    Label lbltotalpafsc = (Label)e.Row.FindControl("lbltotalpafsc");
                    lbltotalpafsc.Text = TotalPAF_SC.ToString();
                    Label lbltotalpafst = (Label)e.Row.FindControl("lbltotalpafst");
                    lbltotalpafst.Text = TotalPAF_ST.ToString();
                    Label lbltotalpafothers = (Label)e.Row.FindControl("lbltotalpafothers");
                    lbltotalpafothers.Text = TotalPAF_Others.ToString();
                }
            }
            catch (Exception Ex)
            {

                throw Ex;
            }
        }

        decimal totalpdfallowance = 0;
        decimal totalpdftransport = 0;
        decimal totalcattlepayment = 0;
        decimal totalpdftraders = 0;
        decimal totalpdfresettlement = 0;
        decimal totalpdfannuity = 0;
        decimal totalscstallowance = 0;
        decimal rightbottomtotal = 0;
        protected void grdschemeproforma_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                totalpdfallowance += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "PDF_Allowance"));
                totalpdftransport += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "PDF_Transport"));
                totalcattlepayment += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "cattle_payment"));
                totalpdftraders += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "PDF_tradesrs"));
                totalpdfresettlement += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "PDF_Resetellment"));
                totalpdfannuity += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "PDF_Annuity"));
                totalscstallowance += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "SCST_allowance"));
                rightbottomtotal += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "TotalBenefts"));
            }


            if (e.Row.RowType == DataControlRowType.Footer)
            {


                Label lbltotalpdfallowance = (Label)e.Row.FindControl("lbltotalpdfallowance");
                lbltotalpdfallowance.Text = totalpdfallowance.ToString();


                Label lbltotalpdftransport = (Label)e.Row.FindControl("lbltotalpdftransport");
                lbltotalpdftransport.Text = totalpdftransport.ToString();


                Label lbltotalcattlepayment = (Label)e.Row.FindControl("lbltotalcattlepayment");
                lbltotalcattlepayment.Text = totalcattlepayment.ToString();



                Label lbltotalpdftraders = (Label)e.Row.FindControl("lbltotalpdftraders");
                lbltotalpdftraders.Text = totalpdftraders.ToString();


                Label lbltotalpdfresettlement = (Label)e.Row.FindControl("lbltotalpdfresettlement");
                lbltotalpdfresettlement.Text = totalpdfresettlement.ToString();


                Label lbltotalpdfannuity = (Label)e.Row.FindControl("lbltotalpdfannuity");
                lbltotalpdfannuity.Text = totalpdfannuity.ToString();



                Label lbltotalscstallowance = (Label)e.Row.FindControl("lbltotalscstallowance");
                lbltotalscstallowance.Text = totalscstallowance.ToString();


                Label lblrightbottomtotal = (Label)e.Row.FindControl("lblrightbottomtotal");
                lblrightbottomtotal.Text = rightbottomtotal.ToString();

            }



        }
        #endregion
        protected void Button1_Click(object sender, EventArgs e)
        {
            string Url = "Abstractofhabitationsocialstatus_V3.aspx?";
            Response.Redirect(Url, true);
        }
    }
}