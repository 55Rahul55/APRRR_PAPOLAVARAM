using APRR_PAPOLAVARAM.Utillities;
using BAL;
using DAL;
using System;
using System.IO;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Linq;
using System.Collections.Generic;
using iTextSharp.text;
using iTextSharp.text.html.simpleparser;
using iTextSharp.text.pdf;
using iTextSharp.tool.xml;


namespace APRR_PAPOLAVARAM.Views.Reports
{
    public partial class PDFDownload : System.Web.UI.Page
    {
      //  UsersBAL objbal = new UsersBAL();

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session["LoginUserName"] == null)
                {
                    Response.Redirect("/APRRPACK/Views/Login.aspx");
                }
                else
                {
                    string UserId = string.Empty;
                    UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];

                    if (portalUser != null)
                    {

                        string MandalId = string.Empty;
                        string DistrictId = string.Empty;
                        UserId = portalUser.UserID.ToString();
                        hdnusrid.Value = UserId;
                        MandalId = portalUser.Mandal_ID.ToString();
                        hdnmandalid.Value = MandalId;
                        DistrictId = portalUser.District_ID.ToString();
                        hdndisid.Value = DistrictId;


                    }
                    if (!IsPostBack)
                    {
                        Get_RRO_ClusterWise_HHS_Details(hdndisid.Value, hdnmandalid.Value);
                        ExportGridToPDF();
                    }
                }
            }
            catch (Exception)
            {

                throw;
            }
        }


        public void Get_RRO_ClusterWise_HHS_Details(string districtid, string Mandalid)
        {
            try
            {
                UsersBAL objbal = new UsersBAL();
                DataTable dt = objbal.Get_RRO_ClusterWise_HHS_Details(districtid, Mandalid);
                RROdatagrid.DataSource = dt;
                RROdatagrid.DataBind();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        int totalhousehold = 0;
        int completed = 0;
        int pendingAtRRO = 0;       
        int Inelligible = 0;
        int approvedByRRO = 0;

        private void ExportGridToPDF()
        {

            try
            {
                using (StringWriter sw = new StringWriter())
                {
                    using (HtmlTextWriter hw = new HtmlTextWriter(sw))
                    {
                        //To Export all pages
                        //RROdatagrid.AllowPaging = false;
                        this.Get_RRO_ClusterWise_HHS_Details(hdndisid.Value, hdnmandalid.Value);
                        //RROdatagrid.Columns[19].Visible = false;

                        RROdatagrid.RenderControl(hw);
                        StringReader sr = new StringReader(sw.ToString());
                        Document pdfDoc = new Document(iTextSharp.text.PageSize.A1, 10f, 10f, 10f, 0f);
                        HTMLWorker htmlparser = new HTMLWorker(pdfDoc);
                        PdfWriter.GetInstance(pdfDoc, Response.OutputStream);
                        pdfDoc.Open();

                        Phrase phrase = null;
                        // PdfPCell cell = null;
                        PdfPTable table = null;
                        //System.Drawing.Color color = "";

                        //Header Table
                        table = new PdfPTable(2);
                        table.TotalWidth = 500f;
                        table.LockedWidth = true;
                        table.SetWidths(new float[] { 0.3f, 0.7f });


                        //Header , table  and footer
                        phrase = new Phrase();
                        Chunk c2 = new Chunk("\n\n\nAPRR Cluster Wise HHS Details\n\n\n", iTextSharp.text.FontFactory.GetFont("Arial", 25, iTextSharp.text.Font.BOLD, iTextSharp.text.BaseColor.BLACK));

                        Paragraph p2 = new Paragraph();
                        p2.Alignment = Element.ALIGN_CENTER;
                        p2.Alignment = Element.TITLE;

                        p2.Add(c2);
                        pdfDoc.Add(p2);

                        htmlparser.Parse(sr); //gridview

                        Chunk c3 = new Chunk("\n\n\n\n\nAuthorised Signature", iTextSharp.text.FontFactory.GetFont("Arial", 14, iTextSharp.text.Font.NORMAL, iTextSharp.text.BaseColor.BLACK));
                        Paragraph p3 = new Paragraph();
                        p3.Alignment = Element.ALIGN_RIGHT;
                        p3.Alignment = Element.ALIGN_RIGHT;
                        p3.Add(c3);
                        pdfDoc.Add(p3);


                        pdfDoc.Close();

                        Response.ContentType = "application/pdf";
                        //string fnname = ddlDistrict.SelectedItem.Text + "_" + ddlMandal.SelectedItem.Text + "_" + ddlVillage.SelectedItem.Text + "_" + "Village Weaver Bank Details Report";

                        string fnname = "APRR Cluster Wise HHS Details Report";


                        // Response.AddHeader("content-disposition", "attachment;filename=Weaver_Bank_Details.pdf");
                        Response.AddHeader("content-disposition", "attachment; filename=" + fnname + ".pdf");
                        Response.Cache.SetCacheability(HttpCacheability.NoCache);
                        Response.Write(pdfDoc);
                        Response.End();
                    }
                }
            }
            catch (Exception ex)
            {

                throw;
            }






        }


        public override void VerifyRenderingInServerForm(Control control)
        {
            // base.VerifyRenderingInServerForm(control);
        }

        protected void RROdatagrid_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    totalhousehold += Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "PDFsGeneratedByPS"));
                    completed += Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "PDFsApprovedByTahsildar"));
                    approvedByRRO += Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "PDFsApprovedByRRO"));
                    pendingAtRRO += Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "PDFsPendingByRRO"));
                    Inelligible += Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "PDFsIneligibleByRRO"));

                }
                if (e.Row.RowType == DataControlRowType.Footer)
                {
                    Label lblhouseholdcnt = (Label)e.Row.FindControl("lbltotalhouscnt");
                    lblhouseholdcnt.Text = totalhousehold.ToString();
                    Label lblPSSubcnt = (Label)e.Row.FindControl("lblPSSubcnt");
                    lblPSSubcnt.Text = completed.ToString();
                    Label lblRROTotalcnt = (Label)e.Row.FindControl("lblRROTotalcnt");
                    lblRROTotalcnt.Text = approvedByRRO.ToString();
                    Label lblTotalCompletecnt = (Label)e.Row.FindControl("lblTotalcompletecnt");
                    lblTotalCompletecnt.Text = pendingAtRRO.ToString();
                    Label lblineligiblecnt = (Label)e.Row.FindControl("lblineligiblecnt");
                    lblineligiblecnt.Text = Inelligible.ToString();
                }
            }
            catch (Exception Ex)
            {

                throw Ex;
            }
        }

        protected void RROdatagrid_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName == "viewdet")
                {

                    GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
                    string HabitationId = (row.FindControl("hdnhabitionid") as HiddenField).Value;
                    string Habitationname = (row.FindControl("lblhabitationname") as Label).Text;
                    //Session["HouseID"] = tid;

                    Session["TAH_HabitationID"] = HabitationId;
                    Session["TAH_HabitaionName"] = Habitationname;

                    string Url = "~/Views/SesV3/RRO_List_V3.aspx?" + QStringEncDecrypt.Encrypt("HHSID=" + HabitationId + "&HHSNAME=" + Habitationname);
                    Response.Redirect(Url, true);



                }
                if (e.CommandName == "viewfamilycmd")
                {
                    GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
                    string habitationid = (row.FindControl("hdnhabitionid") as HiddenField).Value;
                    // string Url = "~/Views/SesV3/TAH_RRO_Cluster_Detailed_Report.aspx?" + QStringEncDecrypt.Encrypt("HabitationID=" + habitationid);
                    string Url = "~/Views/SesV3/TAH_RRO_Cluster_Detailed_Report.aspx";
                    Response.Redirect(Url, true);
                }
            }
            catch (Exception ex)
            {

                ex.Message.ToString();
            }
        }


    }

}