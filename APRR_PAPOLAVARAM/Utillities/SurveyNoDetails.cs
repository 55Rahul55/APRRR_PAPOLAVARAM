using APRR_PAPOLAVARAM.SurveyService;
using APRR_PAPOLAVARAM.Utillities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Security.Cryptography.X509Certificates;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace APRR_PAPOLAVARAM.Utillities
{
    public class SurveyNoDetails
    {
        public  List<string> PopulateSurveyNumber(string distId, string mandalId, string villageId)
        {


            List<string> strSurveyNos = new List<string>();
            try
            {
                WSPahaniSoapClient ws = new WSPahaniSoapClient(); 
                bool customXertificateValidation1 = true;
                ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;

                string UserID = "Land_WL";
                string Password = "L@nD@2023";
              
                Survey_No_str[] objSurveyNos = ws.GetSurveyNumberDetails(distId, mandalId, villageId, int.Parse(DateTime.Now.Year.ToString()), UserID, Password);

                if (objSurveyNos.Length > 0)
                {

                    string errorno = objSurveyNos[0].dist_code.ToString();
                    if (errorno.Equals("9995"))
                    {
                        return strSurveyNos;
                    }
                    else if (errorno.Equals("9996"))
                    {
                        return strSurveyNos;
                    }
                    else if (errorno.Equals("9997"))
                    {
                        return strSurveyNos;
                    }
                    else if (errorno.Equals("9998"))
                    {
                        return strSurveyNos;
                    }
                    else if (errorno.Equals("9999"))
                    {
                        return strSurveyNos;
                    }
                    else if (errorno.Equals("9996"))
                    {
                        return strSurveyNos;
                    }
                    else
                    {
                        for (int i = 0; i < objSurveyNos.Length; i++)
                        {
                            strSurveyNos.Add(objSurveyNos[i].survey_No.Trim());

                        }

                      

                    }

                }



            }
            catch (Exception ex)
            {
                return null;

                //throw new ApplicationException(ErrorCode.GetErrorMessage("AdangalCertificateApplicationFormDB", "Select(string)", ex.Message,
                //    "E", "11", conn, tx), ex);
            }

            return strSurveyNos;

        }


        public  List<APRR_PAPOLAVARAM.SurveyService.pahani> PopulateSurveyDetails(string distId, string mandalId, string villageId, string surveyno)
        {


            List<APRR_PAPOLAVARAM.SurveyService.pahani> strSurveydetails = new List<APRR_PAPOLAVARAM.SurveyService.pahani>();
            try
            {
                WSPahaniSoapClient ws = new WSPahaniSoapClient();
                bool customXertificateValidation1 = true;
                ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
                //strSurveydetails = ws.GetCurrentPahaniDetails(Convert.ToInt32(distId), Convert.ToInt32(mandalId), Convert.ToInt32(villageId), surveyno, int.Parse(DateTime.Now.Year.ToString()), "ws_land", "en9rgy5tar");

                string UserID = "Land_WL";
                string Password = "L@nD@2023";

                strSurveydetails = ws.GetCurrentPahaniDetails(Convert.ToInt32(distId), Convert.ToInt32(mandalId), Convert.ToInt32(villageId), surveyno, int.Parse(DateTime.Now.Year.ToString()), UserID, Password);



            }
            catch (Exception ex)
            {

                return null;
                //throw new ApplicationException(ErrorCode.GetErrorMessage("AdangalCertificateApplicationFormDB", "Select(string)", ex.Message,
                //    "E", "11", conn, tx), ex);
            }
            return strSurveydetails;



        }

        public  DataTable ToDataTable<T>(List<T> items)
        {

            DataTable dataTable = new DataTable(typeof(T).Name);
            //Get all the properties by using reflection   
            PropertyInfo[] Props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);
            foreach (PropertyInfo prop in Props)
            {
                //Setting column names as Property names  
                dataTable.Columns.Add(prop.Name);
            }
            foreach (T item in items)
            {
                var values = new object[Props.Length];
                for (int i = 0; i < Props.Length; i++)
                {

                    values[i] = Props[i].GetValue(item, null);
                }
                dataTable.Rows.Add(values);
            }

            return dataTable;
        }
    }
}