using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


namespace APRR_PAPOLAVARAM.Views
{
    public partial class CImage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            #region " Browser History "
            //HttpBrowserCapabilities getbrowser = Request.Browser;
            //try
            //{
            //    string Type = getbrowser.Type;
            //    string browsername = getbrowser.Browser;
            //    string version = getbrowser.Version;
            //    string Platform = getbrowser.Platform;
            //    string formurl = HttpContext.Current.Request.Url.AbsoluteUri;
            //    HttpRequest request = base.Request;
            //    string IPAddress = request.UserHostAddress;

            //    bool Result = false;
            //    BrowserHistoryBAL TAction = new BrowserHistoryBAL();
            //    Result = TAction.InsertBrowserDetails(Type, browsername, version, IPAddress.Trim(), Platform, formurl, "CImage");
            //}
            //catch (Exception ex)
            //{


            //}

            #endregion

            Response.Clear();
            int height = 30;
            int width = 80;

            Bitmap bmp = new Bitmap(width, height);
            RectangleF rectf = new RectangleF(10, 5, 0, 0);
            Graphics g = Graphics.FromImage(bmp);
            g.Clear(Color.White);
            Random objRandom = new Random();

            //g.DrawLine(Pens.Black, objRandom.Next(0, 50), objRandom.Next(10, 30), objRandom.Next(0, 200), objRandom.Next(0, 50));       g.DrawRectangle(Pens.Blue, objRandom.Next(0, 20), objRandom.Next(0, 20), objRandom.Next(50, 80), objRandom.Next(0, 20));      g.DrawLine(Pens.Blue, objRandom.Next(0, 20), objRandom.Next(10, 50), objRandom.Next(100, 200), objRandom.Next(0, 80));

            Brush objBrush = default(Brush);
            HatchStyle[] aHatchStyles = new HatchStyle[]
            {  
             // HatchStyle.BackwardDiagonal, HatchStyle.DashedDownwardDiagonal,  HatchStyle.DashedHorizontal, HatchStyle.DashedUpwardDiagonal,  HatchStyle.DashedVertical,   HatchStyle.DiagonalCross,  HatchStyle.Divot, HatchStyle.DottedDiamond,  HatchStyle.Horizontal, HatchStyle.HorizontalBrick,HatchStyle.LargeCheckerBoard, HatchStyle.LargeConfetti ,

             HatchStyle.DottedGrid,HatchStyle.ForwardDiagonal,HatchStyle.Cross, HatchStyle.DiagonalBrick ,  HatchStyle.LargeGrid, HatchStyle.LightDownwardDiagonal, HatchStyle.LightHorizontal

            };

            RectangleF oRectangleF = new RectangleF(0, 0, 300, 300);
            //   objBrush = new HatchBrush(aHatchStyles[objRandom.Next(aHatchStyles.Length - 2)], Color.FromArgb((objRandom.Next(100, 255)), (objRandom.Next(100, 255)), (objRandom.Next(100, 255))), Color.LightBlue);

            objBrush = new HatchBrush(aHatchStyles[objRandom.Next(aHatchStyles.Length - 1)], Color.Blue, Color.White);
            g.FillRectangle(objBrush, oRectangleF);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;


            string randomStr = "";
            randomStr = GenerateRandomCode();
            Session.Add("CaptchaImageText", randomStr);
            g.DrawString(randomStr, new Font("Courier", 15, FontStyle.Strikeout), Brushes.Black, 6, 6);
            g.DrawRectangle(new Pen(Color.Blue), 1, 1, width - 2, height - 2);
            g.Flush();
            Response.ContentType = "image/jpeg";
            bmp.Save(Response.OutputStream, ImageFormat.Jpeg);
            g.Dispose();
            bmp.Dispose();






            //Bitmap objBMP = new System.Drawing.Bitmap(80, 30);
            //Graphics objGraphics = System.Drawing.Graphics.FromImage(objBMP);
            //objGraphics.Clear(Color.AliceBlue);
            //objGraphics.TextRenderingHint = TextRenderingHint.AntiAlias;
            ////' Configure font to use for text
            //Font objFont = new Font("Arial", 12, FontStyle.Bold);
            //string randomStr = "";
            //int[] myIntArray = new int[5];


            ////That is to create the random # and add it to our string 
            //// int x; 
            ////Random autoRand = new Random();
            ////for (x = 0; x < 5; x++)
            ////{
            ////    myIntArray[x] = System.Convert.ToInt32(autoRand.Next(0, 9));
            ////    randomStr += (myIntArray[x].ToString());
            ////}
            //randomStr = GenerateRandomCode();
            ////This is to add the string to session cookie, to be compared later
            //Session.Add("CaptchaImageText", randomStr);
            ////' Write out the text
            //objGraphics.DrawString(randomStr, objFont, Brushes.Black, 6, 6);
            ////' Set the content type and return the image  
            //Response.ContentType = "image/GIF";
            //objBMP.Save(Response.OutputStream, ImageFormat.Gif);
            //objFont.Dispose();
            //objGraphics.Dispose();
            //objBMP.Dispose();
        }

        private string GenerateRandomCode()
        {
            Random r = new Random();
            string s = "";
            for (int j = 0; j < 5; j++)
            {
                int i = r.Next(3);
                int ch;
                switch (i)
                {
                    case 1:
                        ch = r.Next(0, 9);
                        s = s + ch.ToString();
                        break;
                    case 2:
                        ch = r.Next(0, 9);
                        //ch = r.Next(65, 90);
                        s = s + ch.ToString();
                        //s = s + Convert.ToChar(ch).ToString();
                        break;
                    case 3:
                        ch = r.Next(0, 9);
                        //ch = r.Next(97, 122);
                        s = s + ch.ToString();
                        //s = s + Convert.ToChar(ch).ToString();
                        break;
                    default:
                        ch = r.Next(0, 9);
                        //ch = r.Next(97, 122);
                        s = s + ch.ToString();
                        //s = s + Convert.ToChar(ch).ToString();
                        break;
                }
                r.NextDouble();
                r.Next(100, 1999);
            }
            return s;
        }
    }
}