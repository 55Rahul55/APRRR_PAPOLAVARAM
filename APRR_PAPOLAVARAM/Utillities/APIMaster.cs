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

namespace APRR_PAPOLAVARAM.Utillities
{
    public class APIMaster
    {
    }
    public class ResponseParams
    {
        public string Status { get; set; }
        public string Code { get; set; }
        public string MSG { get; set; }
        public DataTable GetDetails { get; set; }
        public DataTable dt_result { get; set; }
    }
    public class loginverification
    {

        public string userid { get; set; }
        public string password { get; set; }
        public string Is_LoginAvailable { get; set; }
        public string District_ID { get; set; }
        public string Mandal_ID { get; set; }
        public string Village_ID { get; set; }
        public string VillageName { get; set; }
        public string ClusterID { get; set; }
        public string ClusterName { get; set; }
        public DataTable GetDetails { get; set; }
        public DataTable dt_result { get; set; }
    }


    public class LABenefData
    {


        public string District_ID { get; set; }
        public string Mandal_ID { get; set; }
        public string Village_ID { get; set; }

        public string DistId { get; set; }
        public string MandalID { get; set; }
        public string VillageID { get; set; }
        public string Project_ID { get; set; }
        public string Project_Name { get; set; }
        public string Requisition_ID { get; set; }
        public string PNID { get; set; }
        public string PN_Date { get; set; }
        public string RSR_SurveyNo { get; set; }
        public string RSR_TotalExtent { get; set; }
        public string RSR_SubDivision { get; set; }
        public string RSR_SubDivisionExtent { get; set; }
        public string ClasificationLand { get; set; }
        public string KhataNo { get; set; }
        public string LoginID { get; set; }

        public DataTable GetDetails { get; set; }
        public DataTable dt_result { get; set; }
    }

    public class IndividualDataPolavaram
    {

        public string LoginID { get; set; }
        public string District_ID { get; set; }
        public string Mandal_ID { get; set; }
        public string Village_ID { get; set; }
        public string Flag { get; set; }
        public string ClusterID { get; set; }


        public DataTable GetDetails { get; set; }
        public DataTable dt_result { get; set; }

      public string       DistrictID                              { get; set; }
      public string       MandalID                                { get; set; }
      public string       VillageID                               { get; set; }
      public string       MANDAL_NAME                             { get; set; }
      public string       SACHIVALAYAM_CODE                       { get; set; }
      public string       HABITATION_NAME                         { get; set; }
      public string       HHID                                    { get; set; }
      public string       CITIZEN_NAME                            { get; set; }
      public string       GENDER                                  { get; set; }
      public string       UID_NUM                                 { get; set; }
      public string       DOB                                     { get; set; }
      public string       Age                                     { get; set; }
      public string       CASTE                                   { get; set; }
      public string       SUB_CASTE                               { get; set; }
      public string       RCCARD                                  { get; set; }
      public string       OCCUPATION                              { get; set; }
      public string       RELATION                                { get; set; }
      public string       EDUCATION_QUALIFICATION                 { get; set; }
      public string       PHONE_NUMBER                            { get; set; }
      public string       NAME_OF_BANK                            { get; set; }
      public string       NAME_OF_BANK_BRANCH                     { get; set; }
      public string       BANK_ACCOUNT                            { get; set; }
      public string       IFSC                                    { get; set; }
      public string       FATHER_NAME                             { get; set; }
      public string       MOTHER_NAME                             { get; set; }
      public string       FAMILY_REMARKS                          { get; set; }
      public string       DOOR_NO                                 { get; set; }
      public string       house_tax_assessment_no                 { get; set; }
      public string       SERVICENUMBER                           { get; set; }
      public string       house_condition                         { get; set; }
      public string       annual_income_family                    { get; set; }
      public string       house_file                              { get; set; }
      public string       petty_kirana_file                       { get; set; }
      public string       cattleshed_file                         { get; set; }
      public string       kitchen_file                            { get; set; }
      public string       toilets_file                            { get; set; }
      public string       trees_file                              { get; set; }
      public string       anyotherassets_file                     { get; set; }
      public string       house_tax_assessment_nofile             { get; set; }
      public string       electricity_consumer_nofile             { get; set; }
      public string       house_tax_assessment_nostatus2          { get; set; }
      public string       house_tax_assessment_nostatus3          { get; set; }
      public string       house_tax_assessment_nostatus4          { get; set; }
      public string       CreatedBy                               { get; set; }
      public string       CreatedDate                             { get; set; }
      public string       UpdatedBy                               { get; set; }
      public string       UpdatedDate                             { get; set; }
      public string       Is_active                               { get; set; }
      public string       Family_Member_ID                        { get; set; }
      public string       Death_Status                            { get; set; }
      public string       DateofDeath                             { get; set; }
      public string       DateofMarriage                          { get; set; }
      public string       Alternative_ContactNumber               { get; set; }
      public string       id                                      { get; set; }
      public string       HOSEHOLD_ID                             { get; set; }
      public string       FAMILY_DETAILS                          { get; set; }
      public string       aadharimage                             { get; set; }
      public string       ration_card_file                        { get; set; }
      public string       passportfile                            { get; set; }
      public string       voteridfile                             { get; set; }
      public string       drivinglicencefile                      { get; set; }
      public string       marriagecirtificateimg                  { get; set; }
      public string       persondesibilityfile                    { get; set; }
      public string       schooltcfile                            { get; set; }
      public string       school_marklist                         { get; set; }
      public string       caste_certificate                       { get; set; }
      public string       pancardfile                             { get; set; }
      public string       divorce_certificate                     { get; set; }
      public string       bank_details_file                       { get; set; }
      public string       other_study_cirtificate_file            { get; set; }
      public string       back_ration_card_file                   { get; set; }
      public string       StatusFlag                              { get; set; }
      public string       TreeFlag                                { get; set; }
      public string       ToiletFlag                              { get; set; }
      public string       KitchenFlag                             { get; set; }
      public string       KiranaShopFlag                          { get; set; }




    }



}