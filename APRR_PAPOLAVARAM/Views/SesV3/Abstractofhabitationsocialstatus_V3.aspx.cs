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
using System.Web.Services;
using Newtonsoft.Json;
using System.Web.Script.Serialization;

namespace APRR_PAPOLAVARAM.Views.SesV3
{
    public partial class Abstractofhabitationsocialstatus_V3 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["PortalUser"] == null)
            {
                Response.Redirect("/APRRPACK/Views/Login.aspx");
            }
            else
            {
                GetHabitationsSocialStatus();

                GetRRSchemeProforma();
            }
        }

        #region Data Binding Methods
        private void GetHabitationsSocialStatus()
        {
            try
            {
                sesDropdownBal obj = new sesDropdownBal();
                DataTable dt = obj.GetAbstractOfHabitationsSocialstatus();
                if (dt.Rows.Count > 0)
                {
                    gvhabitationSS.DataSource = dt;
                    gvhabitationSS.DataBind();
                    Session["Habitationsocialstatus"] = dt;
                }
                else
                {
                    gvhabitationSS.DataSource = null;
                    gvhabitationSS.DataBind();

                }
            }
            catch (Exception ex)
            {

                ex.Message.ToString();
            }

        }

        private void GetRRSchemeProforma()
        {
            try
            {
                sesDropdownBal obj = new sesDropdownBal();
                DataTable dt = obj.GetRRSchemeProforma();
                if (dt.Rows.Count > 0)
                {
                    grdschemeproforma.DataSource = dt;
                    grdschemeproforma.DataBind();
                    Session["RRSchemeproforma"] = dt;
                }
                else
                {
                    grdschemeproforma.DataSource = null;
                    grdschemeproforma.DataBind();

                }
            }
            catch (Exception ex)
            {

                ex.Message.ToString();
            }






        }

        #endregion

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
        protected void grdschemeproforma_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "ROWID")
            {
                string cmdarg = e.CommandArgument.ToString();
                //Response.Redirect("~/Views/SesV2/sesview.aspx?" + QStringEncDecrypt.Encrypt("ROWID=" + RowID));

                string url = "../SesV3/XFormGenaration.aspx?" + QStringEncDecrypt.Encrypt("aadhar=" + cmdarg);
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "window.open('" + url + "','_blank')", true);
                //Response.Redirect(url);
            }
        }
        #endregion

        #region Postback Events
        protected void btnview_Click(object sender, EventArgs e)
        {
            string Url = "DownloadSchemaproforma_V3.aspx?" + Session["Habitationsocialstatus"].ToString() + Session["RRSchemeproforma"].ToString();
            Response.Redirect(Url, true);
        }

        protected void btngenerateschemeproforma_Click(object sender, EventArgs e)
        {
            divproforma.Visible = true;
            divproformabutton.Visible = false;


        }

        #endregion
    }
}

