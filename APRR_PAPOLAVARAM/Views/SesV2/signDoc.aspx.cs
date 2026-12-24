using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.pdf.parser;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace APRR_PAPOLAVARAM.Views.SesV2
{
    public partial class signDoc : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        private void SignPdf(string remarks)
        {
           // string[] filepaths = Directory.GetFiles(@"E:\APRR_PAPOLAVARAMPackagesDocs\Documentsign");//E:\APRR_PAPOLAVARAMPackagesDocs\Documentsign
           


                string oldFile = "~/Files/Signthedocument.pdf";
                string newFile = @"E:\APRR_PAPOLAVARAMPackagesDocs\Documentsign";
                RandomAccessFileOrArray RA = new RandomAccessFileOrArray(Request.MapPath(oldFile));
                // open the reader
                PdfReader reader = new PdfReader(RA.ToString());
                Rectangle size = reader.GetPageSizeWithRotation(1);
                iTextSharp.text.Document document = new iTextSharp.text.Document(size);

                // open the writer
                FileStream fs = new FileStream(newFile, FileMode.Create, FileAccess.Write);
                PdfWriter writer = PdfWriter.GetInstance(document, fs);
                document.Open();

                // the pdf content
                PdfContentByte cb = writer.DirectContent;

                // select the font properties
                BaseFont bf = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
                cb.SetColorFill(BaseColor.DARK_GRAY);
                cb.SetFontAndSize(bf, 8);

                // write the text in the pdf content
                cb.BeginText();
                // string text = "Some random blablablabla...";
                string text = remarks;
                // put the alignment and coordinates here
                cb.ShowTextAligned(1, text, 520, 640, 0);
                cb.EndText();
                cb.BeginText();
                text = "Other random blabla...";
                // put the alignment and coordinates here
                cb.ShowTextAligned(2, text, 100, 200, 0);
                cb.EndText();

                // create the new page and add it to the pdf
                PdfImportedPage page = writer.GetImportedPage(reader, 1);
                cb.AddTemplate(page, 0, 0);

                // close the streams and voilá the file should be changed :)
                document.Close();
                fs.Close();
                writer.Close();
                reader.Close();
            
        }

        protected void btnsave_Click(object sender, EventArgs e)
        {
            SignPdf(txtinput.Text);
        }
    }
}