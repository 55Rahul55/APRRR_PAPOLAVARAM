using BAL;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Script.Serialization;
using System.Data.SqlClient;
using DAL;
using APRR_PAPOLAVARAM.Utillities;

namespace APRR_PAPOLAVARAM.Views.SesV2
{
    public partial class DataReceivedfromMobileApplication : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        // HouseHole_ID
        //DocumentId
        // Filepath
        // CreatedBy
        // CreatedDate
        // ColumnName

        [WebMethod]
        public static List<surveydatadocuments> GetsurveydataDocumentsReceivedfromMobile()
        {
            List<surveydatadocuments> lst = new List<surveydatadocuments>();
         
            string jsonResult = "";

            try
            {
                MenuBAL obj = new MenuBAL();
                DataSet dsBoard = new DataSet();
                dsBoard = obj.GetsurveyData();

                if (dsBoard.Tables[1].Rows.Count > 0)
                {

                    foreach (DataRow row in dsBoard.Tables[1].Rows)
                    {
                        surveydatadocuments lstparams = new surveydatadocuments();
                        //HouseHole_ID	FamilyMember_ID	DocumentId	Filepath	CreatedBy	CreatedDate	ColumnName	Is_Active
                        lstparams.HouseHole_ID = row["HouseHole_ID"].ToString();
                        lstparams.DocumentId = row["DocumentId"].ToString();
                        lstparams.Filepath = row["Filepath"].ToString();
                        lstparams.CreatedBy = row["CreatedBy"].ToString();
                        lstparams.CreatedDate = row["CreatedDate"].ToString();
                        lstparams.ColumnName = row["ColumnName"].ToString();



                        //string url = QStringEncDecrypt.Encrypt("ID=" + row["PNID"].ToString() + "&type=PN");

                        //lstparams.URL = url;
                        lst.Add(lstparams);
                    }
                }

            }

            catch (Exception ex)
            {

                throw ex;
            }
            return lst;


        }

        [WebMethod]
        public static List<surveydata> GetsurveydataReceivedfromMobile()
        {
            List<surveydata> lst = new List<surveydata>();
            //List<DashboardColumns> lstcolumns = new List<DashboardColumns>();
            string jsonResult = "";
           
            try
            {
                MenuBAL obj = new MenuBAL();
                DataSet dsBoard = new DataSet();
                dsBoard = obj.GetsurveyData();

                if (dsBoard.Tables[0].Rows.Count > 0)
                {
      
                    foreach (DataRow row in dsBoard.Tables[0].Rows)
                    {
                        surveydata lstparams = new surveydata();

                        lstparams.HOUSEHOLD_ID   = row["HOUSEHOLD_ID"].ToString();
                        lstparams.PANCHAYAT_DR_NO  = row["PANCHAYAT_DR_NO"].ToString();
                        lstparams.HOUSE_TAX_ASSESSMENT_NO  = row["HOUSE_TAX_ASSESSMENT_NO"].ToString();
                        lstparams.ELECTRICITY_CONSUMER_NO = row["ELECTRICITY_CONSUMER_NO"].ToString();
                        lstparams.HOUSE_CONDITION    = row["HOUSE_CONDITION"].ToString();
                        lstparams.CATTLSEHED  = row["CATTLSEHED"].ToString();
                        lstparams.CREATED_BY = row["CREATED_BY"].ToString();
                        lstparams.CREATED_DATE = row["CREATED_DATE"].ToString();
                        lstparams.IS_PRETTY_KIRANA_SHOP_AVAILABLE   = row["IS_PRETTY_KIRANA_SHOP_AVAILABLE"].ToString();
                        lstparams.IS_TOILET_AVAILABLE = row["IS_TOILET_AVAILABLE"].ToString();
                        lstparams.IS_KITCHEN_AVAILABLE = row["IS_KITCHEN_AVAILABLE"].ToString();
                        lstparams.IS_TREES_AVAILABLE  = row["IS_TREES_AVAILABLE"].ToString();
                        lstparams.Survey_Stage_Completed  = row["Survey_Stage_Completed"].ToString();


                        //string url = QStringEncDecrypt.Encrypt("ID=" + row["PNID"].ToString() + "&type=PN");

                        //lstparams.URL = url;
                        lst.Add(lstparams);
                    }
                }

            }

            catch (Exception ex)
            {

                throw ex;
            }
            return lst;


        }



    }
}