using BAL;
using DAL;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace APRR_PAPOLAVARAM.Views.SesV3
{
    public partial class IntegrationHabitation_V3 : System.Web.UI.Page
    {
       
        //public static int count = 0;
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                Page.MaintainScrollPositionOnPostBack = true;
                if (Session["LoginUserName"] == null)
                {
                    Response.Redirect("/APRRPACK/Views/Login.aspx");
                }
                else
                {
                    if (!IsPostBack)
                    {
                        UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
                        string userid = string.Empty;

                        if (portalUser != null)
                        {
                            userid = portalUser.UserID.ToString();
                            
                            //Session["Userid"] = userid;
                        }

                        ///Getresult(userid);
                        /// 
                        GetDetails(userid);


                    }
                }
            }
            catch (Exception)
            {

                throw;
            }

            //   GetDetails();
        }
        // static HttpClient client = new HttpClient();
        //[TimeoutFilter]
        #region Getdetails
        private static string GetDetails(string userid)
        {
            string Result = string.Empty;
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls | (SecurityProtocolType)768
                     | (SecurityProtocolType)3072 | SecurityProtocolType.Ssl3;
                ServicePointManager.ServerCertificateValidationCallback = delegate (object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors) { return true; };


                UsersBAL objbalget = new UsersBAL();
                DataTable dthhsids = objbalget.get_HHS_Idsfor_Polavaram();
                string HOSEHOLD_ID = string.Empty;
                for (int i = 0; i <= (dthhsids.Rows.Count - 1); i++)
                {
                    HOSEHOLD_ID = dthhsids.Rows[i]["HOSEHOLD_ID"].ToString().Trim();

                    //Kunavaram	10491209	S.Kothagudem
                    /////////string HOSEHOLD_ID = "HH60672007081920200616071120826";
                    //string SACHIVALAYAM_CODE1 = "10491263";
                    //string HABITATION_NAME1 = "Chintoor (P)";
                    string apiUrl = "https://polavaramrr.ap.gov.in:6781/sessurveydashboardapp/getdocindvdlrecords";
                    var input = new
                    {
                        HOSEHOLD_ID = HOSEHOLD_ID
                        //SACHIVALAYAM_CODE = SACHIVALAYAM_CODE1,
                        //HABITATION_NAME = HABITATION_NAME1
                    };
                    string inputJson = (new JavaScriptSerializer()).Serialize(input);
                    MyWebClient mywebClient = new MyWebClient();
                    //WebClient client = new WebClient();

                    mywebClient.Headers["Content-type"] = "application/json";
                    mywebClient.Encoding = Encoding.UTF8;
                    //ServicePointManager.DefaultConnectionLimit = 200;

                    string json = mywebClient.UploadString(apiUrl, inputJson);

                    var serilizerobj = new JavaScriptSerializer();
                    serilizerobj.MaxJsonLength = Int32.MaxValue;
                    HabitationInputs customers = JsonConvert.DeserializeObject<HabitationInputs>(json);

                    if (customers.data.Rows.Count > 0)
                    {
                        IntigrationamaravathiHHSDocs iwa = new IntigrationamaravathiHHSDocs();
                        UsersDAL objdal = new UsersDAL();
                        UsersBAL objbal = new UsersBAL();

                        DataTable dt = customers.data;
                        if (dt.Rows.Count > 0)
                        {
                            foreach (DataRow dr in dt.Rows)
                            {
                                try
                                {

                                    iwa.id = dr["id"].ToString();
                                    iwa.HOSEHOLD_ID = dr["HOSEHOLD_ID"].ToString();
                                    iwa.FAMILY_DETAILS = dr["FAMILY_DETAILS"].ToString();
                                    iwa.AADHAR = dr["AADHAR"].ToString();
                                    iwa.aadharimage = dr["aadharimage"].ToString();
                                    iwa.ration_card_file = dr["ration_card_file"].ToString();
                                    iwa.passportfile = dr["passportfile"].ToString();
                                    iwa.voteridfile = dr["voteridfile"].ToString();
                                    iwa.drivinglicencefile = dr["drivinglicencefile"].ToString();
                                    iwa.marriagecirtificateimg = dr["marriagecirtificateimg"].ToString();
                                    iwa.persondesibilityfile = dr["persondesibilityfile"].ToString();
                                    iwa.schooltcfile = dr["schooltcfile"].ToString();
                                    iwa.school_marklist = dr["school_marklist"].ToString();
                                    iwa.caste_certificate = dr["caste_certificate"].ToString();
                                    iwa.pancardfile = dr["pancardfile"].ToString();
                                    iwa.divorce_certificate = dr["divorce_certificate"].ToString();
                                    iwa.bank_details_file = dr["bank_details_file"].ToString();
                                    iwa.other_study_cirtificate_file = dr["other_study_cirtificate_file"].ToString();
                                    iwa.back_ration_card_file = dr["back_ration_card_file"].ToString();


                                    iwa.CreatedBy = userid;
                                    DataTable dtsave = objbal.IntegrationwithamaravathiHHS_Docs_Insert(iwa);

                                }
                                catch (Exception ex)
                                {
                                    //ex.Message.ToString();
                                }




                            }
                        }
                    }
                    else
                    {
                    }





                }










            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
            return Result;
        }

        public void Getresult(string userid)
        {
            string res = GetDetails(userid);
            int count = 0;
            if (count > 0)
            {


                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error !','Insertion Faild!','error');", true);
                return;
            }
            else
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success !','successfully Inserted!','success');", true);

            }

        }
        #endregion

        public string settimeout()
        {
            return "";
        }
        public class Jsondata
        {
            public List<HabitationInputs> Data { get; set; }
        }
        public class HabitationInputs
        {
            public string HOSEHOLD_ID { get; set; }
            //public string SACHIVALAYAM_CODE { get; set; }
            //public string HABITATION_NAME { get; set; }
            public DataTable data { get; set; }
        }

        public class MyWebClient : WebClient
        {
            protected override WebRequest GetWebRequest(Uri address)
            {
                WebRequest w = base.GetWebRequest(address);
                w.Timeout = 20000 * 60 * 1000;
                return w;
            }
        }
    }
}
