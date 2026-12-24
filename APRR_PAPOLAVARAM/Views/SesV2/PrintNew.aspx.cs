using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.pdf.parser;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace APRR_PAPOLAVARAM.Views.SesV2
{
    public partial class PrintNew : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            //string reqpath = GeneratePdfsFinal();
     

           // iframe1.Attributes["src"] = ResolveUrl("../PdfHandler.ashx?filepath=" + reqpath);
        }

        public string ReadPDFfilenew(string filename)
        {
            try
            {
                string path = Server.MapPath(@"E:\Dev_Applications\APRR_PAPOLAVARAMDocs\SignDocument\SignedDocument.pdf");


                HttpFileCollection filecol = Request.Files;
                // HttpPostedFile file = filecol[0];
                StringBuilder sb = new StringBuilder();

                //  if (!File.Exists(Filename))
                //string Filepath = fupload.PostedFile.FileName;
                //Filepath = fupload.PostedFile.FileName;

                using (PdfReader pdfReader = new PdfReader(path))
                {
                    for (int page = 1; page <= pdfReader.NumberOfPages; page++)
                    {


                        ITextExtractionStrategy stratergy = new SimpleTextExtractionStrategy();


                        string currentext = PdfTextExtractor.GetTextFromPage(pdfReader, page, stratergy);
                        //string newtext = "Raju";
                        currentext = Encoding.UTF8.GetString(Encoding.Convert(Encoding.Default, Encoding.UTF8, Encoding.UTF8.GetBytes(currentext)));
                        //newtext = Encoding.UTF8.GetString(ASCIIEncoding.Convert(Encoding.Default, Encoding.UTF8, Encoding.Default.GetBytes(currentext)));
                        sb.Append(currentext);
                        sb.Append("");
                        pdfReader.Close();
                        //Label1.Text = currentext;
                        var pdfcontent = currentext;
                        //var pdfcontent1 = newtext;

                        //Label1.Visible = false;
                        // Label1.Text = pdfcontent;
                        if ((pdfcontent == null) || (pdfcontent.Length <= 0) || (pdfcontent == ""))
                        {
                            ScriptManager.RegisterStartupScript(this, GetType(), "AlertCode111", "alert('Do not Upload Empty PDF File');", true);
                            // ScriptManager.RegisterStartupScript(this, GetType(), "AlertCode111", "alert('Please Uploaded File is Empty & Check Reupload file');", true);
                        }
                    }
                   
                }
                return sb.ToString();

            }


            catch (Exception ex)
            {
                return ex.ToString();
            }

        }
        public string GenerateNotes()
        {
            string dt = DateTime.Now.ToString("dd_MM_yyyy_hh_mm_ss_tt");
            string createdby = "Sir";
            string folder = ConfigurationManager.AppSettings["SignDoc"] + "\\" + createdby + "\\";
            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }
            string fpath = ConfigurationManager.AppSettings["SignDoc"] + "\\" + createdby + "\\" + dt + "Signthedocument.pdf";

            BaseFont font = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
            BaseFont Boldfont = BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
            using (FileStream fs = new FileStream(fpath, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                using (iTextSharp.text.Document doc = new iTextSharp.text.Document(PageSize.A4, 2, 2, 10, 10))
                {

                    PdfContentByte overContent;
                    using (PdfWriter writer = PdfWriter.GetInstance(doc, fs))
                    {
                        //Open document for writing
                        doc.Open();
                        //Insert page
                        doc.NewPage();
                        //Alias to DirectContent
                        overContent = writer.DirectContent;
                        overContent.BeginText();
                        overContent.SaveState();
                        //Set the font and size
                        iTextSharp.text.Font chunkfont = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 7f, iTextSharp.text.Font.NORMAL);
                        iTextSharp.text.Font boldchunkfont = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 7f, iTextSharp.text.Font.BOLD);
                        ColumnText ct = new ColumnText(overContent);
                        ColumnText ct1 = new ColumnText(overContent);
                        ColumnText ct2 = new ColumnText(overContent);
                        iTextSharp.text.Font f = new iTextSharp.text.Font();
                        ct.SetSimpleColumn(new Phrase(new Chunk(DateTime.Now.ToString("dd-MM-yyyy hh:mm:ss tt") + "\n\n" + "sreekar", chunkfont)), 30, 820, 550, 36, 10, iTextSharp.text.Element.ALIGN_JUSTIFIED_ALL | iTextSharp.text.Element.ALIGN_TOP);
                        //ct1.SetSimpleColumn(new Phrase(new Chunk(hfname.Value, boldchunkfont)), 400, 750, 550, 36, 10, iTextSharp.text.Element.ALIGN_RIGHT | iTextSharp.text.Element.ALIGN_TOP);
                        //ct2.SetSimpleColumn(new Phrase(new Chunk("(" + hfdesignation.Value + ")", boldchunkfont)), 350, 740, 560, 36, 10, iTextSharp.text.Element.ALIGN_RIGHT | iTextSharp.text.Element.ALIGN_TOP);
                        ct.Go();
                        ct1.Go();
                        ct2.Go();
                        // overContent.SaveState();
                        // overContent.BeginText();
                        // overContent.SetFontAndSize(font, 8);
                        // overContent.ShowTextAligned(PdfContentByte.ALIGN_LEFT, "Date: " + DateTime.Now.ToString("dd-MM-yyyy hh:mm:ss tt"), 40, 800, 0);
                        // overContent.ShowTextAligned(PdfContentByte.ALIGN_LEFT, "Remarks: " + txtinput.Text, 40, 785, 0);
                        // overContent.SetFontAndSize(Boldfont, 8);
                        // overContent.ShowTextAligned(PdfContentByte.ALIGN_RIGHT, hfname.Value, 500, 785, 0);
                        // overContent.ShowTextAligned(PdfContentByte.ALIGN_RIGHT, "(" + hfdesignation.Value + ")", 500, 775, 0);
                        // overContent.ShowText("This is new text added in page " + (pagenumbers + 1));
                        overContent.EndText();
                        overContent.RestoreState();
                        doc.Close();
                    }
                }
            }
            return fpath;

        }


        public static string GeneratePdfsFinal()
        {

            string dt = DateTime.Now.ToString("dd_MM_yyyy_hh_mm_ss_tt");
            string fpath = ConfigurationManager.AppSettings["APRR_PAPOLAVARAMPackagesDocs"] + "\\" + "PrintTablesFinal_"+ dt + ".pdf";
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
                   //url = "http://localhost/Views/SesV2/PrintTables.aspx";
                    url = "https://uat-apcrda.aptonline.in:8443/APRRPackagesDocs/Views/SesV2/PrintTables.aspx";
                   

                    string path = ConfigurationManager.AppSettings["APRRPackagesDocs"] + "\\" + "EmptyPdf.pdf";
                    //string path = "E:\\APRR_PAPOLAVARAMPackagesDocs\\";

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
                        p.StartInfo.Arguments = switches + " " + url + "PrintTablesFinal_" + dt +".pdf";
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


        //public static void ExtractImagesFromPDF(string sourcePdf, string outputPath)
        //{
        //    // NOTE:  This will only get the first image it finds per page.
        //    PdfReader pdf = new PdfReader(sourcePdf);
        //    RandomAccessFileOrArray raf = new iTextSharp.text.pdf.RandomAccessFileOrArray(sourcePdf);

        //    try
        //    {
        //        for (int pageNumber = 1; pageNumber <= pdf.NumberOfPages; pageNumber++)
        //        {
        //            PdfDictionary pg = pdf.GetPageN(pageNumber);

        //            // recursively search pages, forms and groups for images.
        //            PdfObject obj = FindImageInPDFDictionary(pg);
        //            if (obj != null)
        //            {

        //                int XrefIndex = Convert.ToInt32(((PRIndirectReference)obj).Number.ToString(System.Globalization.CultureInfo.InvariantCulture));
        //                PdfObject pdfObj = pdf.GetPdfObject(XrefIndex);
        //                PdfStream pdfStrem = (PdfStream)pdfObj;
        //                byte[] bytes = PdfReader.GetStreamBytesRaw((PRStream)pdfStrem);
        //                if ((bytes != null))
        //                {
        //                    using (System.IO.MemoryStream memStream = new System.IO.MemoryStream(bytes))
        //                    {
        //                        memStream.Position = 0;
        //                        System.Drawing.Image img = System.Drawing.Image.FromStream(memStream);
        //                        // must save the file while stream is open.
        //                        if (!Directory.Exists(outputPath))
        //                            Directory.CreateDirectory(outputPath);

        //                        string path = Path.Combine(outputPath, String.Format(@"{0}.jpg", pageNumber));
        //                        System.Drawing.Imaging.EncoderParameters parms = new System.Drawing.Imaging.EncoderParameters(1);
        //                        parms.Param[0] = new System.Drawing.Imaging.EncoderParameter(System.Drawing.Imaging.Encoder.Compression, 0);
        //                        System.Drawing.Imaging.ImageCodecInfo jpegEncoder = Utilities.GetImageEncoder("JPEG");
        //                        img.Save(path, jpegEncoder, parms);
        //                    }
        //                }
        //            }
        //        }
        //    }
        //    catch
        //    {
        //        throw;
        //    }
        //    finally
        //    {
        //        pdf.Close();
        //        raf.Close();
        //    }


        //}

        private static PdfObject FindImageInPDFDictionary(PdfDictionary pg)
        {
            PdfDictionary res =
                (PdfDictionary)PdfReader.GetPdfObject(pg.Get(PdfName.RESOURCES));


            PdfDictionary xobj =
              (PdfDictionary)PdfReader.GetPdfObject(res.Get(PdfName.XOBJECT));
            if (xobj != null)
            {
                foreach (PdfName name in xobj.Keys)
                {

                    PdfObject obj = xobj.Get(name);
                    if (obj.IsIndirect())
                    {
                        PdfDictionary tg = (PdfDictionary)PdfReader.GetPdfObject(obj);

                        PdfName type =
                          (PdfName)PdfReader.GetPdfObject(tg.Get(PdfName.SUBTYPE));

                        //image at the root of the pdf
                        if (PdfName.IMAGE.Equals(type))
                        {
                            return obj;
                        }// image inside a form
                        else if (PdfName.FORM.Equals(type))
                        {
                            return FindImageInPDFDictionary(tg);
                        } //image inside a group
                        else if (PdfName.GROUP.Equals(type))
                        {
                            return FindImageInPDFDictionary(tg);
                        }

                    }
                }
            }

            return null;

        }


        public string ReadPDFfile()
        {
            try
            {
                string path = Server.MapPath("~/Files/Signthedocument.pdf");


                //  HttpFileCollection filecol = Request.Files;
                // HttpPostedFile file = filecol[0];
                StringBuilder sb = new StringBuilder();

                //  if (!File.Exists(Filename))
                //string Filepath = fupload.PostedFile.FileName;
                //Filepath = fupload.PostedFile.FileName;

                iTextSharp.text.Document pdfdoc = new iTextSharp.text.Document();
              




                using (PdfReader pdfReader = new PdfReader(path))
                {
                    for (int page = 1; page <= pdfReader.NumberOfPages; page++)
                    {

                                                                                               

                        ITextExtractionStrategy stratergy = new SimpleTextExtractionStrategy();

                            string currentext = PdfTextExtractor.GetTextFromPage(pdfReader, page, stratergy);

                            string newtext = "";
                            currentext = Encoding.UTF8.GetString(Encoding.Convert(Encoding.Default, Encoding.UTF8, Encoding.UTF8.GetBytes(currentext)));

                            newtext = Encoding.UTF8.GetString(ASCIIEncoding.Convert(Encoding.Default, Encoding.UTF8, Encoding.Default.GetBytes(newtext)));
                            sb.Append(currentext);
                            sb.Append("");
                            pdfReader.Close();
                            //Label1.Text = currentext;
                            var pdfcontent = currentext;
                            var pdfcontent1 = newtext;

                            //Label1.Visible = false;
                            // Label1.Text = pdfcontent;
                            if ((pdfcontent == null) || (pdfcontent.Length <= 0) || (pdfcontent == ""))
                            {
                                //ScriptManager.RegisterStartupScript(this, GetType(), "AlertCode111", "alert('Do not Upload Empty PDF File');", true);
                                ScriptManager.RegisterStartupScript(this, GetType(), "AlertCode111", "alert('Please Check, Uploaded File is Empty');", true);
                            }
                       
                        // txtinput.Text = sb.ToString();
                    }
                    return sb.ToString();


                }
            }


            catch (Exception ex)
            {
                return ex.ToString();
            }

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


        private static void AppendtoDocument(string sourcepath, string outputpath, string neededpages)
        {
           


            var sourceDocumentstream = new FileStream(sourcepath,FileMode.Open,FileAccess.Read);
            var destinationDocumentstream = new FileStream(outputpath,FileMode.Create);
            var pdfconcat = new PdfConcatenate(destinationDocumentstream);

            var pdfreader = new PdfReader(sourceDocumentstream);
            pdfreader.SelectPages(neededpages);
            pdfconcat.AddPages(pdfreader);
            iTextSharp.text.Document pdfDoc = new iTextSharp.text.Document(PageSize.A4, 10, 10, 10, 10);

            PdfWriter writer = PdfWriter.GetInstance(pdfDoc, new FileStream(sourcepath,FileMode.Create));

            pdfDoc.Open();

            Chunk c9 = new Chunk("Sometext", FontFactory.GetFont("Arial", 10, iTextSharp.text.Font.NORMAL, BaseColor.RED.Darker()));
            iTextSharp.text.Paragraph p9 = new iTextSharp.text.Paragraph();
            p9.Alignment = Element.ALIGN_CENTER;
            p9.Add(c9);
            pdfDoc.Add(p9);


            pdfreader.Close();
            pdfconcat.Close();


        }



        public void ExportToPdf()
        {
            string pages = "";

            string path = Server.MapPath("~/Files/Signthedocument.pdf");
            //AppendtoDocument(path, path, pages);

            //calling the transfer data querry

            bool result = false;


         
            //DataTable myDataTable = new DataTable();
            //myDataTable.Columns["S.No"].SetOrdinal(0);
            //myDataTable.Columns["Option ID"].SetOrdinal(1);
            //myDataTable.Columns["Allotment ID"].SetOrdinal(2);
            //myDataTable.Columns["Farmer Name"].SetOrdinal(3);
            //myDataTable.Columns["Aadhaar Number"].SetOrdinal(4);
            //myDataTable.Columns["Plot Sub Category"].SetOrdinal(5);
            //myDataTable.Columns["Quantity"].SetOrdinal(6);
            //myDataTable.Columns["Plot"].SetOrdinal(7);
            //myDataTable.Columns["Alloted Plot ID"].SetOrdinal(8);

            iTextSharp.text.Document pdfDoc = new iTextSharp.text.Document(PageSize.A4, 10, 10, 10, 10);

            try
            {
             
              
                PdfWriter writer = PdfWriter.GetInstance(pdfDoc, System.Web.HttpContext.Current.Response.OutputStream);

                pdfDoc.Open();

           
                writer.PageEvent = new Footer1();

                //footer row 

                // DataTable dt = myDataTable;
                string pdfdata = ReadPDFfile();

                if (pdfdata != null)
                {

                    //float Total = 0;
                    //float dtRowsCount = float.Parse(dt.Rows.Count.ToString());
                    //Total = dtRowsCount / 10;
                    //int nopages = (int)Math.Ceiling(Total);
                    //Session["totalcount"] = nopages;
                    //int nopages = dtCount / 20;



                    //DataTable dtInter = CreateDataTable();
                    //int k = 0;
                    //for (int i = 1; i <= nopages; i++)
                    //{

                        pdfDoc.NewPage();
                        //RefId

                     


                      

                        Chunk c2 = new Chunk(" ", FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL, BaseColor.GREEN.Darker()));
                        iTextSharp.text.Paragraph p2 = new iTextSharp.text.Paragraph();
                        p2.Alignment = Element.ALIGN_CENTER;
                        p2.Alignment = Element.TITLE;
                        p2.Add(c2);
                        pdfDoc.Add(p2);

                        Chunk c3 = new Chunk(pdfdata, FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL, BaseColor.GREEN.Darker()));
                        iTextSharp.text.Paragraph p3 = new iTextSharp.text.Paragraph();
                        p3.Alignment = Element.ALIGN_CENTER;
                        p3.Alignment = Element.TITLE;
                        p3.Add(c3);
                        pdfDoc.Add(p3);


                        Chunk c8 = new Chunk(" ", FontFactory.GetFont("Arial", 7, iTextSharp.text.Font.NORMAL, BaseColor.RED.Darker()));
                        iTextSharp.text.Paragraph p8 = new iTextSharp.text.Paragraph();
                        p8.Alignment = Element.ALIGN_LEFT;
                        p8.Add(c8);
                        pdfDoc.Add(p8);

                        Chunk c9 = new Chunk(txtsign.Text, FontFactory.GetFont("Arial", 7, iTextSharp.text.Font.NORMAL, BaseColor.RED.Darker()));
                        iTextSharp.text.Paragraph p9 = new iTextSharp.text.Paragraph();
                        p9.Alignment = Element.ALIGN_LEFT;
                        p9.Add(c9);
                        pdfDoc.Add(p9);

                        Chunk c10 = new Chunk(" ", FontFactory.GetFont("Arial", 7, iTextSharp.text.Font.NORMAL, BaseColor.RED.Darker()));
                        iTextSharp.text.Paragraph p10 = new iTextSharp.text.Paragraph();
                        p10.Alignment = Element.ALIGN_LEFT;
                        p10.Add(c10);
                        pdfDoc.Add(p10);

                        // for  regular plot allocation
                        //Chunk c = new Chunk("Rayapudi-1" + " - Jareebu Commercial Plot Allocation Report - Trial " + RefId + "  (" + System.DateTime.Now.ToString("dd/MM/yyyy  HH:mm") + ")", FontFactory.GetFont("Arial", 12, iTextSharp.text.Font.BOLD, BaseColor.BLACK.Darker()));

                        ////for cluster venkatapalem jareebu farmers plot allocation
                        ////Chunk c = new Chunk(villagename + " - Jareebu Villa Plot Allocation Report - Trial " + RefId + "  (" + System.DateTime.Now.ToString("dd/MM/yyyy  HH:mm") + ")", FontFactory.GetFont("Arial", 12, iTextSharp.text.Font.BOLD, BaseColor.BLACK.Darker()));
                        //iTextSharp.text.Paragraph p = new iTextSharp.text.Paragraph();
                        //p.Alignment = Element.ALIGN_CENTER;
                        //p.Alignment = Element.TITLE;
                        //p.Add(c);
                        //pdfDoc.Add(p);


                        Chunk c7 = new Chunk(" ", FontFactory.GetFont("Arial", 7, iTextSharp.text.Font.NORMAL, BaseColor.RED.Darker()));
                        iTextSharp.text.Paragraph p7 = new iTextSharp.text.Paragraph();
                        p7.Alignment = Element.ALIGN_LEFT;
                        p7.Add(c7);
                        pdfDoc.Add(p7);

                }

               
                pdfDoc.Close();
             
                Response.ContentType = "application/pdf";
               
                //for regular plot allocation
                Response.AddHeader("content-disposition", "inline; filename=NewName.pdf");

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
        private Phrase FormatPhrase(string value)
        {
            return new Phrase(value, FontFactory.GetFont(FontFactory.TIMES, 8));
        }
        private static Phrase FormatHeaderPhrase(string value)
        {
            return new Phrase(value, FontFactory.GetFont(FontFactory.TIMES, 8, iTextSharp.text.Font.BOLD, new iTextSharp.text.BaseColor(0, 0, 255)));
        }

        protected void btnprint_Click(object sender, EventArgs e)
        {
            //string sourcepath, outputpath, neededpages = "1";
            //sourcepath = Server.MapPath("~/Files/Signthedocument.pdf");
            // outputpath = Server.MapPath("~/Files/Signthedocument_1.pdf");


            //if (!Directory.Exists(outputpath))
            //{
            //    Directory.CreateDirectory(outputpath);
            //}

            //AppendtoDocument(sourcepath, outputpath, neededpages);
            //  ExportToPdf();

            GenerateNotes();
        }
    }
}

public partial class Footer1 : PdfPageEventHelper
{

    public override void OnEndPage(PdfWriter writer, Document doc)
    {

        //string str = Convert.ToString(writer.PageNumber);// +"/" + Convert.ToString("");
        //int total = (int)HttpContext.Current.Session["totalcount"];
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