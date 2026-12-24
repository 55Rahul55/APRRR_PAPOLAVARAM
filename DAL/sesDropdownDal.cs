using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Web;


namespace DAL
{
    public class sesDropdownDal
    {
        //Get_All_Table_Formats
        public DataSet GetAllTableFormats()
        {

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_All_Table_Formats";
                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }




        public DataTable GetAbstractOfHabitationsSocialstatus()
        {

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Soc_Abstract_TableOne";
                //cmd.Parameters.AddWithValue("@SurveyID", RowId);
                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }

        public DataTable GetPDFEligibilityReport()
        {

            SqlConnection con = Connections2.GetAPRRPACKAGEConnection();

            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_EligibleAndNotEligible_PDFs";
                //cmd.Parameters.AddWithValue("@SurveyID", RowId);
                cmd.Connection = con;
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }


        public DataTable GetAbstractOfHabitationsSocialstatusNew(string DistrictId, string MandalId)
        {

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_HabitationWisePDFsSchemeGeneratedDetails";
                cmd.Parameters.AddWithValue("@DistrictID", DistrictId);
                cmd.Parameters.AddWithValue("@mandalID", MandalId);
                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }


        public DataTable GetRRSchemeProforma()
        {

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_RRSchemeProforma";
                //cmd.Parameters.AddWithValue("@SurveyID", RowId);
                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }



        public DataTable GetFamilyDetailsforEdit(string HouseholdID)
        {

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "get_Ses_FamilyMember";
                cmd.Parameters.AddWithValue("@HHSID", HouseholdID);
                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }

        public DataTable GetPDFDetails(string PdfID)
        {

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_PDFdetails";
                cmd.Parameters.AddWithValue("@PDFID", PdfID);
                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }

        public DataTable updatePDFRROdetails(string pdfID, string memberID, string remarks, string userID)
        {

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {
                //@RowId  @columnID  @value @UserID 


                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Update_RRO_PDF_FamilyMember_Status";
                cmd.Parameters.AddWithValue("@PDFID", pdfID);
                cmd.Parameters.AddWithValue("@FamilyMemberId", memberID);
                cmd.Parameters.AddWithValue("@Remarks", remarks);
                cmd.Parameters.AddWithValue("@RROUserID", userID);
                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }

        public DataTable updatePDFRROApprovedetails(sesRROApproveParams objsesRROApproveParams)
        {

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {
                //@RowId  @columnID  @value @UserID 


                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Update_sespdfdetails";
                cmd.Parameters.AddWithValue("@HHSID", objsesRROApproveParams.HHSID);
                cmd.Parameters.AddWithValue("@PDFID", objsesRROApproveParams.PDFID);
                cmd.Parameters.AddWithValue("@AccountNo", objsesRROApproveParams.AccountNo);
                cmd.Parameters.AddWithValue("@Bank_Name", objsesRROApproveParams.Bank_Name);
                cmd.Parameters.AddWithValue("@BranchName", objsesRROApproveParams.BranchName);
                cmd.Parameters.AddWithValue("@IFSC_Code", objsesRROApproveParams.IFSC_Code);
                cmd.Parameters.AddWithValue("@PlotID", objsesRROApproveParams.PlotID);
                cmd.Parameters.AddWithValue("@ColonyName", objsesRROApproveParams.ColonyName);
                cmd.Parameters.AddWithValue("@East", objsesRROApproveParams.East);
                cmd.Parameters.AddWithValue("@West", objsesRROApproveParams.West);
                cmd.Parameters.AddWithValue("@South", objsesRROApproveParams.South);
                cmd.Parameters.AddWithValue("@North", objsesRROApproveParams.North);
                cmd.Parameters.AddWithValue("@PaymentOfCattleAndPrettyShops", objsesRROApproveParams.PaymentOfCattleAndPrettyShops);
                cmd.Parameters.AddWithValue("@OneTimeAssistanceAllowance", objsesRROApproveParams.OneTimeAssistanceAllowance);
                cmd.Parameters.AddWithValue("@TransportationAllowance", objsesRROApproveParams.TransportationAllowance);
                cmd.Parameters.AddWithValue("@OneTimeResettlementAllowance", objsesRROApproveParams.OneTimeResettlementAllowance);
                cmd.Parameters.AddWithValue("@ChoiceOfAnnuity", objsesRROApproveParams.ChoiceOfAnnuity);
                cmd.Parameters.AddWithValue("@SpecialProvisionForSCOrST", objsesRROApproveParams.SpecialProvisionForSCOrST);
                cmd.Parameters.AddWithValue("@PaymentToArtisansAndSmallTraders", objsesRROApproveParams.PaymentToArtisansAndSmallTraders);
                cmd.Parameters.AddWithValue("@Remarks", objsesRROApproveParams.Remarks);
                cmd.Parameters.AddWithValue("@Totalbenefits", objsesRROApproveParams.TotalBenefitAmount);
                cmd.Parameters.AddWithValue("@createdBy", objsesRROApproveParams.CreatedBy);
                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }

        //
        public DataTable GetTradeorBusinessMaster()
        {

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Trade_Business_Get";

                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }
        public DataTable GetTypeofDisabilityMaster()
        {

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "DisabilityMaster_Get";

                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }

        public DataTable Getskillsknownmaster()
        {

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_SkillsKnown_MStr_API";

                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }
        public DataTable GetColumnsIds()
        {

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Ses_SurveyTableColumns";
                //cmd.Parameters.AddWithValue("@SurveyID", RowId);
                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }

        public DataTable GetsesDataUpdatedTrack(string RowID, string ColumnID, string UserID, string HHSID)
        {

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Ses_Update_Track_Log";
                cmd.Parameters.AddWithValue("@ColumnID", ColumnID); // @ColumnID @UserID ,@Ses_SurveyID    
                cmd.Parameters.AddWithValue("@UserID", UserID);
                cmd.Parameters.AddWithValue("@Ses_SurveyID", RowID);
                cmd.Parameters.AddWithValue("@HHSID", HHSID);
                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }

        public DataTable updateSESdetails(string RowID, string columnID, string value, string userID, string HHSID)
        {

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {
                //@RowId  @columnID  @value @UserID


                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "DynamicUpdate_Ses_SurveyData";
                cmd.Parameters.AddWithValue("@RowId", RowID);
                cmd.Parameters.AddWithValue("@columnID", columnID);
                cmd.Parameters.AddWithValue("@value", value);
                cmd.Parameters.AddWithValue("@UserID", userID);
                cmd.Parameters.AddWithValue("@HHSID", HHSID);
                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }

        public DataTable UpdateCattleCount(string RowID, string CattleID, string CattleCount, string CreatedBy, string hhsID)
        {

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {
                // @Ses_survey_RowID ,@CattleID,@CattleCount,@CreatedBy   @HHSID
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Update_SES_cattle_details";
                cmd.Parameters.AddWithValue("@Ses_survey_RowID", RowID);
                cmd.Parameters.AddWithValue("@HHSID", hhsID);
                cmd.Parameters.AddWithValue("@CattleID", CattleID);
                cmd.Parameters.AddWithValue("@CattleCount", CattleCount);
                cmd.Parameters.AddWithValue("@CreatedBy", CreatedBy);
                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }


        public DataTable UpdateTreeCount(string RowID, string TreeID, string TreeCount, string CreatedBy)
        {

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {
                //@Ses_survey_RowID , @TreeID, @TreeCount, @CreatedBy
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Update_SES_Tree_details";
                cmd.Parameters.AddWithValue("@Ses_survey_RowID", RowID);
                cmd.Parameters.AddWithValue("@TreeID", TreeID);
                cmd.Parameters.AddWithValue("@TreeCount", TreeCount);
                cmd.Parameters.AddWithValue("@CreatedBy", CreatedBy);
                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }



        public DataTable UpdatePSConfirmation(string RowID, string HHSID, string Remarks)
        {

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {
                //@RowID int,
                //@HHSID varchar(100),
                //@Remarks varchar(max)
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Update_PAconfirmation";
                cmd.Parameters.AddWithValue("@RowID", RowID);
                cmd.Parameters.AddWithValue("@HHSID", HHSID);
                cmd.Parameters.AddWithValue("@Remarks", Remarks);

                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }



        public DataTable UpdateAddhhsmember(AddHhhsMemberDetails objAddhhs)
        {

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Update_Ses_SurveyData_petitionrecords";
                cmd.Parameters.AddWithValue("@RowID", objAddhhs.Rowid);
                cmd.Parameters.AddWithValue("@GENDER", objAddhhs.Gender);
                cmd.Parameters.AddWithValue("@CASTEID", objAddhhs.CasteId);
                cmd.Parameters.AddWithValue("@SUB_CASTEID", objAddhhs.Sub_Casteid);
                cmd.Parameters.AddWithValue("@RATION_CARD", objAddhhs.RationCard);
                cmd.Parameters.AddWithValue("@OCCUPATIONID", objAddhhs.OccupationId);
                cmd.Parameters.AddWithValue("@IS_DISABLED_PERSON", objAddhhs.Disabled_Person);
                cmd.Parameters.AddWithValue("@EDUCATION_QUALIFICATIONID", objAddhhs.EQId);
                cmd.Parameters.AddWithValue("@PHONE_NUMBER", objAddhhs.Mobileno);
                cmd.Parameters.AddWithValue("@IS_BANK_DETAILS_AVAILABLE", objAddhhs.BankDetails_Available);
                cmd.Parameters.AddWithValue("@NAME_OF_BANK", objAddhhs.BankName);
                cmd.Parameters.AddWithValue("@NAME_OF_BANK_BRANCH", objAddhhs.BranchName);
                cmd.Parameters.AddWithValue("@BANK_ACCOUNT", objAddhhs.BankAccountno);
                cmd.Parameters.AddWithValue("@IFSC", objAddhhs.Ifsc);
                cmd.Parameters.AddWithValue("@FATHER_NAME", objAddhhs.FatherName);
                cmd.Parameters.AddWithValue("@MOTHER_NAME", objAddhhs.MotherName);
                cmd.Parameters.AddWithValue("@MARRIED_STATUS", objAddhhs.MarriedStatus);
                cmd.Parameters.AddWithValue("@IS_MARRIAGE_CERT_AVAILABLE", objAddhhs.MarriageCertificate);
                cmd.Parameters.AddWithValue("@FAMILY_REMARKS", objAddhhs.FamilyRemarks);
                cmd.Parameters.AddWithValue("@SKILLS_KNOWN", objAddhhs.Skills);
                cmd.Parameters.AddWithValue("@PANCHAYAT_DR_NO", objAddhhs.Panchyat);
                cmd.Parameters.AddWithValue("@HOUSE_TAX_ASSESSMENT_NO", objAddhhs.HNoTax);
                cmd.Parameters.AddWithValue("@ELECTRICITY_CONSUMER_NO", objAddhhs.EletricityNo);
                cmd.Parameters.AddWithValue("@HOUSE_CONDITION", objAddhhs.HnoCondition);
                cmd.Parameters.AddWithValue("@CATTLSEHED", objAddhhs.cattlsehed);
                cmd.Parameters.AddWithValue("@ANNUAL_INCOME_FAMILY", objAddhhs.FamilyIncome);
                //cmd.Parameters.AddWithValue("@KITCHEN_FILE", objAddhhs.Kitchen);
                //cmd.Parameters.AddWithValue("@TOILETS_FILE", objAddhhs.Toilets);
                //cmd.Parameters.AddWithValue("@HOUSE_FILE", objAddhhs.House);
                //cmd.Parameters.AddWithValue("@PETTY_KIRANA_FILE", objAddhhs.Kiranam);
                //cmd.Parameters.AddWithValue("@CATTLESHED_FILE", objAddhhs.Cattleshedfile);
                //cmd.Parameters.AddWithValue("@ANYOTHER_ASSETS_FILE", objAddhhs.Anyotherassetsfile);
                //cmd.Parameters.AddWithValue("@HOUSE_TAX_ASSESSMENT_NOFILE", objAddhhs.Housetaxassessment);
                //cmd.Parameters.AddWithValue("@ELECTRICITY_CONSUMER_NOFILE", objAddhhs.Electricityconsumernofile);
                //cmd.Parameters.AddWithValue("@AADHAR_IMAGE", objAddhhs.Aadharimage);
                //cmd.Parameters.AddWithValue("@MARRIAGE_CERTIFICATEIMG", objAddhhs.MarriageCertificate);
                //cmd.Parameters.AddWithValue("@PASSPORT_FILE", objAddhhs.Passportfile);
                //cmd.Parameters.AddWithValue("@VOTERID_FILE", objAddhhs.Voteridfile);
                //cmd.Parameters.AddWithValue("@DRIVINGLICENCE_FILE", objAddhhs.Drivinglicencefile);
                //cmd.Parameters.AddWithValue("@SCHOOL_TC_FILE", objAddhhs.Schooltcfile);
                //cmd.Parameters.AddWithValue("@SCHOOL_MARKLIST", objAddhhs.Schoolmarklist);
                //cmd.Parameters.AddWithValue("@PERSON_DESIBLITY_FILE", objAddhhs.Persondesiblityfile);
                //cmd.Parameters.AddWithValue("@PANCARD_FILE", objAddhhs.Pancardfile);
                //cmd.Parameters.AddWithValue("@CASTE_CERTIFICATE", objAddhhs.Castecertificate);
                //cmd.Parameters.AddWithValue("@RATION_CARD_FILE", objAddhhs.Rationcardfile);
                //cmd.Parameters.AddWithValue("@DIVORCE_CERTIFICATE", objAddhhs.Divorcecertificate);
                //cmd.Parameters.AddWithValue("@BANK_DETAILS_FILE", objAddhhs.Bankdetailsfile);
                //cmd.Parameters.AddWithValue("@OTHER_STUDY_CERTIFICATE_FILE", objAddhhs.Otherstudycertificatefile);
                //cmd.Parameters.AddWithValue("@DEATH_CERTIFICATE", objAddhhs.Deathcertificate);
                //cmd.Parameters.AddWithValue("@BACK_RATION_CARD_FILE", objAddhhs.Backrationcardfile);
                cmd.Parameters.AddWithValue("@CREATED_BY", objAddhhs.Createdby);
                // cmd.Parameters.AddWithValue("@ISACTIVE", objAddhhs.Otherstudycertificatefile);
                cmd.Parameters.AddWithValue("@IS_VOTERCARD_AVAILABLE", objAddhhs.Isvotercardavailable);
                cmd.Parameters.AddWithValue("@IS_DRIVING_LICENSE_AVAILABLE", objAddhhs.Isdrivinglicenseavailable);
                cmd.Parameters.AddWithValue("@IS_SCHOOL_TC_AVAILABLE", objAddhhs.Isschooltcavailable);
                cmd.Parameters.AddWithValue("@IS_ANYOTHER_STUDYCERTIFICATE_AVAILABLE", objAddhhs.Isanyotherstudycertificateavailable);
                cmd.Parameters.AddWithValue("@IS_MARKS_LIST_AVAILABLE", objAddhhs.Ismarkslistavailable);
                cmd.Parameters.AddWithValue("@IS_PAN_AVAILABLE", objAddhhs.Ispanavailable);
                cmd.Parameters.AddWithValue("@IS_PASSPORT_AVAILABLE", objAddhhs.Ispassportavailable);
                cmd.Parameters.AddWithValue("@IS_PRETTY_KIRANA_SHOP_AVAILABLE", objAddhhs.Isprettykiranashopavailable);
                cmd.Parameters.AddWithValue("@IS_TOILET_AVAILABLE", objAddhhs.Istoiletavailable);
                cmd.Parameters.AddWithValue("@IS_KITCHEN_AVAILABLE", objAddhhs.Iskitchenavailable);
                cmd.Parameters.AddWithValue("@ANY_OTHER_ASSETS", objAddhhs.Anyotherassets);
                cmd.Parameters.AddWithValue("@DATEOFBIRTH", objAddhhs.Dateofbirth);
                cmd.Parameters.AddWithValue("@IS_Residing_inthesameDoornumber", objAddhhs.Isresidinginthesamedoornumber);
                cmd.Parameters.AddWithValue("@ResidinginsameDoornumbersince", objAddhhs.ResidinginsameDoornumbersince);
                cmd.Parameters.AddWithValue("@OtherResidingAddress", objAddhhs.OtherResidingAddress);
                cmd.Parameters.AddWithValue("@TYPES_OF_DISABILITY", objAddhhs.Typesofdisability);
                cmd.Parameters.AddWithValue("@SADAREM_NUMBER", objAddhhs.Sadaremnumber);
                cmd.Parameters.AddWithValue("@VOTER_ID", objAddhhs.Voterid);
                cmd.Parameters.AddWithValue("@DRIVING_LICENSE_NUMBER", objAddhhs.Drivinglicensenumber);
                cmd.Parameters.AddWithValue("@PAN_NUMBER", objAddhhs.Pannumber);
                cmd.Parameters.AddWithValue("@IS_HAVING_TRADE_OR_BUSINESS", objAddhhs.Ishavingtradeorbusiness);
                cmd.Parameters.AddWithValue("@TYPE_OF_BUSINESS", objAddhhs.Typeofbusiness);
                cmd.Parameters.AddWithValue("@BUSINESS_DESCRIPTION", objAddhhs.Businessdescription);
                cmd.Parameters.AddWithValue("@IS_OWNER_OR_TENANT", objAddhhs.Isownerortenant);
                cmd.Parameters.AddWithValue("@AREA_OF_BUSINESSROOM", objAddhhs.Areaofbusinessroom);
                //cmd.Parameters.AddWithValue("@Death_Status", objAddhhs.Deathstatus);
                //cmd.Parameters.AddWithValue("@DateofDeath", objAddhhs.Dateofdeath);
                // cmd.Parameters.AddWithValue("@DateofMarriage", objAddhhs.Dateofmarriage);
                // cmd.Parameters.AddWithValue("@Alternative_ContactNumber", objAddhhs.Alternativecontactnumber);
                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }
        public DataTable UpdateAddhhsmember_GS(AddHhhsMemberDetails objAddhhs)
        { 

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Add_HHS_Member_GS_Update";
                cmd.Parameters.AddWithValue("@RowID", objAddhhs.Rowid);
                cmd.Parameters.AddWithValue("@GENDER", objAddhhs.Gender);
                cmd.Parameters.AddWithValue("@CASTEID", objAddhhs.CasteId);
                cmd.Parameters.AddWithValue("@SUB_CASTEID", objAddhhs.Sub_Casteid);
                cmd.Parameters.AddWithValue("@RATION_CARD", objAddhhs.RationCard);
                cmd.Parameters.AddWithValue("@OCCUPATIONID", objAddhhs.OccupationId);
                cmd.Parameters.AddWithValue("@IS_DISABLED_PERSON", objAddhhs.Disabled_Person);
                cmd.Parameters.AddWithValue("@EDUCATION_QUALIFICATIONID", objAddhhs.EQId);
                cmd.Parameters.AddWithValue("@PHONE_NUMBER", objAddhhs.Mobileno);
                cmd.Parameters.AddWithValue("@IS_BANK_DETAILS_AVAILABLE", objAddhhs.BankDetails_Available);
                cmd.Parameters.AddWithValue("@NAME_OF_BANK", objAddhhs.BankName);
                cmd.Parameters.AddWithValue("@NAME_OF_BANK_BRANCH", objAddhhs.BranchName);
                cmd.Parameters.AddWithValue("@BANK_ACCOUNT", objAddhhs.BankAccountno);
                cmd.Parameters.AddWithValue("@IFSC", objAddhhs.Ifsc);
                cmd.Parameters.AddWithValue("@FATHER_NAME", objAddhhs.FatherName);
                cmd.Parameters.AddWithValue("@MOTHER_NAME", objAddhhs.MotherName);
                cmd.Parameters.AddWithValue("@MARRIED_STATUS", objAddhhs.MarriedStatus);
                cmd.Parameters.AddWithValue("@IS_MARRIAGE_CERT_AVAILABLE", objAddhhs.MarriageCertificate);
                cmd.Parameters.AddWithValue("@FAMILY_REMARKS", objAddhhs.FamilyRemarks);
                cmd.Parameters.AddWithValue("@SKILLS_KNOWN", objAddhhs.Skills);
                cmd.Parameters.AddWithValue("@PANCHAYAT_DR_NO", objAddhhs.Panchyat);
                cmd.Parameters.AddWithValue("@HOUSE_TAX_ASSESSMENT_NO", objAddhhs.HNoTax);
                cmd.Parameters.AddWithValue("@ELECTRICITY_CONSUMER_NO", objAddhhs.EletricityNo);
                cmd.Parameters.AddWithValue("@HOUSE_CONDITION", objAddhhs.HnoCondition);
                cmd.Parameters.AddWithValue("@CATTLSEHED", objAddhhs.cattlsehed);
                cmd.Parameters.AddWithValue("@ANNUAL_INCOME_FAMILY", objAddhhs.FamilyIncome);
                //cmd.Parameters.AddWithValue("@KITCHEN_FILE", objAddhhs.Kitchen);
                //cmd.Parameters.AddWithValue("@TOILETS_FILE", objAddhhs.Toilets);
                //cmd.Parameters.AddWithValue("@HOUSE_FILE", objAddhhs.House);
                //cmd.Parameters.AddWithValue("@PETTY_KIRANA_FILE", objAddhhs.Kiranam);
                //cmd.Parameters.AddWithValue("@CATTLESHED_FILE", objAddhhs.Cattleshedfile);
                //cmd.Parameters.AddWithValue("@ANYOTHER_ASSETS_FILE", objAddhhs.Anyotherassetsfile);
                //cmd.Parameters.AddWithValue("@HOUSE_TAX_ASSESSMENT_NOFILE", objAddhhs.Housetaxassessment);
                //cmd.Parameters.AddWithValue("@ELECTRICITY_CONSUMER_NOFILE", objAddhhs.Electricityconsumernofile);
                //cmd.Parameters.AddWithValue("@AADHAR_IMAGE", objAddhhs.Aadharimage);
                //cmd.Parameters.AddWithValue("@MARRIAGE_CERTIFICATEIMG", objAddhhs.MarriageCertificate);
                //cmd.Parameters.AddWithValue("@PASSPORT_FILE", objAddhhs.Passportfile);
                //cmd.Parameters.AddWithValue("@VOTERID_FILE", objAddhhs.Voteridfile);
                //cmd.Parameters.AddWithValue("@DRIVINGLICENCE_FILE", objAddhhs.Drivinglicencefile);
                //cmd.Parameters.AddWithValue("@SCHOOL_TC_FILE", objAddhhs.Schooltcfile);
                //cmd.Parameters.AddWithValue("@SCHOOL_MARKLIST", objAddhhs.Schoolmarklist);
                //cmd.Parameters.AddWithValue("@PERSON_DESIBLITY_FILE", objAddhhs.Persondesiblityfile);
                //cmd.Parameters.AddWithValue("@PANCARD_FILE", objAddhhs.Pancardfile);
                //cmd.Parameters.AddWithValue("@CASTE_CERTIFICATE", objAddhhs.Castecertificate);
                //cmd.Parameters.AddWithValue("@RATION_CARD_FILE", objAddhhs.Rationcardfile);
                //cmd.Parameters.AddWithValue("@DIVORCE_CERTIFICATE", objAddhhs.Divorcecertificate);
                //cmd.Parameters.AddWithValue("@BANK_DETAILS_FILE", objAddhhs.Bankdetailsfile);
                //cmd.Parameters.AddWithValue("@OTHER_STUDY_CERTIFICATE_FILE", objAddhhs.Otherstudycertificatefile);
                //cmd.Parameters.AddWithValue("@DEATH_CERTIFICATE", objAddhhs.Deathcertificate);
                //cmd.Parameters.AddWithValue("@BACK_RATION_CARD_FILE", objAddhhs.Backrationcardfile);
                cmd.Parameters.AddWithValue("@CREATED_BY", objAddhhs.Createdby);
                // cmd.Parameters.AddWithValue("@ISACTIVE", objAddhhs.Otherstudycertificatefile);
                cmd.Parameters.AddWithValue("@IS_VOTERCARD_AVAILABLE", objAddhhs.Isvotercardavailable);
                cmd.Parameters.AddWithValue("@IS_DRIVING_LICENSE_AVAILABLE", objAddhhs.Isdrivinglicenseavailable);
                cmd.Parameters.AddWithValue("@IS_SCHOOL_TC_AVAILABLE", objAddhhs.Isschooltcavailable);
                cmd.Parameters.AddWithValue("@IS_ANYOTHER_STUDYCERTIFICATE_AVAILABLE", objAddhhs.Isanyotherstudycertificateavailable);
                cmd.Parameters.AddWithValue("@IS_MARKS_LIST_AVAILABLE", objAddhhs.Ismarkslistavailable);
                cmd.Parameters.AddWithValue("@IS_PAN_AVAILABLE", objAddhhs.Ispanavailable);
                cmd.Parameters.AddWithValue("@IS_PASSPORT_AVAILABLE", objAddhhs.Ispassportavailable);
                cmd.Parameters.AddWithValue("@IS_PRETTY_KIRANA_SHOP_AVAILABLE", objAddhhs.Isprettykiranashopavailable);
                cmd.Parameters.AddWithValue("@IS_TOILET_AVAILABLE", objAddhhs.Istoiletavailable);
                cmd.Parameters.AddWithValue("@IS_KITCHEN_AVAILABLE", objAddhhs.Iskitchenavailable);
                cmd.Parameters.AddWithValue("@ANY_OTHER_ASSETS", objAddhhs.Anyotherassets);
                DateTime objdt = Convert.ToDateTime(objAddhhs.Dateofbirth);
                cmd.Parameters.AddWithValue("@DATEOFBIRTH", objdt);
                cmd.Parameters.AddWithValue("@IS_Residing_inthesameDoornumber", objAddhhs.Isresidinginthesamedoornumber);
                DateTime objResidingSince = Convert.ToDateTime(objAddhhs.ResidinginsameDoornumbersince);
                cmd.Parameters.AddWithValue("@ResidinginsameDoornumbersince", objResidingSince);
                cmd.Parameters.AddWithValue("@OtherResidingAddress", objAddhhs.OtherResidingAddress);
                cmd.Parameters.AddWithValue("@TYPES_OF_DISABILITY", objAddhhs.Typesofdisability);
                cmd.Parameters.AddWithValue("@SADAREM_NUMBER", objAddhhs.Sadaremnumber);
                cmd.Parameters.AddWithValue("@VOTER_ID", objAddhhs.Voterid);
                cmd.Parameters.AddWithValue("@DRIVING_LICENSE_NUMBER", objAddhhs.Drivinglicensenumber);
                cmd.Parameters.AddWithValue("@PAN_NUMBER", objAddhhs.Pannumber);
                cmd.Parameters.AddWithValue("@IS_HAVING_TRADE_OR_BUSINESS", objAddhhs.Ishavingtradeorbusiness);
                cmd.Parameters.AddWithValue("@TYPE_OF_BUSINESS", objAddhhs.Typeofbusiness);
                cmd.Parameters.AddWithValue("@BUSINESS_DESCRIPTION", objAddhhs.Businessdescription);
                cmd.Parameters.AddWithValue("@IS_OWNER_OR_TENANT", objAddhhs.Isownerortenant);
                cmd.Parameters.AddWithValue("@AREA_OF_BUSINESSROOM", objAddhhs.Areaofbusinessroom);
                //cmd.Parameters.AddWithValue("@Death_Status", objAddhhs.Deathstatus);
                //cmd.Parameters.AddWithValue("@DateofDeath", objAddhhs.Dateofdeath);
                // cmd.Parameters.AddWithValue("@DateofMarriage", objAddhhs.Dateofmarriage);
                // cmd.Parameters.AddWithValue("@Alternative_ContactNumber", objAddhhs.Alternativecontactnumber);
                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }
        public DataTable ResetUserPwdByAdmin(string UserId)
        { 

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR"))
            {
                con.ChangeDatabase("APRR");
            }
            DataTable dt = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Reset_Pwd_By_Admin";
                cmd.Parameters.AddWithValue("@UserId", UserId);                
                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                return dt;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }

        public DataTable Insert_Hashdata_OnSign(string projectID, string HHSID, string FamilyMemberID, string NameofFamilyMember, string FatherName, string DateofBirth,
                                                string Gender, string Is_Married, string Aadhaar, string caste, string IsResiding_in_samedoorNo, string sincewhen,
                                                string iscattleshedavailable, string Hashcode, string createdby)
        {
            DataTable dt = new DataTable();
            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            try
            {

                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Insert_DigitalToken_UserRecordWiseHashCode_Details";//Insert_Digital_Tokens
                cmd.Parameters.AddWithValue("@ProjectID", projectID);
                cmd.Parameters.AddWithValue("@HHSID", HHSID);
                cmd.Parameters.AddWithValue("@FamilyMemberID", FamilyMemberID);
                cmd.Parameters.AddWithValue("@NameoftheFamilyMember", NameofFamilyMember);
                cmd.Parameters.AddWithValue("@FatherName", FatherName);
                cmd.Parameters.AddWithValue("@DateOfBirth", DateofBirth);
                cmd.Parameters.AddWithValue("@Gender", Gender);
                cmd.Parameters.AddWithValue("@IsMarried", Is_Married);
                cmd.Parameters.AddWithValue("@AadhaarNumber", Aadhaar);
                cmd.Parameters.AddWithValue("@Cast", caste);
                cmd.Parameters.AddWithValue("@IsLocalResiding", IsResiding_in_samedoorNo);
                cmd.Parameters.AddWithValue("@SinceWhenResidinginLocalAddress", sincewhen);
                cmd.Parameters.AddWithValue("@IsCattleShedAvailable", iscattleshedavailable);
                cmd.Parameters.AddWithValue("@HashCode", Hashcode);
                cmd.Parameters.AddWithValue("@CreatedBy", createdby);
                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                return dt;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {

                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }


        }

        public DataTable Insert_Hashdata_OnSign_new(string projectID, string aadhaar, string tokenid, string Digitaltokenkeyid, string siginingtext, string hashcode, string createdby)
        {
            DataTable dt = new DataTable();
            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            try
            {

                //                ALTER proc[dbo].[Insert_DigitalToken_UserRecordWiseHashCode_Details](
                //@ProjectID  nvarchar(500), @UniqueID nvarchar(500), @Token_ID nvarchar(500), @DigitalTokenKeyID nvarchar(500), @SigningText nvarchar(500),   
                //@HashCode nvarchar(max), @CreatedBy nvarchar(500)  
                //) 

                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Insert_DigitalToken_UserRecordWiseHashCode_Details";//Insert_Digital_Tokens
                cmd.Parameters.AddWithValue("@ProjectID", projectID);
                cmd.Parameters.AddWithValue("@UniqueID", aadhaar);
                cmd.Parameters.AddWithValue("@Token_ID", tokenid);
                cmd.Parameters.AddWithValue("@DigitalTokenKeyID", Digitaltokenkeyid);
                cmd.Parameters.AddWithValue("@SigningText", siginingtext);
                cmd.Parameters.AddWithValue("@HashCode", hashcode);
                cmd.Parameters.AddWithValue("@CreatedBy", createdby);

                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                return dt;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {

                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }


        }
        public DataTable Insert_LandRequirementforRR_Table6(string DID, string MID, string HID, decimal ConstructionOfHousing, decimal Taxes_and_Provisions, string Remarks, string CreatedBy)
        {
            DataTable dt = new DataTable();
            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Insert_LandRequirementforRR_Table6";
                cmd.Parameters.AddWithValue("@DID", DID);
                cmd.Parameters.AddWithValue("@MID", MID);
                cmd.Parameters.AddWithValue("@HID", HID);
                cmd.Parameters.AddWithValue("@ConstructionOfHousing", ConstructionOfHousing);
                cmd.Parameters.AddWithValue("@Taxes_and_Provisions", Taxes_and_Provisions);
                cmd.Parameters.AddWithValue("@Remarks", Remarks);
                cmd.Parameters.AddWithValue("@Createdby", CreatedBy);

                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                return dt;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {

                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }


        }

        public DataTable Delete_LandRequirementforRR_Table6()
        {
            DataTable dt = new DataTable();
            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                //cmd.CommandText = "Insert_LandRequirementforRR_Table6";
                //cmd.Parameters.AddWithValue("@DID", DID);
                //cmd.Parameters.AddWithValue("@MID", MID);
                //cmd.Parameters.AddWithValue("@HID", HID);
                //cmd.Parameters.AddWithValue("@ConstructionOfHousing", ConstructionOfHousing);
                //cmd.Parameters.AddWithValue("@Taxes_and_Provisions", Taxes_and_Provisions);
                //cmd.Parameters.AddWithValue("@Remarks", Remarks);
                //cmd.Parameters.AddWithValue("@Createdby", CreatedBy);

                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                return dt;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {

                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }


        }
        public DataTable GetsesfamilydetailsforHash(string HHSID)
        {

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {
                // @Ses_survey_RowID ,@CattleID,@CattleCount,@CreatedBy 
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_HHSFamilyMemberDetails";
                cmd.Parameters.AddWithValue("@HHSID", HHSID);
                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }
        public DataTable RejectBeneficiary(string HHSID, string RowID, string flag, string CreatedBy)
        {

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {
                // @Ses_survey_RowID ,@CattleID,@CattleCount,@CreatedBy 
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Ses_Beneficiary_Rejection";
                cmd.Parameters.AddWithValue("@HHSID", HHSID);
                cmd.Parameters.AddWithValue("@ROWID", RowID);
                cmd.Parameters.AddWithValue("@Flag", flag);
                cmd.Parameters.AddWithValue("@Creadteby", CreatedBy);
                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }

        #region sesBasicDetails






        public DataTable GetOccupations()
        {

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Occupation_Master";
                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }

        public DataTable GetRelations()
        {

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Relation_Master";
                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }
        public DataTable GetRelationsdetailsedit()
        {

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Relation_Master";
                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }

       
        public DataTable Get_SES_GSWSAPI_Habitations()
        {

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_SES_GSWSAPI_Habitations_Mstr";
                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }
        public DataTable GetHabitations()
        {

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_HHS_Polavaram_Habitations_Mstr_PIP";
                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }
        public DataTable GetCluster(string HID)
        {

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_ClusterID";
                cmd.Parameters.AddWithValue("@HID", HID);
                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }
        public DataTable GetEducationQualifications()
        {

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Education_Qualification_Master";
                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }


        public DataTable GetCaste()
        {

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Caste_Master";
                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }


        public DataTable GetBanks()
        {

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Banks_Master";
                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }


        public DataTable GetSubcastes(string castId)
        {

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_subcaste_Master";
                cmd.Parameters.AddWithValue("@casteid", castId);
                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }
        public DataTable GetFamilyMember(string HHSID)
        {

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_HHSFamilyMemberDetails";
                cmd.Parameters.AddWithValue("@HHSID", HHSID);
                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }

        public DataTable Get_Familydetails(string RowId)
        {

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Ses_HouseHoldfamilymemberdetails"; //Get_Ses_HouseHoldfamilymemberdetails
                cmd.Parameters.AddWithValue("@SurveyID", RowId);//      Get_Ses_HouseHoldfamilymemberdetails '775'   @SurveyID 
                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }
        public DataTable GetSesSurveyUnavailableData(string RowId)
        { 

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Ses_Survey_UnavailableData_Get";
                cmd.Parameters.AddWithValue("@Rowid", RowId);
                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }

        public DataTable Get_Petition_Familydetails(string RowId)
        {

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Petition_familymember_data";
                cmd.Parameters.AddWithValue("@RowId", RowId);//      Get_Ses_HouseHoldfamilymemberdetails '775'   @SurveyID 
                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }





        #endregion

        public DataTable FamilyDetails_Insert(DataTable dtfamily, string createdby)
        {
            //            create Procedure Insert_Ses_SurveyData_Family
            //(
            //@Ses_SurveyData_Family as Ses_SurveyData_Family_Type Readonly
            //, @CreatedBy varchar(50)
            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Insert_Ses_SurveyData_Family";
                cmd.Parameters.AddWithValue("@Ses_SurveyData_Family", dtfamily);
                cmd.Parameters.AddWithValue("@CreatedBy", createdby);
                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }

        #region HouselevelDetails
        public DataTable GetCattleDetails(string rowid, string HHSID)
        {

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {


                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "GET_Ses_Cattle_Details";
                cmd.Parameters.AddWithValue("@Ses_survey_RowID", Convert.ToInt32(rowid));//@Ses_survey_RowID INT   
                cmd.Parameters.AddWithValue("@HHSID", HHSID);
                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }

        public DataTable GetTreesDetails(string rowid)
        {

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "GET_Ses_tree_Details";
                cmd.Parameters.AddWithValue("@Ses_survey_RowID", rowid);//@Ses_survey_RowID INT   
                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }

        public DataTable GetTreesDetails()
        {

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Tree_List_Master";
                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }
        public DataTable GetHouseconstructionType()
        {

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_House_type_Master";
                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }


        public DataTable Get_Headofthefamily(string PDFID, string HHSID)
        {

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "GET_Ses_PDF_Details";
                cmd.Parameters.AddWithValue("@PDFID", PDFID);
                cmd.Parameters.AddWithValue("@HHSID", HHSID);
                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }
        public DataTable GetOptionTypes()
        {

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_OptionTypeMaster";
                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }

        public DataTable GetEntitlement_Master()
        {

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Entitlement_Master";
                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }
        public DataTable GetAnnuityTypeMaster()
        {

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_AnnuityTypesMaster";
                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }

        public DataTable getPdfids(string HHSID)
        {
            //Get_PDFIdsbyHHSID(@HHSID nvarchar(50))
            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_PDFIdsbyHHSID";
                cmd.Parameters.AddWithValue("@HHSID", HHSID);//@Ses_survey_RowID INT   
                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }

        #endregion

        #region SesAdminData

        public DataSet Get_DynamicSesData(string percentagevalue)
        {

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "DynamicUpdateSesData";
                cmd.Parameters.AddWithValue("@percentagevalue", percentagevalue);
                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }
        public DataTable Get_RRComponent()
        {

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_R_R_Component_Table3";
                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }


        public int Insert_FamilyRelation_Ses(DataTable param, string createdBy)
        {

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Insert_Ses_SurveyData_Family_V3";
                cmd.Parameters.AddWithValue("@Ses_SurveyData_Family", param);
                cmd.Parameters.AddWithValue("@CreatedBy", createdBy);
                cmd.Connection = con;
                int res = cmd.ExecuteNonQuery();
                return res;
                // SqlDataAdapter da = new SqlDataAdapter(cmd);
                //da.Fill(dthistory);
                //return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }


        public int Insert_RRComponent(RRTable3_Params obj)
        {

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Insert_R_R_Project_Component_Table3";
                cmd.Parameters.AddWithValue("@RRComponentID", obj.RRComponentID);
                cmd.Parameters.AddWithValue("@RRcomponentDes", obj.RRcomponentDes);
                cmd.Parameters.AddWithValue("@Area", obj.Area);
                cmd.Parameters.AddWithValue("@CreatedBy", DBNull.Value);
                cmd.Connection = con;
                int res = cmd.ExecuteNonQuery();
                return res;
                // SqlDataAdapter da = new SqlDataAdapter(cmd);
                //da.Fill(dthistory);
                //return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }
        public int Insert_Remarks(Remarks_Params obj)
        {

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Insert_Remarks";
                cmd.Parameters.AddWithValue("@Remarks", obj.Remarks);
                cmd.Parameters.AddWithValue("@OfficerName", obj.OfficerName);
                cmd.Parameters.AddWithValue("@OfficerDesignation", obj.OfficerDesignation);
                cmd.Parameters.AddWithValue("@CreatedDate", "");
                cmd.Parameters.AddWithValue("@CreatedBy", obj.CreatedBy);
                cmd.Connection = con;
                int res = cmd.ExecuteNonQuery();
                return res;
                //SqlDataAdapter da = new SqlDataAdapter(cmd);
                //da.Fill(dthistory);
                //return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }
        public DataTable Get_Remarks()
        {

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Remarks";
                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }
        public DataTable Insert_ColonyDetails(ColonyParams obj)
        {

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Insert_Colony_details";
                //  RowID	ColonyID	ColonyName	DistrictID	MandalID	VillageID	ColonyExtent
                //Latitude	Longitude	NoofPlotsintheColony	ExecutingAgency	EstimatedBenCount	
                //@layoutmap nvarchar(max),@dpr nvarchar(max)
                // CreatedBy	CreatedDate	Is_Active	UpdatedBy	UpdatedDate  
                cmd.Parameters.AddWithValue("@ColonyID", obj.ColonyId);
                cmd.Parameters.AddWithValue("@colonyName", obj.ColonyName);
                //cmd.Parameters.AddWithValue("@estimatedbenefcount", obj.Estimatedbenf);
                cmd.Parameters.AddWithValue("@DistrictID", obj.DistrictID);
                cmd.Parameters.AddWithValue("@MandalID", obj.MandalID);
                cmd.Parameters.AddWithValue("@VillageID", obj.VillageID);
                cmd.Parameters.AddWithValue("@ColonyExtent", obj.ColonyExtent);
                cmd.Parameters.AddWithValue("@Latitude", obj.Latitude);
                cmd.Parameters.AddWithValue("@Longitude", obj.Longitude);
                cmd.Parameters.AddWithValue("@NoofPlotsintheColony", obj.NoofPlotsintheColony);
                cmd.Parameters.AddWithValue("@ExecutingAgency", obj.ExecutingAgency);
                cmd.Parameters.AddWithValue("@layoutmap", obj.layoutmap);
                cmd.Parameters.AddWithValue("@dpr", obj.dpr);
                cmd.Parameters.AddWithValue("@createdby", obj.CreatedBy);
                //cmd.Parameters.AddWithValue("@Cost", obj.Cost);
                //cmd.Parameters.AddWithValue("@Remarks", obj.Remarks); //Cost Remarks

                cmd.Connection = con;
                //int res = cmd.ExecuteNonQuery();
                //return res;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }
        public DataTable InsertCostEstimatesT3T4(costparams objparams)
        {

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {
                //@ColonyId varchar(100),
                //@type Colony_CostEstimatesT3T4_Type Readonly,
                //@CreatedBy varchar(50)
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Colony_CostEstimatesT3T4_Insert";
                cmd.Parameters.AddWithValue("@ColonyId", objparams.ColID);
                cmd.Parameters.AddWithValue("@type", objparams.Colony_CostEstimatesT3T4_Type);//@type
                cmd.Parameters.AddWithValue("@CreatedBy", objparams.CreatedBy);
                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }

        //GetAmenitiesbycolonyid
        public DataTable Get_Amenities(string ColonyId)
        {

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "GetAmenitiesByColonyID";
                cmd.Parameters.AddWithValue("@ColonyId", ColonyId);
                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }
        public DataTable Get_Seqnum(string tablename)
        {

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "GET_SEQUENCE_NUMBER";
                cmd.Parameters.AddWithValue("@TABLE_NAME", tablename);
                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }
        //Get_Colonies
        public DataTable Get_Colonies()
        {

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Colonies";

                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }
        public DataTable Get_ColonyDetails(string CreatedBy)
        {

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_UserWiseColonyDetails";
                cmd.Parameters.AddWithValue("@CreatedBy", CreatedBy);
                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }

       
        public DataTable Get_ColonyAminities(string ColnyId)
        {

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Colony_CostEstimatesT3T4_Get";
                cmd.Parameters.AddWithValue("@ColonyID", ColnyId);
                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }
        public DataTable Delete_ColonyDetails(string ColonyID, string UserID)
        {

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Inactive_Ses_colony";
                cmd.Parameters.AddWithValue("@ColonyID", ColonyID);
                cmd.Parameters.AddWithValue("@UserID", UserID);
                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
                //SqlDataAdapter da = new SqlDataAdapter(cmd);
                //da.Fill(dthistory);
                //return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }


        public int Delete_ColonyAminities(string ColonyID)
        {

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Colony_CostEstimatesT3T4_Delete";
                cmd.Parameters.AddWithValue("@ColonyID", ColonyID);
                //cmd.Parameters.AddWithValue("@UserID", UserID);
                cmd.Connection = con;
                int res = cmd.ExecuteNonQuery();
                return res;
                //SqlDataAdapter da = new SqlDataAdapter(cmd);
                //da.Fill(dthistory);
                //return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }
        public DataTable Get_HHSWiseData(string HouseId, string HabitationID)
        {

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_HHSWiseData";
                cmd.Parameters.AddWithValue("@HHSID", HouseId); //@LoginUserHabitationID
                cmd.Parameters.AddWithValue("@LoginUserHabitationID", HabitationID);
                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }

        public DataTable Get_PDFfamilies(string HouseId, string Flag)
        {

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 700;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_SES_PDF_Data";
                cmd.Parameters.AddWithValue("@HHSID", HouseId);
                cmd.Parameters.AddWithValue("@Flag", Flag);
                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }

        public DataTable Get_PDFDDData(string HouseId)
        {

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_SES_PDFDetails";
                cmd.Parameters.AddWithValue("@HSSID", HouseId);// @HSSID nvarchar(140)  
                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }
        public DataTable Get_PDFWisefamilydetails(string PDFID)
        {

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {
                //Get_PdfFamilydetailsbyPDFIF(@PDFID Nvarchar(50)) Get_PdfFamilydetailsbyPDFID(@PDFID 
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 600;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_PdfFamilydetailsbyPDFID";
                cmd.Parameters.AddWithValue("@PDFID", PDFID);
                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }
        public DataTable Get_ClusterNames(string hhsid)
        {

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {
                //Get_PdfFamilydetailsbyPDFIF(@PDFID Nvarchar(50)) Get_PdfFamilydetailsbyPDFID(@PDFID 
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 600;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Habitation_Wise_Clusters";
                cmd.Parameters.AddWithValue("@HabitationID", hhsid);
                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }

        public DataTable Get_HHS_FamilyWise(string HouseId, string RowID)
        {

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_HHS_FamilyWise_Occupations";
                cmd.Parameters.AddWithValue("@HSSID", HouseId);// @HSSID nvarchar(140)  
                cmd.Parameters.AddWithValue("@ROWID", RowID);
                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }
        //Get_Award_districts
        public DataTable Get_Award_districts()
        {

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {
                
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Award_districts";               
                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }

        public DataTable Get_DistrictMaster()
        {

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {
                //Get_PdfFamilydetailsbyPDFIF(@PDFID Nvarchar(50)) Get_PdfFamilydetailsbyPDFID(@PDFID 
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_DistrictsMaster";
                //cmd.Parameters.AddWithValue("@PDFID", PDFID);
                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }
        public DataTable Get_DistrictMaster_PA()
        {

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Districts_PA";
                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }
        //Get_Award_Mandals
        public DataTable Get_Award_Mandals(string DistrictID)
        {

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {
               
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Award_Mandals";
                cmd.Parameters.AddWithValue("@did", DistrictID);
                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }

        public DataTable Get_MandalMaster(string DistrictID)
        {

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {
                //Get_PdfFamilydetailsbyPDFIF(@PDFID Nvarchar(50)) Get_PdfFamilydetailsbyPDFID(@PDFID 
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_MandalsMaster";
                cmd.Parameters.AddWithValue("@DistrictID", DistrictID);
                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }

        public DataTable Get_MandalMaster_PA(int DistrictID)
        {

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Mandals_PA";
                cmd.Parameters.AddWithValue("@did", DistrictID);
                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }

        //

        public DataTable Get_MandalAnnx1(string DistrictID)
        {

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {

                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_MandalAnnx1";
                cmd.Parameters.AddWithValue("@did", DistrictID);
                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }

        public DataTable Get_DistrictAnnx1()
        {

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {

                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Districts";

                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }
        public DataTable f(string DistrictID)
        {

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {

                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Mandals";
                cmd.Parameters.AddWithValue("@DID", DistrictID);
                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }

        public DataTable Get_Habitation(string DistrictID, string MandalID)
        {

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {
                //Get_PdfFamilydetailsbyPDFIF(@PDFID Nvarchar(50)) Get_PdfFamilydetailsbyPDFID(@PDFID 
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_habitationsMaster";
                cmd.Parameters.AddWithValue("@DID", DistrictID);
                cmd.Parameters.AddWithValue("@MID", MandalID);
                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }

        public DataTable Get_HabitationMaster(string DistrictID, string MandalID)
        {

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {
                //Get_PdfFamilydetailsbyPDFIF(@PDFID Nvarchar(50)) Get_PdfFamilydetailsbyPDFID(@PDFID 
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "GET_HabitationNameDetails";
                cmd.Parameters.AddWithValue("@DistrictID", DistrictID);
                cmd.Parameters.AddWithValue("@MandalID", MandalID);
                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }
        //Get_PROJECTDETAILS
        public DataTable Get_PROJECTDETAILS(string DistrictID, string MandalID)
        {

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_BrownData_ProjectNames";
                cmd.Parameters.AddWithValue("@did", DistrictID);
                cmd.Parameters.AddWithValue("@mid", MandalID);
                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }
        //Get_Award_Villages

        public DataTable Get_Award_Villages(string DistrictID, string MandalID)
        {

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {
                
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Award_Villages";
                cmd.Parameters.AddWithValue("@did", DistrictID);
                cmd.Parameters.AddWithValue("@mid", MandalID);
                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }

        public DataTable Get_HabitationMasterBrowndata(string DistrictID, string MandalID,string ProjectID)
        {

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {
                //Get_PdfFamilydetailsbyPDFIF(@PDFID Nvarchar(50)) Get_PdfFamilydetailsbyPDFID(@PDFID 
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_BrownData_Habitations";
                cmd.Parameters.AddWithValue("@DistrictID", DistrictID);
                cmd.Parameters.AddWithValue("@MandalID", MandalID);
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }
        public DataTable Get_VillageMaster(string DistrictID, string MandalID)
        {

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {               
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_VillageMaster";
                cmd.Parameters.AddWithValue("@DistrictID", DistrictID);
                cmd.Parameters.AddWithValue("@MandalID", MandalID);
                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }
        public DataTable Get_Get_HabitatsDetails(string DistrictID, string MandalID)
        {

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {
                //Get_PdfFamilydetailsbyPDFIF(@PDFID Nvarchar(50)) Get_PdfFamilydetailsbyPDFID(@PDFID 
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Habitats";
                cmd.Parameters.AddWithValue("@DID", DistrictID);
                cmd.Parameters.AddWithValue("@MID", MandalID);
                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }
        public DataTable Update_RRO_PDF_Family_Status(string HHSID, string PDFID, string Flag, string Remarks, string Createdby)
        {

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {

                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Update_RRO_PDF_Family_Status";
                cmd.Parameters.AddWithValue("@HHSID", HHSID);
                cmd.Parameters.AddWithValue("@PDFID", PDFID);
                cmd.Parameters.AddWithValue("@Flag", Flag);
                cmd.Parameters.AddWithValue("@Remarks", Remarks);//@Createdby
                cmd.Parameters.AddWithValue("@Createdby", Createdby);
                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }
        public DataTable Update_MRO_PDF_Family_Status(string HHSID, string PDFID, string Flag, string Remarks, string familymemberid, string CreatedBy)
        {

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {

                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Update_MRO_PDF_Family_Status";
                cmd.Parameters.AddWithValue("@HHSID", HHSID);
                cmd.Parameters.AddWithValue("@PDFID", PDFID);
                cmd.Parameters.AddWithValue("@Flag", Flag);
                cmd.Parameters.AddWithValue("@Remarks", Remarks); //@CreatedBy @familyMemberID
                cmd.Parameters.AddWithValue("@familyMemberID", familymemberid);
                cmd.Parameters.AddWithValue("@CreatedBy", CreatedBy);
                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }

        public DataTable Update_MRO_PDF_Family_Relations(string HHSID, string PDFID, string RowID, string RelationID)
        {

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {

                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Update_MRO_PDF_Family_Relations";
                //@HHSID nvarchar(50), @PDFID nvarchar(50), @RowID nvarchar(50), @RelationID
                cmd.Parameters.AddWithValue("@HHSID", HHSID);
                cmd.Parameters.AddWithValue("@PDFID", PDFID);
                cmd.Parameters.AddWithValue("@RowID", RowID);
                cmd.Parameters.AddWithValue("@RelationID", RelationID);
                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }
        //string District
        public DataTable Insert_Land_requirement(string District, string Mandal, string Habitation, string Housing, string RBSA, string Land, string createdby)
        {
            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {
                // DID ,@MID ,@HID ,@AreaRequired_Housing ,@AreaRequired_RBSA ,@AreaRequired_Land ,  @Createdby
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Insert_LandRequirementforRR_Table4";
                cmd.Parameters.AddWithValue("@DID", District);
                cmd.Parameters.AddWithValue("@MID", Mandal);
                cmd.Parameters.AddWithValue("@HID", Habitation);
                cmd.Parameters.AddWithValue("@AreaRequired_Housing", Housing);
                cmd.Parameters.AddWithValue("@AreaRequired_RBSA", RBSA);
                cmd.Parameters.AddWithValue("@AreaRequired_Land", Land);
                cmd.Parameters.AddWithValue("@Createdby", createdby);
                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }
        }


        public DataTable InsertDetails(Saveparams objparams, string filepath = "", string remarks = "")
        {

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "HHSFamilyPAFPDFConformation";
                cmd.Parameters.AddWithValue("@flag", objparams.flag);
                cmd.Parameters.AddWithValue("@HHSID", objparams.HHSID);
                cmd.Parameters.AddWithValue("@Type", objparams.SES_PDFDetails_Type);
                cmd.Parameters.AddWithValue("@CreatedBy", objparams.CreatedBy);
                cmd.Parameters.AddWithValue("@PS_Remarks", remarks);
                cmd.Parameters.AddWithValue("@PS_DocumentPath", filepath);
                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }

        public DataTable Get_SesPdfdetails(string HSSID)
        {

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_SES_PDFDetails";
                cmd.Parameters.AddWithValue("@HSSID", HSSID);
                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }
        #endregion

        public DataTable Get_LandRequirementForRR_table4()
        {

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_LandRequirementforRR_Table4";
                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }
        public DataTable SesSurveyDetails_Insert(SesSurveyDetails_Params obj)
        {
            //  int res=0 ;
            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Insert_ses_surveyData";
                cmd.Parameters.AddWithValue("@MANDAL_NAME", DBNull.Value);
                cmd.Parameters.AddWithValue("@SACHIVALAYAM_NAME", DBNull.Value);
                cmd.Parameters.AddWithValue("@SACHIVALAYAM_CODE", DBNull.Value);
                cmd.Parameters.AddWithValue("@HABITATION_NAME", DBNull.Value);
                cmd.Parameters.AddWithValue("@HOUSEHOLD_ID", DBNull.Value);
                cmd.Parameters.AddWithValue("@Name", obj.Name);
                cmd.Parameters.AddWithValue("@DATE_OF_BIRTH", obj.DATE_OF_BIRTH);
                cmd.Parameters.AddWithValue("@GENDER", obj.GENDER);
                cmd.Parameters.AddWithValue("@CASTEID", obj.CASTE);
                cmd.Parameters.AddWithValue("@SUB_CASTEID", obj.SUB_CASTE);
                cmd.Parameters.AddWithValue("@AADHAR", obj.AADHAR);
                cmd.Parameters.AddWithValue("@RATION_CARD", obj.Ration_Card);
                cmd.Parameters.AddWithValue("@OCCUPATIONID", obj.OCCUPATION);
                cmd.Parameters.AddWithValue("@IS_DISABLED_PERSON", obj.Is_Disabled_Person);
                cmd.Parameters.AddWithValue("@RELATIONID", obj.RELATION);
                cmd.Parameters.AddWithValue("@EDUCATION_QUALIFICATIONID", obj.EDUCATION_QUALIFICATION);
                cmd.Parameters.AddWithValue("@PHONE_NUMBER", obj.PHONE_NUMBER);
                cmd.Parameters.AddWithValue("@IS_BANK_DETAILS_AVAILABLE", obj.IS_BANK_DETAILS_AVAILABLE);
                //IS_BANK_DETAILS_AVAILABLE
                cmd.Parameters.AddWithValue("@NAME_OF_BANK", obj.NAME_OF_BANK);
                cmd.Parameters.AddWithValue("@NAME_OF_BANK_BRANCH", obj.NAME_OF_BANK_BRANCH);
                cmd.Parameters.AddWithValue("@BANK_ACCOUNT", obj.BANK_ACCOUNT);
                cmd.Parameters.AddWithValue("@IFSC", obj.IFSC);
                cmd.Parameters.AddWithValue("@FATHER_NAME", obj.FATHER_NAME);
                cmd.Parameters.AddWithValue("@MOTHER_NAME", obj.MOTHER_NAME);
                cmd.Parameters.AddWithValue("@MARRIED_STATUS", obj.MARRIED_STATUS);
                cmd.Parameters.AddWithValue("@IS_MARRIAGE_CERT_AVAILABLE", obj.IS_MARRIAGE_CERT_AVAILABLE);
                //IS_MARRIAGE_CERT_AVAILABLE21
                cmd.Parameters.AddWithValue("@FAMILY_REMARKS", DBNull.Value);
                cmd.Parameters.AddWithValue("@SKILLS_REQUIRED", DBNull.Value);
                cmd.Parameters.AddWithValue("@SKILLS_KNOWN", DBNull.Value);
                cmd.Parameters.AddWithValue("@TRIBAL_TYPE", DBNull.Value);
                cmd.Parameters.AddWithValue("@TRIBAL_OPTION", DBNull.Value);
                cmd.Parameters.AddWithValue("@PREFERTO_MANDAL", DBNull.Value);
                cmd.Parameters.AddWithValue("@PREFERTO_HABITATIONS", DBNull.Value);
                cmd.Parameters.AddWithValue("@PREFERTO_COLONY", DBNull.Value);
                cmd.Parameters.AddWithValue("@PANCHAYAT_REMARKS", DBNull.Value);
                cmd.Parameters.AddWithValue("@PANCHAYAT_DR_NO", obj.panchayat_dr_no);
                cmd.Parameters.AddWithValue("@HOUSE_TAX_ASSESSMENT_NO", obj.house_tax_assessment_no);
                cmd.Parameters.AddWithValue("@ELECTRICITY_CONSUMER_NO", obj.electricity_consumer_no);
                cmd.Parameters.AddWithValue("@HOUSE_CONDITION", obj.house_condition);
                cmd.Parameters.AddWithValue("@CATTLSEHED", obj.cattleshed);
                cmd.Parameters.AddWithValue("@ANNUAL_INCOME_FAMILY", obj.annual_income_family);
                cmd.Parameters.AddWithValue("@CATTLE_LIST_ARRY", DBNull.Value);
                cmd.Parameters.AddWithValue("@KITCHEN_FILE", DBNull.Value);
                cmd.Parameters.AddWithValue("@TOILETS_FILE", DBNull.Value);
                cmd.Parameters.AddWithValue("@TREES_FILE", DBNull.Value);
                cmd.Parameters.AddWithValue("@HOUSE_FILE", DBNull.Value);
                cmd.Parameters.AddWithValue("@PETTY_KIRANA_FILE", DBNull.Value);
                cmd.Parameters.AddWithValue("@CATTLESHED_FILE", DBNull.Value);
                cmd.Parameters.AddWithValue("@ANYOTHER_ASSETS_FILE", DBNull.Value);
                cmd.Parameters.AddWithValue("@HOUSE_TAX_ASSESSMENT_NOFILE", DBNull.Value);
                cmd.Parameters.AddWithValue("@ELECTRICITY_CONSUMER_NOFILE", DBNull.Value);
                cmd.Parameters.AddWithValue("@HOUSE_TAX_ASSESSMENT_NOSTATUS2", DBNull.Value);
                cmd.Parameters.AddWithValue("@HOUSE_TAX_ASSESSMENT_NOSTATUS3", DBNull.Value);
                cmd.Parameters.AddWithValue("@HOUSE_TAX_ASSESSMENT_NOSTATUS4", DBNull.Value);
                cmd.Parameters.AddWithValue("@AADHAR_IMAGE", DBNull.Value);
                cmd.Parameters.AddWithValue("@MARRIAGE_CERTIFICATEIMG", DBNull.Value);
                cmd.Parameters.AddWithValue("@PASSPORT_FILE", DBNull.Value);
                cmd.Parameters.AddWithValue("@VOTERID_FILE", DBNull.Value);
                cmd.Parameters.AddWithValue("@DRIVINGLICENCE_FILE", DBNull.Value);
                cmd.Parameters.AddWithValue("@SCHOOL_TC_FILE", DBNull.Value);
                cmd.Parameters.AddWithValue("@SCHOOL_MARKLIST", DBNull.Value);
                cmd.Parameters.AddWithValue("@PERSON_DESIBLITY_FILE", DBNull.Value);
                cmd.Parameters.AddWithValue("@PANCARD_FILE", DBNull.Value);
                cmd.Parameters.AddWithValue("@CASTE_CERTIFICATE", DBNull.Value);
                cmd.Parameters.AddWithValue("@RATION_CARD_FILE", DBNull.Value);
                cmd.Parameters.AddWithValue("@DIVORCE_CERTIFICATE", DBNull.Value);
                cmd.Parameters.AddWithValue("@BANK_DETAILS_FILE", DBNull.Value);
                cmd.Parameters.AddWithValue("@OTHER_STUDY_CERTIFICATE_FILE", DBNull.Value);
                cmd.Parameters.AddWithValue("@DEATH_CERTIFICATE", DBNull.Value);
                cmd.Parameters.AddWithValue("@BACK_RATION_CARD_FILE", DBNull.Value);
                cmd.Parameters.AddWithValue("@CREATED_DATE", DBNull.Value);
                cmd.Parameters.AddWithValue("@CREATED_BY", DBNull.Value);
                cmd.Parameters.AddWithValue("@UPDATED_DATE", DBNull.Value);
                cmd.Parameters.AddWithValue("@UPDATED_BY", DBNull.Value);
                cmd.Parameters.AddWithValue("@ISACTIVE", DBNull.Value);
                cmd.Parameters.AddWithValue("@IS_PDF_PAF", DBNull.Value);
                cmd.Parameters.AddWithValue("@IS_PS_CONFIRM", DBNull.Value);
                cmd.Parameters.AddWithValue("@PS_CONFIRMED_DATE", DBNull.Value);
                cmd.Parameters.AddWithValue("@PS_USER_ID", DBNull.Value);
                cmd.Parameters.AddWithValue("@IS_MRO_CONFIRM", DBNull.Value);
                cmd.Parameters.AddWithValue("@MRO_CONFIRMED_DATE", DBNull.Value);
                cmd.Parameters.AddWithValue("@MRO_USERID", DBNull.Value);
                cmd.Parameters.AddWithValue("@IS_RRO_CONFIRM", DBNull.Value);
                cmd.Parameters.AddWithValue("@RRO_CONFIRMED_DATE", DBNull.Value);
                cmd.Parameters.AddWithValue("@RRO_USER_ID", DBNull.Value);
                cmd.Parameters.AddWithValue("@IS_VOTERCARD_AVAILABLE", obj.Is_VoterCardAvailable);
                cmd.Parameters.AddWithValue("@IS_DRIVING_LICENSE_AVAILABLE", obj.Is_Driving_license_Available);
                cmd.Parameters.AddWithValue("@IS_SCHOOL_TC_AVAILABLE", obj.Is_School_TC_Available);
                cmd.Parameters.AddWithValue("@IS_ANYOTHER_STUDYCERTIFICATE_AVAILABLE", obj.IsAnyOther_StudyCertificate_Available);
                cmd.Parameters.AddWithValue("@IS_MARKS_LIST_AVAILABLE", obj.Is_Marks_list_Available);
                cmd.Parameters.AddWithValue("@IS_PAN_AVAILABLE", obj.Is_Pan_Available);
                cmd.Parameters.AddWithValue("@IS_PASSPORT_AVAILABLE", obj.Is_Passport_Available);
                cmd.Parameters.AddWithValue("@IS_PRETTY_KIRANA_SHOP_AVAILABLE", obj.Is_Pretty_Kirana_Shop_Available);
                cmd.Parameters.AddWithValue("@IS_TOILET_AVAILABLE", obj.Is_Toilet_Available);
                cmd.Parameters.AddWithValue("@IS_KITCHEN_AVAILABLE", obj.Is_Kitchen_Available);
                cmd.Parameters.AddWithValue("@IS_TREES_AVAILABLE", obj.Is_Trees_Available);
                cmd.Parameters.AddWithValue("@ANY_OTHER_ASSETS", obj.Any_Other_Assets);
                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                // res = cmd.ExecuteNonQuery();

                return dthistory;
            }

            catch (SqlException sqx)
            {
                throw sqx;
                //sqx.Message.ToString();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }
            //   return res;

        }

        public int Insert_OldAminities(ParamsOLD objparams)
        {

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {

                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Insert_OldAminitiesSave";  //@Component_Name,@Description,@Area,@Cost,@Remarks
                cmd.Parameters.AddWithValue("@Component_Name", objparams.ComponentName);
                cmd.Parameters.AddWithValue("@Description", objparams.Description);
                cmd.Parameters.AddWithValue("@Area", objparams.Area);
                cmd.Parameters.AddWithValue("@Cost", objparams.Cost);
                cmd.Parameters.AddWithValue("@Remarks", objparams.Remarks);
                cmd.Connection = con;
                //SqlDataAdapter da = new SqlDataAdapter(cmd);
                //da.Fill(dthistory);
                //return dthistory;
                int res = cmd.ExecuteNonQuery();
                return res;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }

        public int Get_HHS_TimeSpend_Details(string userID, string hhsID)
        {
            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_HHS_TimeSpend_Details";
                cmd.Parameters.AddWithValue("@userID", userID);
                cmd.Parameters.AddWithValue("@HHSID", hhsID);
                cmd.Connection = con;
                int result = (int)cmd.ExecuteScalar();
                return result;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }


        public DataTable Insertlayoutmap(string cname, string distid, string mandalid, string habtid, string filepath, string userid)
        {

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {
                //@RowID int,
                //@HHSID varchar(100),
                //@Remarks varchar(max)
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Insert_Habitations_Layoutmaps";
                cmd.Parameters.AddWithValue("@Colonyname", cname);
                cmd.Parameters.AddWithValue("@distid", distid);
                cmd.Parameters.AddWithValue("@mandal", mandalid);
                cmd.Parameters.AddWithValue("@habitationid", habtid);
                cmd.Parameters.AddWithValue("@layoutfilepath", filepath);
                cmd.Parameters.AddWithValue("@createdby", userid);
                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }



        #region "Insert - Fahad"

        public DataTable InsertData(AadharDetailsModel obj)
        {
            //  int res=0 ;
            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();

            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Insert_AadhaarWise_GSWS_Data";

                cmd.Parameters.AddWithValue("@CITIZEN_NAME", obj.CITIZEN_NAME);
                cmd.Parameters.AddWithValue("@LGD_DIST_CODE", obj.LGD_DIST_CODE);
                cmd.Parameters.AddWithValue("@DISTRICT_NAME", obj.DISTRICT_NAME);
                cmd.Parameters.AddWithValue("@ASSEMBLY_NAME", obj.ASSEMBLYNAME);
                cmd.Parameters.AddWithValue("@LGD_MANDAL_CODE", obj.LGD_MANDAL_CODE);
                cmd.Parameters.AddWithValue("@MANDAL_NAME", obj.MANDAL_NAME);
                cmd.Parameters.AddWithValue("@SECRETARIAT_CODE", obj.SECRETARIAT_CODE);
                cmd.Parameters.AddWithValue("@SECRETARIAT_NAME", obj.SECRETARIAT_NAME);
                cmd.Parameters.AddWithValue("@CLUSTER_CODE", obj.CLUSTERCODE);
                cmd.Parameters.AddWithValue("@GENDER", obj.GENDER);
                cmd.Parameters.AddWithValue("@DOB", obj.DOB);
                cmd.Parameters.AddWithValue("@HHID", obj.HHID);
                cmd.Parameters.AddWithValue("@CITIZEN_UID", obj.CITIZENUID);
                cmd.Parameters.AddWithValue("@RESIDENT_ID", obj.RESIDENT_ID);
                cmd.Parameters.AddWithValue("@MOBILE_NUMBER", obj.MOBILE_NUMBER);
                cmd.Parameters.AddWithValue("@CASTE", obj.CASTE);
                cmd.Parameters.AddWithValue("@SUBCASTE", obj.SUBCASTE);
                cmd.Parameters.AddWithValue("@QUALIFICATION", obj.QUALIFICATION);
                cmd.Parameters.AddWithValue("@OCCUPATION", obj.OCCUPATION);
                cmd.Parameters.AddWithValue("@GAS_CONNECTION", obj.GASCONNECTION);
                cmd.Parameters.AddWithValue("@RELIGION", obj.RELIGION);
                cmd.Parameters.AddWithValue("@WATER_RESOURCE", obj.WATERRESOURCE);
                cmd.Parameters.AddWithValue("@HOUSETYPE", obj.HOUSETYPE);
                cmd.Parameters.AddWithValue("@MARITAL_STATUS", obj.MARITALSTATUS);
                cmd.Parameters.AddWithValue("@DEFECATION_STATUS", obj.DEFECATIONSTATUS);
                cmd.Parameters.AddWithValue("@POULTRY_STATUS", obj.POULTRYSTATUS);
                cmd.Parameters.AddWithValue("@OCCUPATION_SECTOR", obj.OCCUPATIONSECTOR);
                cmd.Parameters.AddWithValue("@RICE_CARD", obj.RICECARD);
                cmd.Parameters.AddWithValue("@PANCHAYAT_CODE", obj.PANCHAYAT_CODE);
                cmd.Parameters.AddWithValue("@PANCHAYAT_NAME", obj.PANCHAYAT_NAME);
                cmd.Parameters.AddWithValue("@HABITATION_NAME", obj.HABITATION_NAME);
                cmd.Parameters.AddWithValue("@WARD_NUMBER", obj.WARDNUMBER);
                cmd.Parameters.AddWithValue("@MAUD_SQFT", obj.MAUD_SQFT);
                cmd.Parameters.AddWithValue("@DRYLAND", obj.DRYLAND);
                cmd.Parameters.AddWithValue("@WETLAND", obj.WETLAND);
                cmd.Parameters.AddWithValue("@BOTHLAND", obj.BOTHLAND);
                cmd.Parameters.AddWithValue("@RTA", obj.RTA);
                cmd.Parameters.AddWithValue("@GOVT_EMP", obj.GOVTEMP);
                cmd.Parameters.AddWithValue("@GST", obj.GST);
                cmd.Parameters.AddWithValue("@ENERGY", obj.ENERGY);
                cmd.Parameters.AddWithValue("@INCOMETAX", obj.INCOMETAX);
                if(obj.HUSBAND_FATHERNAME == null)
                {
                    cmd.Parameters.AddWithValue("@HUSBAND_FATHERNAME", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@HUSBAND_FATHERNAME", obj.HUSBAND_FATHERNAME);
                }

                if (obj.ADDRESS == null)
                {
                    cmd.Parameters.AddWithValue("@ADDRESS", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@ADDRESS", obj.ADDRESS);
                }
                if (obj.PIN_CODE == null)
                {
                    cmd.Parameters.AddWithValue("@PINCODE", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@PINCODE", obj.PIN_CODE);
                }
                if (obj.FAMILY_INCOME == null)
                {
                    cmd.Parameters.AddWithValue("@FAMILY_INCOME", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@FAMILY_INCOME", obj.FAMILY_INCOME);
                }
                if (obj.VILLAGE == null)
                {
                    cmd.Parameters.AddWithValue("@VILLAGE", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@VILLAGE", obj.VILLAGE);
                }
                if (obj.ASSEMBLY_CODE == null)
                {
                    cmd.Parameters.AddWithValue("@ASSEMBLY_CODE", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@ASSEMBLY_CODE", obj.ASSEMBLY_CODE);
                }
                if (obj.STREET_NAME == null)
                {
                    cmd.Parameters.AddWithValue("@STREET_NAME", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@STREET_NAME", obj.STREET_NAME);
                }
                if (obj.HOF_STATUS == null)
                {
                    cmd.Parameters.AddWithValue("@HOF_STATUS", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@HOF_STATUS", obj.HOF_STATUS);
                }
                cmd.Parameters.AddWithValue("@RELATIONSHIP", obj.RELATIONSHIP);
                cmd.Parameters.AddWithValue("@IS_LIVING_WITH_FAMILY", obj.IS_LIVING_WITH_FAMILY);
                cmd.Parameters.AddWithValue("@CREATED_BY", obj.CREATED_BY);
                cmd.Parameters.AddWithValue("@SES_CLUSTER_ID", obj.SES_CLUSTER_ID);
                cmd.Parameters.AddWithValue("@SES_HABITATION_NAME", obj.SES_HABITATION_NAME);

                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);

                return dthistory;
            }

            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }
        }


        public DataTable InsertDataSubtables(string householdid)
        {
            //  int res=0 ;
            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();

            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Insert_GSWS_APIData_Into_SES_SurveyData";
                cmd.Parameters.AddWithValue("@HHS_ID", householdid);
              
                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);

                return dthistory;
            }

            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }
        }

        public DataTable Get_HHSWiseData_SES(string HHSID)
        {

            SqlConnection con = Connections2.GetConnection();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (!con.Database.Equals("APRR_Packages"))
            {
                con.ChangeDatabase("APRR_Packages");
            }
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_HHSWiseData";
                cmd.Parameters.AddWithValue("@HHSID", HHSID);
                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }

        #endregion

    }


    public class Landrequirement
    {
        public string District { get; set; }
        public string Mandal { get; set; }
        public string Habitation { get; set; }
        public string Component { get; set; }
        public decimal RequiredArea { get; set; }
        public string Created_By { get; set; }
    }
    public class AddHhhsMemberDetails
    {
        public string Rowid { get; set; }
        public string Gender { get; set; }
        public string CasteId { get; set; }
        public string Sub_Casteid { get; set; }
        public string RationCard { get; set; }
        public string OccupationId { get; set; }
        public string Disabled_Person { get; set; }
        public string EQId { get; set; }
        public string Mobileno { get; set; }
        public string BankDetails_Available { get; set; }
        public string BankName { get; set; }
        public string BranchName { get; set; }
        public string BankAccountno { get; set; }
        public string Ifsc { get; set; }
        public string FatherName { get; set; }
        public string MotherName { get; set; }
        public string MarriedStatus { get; set; }
        public string MarriageCertificate { get; set; }
        public string FamilyRemarks { get; set; }
        public string Skills { get; set; }
        public string Panchyat { get; set; }
        public string HNoTax { get; set; }
        public string AssmentNo { get; set; }
        public string EletricityNo { get; set; }
        public string HnoCondition { get; set; }
        public string cattlsehed { get; set; }
        public string FamilyIncome { get; set; }
        public string Kitchen { get; set; }
        public string Toilets { get; set; }
        public string House { get; set; }
        public string Kiranam { get; set; }
        public string Cattleshedfile { get; set; }
        public string Anyotherassetsfile { get; set; }
        public string Housetaxassessment { get; set; }
        public string Electricityconsumernofile { get; set; }
        public string Aadharimage { get; set; }
        public string Marriagecertificateimg { get; set; }
        public string Passportfile { get; set; }
        public string Voteridfile { get; set; }
        public string Drivinglicencefile { get; set; }
        public string Schooltcfile { get; set; }
        public string Schoolmarklist { get; set; }
        public string Persondesiblityfile { get; set; }
        public string Pancardfile { get; set; }
        public string Castecertificate { get; set; }
        public string Rationcardfile { get; set; }
        public string Divorcecertificate { get; set; }
        public string Bankdetailsfile { get; set; }
        public string Otherstudycertificatefile { get; set; }
        public string Deathcertificate { get; set; }
        public string Backrationcardfile { get; set; }
        public string Createdby { get; set; }
        public string Isvotercardavailable { get; set; }
        public string Isdrivinglicenseavailable { get; set; }
        public string Isschooltcavailable { get; set; }
        public string Isanyotherstudycertificateavailable { get; set; }
        public string Ismarkslistavailable { get; set; }
        public string Ispanavailable { get; set; }
        public string Ispassportavailable { get; set; }
        public string Isprettykiranashopavailable { get; set; }
        public string Istoiletavailable { get; set; }
        public string Iskitchenavailable { get; set; }
        public string Anyotherassets { get; set; }
        public string Dateofbirth { get; set; }
        public string Isresidinginthesamedoornumber { get; set; }
        public string ResidinginsameDoornumbersince { get; set; }
        public string OtherResidingAddress { get; set; }
        public string Typesofdisability { get; set; }
        public string Sadaremnumber { get; set; }
        public string Voterid { get; set; }
        public string Drivinglicensenumber { get; set; }
        public string Pannumber { get; set; }
        public string Passportnumber { get; set; }
        public string Ishavingtradeorbusiness { get; set; }
        public string Typeofbusiness { get; set; }
        public string Businessdescription { get; set; }
        public string Isownerortenant { get; set; }
        public string Areaofbusinessroom { get; set; }
        public string Deathstatus { get; set; }
        public string Dateofdeath { get; set; }
        public string Dateofmarriage { get; set; }
        public string Alternativecontactnumber { get; set; }

    }

    public class RRTable3_Params
    {

        public string RRComponentID { get; set; }
        public string RRcomponentDes { get; set; }
        public string Area { get; set; }
        public string CreatedBy { get; set; }
    }

    public class FamilyRelationTable_Params
    {

        public string HHSID { get; set; }
        public string SubFamilyHeadRowID { get; set; }
        public string RelationID { get; set; }
        public string Relationto_SESRowID { get; set; }
    }

    public class Remarks_Params
    {

        public string Remarks { get; set; }
        public string OfficerName { get; set; }
        public string OfficerDesignation { get; set; }
        public string createddate { get; set; }
        public string CreatedBy { get; set; }
    }
    public class ColonyParams
    {

        public string ColonyId { get; set; }
        public string ColonyName { get; set; }
        public string Estimatedbenf { get; set; }
        public string CreatedBy { get; set; }

        public string DistrictID { get; set; }

        public string MandalID { get; set; }
        public string VillageID { get; set; }
        public decimal ColonyExtent { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }
        public int NoofPlotsintheColony { get; set; }
        public string ExecutingAgency { get; set; }

        public string layoutmap { get; set; }
        public string dpr { get; set; }
        //public decimal Cost { get; set; } 
        //public string Remarks { get; set;}



    }

    public class ParamsOLD
    {
        public string ComponentName { get; set; }

        public string Description { get; set; }
        public string Area { get; set; }
        public string Cost { get; set; }
        public string Remarks { get; set; }

    }
    public class costparams
    {
        public string ColID { get; set; }

        public DataTable Colony_CostEstimatesT3T4_Type { get; set; }
        public string CreatedBy { get; set; }
    }
    public class Saveparams
    {
        public string flag { get; set; }
        public string HHSID { get; set; }
        public DataTable SES_PDFDetails_Type { get; set; }
        public string CreatedBy { get; set; }
    }
    public class SesSurveyDetails_Params
    {
        //@MANDAL_NAME,  SACHIVALAYAM_NAME, /@SACHIVALAYAM_CODE, @HABITATION_NAME,  @HOSEHOLD_ID, @Name,//@DATE_OF_BIRTH, //@GENDER,//@CASTE, //@SUB_CASTE,    
        //@AADHAR,//@Ration_Card,//@OCCUPATION,//@Is_Disabled_Person,//@RELATION ,//@EDUCATION_QUALIFICATION ,//@PHONE_NUMBER ,//@NAME_OF_BANK,//@NAME_OF_BANK_BRANCH,    
        //@BANK_ACCOUNT //@IFSC ,//@FATHER_NAME,//@MOTHER_NAME, /@MARRIED_STATUS,/@FAMILY_REMARKS, /@skillsrequired,            
        //@skillsknown, /@tribal_type,@tribal_option,@preferto_mandal, @preferto_habitations, @preferto_colony @panchayat_remarks @panchayat_dr_no @house_tax_assessment_no ,    
        //@electricity_consumer_no @house_condition @cattleshed @annual_income_family @cattle_list_arry @kitchen_file,@toilets_file,  @trees_file,  @house_file,    
        //@petty_kirana_file,@cattleshed_file, @anyotherassets_file,@house_tax_assessment_nofile, @electricity_consumer_nofile,/@house_tax_assessment_nostatus2,    
        //@house_tax_assessment_nostatus3,@house_tax_assessment_nostatus4, @aadharimage,    @marriagecirtificateimg ,@passportfile,@voteridfile ,            
        //@drivinglicencefile, @schooltcfile,@school_marklist, @persondesibilityfile, @pancardfile, @caste_certificate @ration_card_file @divorce_certificate ,    
        //@bank_details_file @other_study_cirtificate_file,@death_certificate, @back_ration_card_file @createddate @createdBY, @Updateddate,UpdatedBY, 
        //@ISACTIVE @IS_pdf_Paf @IS_PS_Confirm @PS_Confirmed_Date,@PS_UserID, @IS_MRO_Confirm ,@MRO_Confirmed_Date, @MRO_UserID , @IS_RRO_Confirm,@RRO_Confirmed_Date ,    
        //@RRO_UserID @Is_VoterCardAvailable @Is_Driving_license_Available @Is_School_TC_Available,@IsAnyOther_StudyCertificate_Available,    
        //@Is_Marks_list_Available ,@Is_Pan_Available @Is_Passport_Available @Is_Pretty_Kirana_Shop_Available@Is_Toilet_Available @Is_Kitchen_Available ,    
        //@Is_Trees_Available  @Any_Other_Assets

        public string MANDAL_NAME { get; set; }
        public string SACHIVALAYAM_NAME { get; set; }
        public string SACHIVALAYAM_CODE { get; set; }
        public string HABITATION_NAME { get; set; }
        public string HOSEHOLD_ID { get; set; }
        public string Name { get; set; }
        public string DATE_OF_BIRTH { get; set; }
        public string GENDER { get; set; }
        public string CASTE { get; set; }
        public string SUB_CASTE { get; set; }
        public string AADHAR { get; set; }
        public string Ration_Card { get; set; }
        public string OCCUPATION { get; set; }
        public string Is_Disabled_Person { get; set; }
        public string RELATION { get; set; }
        public string EDUCATION_QUALIFICATION { get; set; }
        public string PHONE_NUMBER { get; set; }
        public string NAME_OF_BANK { get; set; }
        public string NAME_OF_BANK_BRANCH { get; set; }
        public string BANK_ACCOUNT { get; set; }
        public string IFSC { get; set; }
        public string FATHER_NAME { get; set; }
        public string MOTHER_NAME { get; set; }
        public string MARRIED_STATUS { get; set; }
        public string FAMILY_REMARKS { get; set; }
        public string skillsrequired { get; set; }
        public string skillsknown { get; set; }
        public string tribal_type { get; set; }
        public string tribal_option { get; set; }
        public string preferto_mandal { get; set; }
        public string preferto_habitations { get; set; }
        public string preferto_colony { get; set; }
        public string panchayat_remarks { get; set; }
        public string panchayat_dr_no { get; set; }
        public string house_tax_assessment_no { get; set; }
        public string electricity_consumer_no { get; set; }
        public string house_condition { get; set; }
        public string cattleshed { get; set; }
        public string annual_income_family { get; set; }
        public string cattle_list_arry { get; set; }
        public string kitchen_file { get; set; }
        public string toilets_file { get; set; }
        public string trees_file { get; set; }
        public string house_file { get; set; }
        public string petty_kirana_file { get; set; }
        public string cattleshed_file { get; set; }
        public string anyotherassets_file { get; set; }
        public string house_tax_assessment_nofile { get; set; }
        public string electricity_consumer_nofile { get; set; }
        public string house_tax_assessment_nostatus2 { get; set; }
        public string house_tax_assessment_nostatus3 { get; set; }
        public string house_tax_assessment_nostatus4 { get; set; }
        public string aadharimage { get; set; }
        public string marriagecirtificateimg { get; set; }
        public string passportfile { get; set; }
        public string voteridfile { get; set; }
        public string drivinglicencefile { get; set; }
        public string schooltcfile { get; set; }
        public string school_marklist { get; set; }
        public string persondesibilityfile { get; set; }
        public string pancardfile { get; set; }
        public string caste_certificate { get; set; }
        public string ration_card_file { get; set; }
        public string divorce_certificate { get; set; }
        public string bank_details_file { get; set; }
        public string other_study_cirtificate_file { get; set; }
        public string death_certificate { get; set; }
        public string back_ration_card_file { get; set; }
        public string createddate { get; set; }
        public string createdBY { get; set; }
        public string Updateddate { get; set; }
        public string UpdatedBY { get; set; }
        public string ISACTIVE { get; set; }
        public string IS_pdf_Paf { get; set; }
        public string IS_PS_Confirm { get; set; }
        public string PS_Confirmed_Date { get; set; }
        public string PS_UserID { get; set; }
        public string IS_MRO_Confirm { get; set; }
        public string MRO_Confirmed_Date { get; set; }
        public string MRO_UserID { get; set; }
        public string IS_RRO_Confirm { get; set; }
        public string RRO_Confirmed_Date { get; set; }
        public string RRO_UserID { get; set; }
        public string Is_VoterCardAvailable { get; set; }
        public string Is_Driving_license_Available { get; set; }
        public string Is_School_TC_Available { get; set; }
        public string IsAnyOther_StudyCertificate_Available { get; set; }
        public string Is_Marks_list_Available { get; set; }
        public string Is_Pan_Available { get; set; }
        public string Is_Passport_Available { get; set; }
        public string Is_Pretty_Kirana_Shop_Available { get; set; }
        public string Is_Toilet_Available { get; set; }
        public string Is_Kitchen_Available { get; set; }
        public string Is_Trees_Available { get; set; }
        public string Any_Other_Assets { get; set; }
        public string IS_MARRIAGE_CERT_AVAILABLE { get; set; }
        public string IS_BANK_DETAILS_AVAILABLE { get; set; }
    }


    public class sessurveydetailsparamsList
    {
        public List<sessurveydetailsparams> objsurveyparams { get; set; }
    }

    public class sessurveydetailsparams
    {

        public string ColumnID { get; set; }
        public string Value { get; set; }





    }


    public class sesdetailsUpdateTrackparams
    {

        public string ColumnID { get; set; }



    }

    public class CattleCountParams
    {
        public string CattleID { get; set; }
        public string CattleCount { get; set; }

    }


    public class TreeCountParams
    {
        public string TreeID { get; set; }
        public string TreeCount { get; set; }

    }

    public class sesRROApproveParams
    {
        public string HHSID { get; set; }
        public string PDFID { get; set; }
        public string AccountNo { get; set; }
        public string Bank_Name { get; set; }
        public string BranchName { get; set; }
        public string IFSC_Code { get; set; }
        public string PlotID { get; set; }
        public string ColonyName { get; set; }
        public string East { get; set; }
        public string West { get; set; }
        public string North { get; set; }
        public string South { get; set; }
        public string PaymentOfCattleAndPrettyShops { get; set; }
        public string OneTimeAssistanceAllowance { get; set; }
        public string TransportationAllowance { get; set; }
        public string OneTimeResettlementAllowance { get; set; }
        public string ChoiceOfAnnuity { get; set; }
        public string SpecialProvisionForSCOrST { get; set; }
        public string PaymentToArtisansAndSmallTraders { get; set; }
        public string TotalBenefitAmount { get; set; }
        public string Remarks { get; set; }
        public string CreatedBy { get; set; }
    }

    public class AadharDetailsModel
    {
        public string SES_HABITATION_NAME { get; set; }
        public string SES_CLUSTER_ID { get; set; }
        public string CITIZEN_NAME { get; set; }
        public string LGD_DIST_CODE { get; set; }
        public string DISTRICT_NAME { get; set; }
        public string ASSEMBLYNAME { get; set; }
        public string LGD_MANDAL_CODE { get; set; }
        public string MANDAL_NAME { get; set; }
        public string SECRETARIAT_CODE { get; set; }
        public string SECRETARIAT_NAME { get; set; }
        public string CLUSTERCODE { get; set; }
        public string GENDER { get; set; }
        public string DOB { get; set; }
        public string HHID { get; set; }
        public string CITIZENUID { get; set; }
        public string RESIDENT_ID { get; set; }
        public string MOBILE_NUMBER { get; set; }
        public string CASTE { get; set; }
        public string SUBCASTE { get; set; }
        public string QUALIFICATION { get; set; }
        public string OCCUPATION { get; set; }
        public string GASCONNECTION { get; set; }
        public string RELIGION { get; set; }
        public string WATERRESOURCE { get; set; }
        public string HOUSETYPE { get; set; }
        public string MARITALSTATUS { get; set; }
        public string DEFECATIONSTATUS { get; set; }
        public string POULTRYSTATUS { get; set; }
        public string OCCUPATIONSECTOR { get; set; }
        public string RICECARD { get; set; }
        public string PANCHAYAT_CODE { get; set; }
        public string PANCHAYAT_NAME { get; set; }
        public string HABITATION_NAME { get; set; }
        public string WARDNUMBER { get; set; }
        public string MAUD_SQFT { get; set; }
        public string DRYLAND { get; set; }
        public string WETLAND { get; set; }
        public string BOTHLAND { get; set; }
        public string RTA { get; set; }
        public string GOVTEMP { get; set; }
        public string GST { get; set; }
        public string ENERGY { get; set; }
        public string INCOMETAX { get; set; }
        public string HUSBAND_FATHERNAME { get; set; }
        public string ADDRESS { get; set; }
        public string PIN_CODE { get; set; }
        public string FAMILY_INCOME { get; set; }
        public string VILLAGE { get; set; }
        public string ASSEMBLY_CODE { get; set; }
        public string STREET_NAME { get; set; }
        public string HOF_STATUS { get; set; }
        public string RELATIONSHIP { get; set; }
        public string IS_LIVING_WITH_FAMILY { get; set; }
        public string CREATED_BY { get; set; }
    }

}
