//using APRR_PAPOLAVARAM.SMSGateway;
//using APRR_PAPOLAVARAM.SMSGateway;
//using APRR_PAPOLAVARAM.SMSService;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Web;
//using APRR_PAPOLAVARAM.SMSGateway;
//using APRR_PAPOLAVARAM.SMSGateway;



namespace APRR_PAPOLAVARAM.Utillities
{
    public class SendSMSClass
    {
      
        public string SendSMS(string message, string phoneNo, String templateid)
        {
          
            //user id :  dydir_admin_eseva @ap.gov.in
            //Psw: DirESD@2020.

            //Security Key: 36a41c95 - 8d06 - 4398 - bf72 - c01cd739b2a1

            //string username = "dydir_admin_eseva@ap.gov.in";
            //string password = "DirESD@2020"; 

            string username = "APGOVT-APSHCL";
            string password = "Housing@123";

            string senderid = "GOVTAP";

            String secureKey = "36a41c95-8d06-4398-bf72-c01cd739b2a1";
            //36a41c95-8d06-4398-bf72-c01cd739b2a1

            //String templateid = "1007612291008880738"; // Static

            //String templateid = "1007130112656599221"; // Dynamic


            //1007130112656599221 - Dynamic Content
            //1007612291008880738 - Static Content



            //Latest Generated Secure Key
            Stream dataStream;
            #region Added by Tulasi on 01/03/2018 for https integration
            ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
            //HttpWebRequest request = (HttpWebRequest)WebRequest.Create("https://msdgweb.mgov.gov.in/esms/sendsmsrequest");

            HttpWebRequest request = (HttpWebRequest)WebRequest.Create("https://msdgweb.mgov.gov.in/esms/sendsmsrequestDLT");
            //ERROR : 423 TEMPLATE_ID is mandatory and it should be 12 or 19 digit length

            #endregion
            request.ProtocolVersion = HttpVersion.Version10;
            request.KeepAlive = false;
            request.ServicePoint.ConnectionLimit = 1;


            //((HttpWebRequest)request).UserAgent = ".NET Framework Example Client";
            ((HttpWebRequest)request).UserAgent = "Mozilla/4.0 (compatible; MSIE 5.0; Windows 98; DigExt)";

            request.Method = "POST";
            #region Added by Tulasi on 01/03/2018 for https integration
            System.Net.ServicePointManager.CertificatePolicy = new MyPolicy();
            #endregion

            String encryptedPassword = encryptedPasswod(password);
            String NewsecureKey = hashGenerator(username, senderid, message, secureKey);
            String smsservicetype = "singlemsg"; //For single message.

            String query = "username=" + HttpUtility.UrlEncode(username) +
                "&password=" + HttpUtility.UrlEncode(encryptedPassword) +

                "&smsservicetype=" + HttpUtility.UrlEncode(smsservicetype) +

                "&content=" + HttpUtility.UrlEncode(message) +

                "&mobileno=" + HttpUtility.UrlEncode(phoneNo) +

                "&senderid=" + HttpUtility.UrlEncode(senderid) +
              "&key=" + HttpUtility.UrlEncode(NewsecureKey) +
              "&templateid=" + HttpUtility.UrlEncode(templateid.Trim());



            byte[] byteArray = Encoding.ASCII.GetBytes(query);

            request.ContentType = "application/x-www-form-urlencoded";

            request.ContentLength = byteArray.Length;



            dataStream = request.GetRequestStream();

            dataStream.Write(byteArray, 0, byteArray.Length);

            dataStream.Close();

            WebResponse response = request.GetResponse();

            //Thread.Sleep(60000); // 30 - Seconds

            String Status = ((HttpWebResponse)response).StatusDescription;

            dataStream = response.GetResponseStream();

            StreamReader reader = new StreamReader(dataStream);

            String responseFromServer = reader.ReadToEnd();

            reader.Close();

            dataStream.Close();

            response.Close();
            // return responseFromServer;
            if (responseFromServer.Length > 2)
            {
                responseFromServer = responseFromServer.Substring(0, 3).Equals("402") ? "OK" : responseFromServer;
            }
            return responseFromServer;
        }
        public static String encryptedPasswod(String password)
        {

            byte[] encPwd = Encoding.UTF8.GetBytes(password);
            //static byte[] pwd = new byte[encPwd.Length];
            HashAlgorithm sha1 = HashAlgorithm.Create("SHA1");
            byte[] pp = sha1.ComputeHash(encPwd);
            // static string result = System.Text.Encoding.UTF8.GetString(pp);
            StringBuilder sb = new StringBuilder();
            foreach (byte b in pp)
            {

                sb.Append(b.ToString("x2"));
            }
            return sb.ToString();

        }

        public static String hashGenerator(String Username, String sender_id, String message, String secure_key)
        {

            StringBuilder sb = new StringBuilder();
            sb.Append(Username).Append(sender_id).Append(message).Append(secure_key);
            byte[] genkey = Encoding.UTF8.GetBytes(sb.ToString());
            //static byte[] pwd = new byte[encPwd.Length];
            System.Security.Cryptography.HashAlgorithm sha1 = HashAlgorithm.Create("SHA512");
            byte[] sec_key = sha1.ComputeHash(genkey);

            StringBuilder sb1 = new StringBuilder();
            for (int i = 0; i < sec_key.Length; i++)
            {
                sb1.Append(sec_key[i].ToString("x2"));
            }
            return sb1.ToString();
        }

        class MyPolicy : ICertificatePolicy
        {
            public bool CheckValidationResult(ServicePoint srvPoint, X509Certificate certificate, WebRequest request, int certificateProblem)
            {
                return true;
            }
        }

    }


    public static  class SendSMSService  
    {
      // SendSMSRequest sm = new SendSMSRequest();
       
        //   AuthHeader

       // AuthHeader _authHeader;
      public static void Sendmessage(string msg,string mobile)
        {
            string vid = "123456";
            string Pname = "Tammileru Project";
            // ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
            SMSServiceSoapClient sc = new SMSServiceSoapClient();
           
            AuthHeader au = new AuthHeader();
            au.Username = "R&R AP";
            au.Password = "R&R@2022";
            //string sd = sc.SendSMS(au, ""+vid+" is your verification code to initiate requiring body registration - eLARRM, APONLN", "9966199602", "R&R AP");
            //string sd = sc.SendSMS(au, "Your requiring body registration for  '"+ Pname + "' is successful . You will get confirmation shortly - eLARRM, APONLN", "9966199602", "R&R AP");

            // string sd = sc.SendSMS(au, "Your OTP for forgot password is "+vid+". Donot share with anyone - eLARRM, APONLN", "9966199602", "R&R AP");
            string username = "CRR00033";
            //string sd = sc.SendSMS(au, "Your Registration for requring body is approved. Following are the login credentials. Username: "+ username + " Password: 123456 - eLARRM, APONLN", "9966199602", "R&R AP");
            string sd = sc.SendSMS(au, msg, mobile, "R&R AP");

        }
       

    }
    public class SMSTemplates
    {
        public const string Verificationcode = "{0} is your verification code to initiate requiring body registration - eLARRM, APONLN";
        public const string requiringbodyregistration = "Your requiring body registration for {0} is successful . You will get confirmation shortly - eLARRM, APONLN";
        public const string Forgetpwd = "Your OTP for forgot password is {0}. Donot share with anyone - eLARRM, APONLN";
        public const string requiringbodyCredentials = "Your Registration for requring body is approved. Following are the login credentials. Username: {0} Password: {1} - eLARRM, APONLN";
        public const string ProjectSubmission = "Your Requisition for the project {0} has been submitted successfully - eLARRM, APONLN";

        public const string Appointments = "You are appointed as {0} for the Project {1}. Following are the login credentials. Username: {2} Password: {3} - eLARRM, APONLN";
        public const string ReferenceNo = "Your requiring body registration for  {0} is successful with reference no {1}. Please note this reference number for future correspondence. - eLARRM, APONLN";



    }
}