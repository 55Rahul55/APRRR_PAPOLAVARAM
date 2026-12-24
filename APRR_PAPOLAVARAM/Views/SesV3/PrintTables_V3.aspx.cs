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
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.html.simpleparser;
using System.Diagnostics;

namespace APRR_PAPOLAVARAM.Views.SesV3
{
    public partial class PrintTables_V3 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            GetAllTableFormats();
            //LoadPDF();
        }

        private void LoadPDF()
        {


            //document = new Document(PageSize.A4, 5, 5, 15, 5);
            //FontFactory.GetFont("Arial", 50, iTextSharp.text.BaseColor.BLUE);

            //Document pdfDoc = new Document(PageSize.A4, 10f, 10f, 100f, 0f);
            try
            {

                string attachment = "attachment; filename=" + "PrintTables" + ".pdf";
                Response.ClearContent();
                Response.AddHeader("content-disposition", attachment);
                Response.ContentType = "application/pdf";
                StringWriter s_tw = new StringWriter();
                HtmlTextWriter h_textw = new HtmlTextWriter(s_tw);
                h_textw.AddStyleAttribute("font-size", "7pt");
                h_textw.AddStyleAttribute("color", "Black");
                pnltbls.RenderControl(h_textw);//Name of the Panel 
                iTextSharp.text.Document doc = new iTextSharp.text.Document(PageSize.A4, 10f, 10f, 100f, 0f);
                FontFactory.GetFont("Arial", 80, iTextSharp.text.BaseColor.BLACK);
                PdfWriter.GetInstance(doc, Response.OutputStream);
                doc.Open();
                StringReader s_tr = new StringReader(s_tw.ToString());
                HTMLWorker html_worker = new HTMLWorker(doc);
                html_worker.Parse(s_tr);
                doc.Close();
                Response.Write(doc);
                //   Response.End();
            }
            catch (Exception ex)
            {

                ex.Message.ToString();
            }


        }
        public override void VerifyRenderingInServerForm(Control control)
        {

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
                //  ExportToPdf(dS.Tables[0]);
                ExportToPdf(dS);
            }
            catch (Exception ex)
            {

                ex.Message.ToString();
            }

        }

        public static string GeneratePdfsFinal()
        {

            string dt = DateTime.Now.ToString("dd_MM_yyyy_hh_mm_ss_tt");
            string fpath = ConfigurationManager.AppSettings["APRR_PAPOLAVARAMPackagesDocs"] + "\\" + "PrintTablesFinal.pdf";
            bool result = false;
            string url = string.Empty;
            string CDate = DateTime.Now.ToString();
            if (!Directory.Exists(ConfigurationManager.AppSettings["APRR_PAPOLAVARAMPackagesDocs"].ToString()))
            {
                Directory.CreateDirectory(ConfigurationManager.AppSettings["APRR_PAPOLAVARAMPackagesDocs"].ToString());
            }
            if (!File.Exists(fpath))
            {
                try
                {
                    DateTime cretaedDate = DateTime.Now.Date;
                    url = "http://localhost/Views/PrintTables.aspx";
                    //string strappno = "?RequestId=" + lblRcNo.Text.Trim();
                    //string strUserid = "&Userid=" + lblUserId.Text.Trim();

                    string path = ConfigurationManager.AppSettings["APRR_PAPOLAVARAMPackagesDocs"];// + RcNo + Date;


                    string pathEXE = ConfigurationManager.AppSettings["PDFEXE"];

                    var wkhtmlDir = path;
                    var wkhtml = pathEXE + "Amaravathiack.exe";

                    using (var p = new Process())
                    {
                        p.StartInfo.CreateNoWindow = true;
                        p.StartInfo.RedirectStandardOutput = true;
                        p.StartInfo.RedirectStandardError = true;
                        p.StartInfo.RedirectStandardInput = true;
                        p.StartInfo.UseShellExecute = false;
                        p.StartInfo.FileName = wkhtml;
                        p.StartInfo.WorkingDirectory = wkhtmlDir;

                        string switches = "";
                        switches += "--print-media-type ";
                        switches += "--margin-top 5mm --margin-bottom 5mm --margin-right 10mm --margin-left 10mm ";
                        switches += "--page-size A4 ";
                        switches += "--disable-smart-shrinking";
                        p.StartInfo.Arguments = switches + " " + url + "_Final.pdf";
                        try
                        {
                            p.Start();
                            //read output
                            byte[] buffer = new byte[327689];
                            byte[] file;
                            using (var ms = new MemoryStream())
                            {
                                while (true)
                                {
                                    int read = p.StandardOutput.BaseStream.Read(buffer, 0, buffer.Length);

                                    if (read <= 0)
                                    {
                                        break;
                                    }
                                    ms.Write(buffer, 0, read);
                                }
                                file = ms.ToArray();
                            }
                            // wait or exit
                            p.WaitForExit();
                            //InsertStatus(lblAppNo.Text.Trim(), servicetype, pdfcretaedDate, service_id, 'Y', "SUCCESS");
                            // read the exit code, close process
                            int returnCode = p.ExitCode;
                            p.Close();
                            result = true;
                        }
                        catch (Exception ex)
                        {

                            //InsertStatus(lblAppNo.Text.Trim(), servicetype, pdfcretaedDate, service_id, 'N', ex.Message.ToString());
                            p.Close();
                            //result = false;
                        }
                    }
                }
                catch (Exception ex)
                {
                    //InsertStatus(lblAppNo.Text.Trim(), servicetype, pdfcretaedDate, service_id, 'N', ex.Message.ToString());
                    ex.Message.ToString();
                    result = false;
                }
            }

            return fpath;
        }

          private Phrase FormatPhrase(string value)
        {
            return new Phrase(value, FontFactory.GetFont(FontFactory.TIMES, 8));
        }
        private static Phrase FormatHeaderPhrase(string value)
        {
            return new Phrase(value, FontFactory.GetFont(FontFactory.TIMES, 8, iTextSharp.text.Font.BOLD, new iTextSharp.text.BaseColor(0, 0, 255)));
        }


        public DataTable CreateDataTable()
        {
            DataTable dtFTR = new DataTable();
            //S.No Habitation Name PDF(SC) PDF(ST) PDF(OTHERS) PAF(SC) PAF(ST) PAF(OTHERS)
            dtFTR.Columns.Add("S.No", typeof(int));
            dtFTR.Columns.Add("Habitation Name", typeof(string));
            dtFTR.Columns.Add("PDF(SC)", typeof(string));
            dtFTR.Columns.Add("PDF(ST)", typeof(string));
            dtFTR.Columns.Add("PDF(OTHERS)", typeof(string));
            dtFTR.Columns.Add("PAF(SC)", typeof(string));
            dtFTR.Columns.Add("PAF(ST)", typeof(string));
            dtFTR.Columns.Add("PAF(OTHERS)", typeof(string));
            return dtFTR;
        }

        public DataTable CreateDataTable3()
        {
            DataTable dtFTR = new DataTable();
            //ComponentID	RRComponentName	Desc	Area	Cost
            dtFTR.Columns.Add("R & R ComponentName", typeof(string));
            dtFTR.Columns.Add("Description", typeof(string));
            dtFTR.Columns.Add("Area Required in Sq.M", typeof(string));
            return dtFTR;
        }

        public DataTable CreateDataTable4()
        {
            DataTable dtFTR = new DataTable();
            //	Desc	AreaReq
            dtFTR.Columns.Add("Description", typeof(string));
            dtFTR.Columns.Add("Total Area Required(Acs.)", typeof(string));
            return dtFTR;
        }

        public void ExportToPdf(DataSet ds)
        {

            DataTable myDataTable = ds.Tables[0];
            myDataTable.Columns.Remove("Caste");
            myDataTable.Columns["Sno"].ColumnName = "S.No";
            myDataTable.Columns["HABITATION_NAME"].ColumnName = "Habitation Name";
            myDataTable.Columns["PDF_SC"].ColumnName = "PDF(SC)";
            myDataTable.Columns["PDF_St"].ColumnName = "PDF(ST)";
            myDataTable.Columns["PDF_OTHERPDF"].ColumnName = "PDF(OTHERS)";
            myDataTable.Columns["PAF_SC"].ColumnName = "PAF(SC)";
            myDataTable.Columns["PAF_St"].ColumnName = "PAF(ST)";
            myDataTable.Columns["PAF_OTHERPAF"].ColumnName = "PAF(OTHERS)";

            DataTable myDataTable3 = ds.Tables[1];
            myDataTable3.Columns.Remove("ComponentID");
            myDataTable3.Columns.Remove("Cost");
            myDataTable3.Columns["RRComponentName"].ColumnName = "R & R ComponentName";
            myDataTable3.Columns["Desc"].ColumnName = "Description";
            myDataTable3.Columns["Area"].ColumnName = "Area Required in Sq.M";

            DataTable myDataTable4 = ds.Tables[2];
            myDataTable4.Columns["Desc"].ColumnName = "Description";
            myDataTable4.Columns["AreaReq"].ColumnName = "Total Area Required(Acs.)";

            iTextSharp.text.Document pdfDoc = new iTextSharp.text.Document(PageSize.A4, 10, 10, 10, 10);

            try
            {

                PdfWriter writer = PdfWriter.GetInstance(pdfDoc, System.Web.HttpContext.Current.Response.OutputStream);


                pdfDoc.Open();

                writer.PageEvent = new Footer();

                for (int i = 0; i < ds.Tables.Count; i++)
                {

                    #region Table1

                    if (i == 0)
                    {

                        DataTable dt = myDataTable;

                        if (dt != null)
                        {

                            float Total = 0;
                            float dtRowsCount = float.Parse(dt.Rows.Count.ToString());
                            Total = dtRowsCount / 10;
                            int nopages = (int)Math.Ceiling(Total);
                            Session["totalcount"] = nopages;
                            //int nopages = dtCount / 20;



                            DataTable dtInter = CreateDataTable();
                            int k = 0;
                            //for (int i = 1; i <= nopages; i++)
                            //{

                            pdfDoc.NewPage();
                            //RefId




                            //PdfPCell image_header = new PdfPCell(logo);
                            //image_header.HorizontalAlignment = Element.ALIGN_JUSTIFIED_ALL;
                            //logo.SetAbsolutePosition(0, 0);
                            //logo.ScaleToFit(990f, 1000f);
                            //logo.ScalePercent(100f);
                            //logo.ScaleAbsoluteHeight(pdfDoc.PageSize.Height);
                            //logo.ScaleAbsoluteWidth(600f);

                            //logo.Alignment = iTextSharp.text.Image.UNDERLYING;

                            Chunk c2 = new Chunk("Resettlement & Rehablitation", FontFactory.GetFont("Arial", 14, iTextSharp.text.Font.NORMAL, BaseColor.BLACK));
                            // c2.Attributes
                            // c2.SetBackground(BaseColor.BLUE);
                            // c2.w
                            iTextSharp.text.Paragraph p2 = new iTextSharp.text.Paragraph();
                            p2.Alignment = Element.ALIGN_CENTER;
                            p2.Alignment = Element.TITLE;

                            p2.Add(c2);
                            pdfDoc.Add(p2);

                            Chunk c3 = new Chunk(" ", FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL, BaseColor.GREEN.Darker()));
                            iTextSharp.text.Paragraph p3 = new iTextSharp.text.Paragraph();
                            p3.Alignment = Element.ALIGN_CENTER;
                            p3.Alignment = Element.TITLE;
                            p3.Add(c3);
                            pdfDoc.Add(p3);


                            Chunk c8 = new Chunk("Table 1: List Of Villages Under Project", FontFactory.GetFont("Arial", 10, iTextSharp.text.Font.NORMAL, BaseColor.BLACK));
                            iTextSharp.text.Paragraph p8 = new iTextSharp.text.Paragraph();
                            p8.Alignment = Element.ALIGN_CENTER;
                            p8.Add(c8);
                            pdfDoc.Add(p8);

                            Chunk c9 = new Chunk(" ", FontFactory.GetFont("Arial", 7, iTextSharp.text.Font.NORMAL, BaseColor.RED.Darker()));
                            iTextSharp.text.Paragraph p9 = new iTextSharp.text.Paragraph();
                            p9.Alignment = Element.ALIGN_LEFT;
                            p9.Add(c9);
                            pdfDoc.Add(p9);


                            // int i = 1;
                            int cnt = i * 10;

                            int startCount;
                            if (k == 0)
                            {
                                startCount = 0;
                            }
                            else
                            {
                                startCount = k * 10;
                            }
                            for (int j = 0; j < dt.Rows.Count; j++)
                            {
                                //if (i == nopages)
                                //{
                                //    if (j == Convert.ToInt32(dtRowsCount))
                                //    {
                                //        break;
                                //    }
                                //}
                                //S.No Habitation Name PDF(SC) PDF(ST) PDF(OTHERS) PAF(SC) PAF(ST) PAF(OTHERS)
                                DataRow drow = dtInter.NewRow();
                                drow["S.No"] = dt.Rows[j]["S.No"];
                                drow["Habitation Name"] = dt.Rows[j]["Habitation Name"];
                                drow["PDF(SC)"] = dt.Rows[j]["PDF(SC)"];
                                drow["PDF(ST)"] = dt.Rows[j]["PDF(ST)"];
                                drow["PDF(OTHERS)"] = dt.Rows[j]["PDF(OTHERS)"];
                                drow["PAF(SC)"] = dt.Rows[j]["PAF(SC)"];
                                drow["PAF(ST)"] = dt.Rows[j]["PAF(ST)"];
                                drow["PAF(OTHERS)"] = dt.Rows[j]["PAF(OTHERS)"];


                                dtInter.Rows.Add(drow);
                            }

                            k++;

                            PdfPTable pdfTable = new PdfPTable(dtInter.Columns.Count);
                            pdfTable.WidthPercentage = 95; // percentage                        
                            pdfTable.DefaultCell.HorizontalAlignment = Element.ALIGN_CENTER;
                            foreach (DataColumn column in dtInter.Columns)
                            {
                                pdfTable.AddCell(FormatHeaderPhrase(column.ColumnName));
                            }
                            int count = 0;
                            pdfTable.HeaderRows = 1; // this is the end of the table header                     
                            foreach (DataRow row in dtInter.Rows)
                            {
                                int cellCount = 0;
                                foreach (object cell in row.ItemArray)
                                {
                                    if (cellCount == 0)
                                    {
                                        PdfPCell pdfCell = new PdfPCell(FormatPhrase(cell.ToString()));
                                        pdfCell.HorizontalAlignment = Element.ALIGN_CENTER;
                                        pdfTable.AddCell(pdfCell);
                                    }
                                    else if (cellCount == 2 || cellCount == 3 || cellCount == 4 || cellCount == 5 || cellCount == 6 || cellCount == 7)
                                    {
                                        PdfPCell pdfCell = new PdfPCell(FormatPhrase(cell.ToString()));
                                        pdfCell.HorizontalAlignment = Element.ALIGN_RIGHT;
                                        pdfTable.AddCell(pdfCell);
                                    }
                                    else
                                    {
                                        PdfPCell pdfCell = new PdfPCell(FormatPhrase(cell.ToString()));
                                        pdfTable.AddCell(pdfCell);
                                    }
                                    cellCount += 1;

                                }
                            }


                            var footerCell = new PdfPCell(new Phrase(""));
                            //footerCell.Colspan = 8;
                            footerCell.HorizontalAlignment = Element.ALIGN_CENTER;
                            foreach (DataColumn col in dtInter.Columns)
                            {
                                if (col.ToString() == "Habitation Name")
                                {
                                    PdfPCell pdfCell = new PdfPCell(FormatPhrase("Total"));
                                    pdfCell.HorizontalAlignment = Element.ALIGN_CENTER;
                                    pdfTable.AddCell(pdfCell);
                                }
                                else if (col.ToString() == "PDF(SC)")
                                {
                                    PdfPCell pdfCell = new PdfPCell(FormatPhrase(TotalPDF_SC.ToString()));
                                    pdfCell.HorizontalAlignment = Element.ALIGN_RIGHT;
                                    pdfTable.AddCell(pdfCell);
                                }
                                else if (col.ToString() == "PDF(ST)")
                                {
                                    PdfPCell pdfCell = new PdfPCell(FormatPhrase(TotalPDF_ST.ToString()));
                                    pdfCell.HorizontalAlignment = Element.ALIGN_RIGHT;
                                    pdfTable.AddCell(pdfCell);
                                }
                                else if (col.ToString() == "PDF(OTHERS)")
                                {
                                    PdfPCell pdfCell = new PdfPCell(FormatPhrase(TotalPDF_Others.ToString()));
                                    pdfCell.HorizontalAlignment = Element.ALIGN_RIGHT;
                                    pdfTable.AddCell(pdfCell);
                                }
                                else if (col.ToString() == "PAF(SC)")
                                {
                                    PdfPCell pdfCell = new PdfPCell(FormatPhrase(TotalPAF_SC.ToString()));
                                    pdfCell.HorizontalAlignment = Element.ALIGN_RIGHT;
                                    pdfTable.AddCell(pdfCell);
                                }
                                else if (col.ToString() == "PAF(ST)")
                                {
                                    PdfPCell pdfCell = new PdfPCell(FormatPhrase(TotalPAF_ST.ToString()));
                                    pdfCell.HorizontalAlignment = Element.ALIGN_RIGHT;
                                    pdfTable.AddCell(pdfCell);
                                }
                                else if (col.ToString() == "PAF(OTHERS)")
                                {
                                    PdfPCell pdfCell = new PdfPCell(FormatPhrase(TotalPAF_Others.ToString()));
                                    pdfCell.HorizontalAlignment = Element.ALIGN_RIGHT;
                                    pdfTable.AddCell(pdfCell);
                                }
                                else
                                {
                                    pdfTable.AddCell(footerCell);
                                }

                            }

                            float[] widths = new float[] { 15f, 65f, 30f, 30f, 30f, 30f, 30f, 30f };
                            pdfTable.SetWidths(widths);
                            pdfDoc.Add(pdfTable);

                            //Chunk c171 = new Chunk("Note: For Names of all Joint allotees under form 9.3, Please refer orders in form 9.10.", FontFactory.GetFont("Arial", 10, iTextSharp.text.Font.NORMAL, BaseColor.RED.Darker()));

                            //iTextSharp.text.Paragraph p171 = new iTextSharp.text.Paragraph();
                            //p171.IndentationLeft = 15;

                            //p171.Add(c171);
                            //pdfDoc.Add(p171);
                            // string pagescount = Convert.ToString(i) + "/" + Convert.ToString(nopages);
                            Chunk c10 = new Chunk(" ", FontFactory.GetFont("Arial", 7, iTextSharp.text.Font.NORMAL, BaseColor.RED.Darker()));
                            iTextSharp.text.Paragraph p10 = new iTextSharp.text.Paragraph();
                            p10.Alignment = Element.ALIGN_LEFT;
                            p10.Add(c10);
                            pdfDoc.Add(p10);

                            Chunk c11 = new Chunk(Session["sign"].ToString(), FontFactory.GetFont("Arial", 10, iTextSharp.text.Font.NORMAL, BaseColor.RED.Darker()));
                            iTextSharp.text.Paragraph p11 = new iTextSharp.text.Paragraph();
                            p11.Alignment = Element.ALIGN_CENTER;
                            p11.Add(c11);
                            pdfDoc.Add(p11);
                            dtInter.Clear();
                            // }for loop
                        }
                    }
                    #endregion

                    #region Table3

                    if (i == 1)
                    {

                        DataTable dt = myDataTable3;

                        if (dt != null)
                        {

                            float Total = 0;
                            float dtRowsCount = float.Parse(dt.Rows.Count.ToString());
                            Total = dtRowsCount / 10;
                            int nopages = (int)Math.Ceiling(Total);
                            Session["totalcount"] = nopages;
                            //int nopages = dtCount / 20;



                            DataTable dtInter = CreateDataTable3();
                            int k = 0;
                            //for (int i = 1; i <= nopages; i++)
                            //{

                            pdfDoc.NewPage();
                            //RefId




                            //PdfPCell image_header = new PdfPCell(logo);
                            //image_header.HorizontalAlignment = Element.ALIGN_JUSTIFIED_ALL;
                            //logo.SetAbsolutePosition(0, 0);
                            //logo.ScaleToFit(990f, 1000f);
                            //logo.ScalePercent(100f);
                            //logo.ScaleAbsoluteHeight(pdfDoc.PageSize.Height);
                            //logo.ScaleAbsoluteWidth(600f);

                            //logo.Alignment = iTextSharp.text.Image.UNDERLYING;

                            Chunk c2 = new Chunk("Resettlement & Rehablitation", FontFactory.GetFont("Arial", 14, iTextSharp.text.Font.NORMAL, BaseColor.BLACK));
                            // c2.Attributes
                            // c2.SetBackground(BaseColor.BLUE);
                            // c2.w
                            iTextSharp.text.Paragraph p2 = new iTextSharp.text.Paragraph();
                            p2.Alignment = Element.ALIGN_CENTER;
                            p2.Alignment = Element.TITLE;

                            p2.Add(c2);
                            pdfDoc.Add(p2);

                            Chunk c3 = new Chunk(" ", FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL, BaseColor.GREEN.Darker()));
                            iTextSharp.text.Paragraph p3 = new iTextSharp.text.Paragraph();
                            p3.Alignment = Element.ALIGN_CENTER;
                            p3.Alignment = Element.TITLE;
                            p3.Add(c3);
                            pdfDoc.Add(p3);


                            Chunk c8 = new Chunk("Table 3: Land Required for social & Civic Amenities", FontFactory.GetFont("Arial", 10, iTextSharp.text.Font.NORMAL, BaseColor.BLACK));
                            iTextSharp.text.Paragraph p8 = new iTextSharp.text.Paragraph();
                            p8.Alignment = Element.ALIGN_CENTER;
                            p8.Add(c8);
                            pdfDoc.Add(p8);

                            Chunk c9 = new Chunk(" ", FontFactory.GetFont("Arial", 7, iTextSharp.text.Font.NORMAL, BaseColor.RED.Darker()));
                            iTextSharp.text.Paragraph p9 = new iTextSharp.text.Paragraph();
                            p9.Alignment = Element.ALIGN_LEFT;
                            p9.Add(c9);
                            pdfDoc.Add(p9);


                            // int i = 1;
                            int cnt = i * 10;

                            int startCount;
                            if (k == 0)
                            {
                                startCount = 0;
                            }
                            else
                            {
                                startCount = k * 10;
                            }
                            for (int j = 0; j < dt.Rows.Count; j++)
                            {
                                //if (i == nopages)
                                //{
                                //    if (j == Convert.ToInt32(dtRowsCount))
                                //    {
                                //        break;
                                //    }
                                //}
                                //S.No Habitation Name PDF(SC) PDF(ST) PDF(OTHERS) PAF(SC) PAF(ST) PAF(OTHERS)
                                //olumnName = "R & R ComponentName";
                                //"Description";
                                //"Area Required in Sq.M";
                                DataRow drow = dtInter.NewRow();
                                drow["R & R ComponentName"] = dt.Rows[j]["R & R ComponentName"];
                                drow["Description"] = dt.Rows[j]["Description"];
                                drow["Area Required in Sq.M"] = dt.Rows[j]["Area Required in Sq.M"];


                                dtInter.Rows.Add(drow);
                            }

                            k++;

                            PdfPTable pdfTable = new PdfPTable(dtInter.Columns.Count);
                            pdfTable.WidthPercentage = 95; // percentage                        
                            pdfTable.DefaultCell.HorizontalAlignment = Element.ALIGN_CENTER;
                            foreach (DataColumn column in dtInter.Columns)
                            {
                                pdfTable.AddCell(FormatHeaderPhrase(column.ColumnName));
                            }
                            int count = 0;
                            pdfTable.HeaderRows = 1; // this is the end of the table header                     
                            foreach (DataRow row in dtInter.Rows)
                            {
                                int cellCount = 0;
                                foreach (object cell in row.ItemArray)
                                {
                                    if (cellCount == 0)
                                    {
                                        PdfPCell pdfCell = new PdfPCell(FormatPhrase(cell.ToString()));
                                        pdfCell.HorizontalAlignment = Element.ALIGN_CENTER;
                                        pdfTable.AddCell(pdfCell);
                                    }
                                    else if (cellCount == 2)
                                    {
                                        PdfPCell pdfCell = new PdfPCell(FormatPhrase(cell.ToString()));
                                        pdfCell.HorizontalAlignment = Element.ALIGN_RIGHT;
                                        pdfTable.AddCell(pdfCell);
                                    }
                                    else
                                    {
                                        PdfPCell pdfCell = new PdfPCell(FormatPhrase(cell.ToString()));
                                        pdfTable.AddCell(pdfCell);
                                    }
                                    cellCount += 1;

                                }
                            }


                            // var footerCell = new PdfPCell(new Phrase("footer"));
                            var footerCell = new PdfPCell(new Phrase(""));
                            //footerCell.Colspan = 3;
                            footerCell.HorizontalAlignment = Element.ALIGN_CENTER;
                            foreach (DataColumn col in dtInter.Columns)
                            {
                                if (col.ToString() == "Area Required in Sq.M")
                                {
                                    PdfPCell pdfCell = new PdfPCell(FormatPhrase(Totalarea.ToString()));
                                    pdfCell.HorizontalAlignment = Element.ALIGN_RIGHT;
                                    pdfTable.AddCell(pdfCell);
                                }
                                else if (col.ToString() == "R & R ComponentName")
                                {
                                    PdfPCell pdfCell = new PdfPCell(FormatPhrase("Total"));
                                    pdfCell.HorizontalAlignment = Element.ALIGN_CENTER;
                                    pdfTable.AddCell(pdfCell);
                                }
                                else
                                {
                                    pdfTable.AddCell(footerCell);
                                }



                            }



                            float[] widths = new float[] { 95f, 35f, 45f };
                            pdfTable.SetWidths(widths);
                            pdfDoc.Add(pdfTable);

                            //Chunk c171 = new Chunk("Note: For Names of all Joint allotees under form 9.3, Please refer orders in form 9.10.", FontFactory.GetFont("Arial", 10, iTextSharp.text.Font.NORMAL, BaseColor.RED.Darker()));

                            //iTextSharp.text.Paragraph p171 = new iTextSharp.text.Paragraph();
                            //p171.IndentationLeft = 15;

                            //p171.Add(c171);
                            //pdfDoc.Add(p171);
                            // string pagescount = Convert.ToString(i) + "/" + Convert.ToString(nopages);
                            dtInter.Clear();
                            // }for loop
                        }
                    }
                    #endregion




                    #region Table4

                    if (i == 2)
                    {

                        DataTable dt = myDataTable4;

                        if (dt != null)
                        {

                            float Total = 0;
                            float dtRowsCount = float.Parse(dt.Rows.Count.ToString());
                            Total = dtRowsCount / 10;
                            int nopages = (int)Math.Ceiling(Total);
                            Session["totalcount"] = nopages;
                            //int nopages = dtCount / 20;



                            DataTable dtInter = CreateDataTable4();
                            int k = 0;
                            //for (int i = 1; i <= nopages; i++)
                            //{

                            pdfDoc.NewPage();
                            //RefId




                            //PdfPCell image_header = new PdfPCell(logo);
                            //image_header.HorizontalAlignment = Element.ALIGN_JUSTIFIED_ALL;
                            //logo.SetAbsolutePosition(0, 0);
                            //logo.ScaleToFit(990f, 1000f);
                            //logo.ScalePercent(100f);
                            //logo.ScaleAbsoluteHeight(pdfDoc.PageSize.Height);
                            //logo.ScaleAbsoluteWidth(600f);

                            //logo.Alignment = iTextSharp.text.Image.UNDERLYING;

                            Chunk c2 = new Chunk("Resettlement & Rehablitation", FontFactory.GetFont("Arial", 14, iTextSharp.text.Font.NORMAL, BaseColor.BLACK));
                            // c2.Attributes
                            // c2.SetBackground(BaseColor.BLUE);
                            // c2.w
                            iTextSharp.text.Paragraph p2 = new iTextSharp.text.Paragraph();
                            p2.Alignment = Element.ALIGN_CENTER;
                            p2.Alignment = Element.TITLE;

                            p2.Add(c2);
                            pdfDoc.Add(p2);

                            Chunk c3 = new Chunk(" ", FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL, BaseColor.GREEN.Darker()));
                            iTextSharp.text.Paragraph p3 = new iTextSharp.text.Paragraph();
                            p3.Alignment = Element.ALIGN_CENTER;
                            p3.Alignment = Element.TITLE;
                            p3.Add(c3);
                            pdfDoc.Add(p3);


                            Chunk c8 = new Chunk("Table 4: Total Land Required for 'Housing','Land to Land' & 'Social & Civic Amenities' ", FontFactory.GetFont("Arial", 10, iTextSharp.text.Font.NORMAL, BaseColor.BLACK));
                            iTextSharp.text.Paragraph p8 = new iTextSharp.text.Paragraph();
                            p8.Alignment = Element.ALIGN_CENTER;
                            p8.Add(c8);
                            pdfDoc.Add(p8);

                            Chunk c9 = new Chunk(" ", FontFactory.GetFont("Arial", 7, iTextSharp.text.Font.NORMAL, BaseColor.RED.Darker()));
                            iTextSharp.text.Paragraph p9 = new iTextSharp.text.Paragraph();
                            p9.Alignment = Element.ALIGN_LEFT;
                            p9.Add(c9);
                            pdfDoc.Add(p9);


                            // int i = 1;
                            int cnt = i * 10;

                            int startCount;
                            if (k == 0)
                            {
                                startCount = 0;
                            }
                            else
                            {
                                startCount = k * 10;
                            }
                            for (int j = 0; j < dt.Rows.Count; j++)
                            {
                                //if (i == nopages)
                                //{
                                //    if (j == Convert.ToInt32(dtRowsCount))
                                //    {
                                //        break;
                                //    }
                                //}
                                //S.No Habitation Name PDF(SC) PDF(ST) PDF(OTHERS) PAF(SC) PAF(ST) PAF(OTHERS)
                                //olumnName = "R & R ComponentName";
                                //"Description";
                                //"Area Required in Sq.M";
                                DataRow drow = dtInter.NewRow();

                                drow["Description"] = dt.Rows[j]["Description"];
                                drow["Total Area Required(Acs.)"] = dt.Rows[j]["Total Area Required(Acs.)"];


                                dtInter.Rows.Add(drow);
                            }

                            k++;

                            PdfPTable pdfTable = new PdfPTable(dtInter.Columns.Count);
                            pdfTable.WidthPercentage = 95; // percentage                        
                            pdfTable.DefaultCell.HorizontalAlignment = Element.ALIGN_CENTER;
                            foreach (DataColumn column in dtInter.Columns)
                            {
                                pdfTable.AddCell(FormatHeaderPhrase(column.ColumnName));
                            }
                            int count = 0;
                            pdfTable.HeaderRows = 1; // this is the end of the table header                     
                            foreach (DataRow row in dtInter.Rows)
                            {
                                int cellCount = 0;
                                foreach (object cell in row.ItemArray)
                                {
                                    if (cellCount == 0)
                                    {
                                        PdfPCell pdfCell = new PdfPCell(FormatPhrase(cell.ToString()));
                                        pdfCell.HorizontalAlignment = Element.ALIGN_CENTER;
                                        pdfTable.AddCell(pdfCell);
                                    }
                                    else if (cellCount == 2)
                                    {
                                        PdfPCell pdfCell = new PdfPCell(FormatPhrase(cell.ToString()));
                                        pdfCell.HorizontalAlignment = Element.ALIGN_RIGHT;
                                        pdfTable.AddCell(pdfCell);
                                    }
                                    else
                                    {
                                        PdfPCell pdfCell = new PdfPCell(FormatPhrase(cell.ToString()));
                                        pdfTable.AddCell(pdfCell);
                                    }
                                    cellCount += 1;

                                }
                            }


                            // var footerCell = new PdfPCell(new Phrase("footer"));
                            var footerCell = new PdfPCell(new Phrase(""));

                            footerCell.HorizontalAlignment = Element.ALIGN_CENTER;
                            foreach (DataColumn col in dtInter.Columns)
                            {
                                if (col.ToString() == "Description")
                                {
                                    PdfPCell pdfCell = new PdfPCell(FormatPhrase("Total"));
                                    pdfCell.HorizontalAlignment = Element.ALIGN_RIGHT;
                                    pdfTable.AddCell(pdfCell);
                                }
                                else if (col.ToString() == "Total Area Required(Acs.)")
                                {
                                    PdfPCell pdfCell = new PdfPCell(FormatPhrase(TotalareainAcs.ToString()));
                                    pdfCell.HorizontalAlignment = Element.ALIGN_CENTER;
                                    pdfTable.AddCell(pdfCell);
                                }
                                else
                                {
                                    pdfTable.AddCell(footerCell);
                                }



                            }



                            float[] widths = new float[] { 95f, 35f };
                            pdfTable.SetWidths(widths);
                            pdfDoc.Add(pdfTable);

                            //Chunk c171 = new Chunk("Note: For Names of all Joint allotees under form 9.3, Please refer orders in form 9.10.", FontFactory.GetFont("Arial", 10, iTextSharp.text.Font.NORMAL, BaseColor.RED.Darker()));

                            //iTextSharp.text.Paragraph p171 = new iTextSharp.text.Paragraph();
                            //p171.IndentationLeft = 15;

                            //p171.Add(c171);
                            //pdfDoc.Add(p171);
                            // string pagescount = Convert.ToString(i) + "/" + Convert.ToString(nopages);
                            dtInter.Clear();
                            // }for loop
                        }
                    }
                    #endregion
                }
                pdfDoc.Close();
                Response.ContentType = "application/pdf";
                //for regular plot allocation

                Response.AddHeader("content-disposition", "attachment; filename=PrintTables.pdf");

                // for venkata palem jareebu plokt allocation
                //Response.AddHeader("content-disposition", "attachment; filename=" + villagename + " JAREEBU_Villa_Plot_Allocation_Report-Trail " + RefId + ".pdf");


                Response.End();



                HttpContext.Current.Response.Flush();
                HttpContext.Current.Response.End();


            }
            catch (DocumentException de)
            {
                System.Web.HttpContext.Current.Response.Write(de.Message);
            }
            catch (IOException ioEx)
            {
                System.Web.HttpContext.Current.Response.Write(ioEx.Message);
            }
            catch (Exception ex)
            {
                System.Web.HttpContext.Current.Response.Write(ex.Message);
            }

        }

        public void ExportToPdfNew(DataTable myDataTable)
        {
            DataTable dt = myDataTable;
            iTextSharp.text.Document pdfDoc = new iTextSharp.text.Document(PageSize.A4.Rotate(), 10, 10, 10, 10);
            Font font13 = FontFactory.GetFont("ARIAL", 13);
            Font font18 = FontFactory.GetFont("ARIAL", 18);
            try
            {
                PdfWriter writer = PdfWriter.GetInstance(pdfDoc, System.Web.HttpContext.Current.Response.OutputStream);
                pdfDoc.Open();

                if (dt.Rows.Count > 0)
                {
                    PdfPTable PdfTable = new PdfPTable(1);
                    PdfTable.TotalWidth = 200f;
                    PdfTable.LockedWidth = true;

                    PdfPCell PdfPCell = new PdfPCell(new Phrase(new Chunk("Rehabilitation & Resettlement Plan ", font18)));
                    PdfPCell.Border = Rectangle.NO_BORDER;
                    PdfTable.AddCell(PdfPCell);
                    DrawLine(writer, 25f, pdfDoc.Top - 30f, pdfDoc.PageSize.Width - 25f, pdfDoc.Top - 30f, new BaseColor(System.Drawing.Color.Red));
                    pdfDoc.Add(PdfTable);

                    PdfTable = new PdfPTable(dt.Columns.Count);
                    PdfTable.SpacingBefore = 20f;
                    for (int columns = 0; columns <= dt.Columns.Count - 1; columns++)
                    {
                        PdfPCell = new PdfPCell(new Phrase(new Chunk(dt.Columns[columns].ColumnName, font18)));
                        PdfTable.AddCell(PdfPCell);
                    }

                    for (int rows = 0; rows <= dt.Rows.Count - 1; rows++)
                    {
                        for (int column = 0; column <= dt.Columns.Count - 1; column++)
                        {
                            PdfPCell = new PdfPCell(new Phrase(new Chunk(dt.Rows[rows][column].ToString(), font13)));
                            PdfTable.AddCell(PdfPCell);
                        }
                    }
                    pdfDoc.Add(PdfTable);
                }
                pdfDoc.Close();
                Response.ContentType = "application/pdf";
                Response.AddHeader("content-disposition", "attachment; filename=dsejReport_" + DateTime.Now.Date.Day.ToString() + DateTime.Now.Date.Month.ToString() + DateTime.Now.Date.Year.ToString() + DateTime.Now.Date.Hour.ToString() + DateTime.Now.Date.Minute.ToString() + DateTime.Now.Date.Second.ToString() + DateTime.Now.Date.Millisecond.ToString() + ".pdf");
                System.Web.HttpContext.Current.Response.Write(pdfDoc);
                Response.Flush();
                Response.End();
                //Session.Abandon();
            }
            catch (DocumentException de)
            {
            }
            // System.Web.HttpContext.Current.Response.Write(de.Message)
            catch (IOException ioEx)
            {
            }
            // System.Web.HttpContext.Current.Response.Write(ioEx.Message)
            catch (Exception ex)
            {
            }
        }

        private static void DrawLine(PdfWriter writer, float x1, float y1, float x2, float y2, BaseColor color)
        {
            PdfContentByte contentByte = writer.DirectContent;
            contentByte.SetColorStroke(color);
            contentByte.MoveTo(x1, y1);
            contentByte.LineTo(x2, y2);
            contentByte.Stroke();
        }

        #region GridView Events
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
                    // totalarea = Totalarea.ToString();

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
        #endregion

 }

}
public partial class Footer_V3 : PdfPageEventHelper
{

    public override void OnEndPage(PdfWriter writer, Document doc)
    {

        string str = Convert.ToString(writer.PageNumber);// +"/" + Convert.ToString("");
        int total = (int)HttpContext.Current.Session["totalcount"];
        // Paragraph footer = new Paragraph("Page No : " + str + " of " + Convert.ToString(total), FontFactory.GetFont(FontFactory.TIMES, 10, iTextSharp.text.Font.NORMAL));

        //footer.Alignment = Element.ALIGN_RIGHT;

        //PdfPTable footerTbl = new PdfPTable(1);

        //footerTbl.TotalWidth = 300;

        //footerTbl.HorizontalAlignment = Element.ALIGN_CENTER;

        // PdfPCell cell = new PdfPCell(footer);

        //cell.Border = 0;

        //cell.PaddingLeft = 10;

        //footerTbl.AddCell(cell);

        //footerTbl.WriteSelectedRows(0, -1, 265, 30, writer.DirectContent);  //(0, -1, 415, 30, writer.DirectContent);

    }

}



//public void getData_multivillages(string mandalid, string villageid, string villagename)
//{


//    DynamicPlotAllocationAction objaction = new DynamicPlotAllocationAction();

//    DataTable dtdata2 = objaction.GetCommersialFinalDataCount_Multivillage_JAREEBU(mandalid, villageid);

//    if (dtdata2.Rows.Count > 0)
//    {
//        lblmessage.Text = "Already Final Submission Completed";
//        ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert( ' Already Final Submission Completed ' )", true);
//    }
//    else
//    {



//        DataTable dt1 = new DataTable();
//        dt1 = (DataTable)Session["dtallotedplots"];
//        DataTable copyDataTable;
//        copyDataTable = dt1.Copy();
//        copyDataTable.Columns["optionid"].ColumnName = "Option ID";
//        copyDataTable.Columns["Allotmentid"].ColumnName = "Allotment ID";
//        copyDataTable.Columns["FARMERNAME"].ColumnName = "Farmer Name";
//        copyDataTable.Columns["AADHAARNO"].ColumnName = "Aadhaar Number";
//        copyDataTable.Columns["Plotsubcategory"].ColumnName = "Plot Sub Category";
//        copyDataTable.Columns["Quantity"].ColumnName = "Quantity";
//        copyDataTable.Columns["plot"].ColumnName = "Plot";
//        copyDataTable.Columns["allotedplot"].ColumnName = "Alloted Plot ID";
//        //copyDataTable.Columns.Remove("RowID");
//        copyDataTable.Columns.Remove("Sub_Category");
//        copyDataTable.Columns.Remove("Block_Number");
//        copyDataTable.Columns.Remove("PlotNumber");


//        DataTable dtIncremented = new DataTable(copyDataTable.TableName);
//        DataColumn dc = new DataColumn("S.No");
//        dc.AutoIncrement = true;
//        dc.AutoIncrementSeed = 1;
//        dc.AutoIncrementStep = 1;
//        dc.DataType = typeof(Int32);
//        dtIncremented.Columns.Add(dc);
//        dtIncremented.BeginLoadData();
//        DataTableReader dtReader = new DataTableReader(copyDataTable);
//        dtIncremented.Load(dtReader);
//        dtIncremented.EndLoadData();
//        ExportToPdf_multivillages(dtIncremented, mandalid, villageid, villagename);
//        //makePDF();

//    }
//}
//public void ExportToPdf_multivillages(DataTable myDataTable, string mandalid, string villageid, string villagename)
//{

//    string RefId = RefrenceID();
//    //calling the transfer data querry

//    bool result = false;
//    DynamicPlotAllocationAction objaction = new DynamicPlotAllocationAction();
//    result = objaction.TransferCommersialTraildataintoRunwisedata_Multivillage_JAREEBU(RefId, mandalid, villageid);



//    myDataTable.Columns["S.No"].SetOrdinal(0);
//    myDataTable.Columns["Option ID"].SetOrdinal(1);
//    myDataTable.Columns["Allotment ID"].SetOrdinal(2);
//    myDataTable.Columns["Farmer Name"].SetOrdinal(3);
//    myDataTable.Columns["Aadhaar Number"].SetOrdinal(4);
//    myDataTable.Columns["Plot Sub Category"].SetOrdinal(5);
//    myDataTable.Columns["Quantity"].SetOrdinal(6);
//    myDataTable.Columns["Plot"].SetOrdinal(7);
//    myDataTable.Columns["Alloted Plot ID"].SetOrdinal(8);

//    iTextSharp.text.Document pdfDoc = new iTextSharp.text.Document(PageSize.A4, 10, 10, 10, 10);

//    try
//    {

//        PdfWriter writer = PdfWriter.GetInstance(pdfDoc, System.Web.HttpContext.Current.Response.OutputStream);

//        pdfDoc.Open();

//        writer.PageEvent = new Footer();

//        //footer row 

//        DataTable dt = myDataTable;

//        if (dt != null)
//        {

//            float Total = 0;
//            float dtRowsCount = float.Parse(dt.Rows.Count.ToString());
//            Total = dtRowsCount / 10;
//            int nopages = (int)Math.Ceiling(Total);
//            Session["totalcount"] = nopages;
//            //int nopages = dtCount / 20;



//            DataTable dtInter = CreateDataTable();
//            int k = 0;
//            for (int i = 1; i <= nopages; i++)
//            {

//                pdfDoc.NewPage();
//                //RefId

//                #region Switch
//                iTextSharp.text.Image logo = iTextSharp.text.Image.GetInstance("C:\\inetpub\\wwwroot\\APCRDAPA\\UserInterface\\DPA\\" + villagename + "\\Trail.jpg");
//                switch (RefId)
//                {
//                    case "1":
//                        logo = iTextSharp.text.Image.GetInstance("C:\\inetpub\\wwwroot\\APCRDAPA\\UserInterface\\DPA\\" + villagename + "\\Trail1.jpg");
//                        break;
//                    case "2":
//                        logo = iTextSharp.text.Image.GetInstance("C:\\inetpub\\wwwroot\\APCRDAPA\\UserInterface\\DPA\\" + villagename + "\\Trail2.jpg");
//                        break;
//                    case "3":
//                        logo = iTextSharp.text.Image.GetInstance("C:\\inetpub\\wwwroot\\APCRDAPA\\UserInterface\\DPA\\" + villagename + "\\Trail3.jpg");
//                        break;
//                    case "4":
//                        logo = iTextSharp.text.Image.GetInstance("C:\\inetpub\\wwwroot\\APCRDAPA\\UserInterface\\DPA\\" + villagename + "\\Trail4.jpg");
//                        break;
//                    case "5":
//                        logo = iTextSharp.text.Image.GetInstance("C:\\inetpub\\wwwroot\\APCRDAPA\\UserInterface\\DPA\\" + villagename + "\\Trail5.jpg");
//                        break;
//                    case "6":
//                        logo = iTextSharp.text.Image.GetInstance("C:\\inetpub\\wwwroot\\APCRDAPA\\UserInterface\\DPA\\" + villagename + "\\Trail6.jpg");
//                        break;
//                    case "7":
//                        logo = iTextSharp.text.Image.GetInstance("C:\\inetpub\\wwwroot\\APCRDAPA\\UserInterface\\DPA\\" + villagename + "\\Trail7.jpg");
//                        break;
//                    case "8":
//                        logo = iTextSharp.text.Image.GetInstance("C:\\inetpub\\wwwroot\\APCRDAPA\\UserInterface\\DPA\\" + villagename + "\\Trail8.jpg");
//                        break;
//                    case "9":
//                        logo = iTextSharp.text.Image.GetInstance("C:\\inetpub\\wwwroot\\APCRDAPA\\UserInterface\\DPA\\" + villagename + "\\Trail9.jpg");
//                        break;
//                    case "10":
//                        logo = iTextSharp.text.Image.GetInstance("C:\\inetpub\\wwwroot\\APCRDAPA\\UserInterface\\DPA\\" + villagename + "\\Trail10.jpg");
//                        break;
//                    case "11":
//                        logo = iTextSharp.text.Image.GetInstance("C:\\inetpub\\wwwroot\\APCRDAPA\\UserInterface\\DPA\\" + villagename + "\\Trail11.jpg");
//                        break;
//                    case "12":
//                        logo = iTextSharp.text.Image.GetInstance("C:\\inetpub\\wwwroot\\APCRDAPA\\UserInterface\\DPA\\" + villagename + "\\Trail12.jpg");
//                        break;
//                    case "13":
//                        logo = iTextSharp.text.Image.GetInstance("C:\\inetpub\\wwwroot\\APCRDAPA\\UserInterface\\DPA\\" + villagename + "\\Trail13.jpg");
//                        break;
//                    case "14":
//                        logo = iTextSharp.text.Image.GetInstance("C:\\inetpub\\wwwroot\\APCRDAPA\\UserInterface\\DPA\\" + villagename + "\\Trail14.jpg");
//                        break;
//                    case "15":
//                        logo = iTextSharp.text.Image.GetInstance("C:\\inetpub\\wwwroot\\APCRDAPA\\UserInterface\\DPA\\" + villagename + "\\Trail15.jpg");
//                        break;
//                    default:
//                        logo = iTextSharp.text.Image.GetInstance("C:\\inetpub\\wwwroot\\APCRDAPA\\UserInterface\\DPA\\" + villagename + "\\Trail.jpg");
//                        break;
//                }
//                #endregion


//                PdfPCell image_header = new PdfPCell(logo);
//                image_header.HorizontalAlignment = Element.ALIGN_JUSTIFIED_ALL;
//                logo.SetAbsolutePosition(0, 0);
//                logo.ScaleToFit(990f, 1000f);
//                logo.ScalePercent(100f);
//                logo.ScaleAbsoluteHeight(pdfDoc.PageSize.Height);
//                logo.ScaleAbsoluteWidth(600f);

//                logo.Alignment = iTextSharp.text.Image.UNDERLYING;

//                Chunk c2 = new Chunk(" ", FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL, BaseColor.GREEN.Darker()));
//                iTextSharp.text.Paragraph p2 = new iTextSharp.text.Paragraph();
//                p2.Alignment = Element.ALIGN_CENTER;
//                p2.Alignment = Element.TITLE;
//                p2.Add(c2);
//                pdfDoc.Add(p2);

//                Chunk c3 = new Chunk(" ", FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL, BaseColor.GREEN.Darker()));
//                iTextSharp.text.Paragraph p3 = new iTextSharp.text.Paragraph();
//                p3.Alignment = Element.ALIGN_CENTER;
//                p3.Alignment = Element.TITLE;
//                p3.Add(c3);
//                pdfDoc.Add(p3);


//                Chunk c8 = new Chunk(" ", FontFactory.GetFont("Arial", 7, iTextSharp.text.Font.NORMAL, BaseColor.RED.Darker()));
//                iTextSharp.text.Paragraph p8 = new iTextSharp.text.Paragraph();
//                p8.Alignment = Element.ALIGN_LEFT;
//                p8.Add(c8);
//                pdfDoc.Add(p8);

//                Chunk c9 = new Chunk(" ", FontFactory.GetFont("Arial", 7, iTextSharp.text.Font.NORMAL, BaseColor.RED.Darker()));
//                iTextSharp.text.Paragraph p9 = new iTextSharp.text.Paragraph();
//                p9.Alignment = Element.ALIGN_LEFT;
//                p9.Add(c9);
//                pdfDoc.Add(p9);

//                Chunk c10 = new Chunk(" ", FontFactory.GetFont("Arial", 7, iTextSharp.text.Font.NORMAL, BaseColor.RED.Darker()));
//                iTextSharp.text.Paragraph p10 = new iTextSharp.text.Paragraph();
//                p10.Alignment = Element.ALIGN_LEFT;
//                p10.Add(c10);
//                pdfDoc.Add(p10);

//                // for  regular plot allocation
//                Chunk c = new Chunk("Rayapudi-1" + " - Jareebu Commercial Plot Allocation Report - Trial " + RefId + "  (" + System.DateTime.Now.ToString("dd/MM/yyyy  HH:mm") + ")", FontFactory.GetFont("Arial", 12, iTextSharp.text.Font.BOLD, BaseColor.BLACK.Darker()));

//                //for cluster venkatapalem jareebu farmers plot allocation
//                //Chunk c = new Chunk(villagename + " - Jareebu Villa Plot Allocation Report - Trial " + RefId + "  (" + System.DateTime.Now.ToString("dd/MM/yyyy  HH:mm") + ")", FontFactory.GetFont("Arial", 12, iTextSharp.text.Font.BOLD, BaseColor.BLACK.Darker()));
//                iTextSharp.text.Paragraph p = new iTextSharp.text.Paragraph();
//                p.Alignment = Element.ALIGN_CENTER;
//                p.Alignment = Element.TITLE;
//                p.Add(c);
//                pdfDoc.Add(p);


//                Chunk c7 = new Chunk(" ", FontFactory.GetFont("Arial", 7, iTextSharp.text.Font.NORMAL, BaseColor.RED.Darker()));
//                iTextSharp.text.Paragraph p7 = new iTextSharp.text.Paragraph();
//                p7.Alignment = Element.ALIGN_LEFT;
//                p7.Add(c7);
//                pdfDoc.Add(p7);


//                pdfDoc.Add(logo);


//                int cnt = i * 10;

//                int startCount;
//                if (k == 0)
//                {
//                    startCount = 0;
//                }
//                else
//                {
//                    startCount = k * 10;
//                }
//                for (int j = startCount; j < cnt; j++)
//                {
//                    if (i == nopages)
//                    {
//                        if (j == Convert.ToInt32(dtRowsCount))
//                        {
//                            break;
//                        }
//                    }
//                    DataRow drow = dtInter.NewRow();
//                    drow["S.No"] = dt.Rows[j]["S.No"];
//                    drow["Option ID"] = dt.Rows[j]["Option ID"];
//                    drow["Allotment ID"] = dt.Rows[j]["Allotment ID"];
//                    drow["Farmer Name"] = dt.Rows[j]["Farmer Name"];
//                    drow["Aadhaar Number"] = dt.Rows[j]["Aadhaar Number"];
//                    drow["Plot Sub Category"] = dt.Rows[j]["Plot Sub Category"];
//                    drow["Quantity"] = dt.Rows[j]["Quantity"];
//                    drow["Plot"] = dt.Rows[j]["Plot"];
//                    drow["Alloted Plot ID"] = dt.Rows[j]["Alloted Plot ID"];
//                    dtInter.Rows.Add(drow);
//                }

//                k++;

//                PdfPTable pdfTable = new PdfPTable(dtInter.Columns.Count);
//                pdfTable.WidthPercentage = 95; // percentage                        
//                pdfTable.DefaultCell.HorizontalAlignment = Element.ALIGN_CENTER;
//                foreach (DataColumn column in dtInter.Columns)
//                {
//                    pdfTable.AddCell(FormatHeaderPhrase(column.ColumnName));
//                }
//                int count = 0;
//                pdfTable.HeaderRows = 1; // this is the end of the table header                     
//                foreach (DataRow row in dtInter.Rows)
//                {
//                    int cellCount = 0;
//                    foreach (object cell in row.ItemArray)
//                    {
//                        if (cellCount == 0)
//                        {
//                            PdfPCell pdfCell = new PdfPCell(FormatPhrase(cell.ToString()));
//                            pdfCell.HorizontalAlignment = Element.ALIGN_CENTER;
//                            pdfTable.AddCell(pdfCell);
//                        }
//                        else if (cellCount == 5 || cellCount == 6 || cellCount == 7)
//                        {
//                            PdfPCell pdfCell = new PdfPCell(FormatPhrase(cell.ToString()));
//                            pdfCell.HorizontalAlignment = Element.ALIGN_CENTER;
//                            pdfTable.AddCell(pdfCell);
//                        }
//                        else
//                        {
//                            PdfPCell pdfCell = new PdfPCell(FormatPhrase(cell.ToString()));
//                            pdfTable.AddCell(pdfCell);
//                        }
//                        cellCount += 1;

//                    }
//                }


//                var footerCell = new PdfPCell(new Phrase("footer"));

//                footerCell.Colspan = 3;
//                footerCell.HorizontalAlignment = Element.ALIGN_CENTER;
//                pdfTable.AddCell(footerCell);

//                float[] widths = new float[] { 15f, 45f, 65f, 80f, 40f, 15f, 15f, 15f, 45f };
//                pdfTable.SetWidths(widths);
//                pdfDoc.Add(pdfTable);

//                Chunk c171 = new Chunk("Note: For Names of all Joint allotees under form 9.3, Please refer orders in form 9.10.", FontFactory.GetFont("Arial", 10, iTextSharp.text.Font.NORMAL, BaseColor.RED.Darker()));

//                iTextSharp.text.Paragraph p171 = new iTextSharp.text.Paragraph();
//                p171.IndentationLeft = 15;

//                p171.Add(c171);
//                pdfDoc.Add(p171);
//                string pagescount = Convert.ToString(i) + "/" + Convert.ToString(nopages);





//                dtInter.Clear();
//            }




//        }


//        pdfDoc.Close();
//        Response.ContentType = "application/pdf";
//        //for regular plot allocation
//        Response.AddHeader("content-disposition", "attachment; filename=" + villagename + " Commercial_Plot_Allocation_Report-Trail " + RefId + ".pdf");

//        // for venkata palem jareebu plokt allocation
//        //Response.AddHeader("content-disposition", "attachment; filename=" + villagename + " JAREEBU_Villa_Plot_Allocation_Report-Trail " + RefId + ".pdf");


//        Response.End();



//        HttpContext.Current.Response.Flush();
//        HttpContext.Current.Response.End();


//    }
//    catch (DocumentException de)
//    {
//        System.Web.HttpContext.Current.Response.Write(de.Message);
//    }
//    catch (IOException ioEx)
//    {
//        System.Web.HttpContext.Current.Response.Write(ioEx.Message);
//    }
//    catch (Exception ex)
//    {
//        System.Web.HttpContext.Current.Response.Write(ex.Message);
//    }

//}
    