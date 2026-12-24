using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;

namespace DAL
{

    public class BeneficiaryDetails
    {

        public string InAndOut { get; set; }
        public string AmountSCSTScheduled { get; set; }
        public string Did { get; set; }
        public string Mid { get; set; }
        public string HabitationName { get; set; }

        public string PDFNo { get; set; }
        public string SESNo { get; set; }
        public string BeneficiaryName { get; set; }
        public string FatherName { get; set; }
        public string HusbandName { get; set; }
        public string WifeName { get; set; }
        public string Gender { get; set; }
        public string LiveDead { get; set; }
        public DateTime? DateOfDeath { get; set; }
        public string Relation { get; set; }
        public string PeriodOfResidence { get; set; }
        public string AgeAsPerSES { get; set; }
        public string SchoolRecords { get; set; }
        public DateTime? DOB { get; set; }
        public string AgeAsPerPN { get; set; }
        public string Married { get; set; }
        public DateTime? DateOfMarriage { get; set; }
        public string Caste { get; set; }
        public string SubCaste { get; set; }
        public string PresentResidence { get; set; }

        public string TatchedHouse { get; set; }
        public string DoorNo { get; set; }
        public string KiranaShop { get; set; }
        public string CattleOwned { get; set; }
        public string CattleshedExisting { get; set; }
        public decimal? AnnualIncomeFamily { get; set; }
        public string MMFarmerCategory { get; set; }
        public string MemberInRegisteredCoop { get; set; }
        public string BPLAPL { get; set; }
        public string RationCardNo { get; set; }
        public string RationCardOrNot { get; set; }
        public string Rationcard { get; set; }
        public string OthersRationcard { get; set; }
        public string AadharNo { get; set; }
        public string VoterIdNo { get; set; }
        public string VoterListDetails { get; set; }
        public string Occupation { get; set; }
        public string PhysicallyHandicapped { get; set; }
        public string IsWidow { get; set; }
        public string IsDivorced { get; set; }
        public string NameOfTheBank { get; set; }
        public string BranchName { get; set; }
        public string IFSCCode { get; set; }
        public string AccountNo { get; set; }
        public string IsAccountInOperation { get; set; }
        public string BankRemarks { get; set; }
        public string HousingUnitProvision { get; set; }
        public string LandForLand { get; set; }
        public string LandSurveyNo { get; set; }
        public string LandExtent { get; set; }
        public string DevelopedLandOffer { get; set; }
        public string AnnuityOrEmployment { get; set; }
        public string SubsistenceDropDown { get; set; }
        public string TransportationCost { get; set; }
        public string CattleShedPettyShopCost { get; set; }
        public string OneTimeGrant { get; set; }
        public string FishingRights { get; set; }
        public string OneTimeResettlementAmount { get; set; }
        public string Stamp { get; set; }
        public string OnlyForSCST { get; set; }
        public string Benefits { get; set; }
        public string Eligible { get; set; }
        public string Remarks { get; set; }

        public string ProvisionFor { get; set; }
        public decimal? amountreceive { get; set; }
        public string Plotnbr { get; set; }
        public string Colonyname { get; set; }

        public string CreatedBy { get; set; }
        public string Final_Submited { get; set; }

        public string fileaadhaar { get; set; }
        public string filefrontration { get; set; }
        public string filebackration { get; set; }
        public string filehouse { get; set; }
        public string filepettykiranashop { get; set; }
        public string filecattleshed { get; set; }
        public string fileelectricityconsumer { get; set; }
        public string filetoilets { get; set; }
        public string filekitchen { get; set; }
        public string fileotheassets { get; set; }
        public string filehousetaxassessmentnumber1 { get; set; }
        public string filepersonwithdisability { get; set; }
        public string filevoterid { get; set; }
        public string filedrivinglicence { get; set; }
        public string fileschooltc { get; set; }
        public string filemarkslist { get; set; }
        public string filepancard { get; set; }
        public string filepassport { get; set; }
        public string fileotherstudycertificate { get; set; }
        public string filemarriagecertificate { get; set; }
        public string filecastecerificate { get; set; }
        // public string filedivorcecerificate { get; set; }
        public string filebankcerificate { get; set; }
        public string filedeathcerificate { get; set; }


    }

    public class UsersDAL
    {
        //SqlConnection conn = null;
        //SqlTransaction tx = null;
        public string Sign_Flag { get; set; }

        public string TokenNo { get; set; }
        public string Password { get; set; }
        public string RoleID { get; set; }
        public string UserName { get; set; }
        public string UserID { get; set; }
        public string IPAddress { get; set; }
        public string CreatedBy { get; set; }
        public string Ans_flag { get; set; }
        public string IsLocked { get; set; }

        public string SessionID { get; set; }

        public string Municipality { get; set; }


        public string Cluster_ID { get; set; }
        public string Village_ID { get; set; }

        public string SuperVisor_ID { get; set; }
        public string IsDefaultPWD { get; set; }
        public string IsProfileupdate { get; set; }
        public string Designation { get; set; }
        public string DesignationUI { get; set; }
        public string ProjectID { get; set; }
        public string ProjectName { get; set; }
        public string District_ID { get; set; }

        public string District_ID_OTS { get; set; }

        public string Mandal_ID { get; set; }

        public string REV_Mandal_ID { get; set; }
        public string Mandal_ID_OTS { get; set; }

        public string Division_id { get; set; }
        public string Division_id_OTS { get; set; }
        public string Constituency_ID { get; set; }
        public string Constituency_ID_OTS { get; set; }
        public string Secreteriat_ID { get; set; }

        public DateTime LastloginDateTime { get; set; }

        public string DistName { get; set; }
        public string DivisionName { get; set; }

        public string ConstituencyName { get; set; }

        public string MandalName { get; set; }

        public string SecName { get; set; }

        public string seccode { get; set; }

        public string VillageName { get; set; }

        public string Esignvillname { get; set; }
        public string Esigndistname { get; set; }

        public String Is_DRO_Updated { get; set; }

        //public string TokenNo { get; set; }

        public string Habitation_ID { get; set; }

        //public UsersDAL()
        //{

        //    conn = Connections2.GetConnection();
        //    tx = null;
        //    if (conn.State == ConnectionState.Closed)
        //    {
        //        conn.Open();
        //    }
        //    if (!conn.Database.Equals("APSHCHousing"))
        //    {
        //        conn.ChangeDatabase("APSHCHousing");
        //    }
        //}



        public DataTable getBrownDataDetails(string AadharNo, string RowId)
        {

            SqlConnection con = Connections2.GetAPRRPACKAGEConnection();

            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_BrownData";
                cmd.Parameters.AddWithValue("@aadharNo", AadharNo);
                cmd.Parameters.AddWithValue("@RowID", RowId);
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


        public DataTable GetLoginUserData(string UserID)
        {

            SqlConnection con = Connections2.GetConnection();
            //   string connstring = Connections.connectionstring;
            //  SqlConnection con = new SqlConnection(Connections.connectionstring);
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Usp_Select_LoginUser_Web";
                cmd.Parameters.AddWithValue("@userId", UserID);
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

        public DataTable GetUser_MobileDetails(string UserID)
        {
            int status = 0;
            //string password = "";
            DataTable dthistory = new DataTable();
            SqlConnection con = Connections2.GetConnection();
            try
            {
                SqlCommand cmd = con.CreateCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_MobileNoforUSerID";
                cmd.Parameters.AddWithValue("@LoginID", UserID.Trim());

                cmd.Connection = con;
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }
                status = cmd.ExecuteNonQuery();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;


            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }
        public DataTable GetLoginUserData_dro(string UserID)
        {

            SqlConnection con = Connections2.GetConnection();
            //   string connstring = Connections.connectionstring;
            //  SqlConnection con = new SqlConnection(Connections.connectionstring);
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_PortalUser_DROData";
                cmd.Parameters.AddWithValue("User_ID", UserID);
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


        public DataTable GetRegisteredesignusers()
        {

            SqlConnection con = Connections2.GetConnection();
            //   string connstring = Connections.connectionstring;
            //  SqlConnection con = new SqlConnection(Connections.connectionstring);
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "GetRegisteredesignusers";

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

        public DataTable Insert_UserIdsallowedforeSign(string UserID, string CreatedBy)
        {

            SqlConnection con = Connections2.GetConnection();
            //   string connstring = Connections.connectionstring;
            //  SqlConnection con = new SqlConnection(Connections.connectionstring);
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Insert_UserIdsallowedforeSign";
                cmd.Parameters.AddWithValue("@UserID", UserID);
                cmd.Parameters.AddWithValue("@createdBy", CreatedBy);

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

        public DataTable GetLoginUserProfile(string UserID)
        {

            SqlConnection con = Connections2.GetConnection();
            //   string connstring = Connections.connectionstring;
            //  SqlConnection con = new SqlConnection(Connections.connectionstring);
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "APSHCL_Profile_Details_Get";
                cmd.Parameters.AddWithValue("@UserId", UserID);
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

        //SaveUserLoggedDetails
        public bool SaveUserLoggedDetails(UsersDAL obj)
        {
            SqlConnection conn = Connections2.GetConnection();
            int status = 0; string ReqID = string.Empty; bool Issucces = false;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Usp_Insert_Userloggeddetails";
                cmd.Parameters.AddWithValue("@userid", obj.UserID);
                cmd.Parameters.AddWithValue("@password", obj.Password);
                cmd.Parameters.AddWithValue("@Ipaddress", obj.IPAddress);
                cmd.Parameters.AddWithValue("@Successflag", obj.Ans_flag);
                cmd.Parameters.AddWithValue("@createdby", obj.CreatedBy);
                cmd.Parameters.AddWithValue("@SessionID", obj.SessionID);
                cmd.Connection = conn;
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }
                status = cmd.ExecuteNonQuery();
                if (status > 0)
                {
                    Issucces = true;
                }
                conn.Close();
                return Issucces;
            }
            catch (SqlException sqx)
            {
                throw sqx;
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
        }

        public DataTable GetSequenceNumber(string TABLE_NAME)
        {
            //string connstring = Connections2.connectionstring;
            //SqlConnection con = new SqlConnection(Connections.connectionstring);
            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "GET_SEQUENCE_NUMBER";
                cmd.Parameters.AddWithValue("@TABLE_NAME", TABLE_NAME);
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



        public DataTable GetVillagesMstr(string ClusterID)
        {
            //string connstring = Connections.connectionstring;
            //SqlConnection con = new SqlConnection(Connections.connectionstring);
            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SDMS_VillageMstr_Get";

                if (string.IsNullOrEmpty(ClusterID))
                {
                    cmd.Parameters.AddWithValue("@Cluster_ID", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@Cluster_ID", ClusterID);
                }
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

        //SDMS_ClusterMstr_Get

        #region SIA
        public DataTable GetProjectName()
        {
            //string connstring = Connections.connectionstring;
            //SqlConnection con = new SqlConnection(Connections.connectionstring);
            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Project_Name_Get_CRR";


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

        #region Get_Requisiton_Requests_By_ProjectID

        public DataTable Get_Requisiton_Requests_By_ProjectID(string ProjectID, string did)
        {
            //string connstring = Connections.connectionstring;
            //SqlConnection con = new SqlConnection(Connections.connectionstring);
            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Requisiton_Requests_By_ProjectID";
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                cmd.Parameters.AddWithValue("@DistID", did);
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

        public DataTable Get_Requisiton_Requests_By_ProjectIDTAH(string ProjectID, string distid)
        {
            //string connstring = Connections.connectionstring;
            //SqlConnection con = new SqlConnection(Connections.connectionstring);
            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Requisiton_Requests_By_ProjectID_Assign_TAH";
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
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

        public DataTable Get_Requisiton_Requests_By_ProjectIDCO(string ProjectID, string distid)
        {
            //string connstring = Connections.connectionstring;
            //SqlConnection con = new SqlConnection(Connections.connectionstring);
            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Requisiton_Requests_By_ProjectID_Assign_CO";
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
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
        public DataTable Get_Requisiton_Requests_By_ProjectIDDUPTAH(string ProjectID, string distid)
        {
            //string connstring = Connections.connectionstring;
            //SqlConnection con = new SqlConnection(Connections.connectionstring);
            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Requisiton_Requests_By_ProjectID_Assign_DTAH";
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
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
        public DataTable Get_Requisiton_Requests_By_ProjectID_AssignLAO(string ProjectID, string distid)
        {
            //string connstring = Connections.connectionstring;
            //SqlConnection con = new SqlConnection(Connections.connectionstring);
            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Requisiton_Requests_By_ProjectID_Assign_LAO";
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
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

        public DataTable Get_TreesStructure_MobileData(string flag)
        {
            SqlConnection con = Connections2.GetAPRRPACKAGEConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_MobileData_Trees_Structures";
                cmd.Parameters.AddWithValue("@flag", flag);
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

        #region SIA Exemption and non Exemption
        public int Save_SIADetails(SIAExemption_Params obj)
        {
            SqlConnection conn = Connections2.GetConnection();
            DataTable dt_result = new DataTable();
            try
            {
                //ProjectId,UploadLetterForSIAExemption,Remarks,CreatedBy,CreatedDate,UpdatedBY,UpdatedDate,SystemIP
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "ExemptionLetter_Insert";
                cmd.Parameters.AddWithValue("@ProjectId", obj.ProjectId);
                cmd.Parameters.AddWithValue("@UploadLetterForSIAExemption", obj.UploadLetterForSIAExemption);
                cmd.Parameters.AddWithValue("@Remarks", obj.Remarks);
                cmd.Parameters.AddWithValue("@CreatedBy", obj.CreatedBy);
                cmd.Parameters.AddWithValue("@CreatedDate", DateTime.Now);
                cmd.Parameters.AddWithValue("@UpdatedBY", obj.UpdatedBY);
                cmd.Parameters.AddWithValue("@UpdatedDate", obj.UpdatedDate);
                cmd.Parameters.AddWithValue("@SystemIP", obj.SystemIP);
                cmd.Parameters.AddWithValue("@ApplicationNumber", obj.ApplicationNumber);
                cmd.Connection = conn;
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }
                int result = cmd.ExecuteNonQuery();
                if (result > 0)
                {
                    return 1;
                }
                else
                {
                    return 0;
                }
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
        }

        public int Save_SIANonExemptionDetails(SIANonExemption_Params obj)
        {
            SqlConnection conn = Connections2.GetConnection();
            DataTable dt_result = new DataTable();
            try
            {
                //ProjectId,UploadLetterForSIAExemption,Remarks,CreatedBy,CreatedDate,UpdatedBY,UpdatedDate,SystemIP
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "NonExemptionLetter_Insert";
                cmd.Parameters.AddWithValue("@ProjectId", obj.ProjectId);
                cmd.Parameters.AddWithValue("@UploadLetterForSIAExemption", obj.UploadLetterForSIAExemption);
                cmd.Parameters.AddWithValue("@Remarks", obj.Remarks);
                cmd.Parameters.AddWithValue("@CreatedBy", obj.CreatedBy);
                cmd.Parameters.AddWithValue("@CreatedDate", DateTime.Now);
                cmd.Parameters.AddWithValue("@UpdatedBY", obj.UpdatedBY);
                cmd.Parameters.AddWithValue("@UpdatedDate", obj.UpdatedDate);
                cmd.Parameters.AddWithValue("@SystemIP", obj.SystemIP);
                cmd.Parameters.AddWithValue("@ApplicationNumber", obj.ApplicationNumber);

                cmd.Connection = conn;
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }
                int result = cmd.ExecuteNonQuery();
                if (result > 0)
                {
                    return 1;
                }
                else
                {
                    return 0;
                }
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
        }






        #endregion

        #region NonsiaExemp FLow
        public int UpdateSIANonExemptionCOL(SIANonExemption_Params obj)
        {
            SqlConnection conn = Connections2.GetConnection();
            DataTable dt_result = new DataTable();
            try
            {
                //ProjectId,UploadLetterForSIAExemption,Remarks,CreatedBy,CreatedDate,UpdatedBY,UpdatedDate,SystemIP
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Update_Req_Child_NE_COL";
                cmd.Parameters.AddWithValue("@Req_ID", obj.ApplicationNumber);
                cmd.Parameters.AddWithValue("@NE_COL_letter_Path", obj.UploadLetterForSIAExemption);
                cmd.Parameters.AddWithValue("@NE_COL_Remarks", obj.Remarks);
                cmd.Parameters.AddWithValue("@Update_By", obj.CreatedBy);


                cmd.Connection = conn;
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }
                int result = cmd.ExecuteNonQuery();
                if (result > 0)
                {
                    return 1;
                }
                else
                {
                    return 0;
                }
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
        }

        public int UpdateSIANonExemptionFinalApprovalCOL(SIAExemption_Params obj)
        {
            SqlConnection conn = Connections2.GetConnection();
            DataTable dt_result = new DataTable();
            try
            {
                //ProjectId,UploadLetterForSIAExemption,Remarks,CreatedBy,CreatedDate,UpdatedBY,UpdatedDate,SystemIP
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Update_Req_Child_NE_COL_Approval";
                cmd.Parameters.AddWithValue("@Req_ID", obj.ApplicationNumber);
                cmd.Parameters.AddWithValue("@StatusID", obj.Status);
                cmd.Parameters.AddWithValue("@Remarks", obj.Remarks);
                cmd.Parameters.AddWithValue("@Update_By", obj.UpdatedBY);
                cmd.Parameters.AddWithValue("@NE_COL_SIA_Final_Report_Path", obj.SIAFinalreport);
                cmd.Parameters.AddWithValue("@NE_COL_Gramasabha_Resolution_Path", obj.Gramasabharesolution);
                cmd.Parameters.AddWithValue("@NE_COL_Expert_Report_Path", obj.Expertcommitteereport);
                cmd.Parameters.AddWithValue("@ProjectID", obj.ProjectId);
                cmd.Parameters.AddWithValue("@SystemIP", obj.SystemIP);

                cmd.Connection = conn;
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }
                int result = cmd.ExecuteNonQuery();
                if (result > 0)
                {
                    return 1;
                }
                else
                {
                    return 0;
                }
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
        }

        public bool UpdateApproverejectstatusCRR(string status, string regid, string remarks, string updateby, string filepath)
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
                objCmd = new SqlCommand("Update_Req_Child_NE_COMM", con);
                objCmd.CommandType = CommandType.StoredProcedure;
                objCmd.Parameters.AddWithValue("@Req_ID", regid);
                objCmd.Parameters.AddWithValue("@StatusID", status);
                objCmd.Parameters.AddWithValue("@Remarks", remarks);
                objCmd.Parameters.AddWithValue("@Update_By", updateby);
                objCmd.Parameters.AddWithValue("@FilePath", filepath);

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
            catch (SqlException ex)
            {
                throw ex;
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
        public bool UpdateApproverejectstatusJD(string status, string regid, string remarks, string updateby, string filepath)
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
                objCmd = new SqlCommand("Update_Req_Child_NE_JD", con);
                objCmd.CommandType = CommandType.StoredProcedure;
                objCmd.Parameters.AddWithValue("@Req_ID", regid);
                objCmd.Parameters.AddWithValue("@StatusID", status);
                objCmd.Parameters.AddWithValue("@Remarks", remarks);
                objCmd.Parameters.AddWithValue("@Update_By", updateby);
                objCmd.Parameters.AddWithValue("@FilePath", filepath);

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

        public bool UpdateApproverejectstatusSUPT(string status, string regid, string remarks, string updateby, string filepath)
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
                objCmd = new SqlCommand("Update_Req_Child_NE_SUPT", con);
                objCmd.CommandType = CommandType.StoredProcedure;
                objCmd.Parameters.AddWithValue("@Req_ID", regid);
                objCmd.Parameters.AddWithValue("@StatusID", status);
                objCmd.Parameters.AddWithValue("@Remarks", remarks);
                objCmd.Parameters.AddWithValue("@Update_By", updateby);
                objCmd.Parameters.AddWithValue("@FilePath", filepath);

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
        public DataTable GetNonsiaExcempbyID(string regid)
        {
            //string connstring = Connections.connectionstring;
            //SqlConnection con = new SqlConnection(Connections.connectionstring);
            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Req_Child_NE_ByID";

                cmd.Parameters.AddWithValue("@Req_ID", regid);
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

        public DataTable GetRemarks(string regid)
        {
            //string connstring = Connections.connectionstring;
            //SqlConnection con = new SqlConnection(Connections.connectionstring);
            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Remarks_Req_Child_NE";

                cmd.Parameters.AddWithValue("@ReqID", regid);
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

        public DataSet GetRequestsCRR(string status)
        {
            //string connstring = Connections.connectionstring;
            //SqlConnection con = new SqlConnection(Connections.connectionstring);
            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Req_Child_NE_COMM";
                if (status == "")
                {
                    cmd.Parameters.AddWithValue("@StatusID", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@StatusID", status);
                }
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
        public DataSet GetRequestsJD(string status, string userid)
        {
            //string connstring = Connections.connectionstring;
            //SqlConnection con = new SqlConnection(Connections.connectionstring);
            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Req_Child_NE_JD";
                if (status == "")
                {
                    cmd.Parameters.AddWithValue("@StatusID", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@StatusID", status);
                }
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

        public DataSet GetRequestsSUPT(string status)
        {
            //string connstring = Connections.connectionstring;
            //SqlConnection con = new SqlConnection(Connections.connectionstring);
            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Req_Child_NE_SUPT";
                if (status == "")
                {
                    cmd.Parameters.AddWithValue("@StatusID", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@StatusID", status);
                }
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

        #region binding grid
        public DataTable GetSIAExeption(string ProjectId)
        {
            //string connstring = Connections.connectionstring;
            //SqlConnection con = new SqlConnection(Connections.connectionstring);
            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_ExemptionLetter_Details";
                cmd.Parameters.AddWithValue("@ProjectID", ProjectId);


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

        //NOnExemptionLetter_Get

        public DataTable GetSIANonExeption(string ProjectId)
        {
            //string connstring = Connections.connectionstring;
            //SqlConnection con = new SqlConnection(Connections.connectionstring);
            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_NonExemptionLetter_Details";
                cmd.Parameters.AddWithValue("@ProjectID", ProjectId);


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

        #endregion
        public DataTable GetClusterMstr()
        {
            //string connstring = Connections.connectionstring;
            //SqlConnection con = new SqlConnection(Connections.connectionstring);
            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SDMS_ClusterMstr_Get";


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
        #region Appendix Report
        public DataTable GetRequisitionReport()
        {
            //string connstring = Connections.connectionstring;
            //SqlConnection con = new SqlConnection(Connections.connectionstring);
            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Requistion_Requests";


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

        public DataTable GetLAODD(string laoid, string pid, string did)
        {
            //string connstring = Connections.connectionstring;
            //SqlConnection con = new SqlConnection(Connections.connectionstring);
            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "GET_PNID_DD";
                cmd.Parameters.AddWithValue("@LAO_UserID", laoid);
                cmd.Parameters.AddWithValue("@ProjectID", pid);
                cmd.Parameters.AddWithValue("@DistID", did);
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


        public DataTable GetPurpose(string pid, string appid, string pnid)
        {
            //string connstring = Connections.connectionstring;
            //SqlConnection con = new SqlConnection(Connections.connectionstring);
            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Purpose_LandAcqui";
                cmd.Parameters.AddWithValue("@ProjectID", pid);
                cmd.Parameters.AddWithValue("@RegID", appid);
                cmd.Parameters.AddWithValue("@PNID", pnid);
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
        public DataSet GetColRequestReport(string DistId, string status, string userid)
        {
            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Requistion_Requests_COL";

                cmd.Parameters.AddWithValue("@DistId", DistId);
                if (status == "")
                {
                    cmd.Parameters.AddWithValue("@StatusID", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@StatusID", status);
                }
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

        public DataSet GetSECRequestReport(string Userid, string status)
        {
            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Requistion_Requests_SEC";

                cmd.Parameters.AddWithValue("@Userid", Userid);
                if (status == "")
                {
                    cmd.Parameters.AddWithValue("@StatusID", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@StatusID", status);
                }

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

        public DataSet GETREQUISTION_REQUESTS_COMM(string DistId)
        {
            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "GET_REQUISTION_REQUESTS_COMM";

                // cmd.Parameters.AddWithValue("@DistId", DistId);
                if (DistId == "")
                {
                    cmd.Parameters.AddWithValue("@DistId", "0");
                }
                else
                {
                    cmd.Parameters.AddWithValue("@DistId", DistId);
                }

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

        public DataSet GetLAORequest(string DistId, string status, string userid)
        {
            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Requistion_Requests_LAO2";

                cmd.Parameters.AddWithValue("@DistId", DistId);
                cmd.Parameters.AddWithValue("@UserID", userid);
                if (status == "")
                {
                    cmd.Parameters.AddWithValue("@StatusID", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@StatusID", status);
                }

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

        public DataSet GetLAORequestEdit(string DistId, string status, string userid)
        {
            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Requistion_Requests_LAO_EDIT";

                cmd.Parameters.AddWithValue("@DistId", DistId);
                cmd.Parameters.AddWithValue("@UserID", userid);
                if (status == "")
                {
                    cmd.Parameters.AddWithValue("@StatusID", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@StatusID", status);
                }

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
        #region TAH
        public DataSet GetTAHRequest(string DistId, string status, string userid)
        {
            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Requistion_Requests_TAH2";
                cmd.Parameters.AddWithValue("@UserID", userid);
                cmd.Parameters.AddWithValue("@DistId", DistId);
                if (status == "")
                {
                    cmd.Parameters.AddWithValue("@StatusID", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@StatusID", status);
                }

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

        public DataSet GetTahRequestReportEdit(string DistId, string status, string userid)
        {
            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Requistion_Requests_TAH_EDIT";
                cmd.Parameters.AddWithValue("@UserID", userid);
                cmd.Parameters.AddWithValue("@DistId", DistId);
                if (status == "")
                {
                    cmd.Parameters.AddWithValue("@StatusID", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@StatusID", status);
                }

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

        public DataSet GetLaoRequestReport(string DistId)
        {
            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Requistion_Requests_LAO";

                cmd.Parameters.AddWithValue("@DistId", DistId);
                //if (status == "")
                //{
                //    cmd.Parameters.AddWithValue("@StatusID", DBNull.Value);
                //}
                //else
                //{
                //    cmd.Parameters.AddWithValue("@StatusID", status);
                //}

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

        public DataSet GetJCRequestReport(string DistId, string status)
        {
            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Requistion_Requests_JC";

                cmd.Parameters.AddWithValue("@DistId", DistId);
                if (status == "")
                {
                    cmd.Parameters.AddWithValue("@StatusID", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@StatusID", status);
                }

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

        public DataSet GetDRORequestReport(string DistId, string status)
        {
            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Requistion_Requests_DRO";

                cmd.Parameters.AddWithValue("@DistId", DistId);
                if (status == "")
                {
                    cmd.Parameters.AddWithValue("@StatusID", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@StatusID", status);
                }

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


        public DataSet GetDepTAHRequestReport(string DistId, string status, string userid)
        {
            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Requistion_Requests_DTAH";
                cmd.Parameters.AddWithValue("@UserID", userid);
                cmd.Parameters.AddWithValue("@DistId", DistId);
                if (status == "")
                {
                    cmd.Parameters.AddWithValue("@StatusID", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@StatusID", status);
                }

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

        public DataSet GetDepTAHRequestReportEDit(string DistId, string status, string userid)
        {
            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Requistion_Requests_DTAH_EDIT";
                cmd.Parameters.AddWithValue("@UserID", userid);
                cmd.Parameters.AddWithValue("@DistId", DistId);
                if (status == "")
                {
                    cmd.Parameters.AddWithValue("@StatusID", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@StatusID", status);
                }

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


        public DataSet GetAORequestReport(string DistId, string status)
        {
            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Requistion_Requests_AO";

                cmd.Parameters.AddWithValue("@DistId", DistId);
                if (status == "")
                {
                    cmd.Parameters.AddWithValue("@StatusID", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@StatusID", status);
                }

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

        public DataSet GetCOequestReport(string DistId, string status, string userid)
        {
            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Requistion_Requests_CO";
                cmd.Parameters.AddWithValue("@UserID", userid);
                cmd.Parameters.AddWithValue("@DistId", DistId);
                if (status == "")
                {
                    cmd.Parameters.AddWithValue("@StatusID", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@StatusID", status);
                }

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

        public DataSet GetCORequestReportEdit(string DistId, string status, string userid)
        {
            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Requistion_Requests_CO_EDIT";
                cmd.Parameters.AddWithValue("@UserID", userid);
                cmd.Parameters.AddWithValue("@DistId", DistId);
                if (status == "")
                {
                    cmd.Parameters.AddWithValue("@StatusID", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@StatusID", status);
                }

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

        public DataSet GetSECAsstRequestReport(string DistId, string status)
        {
            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Requistion_Requests_SA";

                cmd.Parameters.AddWithValue("@DistId", DistId);
                if (status == "")
                {
                    cmd.Parameters.AddWithValue("@StatusID", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@StatusID", status);
                }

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
        public DataSet GetLAORequestReport(string DistId, string status)
        {
            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Requistion_Requests_JC";

                cmd.Parameters.AddWithValue("@DistId", DistId);
                if (status == "")
                {
                    cmd.Parameters.AddWithValue("@StatusID", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@StatusID", status);
                }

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
        public DataSet GetAppendixReportsData(string RegistrationID)
        {
            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Appendix_Formats";
                cmd.Parameters.AddWithValue("@Registration_id", RegistrationID);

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

        public DataSet GetAppendixReportsDataDynamic(string RegistrationID)
        {
            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Appendix_Formats_Test";
                cmd.Parameters.AddWithValue("@Registration_id", RegistrationID);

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

        public DataSet GetAppendixReportsDataDynamicPreview(string RegistrationID)
        {
            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Appendix_Formats_Test_Priv";
                cmd.Parameters.AddWithValue("@Registration_id", RegistrationID);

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

        public DataSet GetAppendixReportsDataLAO(string ProjectID, string DistId, string pnid, string Autoddid)
        {
            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Appendix_Formats_LAO";
                //@DistID ProjectID
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                cmd.Parameters.AddWithValue("@DistID", DistId);
                cmd.Parameters.AddWithValue("@PNID", pnid);
                cmd.Parameters.AddWithValue("@DDID", Autoddid);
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

        public DataSet GetAppendixReportsDataLAODynamic(string ProjectID, string DistId, string pnid, string Autoddid)
        {
            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Appendix_Formats_LAO_Test";
                //@DistID ProjectID
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                cmd.Parameters.AddWithValue("@DistID", DistId);
                cmd.Parameters.AddWithValue("@PNID", pnid);
                cmd.Parameters.AddWithValue("@DDID", Autoddid);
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

        public DataSet GetAbstarctDDDynamic(string ProjectID, string DistId, string mandalID, string villageID)
        {
            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_RandRSchemeDetailsForDD";
                //@DistID ProjectID
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                cmd.Parameters.AddWithValue("@DistrictID", DistId);
                cmd.Parameters.AddWithValue("@mandalID", mandalID);
                cmd.Parameters.AddWithValue("@villageID", villageID);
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
        public DataTable GetRCNODate(string idk)
        {
            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_RC_DATE_Details";
                //@DistID ProjectID
                cmd.Parameters.AddWithValue("@IDK", idk);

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

        public DataSet GetFormVIData(string ProjectId)
        {
            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Form_6A_Details";
                cmd.Parameters.AddWithValue("@projectID", ProjectId);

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

        public DataTable GetAPSHCLHouseSitePattaDataUIDWise(string UIDNUMBER)
        {
            //string connstring = Connections.connectionstring;
            //SqlConnection con = new SqlConnection(Connections.connectionstring);
            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "APSHCL_HouseSitePattaData_UIDWise_Get";
                if (string.IsNullOrEmpty(UIDNUMBER))
                {
                    cmd.Parameters.AddWithValue("@UID_NUM", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@UID_NUM", UIDNUMBER);
                }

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

        public bool UpdatePasswordDetails(string strUserID, string strPassword)
        {

            int count = 0;

            using (SqlConnection con = Connections2.GetConnection())
            {
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }

                using (SqlTransaction tx = con.BeginTransaction(IsolationLevel.ReadCommitted))
                {
                    using (SqlCommand cmd = new SqlCommand("UPDATE_PASSWORD_BY_USERID", con, tx))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@P_User_ID", strUserID);
                        cmd.Parameters.AddWithValue("@P_Password", strPassword);

                        count = cmd.ExecuteNonQuery();

                        if (count > 0)
                        {
                            tx.Commit();
                            con.Close();
                            return true;
                        }
                        else
                        {
                            tx.Rollback();
                            con.Close();
                            return true;
                        }
                    }
                }

            }
        }
        public bool UpdateUser(string username, string emailid, string mobileno, string userid, string createdby, string desig, string cmfsid, string age, string father, string addres)
        {
            int count = 0;

            using (SqlConnection con = Connections2.GetConnection())
            {
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }

                using (SqlTransaction tx = con.BeginTransaction(IsolationLevel.ReadCommitted))
                {
                    using (SqlCommand cmd = new SqlCommand("APSHCL_Profile_Details_Insert", con, tx))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Profile_Name", username);
                        cmd.Parameters.AddWithValue("@Mobile_Number", mobileno);
                        cmd.Parameters.AddWithValue("@Email", emailid);
                        cmd.Parameters.AddWithValue("@UserId", userid);
                        cmd.Parameters.AddWithValue("@Created_by", createdby);
                        cmd.Parameters.AddWithValue("@currentdesigntion", desig);
                        cmd.Parameters.AddWithValue("@CFMSEmpid", cmfsid);
                        cmd.Parameters.AddWithValue("@age", age);
                        cmd.Parameters.AddWithValue("@Fathername", father);
                        cmd.Parameters.AddWithValue("@CommAddress", addres);

                        count = cmd.ExecuteNonQuery();

                        if (count > 0)
                        {
                            tx.Commit();
                            con.Close();
                            return true;
                        }
                        else
                        {
                            tx.Rollback();
                            con.Close();
                            return true;
                        }
                    }
                }

            }
        }

        public string[] Getlayouts(string prefix)
        {
            List<string> layouts = new List<string>();
            using (SqlConnection conn = Connections2.GetConnection())
            {

                using (SqlCommand cmd = new SqlCommand("APSHCL_Layout_Search", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Layout_ID", prefix);
                    cmd.Connection = conn;
                    conn.Open();
                    using (SqlDataReader sdr = cmd.ExecuteReader())
                    {
                        while (sdr.Read())
                        {
                            layouts.Add(string.Format("{0}-{1}", sdr["Layout_ID"], sdr["Layout_ID"]));
                        }
                    }
                    conn.Close();
                }
                return layouts.ToArray();
            }
        }

        public DataTable Getlayoutsdetails(string layout)
        {
            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "APSHCL_Layout_Details_Get";
                cmd.Parameters.AddWithValue("@Layout_ID", layout);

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
        public DataTable GetSubDivision(string distcode, string user)
        {

            SqlConnection con = Connections2.GetConnection();
            //   string connstring = Connections.connectionstring;
            //  SqlConnection con = new SqlConnection(Connections.connectionstring);
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "APSHCL_SubdivisionMaster_Get";
                cmd.Parameters.AddWithValue("@DistID", distcode);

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

        public DataTable Getmandal(string distcode, string user)
        {

            SqlConnection con = Connections2.GetConnection();
            //   string connstring = Connections.connectionstring;
            //  SqlConnection con = new SqlConnection(Connections.connectionstring);
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "APSHCL_MstrGMandals_Get_Mapping";
                cmd.Parameters.AddWithValue("@District_Code", distcode);

                cmd.Parameters.AddWithValue("@UserID", user);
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
        public DataTable Getvillage(string distcode, string mid, string user)
        {

            SqlConnection con = Connections2.GetConnection();
            //   string connstring = Connections.connectionstring;
            //  SqlConnection con = new SqlConnection(Connections.connectionstring);
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "APSHCL_MstrGVillage_Get_Mapping";
                cmd.Parameters.AddWithValue("@District_Code", distcode);

                cmd.Parameters.AddWithValue("@Mandal_Code", mid);
                cmd.Parameters.AddWithValue("@UserID", user);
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
        public DataTable Getlayout(string distcode, string div, string subdiv, string mid, string vid, string user)
        {

            SqlConnection con = Connections2.GetConnection();
            //   string connstring = Connections.connectionstring;
            //  SqlConnection con = new SqlConnection(Connections.connectionstring);
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "APSHCL_MstrGLayouts_Get";
                cmd.Parameters.AddWithValue("@District_Code", distcode);
                cmd.Parameters.AddWithValue("@division_Code", div);
                cmd.Parameters.AddWithValue("@subdivision_code", subdiv);
                cmd.Parameters.AddWithValue("@mandal_Code", mid);
                cmd.Parameters.AddWithValue("@village_Code", vid);
                cmd.Parameters.AddWithValue("@UserID", user);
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

        public DataTable GetDistricts()
        {

            SqlConnection con = Connections2.GetConnection();
            //   string connstring = Connections.connectionstring;
            //  SqlConnection con = new SqlConnection(Connections.connectionstring);
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_DistrictName";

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
        public DataTable GetDivision(string distcode)
        {

            SqlConnection con = Connections2.GetConnection();
            //   string connstring = Connections.connectionstring;
            //  SqlConnection con = new SqlConnection(Connections.connectionstring);
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "APSHCL_DivisionMaster_Get";
                cmd.Parameters.AddWithValue("@DistID", distcode);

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
        public DataTable GetLayoutbydist(string distcode)
        {

            SqlConnection con = Connections2.GetConnection();
            //   string connstring = Connections.connectionstring;
            //  SqlConnection con = new SqlConnection(Connections.connectionstring);
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "APSHCL_Phase1LayoutDetails_Get";
                cmd.Parameters.AddWithValue("@DistID", distcode);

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
        public DataTable Getlayoutsdetailsbyid(string layout)
        {
            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "APSHCL_Phase1LayoutDetails_By_LayoutID";
                cmd.Parameters.AddWithValue("@LayoutID", layout);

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
        public bool UpdateLayoutdetails(string distid, string divid, string subdivid, string lid)
        {
            int count = 0;

            using (SqlConnection con = Connections2.GetConnection())
            {
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }

                using (SqlTransaction tx = con.BeginTransaction(IsolationLevel.ReadCommitted))
                {
                    using (SqlCommand cmd = new SqlCommand("APSHCL_Phase1LayoutDetails_Update", con, tx))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@DistID", distid);
                        cmd.Parameters.AddWithValue("@DivisionId", divid);
                        cmd.Parameters.AddWithValue("@SubdivisionId", subdivid);
                        cmd.Parameters.AddWithValue("@LayoutID", lid);

                        count = cmd.ExecuteNonQuery();

                        if (count > 0)
                        {
                            tx.Commit();
                            con.Close();
                            return true;
                        }
                        else
                        {
                            tx.Rollback();
                            con.Close();
                            return true;
                        }
                    }
                }

            }
        }
        public bool UpdateRoadsLayoutdetails(string distid, string divid, string subdivid, string lid)
        {
            int count = 0;

            using (SqlConnection con = Connections2.GetConnection())
            {
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }

                using (SqlTransaction tx = con.BeginTransaction(IsolationLevel.ReadCommitted))
                {
                    using (SqlCommand cmd = new SqlCommand("APSHCL_Phase1LayoutDetails_Road_Update", con, tx))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@DistID", distid);
                        cmd.Parameters.AddWithValue("@DivisionId", divid);
                        cmd.Parameters.AddWithValue("@SubdivisionId", subdivid);
                        cmd.Parameters.AddWithValue("@LayoutID", lid);

                        count = cmd.ExecuteNonQuery();

                        if (count > 0)
                        {
                            tx.Commit();
                            con.Close();
                            return true;
                        }
                        else
                        {
                            tx.Rollback();
                            con.Close();
                            return true;
                        }
                    }
                }

            }
        }

        public DataTable GetLayoutbydistroads(string distcode)
        {

            SqlConnection con = Connections2.GetConnection();
            //   string connstring = Connections.connectionstring;
            //  SqlConnection con = new SqlConnection(Connections.connectionstring);
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "APSHCL_Phase1LayoutDetails_Get_Roads";
                cmd.Parameters.AddWithValue("@DistID", distcode);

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
        public DataTable Getlayoutsdetailsbyidroads(string layout)
        {
            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "APSHCL_Phase1LayoutDetails_By_LayoutID_Roads";
                cmd.Parameters.AddWithValue("@LayoutID", layout);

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




        #region " Dashboard Charts "

        public DataSet GetBeneficiaryProcessData(string distid)
        {

            SqlConnection con = Connections2.GetConnection();

            DataSet dsBeneficiary = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "APSHCH_Beneficiary_GroundedProcess_Get";
                cmd.Parameters.AddWithValue("@dist_id", distid);

                cmd.Connection = con;
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dsBeneficiary);
                return dsBeneficiary;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }
        public DataTable GetDashBoardCRRData()
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Dashboard_Get_CRR";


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



        public DataTable GetDoughnutChartsProjects()
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "GET_Projects_List_Public";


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

        public DataTable GetDoughnutChartsDistricts(string ProjectID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_DistrictName_Public";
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

        public DataTable GetDoughnutChartsData(string ProjectID, string DistrictID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Public_DashBord";
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                cmd.Parameters.AddWithValue("@did", DistrictID);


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

        public int UserPasswordReset(string UserID)
        {
            int status = 0;
            //string password = "";
            SqlConnection con = Connections2.GetConnection();
            try
            {
                SqlCommand cmd = con.CreateCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "PasswordReset";
                cmd.Parameters.AddWithValue("@LoginID", UserID.Trim());

                cmd.Connection = con;
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }
                status = cmd.ExecuteNonQuery();


            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }
            return status;
        }

        public int InsertOTPDetails(string UserID, string OTP)
        {
            int status = 0;
            //string password = "";
            SqlConnection con = Connections2.GetConnection();
            try
            {
                SqlCommand cmd = con.CreateCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "InsertOTPDetails";
                cmd.Parameters.AddWithValue("@UserID", UserID.Trim());
                cmd.Parameters.AddWithValue("@OTP", OTP);


                cmd.Connection = con;
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }
                status = cmd.ExecuteNonQuery();


            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                if (con != null)
                {
                    con.Dispose();
                }
            }
            return status;
        }

        public DataTable GetUserOTPAttempts(string UserID)
        {

            SqlConnection con = Connections2.GetConnection();

            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "GetUserAttempts";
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


        public int UpdateUserPhonenumber(string UserID, string phonenumber, string updatedby)
        {
            int status = 0;
            //string password = "";
            SqlConnection con = Connections2.GetConnection();
            try
            {
                SqlCommand cmd = con.CreateCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "UpdatePhonenumber";
                cmd.Parameters.AddWithValue("@userid", UserID.Trim());
                cmd.Parameters.AddWithValue("@phonenumber", phonenumber.Trim());
                cmd.Parameters.AddWithValue("@updatedby", updatedby.Trim());
                //@phonenumber nvarchar(12), @@updatedby nvarchar(50)
                cmd.Connection = con;
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }
                status = cmd.ExecuteNonQuery();


            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }
            return status;
        }

        public DataTable GetUserLastLoginInfo(string UserID)
        {

            SqlConnection con = Connections2.GetConnection();

            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Last_Login_Time";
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

        //        Get_Last_Login_Time]
        //(
        //@UserID varchar(50)

        #region User Registration
        public DataTable Get_DeptType()
        {
            SqlConnection con = Connections2.GetConnection();
            DataTable dtDept = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Master_Department_Types_get";
                cmd.Connection = con;
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dtDept);
                return dtDept;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }

        public DataTable GetForm6Data(string idk)
        {
            SqlConnection con = Connections2.GetConnection();
            DataTable dtDept = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Form_6A_LatestDetails";
                cmd.Parameters.AddWithValue("@IDK", idk);
                cmd.Connection = con;
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dtDept);
                return dtDept;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }
        public DataTable GetProjectIdData(string ProjectId)
        {
            SqlConnection con = Connections2.GetConnection();
            DataTable dtPdata = new DataTable();
            DataSet dsRefData = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Requiring_Body_Registrations_Get_Details";
                cmd.Parameters.AddWithValue("@Registration_ID", ProjectId);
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
        public DataSet GetReferenceData(string ProjectId)
        {
            SqlConnection con = Connections2.GetConnection();
            //DataTable dtRefData = new DataTable();
            DataSet dsRefData = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Project_Tracking_Details";
                cmd.Parameters.AddWithValue("@ProjectID", ProjectId);
                cmd.Connection = con;
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dsRefData);
                return dsRefData;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }

        public DataTable Get_DeptCategory(string DepartmentId)
        {
            SqlConnection con = Connections2.GetConnection();
            DataTable dtDeptCate = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Master_Department_Category_Get";
                cmd.Parameters.AddWithValue("@DepartmentId", DepartmentId); //DepartmentId
                cmd.Connection = con;
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dtDeptCate);
                return dtDeptCate;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }

        //public int Save_UserRegistration(UserReg_Params obj)
        //{
        //    SqlConnection conn = Connections2.GetConnection();
        //    DataTable dt_result = new DataTable();
        //    try
        //    {
        //        SqlCommand cmd = new SqlCommand();
        //        cmd.CommandTimeout = 300;
        //        cmd.CommandType = CommandType.StoredProcedure;
        //        //  Registration_ID,Agent_Dept_Name,Project_Name,Department_Type_ID,Department_Category_ID,Authorized_Person_Name,  
        //        //  Designation,Email,Mobile,DNo_Street,Village,Mandal,District,[State],PinCode,IPAddress,File_Path,File_Size
        //        cmd.CommandText = "Requiring_Body_Registrations_Insert";
        //        cmd.Parameters.AddWithValue("@Agent_Dept_Name", obj.Agent_Dept_Name.ToString());
        //        cmd.Parameters.AddWithValue("@Project_Name", obj.Project_Name.ToString());
        //        cmd.Parameters.AddWithValue("@Department_Type_ID", Convert.ToInt32(obj.Department_Type_ID));
        //        cmd.Parameters.AddWithValue("@Department_Category_ID", Convert.ToInt32(obj.Department_Category_ID));
        //        cmd.Parameters.AddWithValue("@Authorized_Person_Name", obj.Authorized_Person_Name.ToString());
        //        cmd.Parameters.AddWithValue("@Designation", obj.Designation.ToString());
        //        cmd.Parameters.AddWithValue("@Email", obj.Email.ToString());
        //        cmd.Parameters.AddWithValue("@Mobile", obj.Mobile.ToString());
        //        cmd.Parameters.AddWithValue("@DNo_Street", obj.DNo_Street.ToString());
        //        cmd.Parameters.AddWithValue("@Village", Convert.ToInt32(obj.Village));
        //        cmd.Parameters.AddWithValue("@Mandal", Convert.ToInt32(obj.Mandal));
        //        cmd.Parameters.AddWithValue("@District", Convert.ToInt32(obj.District));
        //        cmd.Parameters.AddWithValue("@State", obj.State.ToString());
        //        cmd.Parameters.AddWithValue("@PinCode", obj.PinCode.ToString());
        //        cmd.Parameters.AddWithValue("@IPAddress", obj.IPAddress.ToString()); //@File_Path nvarchar(max),  @File_Size int
        //        cmd.Parameters.AddWithValue("@File_Path", obj.File_Path.ToString());
        //        cmd.Parameters.AddWithValue("@File_Size", Convert.ToInt32(obj.File_Size.ToString().Trim()));
        //        //cmd.Parameters.AddWithValue("@Dept_Ctg_Other_Name", obj.Dept_Ctg_Other_Name.ToString());
        //        if (string.IsNullOrEmpty(obj.Dept_Ctg_Other_Name.ToString()))
        //        {
        //            cmd.Parameters.AddWithValue("@Dept_Ctg_Other_Name", DBNull.Value);
        //        }
        //        else
        //        {
        //            cmd.Parameters.AddWithValue("@Dept_Ctg_Other_Name", obj.Dept_Ctg_Other_Name.ToString());
        //            //  obj.Department_Category_ID = "0";
        //        }
        //        cmd.Connection = conn;
        //        if (conn.State == ConnectionState.Closed)
        //        {
        //            conn.Open();
        //        }
        //        int result = cmd.ExecuteNonQuery();
        //        if (result > 0)
        //        {
        //            return 1;
        //        }
        //        else
        //        {
        //            return 0;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //    finally
        //    {
        //        if (conn.State == ConnectionState.Open)
        //        {
        //            conn.Close();
        //        }
        //    }
        //}

        public DataTable Update_ViewRegDetails(UserReg_Params obj)
        {
            SqlConnection conn = Connections2.GetConnection();
            DataTable dt_result = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                //  Registration_ID,Agent_Dept_Name,Project_Name,Department_Type_ID,Department_Category_ID,Authorized_Person_Name,  
                //  Designation,Email,Mobile,DNo_Street,Village,Mandal,District,[State],PinCode,IPAddress,File_Path,File_Size

                cmd.CommandText = "Requiring_Body_Registrations_Update";
                cmd.Parameters.AddWithValue("@Registration_ID", obj.RegistrationID.ToString());
                cmd.Parameters.AddWithValue("@Agent_Dept_Name", obj.Agent_Dept_Name.ToString());
                //cmd.Parameters.AddWithValue("@Project_Name", obj.Project_Name.ToString());
                //cmd.Parameters.AddWithValue("@Department_Type_ID", Convert.ToInt32(obj.Department_Type_ID));
                //cmd.Parameters.AddWithValue("@Department_Category_ID", Convert.ToInt32(obj.Department_Category_ID));
                cmd.Parameters.AddWithValue("@Authorized_Person_Name", obj.Authorized_Person_Name.ToString());
                cmd.Parameters.AddWithValue("@Designation", obj.Designation.ToString());
                cmd.Parameters.AddWithValue("@DNo_Street", obj.DNo_Street.ToString());
                cmd.Parameters.AddWithValue("@VillageID", Convert.ToInt32(obj.Village));
                cmd.Parameters.AddWithValue("@MandalID", Convert.ToInt32(obj.Mandal));
                cmd.Parameters.AddWithValue("@State", obj.State.ToString());
                cmd.Parameters.AddWithValue("@PinCode", obj.PinCode.ToString());
                cmd.Parameters.AddWithValue("@IPAddress", obj.IPAddress.ToString());
                cmd.Parameters.AddWithValue("@File_Path", obj.File_Path.ToString());
                cmd.Parameters.AddWithValue("@File_Size", Convert.ToInt32(obj.File_Size.ToString().Trim()));

                cmd.Connection = conn;
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }
                int result = cmd.ExecuteNonQuery();
                SqlDataAdapter DA = new SqlDataAdapter(cmd);
                DA.Fill(dt_result);

                return dt_result;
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
        }


        public DataTable Save_UserRegistration(UserReg_Params obj)
        {
            SqlConnection conn = Connections2.GetConnection();
            DataTable dt_result = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                //  Registration_ID,Agent_Dept_Name,Project_Name,Department_Type_ID,Department_Category_ID,Authorized_Person_Name,  
                //  Designation,Email,Mobile,DNo_Street,Village,Mandal,District,[State],PinCode,IPAddress,File_Path,File_Size
                cmd.CommandText = "Requiring_Body_Registrations_Insert";

                cmd.Parameters.AddWithValue("@Agent_Dept_Name", obj.Agent_Dept_Name.ToString());
                cmd.Parameters.AddWithValue("@Project_Name", obj.Project_Name.ToString());
                cmd.Parameters.AddWithValue("@Department_Type_ID", Convert.ToInt32(obj.Department_Type_ID));
                cmd.Parameters.AddWithValue("@Department_Category_ID", Convert.ToInt32(obj.Department_Category_ID));
                cmd.Parameters.AddWithValue("@Authorized_Person_Name", obj.Authorized_Person_Name.ToString());
                cmd.Parameters.AddWithValue("@Designation", obj.Designation.ToString());
                cmd.Parameters.AddWithValue("@Email", obj.Email.ToString());
                cmd.Parameters.AddWithValue("@Mobile", obj.Mobile.ToString());
                cmd.Parameters.AddWithValue("@DNo_Street", obj.DNo_Street.ToString());
                cmd.Parameters.AddWithValue("@Village", Convert.ToInt32(obj.Village));
                cmd.Parameters.AddWithValue("@Mandal", Convert.ToInt32(obj.Mandal));
                cmd.Parameters.AddWithValue("@District", Convert.ToInt32(obj.District));
                cmd.Parameters.AddWithValue("@State", obj.State.ToString());
                cmd.Parameters.AddWithValue("@PinCode", obj.PinCode.ToString());
                cmd.Parameters.AddWithValue("@IPAddress", obj.IPAddress.ToString()); //@File_Path nvarchar(max),  @File_Size int
                cmd.Parameters.AddWithValue("@File_Path", obj.File_Path.ToString());
                cmd.Parameters.AddWithValue("@File_Size", Convert.ToInt32(obj.File_Size.ToString().Trim()));
                //cmd.Parameters.AddWithValue("@Dept_Ctg_Other_Name", obj.Dept_Ctg_Other_Name.ToString());
                if (string.IsNullOrEmpty(obj.Dept_Ctg_Other_Name.ToString()))
                {
                    cmd.Parameters.AddWithValue("@Dept_Ctg_Other_Name", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@Dept_Ctg_Other_Name", obj.Dept_Ctg_Other_Name.ToString());
                    //  obj.Department_Category_ID = "0";
                }
                //               @Project_Category varchar(3),
                //@Project_SubCategory varchar(3)
                cmd.Parameters.AddWithValue("@Project_Category", obj.Project_Category.ToString());
                cmd.Parameters.AddWithValue("@Project_SubCategory", obj.Project_Sub_Category.ToString());
                cmd.Parameters.AddWithValue("@Govt_Name_Sec", obj.Govt_Name_Sec.ToString());
                cmd.Parameters.AddWithValue("@Govt_Designation", obj.Govt_Designation.ToString());
                cmd.Parameters.AddWithValue("@Govt_Mobile_No", obj.Govt_Mobile_No.ToString());
                cmd.Parameters.AddWithValue("@Govt_Confirm_Mobile", obj.Govt_Confirm_Mobile.ToString());
                cmd.Parameters.AddWithValue("@Govt_Mail_ID", obj.Govt_Mail_ID.ToString());
                cmd.Parameters.AddWithValue("@Govt_Confirm_Mail", obj.Govt_Confirm_Mail.ToString());
                cmd.Parameters.AddWithValue("@Dept_Govt", Convert.ToInt32(obj.Department));
                //@Govt_Name_Sec varchar(75)
                //@Govt_Designation varchar(50)
                //@Govt_Mobile_No varchar(15)
                //@Govt_Confirm_Mobile varchar(15)
                //@Govt_Mail_ID varchar(75)
                //@Govt_Confirm_Mail varchar(75)
                cmd.Connection = conn;
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }

                SqlDataAdapter DA = new SqlDataAdapter(cmd);
                DA.Fill(dt_result);

                return dt_result;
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
        }


        public DataTable Insert_Ses_Survey_Pending_Doc_Details(string HHSID, string familymemberid, string PdfId, string Documentid, string Userid, string Remarks)
        {
            SqlConnection conn = Connections2.GetAPRRPACKAGEConnection();
            DataTable dt_saveDetails = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Insert_Ses_Survey_Pending_UploadDocument_details";
                cmd.Parameters.AddWithValue("@HHSID", HHSID);
                cmd.Parameters.AddWithValue("@FamilymemberID", familymemberid);
                cmd.Parameters.AddWithValue("@PDFID", PdfId);
                cmd.Parameters.AddWithValue("@DocumentID", Documentid);
                cmd.Parameters.AddWithValue("@Remarks", Remarks);
                cmd.Parameters.AddWithValue("@Created_By", Userid);


                cmd.Connection = conn;
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }

                SqlDataAdapter DA = new SqlDataAdapter(cmd);
                DA.Fill(dt_saveDetails);

                return dt_saveDetails;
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
        }
        public DataTable Get_Districts()
        {
            SqlConnection con = Connections2.GetConnection();
            DataTable dtDist = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Districtname";
                cmd.Connection = con;
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dtDist);
                return dtDist;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }

        public DataTable Get_Departments()
        {
            SqlConnection con = Connections2.GetConnection();
            DataTable dtDept = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Mstr_Dept_Govt";
                cmd.Connection = con;
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dtDept);
                return dtDept;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }

        public DataSet GetPNData(string PId)
        {
            SqlConnection con = Connections2.GetConnection();

            DataSet dtmandal = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Agri_NonAgri_Details_LAO_Bt_PNID";
                cmd.Parameters.AddWithValue("@PNID", PId);
                cmd.Connection = con;
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dtmandal);
                return dtmandal;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }

        public DataSet GetPNDataDynamic(string PId)
        {
            SqlConnection con = Connections2.GetConnection();

            DataSet dtmandal = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Agri_NonAgri_Details_LAO_Bt_PNID_Test";
                cmd.Parameters.AddWithValue("@PNID", PId);
                cmd.Connection = con;
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dtmandal);
                return dtmandal;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }


        public DataSet GetCalc(string Distid, string projectid, string Appid, string PIN, string DDID)
        {
            SqlConnection con = Connections2.GetConnection();

            DataSet dtmandal = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Land_Acquisition_Proceding_Report_DESC";
                cmd.Parameters.AddWithValue("@did", Distid);
                cmd.Parameters.AddWithValue("@ProjectID", projectid);
                cmd.Parameters.AddWithValue("@RequisitionNo", Appid);
                cmd.Parameters.AddWithValue("@PIN", PIN);
                cmd.Parameters.AddWithValue("@DDID", DDID);
                cmd.Connection = con;
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dtmandal);
                return dtmandal;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }

        public DataSet GetVal(string Distid, string projectid, string Appid, string PIN, string DDID)
        {
            SqlConnection con = Connections2.GetConnection();

            DataSet dtmandal = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Land_Acquisition_Proceding_Report_Valution";
                cmd.Parameters.AddWithValue("@did", Distid);
                cmd.Parameters.AddWithValue("@ProjectID", projectid);
                cmd.Parameters.AddWithValue("@RequisitionNo", Appid);
                cmd.Parameters.AddWithValue("@PIN", PIN);
                cmd.Parameters.AddWithValue("@DDID", DDID);
                cmd.Connection = con;
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dtmandal);
                return dtmandal;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }

        public DataTable Get_Mandal(string DistID)
        {
            SqlConnection con = Connections2.GetConnection();

            DataTable dtmandal = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_MandalNames";
                cmd.Parameters.AddWithValue("@DistID", DistID);
                cmd.Connection = con;
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dtmandal);
                return dtmandal;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }

        public DataTable Get_Mandal_PN(string DistID, string pid, string regid)
        {
            SqlConnection con = Connections2.GetConnection();

            DataTable dtmandal = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_MandalNames_PN";
                cmd.Parameters.AddWithValue("@DistID", DistID);
                cmd.Parameters.AddWithValue("@ProjectID", pid);
                cmd.Parameters.AddWithValue("@ReqNo", regid);
                cmd.Connection = con;
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dtmandal);
                return dtmandal;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }

        public DataTable Get_Village(string DistID, string MandalID)
        {
            SqlConnection con = Connections2.GetConnection();
            DataTable dtvillage = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_VillageNames";
                cmd.Parameters.AddWithValue("@DistID", DistID);
                cmd.Parameters.AddWithValue("@MandalID", MandalID);

                cmd.Connection = con;
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dtvillage);
                return dtvillage;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }

        public DataTable Get_Village_PN(string DistID, string MandalID, string pid, string regid)
        {
            SqlConnection con = Connections2.GetConnection();
            DataTable dtvillage = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_VillageNames_PN";
                cmd.Parameters.AddWithValue("@DistID", DistID);
                cmd.Parameters.AddWithValue("@MandalID", MandalID);
                cmd.Parameters.AddWithValue("@ProjectID", pid);
                cmd.Parameters.AddWithValue("@ReqNo", regid);

                cmd.Connection = con;
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dtvillage);
                return dtvillage;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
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


        #region Form6A

        public DataTable Save_Form6A(Form6A_Params obj)
        {
            SqlConnection conn = Connections2.GetConnection();
            DataTable dt_result = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Insert_Form_6A";
                cmd.Parameters.AddWithValue("@ProjectID", obj.ProjectID);
                cmd.Parameters.AddWithValue("@RC_No", obj.RC_No);
                // cmd.Parameters.AddWithValue("@Date",DateTime.Parse(obj.Date));
                //cmd.Parameters.AddWithValue("@Date", obj.Date);
                cmd.Parameters.AddWithValue("@Date", DateTime.ParseExact(obj.Date, "dd/MM/yyyy", CultureInfo.InvariantCulture));
                cmd.Parameters.AddWithValue("@SummaryOfSocialImpactAssessmentRTP", obj.SummaryOfSocialImpactAssessmentRTP);
                cmd.Parameters.AddWithValue("@NoOFLandAcquisition", obj.NoOFLandAcquisition);
                cmd.Parameters.AddWithValue("@ReasonsForDisplacement", obj.ReasonsForDisplacement);
                cmd.Parameters.AddWithValue("@Saction_43_1ActJCAdminstratorIssused", obj.Saction_43_1ActJCAdminstratorIssused);
                cmd.Parameters.AddWithValue("@Saction_43_1ActJCAdminstratorIssused_Date", DateTime.ParseExact(obj.Saction_43_1ActJCAdminstratorIssused_Date, "dd/MM/yyyy", CultureInfo.InvariantCulture));
                // cmd.Parameters.AddWithValue("@Saction_43_1ActJCAdminstratorIssused_Date", DateTime.Parse(obj.Saction_43_1ActJCAdminstratorIssused_Date));
                // cmd.Parameters.AddWithValue("@Saction_43_1ActJCAdminstratorIssused_Date", obj.Saction_43_1ActJCAdminstratorIssused_Date);
                cmd.Parameters.AddWithValue("@IsLandAcquiredProvisionsSaction_40Act", obj.IsLandAcquiredProvisionsSaction_40Act);
                cmd.Parameters.AddWithValue("@UnderSubSaction_4OF40Act_DC", obj.UnderSubSaction_4OF40Act_DC);
                cmd.Parameters.AddWithValue("@SystemIp", obj.SystemIp);
                cmd.Parameters.AddWithValue("@CreatedBy", obj.CreatedBy);
                cmd.Parameters.AddWithValue("@ApplicationNo", obj.ApplicationNo);
                cmd.Connection = conn;
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt_result);
                return dt_result;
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
        }
        public DataTable Save_Form_6B(FormParamsB obj)
        {
            SqlConnection conn = Connections2.GetConnection();
            DataTable dt_result = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Insert_Form_6B";

                // @DistrictID varchar(10), @ProjectID varchar(50),  @Requisition_No varchar(50) //, @PN_ID varchar(50) //, @Project_Name varchar(200) //, @PN_Extent decimal(18, 4)
                //, @DateOfPN Datetime //, @Enquiry_Date datetime //, @Enquiry_Time varchar(50) //, @Enquirt_Place varchar(75)
                //               ,@DeterminationOfMarketValueBy varchar(75)
                //, @Land_Parcel_SurveyNo nvarchar(500)
                //, @LandType int
                cmd.Parameters.AddWithValue("@DistrictID", obj.DistId);
                cmd.Parameters.AddWithValue("@ProjectID", obj.ProjectID);
                cmd.Parameters.AddWithValue("@Project_Name", obj.ProjectName);
                cmd.Parameters.AddWithValue("@Requisition_No", obj.RequisitionId);
                cmd.Parameters.AddWithValue("@PN_ID", obj.PnID);
                cmd.Parameters.AddWithValue("@PN_Extent", obj.PnExtent);
                cmd.Parameters.AddWithValue("@LandType", obj.LandParcel); //new columns
                cmd.Parameters.AddWithValue("@DeterminationOfMarketValueby", obj.DeterminationOfMarketValueby); //new columns
                cmd.Parameters.AddWithValue("@Land_Parcel_SurveyNo", obj.LandParcelSurveyNo); //new columns
                cmd.Parameters.AddWithValue("@DateOfPN", obj.PnDate);
                cmd.Parameters.AddWithValue("@Enquiry_Date", obj.EnquiryDateofObjection);
                cmd.Parameters.AddWithValue("@Enquiry_Time", obj.Time);
                cmd.Parameters.AddWithValue("@Enquirt_Place", obj.Place);
                cmd.Parameters.AddWithValue("@created_by", obj.CreatedBy);
                if (obj.Form6BTable != null && obj.Form6BTable.Rows.Count > 0)
                {
                    cmd.Parameters.AddWithValue("@FormChild", obj.Form6BTable);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@FormChild", DBNull.Value);
                }
                //@FormChild

                cmd.Connection = conn;
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt_result);
                return dt_result;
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
        }


        public DataTable Get_Form_6B(string DistID, string ProjectID, string ReqNo, string PNID)
        {
            SqlConnection con = Connections2.GetConnection();
            DataTable dtPdata = new DataTable();
            DataSet dsRefData = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Form_6B_Details";
                //@DistrictID varchar(10), @ProjectID varchar(75), @Requisition_No varchar(75), @PN_ID varchar(75)
                cmd.Parameters.AddWithValue("@DistrictID", DistID.Trim());
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID.Trim());
                cmd.Parameters.AddWithValue("@Requisition_No", ReqNo.Trim());
                cmd.Parameters.AddWithValue("@PN_ID", PNID.Trim());
                //cmd.Parameters.AddWithValue("@DDID", DDID.Trim());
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


        public DataSet Get_Form_6B2(string DistID, string ProjectID, string ReqNo, string PNID)
        {
            SqlConnection con = Connections2.GetConnection();
            DataSet dtDisputedTypes = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Form_6B_Details";
                cmd.Parameters.AddWithValue("@DistrictID", DistID.Trim());
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID.Trim());
                cmd.Parameters.AddWithValue("@Requisition_No", ReqNo.Trim());
                cmd.Parameters.AddWithValue("@PN_ID", PNID.Trim());
                cmd.Connection = con;
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dtDisputedTypes);
                return dtDisputedTypes;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }


        public DataSet New_Get_Form_6BPN(string ProjectID, string ReqNo, string PNID, string LandTypeId)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                //  create procedure Get_Form_6B_PNID_Extent
                //(@ProjectID varchar(75), @RegNo varchar(75), @Pnid varchar(75)) @LandType
                cmd.CommandText = "Get_Form_6B_PNID_Extent";  //(@did varchar(5),    // @UserID varchar(50)
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                cmd.Parameters.AddWithValue("@RegNo", ReqNo);
                cmd.Parameters.AddWithValue("@Pnid", PNID);
                cmd.Parameters.AddWithValue("@LandType", LandTypeId);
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

        public DataTable GetsixbSurveyNumbers(string ProjectID, string ReqNo, string PNID, string LandType)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                //(@ProjectID varchar(75),@RegNo varchar(75), @Pnid varchar(75), @DDID varchar(75), @LandType int)  
                //(@ProjectID varchar(75),@RegNo varchar(75), @Pnid varchar(75), @LandType int)  
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_SurveyNo_Form6b";
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                cmd.Parameters.AddWithValue("@RegNo", ReqNo);
                cmd.Parameters.AddWithValue("@Pnid", PNID);
                cmd.Parameters.AddWithValue("@LandType", LandType);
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

        public DataTable GetsixbNotice(string LandType, string ProjectID, string RegNo, string Pnid, string SurveyNo)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                //(@ProjectID varchar(75),@RegNo varchar(75), @Pnid varchar(75), @DDID varchar(75), @LandType int)  
                //(@ProjectID varchar(75),@RegNo varchar(75), @Pnid varchar(75), @LandType int)  
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Form6b_Report";
                cmd.Parameters.AddWithValue("@LandType", LandType);
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                cmd.Parameters.AddWithValue("@RegNo", RegNo);
                cmd.Parameters.AddWithValue("@Pnid", Pnid);
                cmd.Parameters.AddWithValue("@Land_Parcel_SurveyNo", SurveyNo);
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

        public DataTable GetAwardEnqNotices(string LandType, string ProjectID, string RegNo, string Pnid, string SurveyNo, string DDID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                //(@ProjectID varchar(75),@RegNo varchar(75), @Pnid varchar(75), @DDID varchar(75), @LandType int)  
                //(@ProjectID varchar(75),@RegNo varchar(75), @Pnid varchar(75), @LandType int)  
                //   @ProjectID varchar(75), @RegNo varchar(75), @Pnid varchar(75), @DDID varchar(75), @Land_Parcel_SurveyNo nvarchar(300), @LandType int
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Award_Enquiry_Report";
                cmd.Parameters.AddWithValue("@LandType", LandType);
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                cmd.Parameters.AddWithValue("@RegNo", RegNo);
                cmd.Parameters.AddWithValue("@Pnid", Pnid);
                cmd.Parameters.AddWithValue("@Land_Parcel_SurveyNo", SurveyNo);
                cmd.Parameters.AddWithValue("@DDID", DDID);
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
        public DataTable GetAwardSurveyNumbers(string ProjectID, string ReqNo, string PNID, string DDID, string LandTypeId)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                //(@ProjectID varchar(75),@RegNo varchar(75), @Pnid varchar(75), @DDID varchar(75), @LandType int)  
                //(@ProjectID varchar(75),@RegNo varchar(75), @Pnid varchar(75), @LandType int)  
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_SurveyNo_Award";
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                cmd.Parameters.AddWithValue("@RegNo", ReqNo);
                cmd.Parameters.AddWithValue("@Pnid", PNID);
                cmd.Parameters.AddWithValue("@DDID", DDID);
                cmd.Parameters.AddWithValue("@LandType", LandTypeId);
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
        public DataTable Get_ProjectName_6B(string DistID, string UserID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Project_Name_Get_LAO_PN";  //(@did varchar(5),    // @UserID varchar(50)
                cmd.Parameters.AddWithValue("@did", DistID);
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

        //Possession Taken Start

        public DataTable Get_ProjectName_PossessionTaken(string DistID, string UserID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Project_Name_Get_LAO_Pocession";  //(@did varchar(5),    // @UserID varchar(50)
                cmd.Parameters.AddWithValue("@did", DistID);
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

        public DataTable Get_RequisitionId_PossessionTaken(string ProjectId, string UserID, string DistID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Requisiton_Requests_By_ProjectID_LAO_Pocession";  //[Get_Requisiton_Requests_By_ProjectID_LAO_PN]  //@ProjectID varchar(50),// @Lao_UserID varchar(50), //@DistID // @UserID varchar(50)
                cmd.Parameters.AddWithValue("@ProjectID", ProjectId);
                cmd.Parameters.AddWithValue("@Lao_UserID", UserID);
                cmd.Parameters.AddWithValue("@DistID", DistID);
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

        public DataTable Get_PnID_By_RequisitionPossessionTaken(string ProjectID, string ReqNo)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_PNID_Pocession"; //@ProjectID varchar(75), @RegNo varchar(75)
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                cmd.Parameters.AddWithValue("@RegNo", ReqNo);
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

        public DataTable GetDDPossessionTaken(string DistID, string ProjectID, string Req_ID, string PNID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_DD_ID_Pocession";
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

        public DataSet GetAwardNoPossessionTaken(string did, string ProjectID, string RequisitionNo, string PIN, string DDID, string landtype)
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
                cmd.CommandText = "Get_Award_No_Pocession";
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


        public DataTable getpossessiontaken(int Landtype, string Projectid, string Reg_Id, string Pnid, string DDid, string Awardno)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Details_Possession_Taken";  //(@did varchar(5),    // @UserID varchar(50)
                cmd.Parameters.AddWithValue("@LandType", Landtype);
                cmd.Parameters.AddWithValue("@ProjectID", Projectid);
                cmd.Parameters.AddWithValue("@Registration_ID", Reg_Id);
                cmd.Parameters.AddWithValue("@PIN", Pnid);
                cmd.Parameters.AddWithValue("@DDID", DDid);
                cmd.Parameters.AddWithValue("@AwardNo", Awardno);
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

        public DataTable UpdatePossession(PossessionTakenUpdate pt)
        {
            SqlConnection conn = Connections2.GetConnection();
            DataTable dt_result = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Insert_Possession_Taken";
                if (pt.Type_Possession_Taken_Update != null && pt.Type_Possession_Taken_Update.Rows.Count > 0)
                {

                    cmd.Parameters.AddWithValue("@PossessionTaken", pt.Type_Possession_Taken_Update);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@PossessionTaken", DBNull.Value);
                }
                cmd.Parameters.AddWithValue("@ProjectID", pt.ProjectId);
                cmd.Parameters.AddWithValue("@Registration_ID", pt.Req_id);
                cmd.Parameters.AddWithValue("@PIN", pt.PNID);
                cmd.Parameters.AddWithValue("@DDID", pt.DDID);
                cmd.Parameters.AddWithValue("@AwardNo", pt.AwardNo);
                //               @PossessionTaken as Type_Possession_Taken_Update readonly
                //, @ProjectID varchar(50),@Registration_ID varchar(50), @PIN varchar(50), @DDID varchar(50), @AwardNo varchar(50)



                cmd.Connection = conn;
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt_result);
                return dt_result;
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
        }

        //Possession Taken End

        //integrationwithamaravathi

        public DataTable Integrationwithamaravathi_Insert(Intigrationamaravathi iwa)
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
            DataTable dt_result = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "HHS_POLVARAM_15Habitations_Insert";//   HHS_POLVARAM_Insert
                //  @MANDAL_NAME , @SACHIVALAYAM_CODE , @HABITATION_NAME, @HOSEHOLD_ID, @Name, @GENDER , @AADHAR, @DOB, @Age, @CASTE
                //, @SUB_CASTE, @RC_NO, @OCCUPATION, @RELATION, @EDUCATION_QUALIFICATION, @PHONE_NUMBER, @NAME_OF_BANK, @NAME_OF_BANK_BRANCH, @BANK_ACCOUNT
                //, @IFSC, @FATHER_NAME, @MOTHER_NAME, @FAMILY_REMARKS, @panchayat_dr_no, @house_tax_assessment_no, @electricity_consumer_no, @house_condition
                //, @annual_income_family, @house_file, @petty_kirana_file, @cattleshed_file, @kitchen_file, @toilets_file, @trees_file, @anyotherassets_file
                //, @house_tax_assessment_nofile, @electricity_consumer_nofile, @house_tax_assessment_nostatus2, @house_tax_assessment_nostatus3, @house_tax_assessment_nostatus4
                //, @CreatedBy
                cmd.Parameters.AddWithValue("@MANDAL_NAME", iwa.MANDAL_NAME);
                cmd.Parameters.AddWithValue("@SACHIVALAYAM_CODE", iwa.SACHIVALAYAM_CODE);
                cmd.Parameters.AddWithValue("@HABITATION_NAME", iwa.HABITATION_NAME);
                cmd.Parameters.AddWithValue("@HOSEHOLD_ID", iwa.HOSEHOLD_ID);
                cmd.Parameters.AddWithValue("@Name", iwa.Name);
                cmd.Parameters.AddWithValue("@GENDER", iwa.GENDER);
                cmd.Parameters.AddWithValue("@AADHAR", iwa.AADHAR);
                cmd.Parameters.AddWithValue("@DOB", iwa.DOB);
                cmd.Parameters.AddWithValue("@Age", iwa.Age);
                cmd.Parameters.AddWithValue("@CASTE", iwa.CASTE);
                cmd.Parameters.AddWithValue("@SUB_CASTE", iwa.SUB_CASTE);
                cmd.Parameters.AddWithValue("@RC_NO", iwa.RC_NO);
                cmd.Parameters.AddWithValue("@OCCUPATION", iwa.OCCUPATION);
                cmd.Parameters.AddWithValue("@RELATION", iwa.RELATION);
                cmd.Parameters.AddWithValue("@EDUCATION_QUALIFICATION", iwa.EDUCATION_QUALIFICATION);
                cmd.Parameters.AddWithValue("@PHONE_NUMBER", iwa.PHONE_NUMBER);
                cmd.Parameters.AddWithValue("@NAME_OF_BANK", iwa.NAME_OF_BANK);
                cmd.Parameters.AddWithValue("@NAME_OF_BANK_BRANCH", iwa.NAME_OF_BANK_BRANCH);
                cmd.Parameters.AddWithValue("@BANK_ACCOUNT", iwa.BANK_ACCOUNT);
                cmd.Parameters.AddWithValue("@IFSC", iwa.IFSC);
                cmd.Parameters.AddWithValue("@FATHER_NAME", iwa.FATHER_NAME);
                cmd.Parameters.AddWithValue("@MOTHER_NAME", iwa.MOTHER_NAME);
                cmd.Parameters.AddWithValue("@FAMILY_REMARKS", iwa.FAMILY_REMARKS);
                cmd.Parameters.AddWithValue("@panchayat_dr_no", iwa.panchayat_dr_no);
                cmd.Parameters.AddWithValue("@house_tax_assessment_no", iwa.house_tax_assessment_no);
                cmd.Parameters.AddWithValue("@electricity_consumer_no", iwa.electricity_consumer_no);
                cmd.Parameters.AddWithValue("@house_condition", iwa.house_condition);
                //, @annual_income_family, @house_file, @petty_kirana_file, @cattleshed_file, @kitchen_file, @toilets_file, @trees_file, @anyotherassets_file
                //, @house_tax_assessment_nofile, @electricity_consumer_nofile, @house_tax_assessment_nostatus2, @house_tax_assessment_nostatus3, @house_tax_assessment_nostatus4
                //, @CreatedBy
                cmd.Parameters.AddWithValue("@annual_income_family", iwa.annual_income_family);
                cmd.Parameters.AddWithValue("@house_file", iwa.house_file);
                cmd.Parameters.AddWithValue("@petty_kirana_file", iwa.petty_kirana_file);
                cmd.Parameters.AddWithValue("@cattleshed_file", iwa.cattleshed_file);
                cmd.Parameters.AddWithValue("@kitchen_file", iwa.kitchen_file);
                cmd.Parameters.AddWithValue("@toilets_file", iwa.toilets_file);
                cmd.Parameters.AddWithValue("@trees_file", iwa.trees_file);
                cmd.Parameters.AddWithValue("@anyotherassets_file", iwa.anyotherassets_file);
                cmd.Parameters.AddWithValue("@house_tax_assessment_nofile", iwa.house_tax_assessment_nofile);
                cmd.Parameters.AddWithValue("@electricity_consumer_nofile", iwa.electricity_consumer_nofile);
                cmd.Parameters.AddWithValue("@house_tax_assessment_nostatus2", iwa.house_tax_assessment_nostatus2);
                cmd.Parameters.AddWithValue("@house_tax_assessment_nostatus3", iwa.house_tax_assessment_nostatus3);
                cmd.Parameters.AddWithValue("@house_tax_assessment_nostatus4", iwa.house_tax_assessment_nostatus4);
                cmd.Parameters.AddWithValue("@CreatedBy", iwa.CreatedBy);
                cmd.Parameters.AddWithValue("@Individual_HHSMemberRefID", iwa.id);
                //,@Individual_HHSMemberRefID nvarchar(50)   
                //@CLUSTER_ID ,  @CLUSTER_NAME , @VOLUNTEER_NAME , @VOLUNTEER_MOBILE
                cmd.Parameters.AddWithValue("@CLUSTER_ID", iwa.CLUSTER_ID);
                cmd.Parameters.AddWithValue("@CLUSTER_NAME", iwa.CLUSTER_NAME);
                cmd.Parameters.AddWithValue("@VOLUNTEER_NAME", iwa.VOLUNTEER_NAME);
                cmd.Parameters.AddWithValue("@VOLUNTEER_MOBILE", iwa.VOLUNTEER_MOBILE);
                cmd.Parameters.AddWithValue("@SACHIVALAYAM_NAME", iwa.SACHIVALAYAM_NAME);

                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt_result);
                return dt_result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }
        }
        public DataTable IntegrationwithamaravathiHHS_Docs_Insert(IntigrationamaravathiHHSDocs iwa)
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
            DataTable dt_result = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Insert_HHS_POLAVARAM_DOCS";
                cmd.Parameters.AddWithValue("@id", iwa.id);
                cmd.Parameters.AddWithValue("@HOSEHOLD_ID", iwa.HOSEHOLD_ID);
                cmd.Parameters.AddWithValue("@FAMILY_DETAILS", iwa.FAMILY_DETAILS);
                cmd.Parameters.AddWithValue("@AADHAR", iwa.AADHAR);
                cmd.Parameters.AddWithValue("@aadharimage", iwa.aadharimage);
                cmd.Parameters.AddWithValue("@ration_card_file", iwa.ration_card_file);
                cmd.Parameters.AddWithValue("@passportfile", iwa.passportfile);
                cmd.Parameters.AddWithValue("@voteridfile", iwa.voteridfile);
                cmd.Parameters.AddWithValue("@drivinglicencefile", iwa.drivinglicencefile);
                cmd.Parameters.AddWithValue("@marriagecirtificateimg", iwa.marriagecirtificateimg);
                cmd.Parameters.AddWithValue("@persondesibilityfile", iwa.persondesibilityfile);
                cmd.Parameters.AddWithValue("@schooltcfile", iwa.schooltcfile);
                cmd.Parameters.AddWithValue("@school_marklist", iwa.school_marklist);
                cmd.Parameters.AddWithValue("@caste_certificate", iwa.caste_certificate);
                cmd.Parameters.AddWithValue("@pancardfile", iwa.pancardfile);
                cmd.Parameters.AddWithValue("@divorce_certificate", iwa.divorce_certificate);
                cmd.Parameters.AddWithValue("@bank_details_file", iwa.bank_details_file);
                cmd.Parameters.AddWithValue("@other_study_cirtificate_file", iwa.other_study_cirtificate_file);
                cmd.Parameters.AddWithValue("@back_ration_card_file", iwa.back_ration_card_file);
                cmd.Parameters.AddWithValue("@Created_By", iwa.CreatedBy);



                cmd.Connection = con;
                //if (conn.State == ConnectionState.Closed)
                //{
                //    conn.Open();
                //}
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt_result);
                return dt_result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }
        }
        public DataTable IntegrationwithamaravathiHHS_Cattle_Insert(IntigrationamaravathiHHSCattle iwa)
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
            DataTable dt_result = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Insert_HHS_POLAVARAM_CATTLE";

                cmd.Parameters.AddWithValue("@HHSID", iwa.HHSID);
                cmd.Parameters.AddWithValue("@cattle_nm", iwa.cattle_nm);
                cmd.Parameters.AddWithValue("@ctid", iwa.ctid);
                cmd.Parameters.AddWithValue("@a_id", iwa.a_id);
                cmd.Parameters.AddWithValue("@cattle_count", iwa.cattle_count);
                cmd.Parameters.AddWithValue("@Created_By", iwa.CreatedBy);

                cmd.Connection = con;
                //if (conn.State == ConnectionState.Closed)
                //{
                //    conn.Open();
                //}
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt_result);
                return dt_result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }
        }





        public DataTable Get_RequisitionId_6B(string ProjectId, string UserID, string DistID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Requisiton_Requests_By_ProjectID_LAO_PN";  //[Get_Requisiton_Requests_By_ProjectID_LAO_PN]  //@ProjectID varchar(50),// @Lao_UserID varchar(50), //@DistID // @UserID varchar(50)
                cmd.Parameters.AddWithValue("@ProjectID", ProjectId);
                cmd.Parameters.AddWithValue("@Lao_UserID", UserID);
                cmd.Parameters.AddWithValue("@DistID", DistID);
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
        public DataTable Get_PnId_6B(string ReqNum)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "LAO_PN_Draft_FINAL_Get";   //[LAO_PN_Draft_FINAL_Get] @Req_Number
                cmd.Parameters.AddWithValue("@Req_Number", ReqNum);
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

        public DataTable Get_PnID_By_Requisition(string ProjectID, string ReqNo)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Form_6B_PNID"; //@ProjectID varchar(75), @RegNo varchar(75)
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                cmd.Parameters.AddWithValue("@RegNo", ReqNo);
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

        public DataTable Save_FormIX(FormIXParams obj)
        {
            SqlConnection conn = Connections2.GetConnection();
            DataTable dt_result = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "FormIX_Insert";
                cmd.Parameters.AddWithValue("@ProjectID", obj.ProjectID);
                cmd.Parameters.AddWithValue("@Registration_ID", obj.RequisitionNo);
                cmd.Parameters.AddWithValue("@PNID", obj.PNID);
                cmd.Parameters.AddWithValue("@DDID", obj.DDID);
                cmd.Parameters.AddWithValue("@RcNo", obj.RCNo);
                cmd.Parameters.AddWithValue("@RcDate", obj.RCDate);
                cmd.Parameters.AddWithValue("@LandAcqcaseno", obj.LandAcqcaseNo);
                cmd.Parameters.AddWithValue("@LandAcqDate", obj.LandAcqdate);
                cmd.Parameters.AddWithValue("@GazetteNo", obj.GazetteNo);
                cmd.Parameters.AddWithValue("@GazetteDate", obj.GazetteNoDate);
                cmd.Parameters.AddWithValue("@NewsPaper1", obj.Newspaper1);
                cmd.Parameters.AddWithValue("@NewsPaper1Date", obj.Newspaper1Date);
                cmd.Parameters.AddWithValue("@NewsPaper2", obj.Newspaper2);
                cmd.Parameters.AddWithValue("@NewsPaper2Date", obj.Newspaper2Date);
                cmd.Parameters.AddWithValue("@Locality", obj.Localpublication);
                cmd.Parameters.AddWithValue("@LocalityDate", obj.LocalpublicationDate);
                cmd.Parameters.AddWithValue("@FormIX_Child", obj.ADT);
                cmd.Parameters.AddWithValue("@AwardNo", obj.AwardNo);
                cmd.Parameters.AddWithValue("@LandType", obj.LandType);

                cmd.Parameters.AddWithValue("@Land_Parcel_SurveyNo", obj.Land_Parcel_SurveyNo);
                if (obj.Abatementpaid == "")
                {
                    cmd.Parameters.AddWithValue("@Abatementpaid", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@Abatementpaid", obj.Abatementpaid);
                }
                if (obj.AbatementDate == "")
                {
                    cmd.Parameters.AddWithValue("@AbatementDate", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@AbatementDate", obj.AbatementDate);
                }
                if (obj.PossisionDate == "")
                {
                    cmd.Parameters.AddWithValue("@PossessionDate", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@PossessionDate", obj.PossisionDate);
                }
                cmd.Parameters.AddWithValue("@Created_by", obj.Created_by);
                cmd.Parameters.AddWithValue("@DistrictID", obj.DistID);
                cmd.Parameters.AddWithValue("@APPORTIONMENT", obj.APPORTIONMENT);

                cmd.Connection = conn;
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt_result);
                return dt_result;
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
        }

        public DataTable Save_FormIX_new(FormIXParams obj)
        {
            SqlConnection conn = Connections2.GetConnection();
            DataTable dt_result = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "FormIX_Insert_New";
                cmd.Parameters.AddWithValue("@ProjectID", obj.ProjectID);
                cmd.Parameters.AddWithValue("@Registration_ID", obj.RequisitionNo);
                cmd.Parameters.AddWithValue("@PNID", obj.PNID);
                cmd.Parameters.AddWithValue("@DDID", obj.DDID);
                cmd.Parameters.AddWithValue("@RcNo", obj.RCNo);
                cmd.Parameters.AddWithValue("@RcDate", obj.RCDate);
                cmd.Parameters.AddWithValue("@LandAcqcaseno", obj.LandAcqcaseNo);
                cmd.Parameters.AddWithValue("@LandAcqDate", obj.LandAcqdate);
                cmd.Parameters.AddWithValue("@GazetteNo", obj.GazetteNo);
                cmd.Parameters.AddWithValue("@GazetteDate", obj.GazetteNoDate);
                cmd.Parameters.AddWithValue("@NewsPaper1", obj.Newspaper1);
                cmd.Parameters.AddWithValue("@NewsPaper1Date", obj.Newspaper1Date);
                cmd.Parameters.AddWithValue("@NewsPaper2", obj.Newspaper2);
                cmd.Parameters.AddWithValue("@NewsPaper2Date", obj.Newspaper2Date);
                cmd.Parameters.AddWithValue("@Locality", obj.Localpublication);
                cmd.Parameters.AddWithValue("@LocalityDate", obj.LocalpublicationDate);
                cmd.Parameters.AddWithValue("@FormIX_Child", obj.ADT);
                cmd.Parameters.AddWithValue("@AwardNo", obj.AwardNo);
                cmd.Parameters.AddWithValue("@LandType", obj.LandType);

                cmd.Parameters.AddWithValue("@Land_Parcel_SurveyNo", obj.Land_Parcel_SurveyNo);
                if (obj.Abatementpaid == "")
                {
                    cmd.Parameters.AddWithValue("@Abatementpaid", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@Abatementpaid", obj.Abatementpaid);
                }
                if (obj.AbatementDate == "")
                {
                    cmd.Parameters.AddWithValue("@AbatementDate", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@AbatementDate", obj.AbatementDate);
                }
                if (obj.PossisionDate == "")
                {
                    cmd.Parameters.AddWithValue("@PossessionDate", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@PossessionDate", obj.PossisionDate);
                }
                if (obj.NoticePublished == "")
                {
                    cmd.Parameters.AddWithValue("@Details_Of_Notice_Published_Sec21_1", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@Details_Of_Notice_Published_Sec21_1", obj.NoticePublished);
                }
                if (obj.NoticeIssued == "")
                {
                    cmd.Parameters.AddWithValue("@Notice_Issues_Undes_Sec_21_1", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@Notice_Issues_Undes_Sec_21_1", obj.NoticeIssued);
                }
                cmd.Parameters.AddWithValue("@Created_by", obj.Created_by);
                cmd.Parameters.AddWithValue("@DistrictID", obj.DistID);
                cmd.Parameters.AddWithValue("@APPORTIONMENT", obj.APPORTIONMENT);
                cmd.Parameters.AddWithValue("@LARR_Authority_Section_77_LARR_Act_Name_Address", obj.LARR_Authority_Section_77_LARR_Act_Name_Address);
                if (!string.IsNullOrEmpty(obj.LARR_Authority_Section_77_LARR_Act_Reference_Deposit))
                {
                    cmd.Parameters.AddWithValue("@LARR_Authority_Section_77_LARR_Act_Reference_Deposit", obj.LARR_Authority_Section_77_LARR_Act_Reference_Deposit);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@LARR_Authority_Section_77_LARR_Act_Reference_Deposit", DBNull.Value);
                }
                if (!string.IsNullOrEmpty(obj.LARR_Authority_Section_77_LARR_Act_Amount_Deposited))
                {
                    cmd.Parameters.AddWithValue("@LARR_Authority_Section_77_LARR_Act_Amount_Deposited", obj.LARR_Authority_Section_77_LARR_Act_Amount_Deposited);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@LARR_Authority_Section_77_LARR_Act_Amount_Deposited", DBNull.Value);
                }
                cmd.Parameters.AddWithValue("@LARR_Authority_Section_64_LARR_Act", obj.LARR_Authority_Section_64_LARR_Act);
                cmd.Parameters.AddWithValue("@LARR_Authority_Section_64_LARR_Act_Referred", obj.LARR_Authority_Section_64_LARR_Act_Referred);
                cmd.Parameters.AddWithValue("@LARR_Authority_Section_77_LARR_Act", obj.LARR_Authority_Section_77_LARR_Act);
                cmd.Parameters.AddWithValue("@LARR_Authority_Section_77_LARR_Act_Payment", obj.LARR_Authority_Section_77_LARR_Act_Payment);
                if (obj.Land_Land_Schedule_2_2_RFCT_LARR_Act == "Y")
                {
                    cmd.Parameters.AddWithValue("@Land_Land_Schedule_2_2_RFCT_LARR_Act", obj.Land_Land_Schedule_2_2_RFCT_LARR_Act);
                    cmd.Parameters.AddWithValue("@Land_Land_being_Acquired_Village", obj.Land_Land_being_Acquired_Village);
                    cmd.Parameters.AddWithValue("@Land_Land_being_Acquired_Mandal", obj.Land_Land_being_Acquired_Mandal);
                    cmd.Parameters.AddWithValue("@Land_Land_being_Acquired_District", obj.Land_Land_being_Acquired_District);
                    cmd.Parameters.AddWithValue("@Land_Land_being_Acquired_SurveyNo", obj.Land_Land_being_Acquired_SurveyNo);
                    cmd.Parameters.AddWithValue("@Land_Land_being_Acquired_Extent", obj.Land_Land_being_Acquired_Extent);


                    cmd.Parameters.AddWithValue("@Land_Land_Provided_Village", obj.Land_Land_Provided_Village);
                    cmd.Parameters.AddWithValue("@Land_Land_Provided_Mandal", obj.Land_Land_Provided_Mandal);
                    cmd.Parameters.AddWithValue("@Land_Land_Provided_District", obj.Land_Land_Provided_District);
                    cmd.Parameters.AddWithValue("@Land_Land_Provided_SurveyNo", obj.Land_Land_Provided_SurveyNo);
                    cmd.Parameters.AddWithValue("@Land_Land_Provided_Extent", obj.Land_Land_Provided_Extent);

                    cmd.Parameters.AddWithValue("@Land_Land_being_Acquired_East", obj.Land_Land_being_Acquired_East);
                    cmd.Parameters.AddWithValue("@Land_Land_being_Acquired_West", obj.Land_Land_being_Acquired_West);
                    cmd.Parameters.AddWithValue("@Land_Land_being_Acquired_North", obj.Land_Land_being_Acquired_North);
                    cmd.Parameters.AddWithValue("@Land_Land_being_Acquired_South", obj.Land_Land_being_Acquired_South);

                    cmd.Parameters.AddWithValue("@Land_Land_Provided_East", obj.Land_Land_Provided_East);
                    cmd.Parameters.AddWithValue("@Land_Land_Provided_West", obj.Land_Land_Provided_West);
                    cmd.Parameters.AddWithValue("@Land_Land_Provided_North", obj.Land_Land_Provided_North);
                    cmd.Parameters.AddWithValue("@Land_Land_Provided_South", obj.Land_Land_Provided_South);




                }
                else if (obj.Land_Land_Schedule_2_2_RFCT_LARR_Act == "N")
                {
                    cmd.Parameters.AddWithValue("@Land_Land_Schedule_2_2_RFCT_LARR_Act", obj.Land_Land_Schedule_2_2_RFCT_LARR_Act);
                    cmd.Parameters.AddWithValue("@Land_Land_being_Acquired_Village", "");
                    cmd.Parameters.AddWithValue("@Land_Land_being_Acquired_Mandal", "");
                    cmd.Parameters.AddWithValue("@Land_Land_being_Acquired_District", "");
                    cmd.Parameters.AddWithValue("@Land_Land_being_Acquired_SurveyNo", "");
                    cmd.Parameters.AddWithValue("@Land_Land_being_Acquired_Extent", DBNull.Value);


                    cmd.Parameters.AddWithValue("@Land_Land_Provided_Village", "");
                    cmd.Parameters.AddWithValue("@Land_Land_Provided_Mandal", "");
                    cmd.Parameters.AddWithValue("@Land_Land_Provided_District", "");
                    cmd.Parameters.AddWithValue("@Land_Land_Provided_SurveyNo", "");
                    cmd.Parameters.AddWithValue("@Land_Land_Provided_Extent", DBNull.Value);

                    cmd.Parameters.AddWithValue("@Land_Land_being_Acquired_East", "");
                    cmd.Parameters.AddWithValue("@Land_Land_being_Acquired_West", "");
                    cmd.Parameters.AddWithValue("@Land_Land_being_Acquired_North", "");
                    cmd.Parameters.AddWithValue("@Land_Land_being_Acquired_South", "");

                    cmd.Parameters.AddWithValue("@Land_Land_Provided_East", "");
                    cmd.Parameters.AddWithValue("@Land_Land_Provided_West", "");
                    cmd.Parameters.AddWithValue("@Land_Land_Provided_North", "");
                    cmd.Parameters.AddWithValue("@Land_Land_Provided_South", "");

                }

                if (obj.Developed_Land_Schedule_2_3_RFCT_LARR_Act == "Y")
                {
                    cmd.Parameters.AddWithValue("@Developed_Land_Schedule_2_3_RFCT_LARR_Act", obj.Developed_Land_Schedule_2_3_RFCT_LARR_Act);
                    cmd.Parameters.AddWithValue("@Developed_Land_being_Acquired_Village", obj.Developed_Land_being_Acquired_Village);
                    cmd.Parameters.AddWithValue("@Developed_Land_being_Acquired_Mandal", obj.Developed_Land_being_Acquired_Mandal);
                    cmd.Parameters.AddWithValue("@Developed_Land_being_Acquired_District", obj.Developed_Land_being_Acquired_District);
                    cmd.Parameters.AddWithValue("@Developed_Land_being_Acquired_SurveyNo", obj.Developed_Land_being_Acquired_SurveyNo);
                    cmd.Parameters.AddWithValue("@Developed_Land_being_Acquired_Extent", obj.Developed_Land_being_Acquired_Extent);


                    cmd.Parameters.AddWithValue("@Developed_Land_Offered_Village", obj.Developed_Land_Offered_Village);
                    cmd.Parameters.AddWithValue("@Developed_Land_Offered_Mandal", obj.Developed_Land_Offered_Mandal);
                    cmd.Parameters.AddWithValue("@Developed_Land_Offered_District", obj.Developed_Land_Offered_District);
                    cmd.Parameters.AddWithValue("@Developed_Land_Offered_SurveyNo", obj.Developed_Land_Offered_SurveyNo);
                    cmd.Parameters.AddWithValue("@Developed_Land_Offered_Extent", obj.Developed_Land_Offered_Extent);

                    cmd.Parameters.AddWithValue("@Developed_Land_being_Acquired_East", obj.Developed_Land_being_Acquired_East);
                    cmd.Parameters.AddWithValue("@Developed_Land_being_Acquired_West", obj.Developed_Land_being_Acquired_West);
                    cmd.Parameters.AddWithValue("@Developed_Land_being_Acquired_North", obj.Developed_Land_being_Acquired_North);
                    cmd.Parameters.AddWithValue("@Developed_Land_being_Acquired_South", obj.Developed_Land_being_Acquired_South);

                    cmd.Parameters.AddWithValue("@Developed_Land_Offered_East", obj.Developed_Land_Offered_East);
                    cmd.Parameters.AddWithValue("@Developed_Land_Offered_West", obj.Developed_Land_Offered_West);
                    cmd.Parameters.AddWithValue("@Developed_Land_Offered_North", obj.Developed_Land_Offered_North);
                    cmd.Parameters.AddWithValue("@Developed_Land_Offered_South", obj.Developed_Land_Offered_South);

                }
                else if (obj.Developed_Land_Schedule_2_3_RFCT_LARR_Act == "N")
                {
                    cmd.Parameters.AddWithValue("@Developed_Land_Schedule_2_3_RFCT_LARR_Act", obj.Developed_Land_Schedule_2_3_RFCT_LARR_Act);
                    cmd.Parameters.AddWithValue("@Developed_Land_being_Acquired_Village", "");
                    cmd.Parameters.AddWithValue("@Developed_Land_being_Acquired_Mandal", "");
                    cmd.Parameters.AddWithValue("@Developed_Land_being_Acquired_District", "");
                    cmd.Parameters.AddWithValue("@Developed_Land_being_Acquired_SurveyNo", "");
                    cmd.Parameters.AddWithValue("@Developed_Land_being_Acquired_Extent", DBNull.Value);


                    cmd.Parameters.AddWithValue("@Developed_Land_Offered_Village", "");
                    cmd.Parameters.AddWithValue("@Developed_Land_Offered_Mandal", "");
                    cmd.Parameters.AddWithValue("@Developed_Land_Offered_District", "");
                    cmd.Parameters.AddWithValue("@Developed_Land_Offered_SurveyNo", "");
                    cmd.Parameters.AddWithValue("@Developed_Land_Offered_Extent", DBNull.Value);

                    cmd.Parameters.AddWithValue("@Developed_Land_being_Acquired_East", "");
                    cmd.Parameters.AddWithValue("@Developed_Land_being_Acquired_West", "");
                    cmd.Parameters.AddWithValue("@Developed_Land_being_Acquired_North", "");
                    cmd.Parameters.AddWithValue("@Developed_Land_being_Acquired_South", "");

                    cmd.Parameters.AddWithValue("@Developed_Land_Offered_East", "");
                    cmd.Parameters.AddWithValue("@Developed_Land_Offered_West", "");
                    cmd.Parameters.AddWithValue("@Developed_Land_Offered_North", "");
                    cmd.Parameters.AddWithValue("@Developed_Land_Offered_South", "");

                }





                cmd.Connection = conn;
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt_result);
                return dt_result;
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
        }

        public DataTable Save_FormIXCOL(FormIXParams obj)
        {
            SqlConnection conn = Connections2.GetConnection();
            DataTable dt_result = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Update_FormIX_Col_Y";
                cmd.Parameters.AddWithValue("@ProjectID", obj.ProjectID);
                cmd.Parameters.AddWithValue("@RequisitionNo", obj.RequisitionNo);
                cmd.Parameters.AddWithValue("@PIN", obj.PNID);
                cmd.Parameters.AddWithValue("@DDID", obj.DDID);
                cmd.Parameters.AddWithValue("@did", obj.DistID);
                cmd.Parameters.AddWithValue("@AwardNo", obj.AwardNo);
                cmd.Parameters.AddWithValue("@CreatedBy", obj.Created_by);
                cmd.Parameters.AddWithValue("@ApprovedFilepath", obj.COLFilepath);
                cmd.Parameters.AddWithValue("@ApprovedRemarks", obj.Remarks);
                cmd.Parameters.AddWithValue("@Land_Parcel_SurveyNo", obj.Land_Parcel_SurveyNo);
                if (obj.QRimgbyte == null)
                {
                    cmd.Parameters.AddWithValue("@QR_Code", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@QR_Code", obj.QRimgbyte);
                }

                cmd.Connection = conn;
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt_result);
                return dt_result;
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
        }

        public DataTable Get_PublishedDetails(string DistID, string ProjectID, string ReqNo, string PNID, string DDID)
        {
            SqlConnection con = Connections2.GetConnection();
            DataTable dtPdata = new DataTable();
            DataSet dsRefData = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Published_Details";
                //@did varchar(10), @ProjectID varchar(75), @RequisitionNo @PIn varchar(75), @DDID varchar(75)) 
                cmd.Parameters.AddWithValue("@did", DistID.Trim());
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID.Trim());
                cmd.Parameters.AddWithValue("@RequisitionNo", ReqNo.Trim());
                cmd.Parameters.AddWithValue("@PIn", PNID.Trim());
                cmd.Parameters.AddWithValue("@DDID", DDID.Trim());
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

        public DataTable Save_PublishedDetails(PublishedDetailsParams obj)
        {
            SqlConnection conn = Connections2.GetConnection();
            DataTable dt_result = new DataTable();
            try
            {

                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Insert_Published_Details";
                cmd.Parameters.AddWithValue("@DistrictID", obj.DistID);
                cmd.Parameters.AddWithValue("@ProjectID", obj.ProjectID);
                cmd.Parameters.AddWithValue("@RequisitionNo", obj.RequisitionNo);
                cmd.Parameters.AddWithValue("@PIN", obj.PNID);
                cmd.Parameters.AddWithValue("@DD_Id", obj.DDID);
                cmd.Parameters.AddWithValue("@Published_Declaration_Path", obj.UploadPublicDeclaration);


                cmd.Parameters.AddWithValue("@Date_Published", obj.DateOfDeclarationPublished);

                //cmd.Parameters.AddWithValue("@Official_Gazette", obj.OfficialGazette);

                cmd.Parameters.AddWithValue("@Official_Gazette", "Yes");
                //if (obj.OfficialGazette == "Yes")
                //{
                //cmd.Parameters.AddWithValue("@Official_Gazette", obj.OfficialGazette);
                cmd.Parameters.AddWithValue("@Gazette_No", obj.GazetteNo);
                cmd.Parameters.AddWithValue("@Gazette_Publication_Date", obj.OfficialGazetteDateOfPublication);
                cmd.Parameters.AddWithValue("@Gazette_Upload_File_Path", obj.OfficialUploadSupportingProof);
                //}
                //else
                //{
                //    //cmd.Parameters.AddWithValue("@Official_Gazette", obj.OfficialGazette);
                //    cmd.Parameters.AddWithValue("@Gazette_No", DBNull.Value);
                //    cmd.Parameters.AddWithValue("@Gazette_Publication_Date", DBNull.Value);
                //    cmd.Parameters.AddWithValue("@Gazette_Upload_File_Path", DBNull.Value);
                //}


                cmd.Parameters.AddWithValue("@News_Paper", "Yes");
                //if (obj.NewsPaper == "Yes")
                //{
                //cmd.Parameters.AddWithValue("@News_Paper", obj.NewsPaper);
                cmd.Parameters.AddWithValue("@News_Paper1", obj.NameofNewspaper1);
                cmd.Parameters.AddWithValue("@News_Paper1_Publicaion_Date", obj.Newspaper1DateofPublication);
                cmd.Parameters.AddWithValue("@News_Paper1_Upload_File_Path", obj.Newspaper1UploadSupportingProof);

                cmd.Parameters.AddWithValue("@News_Paper2", obj.NameofNewspaper2);
                cmd.Parameters.AddWithValue("@News_Paper2_Publicaion_Date", obj.Newspaper2DateofPublication);
                cmd.Parameters.AddWithValue("@News_Paper2_Upload_File_Path", obj.Newspaper2UploadSupportingProof);
                //}
                //else
                //{
                //    //cmd.Parameters.AddWithValue("@News_Paper", obj.NewsPaper);
                //    cmd.Parameters.AddWithValue("@News_Paper1", DBNull.Value);
                //    cmd.Parameters.AddWithValue("@News_Paper1_Publicaion_Date", DBNull.Value);
                //    cmd.Parameters.AddWithValue("@News_Paper1_Upload_File_Path", DBNull.Value);
                //    cmd.Parameters.AddWithValue("@News_Paper2", DBNull.Value);
                //    cmd.Parameters.AddWithValue("@News_Paper2_Publicaion_Date", DBNull.Value);
                //    cmd.Parameters.AddWithValue("@News_Paper2_Upload_File_Path", DBNull.Value);
                //}

                cmd.Parameters.AddWithValue("@Locality_Publication", "Yes");
                //if (obj.LocalityPublication == "Yes")
                //{
                //cmd.Parameters.AddWithValue("@Locality_Publication", obj.LocalityPublication);
                cmd.Parameters.AddWithValue("@Locality", obj.Locality);
                cmd.Parameters.AddWithValue("@PublicationNo", obj.LocalityPublicationNo);  //new
                cmd.Parameters.AddWithValue("@Locality_Publicaion_Date", obj.LocalityDateofPublication);
                cmd.Parameters.AddWithValue("@Locality_Upload_File_Path", obj.LocalityUploadSupportingProof);
                //}
                //else
                //{

                //    //cmd.Parameters.AddWithValue("@Locality_Publication", obj.LocalityPublication);
                //    cmd.Parameters.AddWithValue("@Locality", DBNull.Value);
                //    cmd.Parameters.AddWithValue("@PublicationNo", DBNull.Value); //new
                //    cmd.Parameters.AddWithValue("@Locality_Publicaion_Date", DBNull.Value);
                //    cmd.Parameters.AddWithValue("@Locality_Upload_File_Path", DBNull.Value);
                //}

                cmd.Parameters.AddWithValue("@Website", obj.Website);
                if (obj.Website == "Yes")
                {
                    //cmd.Parameters.AddWithValue("@Website", obj.Website);
                    cmd.Parameters.AddWithValue("@Website_Name", obj.NameOftheWebsbite);
                    cmd.Parameters.AddWithValue("@Website_Publicaion_Date", obj.WebsiteDateofPublication);
                    cmd.Parameters.AddWithValue("@Website_Upload_File_Path", obj.WebsiteUploadSupportingProof);
                }
                else
                {

                    //cmd.Parameters.AddWithValue("@Website", obj.Website);
                    cmd.Parameters.AddWithValue("@Website_Name", DBNull.Value);
                    cmd.Parameters.AddWithValue("@Website_Publicaion_Date", DBNull.Value);
                    cmd.Parameters.AddWithValue("@Website_Upload_File_Path", DBNull.Value);

                }


                cmd.Parameters.AddWithValue("@Affected_Area", obj.AffectedArea);
                if (obj.AffectedArea == "Yes")
                {
                    //cmd.Parameters.AddWithValue("@Affected_Area", obj.AffectedArea);
                    cmd.Parameters.AddWithValue("@Affected_Area_Published_Manner", obj.PublishedManner);
                    cmd.Parameters.AddWithValue("@Affected_Area_Publication_Date", obj.AffectedAreaDateofPublication);
                    cmd.Parameters.AddWithValue("@Affected_Area_Upload_File_Path", obj.AffctedAreaUploadSupportingProof);
                }
                else
                {
                    //cmd.Parameters.AddWithValue("@Affected_Area", obj.AffectedArea);
                    cmd.Parameters.AddWithValue("@Affected_Area_Published_Manner", DBNull.Value);
                    cmd.Parameters.AddWithValue("@Affected_Area_Publication_Date", DBNull.Value);
                    cmd.Parameters.AddWithValue("@Affected_Area_Upload_File_Path", DBNull.Value);

                }

                cmd.Parameters.AddWithValue("@CreatedBy", obj.Created_By);


                cmd.Connection = conn;
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt_result);
                return dt_result;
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
        }

        public DataTable Save_PNPublishedDetails(PNPublishedDetailsParams obj)
        {
            SqlConnection conn = Connections2.GetConnection();
            DataTable dt_result = new DataTable();
            try
            {

                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "PN_Insert_Published_Details";
                cmd.Parameters.AddWithValue("@DistrictID", obj.DistID);
                cmd.Parameters.AddWithValue("@ProjectID", obj.ProjectID);
                cmd.Parameters.AddWithValue("@RequisitionNo", obj.RequisitionNo);
                cmd.Parameters.AddWithValue("@PIN", obj.PNID);

                cmd.Parameters.AddWithValue("@Official_Gazette", obj.OfficialGazette);
                //if (obj.OfficialGazette == "Yes")
                //{
                cmd.Parameters.AddWithValue("@Gazette_No", obj.GazetteNo);
                cmd.Parameters.AddWithValue("@Gazette_Publication_Date", obj.OfficialGazetteDateOfPublication);
                cmd.Parameters.AddWithValue("@Gazette_Upload_File_Path", obj.OfficialUploadSupportingProof);
                //}
                //else
                //{
                //    cmd.Parameters.AddWithValue("@Gazette_No", DBNull.Value);
                //    cmd.Parameters.AddWithValue("@Gazette_Publication_Date", DBNull.Value);
                //    cmd.Parameters.AddWithValue("@Gazette_Upload_File_Path", DBNull.Value);
                //}


                cmd.Parameters.AddWithValue("@News_Paper", obj.NewsPaper);
                //if (obj.NewsPaper == "Yes")
                //{
                cmd.Parameters.AddWithValue("@News_Paper1", obj.NameofNewspaper1);
                cmd.Parameters.AddWithValue("@News_Paper1_Publicaion_Date", obj.Newspaper1DateofPublication);
                cmd.Parameters.AddWithValue("@News_Paper1_Upload_File_Path", obj.Newspaper1UploadSupportingProof);

                cmd.Parameters.AddWithValue("@News_Paper2", obj.NameofNewspaper2);
                cmd.Parameters.AddWithValue("@News_Paper2_Publicaion_Date", obj.Newspaper2DateofPublication);
                cmd.Parameters.AddWithValue("@News_Paper2_Upload_File_Path", obj.Newspaper2UploadSupportingProof);
                //}
                //else
                //{
                //    cmd.Parameters.AddWithValue("@News_Paper1", DBNull.Value);
                //    cmd.Parameters.AddWithValue("@News_Paper1_Publicaion_Date", DBNull.Value);
                //    cmd.Parameters.AddWithValue("@News_Paper1_Upload_File_Path", DBNull.Value);
                //    cmd.Parameters.AddWithValue("@News_Paper2", DBNull.Value);
                //    cmd.Parameters.AddWithValue("@News_Paper2_Publicaion_Date", DBNull.Value);
                //    cmd.Parameters.AddWithValue("@News_Paper2_Upload_File_Path", DBNull.Value);
                //}

                cmd.Parameters.AddWithValue("@Locality_Publication", obj.LocalityPublication);
                //if (obj.LocalityPublication == "Yes")
                //{
                cmd.Parameters.AddWithValue("@Locality", obj.Locality);
                cmd.Parameters.AddWithValue("@Locality_Publicaion_Date", obj.LocalityDateofPublication);
                cmd.Parameters.AddWithValue("@Locality_Upload_File_Path", obj.LocalityUploadSupportingProof);
                //}
                //else
                //{
                //    cmd.Parameters.AddWithValue("@Locality", DBNull.Value);
                //    cmd.Parameters.AddWithValue("@Locality_Publicaion_Date", DBNull.Value);
                //    cmd.Parameters.AddWithValue("@Locality_Upload_File_Path", DBNull.Value);
                //}

                cmd.Parameters.AddWithValue("@Website", obj.Website);
                if (obj.Website == "Yes")
                {
                    cmd.Parameters.AddWithValue("@Website_Name", obj.NameOftheWebsbite);
                    cmd.Parameters.AddWithValue("@Website_Publicaion_Date", obj.WebsiteDateofPublication);
                    cmd.Parameters.AddWithValue("@Website_Upload_File_Path", obj.WebsiteUploadSupportingProof);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@Website_Name", DBNull.Value);
                    cmd.Parameters.AddWithValue("@Website_Publicaion_Date", DBNull.Value);
                    cmd.Parameters.AddWithValue("@Website_Upload_File_Path", DBNull.Value);

                }


                cmd.Parameters.AddWithValue("@Affected_Area", obj.AffectedArea);
                if (obj.AffectedArea == "Yes")
                {
                    cmd.Parameters.AddWithValue("@Affected_Area_Published_Manner", obj.PublishedManner);
                    cmd.Parameters.AddWithValue("@Affected_Area_Publication_Date", obj.AffectedAreaDateofPublication);
                    cmd.Parameters.AddWithValue("@Affected_Area_Upload_File_Path", obj.AffctedAreaUploadSupportingProof);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@Affected_Area_Published_Manner", DBNull.Value);
                    cmd.Parameters.AddWithValue("@Affected_Area_Publication_Date", DBNull.Value);
                    cmd.Parameters.AddWithValue("@Affected_Area_Upload_File_Path", DBNull.Value);

                }

                cmd.Parameters.AddWithValue("@CreatedBy", obj.Created_By);


                cmd.Connection = conn;
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt_result);
                return dt_result;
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
        }

        public DataTable GetLocality()
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Locality_Master";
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
        public DataTable GetTimeType()
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Time_Master";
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
        public DataTable GetNewsPaper()
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "GET_MSTR_NEWS_PAPER";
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

        public DataTable Get_PNPublishedDetails(string DistID, string ProjectID, string ReqNo, string PNID)
        {
            SqlConnection con = Connections2.GetConnection();
            DataTable dtPdata = new DataTable();
            DataSet dsRefData = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Published_Details_PN";
                //(@did varchar(10),@ProjectID varchar(75), @RequisitionNo varchar(75), @PIn varchar(75)
                //@did varchar(10), @ProjectID varchar(75), @RequisitionNo @PIn varchar(75), @DDID varchar(75)) 
                cmd.Parameters.AddWithValue("@did", DistID.Trim());
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID.Trim());
                cmd.Parameters.AddWithValue("@RequisitionNo", ReqNo.Trim());
                cmd.Parameters.AddWithValue("@PIn", PNID.Trim());
                //cmd.Parameters.AddWithValue("@DDID", DDID.Trim());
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
        public DataTable Save_GenPN(DataTable adt, DataTable nadt)
        {
            bool result;
            SqlConnection conn = Connections2.GetConnection();
            DataTable dt_result = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Update_PN_Flag_Agri_NonAgri";
                cmd.Parameters.AddWithValue("@Agri_Child_IDs", adt);
                cmd.Parameters.AddWithValue("@NonAgri_Child_IDs", nadt);

                cmd.Connection = conn;
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt_result);
                return dt_result;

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

        public DataTable Save_GenDD(string idk, string pnid, DataTable adt, DataTable nadt, string createby, string filepath)
        {
            bool result;
            SqlConnection conn = Connections2.GetConnection();
            DataTable dt_result = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Update_DD_Entry";
                cmd.Parameters.AddWithValue("@IDk", idk);
                cmd.Parameters.AddWithValue("@PNID", pnid);
                cmd.Parameters.AddWithValue("@Agri_Child_LAO_IDS", adt);
                cmd.Parameters.AddWithValue("@NonAgri_Child_LAO_IDS", nadt);
                cmd.Parameters.AddWithValue("@Create_By", createby);
                cmd.Parameters.AddWithValue("@DD_FilePath", filepath);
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

        public int Save_PNPAth(string pid, string pnid, string path, string Fpath, string user, string idk)
        {
            SqlConnection conn = Connections2.GetConnection();
            DataTable dt_result = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.CommandText = "PN_Generated_Insert";
                cmd.Parameters.AddWithValue("@PNID", pnid);
                cmd.Parameters.AddWithValue("@ProjectID", pid);
                cmd.Parameters.AddWithValue("@PN_FilePath", path);
                cmd.Parameters.AddWithValue("@PNFinal_FilePath", Fpath);
                cmd.Parameters.AddWithValue("@Create_By", user);
                cmd.Parameters.AddWithValue("@Form6AID", idk);
                cmd.Connection = conn;
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }
                int result = cmd.ExecuteNonQuery();
                if (result > 0)
                {
                    return 1;
                }
                else
                {
                    return 0;
                }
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
        }


        public int Save_DD(string pid, string ddid, string pnid, string path, string Fpath, string user, string did)
        {
            SqlConnection conn = Connections2.GetConnection();
            DataTable dt_result = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.CommandText = "DD_Generated_Insert";
                cmd.Parameters.AddWithValue("@DDID", ddid);

                cmd.Parameters.AddWithValue("@PNID", pnid);
                cmd.Parameters.AddWithValue("@ProjectID", pid);
                cmd.Parameters.AddWithValue("@DD_FilePath", path);
                cmd.Parameters.AddWithValue("@DDFinal_FilePath", Fpath);
                cmd.Parameters.AddWithValue("@Create_By", user);
                cmd.Parameters.AddWithValue("@DistID", did);
                cmd.Connection = conn;
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }
                int result = cmd.ExecuteNonQuery();
                if (result > 0)
                {
                    return 1;
                }
                else
                {
                    return 0;
                }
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
        }

        public int Save_DDPAth(string idk, string path, string user, string appid)
        {
            SqlConnection conn = Connections2.GetConnection();
            DataTable dt_result = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.CommandText = "Update_DD_Entry_FilePath";
                cmd.Parameters.AddWithValue("@IDK", idk);

                cmd.Parameters.AddWithValue("@DDFilePath", path);

                cmd.Parameters.AddWithValue("@Create_By", user);
                cmd.Parameters.AddWithValue("@Registration_ID", appid);
                cmd.Connection = conn;
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }
                int result = cmd.ExecuteNonQuery();
                if (result > 0)
                {
                    return 1;
                }
                else
                {
                    return 0;
                }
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
        }
        public DataSet Get_Form6A(string pid)
        {
            SqlConnection con = Connections2.GetConnection();
            DataSet dtDisputedTypes = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Form_6A_by_ProjectID";
                cmd.Parameters.AddWithValue("@projectID", pid);
                cmd.Connection = con;
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dtDisputedTypes);
                return dtDisputedTypes;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }

        public DataSet GET_Form6A_APPNO(string pid, string userid, string did)
        {
            SqlConnection con = Connections2.GetConnection();
            DataSet dtDisputedTypes = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Requisiton_Requests_By_ProjectID_LAO_PN";
                cmd.Parameters.AddWithValue("@ProjectID", pid);
                cmd.Parameters.AddWithValue("@Lao_UserID", userid);
                cmd.Parameters.AddWithValue("@DistID", did);
                cmd.Connection = con;
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dtDisputedTypes);
                return dtDisputedTypes;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }

        public DataSet GET_DD_APPNO(string pid, string userid, string did)
        {
            SqlConnection con = Connections2.GetConnection();
            DataSet dtDisputedTypes = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Requisitions_By_Project_DD";
                cmd.Parameters.AddWithValue("@ProjectID", pid);
                cmd.Parameters.AddWithValue("@LAO_UserID", userid);
                cmd.Parameters.AddWithValue("@DistID", did);
                //cmd.CommandText = "Get_Requisiton_Requests_By_ProjectID_LAO_PN";
                //cmd.Parameters.AddWithValue("@ProjectID", pid);
                //cmd.Parameters.AddWithValue("@Lao_UserID", userid);
                //cmd.Parameters.AddWithValue("@DistID", did);
                cmd.Connection = con;
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dtDisputedTypes);
                return dtDisputedTypes;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }

        public DataSet GET_DD_PNNO(string regid)
        {
            SqlConnection con = Connections2.GetConnection();
            DataSet dtDisputedTypes = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "LAO_DD_Draft_PN_Get";
                cmd.Parameters.AddWithValue("@Req_Number", regid);

                cmd.Connection = con;
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dtDisputedTypes);
                return dtDisputedTypes;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }

        public DataSet GET_DD_COL_PNNO(string regid)
        {
            SqlConnection con = Connections2.GetConnection();
            DataSet dtDisputedTypes = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "COL_DD_Draft_PN_Get";
                cmd.Parameters.AddWithValue("@Req_Number", regid);

                cmd.Connection = con;
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dtDisputedTypes);
                return dtDisputedTypes;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }



        public DataSet GET_DD_LAO_FINAL_PNNO(string regid)
        {
            SqlConnection con = Connections2.GetConnection();
            DataSet dtDisputedTypes = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "LAO_DD_Final_PN_Get";
                cmd.Parameters.AddWithValue("@Req_Number", regid);

                cmd.Connection = con;
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dtDisputedTypes);
                return dtDisputedTypes;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }

        public DataSet GET_DD_LAO_APPROVAL_PNNO(string regid)
        {
            SqlConnection con = Connections2.GetConnection();
            DataSet dtDisputedTypes = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "LAO_DD_APPROVAL_PN_Get";
                cmd.Parameters.AddWithValue("@Req_Number", regid);

                cmd.Connection = con;
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dtDisputedTypes);
                return dtDisputedTypes;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }

        public DataSet GET_DD_COL_FINAL_PNNO(string regid)
        {
            SqlConnection con = Connections2.GetConnection();
            DataSet dtDisputedTypes = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "COL_DD_Final_PN_Get";
                cmd.Parameters.AddWithValue("@Req_Number", regid);

                cmd.Connection = con;
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dtDisputedTypes);
                return dtDisputedTypes;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }

        public DataSet GET_APPNO_DD(string pid, string userid, string did)
        {
            SqlConnection con = Connections2.GetConnection();
            DataSet dtDisputedTypes = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Requisitions_By_Project_DD";
                cmd.Parameters.AddWithValue("@ProjectID", pid);
                cmd.Parameters.AddWithValue("@LAO_UserID", userid);
                cmd.Parameters.AddWithValue("@DistID", did);
                cmd.Connection = con;
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dtDisputedTypes);
                return dtDisputedTypes;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }
        public DataTable Get_Form6A_Survey(string pid)
        {
            SqlConnection con = Connections2.GetConnection();
            DataTable dtDisputedTypes = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_RSR_SurveyNo";
                cmd.Parameters.AddWithValue("@ProjectID", pid);
                cmd.Connection = con;
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dtDisputedTypes);
                return dtDisputedTypes;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }

        public DataSet Get_Form6A_PN(string did, string mid, string vid, string survey, string pid, string appid)
        {
            SqlConnection con = Connections2.GetConnection();
            DataSet dtDisputedTypes = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Agri_NonAgri_Details_LAO";
                cmd.Parameters.AddWithValue("@DistId", did);
                cmd.Parameters.AddWithValue("@ProjectID", pid);
                cmd.Parameters.AddWithValue("@AppID", appid);
                if (mid == "")
                {
                    cmd.Parameters.AddWithValue("@MandalId", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@MandalId", mid);
                }
                if (vid == "")
                {
                    cmd.Parameters.AddWithValue("@VillageId", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@VillageId", vid);
                }
                if (survey == "00")
                {
                    cmd.Parameters.AddWithValue("@SurveyNo", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@SurveyNo", survey);
                }



                cmd.Connection = con;
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dtDisputedTypes);
                return dtDisputedTypes;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }

        public DataSet Get_DD_PN(string pnid)
        {
            SqlConnection con = Connections2.GetConnection();
            DataSet dtDisputedTypes = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "GET_Agri_NonAgri_Child_LAO_Details_DD";
                cmd.Parameters.AddWithValue("@PNID", pnid);



                cmd.Connection = con;
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dtDisputedTypes);
                return dtDisputedTypes;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }
        public DataTable GetDisputedTypes()
        {
            SqlConnection con = Connections2.GetConnection();
            DataTable dtDisputedTypes = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_DisputeTypes";
                cmd.Connection = con;
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dtDisputedTypes);
                return dtDisputedTypes;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }

        public DataTable Get_ProjectName(string UserID)
        {
            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "USP_select_LoginUser_web";
                cmd.Parameters.AddWithValue("@UserID", UserID);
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
        #endregion

        #region DDEntry
        public DataTable InsertDDEntryDetails(DDEntryParams objParams)
        {
            DataTable dtPdata = new DataTable();
            SqlConnection con = Connections2.GetConnection();
            try
            {
                //Delete_Appointment_LAO  @ProjectID
                SqlCommand cmd = con.CreateCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Insert_DD_Entry";
                // @RC_No varchar(100),@Date datetime,@PurposeOfLand_Acquisition varchar(100),
                //@CreatedBy varchar(50)@DistID int,    @ProjectID varchar(50)

                cmd.Parameters.AddWithValue("@RC_No", objParams.RCNo);
                //cmd.Parameters.AddWithValue("@Date", objParams.Date);
                cmd.Parameters.AddWithValue("@Date", DateTime.ParseExact(objParams.Date, "dd/MM/yyyy", CultureInfo.InvariantCulture));
                //DateTime.ParseExact(obj.Date, "dd/MM/yyyy", CultureInfo.InvariantCulture));
                cmd.Parameters.AddWithValue("@PurposeOfLand_Acquisition", objParams.PurposeofLandAcquisition);
                cmd.Parameters.AddWithValue("@CreatedBy", objParams.CreatedBy);
                cmd.Parameters.AddWithValue("@DistID", objParams.DistId);
                cmd.Parameters.AddWithValue("@ProjectID", objParams.ProjectID);
                cmd.Parameters.AddWithValue("@APPID", objParams.APPID);
                cmd.Parameters.AddWithValue("@PNID", objParams.PNID);
                cmd.Connection = con;
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dtPdata);
                return dtPdata;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Dispose();
                }
            }
            //return dtResult;
        }
        #endregion

        #region AppointmentofLAO
        public DataTable GetProjectID(string did)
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
                cmd.CommandText = "Project_Name_Get_CRR";
                // cmd.Parameters.AddWithValue("@ProjectID", ProjectID);did
                if (did == "")
                {
                    cmd.Parameters.AddWithValue("@did", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@did", did);
                }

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

        public DataTable GetProjectIDPNCoLApprovel(string did, string userid)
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
                cmd.CommandText = "Project_Name_Get_CRR_SPL";
                // cmd.Parameters.AddWithValue("@ProjectID", ProjectID);did
                if (did == "")
                {
                    cmd.Parameters.AddWithValue("@did", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@did", did);
                }
                cmd.Parameters.AddWithValue("@UserID", userid);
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

        public DataTable GetProjectIDSIACoLApprovel(string did, string userid)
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
                cmd.CommandText = "Project_Name_Get_CRR_SIAEXEM_SPL";
                // cmd.Parameters.AddWithValue("@ProjectID", ProjectID);did
                if (did == "")
                {
                    cmd.Parameters.AddWithValue("@did", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@did", did);
                }
                cmd.Parameters.AddWithValue("@UserID", userid);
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
        public DataTable GetProjectIDDDCoLApprovel(string did, string userid)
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
                cmd.CommandText = "Project_Name_Get_CRR_SPL";
                // cmd.Parameters.AddWithValue("@ProjectID", ProjectID);did
                if (did == "")
                {
                    cmd.Parameters.AddWithValue("@did", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@did", did);
                }
                cmd.Parameters.AddWithValue("@UserID", userid);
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
        public DataTable GetProjectIDFormIXColl(string did, string userid)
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
                cmd.CommandText = "Project_Name_Get_CRR_SPL";
                // cmd.Parameters.AddWithValue("@ProjectID", ProjectID);did
                cmd.Parameters.AddWithValue("@did", did);
                cmd.Parameters.AddWithValue("@UserID", userid);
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
        public DataTable GetProjectIDForwardedLAO(string did, string userid)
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
                cmd.CommandText = "Project_Name_Get_CRR_LAO";
                // cmd.Parameters.AddWithValue("@ProjectID", ProjectID);did
                cmd.Parameters.AddWithValue("@did", did);
                cmd.Parameters.AddWithValue("@UserID", userid);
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

        public DataTable GetProjectIDForwardedTAH(string did, string userid)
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
                cmd.CommandText = "Project_Name_Get_CRR_TAH";
                // cmd.Parameters.AddWithValue("@ProjectID", ProjectID);did
                cmd.Parameters.AddWithValue("@did", did);
                cmd.Parameters.AddWithValue("@UserID", userid);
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

        public DataTable GetProjectIDForwardedDTAH(string did, string userid)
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
                cmd.CommandText = "Project_Name_Get_CRR_DTAH";
                // cmd.Parameters.AddWithValue("@ProjectID", ProjectID);did
                cmd.Parameters.AddWithValue("@did", did);
                cmd.Parameters.AddWithValue("@UserID", userid);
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


        public DataTable GetProjectIDForwardedCO(string did, string userid)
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
                cmd.CommandText = "Project_Name_Get_CRR_CO";
                // cmd.Parameters.AddWithValue("@ProjectID", ProjectID);did
                cmd.Parameters.AddWithValue("@did", did);
                cmd.Parameters.AddWithValue("@UserID", userid);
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

        public DataTable GetProjectsMenu(string DistID)
        {
            SqlConnection con = Connections2.GetConnection();
            DataTable dtPdata = new DataTable();
            //  DataSet dsRefData = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "GET_Projects_List";
                cmd.Parameters.AddWithValue("@did", DistID);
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

        public DataTable GetProjectsID(string DistID)
        {
            SqlConnection con = Connections2.GetConnection();
            DataTable dtPdata = new DataTable();
            DataSet dsRefData = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Project_Name_Get_CRR";
                cmd.Parameters.AddWithValue("@did", DistID);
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

        public DataTable GetProjectBasedDistricts(string ProjectID)
        {
            SqlConnection con = Connections2.GetConnection();
            DataTable dtPdata = new DataTable();
            DataSet dsRefData = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                //cmd.CommandText = "Get_Project_DistrictNames";
                cmd.CommandText = "Get_Requisiton_Requests_By_ProjectID_LAO";
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                cmd.Connection = con;
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dtPdata);
                return dtPdata;

                //Get_Requisiton_Requests_By_ProjectID_LAO]
                //(
                //    @ProjectID v DistrictID


            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }

        public DataTable Save_AppointmentLAO(LAO_Params obj)
        {
            SqlConnection conn = Connections2.GetConnection();
            DataTable dt_result = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Insert_Appointment_LAO";
                cmd.Parameters.AddWithValue("@ProjectID", obj.ProjectID);
                if (obj.RequisitionNumber == "")
                {
                    cmd.Parameters.AddWithValue("@RequisitionNumber", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@RequisitionNumber", obj.RequisitionNumber);
                }

                cmd.Parameters.AddWithValue("@DistrictID", obj.DistrictID);
                cmd.Parameters.AddWithValue("@NameOFLAO", obj.NameOFLAO);
                cmd.Parameters.AddWithValue("@PresentWorkDesignation", obj.PresentWorkDesignation);
                cmd.Parameters.AddWithValue("@PhoneNo", obj.PhoneNo);
                cmd.Parameters.AddWithValue("@Conform_PhoneNO", obj.Conform_PhoneNO);
                cmd.Parameters.AddWithValue("@E_Mail", obj.E_Mail);
                cmd.Parameters.AddWithValue("@Conform_E_Mail", obj.Conform_E_Mail);
                cmd.Parameters.AddWithValue("@CreatedBy", obj.CreatedBy);
                cmd.Parameters.AddWithValue("@SyatemIP", obj.SyatemIP);

                cmd.Connection = conn;
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }
                SqlDataAdapter DA = new SqlDataAdapter(cmd);
                DA.Fill(dt_result);

                return dt_result;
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
        }


        public int Update_AppointmentLAO(UpdateLAO_Params obj)
        {
            SqlConnection conn = Connections2.GetConnection();
            DataTable dt_result = new DataTable();
            try
            {

                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                //@IDK int,
                //@NameofLAO varchar(50),          
                //@PresentWorkDesignation varchar(100),
                //@PhoneNO varchar(10),
                //@conform_Phoneno varchar(10),
                //@E_Mail varchar(50),
                //@Conform_E_Mail varchar(50),
                //@Updatedby varchar(50),
                //@SystemIP varchar(100),
                //@LAO_UserID varchar(20)


                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Update_Appointment_LAO";
                cmd.Parameters.AddWithValue("@IDK", obj.IDK);
                cmd.Parameters.AddWithValue("@NameOFLAO", obj.NameofLAO);
                cmd.Parameters.AddWithValue("@PresentWorkDesignation", obj.PresentWorkDesignation);
                cmd.Parameters.AddWithValue("@PhoneNO", obj.PhoneNO);
                cmd.Parameters.AddWithValue("@conform_Phoneno", obj.conform_Phoneno);
                cmd.Parameters.AddWithValue("@E_Mail", obj.E_Mail);
                cmd.Parameters.AddWithValue("@Conform_E_Mail", obj.Conform_E_Mail);
                cmd.Parameters.AddWithValue("@Updatedby", obj.Updatedby);
                cmd.Parameters.AddWithValue("@SystemIP", obj.SystemIP);
                cmd.Parameters.AddWithValue("@LAO_UserID", obj.Unq_UserId);

                cmd.Connection = conn;
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }
                int result = cmd.ExecuteNonQuery();
                return result;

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
        }

        public DataTable Get_LAODetails(string ProjecId, string DistId)
        {
            SqlConnection con = Connections2.GetConnection();
            DataTable dtPdata = new DataTable();
            DataSet dsRefData = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                // cmd.CommandText = "Get_Appointment_LAO_Details";
                //@ProjectID varchar(100), @DistID int

                cmd.CommandText = "Get_Appointment_LAO_Details_New";
                cmd.Parameters.AddWithValue("@ProjectID", ProjecId);
                cmd.Parameters.AddWithValue("@DistID", DistId);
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


        public DataTable Fetch_Details(string IDK)
        {
            SqlConnection con = Connections2.GetConnection();
            DataTable dtPdata = new DataTable();
            DataSet dsRefData = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Fetch_Appointment_LAO_Details";
                cmd.Parameters.AddWithValue("@IDK", IDK);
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

        public int DeleteDetails(string ProjectID)
        {

            SqlConnection con = Connections2.GetConnection();
            try
            {
                //Delete_Appointment_LAO  @ProjectID
                SqlCommand cmd = con.CreateCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Delete_Appointment_LAO";
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                cmd.Connection = con;
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }
                int result = cmd.ExecuteNonQuery();

                return result;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Dispose();
                }
            }
            //return dtResult;
        }

        public int Delete_AppointmentDetails(string Unq_UserId, string IDK)
        {

            SqlConnection con = Connections2.GetConnection();
            try
            {
                //Delete_Appointment_LAO  @ProjectID
                SqlCommand cmd = con.CreateCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Delete_Appointment_LAO";
                //@LAO_UserID varchar(50), @IDK int
                cmd.Parameters.AddWithValue("@LAO_UserID", Unq_UserId);
                cmd.Parameters.AddWithValue("@IDK", IDK);
                cmd.Connection = con;
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }
                int result = cmd.ExecuteNonQuery();

                return result;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Dispose();
                }
            }
            //return dtResult;
        }


        #endregion

        #region AppointmentofTahsildar
        public DataTable Save_AppointmentTahsildarDetails(AppointmentTahsildar_Params obj)
        {
            SqlConnection conn = Connections2.GetConnection();
            DataTable dt_result = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                //@ProjectID varchar(50), @DistrictID varchar(100),@@NameOfTheTahsildar varchar(200),@PresentWorkingDesignation varchar(200),
                //@PhoneNo varchar(100),@ConfirmPhoneNO varchar(100),@Email varchar(50),@ConfirmEmail varchar(50),
                //@CreatedBy varchar(100),@UpdatedBy varchar(100),@UpdatedDate datetime,@IsActive char(10),@SystemIP varchar(100)

                cmd.CommandText = "AppointmentOfTahsildar_Insert";
                cmd.Parameters.AddWithValue("@ProjectID", obj.ProjectID);
                cmd.Parameters.AddWithValue("@RequisitionNumber", obj.RequisitionNumber);
                cmd.Parameters.AddWithValue("@DistrictID", obj.DistrictID);
                cmd.Parameters.AddWithValue("@NameOfTheTahsildar", obj.NameofTahsildar);
                cmd.Parameters.AddWithValue("@PresentWorkingDesignation", obj.PresentWorkDesignation);
                cmd.Parameters.AddWithValue("@PhoneNo", obj.PhoneNo);
                cmd.Parameters.AddWithValue("@ConfirmPhoneNO", obj.ConfirmPhoneNo);
                cmd.Parameters.AddWithValue("@Email", obj.EMail);
                cmd.Parameters.AddWithValue("@ConfirmEmail", obj.ConfirmEMail);
                cmd.Parameters.AddWithValue("@CreatedBy", obj.CreatedBy);
                //cmd.Parameters.AddWithValue("@CreatedDate", obj.CreatedDate);
                //cmd.Parameters.AddWithValue("@UpdatedBy", "");
                //cmd.Parameters.AddWithValue("@UpdatedDate", "");
                cmd.Parameters.AddWithValue("@SystemIP", obj.SystemIP);

                cmd.Connection = conn;
                SqlDataAdapter DA = new SqlDataAdapter(cmd);
                DA.Fill(dt_result);

                return dt_result;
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
        }

        public DataTable GetTahsildarDetails(string ProjectID, string DistID)
        {
            SqlConnection con = Connections2.GetConnection();
            DataTable dtPdata = new DataTable();
            DataSet dsRefData = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                //cmd.CommandText = "AppointmentOfTahsildar_GET";
                cmd.CommandText = "AppointmentOfTahsildar_GET_New";
                //[AppointmentOfTahsildar_GET_New] 
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                cmd.Parameters.AddWithValue("@DistID", DistID);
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

        public DataTable GetProjects(string ProjectID)
        {
            SqlConnection con = Connections2.GetConnection();
            DataTable dtPdata = new DataTable();
            DataSet dsRefData = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Project_Name_Get";

                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                //cmd.Parameters.AddWithValue("@did", did);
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

        public DataTable FetchTahsildarDetails(string TAHUserId, string AutoId)
        {
            SqlConnection con = Connections2.GetConnection();
            DataTable dtPdata = new DataTable();
            DataSet dsRefData = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "AppointmentOfTahsildar_GET_Fetch";
                cmd.Parameters.AddWithValue("@TAH_UserID", TAHUserId);
                cmd.Parameters.AddWithValue("@IDK", AutoId);
                //cmd.Parameters.AddWithValue("@did", did);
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


        public DataTable FetchLaoDetails(string UserId, string AutoId)
        {
            SqlConnection con = Connections2.GetConnection();
            DataTable dtPdata = new DataTable();
            DataSet dsRefData = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Fetch_Appointment_LAO_Details";
                //@Lao_UserID varchar(20), @IDK int
                cmd.Parameters.AddWithValue("@Lao_UserID", UserId);
                cmd.Parameters.AddWithValue("@IDK", AutoId);
                //cmd.Parameters.AddWithValue("@did", did);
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

        public int DeleteTahsildarDetails(string TAHUserID, string AutoId)
        {

            SqlConnection con = Connections2.GetConnection();
            try
            {
                //Delete_Appointment_LAO  @ProjectID
                SqlCommand cmd = con.CreateCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "AppointmentOfTahsildar_Delete";
                cmd.Parameters.AddWithValue("@TAH_UserID", TAHUserID);
                cmd.Parameters.AddWithValue("@IDK", AutoId);
                cmd.Connection = con;
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }
                int result = cmd.ExecuteNonQuery();

                return result;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Dispose();
                }
            }
            //return dtResult;
        }


        public int UpdateTahsildarDetails(AppointmentTahsildar_Params obj)
        {

            SqlConnection con = Connections2.GetConnection();
            try
            {
                //@IDK int,@ProjectID varchar(50)  @RequisitionNumber,@DistrictID varchar(100),@NameOfTheTahsildar varchar(200),@PresentWorkingDesignation varchar(200),
                //@PhoneNo varchar(100),@ConfirmPhoneNO varchar(100),@Email varchar(50),@ConfirmEmail varchar(50)

                SqlCommand cmd = con.CreateCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "AppointmentOfTahsildar_Update";
                cmd.Parameters.AddWithValue("@IDK", obj.ID);
                //cmd.Parameters.AddWithValue("@ProjectID", obj.ProjectID);
                //cmd.Parameters.AddWithValue("@RequisitionNumber", obj.RequisitionNumber);
                //cmd.Parameters.AddWithValue("@DistrictID", obj.DistrictID);
                cmd.Parameters.AddWithValue("@NameOfTheTahsildar", obj.NameofTahsildar);
                cmd.Parameters.AddWithValue("@PresentWorkingDesignation", obj.PresentWorkDesignation);
                cmd.Parameters.AddWithValue("@PhoneNo", obj.PhoneNo);
                cmd.Parameters.AddWithValue("@ConfirmPhoneNO", obj.ConfirmPhoneNo);
                cmd.Parameters.AddWithValue("@Email", obj.EMail);
                cmd.Parameters.AddWithValue("@ConfirmEmail", obj.ConfirmEMail);
                cmd.Parameters.AddWithValue("@UpdatedBy", obj.UpdatedBy);
                cmd.Parameters.AddWithValue("@SystemIP", obj.SystemIP);
                cmd.Parameters.AddWithValue("@TAH_UserID", obj.TAH_UserID);
                cmd.Connection = con;
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }
                int result = cmd.ExecuteNonQuery();

                return result;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Dispose();
                }
            }
            //return dtResult;
        }
        #region GeneratePN
        public DataTable GetPNLAODetails(string ProjectId)
        {
            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "PN_Generated_Get";
                cmd.Parameters.AddWithValue("@ProjectID", ProjectId);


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

        public DataSet GetPNLAODetailsByID(string PNID)
        {
            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Project_Details_By_PNID";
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

        #endregion




        #endregion

        #region AppointmentofDeputyTahsildar
        public DataTable GetProjectByDistID(string did)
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
                cmd.CommandText = "Project_Name_Get_CRR";
                // cmd.Parameters.AddWithValue("@ProjectID", ProjectID);did
                cmd.Parameters.AddWithValue("@did", did);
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
        public DataTable Save_AppointmentDeputyTahsildarDetails(AppointmentDeputyTahsildar_Params obj)
        {
            SqlConnection conn = Connections2.GetConnection();
            DataTable dt_result = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                //@ProjectID varchar(50), @DistrictID varchar(100),@@NameOfTheTahsildar varchar(200),@PresentWorkingDesignation varchar(200),
                //@PhoneNo varchar(100),@ConfirmPhoneNO varchar(100),@Email varchar(50),@ConfirmEmail varchar(50),
                //@CreatedBy varchar(100),@UpdatedBy varchar(100),@UpdatedDate datetime,@IsActive char(10),@SystemIP varchar(100)


                cmd.CommandText = "AppointmentOf_Deputy_Tahsildar_Insert";
                cmd.Parameters.AddWithValue("@ProjectID", obj.ProjectID);
                cmd.Parameters.AddWithValue("@RequisitionNumber", obj.RequisitionNumber);
                cmd.Parameters.AddWithValue("@DistrictID", obj.DistrictID);
                cmd.Parameters.AddWithValue("@NameOfTheDeputyTahsildar", obj.NameofDeputyTahsildar);
                cmd.Parameters.AddWithValue("@PresentWorkingDesignation", obj.PresentWorkDesignation);
                cmd.Parameters.AddWithValue("@PhoneNo", obj.PhoneNo);
                cmd.Parameters.AddWithValue("@ConfirmPhoneNO", obj.ConfirmPhoneNo);
                cmd.Parameters.AddWithValue("@Email", obj.EMail);
                cmd.Parameters.AddWithValue("@ConfirmEmail", obj.ConfirmEMail);
                cmd.Parameters.AddWithValue("@CreatedBy", obj.CreatedBy);
                //cmd.Parameters.AddWithValue("@CreatedDate", obj.CreatedDate);
                //cmd.Parameters.AddWithValue("@UpdatedBy", "");
                //cmd.Parameters.AddWithValue("@UpdatedDate", "");
                cmd.Parameters.AddWithValue("@SystemIP", obj.SystemIP);

                cmd.Connection = conn;
                SqlDataAdapter DA = new SqlDataAdapter(cmd);
                DA.Fill(dt_result);

                return dt_result;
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
        }
        //[AppointmentOf_Deputy_Tahsildar_GET]

        public DataTable GetDeputyTahsildarDetails(string ProjectID, string DistID)
        {
            SqlConnection con = Connections2.GetConnection();
            DataTable dtPdata = new DataTable();
            DataSet dsRefData = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                //cmd.CommandText = "AppointmentOfTahsildar_GET";
                cmd.CommandText = "AppointmentOf_Deputy_Tahsildar_GET";
                //[AppointmentOfTahsildar_GET_New]
                //@ProjectID varchar(50), @DistID in

                //cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                cmd.Parameters.AddWithValue("@DistID", DistID);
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

        public DataTable FetchDeputyTahsildarDetails(string TAHUserID, string AutoId)
        {
            SqlConnection con = Connections2.GetConnection();
            DataTable dtPdata = new DataTable();
            DataSet dsRefData = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "AppointmentOf_Deputy_Tahsildar_GET_Fetch";
                //                @DTAH_UserID varchar(50),
                //@IDK  varchar(50)
                cmd.Parameters.AddWithValue("@DTAH_UserID", TAHUserID);
                cmd.Parameters.AddWithValue("@IDK", AutoId);
                //cmd.Parameters.AddWithValue("@did", did);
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
        public int UpdateDeputyTahsildarDetails(AppointmentDeputyTahsildar_Params obj)
        {

            SqlConnection con = Connections2.GetConnection();
            try
            {
                //@IDK int,@ProjectID varchar(50)  @RequisitionNumber,@DistrictID varchar(100),@NameOfTheTahsildar varchar(200),@PresentWorkingDesignation varchar(200),
                //   @PhoneNo varchar(100),@ConfirmPhoneNO varchar(100),@Email varchar(50),@ConfirmEmail varchar(50)
                //     @IDK int,@NameOfTheDeputyTahsildar varchar(200),@PresentWorkingDesignation varchar(200),@PhoneNo varchar(100),@ConfirmPhoneNO varchar(100),
                //@Email varchar(50),@ConfirmEmail varchar(50),@UpdatedBy varchar(100),
                //@SystemIP varchar(100),@DTAH_UserID varchar(20)
                SqlCommand cmd = con.CreateCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "AppointmentOf_Deputy_Tahsildar_Update";
                cmd.Parameters.AddWithValue("@IDK", obj.ID);
                //cmd.Parameters.AddWithValue("@ProjectID", obj.ProjectID);
                //cmd.Parameters.AddWithValue("@RequisitionNumber", obj.RequisitionNumber);
                //cmd.Parameters.AddWithValue("@DistrictID", obj.DistrictID);
                cmd.Parameters.AddWithValue("@NameOfTheDeputyTahsildar", obj.NameofDeputyTahsildar);
                cmd.Parameters.AddWithValue("@PresentWorkingDesignation", obj.PresentWorkDesignation);
                cmd.Parameters.AddWithValue("@PhoneNo", obj.PhoneNo);
                cmd.Parameters.AddWithValue("@ConfirmPhoneNO", obj.ConfirmPhoneNo);
                cmd.Parameters.AddWithValue("@Email", obj.EMail);
                cmd.Parameters.AddWithValue("@ConfirmEmail", obj.ConfirmEMail);
                cmd.Parameters.AddWithValue("@UpdatedBy", obj.UpdatedBy);
                cmd.Parameters.AddWithValue("@SystemIP", obj.SystemIP);
                cmd.Parameters.AddWithValue("@DTAH_UserID", obj.DTAHUserID);
                cmd.Connection = con;
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }
                int result = cmd.ExecuteNonQuery();

                return result;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Dispose();
                }
            }
            //return dtResult;
        }



        public int DeleteDeputyTahsildarDetails(string TAHUserID, string AutoId)
        {

            SqlConnection con = Connections2.GetConnection();
            try
            {
                //Delete_Appointment_LAO  @ProjectID
                SqlCommand cmd = con.CreateCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                //@DTAH_UserID varchar(20), @IDK int

                cmd.CommandText = "AppointmentOf_Deputy_Tahsildar_Delete1";
                cmd.Parameters.AddWithValue("@DTAH_UserID", TAHUserID);
                cmd.Parameters.AddWithValue("@IDK", AutoId);
                cmd.Connection = con;
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }
                int result = cmd.ExecuteNonQuery();

                return result;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Dispose();
                }
            }
            //return dtResult;
        }
        #endregion


        #region AppointmentofComputerOperator

        public DataTable Save_Appointment_CO(Appointment_CO_Params obj)
        {
            SqlConnection conn = Connections2.GetConnection();
            DataTable dt_result = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                //   @ProjectID  RequisitionNumber  DistrictID  NameoftheComputerOperator  PresentWorkingDesignation  PhoneNo varchar(100),    
                //ConfirmPhoneNO  Email  ConfirmEmail  CreatedBy  SystemIP  

                cmd.CommandText = "Appointment_CO_Insert";
                cmd.Parameters.AddWithValue("@ProjectID", obj.ProjectID);
                cmd.Parameters.AddWithValue("@RequisitionNumber", obj.RequisitionNumber);
                cmd.Parameters.AddWithValue("@DistrictID", obj.DistrictID);
                cmd.Parameters.AddWithValue("@NameoftheComputerOperator", obj.NameoftheComputerOperator);
                cmd.Parameters.AddWithValue("@PresentWorkingDesignation", obj.PresentWorkingDesignation);
                cmd.Parameters.AddWithValue("@PhoneNo", obj.PhoneNo);
                cmd.Parameters.AddWithValue("@ConfirmPhoneNO", obj.ConfirmPhoneNO);
                cmd.Parameters.AddWithValue("@Email", obj.Email);
                cmd.Parameters.AddWithValue("@ConfirmEmail", obj.ConfirmEmail);
                cmd.Parameters.AddWithValue("@CreatedBy", obj.CreatedBy);
                cmd.Parameters.AddWithValue("@SystemIP", obj.SystemIP);

                cmd.Connection = conn;

                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt_result);
                return dt_result;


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
        }
        public DataTable Get_Appointment_CO(string ProjectID, string DistID)
        {
            SqlConnection con = Connections2.GetConnection();
            DataTable dtPdata = new DataTable();
            DataSet dsRefData = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                //                @ProjectID varchar(50),
                //@DistID int
                cmd.CommandText = "Appointment_CO_GET";
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                cmd.Parameters.AddWithValue("@DistID", DistID);//@RequisitionNumber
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

        public DataTable Fetch_CO(string CO_UserID, string AutoId)
        {
            SqlConnection con = Connections2.GetConnection();
            DataTable dtPdata = new DataTable();
            DataSet dsRefData = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                //                @CO_UserID varchar(50),
                //@IDK  varchar(50)
                cmd.CommandText = "Appointment_CO_GET_Fetch";
                cmd.Parameters.AddWithValue("@CO_UserID", CO_UserID);
                cmd.Parameters.AddWithValue("@IDK", AutoId);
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


        public DataSet GetApportionment(string did, string ProjectID, string RequisitionNo, string PIN, string DDID, string AwardNo, string Surveyno, string LandType)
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
                cmd.CommandText = "Get_Apportionment_Values_DDWise";
                cmd.Parameters.AddWithValue("@did", did);
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                cmd.Parameters.AddWithValue("@RequisitionNo", RequisitionNo);
                cmd.Parameters.AddWithValue("@PIN", PIN);
                cmd.Parameters.AddWithValue("@DDID", DDID);

                cmd.Parameters.AddWithValue("@AwardNo", AwardNo);
                cmd.Parameters.AddWithValue("@Land_Parcel_SurveyNo", Surveyno);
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

        public DataSet GetLandtolanddetails(string did, string ProjectID, string RequisitionNo, string PIN, string DDID, string AwardNo, string Surveyno, string LandType)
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
                cmd.CommandText = "Get_FormIX_Details_New";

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

        public DataSet GetbanksFormIX()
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
                cmd.CommandText = "Get_Bank_Name";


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



        public DataSet GetApportionmentFormIX(string did, string ProjectID, string RequisitionNo, string PIN, string DDID, string AwardNo, string Surveyno, string LandType)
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
                cmd.CommandText = "Get_FormIX_Details";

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


        public DataSet GetApportionmentFormIXnew(string did, string ProjectID, string RequisitionNo, string PIN, string DDID, string AwardNo, string Surveyno, string LandType)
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
                cmd.CommandText = "Get_FormIX_Details_New1";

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

        public DataSet GetApportionmentCOL(string did, string ProjectID, string RequisitionNo, string PIN, string DDID, string AwardNo, string Surveyno, string LandType)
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
                cmd.CommandText = "FormIX_Get_Col_N";
                cmd.Parameters.AddWithValue("@did", did);
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                cmd.Parameters.AddWithValue("@RequisitionNo", RequisitionNo);
                cmd.Parameters.AddWithValue("@PIN", PIN);
                cmd.Parameters.AddWithValue("@DDID", DDID);

                cmd.Parameters.AddWithValue("@AwardNo", AwardNo);
                cmd.Parameters.AddWithValue("@Land_Parcel_SurveyNo", Surveyno);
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


        public DataSet GetAwardNo(string did, string ProjectID, string RequisitionNo, string PIN, string DDID, string landtype)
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

        public DataSet GetAwardNoCOL(string did, string ProjectID, string RequisitionNo, string PIN, string DDID, string landtype)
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
        public DataSet GetSurveyNo(string did, string ProjectID, string RequisitionNo, string PIN, string DDID, string Aid, string landtype)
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


        public DataTable submitDataDetails(BeneficiaryDetails model)
        {
            DataTable dt_result = new DataTable();

            using (SqlConnection con = Connections2.GetAPRRPACKAGEConnection())
            using (SqlCommand cmd = new SqlCommand("Insert_BrownData", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = 600;

                cmd.Parameters.AddWithValue("@Did", model.Did);
                cmd.Parameters.AddWithValue("@Mid", model.Mid);
                cmd.Parameters.AddWithValue("@HabitationName", model.HabitationName ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@PDFID", model.PDFNo);
                cmd.Parameters.AddWithValue("@SESID", model.SESNo);
                cmd.Parameters.AddWithValue("@AadharNo", model.AadharNo);
                cmd.Parameters.AddWithValue("@BenificiaryName", model.BeneficiaryName);
                cmd.Parameters.AddWithValue("@FathersName", model.FatherName);
                cmd.Parameters.AddWithValue("@HusbandName", model.HusbandName ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@WifeName", model.WifeName ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Gender", model.Gender);
                cmd.Parameters.AddWithValue("@Alive_Died", model.LiveDead);
                cmd.Parameters.AddWithValue("@Death_Date", model.DateOfDeath ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Relation", model.Relation);
                cmd.Parameters.AddWithValue("@Period_Residence", model.PeriodOfResidence);
                cmd.Parameters.AddWithValue("@Age_Per_SESData", model.AgeAsPerSES);
                cmd.Parameters.AddWithValue("@Details_SchoolRec", model.SchoolRecords);
                cmd.Parameters.AddWithValue("@DOB_SSC_TC", model.DOB ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Age_PN_LAAct", model.AgeAsPerPN);
                cmd.Parameters.AddWithValue("@Marrage_Status", model.Married);
                cmd.Parameters.AddWithValue("@Marriage_Date", model.DateOfMarriage ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Caste", model.Caste);
                cmd.Parameters.AddWithValue("@Sub_Caste", model.SubCaste);
                cmd.Parameters.AddWithValue("@Pres_Residence", model.PresentResidence);
                cmd.Parameters.AddWithValue("@HouseType", model.TatchedHouse);
                cmd.Parameters.AddWithValue("@DoorNo_HouseTax_AssesmentNo", model.DoorNo ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Petty_Kirana_Pan_Shop", model.KiranaShop);
                cmd.Parameters.AddWithValue("@Owned_Cattle", model.CattleOwned);
                cmd.Parameters.AddWithValue("@NoOfCattles", model.CattleShedPettyShopCost);
                cmd.Parameters.AddWithValue("@Cattleshed_exist", model.CattleshedExisting ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Family_AnnualIncome_Head", model.AnnualIncomeFamily ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Former_Type_category", model.MMFarmerCategory);
                cmd.Parameters.AddWithValue("@Member_Registered", model.MemberInRegisteredCoop);
                cmd.Parameters.AddWithValue("@BPL_APL", model.BPLAPL);
                cmd.Parameters.AddWithValue("@RationCardNo", model.RationCardNo);
                cmd.Parameters.AddWithValue("@Name_included_RetionCard", model.RationCardOrNot);
                cmd.Parameters.AddWithValue("@Recorded_others_Rationcard", model.Rationcard ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Other_ReationCardNo", model.OthersRationcard ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Other_Relation", model.Relation);
                cmd.Parameters.AddWithValue("@VoterID", model.VoterIdNo ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Voters_list", model.VoterListDetails ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Occupation", model.Occupation);
                cmd.Parameters.AddWithValue("@Physically_Handicapped", model.PhysicallyHandicapped);
                cmd.Parameters.AddWithValue("@IWIDOW", model.IsWidow);
                cmd.Parameters.AddWithValue("@IDivorced", model.IsDivorced);
                cmd.Parameters.AddWithValue("@BankName", model.NameOfTheBank ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@BranchName", model.BranchName ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@IFSC_Code", model.IFSCCode ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@AccountNo", model.AccountNo ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Bank_account_Operation", model.IsAccountInOperation ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Phy_Remarks", model.BankRemarks);
                cmd.Parameters.AddWithValue("@Provision_Housing_units", model.HousingUnitProvision ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Land_For_Land", model.LandForLand ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Land_SurveyNo", model.LandSurveyNo ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Land_Extent", model.LandExtent ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Offer_Developped_land", model.DevelopedLandOffer ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Choice_Annuity_Employement", model.AnnuityOrEmployment ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Subsistance_Grant_PDF_period_Year", model.SubsistenceDropDown ?? (object)DBNull.Value);

                cmd.Parameters.AddWithValue("@SC_ST_SheduleArea_Amt", model.AmountSCSTScheduled ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@SC_ST_Location_In_OutSide", model.InAndOut ?? (object)DBNull.Value);

                cmd.Parameters.AddWithValue("@Transportation_Cost_PDF", model.TransportationCost ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@CattleShed_PettyShop_Cost", model.CattleShedPettyShopCost ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@One_time_grant_artisan_Small_traders_others", model.OneTimeGrant ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Fishing_Rights_guidelines_Govt", model.FishingRights ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@One_time_Resettlement_allowance", model.OneTimeResettlementAmount ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@StampDuty_Registration_Fee", model.Stamp ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@SC_ST_OutSide_District_Subsistance", model.OnlyForSCST ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Total_RR_Benefits_sanctioned", model.Benefits ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@RR_Monetary_benefits_Status", model.Eligible);
                cmd.Parameters.AddWithValue("@RRO_Remarks", model.Remarks);
                cmd.Parameters.AddWithValue("@CreatedBy", model.CreatedBy ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Finel_Submited", "Y");
                cmd.Parameters.AddWithValue("@Provision_Housing", model.ProvisionFor ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@ColonyName", model.Colonyname ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@PlotNo", model.Plotnbr ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Amount_Receiv_Self_Constr", model.amountreceive ?? (object)DBNull.Value);

                if (model.fileaadhaar == "")
                {
                    cmd.Parameters.AddWithValue("@AADHAR_IMAGE  ", DBNull.Value);

                }
                else
                {
                    cmd.Parameters.AddWithValue("@AADHAR_IMAGE  ", model.fileaadhaar);
                }
                //                
                if (model.filefrontration == "")
                {
                    cmd.Parameters.AddWithValue("@FRONT_RATION_CARD_FILE", DBNull.Value);

                }
                else
                {
                    cmd.Parameters.AddWithValue("@FRONT_RATION_CARD_FILE", model.filefrontration);
                }
                //
                if (model.filebackration == "")
                {
                    cmd.Parameters.AddWithValue("@BACK_RATION_CARD_FILE", DBNull.Value);

                }
                else
                {
                    cmd.Parameters.AddWithValue("@BACK_RATION_CARD_FILE", model.filebackration);
                }
                //
                if (model.filehouse == "")
                {
                    cmd.Parameters.AddWithValue("@HOUSE_FILE", DBNull.Value);

                }
                else
                {
                    cmd.Parameters.AddWithValue("@HOUSE_FILE", model.filehouse);
                }
                //
                if (model.filepettykiranashop == "")
                {
                    cmd.Parameters.AddWithValue("@PETTY_KIRANA_FILE", DBNull.Value);

                }
                else
                {
                    cmd.Parameters.AddWithValue("@PETTY_KIRANA_FILE", model.filepettykiranashop);
                }
                //
                if (model.filecattleshed == "")
                {
                    cmd.Parameters.AddWithValue("@CATTLESHED_FILE", DBNull.Value);

                }
                else
                {
                    cmd.Parameters.AddWithValue("@CATTLESHED_FILE", model.filecattleshed);
                }
                //
                if (model.fileelectricityconsumer == "")
                {
                    cmd.Parameters.AddWithValue("@ELECTRICITY_CONSUMER_NOFILE", DBNull.Value);

                }
                else
                {
                    cmd.Parameters.AddWithValue("@ELECTRICITY_CONSUMER_NOFILE", model.fileelectricityconsumer);
                }
                //
                if (model.filetoilets == "")
                {
                    cmd.Parameters.AddWithValue("@TOILETS_FILE", DBNull.Value);

                }
                else
                {
                    cmd.Parameters.AddWithValue("@TOILETS_FILE", model.filetoilets);
                }
                //
                if (model.filekitchen == "")
                {
                    cmd.Parameters.AddWithValue("@KITCHEN_FILE", DBNull.Value);

                }
                else
                {
                    cmd.Parameters.AddWithValue("@KITCHEN_FILE", model.filekitchen);
                }
                //
                if (model.fileotheassets == "")
                {
                    cmd.Parameters.AddWithValue("@ANYOTHER_ASSETS_FILE", DBNull.Value);

                }
                else
                {
                    cmd.Parameters.AddWithValue("@ANYOTHER_ASSETS_FILE", model.fileotheassets);
                }
                //
                if (model.filehousetaxassessmentnumber1 == "")
                {
                    cmd.Parameters.AddWithValue("@HOUSE_TAX_ASSESSMENT_NOFILE", DBNull.Value);

                }
                else
                {
                    cmd.Parameters.AddWithValue("@HOUSE_TAX_ASSESSMENT_NOFILE", model.filehousetaxassessmentnumber1);
                }
                //
                if (model.filepersonwithdisability == "")
                {
                    cmd.Parameters.AddWithValue("@PERSON_DESIBLITY_FILE", DBNull.Value);

                }
                else
                {
                    cmd.Parameters.AddWithValue("@PERSON_DESIBLITY_FILE", model.filepersonwithdisability);
                }
                //
                if (model.filevoterid == "")
                {
                    cmd.Parameters.AddWithValue("@VOTERID_FILE", DBNull.Value);

                }
                else
                {
                    cmd.Parameters.AddWithValue("@VOTERID_FILE", model.filevoterid);
                }
                //
                if (model.filedrivinglicence == "")
                {
                    cmd.Parameters.AddWithValue("@DRIVINGLICENCE_FILE", DBNull.Value);

                }
                else
                {
                    cmd.Parameters.AddWithValue("@DRIVINGLICENCE_FILE", model.filedrivinglicence);
                }
                //
                if (model.fileschooltc == "")
                {
                    cmd.Parameters.AddWithValue("@SCHOOL_TC_FILE", DBNull.Value);

                }
                else
                {
                    cmd.Parameters.AddWithValue("@SCHOOL_TC_FILE", model.fileschooltc);
                }
                //
                if (model.filemarkslist == "")
                {
                    cmd.Parameters.AddWithValue("@MARKS_LIST_FILE", DBNull.Value);

                }
                else
                {
                    cmd.Parameters.AddWithValue("@MARKS_LIST_FILE", model.filemarkslist);
                }
                //
                if (model.filepancard == "")
                {
                    cmd.Parameters.AddWithValue("@PANCARD_FILE", DBNull.Value);

                }
                else
                {
                    cmd.Parameters.AddWithValue("@PANCARD_FILE", model.filepancard);
                }
                //
                if (model.filepassport == "")
                {
                    cmd.Parameters.AddWithValue("@PASSPORT_FILE", DBNull.Value);

                }
                else
                {
                    cmd.Parameters.AddWithValue("@PASSPORT_FILE", model.filepassport);
                }
                //
                if (model.fileotherstudycertificate == "")
                {
                    cmd.Parameters.AddWithValue("@OTHER_STUDY_CERTIFICATE_FILE", DBNull.Value);

                }
                else
                {
                    cmd.Parameters.AddWithValue("@OTHER_STUDY_CERTIFICATE_FILE", model.fileotherstudycertificate);
                }
                //
                if (model.filemarriagecertificate == "")
                {
                    cmd.Parameters.AddWithValue("@MARRIAGE_CERTIFICATEIMG", DBNull.Value);

                }
                else
                {
                    cmd.Parameters.AddWithValue("@MARRIAGE_CERTIFICATEIMG", model.filemarriagecertificate);
                }
                //
                if (model.filecastecerificate == "")
                {
                    cmd.Parameters.AddWithValue("@CASTE_CERTIFICATE", DBNull.Value);

                }
                else
                {
                    cmd.Parameters.AddWithValue("@CASTE_CERTIFICATE", model.filecastecerificate);
                }
               
                if (model.filebankcerificate == "")
                {
                    cmd.Parameters.AddWithValue("@BANK_CERTIFICATE", DBNull.Value);

                }
                else
                {
                    cmd.Parameters.AddWithValue("@BANK_CERTIFICATE", model.filebankcerificate);
                }
                
                if (model.filedeathcerificate == "")
                {
                    cmd.Parameters.AddWithValue("@DEATH_CERTIFICATE", DBNull.Value);

                }
                else
                {
                    cmd.Parameters.AddWithValue("@DEATH_CERTIFICATE", model.filedeathcerificate);
                }




                try
                {
                    con.Open();
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt_result);
                    }
                }
                catch (SqlException)
                {
                    throw;
                }
                catch (Exception)
                {
                    throw;
                }
            }

            return dt_result;
        }

        public DataTable InsertBeneficiaryDetails(BeneficiaryDetails model)
        {
            DataTable dt_result = new DataTable();

            using (SqlConnection con = Connections2.GetAPRRPACKAGEConnection())
            using (SqlCommand cmd = new SqlCommand("Insert_BrownData", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = 600;

                // cmd.Parameters.AddWithValue("@RowID", (object)model.RowID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Did", model.Did);
                cmd.Parameters.AddWithValue("@Mid", model.Mid);
                cmd.Parameters.AddWithValue("@HabitationName", model.HabitationName);
                cmd.Parameters.AddWithValue("@PDFID", model.PDFNo);
                cmd.Parameters.AddWithValue("@SESID", model.SESNo);
                cmd.Parameters.AddWithValue("@AadharNo", model.AadharNo);
                cmd.Parameters.AddWithValue("@BenificiaryName", model.BeneficiaryName);
                cmd.Parameters.AddWithValue("@FathersName", model.FatherName ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@HusbandName", model.HusbandName ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@WifeName", model.WifeName ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Gender", model.Gender ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Alive_Died", model.LiveDead ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Death_Date", model.DateOfDeath ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Relation", model.Relation ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Period_Residence", model.PeriodOfResidence ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Age_Per_SESData", model.AgeAsPerSES ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Details_SchoolRec", model.SchoolRecords ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@DOB_SSC_TC", model.DOB ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Age_PN_LAAct", model.AgeAsPerPN ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Marrage_Status", model.Married ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Marriage_Date", model.DateOfMarriage ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Caste", model.Caste ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Sub_Caste", model.SubCaste ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Pres_Residence", model.PresentResidence ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@HouseType", model.TatchedHouse ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@DoorNo_HouseTax_AssesmentNo", model.DoorNo ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Petty_Kirana_Pan_Shop", model.KiranaShop ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Owned_Cattle", model.CattleOwned ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@NoOfCattles", model.CattleShedPettyShopCost ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Cattleshed_exist", model.CattleshedExisting ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Family_AnnualIncome_Head", model.AnnualIncomeFamily ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Former_Type_category", model.MMFarmerCategory ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Member_Registered", model.MemberInRegisteredCoop ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@BPL_APL", model.BPLAPL ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@RationCardNo", model.RationCardNo ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Name_included_RetionCard", model.RationCardOrNot ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Recorded_others_Rationcard", model.Rationcard ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Other_ReationCardNo", model.OthersRationcard ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Other_Relation", model.Relation ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@VoterID", model.VoterIdNo ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Voters_list", model.VoterListDetails ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Occupation", model.Occupation ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Physically_Handicapped", model.PhysicallyHandicapped ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@IWIDOW", model.IsWidow ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@IDivorced", model.IsDivorced ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@BankName", model.NameOfTheBank ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@BranchName", model.BranchName ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@IFSC_Code", model.IFSCCode ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@AccountNo", model.AccountNo ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Bank_account_Operation", model.IsAccountInOperation ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Phy_Remarks", model.BankRemarks ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Provision_Housing_units", model.HousingUnitProvision ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Land_For_Land", model.LandForLand ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Land_SurveyNo", model.LandSurveyNo ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Land_Extent", model.LandExtent ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Offer_Developped_land", model.DevelopedLandOffer ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Choice_Annuity_Employement", model.AnnuityOrEmployment ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Subsistance_Grant_PDF_period_Year", model.SubsistenceDropDown ?? (object)DBNull.Value);

                cmd.Parameters.AddWithValue("@SC_ST_SheduleArea_Amt", model.AmountSCSTScheduled ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@SC_ST_Location_In_OutSide", model.InAndOut ?? (object)DBNull.Value);


                cmd.Parameters.AddWithValue("@Transportation_Cost_PDF", model.TransportationCost ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@CattleShed_PettyShop_Cost", model.CattleShedPettyShopCost ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@One_time_grant_artisan_Small_traders_others", model.OneTimeGrant ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Fishing_Rights_guidelines_Govt", model.FishingRights ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@One_time_Resettlement_allowance", model.OneTimeResettlementAmount ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@StampDuty_Registration_Fee", model.Stamp ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@SC_ST_OutSide_District_Subsistance", model.OnlyForSCST ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Total_RR_Benefits_sanctioned", model.Benefits ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@RR_Monetary_benefits_Status", model.Eligible ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@RRO_Remarks", model.Remarks ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@CreatedBy", model.CreatedBy ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Finel_Submited", model.Final_Submited ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Provision_Housing", model.ProvisionFor ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@ColonyName", model.Colonyname ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@PlotNo", model.Plotnbr ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Amount_Receiv_Self_Constr", model.amountreceive ?? (object)DBNull.Value);



                if (model.fileaadhaar == "")
                {
                    cmd.Parameters.AddWithValue("@AADHAR_IMAGE  ", DBNull.Value);

                }
                else
                {
                    cmd.Parameters.AddWithValue("@AADHAR_IMAGE  ", model.fileaadhaar);
                }
                //                
                if (model.filefrontration == "")
                {
                    cmd.Parameters.AddWithValue("@FRONT_RATION_CARD_FILE", DBNull.Value);

                }
                else
                {
                    cmd.Parameters.AddWithValue("@FRONT_RATION_CARD_FILE", model.filefrontration);
                }
                //
                if (model.filebackration == "")
                {
                    cmd.Parameters.AddWithValue("@BACK_RATION_CARD_FILE", DBNull.Value);

                }
                else
                {
                    cmd.Parameters.AddWithValue("@BACK_RATION_CARD_FILE", model.filebackration);
                }
                //
                if (model.filehouse == "")
                {
                    cmd.Parameters.AddWithValue("@HOUSE_FILE", DBNull.Value);

                }
                else
                {
                    cmd.Parameters.AddWithValue("@HOUSE_FILE", model.filehouse);
                }
                //
                if (model.filepettykiranashop == "")
                {
                    cmd.Parameters.AddWithValue("@PETTY_KIRANA_FILE", DBNull.Value);

                }
                else
                {
                    cmd.Parameters.AddWithValue("@PETTY_KIRANA_FILE", model.filepettykiranashop);
                }
                //
                if (model.filecattleshed == "")
                {
                    cmd.Parameters.AddWithValue("@CATTLESHED_FILE", DBNull.Value);

                }
                else
                {
                    cmd.Parameters.AddWithValue("@CATTLESHED_FILE", model.filecattleshed);
                }
                //
                if (model.fileelectricityconsumer == "")
                {
                    cmd.Parameters.AddWithValue("@ELECTRICITY_CONSUMER_NOFILE", DBNull.Value);

                }
                else
                {
                    cmd.Parameters.AddWithValue("@ELECTRICITY_CONSUMER_NOFILE", model.fileelectricityconsumer);
                }
                //
                if (model.filetoilets == "")
                {
                    cmd.Parameters.AddWithValue("@TOILETS_FILE", DBNull.Value);

                }
                else
                {
                    cmd.Parameters.AddWithValue("@TOILETS_FILE", model.filetoilets);
                }
                //
                if (model.filekitchen == "")
                {
                    cmd.Parameters.AddWithValue("@KITCHEN_FILE", DBNull.Value);

                }
                else
                {
                    cmd.Parameters.AddWithValue("@KITCHEN_FILE", model.filekitchen);
                }
                //
                if (model.fileotheassets == "")
                {
                    cmd.Parameters.AddWithValue("@ANYOTHER_ASSETS_FILE", DBNull.Value);

                }
                else
                {
                    cmd.Parameters.AddWithValue("@ANYOTHER_ASSETS_FILE", model.fileotheassets);
                }
                //
                if (model.filehousetaxassessmentnumber1 == "")
                {
                    cmd.Parameters.AddWithValue("@HOUSE_TAX_ASSESSMENT_NOFILE", DBNull.Value);

                }
                else
                {
                    cmd.Parameters.AddWithValue("@HOUSE_TAX_ASSESSMENT_NOFILE", model.filehousetaxassessmentnumber1);
                }
                //
                if (model.filepersonwithdisability == "")
                {
                    cmd.Parameters.AddWithValue("@PERSON_DESIBLITY_FILE", DBNull.Value);

                }
                else
                {
                    cmd.Parameters.AddWithValue("@PERSON_DESIBLITY_FILE", model.filepersonwithdisability);
                }
                //
                if (model.filevoterid == "")
                {
                    cmd.Parameters.AddWithValue("@VOTERID_FILE", DBNull.Value);

                }
                else
                {
                    cmd.Parameters.AddWithValue("@VOTERID_FILE", model.filevoterid);
                }
                //
                if (model.filedrivinglicence == "")
                {
                    cmd.Parameters.AddWithValue("@DRIVINGLICENCE_FILE", DBNull.Value);

                }
                else
                {
                    cmd.Parameters.AddWithValue("@DRIVINGLICENCE_FILE", model.filedrivinglicence);
                }
                //
                if (model.fileschooltc == "")
                {
                    cmd.Parameters.AddWithValue("@SCHOOL_TC_FILE", DBNull.Value);

                }
                else
                {
                    cmd.Parameters.AddWithValue("@SCHOOL_TC_FILE", model.fileschooltc);
                }
                //
                if (model.filemarkslist == "")
                {
                    cmd.Parameters.AddWithValue("@MARKS_LIST_FILE", DBNull.Value);

                }
                else
                {
                    cmd.Parameters.AddWithValue("@MARKS_LIST_FILE", model.filemarkslist);
                }
                //
                if (model.filepancard == "")
                {
                    cmd.Parameters.AddWithValue("@PANCARD_FILE", DBNull.Value);

                }
                else
                {
                    cmd.Parameters.AddWithValue("@PANCARD_FILE", model.filepancard);
                }
                //
                if (model.filepassport == "")
                {
                    cmd.Parameters.AddWithValue("@PASSPORT_FILE", DBNull.Value);

                }
                else
                {
                    cmd.Parameters.AddWithValue("@PASSPORT_FILE", model.filepassport);
                }
                //
                if (model.fileotherstudycertificate == "")
                {
                    cmd.Parameters.AddWithValue("@OTHER_STUDY_CERTIFICATE_FILE", DBNull.Value);

                }
                else
                {
                    cmd.Parameters.AddWithValue("@OTHER_STUDY_CERTIFICATE_FILE", model.fileotherstudycertificate);
                }
                //
                if (model.filemarriagecertificate == "")
                {
                    cmd.Parameters.AddWithValue("@MARRIAGE_CERTIFICATEIMG", DBNull.Value);

                }
                else
                {
                    cmd.Parameters.AddWithValue("@MARRIAGE_CERTIFICATEIMG", model.filemarriagecertificate);
                }
                //
                if (model.filecastecerificate == "")
                {
                    cmd.Parameters.AddWithValue("@CASTE_CERTIFICATE", DBNull.Value);

                }
                else
                {
                    cmd.Parameters.AddWithValue("@CASTE_CERTIFICATE", model.filecastecerificate);
                }

                if (model.filebankcerificate == "")
                {
                    cmd.Parameters.AddWithValue("@BANK_CERTIFICATE", DBNull.Value);

                }
                else
                {
                    cmd.Parameters.AddWithValue("@BANK_CERTIFICATE", model.filebankcerificate);
                }

                if (model.filedeathcerificate == "")
                {
                    cmd.Parameters.AddWithValue("@DEATH_CERTIFICATE", DBNull.Value);

                }
                else
                {
                    cmd.Parameters.AddWithValue("@DEATH_CERTIFICATE", model.filedeathcerificate);
                }
                try
                {
                    con.Open();
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt_result);
                    }
                }
                catch (SqlException)
                {
                    throw;
                }
                catch (Exception)
                {
                    throw;
                }
            }

            return dt_result;
        }

        #region Harish(5:20pm 4 jun 2025)
        public DataTable Update_BrownData_PA(BeneficiaryDetails model, int rowid)
        {
            DataTable dt_result = new DataTable();

            using (SqlConnection con = Connections2.GetAPRRPACKAGEConnection())
            using (SqlCommand cmd = new SqlCommand("update_BrownData_PA", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = 600;
                cmd.Parameters.AddWithValue("@RowID", rowid);

                cmd.Parameters.AddWithValue("@Did", model.Did);
                cmd.Parameters.AddWithValue("@Mid", model.Mid);
                cmd.Parameters.AddWithValue("@HabitationName", model.HabitationName ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@PDFID", model.PDFNo);
                cmd.Parameters.AddWithValue("@SESID", model.SESNo);
                cmd.Parameters.AddWithValue("@AadharNo", model.AadharNo);
                cmd.Parameters.AddWithValue("@BenificiaryName", model.BeneficiaryName);
                cmd.Parameters.AddWithValue("@FathersName", model.FatherName);
                cmd.Parameters.AddWithValue("@HusbandName", model.HusbandName ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@WifeName", model.WifeName ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Gender", model.Gender);
                cmd.Parameters.AddWithValue("@Alive_Died", model.LiveDead);
                cmd.Parameters.AddWithValue("@Death_Date", model.DateOfDeath ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Relation", model.Relation);
                cmd.Parameters.AddWithValue("@Period_Residence", model.PeriodOfResidence);
                cmd.Parameters.AddWithValue("@Age_Per_SESData", model.AgeAsPerSES);
                cmd.Parameters.AddWithValue("@Details_SchoolRec", model.SchoolRecords);
                cmd.Parameters.AddWithValue("@Age_PN_LAAct", model.AgeAsPerPN);
                cmd.Parameters.AddWithValue("@Marrage_Status", model.Married);
                cmd.Parameters.AddWithValue("@Marriage_Date", model.DateOfMarriage ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Caste", model.Caste);
                cmd.Parameters.AddWithValue("@Sub_Caste", model.SubCaste);
                cmd.Parameters.AddWithValue("@Pres_Residence", model.PresentResidence);
                cmd.Parameters.AddWithValue("@HouseType", model.TatchedHouse);
                cmd.Parameters.AddWithValue("@DoorNo_HouseTax_AssesmentNo", model.DoorNo ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Petty_Kirana_Pan_Shop", model.KiranaShop);
                cmd.Parameters.AddWithValue("@Owned_Cattle", model.CattleOwned);
                cmd.Parameters.AddWithValue("@NoOfCattles", model.CattleShedPettyShopCost);
                cmd.Parameters.AddWithValue("@Cattleshed_exist", model.CattleshedExisting ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Family_AnnualIncome_Head", model.AnnualIncomeFamily ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Former_Type_category", model.MMFarmerCategory);
                cmd.Parameters.AddWithValue("@Member_Registered", model.MemberInRegisteredCoop);
                cmd.Parameters.AddWithValue("@BPL_APL", model.BPLAPL);
                cmd.Parameters.AddWithValue("@RationCardNo", model.RationCardNo);
                cmd.Parameters.AddWithValue("@Name_included_RetionCard", model.RationCardOrNot);
                cmd.Parameters.AddWithValue("@Recorded_others_Rationcard", model.Rationcard ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Other_ReationCardNo", model.OthersRationcard ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Other_Relation", model.Relation);
                cmd.Parameters.AddWithValue("@VoterID", model.VoterIdNo ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Voters_list", model.VoterListDetails ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Occupation", model.Occupation);
                cmd.Parameters.AddWithValue("@Physically_Handicapped", model.PhysicallyHandicapped);
                cmd.Parameters.AddWithValue("@IWIDOW", model.IsWidow);
                cmd.Parameters.AddWithValue("@IDivorced", model.IsDivorced);
                cmd.Parameters.AddWithValue("@BankName", model.NameOfTheBank ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@BranchName", model.BranchName ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@IFSC_Code", model.IFSCCode ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@AccountNo", model.AccountNo ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Bank_account_Operation", model.IsAccountInOperation ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Phy_Remarks", model.BankRemarks);
                cmd.Parameters.AddWithValue("@Provision_Housing_units", model.HousingUnitProvision ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Land_For_Land", model.LandForLand ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Land_SurveyNo", model.LandSurveyNo ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Land_Extent", model.LandExtent ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Offer_Developped_land", model.DevelopedLandOffer ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Choice_Annuity_Employement", model.AnnuityOrEmployment ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Subsistance_Grant_PDF_period_Year", model.SubsistenceDropDown ?? (object)DBNull.Value);

                cmd.Parameters.AddWithValue("@SC_ST_SheduleArea_Amt", model.AmountSCSTScheduled ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@SC_ST_Location_In_OutSide", model.InAndOut ?? (object)DBNull.Value);

                cmd.Parameters.AddWithValue("@Transportation_Cost_PDF", model.TransportationCost ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@CattleShed_PettyShop_Cost", model.CattleShedPettyShopCost ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@One_time_grant_artisan_Small_traders_others", model.OneTimeGrant ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Fishing_Rights_guidelines_Govt", model.FishingRights ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@One_time_Resettlement_allowance", model.OneTimeResettlementAmount ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@StampDuty_Registration_Fee", model.Stamp ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@SC_ST_OutSide_District_Subsistance", model.OnlyForSCST ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Total_RR_Benefits_sanctioned", model.Benefits ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@RR_Monetary_benefits_Status", model.Eligible);
                cmd.Parameters.AddWithValue("@RRO_Remarks", model.Remarks);
                cmd.Parameters.AddWithValue("@CreatedBy", model.CreatedBy ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Finel_Submited", "Y");
                cmd.Parameters.AddWithValue("@Provision_Housing", model.ProvisionFor ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@ColonyName", model.Colonyname ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@PlotNo", model.Plotnbr ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Amount_Receiv_Self_Constr", model.amountreceive ?? (object)DBNull.Value);

                if (model.fileaadhaar == "")
                {
                    cmd.Parameters.AddWithValue("@AADHAR_IMAGE  ", DBNull.Value);

                }
                else
                {
                    cmd.Parameters.AddWithValue("@AADHAR_IMAGE  ", model.fileaadhaar);
                }
                //                
                if (model.filefrontration == "")
                {
                    cmd.Parameters.AddWithValue("@FRONT_RATION_CARD_FILE", DBNull.Value);

                }
                else
                {
                    cmd.Parameters.AddWithValue("@FRONT_RATION_CARD_FILE", model.filefrontration);
                }
                //
                if (model.filebackration == "")
                {
                    cmd.Parameters.AddWithValue("@BACK_RATION_CARD_FILE", DBNull.Value);

                }
                else
                {
                    cmd.Parameters.AddWithValue("@BACK_RATION_CARD_FILE", model.filebackration);
                }
                //
                if (model.filehouse == "")
                {
                    cmd.Parameters.AddWithValue("@HOUSE_FILE", DBNull.Value);

                }
                else
                {
                    cmd.Parameters.AddWithValue("@HOUSE_FILE", model.filehouse);
                }
                //
                if (model.filepettykiranashop == "")
                {
                    cmd.Parameters.AddWithValue("@PETTY_KIRANA_FILE", DBNull.Value);

                }
                else
                {
                    cmd.Parameters.AddWithValue("@PETTY_KIRANA_FILE", model.filepettykiranashop);
                }
                //
                if (model.filecattleshed == "")
                {
                    cmd.Parameters.AddWithValue("@CATTLESHED_FILE", DBNull.Value);

                }
                else
                {
                    cmd.Parameters.AddWithValue("@CATTLESHED_FILE", model.filecattleshed);
                }
                //
                if (model.fileelectricityconsumer == "")
                {
                    cmd.Parameters.AddWithValue("@ELECTRICITY_CONSUMER_NOFILE", DBNull.Value);

                }
                else
                {
                    cmd.Parameters.AddWithValue("@ELECTRICITY_CONSUMER_NOFILE", model.fileelectricityconsumer);
                }
                //
                if (model.filetoilets == "")
                {
                    cmd.Parameters.AddWithValue("@TOILETS_FILE", DBNull.Value);

                }
                else
                {
                    cmd.Parameters.AddWithValue("@TOILETS_FILE", model.filetoilets);
                }
                //
                if (model.filekitchen == "")
                {
                    cmd.Parameters.AddWithValue("@KITCHEN_FILE", DBNull.Value);

                }
                else
                {
                    cmd.Parameters.AddWithValue("@KITCHEN_FILE", model.filekitchen);
                }
                //
                if (model.fileotheassets == "")
                {
                    cmd.Parameters.AddWithValue("@ANYOTHER_ASSETS_FILE", DBNull.Value);

                }
                else
                {
                    cmd.Parameters.AddWithValue("@ANYOTHER_ASSETS_FILE", model.fileotheassets);
                }
                //
                if (model.filehousetaxassessmentnumber1 == "")
                {
                    cmd.Parameters.AddWithValue("@HOUSE_TAX_ASSESSMENT_NOFILE", DBNull.Value);

                }
                else
                {
                    cmd.Parameters.AddWithValue("@HOUSE_TAX_ASSESSMENT_NOFILE", model.filehousetaxassessmentnumber1);
                }
                //
                if (model.filepersonwithdisability == "")
                {
                    cmd.Parameters.AddWithValue("@PERSON_DESIBLITY_FILE", DBNull.Value);

                }
                else
                {
                    cmd.Parameters.AddWithValue("@PERSON_DESIBLITY_FILE", model.filepersonwithdisability);
                }
                //
                if (model.filevoterid == "")
                {
                    cmd.Parameters.AddWithValue("@VOTERID_FILE", DBNull.Value);

                }
                else
                {
                    cmd.Parameters.AddWithValue("@VOTERID_FILE", model.filevoterid);
                }
                //
                if (model.filedrivinglicence == "")
                {
                    cmd.Parameters.AddWithValue("@DRIVINGLICENCE_FILE", DBNull.Value);

                }
                else
                {
                    cmd.Parameters.AddWithValue("@DRIVINGLICENCE_FILE", model.filedrivinglicence);
                }
                //
                if (model.fileschooltc == "")
                {
                    cmd.Parameters.AddWithValue("@SCHOOL_TC_FILE", DBNull.Value);

                }
                else
                {
                    cmd.Parameters.AddWithValue("@SCHOOL_TC_FILE", model.fileschooltc);
                }
                //
                if (model.filemarkslist == "")
                {
                    cmd.Parameters.AddWithValue("@MARKS_LIST_FILE", DBNull.Value);

                }
                else
                {
                    cmd.Parameters.AddWithValue("@MARKS_LIST_FILE", model.filemarkslist);
                }
                //
                if (model.filepancard == "")
                {
                    cmd.Parameters.AddWithValue("@PANCARD_FILE", DBNull.Value);

                }
                else
                {
                    cmd.Parameters.AddWithValue("@PANCARD_FILE", model.filepancard);
                }
                //
                if (model.filepassport == "")
                {
                    cmd.Parameters.AddWithValue("@PASSPORT_FILE", DBNull.Value);

                }
                else
                {
                    cmd.Parameters.AddWithValue("@PASSPORT_FILE", model.filepassport);
                }
                //
                if (model.fileotherstudycertificate == "")
                {
                    cmd.Parameters.AddWithValue("@OTHER_STUDY_CERTIFICATE_FILE", DBNull.Value);

                }
                else
                {
                    cmd.Parameters.AddWithValue("@OTHER_STUDY_CERTIFICATE_FILE", model.fileotherstudycertificate);
                }
                //
                if (model.filemarriagecertificate == "")
                {
                    cmd.Parameters.AddWithValue("@MARRIAGE_CERTIFICATEIMG", DBNull.Value);

                }
                else
                {
                    cmd.Parameters.AddWithValue("@MARRIAGE_CERTIFICATEIMG", model.filemarriagecertificate);
                }
                //
                if (model.filecastecerificate == "")
                {
                    cmd.Parameters.AddWithValue("@CASTE_CERTIFICATE", DBNull.Value);

                }
                else
                {
                    cmd.Parameters.AddWithValue("@CASTE_CERTIFICATE", model.filecastecerificate);
                }

                if (model.filebankcerificate == "")
                {
                    cmd.Parameters.AddWithValue("@BANK_CERTIFICATE", DBNull.Value);

                }
                else
                {
                    cmd.Parameters.AddWithValue("@BANK_CERTIFICATE", model.filebankcerificate);
                }

                if (model.filedeathcerificate == "")
                {
                    cmd.Parameters.AddWithValue("@DEATH_CERTIFICATE", DBNull.Value);

                }
                else
                {
                    cmd.Parameters.AddWithValue("@DEATH_CERTIFICATE", model.filedeathcerificate);
                }


                try
                {
                    con.Open();
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt_result);
                    }
                }
                catch (SqlException)
                {
                    throw;
                }
                catch (Exception)
                {
                    throw;
                }
            }

            return dt_result;
        }
        public DataTable PA_FinalSubmited_Details(string HabitationName, string TokenID, string KeyID, string SignedText_PA, string HashCode_PA, string CreatedBy, string PA_Remarks)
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
                cmd.CommandText = "PA_FinelSubmited";
                cmd.Parameters.AddWithValue("@HabitationName", HabitationName);
                if (TokenID == "")
                {
                    cmd.Parameters.AddWithValue("@TokenID_PA", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@TokenID_PA", TokenID);
                }
                if (KeyID == "")
                {
                    cmd.Parameters.AddWithValue("@keyid_PA", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@keyid_PA", KeyID);
                }
                if (SignedText_PA == "")
                {
                    cmd.Parameters.AddWithValue("@signedtext_PA", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@signedtext_PA", SignedText_PA);
                }
                if (HashCode_PA == "")
                {
                    cmd.Parameters.AddWithValue("@hashcode_PA", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@hashcode_PA", HashCode_PA);
                }
                cmd.Parameters.AddWithValue("@createby", CreatedBy);
                cmd.Parameters.AddWithValue("@PA_Finel_Remarks", PA_Remarks);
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
        #endregion
        public DataSet GetSurveyNoCOL(string did, string ProjectID, string RequisitionNo, string PIN, string DDID, string Aid, string landtype)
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
                cmd.CommandText = "Get_Survey_No";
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
        public int Update_CO(Appointment_CO_Params obj)
        {

            SqlConnection con = Connections2.GetConnection();
            try
            {
                SqlCommand cmd = con.CreateCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Appointment_CO_Update";
                //                @IDK int,@NameoftheComputerOperator varchar(200),@PresentWorkingDesignation varchar(200),@PhoneNo varchar(100),@ConfirmPhoneNO varchar(100),
                //@Email varchar(50),@ConfirmEmail varchar(50),@UpdatedBy varchar(100),
                //@SystemIP varchar(100),@CO_UserID varchar(50)
                cmd.Parameters.AddWithValue("@IDK", obj.IDK);
                //cmd.Parameters.AddWithValue("@ProjectID", obj.ProjectID);
                //cmd.Parameters.AddWithValue("@RequisitionNumber", obj.RequisitionNumber);
                //cmd.Parameters.AddWithValue("@DistrictID", obj.DistrictID);
                cmd.Parameters.AddWithValue("@NameoftheComputerOperator", obj.NameoftheComputerOperator);
                cmd.Parameters.AddWithValue("@PresentWorkingDesignation", obj.PresentWorkingDesignation);
                cmd.Parameters.AddWithValue("@PhoneNo", obj.PhoneNo);
                cmd.Parameters.AddWithValue("@ConfirmPhoneNO", obj.ConfirmPhoneNO);
                cmd.Parameters.AddWithValue("@Email", obj.Email);
                cmd.Parameters.AddWithValue("@ConfirmEmail", obj.ConfirmEmail);
                cmd.Parameters.AddWithValue("@UpdatedBy", obj.UpdatedBy);
                cmd.Parameters.AddWithValue("@SystemIP", obj.SystemIP);
                cmd.Parameters.AddWithValue("@CO_UserID", obj.COUserId);
                cmd.Connection = con;
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }
                int result = cmd.ExecuteNonQuery();

                return result;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Dispose();
                }
            }
            //return dtResult;
        }


        public int Update_QRCode6B(string id, byte[] qr, string LandType)
        {
            SqlConnection conn = Connections2.GetConnection();
            DataTable dt_result = new DataTable();
            try
            {

                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;

                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Update_QR_Code_Child_LAO";
                cmd.Parameters.AddWithValue("@IDK", id);
                cmd.Parameters.AddWithValue("@QR_Code", qr);
                cmd.Parameters.AddWithValue("@Type", LandType);
                cmd.Connection = conn;
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }
                int result = cmd.ExecuteNonQuery();
                return result;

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
        }


        public int Update_QR_AwardNotice(string id, byte[] qr, string LandType)
        {
            SqlConnection conn = Connections2.GetConnection();
            DataTable dt_result = new DataTable();
            try
            {

                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;

                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Update_QR_Code_Child_DD";
                cmd.Parameters.AddWithValue("@IDK", id);
                cmd.Parameters.AddWithValue("@QR_Code", qr);
                cmd.Parameters.AddWithValue("@Type", LandType);
                cmd.Connection = conn;
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }
                int result = cmd.ExecuteNonQuery();
                return result;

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
        }

        public int Delete_CO(string COUserID, string IDK)
        {

            SqlConnection con = Connections2.GetConnection();
            try
            {
                //Delete_Appointment_LAO  @ProjectID
                SqlCommand cmd = con.CreateCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Appointment_CO_Delete";
                //@CO_UserID varchar(50), @IDK int
                cmd.Parameters.AddWithValue("@CO_UserID", COUserID);
                cmd.Parameters.AddWithValue("@IDK", IDK);
                cmd.Connection = con;
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }
                int result = cmd.ExecuteNonQuery();

                return result;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Dispose();
                }
            }
            //return dtResult;
        }


        #endregion

        #region Form6B
        //        CREATE proc[dbo].[Get_6b_Survey_No_PN]    
        //(    
        // @DistID int,    
        // @ProjectID varchar(20),    
        // @Req_ID varchar(20),    
        // @PNID varchar(20),@LandType int   

        //)    
        //as    
        //-- exec Get_Survey_No_DD_Agri '21','CRR00094','202301000072','PN202301280105','DD202301280050'  
        public DataTable GetSurveyNo_Form6B(string DistID, string ProjectID, string ReqID, string PNID, string LandType)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_6b_Survey_No_PN";
                cmd.Parameters.AddWithValue("@DistID", DistID);
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                cmd.Parameters.AddWithValue("@Req_ID", ReqID);
                cmd.Parameters.AddWithValue("@PNID", PNID);
                cmd.Parameters.AddWithValue("@LandType", LandType);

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

        #region AwardEnquiryNotice
        //        create proc[dbo].[Get_Award_Enquiry_Survey_No_DD]    
        //(    
        // @DistID int,    
        // @ProjectID varchar(20),    
        // @Req_ID varchar(20),    
        // @PNID varchar(20),@DDID varchar(75),@LandType int
        public DataTable GetSurveyNo_AwardEnquiryNotice(string DistID, string ProjectID, string ReqID, string PNID, string DDID, string LandType)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Award_Enquiry_Survey_No_DD";
                cmd.Parameters.AddWithValue("@DistID", DistID);
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                cmd.Parameters.AddWithValue("@Req_ID", ReqID);
                cmd.Parameters.AddWithValue("@PNID", PNID);
                cmd.Parameters.AddWithValue("@DDID", DDID);
                cmd.Parameters.AddWithValue("@LandType", LandType);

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
        public DataTable Save_AwardEnquiryNotice(AwardEnquiryNoticeParams objnotice)
        {
            SqlConnection conn = Connections2.GetConnection();
            DataTable dt_result = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Insert_Award_Enquiry_Notice";
                //   @ProjectID varchar(50)
                //, @DistrictID varchar(10)
                //, @Requisition_No varchar(50)
                //, @PN_ID varchar(50)
                //, @DD_ID varchar(50)
                //, @Project_Name varchar(200)
                //, @DD_Extent decimal(18, 4)
                //, @DD_Date Datetime
                //, @Enquiry_Date datetime
                //, @Enquiry_Time varchar(50)
                //, @Enquirt_Place varchar(75)
                //, @AwardEnquiryNoticeChild   Type_Award_Enquiry_Notice_Child readonly
                // , @created_by varchar(50) @Enquirt_Place
                //                ,@DeterminationOfMarketValueBy varchar(75)
                //, @Land_Parcel_SurveyNo nvarchar(500)
                //, @LandType int
                cmd.Parameters.AddWithValue("@ProjectID", objnotice.ProjectID);
                cmd.Parameters.AddWithValue("@DistrictID", objnotice.DistrictID);
                cmd.Parameters.AddWithValue("@Requisition_No", objnotice.RequisitionId);
                cmd.Parameters.AddWithValue("@PN_ID", objnotice.PNID);
                cmd.Parameters.AddWithValue("@DD_ID", objnotice.DDID);
                cmd.Parameters.AddWithValue("@Project_Name", objnotice.ProjectName);
                cmd.Parameters.AddWithValue("@DD_Extent", objnotice.DDExtent);
                cmd.Parameters.AddWithValue("@DD_Date", objnotice.DDDate);
                cmd.Parameters.AddWithValue("@Enquiry_Date", objnotice.EnquiryDateofObjection);
                cmd.Parameters.AddWithValue("@Enquiry_Time", objnotice.EnquiryTime);
                cmd.Parameters.AddWithValue("@Enquirt_Place", objnotice.EnquiryPlace);
                //cmd.Parameters.AddWithValue("@AwardEnquiryNoticeChild", objnotice.AwardEnquiryNoticeTable);
                if (objnotice.AwardEnquiryNoticeTable != null && objnotice.AwardEnquiryNoticeTable.Rows.Count > 0)
                {
                    cmd.Parameters.AddWithValue("@AwardEnquiryNoticeChild", objnotice.AwardEnquiryNoticeTable);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@AwardEnquiryNoticeChild", DBNull.Value);
                }
                cmd.Parameters.AddWithValue("@created_by", objnotice.CreatedBy);
                cmd.Parameters.AddWithValue("@DeterminationOfMarketValueBy", objnotice.DeterminationOfMarketValueby); //new columns
                cmd.Parameters.AddWithValue("@Land_Parcel_SurveyNo", objnotice.LandParcelSurveyNo); //new columns
                cmd.Parameters.AddWithValue("@LandType", objnotice.LandParcel); //new columns

                cmd.Connection = conn;
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt_result);
                return dt_result;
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
        }

        public DataSet Get_AwardEnquiryNoticeDetails(string ProjectID, string ReqNo, string PNID, string DDID, string LandType)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                // CREATE procedure[dbo].[Get_Award_Enquiry_Notice]    
                //@ProjectID varchar(50),//@RegNo varchar(75),  //@Pnid varchar(50),         
                //@DDId varchar(50) ,@LandType int
                cmd.CommandText = "Get_Award_Enquiry_Notice";  //(@did varchar(5),    // @UserID varchar(50)
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID.Trim());
                cmd.Parameters.AddWithValue("@RegNo", ReqNo.Trim());
                cmd.Parameters.AddWithValue("@Pnid", PNID.Trim());
                cmd.Parameters.AddWithValue("@DDId", DDID.Trim());
                cmd.Parameters.AddWithValue("@LandType", LandType.Trim());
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

        #region PossessionDetails
        public DataTable Save_PossessionHandedDetails(PossessionHandedParams objPossession)
        {
            SqlConnection conn = Connections2.GetConnection();
            DataTable dt_result = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Insert_Possession_Handed";
                //  @PossessionHanded as Type_Possession_Handed_Update readonly
                //, @ProjectID varchar(50),@Registration_ID varchar(50), @PIN varchar(50), @DDID varchar(50), @AwardNo varchar(50)
                if (objPossession.PossessionHandedOverTable != null && objPossession.PossessionHandedOverTable.Rows.Count > 0)
                {
                    cmd.Parameters.AddWithValue("@PossessionHanded", objPossession.PossessionHandedOverTable);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@PossessionHanded", DBNull.Value);
                }
                cmd.Parameters.AddWithValue("@ProjectID", objPossession.ProjectID);
                cmd.Parameters.AddWithValue("@Registration_ID", objPossession.RequisitionId);
                cmd.Parameters.AddWithValue("@PIN", objPossession.PNID);
                cmd.Parameters.AddWithValue("@DDID", objPossession.DDID);
                cmd.Parameters.AddWithValue("@AwardNo", objPossession.AwardNo);


                cmd.Connection = conn;
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt_result);
                return dt_result;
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
        }

        public DataTable GetAwardNo_PossessionHandedOver(string did, string ProjectID, string RequisitionNo, string PIN, string DDID, string landtype)
        {
            SqlConnection con = Connections2.GetConnection();
            DataTable dtPdata = new DataTable();
            DataTable dsRefData = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                //                @CO_UserID varchar(50),
                //@IDK  varchar(50)
                cmd.CommandText = "Get_Award_No_Pocession_HandOver";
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
        public DataTable Get_PossessionHandedDetails(int LandType, string ProjectID, string ReqNo, string PNID, string DDID, string AwardNo)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Details_Possession_Handed";
                // @LandType int, @ProjectID varchar(50),@Registration_ID varchar(50), @PIN varchar(50), @DDID varchar(50), @AwardNo varchar(50)
                cmd.Parameters.AddWithValue("@LandType", LandType);
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID.Trim());
                cmd.Parameters.AddWithValue("@Registration_ID", ReqNo.Trim());
                cmd.Parameters.AddWithValue("@PIN", PNID.Trim());
                cmd.Parameters.AddWithValue("@DDID", DDID.Trim());
                cmd.Parameters.AddWithValue("@AwardNo", AwardNo.Trim());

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

        #region FinalParams
        public DataTable GetFinalMVValuation(Valuationparams objparams)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Determinaion_MV_Valuation";
                cmd.Parameters.AddWithValue("@did", objparams.DistrictID);
                cmd.Parameters.AddWithValue("@ProjectID", objparams.ProjectID);
                cmd.Parameters.AddWithValue("@RequisitionNo", objparams.RequisitionNo);
                cmd.Parameters.AddWithValue("@PIN", objparams.PNID);
                cmd.Parameters.AddWithValue("@DDID", objparams.DDID);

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
        #endregion

        #region R_RPackage
        public DataSet BindSESSurveyReportDataforPS(string UserID, string clusterid)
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
                cmd.CommandText = "Get_PanchayathWiseData_V3";

                cmd.Parameters.AddWithValue("@UserID", UserID);
                cmd.Parameters.AddWithValue("@clusterID", clusterid);

                //if (status == "")
                //{
                //    cmd.Parameters.AddWithValue("@StatusID", DBNull.Value);
                //}
                //else
                //{
                //    cmd.Parameters.AddWithValue("@StatusID", status);
                //}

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

        public DataTable Get_PS_ProjectNames(string userID)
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
                cmd.CommandText = "Get_PS_ProjectNames";
                cmd.Parameters.AddWithValue("@LoginID", userID);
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
        public DataTable Get_PS_PN_Details(string RegistrationID, string VillageID)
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
                cmd.CommandText = "Get_PS_PN_Details";
                cmd.Parameters.AddWithValue("@Registration_ID", RegistrationID);
                cmd.Parameters.AddWithValue("@VillageID", VillageID);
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
        public DataSet BindSESSurveyReportDataforMRO(string UserID, string Flag)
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
                cmd.CommandText = "Get_PanchayathWiseData_MRO";
                cmd.Parameters.AddWithValue("@UserID", UserID);/* @Flag*/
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

        public DataSet BindSESSurveyReportDataforMRO_V3(string UserID, string Flag, string HabitationID)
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
                cmd.CommandText = "Get_PanchayathWiseData_MRO";
                cmd.Parameters.AddWithValue("@UserID", UserID);/* @Flag*/
                cmd.Parameters.AddWithValue("@Flag", Flag);
                cmd.Parameters.AddWithValue("@HabitationID", HabitationID);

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
        public DataSet BindSESSurveyReportDataforRRO(string HabitationId, string Flag)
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
                cmd.CommandText = "Get_PdfFamilyforRROfficer";
                cmd.Parameters.AddWithValue("@HabitationID", HabitationId);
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
        #endregion
        public DataSet BindSESSurveyReportDataforJSTable(string UserID)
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
                cmd.CommandText = "Get_PdfFamilyforRROfficer";
                cmd.Parameters.AddWithValue("@UserID", UserID);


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

        public int Update_UserDetails(string userid, string password)
        {
            int status = 0;
            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "UPDATE_PASSWORD_BY_USERID"; 
                cmd.Parameters.AddWithValue("@P_User_ID", userid);
                cmd.Parameters.AddWithValue("@P_Password", password);


                //cmd.Connection = con;
                //if (con.State == ConnectionState.Closed)
                //{
                //    con.Open();
                //}
                //SqlDataAdapter da = new SqlDataAdapter(cmd);
                //da.Fill(dthistory);
                //return dthistory;
                cmd.Connection = con;
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }
                status = cmd.ExecuteNonQuery();

            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }
            return status;
        }


        #region RROfficer Flow
        public DataTable GetProjectIDRR(string userid)//modified on 11/04/2024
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
                cmd.CommandText = "Project_Name_Get_CRR_RRpack";
                // cmd.Parameters.AddWithValue("@ProjectID", ProjectID);did
                cmd.Parameters.AddWithValue("@userID", userid);
                //if (did == "")
                //{
                //    cmd.Parameters.AddWithValue("@did", DBNull.Value);
                //}
                //else
                //{
                //    cmd.Parameters.AddWithValue("@did", did);
                //}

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



        public DataTable Get_Requisiton_RequestsRR(string ProjectID)
        {
            //string connstring = Connections.connectionstring;
            //SqlConnection con = new SqlConnection(Connections.connectionstring);
            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Requisiton_Requests";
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

        public DataSet GET_PNNO_RR(string regid)
        {
            SqlConnection con = Connections2.GetConnection();
            DataSet dtDisputedTypes = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "COL_DD_Draft_PN_Get";
                cmd.Parameters.AddWithValue("@Req_Number", regid);

                cmd.Connection = con;
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dtDisputedTypes);
                return dtDisputedTypes;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }

        public DataSet GetSchemeRR(string pid, string appid, string PNID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_DRAFT_SCHEME_PA_Details";
                cmd.Parameters.AddWithValue("@ProjectID", pid);
                cmd.Parameters.AddWithValue("@ReqID", appid);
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

        public DataTable GetProjectIDPR(string userid)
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
                cmd.CommandText = "Get_Projects_DRAFT_SCHEME_PA";
                cmd.Parameters.AddWithValue("@PA_UserID", userid);
                //if (did == "")
                //{
                //    cmd.Parameters.AddWithValue("@did", DBNull.Value);
                //}
                //else
                //{
                //    cmd.Parameters.AddWithValue("@did", did);
                //}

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
        public DataTable Get_Requisiton_RequestsPR(string ProjectID, string userid)
        {
            //string connstring = Connections.connectionstring;
            //SqlConnection con = new SqlConnection(Connections.connectionstring);
            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Requistions_DRAFT_SCHEME_PA";
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                cmd.Parameters.AddWithValue("@PA_UserID", userid);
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

        public DataSet GET_PNNO_PR(string regid, string pid, string userid)
        {
            SqlConnection con = Connections2.GetConnection();
            DataSet dtDisputedTypes = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_PN_DRAFT_SCHEME_PA";
                cmd.Parameters.AddWithValue("@ReqID", regid);
                cmd.Parameters.AddWithValue("@ProjectID", pid);
                cmd.Parameters.AddWithValue("@PA_UserID", userid);
                cmd.Connection = con;
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dtDisputedTypes);
                return dtDisputedTypes;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }
        public DataSet GetSchemePR(string pid, string appid, string PNID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_DRAFT_SCHEME_PA_Details";
                cmd.Parameters.AddWithValue("@ProjectID", pid);
                cmd.Parameters.AddWithValue("@ReqID", appid);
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

        public bool UpdateSchemePR(SchemaDocs sd)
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
                objCmd = new SqlCommand("Update_DRAFT_SCHEME_PA", con);
                objCmd.CommandType = CommandType.StoredProcedure;
                objCmd.Parameters.AddWithValue("@StatusID", sd.Status);
                objCmd.Parameters.AddWithValue("@Remarks", sd.Remarks);
                objCmd.Parameters.AddWithValue("@ProjectID", sd.ProjectID);
                objCmd.Parameters.AddWithValue("@ReqID", sd.RequisitionNo);
                objCmd.Parameters.AddWithValue("@PNID", sd.PNID);
                objCmd.Parameters.AddWithValue("@Create_By", sd.Created_by);
                objCmd.Parameters.AddWithValue("@Draft_RR_Scheme_Path", sd.DraftRR_Scheme);
                objCmd.Parameters.AddWithValue("@Gramasabha_Resolution_Path", sd.Gramsabharesolution);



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

        public DataTable GetProjectIDCOL(string did)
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
                cmd.CommandText = "Get_Projects_DRAFT_SCHEME_COL";
                // cmd.Parameters.AddWithValue("@ProjectID", ProjectID);did
                //if (did == "")
                //{
                //    cmd.Parameters.AddWithValue("@did", DBNull.Value);
                //}
                //else
                //{
                //    cmd.Parameters.AddWithValue("@did", did);
                //}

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
        public DataTable Get_Requisiton_RequestsCOL(string ProjectID)
        {
            //string connstring = Connections.connectionstring;
            //SqlConnection con = new SqlConnection(Connections.connectionstring);
            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Requistions_DRAFT_SCHEME_COL";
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

        public DataSet GET_PNNO_COL(string regid, string pid)
        {
            SqlConnection con = Connections2.GetConnection();
            DataSet dtDisputedTypes = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_PN_DRAFT_SCHEME_COL";
                cmd.Parameters.AddWithValue("@ReqID", regid);
                cmd.Parameters.AddWithValue("@ProjectID", pid);
                cmd.Connection = con;
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dtDisputedTypes);
                return dtDisputedTypes;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }
        public DataSet GetSchemeCOL(string pid, string appid, string PNID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_DRAFT_SCHEME_PA_Details";
                cmd.Parameters.AddWithValue("@ProjectID", pid);
                cmd.Parameters.AddWithValue("@ReqID", appid);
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

        public bool UpdateSchemeCOL(SchemaDocs sd)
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
                objCmd = new SqlCommand("Update_DRAFT_SCHEME_COL", con);
                objCmd.CommandType = CommandType.StoredProcedure;
                objCmd.Parameters.AddWithValue("@StatusID", sd.Status);
                objCmd.Parameters.AddWithValue("@Remarks", sd.Remarks);
                objCmd.Parameters.AddWithValue("@ProjectID", sd.ProjectID);
                objCmd.Parameters.AddWithValue("@ReqID", sd.RequisitionNo);
                objCmd.Parameters.AddWithValue("@PNID", sd.PNID);
                objCmd.Parameters.AddWithValue("@Create_By", sd.Created_by);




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

        public DataTable GetProjectIDCRR(string did)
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
                cmd.CommandText = "Get_Projects_DRAFT_SCHEME_COMM";
                // cmd.Parameters.AddWithValue("@ProjectID", ProjectID);did
                //if (did == "")
                //{
                //    cmd.Parameters.AddWithValue("@did", DBNull.Value);
                //}
                //else
                //{
                //    cmd.Parameters.AddWithValue("@did", did);
                //}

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
        public DataTable Get_Requisiton_RequestsCRR(string ProjectID)
        {
            //string connstring = Connections.connectionstring;
            //SqlConnection con = new SqlConnection(Connections.connectionstring);
            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Requistions_DRAFT_SCHEME_COMM";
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

        public DataSet GET_PNNO_CRR(string regid, string pid)
        {
            SqlConnection con = Connections2.GetConnection();
            DataSet dtDisputedTypes = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_PN_DRAFT_SCHEME_COMM";
                cmd.Parameters.AddWithValue("@ReqID", regid);
                cmd.Parameters.AddWithValue("@ProjectID", pid);
                cmd.Connection = con;
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dtDisputedTypes);
                return dtDisputedTypes;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }
        public DataSet GetSchemeCRR(string pid, string appid, string PNID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_DRAFT_SCHEME_PA_Details";
                cmd.Parameters.AddWithValue("@ProjectID", pid);
                cmd.Parameters.AddWithValue("@ReqID", appid);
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

        public bool UpdateSchemeCRR(SchemaDocs sd)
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
                objCmd = new SqlCommand("Update_DRAFT_SCHEME_COMM", con);
                objCmd.CommandType = CommandType.StoredProcedure;
                objCmd.Parameters.AddWithValue("@StatusID", sd.Status);
                objCmd.Parameters.AddWithValue("@Remarks", sd.Remarks);
                objCmd.Parameters.AddWithValue("@ProjectID", sd.ProjectID);
                objCmd.Parameters.AddWithValue("@ReqID", sd.RequisitionNo);
                objCmd.Parameters.AddWithValue("@PNID", sd.PNID);
                objCmd.Parameters.AddWithValue("@Create_By", sd.Created_by);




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

        public DataTable GetProjectIDJD(string did)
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
                cmd.CommandText = "Get_Projects_DRAFT_SCHEME_JD";
                cmd.Parameters.AddWithValue("@UserID", did);
                // cmd.Parameters.AddWithValue("@ProjectID", ProjectID);did
                //if (did == "")
                //{
                //    cmd.Parameters.AddWithValue("@did", DBNull.Value);
                //}
                //else
                //{
                //    cmd.Parameters.AddWithValue("@did", did);
                //}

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
        public DataTable Get_Requisiton_RequestsJD(string ProjectID)
        {
            //string connstring = Connections.connectionstring;
            //SqlConnection con = new SqlConnection(Connections.connectionstring);
            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Requistions_DRAFT_SCHEME_JD";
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

        public DataSet GET_PNNO_JD(string regid, string pid)
        {
            SqlConnection con = Connections2.GetConnection();
            DataSet dtDisputedTypes = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_PN_DRAFT_SCHEME_JD";
                cmd.Parameters.AddWithValue("@ReqID", regid);
                cmd.Parameters.AddWithValue("@ProjectID", pid);
                cmd.Connection = con;
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dtDisputedTypes);
                return dtDisputedTypes;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }
        public DataSet GetSchemeJD(string pid, string appid, string PNID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_DRAFT_SCHEME_PA_Details";
                cmd.Parameters.AddWithValue("@ProjectID", pid);
                cmd.Parameters.AddWithValue("@ReqID", appid);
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

        public bool UpdateSchemeJD(SchemaDocs sd)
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
                objCmd = new SqlCommand("Update_DRAFT_SCHEME_JD", con);
                objCmd.CommandType = CommandType.StoredProcedure;
                objCmd.Parameters.AddWithValue("@StatusID", sd.Status);
                objCmd.Parameters.AddWithValue("@Remarks", sd.Remarks);
                objCmd.Parameters.AddWithValue("@ProjectID", sd.ProjectID);
                objCmd.Parameters.AddWithValue("@ReqID", sd.RequisitionNo);
                objCmd.Parameters.AddWithValue("@PNID", sd.PNID);
                objCmd.Parameters.AddWithValue("@Create_By", sd.Created_by);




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

        public DataTable GetProjectIDSUPT(string did)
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
                cmd.CommandText = "Get_Projects_DRAFT_SCHEME_SUPT";
                // cmd.Parameters.AddWithValue("@ProjectID", ProjectID);did
                //if (did == "")
                //{
                //    cmd.Parameters.AddWithValue("@did", DBNull.Value);
                //}
                //else
                //{
                //    cmd.Parameters.AddWithValue("@did", did);
                //}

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
        public DataTable Get_Requisiton_RequestsSUPT(string ProjectID)
        {
            //string connstring = Connections.connectionstring;
            //SqlConnection con = new SqlConnection(Connections.connectionstring);
            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Requistions_DRAFT_SCHEME_SUPT";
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

        public DataSet GET_PNNO_SUPT(string regid, string pid)
        {
            SqlConnection con = Connections2.GetConnection();
            DataSet dtDisputedTypes = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_PN_DRAFT_SCHEME_SUPT";
                cmd.Parameters.AddWithValue("@ReqID", regid);
                cmd.Parameters.AddWithValue("@ProjectID", pid);
                cmd.Connection = con;
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dtDisputedTypes);
                return dtDisputedTypes;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }
        public DataSet GetSchemeSUPT(string pid, string appid, string PNID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_DRAFT_SCHEME_PA_Details";
                cmd.Parameters.AddWithValue("@ProjectID", pid);
                cmd.Parameters.AddWithValue("@ReqID", appid);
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

        public bool UpdateSchemeSUPT(SchemaDocs sd)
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
                objCmd = new SqlCommand("Update_DRAFT_SCHEME_SUPT", con);
                objCmd.CommandType = CommandType.StoredProcedure;
                objCmd.Parameters.AddWithValue("@StatusID", sd.Status);
                objCmd.Parameters.AddWithValue("@Remarks", sd.Remarks);
                objCmd.Parameters.AddWithValue("@ProjectID", sd.ProjectID);
                objCmd.Parameters.AddWithValue("@ReqID", sd.RequisitionNo);
                objCmd.Parameters.AddWithValue("@PNID", sd.PNID);
                objCmd.Parameters.AddWithValue("@Create_By", sd.Created_by);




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

        public DataSet GetRemarks(string pid, string appid, string PNID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Remarks_RRO_PA_COL_COMM";
                cmd.Parameters.AddWithValue("@ProjectID", pid);
                cmd.Parameters.AddWithValue("@RequisitionNo", appid);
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
        #endregion

        public DataSet GetPNDeclaredvillages(string userid, string landtype, string projectid)
        {
            //SP_GET_APPROVED_PN_LIST_RR @USER_id  @LandType @Project_ID
            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_GET_APPROVED_PN_LIST_RR";

                cmd.Parameters.AddWithValue("@USER_id", userid);
                cmd.Parameters.AddWithValue("@LandType", landtype);
                cmd.Parameters.AddWithValue("@Project_ID", projectid);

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


        public DataSet GetPNDeclaredvillages_sub(string userid1)
        {
            //            @DistrictID int
            //, @MandalID int
            //, @VillageID bigint
            //,@CreatedBy Varchar(50)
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
                cmd.CommandText = "RR_VillagesScheduleCategory_Get";

                //cmd.Parameters.AddWithValue("@DistrictID", distid);
                //cmd.Parameters.AddWithValue("@MandalID", mandalid);
                //cmd.Parameters.AddWithValue("@VillageID", villid);
                cmd.Parameters.AddWithValue("@CreatedBy", userid1);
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

        public DataTable BindLATobeprocessed(string pid)
        {
            SqlConnection con = Connections2.GetConnection();

            DataTable dtmandal = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_GET_LAO_WISE_TOBEPROCESSED";  //SP_GET_LAO_WISE_TOBEPROCESSED  @ProjectID

                cmd.Parameters.AddWithValue("@ProjectID", pid);
                cmd.Connection = con;
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dtmandal);
                return dtmandal;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }
        public DataTable SavePndeclaredvillages(PnVillages PnVillages)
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
                //           @LandType varchar(100)
                //, @ProjectName  varchar(250)
                //, @DistrictID int
                //, @MandalID  int
                //, @VillageID  bigint
                //, @ScheduleCategory varchar(100)
                //, @CreatedBy varchar(50)
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "RR_VillagesScheduleCategory_Insert";
                cmd.Parameters.AddWithValue("@LandType", PnVillages.LandType);
                cmd.Parameters.AddWithValue("@ProjectName", PnVillages.ProjectName);
                cmd.Parameters.AddWithValue("@DistrictID", PnVillages.DistrictID);
                cmd.Parameters.AddWithValue("@MandalID", PnVillages.MandalID);
                cmd.Parameters.AddWithValue("@VillageID", PnVillages.VillageID);
                cmd.Parameters.AddWithValue("@ScheduleCategory", PnVillages.ScheduleCategory);
                cmd.Parameters.AddWithValue("@CreatedBy", PnVillages.CreatedBy);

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

        public int Insert_FormX(FormX FormXparams)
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
                // @DistrictID @MandalID @VillageID @ProjectID @NameOfTheProject
                //@NameOfTheProject @Requistion @PNID @DDID @RRSchemeID @DateOfRRSchemeApproved @GazettePubilicationNo @DateOfGazettePublication
                //@FishingRights @Createdby @Is_active @ProjectID

                //APRR_FormXInoutData_Insert
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "APRR_FormXInoutData_Insert";
                cmd.Parameters.AddWithValue("@DistrictID", FormXparams.District);
                cmd.Parameters.AddWithValue("@MandalID", FormXparams.Mandal);
                cmd.Parameters.AddWithValue("@VillageID", FormXparams.village);
                cmd.Parameters.AddWithValue("@ProjectID", FormXparams.ProjectID);
                cmd.Parameters.AddWithValue("@NameOfTheProject", FormXparams.NameOfTheProject);
                //cmd.Parameters.AddWithValue("@Requistion", FormXparams.Requisition);
                cmd.Parameters.AddWithValue("@PNID", FormXparams.PNID);
                //cmd.Parameters.AddWithValue("@DDID", FormXparams.DDID);
                cmd.Parameters.AddWithValue("@RRSchemeID", FormXparams.RRSchemeID);
                cmd.Parameters.AddWithValue("@DateOfRRSchemeApproved", FormXparams.DateOfRRScheme);
                cmd.Parameters.AddWithValue("@GazettePubilicationNo", FormXparams.GazettePublication);
                cmd.Parameters.AddWithValue("@DateOfGazettePublication", FormXparams.DateOfGazettePublication);
                cmd.Parameters.AddWithValue("@FishingRights", FormXparams.fishingRights);
                cmd.Parameters.AddWithValue("@Createdby", FormXparams.createdby);
                //cmd.Parameters.AddWithValue("@Is_active", FormXparams.Isactive);

                cmd.Connection = con;
                //con.Open();
                //int result = cmd.ExecuteNonQuery();
                //SqlDataAdapter da = new SqlDataAdapter(cmd);
                //da.Fill(dthistory);
                //return dthistory;
                int result = cmd.ExecuteNonQuery();
                if (result > 0)
                {
                    return 1;
                }
                else
                {
                    return 0;
                }
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }
        }

        public int Delete_TreesandStructures(string UniqueId, string Aadhar, string RSR_Subdiv, string Extent)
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
                cmd.CommandText = "Deletion_Mobile_StructureandTrees";
                cmd.Parameters.AddWithValue("@uniqueID", UniqueId);
                cmd.Parameters.AddWithValue("@Aadhar", Aadhar);
                cmd.Parameters.AddWithValue("@RSR_SubDivision", RSR_Subdiv);
                cmd.Parameters.AddWithValue("@Extent", Extent);
                cmd.Connection = con;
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

        public DataSet Get_Treesandstructures_Roolback(string name, string RSRSubdiv)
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
            DataSet dttreesrollback = new DataSet();
            try
            {

                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "get_Trees_and_Structures_Rollback_Details";
                cmd.Parameters.AddWithValue("@name", name);
                cmd.Parameters.AddWithValue("@RSR_SubDivision", RSRSubdiv);
                cmd.Connection = con;

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dttreesrollback);
                return dttreesrollback;

            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }
        }


        //Asstrro
        public DataTable Get_HhsConformation(string UserID, string Did, string Mid, string Vid)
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
                //@MROUserID , @DistrictID , @mandalID , @villageID
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_GSWSDataForMROApproval";
                cmd.Parameters.AddWithValue("@MROUserID", UserID);
                cmd.Parameters.AddWithValue("@DistrictID", Did);
                cmd.Parameters.AddWithValue("@mandalID", Mid);
                cmd.Parameters.AddWithValue("@villageID", Vid);


                cmd.Connection = con;
                //con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
                //    int result = cmd.ExecuteNonQuery();
                //    if (result > 0)
                //    {
                //        return 1;
                //    }
                //    else
                //    {
                //        return 0;
                //    }
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }
        }

        //HhsApproved Benficiary @CreatedBy  @DistrictID @mandalID  @VillageID 
        public DataTable Get_HhsApprovedBen(string UserID, string Did, string Mid, string Vid)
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
            DataTable dtHhsapprovedben = new DataTable();
            try
            {

                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_MRO_ApprovedHHSData";
                cmd.Parameters.AddWithValue("@CreatedBy", UserID);
                cmd.Parameters.AddWithValue("@DistrictID", Did);
                cmd.Parameters.AddWithValue("@mandalID", Mid);
                cmd.Parameters.AddWithValue("@VillageID", Vid);


                cmd.Connection = con;
                //con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dtHhsapprovedben);
                return dtHhsapprovedben;
                //    int result = cmd.ExecuteNonQuery();
                //    if (result > 0)
                //    {
                //        return 1;
                //    }
                //    else
                //    {
                //        return 0;
                //    }
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }
        }


        public DataTable Save_HhsConformation(HHS_save_params obj)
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
                //@MemberID , @HHID , @CITIZEN_NAME , @DOB_DT ,       
                //@UID_NUM nvarchar(50), @createdby nvarchar(50), @Remarks nvarchar(2000), @districtid nvarchar(50), @mandalID nvarchar(50), @villageID nvarchar(50),
                //  @Project_ID, @Requisition_ID, @PNID, @PN_Date
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Insert_GSWS_HHS_DATA_BY_MRO";
                cmd.Parameters.AddWithValue("@MemberID", obj.MemberID);
                cmd.Parameters.AddWithValue("@HHID", obj.HHID);
                cmd.Parameters.AddWithValue("@CITIZEN_NAME", obj.CITIZEN_NAME);
                cmd.Parameters.AddWithValue("@DOB_DT", obj.DOB_DT);
                cmd.Parameters.AddWithValue("@UID_NUM", obj.UID_NUM);
                cmd.Parameters.AddWithValue("@createdby", obj.createdby);
                cmd.Parameters.AddWithValue("@Remarks", obj.Remarks);
                cmd.Parameters.AddWithValue("@districtid", obj.districtid);
                cmd.Parameters.AddWithValue("@mandalID", obj.mandalID);
                cmd.Parameters.AddWithValue("@villageID", obj.villageID);
                //cmd.Parameters.AddWithValue("@Project_ID", obj.Project_ID);
                //cmd.Parameters.AddWithValue("@Requisition_ID", obj.Requisition_ID);
                //cmd.Parameters.AddWithValue("@PNID", obj.PNID);
                //cmd.Parameters.AddWithValue("@PN_Date", obj.PN_Date);


                cmd.Connection = con;
                //con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
                //    int result = cmd.ExecuteNonQuery();
                //    if (result > 0)
                //    {
                //        return 1;
                //    }
                //    else
                //    {
                //        return 0;
                //    }
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }
        }

        public DataTable Get_HhsConformation_Villages(string Did, string Mid)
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
            DataTable dtVillages = new DataTable();
            try
            {
                //@NameOfTheProject @Requistion @PNID @DDID @RRSchemeID @DateOfRRSchemeApproved @GazettePubilicationNo @DateOfGazettePublication
                //@FishingRights @Createdby @Is_active @ProjectID

                //APRR_FormXInoutData_Insert
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Villages";
                cmd.Parameters.AddWithValue("@DistrictID", Did);
                cmd.Parameters.AddWithValue("@mandalID", Mid);
                cmd.Connection = con;
                //con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dtVillages);
                return dtVillages;
                //    int result = cmd.ExecuteNonQuery();
                //    if (result > 0)
                //    {
                //        return 1;
                //    }
                //    else
                //    {
                //        return 0;
                //    }
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }
        }
        public DataTable Get_FormX(string UserID)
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
                //@NameOfTheProject @Requistion @PNID @DDID @RRSchemeID @DateOfRRSchemeApproved @GazettePubilicationNo @DateOfGazettePublication
                //@FishingRights @Createdby @Is_active @ProjectID

                //APRR_FormXInoutData_Insert
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "APRR_FormXInoutData_Get";

                cmd.Parameters.AddWithValue("@Createdby", UserID);


                cmd.Connection = con;
                //con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
                //    int result = cmd.ExecuteNonQuery();
                //    if (result > 0)
                //    {
                //        return 1;
                //    }
                //    else
                //    {
                //        return 0;
                //    }
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }
        }
        public DataTable Get_FormXI()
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
                //@NameOfTheProject @Requistion @PNID @DDID @RRSchemeID @DateOfRRSchemeApproved @GazettePubilicationNo @DateOfGazettePublication
                //@FishingRights @Createdby @Is_active @ProjectID

                //APRR_FormXInoutData_Insert
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_LandRequirementforRR_Table6";

                // cmd.Parameters.AddWithValue("@Createdby", UserID);


                cmd.Connection = con;
                //con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
                //    int result = cmd.ExecuteNonQuery();
                //    if (result > 0)
                //    {
                //        return 1;
                //    }
                //    else
                //    {
                //        return 0;
                //    }
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }
        }

        public DataTable get_HHS_Idsfor_Polavaram()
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
                cmd.CommandText = "get_HHS_Idsfor_Polavaram";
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

        public DataTable Get_Habitation_Wise_Details()
        {
            SqlConnection con = Connections2.GetAPRRPACKAGEConnection();
            try
            {
                SqlCommand cmd = new SqlCommand("Get_Habitation_Wise_Data_Abstraict", con);
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable Get_PYS_ClusterWise_HHS_Details(string userid)
        {
            SqlConnection con = Connections2.GetAPRRPACKAGEConnection();
            try
            {
                SqlCommand cmd = new SqlCommand("PYS_Cluster_Wise_HHS_Data", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UserID", userid);
                con.Open();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable Get_Tah_ClusterWise_HHS_Details(string userid)
        {
            SqlConnection con = Connections2.GetAPRRPACKAGEConnection();
            try
            {
                SqlCommand cmd = new SqlCommand("Tah_Cluster_Wise_HHS_Data", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UserID", userid);
                con.Open();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable Get_RRO_ClusterWise_HHS_Details(string districtid, string Mandalid)
        {
            SqlConnection con = Connections2.GetAPRRPACKAGEConnection();
            try
            {
                SqlCommand cmd = new SqlCommand("Get_HabitationWisePDFsForRRO", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@DistrictID", districtid);
                cmd.Parameters.AddWithValue("@Mandalid", Mandalid);

                con.Open();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable Get_Tah_HHS_Report()
        {
            SqlConnection con = Connections2.GetAPRRPACKAGEConnection();
            try
            {
                SqlCommand cmd = new SqlCommand("Get_Habitation_Wise_HouseHolds_Family_Membrs_Cnt", con);

                cmd.CommandType = CommandType.StoredProcedure;

                con.Open();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable Get_randrSchemes_Details(string userid)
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
            try
            {
                SqlCommand cmd = new SqlCommand("Get_Petition_Invitation_Details", con);

                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UserID", userid);

                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }



        public DataTable Get_Petition_Invitation_Details(string userid)
        {
            //SqlConnection con = Connections2.GetAPRRPACKAGEConnection();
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
                SqlCommand cmd = new SqlCommand("Get_Petition_Invitation_Details", con);

                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UserID", userid);

                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable Get_Requested_Doc_Report(string userid)
        {
            SqlConnection con = Connections2.GetAPRRPACKAGEConnection();
            try
            {
                SqlCommand cmd = new SqlCommand("Get_Pending_UploadDocument_details", con);

                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Created_By", userid);
                con.Open();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet Get_Monitoringdata(string HabitationId)
        {
            SqlConnection con = Connections2.GetAPRRPACKAGEConnection();
            try
            {
                SqlCommand cmd = new SqlCommand("RandR_Monitoring_Data", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Habitationid", HabitationId);
                con.Open();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                sda.Fill(ds);
                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataSet Get_Hourlydata()
        {
            SqlConnection con = Connections2.GetAPRRPACKAGEConnection();
            try
            {
                SqlCommand cmd = new SqlCommand("Get_Hourly_Data", con);
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                sda.Fill(ds);
                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable Get_Habitation_MasterData()
        {
            SqlConnection con = Connections2.GetAPRRPACKAGEConnection();
            try
            {
                SqlCommand cmd = new SqlCommand("Get_HabitationMaster", con);
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable Get_Petition_Invitation_HeadMember_Details(string petition_hhsid, string petitionid)
        {
            // SqlConnection con = Connections2.GetAPRRPACKAGEConnection();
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
                SqlCommand cmd = new SqlCommand("Get_Petition_Invitation_Head_Member_Details", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@HHSID", petition_hhsid);
                cmd.Parameters.AddWithValue("@PetitionID", petitionid);

                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }
        }
        public DataTable Get_PDFWiseOfficerRemarks(string pdfid)
        {
            SqlConnection con = Connections2.GetAPRRPACKAGEConnection();
            try
            {
                SqlCommand cmd = new SqlCommand("Get_PDFWiseOfficerRemarks", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@PDFID", pdfid);
                con.Open();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable Get_Surveydata_Family_Remarks(string Userid)
        {
            SqlConnection con = Connections2.GetAPRRPACKAGEConnection();
            try
            {
                SqlCommand cmd = new SqlCommand("Get_Ses_Surveydata_FamilyRemarks", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@PS_UserID", Userid);
                con.Open();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable Get_HHS_Family_Occupations(string hhsid, int rowid)
        {
            SqlConnection con = Connections2.GetAPRRPACKAGEConnection();
            try
            {
                SqlCommand cmd = new SqlCommand("Get_HHS_FamilyMemberWise_Occupations", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@HHSID", hhsid);
                cmd.Parameters.AddWithValue("@ROWID", rowid);
                con.Open();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable Get_remarks(string hhsid)
        {
            SqlConnection con = Connections2.GetAPRRPACKAGEConnection();
            try
            {
                SqlCommand cmd = new SqlCommand("Get_PDFWiseOfficerRemarks_PYS", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@HHSID", hhsid);
                con.Open();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable Get_SESSurvey_PendingDetails(string UserId, string DistrictId, string MandalId, string VillageId, string SachiValayamid, string Clusterid)
        {
            SqlConnection con = Connections2.GetAPRRPACKAGEConnection();
            try
            {
                SqlCommand cmd = new SqlCommand("Ses_Survey_Data_Completed_Not_Report", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@LoginID", UserId);
                cmd.Parameters.AddWithValue("@DistrictID", DistrictId);
                cmd.Parameters.AddWithValue("@MandalID", MandalId);
                // Commented the code for the VIllage as per PYS flow -- Uday
                // cmd.Parameters.AddWithValue("@villageID", VillageId);
                cmd.Parameters.AddWithValue("@SACHIVALAYAM_CODE", SachiValayamid);
                cmd.Parameters.AddWithValue("@ClusterID", Clusterid);
                con.Open();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dtsurveypendinglist = new DataTable();
                sda.Fill(dtsurveypendinglist);
                return dtsurveypendinglist;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
        public DataTable Get_ClusterWise_Master_HouseholdData_Details(string DistrictId, string MandalId, string VillageId, string SachiValayamId, string ClusterId)
        {
            SqlConnection con = Connections2.GetAPRRPACKAGEConnection();
            try
            {
                SqlCommand cmd = new SqlCommand("Get_HHS_Polavaram_ExistingMasterData", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@DistrictID", DistrictId);
                cmd.Parameters.AddWithValue("@MandalID", MandalId);
                // commented the villageid after the flow of PYS logins - Uday
                // cmd.Parameters.AddWithValue("@villageId", VillageId);
                cmd.Parameters.AddWithValue("@sachivalayamCode", SachiValayamId);
                cmd.Parameters.AddWithValue("@ClusterID", ClusterId);
                con.Open();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dtClusterWiseHouseholddatalist = new DataTable();
                sda.Fill(dtClusterWiseHouseholddatalist);
                return dtClusterWiseHouseholddatalist;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
        public DataTable Get_ClusterDetails_Report(string ClusterId)
        {
            SqlConnection con = Connections2.GetAPRRPACKAGEConnection();
            try
            {
                SqlCommand cmd = new SqlCommand("Get_HHSID_Wise_FamilymemberandPdfCount", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@clusterID", ClusterId);
                con.Open();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dtClusterdetailsreport = new DataTable();
                sda.Fill(dtClusterdetailsreport);
                return dtClusterdetailsreport;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
        public DataTable Get_PDFDetails_Report(string hhsid)
        {
            SqlConnection con = Connections2.GetAPRRPACKAGEConnection();
            try
            {
                SqlCommand cmd = new SqlCommand("Get_PDF_Wise_Details", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@HHSID", hhsid);
                con.Open();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dtpdfdetailsreport = new DataTable();
                sda.Fill(dtpdfdetailsreport);
                return dtpdfdetailsreport;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
        public DataTable Get_PYS_Approve_NotForwardedReport(string HabitationID)
        {
            SqlConnection con = Connections2.GetAPRRPACKAGEConnection();
            try
            {
                SqlCommand cmd = new SqlCommand("Get_HHSIDApprovedBytNotFwdtoTAH", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Habitationid", HabitationID);

                con.Open();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dtNotForwardedList = new DataTable();
                sda.Fill(dtNotForwardedList);
                return dtNotForwardedList;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
        public DataTable Update_SES_PDF_Details(string hhsid, string pdfid, string colonyid, string createdby)
        {
            //SqlConnection con = Connections2.GetAPRRPACKAGEConnection();

            try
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
                DataTable dtupdatepdfdet = new DataTable();
                SqlCommand cmd = new SqlCommand("Update_Ses_PDF_Colony", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@HHSID", hhsid);
                cmd.Parameters.AddWithValue("@PDFID", pdfid);
                cmd.Parameters.AddWithValue("@ColonyID", colonyid);
                cmd.Parameters.AddWithValue("@CreatedBY", createdby);

                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dtupdatepdfdet);
                return dtupdatepdfdet;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable Update_SES_PDFHead_Details(string pdfid, string pdfHead, string createdby)
        {
            SqlConnection con = Connections2.GetAPRRPACKAGEConnection();
            try
            {
                DataTable dtupdatepdfHead = new DataTable();
                SqlCommand cmd = new SqlCommand("Update_SES_PDFDetails_Head", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@PDFID", pdfid);
                cmd.Parameters.AddWithValue("@PDFHEAD", pdfHead);
                cmd.Parameters.AddWithValue("@Created_by", createdby);
                con.Open();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dtupdatepdfHead);
                return dtupdatepdfHead;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable Get_Secretariat_Village_List_Details()
        {
            SqlConnection con = Connections2.GetAPRRPACKAGEConnection();
            try
            {
                SqlCommand cmd = new SqlCommand("Get_SecWiseVillagesList", con);
                cmd.CommandType = CommandType.StoredProcedure;


                con.Open();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dtSecretariatVillageListDetails = new DataTable();
                sda.Fill(dtSecretariatVillageListDetails);
                return dtSecretariatVillageListDetails;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        public DataTable Get_Register_DigitalToken_Report()
        {
            SqlConnection con = Connections2.GetAPRRPACKAGEConnection();
            try
            {
                SqlCommand cmd = new SqlCommand("Get_RegisteredDigitalTokens", con);
                cmd.CommandType = CommandType.StoredProcedure;


                con.Open();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dtregisterdigitaltokenreport = new DataTable();
                sda.Fill(dtregisterdigitaltokenreport);
                return dtregisterdigitaltokenreport;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
        public DataTable Get_GSWS_Master_Data(/*string DistrictId, string MandalId, string VillageId, */string SachiValayamId, string ClusterId)
        {
            SqlConnection con = Connections2.GetAPRRPACKAGEConnection();
            try
            {
                SqlCommand cmd = new SqlCommand("Get_GSWS_Master_DataForPolavaram", con);
                cmd.CommandType = CommandType.StoredProcedure;

                //cmd.Parameters.AddWithValue("@DistrictID", DistrictId);
                //cmd.Parameters.AddWithValue("@MandalID", MandalId);
                //cmd.Parameters.AddWithValue("@villageId", VillageId);
                cmd.Parameters.AddWithValue("@SECRETARIAT_CODE", SachiValayamId);
                cmd.Parameters.AddWithValue("@CLUSTER_ID", ClusterId);
                con.Open();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dtgswsmasterdata = new DataTable();
                sda.Fill(dtgswsmasterdata);
                return dtgswsmasterdata;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
        public DataTable Get_Sachivalayams(string DistrictId, string MandalId, string VillageId)
        {
            SqlConnection con = Connections2.GetAPRRPACKAGEConnection();
            DataTable dtsachivalayam = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand("Get_RRPackage_Polavaram_SecIds", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@DistrictID", DistrictId);
                cmd.Parameters.AddWithValue("@MandalID", MandalId);
                cmd.Parameters.AddWithValue("@VillageId", VillageId);
                con.Open();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dtsachivalayam);
                return dtsachivalayam;

            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }


        public DataTable get_Clusternames(string sachivalayamid, string DistrictId, string MandalId, string VillageId)
        {
            SqlConnection con = Connections2.GetAPRRPACKAGEConnection();
            DataTable dtsachivalayam = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand("Get_RRPackage_Polavaram_SecwiseClusters", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@DistrictID", DistrictId);
                cmd.Parameters.AddWithValue("@MandalID", MandalId);
                // commented the village code after creating the PYS logins - Uday
                // cmd.Parameters.AddWithValue("@VillageId", VillageId);
                cmd.Parameters.AddWithValue("@sachivalayamCode", sachivalayamid);
                con.Open();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dtsachivalayam);
                return dtsachivalayam;

            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        public DataTable Get_Sachivalayamsnew(/*string DistrictId, string MandalId, string VillageId*/)
        {
            SqlConnection con = Connections2.GetAPRRPACKAGEConnection();
            DataTable dtsachivalayam = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand("Get_SecIds", con);
                cmd.CommandType = CommandType.StoredProcedure;
                //cmd.Parameters.AddWithValue("@DistrictID", DistrictId);
                //cmd.Parameters.AddWithValue("@MandalID", MandalId);
                //cmd.Parameters.AddWithValue("@VillageId", VillageId);
                con.Open();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dtsachivalayam);
                return dtsachivalayam;

            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }


        public DataTable get_Clusternamesnew(string sachivalayamid/*, string DistrictId, string MandalId, string VillageId*/)
        {
            SqlConnection con = Connections2.GetAPRRPACKAGEConnection();
            DataTable dtsachivalayam = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand("Get_SecWiseClusterIds", con);
                cmd.CommandType = CommandType.StoredProcedure;
                //cmd.Parameters.AddWithValue("@DistrictID", DistrictId);
                //cmd.Parameters.AddWithValue("@MandalID", MandalId);
                // commented the village code after creating the PYS logins - Uday
                // cmd.Parameters.AddWithValue("@VillageId", VillageId);
                cmd.Parameters.AddWithValue("@sachivalayamCode", sachivalayamid);
                con.Open();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dtsachivalayam);
                return dtsachivalayam;

            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        public DataTable Get_Habitation_Cluster_Wise_Details()
        {
            SqlConnection con = Connections2.GetAPRRPACKAGEConnection();
            try
            {
                SqlCommand cmd = new SqlCommand("Get_Habitation_Cluster_Wise_Data_Abstraict", con);
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable Get_LAO_Wise_Tree()
        {
            SqlConnection con = Connections2.GetAPRRPACKAGEConnection();
            try
            {
                SqlCommand cmd = new SqlCommand("Get_LAO_Wise_Trees_Structure_Abstract", con);
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable Get_Roles()
        {
            SqlConnection con = Connections2.GetAPRRPACKAGEConnection();
            DataTable dtRoles = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand("Get_Role_Master", con);
                cmd.CommandType = CommandType.StoredProcedure;

                con.Open();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dtRoles);
                return dtRoles;

            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
        public DataTable Get_Modules()
        {
            SqlConnection con = Connections2.GetAPRRPACKAGEConnection();
            DataTable dtModules = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand("GET_Module_Master", con);
                cmd.CommandType = CommandType.StoredProcedure;

                con.Open();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dtModules);
                return dtModules;

            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        public DataTable get_SubModules(string Moduleid)
        {
            SqlConnection con = Connections2.GetAPRRPACKAGEConnection();
            DataTable dtsubmodule = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand("GET_SubModule_Master", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ModuleID", Moduleid);
                con.Open();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dtsubmodule);
                return dtsubmodule;

            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        public DataSet get_Pending_Docs(string habitationid, string clusterid)
        {
            SqlConnection con = Connections2.GetAPRRPACKAGEConnection();
            DataSet dtpendingdocs = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand("Get_Documents_Files", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@HabitationID", habitationid);
                cmd.Parameters.AddWithValue("@ClusterID", clusterid);
                con.Open();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dtpendingdocs);
                return dtpendingdocs;

            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
        public DataTable get_ses_polavarammasterdata_HHSID(string hhsid)
        {

            SqlConnection con = Connections2.GetAPRRPACKAGEConnection();
            DataTable dtpolavaramdata = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand("Get_HouseHoldDetailsForRollbackinWeb", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@household", hhsid);
                con.Open();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dtpolavaramdata);
                return dtpolavaramdata;

            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
        public DataTable get_polavarammasterdata_HHSID(string hhsid)
        {

            SqlConnection con = Connections2.GetAPRRPACKAGEConnection();
            DataTable dtpolavaramdata = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand("Get_HHS_Polvaram_Masterdata_byHHSID", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@HHSID", hhsid);
                con.Open();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dtpolavaramdata);
                return dtpolavaramdata;

            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        public DataTable get_sesmasterdata_HHSID(string hhsid)
        {

            SqlConnection con = Connections2.GetAPRRPACKAGEConnection();
            DataTable dtpolavaramdata = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand("Get_Ses_Survey_Masterdata_byHHSID_Web", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@HHSID", hhsid);
                con.Open();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dtpolavaramdata);
                return dtpolavaramdata;

            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        public DataTable Get_Polavaram_Data_Search(string searchIn, string searchBy, string searchValue)
        {

            SqlConnection con = Connections2.GetAPRRPACKAGEConnection();
            DataTable dtpolavaramdata = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand("Get_SESSearchInformation", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@searchin", searchIn);
                cmd.Parameters.AddWithValue("@searchby", searchBy);
                cmd.Parameters.AddWithValue("@searchvalue", searchValue);
                con.Open();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dtpolavaramdata);
                return dtpolavaramdata;

            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        public DataTable Get_HouseHoldIds_Cluster(string habitationID)
        {
            SqlConnection con = Connections2.GetAPRRPACKAGEConnection();
            DataTable dtpolavaramdata = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand("GetHHSIDs", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@habitationID", habitationID);
                con.Open();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dtpolavaramdata);
                return dtpolavaramdata;

            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable Get_HouseHoldIds_Members(string clusterid, string householdId)
        {
            SqlConnection con = Connections2.GetAPRRPACKAGEConnection();
            DataTable dtpolavaramdata = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand("GetHHSIDWiseFamilyMembersLists", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@habitationID", clusterid);
                cmd.Parameters.AddWithValue("@HouseholdID", householdId);
                con.Open();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dtpolavaramdata);
                return dtpolavaramdata;

            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet Get_HouseHoldIds_Members_Documents(string householdId, string memberID)
        {
            SqlConnection con = Connections2.GetAPRRPACKAGEConnection();
            DataSet dtpolavaramdata = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand("Get_HHSUserDocuments", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@FamilyMemberID", memberID);
                cmd.Parameters.AddWithValue("@HHSID", householdId);
                con.Open();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dtpolavaramdata);
                if (dtpolavaramdata != null && dtpolavaramdata.Tables[1] != null && dtpolavaramdata.Tables[1].Rows.Count > 0)
                {
                    return dtpolavaramdata;
                }
                else
                {
                    return new DataSet();
                }

            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable Save_AddMenuDetails(Addmenuoptions objadd)
        {
            SqlConnection con = Connections2.GetAPRRPACKAGEConnection();
            DataTable dtsavedetails = new DataTable();
            try
            {

                SqlCommand cmd = new SqlCommand("Insert_Role_User_Options", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Role_ID", objadd.RoleID);
                cmd.Parameters.AddWithValue("@Option_Name", objadd.optionname);
                cmd.Parameters.AddWithValue("@Group_Name", objadd.groupname);
                cmd.Parameters.AddWithValue("@URL", objadd.url);
                cmd.Parameters.AddWithValue("@Module", objadd.module);
                cmd.Parameters.AddWithValue("@SubModule", objadd.submodule);
                con.Open();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dtsavedetails);
                return dtsavedetails;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable Save_Userlogin(Userlogin objadd)
        {
            SqlConnection con = Connections2.GetAPRRPACKAGEConnection();
            DataTable dtsavedetails = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand("Insert_User_Web_LoginDetails", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UserID", objadd.UserId);
                cmd.Parameters.AddWithValue("@IPadress", objadd.IPadress);
                cmd.Parameters.AddWithValue("@BrowserName", objadd.BrowserName);
                cmd.Parameters.AddWithValue("@BrowserVersion", objadd.BrowserVersion);


                con.Open();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dtsavedetails);
                return dtsavedetails;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable Update_OneHHSID_Another_FamilyID(string HHSID, string familyMemberID)
        {
            SqlConnection con = Connections2.GetAPRRPACKAGEConnection();
            DataTable dtupdatedet = new DataTable();
            try
            {

                SqlCommand cmd = new SqlCommand("Update_One_HHSID_Another_HHSID_FamilyMeneberID", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@HHSID", HHSID);
                cmd.Parameters.AddWithValue("@FamilyMemberID", familyMemberID);

                con.Open();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dtupdatedet);
                return dtupdatedet;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        //public DataTable Update_SesSurveyDetails(string ticketid, string resolution, string createdby)
        //{
        //    SqlConnection con = Connections2.GetConnection();
        //    DataTable dtupdateSurveydet = new DataTable();
        //    try
        //    {

        //        SqlCommand cmd = new SqlCommand("Update_SesSurvey_Ticket_Details", con);
        //        cmd.CommandType = CommandType.StoredProcedure;
        //        cmd.Parameters.AddWithValue("@TicketID", ticketid);
        //        cmd.Parameters.AddWithValue("@Resolution", resolution);
        //        cmd.Parameters.AddWithValue("@UserId", createdby);
        //        con.Open();
        //        SqlDataAdapter sda = new SqlDataAdapter(cmd);
        //        sda.Fill(dtupdateSurveydet);
        //        return dtupdateSurveydet;
        //    }
        //    catch (SqlException sqx)
        //    {
        //        throw sqx;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}

        public DataTable Update_SesSurveyDetails(string ticketid, string resolution, string createdby)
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
            DataTable dtupdateSurveydet = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Update_SesSurvey_Ticket_Details";
                cmd.Parameters.AddWithValue("@TicketID", ticketid);
                cmd.Parameters.AddWithValue("@Resolution", resolution);
                cmd.Parameters.AddWithValue("@UserId", createdby);

                cmd.Connection = con;
                //if (conn.State == ConnectionState.Closed)
                //{
                //    conn.Open();
                //}
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dtupdateSurveydet);
                return dtupdateSurveydet;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }
        }
        public DataTable Save_HHS_Polavaram(savepolavaramdetailsbyhhsid objsave)
        {
            SqlConnection con = Connections2.GetAPRRPACKAGEConnection();
            DataTable dtsavepoldetails = new DataTable();
            try
            {

                SqlCommand cmd = new SqlCommand("Update_HHS_Polvaram_ClusterInterchange", con);
                cmd.CommandType = CommandType.StoredProcedure;
                //cmd.Parameters.AddWithValue("@DistrictID", objsave.districtid);
                //cmd.Parameters.AddWithValue("@MandalID", objsave.mandalid);
                //cmd.Parameters.AddWithValue("@VillageID", objsave.villageid);
                cmd.Parameters.AddWithValue("@Sachivalayam_Code", objsave.sachivalayamcode);
                cmd.Parameters.AddWithValue("@Cluster_ID", objsave.clusterid);
                cmd.Parameters.AddWithValue("@Cluster_Name", objsave.clustername);
                cmd.Parameters.AddWithValue("@HHSID", objsave.hhsid);
                con.Open();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dtsavepoldetails);
                return dtsavepoldetails;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable Save_HHS_Sesmasterdata(savepolavaramdetailsbyhhsid objsave)
        {
            SqlConnection con = Connections2.GetAPRRPACKAGEConnection();
            DataTable dtsavepoldetails = new DataTable();
            try
            {

                SqlCommand cmd = new SqlCommand("Update_Ses_SurveyData_ClusterInterchange", con);
                cmd.CommandType = CommandType.StoredProcedure;
                //cmd.Parameters.AddWithValue("@DistrictID", objsave.districtid);
                //cmd.Parameters.AddWithValue("@MandalID", objsave.mandalid);
                //cmd.Parameters.AddWithValue("@VillageID", objsave.villageid);
                cmd.Parameters.AddWithValue("@Sachivalayam_Code", objsave.sachivalayamcode);
                cmd.Parameters.AddWithValue("@Cluster_ID", objsave.clusterid);
                cmd.Parameters.AddWithValue("@Cluster_Name", objsave.clustername);
                cmd.Parameters.AddWithValue("@HHSID", objsave.hhsid);
                con.Open();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dtsavepoldetails);
                return dtsavepoldetails;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable Save_Ps_HabitationEdit(Pshabitation objsave)
        {
            SqlConnection con = Connections2.GetAPRRPACKAGEConnection();
            DataTable dtsavehabitationdetails = new DataTable();
            try
            {

                SqlCommand cmd = new SqlCommand("Insert_Habitation_Master", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Distric_ID", objsave.districtid);
                cmd.Parameters.AddWithValue("@Mandal_ID", objsave.mandalid);
                cmd.Parameters.AddWithValue("@Village_ID", objsave.villageid);
                cmd.Parameters.AddWithValue("@Sechivalayam_ID", objsave.sachivalayamid);
                cmd.Parameters.AddWithValue("@Habitation_Name", objsave.habitationname);
                cmd.Parameters.AddWithValue("@Cluster_ID", objsave.clusterid);
                cmd.Parameters.AddWithValue("@Cluster_Name", objsave.clustername);
                cmd.Parameters.AddWithValue("@Created_BY", objsave.createdby);
                con.Open();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dtsavehabitationdetails);
                return dtsavehabitationdetails;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable Insert_Survey_Ticket_Details(string IssueCategory, string Phonenumber, string issuedesc, string filesavepath, string createdby)
        {
            SqlConnection con = Connections2.GetConnection();
            DataTable dtInsertTicketdetails = new DataTable();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (con.Database != "APRR_Packages")
            {
                con.ChangeDatabase("APRR_Packages");
            }

            try
            {

                SqlCommand cmd = new SqlCommand("Insert_APRR_SesSurvey_Ticket_Details", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Issue_Category", IssueCategory);
                cmd.Parameters.AddWithValue("@Phone_Number", Phonenumber);
                cmd.Parameters.AddWithValue("@Issue_Desc", issuedesc);
                cmd.Parameters.AddWithValue("@Upload_Doc", filesavepath);
                cmd.Parameters.AddWithValue("@Created_By", createdby);




                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dtInsertTicketdetails);
                return dtInsertTicketdetails;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }

        public DataTable Get__Survey_Ticket_Details(string createdby)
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
                cmd.CommandText = "Get_SesSurvey_Ticket_Details_ByLoginID";
                cmd.Parameters.AddWithValue("@Login_ID", createdby);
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
        public DataTable Insert_PasswordReset(string UserID)
        {
            SqlConnection con = Connections2.GetAPRRPACKAGEConnection();
            try
            {
                SqlCommand cmd = new SqlCommand("Password_Reset", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@UserID", UserID);

                con.Open();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dtSurveyTicketDetails = new DataTable();
                sda.Fill(dtSurveyTicketDetails);
                return dtSurveyTicketDetails;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        //public DataTable Get_HHS_FamilyWise_Occupations(string hhsid,int rowid)
        //{
        //    try
        //    {

        //    }
        //    catch(Exception ex)
        //    {

        //    }
        //}
        public DataTable Get_Issue_Category()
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
                cmd.CommandText = "GET_SesSurvey_IssueMstr";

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

        public DataTable Get__Survey_Ticket_Details_ByStatus(string statusid)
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
            DataTable dtSurveyTicketDetails = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_SesSurvey_Ticket_Details_ByStatus";
                cmd.Parameters.AddWithValue("@Status", statusid);
                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dtSurveyTicketDetails);
                return dtSurveyTicketDetails;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }

        public int Ses_RollBack_HHSID_Polavaram(string HHSID, string MemberID)
        {
            SqlConnection con = Connections2.GetAPRRPACKAGEConnection();
            DataTable dtsavehabitationdetails = new DataTable();
            try
            {

                SqlCommand cmd = new SqlCommand("Rollback_Ses_PSConformed_Data", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@householdid", HHSID);
                cmd.Parameters.AddWithValue("@FamilyMemberID", MemberID);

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
        }
        public int Rollback_Polavaram_HHSID(string HHSID, string MemberID, string Name)
        {
            SqlConnection con = Connections2.GetAPRRPACKAGEConnection();
            DataTable dtsavehabitationdetails = new DataTable();
            try
            {
                //(@HHSID varchar(75),@FamilyMemberID varchar(30),@Name varchar(75)) 
                SqlCommand cmd = new SqlCommand("Ses_SurveyData_Delete", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@HHSID", HHSID);
                cmd.Parameters.AddWithValue("@FamilyMemberID", MemberID);
                cmd.Parameters.AddWithValue("@Name", Name);
                con.Open();
                int result = cmd.ExecuteNonQuery();
                //SqlDataAdapter sda = new SqlDataAdapter(cmd);
                //sda.Fill(dtsavehabitationdetails);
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
        }

        public int Delete_Polavaram_HHSID(string HHSID)
        {
            SqlConnection con = Connections2.GetAPRRPACKAGEConnection();
            DataTable dtsavehabitationdetails = new DataTable();
            try
            {
                //(@HHSID varchar(75),@FamilyMemberID varchar(30),@Name varchar(75)) 
                SqlCommand cmd = new SqlCommand("HHS_PolvaramData_Delete", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@HHSID", HHSID);
                con.Open();
                int result = cmd.ExecuteNonQuery();
                //SqlDataAdapter sda = new SqlDataAdapter(cmd);
                //sda.Fill(dtsavehabitationdetails);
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
        }

        public DataTable Get_UserLogin_Report()
        {
            SqlConnection con = Connections2.GetAPRRPACKAGEConnection();
            DataTable dtIssueCategory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand("Get_Web_User_last_loginDetails", con);
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dtIssueCategory);
                return dtIssueCategory;

            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        // HHspetitioninvitation
        public DataTable GetpetSequenceNumber()
        {
            SqlConnection con = Connections2.GetConnection();
            {
                try
                {
                    DataTable dt = new DataTable();
                    SqlCommand cmd = new SqlCommand("GET_SEQUENCE_NUMBER", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@TABLE_NAME", "APRR_PETITION");
                    //APRR_PETITION
                    con.Open();
                    SqlDataAdapter sda = new SqlDataAdapter(cmd);
                    sda.Fill(dt);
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
            }
        }


        public DataTable SubmitUnavailableData(SESUnavailableParams obj)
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
                cmd.CommandText = "Ses_Unavilbl_data_Upd";
                cmd.Parameters.AddWithValue("@ROWID", obj.ROWID);
                cmd.Parameters.AddWithValue("@Husb_Nam_wit_Surname", obj.Husb_Nam_wit_Surname);
                cmd.Parameters.AddWithValue("@Wife_Name_wit_Mother_Surname", obj.Wife_Name_wit_Mother_Surname);
                cmd.Parameters.AddWithValue("@Details_of_Schol_Rec", obj.Details_of_Schol_Rec);
                cmd.Parameters.AddWithValue("@Supporting_Doc", obj.Supporting_Doc);

                if (obj.Date_Of_Birth == "")
                {
                    cmd.Parameters.AddWithValue("@Date_Of_Birth", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@Date_Of_Birth", obj.Date_Of_Birth);
                }

                if (obj.Date_Of_Marriage == "")
                {
                    cmd.Parameters.AddWithValue("@Date_Of_Marriage", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@Date_Of_Marriage", obj.Date_Of_Marriage);
                }
                cmd.Parameters.AddWithValue("@Wet_Member_REG_Co_Op_Fs_Scty", obj.Wet_Member_REG_Co_Op_Fs_Scty);
                cmd.Parameters.AddWithValue("@APL_BPL", obj.APL_BPL);
                cmd.Parameters.AddWithValue("@Wet_Name_inclded_Rationcrd_not", obj.Wet_Name_inclded_Rationcrd_not);
                cmd.Parameters.AddWithValue("@If_Name_in_other_ration_crd", obj.If_Name_in_other_ration_crd);
                cmd.Parameters.AddWithValue("@Ration_cad_no", obj.Ration_cad_no);
                cmd.Parameters.AddWithValue("@Relation", obj.Relation);
                cmd.Parameters.AddWithValue("@S_no_Record_Photo_tab", obj.S_no_Record_Photo_tab);
                cmd.Parameters.AddWithValue("@Offer_for_developed_lnd", obj.Offer_for_developed_lnd);
                cmd.Parameters.AddWithValue("@Wet_BankAcc_Opertn", obj.Wet_BankAcc_Opertn);
                cmd.Parameters.AddWithValue("@Provisn_of_Housing_Unit_Displacemnt", obj.Provisn_of_Housing_Unit_Displacemnt);
                cmd.Parameters.AddWithValue("@Land_for_land_surveyNo", obj.Land_for_land_surveyNo);
                cmd.Parameters.AddWithValue("@Land_for_land_Extent", obj.Land_for_land_Extent);
                cmd.Parameters.AddWithValue("@Wet_Cattleshed_existng_Hous_prems", obj.Wet_Cattleshed_existng_Hous_prems);
                cmd.Parameters.AddWithValue("@Wet_PDF_Major_SOn_Daughtr", obj.Wet_PDF_Major_SOn_Daughtr);
                cmd.Parameters.AddWithValue("@Vouters_lst_partnm_grms_oth", obj.Vouters_lst_partnm_grms_oth);
                cmd.Parameters.AddWithValue("@Updated_userID", obj.Updated_userID);
                cmd.Parameters.AddWithValue("@Flag", obj.Flag);
                cmd.Parameters.AddWithValue("@Details_of_Schol_Rec_illiterate", obj.Details_of_Schol_Rec_illiterate);
                cmd.Parameters.AddWithValue("@OtherResidingAddress", obj.Present_address);
                cmd.Parameters.AddWithValue("@NAME_OF_BANK", obj.BankName);
                cmd.Parameters.AddWithValue("@NAME_OF_BANK_BRANCH", obj.BranchName);
                cmd.Parameters.AddWithValue("@IFSC", obj.Ifsc);
                cmd.Parameters.AddWithValue("@BANK_ACCOUNT", obj.BankAccountno);
                cmd.Parameters.AddWithValue("@LandForLand", obj.LandForLand);
                cmd.Parameters.AddWithValue("@UAD_Present_address", obj.Present_address);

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


        public DataSet GetCheckfamilyPetition(string hhsid)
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
                cmd.CommandText = "SES_CHECKFAMILY_FORPETITION";
                cmd.Parameters.AddWithValue("@HHSID", hhsid);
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

        public DataTable Insert_PetitionHeadMemberDetails(PetitionHeadMemberDetails petgridsave)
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
            DataTable dtInsertTicketdetails = new DataTable();
            try
            {

                SqlCommand cmd = new SqlCommand("Inert_Ses_Petition_Invitation_HeadMember_Details", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@PetitionID", petgridsave.PetitionID);
                cmd.Parameters.AddWithValue("@Petition_HabitationID", petgridsave.PetitionHabitationID);
                cmd.Parameters.AddWithValue("@Petition_ClusterID", petgridsave.ClusterId);
                cmd.Parameters.AddWithValue("@Petition_HHSID", petgridsave.PetitionHHSID);
                cmd.Parameters.AddWithValue("@FamilyMemberName", petgridsave.FamilyMemberName);
                cmd.Parameters.AddWithValue("@FamilyMember_Aadhar", petgridsave.FamilyMemberAadhar);
                cmd.Parameters.AddWithValue("@FamilyMemberRelationtoHead", petgridsave.FamilyMembeRelationtoHead);
                cmd.Parameters.AddWithValue("@Created_By", petgridsave.CreatedBy);


                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dtInsertTicketdetails);
                return dtInsertTicketdetails;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }
        }

        public DataTable Insert_PetitionInvitation(PetitionInvitation petinvitationsave)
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
            DataTable dtInsertTicketdetails = new DataTable();
            try
            {

                SqlCommand cmd = new SqlCommand("Inert_Ses_Petition_Invitation", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@PetitionID", petinvitationsave.PetitionID);
                cmd.Parameters.AddWithValue("@Petition_HabitationID", petinvitationsave.PetitionHabitationID);
                cmd.Parameters.AddWithValue("@Petition_ClusterID", petinvitationsave.ClusterID);
                cmd.Parameters.AddWithValue("@Petition_HHSID", petinvitationsave.PetitionHHSID);
                cmd.Parameters.AddWithValue("@Petition_Aadhar", petinvitationsave.PetitionAadhar);
                cmd.Parameters.AddWithValue("@Petition_Name", petinvitationsave.PetitionName);
                cmd.Parameters.AddWithValue("@Petition_Remarks", petinvitationsave.PetitionRemarks);
                cmd.Parameters.AddWithValue("@Petition_Supporting_Document", petinvitationsave.PetitionSupportingDoc);
                cmd.Parameters.AddWithValue("@Created_By", petinvitationsave.CreatedBy);
                cmd.Parameters.AddWithValue("@Is_EntireFamily", petinvitationsave.Isentirefamily);


                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dtInsertTicketdetails);
                return dtInsertTicketdetails;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }
        }

        public DataTable Update_RemarksEdit(string hhsid, string familymemid, string remarks)
        {
            SqlConnection con = Connections2.GetAPRRPACKAGEConnection();
            DataTable dtInsertTicketdetails = new DataTable();
            try
            {

                SqlCommand cmd = new SqlCommand("Update_Ses_Surveydata_FamilyRemarks", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@HHSID", hhsid);
                cmd.Parameters.AddWithValue("@FamilyMemberID", familymemid);
                cmd.Parameters.AddWithValue("@Remarks", remarks);


                con.Open();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dtInsertTicketdetails);
                return dtInsertTicketdetails;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable Update_Habitation_SchemeGenerateDetails(string rblscheduledarea, string rbldisplacedarea, string userid, string habitationid)
        {
            SqlConnection con = Connections2.GetAPRRPACKAGEConnection();
            DataTable dtSchemeGeneratedetails = new DataTable();
            try
            {

                SqlCommand cmd = new SqlCommand("Update_Habitation_SchemeGeneration", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IsScheduledArea", rblscheduledarea);
                cmd.Parameters.AddWithValue("@Displacedflag", rbldisplacedarea);
                cmd.Parameters.AddWithValue("@createdBy", userid);
                cmd.Parameters.AddWithValue("@habitationid", habitationid);

                con.Open();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dtSchemeGeneratedetails);
                return dtSchemeGeneratedetails;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public DataTable update_Deletion(string ID, string aadhar, string subdivision, string extent)
        {
            SqlConnection con = Connections2.GetAPRRPACKAGEConnection();
            DataTable dtSchemeGeneratedetails = new DataTable();
            try
            {

                SqlCommand cmd = new SqlCommand("Deletion_Mobile_structureandtrees", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@uniqueID", ID);
                cmd.Parameters.AddWithValue("@Aadhar", aadhar);
                cmd.Parameters.AddWithValue("@RSR_SubDivision", subdivision);
                cmd.Parameters.AddWithValue("@Extent", extent);

                con.Open();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dtSchemeGeneratedetails);
                return dtSchemeGeneratedetails;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable GetUserTokenValidationWarning(string userid)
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
                cmd.CommandText = "Get_user_Token_Validation_Warning";
                cmd.Parameters.AddWithValue("@userID", userid);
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

        public DataTable UpdateUserTokenValidationWarning(string userid)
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
                cmd.CommandText = "Update_user_Token_Validity_Warning";
                cmd.Parameters.AddWithValue("@userID", userid);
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

        public DataTable Update_PetitionByTahsildar(string PetitionID, string PetitionHhsid, string PetitionHabitationID, string ISApprovedRejected, string TahRemarks, string TahIPAddress, string userid)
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
            DataTable dtpetition = new DataTable();
            try
            {

                SqlCommand cmd = new SqlCommand("Approve_PetitionByTahsildar", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@PetitionID", PetitionID);
                cmd.Parameters.AddWithValue("@Petition_HHSID", PetitionHhsid);
                cmd.Parameters.AddWithValue("@Petition_HabitationID", PetitionHabitationID);
                cmd.Parameters.AddWithValue("@Is_Approved_Rejected", ISApprovedRejected);
                cmd.Parameters.AddWithValue("@TahRemarks", TahRemarks);
                cmd.Parameters.AddWithValue("@TahIPAddress", TahIPAddress);
                cmd.Parameters.AddWithValue("@createdby", userid);


                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dtpetition);
                return dtpetition;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }
        }
        #region Sesdataforrroficerrpt
        public DataTable GetDist_Sesdata()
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
                cmd.CommandText = "Get_DistrictsMaster";
                // cmd.Parameters.AddWithValue("@ProjectID", ProjectID);did
                // cmd.Parameters.AddWithValue("@userID", userid);
                //if (did == "")
                //{
                //    cmd.Parameters.AddWithValue("@did", DBNull.Value);
                //}
                //else
                //{
                //    cmd.Parameters.AddWithValue("@did", did);
                //}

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

        public DataTable Update_PetitionByrro(string PetitionID, string PetitionHhsid, string PetitionHabitationID, string ISApprovedRejected, string TahRemarks, string TahIPAddress, string userid)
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
            DataTable dtpetition = new DataTable();
            try
            {

                SqlCommand cmd = new SqlCommand("Approve_PetitionByRRO", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@PetitionID", PetitionID);
                cmd.Parameters.AddWithValue("@Petition_HHSID", PetitionHhsid);
                cmd.Parameters.AddWithValue("@Petition_HabitationID", PetitionHabitationID);
                cmd.Parameters.AddWithValue("@Is_Approved_Rejected", ISApprovedRejected);
                cmd.Parameters.AddWithValue("@RRORemarks", TahRemarks);
                cmd.Parameters.AddWithValue("@RROIPAddress", TahIPAddress);
                cmd.Parameters.AddWithValue("@createdby", userid);

                // con.Open();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dtpetition);
                return dtpetition;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }
        }
        //GetbrowndataCount
        public DataTable GetbrowndataCount(int did, int mid, int ProjectID, DateTime? date)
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
                cmd.CommandText = "Get_BrownData_Habitation_wise_Cnt";
                cmd.Parameters.AddWithValue("@date",date);
                cmd.Parameters.AddWithValue("@did", did);
                cmd.Parameters.AddWithValue("@mid", mid);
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

        //GetbrowndataCount
        public DataTable GetbrowndataCount(string did, string mid, string village)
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
                cmd.CommandText = "Get_Updated_Award_List_Sort_Details";                
                cmd.Parameters.AddWithValue("@did", did);
                cmd.Parameters.AddWithValue("@mid", mid);
                cmd.Parameters.AddWithValue("@vid", village);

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

        //GetOldDatabrowndataCount
        public DataTable GetOldDatabrowndata(string did, string mid,string village)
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
                cmd.CommandText = "Get_Updated_Award_List_Details";             
                cmd.Parameters.AddWithValue("@did", did);
                cmd.Parameters.AddWithValue("@mid", mid);
                cmd.Parameters.AddWithValue("@vid", village);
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
        //GetbrowndataView
        public DataTable GetbrowndataView(string Sno)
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
                cmd.CommandText = "Get_Award_Duplicate_view";
               cmd.Parameters.AddWithValue("@Sno", Sno);               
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

        public DataTable Getbrowndatauserwise(string userid)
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
                cmd.CommandText = "Get_BrownEntryData_LoginUser";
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

        public DataTable Get_PA_BrownDataDashboard(int did, int mid)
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
                cmd.CommandText = "Get_BrownData_PA";
                cmd.Parameters.AddWithValue("@did", did);
                cmd.Parameters.AddWithValue("@mid", mid);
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
        public DataSet Getbrowndatahabitationwise(string hid,string mandalid)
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
                cmd.CommandText = "Get_BrownEntryData_HabitaionsWise";
                cmd.Parameters.AddWithValue("@HabitationName", hid);
                cmd.Parameters.AddWithValue("@mandalid", mandalid);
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

        public DataSet Get_BrownEntryData_HabitaionsWise_PA(string hid)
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
                cmd.CommandText = "Get_BrownEntryData_HabitaionsWise_PA";
                cmd.Parameters.AddWithValue("@HabitationName", hid);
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

        public bool DeleteProject(int rowid)
        {
            using (SqlConnection con = Connections2.GetConnection())
            {
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }
                if (!con.Database.Equals("APRR_Packages"))
                {
                    con.ChangeDatabase("APRR_Packages");
                }

                using (SqlCommand cmd = new SqlCommand("Delete_RR_Scheme_Physical_Uploads", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@rowid", rowid);

                    int rowsAffected = cmd.ExecuteNonQuery();

                    return rowsAffected > 0;
                }
            }
        }

        public DataTable brownreport(int did, int mid, string HabitationName)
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
                cmd.CommandText = "Get_Browndata_Details_Report";
                cmd.Parameters.AddWithValue("@did", did);
                cmd.Parameters.AddWithValue("@mid", mid);
                cmd.Parameters.AddWithValue("@HabitationName", HabitationName);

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


        public DataTable uploadGetSchemes(string userid)
        {

            SqlConnection con = Connections2.GetAPRRPACKAGEConnection();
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
                cmd.CommandText = "Get_RR_Scheme_Physical_Uploads";
                cmd.Parameters.AddWithValue("@CreatedBy", userid);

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


        public DataTable uploadSchemes(string habitation, string Distict, string Mandal, string ProjectName, string uploadflist, string CreatedBy, string Subject)
        {

            SqlConnection con = Connections2.GetAPRRPACKAGEConnection();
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
                cmd.CommandText = "Insert_RR_Scheme_Physical_Uploads";
                cmd.Parameters.AddWithValue("@HabitaionID", habitation);
                cmd.Parameters.AddWithValue("@did", Distict);
                cmd.Parameters.AddWithValue("@mid", Mandal);
                cmd.Parameters.AddWithValue("@ProjectName", ProjectName);
                cmd.Parameters.AddWithValue("@Upload_FilePath", uploadflist);
                cmd.Parameters.AddWithValue("@CreatedBy", CreatedBy);
                cmd.Parameters.AddWithValue("@Subject", Subject);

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

        public DataTable Insertcutoffdetails1(string HabitationName, DataTable uploadFilesBrownData)
        {
            DataTable resultTable = new DataTable();
            using (SqlConnection con = Connections2.GetConnection())
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();

                if (!con.Database.Equals("APRR_Packages"))
                    con.ChangeDatabase("APRR_Packages");

                try
                {
                    using (SqlCommand cmd = new SqlCommand("Insert_Cutoff_UploadFiles", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandTimeout = 300;

                        cmd.Parameters.AddWithValue("@HabitationName", HabitationName);

                        SqlParameter tvpParam = cmd.Parameters.AddWithValue("@UploadFiles_Browndata", uploadFilesBrownData);
                        tvpParam.SqlDbType = SqlDbType.Structured;
                        tvpParam.TypeName = "dbo.type_Insert_Cutoff_UploadFiles_Browndata";

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(resultTable);
                        }
                    }
                }
                catch (SqlException ex)
                {
                    throw ex;
                }
                catch (Exception ex)
                {
                    throw ex;
                }
                finally
                {
                    if (con.State == ConnectionState.Open)
                        con.Close();
                }
            }
            return resultTable;
        }




        public DataTable Insertcutoffdetails(string awarddtoff,string award, string HabitationName, string PN_CutOfDate, string RR_Sechema_FilePath, string Seven_Tables_FilePath, string Annuexurs_FilePath, string RRAward_FilePath, string Remarks, string CreatedBy, string Tokenid, string keyid, string signedtext, string hashcode, string strcolonymap, string strpdflist)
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
                cmd.CommandText = "Insert_Cutoff_UploadFiles";
                cmd.Parameters.AddWithValue("@HabitationName", HabitationName);
                cmd.Parameters.AddWithValue("@PN_CutOfDate", PN_CutOfDate);
                cmd.Parameters.AddWithValue("@awarddtoff", awarddtoff);
                cmd.Parameters.AddWithValue("@AwardNo", award);

                if (strcolonymap == "")
                {
                    cmd.Parameters.AddWithValue("@Upload_Colony_Map", DBNull.Value);

                }
                else
                {
                    cmd.Parameters.AddWithValue("@Upload_Colony_Map", strcolonymap);
                }
                if (strpdflist == "")
                {
                    cmd.Parameters.AddWithValue("@Upload_PDFList", DBNull.Value);

                }
                else
                {
                    cmd.Parameters.AddWithValue("@Upload_PDFList", strpdflist);
                }
                if (RR_Sechema_FilePath == "")
                {
                    cmd.Parameters.AddWithValue("@RR_Sechema_FilePath", DBNull.Value);

                }
                else
                {
                    cmd.Parameters.AddWithValue("@RR_Sechema_FilePath", RR_Sechema_FilePath);
                }
                if (Seven_Tables_FilePath == "")
                {
                    cmd.Parameters.AddWithValue("@Seven_Tables_FilePath", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@Seven_Tables_FilePath", Seven_Tables_FilePath);

                }
                if (Annuexurs_FilePath == "")
                {
                    cmd.Parameters.AddWithValue("@Annuexurs_FilePath", DBNull.Value);

                }
                else
                {
                    cmd.Parameters.AddWithValue("@Annuexurs_FilePath", Annuexurs_FilePath);
                }
                if (RRAward_FilePath == "")
                {
                    cmd.Parameters.AddWithValue("@RRAward_FilePath", DBNull.Value);

                }
                else
                {
                    cmd.Parameters.AddWithValue("@RRAward_FilePath", RRAward_FilePath);
                }
                cmd.Parameters.AddWithValue("@Remarks", Remarks);
                cmd.Parameters.AddWithValue("@CreatedBy", CreatedBy);
                if (Tokenid == "")
                {
                    cmd.Parameters.AddWithValue("@Tokenid", DBNull.Value);

                }
                else
                {
                    cmd.Parameters.AddWithValue("@Tokenid", Tokenid);
                }
                if (keyid == "")
                {
                    cmd.Parameters.AddWithValue("@keyid", DBNull.Value);

                }
                else
                {
                    cmd.Parameters.AddWithValue("@keyid", keyid);
                }
                if (signedtext == "")
                {
                    cmd.Parameters.AddWithValue("@signedtext", DBNull.Value);

                }
                else
                {
                    cmd.Parameters.AddWithValue("@signedtext", signedtext);

                }
                if (hashcode == "")
                {
                    cmd.Parameters.AddWithValue("@hashcode", DBNull.Value);

                }
                else
                {
                    cmd.Parameters.AddWithValue("@hashcode", hashcode);
                }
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
    }


}
public class PetitionHeadMemberDetails
{
    public string PetitionID { get; set; }
    public string PetitionHabitationID { get; set; }
    public string ClusterId { get; set; }
    public string PetitionHHSID { get; set; }
    public string FamilyMemberName { get; set; }
    public string FamilyMemberAadhar { get; set; }
    public string FamilyMembeRelationtoHead { get; set; }
    public string CreatedBy { get; set; }


}

public class PetitionInvitation
{
    public string PetitionID { get; set; }
    public string PetitionHabitationID { get; set; }
    public string ClusterID { get; set; }
    public string PetitionHHSID { get; set; }
    public string PetitionAadhar { get; set; }
    public string PetitionName { get; set; }
    public string PetitionRemarks { get; set; }
    public string PetitionSupportingDoc { get; set; }
    public string CreatedBy { get; set; }
    public string Isentirefamily { get; set; }
}
public class Updatedetailsbyhhsid
{
    public string hhsid { get; set; }
    public string familymemid { get; set; }
}
public class savepolavaramdetailsbyhhsid
{
    //public string districtid { get; set; }
    //public string mandalid { get; set; }
    //public string villageid { get; set; }
    public string sachivalayamcode { get; set; }
    public string clusterid { get; set; }
    public string clustername { get; set; }
    public string hhsid { get; set; }
}

public class saveSesdetailsbyhhsid
{
    //public string districtid { get; set; }
    //public string mandalid { get; set; }
    //public string villageid { get; set; }
    public string sachivalayamcode { get; set; }
    public string clusterid { get; set; }
    public string clustername { get; set; }
    public string hhsid { get; set; }
}
public class Addmenuoptions
{
    public string RoleID { get; set; }
    public string optionname { get; set; }
    public string groupname { get; set; }
    public string url { get; set; }
    public string module { get; set; }
    public string submodule { get; set; }

}
public class addmenu
{
    public string ID { get; set; }
    public string aadhar { get; set; }
    public string subdivision { get; set; }
    public string extent { get; set; }


}

public class Userlogin
{
    public string UserId { get; set; }
    public string IPadress { get; set; }
    public string BrowserName { get; set; }
    public string BrowserVersion { get; set; }

}
public class Pshabitation
{
    public string districtid { get; set; }
    public string mandalid { get; set; }
    public string villageid { get; set; }
    public string sachivalayamid { get; set; }
    public string habitationname { get; set; }
    public string clusterid { get; set; }
    public string clustername { get; set; }
    public string createdby { get; set; }
}
public class Intigrationamaravathi
{
    public string MANDAL_NAME { get; set; }
    public string SACHIVALAYAM_CODE { get; set; }
    public string HABITATION_NAME { get; set; }
    public string HOSEHOLD_ID { get; set; }
    public string Name { get; set; }
    public string GENDER { get; set; }
    public string AADHAR { get; set; }
    public string DOB { get; set; }
    public string Age { get; set; }
    public string CASTE { get; set; }
    public string SUB_CASTE { get; set; }
    public string RC_NO { get; set; }
    public string OCCUPATION { get; set; }
    public string RELATION { get; set; }
    public string EDUCATION_QUALIFICATION { get; set; }
    public string PHONE_NUMBER { get; set; }
    public string NAME_OF_BANK { get; set; }
    public string NAME_OF_BANK_BRANCH { get; set; }
    public string BANK_ACCOUNT { get; set; }
    public string IFSC { get; set; }
    public string FATHER_NAME { get; set; }
    public string MOTHER_NAME { get; set; }
    public string FAMILY_REMARKS { get; set; }
    public string panchayat_dr_no { get; set; }
    public string house_tax_assessment_no { get; set; }
    public string electricity_consumer_no { get; set; }
    public string house_condition { get; set; }
    public string annual_income_family { get; set; }
    public string house_file { get; set; }
    public string petty_kirana_file { get; set; }
    public string cattleshed_file { get; set; }
    public string kitchen_file { get; set; }
    public string toilets_file { get; set; }
    public string trees_file { get; set; }
    public string anyotherassets_file { get; set; }
    public string house_tax_assessment_nofile { get; set; }
    public string electricity_consumer_nofile { get; set; }
    public string house_tax_assessment_nostatus2 { get; set; }
    public string house_tax_assessment_nostatus3 { get; set; }
    public string house_tax_assessment_nostatus4 { get; set; }
    public string CreatedBy { get; set; }
    public string id { get; set; }
    public string CLUSTER_ID { get; set; }
    public string CLUSTER_NAME { get; set; }
    public string VOLUNTEER_NAME { get; set; }
    public string VOLUNTEER_MOBILE { get; set; }

    public string SACHIVALAYAM_NAME { get; set; }
}
public class IntigrationamaravathiHHSDocs
{
    public string id { get; set; }
    public string HOSEHOLD_ID { get; set; }
    public string FAMILY_DETAILS { get; set; }
    public string AADHAR { get; set; }
    public string aadharimage { get; set; }
    public string ration_card_file { get; set; }
    public string passportfile { get; set; }
    public string voteridfile { get; set; }
    public string drivinglicencefile { get; set; }
    public string marriagecirtificateimg { get; set; }
    public string persondesibilityfile { get; set; }
    public string schooltcfile { get; set; }
    public string school_marklist { get; set; }
    public string caste_certificate { get; set; }
    public string pancardfile { get; set; }
    public string divorce_certificate { get; set; }
    public string bank_details_file { get; set; }
    public string other_study_cirtificate_file { get; set; }
    public string back_ration_card_file { get; set; }

    public string CreatedBy { get; set; }
}
public class IntigrationamaravathiHHSCattle
{
    public string HHSID { get; set; }
    public string cattle_nm { get; set; }
    public string ctid { get; set; }
    public string a_id { get; set; }
    public string cattle_count { get; set; }
    public string CreatedBy { get; set; }
}
public class HHS_save_params
{
    public string MemberID { get; set; }
    public string HHID { get; set; }
    public string CITIZEN_NAME { get; set; }
    public string DOB_DT { get; set; }
    public string UID_NUM { get; set; }
    public string createdby { get; set; }
    public string Remarks { get; set; }
    public string districtid { get; set; }
    public string mandalID { get; set; }
    public string villageID { get; set; }
    //public string Project_ID { get; set; }
    // public string Requisition_ID { get; set; }
    // public string PNID { get; set; }
    // public string PN_Date { get; set; }
}
public class UserReg_Params
{
    //  Registration_ID,Agent_Dept_Name,Project_Name,Department_Type_ID,Department_Category_ID,Authorized_Person_Name,  
    //  Designation,Email,Mobile,DNo_Street,Village,Mandal,District,[State],PinCode,IPAddress,File_Path,File_Size,Dept_Ctg_Other_Name

    public string RegistrationID { get; set; }

    public string Project_Category { get; set; }
    public string Project_Sub_Category { get; set; }
    public string Agent_Dept_Name { get; set; }
    public string Project_Name { get; set; }
    public string Department_Type_ID { get; set; }
    public string Department_Category_ID { get; set; }
    public string Authorized_Person_Name { get; set; }
    public string Designation { get; set; }
    public string Email { get; set; }
    public string Mobile { get; set; }
    public string DNo_Street { get; set; }
    public string Village { get; set; }
    public string Mandal { get; set; }
    public string District { get; set; }
    public string State { get; set; }
    public string PinCode { get; set; }
    public string IPAddress { get; set; }
    //@File_Path nvarchar(max),  @File_Size int
    public string File_Path { get; set; }
    public string File_Size { get; set; }
    public string Dept_Ctg_Other_Name { get; set; }


    public string Govt_Name_Sec { get; set; }
    public string Govt_Designation { get; set; }
    public string Govt_Mobile_No { get; set; }
    public string Govt_Confirm_Mobile { get; set; }
    public string Govt_Mail_ID { get; set; }
    public string Govt_Confirm_Mail { get; set; }

    public string Department { get; set; }

    //@Govt_Name_Sec varchar(75)
    //@Govt_Designation varchar(50)
    //@Govt_Mobile_No varchar(15)
    //@Govt_Confirm_Mobile varchar(15)
    //@Govt_Mail_ID varchar(75)
    //@Govt_Confirm_Mail varchar(75)



}

#region SIA params 


public class SIAExemption_Params
{

    //ProjectId,UploadLetterForSIAExemption,Remarks,CreatedBy,CreatedDate,UpdatedBY,UpdatedDate,SystemIP
    public string ProjectId { get; set; }
    public string UploadLetterForSIAExemption { get; set; }
    public string Remarks { get; set; }
    public string CreatedBy { get; set; }
    //public string CreatedDate { get; set; }
    public string UpdatedBY { get; set; }
    public string UpdatedDate { get; set; }
    public string SystemIP { get; set; }
    public string ApplicationNumber { get; set; }

    public string Gramasabharesolution { get; set; }
    public string SIAFinalreport { get; set; }
    public string Expertcommitteereport { get; set; }
    public string Status { get; set; }
}


public class SIANonExemption_Params
{

    //ProjectId,UploadLetterForSIAExemption,Remarks,CreatedBy,CreatedDate,UpdatedBy,UpdatedDate,SystemIP

    public string ProjectId { get; set; }
    public string UploadLetterForSIAExemption { get; set; }
    public string Remarks { get; set; }
    public string CreatedBy { get; set; }
    //public string CreatedDate { get; set; }
    public string UpdatedBY { get; set; }
    public string UpdatedDate { get; set; }
    public string SystemIP { get; set; }
    public string ApplicationNumber { get; set; }

}
#endregion


public class Form6A_Params
{

    //  @ProjectID  ,@RC_No   ,@Date   ,@SummaryOfSocialImpactAssessmentRTP   ,@NoOFLandAcquisition  ,@ReasonsForDisplacement  
    //@Saction_43_1ActJCAdminstratorIssused   ,@Saction_43_1ActJCAdminstratorIssused_Date   ,@IsLandAcquiredProvisionsSaction_40Act  
    //@UnderSubSaction_4OF40Act_DC   ,getdate(),@CreatedBy  ,@SystemIp
    public string ProjectID { get; set; }
    public string RC_No { get; set; }
    public string Date { get; set; }
    public string SummaryOfSocialImpactAssessmentRTP { get; set; }
    public string NoOFLandAcquisition { get; set; }
    public string ReasonsForDisplacement { get; set; }
    public string Saction_43_1ActJCAdminstratorIssused { get; set; }
    public string Saction_43_1ActJCAdminstratorIssused_Date { get; set; }
    public string IsLandAcquiredProvisionsSaction_40Act { get; set; }
    public string UnderSubSaction_4OF40Act_DC { get; set; }
    public string SystemIp { get; set; }
    public string CreatedBy { get; set; }
    public string ApplicationNo { get; set; }
}
public class FormParamsB
{
    public string ProjectName { get; set; }
    public string RequisitionId { get; set; }
    public string DistId { get; set; }
    public string ProjectID { get; set; }
    public string PnID { get; set; }
    public string PnExtent { get; set; }
    public string PnDate { get; set; }
    public string DeterminationOfMarketValueby { get; set; }
    public string LandParcel { get; set; }
    public string LandParcelSurveyNo { get; set; }
    public string EnquiryDateofObjection { get; set; }
    public string Time { get; set; }
    public string Place { get; set; }
    public string CreatedBy { get; set; }
    public DataTable Form6BTable { get; set; }
}

public class AwardEnquiryNoticeParams
{
    public string DistrictID { get; set; }
    public string ProjectID { get; set; }
    public string RequisitionId { get; set; }
    public string ProjectName { get; set; }

    public string PNID { get; set; }
    public string DDID { get; set; }
    public string DDExtent { get; set; }
    public string DDDate { get; set; }
    public string DeterminationOfMarketValueby { get; set; }
    public string LandParcel { get; set; }
    public string LandParcelSurveyNo { get; set; }

    public string EnquiryDateofObjection { get; set; }
    public string EnquiryTime { get; set; }
    public string EnquiryPlace { get; set; }
    public DataTable AwardEnquiryNoticeTable { get; set; }
    public string CreatedBy { get; set; }
}
public class PossessionHandedParams
{
    public string DistrictID { get; set; }
    public string ProjectID { get; set; }
    public string RequisitionId { get; set; }
    public string ProjectName { get; set; }
    public string PNID { get; set; }
    public string DDID { get; set; }
    public string AwardNo { get; set; }
    public string DDExtent { get; set; }
    public string DDDate { get; set; }

    public string DateofPossession { get; set; }
    public string PossessionHandedDocument { get; set; }
    public string NameofRequisitionDepartment { get; set; }
    public string NameofAuthorizedOfficerName { get; set; }
    public string Designation { get; set; }
    public DataTable PossessionHandedOverTable { get; set; }
    public string CreatedBy { get; set; }
}

public class PossessionTakenUpdate
{
    public string Landtype { get; set; }
    public string ProjectId { get; set; }
    public string Req_id { get; set; }
    public string PNID { get; set; }
    public string DDID { get; set; }
    public string AwardNo { get; set; }
    public string Possessiontakendate { get; set; }
    public string possessionName { get; set; }
    public string possessionDesignation { get; set; }

    public DataTable Type_Possession_Taken_Update { get; set; }
}

public class FormIXParams
{
    public string NoticePublished { get; set; }
    public string NoticeIssued { get; set; }

    public string LandType { get; set; }
    public byte[] QRimgbyte { get; set; }
    public string Land_Parcel_SurveyNo { get; set; }
    public DataTable ADT { get; set; }

    public string AwardNo { get; set; }
    public string DistID { get; set; }
    public string ProjectID { get; set; }
    public string Created_by { get; set; }
    public string RequisitionNo { get; set; }
    public string PNID { get; set; }
    public string DDID { get; set; }
    public string RCNo { get; set; }
    public string RCDate { get; set; }

    public string LandAcqcaseNo { get; set; }
    public string LandAcqdate { get; set; }
    public string GazetteNo { get; set; }
    public string GazetteNoDate { get; set; }
    public string Newspaper1 { get; set; }
    public string Newspaper2 { get; set; }
    public string Localpublication { get; set; }
    public string Newspaper1Date { get; set; }
    public string Newspaper2Date { get; set; }
    public string LocalpublicationDate { get; set; }
    public string Abatementpaid { get; set; }
    public string AbatementDate { get; set; }
    public string PossisionDate { get; set; }

    public string Remarks { get; set; }
    public string COLFilepath { get; set; }
    public string APPORTIONMENT { get; set; }

    public string LARR_Authority_Section_64_LARR_Act { get; set; }
    public string LARR_Authority_Section_64_LARR_Act_Referred { get; set; }
    public string LARR_Authority_Section_77_LARR_Act { get; set; }
    public string LARR_Authority_Section_77_LARR_Act_Payment { get; set; }
    public string LARR_Authority_Section_77_LARR_Act_Name_Address { get; set; }
    public string LARR_Authority_Section_77_LARR_Act_Amount_Deposited { get; set; }
    public string LARR_Authority_Section_77_LARR_Act_Reference_Deposit { get; set; }
    public string Land_Land_Schedule_2_2_RFCT_LARR_Act { get; set; }
    public string Land_Land_being_Acquired_Village { get; set; }
    public string Land_Land_being_Acquired_Mandal { get; set; }
    public string Land_Land_being_Acquired_District { get; set; }
    public string Land_Land_being_Acquired_SurveyNo { get; set; }
    public string Land_Land_being_Acquired_Extent { get; set; }
    public string Land_Land_Provided_Village { get; set; }
    public string Land_Land_Provided_Mandal { get; set; }
    public string Land_Land_Provided_District { get; set; }
    public string Land_Land_Provided_SurveyNo { get; set; }
    public string Land_Land_Provided_Extent { get; set; }
    public string Developed_Land_Schedule_2_3_RFCT_LARR_Act { get; set; }
    public string Developed_Land_being_Acquired_Village { get; set; }
    public string Developed_Land_being_Acquired_Mandal { get; set; }
    public string Developed_Land_being_Acquired_District { get; set; }
    public string Developed_Land_being_Acquired_SurveyNo { get; set; }
    public string Developed_Land_being_Acquired_Extent { get; set; }
    public string Developed_Land_Offered_Village { get; set; }
    public string Developed_Land_Offered_Mandal { get; set; }
    public string Developed_Land_Offered_District { get; set; }
    public string Developed_Land_Offered_SurveyNo { get; set; }
    public string Developed_Land_Offered_Extent { get; set; }

    public string Land_Land_being_Acquired_East { get; set; }
    public string Land_Land_being_Acquired_West { get; set; }
    public string Land_Land_being_Acquired_North { get; set; }
    public string Land_Land_being_Acquired_South { get; set; }

    public string Land_Land_Provided_East { get; set; }
    public string Land_Land_Provided_West { get; set; }
    public string Land_Land_Provided_North { get; set; }
    public string Land_Land_Provided_South { get; set; }
    public string Developed_Land_being_Acquired_East { get; set; }
    public string Developed_Land_being_Acquired_West { get; set; }
    public string Developed_Land_being_Acquired_North { get; set; }
    public string Developed_Land_being_Acquired_South { get; set; }
    public string Developed_Land_Offered_East { get; set; }
    public string Developed_Land_Offered_West { get; set; }
    public string Developed_Land_Offered_North { get; set; }
    public string Developed_Land_Offered_South { get; set; }




    //,@Land_Land_being_Acquired_East nvarchar(500)=null
    //,@Land_Land_being_Acquired_West nvarchar(500)=null
    //,@Land_Land_being_Acquired_North nvarchar(500)=null
    //,@Land_Land_being_Acquired_South nvarchar(500)=null  
    //,@Land_Land_Provided_East nvarchar(500)=null
    //,@Land_Land_Provided_West nvarchar(500)=null
    //,@Land_Land_Provided_North nvarchar(500)=null
    //,@Land_Land_Provided_South nvarchar(500)=null
    //,@Developed_Land_being_Acquired_East nvarchar(500)=null
    //,@Developed_Land_being_Acquired_West nvarchar(500)=null
    //,@Developed_Land_being_Acquired_North nvarchar(500)=null
    //,@Developed_Land_being_Acquired_South nvarchar(500)=null 
    //,@Developed_Land_Offered_East nvarchar(500)=null
    //,@Developed_Land_Offered_West nvarchar(500)=null
    //,@Developed_Land_Offered_North nvarchar(500)=null
    //,@Developed_Land_Offered_South nvarchar(500)=null



}

public class SchemaDocs
{




    public string DistID { get; set; }
    public string MandalID { get; set; }
    public string VillageID { get; set; }
    public string HabitationID { get; set; }
    public string ProjectID { get; set; }
    public string Created_by { get; set; }
    public string RequisitionNo { get; set; }
    public string PNID { get; set; }
    public string Scheme_Proforma { get; set; }
    public string Scheme_tables { get; set; }
    public string Annexure_1 { get; set; }
    public string Annexure_2 { get; set; }
    public string Annexure_3 { get; set; }
    public string Annexure_4 { get; set; }
    public string Annexure_5 { get; set; }
    public string Annexure_6 { get; set; }
    public string Annexure_7 { get; set; }
    public string DraftRR_Scheme { get; set; }
    public string Gramsabharesolution { get; set; }
    public string Remarks { get; set; }

    public string Status { get; set; }

}
public class PublishedDetailsParams
{
    public string DistID { get; set; }
    public string ProjectID { get; set; }
    public string RequisitionNo { get; set; }
    public string PNID { get; set; }
    public string DDID { get; set; }
    public string UploadPublicDeclaration { get; set; }
    public string DateOfDeclarationPublished { get; set; }

    public string OfficialGazette { get; set; }

    public string GazetteNo { get; set; }
    public string OfficialGazetteDateOfPublication { get; set; }
    public string OfficialUploadSupportingProof { get; set; }

    public string NewsPaper { get; set; }
    public string NameofNewspaper1 { get; set; }
    public string Newspaper1DateofPublication { get; set; }
    public string Newspaper1UploadSupportingProof { get; set; }
    public string NameofNewspaper2 { get; set; }
    public string Newspaper2DateofPublication { get; set; }
    public string Newspaper2UploadSupportingProof { get; set; }
    public string LocalityPublication { get; set; }
    public string Locality { get; set; }
    public string LocalityPublicationNo { get; set; }
    public string LocalityDateofPublication { get; set; }
    public string LocalityUploadSupportingProof { get; set; }
    public string Website { get; set; }
    public string NameOftheWebsbite { get; set; }
    public string WebsiteDateofPublication { get; set; }
    public string WebsiteUploadSupportingProof { get; set; }
    public string AffectedArea { get; set; }
    public string PublishedManner { get; set; }
    public string AffectedAreaDateofPublication { get; set; }
    public string AffctedAreaUploadSupportingProof { get; set; }
    public string Created_By { get; set; }


}
public class PNPublishedDetailsParams
{
    public string DistID { get; set; }
    public string ProjectID { get; set; }
    public string RequisitionNo { get; set; }
    public string PNID { get; set; }
    public string DDID { get; set; }
    public string UploadPublicDeclaration { get; set; }
    public string DateOfDeclarationPublished { get; set; }

    public string OfficialGazette { get; set; }

    public string GazetteNo { get; set; }
    public string OfficialGazetteDateOfPublication { get; set; }
    public string OfficialUploadSupportingProof { get; set; }

    public string NewsPaper { get; set; }
    public string NameofNewspaper1 { get; set; }
    public string Newspaper1DateofPublication { get; set; }
    public string Newspaper1UploadSupportingProof { get; set; }
    public string NameofNewspaper2 { get; set; }
    public string Newspaper2DateofPublication { get; set; }
    public string Newspaper2UploadSupportingProof { get; set; }
    public string LocalityPublication { get; set; }
    public string Locality { get; set; }
    public string LocalityDateofPublication { get; set; }
    public string LocalityUploadSupportingProof { get; set; }
    public string Website { get; set; }
    public string NameOftheWebsbite { get; set; }
    public string WebsiteDateofPublication { get; set; }
    public string WebsiteUploadSupportingProof { get; set; }
    public string AffectedArea { get; set; }
    public string PublishedManner { get; set; }
    public string AffectedAreaDateofPublication { get; set; }
    public string AffctedAreaUploadSupportingProof { get; set; }
    public string Created_By { get; set; }
}


public class DDEntryParams
{
    public string RCNo { get; set; }
    public string Date { get; set; }
    public string CreatedBy { get; set; }
    public string DistId { get; set; }
    public string PurposeofLandAcquisition { get; set; }
    public string ProjectID { get; set; }
    public string APPID { get; set; }
    public string PNID { get; set; }
}

public class LAO_Params
{
    //                @ProjectID varchar(50),//@DistrictID int,//@NameOFLAO  varchar(100),//@PresentWorkDesignation  varchar(100),//@PhoneNo  varchar(10),
    //@Conform_PhoneNO  varchar(10),//@E_Mail varchar(50),//@Conform_E_Mail varchar(50),//@CreatedBy Varchar(50),//@SyatemIP Varchar(50)
    // RequisitionNumber
    public string ProjectID { get; set; }
    public string RequisitionNumber { get; set; }
    public string DistrictID { get; set; }
    public string NameOFLAO { get; set; }
    public string PresentWorkDesignation { get; set; }
    public string PhoneNo { get; set; }
    public string Conform_PhoneNO { get; set; }
    public string E_Mail { get; set; }
    public string Conform_E_Mail { get; set; }
    public string CreatedBy { get; set; }
    public string SyatemIP { get; set; }
    public string Unq_UserId { get; set; }
}

public class UpdateLAO_Params
{

    public string IDK { get; set; }
    public string ProjectID { get; set; }

    public string DistId { get; set; }


    public string RequisitionNumber { get; set; }

    public string NameofLAO { get; set; }
    public string PresentWorkDesignation { get; set; }
    public string PhoneNO { get; set; }
    public string conform_Phoneno { get; set; }
    public string E_Mail { get; set; }
    public string Conform_E_Mail { get; set; }
    public string Updatedby { get; set; }
    public string SystemIP { get; set; }
    public string Unq_UserId { get; set; }
    //public string UpdateDate { get; set; }

}

public class AppointmentTahsildar_Params
{
    //                @ProjectID varchar(50),//@DistrictID int,//@NameOFLAO  varchar(100),//@PresentWorkDesignation  varchar(100),//@PhoneNo  varchar(10),
    //@Conform_PhoneNO  varchar(10),//@E_Mail varchar(50),//@Conform_E_Mail varchar(50),//@CreatedBy Varchar(50),//@SyatemIP Varchar(50)
    public string ProjectID { get; set; }
    public string ID { get; set; }
    public string RequisitionNumber { get; set; }
    public string DistrictID { get; set; }
    public string NameofTahsildar { get; set; }
    public string PresentWorkDesignation { get; set; }
    public string PhoneNo { get; set; }
    public string ConfirmPhoneNo { get; set; }
    public string EMail { get; set; }
    public string ConfirmEMail { get; set; }
    public string CreatedBy { get; set; }
    public string UpdatedBy { get; set; }
    //public DateTime? CreatedDate { get; set; }
    //public string UpdatedBy { get; set; }
    //public string UpdateDate { get; set; }
    public string SystemIP { get; set; }
    public string TAH_UserID { get; set; }
}



public class AppointmentDeputyTahsildar_Params
{
    //                @ProjectID varchar(50),//@DistrictID int,//@NameOFLAO  varchar(100),//@PresentWorkDesignation  varchar(100),//@PhoneNo  varchar(10),
    //@Conform_PhoneNO  varchar(10),//@E_Mail varchar(50),//@Conform_E_Mail varchar(50),//@CreatedBy Varchar(50),//@SyatemIP Varchar(50)
    public string ProjectID { get; set; }
    public string ID { get; set; }
    public string RequisitionNumber { get; set; }
    public string DistrictID { get; set; }
    public string NameofDeputyTahsildar { get; set; }
    public string PresentWorkDesignation { get; set; }
    public string PhoneNo { get; set; }
    public string ConfirmPhoneNo { get; set; }
    public string EMail { get; set; }
    public string ConfirmEMail { get; set; }
    public string CreatedBy { get; set; }
    public string UpdatedBy { get; set; }
    //public DateTime? CreatedDate { get; set; }
    //public string UpdatedBy { get; set; }
    //public string UpdateDate { get; set; }
    public string SystemIP { get; set; }
    public string DTAHUserID { get; set; }
}


public class Appointment_CO_Params
{
    //   @ProjectID  RequisitionNumber  DistrictID  NameoftheComputerOperator  PresentWorkingDesignation  PhoneNo varchar(100),    
    //ConfirmPhoneNO  Email  ConfirmEmail  CreatedBy  SystemIP

    public string IDK { get; set; }
    public string ProjectID { get; set; }
    // public string ID { get; set; }
    public string RequisitionNumber { get; set; }
    public string DistrictID { get; set; }
    public string NameoftheComputerOperator { get; set; }
    public string PresentWorkingDesignation { get; set; }
    public string PhoneNo { get; set; }
    public string ConfirmPhoneNO { get; set; }
    public string Email { get; set; }
    public string ConfirmEmail { get; set; }
    public string CreatedBy { get; set; }
    public string SystemIP { get; set; }
    public string UpdatedBy { get; set; }
    public string COUserId { get; set; }


}

public class Valuationparams
{
    public string DistrictID { get; set; }
    public string ProjectID { get; set; }
    public string RequisitionNo { get; set; }
    public string PNID { get; set; }
    public string DDID { get; set; }


}


//public DataTable Update_User_Details(string userid,string password)
//{

//    SqlConnection con = Connections2.GetConnection();
//    DataTable dthistory = new DataTable();
//    try
//    {
//        SqlCommand cmd = new SqlCommand();
//        cmd.CommandTimeout = 300;
//        cmd.CommandType = CommandType.StoredProcedure;
//        cmd.CommandText = "GET_SEQUENCE_NUMBER";
//        cmd.Parameters.AddWithValue("@TABLE_NAME", userid);
//        cmd.Connection = con;
//        con.Open();
//        SqlDataAdapter da = new SqlDataAdapter(cmd);
//        da.Fill(dthistory);
//        return dthistory;
//    }
//    catch (SqlException sqx)
//    {
//        throw sqx;
//    }
//    catch (Exception ex)
//    {
//        throw ex;
//    }
//    finally
//    {
//        if (con.State == ConnectionState.Open)
//        {
//            con.Close();
//        }
//    }

//}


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

public class FormX
{
    public string District { get; set; }
    public string Mandal { get; set; }
    public string village { get; set; }
    public string ProjectID { get; set; }
    public string NameOfTheProject { get; set; }
    public string Requisition { get; set; }
    public string PNID { get; set; }
    public string DDID { get; set; }
    public string RRSchemeID { get; set; }
    public string DateOfRRScheme { get; set; }
    public string GazettePublication { get; set; }
    public string DateOfGazettePublication { get; set; }
    public string fishingRights { get; set; }
    public string createdby { get; set; }
    public string Isactive { get; set; }

    public string DistName { get; set; }
    public string MandalName { get; set; }
    public string VillageName { get; set; }


}

public class FromXI
{
    //DistName MandalName HABITATION_NAME ConstructionOfHousing_Amount    Taxes_and_Provisions Remarks
    public string DistName { get; set; }
    public string MandalName { get; set; }
    public string HABITATION_NAME { get; set; }
    public string ConstructionOfHousing_Amount { get; set; }
    public string Taxes_and_Provisions { get; set; }
    public string Remarks { get; set; }
}

public class GetJs
{
    public string HHSID { get; set; }
    public string PDFID { get; set; }
    public string PDFHeadName { get; set; }
    public string NOOFFamilyMembers { get; set; }
    public string Gender { get; set; }
    public string Age { get; set; }
    public string SameLocation { get; set; }


}

//ProjectID,	RequisitionID,	PNID,	PNDate,	MemberID,	DistrictID,	MandalID,	VillageID,	HHID,	CITIZEN_NAME,	DOB_DT,	UID_NUM,
//IS_MRO_Conformed,	MRO_Conformed_Date,	MRO_USERID,	MRO_Remarks,	IS_PA_Conformed,	PA_Conformed_Date,	PA_USERID,	PA_Remarks
public class TestParams
{
    public string ProjectID { get; set; }

    public string RequistionID { get; set; }
    public string PNID { get; set; }
    public string PNDate { get; set; }
    public string MemberID { get; set; }
    public string HHID { get; set; }
    public string CitizenName { get; set; }
    public string DOB { get; set; }
    public string Unumber { get; set; }
    public string MROConformed { get; set; }
    public string MroDate { get; set; }
    public string MroUid { get; set; }
    public string Mroremarks { get; set; }
    public string PAconformed { get; set; }
    public string PAuid { get; set; }
    public string PARemarks { get; set; }
}
public class SESUnavailableParams
{
    public string ROWID { get; set; }
    public string Husb_Nam_wit_Surname { get; set; }
    public string Wife_Name_wit_Mother_Surname { get; set; }
    public string Details_of_Schol_Rec { get; set; }
    public string Supporting_Doc { get; set; }
    public string Date_Of_Birth { get; set; }
    public string Wet_Member_REG_Co_Op_Fs_Scty { get; set; }
    public string APL_BPL { get; set; }
    public string Wet_Name_inclded_Rationcrd_not { get; set; }
    public string If_Name_in_other_ration_crd { get; set; }
    public string Ration_cad_no { get; set; }
    public string Relation { get; set; }
    public string S_no_Record_Photo_tab { get; set; }
    public string Offer_for_developed_lnd { get; set; }
    public string Wet_BankAcc_Opertn { get; set; }
    public string Provisn_of_Housing_Unit_Displacemnt { get; set; }
    public string Land_for_land_surveyNo { get; set; }
    public string Wet_Cattleshed_existng_Hous_prems { get; set; }
    public string Wet_PDF_Major_SOn_Daughtr { get; set; }
    public string Vouters_lst_partnm_grms_oth { get; set; }
    public string Date_Of_Marriage { get; set; }
    public string Land_for_land_Extent { get; set; }
    public string Updated_userID { get; set; }
    public string Flag { get; set; }
    public string Details_of_Schol_Rec_illiterate { get; set; }
    public string Present_address { get; set; }
    public string BankName { get; set; }
    public string BranchName { get; set; }
    public string BankAccountno { get; set; }
    public string Ifsc { get; set; }
    public string LandForLand { get; set; }
}

