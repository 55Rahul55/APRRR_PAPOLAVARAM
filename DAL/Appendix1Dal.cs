using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class Appendix1Dal
    {
        #region " Appendix1 Properties "

        public string Project_Id { get; set; }
        public string Project_Name { get; set; }
        public string DistrictID { get; set; }
        public string MandalID { get; set; }
        public string VillageID { get; set; }
        public string HabitationID { get; set; }
        public string RSR_SurveyNo { get; set; }
        public string RSR_Sub_Division { get; set; }
        public string Area_Agri_Land { get; set; }
        public string Reason_Agri { get; set; }
        public string Area_NonAgri_Land { get; set; }
        public string Reason_NonAgri { get; set; }
        public string Accurate_Extent_Filepath { get; set; }
        public string DPR_Filepath { get; set; }
        public DataTable Agri_Type { get; set; }
        public DataTable NonAgri_Type { get; set; }
        public string Create_By { get; set; }

        public string DigitalMap_FilePath { get; set; }

        public string App1_AgriID { get; set; }

        public string App1_Agri_LAO_ID { get; set; }
        public string App1_Agri_Child_LAO_ID { get; set; }
        public string App1_NonAgri_LAO_ID { get; set; }
        public string App1_NonAgri_Child_LAO_ID { get; set; }



        public string IDK { get; set; }
        public string PattadarPassBook_FilePath { get; set; }
        public string OneB_FilePath { get; set; }
        public string Adangal_FilePath { get; set; }
        public string DFormPatta_FilePath { get; set; }
        public string EC_FilePath { get; set; }
        public string RegistrationDocument_FilePath { get; set; }
        public string LinkDocument_FilePath { get; set; }
        public string Will_FilePath { get; set; }
        public string FamilyMemberCertificate_FilePath { get; set; }

        public string PattadarPassBook_DocNo { get; set; }
        public string PattadarPassBook_DocDate { get; set; }
        public string OneB_DocNo { get; set; }
        public string OneB_DocDate { get; set; }
        public string Adangal_DocNo { get; set; }
        public string Adangal_DocDate { get; set; }
        public string DFormPatta_DocNo { get; set; }
        public string DFormPatta_DocDate { get; set; }
        public string EC_DocNo { get; set; }
        public string EC_DocDate { get; set; }
        public string RegistrationDocument_DocNo { get; set; }
        public string RegistrationDocument_DocDate { get; set; }
        public string LinkDocument_DocNo { get; set; }
        public string LinkDocument_DocDate { get; set; }
        public string Will_DocNo { get; set; }
        public string Will_DocDate { get; set; }
        public string FamilyMemberCertificate_DocNo { get; set; }
        public string FamilyMemberCertificate_DocDate { get; set; }





        //public string ProjectID { get; set; }
        public string ReqID { get; set; }
        public string GO_AS_OrderNO { get; set; }
        public string AS_Date { get; set; }
        public string AS_Amount { get; set; }
        public string AS_FilePath { get; set; }
        public string GO_TS_OrderNO { get; set; }
        public string TS_Date { get; set; }
        public string TS_Amount { get; set; }
        public string TS_FilePath { get; set; }
        public string GO_BS_OrderNO { get; set; }
        public string BS_Date { get; set; }
        public string BS_Amount { get; set; }
        public string BS_FilePath { get; set; }




        public string PattadarPassBookID { get; set; }
        public string OneBID { get; set; }
        public string AdangalID { get; set; }
        public string DFormPattaID { get; set; }
        public string ECID { get; set; }
        public string RegistrationDocumentID { get; set; }
        public string LinkDocumentID { get; set; }
        public string WillID { get; set; }
        public string FamilyMemberCertificateID { get; set; }


        public string Agri_LAO_ChildID { get; set; }

        public string RSR_TotalExtent { get; set; }
        public string RSR_SubDivision { get; set; }
        public string RSR_SubDivisionExtent { get; set; }

        public string ClasificationLand { get; set; }
        public string LandTypeID { get; set; }
        public string KhataNo { get; set; }
        public string AadharNo { get; set; }
        public string NameOfPattadhar { get; set; }
        public string Father_HusbandName { get; set; }
        public string Mobile_Number { get; set; }
        public string PattadharExtent { get; set; }
        public string ExtentSelection { get; set; }
        public string AreaUnderRequisition { get; set; }
        public string East { get; set; }
        public string West { get; set; }
        public string North { get; set; }
        public string South { get; set; }

        public string Structure_Type { get; set; }
        public string Structure_Sub_Type { get; set; }
        public string Structure_Count { get; set; }

        public string Req_Number { get; set; }

        public string PNID { get; set; }


        public string LandType { get; set; }
        public string ProjectID { get; set; }
        public string RequisitionNo { get; set; }
        public string DeterminationOfMarketValueby { get; set; }
        public string LandParcel { get; set; }
        public string LandParcelSurveyNo { get; set; }
        public string LandParcelasperAct2013 { get; set; }
        public string UploadSignCopy { get; set; }
        public string NatureOfLand { get; set; }

        public string Sale_Transaction_Manuval { get; set; }

        public string DD_Id { get; set; }
        public DataTable Determinaion_MV_Child { get; set; }

        public string AverageSalePrice { get; set; }
        public string MarketValueSpecified { get; set; }
        public string Consent_Flag { get; set; }
        public string Consent_Amount { get; set; }
        public string Final_MarketValue { get; set; }
        public string Multiplication_Factor { get; set; }

        public string Support_DOC_Filepath { get; set; }

        public string State_Dist_Proceding_Filepath { get; set; }

        public string Option1 { get; set; }
        public string Option2 { get; set; }
        public string Option3 { get; set; }
        public string Option1_Doc_FilePath { get; set; }


        //,@Option1 char(1)=null
        //,@Option2 char(1)=null
        //,@Option3 char(1)=null
        //,@Option1_Doc_FilePath nvarchar(max)=null
        //,@FinelMarketVale decimal(18,4)








        public DataTable Agri_SubDiv_Type { get; set; }
        public DataTable Agri_Int_Parties_Type { get; set; }

        public DataTable Agri_SubD_Intere_Part { get; set; }

        public string Subdiv_Flag { get; set; }
        public string InterestedParty_Flag { get; set; }
        public string Subdiv_InterestedParty_Flag { get; set; }

        public string Sub_Division_FilePath { get; set; }

        //,@Agri_SubD_Intere_Part Agri_SubDivision_Interested_Parties_Type readonly
        // , @Subdiv_Flag char(1)
        // , @InterestedParty_Flag char(1)
        // , @Subdiv_InterestedParty_Flag  char(1)




        public DataTable Agri_LAO_Type { get; set; }

        public string App1_NonAgriID { get; set; }

        public DataTable NonAgri_LAO_Type { get; set; }

        public string LAO_Remarks_Sanctions { get; set; }

        public string COL_Remarks_Sanctions { get; set; }

        public string COL_Remarks { get; set; }

        public string Sanctionstype { get; set; }




        #region " Legal Case "
        
        public string ReqNo { get; set; }
        public string Category_Type { get; set; }
        public string Name_Of_The_Petitioner { get; set; }
        public string Aadhar_PassportNo { get; set; }
        public string Address { get; set; }
        public string SurveyNo { get; set; }
        public string Status_Of_LandParcel { get; set; }
        public string Extent { get; set; }
        public string Category_ID { get; set; }
        public string Sub_Categort_ID { get; set; }
        public string OS_Writ_SLPNo { get; set; }
        public string CaseGist { get; set; }
        public string GP_Date { get; set; }
        public string GP_FilePath { get; set; }
        public string Para_wise_Remarks_Date { get; set; }
        public string Remarks_FilePath { get; set; }
        public string Draft_Counter_Date { get; set; }
        public string Draft_Counter_FilePath { get; set; }
        public string Due_Date_To_Final_Counter { get; set; }
        public string Interim_Order_Passed_Date { get; set; }
        public string Interim_Order_Passed_Date_FilePath { get; set; }
        public string Filling_of_Counter_Affidavit_Date { get; set; }
        public string Filling_of_Counter_Affidavit_Date_FilePath { get; set; }
        public string Final_Counter { get; set; }
        public string StageID { get; set; }
        public string Final_Outcome { get; set; }
        public string Final_Outcome_FilePath { get; set; }
        public string CreatedBy { get; set; }
        public DataTable Legal_Details_Child { get; set; }
        


        



        #endregion


        #endregion

        public DataTable GetProjects(string ProjectID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Project_Name_Get";
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                //@UserID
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

        public DataTable GetReqNoByProjectID(string ProjectID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Requisiton_Reqts_By_ProjectID";
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                

               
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

        public DataTable SaveAppendix1AGDetails(Appendix1Dal appendix1)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Appendix_1_Agri_Insert";
                if (appendix1.Project_Id == "")
                {
                    cmd.Parameters.AddWithValue("@Project_Id", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@Project_Id", appendix1.Project_Id);
                }
                cmd.Parameters.AddWithValue("@Project_Name", appendix1.Project_Name);
                cmd.Parameters.AddWithValue("@DistrictID", appendix1.DistrictID);
                cmd.Parameters.AddWithValue("@MandalID", appendix1.MandalID);
                cmd.Parameters.AddWithValue("@VillageID", appendix1.VillageID);
                cmd.Parameters.AddWithValue("@HabitationID", appendix1.HabitationID);
                cmd.Parameters.AddWithValue("@RSR_SurveyNo", appendix1.RSR_SurveyNo);
                cmd.Parameters.AddWithValue("@RSR_Sub_Division", appendix1.RSR_Sub_Division);
                cmd.Parameters.AddWithValue("@Area_Agri_Land", appendix1.Area_Agri_Land);
                cmd.Parameters.AddWithValue("@Reason_Agri", appendix1.Reason_Agri);
                //cmd.Parameters.AddWithValue("@Area_NonAgri_Land", appendix1.Area_NonAgri_Land);
                //cmd.Parameters.AddWithValue("@Reason_NonAgri", appendix1.Reason_NonAgri);
                cmd.Parameters.AddWithValue("@Accurate_Extent_Filepath", appendix1.Accurate_Extent_Filepath);
                cmd.Parameters.AddWithValue("@DPR_Filepath", appendix1.DPR_Filepath);
                if (appendix1.Agri_Type != null && appendix1.Agri_Type.Rows.Count > 0)
                {
                    cmd.Parameters.AddWithValue("@Agri_Type", appendix1.Agri_Type);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@Agri_Type", DBNull.Value);
                }
                //if (appendix1.NonAgri_Type != null && appendix1.NonAgri_Type.Rows.Count > 0)
                //{
                //    cmd.Parameters.AddWithValue("@NonAgri_Type", appendix1.NonAgri_Type);
                //}
                //else
                //{
                //    cmd.Parameters.AddWithValue("@NonAgri_Type", DBNull.Value);
                //}

                cmd.Parameters.AddWithValue("@DigitalMap_FilePath", appendix1.DigitalMap_FilePath);

                //@DigitalMap_FilePath nvarchar(max)


                //[LandTypeID][int] NULL,
                //    [DistID][int] NULL,
                //    [MandalID][int] NULL,
                //    [VillageID][int] NULL


                cmd.Parameters.AddWithValue("@Create_By", appendix1.Create_By);

                //@UserID
                cmd.Connection = con;
                con.Open();
                // int result = cmd.ExecuteNonQuery();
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

        public DataSet GetAppendix1SavedDetailsAG(string ProjectID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Appendix_1_Agri_Get";
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                //@UserID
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

        public DataSet GetAppendix1SavedDetailsNonAG(string ProjectID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Appendix_1_NonAgri_Get";
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                //@UserID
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

        //        [Appendix_1_Agri_Get]
        //( Appendix_1_NonAgri_Get
        //	@ProjectID varchar(50)



        public DataTable GetNonAGType()
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Master_Type_Get";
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

        public DataTable GetAppendix1AGSubType(string TypeId)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Master_SubType_Get";
                cmd.Parameters.AddWithValue("@TypeId", TypeId);
                //@UserID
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

        public DataTable GetNonAGClassificationOfLand()
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Master_ClassificationOfLand_Get";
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

        public DataTable GetNonAgriClassificationOfLand()
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "get_Master_classificationofLand_nonAgri";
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
        //

        public int SaveAppendix1NonAGDetails(Appendix1Dal appendix1)
        {
            SqlConnection con = Connections2.GetConnection();
            //DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Appendix_1_NonAgri_Insert";
                cmd.Parameters.AddWithValue("@Project_Id", appendix1.Project_Id);
                cmd.Parameters.AddWithValue("@Project_Name", appendix1.Project_Name);
                cmd.Parameters.AddWithValue("@DistrictID", appendix1.DistrictID);
                cmd.Parameters.AddWithValue("@MandalID", appendix1.MandalID);
                cmd.Parameters.AddWithValue("@VillageID", appendix1.VillageID);
                cmd.Parameters.AddWithValue("@HabitationID", appendix1.HabitationID);
                cmd.Parameters.AddWithValue("@RSR_SurveyNo", appendix1.RSR_SurveyNo);
                cmd.Parameters.AddWithValue("@RSR_Sub_Division", appendix1.RSR_Sub_Division);
                //cmd.Parameters.AddWithValue("@Area_Agri_Land", appendix1.Area_Agri_Land);
                //cmd.Parameters.AddWithValue("@Reason_Agri", appendix1.Reason_Agri);
                cmd.Parameters.AddWithValue("@Area_NonAgri_Land", appendix1.Area_NonAgri_Land);
                cmd.Parameters.AddWithValue("@Reason_NonAgri", appendix1.Reason_NonAgri);
                cmd.Parameters.AddWithValue("@Accurate_Extent_Filepath", appendix1.Accurate_Extent_Filepath);
                cmd.Parameters.AddWithValue("@DPR_Filepath", appendix1.DPR_Filepath);

                cmd.Parameters.AddWithValue("@DigitalMap_FilePath", appendix1.DigitalMap_FilePath);

                if (appendix1.NonAgri_Type != null && appendix1.NonAgri_Type.Rows.Count > 0)
                {
                    cmd.Parameters.AddWithValue("@NonAgri_Type", appendix1.NonAgri_Type);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@NonAgri_Type", DBNull.Value);
                }


                cmd.Parameters.AddWithValue("@Create_By", appendix1.Create_By);

                //@UserID
                cmd.Connection = con;
                con.Open();
                int result = cmd.ExecuteNonQuery();
                //SqlDataAdapter da = new SqlDataAdapter(cmd);
                //da.Fill(dthistory);
                //return dthistory;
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

        public DataTable GetAppendixDetailsSubmissionFlag(string ProjectID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Requiring_Body_Final_Submission_Flag";
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                //@UserID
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

        public DataTable GetAGLandType()
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_LandType_Master";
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


        public DataTable GetProjectsLAO(string UserID, string RoleID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Req_RPT_CO";
                cmd.Parameters.AddWithValue("@UserID", UserID);
                cmd.Parameters.AddWithValue("@RoleID", RoleID);
                //                [dbo].[Get_Req_RPT_CO]
                //(
                //	@UserID varchar(50),
                //	@RoleID varchar(20)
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

        public DataTable GetPNIDAG(string DistID, string ProjectID, string Req_ID, string RoleID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_AGRI_PNID_CO_EDIT";
                cmd.Parameters.AddWithValue("@DistID", DistID);
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                cmd.Parameters.AddWithValue("@Req_ID", Req_ID);
                cmd.Parameters.AddWithValue("@Role", RoleID);
                //                Get_PNID_CO_EDIT]
                //(
                //    @DistID int,
                //    @ProjectID varchar(30),
                //	@Req_ID varchar(30)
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

        public DataTable GetPNIDNonAG(string DistID, string ProjectID, string Req_ID, string RoleID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_NonAGRI_PNID_CO_EDIT";
                cmd.Parameters.AddWithValue("@DistID", DistID);
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                cmd.Parameters.AddWithValue("@Req_ID", Req_ID);
                cmd.Parameters.AddWithValue("@Role", RoleID);
                //                Get_PNID_CO_EDIT]
                //(
                //    @DistID int,
                //    @ProjectID varchar(30),
                //	@Req_ID varchar(30)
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

        public DataTable GetProjectsLAODD(string did, string uid)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "GET_Project_Names_DD";
                cmd.Parameters.AddWithValue("@DistID", did);
                cmd.Parameters.AddWithValue("@LAO_UserID", uid);
                //                [dbo].[Get_Req_RPT_CO]
                //(
                //	@UserID varchar(50),
                //	@RoleID varchar(20)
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


        public DataSet GetProjectsValidationDD(string did, string pid)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_FinalProject_Names_DD";
                cmd.Parameters.AddWithValue("@DistID", did);
                cmd.Parameters.AddWithValue("@ProjectID", pid);
                //                [dbo].[Get_Req_RPT_CO]
                //(
                //	@UserID varchar(50),
                //	@RoleID varchar(20)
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

        public DataTable GetProjectsLAOPN(string distid, string userid)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Project_Name_Get_LAO_PN";
                cmd.Parameters.AddWithValue("@did", distid);
                cmd.Parameters.AddWithValue("@UserID", userid);
                //                [dbo].[Get_Req_RPT_CO]
                //(
                //	@UserID varchar(50),
                //	@RoleID varchar(20)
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

        public DataTable GetProjectsCRRPN(string distid)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Projects_PN";
                cmd.Parameters.AddWithValue("@DistID", distid);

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

        public DataTable GetProjectsCRRDD(string distid)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Projects_DD";
                cmd.Parameters.AddWithValue("@DistID", distid);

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

        public DataTable GetPNsCRRPN(string distid, string pid)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_PN_Details_By_Project";
                cmd.Parameters.AddWithValue("@DistID", distid);
                cmd.Parameters.AddWithValue("@ProjectID", pid);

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


        public DataTable GetPNsCRRDD(string distid, string pid)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_DD_Details_By_Project";
                cmd.Parameters.AddWithValue("@DistID", distid);
                cmd.Parameters.AddWithValue("@ProjectID", pid);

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

        public DataTable GetProjectsLAOEDIT(string distid, string userid)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Project_Name_LAO_Edit";
                cmd.Parameters.AddWithValue("@DistID", distid);
                cmd.Parameters.AddWithValue("@UserID", userid);
                //                [dbo].[Get_Req_RPT_CO]
                //(
                //	@UserID varchar(50),
                //	@RoleID varchar(20)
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


        public DataTable GetRequisitionsLAOEDIT(string distid, string projectid)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Requisitions_LAO_Edit";
                cmd.Parameters.AddWithValue("@DistID", distid);
                cmd.Parameters.AddWithValue("@ProjectID", projectid);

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


        public DataSet GetPNIDLAOEDIT(string appid)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_PN_LAO_Edit";

                cmd.Parameters.AddWithValue("@Req_ID", appid);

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

        public DataSet GetPNIDLAOEDIT_byPNIID(string appid)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_PN_LAO_Edit_PNID";

                cmd.Parameters.AddWithValue("@PNID", appid);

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

        public DataSet GetPNIDTAHEDIT_byPNIID(string appid)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_PN_TAH_Edit_PNID";

                cmd.Parameters.AddWithValue("@PNID", appid);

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

        public DataSet GetPNIDDTAHEDIT_byPNIID(string appid)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_PN_DTAH_Edit_PNID";

                cmd.Parameters.AddWithValue("@PNID", appid);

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


        public DataSet GetPNIDCOEDIT_byPNIID(string appid)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_PN_CO_Edit_PNID";

                cmd.Parameters.AddWithValue("@PNID", appid);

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
        public DataSet GetPNIDTAHEDIT(string appid)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_PN_TAH_Edit";

                cmd.Parameters.AddWithValue("@Req_ID", appid);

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



        public DataSet GetPNIDDTAHEDIT(string appid)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_PN_DTAH_Edit";

                cmd.Parameters.AddWithValue("@Req_ID", appid);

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

        public DataSet GetPNIDCOEDIT(string appid)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_PN_CO_Edit";

                cmd.Parameters.AddWithValue("@Req_ID", appid);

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

        public DataTable GetProjectsTAHEDIT(string distid, string userid)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Project_Name_TAH_Edit";
                cmd.Parameters.AddWithValue("@DistID", distid);
                cmd.Parameters.AddWithValue("@UserID", userid);
                //                [dbo].[Get_Req_RPT_CO]
                //(
                //	@UserID varchar(50),
                //	@RoleID varchar(20)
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

        public DataTable GetProjectspndeclared(string landtype, string userid)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_GET_APPROVED_PROJECTS_LIST_RR";
                cmd.Parameters.AddWithValue("@LandType", landtype);
                cmd.Parameters.AddWithValue("@USER_id", userid);
                //                [dbo].[Get_Req_RPT_CO]
                //(
                //	@UserID varchar(50),
                //	@RoleID varchar(20)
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

        public DataTable GetDistrict(string userid)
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
                // Get_PS_PNDistricts_DetailsForRRO DistId	DistName @LoginUserID
                cmd.CommandText = "Get_PS_PNDistricts_DetailsForRRO";
                cmd.Parameters.AddWithValue("@LoginUserID", userid);
                // cmd.Parameters.AddWithValue("@LoginUserID", Did);

                cmd.Connection = con;
                //con.Open();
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

        public DataTable GetMadal(string userid,string District)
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
                // Get_PS_PNMandal_DetailsForRRO DistId	MandalID	MandalName   @LoginUserID  @DistrictID
                cmd.CommandText = "Get_PS_PNMandal_DetailsForRRO";
                cmd.Parameters.AddWithValue("@LoginUserID", userid);
                cmd.Parameters.AddWithValue("@DistrictID", District);

                cmd.Connection = con;
                //con.Open();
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

        public DataTable GetVillage(string userid, string District, string Mandal)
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
                //Get_PS_PNVillage_DetailsForRRO  DistId	MandalID	VillageID	VillageName  @LoginUserID @DistrictID @MandalID
                cmd.CommandText = "Get_PS_PNVillage_DetailsForRRO";
                cmd.Parameters.AddWithValue("@LoginUserID", userid);
                cmd.Parameters.AddWithValue("@DistrictID", District);
                cmd.Parameters.AddWithValue("@MandalID", Mandal);

                cmd.Connection = con;
                //con.Open();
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

        public DataTable GetNameOftheProject(string Did, string userid)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                // Project_Name_Get_LAO_Form_X_RR @did    @UserID
                cmd.CommandText = "Project_Name_Get_LAO_Form_X_RR";
                cmd.Parameters.AddWithValue("@did", Did);
                cmd.Parameters.AddWithValue("@UserID", userid);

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

        public DataTable GetNameOftheProjectFormX( string userid)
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
                // Get_PS_projectnames @LoginID
                cmd.CommandText = "Get_PS_projectnames";
                //cmd.Parameters.AddWithValue("@did", Did);
                cmd.Parameters.AddWithValue("@LoginID", userid);

                cmd.Connection = con;
                //con.Open();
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

        public DataTable GetRequisition(string Did, string userid, string ProjectID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                // Get_Requisiton_Requests_By_ProjectID_LAO_Form_X_RR      @ProjectID @Lao_UserID @DistID
                cmd.CommandText = "Get_Requisiton_Requests_By_ProjectID_LAO_Form_X_RR";
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                cmd.Parameters.AddWithValue("@Lao_UserID", userid);
                cmd.Parameters.AddWithValue("@DistID", Did);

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

        public DataTable GetPNid(string Did, string userid, string RequisitionID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                // GET_PNID_Form_X_RR  @LAO_UserID @RequisitionID @DistID
                cmd.CommandText = "GET_PNID_Form_X_RR";

                cmd.Parameters.AddWithValue("@LAO_UserID", userid);
                cmd.Parameters.AddWithValue("@RequisitionID", RequisitionID);
                cmd.Parameters.AddWithValue("@DistID", Did);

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

        public DataTable GetPNidFromX(string ProjectID)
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
                // Get_PS_pn_Detailsforrro  PNID
                cmd.CommandText = "Get_PS_pn_Detailsforrro";

                //cmd.Parameters.AddWithValue("@LAO_UserID", userid);
                cmd.Parameters.AddWithValue("@Registration_ID", ProjectID);
                //cmd.Parameters.AddWithValue("@DistID", Did);

                cmd.Connection = con;
                //con.Open();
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

        public DataTable GetDDid(string Did, string Projectid, string RequisitionID, string PNID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                // Get_DD_ID_Form_X_RR  @DistID @ProjectID @Req_ID @PNID
                cmd.CommandText = "Get_DD_ID_Form_X_RR";
                cmd.Parameters.AddWithValue("@DistID", Did);
                cmd.Parameters.AddWithValue("@ProjectID", Projectid);
                cmd.Parameters.AddWithValue("@Req_ID", RequisitionID);
                cmd.Parameters.AddWithValue("@PNID", PNID);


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

        public DataTable GetRequisitionsTAHEDIT(string distid, string projectid)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Requisitions_TAH_Edit";
                cmd.Parameters.AddWithValue("@DistID", distid);
                cmd.Parameters.AddWithValue("@ProjectID", projectid);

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

        public DataTable GetProjectsDTAHEDIT(string distid, string userid)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Project_Name_DTAH_Edit";
                cmd.Parameters.AddWithValue("@DistID", distid);
                cmd.Parameters.AddWithValue("@UserID", userid);
                //                [dbo].[Get_Req_RPT_CO]
                //(
                //	@UserID varchar(50),
                //	@RoleID varchar(20)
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

        public DataTable GetRequisitionsDTAHEDIT(string distid, string projectid)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Requisitions_DTAH_Edit";
                cmd.Parameters.AddWithValue("@DistID", distid);
                cmd.Parameters.AddWithValue("@ProjectID", projectid);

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

        public DataTable GetProjectsCOEDIT(string distid, string userid)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Project_Name_CO_Edit";
                cmd.Parameters.AddWithValue("@DistID", distid);
                cmd.Parameters.AddWithValue("@UserID", userid);
                //                [dbo].[Get_Req_RPT_CO]
                //(
                //	@UserID varchar(50),
                //	@RoleID varchar(20)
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

        public DataTable GetRequisitionsCOEDIT(string distid, string projectid)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Requisitions_CO_Edit";
                cmd.Parameters.AddWithValue("@DistID", distid);
                cmd.Parameters.AddWithValue("@ProjectID", projectid);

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

        public DataTable GetProjectsLAODraftDD(string distid, string userid)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "GET_Project_Names_DD";
                cmd.Parameters.AddWithValue("@DistID", distid);
                cmd.Parameters.AddWithValue("@LAO_UserID", userid);
                //cmd.CommandText = "Project_Name_Get_LAO_DD";
                //cmd.Parameters.AddWithValue("@did", distid);
                //cmd.Parameters.AddWithValue("@UserID", userid);
                //                [dbo].[Get_Req_RPT_CO]
                //(
                //	@UserID varchar(50),
                //	@RoleID varchar(20)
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
        public DataSet GetAppendix1ADetailsComp(string ProjectID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Appendix_1_Agri_LAO_Get";
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                //@UserID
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

        public DataSet GetAppendix1ADetails(string ProjectID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Appendix_1_Agri_GET_DETAILS";
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                //@UserID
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
        public DataSet GetAppendix1ADetailsCompEdit(string ProjectID, string PNID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Appendix_1_Agri_LAO_Schedules_Get";
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                cmd.Parameters.AddWithValue("@PNID", PNID);
                //@UserID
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

        public int SaveAppendix1AGComp(Appendix1Dal appendix1)
        {
            SqlConnection con = Connections2.GetConnection();
            //DataTable dthistory = new DataTable(); 
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Appendix_1_Agri_LAO_Insert";
                cmd.Parameters.AddWithValue("@Project_Id", appendix1.Project_Id);
                cmd.Parameters.AddWithValue("@Project_Name", appendix1.Project_Name);
                cmd.Parameters.AddWithValue("@DistrictID", appendix1.DistrictID);
                cmd.Parameters.AddWithValue("@MandalID", appendix1.MandalID);
                cmd.Parameters.AddWithValue("@VillageID", appendix1.VillageID);
                cmd.Parameters.AddWithValue("@HabitationID", appendix1.HabitationID);
                cmd.Parameters.AddWithValue("@RSR_SurveyNo", appendix1.RSR_SurveyNo);
                cmd.Parameters.AddWithValue("@RSR_Sub_Division", appendix1.RSR_Sub_Division);
                cmd.Parameters.AddWithValue("@Area_Agri_Land", appendix1.Area_Agri_Land);
                cmd.Parameters.AddWithValue("@Reason_Agri", appendix1.Reason_Agri);
                //cmd.Parameters.AddWithValue("@Area_NonAgri_Land", appendix1.Area_NonAgri_Land);
                //cmd.Parameters.AddWithValue("@Reason_NonAgri", appendix1.Reason_NonAgri);
                cmd.Parameters.AddWithValue("@Accurate_Extent_Filepath", appendix1.Accurate_Extent_Filepath);
                cmd.Parameters.AddWithValue("@DPR_Filepath", appendix1.DPR_Filepath);
                if (appendix1.Agri_LAO_Type != null && appendix1.Agri_LAO_Type.Rows.Count > 0)
                {
                    cmd.Parameters.AddWithValue("@Agri_LAO_Type", appendix1.Agri_LAO_Type);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@Agri_LAO_Type", DBNull.Value);
                }
                cmd.Parameters.AddWithValue("@DigitalMap_FilePath", appendix1.DigitalMap_FilePath);
                cmd.Parameters.AddWithValue("@Create_By", appendix1.Create_By);
                cmd.Parameters.AddWithValue("@App1_AgriID", appendix1.App1_AgriID);

                //@UserID
                cmd.Connection = con;
                con.Open();
                int result = cmd.ExecuteNonQuery();
                //SqlDataAdapter da = new SqlDataAdapter(cmd);
                //da.Fill(dthistory);
                //return dthistory;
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

        public DataSet GetAppendix1BDetailsComp(string ProjectID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Appendix_1_NonAgri_LAO_Get";
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                //@UserID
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

        public DataSet GetAppendix1BDetails(string ProjectID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Appendix_1_NonAgri_Get_DETAILS";
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                //@UserID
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
        public DataSet GetAppendix1BDetailsCompEdit(string ProjectID, string PNID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Appendix_1_NonAgri_LAO_Schedules_Get";
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                cmd.Parameters.AddWithValue("@PNID", PNID);
                //@UserID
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

        public int SaveAppendix1BNonAGComp(Appendix1Dal appendix1)
        {
            SqlConnection con = Connections2.GetConnection();
            //DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Appendix_1_NonAgri_LAO_Insert";
                cmd.Parameters.AddWithValue("@Project_Id", appendix1.Project_Id);
                cmd.Parameters.AddWithValue("@Project_Name", appendix1.Project_Name);
                cmd.Parameters.AddWithValue("@DistrictID", appendix1.DistrictID);
                cmd.Parameters.AddWithValue("@MandalID", appendix1.MandalID);
                cmd.Parameters.AddWithValue("@VillageID", appendix1.VillageID);
                cmd.Parameters.AddWithValue("@HabitationID", appendix1.HabitationID);
                cmd.Parameters.AddWithValue("@RSR_SurveyNo", appendix1.RSR_SurveyNo);
                cmd.Parameters.AddWithValue("@RSR_Sub_Division", appendix1.RSR_Sub_Division);
                //cmd.Parameters.AddWithValue("@Area_Agri_Land", appendix1.Area_Agri_Land);
                //cmd.Parameters.AddWithValue("@Reason_Agri", appendix1.Reason_Agri);
                cmd.Parameters.AddWithValue("@Area_NonAgri_Land", appendix1.Area_NonAgri_Land);
                cmd.Parameters.AddWithValue("@Reason_NonAgri", appendix1.Reason_NonAgri);
                cmd.Parameters.AddWithValue("@Accurate_Extent_Filepath", appendix1.Accurate_Extent_Filepath);
                cmd.Parameters.AddWithValue("@DPR_Filepath", appendix1.DPR_Filepath);

                cmd.Parameters.AddWithValue("@DigitalMap_FilePath", appendix1.DigitalMap_FilePath);

                if (appendix1.NonAgri_LAO_Type != null && appendix1.NonAgri_LAO_Type.Rows.Count > 0)
                {
                    cmd.Parameters.AddWithValue("@NonAgri_LAO_Type", appendix1.NonAgri_LAO_Type); // Agri_LAO_Type  NonAgri_LAO_Type
                }
                else
                {
                    cmd.Parameters.AddWithValue("@NonAgri_LAO_Type", DBNull.Value);
                }


                cmd.Parameters.AddWithValue("@Create_By", appendix1.Create_By);
                cmd.Parameters.AddWithValue("@App1_NonAgriID", appendix1.App1_NonAgriID);

                //@UserID
                cmd.Connection = con;
                con.Open();
                int result = cmd.ExecuteNonQuery();
                //SqlDataAdapter da = new SqlDataAdapter(cmd);
                //da.Fill(dthistory);
                //return dthistory;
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




        public DataTable GetDocTypeAG()
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Doc_Type_get_Agri";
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

        public DataTable GetDocTypeNonAG()
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Doc_Type_get_NonAgri";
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

        public int UpdateAppendix1AGComp(Appendix1Dal appendix1)
        {
            SqlConnection con = Connections2.GetConnection();
            //DataTable dthistory = new DataTable(); 
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Appendix_1_Agri_LAO_Update";
                cmd.Parameters.AddWithValue("@Project_Id", appendix1.Project_Id);
                cmd.Parameters.AddWithValue("@Project_Name", appendix1.Project_Name);
                cmd.Parameters.AddWithValue("@DistrictID", appendix1.DistrictID);
                cmd.Parameters.AddWithValue("@MandalID", appendix1.MandalID);
                cmd.Parameters.AddWithValue("@VillageID", appendix1.VillageID);
                cmd.Parameters.AddWithValue("@HabitationID", appendix1.HabitationID);
                cmd.Parameters.AddWithValue("@RSR_SurveyNo", appendix1.RSR_SurveyNo);
                cmd.Parameters.AddWithValue("@RSR_Sub_Division", appendix1.RSR_Sub_Division);
                cmd.Parameters.AddWithValue("@Area_Agri_Land", appendix1.Area_Agri_Land);
                cmd.Parameters.AddWithValue("@Reason_Agri", appendix1.Reason_Agri);

                cmd.Parameters.AddWithValue("@Accurate_Extent_Filepath", appendix1.Accurate_Extent_Filepath);
                cmd.Parameters.AddWithValue("@DPR_Filepath", appendix1.DPR_Filepath);
                if (appendix1.Agri_LAO_Type != null && appendix1.Agri_LAO_Type.Rows.Count > 0)
                {
                    cmd.Parameters.AddWithValue("@Agri_LAO_Type", appendix1.Agri_LAO_Type);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@Agri_LAO_Type", DBNull.Value);
                }
                cmd.Parameters.AddWithValue("@DigitalMap_FilePath", appendix1.DigitalMap_FilePath);
                cmd.Parameters.AddWithValue("@Create_By", appendix1.Create_By);
                cmd.Parameters.AddWithValue("@App1_Agri_LAO_ID", appendix1.App1_Agri_LAO_ID);
                cmd.Parameters.AddWithValue("@App1_Agri_Child_LAO_ID", appendix1.App1_Agri_Child_LAO_ID);

                //@UserID
                cmd.Connection = con;
                con.Open();
                int result = cmd.ExecuteNonQuery();
                //SqlDataAdapter da = new SqlDataAdapter(cmd);
                //da.Fill(dthistory);
                //return dthistory;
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

        public int UpdateAppendix1NAGComp(Appendix1Dal appendix1)
        {
            SqlConnection con = Connections2.GetConnection();
            //DataTable dthistory = new DataTable(); 
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Appendix_1_NonAgri_LAO_Update";
                cmd.Parameters.AddWithValue("@Project_Id", appendix1.Project_Id);
                cmd.Parameters.AddWithValue("@Project_Name", appendix1.Project_Name);
                cmd.Parameters.AddWithValue("@DistrictID", appendix1.DistrictID);
                cmd.Parameters.AddWithValue("@MandalID", appendix1.MandalID);
                cmd.Parameters.AddWithValue("@VillageID", appendix1.VillageID);
                cmd.Parameters.AddWithValue("@HabitationID", appendix1.HabitationID);
                cmd.Parameters.AddWithValue("@RSR_SurveyNo", appendix1.RSR_SurveyNo);
                cmd.Parameters.AddWithValue("@RSR_Sub_Division", appendix1.RSR_Sub_Division);
                cmd.Parameters.AddWithValue("@Area_NonAgri_Land", appendix1.Area_Agri_Land);
                cmd.Parameters.AddWithValue("@Reason_NonAgri", appendix1.Reason_Agri);

                cmd.Parameters.AddWithValue("@Accurate_Extent_Filepath", appendix1.Accurate_Extent_Filepath);
                cmd.Parameters.AddWithValue("@DPR_Filepath", appendix1.DPR_Filepath);
                if (appendix1.Agri_LAO_Type != null && appendix1.Agri_LAO_Type.Rows.Count > 0)
                {
                    cmd.Parameters.AddWithValue("@NonAgri_LAO_Type", appendix1.NonAgri_LAO_Type);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@NonAgri_LAO_Type", DBNull.Value);
                }
                cmd.Parameters.AddWithValue("@DigitalMap_FilePath", appendix1.DigitalMap_FilePath);
                cmd.Parameters.AddWithValue("@Create_By", appendix1.Create_By);
                cmd.Parameters.AddWithValue("@App1_NonAgri_LAO_ID", appendix1.App1_NonAgri_LAO_ID);
                cmd.Parameters.AddWithValue("@App1_NonAgri_Child_LAO_ID", appendix1.App1_NonAgri_Child_LAO_ID);

                //@UserID
                cmd.Connection = con;
                con.Open();
                int result = cmd.ExecuteNonQuery();
                //SqlDataAdapter da = new SqlDataAdapter(cmd);
                //da.Fill(dthistory);
                //return dthistory;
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


        public DataSet GetAppendix1ADetailsDTah(string ProjectID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Appendix_1_Agri_LAO_Get_DTAH";
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                //@UserID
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


        public DataSet GetAppendix1BDetailsDTah(string ProjectID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Appendix_1_NonAgri_LAO_Get_DTAH";
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                //@UserID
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

        public DataSet GetAppendix1ADetailsTah(string ProjectID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Appendix_1_Agri_LAO_Get_TAH";
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                //@UserID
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

        public DataSet GetAppendix1BDetailsTah(string ProjectID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Appendix_1_NonAgri_LAO_Get_TAH";
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                //@UserID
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


        public DataSet GetAppendix1ADetailsLAO(string ProjectID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Appendix_1_Agri_LAO_Get_LAO";
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                //@UserID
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

        public DataSet GetAppendix1BDetailsLAO(string ProjectID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Appendix_1_NonAgri_LAO_Get_LAO";
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                //@UserID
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

        public DataSet GetPNDetails(string appid)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "PN_Details_Get";
                cmd.Parameters.AddWithValue("@Req_Number", appid);
                //@UserID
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

        public DataSet GetDDDetails(string appid, string pnid)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "DD_Details_Get";
                cmd.Parameters.AddWithValue("@Req_Number", appid);
                cmd.Parameters.AddWithValue("@PNID", pnid);
                //@UserID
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
        public DataSet GetLAODrafts(string appid, string pnid)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "LAO_PN_Draft_Get";
                cmd.Parameters.AddWithValue("@Req_Number", appid);
                cmd.Parameters.AddWithValue("@PNID", pnid);
                //@UserID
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

        public DataSet GetPNDDPATHS(string id, string type)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_PN_DD_Paths";
                cmd.Parameters.AddWithValue("@ID", id);
                cmd.Parameters.AddWithValue("@type", type);
                //@UserID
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

        public DataSet GetLAODraftsbyid(string appid, string pnid, string ddid)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "LAO_DD_Draft_Get_DDID";
                cmd.Parameters.AddWithValue("@Req_Number", appid);
                cmd.Parameters.AddWithValue("@PNID", pnid);
                cmd.Parameters.AddWithValue("@DDID", ddid);
                //@UserID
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
        public DataSet GetCOLDraftsByPNID(string appid, string pnid)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "COL_PN_Draft_Get_ByPNID";
                cmd.Parameters.AddWithValue("@Req_Number", appid);
                cmd.Parameters.AddWithValue("@PNID", pnid);
                //@UserID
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

        public DataSet GetLAOFinalByPNID(string appid, string pnid)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "LAO_PN_Final_Get_BYID";
                cmd.Parameters.AddWithValue("@Req_Number", appid);
                cmd.Parameters.AddWithValue("@PNID", pnid);
                //@UserID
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

        public DataSet GetCOLFinalByPNID(string appid, string pnid)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "COL_PN_Final_Get_BYPNID";
                cmd.Parameters.AddWithValue("@Req_Number", appid);
                cmd.Parameters.AddWithValue("@PNID", pnid);
                //@UserID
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

        public DataSet GetLAOAPPROVALByPNID(string appid, string pnid)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "LAO_PN_Approval_Get_ByPNID";
                cmd.Parameters.AddWithValue("@Req_Number", appid);
                cmd.Parameters.AddWithValue("@PNID", pnid);
                //@UserID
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
        public DataSet GetLAOCOLPNS(string appid)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "LAO_PN_Draft_FINAL_Get";
                cmd.Parameters.AddWithValue("@Req_Number", appid);
                //@UserID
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

        public DataSet GetLAODDDrafts(string appid, string PN)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "LAO_DD_Draft_Get";
                cmd.Parameters.AddWithValue("@Req_Number", appid);
                cmd.Parameters.AddWithValue("@PNID", PN);
                //@UserID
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

        public DataSet GetLAOFINAL(string appid)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "LAO_PN_Final_Get";
                cmd.Parameters.AddWithValue("@Req_Number", appid);
                //@UserID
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


        public DataSet GetLAODDFINAL(string appid, string pnid)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "LAO_DD_Final_Get";
                cmd.Parameters.AddWithValue("@Req_Number", appid);
                cmd.Parameters.AddWithValue("@PNID", pnid);
                //@UserID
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

        public DataSet GetLAODDFINALBYDDID(string appid, string pnid, string ddid)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "LAO_DD_Final_Get_DDID";
                cmd.Parameters.AddWithValue("@Req_Number", appid);
                cmd.Parameters.AddWithValue("@PNID", pnid);
                cmd.Parameters.AddWithValue("@DDID", ddid);
                //@UserID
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

        public DataSet GetLAOApprovel(string appid, string pnid)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "LAO_DD_Approval_Get";
                cmd.Parameters.AddWithValue("@Req_Number", appid);
                cmd.Parameters.AddWithValue("@PNID", pnid);
                //@UserID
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

        public DataSet GetLAOApprovelbyDDID(string appid, string pnid, string ddid)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "LAO_DD_Approval_Get_DDID";
                cmd.Parameters.AddWithValue("@Req_Number", appid);
                cmd.Parameters.AddWithValue("@PNID", pnid);
                cmd.Parameters.AddWithValue("@DDID", ddid);
                //@UserID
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
        public DataSet GetLAOApprovel(string appid)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "LAO_PN_Approval_Get";
                cmd.Parameters.AddWithValue("@Req_Number", appid);
                //@UserID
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

        public DataSet GetCOLDrafts(string appid)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "COL_PN_Draft_Get";
                cmd.Parameters.AddWithValue("@Req_Number", appid);
                //@UserID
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


        public DataSet GetCOLDDDrafts(string appid, string pnid)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "COL_DD_Draft_Get";
                cmd.Parameters.AddWithValue("@Req_Number", appid);
                cmd.Parameters.AddWithValue("@PNID", pnid);
                //@UserID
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


        public DataSet GetCOLDDDraftsBYddid(string appid, string pnid, String ddid)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "COL_DD_Draft_Get_DDID";
                cmd.Parameters.AddWithValue("@Req_Number", appid);
                cmd.Parameters.AddWithValue("@PNID", pnid);
                cmd.Parameters.AddWithValue("@DDID", ddid);
                //@UserID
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


        public DataSet GetCOLDDFinal(string appid, string pnid)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "COL_DD_Final_Get";
                cmd.Parameters.AddWithValue("@Req_Number", appid);
                cmd.Parameters.AddWithValue("@PNID", pnid);
                //@UserID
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

        public DataSet GetCOLDDFinalbyddid(string appid, string pnid, string ddid)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "COL_DD_Final_Get_DDID";
                cmd.Parameters.AddWithValue("@Req_Number", appid);
                cmd.Parameters.AddWithValue("@PNID", pnid);
                cmd.Parameters.AddWithValue("@DDID", ddid);
                //@UserID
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
        public DataSet GetCOLFinal(string appid)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "COL_PN_Final_Get";
                cmd.Parameters.AddWithValue("@Req_Number", appid);
                //@UserID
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
        public int UpdateAppendix1ADTah(Appendix1Dal appendix1)
        {
            SqlConnection con = Connections2.GetConnection();
            //DataTable dthistory = new DataTable(); 
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Appendix_1_Agri_Child_LAO_Update_DTAH";
                cmd.Parameters.AddWithValue("@IDK", appendix1.IDK);
                cmd.Parameters.AddWithValue("@PattadarPassBookID", appendix1.PattadarPassBookID);
                cmd.Parameters.AddWithValue("@PattadarPassBook_FilePath", appendix1.PattadarPassBook_FilePath);
                cmd.Parameters.AddWithValue("@OneBID", appendix1.OneBID);
                cmd.Parameters.AddWithValue("@OneB_FilePath", appendix1.OneB_FilePath);
                cmd.Parameters.AddWithValue("@AdangalID", appendix1.AdangalID);
                cmd.Parameters.AddWithValue("@Adangal_FilePath", appendix1.Adangal_FilePath);
                cmd.Parameters.AddWithValue("@DFormPattaID", appendix1.DFormPattaID);
                cmd.Parameters.AddWithValue("@DFormPatta_FilePath", appendix1.DFormPatta_FilePath);
                cmd.Parameters.AddWithValue("@ECID", appendix1.ECID);
                cmd.Parameters.AddWithValue("@EC_FilePath", appendix1.EC_FilePath);
                cmd.Parameters.AddWithValue("@RegistrationDocumentID", appendix1.RegistrationDocumentID);
                cmd.Parameters.AddWithValue("@RegistrationDocument_FilePath", appendix1.RegistrationDocument_FilePath);
                cmd.Parameters.AddWithValue("@LinkDocumentID", appendix1.LinkDocumentID);
                cmd.Parameters.AddWithValue("@LinkDocument_FilePath", appendix1.LinkDocument_FilePath);
                cmd.Parameters.AddWithValue("@WillID", appendix1.WillID);
                cmd.Parameters.AddWithValue("@Will_FilePath", appendix1.Will_FilePath);
                cmd.Parameters.AddWithValue("@FamilyMemberCertificateID", appendix1.FamilyMemberCertificateID);
                cmd.Parameters.AddWithValue("@FamilyMemberCertificate_FilePath", appendix1.FamilyMemberCertificate_FilePath);

                cmd.Parameters.AddWithValue("@Create_By", appendix1.Create_By);


                //@UserID
                cmd.Connection = con;
                con.Open();
                int result = cmd.ExecuteNonQuery();
                //SqlDataAdapter da = new SqlDataAdapter(cmd);
                //da.Fill(dthistory);
                //return dthistory;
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

        public int UpdateAppendix1BDTah(Appendix1Dal appendix1)
        {
            SqlConnection con = Connections2.GetConnection();
            //DataTable dthistory = new DataTable(); 
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Appendix_1_NonAgri_Child_LAO_Update_DTAH";
                cmd.Parameters.AddWithValue("@IDK", appendix1.IDK);
                cmd.Parameters.AddWithValue("@PattadarPassBookID", appendix1.PattadarPassBookID);
                cmd.Parameters.AddWithValue("@PattadarPassBook_FilePath", appendix1.PattadarPassBook_FilePath);
                cmd.Parameters.AddWithValue("@OneBID", appendix1.OneBID);
                cmd.Parameters.AddWithValue("@OneB_FilePath", appendix1.OneB_FilePath);
                cmd.Parameters.AddWithValue("@AdangalID", appendix1.AdangalID);
                cmd.Parameters.AddWithValue("@Adangal_FilePath", appendix1.Adangal_FilePath);
                cmd.Parameters.AddWithValue("@DFormPattaID", appendix1.DFormPattaID);
                cmd.Parameters.AddWithValue("@DFormPatta_FilePath", appendix1.DFormPatta_FilePath);
                cmd.Parameters.AddWithValue("@ECID", appendix1.ECID);
                cmd.Parameters.AddWithValue("@EC_FilePath", appendix1.EC_FilePath);
                cmd.Parameters.AddWithValue("@RegistrationDocumentID", appendix1.RegistrationDocumentID);
                cmd.Parameters.AddWithValue("@RegistrationDocument_FilePath", appendix1.RegistrationDocument_FilePath);
                cmd.Parameters.AddWithValue("@LinkDocumentID", appendix1.LinkDocumentID);
                cmd.Parameters.AddWithValue("@LinkDocument_FilePath", appendix1.LinkDocument_FilePath);
                cmd.Parameters.AddWithValue("@WillID", appendix1.WillID);
                cmd.Parameters.AddWithValue("@Will_FilePath", appendix1.Will_FilePath);
                cmd.Parameters.AddWithValue("@FamilyMemberCertificateID", appendix1.FamilyMemberCertificateID);
                cmd.Parameters.AddWithValue("@FamilyMemberCertificate_FilePath", appendix1.FamilyMemberCertificate_FilePath);

                cmd.Parameters.AddWithValue("@Create_By", appendix1.Create_By);


                //@UserID
                cmd.Connection = con;
                con.Open();
                int result = cmd.ExecuteNonQuery();
                //SqlDataAdapter da = new SqlDataAdapter(cmd);
                //da.Fill(dthistory);
                //return dthistory;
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


        public int UpdateAppendix1ATah(Appendix1Dal appendix1)
        {
            SqlConnection con = Connections2.GetConnection();
            //DataTable dthistory = new DataTable(); 
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Appendix_1_Agri_Child_LAO_Update_TAH_New";
                cmd.Parameters.AddWithValue("@IDK", appendix1.IDK);
                cmd.Parameters.AddWithValue("@PattadarPassBookID", appendix1.PattadarPassBookID);
                cmd.Parameters.AddWithValue("@PattadarPassBook_FilePath", appendix1.PattadarPassBook_FilePath);
                cmd.Parameters.AddWithValue("@OneBID", appendix1.OneBID);
                cmd.Parameters.AddWithValue("@OneB_FilePath", appendix1.OneB_FilePath);
                cmd.Parameters.AddWithValue("@AdangalID", appendix1.AdangalID);
                cmd.Parameters.AddWithValue("@Adangal_FilePath", appendix1.Adangal_FilePath);
                cmd.Parameters.AddWithValue("@DFormPattaID", appendix1.DFormPattaID);
                cmd.Parameters.AddWithValue("@DFormPatta_FilePath", appendix1.DFormPatta_FilePath);
                cmd.Parameters.AddWithValue("@ECID", appendix1.ECID);
                cmd.Parameters.AddWithValue("@EC_FilePath", appendix1.EC_FilePath);
                cmd.Parameters.AddWithValue("@RegistrationDocumentID", appendix1.RegistrationDocumentID);
                cmd.Parameters.AddWithValue("@RegistrationDocument_FilePath", appendix1.RegistrationDocument_FilePath);
                cmd.Parameters.AddWithValue("@LinkDocumentID", appendix1.LinkDocumentID);
                cmd.Parameters.AddWithValue("@LinkDocument_FilePath", appendix1.LinkDocument_FilePath);
                cmd.Parameters.AddWithValue("@WillID", appendix1.WillID);
                cmd.Parameters.AddWithValue("@Will_FilePath", appendix1.Will_FilePath);
                cmd.Parameters.AddWithValue("@FamilyMemberCertificateID", appendix1.FamilyMemberCertificateID);
                cmd.Parameters.AddWithValue("@FamilyMemberCertificate_FilePath", appendix1.FamilyMemberCertificate_FilePath);

                cmd.Parameters.AddWithValue("@Create_By", appendix1.Create_By);

                cmd.Parameters.AddWithValue("@PattadharExtent", appendix1.PattadharExtent);
                cmd.Parameters.AddWithValue("@ExtentSelection", appendix1.ExtentSelection);
                cmd.Parameters.AddWithValue("@AreaUnderRequisition", appendix1.AreaUnderRequisition);
                cmd.Parameters.AddWithValue("@East", appendix1.East);
                cmd.Parameters.AddWithValue("@West", appendix1.West);
                cmd.Parameters.AddWithValue("@North", appendix1.North);
                cmd.Parameters.AddWithValue("@South", appendix1.South);
                cmd.Parameters.AddWithValue("@Structure_Type", appendix1.Structure_Type);
                cmd.Parameters.AddWithValue("@Structure_Sub_Type", appendix1.Structure_Sub_Type);
                cmd.Parameters.AddWithValue("@Structure_Count", appendix1.Structure_Count);

                //@UserID
                cmd.Connection = con;
                con.Open();
                int result = cmd.ExecuteNonQuery();
                //SqlDataAdapter da = new SqlDataAdapter(cmd);
                //da.Fill(dthistory);
                //return dthistory;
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

        public int UpdateAppendix1BTah(Appendix1Dal appendix1)
        {
            SqlConnection con = Connections2.GetConnection();
            //DataTable dthistory = new DataTable(); 
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Appendix_1_NonAgri_Child_LAO_Update_TAH";
                cmd.Parameters.AddWithValue("@IDK", appendix1.IDK);
                cmd.Parameters.AddWithValue("@PattadarPassBookID", appendix1.PattadarPassBookID);
                cmd.Parameters.AddWithValue("@PattadarPassBook_FilePath", appendix1.PattadarPassBook_FilePath);
                cmd.Parameters.AddWithValue("@OneBID", appendix1.OneBID);
                cmd.Parameters.AddWithValue("@OneB_FilePath", appendix1.OneB_FilePath);
                cmd.Parameters.AddWithValue("@AdangalID", appendix1.AdangalID);
                cmd.Parameters.AddWithValue("@Adangal_FilePath", appendix1.Adangal_FilePath);
                cmd.Parameters.AddWithValue("@DFormPattaID", appendix1.DFormPattaID);
                cmd.Parameters.AddWithValue("@DFormPatta_FilePath", appendix1.DFormPatta_FilePath);
                cmd.Parameters.AddWithValue("@ECID", appendix1.ECID);
                cmd.Parameters.AddWithValue("@EC_FilePath", appendix1.EC_FilePath);
                cmd.Parameters.AddWithValue("@RegistrationDocumentID", appendix1.RegistrationDocumentID);
                cmd.Parameters.AddWithValue("@RegistrationDocument_FilePath", appendix1.RegistrationDocument_FilePath);
                cmd.Parameters.AddWithValue("@LinkDocumentID", appendix1.LinkDocumentID);
                cmd.Parameters.AddWithValue("@LinkDocument_FilePath", appendix1.LinkDocument_FilePath);
                cmd.Parameters.AddWithValue("@WillID", appendix1.WillID);
                cmd.Parameters.AddWithValue("@Will_FilePath", appendix1.Will_FilePath);
                cmd.Parameters.AddWithValue("@FamilyMemberCertificateID", appendix1.FamilyMemberCertificateID);
                cmd.Parameters.AddWithValue("@FamilyMemberCertificate_FilePath", appendix1.FamilyMemberCertificate_FilePath);

                cmd.Parameters.AddWithValue("@PattadharExtent", appendix1.PattadharExtent);
                cmd.Parameters.AddWithValue("@ExtentSelection", appendix1.ExtentSelection);
                cmd.Parameters.AddWithValue("@AreaUnderRequisition", appendix1.AreaUnderRequisition);
                cmd.Parameters.AddWithValue("@East", appendix1.East);
                cmd.Parameters.AddWithValue("@West", appendix1.West);
                cmd.Parameters.AddWithValue("@North", appendix1.North);
                cmd.Parameters.AddWithValue("@South", appendix1.South);
                cmd.Parameters.AddWithValue("@Structure_Type", appendix1.Structure_Type);
                cmd.Parameters.AddWithValue("@Structure_Sub_Type", appendix1.Structure_Sub_Type);
                cmd.Parameters.AddWithValue("@Structure_Count", appendix1.Structure_Count);

                cmd.Parameters.AddWithValue("@Create_By", appendix1.Create_By);


                //@UserID
                cmd.Connection = con;
                con.Open();
                int result = cmd.ExecuteNonQuery();
                //SqlDataAdapter da = new SqlDataAdapter(cmd);
                //da.Fill(dthistory);
                //return dthistory;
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

        public int UpdateAppendix1ALAO(Appendix1Dal appendix1)
        {
            SqlConnection con = Connections2.GetConnection();
            //DataTable dthistory = new DataTable(); 
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Appendix_1_Agri_Child_LAO_Update_LAO";
                cmd.Parameters.AddWithValue("@IDK", appendix1.IDK);
                cmd.Parameters.AddWithValue("@PattadarPassBookID", appendix1.PattadarPassBookID);
                cmd.Parameters.AddWithValue("@PattadarPassBook_FilePath", appendix1.PattadarPassBook_FilePath);
                cmd.Parameters.AddWithValue("@OneBID", appendix1.OneBID);
                cmd.Parameters.AddWithValue("@OneB_FilePath", appendix1.OneB_FilePath);
                cmd.Parameters.AddWithValue("@AdangalID", appendix1.AdangalID);
                cmd.Parameters.AddWithValue("@Adangal_FilePath", appendix1.Adangal_FilePath);
                cmd.Parameters.AddWithValue("@DFormPattaID", appendix1.DFormPattaID);
                cmd.Parameters.AddWithValue("@DFormPatta_FilePath", appendix1.DFormPatta_FilePath);
                cmd.Parameters.AddWithValue("@ECID", appendix1.ECID);
                cmd.Parameters.AddWithValue("@EC_FilePath", appendix1.EC_FilePath);
                cmd.Parameters.AddWithValue("@RegistrationDocumentID", appendix1.RegistrationDocumentID);
                cmd.Parameters.AddWithValue("@RegistrationDocument_FilePath", appendix1.RegistrationDocument_FilePath);
                cmd.Parameters.AddWithValue("@LinkDocumentID", appendix1.LinkDocumentID);
                cmd.Parameters.AddWithValue("@LinkDocument_FilePath", appendix1.LinkDocument_FilePath);
                cmd.Parameters.AddWithValue("@WillID", appendix1.WillID);
                cmd.Parameters.AddWithValue("@Will_FilePath", appendix1.Will_FilePath);
                cmd.Parameters.AddWithValue("@FamilyMemberCertificateID", appendix1.FamilyMemberCertificateID);
                cmd.Parameters.AddWithValue("@FamilyMemberCertificate_FilePath", appendix1.FamilyMemberCertificate_FilePath);

                cmd.Parameters.AddWithValue("@Create_By", appendix1.Create_By);


                //@UserID
                cmd.Connection = con;
                con.Open();
                int result = cmd.ExecuteNonQuery();
                //SqlDataAdapter da = new SqlDataAdapter(cmd);
                //da.Fill(dthistory);
                //return dthistory;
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

        public int UpdateAppendix1BLAO(Appendix1Dal appendix1)
        {
            SqlConnection con = Connections2.GetConnection();
            //DataTable dthistory = new DataTable(); 
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Appendix_1_NonAgri_Child_LAO_Update_LAO";
                cmd.Parameters.AddWithValue("@IDK", appendix1.IDK);
                cmd.Parameters.AddWithValue("@PattadarPassBookID", appendix1.PattadarPassBookID);
                cmd.Parameters.AddWithValue("@PattadarPassBook_FilePath", appendix1.PattadarPassBook_FilePath);
                cmd.Parameters.AddWithValue("@OneBID", appendix1.OneBID);
                cmd.Parameters.AddWithValue("@OneB_FilePath", appendix1.OneB_FilePath);
                cmd.Parameters.AddWithValue("@AdangalID", appendix1.AdangalID);
                cmd.Parameters.AddWithValue("@Adangal_FilePath", appendix1.Adangal_FilePath);
                cmd.Parameters.AddWithValue("@DFormPattaID", appendix1.DFormPattaID);
                cmd.Parameters.AddWithValue("@DFormPatta_FilePath", appendix1.DFormPatta_FilePath);
                cmd.Parameters.AddWithValue("@ECID", appendix1.ECID);
                cmd.Parameters.AddWithValue("@EC_FilePath", appendix1.EC_FilePath);
                cmd.Parameters.AddWithValue("@RegistrationDocumentID", appendix1.RegistrationDocumentID);
                cmd.Parameters.AddWithValue("@RegistrationDocument_FilePath", appendix1.RegistrationDocument_FilePath);
                cmd.Parameters.AddWithValue("@LinkDocumentID", appendix1.LinkDocumentID);
                cmd.Parameters.AddWithValue("@LinkDocument_FilePath", appendix1.LinkDocument_FilePath);
                cmd.Parameters.AddWithValue("@WillID", appendix1.WillID);
                cmd.Parameters.AddWithValue("@Will_FilePath", appendix1.Will_FilePath);
                cmd.Parameters.AddWithValue("@FamilyMemberCertificateID", appendix1.FamilyMemberCertificateID);
                cmd.Parameters.AddWithValue("@FamilyMemberCertificate_FilePath", appendix1.FamilyMemberCertificate_FilePath);

                cmd.Parameters.AddWithValue("@Create_By", appendix1.Create_By);


                //@UserID
                cmd.Connection = con;
                con.Open();
                int result = cmd.ExecuteNonQuery();
                //SqlDataAdapter da = new SqlDataAdapter(cmd);
                //da.Fill(dthistory);
                //return dthistory;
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




        public DataTable GetAGCategory()
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "CO_Category_Master_Get";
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

        #region " Appendix 1A CO Edit "

        public DataSet GetAppendix1ADetailsCOEdit(string ProjectID, string PNID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Appendix_1_Agri_LAO_Get_CO_EDIT";
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                cmd.Parameters.AddWithValue("@PNID", PNID);
                //@ProjectID varchar(50),
                //@PNID varchar(50)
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

        public DataSet GetAppendix1ADetailsDTahEdit(string ProjectID, string PNID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Appendix_1_Agri_LAO_Get_DTAH_EDIT";
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                cmd.Parameters.AddWithValue("@PNID", PNID);
                //@UserID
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

        public DataSet GetAppendix1ADetailsTahEdit(string ProjectID, string PNID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Appendix_1_Agri_LAO_Get_TAH_EDIT";
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                cmd.Parameters.AddWithValue("@PNID", PNID);
                //@UserID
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

        public DataSet GetAppendix1ADetailsLAOEdit(string ProjectID, string PNID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Appendix_1_Agri_LAO_Get_LAO_EDIT";
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                cmd.Parameters.AddWithValue("@PNID", PNID);
                //@UserID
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


        public DataTable UpdateAppendix1ACOEdit(Appendix1Dal appendix1)
        {
            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                //cmd.CommandText = "Appendix_1_Agri_Child_LAO_Update_EDIT";
                cmd.CommandText = "Appendix_1_Agri_Child_LAO_Update_EDIT_New";
                cmd.Parameters.AddWithValue("@Agri_LAO_ChildID", appendix1.Agri_LAO_ChildID);

                cmd.Parameters.AddWithValue("@MandalID", appendix1.MandalID);
                cmd.Parameters.AddWithValue("@VillageID", appendix1.VillageID);
                cmd.Parameters.AddWithValue("@RSR_SurveyNo", appendix1.RSR_SurveyNo);
                cmd.Parameters.AddWithValue("@RSR_TotalExtent", appendix1.RSR_TotalExtent);
                cmd.Parameters.AddWithValue("@RSR_SubDivision", appendix1.RSR_SubDivision);

                cmd.Parameters.AddWithValue("@RSR_SubDivisionExtent", appendix1.RSR_SubDivisionExtent);
                cmd.Parameters.AddWithValue("@ClasificationLand", appendix1.ClasificationLand);
                cmd.Parameters.AddWithValue("@LandTypeID", appendix1.LandTypeID);
                cmd.Parameters.AddWithValue("@KhataNo", appendix1.KhataNo);
                cmd.Parameters.AddWithValue("@AadharNo", appendix1.AadharNo);
                cmd.Parameters.AddWithValue("@NameOfPattadhar", appendix1.NameOfPattadhar);
                cmd.Parameters.AddWithValue("@Father_HusbandName", appendix1.Father_HusbandName);
                cmd.Parameters.AddWithValue("@Mobile_Number", appendix1.Mobile_Number);
                cmd.Parameters.AddWithValue("@PattadharExtent", appendix1.PattadharExtent);
                cmd.Parameters.AddWithValue("@ExtentSelection", appendix1.ExtentSelection);
                cmd.Parameters.AddWithValue("@AreaUnderRequisition", appendix1.AreaUnderRequisition);

                cmd.Parameters.AddWithValue("@East", appendix1.East);
                cmd.Parameters.AddWithValue("@West", appendix1.West);
                cmd.Parameters.AddWithValue("@North", appendix1.North);
                cmd.Parameters.AddWithValue("@South", appendix1.South);

                cmd.Parameters.AddWithValue("@Structure_Type", appendix1.Structure_Type);
                cmd.Parameters.AddWithValue("@Structure_Sub_Type", appendix1.Structure_Sub_Type);
                cmd.Parameters.AddWithValue("@Structure_Count", appendix1.Structure_Count);


                cmd.Parameters.AddWithValue("@PattadarPassBookID", appendix1.PattadarPassBookID);
                cmd.Parameters.AddWithValue("@PattadarPassBook_FilePath", appendix1.PattadarPassBook_FilePath);
                cmd.Parameters.AddWithValue("@OneBID", appendix1.OneBID);
                cmd.Parameters.AddWithValue("@OneB_FilePath", appendix1.OneB_FilePath);
                cmd.Parameters.AddWithValue("@AdangalID", appendix1.AdangalID);
                cmd.Parameters.AddWithValue("@Adangal_FilePath", appendix1.Adangal_FilePath);
                cmd.Parameters.AddWithValue("@DFormPattaID", appendix1.DFormPattaID);
                cmd.Parameters.AddWithValue("@DFormPatta_FilePath", appendix1.DFormPatta_FilePath);
                cmd.Parameters.AddWithValue("@ECID", appendix1.ECID);
                cmd.Parameters.AddWithValue("@EC_FilePath", appendix1.EC_FilePath);
                cmd.Parameters.AddWithValue("@RegistrationDocumentID", appendix1.RegistrationDocumentID);
                cmd.Parameters.AddWithValue("@RegistrationDocument_FilePath", appendix1.RegistrationDocument_FilePath);
                cmd.Parameters.AddWithValue("@LinkDocumentID", appendix1.LinkDocumentID);
                cmd.Parameters.AddWithValue("@LinkDocument_FilePath", appendix1.LinkDocument_FilePath);
                cmd.Parameters.AddWithValue("@WillID", appendix1.WillID);
                cmd.Parameters.AddWithValue("@Will_FilePath", appendix1.Will_FilePath);
                cmd.Parameters.AddWithValue("@FamilyMemberCertificateID", appendix1.FamilyMemberCertificateID);
                cmd.Parameters.AddWithValue("@FamilyMemberCertificate_FilePath", appendix1.FamilyMemberCertificate_FilePath);

                cmd.Parameters.AddWithValue("@Create_By", appendix1.Create_By);

                cmd.Parameters.AddWithValue("@Req_Number", appendix1.Req_Number);
                cmd.Parameters.AddWithValue("@PNID", appendix1.PNID);
                //@PNID

                cmd.Parameters.AddWithValue("@PattadarPassBook_DocNo", appendix1.PattadarPassBook_DocNo);
                if (!string.IsNullOrEmpty(appendix1.PattadarPassBook_DocDate))
                {
                    cmd.Parameters.AddWithValue("@PattadarPassBook_DocDate", appendix1.PattadarPassBook_DocDate);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@PattadarPassBook_DocDate", DBNull.Value);
                }
                cmd.Parameters.AddWithValue("@OneB_DocNo", appendix1.OneB_DocNo);
                if (!string.IsNullOrEmpty(appendix1.OneB_DocDate))
                {
                    cmd.Parameters.AddWithValue("@OneB_DocDate", appendix1.OneB_DocDate);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@OneB_DocDate", DBNull.Value);
                }
                cmd.Parameters.AddWithValue("@Adangal_DocNo", appendix1.Adangal_DocNo);
                if (!string.IsNullOrEmpty(appendix1.Adangal_DocDate))
                {
                    cmd.Parameters.AddWithValue("@Adangal_DocDate", appendix1.Adangal_DocDate);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@Adangal_DocDate", DBNull.Value);
                }
                cmd.Parameters.AddWithValue("@DFormPatta_DocNo", appendix1.DFormPatta_DocNo);
                if (!string.IsNullOrEmpty(appendix1.DFormPatta_DocDate))
                {
                    cmd.Parameters.AddWithValue("@DFormPatta_DocDate", appendix1.DFormPatta_DocDate);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@DFormPatta_DocDate", DBNull.Value);
                }
                cmd.Parameters.AddWithValue("@EC_DocNo", appendix1.EC_DocNo);
                if (!string.IsNullOrEmpty(appendix1.EC_DocDate))
                {
                    cmd.Parameters.AddWithValue("@EC_DocDate", appendix1.EC_DocDate);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@EC_DocDate", DBNull.Value);
                }
                cmd.Parameters.AddWithValue("@RegistrationDocument_DocNo", appendix1.RegistrationDocument_DocNo);
                if (!string.IsNullOrEmpty(appendix1.RegistrationDocument_DocDate))
                {
                    cmd.Parameters.AddWithValue("@RegistrationDocument_DocDate", appendix1.RegistrationDocument_DocDate);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@RegistrationDocument_DocDate", DBNull.Value);
                }
                cmd.Parameters.AddWithValue("@LinkDocument_DocNo", appendix1.LinkDocument_DocNo);
                if (!string.IsNullOrEmpty(appendix1.LinkDocument_DocDate))
                {
                    cmd.Parameters.AddWithValue("@LinkDocument_DocDate", appendix1.LinkDocument_DocDate);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@LinkDocument_DocDate", DBNull.Value);
                }
                cmd.Parameters.AddWithValue("@Will_DocNo", appendix1.Will_DocNo);
                if (!string.IsNullOrEmpty(appendix1.Will_DocDate))
                {
                    cmd.Parameters.AddWithValue("@Will_DocDate", appendix1.Will_DocDate);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@Will_DocDate", DBNull.Value);
                }
                cmd.Parameters.AddWithValue("@FamilyMemberCertificate_DocNo", appendix1.FamilyMemberCertificate_DocNo);
                if (!string.IsNullOrEmpty(appendix1.FamilyMemberCertificate_DocDate))
                {
                    cmd.Parameters.AddWithValue("@FamilyMemberCertificate_DocDate", appendix1.FamilyMemberCertificate_DocDate);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@FamilyMemberCertificate_DocDate", DBNull.Value);
                }

                // New Added on 18/01/2023 by Rambabu
                cmd.Parameters.AddWithValue("@ProjectID", appendix1.ProjectID);
                cmd.Parameters.AddWithValue("@Agri_SubDiv_Type", appendix1.Agri_SubDiv_Type);
                cmd.Parameters.AddWithValue("@Agri_Int_Parties_Type", appendix1.Agri_Int_Parties_Type);
                // End
                cmd.Connection = con;
                con.Open();
                //int result = cmd.ExecuteNonQuery();

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
                //return result;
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

        public DataTable UpdateAppendix1ACOEditNew(Appendix1Dal appendix1)
        {
            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                //cmd.CommandText = "Appendix_1_Agri_Child_LAO_Update_EDIT";
                //cmd.CommandText = "Appendix_1_Agri_Child_LAO_Update_EDIT_New";
                cmd.CommandText = "Appendix_1_Agri_Child_LAO_Update_EDIT_New_2";
                cmd.Parameters.AddWithValue("@Agri_LAO_ChildID", appendix1.Agri_LAO_ChildID);

                cmd.Parameters.AddWithValue("@MandalID", appendix1.MandalID);
                cmd.Parameters.AddWithValue("@VillageID", appendix1.VillageID);
                cmd.Parameters.AddWithValue("@RSR_SurveyNo", appendix1.RSR_SurveyNo);
                cmd.Parameters.AddWithValue("@RSR_TotalExtent", appendix1.RSR_TotalExtent);
                cmd.Parameters.AddWithValue("@RSR_SubDivision", appendix1.RSR_SubDivision);

                cmd.Parameters.AddWithValue("@RSR_SubDivisionExtent", appendix1.RSR_SubDivisionExtent);
                cmd.Parameters.AddWithValue("@ClasificationLand", appendix1.ClasificationLand);
                cmd.Parameters.AddWithValue("@LandTypeID", appendix1.LandTypeID);
                cmd.Parameters.AddWithValue("@KhataNo", appendix1.KhataNo);
                cmd.Parameters.AddWithValue("@AadharNo", appendix1.AadharNo);
                cmd.Parameters.AddWithValue("@NameOfPattadhar", appendix1.NameOfPattadhar);
                cmd.Parameters.AddWithValue("@Father_HusbandName", appendix1.Father_HusbandName);
                cmd.Parameters.AddWithValue("@Mobile_Number", appendix1.Mobile_Number);
                cmd.Parameters.AddWithValue("@PattadharExtent", appendix1.PattadharExtent);
                cmd.Parameters.AddWithValue("@ExtentSelection", appendix1.ExtentSelection);
                cmd.Parameters.AddWithValue("@AreaUnderRequisition", appendix1.AreaUnderRequisition);

                cmd.Parameters.AddWithValue("@East", appendix1.East);
                cmd.Parameters.AddWithValue("@West", appendix1.West);
                cmd.Parameters.AddWithValue("@North", appendix1.North);
                cmd.Parameters.AddWithValue("@South", appendix1.South);

                cmd.Parameters.AddWithValue("@Structure_Type", appendix1.Structure_Type);
                cmd.Parameters.AddWithValue("@Structure_Sub_Type", appendix1.Structure_Sub_Type);
                cmd.Parameters.AddWithValue("@Structure_Count", appendix1.Structure_Count);


                cmd.Parameters.AddWithValue("@PattadarPassBookID", appendix1.PattadarPassBookID);
                cmd.Parameters.AddWithValue("@PattadarPassBook_FilePath", appendix1.PattadarPassBook_FilePath);
                cmd.Parameters.AddWithValue("@OneBID", appendix1.OneBID);
                cmd.Parameters.AddWithValue("@OneB_FilePath", appendix1.OneB_FilePath);
                cmd.Parameters.AddWithValue("@AdangalID", appendix1.AdangalID);
                cmd.Parameters.AddWithValue("@Adangal_FilePath", appendix1.Adangal_FilePath);
                cmd.Parameters.AddWithValue("@DFormPattaID", appendix1.DFormPattaID);
                cmd.Parameters.AddWithValue("@DFormPatta_FilePath", appendix1.DFormPatta_FilePath);
                cmd.Parameters.AddWithValue("@ECID", appendix1.ECID);
                cmd.Parameters.AddWithValue("@EC_FilePath", appendix1.EC_FilePath);
                cmd.Parameters.AddWithValue("@RegistrationDocumentID", appendix1.RegistrationDocumentID);
                cmd.Parameters.AddWithValue("@RegistrationDocument_FilePath", appendix1.RegistrationDocument_FilePath);
                cmd.Parameters.AddWithValue("@LinkDocumentID", appendix1.LinkDocumentID);
                cmd.Parameters.AddWithValue("@LinkDocument_FilePath", appendix1.LinkDocument_FilePath);
                cmd.Parameters.AddWithValue("@WillID", appendix1.WillID);
                cmd.Parameters.AddWithValue("@Will_FilePath", appendix1.Will_FilePath);
                cmd.Parameters.AddWithValue("@FamilyMemberCertificateID", appendix1.FamilyMemberCertificateID);
                cmd.Parameters.AddWithValue("@FamilyMemberCertificate_FilePath", appendix1.FamilyMemberCertificate_FilePath);

                cmd.Parameters.AddWithValue("@Create_By", appendix1.Create_By);

                cmd.Parameters.AddWithValue("@Req_Number", appendix1.Req_Number);
                cmd.Parameters.AddWithValue("@PNID", appendix1.PNID);
                //@PNID

                cmd.Parameters.AddWithValue("@PattadarPassBook_DocNo", appendix1.PattadarPassBook_DocNo);
                if (!string.IsNullOrEmpty(appendix1.PattadarPassBook_DocDate))
                {
                    cmd.Parameters.AddWithValue("@PattadarPassBook_DocDate", appendix1.PattadarPassBook_DocDate);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@PattadarPassBook_DocDate", DBNull.Value);
                }
                cmd.Parameters.AddWithValue("@OneB_DocNo", appendix1.OneB_DocNo);
                if (!string.IsNullOrEmpty(appendix1.OneB_DocDate))
                {
                    cmd.Parameters.AddWithValue("@OneB_DocDate", appendix1.OneB_DocDate);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@OneB_DocDate", DBNull.Value);
                }
                cmd.Parameters.AddWithValue("@Adangal_DocNo", appendix1.Adangal_DocNo);
                if (!string.IsNullOrEmpty(appendix1.Adangal_DocDate))
                {
                    cmd.Parameters.AddWithValue("@Adangal_DocDate", appendix1.Adangal_DocDate);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@Adangal_DocDate", DBNull.Value);
                }
                cmd.Parameters.AddWithValue("@DFormPatta_DocNo", appendix1.DFormPatta_DocNo);
                if (!string.IsNullOrEmpty(appendix1.DFormPatta_DocDate))
                {
                    cmd.Parameters.AddWithValue("@DFormPatta_DocDate", appendix1.DFormPatta_DocDate);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@DFormPatta_DocDate", DBNull.Value);
                }
                cmd.Parameters.AddWithValue("@EC_DocNo", appendix1.EC_DocNo);
                if (!string.IsNullOrEmpty(appendix1.EC_DocDate))
                {
                    cmd.Parameters.AddWithValue("@EC_DocDate", appendix1.EC_DocDate);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@EC_DocDate", DBNull.Value);
                }
                cmd.Parameters.AddWithValue("@RegistrationDocument_DocNo", appendix1.RegistrationDocument_DocNo);
                if (!string.IsNullOrEmpty(appendix1.RegistrationDocument_DocDate))
                {
                    cmd.Parameters.AddWithValue("@RegistrationDocument_DocDate", appendix1.RegistrationDocument_DocDate);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@RegistrationDocument_DocDate", DBNull.Value);
                }
                cmd.Parameters.AddWithValue("@LinkDocument_DocNo", appendix1.LinkDocument_DocNo);
                if (!string.IsNullOrEmpty(appendix1.LinkDocument_DocDate))
                {
                    cmd.Parameters.AddWithValue("@LinkDocument_DocDate", appendix1.LinkDocument_DocDate);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@LinkDocument_DocDate", DBNull.Value);
                }
                cmd.Parameters.AddWithValue("@Will_DocNo", appendix1.Will_DocNo);
                if (!string.IsNullOrEmpty(appendix1.Will_DocDate))
                {
                    cmd.Parameters.AddWithValue("@Will_DocDate", appendix1.Will_DocDate);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@Will_DocDate", DBNull.Value);
                }
                cmd.Parameters.AddWithValue("@FamilyMemberCertificate_DocNo", appendix1.FamilyMemberCertificate_DocNo);
                if (!string.IsNullOrEmpty(appendix1.FamilyMemberCertificate_DocDate))
                {
                    cmd.Parameters.AddWithValue("@FamilyMemberCertificate_DocDate", appendix1.FamilyMemberCertificate_DocDate);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@FamilyMemberCertificate_DocDate", DBNull.Value);
                }

                // New Added on 18/01/2023 by Rambabu
                cmd.Parameters.AddWithValue("@ProjectID", appendix1.ProjectID);
                cmd.Parameters.AddWithValue("@Agri_SubDiv_Type", appendix1.Agri_SubDiv_Type);
                cmd.Parameters.AddWithValue("@Agri_Int_Parties_Type", appendix1.Agri_Int_Parties_Type);

                cmd.Parameters.AddWithValue("@Agri_SubD_Intere_Part", appendix1.Agri_SubD_Intere_Part);
                cmd.Parameters.AddWithValue("@Subdiv_Flag", appendix1.Subdiv_Flag);
                cmd.Parameters.AddWithValue("@InterestedParty_Flag", appendix1.InterestedParty_Flag);
                cmd.Parameters.AddWithValue("@Subdiv_InterestedParty_Flag", appendix1.Subdiv_InterestedParty_Flag);
                cmd.Parameters.AddWithValue("@Sub_Division_FilePath", appendix1.Sub_Division_FilePath);




                //,@Agri_SubD_Intere_Part Agri_SubDivision_Interested_Parties_Type readonly
                // , @Subdiv_Flag char(1)
                // , @InterestedParty_Flag char(1)
                // , @Subdiv_InterestedParty_Flag  char(1)

                // End
                cmd.Connection = con;
                con.Open();
                //int result = cmd.ExecuteNonQuery();

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
                //return result;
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

        public DataTable SaveAppendix1ASubDivParty(Appendix1Dal appendix1)
        {
            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Agri_SubDivisions_Objections_Insert";
                cmd.Parameters.AddWithValue("@Agri_LAO_ChildID", appendix1.Agri_LAO_ChildID);


                //if (appendix1.Agri_SubDiv_Type != null && appendix1.Agri_SubDiv_Type.Rows.Count > 0)
                //{
                cmd.Parameters.AddWithValue("@Agri_SubDiv_Type", appendix1.Agri_SubDiv_Type);
                //}
                //else
                //{
                //    cmd.Parameters.AddWithValue("@Agri_SubDiv_Type", DBNull.Value);
                //}
                //if (appendix1.Agri_Int_Parties_Type != null && appendix1.Agri_Int_Parties_Type.Rows.Count > 0)
                //{
                cmd.Parameters.AddWithValue("@Agri_Int_Parties_Type", appendix1.Agri_Int_Parties_Type);
                //}
                //else
                //{
                //    cmd.Parameters.AddWithValue("@Agri_Int_Parties_Type", DBNull.Value);
                //}

                cmd.Parameters.AddWithValue("@Create_By", appendix1.Create_By);
                cmd.Parameters.AddWithValue("@ProjectID", appendix1.ProjectID);
                cmd.Parameters.AddWithValue("@Registration_ID", appendix1.RequisitionNo);
                //@ProjectID varchar(75) = null,
                //@Registration_ID varchar(75) = null

                //@UserID
                cmd.Connection = con;
                con.Open();
                //int result = cmd.ExecuteNonQuery();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
                //return result;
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

        public DataSet GetAppendix1ASubDivInterestedPartyDetails(string Agri_LAO_Child_ID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Agri_SubDivision_Interested_Parties_Get";
                cmd.Parameters.AddWithValue("@Agri_LAO_Child_ID", Agri_LAO_Child_ID);
                //@UserID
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

        public DataTable GetAppendix1ASIDetails(string Agri_LAO_Child_ID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Appendix_1_Agri_Child_LAO_Update_EDIT_New_2";
                cmd.Parameters.AddWithValue("@Agri_LAO_ChildID", Agri_LAO_Child_ID);
                //@UserID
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


        //        Get_Appendix_1_Agri_Child_LAO_Update_EDIT_New_2]
        //(@Agri_LAO_ChildID int)




        //Appendix_1_Agri_LAO_Get_LAO_EDIT
        //Appendix_1_Agri_LAO_Get_TAH_EDIT
        //Appendix_1_Agri_LAO_Get_DTAH_EDIT
        //Appendix_1_Agri_Child_LAO_Update_EDIT
        //Appendix_1_Agri_LAO_Get_CO_EDIT






        #endregion


        #region " Appendix 1B CO Edit "


        public DataSet GetAppendix1BDetailsCOEdit(string ProjectID, string PNID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Appendix_1_NonAgri_LAO_Get_CO_EDIT";
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                cmd.Parameters.AddWithValue("@PNID", PNID);
                //@UserID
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

        public DataSet GetAppendix1BDetailsDTahEdit(string ProjectID, string PNID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Appendix_1_NonAgri_LAO_Get_DTAH_EDIT";
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                cmd.Parameters.AddWithValue("@PNID", PNID);
                //@UserID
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

        public DataSet GetAppendix1BDetailsTahEdit(string ProjectID, string PNID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Appendix_1_NonAgri_LAO_Get_TAH_EDIT";
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                cmd.Parameters.AddWithValue("@PNID", PNID);
                //@UserID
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

        public DataSet GetAppendix1BDetailsLAOEdit(string ProjectID, string PNID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Appendix_1_NonAgri_LAO_Get_LAO_EDIT";
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                cmd.Parameters.AddWithValue("@PNID", PNID);
                //@UserID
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


        public DataTable UpdateAppendix1BCOEdit(Appendix1Dal appendix1)
        {
            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                //cmd.CommandText = "Appendix_1_NonAgri_Child_LAO_Update_EDIT";
                cmd.CommandText = "Appendix_1_NonAgri_Child_LAO_Update_EDIT_New";
                cmd.Parameters.AddWithValue("@NonAgri_LAO_ChildID", appendix1.Agri_LAO_ChildID);
                cmd.Parameters.AddWithValue("@MandalID", appendix1.MandalID);
                cmd.Parameters.AddWithValue("@VillageID", appendix1.VillageID);
                cmd.Parameters.AddWithValue("@RSR_SurveyNo", appendix1.RSR_SurveyNo);
                cmd.Parameters.AddWithValue("@RSR_TotalExtent", appendix1.RSR_TotalExtent);
                cmd.Parameters.AddWithValue("@RSR_SubDivision", appendix1.RSR_SubDivision);
                cmd.Parameters.AddWithValue("@RSR_SubDivisionExtent", appendix1.RSR_SubDivisionExtent);
                cmd.Parameters.AddWithValue("@ClasificationLand", appendix1.ClasificationLand);
                cmd.Parameters.AddWithValue("@LandTypeID", DBNull.Value);
                cmd.Parameters.AddWithValue("@KhataNo", appendix1.KhataNo);
                cmd.Parameters.AddWithValue("@AadharNo", appendix1.AadharNo);
                cmd.Parameters.AddWithValue("@NameOfPattadhar", appendix1.NameOfPattadhar);
                cmd.Parameters.AddWithValue("@Father_HusbandName", appendix1.Father_HusbandName);
                cmd.Parameters.AddWithValue("@Mobile_Number", appendix1.Mobile_Number);
                cmd.Parameters.AddWithValue("@PattadharExtent", appendix1.PattadharExtent);
                cmd.Parameters.AddWithValue("@ExtentSelection", appendix1.ExtentSelection);
                cmd.Parameters.AddWithValue("@AreaUnderRequisition", appendix1.AreaUnderRequisition);
                cmd.Parameters.AddWithValue("@East", appendix1.East);
                cmd.Parameters.AddWithValue("@West", appendix1.West);
                cmd.Parameters.AddWithValue("@North", appendix1.North);
                cmd.Parameters.AddWithValue("@South", appendix1.South);
                cmd.Parameters.AddWithValue("@Structure_Type", appendix1.Structure_Type);
                cmd.Parameters.AddWithValue("@Structure_Sub_Type", appendix1.Structure_Sub_Type);
                cmd.Parameters.AddWithValue("@Structure_Count", appendix1.Structure_Count);
                cmd.Parameters.AddWithValue("@PattadarPassBookID", appendix1.PattadarPassBookID);
                cmd.Parameters.AddWithValue("@PattadarPassBook_FilePath", appendix1.PattadarPassBook_FilePath);
                cmd.Parameters.AddWithValue("@OneBID", appendix1.OneBID);
                cmd.Parameters.AddWithValue("@OneB_FilePath", appendix1.OneB_FilePath);
                cmd.Parameters.AddWithValue("@AdangalID", appendix1.AdangalID);
                cmd.Parameters.AddWithValue("@Adangal_FilePath", appendix1.Adangal_FilePath);
                cmd.Parameters.AddWithValue("@DFormPattaID", appendix1.DFormPattaID);
                cmd.Parameters.AddWithValue("@DFormPatta_FilePath", appendix1.DFormPatta_FilePath);
                cmd.Parameters.AddWithValue("@ECID", appendix1.ECID);
                cmd.Parameters.AddWithValue("@EC_FilePath", appendix1.EC_FilePath);
                cmd.Parameters.AddWithValue("@RegistrationDocumentID", appendix1.RegistrationDocumentID);
                cmd.Parameters.AddWithValue("@RegistrationDocument_FilePath", appendix1.RegistrationDocument_FilePath);
                cmd.Parameters.AddWithValue("@LinkDocumentID", appendix1.LinkDocumentID);
                cmd.Parameters.AddWithValue("@LinkDocument_FilePath", appendix1.LinkDocument_FilePath);
                cmd.Parameters.AddWithValue("@WillID", appendix1.WillID);
                cmd.Parameters.AddWithValue("@Will_FilePath", appendix1.Will_FilePath);
                cmd.Parameters.AddWithValue("@FamilyMemberCertificateID", appendix1.FamilyMemberCertificateID);
                cmd.Parameters.AddWithValue("@FamilyMemberCertificate_FilePath", appendix1.FamilyMemberCertificate_FilePath);
                cmd.Parameters.AddWithValue("@Create_By", appendix1.Create_By);

                cmd.Parameters.AddWithValue("@Req_Number", appendix1.Req_Number);
                cmd.Parameters.AddWithValue("@PNID", appendix1.PNID);

                cmd.Parameters.AddWithValue("@PattadarPassBook_DocNo", appendix1.PattadarPassBook_DocNo);
                if (!string.IsNullOrEmpty(appendix1.PattadarPassBook_DocDate))
                {
                    cmd.Parameters.AddWithValue("@PattadarPassBook_DocDate", appendix1.PattadarPassBook_DocDate);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@PattadarPassBook_DocDate", DBNull.Value);
                }
                cmd.Parameters.AddWithValue("@OneB_DocNo", appendix1.OneB_DocNo);
                if (!string.IsNullOrEmpty(appendix1.OneB_DocDate))
                {
                    cmd.Parameters.AddWithValue("@OneB_DocDate", appendix1.OneB_DocDate);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@OneB_DocDate", DBNull.Value);
                }
                cmd.Parameters.AddWithValue("@Adangal_DocNo", appendix1.Adangal_DocNo);
                if (!string.IsNullOrEmpty(appendix1.Adangal_DocDate))
                {
                    cmd.Parameters.AddWithValue("@Adangal_DocDate", appendix1.Adangal_DocDate);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@Adangal_DocDate", DBNull.Value);
                }
                cmd.Parameters.AddWithValue("@DFormPatta_DocNo", appendix1.DFormPatta_DocNo);
                if (!string.IsNullOrEmpty(appendix1.DFormPatta_DocDate))
                {
                    cmd.Parameters.AddWithValue("@DFormPatta_DocDate", appendix1.DFormPatta_DocDate);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@DFormPatta_DocDate", DBNull.Value);
                }
                cmd.Parameters.AddWithValue("@EC_DocNo", appendix1.EC_DocNo);
                if (!string.IsNullOrEmpty(appendix1.EC_DocDate))
                {
                    cmd.Parameters.AddWithValue("@EC_DocDate", appendix1.EC_DocDate);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@EC_DocDate", DBNull.Value);
                }
                cmd.Parameters.AddWithValue("@RegistrationDocument_DocNo", appendix1.RegistrationDocument_DocNo);
                if (!string.IsNullOrEmpty(appendix1.RegistrationDocument_DocDate))
                {
                    cmd.Parameters.AddWithValue("@RegistrationDocument_DocDate", appendix1.RegistrationDocument_DocDate);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@RegistrationDocument_DocDate", DBNull.Value);
                }
                cmd.Parameters.AddWithValue("@LinkDocument_DocNo", appendix1.LinkDocument_DocNo);
                if (!string.IsNullOrEmpty(appendix1.LinkDocument_DocDate))
                {
                    cmd.Parameters.AddWithValue("@LinkDocument_DocDate", appendix1.LinkDocument_DocDate);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@LinkDocument_DocDate", DBNull.Value);
                }
                cmd.Parameters.AddWithValue("@Will_DocNo", appendix1.Will_DocNo);
                if (!string.IsNullOrEmpty(appendix1.Will_DocDate))
                {
                    cmd.Parameters.AddWithValue("@Will_DocDate", appendix1.Will_DocDate);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@Will_DocDate", DBNull.Value);
                }
                cmd.Parameters.AddWithValue("@FamilyMemberCertificate_DocNo", appendix1.FamilyMemberCertificate_DocNo);
                if (!string.IsNullOrEmpty(appendix1.FamilyMemberCertificate_DocDate))
                {
                    cmd.Parameters.AddWithValue("@FamilyMemberCertificate_DocDate", appendix1.FamilyMemberCertificate_DocDate);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@FamilyMemberCertificate_DocDate", DBNull.Value);
                }

                cmd.Parameters.AddWithValue("@NonAgri_SubDiv_Type", appendix1.Agri_SubDiv_Type);
                cmd.Parameters.AddWithValue("@NonAgri_Int_Parties_Type", appendix1.Agri_Int_Parties_Type);
                cmd.Parameters.AddWithValue("@ProjectID", appendix1.ProjectID);


                //@UserID
                cmd.Connection = con;
                con.Open();
                //int result = cmd.ExecuteNonQuery();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
                //return result;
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

        public DataTable UpdateAppendix1BCOEditNew(Appendix1Dal appendix1)
        {
            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                //cmd.CommandText = "Appendix_1_NonAgri_Child_LAO_Update_EDIT";
                //cmd.CommandText = "Appendix_1_NonAgri_Child_LAO_Update_EDIT_New";
                cmd.CommandText = "Appendix_1_NonAgri_Child_LAO_Update_EDIT_New_2";

                cmd.Parameters.AddWithValue("@NonAgri_LAO_ChildID", appendix1.Agri_LAO_ChildID);
                cmd.Parameters.AddWithValue("@MandalID", appendix1.MandalID);
                cmd.Parameters.AddWithValue("@VillageID", appendix1.VillageID);
                cmd.Parameters.AddWithValue("@RSR_SurveyNo", appendix1.RSR_SurveyNo);
                cmd.Parameters.AddWithValue("@RSR_TotalExtent", appendix1.RSR_TotalExtent);
                cmd.Parameters.AddWithValue("@RSR_SubDivision", appendix1.RSR_SubDivision);
                cmd.Parameters.AddWithValue("@RSR_SubDivisionExtent", appendix1.RSR_SubDivisionExtent);
                cmd.Parameters.AddWithValue("@ClasificationLand", appendix1.ClasificationLand);
                cmd.Parameters.AddWithValue("@LandTypeID", DBNull.Value);
                cmd.Parameters.AddWithValue("@KhataNo", appendix1.KhataNo);
                cmd.Parameters.AddWithValue("@AadharNo", appendix1.AadharNo);
                cmd.Parameters.AddWithValue("@NameOfPattadhar", appendix1.NameOfPattadhar);
                cmd.Parameters.AddWithValue("@Father_HusbandName", appendix1.Father_HusbandName);
                cmd.Parameters.AddWithValue("@Mobile_Number", appendix1.Mobile_Number);
                cmd.Parameters.AddWithValue("@PattadharExtent", appendix1.PattadharExtent);
                cmd.Parameters.AddWithValue("@ExtentSelection", appendix1.ExtentSelection);
                cmd.Parameters.AddWithValue("@AreaUnderRequisition", appendix1.AreaUnderRequisition);
                cmd.Parameters.AddWithValue("@East", appendix1.East);
                cmd.Parameters.AddWithValue("@West", appendix1.West);
                cmd.Parameters.AddWithValue("@North", appendix1.North);
                cmd.Parameters.AddWithValue("@South", appendix1.South);
                cmd.Parameters.AddWithValue("@Structure_Type", appendix1.Structure_Type);
                cmd.Parameters.AddWithValue("@Structure_Sub_Type", appendix1.Structure_Sub_Type);
                cmd.Parameters.AddWithValue("@Structure_Count", appendix1.Structure_Count);
                cmd.Parameters.AddWithValue("@PattadarPassBookID", appendix1.PattadarPassBookID);
                cmd.Parameters.AddWithValue("@PattadarPassBook_FilePath", appendix1.PattadarPassBook_FilePath);
                cmd.Parameters.AddWithValue("@OneBID", appendix1.OneBID);
                cmd.Parameters.AddWithValue("@OneB_FilePath", appendix1.OneB_FilePath);
                cmd.Parameters.AddWithValue("@AdangalID", appendix1.AdangalID);
                cmd.Parameters.AddWithValue("@Adangal_FilePath", appendix1.Adangal_FilePath);
                cmd.Parameters.AddWithValue("@DFormPattaID", appendix1.DFormPattaID);
                cmd.Parameters.AddWithValue("@DFormPatta_FilePath", appendix1.DFormPatta_FilePath);
                cmd.Parameters.AddWithValue("@ECID", appendix1.ECID);
                cmd.Parameters.AddWithValue("@EC_FilePath", appendix1.EC_FilePath);
                cmd.Parameters.AddWithValue("@RegistrationDocumentID", appendix1.RegistrationDocumentID);
                cmd.Parameters.AddWithValue("@RegistrationDocument_FilePath", appendix1.RegistrationDocument_FilePath);
                cmd.Parameters.AddWithValue("@LinkDocumentID", appendix1.LinkDocumentID);
                cmd.Parameters.AddWithValue("@LinkDocument_FilePath", appendix1.LinkDocument_FilePath);
                cmd.Parameters.AddWithValue("@WillID", appendix1.WillID);
                cmd.Parameters.AddWithValue("@Will_FilePath", appendix1.Will_FilePath);
                cmd.Parameters.AddWithValue("@FamilyMemberCertificateID", appendix1.FamilyMemberCertificateID);
                cmd.Parameters.AddWithValue("@FamilyMemberCertificate_FilePath", appendix1.FamilyMemberCertificate_FilePath);
                cmd.Parameters.AddWithValue("@Create_By", appendix1.Create_By);

                cmd.Parameters.AddWithValue("@Req_Number", appendix1.Req_Number);
                cmd.Parameters.AddWithValue("@PNID", appendix1.PNID);

                cmd.Parameters.AddWithValue("@PattadarPassBook_DocNo", appendix1.PattadarPassBook_DocNo);
                if (!string.IsNullOrEmpty(appendix1.PattadarPassBook_DocDate))
                {
                    cmd.Parameters.AddWithValue("@PattadarPassBook_DocDate", appendix1.PattadarPassBook_DocDate);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@PattadarPassBook_DocDate", DBNull.Value);
                }
                cmd.Parameters.AddWithValue("@OneB_DocNo", appendix1.OneB_DocNo);
                if (!string.IsNullOrEmpty(appendix1.OneB_DocDate))
                {
                    cmd.Parameters.AddWithValue("@OneB_DocDate", appendix1.OneB_DocDate);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@OneB_DocDate", DBNull.Value);
                }
                cmd.Parameters.AddWithValue("@Adangal_DocNo", appendix1.Adangal_DocNo);
                if (!string.IsNullOrEmpty(appendix1.Adangal_DocDate))
                {
                    cmd.Parameters.AddWithValue("@Adangal_DocDate", appendix1.Adangal_DocDate);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@Adangal_DocDate", DBNull.Value);
                }
                cmd.Parameters.AddWithValue("@DFormPatta_DocNo", appendix1.DFormPatta_DocNo);
                if (!string.IsNullOrEmpty(appendix1.DFormPatta_DocDate))
                {
                    cmd.Parameters.AddWithValue("@DFormPatta_DocDate", appendix1.DFormPatta_DocDate);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@DFormPatta_DocDate", DBNull.Value);
                }
                cmd.Parameters.AddWithValue("@EC_DocNo", appendix1.EC_DocNo);
                if (!string.IsNullOrEmpty(appendix1.EC_DocDate))
                {
                    cmd.Parameters.AddWithValue("@EC_DocDate", appendix1.EC_DocDate);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@EC_DocDate", DBNull.Value);
                }
                cmd.Parameters.AddWithValue("@RegistrationDocument_DocNo", appendix1.RegistrationDocument_DocNo);
                if (!string.IsNullOrEmpty(appendix1.RegistrationDocument_DocDate))
                {
                    cmd.Parameters.AddWithValue("@RegistrationDocument_DocDate", appendix1.RegistrationDocument_DocDate);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@RegistrationDocument_DocDate", DBNull.Value);
                }
                cmd.Parameters.AddWithValue("@LinkDocument_DocNo", appendix1.LinkDocument_DocNo);
                if (!string.IsNullOrEmpty(appendix1.LinkDocument_DocDate))
                {
                    cmd.Parameters.AddWithValue("@LinkDocument_DocDate", appendix1.LinkDocument_DocDate);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@LinkDocument_DocDate", DBNull.Value);
                }
                cmd.Parameters.AddWithValue("@Will_DocNo", appendix1.Will_DocNo);
                if (!string.IsNullOrEmpty(appendix1.Will_DocDate))
                {
                    cmd.Parameters.AddWithValue("@Will_DocDate", appendix1.Will_DocDate);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@Will_DocDate", DBNull.Value);
                }
                cmd.Parameters.AddWithValue("@FamilyMemberCertificate_DocNo", appendix1.FamilyMemberCertificate_DocNo);
                if (!string.IsNullOrEmpty(appendix1.FamilyMemberCertificate_DocDate))
                {
                    cmd.Parameters.AddWithValue("@FamilyMemberCertificate_DocDate", appendix1.FamilyMemberCertificate_DocDate);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@FamilyMemberCertificate_DocDate", DBNull.Value);
                }

                cmd.Parameters.AddWithValue("@NonAgri_SubDiv_Type", appendix1.Agri_SubDiv_Type);
                cmd.Parameters.AddWithValue("@NonAgri_Int_Parties_Type", appendix1.Agri_Int_Parties_Type);
                cmd.Parameters.AddWithValue("@ProjectID", appendix1.ProjectID);

                cmd.Parameters.AddWithValue("@NonAgri_SubD_Intere_Part", appendix1.Agri_SubD_Intere_Part);
                cmd.Parameters.AddWithValue("@Subdiv_Flag", appendix1.Subdiv_Flag);
                cmd.Parameters.AddWithValue("@InterestedParty_Flag", appendix1.InterestedParty_Flag);
                cmd.Parameters.AddWithValue("@Subdiv_InterestedParty_Flag", appendix1.Subdiv_InterestedParty_Flag);
                cmd.Parameters.AddWithValue("@Sub_Division_FilePath", appendix1.Sub_Division_FilePath);

                //,@NonAgri_SubD_Intere_Part NonAgri_SubDivision_Interested_Parties_Type readonly
                // , @Subdiv_Flag char(1)
                // , @InterestedParty_Flag char(1)
                // , @Subdiv_InterestedParty_Flag  char(1)
                // , @Sub_Division_FilePath nvarchar(max)


                //@UserID
                cmd.Connection = con;
                con.Open();
                //int result = cmd.ExecuteNonQuery();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
                //return result;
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

        public DataTable SaveAppendix1BSubDivParty(Appendix1Dal appendix1)
        {
            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "NonAgri_SubDivisions_Objections_Insert";
                cmd.Parameters.AddWithValue("@NonAgri_LAO_ChildID", appendix1.Agri_LAO_ChildID);



                cmd.Parameters.AddWithValue("@NonAgri_SubDiv_Type", appendix1.Agri_SubDiv_Type);

                cmd.Parameters.AddWithValue("@NonAgri_Int_Parties_Type", appendix1.Agri_Int_Parties_Type);
                cmd.Parameters.AddWithValue("@ProjectID", appendix1.ProjectID);
                cmd.Parameters.AddWithValue("@Registration_ID", appendix1.RequisitionNo);

                cmd.Parameters.AddWithValue("@Create_By", appendix1.Create_By);


                //@UserID
                cmd.Connection = con;
                con.Open();
                //int result = cmd.ExecuteNonQuery();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
                //return result;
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

        public DataSet GetAppendix1BSubDivInterestedPartyDetails(string Agri_LAO_Child_ID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "NonAgri_SubDivision_Interested_Parties_Get";
                cmd.Parameters.AddWithValue("@NonAgri_LAO_Child_ID", Agri_LAO_Child_ID);
                //@UserID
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

        public DataTable GetAppendix1BSIDetails(string Agri_LAO_Child_ID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Appendix_1_NonAgri_Child_LAO_Update_EDIT_New_2";
                cmd.Parameters.AddWithValue("@NonAgri_LAO_ChildID", Agri_LAO_Child_ID);
                //@UserID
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

        //Appendix_1_NonAgri_LAO_Get_LAO_EDIT
        //Appendix_1_NonAgri_LAO_Get_TAH_EDIT
        //Appendix_1_NonAgri_LAO_Get_DTAH_EDIT


        //        Appendix_1_NonAgri_Child_LAO_Update_EDIT
        //@Structure_Type varchar(50) ,
        //	@Structure_Sub_Type varchar(50) ,
        //	@Structure_Count int,



        //        [dbo].[NonAgri_SubDivisions_Objections_Insert]
        //(
        //	@NonAgri_LAO_ChildID int,
        //	@NonAgri_SubDiv_Type UDT_NonAgri_SubDivision_Child readonly,
        //	@NonAgri_Int_Parties_Type UDT_NonAgri_Interested_Parties_Child readonly,
        //	@Create_By varchar(50)

        //[dbo].[NonAgri_SubDivision_Interested_Parties_Get]
        //(
        //	@NonAgri_LAO_Child_ID

        #endregion

        #region Payment

        public DataTable GetProjectsPayments(string UserID, string DistID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Project_Name_Get_LAO_Award";
                cmd.Parameters.AddWithValue("@UserID", UserID);
                cmd.Parameters.AddWithValue("@did", DistID);

                //               Project_Name_Get_LAO_Award]    
                //(@did varchar(5),  
                //@UserID varchar(50)) 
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

        public DataTable GetRequisitionNoPayments(string ProjectID, string UserID, string DistID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Requisiton_Requests_By_ProjectID_LAO_Award";
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                cmd.Parameters.AddWithValue("@Lao_UserID", UserID);
                cmd.Parameters.AddWithValue("@DistID", DistID);

                //                Get_Requisiton_Requests_By_ProjectID_LAO_Award]  
                //(
                // @ProjectID varchar(50),  
                // @Lao_UserID varchar(50),
                // @DistID int

                //Registration_ID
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
        public DataTable GetPNIDAwardPayment(string UserID, string ProjectID, string DistID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "GET_PNID_Award";
                cmd.Parameters.AddWithValue("@LAO_UserID", UserID);
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                cmd.Parameters.AddWithValue("@DistID", DistID);

                //                GET_PNID_Award]    
                //(
                // @LAO_UserID varchar(20),    
                // @ProjectID varchar(30), --requisition Number
                // @DistID int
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


        public DataTable GetDDPayment(string DistID, string ProjectID, string Req_ID, string PNID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_DD_ID_Form_IX";
                cmd.Parameters.AddWithValue("@DistID", DistID);
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                cmd.Parameters.AddWithValue("@Req_ID", Req_ID);
                cmd.Parameters.AddWithValue("@PNID", PNID);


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

        public DataSet GetAwardNoPayments(string did, string ProjectID, string RequisitionNo, string PIN, string DDID, string landtype)
        {
            SqlConnection con = Connections2.GetConnection();
            DataSet dtPdata = new DataSet();
            DataSet dsRefData = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                //                @CO_UserID varchar(50),
                //@IDK  varchar(50)
                cmd.CommandText = "Get_Award_No";
                cmd.Parameters.AddWithValue("@did", did);
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                cmd.Parameters.AddWithValue("@RequisitionNo", RequisitionNo);
                cmd.Parameters.AddWithValue("@PIN", PIN);
                cmd.Parameters.AddWithValue("@DDID", DDID);
                cmd.Parameters.AddWithValue("@LandType", landtype);
                cmd.Connection = con;
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dtPdata);
                return dtPdata;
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

        public DataSet GetSurveyNoPayments(string did, string ProjectID, string RequisitionNo, string PIN, string DDID, string Aid, string landtype)
        {
            SqlConnection con = Connections2.GetConnection();
            DataSet dtPdata = new DataSet();
            DataSet dsRefData = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                //                @CO_UserID varchar(50),
                //@IDK  varchar(50)
                cmd.CommandText = "Get_Survey_No_Enter_Form9";
                cmd.Parameters.AddWithValue("@did", did);
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                cmd.Parameters.AddWithValue("@RequisitionNo", RequisitionNo);
                cmd.Parameters.AddWithValue("@PIN", PIN);
                cmd.Parameters.AddWithValue("@DDID", DDID);
                cmd.Parameters.AddWithValue("@AwardNo", Aid);
                cmd.Parameters.AddWithValue("@LandType", landtype);
                cmd.Connection = con;
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dtPdata);
                return dtPdata;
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



        public DataSet GetDetailsPayments(string did, string ProjectID, string RequisitionNo, string PIN, string DDID, string AwardNo, string Surveyno, string LandType)
        {
            SqlConnection con = Connections2.GetConnection();
            DataSet dtPdata = new DataSet();
            DataSet dsRefData = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                //                @CO_UserID varchar(50),
                //@IDK  varchar(50)
                cmd.CommandText = "Get_FormIX_Details_LandParcel_Wise_Payments";

                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                cmd.Parameters.AddWithValue("@RegistrationID", RequisitionNo);
                cmd.Parameters.AddWithValue("@PNID", PIN);
                cmd.Parameters.AddWithValue("@DDID", DDID);

                cmd.Parameters.AddWithValue("@Award_No", AwardNo);
                cmd.Parameters.AddWithValue("@SurveyNo", Surveyno);
                 cmd.Parameters.AddWithValue("@LandType", LandType);

                cmd.Connection = con;
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dtPdata);
                return dtPdata;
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

        public DataTable Update_InitiatePayment(DataTable adt)
        {
            bool result;
            SqlConnection conn = Connections2.GetConnection();
            DataTable dt_result = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Update_FormIX_Payment_Details";
              
                cmd.Parameters.AddWithValue("@IDK", adt);
              
                cmd.Connection = conn;
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt_result);
                // return dt_result;

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
            }
            return dt_result;
        }


        public DataSet GetPaymentsIDs(DataTable adt)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_FormIX_Payment_Details";
                cmd.Parameters.AddWithValue("@IDK", adt);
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

        #endregion


        #region " Award "

        public DataTable GetProjectsAwardFormIX(string UserID, string DistID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Project_Name_Get_LAO_Award";
                cmd.Parameters.AddWithValue("@UserID", UserID);
                cmd.Parameters.AddWithValue("@did", DistID);

                //               Project_Name_Get_LAO_Award]    
                //(@did varchar(5),  
                //@UserID varchar(50)) 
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
        public DataTable GetProjectsAward(string UserID, string DistID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Project_Name_Get_LAO_Award";
                cmd.Parameters.AddWithValue("@UserID", UserID);
                cmd.Parameters.AddWithValue("@did", DistID);

                //               Project_Name_Get_LAO_Award]    
                //(@did varchar(5),  
                //@UserID varchar(50)) 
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


        public DataTable GetRequisitionNoAward(string ProjectID, string UserID, string DistID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Requisiton_Requests_By_ProjectID_LAO_Award";
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                cmd.Parameters.AddWithValue("@Lao_UserID", UserID);
                cmd.Parameters.AddWithValue("@DistID", DistID);

                //                Get_Requisiton_Requests_By_ProjectID_LAO_Award]  
                //(
                // @ProjectID varchar(50),  
                // @Lao_UserID varchar(50),
                // @DistID int

                //Registration_ID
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

        public DataTable GetRequisitionNoAwardFormIX(string ProjectID, string UserID, string DistID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Requisiton_Requests_By_ProjectID_LAO_Award";
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                cmd.Parameters.AddWithValue("@Lao_UserID", UserID);
                cmd.Parameters.AddWithValue("@DistID", DistID);

                //                Get_Requisiton_Requests_By_ProjectID_LAO_Award]  
                //(
                // @ProjectID varchar(50),  
                // @Lao_UserID varchar(50),
                // @DistID int

                //Registration_ID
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

        public DataTable GetRequisitionNoAwardFormIXCOL(string ProjectID, string UserID, string DistID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Requisiton_Requests_By_ProjectID_LAO_Award";
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                cmd.Parameters.AddWithValue("@Lao_UserID", UserID);
                cmd.Parameters.AddWithValue("@DistID", DistID);

                //                Get_Requisiton_Requests_By_ProjectID_LAO_Award]  
                //(
                // @ProjectID varchar(50),  
                // @Lao_UserID varchar(50),
                // @DistID int

                //Registration_ID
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

        public DataTable GetPNIDAward(string UserID, string ProjectID, string DistID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "GET_PNID_Award";
                cmd.Parameters.AddWithValue("@LAO_UserID", UserID);
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                cmd.Parameters.AddWithValue("@DistID", DistID);

                //                GET_PNID_Award]    
                //(
                // @LAO_UserID varchar(20),    
                // @ProjectID varchar(30), --requisition Number
                // @DistID int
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

        public DataTable GetPNIDAwardFormIX(string UserID, string ProjectID, string DistID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "GET_PNID_Award";
                cmd.Parameters.AddWithValue("@LAO_UserID", UserID);
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                cmd.Parameters.AddWithValue("@DistID", DistID);

                //                GET_PNID_Award]    
                //(
                // @LAO_UserID varchar(20),    
                // @ProjectID varchar(30), --requisition Number
                // @DistID int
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

        public DataTable GetPNIDAwardFormIXCOL(string UserID, string ProjectID, string DistID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "GET_PNID_Award";
                cmd.Parameters.AddWithValue("@LAO_UserID", UserID);
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                cmd.Parameters.AddWithValue("@DistID", DistID);

                //                GET_PNID_Award]    
                //(
                // @LAO_UserID varchar(20),    
                // @ProjectID varchar(30), --requisition Number
                // @DistID int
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

        public DataTable GetDDAward(string DistID, string ProjectID, string Req_ID, string PNID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_DD_ID";
                cmd.Parameters.AddWithValue("@DistID", DistID);
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                cmd.Parameters.AddWithValue("@Req_ID", Req_ID);
                cmd.Parameters.AddWithValue("@PNID", PNID);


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

        public DataTable GetDDAwardFormIX(string DistID, string ProjectID, string Req_ID, string PNID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_DD_ID";
                cmd.Parameters.AddWithValue("@DistID", DistID);
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                cmd.Parameters.AddWithValue("@Req_ID", Req_ID);
                cmd.Parameters.AddWithValue("@PNID", PNID);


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


        public DataTable GetDDProceedings(string DistID, string ProjectID, string Req_ID, string PNID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_DD_ID";
                cmd.Parameters.AddWithValue("@DistID", DistID);
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                cmd.Parameters.AddWithValue("@Req_ID", Req_ID);
                cmd.Parameters.AddWithValue("@PNID", PNID);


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

        public DataTable GetDDFormIX(string DistID, string ProjectID, string Req_ID, string PNID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_DD_ID_Form_IX";
                cmd.Parameters.AddWithValue("@DistID", DistID);
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                cmd.Parameters.AddWithValue("@Req_ID", Req_ID);
                cmd.Parameters.AddWithValue("@PNID", PNID);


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

        public DataTable GetDDFormIXCOL(string DistID, string ProjectID, string Req_ID, string PNID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_DD_ID_Form_IX";
                cmd.Parameters.AddWithValue("@DistID", DistID);
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                cmd.Parameters.AddWithValue("@Req_ID", Req_ID);
                cmd.Parameters.AddWithValue("@PNID", PNID);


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
        public DataTable GetSurveyNoAward(string DistID, string ProjectID, string Req_ID, string PNID, string DDID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Survey_No_DD_Agri";
                cmd.Parameters.AddWithValue("@DistID", DistID);
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                cmd.Parameters.AddWithValue("@Req_ID", Req_ID);
                cmd.Parameters.AddWithValue("@PNID", PNID);
                cmd.Parameters.AddWithValue("@ddid", DDID);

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

        public DataTable GetSurveyNoAwardNonAG(string DistID, string ProjectID, string Req_ID, string PNID, string DDID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Survey_No_DD_NonAgri";
                cmd.Parameters.AddWithValue("@DistID", DistID);
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                cmd.Parameters.AddWithValue("@Req_ID", Req_ID);
                cmd.Parameters.AddWithValue("@PNID", PNID);
                cmd.Parameters.AddWithValue("@ddid", DDID);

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


        public DataTable SaveDeterminationofMV(Appendix1Dal appendix1)
        {
            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Insert_Determinaion_MV";
                cmd.Parameters.AddWithValue("@LandType", appendix1.LandType);
                cmd.Parameters.AddWithValue("@ProjectID", appendix1.ProjectID);
                cmd.Parameters.AddWithValue("@RequisitionNo", appendix1.RequisitionNo);
                cmd.Parameters.AddWithValue("@PIN", appendix1.PNID);
                cmd.Parameters.AddWithValue("@DD_Id", appendix1.DD_Id);
                cmd.Parameters.AddWithValue("@DeterminationOfMarketValueby", appendix1.DeterminationOfMarketValueby);
                cmd.Parameters.AddWithValue("@LandParcel", appendix1.LandParcel);
                cmd.Parameters.AddWithValue("@LandParcelSurveyNo", appendix1.LandParcelSurveyNo);
                cmd.Parameters.AddWithValue("@DistrictID", appendix1.DistrictID);
                cmd.Parameters.AddWithValue("@LandParcelasperAct2013", appendix1.LandParcelasperAct2013);

                if (appendix1.Determinaion_MV_Child != null && appendix1.Determinaion_MV_Child.Rows.Count > 0)
                {
                    cmd.Parameters.AddWithValue("@Determinaion_MV_Child", appendix1.Determinaion_MV_Child); // Agri_LAO_Type  NonAgri_LAO_Type
                }
                else
                {
                    cmd.Parameters.AddWithValue("@Determinaion_MV_Child", DBNull.Value);
                }
                cmd.Parameters.AddWithValue("@UploadSignCopy", appendix1.UploadSignCopy);
                cmd.Parameters.AddWithValue("@CreatedBy", appendix1.Create_By);
                cmd.Parameters.AddWithValue("@SystemIP", "");
                cmd.Parameters.AddWithValue("@NatureOfLand", appendix1.NatureOfLand);
                //cmd.Parameters.AddWithValue("@Sale_Transaction_Manuval", appendix1.Sale_Transaction_Manuval);
                //@Sale_Transaction_Manuval

                //@NatureOfLand

                cmd.Connection = con;
                con.Open();
                //int result = cmd.ExecuteNonQuery();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
                //return result;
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

        public DataTable SaveDeterminationofMVNew(Appendix1Dal appendix1)
        {
            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Insert_Determinaion_MV";
                cmd.Parameters.AddWithValue("@LandType", appendix1.LandType);
                cmd.Parameters.AddWithValue("@ProjectID", appendix1.ProjectID);
                cmd.Parameters.AddWithValue("@RequisitionNo", appendix1.RequisitionNo);
                cmd.Parameters.AddWithValue("@PIN", appendix1.PNID);
                cmd.Parameters.AddWithValue("@DD_Id", appendix1.DD_Id);
                cmd.Parameters.AddWithValue("@DeterminationOfMarketValueby", appendix1.DeterminationOfMarketValueby);
                cmd.Parameters.AddWithValue("@LandParcel", appendix1.LandParcel);
                cmd.Parameters.AddWithValue("@LandParcelSurveyNo", appendix1.LandParcelSurveyNo);
                cmd.Parameters.AddWithValue("@DistrictID", appendix1.DistrictID);
                cmd.Parameters.AddWithValue("@LandParcelasperAct2013", appendix1.LandParcelasperAct2013);

                if (appendix1.Determinaion_MV_Child != null && appendix1.Determinaion_MV_Child.Rows.Count > 0)
                {
                    cmd.Parameters.AddWithValue("@Determinaion_MV_Child", appendix1.Determinaion_MV_Child); // Agri_LAO_Type  NonAgri_LAO_Type
                }
                else
                {
                    cmd.Parameters.AddWithValue("@Determinaion_MV_Child", DBNull.Value);
                }
                cmd.Parameters.AddWithValue("@UploadSignCopy", appendix1.UploadSignCopy);
                cmd.Parameters.AddWithValue("@CreatedBy", appendix1.Create_By);
                cmd.Parameters.AddWithValue("@SystemIP", "");
                cmd.Parameters.AddWithValue("@NatureOfLand", appendix1.NatureOfLand);
                cmd.Parameters.AddWithValue("@Sale_Transaction_Manuval", appendix1.Sale_Transaction_Manuval);
                //@Sale_Transaction_Manuval

                //@NatureOfLand

                cmd.Connection = con;
                con.Open();
                //int result = cmd.ExecuteNonQuery();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
                //return result;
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
        public int SaveDeterminationofMVOptions(Appendix1Dal appendix1)
        {
            SqlConnection con = Connections2.GetConnection();
            //DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Insert_Determinaion_MV_Options";
                cmd.Parameters.AddWithValue("@DistrictID", appendix1.DistrictID);
                cmd.Parameters.AddWithValue("@LandType", appendix1.LandType);
                cmd.Parameters.AddWithValue("@ProjectID", appendix1.ProjectID);
                cmd.Parameters.AddWithValue("@RequisitionNo", appendix1.RequisitionNo);
                cmd.Parameters.AddWithValue("@PIN", appendix1.PNID);
                cmd.Parameters.AddWithValue("@DD_Id", appendix1.DD_Id);
                cmd.Parameters.AddWithValue("@DeterminationOfMarketValueby", appendix1.DeterminationOfMarketValueby);
                cmd.Parameters.AddWithValue("@LandParcel", appendix1.LandParcel);
                cmd.Parameters.AddWithValue("@LandParcelSurveyNo", appendix1.LandParcelSurveyNo);
                cmd.Parameters.AddWithValue("@NatureOfLand", appendix1.NatureOfLand);
                cmd.Parameters.AddWithValue("@Option1", appendix1.Option1);
                cmd.Parameters.AddWithValue("@Option2", appendix1.Option2);
                cmd.Parameters.AddWithValue("@Option3", appendix1.Option3);
                cmd.Parameters.AddWithValue("@Option1_Doc_FilePath", appendix1.Option1_Doc_FilePath);
                cmd.Parameters.AddWithValue("@FinelMarketVale", appendix1.Final_MarketValue);

                cmd.Parameters.AddWithValue("@Multiplication_Factor", appendix1.Multiplication_Factor);

                cmd.Parameters.AddWithValue("@CreatedBy", appendix1.Create_By);
                //@NatureOfLand Multiplication_Factor

                cmd.Connection = con;
                con.Open();
                int result = cmd.ExecuteNonQuery();
                //SqlDataAdapter da = new SqlDataAdapter(cmd);
                //da.Fill(dthistory);
                //return dthistory;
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


        public int SaveDeterminationofMVOptionsNew(Appendix1Dal appendix1)
        {
            SqlConnection con = Connections2.GetConnection();
            //DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Insert_Determinaion_MV_Options";
                cmd.Parameters.AddWithValue("@DistrictID", appendix1.DistrictID);
                cmd.Parameters.AddWithValue("@LandType", appendix1.LandType);
                cmd.Parameters.AddWithValue("@ProjectID", appendix1.ProjectID);
                cmd.Parameters.AddWithValue("@RequisitionNo", appendix1.RequisitionNo);
                cmd.Parameters.AddWithValue("@PIN", appendix1.PNID);
                cmd.Parameters.AddWithValue("@DD_Id", appendix1.DD_Id);
                cmd.Parameters.AddWithValue("@DeterminationOfMarketValueby", appendix1.DeterminationOfMarketValueby);
                cmd.Parameters.AddWithValue("@LandParcel", appendix1.LandParcel);
                cmd.Parameters.AddWithValue("@LandParcelSurveyNo", appendix1.LandParcelSurveyNo);
                cmd.Parameters.AddWithValue("@NatureOfLand", appendix1.NatureOfLand);
                cmd.Parameters.AddWithValue("@Option1", appendix1.Option1);
                cmd.Parameters.AddWithValue("@Option2", appendix1.Option2);
                cmd.Parameters.AddWithValue("@Option3", appendix1.Option3);
                cmd.Parameters.AddWithValue("@Option1_Doc_FilePath", appendix1.Option1_Doc_FilePath);
                cmd.Parameters.AddWithValue("@FinelMarketVale", appendix1.Final_MarketValue);

                cmd.Parameters.AddWithValue("@Multiplication_Factor", appendix1.Multiplication_Factor);

                cmd.Parameters.AddWithValue("@CreatedBy", appendix1.Create_By);
                cmd.Parameters.AddWithValue("@Sale_Transaction_Manuval", appendix1.Sale_Transaction_Manuval);
                //@NatureOfLand Multiplication_Factor

                cmd.Connection = con;
                con.Open();
                int result = cmd.ExecuteNonQuery();
                //SqlDataAdapter da = new SqlDataAdapter(cmd);
                //da.Fill(dthistory);
                //return dthistory;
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

        //Sale_Transaction_Manuval


        public DataSet GetDeterminationofMVDetailsAward(string DistID, string ProjectID, string RequisitionNo, string PINID, string DDID,
                                                        string MVBy, string Land_Parcel_SurveyNo, string LandType)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_All_Determinaion_MV_Details";
                cmd.Parameters.AddWithValue("@did", DistID);
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                cmd.Parameters.AddWithValue("@RequisitionNo", RequisitionNo);

                cmd.Parameters.AddWithValue("@PIN", PINID);
                cmd.Parameters.AddWithValue("@DDID", DDID);
                cmd.Parameters.AddWithValue("@DeterminationOfMarketValueBy", MVBy);
                cmd.Parameters.AddWithValue("@Land_Parcel_SurveyNo", Land_Parcel_SurveyNo);
                cmd.Parameters.AddWithValue("@Type", LandType);

                //@DeterminationOfMarketValueBy varchar(75),@Land_Parcel_SurveyNo nvarchar(500)
                //(@did varchar(5),@ProjectID varchar(50),@RequisitionNo varchar(50),@PIN varchar(50),@DDID varchar(50))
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

        //        [dbo].[Get_All_Determinaion_MV_Details]


        public DataSet GetDeterminationofMVAward(string DistID, string ProjectID, string RequisitionNo, string PINID, string DDID, string Land_Parcel_SurveyNo, string LandType)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Determinaion_MV";
                cmd.Parameters.AddWithValue("@did", DistID);
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                cmd.Parameters.AddWithValue("@RequisitionNo", RequisitionNo);

                cmd.Parameters.AddWithValue("@PIN", PINID);
                cmd.Parameters.AddWithValue("@DDID", DDID);
                cmd.Parameters.AddWithValue("@Land_Parcel_SurveyNo", Land_Parcel_SurveyNo);

                cmd.Parameters.AddWithValue("@Type", LandType);

                //(@did varchar(5),@ProjectID varchar(50),@RequisitionNo varchar(50),@PIN varchar(50),@DDID varchar(50))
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

        public DataSet GetDeterminationofMVAwardSingle(string DistID, string ProjectID, string RequisitionNo, string PINID, string DDID, string Land_Parcel_SurveyNo, string LandType)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Determinaion_MV_New";
                cmd.Parameters.AddWithValue("@did", DistID);
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                cmd.Parameters.AddWithValue("@RequisitionNo", RequisitionNo);

                cmd.Parameters.AddWithValue("@PIN", PINID);
                cmd.Parameters.AddWithValue("@DDID", DDID);
                cmd.Parameters.AddWithValue("@Land_Parcel_SurveyNo", Land_Parcel_SurveyNo);
                cmd.Parameters.AddWithValue("@LandType", LandType);

                //(@did varchar(5),@ProjectID varchar(50),@RequisitionNo varchar(50),@PIN varchar(50),@DDID varchar(50))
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


        public DataSet GetDeterminationofFinalMVAward(string DistID, string ProjectID, string RequisitionNo, string PINID, string DDID,
                                                        string Land_Parcel_SurveyNo, string LandType)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Determinaion_MV_Status";
                cmd.Parameters.AddWithValue("@did", DistID);
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                cmd.Parameters.AddWithValue("@RequisitionNo", RequisitionNo);

                cmd.Parameters.AddWithValue("@PIN", PINID);
                cmd.Parameters.AddWithValue("@DDID", DDID);
                cmd.Parameters.AddWithValue("@Land_Parcel_SurveyNo", Land_Parcel_SurveyNo);
                cmd.Parameters.AddWithValue("@Type", LandType);

                //(@did varchar(5),@ProjectID varchar(50),@RequisitionNo varchar(50),@PIN varchar(50),@DDID varchar(50))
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

        public DataSet GetDeterminationofFinalMVAwardSingle(string DistID, string ProjectID, string RequisitionNo, string PINID, string DDID, string Land_Parcel_SurveyNo, string LandType)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Determinaion_MV_Status_New";
                cmd.Parameters.AddWithValue("@did", DistID);
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                cmd.Parameters.AddWithValue("@RequisitionNo", RequisitionNo);

                cmd.Parameters.AddWithValue("@PIN", PINID);
                cmd.Parameters.AddWithValue("@DDID", DDID);
                cmd.Parameters.AddWithValue("@Land_Parcel_SurveyNo", Land_Parcel_SurveyNo);
                cmd.Parameters.AddWithValue("@LandType", LandType);

                //(@did varchar(5),@ProjectID varchar(50),@RequisitionNo varchar(50),@PIN varchar(50),@DDID varchar(50))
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


        public DataTable GetLandParcelWiseFinalMVValuation(string DistID, string ProjectID, string RequisitionNo, string PINID, string DDID,
                                                            string Land_Parcel_SurveyNo, string LandType)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Determinaion_MV_Valuation";
                cmd.Parameters.AddWithValue("@did", DistID);
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                cmd.Parameters.AddWithValue("@RequisitionNo", RequisitionNo);
                cmd.Parameters.AddWithValue("@PIN", PINID);
                cmd.Parameters.AddWithValue("@DDID", DDID);
                cmd.Parameters.AddWithValue("@Land_Parcel_SurveyNo", Land_Parcel_SurveyNo);
                cmd.Parameters.AddWithValue("@Type", LandType);
                //@Type

                //(@did varchar(5),@ProjectID varchar(50),@RequisitionNo varchar(50),@PIN varchar(50),@DDID varchar(50))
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
        public DataTable GetLandParcelWiseFinalMVValuationSingle(string DistID, string ProjectID, string RequisitionNo, string PINID, string DDID, string Land_Parcel_SurveyNo, string LandType)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Determinaion_MV_Valuation_New";
                cmd.Parameters.AddWithValue("@did", DistID);
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                cmd.Parameters.AddWithValue("@RequisitionNo", RequisitionNo);
                cmd.Parameters.AddWithValue("@PIN", PINID);
                cmd.Parameters.AddWithValue("@DDID", DDID);
                cmd.Parameters.AddWithValue("@Land_Parcel_SurveyNo", Land_Parcel_SurveyNo);
                cmd.Parameters.AddWithValue("@LandType", LandType);

                //(@did varchar(5),@ProjectID varchar(50),@RequisitionNo varchar(50),@PIN varchar(50),@DDID varchar(50))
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

        //object class
        public DataTable GetMVDetails(FinalClass objcls)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Determinaion_MV_Valuation";
                cmd.Parameters.AddWithValue("@did", objcls.DistID);
                cmd.Parameters.AddWithValue("@ProjectID", objcls.ProjectID);
                cmd.Parameters.AddWithValue("@RequisitionNo", objcls.RequisitionNo);
                cmd.Parameters.AddWithValue("@PIN", objcls.PNID);
                cmd.Parameters.AddWithValue("@DDID", objcls.DDID);

                //(@did varchar(5),@ProjectID varchar(50),@RequisitionNo varchar(50),@PIN varchar(50),@DDID varchar(50))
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


        public int UpdateLandPacelFinalMV(Appendix1Dal appendix1)
        {
            SqlConnection con = Connections2.GetConnection();
            //DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "update_Status_Determinaion_MV_2";
                cmd.Parameters.AddWithValue("@Did", appendix1.DistrictID);
                cmd.Parameters.AddWithValue("@ProjectID", appendix1.ProjectID);
                cmd.Parameters.AddWithValue("@RequisitionNo", appendix1.RequisitionNo);
                cmd.Parameters.AddWithValue("@PIN", appendix1.PNID);
                cmd.Parameters.AddWithValue("@DDID", appendix1.DD_Id);
                cmd.Parameters.AddWithValue("@AverageSalePrice", appendix1.AverageSalePrice);
                cmd.Parameters.AddWithValue("@MarketValueSpecified", appendix1.MarketValueSpecified);
                cmd.Parameters.AddWithValue("@Consent_Flag", appendix1.Consent_Flag);
                cmd.Parameters.AddWithValue("@Consent_Amount", appendix1.Consent_Amount);
                cmd.Parameters.AddWithValue("@Finel_Market_Value", appendix1.Final_MarketValue);
                cmd.Parameters.AddWithValue("@Multiplication_Factor", appendix1.Multiplication_Factor);
                cmd.Parameters.AddWithValue("@Support_DOC_Filepath", appendix1.Support_DOC_Filepath);

                cmd.Parameters.AddWithValue("@State_Dist_Proceding_Filepath", appendix1.State_Dist_Proceding_Filepath);

                cmd.Parameters.AddWithValue("@CreatedBy", appendix1.Create_By);

                //Support_DOC_Filepath  State_Dist_Proceding_Filepath
                //public string AverageSalePrice { get; set; }
                //public string MarketValueSpecified { get; set; }
                //public string Consent_Flag { get; set; }
                //public string Consent_Amount { get; set; }
                //public string Final_MarketValue { get; set; }
                //public string Multiplication_Factor { get; set; }

                //               [dbo].[update_Status_Determinaion_MV_2]
                //  (
                //@Did varchar(5),
                //@ProjectID varchar(50),
                //@RequisitionNo varchar(50),
                //@PIN varchar(50),
                //@DDID varchar(50),
                //@AverageSalePrice decimal(18, 2),	
                //@MarketValueSpecified decimal(18, 2),	
                //@Consent_Flag char(1)	,
                //@Consent_Amount decimal(18, 2),	
                //@Finel_Market_Value decimal(18, 2),	
                //@Multiplication_Factor varchar(50),
                //@CreatedBy varchar(50)




                cmd.Connection = con;
                con.Open();
                int result = cmd.ExecuteNonQuery();
                //SqlDataAdapter da = new SqlDataAdapter(cmd);
                //da.Fill(dthistory);
                //return dthistory;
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

        public DataTable GetMultiplicationFactorAward()
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Multiplication_Factors";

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

        public DataTable GetNatureofLandUseAward()
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Nature_Of_Lands";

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






        public int UpdateLandParcelMV(LandParcelMVParams objLvparms)
        {
            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "update_Status_Determinaion_MV";
                //@IDK int, @ProjectID varchar(50),@Status int
                //  @Extent decimal(18, 2),   @PN_Date datetime, @MV_Flag1 char(1), @MV_Flag2 char(1),
                // @MV_Flag3 char(1), @ProjectID varchar(50), @RequisitionNo varchar(50),
                //@PIN varchar(50), @DDID varchar(50), @CreatedBy varchar(50), @Statu_IDK as Type_Update_Determinaion_MV readonly

                //cmd.Parameters.AddWithValue("@IDK", objLvparms.IDK);
                //cmd.Parameters.AddWithValue("@ProjectID", objLvparms.ProjectID);
                //cmd.Parameters.AddWithValue("@Status", objLvparms.Status);
                cmd.Parameters.AddWithValue("@Extent", objLvparms.Extent);
                //cmd.Parameters.AddWithValue("@PN_Date", objLvparms.DateOfPublication);
                //cmd.Parameters.AddWithValue("@PN_Date", DateTime.ParseExact(objLvparms.DateOfPublication, "dd/MM/yyyy", CultureInfo.InvariantCulture));

                cmd.Parameters.AddWithValue("@PN_Date", objLvparms.DateOfPublication);

                cmd.Parameters.AddWithValue("@MV_Flag1", objLvparms.FlagRadio1);
                cmd.Parameters.AddWithValue("@MV_Flag2", objLvparms.FlagRadio2);
                cmd.Parameters.AddWithValue("@MV_Flag3", objLvparms.FlagRadio3);
                cmd.Parameters.AddWithValue("@ProjectID", objLvparms.ProjectID);
                cmd.Parameters.AddWithValue("@RequisitionNo", objLvparms.RequisitionNo);
                cmd.Parameters.AddWithValue("@PIN", objLvparms.PNID);
                cmd.Parameters.AddWithValue("@DDID", objLvparms.DDID);
                cmd.Parameters.AddWithValue("@CreatedBy", objLvparms.CreatedBy);

                if (objLvparms.LandParcelDetailsStatusIDK != null && objLvparms.LandParcelDetailsStatusIDK.Rows.Count > 0)
                {
                    cmd.Parameters.AddWithValue("@Statu_IDK", objLvparms.LandParcelDetailsStatusIDK); // Agri_LAO_Type  NonAgri_LAO_Type
                }
                else
                {
                    cmd.Parameters.AddWithValue("@Statu_IDK", DBNull.Value);
                }


                cmd.Connection = con;
                con.Open();
                int result = cmd.ExecuteNonQuery();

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


        public int UpdateConfirmationMV(Appendix1Dal objLvparms)
        {
            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Confirmation_MV";
                cmd.Parameters.AddWithValue("@did", objLvparms.DistrictID);
                cmd.Parameters.AddWithValue("@ProjectID", objLvparms.ProjectID);
                cmd.Parameters.AddWithValue("@RequisitionNo", objLvparms.RequisitionNo);
                cmd.Parameters.AddWithValue("@PIN", objLvparms.PNID);
                cmd.Parameters.AddWithValue("@DDID", objLvparms.DD_Id);
                cmd.Parameters.AddWithValue("@Land_Parcel_SurveyNo", objLvparms.LandParcelSurveyNo);
                cmd.Parameters.AddWithValue("@Type", objLvparms.LandType); //@Type

                //@did varchar(5),@ProjectID varchar(50),@RequisitionNo varchar(50),@PIN varchar(50),@DDID varchar(50),@Land_Parcel_SurveyNo nvarchar(250)
                //Land_Parcel_SurveyNo

                cmd.Connection = con;
                con.Open();
                int result = cmd.ExecuteNonQuery();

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


        public DataTable GetMVSubmissionFlag(string DistrictID, string ProjectID, string RequisitionNo, string PNID, string DD_Id, string LandParcelSurveyNo, string LandType)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Confirmation_Flag_MV";
                cmd.Parameters.AddWithValue("@did", DistrictID);
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                cmd.Parameters.AddWithValue("@RequisitionNo", RequisitionNo);
                cmd.Parameters.AddWithValue("@PIN", PNID);
                cmd.Parameters.AddWithValue("@DDID", DD_Id);
                cmd.Parameters.AddWithValue("@Land_Parcel_SurveyNo", LandParcelSurveyNo);
                cmd.Parameters.AddWithValue("@Type", LandType); //@Type
                //@did varchar(5),@ProjectID varchar(50),@RequisitionNo varchar(50),@PIN varchar(50),@DDID varchar(50),@Land_Parcel_SurveyNo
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



        public DataTable GetDMVRequests(string userid)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Determinaion_MV_Requests";
                cmd.Parameters.AddWithValue("@UserID", userid);

                //(@UserID varchar(50))

                //ProjectID,b.Project_Name,a.RequisitionNo,a.PIN,a.DD_Id,a.DeterminationOfMarketValueBy
                //,Land_Parcel_SurveyNo,Confirmation_Flag as Status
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


        public int DeleteDeterminationofMV(string DistrictID, string ProjectID, string RequisitionNo, string PNID, string DD_Id,
                                            string LandParcelSurveyNo, string AwardNo, string Create_By)
        {
            SqlConnection con = Connections2.GetConnection();
            //DataTable dthistory = new DataTable();
            //(@did varchar(5),@ProjectID varchar(50),@RequisitionNo varchar(50),@PIN varchar(50),@DDID varchar(50)
            //,@Land_Parcel_SurveyNo nvarchar(500),@AwardNo varchar(75),@CreatedBy
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Delete_Determinaion_MV";
                cmd.Parameters.AddWithValue("@did", DistrictID);
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                cmd.Parameters.AddWithValue("@RequisitionNo", RequisitionNo);
                cmd.Parameters.AddWithValue("@PIN", PNID);
                cmd.Parameters.AddWithValue("@DDID", DD_Id);
                cmd.Parameters.AddWithValue("@Land_Parcel_SurveyNo", LandParcelSurveyNo);
                cmd.Parameters.AddWithValue("@AwardNo", AwardNo);
                cmd.Parameters.AddWithValue("@CreatedBy", Create_By);

                cmd.Connection = con;
                con.Open();
                int result = cmd.ExecuteNonQuery();
                //SqlDataAdapter da = new SqlDataAdapter(cmd);
                //da.Fill(dthistory);
                //return dthistory;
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

        //        Delete_Determinaion_MV]
        //(@did varchar(5),@ProjectID varchar(50),@RequisitionNo varchar(50),@PIN varchar(50),@DDID varchar(50)
        //,@Land_Parcel_SurveyNo nvarchar(500),@AwardNo varchar(75),@CreatedBy





        #endregion

        #region " Sanctions Details "

        public DataTable SaveBudgetSanctionDetails(Appendix1Dal appendix1)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Insert_Project_Wise_Budget_Sanctions";

                cmd.Parameters.AddWithValue("@ProjectID", appendix1.ProjectID);

                cmd.Parameters.AddWithValue("@ReqID", appendix1.ReqID);
                cmd.Parameters.AddWithValue("@GO_AS_OrderNO", appendix1.GO_AS_OrderNO);
                cmd.Parameters.AddWithValue("@AS_Date", appendix1.AS_Date);
                cmd.Parameters.AddWithValue("@AS_Amount", appendix1.AS_Amount);
                cmd.Parameters.AddWithValue("@AS_FilePath", appendix1.AS_FilePath);
                cmd.Parameters.AddWithValue("@GO_TS_OrderNO", appendix1.GO_TS_OrderNO);
                cmd.Parameters.AddWithValue("@TS_Date", appendix1.TS_Date);
                cmd.Parameters.AddWithValue("@TS_Amount", appendix1.TS_Amount);
                cmd.Parameters.AddWithValue("@TS_FilePath", appendix1.TS_FilePath);
                cmd.Parameters.AddWithValue("@GO_BS_OrderNO", appendix1.GO_BS_OrderNO);
                if (!string.IsNullOrEmpty(appendix1.BS_Date))
                {
                    cmd.Parameters.AddWithValue("@BS_Date", appendix1.BS_Date);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@BS_Date", DBNull.Value);
                }
                if (!string.IsNullOrEmpty(appendix1.BS_Amount))
                {
                    cmd.Parameters.AddWithValue("@BS_Amount", appendix1.BS_Amount);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@BS_Amount", DBNull.Value);
                }
                cmd.Parameters.AddWithValue("@BS_FilePath", appendix1.BS_FilePath);
                cmd.Parameters.AddWithValue("@CreatedBy", appendix1.Create_By);

                //@UserID
                cmd.Connection = con;
                con.Open();
                // int result = cmd.ExecuteNonQuery();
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

        public DataTable SaveBSDetails(Appendix1Dal appendix1)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Update_Project_Wise_Budget_Sanctions";

                cmd.Parameters.AddWithValue("@ProjectID", appendix1.ProjectID);

                cmd.Parameters.AddWithValue("@ReqID", appendix1.ReqID);
             
                cmd.Parameters.AddWithValue("@GO_BS_OrderNO", appendix1.GO_BS_OrderNO);
                if (!string.IsNullOrEmpty(appendix1.BS_Date))
                {
                    cmd.Parameters.AddWithValue("@BS_Date", appendix1.BS_Date);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@BS_Date", DBNull.Value);
                }
                if (!string.IsNullOrEmpty(appendix1.BS_Amount))
                {
                    cmd.Parameters.AddWithValue("@BS_Amount", appendix1.BS_Amount);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@BS_Amount", DBNull.Value);
                }
                cmd.Parameters.AddWithValue("@BS_FilePath", appendix1.BS_FilePath);
                cmd.Parameters.AddWithValue("@CreatedBy", appendix1.Create_By);
                cmd.Parameters.AddWithValue("@LAO_Remarks", appendix1.LAO_Remarks_Sanctions);
                //@UserID
                cmd.Connection = con;
                con.Open();
                // int result = cmd.ExecuteNonQuery();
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

        public DataTable UpdateSanctionDetailsCOL(Appendix1Dal appendix1)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Update_Project_Wise_Sanctions_COL";

                cmd.Parameters.AddWithValue("@ProjectID", appendix1.ProjectID);

                cmd.Parameters.AddWithValue("@ReqID", appendix1.ReqID);

          
                cmd.Parameters.AddWithValue("@Sanctionstype", appendix1.Sanctionstype);
                cmd.Parameters.AddWithValue("@CreatedBy", appendix1.Create_By);
                cmd.Parameters.AddWithValue("@COL_Remarks", appendix1.COL_Remarks_Sanctions);
                //@UserID
                cmd.Connection = con;
                con.Open();
                // int result = cmd.ExecuteNonQuery();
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
        public DataTable SaveASTSDetails(Appendix1Dal appendix1)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Insert_Project_Wise_AS_TS";

                cmd.Parameters.AddWithValue("@ProjectID", appendix1.ProjectID);

                cmd.Parameters.AddWithValue("@ReqID", appendix1.ReqID);
                cmd.Parameters.AddWithValue("@GO_AS_OrderNO", appendix1.GO_AS_OrderNO);
                cmd.Parameters.AddWithValue("@AS_Date", appendix1.AS_Date);
                cmd.Parameters.AddWithValue("@AS_Amount", appendix1.AS_Amount);
                cmd.Parameters.AddWithValue("@AS_FilePath", appendix1.AS_FilePath);
                cmd.Parameters.AddWithValue("@GO_TS_OrderNO", appendix1.GO_TS_OrderNO);
                cmd.Parameters.AddWithValue("@TS_Date", appendix1.TS_Date);
                cmd.Parameters.AddWithValue("@TS_Amount", appendix1.TS_Amount);
                cmd.Parameters.AddWithValue("@TS_FilePath", appendix1.TS_FilePath);
                //cmd.Parameters.AddWithValue("@GO_BS_OrderNO", appendix1.GO_BS_OrderNO);
                //if (!string.IsNullOrEmpty(appendix1.BS_Date))
                //{
                //    cmd.Parameters.AddWithValue("@BS_Date", appendix1.BS_Date);
                //}
                //else
                //{
                //    cmd.Parameters.AddWithValue("@BS_Date", DBNull.Value);
                //}
                //if (!string.IsNullOrEmpty(appendix1.BS_Amount))
                //{
                //    cmd.Parameters.AddWithValue("@BS_Amount", appendix1.BS_Amount);
                //}
                //else
                //{
                //    cmd.Parameters.AddWithValue("@BS_Amount", DBNull.Value);
                //}
                //cmd.Parameters.AddWithValue("@BS_FilePath", appendix1.BS_FilePath);
                cmd.Parameters.AddWithValue("@CreatedBy", appendix1.Create_By);
                cmd.Parameters.AddWithValue("@LAO_Remarks", appendix1.LAO_Remarks_Sanctions);

                //@UserID
                cmd.Connection = con;
                con.Open();
                // int result = cmd.ExecuteNonQuery();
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

        public DataSet GetBudgetSanctionDetails(string ProjectID, string ReqID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Project_Wise_Budget_Sanctions";
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                cmd.Parameters.AddWithValue("@ReqID", ReqID);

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

        public DataTable GetSanctionsProjectID(string DistID)
        {
            SqlConnection con = Connections2.GetConnection();
            DataTable dtPdata = new DataTable();
            DataSet dsRefData = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                //cmd.CommandText = "Project_Name_Get";
                cmd.CommandText = "Get_Projects_Sanctions";
                // cmd.Parameters.AddWithValue("@ProjectID", ProjectID);did

                cmd.Parameters.AddWithValue("@DistrictID", DistID);


                cmd.Connection = con;
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dtPdata);
                return dtPdata;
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

        public DataTable GetSanctionsRequisitionNo(string ProjectID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Req_Sanctions";
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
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

        #endregion

        #region " Legal Case "

        public DataTable GetCourtCategory()
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Courts_Master";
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

        public DataTable GetCourtSubCategory(string CatID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Sub_Courts_Master";
                cmd.Parameters.AddWithValue("@CourtID", CatID);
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

        public DataTable GetCourtStage()
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Case_Stage";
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

        public DataTable GetCourtRequisitionNo(string ProjectID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Requisiton_Requests_By_ProjectID_Court";
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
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

        public DataTable GetSuveyNoLegal(string ProjectID,string ReqID,string LandType)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_SurveyNo_Legal";
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                cmd.Parameters.AddWithValue("@RegID", ReqID);
                cmd.Parameters.AddWithValue("@Type", LandType);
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

        public DataTable GetBenDetailsLegal(string ProjectID, string ReqID, string LandType,string SurveyNo)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_LAO_Details_Legal";
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                cmd.Parameters.AddWithValue("@RegID", ReqID);
                cmd.Parameters.AddWithValue("@Type", LandType);
                cmd.Parameters.AddWithValue("@SurveyNo", SurveyNo);
                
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


        public DataTable SaveLegalCaseDetails(Appendix1Dal appendix1)
        {
            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Insert_Legal_Details";
                if (!string.IsNullOrEmpty(appendix1.IDK))
                {
                    cmd.Parameters.AddWithValue("@IDK", appendix1.IDK);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@IDK", DBNull.Value);
                }
                cmd.Parameters.AddWithValue("@LandType", appendix1.LandType); //@IDK
                cmd.Parameters.AddWithValue("@ProjectID", appendix1.ProjectID);
                cmd.Parameters.AddWithValue("@ReqNo", appendix1.ReqNo);
                cmd.Parameters.AddWithValue("@Category_Type", appendix1.Category_Type);
                cmd.Parameters.AddWithValue("@Name_Of_The_Petitioner", appendix1.Name_Of_The_Petitioner);
                cmd.Parameters.AddWithValue("@Aadhar_PassportNo", appendix1.Aadhar_PassportNo);
                cmd.Parameters.AddWithValue("@Address", appendix1.Address);
                cmd.Parameters.AddWithValue("@SurveyNo", appendix1.SurveyNo);
                cmd.Parameters.AddWithValue("@Status_Of_LandParcel", appendix1.Status_Of_LandParcel);
                cmd.Parameters.AddWithValue("@Extent", appendix1.Extent);
                cmd.Parameters.AddWithValue("@Category_ID", appendix1.Category_ID);
                cmd.Parameters.AddWithValue("@Sub_Categort_ID", appendix1.Sub_Categort_ID);
                cmd.Parameters.AddWithValue("@OS_Writ_SLPNo", appendix1.OS_Writ_SLPNo);
                cmd.Parameters.AddWithValue("@CaseGist", appendix1.CaseGist);
                cmd.Parameters.AddWithValue("@GP_Date", appendix1.GP_Date);
                cmd.Parameters.AddWithValue("@GP_FilePath", appendix1.GP_FilePath);
                cmd.Parameters.AddWithValue("@Para_wise_Remarks_Date", appendix1.Para_wise_Remarks_Date);
                cmd.Parameters.AddWithValue("@Remarks_FilePath", appendix1.Remarks_FilePath);
                cmd.Parameters.AddWithValue("@Draft_Counter_Date", appendix1.Draft_Counter_Date);
                cmd.Parameters.AddWithValue("@Draft_Counter_FilePath", appendix1.Draft_Counter_FilePath);
                cmd.Parameters.AddWithValue("@Due_Date_To_Final_Counter", appendix1.Due_Date_To_Final_Counter);
                cmd.Parameters.AddWithValue("@Interim_Order_Passed_Date", appendix1.Interim_Order_Passed_Date);
                cmd.Parameters.AddWithValue("@Interim_Order_Passed_Date_FilePath", appendix1.Interim_Order_Passed_Date_FilePath);
                cmd.Parameters.AddWithValue("@Filling_of_Counter_Affidavit_Date", appendix1.Filling_of_Counter_Affidavit_Date);
                cmd.Parameters.AddWithValue("@Filling_of_Counter_Affidavit_Date_FilePath", appendix1.Filling_of_Counter_Affidavit_Date_FilePath);
                cmd.Parameters.AddWithValue("@Final_Counter", appendix1.Final_Counter);
                cmd.Parameters.AddWithValue("@StageID", appendix1.StageID);
                cmd.Parameters.AddWithValue("@Final_Outcome", appendix1.Final_Outcome);
                cmd.Parameters.AddWithValue("@Final_Outcome_FilePath", appendix1.Final_Outcome_FilePath);
                
                if (appendix1.Legal_Details_Child != null && appendix1.Legal_Details_Child.Rows.Count > 0)
                {
                    cmd.Parameters.AddWithValue("@Legal_Details_Child", appendix1.Legal_Details_Child); // Agri_LAO_Type  NonAgri_LAO_Type
                }
                else
                {
                    cmd.Parameters.AddWithValue("@Legal_Details_Child", DBNull.Value);
                }
                
                cmd.Parameters.AddWithValue("@CreatedBy", appendix1.CreatedBy);
                
                
                //@NatureOfLand

                cmd.Connection = con;
                con.Open();
                //int result = cmd.ExecuteNonQuery();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
                //return result;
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

        public DataSet GetLegalCaseDetails(string UserID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Legal_Details"; 
                //cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                //cmd.Parameters.AddWithValue("@ReqNo", ReqID); //UserID
                cmd.Parameters.AddWithValue("@UserID", UserID);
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

        public DataSet GetLegalCaseDetailsLAO(string ProjectID,string ReqID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Legal_Details_LAO";
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                cmd.Parameters.AddWithValue("@ReqNo", ReqID); //UserID
                //cmd.Parameters.AddWithValue("@UserID", UserID);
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

        public DataTable GetLegalCaseDetailsChild(string UserID,string RSR_SurveyNo)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Legal_Details_Child";
                //cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                cmd.Parameters.AddWithValue("@RSR_SurveyNo", RSR_SurveyNo); //UserID
                cmd.Parameters.AddWithValue("@UserID", UserID);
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

        public DataTable GetLegalCaseDetailsChildLAO(string ProjectID,string ReqNo, string RSR_SurveyNo)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Legal_Details_Child_LAO";
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                cmd.Parameters.AddWithValue("@RSR_SurveyNo", RSR_SurveyNo); //UserID
                cmd.Parameters.AddWithValue("@ReqNo", ReqNo);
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

        //        Get_Legal_Details_Child_LAO]
        //(@ProjectID varchar(50),@ReqNo


        //        Get_Legal_Details_Child
        //(
        //    @UserID varchar(50),
        //	@RSR_SurveyNo nvarchar(50)


        //        Get_Legal_Details]
        //(@ProjectID varchar(50),@ReqNo varchar(50))


        //        [dbo].[Insert_Legal_Details]
        //(
        // @LandType int
        //,@ProjectID varchar(75)
        //,@ReqNo varchar(75)
        //,@Category_Type varchar(75)
        //,@Name_Of_The_Petitioner varchar(150)
        //,@Aadhar_PassportNo varchar(75)
        //,@Address nvarchar(1000)
        //,@SurveyNo nvarchar(1000)
        //,@Status_Of_LandParcel varchar(75)
        //,@Extent decimal(18,2)
        //,@Category_ID int
        //,@Sub_Categort_ID int
        //,@OS_Writ_SLPNo varchar(75)
        //,@CaseGist varchar(75)
        //,@GP_Date datetime
        //, @GP_FilePath   nvarchar(MAX)
        //,@Para_wise_Remarks_Date datetime
        //, @Remarks_FilePath  nvarchar(MAX)
        //,@Draft_Counter_Date datetime
        //, @Draft_Counter_FilePath    nvarchar(MAX)
        //,@Due_Date_To_Final_Counter datetime
        //, @Interim_Order_Passed_Date datetime
        //,@Interim_Order_Passed_Date_FilePath nvarchar(MAX)
        //,@Filling_of_Counter_Affidavit_Date datetime
        //, @Filling_of_Counter_Affidavit_Date_FilePath    nvarchar(MAX)
        //,@Final_Counter datetime
        //, @StageID   int
        //,@Final_Outcome varchar(75)
        //,@Final_Outcome_FilePath nvarchar(MAX)
        //,@CreatedBy varchar(50)
        //,@Legal_Details_Child as  Type_Legal_Details_Child Readonly


        //        [dbo].[Get_SurveyNo_Legal]
        //(@ProjectID varchar(50),@RegID varchar(50),@Type int)
        //RSR_SubDivision

        //[dbo].[Get_LAO_Details_Legal]
        //(@ProjectID varchar(50),@RegID varchar(50),@Type int,@SurveyNo nvarchar(250))
        // A.IDK[IDK] ,[RSR_TotalExtent] ,[RSR_SubDivision]  ,[RSR_SubDivisionExtent]  ,[ClasificationLand]  
        //     ,A.ClasificationLand[Description]  ,A.LandTypeID  ,A.LandTypeID as LandType  ,[KhataNo]  
        //     ,[AadharNo]  ,[NameOfPattadhar] ,[Father_HusbandName],[PattadharExtent]  ,[ExtentSelection]  
        //     ,[AreaUnderRequisition] ,[East] ,[West]  ,[North]  ,[South] ,[Mobile_Number]









        //        Get_Requisiton_Requests_By_ProjectID_Court]
        //(
        //	 @ProjectID varchar(50)

        //Registration_ID

        //        Get_Courts_Master
        //Court_Category_id, Court_Category_Type

        //Get_Sub_Courts_Master]
        //(
        //	@CourtID varchar(30)
        //Sub_Court_Category_Id,Sub_Court_Category_Type

        //Get_Case_Stage
        //Stage_Id,Stage_Name

        #endregion


        #region "Profarma"
        public DataTable GetProjectsAwardFormIXLandAquasition(string UserID, string DistID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Project_Name_Get_LAO_Award_Land_Acquisition";
                cmd.Parameters.AddWithValue("@UserID", UserID);
                cmd.Parameters.AddWithValue("@did", DistID);

                //               Project_Name_Get_LAO_Award]    
                //(@did varchar(5),  
                //@UserID varchar(50)) 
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

        public DataTable GetRequisitionNoAwardFormIXLandAquasition(string ProjectID, string UserID, string DistID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Requisiton_Requests_By_ProjectID_LAO_Award_Land_Acquisition";
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                cmd.Parameters.AddWithValue("@Lao_UserID", UserID);
                cmd.Parameters.AddWithValue("@DistID", DistID);

                //                Get_Requisiton_Requests_By_ProjectID_LAO_Award]  
                //(
                // @ProjectID varchar(50),  
                // @Lao_UserID varchar(50),
                // @DistID int

                //Registration_ID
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

        public DataTable GetPNIDAwardFormIXLandAquasition(string UserID, string ProjectID, string DistID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "GET_PNID_Award_Land_Acquisition";
                cmd.Parameters.AddWithValue("@LAO_UserID", UserID);
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                cmd.Parameters.AddWithValue("@DistID", DistID);

                //                GET_PNID_Award]    
                //(
                // @LAO_UserID varchar(20),    
                // @ProjectID varchar(30), --requisition Number
                // @DistID int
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

        public DataTable GetDDFormIXLandAquasition(string DistID, string ProjectID, string Req_ID, string PNID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_DD_ID_Form_IX_Land_Acquisition";
                cmd.Parameters.AddWithValue("@DistID", DistID);
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                cmd.Parameters.AddWithValue("@Req_ID", Req_ID);
                cmd.Parameters.AddWithValue("@PNID", PNID);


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

        public DataSet GetAwardNoLandAquasition(string did, string ProjectID, string RequisitionNo, string PIN, string DDID,string Type)
        {
            SqlConnection con = Connections2.GetConnection();
            DataSet dtPdata = new DataSet();
            DataSet dsRefData = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Award_No_Land_Acquisition";
                cmd.Parameters.AddWithValue("@did", did);
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                cmd.Parameters.AddWithValue("@RequisitionNo", RequisitionNo);
                cmd.Parameters.AddWithValue("@PIN", PIN);
                cmd.Parameters.AddWithValue("@DDID", DDID);
                cmd.Parameters.AddWithValue("@Type", Type);
                cmd.Connection = con;
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dtPdata);
                return dtPdata;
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

        public DataSet GetSurveyNoLandAquasition(string did, string ProjectID, string RequisitionNo, string PIN, string DDID, string Aid, string agtype)
        {
            SqlConnection con = Connections2.GetConnection();
            DataSet dtPdata = new DataSet();
            DataSet dsRefData = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Survey_No_Land_Acquisition";
                cmd.Parameters.AddWithValue("@did", did);
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                cmd.Parameters.AddWithValue("@RequisitionNo", RequisitionNo);
                cmd.Parameters.AddWithValue("@PIN", PIN);
                cmd.Parameters.AddWithValue("@DDID", DDID);
                cmd.Parameters.AddWithValue("@AwardNo", Aid);
                cmd.Parameters.AddWithValue("@Type", agtype);
                cmd.Connection = con;
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dtPdata);
                return dtPdata;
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

        #region PN FLow New 

        public DataSet GetPNCOLNew(string appid)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "COL_PN_Get_NEW";
                cmd.Parameters.AddWithValue("@Req_Number", appid);
                //@UserID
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


        public DataSet GetPNCOLNewByPN(string pnid)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "COL_PN_Get_BY_PN_NEW";

                cmd.Parameters.AddWithValue("@PNID", pnid);
                //@UserID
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


        public bool UpdateCOLApproverejectstatus(string status, string regid, string remarks, string updateby, string fstatus, string filepath, string PNID, string COLtoLAO_PN_Final_Path)
        {
            bool result = false;
            SqlConnection con = Connections2.GetConnection();
            SqlCommand objCmd = null;

            try
            {
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }
                objCmd = new SqlCommand("COL_PN_Update_NEW", con);
                objCmd.CommandType = CommandType.StoredProcedure;
                objCmd.Parameters.AddWithValue("@Req_Number", regid);
                objCmd.Parameters.AddWithValue("@Status", status);
                objCmd.Parameters.AddWithValue("@Remarks", remarks);
                objCmd.Parameters.AddWithValue("@PNID", PNID);
                objCmd.Parameters.AddWithValue("@Create_By", updateby);
                if (filepath == "")
                {
                    objCmd.Parameters.AddWithValue("@FilePath", DBNull.Value);
                }
                else
                {
                    objCmd.Parameters.AddWithValue("@FilePath", filepath);
                }
                if (filepath == "")
                {
                    objCmd.Parameters.AddWithValue("@Col_PN_FilePath", DBNull.Value);
                }
                else
                {
                    objCmd.Parameters.AddWithValue("@Col_PN_FilePath", filepath);
                }
                if (COLtoLAO_PN_Final_Path == "")
                {
                    objCmd.Parameters.AddWithValue("@COLtoLAO_PN_Final_Path", DBNull.Value);

                }
                else
                {
                    objCmd.Parameters.AddWithValue("@COLtoLAO_PN_Final_Path", COLtoLAO_PN_Final_Path);

                }
                int count = objCmd.ExecuteNonQuery();
                if (count > 0)
                {
                    result = true;
                }
                else
                {
                    result = false;
                }

            }
            catch (SqlException e)
            {
                // throw new Exception(e.Message.ToString());
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

            return result;
        }


        public DataSet GetPNJCNew(string appid)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "JC_PN_Get_NEW";
                cmd.Parameters.AddWithValue("@Req_Number", appid);
                //@UserID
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


        public DataSet GetPNJCNewByPN(string pnid)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "JC_PN_Get_BY_PN_NEW";

                cmd.Parameters.AddWithValue("@PNID", pnid);
                //@UserID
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


        public bool UpdateJCApproverejectstatus(string status, string regid, string remarks, string updateby, string fstatus, string filepath, string PNID)
        {
            bool result = false;
            SqlConnection con = Connections2.GetConnection();
            SqlCommand objCmd = null;

            try
            {
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }
                objCmd = new SqlCommand("JC_PN_Update_NEW", con);
                objCmd.CommandType = CommandType.StoredProcedure;
                objCmd.Parameters.AddWithValue("@Req_Number", regid);
                objCmd.Parameters.AddWithValue("@Status", status);
                objCmd.Parameters.AddWithValue("@Remarks", remarks);
                objCmd.Parameters.AddWithValue("@PNID", PNID);
                objCmd.Parameters.AddWithValue("@Create_By", updateby);
                if (filepath == "")
                {
                    objCmd.Parameters.AddWithValue("@JC_FilePath", DBNull.Value);
                }
                else
                {
                    objCmd.Parameters.AddWithValue("@JC_FilePath", filepath);
                }


                int count = objCmd.ExecuteNonQuery();
                if (count > 0)
                {
                    result = true;
                }
                else
                {
                    result = false;
                }

            }
            catch (SqlException e)
            {
                // throw new Exception(e.Message.ToString());
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

            return result;
        }


        public DataSet GetPNDRONew(string appid)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "DRO_PN_Get_NEW";
                cmd.Parameters.AddWithValue("@Req_Number", appid);
                //@UserID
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


        public DataSet GetPNDRONewByPN(string pnid)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "DRO_PN_Get_BY_PN_NEW";

                cmd.Parameters.AddWithValue("@PNID", pnid);
                //@UserID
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


        public bool UpdateDROApproverejectstatus(string status, string regid, string remarks, string updateby, string fstatus, string filepath, string PNID)
        {
            bool result = false;
            SqlConnection con = Connections2.GetConnection();
            SqlCommand objCmd = null;

            try
            {
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }
                objCmd = new SqlCommand("DRO_PN_Update_NEW", con);
                objCmd.CommandType = CommandType.StoredProcedure;
                objCmd.Parameters.AddWithValue("@Req_Number", regid);
                objCmd.Parameters.AddWithValue("@Status", status);
                objCmd.Parameters.AddWithValue("@Remarks", remarks);
                objCmd.Parameters.AddWithValue("@PNID", PNID);
                objCmd.Parameters.AddWithValue("@Create_By", updateby);
                if (filepath == "")
                {
                    objCmd.Parameters.AddWithValue("@DRO_FilePath", DBNull.Value);
                }
                else
                {
                    objCmd.Parameters.AddWithValue("@DRO_FilePath", filepath);
                }


                int count = objCmd.ExecuteNonQuery();
                if (count > 0)
                {
                    result = true;
                }
                else
                {
                    result = false;
                }

            }
            catch (SqlException e)
            {
                // throw new Exception(e.Message.ToString());
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

            return result;
        }

        public DataSet GetPNAONew(string appid)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "AO_PN_Get_NEW";
                cmd.Parameters.AddWithValue("@Req_Number", appid);
                //@UserID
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


        public DataSet GetPNAONewByPN(string pnid)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "AO_PN_Get_BY_PN_NEW";

                cmd.Parameters.AddWithValue("@PNID", pnid);
                //@UserID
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


        public bool UpdateAOApproverejectstatus(string status, string regid, string remarks, string updateby, string fstatus, string filepath, string PNID)
        {
            bool result = false;
            SqlConnection con = Connections2.GetConnection();
            SqlCommand objCmd = null;

            try
            {
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }
                objCmd = new SqlCommand("AO_PN_Update_NEW", con);
                objCmd.CommandType = CommandType.StoredProcedure;
                objCmd.Parameters.AddWithValue("@Req_Number", regid);
                objCmd.Parameters.AddWithValue("@Status", status);
                objCmd.Parameters.AddWithValue("@Remarks", remarks);
                objCmd.Parameters.AddWithValue("@PNID", PNID);
                objCmd.Parameters.AddWithValue("@Create_By", updateby);
                if (filepath == "")
                {
                    objCmd.Parameters.AddWithValue("@AO_FilePath", DBNull.Value);
                    // objCmd.Parameters.AddWithValue("@FilePath", DBNull.Value);
                }
                else
                {
                    objCmd.Parameters.AddWithValue("@AO_FilePath", filepath);
                    //objCmd.Parameters.AddWithValue("@FilePath", filepath);
                }


                int count = objCmd.ExecuteNonQuery();
                if (count > 0)
                {
                    result = true;
                }
                else
                {
                    result = false;
                }

            }
            catch (SqlException e)
            {
                // throw new Exception(e.Message.ToString());
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

            return result;
        }

        public DataSet GetPNSANew(string appid)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SA_PN_Get_NEW";
                cmd.Parameters.AddWithValue("@Req_Number", appid);
                //@UserID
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


        public DataSet GetPNSANewByPN(string pnid)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SA_PN_Get_BY_PN_NEW";

                cmd.Parameters.AddWithValue("@PNID", pnid);
                //@UserID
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


        public bool UpdateSAApproverejectstatus(string status, string regid, string remarks, string updateby, string fstatus, string filepath, string PNID)
        {
            bool result = false;
            SqlConnection con = Connections2.GetConnection();
            SqlCommand objCmd = null;

            try
            {
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }
                objCmd = new SqlCommand("SA_PN_Update_NEW", con);
                objCmd.CommandType = CommandType.StoredProcedure;
                objCmd.Parameters.AddWithValue("@Req_Number", regid);
                objCmd.Parameters.AddWithValue("@Status", status);
                objCmd.Parameters.AddWithValue("@Remarks", remarks);
                objCmd.Parameters.AddWithValue("@PNID", PNID);
                objCmd.Parameters.AddWithValue("@Create_By", updateby);
                if (filepath == "")
                {
                    objCmd.Parameters.AddWithValue("@SA_FilePath", DBNull.Value);
                    // objCmd.Parameters.AddWithValue("@FilePath", DBNull.Value);
                }
                else
                {
                    objCmd.Parameters.AddWithValue("@SA_FilePath", filepath);
                    //objCmd.Parameters.AddWithValue("@FilePath", filepath);
                }


                int count = objCmd.ExecuteNonQuery();
                if (count > 0)
                {
                    result = true;
                }
                else
                {
                    result = false;
                }

            }
            catch (SqlException e)
            {
                // throw new Exception(e.Message.ToString());
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

            return result;
        }




        #endregion




        #region DD FLow New 

        public DataSet GetDDCOLNew(string appid, string PNID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "COL_DD_Get_NEW";
                cmd.Parameters.AddWithValue("@Req_Number", appid);
                cmd.Parameters.AddWithValue("@PNID", PNID);
                //@UserID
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


        public DataSet GetCOLNewByDD(string ddid)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "COL_DD_Get_BY_DD_NEW";

                cmd.Parameters.AddWithValue("@DDID", ddid);
                //@UserID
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


        public bool UpdateCOLApproverejectDDstatus(string status, string regid, string remarks, string updateby, string fstatus, string filepath, string DDID)
        {
            bool result = false;
            SqlConnection con = Connections2.GetConnection();
            SqlCommand objCmd = null;

            try
            {
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }
                objCmd = new SqlCommand("COL_DD_Update_NEW", con);
                objCmd.CommandType = CommandType.StoredProcedure;
                objCmd.Parameters.AddWithValue("@Req_Number", regid);
                objCmd.Parameters.AddWithValue("@Status", status);
                objCmd.Parameters.AddWithValue("@Remarks", remarks);
                objCmd.Parameters.AddWithValue("@DDID", DDID);
                objCmd.Parameters.AddWithValue("@Create_By", updateby);
                if (filepath == "")
                {
                    objCmd.Parameters.AddWithValue("@Col_DD_FilePath", DBNull.Value);
                }
                else
                {
                    objCmd.Parameters.AddWithValue("@Col_DD_FilePath", filepath);
                }
                if (filepath == "")
                {
                    objCmd.Parameters.AddWithValue("@FilePath", DBNull.Value);
                }
                else
                {
                    objCmd.Parameters.AddWithValue("@FilePath", filepath);
                }
                if (filepath == "")
                {
                    objCmd.Parameters.AddWithValue("@COLtoLAO_PN_Final_Path", DBNull.Value);
                }
                else
                {
                    objCmd.Parameters.AddWithValue("@COLtoLAO_PN_Final_Path", filepath);
                }

                int count = objCmd.ExecuteNonQuery();
                if (count > 0)
                {
                    result = true;
                }
                else
                {
                    result = false;
                }

            }
            catch (SqlException e)
            {
                // throw new Exception(e.Message.ToString());
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

            return result;
        }


        public DataSet GetDDJCNew(string appid, string PNID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "JC_DD_Get_NEW";
                cmd.Parameters.AddWithValue("@Req_Number", appid);
                cmd.Parameters.AddWithValue("@PNID", PNID);
                //@UserID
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


        public DataSet GetJCNewByDD(string ddid)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "JC_DD_Get_BY_DD_NEW";

                cmd.Parameters.AddWithValue("@DDID", ddid);
                //@UserID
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


        public bool UpdateJCApproverejectDDstatus(string status, string regid, string remarks, string updateby, string fstatus, string filepath, string DDID)
        {
            bool result = false;
            SqlConnection con = Connections2.GetConnection();
            SqlCommand objCmd = null;

            try
            {
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }
                objCmd = new SqlCommand("JC_DD_Update_NEW", con);
                objCmd.CommandType = CommandType.StoredProcedure;
                objCmd.Parameters.AddWithValue("@Req_Number", regid);
                objCmd.Parameters.AddWithValue("@Status", status);
                objCmd.Parameters.AddWithValue("@Remarks", remarks);
                objCmd.Parameters.AddWithValue("@DDID", DDID);
                objCmd.Parameters.AddWithValue("@Create_By", updateby);
                if (filepath == "")
                {
                    objCmd.Parameters.AddWithValue("@JC_FilePath", DBNull.Value);
                }
                else
                {
                    objCmd.Parameters.AddWithValue("@JC_FilePath", filepath);
                }


                int count = objCmd.ExecuteNonQuery();
                if (count > 0)
                {
                    result = true;
                }
                else
                {
                    result = false;
                }

            }
            catch (SqlException e)
            {
                // throw new Exception(e.Message.ToString());
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

            return result;
        }


        public DataSet GetDDDRONew(string appid, string PNID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "DRO_DD_Get_NEW";
                cmd.Parameters.AddWithValue("@Req_Number", appid);
                cmd.Parameters.AddWithValue("@PNID", PNID);
                //@UserID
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


        public DataSet GetDDDRONewByPN(string ddid)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "DRO_DD_Get_BY_DD_NEW";

                cmd.Parameters.AddWithValue("@DDID", ddid);
                //@UserID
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


        public bool UpdateDROApproverejectDDstatus(string status, string regid, string remarks, string updateby, string fstatus, string filepath, string DDID)
        {
            bool result = false;
            SqlConnection con = Connections2.GetConnection();
            SqlCommand objCmd = null;

            try
            {
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }
                objCmd = new SqlCommand("DRO_DD_Update_NEW", con);
                objCmd.CommandType = CommandType.StoredProcedure;
                objCmd.Parameters.AddWithValue("@Req_Number", regid);
                objCmd.Parameters.AddWithValue("@Status", status);
                objCmd.Parameters.AddWithValue("@Remarks", remarks);
                objCmd.Parameters.AddWithValue("@DDID", DDID);
                objCmd.Parameters.AddWithValue("@Create_By", updateby);
                if (filepath == "")
                {
                    objCmd.Parameters.AddWithValue("@DRO_FilePath", DBNull.Value);
                }
                else
                {
                    objCmd.Parameters.AddWithValue("@DRO_FilePath", filepath);
                }


                int count = objCmd.ExecuteNonQuery();
                if (count > 0)
                {
                    result = true;
                }
                else
                {
                    result = false;
                }

            }
            catch (SqlException e)
            {
                // throw new Exception(e.Message.ToString());
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

            return result;
        }

        public DataSet GetDDAONew(string appid, string PNID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "AO_DD_Get_NEW";
                cmd.Parameters.AddWithValue("@Req_Number", appid);
                cmd.Parameters.AddWithValue("@PNID", PNID);
                //@UserID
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


        public DataSet GetDDAONewByPN(string pnid)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "AO_DD_Get_BY_DD_NEW";

                cmd.Parameters.AddWithValue("@DDID", pnid);
                //@UserID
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


        public bool UpdateAOApproverejectDDstatus(string status, string regid, string remarks, string updateby, string fstatus, string filepath, string DDID)
        {
            bool result = false;
            SqlConnection con = Connections2.GetConnection();
            SqlCommand objCmd = null;

            try
            {
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }
                objCmd = new SqlCommand("AO_DD_Update_NEW", con);
                objCmd.CommandType = CommandType.StoredProcedure;
                objCmd.Parameters.AddWithValue("@Req_Number", regid);
                objCmd.Parameters.AddWithValue("@Status", status);
                objCmd.Parameters.AddWithValue("@Remarks", remarks);
                objCmd.Parameters.AddWithValue("@DDID", DDID);
                objCmd.Parameters.AddWithValue("@Create_By", updateby);
                if (filepath == "")
                {
                    objCmd.Parameters.AddWithValue("@AO_FilePath", DBNull.Value);
                    // objCmd.Parameters.AddWithValue("@FilePath", DBNull.Value);
                }
                else
                {
                    objCmd.Parameters.AddWithValue("@AO_FilePath", filepath);
                    //objCmd.Parameters.AddWithValue("@FilePath", filepath);
                }


                int count = objCmd.ExecuteNonQuery();
                if (count > 0)
                {
                    result = true;
                }
                else
                {
                    result = false;
                }

            }
            catch (SqlException e)
            {
                // throw new Exception(e.Message.ToString());
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

            return result;
        }

        public DataSet GetDDSANew(string appid, string PNID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SA_DD_Get_NEW";
                cmd.Parameters.AddWithValue("@Req_Number", appid);
                cmd.Parameters.AddWithValue("@PNID", PNID);
                //@UserID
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


        public DataSet GetDDSANewByPN(string DDid)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SA_DD_Get_BY_DD_NEW";

                cmd.Parameters.AddWithValue("@DDID", DDid);
                //@UserID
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


        public bool UpdateSAApproverejectDDstatus(string status, string regid, string remarks, string updateby, string fstatus, string filepath, string DDID)
        {
            bool result = false;
            SqlConnection con = Connections2.GetConnection();
            SqlCommand objCmd = null;

            try
            {
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }
                objCmd = new SqlCommand("SA_DD_Update_NEW", con);
                objCmd.CommandType = CommandType.StoredProcedure;
                objCmd.Parameters.AddWithValue("@Req_Number", regid);
                objCmd.Parameters.AddWithValue("@Status", status);
                objCmd.Parameters.AddWithValue("@Remarks", remarks);
                objCmd.Parameters.AddWithValue("@DDID", DDID);
                objCmd.Parameters.AddWithValue("@Create_By", updateby);
                if (filepath == "")
                {
                    objCmd.Parameters.AddWithValue("@SA_FilePath", DBNull.Value);
                    // objCmd.Parameters.AddWithValue("@FilePath", DBNull.Value);
                }
                else
                {
                    objCmd.Parameters.AddWithValue("@SA_FilePath", filepath);
                    //objCmd.Parameters.AddWithValue("@FilePath", filepath);
                }


                int count = objCmd.ExecuteNonQuery();
                if (count > 0)
                {
                    result = true;
                }
                else
                {
                    result = false;
                }

            }
            catch (SqlException e)
            {
                // throw new Exception(e.Message.ToString());
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

            return result;
        }




        #endregion
        public class FinalClass
        {
            public string DistID { get; set; }
            public string ProjectID { get; set; }
            public string RequisitionNo { get; set; }
            public string PNID { get; set; }

            public string DDID { get; set; }
        }

        public class PnVillages
        {
            //           @LandType varchar(100)
            //, @ProjectName  varchar(250)
            //, @DistrictID int
            //, @MandalID  int
            //, @VillageID  bigint
            //, @ScheduleCategory varchar(100)
            //, @CreatedBy varchar(50)
            public string LandType { get; set; }
            public string ProjectName { get; set; }
            public string DistrictID { get; set; }
            public string MandalID { get; set; }
            public string VillageID { get; set; }
            public string ScheduleCategory { get; set; }
            public string CreatedBy { get; set; }
        }

        public class LandParcelMVParams
        {
            public string Extent { get; set; }
            public string IDK { get; set; }
            public string ProjectID { get; set; }
            public string RequisitionNo { get; set; }
            public string PNID { get; set; }
            public string DDID { get; set; }
            public string Status { get; set; }
            public string CreatedBy { get; set; }
            public string DateOfPublication { get; set; }
            public DataTable LandParcelDetails { get; set; }
            public DataTable LandParcelDetailsStatusIDK { get; set; }
            public string FlagRadio1 { get; set; }
            public string FlagRadio2 { get; set; }
            public string FlagRadio3 { get; set; }

        }







    }
}
