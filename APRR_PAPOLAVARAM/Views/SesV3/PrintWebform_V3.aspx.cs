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
    public partial class PrintWebform_V3 : System.Web.UI.Page
    {
        
        protected void Page_Load(object sender, EventArgs e)
        {
            DataTable dtData = Session["PrintData"] as DataTable;
            lblname.Text = dtData.Rows[0]["ColonyName"].ToString();
            //lblnoofestimatedbenf.Text = dtData.Rows[0]["EstimatedBenCount"].ToString();
            lbldistrict.Text = dtData.Rows[0]["DistName"].ToString();
            lblmandal.Text = dtData.Rows[0]["MandalName"].ToString();
            lblvillage.Text = dtData.Rows[0]["VillageName"].ToString();
            lbllatitude.Text = dtData.Rows[0]["Latitude"].ToString();
            lbllongitude.Text = dtData.Rows[0]["Longitude"].ToString();
            lblnoplots.Text = dtData.Rows[0]["NoofPlotsintheColony"].ToString();
            lblnameofagency.Text = dtData.Rows[0]["ExecutingAgency"].ToString();
            lblcolonyextent.Text = dtData.Rows[0]["ColonyExtent"].ToString();
            gridtable.DataSource = Session["EminitiesData"] as DataTable; //Saved Aminities 
            gridtable.DataBind();
        }

        protected void gridtable_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            decimal Totalarea = 0; decimal Totalcost = 0;
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    Totalarea += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "Area"));
                    Totalcost += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "Cost"));
                }
                if (e.Row.RowType == DataControlRowType.Footer)
                {
                    Label lblcount = (Label)e.Row.FindControl("totalarea");
                    lblcount.Text = Totalarea.ToString();
                    Label lblcost = (Label)e.Row.FindControl("totalcost");
                    lblcost.Text = Totalcost.ToString();
                }
            }
            catch (Exception Ex)
            {
                //string msg = Ex.Message.ToString();
                //throw msg;
                throw Ex;
            }
        }

        protected void btnprint_Click(object sender, EventArgs e)
        {
            //Response.ContentType = "application/pdf";
            //Response.AddHeader("content-disposition", "attachment;filename=Print.pdf");
            //Response.Cache.SetCacheability(HttpCacheability.NoCache);
            //StringWriter stringwriter = new StringWriter();
            //HtmlTextWriter ht = new HtmlTextWriter(stringwriter);
            //panelprint.RenderControl(ht);
            //StringReader sr = new StringReader(stringwriter.ToString());
            //iTextSharp.text.Document doc = new iTextSharp.text.Document(PageSize.A4,10f,10f,10f,10f);
            ////FontFactory.GetFont("Times New Roman", 14);
            //HTMLWorker htmlparser = new HTMLWorker(doc);
            //PdfWriter.GetInstance(doc, Response.OutputStream);
            //doc.Open();
            //htmlparser.Parse(sr);
            //doc.Close();
            //Response.Write(doc);
            //Response.End();
        }

        protected void btnback_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Views/SesV3/Costestimatesforaminities_V3.aspx");
        }
    }
}