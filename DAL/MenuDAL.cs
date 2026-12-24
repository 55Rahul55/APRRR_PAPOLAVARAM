using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class MenuDAL
    {
        public DataSet GetROlebasedmultilevellinks(string RoleID, string ModuleID, string SubModuleID, string UserID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "GetRoleBasedLinks";
                cmd.Parameters.AddWithValue("@RoleID", RoleID);
                cmd.Parameters.AddWithValue("@ModuleID", ModuleID);
                cmd.Parameters.AddWithValue("@SubModuleID", SubModuleID);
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

        public long GetSequenceNumber(string TableName)
        {
            SqlConnection con = Connections2.GetConnection();
            SqlCommand cmd = new SqlCommand();

            if (!con.Database.Equals("APRR"))
            {
                con.ChangeDatabase("APRR");
            }
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }

            long seqNo = 0;
            string select = "EXEC GET_SEQUENCE_NUMBER '" + TableName + "'";
            cmd = con.CreateCommand();
            cmd.CommandText = select;


            try
            {
                seqNo = (long)cmd.ExecuteScalar();
            }
            catch (Exception ex)
            {
                // ex.Message.ToString();
            }
            finally
            {

                if (cmd != null)
                {
                    cmd.Dispose();
                }

                con.Close();
            }
            return seqNo;

        }
        public DataSet GetRequests(string DistID, string ProjectID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "APRR_Projects_Requisitions_Status";
                cmd.Parameters.AddWithValue("@DistID", DistID);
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

        #region AllDashboardRequests
        public DataSet GetCOLDashboardRequests(string DistID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "APRR_DashBord_COL";
                cmd.Parameters.AddWithValue("@DistID", DistID);
                //cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                cmd.Connection = con;
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }


        public DataSet GetDashboardRequestsStatelevel()
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "APRR_State_Level_Dashboard";
              
                cmd.Connection = con;
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }

        public DataSet GetProjectWiseApprovedPNs()
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Project_Wise_Approved_PNs";
                //cmd.Parameters.AddWithValue("@DistID", DistID);
                cmd.Connection = con;
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }

        public DataSet GetProjectWiseApprovedPNsHome()
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Project_Wise_Approved_PNs_Home";
                //cmd.Parameters.AddWithValue("@DistID", DistID);
                cmd.Connection = con;
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }

        public DataSet GetProjectWiseApprovedDDs()
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Project_Wise_Approved_DDs";
                //cmd.Parameters.AddWithValue("@DistID", DistID);
                cmd.Connection = con;
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }

        public DataSet GetProjectWiseApprovedDDsHome()
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Project_Wise_Approved_DDs_Home";
                //cmd.Parameters.AddWithValue("@DistID", DistID);
                cmd.Connection = con;
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }


        public DataSet GetProjectWiseApprovedPNsHomeScroll()
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Project_Wise_Approved_PNs_Home_TOP10";
                //cmd.Parameters.AddWithValue("@DistID", DistID);
                cmd.Connection = con;
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }

        public DataSet GetProjectWiseApprovedDDsHomeScroll()
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Project_Wise_Approved_DDs_Home_TOP10";
                //cmd.Parameters.AddWithValue("@DistID", DistID);
                cmd.Connection = con;
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }

        public DataSet GetJC_DashboardRequests(string DistID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "APRR_Dashbord_JC";
                cmd.Parameters.AddWithValue("@DistID", DistID);
                //cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                cmd.Connection = con;
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }
        public DataSet GetDRO_DashboardRequests(string DistID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "APRR_Dashbord_DRO";
                cmd.Parameters.AddWithValue("@DistID", DistID);
                //cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                cmd.Connection = con;
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }

        public DataSet GetLASUPT_DashboardRequests(string DistID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "APRR_Dashbord_LASUPT";
                cmd.Parameters.AddWithValue("@DistID", DistID);
                //cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                cmd.Connection = con;
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }

        public DataSet GetSA_DashboardRequests(string DistID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "APRR_Dashbord_SA";
                cmd.Parameters.AddWithValue("@DistID", DistID);
                //cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                cmd.Connection = con;
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }


        public DataSet GetCRRDashboardRequests(string DistID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "APRR_DashBord_COMM";
                // cmd.Parameters.AddWithValue("@DistID", DistID);
                //cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                cmd.Connection = con;
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }

        public DataSet GetLAODashboardRequests(string UserId)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "APRR_DashBord_LAO";
                cmd.Parameters.AddWithValue("@DistID", UserId);
                //cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                cmd.Connection = con;
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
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


        public DataSet GetRequestsPage(DashboardParams obj)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "APRR_Projects_Requisitions_Status";
                cmd.Parameters.AddWithValue("@DistID", obj.DistId);
                cmd.Parameters.AddWithValue("@ProjectID", obj.ProjectId);
                cmd.Connection = con;
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }
        public DataSet GetsurveyData()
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
                cmd.CommandText = "Get_Saved_SESData";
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
        public DataTable GetIneligibilityPDFRptData(string userId)
        {
            //SNo	HABITATION_NAME	PDFID	SACHIVALAYAM_CODE	HOUSEHOLD_ID	NAME	AADHAR	RATION_CARD	DATEOFBIRTH	GENDER ClusterID	PS_Remarks	MRO_Remarks            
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
                cmd.CommandText = "Get_Ineligible_PDFs";
                cmd.Parameters.AddWithValue("@userid", userId);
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

        public DataTable GetRROEligibePDFReport()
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
                cmd.CommandText = "RRO_ELIGIBILITY_REPORT";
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
    public class DashboardParams
    {
        public string DistId { get; set; }
        public string ProjectId { get; set; }
    }
    public class DashboardColumns
    {
        public string SNO { get; set; }
        public string ProjectName { get; set; }
        public string AgentDeptName { get; set; }
        public string DepartmentName { get; set; }
        public string EstimatedCostOfProject { get; set; }
        public string AreaAgriLand { get; set; }
        public string AreaNonAgriLand { get; set; }
        public string Date { get; set; }
        public string Status { get; set; }
    }
    public class CLDashboardColumns
    {
        public string SNO { get; set; }
        public string PNID { get; set; }
        public string DDID { get; set; }
        public string ProjectName { get; set; }

        public string DistrictName { get; set; }

        public string MandalName { get; set; }

        public string VillageName { get; set; }

        public string DateofPN { get; set; }

        public string AgentDeptName { get; set; }
        public string DepartmentName { get; set; }
        public string EstimatedCostOfProject { get; set; }
        public string AreaAgriLand { get; set; }
        public string AreaNonAgriLand { get; set; }
        public string Date { get; set; }
        public string Status { get; set; }

        public string Registrationid { get; set; }
        public string ProjectID { get; set; }
        public string URL { get; set; }



    }


    public class JCDashboardTableColumns
    {
        public string SNO { get; set; }
        public string ProjectName { get; set; }
        public string AgentDeptName { get; set; }
        public string DepartmentName { get; set; }
        public string EstimatedCostOfProject { get; set; }
        public string AreaAgriLand { get; set; }
        public string AreaNonAgriLand { get; set; }
        public string Date { get; set; }
        public string Status { get; set; }

        public string Registrationid { get; set; }
        public string ProjectID { get; set; }
        public string URL { get; set; }
    }
    public class DRODashboardTableColumns
    {
        public string SNO { get; set; }
        public string ProjectName { get; set; }
        public string AgentDeptName { get; set; }
        public string DepartmentName { get; set; }
        public string EstimatedCostOfProject { get; set; }
        public string AreaAgriLand { get; set; }
        public string AreaNonAgriLand { get; set; }
        public string Date { get; set; }
        public string Status { get; set; }

        public string Registrationid { get; set; }
        public string ProjectID { get; set; }
        public string URL { get; set; }
    }


    public class LASUPTDashboardTableColumns
    {
        public string SNO { get; set; }
        public string ProjectName { get; set; }
        public string AgentDeptName { get; set; }
        public string DepartmentName { get; set; }
        public string EstimatedCostOfProject { get; set; }
        public string AreaAgriLand { get; set; }
        public string AreaNonAgriLand { get; set; }
        public string Date { get; set; }
        public string Status { get; set; }

        public string Registrationid { get; set; }
        public string ProjectID { get; set; }
        public string URL { get; set; }
    }
    public class SADashboardTableColumns
    {
        public string SNO { get; set; }
        public string ProjectName { get; set; }
        public string AgentDeptName { get; set; }
        public string DepartmentName { get; set; }
        public string EstimatedCostOfProject { get; set; }
        public string AreaAgriLand { get; set; }
        public string AreaNonAgriLand { get; set; }
        public string Date { get; set; }
        public string Status { get; set; }

        public string Registrationid { get; set; }
        public string ProjectID { get; set; }
        public string URL { get; set; }
    }

    public class CLDashboardNewColumns
    {
        public string RApprovedCount { get; set; }
        public string RApprovedExtent { get; set; }
        public string RPendingCount { get; set; }
        public string RPendingExtent { get; set; }


        public string SApprovedCount { get; set; }
        public string SApprovedExtent { get; set; }
        public string SPendingCount { get; set; }
        public string SPendingExtent { get; set; }

        //RApprovedCount RApprovedExtent RPendingCount RPendingExtent SApprovedCount SApprovedExtent SPendingCount SPendingExtent
        //PNApprovedCount PNApprovedExtent PNPendingCount PNPendingExtent  DApprovedCount DApprovedExtent DPendingCount DPendingExtent
        //    AwApprovedCount AwApprovedExtent AwPendingCount AwPendingExtent
        public string PNApprovedCount { get; set; }
        public string PNApprovedExtent { get; set; }
        public string PNPendingCount { get; set; }
        public string PNPendingExtent { get; set; }

        public string DApprovedCount { get; set; }
        public string DApprovedExtent { get; set; }
        public string DPendingCount { get; set; }
        public string DPendingExtent { get; set; }


        public string AwApprovedCount { get; set; }
        public string AwApprovedExtent { get; set; }
        public string AwPendingCount { get; set; }
        public string AwPendingExtent { get; set; }

    }

    public class surveydata
    {
         public string HOUSEHOLD_ID { get; set; }
         public string PANCHAYAT_DR_NO { get; set; }
         public string HOUSE_TAX_ASSESSMENT_NO  { get; set; }
         public string ELECTRICITY_CONSUMER_NO { get; set; }
         public string HOUSE_CONDITION { get; set; }
         public string CATTLSEHED  { get; set; }
         public string CREATED_BY { get; set; }
         public string CREATED_DATE    { get; set; }
         public string IS_PRETTY_KIRANA_SHOP_AVAILABLE { get; set; }
         public string IS_TOILET_AVAILABLE { get; set; }
         public string IS_KITCHEN_AVAILABLE { get; set; }
         public string IS_TREES_AVAILABLE  { get; set; }
         public string Survey_Stage_Completed{ get; set; }
    }
    public class surveydataofbeneficiary
    {
        public string HOUSEHOLD_ID	                          { get; set; }
        public string NAME	                                  { get; set; }
        public string GENDER	                              { get; set; }
        public string CASTEID	                              { get; set; }
        public string SUB_CASTEID	                          { get; set; }
        public string AADHAR	                              { get; set; }
        public string RATION_CARD	                          { get; set; }
        public string OCCUPATIONID	                          { get; set; }
        public string IS_DISABLED_PERSON	                  { get; set; }
        public string RELATIONID	                          { get; set; }
        public string EDUCATION_QUALIFICATIONID	              { get; set; }
        public string PHONE_NUMBER	                          { get; set; }
        public string IS_BANK_DETAILS_AVAILABLE	              { get; set; }
        public string NAME_OF_BANK	                          { get; set; }
        public string NAME_OF_BANK_BRANCH	                  { get; set; }
        public string BANK_ACCOUNT	                          { get; set; }
        public string IFSC	                                  { get; set; }
        public string FATHER_NAME	                          { get; set; }
        public string MOTHER_NAME	                          { get; set; }
        public string MARRIED_STATUS	                      { get; set; }
        public string IS_MARRIAGE_CERT_AVAILABLE	          { get; set; }
        public string FAMILY_REMARKS	                      { get; set; }
        public string SKILLS_REQUIRED	                      { get; set; }
        public string SKILLS_KNOWN	                          { get; set; }
        public string TRIBAL_TYPE	                          { get; set; }
        public string TRIBAL_OPTION	                          { get; set; }
        public string PREFERTO_MANDAL	                      { get; set; }
        public string PREFERTO_HABITATIONS	                  { get; set; }
        public string PREFERTO_COLONY	                      { get; set; }
        public string PANCHAYAT_REMARKS	                      { get; set; }
        public string PANCHAYAT_DR_NO	                      { get; set; }
        public string HOUSE_TAX_ASSESSMENT_NO	              { get; set; }
        public string ELECTRICITY_CONSUMER_NO	              { get; set; }
        public string HOUSE_CONDITION	                      { get; set; }
        public string CATTLSEHED	                          { get; set; }
        public string ANNUAL_INCOME_FAMILY	                  { get; set; }
        public string BACK_RATION_CARD_FILE	                  { get; set; }
        public string IS_VOTERCARD_AVAILABLE	              { get; set; }
        public string IS_DRIVING_LICENSE_AVAILABLE	          { get; set; }
        public string IS_SCHOOL_TC_AVAILABLE	              { get; set; }
        public string IS_ANYOTHER_STUDYCERTIFICATE_AVAILABLE	{ get; set; }
        public string IS_MARKS_LIST_AVAILABLE	              { get; set; }
        public string IS_PAN_AVAILABLE	                      { get; set; }
        public string IS_PASSPORT_AVAILABLE	                  { get; set; }
        public string IS_PRETTY_KIRANA_SHOP_AVAILABLE	      { get; set; }
        public string IS_TOILET_AVAILABLE	                  { get; set; }
        public string IS_KITCHEN_AVAILABLE	                  { get; set; }
        public string IS_TREES_AVAILABLE	                  { get; set; }
        public string ANY_OTHER_ASSETS	                      { get; set; }
        public string DATEOFBIRTH	                          { get; set; }
        public string IS_Residing_inthesameDoornumber	      { get; set; }
        public string ResidinginsameDoornumbersince	          { get; set; }
        public string OtherResidingAddress	                  { get; set; }
        public string TYPES_OF_DISABILITY	                  { get; set; }
        public string SADAREM_NUMBER	                      { get; set; }
        public string VOTER_ID	                              { get; set; }
        public string DRIVING_LICENSE_NUMBER	              { get; set; }
        public string PAN_NUMBER	                          { get; set; }
        public string PASSPORT_NUMBER	                      { get; set; }
        public string IS_HAVING_TRADE_OR_BUSINESS	          { get; set; }
        public string TYPE_OF_BUSINESS	                      { get; set; }
        public string BUSINESS_DESCRIPTION	                  { get; set; }
        public string IS_OWNER_OR_TENANT	                  { get; set; }
        public string AREA_OF_BUSINESSROOM	                  { get; set; }
        public string Death_Status	                          { get; set; }
        public string DateofDeath	                          { get; set; }
        public string DateofMarriage	                      { get; set; }
        public string Alternative_ContactNumber	              { get; set; }
        public string CREATED_DATE	                          { get; set; }
        public string CREATED_BY                              { get; set; }
    }

    public class surveydatadocuments
    {
        public string HouseHole_ID { get; set; }
        public string DocumentId  { get; set; }
        public string Filepath { get; set; }
        public string CreatedBy   { get; set; }
        public string CreatedDate { get; set; }
        public string ColumnName { get; set; }
        public string FamilyMember_ID { get; set; }
        public string Is_Active { get; set; }





    }

    public class surveydataofFamilymembers
    {
        public string HouseHole_ID { get; set; }
        public string SubFamilyHead_ID { get; set; }
        public string Relation_ID { get; set; }
        public string FamilyRelation_ID { get; set; }
        public string subrelation_ID { get; set; }
        public string CreatedBy { get; set; }
        public string Name { get; set; }

    }

    public class DashboardLabelParams
    {
        public string NoofProjects { get; set; }
        public string Approved { get; set; }
        public string RequisitionsSubmitted { get; set; }
        public string Pending { get; set; }
        public string Rejected { get; set; }

        public string ProjectName { get; set; }
        public string AgentDeptName { get; set; }
        public string EstimatedCostOfProject { get; set; }
        public string AreaAgriLand { get; set; }
        public string AreaNonAgriLand { get; set; }
        public string Date { get; set; }
        public string Status { get; set; }

    }
    public class CLDashboardLabelParams
    {



        public string NoofProjects { get; set; }
        public string RequisitionsCount { get; set; }
        public string SCount { get; set; }

        public string ApprovedCount { get; set; }
        public string RequisitionsSubmitted { get; set; }
        public string PendingCount { get; set; }
        public string Rejected { get; set; }

        public string PN { get; set; }
        public string DD { get; set; }
        public string Award { get; set; }
        public string Payment { get; set; }

        public string ProjectName { get; set; }
        public string AgentDeptName { get; set; }
        public string EstimatedCostOfProject { get; set; }
        public string AreaAgriLand { get; set; }
        public string AreaNonAgriLand { get; set; }
        public string Date { get; set; }
        public string Status { get; set; }



        public string MainTotalNoofProjects { get; set; }
        public string MainTotalExtent { get; set; }


        public string ColApprovedCount { get; set; }
        public string ColApprovedExtent { get; set; }
        public string ColPendingCount { get; set; }
        public string ColPendingExtent { get; set; }


        public string SIAApprovedCount { get; set; }
        public string SIAApprovedExtent { get; set; }
        public string SIAPendingCount { get; set; }
        public string SIAPendingExtent { get; set; }


        public string PNApprovedCount { get; set; }
        public string PNApprovedExtent { get; set; }
        public string PNPendingCount { get; set; }
        public string PNPendingExtent { get; set; }


        public string DDApprovedCount { get; set; }
        public string DDApprovedExtent { get; set; }
        public string DDPendingCount { get; set; }
        public string DDPendingExtent { get; set; }


        public string AwardsApprovedCount { get; set; }
        public string AwardsApprovedExtent { get; set; }
        public string AwardsPendingCount { get; set; }
        public string AwardsPendingExtent { get; set; }




    }
    public class FinalValutionParams
    {
        public string Sno { get; set; }
        public string RSNo { get; set; }
        public string Name_Address_IntrstedPersion { get; set; }
        public string Extent_Under_LA_Accress { get; set; }
        public string Market_Value_Acre { get; set; }
        public string Total_Market_Value { get; set; }
        public string Factor_Value { get; set; }
        public string Amount_Allowed_Trees { get; set; }
        public string Amount_Allowed_Structure { get; set; }
        public string Amount_Allowed_Crops { get; set; }
        public string Amount_Damages { get; set; }
        public string Amount_Tenant { get; set; }
        public string Compensition_Property { get; set; }
        public string Solatium { get; set; }
        public string Additional_Market_Values_12_Percentage { get; set; }
        public string Total_Compensition { get; set; }

    }

    public class HabitaionReport
    {
        public string HABITATION_NAME { get; set; }
        public string Total_HHSID { get; set; }
        public  string Total_Family_Members { get; set; }
        public string All_Family_Members_Completed_HHSID_Cnt { get; set; }
        public string Ses_Survey_Completed_Members { get; set; }

    }
    public class InEligiblePDFRptModel
    {
        //SNo	HABITATION_NAME	PDFID	SACHIVALAYAM_CODE	HOUSEHOLD_ID	NAME	AADHAR	RATION_CARD	DATEOFBIRTH	GENDER ClusterID	PS_Remarks	MRO_Remarks            
        public string SNo { get; set; }
        public string HABITATION_NAME { get; set; }
        public string PDFID { get; set; }
       // public string SACHIVALAYAM_CODE { get; set; }
        public string HOUSEHOLD_ID { get; set; }
        public string NAME { get; set; }
        public string AADHAR { get; set; }
        public string RATION_CARD { get; set; }
        public string DATEOFBIRTH { get; set; }
        public string GENDER { get; set; }
        public string ClusterID { get; set; }
        public string PS_Remarks { get; set; }
        public string MRO_Remarks { get; set; }
    }



    //     's.no'

    //'RSNo',  'Name_Address_IntrstedPersion', 'Extent_Under_LA_Accress', 

    //'Market_Value_Acre',   'Total_Market_Value','Factor_Value','Amount_Allowed_Trees',


    //'Amount_Allowed_Structure', 'Amount_Allowed_Crops', 

    // field: 'Amount_Damages',  field: 'Amount_Tenant', 

    // field: 'Compensition_Property',field: 'Solatium', align: 'right', 

    // field: 'Additional_Market_Values_12_Percentage', field: 'Total_Compensition',

}

