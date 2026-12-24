using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Net;
using System.Web.Script.Serialization;
using System.Text;
using Newtonsoft.Json;
using System.IO;
using System.Web.Services;
using APRR_PAPOLAVARAM.Utillities;

namespace APRR_PAPOLAVARAM.Views
{
    public partial class APIMasters : System.Web.UI.Page
    {
        DataTable dtapinames = new DataTable();
        DataTable dtResult = new DataTable();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                lblresult.Text = "Result";
                BindAPINames();
            }
        }
        public DataTable apinames()
        {
            dtapinames.Columns.Add("APIID", typeof(string));
            dtapinames.Columns.Add("APIName", typeof(string));
            dtapinames.Rows.Add("1", "Education Master");
            dtapinames.Rows.Add("2", "SkillsKnown Master");
            dtapinames.Rows.Add("3", "Occupation Master");
            dtapinames.Rows.Add("4", "Cattle Master");
            dtapinames.Rows.Add("5", "Bank Master");
            dtapinames.Rows.Add("6", "Relation Master");
            dtapinames.Rows.Add("7", "Disability Master");
            dtapinames.Rows.Add("8", "Trade or Business Master");
            dtapinames.Rows.Add("9", "House Type Master");
            dtapinames.Rows.Add("10", "MarriedStatus Master");
            dtapinames.Rows.Add("11", "Business Ownership Master");
            dtapinames.Rows.Add("12", "Caste Master");
            dtapinames.Rows.Add("13", "Login verification of Application User");
            dtapinames.Rows.Add("14", "Land Acquisition Benificiary List");
            dtapinames.Rows.Add("15", "Individual HHS Family Member List Polavaram");
            return dtapinames;
        }
        public void BindAPINames()
        {
            ddlapiname.Items.Clear();
            ddlapiname.DataSource = apinames();
            ddlapiname.DataTextField = "APIName";
            ddlapiname.DataValueField = "APIID";
            ddlapiname.DataBind();
            ddlapiname.Items.Insert(0, new ListItem("Select", "0"));
        }

        protected void ddlapiname_SelectedIndexChanged1(object sender, EventArgs e)
        {
            divsubcaste.Visible = false;
            divresult.Visible = false;
            divloginverification.Visible = false;
            divlabenificiary.Visible = false;
            divindividualhhsfamilymemberlistpolavaram.Visible = false;
            int DDValue = Convert.ToInt32(ddlapiname.SelectedValue);
            if (DDValue < 13)
            {
                Masters();
            }
            if (ddlapiname.SelectedValue == "13")
            {
                divloginverification.Visible = true;

            }
            if (ddlapiname.SelectedValue == "14")
            {
                divlabenificiary.Visible = true;
            }
            if (ddlapiname.SelectedValue == "15")
            {
                divindividualhhsfamilymemberlistpolavaram.Visible = true;
            }

        }
        //subcaste
        protected void ddlresult_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlapiname.SelectedValue == "12")
            {
                divsubcaste.Visible = true;
                Getsubcaste(ddlresult.SelectedValue.ToString());

                ddlsubcaste.DataSource = dtResult;
                ddlsubcaste.DataTextField = "subcaste";
                ddlsubcaste.DataValueField = "casteid";
                ddlsubcaste.DataBind();
                ddlsubcaste.Items.Insert(0, new ListItem("Select", "0"));
            }
            else
            {
                divsubcaste.Visible = false;
            }


        }





        #region WebMethods


        //login verification
        [WebMethod]
        public static string GetLoginData(loginverification inputparamJSON)
        {
          

            string jsonResult = "";
        
            try
            {

                APIMasters obj = new APIMasters();



                JavaScriptSerializer js = new JavaScriptSerializer();
                string json = js.Serialize(inputparamJSON);
                loginverification objparams = new JavaScriptSerializer().Deserialize<loginverification>(json);
                DataTable dt = obj.GetLoginDetails(objparams.userid, objparams.password);
                if (dt.Rows.Count > 0)
                {
                    jsonResult = JsonConvert.SerializeObject(dt);
                    jsonResult.Replace(@"\", string.Empty);
                }

                }

            catch (Exception ex)
            {

                jsonResult = JsonConvert.SerializeObject(ex.Message.ToString());
                jsonResult.Replace(@"\", string.Empty);
            }
            return jsonResult;


        }
        //land acquisition benificiary
        [WebMethod]
        public static string GetLABenefData(LABenefData inputparamJSON)
        {
            string jsonResult = "";
            try
            {

                APIMasters obj = new APIMasters();



                JavaScriptSerializer js = new JavaScriptSerializer();
                string json = js.Serialize(inputparamJSON);
                LABenefData objparams = new JavaScriptSerializer().Deserialize<LABenefData>(json);
                DataTable dt = obj.GetLABenefList(objparams.LoginID, objparams.District_ID,objparams.Mandal_ID,objparams.Village_ID);
                if (dt.Rows.Count > 0)
                {
                    jsonResult = JsonConvert.SerializeObject(dt);
                    jsonResult.Replace(@"\", string.Empty);
                }

            }

            catch (Exception ex)
            {

                jsonResult = JsonConvert.SerializeObject(ex.Message.ToString());
                jsonResult.Replace(@"\", string.Empty);
            }
            return jsonResult;


        }

        //individual hhs family member list polavaram
        [WebMethod]
        public static string GetIndividualDataPolavarm(IndividualDataPolavaram inputparamJSON)
        {
            string jsonResult = "";
            try
            {

                APIMasters obj = new APIMasters();


        JavaScriptSerializer js = new JavaScriptSerializer();
                string json = js.Serialize(inputparamJSON);
                IndividualDataPolavaram objparams = new JavaScriptSerializer().Deserialize<IndividualDataPolavaram>(json);
                DataTable dt = obj.GetIndividualDataPolavaram(objparams.LoginID, objparams.District_ID, objparams.Mandal_ID, objparams.Village_ID, objparams.Flag, objparams.ClusterID);
                if (dt.Rows.Count > 0)
                {
                    jsonResult = JsonConvert.SerializeObject(dt);
                    jsonResult.Replace(@"\", string.Empty);
                }

            }

            catch (Exception ex)
            {

                jsonResult = JsonConvert.SerializeObject(ex.Message.ToString());
                jsonResult.Replace(@"\", string.Empty);
            }
            return jsonResult;


        }

        #endregion



        #region APIS
        //masters
        public void getResult(string apiurl, string valuefield, string textfield)
        {
            try
            {
                var serilizerobj = new JavaScriptSerializer();
                serilizerobj.MaxJsonLength = Int32.MaxValue;
                //ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 
                //                                    | SecurityProtocolType.Tls11 
                //                                    | SecurityProtocolType.Tls 
                //                                    | (SecurityProtocolType)768 
                //                                    | (SecurityProtocolType)3072;
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls | (SecurityProtocolType)768
                    | (SecurityProtocolType)3072 | SecurityProtocolType.Ssl3;
                HttpWebRequest webRequest;
                webRequest = (HttpWebRequest)WebRequest.Create(apiurl);
                webRequest.Method = "GET";
                webRequest.ContentType = "application/json";
                webRequest.Credentials = new NetworkCredential("ApR&R", "ApR&R$#");
                string encoded = System.Convert.ToBase64String(Encoding.GetEncoding("UTF-8").GetBytes("ApR&R" + ":" + "ApR&R$#"));
                webRequest.Headers.Add("Authorization", "Basic " + encoded);
                using (WebResponse response = webRequest.GetResponse())
                {
                    using (Stream responseStream = response.GetResponseStream())
                    {
                        StreamReader rdr = new StreamReader(responseStream, Encoding.UTF8);
                        String Json = rdr.ReadToEnd();
                        if (Json.Length > 0)
                        {
                            ResponseParams RP = JsonConvert.DeserializeObject<ResponseParams>(Json);
                            if (RP.GetDetails.Rows.Count > 0)
                            {
                                dtResult = RP.GetDetails;
                                ddlresult.DataSource = dtResult;
                                ddlresult.DataTextField = textfield;
                                ddlresult.DataValueField = valuefield;
                                ddlresult.DataBind();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
        }
        public void Masters()
        {

            divresult.Visible = true;
            ddlresult.Items.Clear();
            if (ddlapiname.SelectedValue == "1")
            {
                getResult("https://uat-apcrda.aptonline.in:8443/APRR_PAPOLAVARAM_WebApi/APRR_PAPOLAVARAMPackages/Get_EducationQual_Mstr", "EducationID", "EducationQualification");

            }
            if (ddlapiname.SelectedValue == "2")
            {
                getResult("https://uat-apcrda.aptonline.in:8443/APRR_PAPOLAVARAM_WebApi/APRR_PAPOLAVARAMPackages/GetskillsknownMstr", "SkillID", "SkillDesc");


            }
            if (ddlapiname.SelectedValue == "3")
            {
                getResult("https://uat-apcrda.aptonline.in:8443/APRR_PAPOLAVARAM_WebApi/APRR_PAPOLAVARAMPackages/Get_Occupation_Mstr", "Occupationid", "Occupation");

            }
            if (ddlapiname.SelectedValue == "4")
            {
                getResult("https://uat-apcrda.aptonline.in:8443/APRR_PAPOLAVARAM_WebApi/APRR_PAPOLAVARAMPackages/Get_Cattle_Mstr", "CattleID", "CattleName");

            }
            if (ddlapiname.SelectedValue == "5")
            {
                getResult("https://uat-apcrda.aptonline.in:8443/APRR_PAPOLAVARAM_WebApi/APRR_PAPOLAVARAMPackages/Get_Bank_Mstr", "BankID", "NameOfTheBank");

            }
            if (ddlapiname.SelectedValue == "6")
            {
                getResult("https://uat-apcrda.aptonline.in:8443/APRR_PAPOLAVARAM_WebApi/APRR_PAPOLAVARAMPackages/Get_Relation_Mstr", "RelationID", "RelationDesc");

            }
            if (ddlapiname.SelectedValue == "7")
            {
                getResult("https://uat-apcrda.aptonline.in:8443/APRR_PAPOLAVARAM_WebApi/APRR_PAPOLAVARAMPackages/Get_Disability_Mstr", "DisabilityID", "Disability_Description");

            }
            if (ddlapiname.SelectedValue == "8")
            {
                getResult("https://uat-apcrda.aptonline.in:8443/APRR_PAPOLAVARAM_WebApi/APRR_PAPOLAVARAMPackages/Get_Trade_Business_Mstr", "TypeOfTrade", "Trade_Description");

            }
            if (ddlapiname.SelectedValue == "9")
            {
                getResult("https://uat-apcrda.aptonline.in:8443/APRR_PAPOLAVARAM_WebApi/APRR_PAPOLAVARAMPackages/GetHouseTypeMstr", "HouseTypeID", "HouseTypeDesc");

            }
            if (ddlapiname.SelectedValue == "10")
            {
                getResult("https://uat-apcrda.aptonline.in:8443/APRR_PAPOLAVARAM_WebApi/APRR_PAPOLAVARAMPackages/GetMarriedStatusMstr", "MarriedstatusID", "Marriedstatus");

            }
            if (ddlapiname.SelectedValue == "11")
            {
                getResult("https://uat-apcrda.aptonline.in:8443/APRR_PAPOLAVARAM_WebApi/APRR_PAPOLAVARAMPackages/Get_BusinessOwnership_Mstr", "OwnershipType", "OwnershipDesc");

            }
            if (ddlapiname.SelectedValue == "12")
            {
                getResult("https://uat-apcrda.aptonline.in:8443/APRR_PAPOLAVARAM_WebApi/APRR_PAPOLAVARAMPackages/Get_Caste_Mstr", "CastCatID", "Caste");

            }
            ddlresult.Items.Insert(0, new ListItem("Select", "0"));
        }
        //Subcaste
        public void Getsubcaste(string CCID)
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls | (SecurityProtocolType)768
                  | (SecurityProtocolType)3072 | SecurityProtocolType.Ssl3;



            string apiUrl = "https://uat-apcrda.aptonline.in:8443/APRR_PAPOLAVARAM_WebApi/APRR_PAPOLAVARAMPackages/Get_Sub_Caste_Mstr";
            var input = new
            {
                Cast_ID = CCID,
            };
            string inputJson = (new JavaScriptSerializer()).Serialize(input);
            WebClient client = new WebClient();
            client.Headers["Content-type"] = "application/json";
            string encoded = System.Convert.ToBase64String(Encoding.GetEncoding("UTF-8").GetBytes("ApR&R" + ":" + "ApR&R$#"));
            client.Headers["Authorization"] = "Basic " + encoded;
            client.Encoding = Encoding.UTF8;
            string json = client.UploadString(apiUrl, inputJson);
            ResponseParams RP = JsonConvert.DeserializeObject<ResponseParams>(json);
            if (RP.dt_result.Rows.Count > 0)
            {
                dtResult = RP.dt_result;
            }

        }

        //login verification API
        public DataTable GetLoginDetails(string loginid, string password)
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls | (SecurityProtocolType)768
                  | (SecurityProtocolType)3072 | SecurityProtocolType.Ssl3;



            string apiUrl = "https://uat-apcrda.aptonline.in:8443/APRR_PAPOLAVARAM_WebApi/APRR_PAPOLAVARAMPackages/Get_LoginAccess";
            var input = new
            {
                LoginID = loginid,
                Password = password

            };
            string inputJson = (new JavaScriptSerializer()).Serialize(input);
            WebClient client = new WebClient();
            client.Headers["Content-type"] = "application/json";
            string encoded = System.Convert.ToBase64String(Encoding.GetEncoding("UTF-8").GetBytes("ApR&R" + ":" + "ApR&R$#"));
            client.Headers["Authorization"] = "Basic " + encoded;
            client.Encoding = Encoding.UTF8;
            string json = client.UploadString(apiUrl, inputJson);
            ResponseParams RP = JsonConvert.DeserializeObject<ResponseParams>(json);
            if (RP.GetDetails != null)
            {
                if (RP.GetDetails.Rows.Count > 0)
                {
                    dtResult = RP.GetDetails;
                }
            }
           
           
            return dtResult;
        }

        //land acquisition benificiary API
        public DataTable GetLABenefList(string loginid, string districtid, string mandalid, string villageid)
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls | (SecurityProtocolType)768
                  | (SecurityProtocolType)3072 | SecurityProtocolType.Ssl3;



            string apiUrl = "https://uat-apcrda.aptonline.in:8443/APRR_PAPOLAVARAM_WebApi/APRR_PAPOLAVARAMPackages/Get_LA_Benef_List";
            var input = new
            {
                LoginID = loginid,
                District_ID = districtid,
                Mandal_ID = mandalid,
                Village_ID = villageid



            };
            string inputJson = (new JavaScriptSerializer()).Serialize(input);
            WebClient client = new WebClient();
            client.Headers["Content-type"] = "application/json";
            string encoded = System.Convert.ToBase64String(Encoding.GetEncoding("UTF-8").GetBytes("ApR&R" + ":" + "ApR&R$#"));
            client.Headers["Authorization"] = "Basic " + encoded;
            client.Encoding = Encoding.UTF8;
            string json = client.UploadString(apiUrl, inputJson);
            ResponseParams RP = JsonConvert.DeserializeObject<ResponseParams>(json);
            if (RP.dt_result.Rows.Count > 0)
            {
                dtResult = RP.dt_result;
            }
            return dtResult;
        }
        //individual hhs family member list polavaram API
        public DataTable GetIndividualDataPolavaram(string loginid, string districtid, string mandalid, string villageid, string flag,string clusterid)
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls | (SecurityProtocolType)768
                  | (SecurityProtocolType)3072 | SecurityProtocolType.Ssl3;



            string apiUrl = "https://uat-apcrda.aptonline.in:8443/APRR_PAPOLAVARAM_WebApi/APRR_PAPOLAVARAMPackages/Get_HHS_Family_Member_Details";
            var input = new
            {
                LoginID = loginid,
                District_ID = districtid,
                Mandal_ID = mandalid,
                Village_ID = villageid,
                Flag = flag,
                ClusterID = clusterid

            };
            string inputJson = (new JavaScriptSerializer()).Serialize(input);
            WebClient client = new WebClient();
            client.Headers["Content-type"] = "application/json";
            string encoded = System.Convert.ToBase64String(Encoding.GetEncoding("UTF-8").GetBytes("ApR&R" + ":" + "ApR&R$#"));
            client.Headers["Authorization"] = "Basic " + encoded;
            client.Encoding = Encoding.UTF8;
            string json = client.UploadString(apiUrl, inputJson);
            ResponseParams RP = JsonConvert.DeserializeObject<ResponseParams>(json);
            if (RP.GetDetails.Rows.Count > 0)
            {
                dtResult = RP.GetDetails;
            }
            return dtResult;
        }
        #endregion

    }




}