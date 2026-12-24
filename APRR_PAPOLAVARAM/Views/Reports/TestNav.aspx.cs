using BAL;
using DAL;
using iTextSharp.text;
using iTextSharp.text.html.simpleparser;
using iTextSharp.text.pdf;
using iTextSharp.tool.xml;
//using iTextSharp.tool.xml;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HNDM.Views
{
    public partial class TestNav : System.Web.UI.Page
    {
        UsersBAL dtobj = new UsersBAL();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["PortalUser"] == null)
            {
                string DeptLogin = ConfigurationManager.AppSettings["DeptLogin"];
                Response.Redirect(DeptLogin);
            }
            if (!IsPostBack)
            {
                UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
                string User_ID = portalUser.UserID;
                
                GetBankDeatails();
                ExportGridToPDF();
            }
        }
      

        private void GetBankDeatails()
        {
            try
            {
                UsersBAL obj = new UsersBAL();
              //  DataTable dtreport = obj.Get_WorkerProfile_bank_Details(ddlDistrict.SelectedValue.Trim(), ddlMandal.SelectedValue.Trim(), ddlVillage.SelectedValue.Trim());
                DataTable dtreport = obj.Get_WorkerProfile_bank_Details("1","11","0");
                if (dtreport.Rows.Count > 0)
                {

                   // btnexport.Visible = true;
                    btnpdfexport.Visible = true;
                    GrdDistReport.Visible = true;

                    GrdDistReport.DataSource = dtreport;
                    GrdDistReport.DataBind();
                    GrdDistReport.HeaderRow.TableSection = TableRowSection.TableHeader;
                    GrdDistReport.FooterRow.TableSection = TableRowSection.TableFooter;

                }

                else
                {
                   // btnexport.Visible = false;
                    btnpdfexport.Visible = false;
                    GrdDistReport.Visible = false;

                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error !','No Data Found !','error');", true);
                    return;
                }
            }
            catch (Exception)
            {

                throw;
            }



        }


        public override void VerifyRenderingInServerForm(Control control)
        {
            // base.VerifyRenderingInServerForm(control);
        }




        private void ExportGridToPDF()
        {

            try
            {
                using (StringWriter sw = new StringWriter())
                {
                    using (HtmlTextWriter hw = new HtmlTextWriter(sw))
                    {
                        //To Export all pages
                        GrdDistReport.AllowPaging = false;
                        this.GetBankDeatails();
                        GrdDistReport.Columns[19].Visible = false;

                        GrdDistReport.RenderControl(hw);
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
                        Chunk c2 = new Chunk("\n\n\nNethannaku Cheyutha Bank Details\n\n\n", iTextSharp.text.FontFactory.GetFont("Arial", 25, iTextSharp.text.Font.BOLD, iTextSharp.text.BaseColor.BLACK));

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

                        string fnname = "Village Weaver Bank Details Report";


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

      
   

      
     

        

    


    }
}