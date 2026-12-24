using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.IO;
using System.Net;
using System.Reflection;
using System.Web.Script.Serialization;
using System.Net.Http;
using System.Net.Http.Headers;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Net.Security;
using DAL;
using BAL;
using System.Web.UI;
using System.Web;

namespace APRR_PAPOLAVARAM.Views.SesV2
{
    public partial class IntegrationwithAmaravathi : System.Web.UI.Page
    {
        public static string userid =string.Empty;
       public static int count = 0;
        public static int succcount = 0;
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

                        if (portalUser != null)
                        {
                            userid = portalUser.UserID.ToString();
                            //Session["Userid"] = userid;
                        }
                       


                    }
                }
            }
            catch (Exception)
            {

                throw;
            }
            
         //   GetDetails();
        }
        static HttpClient client = new HttpClient();
        private static string GetDetails(string mandalname,string scode,string habname,string userid)
        {
             count = 0;
             succcount = 0;
            string Result = string.Empty;
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls | (SecurityProtocolType)768
               | (SecurityProtocolType)3072 | SecurityProtocolType.Ssl3;
                ServicePointManager.ServerCertificateValidationCallback = delegate (object sender,X509Certificate certificate,X509Chain chain,SslPolicyErrors sslPolicyErrors)  { return true; };
                //Console.Write("Enter ID: ");
                //Kunavaram	10491209	S.Kothagudem
                string MANDAL_NAME1 = mandalname;
                string SACHIVALAYAM_CODE1 = scode;
                string HABITATION_NAME1 = habname;
                string apiUrl = "https://polavaramrr.ap.gov.in:6781/sessurveydashboardapp/getseshabitationhserecords";
                var input = new
                {
                    MANDAL_NAME = MANDAL_NAME1,
                    SACHIVALAYAM_CODE = SACHIVALAYAM_CODE1,
                    HABITATION_NAME = HABITATION_NAME1
                };
                string inputJson = (new JavaScriptSerializer()).Serialize(input);
                WebClient client = new WebClient();
                client.Headers["Content-type"] = "application/json";
                client.Encoding = Encoding.UTF8;
                string json = client.UploadString(apiUrl, inputJson);
                var serilizerobj = new JavaScriptSerializer();
                serilizerobj.MaxJsonLength = Int32.MaxValue;
                Inputs customers = JsonConvert.DeserializeObject<Inputs>(json);
                //List<Intigrationamaravathi> _lst = new List<Intigrationamaravathi>();
                //_lst =customers.data.Rows;
                //  @MANDAL_NAME , @SACHIVALAYAM_CODE , @HABITATION_NAME, @HOSEHOLD_ID, @Name, @GENDER , @AADHAR, @DOB, @Age, @CASTE
                //, @SUB_CASTE, @RC_NO, @OCCUPATION, @RELATION, @EDUCATION_QUALIFICATION, @PHONE_NUMBER, @NAME_OF_BANK, @NAME_OF_BANK_BRANCH, @BANK_ACCOUNT
                //, @IFSC, @FATHER_NAME, @MOTHER_NAME, @FAMILY_REMARKS, @panchayat_dr_no, @house_tax_assessment_no, @electricity_consumer_no, @house_condition
                //, @annual_income_family, @house_file, @petty_kirana_file, @cattleshed_file, @kitchen_file, @toilets_file, @trees_file, @anyotherassets_file
                //, @house_tax_assessment_nofile, @electricity_consumer_nofile, @house_tax_assessment_nostatus2, @house_tax_assessment_nostatus3, @house_tax_assessment_nostatus4
                //, @CreatedBy

                if (customers.data.Rows.Count > 0)
                {
                    Intigrationamaravathi iwa = new Intigrationamaravathi();
                    //List<Intigrationamaravathi> _lst = new List<Intigrationamaravathi>();
                    UsersDAL objdal = new UsersDAL();
                    UsersBAL objbal = new UsersBAL();
                 
                    DataTable dt = customers.data;
                    if(dt.Rows.Count>0)
                    {

                        //for (int i = 0; i <= (dt.Rows.Count - 1); i++)
                        //{

                        //    iwa.MANDAL_NAME = "Chintoor";
                        //    iwa.SACHIVALAYAM_CODE = "10491263";
                        //    iwa.HABITATION_NAME = "Chintoor (P)";
                        //    iwa.HOSEHOLD_ID = dt.Rows[i]["HOSEHOLD_ID"].ToString();
                        //    iwa.Name = dt.Rows[i]["Name"].ToString();
                        //    iwa.GENDER = dt.Rows[i]["GENDER"].ToString();
                        //    iwa.AADHAR = dt.Rows[i]["AADHAR"].ToString();
                        //    iwa.DOB = dt.Rows[i]["DOB"].ToString();
                        //    iwa.Age = dt.Rows[i]["Age"].ToString();
                        //    iwa.CASTE = dt.Rows[i]["CASTE"].ToString();
                        //    iwa.SUB_CASTE = dt.Rows[i]["SUB_CASTE"].ToString();
                        //    iwa.RC_NO = dt.Rows[i]["RC_NO"].ToString();
                        //    iwa.OCCUPATION = dt.Rows[i]["OCCUPATION"].ToString();
                        //    iwa.RELATION = dt.Rows[i]["RELATION"].ToString();
                        //    iwa.EDUCATION_QUALIFICATION = dt.Rows[i]["EDUCATION_QUALIFICATION"].ToString();
                        //    iwa.PHONE_NUMBER = dt.Rows[i]["PHONE_NUMBER"].ToString();
                        //    iwa.NAME_OF_BANK = dt.Rows[i]["NAME_OF_BANK"].ToString();
                        //    iwa.NAME_OF_BANK_BRANCH = dt.Rows[i]["NAME_OF_BANK_BRANCH"].ToString();
                        //    iwa.BANK_ACCOUNT = dt.Rows[i]["BANK_ACCOUNT"].ToString();
                        //    iwa.IFSC = dt.Rows[i]["IFSC"].ToString();
                        //    iwa.FATHER_NAME = dt.Rows[i]["FATHER_NAME"].ToString();
                        //    iwa.MOTHER_NAME = dt.Rows[i]["MOTHER_NAME"].ToString();
                        //    iwa.FAMILY_REMARKS = dt.Rows[i]["FAMILY_REMARKS"].ToString();
                        //    iwa.panchayat_dr_no = dt.Rows[i]["panchayat_dr_no"].ToString();
                        //    iwa.house_tax_assessment_no = dt.Rows[i]["house_tax_assessment_no"].ToString();
                        //    iwa.electricity_consumer_no = dt.Rows[i]["electricity_consumer_no"].ToString();
                        //    iwa.house_condition = dt.Rows[i]["house_condition"].ToString();
                        //    iwa.annual_income_family = dt.Rows[i]["annual_income_family"].ToString();
                        //    iwa.house_file = dt.Rows[i]["house_file"].ToString();
                        //    iwa.petty_kirana_file = dt.Rows[i]["petty_kirana_file"].ToString();
                        //    iwa.cattleshed_file = dt.Rows[i]["cattleshed_file"].ToString();
                        //    iwa.kitchen_file = dt.Rows[i]["kitchen_file"].ToString();
                        //    iwa.toilets_file = dt.Rows[i]["toilets_file"].ToString();
                        //    iwa.trees_file = dt.Rows[i]["trees_file"].ToString();
                        //    iwa.anyotherassets_file = dt.Rows[i]["anyotherassets_file"].ToString();
                        //    iwa.house_tax_assessment_nofile = dt.Rows[i]["house_tax_assessment_nofile"].ToString();
                        //    iwa.electricity_consumer_nofile = dt.Rows[i]["electricity_consumer_nofile"].ToString();
                        //    iwa.house_tax_assessment_nostatus2 = dt.Rows[i]["house_tax_assessment_nostatus2"].ToString();
                        //    iwa.house_tax_assessment_nostatus3 = dt.Rows[i]["house_tax_assessment_nostatus3"].ToString();
                        //    iwa.house_tax_assessment_nostatus4 = dt.Rows[i]["house_tax_assessment_nostatus4"].ToString();

                        //    iwa.CreatedBy = userid;


                        //}

                        foreach (DataRow  dr in dt.Rows)
                        {
                            //Kunavaram	10491209	S.Kothagudem
                            iwa.MANDAL_NAME = mandalname;
                            iwa.SACHIVALAYAM_CODE = scode;
                            iwa.HABITATION_NAME = habname;
                            iwa.HOSEHOLD_ID = dr["HOSEHOLD_ID"].ToString();
                            // iwa.Name = dr["Name"].ToString();
                            iwa.Name = dr["Person_Name"].ToString();
                            iwa.GENDER = dr["GENDER"].ToString();
                            iwa.AADHAR = dr["AADHAR"].ToString();
                            iwa.DOB = dr["DOB"].ToString();
                            iwa.Age = dr["Age"].ToString();
                            iwa.CASTE = dr["CASTE"].ToString();
                            iwa.SUB_CASTE = dr["SUB_CASTE"].ToString();
                            iwa.RC_NO = dr["RC_NO"].ToString();
                            iwa.OCCUPATION = dr["OCCUPATION"].ToString();
                            iwa.RELATION = dr["RELATION"].ToString();
                            iwa.EDUCATION_QUALIFICATION = dr["EDUCATION_QUALIFICATION"].ToString();
                            iwa.PHONE_NUMBER = dr["PHONE_NUMBER"].ToString();
                            iwa.NAME_OF_BANK = dr["NAME_OF_BANK"].ToString();
                            iwa.NAME_OF_BANK_BRANCH = dr["NAME_OF_BANK_BRANCH"].ToString();
                            iwa.BANK_ACCOUNT = dr["BANK_ACCOUNT"].ToString();
                            iwa.IFSC = dr["IFSC"].ToString();
                            iwa.FATHER_NAME = dr["FATHER_NAME"].ToString();
                            iwa.MOTHER_NAME = dr["MOTHER_NAME"].ToString();
                            iwa.FAMILY_REMARKS = dr["FAMILY_REMARKS"].ToString();
                            iwa.panchayat_dr_no = dr["panchayat_dr_no"].ToString();
                            iwa.house_tax_assessment_no = dr["house_tax_assessment_no"].ToString();
                            iwa.electricity_consumer_no = dr["electricity_consumer_no"].ToString();
                            iwa.house_condition = dr["house_condition"].ToString();
                            iwa.annual_income_family = dr["annual_income_family"].ToString();
                            iwa.house_file = dr["house_file"].ToString();
                            iwa.petty_kirana_file = dr["petty_kirana_file"].ToString();
                            iwa.cattleshed_file = dr["cattleshed_file"].ToString();
                            iwa.kitchen_file = dr["kitchen_file"].ToString();
                            iwa.toilets_file = dr["toilets_file"].ToString();
                            iwa.trees_file = dr["trees_file"].ToString();
                            iwa.anyotherassets_file = dr["anyotherassets_file"].ToString();
                            iwa.house_tax_assessment_nofile = dr["house_tax_assessment_nofile"].ToString();
                            iwa.electricity_consumer_nofile = dr["electricity_consumer_nofile"].ToString();
                            iwa.house_tax_assessment_nostatus2 = dr["house_tax_assessment_nostatus2"].ToString();
                            iwa.house_tax_assessment_nostatus3 = dr["house_tax_assessment_nostatus3"].ToString();
                            iwa.house_tax_assessment_nostatus4 = dr["house_tax_assessment_nostatus4"].ToString();
                            iwa.id = dr["id"].ToString();
                            iwa.CLUSTER_ID = dr["CLUSTER_ID"].ToString();
                            iwa.CLUSTER_NAME = dr["CLUSTER_NAME"].ToString();
                            iwa.VOLUNTEER_NAME = dr["VOLUNTEER_NAME"].ToString();
                            iwa.VOLUNTEER_MOBILE = dr["VOLUNTEER_MOBILE"].ToString();
                            iwa.SACHIVALAYAM_NAME = dr["SACHIVALAYAM_NAME"].ToString();
                            

                            iwa.CreatedBy = userid;
                            DataTable dtsave = objbal.Integrationwithamaravathi(iwa);





                            if (dtsave.Rows[0]["ID"].ToString() == "1")
                            {

                                succcount++;

                            }
                            else
                            {

                                count++;
                                return Result;
                            }

                        }

                    
                       


                    }
                }
                else
                {
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
            return Result;
        }

        //public void Getresult(string userid)
        //{
        //    string res = GetDetails(userid);
        //    if (count > 0)
        //    {
               

        //        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error !','Insertion Faild!','error');", true);
        //        return;
        //    }
        //    else 
        //    {
        //        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success !','successfully Inserted!','success');", true);

        //    }

        //}

        public class Jsondata
        {
            public List<Inputs> Data { get; set; }
        }
        public class Inputs
        {
            public string MANDAL_NAME { get; set; }
            public string SACHIVALAYAM_CODE { get; set; }
            public string HABITATION_NAME { get; set; }
            public DataTable data { get; set; }
        }

        protected void btnget_Click(object sender, EventArgs e)
        {
            if (ddlsachivalayam.SelectedValue == "1")
            {
                GetDetails("Chintoor", "10491263", "Chintoor (P)", userid);
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success !','"+ succcount + " Records inserted successfully and "+count+" Records failed','success');", true);
            }
            else if (ddlsachivalayam.SelectedValue == "2")
            {
                GetDetails("Vararamachandrapuram", "10491246", "Ramavarampadu", userid);
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success !','" + succcount + " Records inserted successfully and " + count + " Records failed','success');", true);
            }
            else if (ddlsachivalayam.SelectedValue == "3")
            {
                GetDetails("Vararamachandrapuram", "10491232", "Prathipaka", userid);
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success !','" + succcount + " Records inserted successfully and " + count + " Records failed','success');", true);
            }
            else if (ddlsachivalayam.SelectedValue == "4")
            {
                GetDetails("Vararamachandrapuram", "10491232", "Gundugudem", userid);
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success !','" + succcount + " Records inserted successfully and " + count + " Records failed','success');", true);
            }
            else if (ddlsachivalayam.SelectedValue == "5")
            {
                GetDetails("Vararamachandrapuram", "10491256", "Vaddigudem", userid);
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success !','" + succcount + " Records inserted successfully and " + count + " Records failed','success');", true);
            }
            else if (ddlsachivalayam.SelectedValue == "6")
            {
                GetDetails("Vararamachandrapuram", "10491256", "V.R. Puram", userid);
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success !','" + succcount + " Records inserted successfully and " + count + " Records failed','success');", true);
            }
            else if (ddlsachivalayam.SelectedValue == "7")
            {
                GetDetails("Vararamachandrapuram", "10491256", "Dharmatallagudem", userid);
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success !','" + succcount + " Records inserted successfully and " + count + " Records failed','success');", true);
            }
            else if (ddlsachivalayam.SelectedValue == "8")
            {
                GetDetails("Vararamachandrapuram", "10491245", "Rajupeta Colony", userid);
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success !','" + succcount + " Records inserted successfully and " + count + " Records failed','success');", true);
            }
            else if (ddlsachivalayam.SelectedValue == "9")
            {
                GetDetails("Vararamachandrapuram", "10491246", "Av Gudem", userid);
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success !','" + succcount + " Records inserted successfully and " + count + " Records failed','success');", true);
            }
            else if (ddlsachivalayam.SelectedValue == "10")
            {
                GetDetails("Vararamachandrapuram", "10491232", "Chintaregupalli", userid);
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success !','" + succcount + " Records inserted successfully and " + count + " Records failed','success');", true);
            }
            else if (ddlsachivalayam.SelectedValue == "11")
            {
                GetDetails("Kunavaram", "10491215", "Tekubaka", userid);
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success !','" + succcount + " Records inserted successfully and " + count + " Records failed','success');", true);
            }
            else if (ddlsachivalayam.SelectedValue == "12")
            {
                GetDetails("Kunavaram", "10491210", "Kunavaram", userid);
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success !','" + succcount + " Records inserted successfully and " + count + " Records failed','success');", true);
            }
            else if (ddlsachivalayam.SelectedValue == "13")
            {
                GetDetails("Kunavaram", "10491210", "Tekulaboru", userid);
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success !','" + succcount + " Records inserted successfully and " + count + " Records failed','success');", true);
            }
            else if (ddlsachivalayam.SelectedValue == "14")
            {
                GetDetails("Kunavaram", "10491209", "Kondarajupeta", userid);
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success !','" + succcount + " Records inserted successfully and " + count + " Records failed','success');", true);
            }
            else if (ddlsachivalayam.SelectedValue == "15")
            {
                GetDetails("Kunavaram", "10491212", "Peddarukuru", userid);
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success !','" + succcount + " Records inserted successfully and " + count + " Records failed','success');", true);
            }
            else if (ddlsachivalayam.SelectedValue == "16")
            {
                GetDetails("Kunavaram", "10491205", "Pandrajupalli", userid);
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success !','" + succcount + " Records inserted successfully and " + count + " Records failed','success');", true);
            }
            else if (ddlsachivalayam.SelectedValue == "17")
            {
                GetDetails("Kunavaram", "10491209", "S.Kothagudem", userid);
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success !','" + succcount + " Records inserted successfully and " + count + " Records failed','success');", true);
            }
            else if (ddlsachivalayam.SelectedValue == "18")
            {
                GetDetails("Vararamachandrapuram", "10491245", "Rajupeta/Rajupeta Colony", userid);
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success !','" + succcount + " Records inserted successfully and " + count + " Records failed','success');", true);
            }
            else if (ddlsachivalayam.SelectedValue == "19")
            {
                GetDetails("Vararamachandrapuram", "10491246", "Ramavaram", userid);
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success !','" + succcount + " Records inserted successfully and " + count + " Records failed','success');", true);
            }
            else if (ddlsachivalayam.SelectedValue == "20")
            {
                GetDetails("Vararamachandrapuram", "10491232", "Kannaigudem", userid);
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success !','" + succcount + " Records inserted successfully and " + count + " Records failed','success');", true);
            }
            else if (ddlsachivalayam.SelectedValue == "21")
            {
                GetDetails("Vararamachandrapuram", "10491246", "Choppalle", userid);
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success !','" + succcount + " Records inserted successfully and " + count + " Records failed','success');", true);
            }
            else if (ddlsachivalayam.SelectedValue == "22")
            {
                GetDetails("Vararamachandrapuram", "10491246", "Koppalli", userid);
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success !','" + succcount + " Records inserted successfully and " + count + " Records failed','success');", true);
            }
            else if (ddlsachivalayam.SelectedValue == "23")
            {
                GetDetails("Vararamachandrapuram", "10491246", "Sabaruvarigudem", userid);
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success !','" + succcount + " Records inserted successfully and " + count + " Records failed','success');", true);
            }
            else if (ddlsachivalayam.SelectedValue == "24")
            {
                GetDetails("Vararamachandrapuram", "10491246", "Somulagudem", userid);
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success !','" + succcount + " Records inserted successfully and " + count + " Records failed','success');", true);
            }
            else if (ddlsachivalayam.SelectedValue == "24")
            {
                GetDetails("Vararamachandrapuram", "10491246", "Somulagudem", userid);
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success !','" + succcount + " Records inserted successfully and " + count + " Records failed','success');", true);
            }
            else if (ddlsachivalayam.SelectedValue == "25")
            {
                GetDetails("Chintoor", "10491259", "A.G. Koderu", userid);
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success !','" + succcount + " Records inserted successfully and " + count + " Records failed','success');", true);
            }
            else if (ddlsachivalayam.SelectedValue == "26")
            {
                GetDetails("Chintoor", "10491259", "Mallithota (P)", userid);
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success !','" + succcount + " Records inserted successfully and " + count + " Records failed','success');", true);
            }
            else if (ddlsachivalayam.SelectedValue == "27")
            {
                GetDetails("Chintoor", "10491259", "Ulumuru (P)", userid);
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success !','" + succcount + " Records inserted successfully and " + count + " Records failed','success');", true);
            }
            else if (ddlsachivalayam.SelectedValue == "28")
            {
                GetDetails("Kunavaram", "10491209", "Walfordpeta", userid);
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success !','" + succcount + " Records inserted successfully and " + count + " Records failed','success');", true);
            }
            else if (ddlsachivalayam.SelectedValue == "29")
            {
                GetDetails("Kunavaram", "10491215", "Kudalipadu", userid);
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success !','" + succcount + " Records inserted successfully and " + count + " Records failed','success');", true);
            }
            else if (ddlsachivalayam.SelectedValue == "30")
            {
                GetDetails("Chintoor", "10491269", "Chuturu (P)", userid);
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success !','" + succcount + " Records inserted successfully and " + count + " Records failed','success');", true);
            }
            else if (ddlsachivalayam.SelectedValue == "31")
            {
                GetDetails("Kunavaram", "10491209", "Kothuru/Pusugudem", userid);
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success !','" + succcount + " Records inserted successfully and " + count + " Records failed','success');", true);
            }

            else
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error !','Something went wrong.  please try again','error');", true);
                return;
            }
        }
    }
}