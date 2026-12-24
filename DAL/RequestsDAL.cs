using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
   public class RequestsDAL
    {
        public DataSet GetRequests(string status)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Requiring_Body_Registrations_Get";
                if (status == "")
                {
                    cmd.Parameters.AddWithValue("@Status", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@Status", status);
                }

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

        public DataSet GetAppointmentscount(string pid, string did, string role)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Appointed_Users_Count";
                cmd.Parameters.AddWithValue("@ProjectID", pid);
                cmd.Parameters.AddWithValue("@DistId", did);
                cmd.Parameters.AddWithValue("@Role", role);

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

        

        public DataSet GetAppRequests(string userid)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Requistion_Requests_Child";
                cmd.Parameters.AddWithValue("@Create_By", userid);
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

        
        #region TAHReqRpt
        public DataSet GetRequestsByTAHid(string regid)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Requistion_Requests_TAH2_ByID";
                cmd.Parameters.AddWithValue("@ProjectID", regid);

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

        public DataSet GetRequestsByTAHidEdit(string regid)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Requistion_Requests_TAH_EDIT_ByID";
                cmd.Parameters.AddWithValue("@ProjectID", regid);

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

        //public DataSet GetTahRequests(string status)
        //{

        //    SqlConnection con = Connections2.GetConnection();
        //    DataSet dthistory = new DataSet();
        //    try
        //    {
        //        SqlCommand cmd = new SqlCommand();
        //        cmd.CommandTimeout = 300;
        //        cmd.CommandType = CommandType.StoredProcedure;
        //        cmd.CommandText = "Requiring_Body_Registrations_Get";
        //        if (status == "")
        //        {
        //            cmd.Parameters.AddWithValue("@Status", DBNull.Value);
        //        }
        //        else
        //        {
        //            cmd.Parameters.AddWithValue("@Status", status);
        //        }

        //        //@UserID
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
        #endregion

        public DataSet GetRequestsSUP(string status)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Requiring_Body_Registrations_Get_Sup";
                if (status == "")
                {
                    cmd.Parameters.AddWithValue("@Status", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@Status", status);
                }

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

        public DataSet GetRequestsJoint(string status,string userid)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Requiring_Body_Registrations_Get_JD";
                if (status == "")
                {
                    cmd.Parameters.AddWithValue("@Status", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@Status", status);
                }
                cmd.Parameters.AddWithValue("@UserID", userid);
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
        public DataSet GetProjects(string id)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Project_Name_Get";
                cmd.Parameters.AddWithValue("@ProjectID", id);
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

        public DataSet GetProjectsCRR()
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Project_Name_Get_CRR";
              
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

        public DataSet GetRequestsbyid(string regid,string role)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Requiring_Body_Registrations_Get_By_RegID";
                cmd.Parameters.AddWithValue("@Registration_ID", regid);
                cmd.Parameters.AddWithValue("@Role", role);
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

        public DataSet GetRequestsbyidSign(string regid)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_SUPT_JD_CRR_Remarks";
                cmd.Parameters.AddWithValue("@ProjectID", regid);
               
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


        public DataSet GetRequisionSign(string regid,string distid)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_COL_JC_DRO_AO_SA_Remarks";
                cmd.Parameters.AddWithValue("@ReqID", regid);
                cmd.Parameters.AddWithValue("@DistID", distid);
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


        public DataSet GetRequisionSignPN(string regid, string distid,string PNID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_COL_JC_DRO_AO_SA_Remarks_PN";
                cmd.Parameters.AddWithValue("@RegID", regid);
                cmd.Parameters.AddWithValue("@DistID", distid);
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


        public DataSet GetRequisionSignDD(string regid, string distid, string PNID,string DDID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_COL_JC_DRO_AO_SA_Remarks_DD";
                cmd.Parameters.AddWithValue("@RegID", regid);
                cmd.Parameters.AddWithValue("@DistID", distid);
                cmd.Parameters.AddWithValue("@PNID", PNID);
                cmd.Parameters.AddWithValue("@DDID", DDID);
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

        public DataSet GetRequisionLAOtoCOSign(string regid, string distid)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_LAO_TAH_DTAH_CO_Remarks";
                cmd.Parameters.AddWithValue("@ReqID", regid);
                cmd.Parameters.AddWithValue("@DistID", distid);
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


        public DataSet GetRequisionLAOtoCOSignPN(string regid, string distid,string PNID)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_LAO_TAH_DTAH_CO_Remarks_PN";
                cmd.Parameters.AddWithValue("@ReqID", regid);
                cmd.Parameters.AddWithValue("@DistID", distid);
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

        public DataSet GetRequisionLAOtoCOPNDRAFTSign(string regid, string distid,string pnid)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_LAO_TAH_DTAH_CO_Remarks_Draft";
                cmd.Parameters.AddWithValue("@ReqID", regid);
                cmd.Parameters.AddWithValue("@DistID", distid);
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

        public DataSet GetRequisionLAOtoCODDDRAFTSign(string regid, string distid, string pnid,string ddid)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_LAO_TAH_DTAH_CO_Remarks_DD_Draft";
                cmd.Parameters.AddWithValue("@ReqID", regid);
                cmd.Parameters.AddWithValue("@DistID", distid);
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

        public DataSet GetRequestsByCOLid(string regid)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Requistion_Requests_COL_ByID";
                cmd.Parameters.AddWithValue("@ProjectID", regid);
              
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

        public DataSet GetRequestsBySECid(string regid)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Requistion_Requests_SEC_ByID";
                cmd.Parameters.AddWithValue("@ProjectID", regid);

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

        public DataSet GetSplcollectorDetails(string Projectid, string regid)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_SplCollectorDetails";
                cmd.Parameters.AddWithValue("@ProjectID", Projectid);
                cmd.Parameters.AddWithValue("@ReqID", regid);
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


        public DataSet GetExcemptiondetails(string pid, string regid,string type)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_EXEMPTION_Details";
                cmd.Parameters.AddWithValue("@ProjectID", pid);
                cmd.Parameters.AddWithValue("@Type", type);
                cmd.Parameters.AddWithValue("@Registration_ID", regid);
 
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

        

        public DataSet GetRequestByLAOid(string regid)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Requistion_Requests_LAO2_ByID";
                cmd.Parameters.AddWithValue("@ProjectID", regid);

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

        public DataSet GetRequestByLAOidEdit(string regid)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Requistion_Requests_LAO_EDIT_ByID";
                cmd.Parameters.AddWithValue("@ProjectID", regid);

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

        public DataSet GetRequestsByJCid(string regid)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Requistion_Requests_JC_ByID";
                cmd.Parameters.AddWithValue("@ProjectID", regid);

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

        public DataSet GetRequestsByDROid(string regid)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Requistion_Requests_DRO_ByID";
                cmd.Parameters.AddWithValue("@ProjectID", regid);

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

        public DataSet GetRequestsByDepTAhid(string regid)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Requistion_Requests_DTAH_ByID";
                cmd.Parameters.AddWithValue("@ProjectID", regid);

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

        public DataSet GetRequestsByDepTAhidEdit(string regid)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Requistion_Requests_DTAH_EDIT_ByID";
                cmd.Parameters.AddWithValue("@ProjectID", regid);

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


        public DataSet GetRequestsByAOid(string regid)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Requistion_Requests_AO_ByID";
                cmd.Parameters.AddWithValue("@ProjectID", regid);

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

        public DataSet GetRequestsByCOid(string regid)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Requistion_Requests_CO_ByID";
                cmd.Parameters.AddWithValue("@ProjectID", regid);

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


        public DataSet GetRequestsByCOidEdit(string regid)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Requistion_Requests_CO_EDIT_ByID";
                cmd.Parameters.AddWithValue("@ProjectID", regid);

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

        public DataSet GetRequestsBySECAsstid(string regid)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Requistion_Requests_SA_ByID";
                cmd.Parameters.AddWithValue("@ProjectID", regid);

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

        public DataSet GetRequestsByLAOid(string regid)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Requistion_Requests_JC_ByID";
                cmd.Parameters.AddWithValue("@ProjectID", regid);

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
        public DataSet GetRequestsfilebyid(string regid)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Requiring_Body_Registrations_Get_By_FilePath_RegID";
                cmd.Parameters.AddWithValue("@Registration_ID", regid);
              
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
        public bool UpdateCOLApproverejectstatus(string status, string regid, string remarks, string updateby,string fstatus,string filepath)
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
                objCmd = new SqlCommand("Req_COL_Status_Update", con);
                objCmd.CommandType = CommandType.StoredProcedure;
                objCmd.Parameters.AddWithValue("@ProjectID", regid);
                objCmd.Parameters.AddWithValue("@Status", status);
                objCmd.Parameters.AddWithValue("@Remarks", remarks);
                objCmd.Parameters.AddWithValue("@CreatedBy", updateby);
                if (fstatus=="")
                {
                    objCmd.Parameters.AddWithValue("@COL_Forwarded", DBNull.Value);
                }
                else
                {
                    objCmd.Parameters.AddWithValue("@COL_Forwarded", fstatus);
                }
                if (filepath == "")
                {
                    objCmd.Parameters.AddWithValue("@Col_FilePath", DBNull.Value);
                }
                else
                {
                    objCmd.Parameters.AddWithValue("@Col_FilePath", filepath);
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


        public bool UpdateSECApproverejectstatus(string regid, string remarks, string updateby)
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
                objCmd = new SqlCommand("Req_SEC_Status_Update", con);
                objCmd.CommandType = CommandType.StoredProcedure;
                objCmd.Parameters.AddWithValue("@ProjectID", regid);
              
                objCmd.Parameters.AddWithValue("@Remarks", remarks);
                objCmd.Parameters.AddWithValue("@CreatedBy", updateby);
             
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

        public bool UpdateSplCol(string gonumber, string godate, string gopath, string name, string phnno, string email, string pid, string reqid, string createby)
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
                objCmd = new SqlCommand("Appointment_Of_SPL_Collector_Insert", con);
                objCmd.CommandType = CommandType.StoredProcedure;
                objCmd.Parameters.AddWithValue("@ProjectID", pid);
                objCmd.Parameters.AddWithValue("@ReqID", reqid);
                objCmd.Parameters.AddWithValue("@GO_Number", gonumber);
                objCmd.Parameters.AddWithValue("@GO_Date", godate);
                objCmd.Parameters.AddWithValue("@GO_Notification_Path", gopath);
                objCmd.Parameters.AddWithValue("@SPL_CollectorName", name);
                objCmd.Parameters.AddWithValue("@Phone_No", phnno);
                objCmd.Parameters.AddWithValue("@EmailID", email);
                objCmd.Parameters.AddWithValue("@Create_By", createby);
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
        
        public bool UpdateLAOApproverejectstatus(string status, string regid, string remarks, string updateby, string fstatus, string filepath)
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
                objCmd = new SqlCommand("Req_LAO2_Status_Update", con);
                objCmd.CommandType = CommandType.StoredProcedure;
                objCmd.Parameters.AddWithValue("@ProjectID", regid);
                objCmd.Parameters.AddWithValue("@Status", status);
                objCmd.Parameters.AddWithValue("@Remarks", remarks);
                objCmd.Parameters.AddWithValue("@CreatedBy", updateby);
                if (fstatus == "")
                {
                    objCmd.Parameters.AddWithValue("@LAO_Forwarded", DBNull.Value);
                }
                else
                {
                    objCmd.Parameters.AddWithValue("@LAO_Forwarded", fstatus);
                }
                if (filepath == "")
                {
                    objCmd.Parameters.AddWithValue("@LAO_FilePath", DBNull.Value);
                }
                else
                {
                    objCmd.Parameters.AddWithValue("@LAO_FilePath", filepath);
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

        public bool UpdateLAOApproverejectstatusEdit(string status, string regid, string remarks, string updateby, string fstatus, string filepath)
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
                objCmd = new SqlCommand("Req_LAO_EDIT_Status_Update", con);
                objCmd.CommandType = CommandType.StoredProcedure;
                objCmd.Parameters.AddWithValue("@ProjectID", regid);
                objCmd.Parameters.AddWithValue("@Status", status);
                objCmd.Parameters.AddWithValue("@Remarks", remarks);
                objCmd.Parameters.AddWithValue("@CreatedBy", updateby);
                if (fstatus == "")
                {
                    objCmd.Parameters.AddWithValue("@LAO_Forwarded", DBNull.Value);
                }
                else
                {
                    objCmd.Parameters.AddWithValue("@LAO_Forwarded", fstatus);
                }
                if (filepath == "")
                {
                    objCmd.Parameters.AddWithValue("@LAO_FilePath", DBNull.Value);
                }
                else
                {
                    objCmd.Parameters.AddWithValue("@LAO_FilePath", filepath);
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

        public bool UpdateLAOApproverejectstatusEdit_PNID(string status, string pnid, string remarks, string updateby, string fstatus, string filepath)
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
                objCmd = new SqlCommand("Update_PN_LAO_Edit", con);
                objCmd.CommandType = CommandType.StoredProcedure;
                objCmd.Parameters.AddWithValue("@PNID", pnid);
                objCmd.Parameters.AddWithValue("@Status", status);
                objCmd.Parameters.AddWithValue("@Remarks", remarks);
                objCmd.Parameters.AddWithValue("@CreatedBy", updateby);
                if (fstatus == "")
                {
                    objCmd.Parameters.AddWithValue("@LAO_Forwarded", DBNull.Value);
                }
                else
                {
                    objCmd.Parameters.AddWithValue("@LAO_Forwarded", fstatus);
                }
                if (filepath == "")
                {
                    objCmd.Parameters.AddWithValue("@LAO_FilePath", DBNull.Value);
                }
                else
                {
                    objCmd.Parameters.AddWithValue("@LAO_FilePath", filepath);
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

        public bool UpdateTAHApproverejectstatusEdit_PNID(string status, string pnid, string remarks, string updateby, string fstatus, string filepath)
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
                objCmd = new SqlCommand("Update_PN_TAH_Edit", con);
                objCmd.CommandType = CommandType.StoredProcedure;
                objCmd.Parameters.AddWithValue("@PNID", pnid);
                objCmd.Parameters.AddWithValue("@Status", status);
                objCmd.Parameters.AddWithValue("@Remarks", remarks);
                objCmd.Parameters.AddWithValue("@CreatedBy", updateby);

                if (filepath == "")
                {
                    objCmd.Parameters.AddWithValue("@TAH_FilePath", DBNull.Value);
                }
                else
                {
                    objCmd.Parameters.AddWithValue("@TAH_FilePath", filepath);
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

        public bool UpdateLAOTOCOlPNstatus(string regid, string remarks, string updateby, string filepath,string PNID,string LAO_Inspection,string Field_Verification,string Surveyors_Field_Verification,string Combined_Sketch,string RSRFLR,string othername,string otherpath)
        {
            bool result = false;
            SqlConnection con = Connections2.GetConnection();
            SqlCommand objCmd = null;

            try
            {
              
                objCmd = new SqlCommand("LAO_PN_Draft_Update", con);
                objCmd.CommandType = CommandType.StoredProcedure;
                objCmd.Parameters.AddWithValue("@Req_Number", regid);
              
                objCmd.Parameters.AddWithValue("@Remarks", remarks);
                objCmd.Parameters.AddWithValue("@Create_By", updateby);
                objCmd.Parameters.AddWithValue("@LAO_Inspection", LAO_Inspection);
                objCmd.Parameters.AddWithValue("@Field_Verification", Field_Verification);
                objCmd.Parameters.AddWithValue("@Surveyors_Field_Verification", Surveyors_Field_Verification);
                objCmd.Parameters.AddWithValue("@Combined_Sketch", Combined_Sketch);
                objCmd.Parameters.AddWithValue("@RSRFLR", RSRFLR);
                if (othername=="")
                {
                    objCmd.Parameters.AddWithValue("@othername", DBNull.Value);
                    objCmd.Parameters.AddWithValue("@otherpath", DBNull.Value);
                }
                else
                {
                    objCmd.Parameters.AddWithValue("@othername", othername);
                    objCmd.Parameters.AddWithValue("@otherpath", otherpath);
                }
               
               
                objCmd.Parameters.AddWithValue("@PNID", PNID);
                if (filepath == "")
                {
                    objCmd.Parameters.AddWithValue("@FilePath", DBNull.Value);
                }
                else
                {
                    objCmd.Parameters.AddWithValue("@FilePath", filepath);
                }
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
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

        public bool UpdateLAOTOCOlDDstatus(DataTable dt, string updateby,string Notice152_Filepath,string Remarks152_Filepath,string Decision152_Filepath,string Subdivision_Rescored_Filepath,string otherfilename, string otherfilepath)
        {
            bool result = false;
            SqlConnection con = Connections2.GetConnection();
            SqlCommand objCmd = null;

            try
            {

                objCmd = new SqlCommand("LAO_DD_Draft_Update", con);
                objCmd.CommandType = CommandType.StoredProcedure;
                objCmd.Parameters.AddWithValue("@UDT_DD_Update_Type", dt);

             
                objCmd.Parameters.AddWithValue("@Create_By", updateby);
                objCmd.Parameters.AddWithValue("@Notice152_Filepath", Notice152_Filepath);
                objCmd.Parameters.AddWithValue("@Remarks152_Filepath", Remarks152_Filepath);
                objCmd.Parameters.AddWithValue("@Decision152_Filepath", Decision152_Filepath);
                objCmd.Parameters.AddWithValue("@Otherfile_name", otherfilename);
                objCmd.Parameters.AddWithValue("@Other_Filepath", otherfilepath);
                objCmd.Parameters.AddWithValue("@Subdivision_Rescored_Filepath", Subdivision_Rescored_Filepath);

                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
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

        public bool UpdateLAOTOCOlGeneratePNstatus(string regid, string remarks, string updateby, string filepath,string pnid)
        {
            bool result = false;
            SqlConnection con = Connections2.GetConnection();
            SqlCommand objCmd = null;

            try
            {

                objCmd = new SqlCommand("LAO_PN_Final_Update", con);
                objCmd.CommandType = CommandType.StoredProcedure;
                objCmd.Parameters.AddWithValue("@Req_Number", regid);

                objCmd.Parameters.AddWithValue("@Remarks", remarks);
                objCmd.Parameters.AddWithValue("@Create_By", updateby);
                objCmd.Parameters.AddWithValue("@PNID", pnid);
                if (filepath == "")
                {
                    objCmd.Parameters.AddWithValue("@FilePath", DBNull.Value);
                }
                else
                {
                    objCmd.Parameters.AddWithValue("@FilePath", filepath);
                }
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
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

        public bool UpdateLAOTOCOlGenerateDDstatus(DataTable dt, string updateby)
        {
            bool result = false;
            SqlConnection con = Connections2.GetConnection();
            SqlCommand objCmd = null;

            try
            {

                objCmd = new SqlCommand("LAO_DD_Final_Update", con);
                objCmd.CommandType = CommandType.StoredProcedure;
                objCmd.Parameters.AddWithValue("@UDT_DD_Update_Type", dt);

             
                objCmd.Parameters.AddWithValue("@Create_By", updateby);

                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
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
        public bool UpdateLAOAPPROVELPNstatus(string regid, string remarks, string updateby, string filepath)
        {
            bool result = false;
            SqlConnection con = Connections2.GetConnection();
            SqlCommand objCmd = null;

            try
            {

                objCmd = new SqlCommand("LAO_PN_Approval_Update", con);
                objCmd.CommandType = CommandType.StoredProcedure;
                objCmd.Parameters.AddWithValue("@Req_Number", regid);

                objCmd.Parameters.AddWithValue("@Remarks", remarks);
                objCmd.Parameters.AddWithValue("@Create_By", updateby);

                if (filepath == "")
                {
                    objCmd.Parameters.AddWithValue("@FilePath", DBNull.Value);
                }
                else
                {
                    objCmd.Parameters.AddWithValue("@FilePath", filepath);
                }
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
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
        public bool UpdateCOLTOLAODRAFTPNstatus(string regid, string remarks, string updateby, string filepath,string PNid)
        {
            bool result = false;
            SqlConnection con = Connections2.GetConnection();
            SqlCommand objCmd = null;

            try
            {

                objCmd = new SqlCommand("COL_PN_Draft_Update", con);
                objCmd.CommandType = CommandType.StoredProcedure;
                objCmd.Parameters.AddWithValue("@Req_Number", regid);

                objCmd.Parameters.AddWithValue("@Remarks", remarks);
                objCmd.Parameters.AddWithValue("@Create_By", updateby);
                objCmd.Parameters.AddWithValue("@PNID", PNid);
                if (filepath == "")
                {
                    objCmd.Parameters.AddWithValue("@FilePath", DBNull.Value);
                }
                else
                {
                    objCmd.Parameters.AddWithValue("@FilePath", filepath);
                }
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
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

        public bool UpdateCOLTOLAODRAFTDDstatus(DataTable dt, string updateby)
        {
            bool result = false;
            SqlConnection con = Connections2.GetConnection();
            SqlCommand objCmd = null;

            try
            {

                objCmd = new SqlCommand("COL_DD_Draft_Update", con);
                objCmd.CommandType = CommandType.StoredProcedure;
                objCmd.Parameters.AddWithValue("@UDT_DD_Update_Type", dt);

              
                objCmd.Parameters.AddWithValue("@Create_By", updateby);

               
                
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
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

        public bool UpdateCOLFINALDDstatus(DataTable dt, string updateby)
        {
            bool result = false;
            SqlConnection con = Connections2.GetConnection();
            SqlCommand objCmd = null;

            try
            {

                objCmd = new SqlCommand("COL_DD_Final_Update", con);
                objCmd.CommandType = CommandType.StoredProcedure;
                objCmd.Parameters.AddWithValue("@UDT_DD_Update_Type", dt);


                objCmd.Parameters.AddWithValue("@Create_By", updateby);



                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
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

        public bool UpdatePNAPPROVEstatus(string regid, string remarks, string updateby, string filepath,string coltolaopath,string pnid)
        {
            bool result = false;
            SqlConnection con = Connections2.GetConnection();
            SqlCommand objCmd = null;

            try
            {

                objCmd = new SqlCommand("COL_PN_Final_Update", con);
                objCmd.CommandType = CommandType.StoredProcedure;
                objCmd.Parameters.AddWithValue("@Req_Number", regid);

                objCmd.Parameters.AddWithValue("@Remarks", remarks);
                objCmd.Parameters.AddWithValue("@Create_By", updateby);
                objCmd.Parameters.AddWithValue("@PNID", pnid);
                if (filepath == "")
                {
                    objCmd.Parameters.AddWithValue("@FilePath", DBNull.Value);
                }
                else
                {
                    objCmd.Parameters.AddWithValue("@FilePath", filepath);
                }
                if (coltolaopath == "")
                {
                    objCmd.Parameters.AddWithValue("@COLtoLAO_PN_Final_Path", DBNull.Value);
                }
                else
                {
                    objCmd.Parameters.AddWithValue("@COLtoLAO_PN_Final_Path", coltolaopath);
                }
                
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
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
        public bool UpdateCOLTOLAOApproverejectstatus(string status, string regid, string remarks, string updateby, string fstatus, string Colfinalfilepath,string Coltolaofilepath)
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
                objCmd = new SqlCommand("Req_COL_To_LAO_Status_Update", con);
                objCmd.CommandType = CommandType.StoredProcedure;
                objCmd.Parameters.AddWithValue("@ProjectID", regid);
                objCmd.Parameters.AddWithValue("@Status", status);
                objCmd.Parameters.AddWithValue("@Remarks", remarks);
                objCmd.Parameters.AddWithValue("@CreatedBy", updateby);
                objCmd.Parameters.AddWithValue("@COL_To_LAO_Filepath", Coltolaofilepath);
                objCmd.Parameters.AddWithValue("@COL_Final_Filepath", Colfinalfilepath);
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

        public bool UpdateJCApproverejectstatus(string status, string regid, string remarks, string updateby,string fstatus,string filepath)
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
                objCmd = new SqlCommand("Req_JC_Status_Update", con);
                objCmd.CommandType = CommandType.StoredProcedure;
                objCmd.Parameters.AddWithValue("@ProjectID", regid);
                objCmd.Parameters.AddWithValue("@Status", status);
                objCmd.Parameters.AddWithValue("@Remarks", remarks);
                objCmd.Parameters.AddWithValue("@CreatedBy", updateby);
                if (fstatus=="")
                {
                    objCmd.Parameters.AddWithValue("@JC_Forwarded", DBNull.Value);
                }
                else
                {
                    objCmd.Parameters.AddWithValue("@JC_Forwarded", fstatus);
                }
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

        public bool UpdateTAHApproverejectstatus(string status, string regid, string remarks, string updateby, string fstatus, string filepath)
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
                objCmd = new SqlCommand("Req_TAH2_Status_Update", con);
                objCmd.CommandType = CommandType.StoredProcedure;
                objCmd.Parameters.AddWithValue("@ProjectID", regid);
                objCmd.Parameters.AddWithValue("@Status", status);
                objCmd.Parameters.AddWithValue("@Remarks", remarks);
                objCmd.Parameters.AddWithValue("@CreatedBy", updateby);
            
                if (filepath == "")
                {
                    objCmd.Parameters.AddWithValue("@TAH_FilePath", DBNull.Value);
                }
                else
                {
                    objCmd.Parameters.AddWithValue("@TAH_FilePath", filepath);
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

        public bool UpdateTAHApproverejectstatusEdit(string status, string regid, string remarks, string updateby, string fstatus, string filepath)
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
                objCmd = new SqlCommand("Req_TAH_EDIT_Status_Update", con);
                objCmd.CommandType = CommandType.StoredProcedure;
                objCmd.Parameters.AddWithValue("@ProjectID", regid);
                objCmd.Parameters.AddWithValue("@Status", status);
                objCmd.Parameters.AddWithValue("@Remarks", remarks);
                objCmd.Parameters.AddWithValue("@CreatedBy", updateby);

                if (filepath == "")
                {
                    objCmd.Parameters.AddWithValue("@TAH_FilePath", DBNull.Value);
                }
                else
                {
                    objCmd.Parameters.AddWithValue("@TAH_FilePath", filepath);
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

        public bool UpdateDROApproverejectstatus(string status, string regid, string remarks, string updateby, string fstatus, string filepath)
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
                objCmd = new SqlCommand("Req_DRO_Status_Update", con);
                objCmd.CommandType = CommandType.StoredProcedure;
                objCmd.Parameters.AddWithValue("@ProjectID", regid);
                objCmd.Parameters.AddWithValue("@Status", status);
                objCmd.Parameters.AddWithValue("@Remarks", remarks);
                objCmd.Parameters.AddWithValue("@CreatedBy", updateby);
                if (fstatus == "")
                {
                    objCmd.Parameters.AddWithValue("@DRO_Forwarded", DBNull.Value);
                }
                else
                {
                    objCmd.Parameters.AddWithValue("@DRO_Forwarded", fstatus);
                }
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

        public bool UpdateDepTAHApproverejectstatus(string status, string regid, string remarks, string updateby, string fstatus, string filepath)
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
                objCmd = new SqlCommand("Req_DTAH_Status_Update", con);
                objCmd.CommandType = CommandType.StoredProcedure;
                objCmd.Parameters.AddWithValue("@ProjectID", regid);
                objCmd.Parameters.AddWithValue("@Status", status);
                objCmd.Parameters.AddWithValue("@Remarks", remarks);
                objCmd.Parameters.AddWithValue("@CreatedBy", updateby);
              
                if (filepath == "")
                {
                    objCmd.Parameters.AddWithValue("@DTAH_FilePath", DBNull.Value);
                }
                else
                {
                    objCmd.Parameters.AddWithValue("@DTAH_FilePath", filepath);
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


        public bool UpdateDepTAHApproverejectstatusEdit(string status, string regid, string remarks, string updateby, string fstatus, string filepath)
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
                objCmd = new SqlCommand("Req_DTAH_EDIT_Status_Update", con);
                objCmd.CommandType = CommandType.StoredProcedure;
                objCmd.Parameters.AddWithValue("@ProjectID", regid);
                objCmd.Parameters.AddWithValue("@Status", status);
                objCmd.Parameters.AddWithValue("@Remarks", remarks);
                objCmd.Parameters.AddWithValue("@CreatedBy", updateby);

                if (filepath == "")
                {
                    objCmd.Parameters.AddWithValue("@DTAH_FilePath", DBNull.Value);
                }
                else
                {
                    objCmd.Parameters.AddWithValue("@DTAH_FilePath", filepath);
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


        public bool UpdateDepTAHApproverejectstatusEditPNID(string status, string PNID, string remarks, string updateby, string fstatus, string filepath)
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
                objCmd = new SqlCommand("Update_PN_DTAH_Edit", con);
                objCmd.CommandType = CommandType.StoredProcedure;
                objCmd.Parameters.AddWithValue("@PNID", PNID);
                objCmd.Parameters.AddWithValue("@Status", status);
                objCmd.Parameters.AddWithValue("@Remarks", remarks);
                objCmd.Parameters.AddWithValue("@CreatedBy", updateby);

                if (filepath == "")
                {
                    objCmd.Parameters.AddWithValue("@DTAH_FilePath", DBNull.Value);
                }
                else
                {
                    objCmd.Parameters.AddWithValue("@DTAH_FilePath", filepath);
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

        public bool UpdateCOApproverejectstatus(string status, string regid, string remarks, string updateby, string fstatus, string filepath)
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
                objCmd = new SqlCommand("Req_CO_Status_Update", con);
                objCmd.CommandType = CommandType.StoredProcedure;
                objCmd.Parameters.AddWithValue("@ProjectID", regid);
                objCmd.Parameters.AddWithValue("@Status", status);
                objCmd.Parameters.AddWithValue("@Remarks", remarks);
                objCmd.Parameters.AddWithValue("@CreatedBy", updateby);
              
                if (filepath == "")
                {
                    objCmd.Parameters.AddWithValue("@CO_FilePath", DBNull.Value);
                }
                else
                {
                    objCmd.Parameters.AddWithValue("@CO_FilePath", filepath);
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

        public bool UpdateCOApproverejectstatusEdit(string status, string regid, string remarks, string updateby, string fstatus, string filepath)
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
                objCmd = new SqlCommand("Req_CO_EDIT_Status_Update", con);
                objCmd.CommandType = CommandType.StoredProcedure;
                objCmd.Parameters.AddWithValue("@ProjectID", regid);
                objCmd.Parameters.AddWithValue("@Status", status);
                objCmd.Parameters.AddWithValue("@Remarks", remarks);
                objCmd.Parameters.AddWithValue("@CreatedBy", updateby);

                if (filepath == "")
                {
                    objCmd.Parameters.AddWithValue("@CO_FilePath", DBNull.Value);
                }
                else
                {
                    objCmd.Parameters.AddWithValue("@CO_FilePath", filepath);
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


        public bool UpdateAOApproverejectstatus(string status, string regid, string remarks, string updateby, string fstatus,string filepath)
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
                objCmd = new SqlCommand("Req_AO_Status_Update", con);
                objCmd.CommandType = CommandType.StoredProcedure;
                objCmd.Parameters.AddWithValue("@ProjectID", regid);
                objCmd.Parameters.AddWithValue("@Status", status);
                objCmd.Parameters.AddWithValue("@Remarks", remarks);
                objCmd.Parameters.AddWithValue("@CreatedBy", updateby);
                if (fstatus == "")
                {
                    objCmd.Parameters.AddWithValue("@AO_Forwarded", DBNull.Value);
                }
                else
                {
                    objCmd.Parameters.AddWithValue("@AO_Forwarded", fstatus);
                }
                if (filepath == "")
                {
                    objCmd.Parameters.AddWithValue("@AO_FilePath", DBNull.Value);
                }
                else
                {
                    objCmd.Parameters.AddWithValue("@AO_FilePath", filepath);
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

        public bool UpdateSECAsstApproverejectstatus(string status, string regid, string remarks, string updateby, string fstatus,string filepath)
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
                objCmd = new SqlCommand("Req_SA_Status_Update", con);
                objCmd.CommandType = CommandType.StoredProcedure;
                objCmd.Parameters.AddWithValue("@ProjectID", regid);
                objCmd.Parameters.AddWithValue("@Status", status);
                objCmd.Parameters.AddWithValue("@Remarks", remarks);
                objCmd.Parameters.AddWithValue("@CreatedBy", updateby);
                if (fstatus == "")
                {
                    objCmd.Parameters.AddWithValue("@SA_Forwarded", DBNull.Value);
                }
                else
                {
                    objCmd.Parameters.AddWithValue("@SA_Forwarded", fstatus);
                }
                if (filepath == "")
                {
                    objCmd.Parameters.AddWithValue("@SA_FilePath", DBNull.Value);
                }
                else
                {
                    objCmd.Parameters.AddWithValue("@SA_FilePath", filepath);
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
        public bool UpdateLAOApproverejectstatus(string status, string regid, string remarks, string updateby)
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
                objCmd = new SqlCommand("Req_JC_Status_Update", con);
                objCmd.CommandType = CommandType.StoredProcedure;
                objCmd.Parameters.AddWithValue("@ProjectID", regid);
                objCmd.Parameters.AddWithValue("@Status", status);
                objCmd.Parameters.AddWithValue("@Remarks", remarks);
                objCmd.Parameters.AddWithValue("@CreatedBy", updateby);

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
        public bool UpdateApproverejectstatus(string status, string regid, string remarks,string updateby,string filepath)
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
                objCmd = new SqlCommand("Requiring_Body_Status_Update", con);
                objCmd.CommandType = CommandType.StoredProcedure;
                objCmd.Parameters.AddWithValue("@RegistrationID", regid);
                objCmd.Parameters.AddWithValue("@StatusID", status);
                objCmd.Parameters.AddWithValue("@Remarks", remarks);
                objCmd.Parameters.AddWithValue("@Update_By", updateby);
                objCmd.Parameters.AddWithValue("@Comm_FilePath", filepath);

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
        public bool UpdatePNLAOApproverejectstatus(string regid, string remarks, string updateby)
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
                objCmd = new SqlCommand("Update_PN_Generated_LAO", con);
                objCmd.CommandType = CommandType.StoredProcedure;
                objCmd.Parameters.AddWithValue("@PNID", regid);
            
                objCmd.Parameters.AddWithValue("@LAO_Remarks", remarks);
                objCmd.Parameters.AddWithValue("@Create_By", updateby);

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

        public DataTable CommissionerApproveUpdate(string status, string regid, string remarks, string updateby)
        {

            SqlConnection con = Connections2.GetConnection();

            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand objCmd = new SqlCommand();
                objCmd.CommandTimeout = 300;
                objCmd.CommandType = CommandType.StoredProcedure;
                objCmd.CommandText = "Requiring_Body_Status_Update";
              
              
                objCmd.Parameters.AddWithValue("@RegistrationID", regid);
                objCmd.Parameters.AddWithValue("@StatusID", status);
                objCmd.Parameters.AddWithValue("@Remarks", remarks);
                objCmd.Parameters.AddWithValue("@Update_By", updateby);

                objCmd.Connection = con;
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(objCmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }

        public bool UpdateApproverejectstatusSUP(string status, string regid, string remarks, string updateby,string filepath)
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
                objCmd = new SqlCommand("Requiring_Body_Status_Update_Sup", con);
                objCmd.CommandType = CommandType.StoredProcedure;
                objCmd.Parameters.AddWithValue("@RegistrationID", regid);
                objCmd.Parameters.AddWithValue("@StatusID", status);
                objCmd.Parameters.AddWithValue("@Remarks", remarks);
                objCmd.Parameters.AddWithValue("@Update_By", updateby);
                objCmd.Parameters.AddWithValue("@Sup_FilePath", filepath);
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

        public bool UpdateApproverejectstatusJoint(string status, string regid, string remarks, string updateby,string filepath)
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
                objCmd = new SqlCommand("Requiring_Body_Status_Update_JD", con);
                objCmd.CommandType = CommandType.StoredProcedure;
                objCmd.Parameters.AddWithValue("@RegistrationID", regid);
                objCmd.Parameters.AddWithValue("@StatusID", status);
                objCmd.Parameters.AddWithValue("@Remarks", remarks);
                objCmd.Parameters.AddWithValue("@Update_By", updateby);
                objCmd.Parameters.AddWithValue("@JD_FilePath", filepath);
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


        public bool InsertSchemaRR(SchemaDocs sd)
        {
            bool result = false;
            SqlConnection con = Connections2.GetConnection();
            SqlCommand objCmd = null;

            try
            {

                objCmd = new SqlCommand("Insert_DRAFT_SCHEME_RR", con);
                objCmd.CommandType = CommandType.StoredProcedure;
                objCmd.Parameters.AddWithValue("@ProjectID", sd.ProjectID);

                objCmd.Parameters.AddWithValue("@RequisitionNo", sd.RequisitionNo);
                objCmd.Parameters.AddWithValue("@PIN", sd.PNID);
                objCmd.Parameters.AddWithValue("@Scheme_Proforma", sd.Scheme_Proforma);
                objCmd.Parameters.AddWithValue("@Scheme_tables", sd.Scheme_tables);
                objCmd.Parameters.AddWithValue("@Annexure_1", sd.Annexure_1);
                objCmd.Parameters.AddWithValue("@Annexure_2", sd.Annexure_2);
                objCmd.Parameters.AddWithValue("@Annexure_3", sd.Annexure_3);
                objCmd.Parameters.AddWithValue("@Annexure_4", sd.Annexure_4);
                objCmd.Parameters.AddWithValue("@Annexure_5", sd.Annexure_5);
                objCmd.Parameters.AddWithValue("@Remarks", sd.Remarks);
                objCmd.Parameters.AddWithValue("@Annexure_6", sd.Annexure_6);
                objCmd.Parameters.AddWithValue("@Annexure_7", sd.Annexure_7);
                objCmd.Parameters.AddWithValue("@CreatedBy", sd.Created_by);
       
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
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


        //userTokenRegistration start Naresh
        public DataTable Insert_UserTokenRegistration(string Token_ID, string Issuer_Name, string Serial_Number,
                                                       string Org_Name, string Address, string label_No,
                                                     DateTime Valid_From, DateTime Valid_To, string Createdby,
                                                     string TokenType, string Tokenassignto, string Encryptiontype , string KeyID)
                                                                
        {
            //@KeyID
            int status = 0; string ReqID = string.Empty; bool Issucces = false;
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
                cmd.CommandText = "Insert_User_TokenReg";
                cmd.Parameters.AddWithValue("@Token_ID", Token_ID);
                cmd.Parameters.AddWithValue("@Issuer_Name", Issuer_Name);
                cmd.Parameters.AddWithValue("@Serial_Number", Serial_Number);
                cmd.Parameters.AddWithValue("@Org_Name", Org_Name);
                cmd.Parameters.AddWithValue("@Address", Address);
                cmd.Parameters.AddWithValue("@label_No", label_No);
                cmd.Parameters.AddWithValue("@Valid_From", Valid_From);
                cmd.Parameters.AddWithValue("@Valid_To", Valid_To);
                cmd.Parameters.AddWithValue("@Createdby", Createdby);
                cmd.Parameters.AddWithValue("@TokenType", TokenType);
                cmd.Parameters.AddWithValue("@Tokenassignto", Tokenassignto);
                cmd.Parameters.AddWithValue("@Encryptiontype", Encryptiontype);
                cmd.Parameters.AddWithValue("@KeyID", KeyID);
                cmd.Connection = con;
                // con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }
        //users registration end

        // Token Validation Start Naresh
        public DataTable GetTokenDetails(string userid)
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
                cmd.CommandText = "Get_LoginTokenDetails";
                cmd.Parameters.AddWithValue("@Loginid", userid);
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

        // Token Validation End


    }
}
