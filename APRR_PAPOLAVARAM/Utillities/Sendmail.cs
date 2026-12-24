using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mail;

namespace APRR_PAPOLAVARAM.Utillities
{
    public class Sendmail
    {
        public string SendMail(string toAddress, string fromAddress, string subject, string mailContent, string fullfilepath)
        {
            string PATH = fullfilepath;//"D:\\Documents\\APCRDA\\NOC Documents\\";
            string bodyText = mailContent;
            System.Web.Mail.MailMessage mm = new System.Web.Mail.MailMessage();
            mm.From = fromAddress;
            mm.To = toAddress;
            mm.Subject = subject;
            
            mm.BodyFormat = System.Web.Mail.MailFormat.Html;
            mm.Body = bodyText;
          
            if (fullfilepath != "")
            {
                MailAttachment obj = new MailAttachment(fullfilepath);
                mm.Attachments.Add(obj);
            }
            // SmtpMail.SmtpServer = "10.10.13.27";
            //SmtpMail.SmtpServer = "10.100.100.17";

            //SmtpMail.SmtpServer = "10.100.100.38";

            SmtpMail.SmtpServer = "10.100.100.169";  // IP Address Changed by Rambabu on 05/02/2020

            string errorMsg = string.Empty;
            try
            {
                SmtpMail.Send(mm);
            }
            catch (Exception ex)
            {
                errorMsg = ex.Message.ToString();
            }
            if (errorMsg.Length > 0)
                return "True";
            //return errorMsg;
            else
                return "True";
        }
    }
}