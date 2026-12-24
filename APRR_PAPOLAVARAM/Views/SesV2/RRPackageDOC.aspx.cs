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

namespace APRR_PAPOLAVARAM.Views.SesV2
{
    public partial class RRPackageDOC : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

           
            GetAllTableFormats();
        }

        private void GetAllTableFormats()
        {//grdtbl4
            try
            {
                sesDropdownBal obj = new sesDropdownBal();
                DataSet dS = obj.GetAllTableFormats();
                if (dS.Tables[0].Rows.Count > 0)
                {
                    gvhabitationSS.DataSource = dS.Tables[0];
                    gvhabitationSS.DataBind();
                }
                else
                {
                    gvhabitationSS.DataSource = null;
                    gvhabitationSS.DataBind();

                }


                if (dS.Tables[1].Rows.Count > 0)
                {
                    gvtable3.DataSource = dS.Tables[1];
                    gvtable3.DataBind();
                }
                else
                {
                    gvtable3.DataSource = null;
                    gvtable3.DataBind();

                }


                if (dS.Tables[1].Rows.Count > 0)
                {
                    grdtbl6.DataSource = dS.Tables[1];
                    grdtbl6.DataBind();
                }
                else
                {
                    grdtbl6.DataSource = null;
                    grdtbl6.DataBind();

                }


                if (dS.Tables[2].Rows.Count > 0)
                {
                    grdtbl4.DataSource = dS.Tables[2];
                    grdtbl4.DataBind();
                }
                else
                {
                    grdtbl4.DataSource = null;
                    grdtbl4.DataBind();

                }


                if (dS.Tables[3].Rows.Count > 0)
                {
                    grdtbl5.DataSource = dS.Tables[3];
                    grdtbl5.DataBind();
                }
                else
                {
                    grdtbl5.DataSource = null;
                    grdtbl5.DataBind();

                }

                if (dS.Tables[4].Rows.Count > 0)
                {
                    grdtbl7.DataSource = dS.Tables[4];
                    grdtbl7.DataBind();
                }
                else
                {
                    grdtbl7.DataSource = null;
                    grdtbl7.DataBind();

                }

            }
            catch (Exception ex)
            {

                ex.Message.ToString();
            }

        }


      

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



        decimal Totalcost = 0;
        protected void grdtbl6_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    Totalcost += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "Cost"));
                    
                }
                if (e.Row.RowType == DataControlRowType.Footer)
                {
                    Label lbltotalcost = (Label)e.Row.FindControl("lbltotalcost");
                    lbltotalcost.Text = Totalcost.ToString();
                   
                }
            }
            catch (Exception Ex)
            {

               Ex.Message.ToString();
            }
        }

      
     

        decimal TotalareainAcs = 0;
        protected void grdtbl4_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    TotalareainAcs += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "AreaReq"));

                }
                if (e.Row.RowType == DataControlRowType.Footer)
                {
                    Label lbltotalareainacs = (Label)e.Row.FindControl("lbltotalareainacs");
                    lbltotalareainacs.Text = TotalareainAcs.ToString();

                }
            }
            catch (Exception Ex)
            {

                Ex.Message.ToString();
            }

        }


        decimal totalpdfsgrd5 = 0;
        decimal totalrategrd5 = 0;
        decimal totalcostgrd5 = 0;
        protected void grdtbl5_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    totalpdfsgrd5 += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "NoofPdfs"));
                    totalrategrd5 += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "Rate"));
                    totalcostgrd5 += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "TotalCost"));


                }
                if (e.Row.RowType == DataControlRowType.Footer)
                {
                    Label lbltotalpdfs = (Label)e.Row.FindControl("lbltotalpdfs");
                    lbltotalpdfs.Text = totalpdfsgrd5.ToString();


                    Label lbltotalrategrd5 = (Label)e.Row.FindControl("lbltotalrategrd5");
                    lbltotalrategrd5.Text = totalrategrd5.ToString();

                    Label lbltotalcostgrd5 = (Label)e.Row.FindControl("lbltotalcostgrd5");
                    lbltotalcostgrd5.Text = totalcostgrd5.ToString();


                }
            }
            catch (Exception Ex)
            {

                Ex.Message.ToString();
            }
        }

        protected void btnprint_Click(object sender, EventArgs e)
        {
            Session["sign"] = txtsign.Text;
            string url = "PrintTables.aspx";//~/Views/SesV2/PrintNew   //PrintTables
            Page.ClientScript.RegisterStartupScript(this.GetType(),"openwindow", "window.open('"+url+"','_newtab');",true);
        }


        decimal Totalarea = 0;
        protected void gvtable3_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    Totalarea += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "Area"));

                }
                if (e.Row.RowType == DataControlRowType.Footer)
                {
                    Label lbltotarea = (Label)e.Row.FindControl("lbltotarea");
                    lbltotarea.Text = Totalarea.ToString();


                }
            }
            catch (Exception Ex)
            {

                Ex.Message.ToString();
            }
        }


        decimal totalamountcost = 0;
        protected void grdtbl7_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    totalamountcost += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "Amount"));

                }
                if (e.Row.RowType == DataControlRowType.Footer)
                {
                    Label lbltotalamountcost = (Label)e.Row.FindControl("lbltotalamountcost");
                    lbltotalamountcost.Text = totalamountcost.ToString();


                }
            }
            catch (Exception Ex)
            {

                Ex.Message.ToString();
            }
        }
    }
}