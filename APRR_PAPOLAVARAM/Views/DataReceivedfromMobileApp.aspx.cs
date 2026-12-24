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

namespace APRR_PAPOLAVARAM.Views
{
    public partial class DataReceivedfromMobileApp : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        //HOUSEHOLD_ID	
        //NAME	
        //GENDER	
        //CASTEID	
        //SUB_CASTEID	
        //AADHAR	
        //RATION_CARD	
        //OCCUPATIONID	
        //IS_DISABLED_PERSON	
        //RELATIONID	
        //EDUCATION_QUALIFICATIONID	
        //PHONE_NUMBER	
        //IS_BANK_DETAILS_AVAILABLE	
        //NAME_OF_BANK	
        //NAME_OF_BANK_BRANCH	
        //BANK_ACCOUNT	
        //IFSC	
        //FATHER_NAME	
        //MOTHER_NAME	
        //MARRIED_STATUS	
        //IS_MARRIAGE_CERT_AVAILABLE	
        //FAMILY_REMARKS	
        //SKILLS_REQUIRED	
        //SKILLS_KNOWN	
        //TRIBAL_TYPE	
        //TRIBAL_OPTION	
        //PREFERTO_MANDAL	
        //PREFERTO_HABITATIONS	
        //PREFERTO_COLONY	
        //PANCHAYAT_REMARKS	
        //PANCHAYAT_DR_NO	
        //HOUSE_TAX_ASSESSMENT_NO	
        //ELECTRICITY_CONSUMER_NO	
        //HOUSE_CONDITION	
        //CATTLSEHED	
        //ANNUAL_INCOME_FAMILY	
        //BACK_RATION_CARD_FILE	
        //IS_VOTERCARD_AVAILABLE	
        //IS_DRIVING_LICENSE_AVAILABLE	
        //IS_SCHOOL_TC_AVAILABLE	
        //IS_ANYOTHER_STUDYCERTIFICATE_AVAILABLE	
        //IS_MARKS_LIST_AVAILABLE	
        //IS_PAN_AVAILABLE	
        //IS_PASSPORT_AVAILABLE	
        //IS_PRETTY_KIRANA_SHOP_AVAILABLE	
        //IS_TOILET_AVAILABLE	
        //IS_KITCHEN_AVAILABLE	
        //IS_TREES_AVAILABLE	
        //ANY_OTHER_ASSETS	
        //DATEOFBIRTH	
        //IS_Residing_inthesameDoornumber	
        //ResidinginsameDoornumbersince	
        //OtherResidingAddress	
        //TYPES_OF_DISABILITY	
        //SADAREM_NUMBER	
        //VOTER_ID	
        //DRIVING_LICENSE_NUMBER	
        //PAN_NUMBER	
        //PASSPORT_NUMBER	
        //IS_HAVING_TRADE_OR_BUSINESS	
        //TYPE_OF_BUSINESS	
        //BUSINESS_DESCRIPTION	
        //IS_OWNER_OR_TENANT	
        //AREA_OF_BUSINESSROOM	
        //Death_Status	
        //DateofDeath	
        //DateofMarriage	
        //Alternative_ContactNumber	
        //CREATED_DATE	
        //CREATED_BY

        [WebMethod]
        public static List<surveydataofbeneficiary> GetsurveydataofBeneficiaryfromMobile()
        {
            List<surveydataofbeneficiary> lst = new List<surveydataofbeneficiary>();

            string jsonResult = "";

            try
            {
                MenuBAL obj = new MenuBAL();
                DataSet dsBoard = new DataSet();
                dsBoard = obj.GetsurveyData();

                if (dsBoard.Tables[2].Rows.Count > 0)
                {

                    foreach (DataRow row in dsBoard.Tables[2].Rows)
                    {
                        surveydataofbeneficiary lstparams = new surveydataofbeneficiary();
                        lstparams.HOUSEHOLD_ID = row["HOUSEHOLD_ID"].ToString();
                        lstparams.NAME = row["NAME"].ToString();
                        lstparams.GENDER = row["GENDER"].ToString();
                        lstparams.CASTEID = row["CASTEID"].ToString();
                        lstparams.SUB_CASTEID = row["SUB_CASTEID"].ToString();
                        lstparams.AADHAR = row["AADHAR"].ToString();
                        lstparams.RATION_CARD = row["RATION_CARD"].ToString();
                        lstparams.OCCUPATIONID = row["OCCUPATIONID"].ToString();
                        lstparams.IS_DISABLED_PERSON = row["IS_DISABLED_PERSON"].ToString();
                        lstparams.RELATIONID = row["RELATIONID"].ToString();
                        lstparams.EDUCATION_QUALIFICATIONID = row["EDUCATION_QUALIFICATIONID"].ToString();
                        lstparams.PHONE_NUMBER = row["PHONE_NUMBER"].ToString();
                        lstparams.IS_BANK_DETAILS_AVAILABLE = row["IS_BANK_DETAILS_AVAILABLE"].ToString();
                        lstparams.NAME_OF_BANK = row["NAME_OF_BANK"].ToString();
                        lstparams.NAME_OF_BANK_BRANCH = row["NAME_OF_BANK_BRANCH"].ToString();
                        lstparams.BANK_ACCOUNT = row["BANK_ACCOUNT"].ToString();
                        lstparams.IFSC = row["IFSC"].ToString();
                        lstparams.FATHER_NAME = row["FATHER_NAME"].ToString();
                        lstparams.MOTHER_NAME = row["MOTHER_NAME"].ToString();
                        lstparams.MARRIED_STATUS = row["MARRIED_STATUS"].ToString();
                        lstparams.IS_MARRIAGE_CERT_AVAILABLE = row["IS_MARRIAGE_CERT_AVAILABLE"].ToString();
                        lstparams.FAMILY_REMARKS = row["FAMILY_REMARKS"].ToString();
                        lstparams.SKILLS_REQUIRED = row["SKILLS_REQUIRED"].ToString();
                        lstparams.SKILLS_KNOWN = row["SKILLS_KNOWN"].ToString();
                        lstparams.TRIBAL_TYPE = row["TRIBAL_TYPE"].ToString();
                        lstparams.TRIBAL_OPTION = row["TRIBAL_OPTION"].ToString();
                        lstparams.PREFERTO_MANDAL = row["PREFERTO_MANDAL"].ToString();
                        lstparams.PREFERTO_HABITATIONS = row["PREFERTO_HABITATIONS"].ToString();
                        lstparams.PREFERTO_COLONY = row["PREFERTO_COLONY"].ToString();
                        lstparams.PANCHAYAT_REMARKS = row["PANCHAYAT_REMARKS"].ToString();
                        lstparams.PANCHAYAT_DR_NO = row["PANCHAYAT_DR_NO"].ToString();
                        lstparams.HOUSE_TAX_ASSESSMENT_NO = row["HOUSE_TAX_ASSESSMENT_NO"].ToString();
                        lstparams.ELECTRICITY_CONSUMER_NO = row["ELECTRICITY_CONSUMER_NO"].ToString();
                        lstparams.HOUSE_CONDITION = row["HOUSE_CONDITION"].ToString();
                        lstparams.CATTLSEHED = row["CATTLSEHED"].ToString();
                        lstparams.ANNUAL_INCOME_FAMILY = row["ANNUAL_INCOME_FAMILY"].ToString();
                        lstparams.BACK_RATION_CARD_FILE = row["BACK_RATION_CARD_FILE"].ToString();
                        lstparams.IS_VOTERCARD_AVAILABLE = row["IS_VOTERCARD_AVAILABLE"].ToString();
                        lstparams.IS_DRIVING_LICENSE_AVAILABLE = row["IS_DRIVING_LICENSE_AVAILABLE"].ToString();
                        lstparams.IS_SCHOOL_TC_AVAILABLE = row["IS_SCHOOL_TC_AVAILABLE"].ToString();
                        lstparams.IS_ANYOTHER_STUDYCERTIFICATE_AVAILABLE = row["IS_ANYOTHER_STUDYCERTIFICATE_AVAILABLE"].ToString();
                        lstparams.IS_MARKS_LIST_AVAILABLE = row["IS_MARKS_LIST_AVAILABLE"].ToString();
                        lstparams.IS_PAN_AVAILABLE = row["IS_PAN_AVAILABLE"].ToString();
                        lstparams.IS_PASSPORT_AVAILABLE = row["IS_PASSPORT_AVAILABLE"].ToString();
                        lstparams.IS_PRETTY_KIRANA_SHOP_AVAILABLE = row["IS_PRETTY_KIRANA_SHOP_AVAILABLE"].ToString();
                        lstparams.IS_TOILET_AVAILABLE = row["IS_TOILET_AVAILABLE"].ToString();
                        lstparams.IS_KITCHEN_AVAILABLE = row["IS_KITCHEN_AVAILABLE"].ToString();
                        lstparams.IS_TREES_AVAILABLE = row["IS_TREES_AVAILABLE"].ToString();
                        lstparams.ANY_OTHER_ASSETS = row["ANY_OTHER_ASSETS"].ToString();
                        lstparams.DATEOFBIRTH = row["DATEOFBIRTH"].ToString();
                        lstparams.IS_Residing_inthesameDoornumber = row["IS_Residing_inthesameDoornumber"].ToString();
                        lstparams.ResidinginsameDoornumbersince = row["ResidinginsameDoornumbersince"].ToString();
                        lstparams.OtherResidingAddress = row["OtherResidingAddress"].ToString();
                        lstparams.TYPES_OF_DISABILITY = row["TYPES_OF_DISABILITY"].ToString();
                        lstparams.SADAREM_NUMBER = row["SADAREM_NUMBER"].ToString();
                        lstparams.VOTER_ID = row["VOTER_ID"].ToString();
                        lstparams.DRIVING_LICENSE_NUMBER = row["DRIVING_LICENSE_NUMBER"].ToString();
                        lstparams.PAN_NUMBER = row["PAN_NUMBER"].ToString();
                        lstparams.PASSPORT_NUMBER = row["PASSPORT_NUMBER"].ToString();
                        lstparams.IS_HAVING_TRADE_OR_BUSINESS = row["IS_HAVING_TRADE_OR_BUSINESS"].ToString();
                        lstparams.TYPE_OF_BUSINESS = row["TYPE_OF_BUSINESS"].ToString();
                        lstparams.BUSINESS_DESCRIPTION = row["BUSINESS_DESCRIPTION"].ToString();
                        lstparams.IS_OWNER_OR_TENANT = row["IS_OWNER_OR_TENANT"].ToString();
                        lstparams.AREA_OF_BUSINESSROOM = row["AREA_OF_BUSINESSROOM"].ToString();
                        lstparams.Death_Status = row["Death_Status"].ToString();
                        lstparams.DateofDeath = row["DateofDeath"].ToString();
                        lstparams.DateofMarriage = row["DateofMarriage"].ToString();
                        lstparams.Alternative_ContactNumber = row["Alternative_ContactNumber"].ToString();
                        lstparams.CREATED_DATE = row["CREATED_DATE"].ToString();
                        lstparams.CREATED_BY = row["CREATED_BY"].ToString();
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

                        lstparams.HouseHole_ID = row["HouseHole_ID"].ToString();
                        lstparams.DocumentId = row["DocumentId"].ToString();
                        lstparams.FamilyMember_ID = row["FamilyMember_ID"].ToString();
                        lstparams.Filepath = row["Filepath"].ToString();
                        lstparams.CreatedBy = row["CreatedBy"].ToString();
                        lstparams.CreatedDate = row["CreatedDate"].ToString();
                        lstparams.ColumnName = row["ColumnName"].ToString();
                        lstparams.Is_Active = row["Is_Active"].ToString();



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

                        lstparams.HOUSEHOLD_ID = row["HOUSEHOLD_ID"].ToString();
                        lstparams.PANCHAYAT_DR_NO = row["PANCHAYAT_DR_NO"].ToString();
                        lstparams.HOUSE_TAX_ASSESSMENT_NO = row["HOUSE_TAX_ASSESSMENT_NO"].ToString();
                        lstparams.ELECTRICITY_CONSUMER_NO = row["ELECTRICITY_CONSUMER_NO"].ToString();
                        lstparams.HOUSE_CONDITION = row["HOUSE_CONDITION"].ToString();
                        lstparams.CATTLSEHED = row["CATTLSEHED"].ToString();
                        lstparams.CREATED_BY = row["CREATED_BY"].ToString();
                        lstparams.CREATED_DATE = row["CREATED_DATE"].ToString();
                        lstparams.IS_PRETTY_KIRANA_SHOP_AVAILABLE = row["IS_PRETTY_KIRANA_SHOP_AVAILABLE"].ToString();
                        lstparams.IS_TOILET_AVAILABLE = row["IS_TOILET_AVAILABLE"].ToString();
                        lstparams.IS_KITCHEN_AVAILABLE = row["IS_KITCHEN_AVAILABLE"].ToString();
                        lstparams.IS_TREES_AVAILABLE = row["IS_TREES_AVAILABLE"].ToString();
                        lstparams.Survey_Stage_Completed = row["Survey_Stage_Completed"].ToString();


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
        public static List<surveydataofFamilymembers> GetsurveydataofFamilyMembersReceivedfromMobile()
        {
            List<surveydataofFamilymembers> lst = new List<surveydataofFamilymembers>();

            string jsonResult = "";

            try
            {
                MenuBAL obj = new MenuBAL();
                DataSet dsBoard = new DataSet();
                dsBoard = obj.GetsurveyData();

                if (dsBoard.Tables[3].Rows.Count > 0)
                {

                    foreach (DataRow row in dsBoard.Tables[3].Rows)
                    {
                        surveydataofFamilymembers lstparams = new surveydataofFamilymembers();

                        lstparams.HouseHole_ID = row["HHSID"].ToString();
                        lstparams.SubFamilyHead_ID = row["SubFamilyheadRowID"].ToString();
                        lstparams.Relation_ID = row["RelationID"].ToString();
                        lstparams.FamilyRelation_ID = row["RelationID"].ToString();
                        lstparams.subrelation_ID = row["RelationID"].ToString();
                        lstparams.CreatedBy = row["CreatedBy"].ToString();
                        lstparams.Name = row["NAME"].ToString();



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