using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
   public class SchemeAprrovalDAL
    {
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
                //Get_PdfFamilydetailsbyPDFIF(@PDFID Nvarchar(50)) Get_PdfFamilydetailsbyPDFID(@PDFID 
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


        public DataTable Get_HabitationMaster(string DistrictID, string MandalID, string villageid)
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
                cmd.CommandText = "Get_Habitaions";
                cmd.Parameters.AddWithValue("@did", DistrictID);
                cmd.Parameters.AddWithValue("@mid", MandalID);
                cmd.Parameters.AddWithValue("@vid", villageid);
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
        public DataSet GetScheme(string Distid, string MandalID, string Villageid, string Habitation)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_DRAFT_SCHEME_Details_new";
                cmd.Parameters.AddWithValue("@DistID", Distid);
                cmd.Parameters.AddWithValue("@MandalID", MandalID);
                cmd.Parameters.AddWithValue("@VillageID", Villageid);
                cmd.Parameters.AddWithValue("@Habitation", Habitation);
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

    
        #region RRO Procs
        public bool InsertSchemaRR(SchemaDocs sd)
        {
            bool result = false;
            SqlConnection con = Connections2.GetConnection();
            SqlCommand objCmd = null;

            try
            {

                objCmd = new SqlCommand("Insert_DRAFT_SCHEME_RR_new", con);
                objCmd.CommandType = CommandType.StoredProcedure;
              
                   
                objCmd.Parameters.AddWithValue("@Distid", sd.DistID);
                objCmd.Parameters.AddWithValue("@Mandalid", sd.MandalID);
                objCmd.Parameters.AddWithValue("@Villageid", sd.VillageID);
                objCmd.Parameters.AddWithValue("@Habitation", sd.HabitationID);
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

        public bool UpdateRROPAApproverejectstatus(string status, string remarks, string distid, string mandalid, string villagid, string habittionid, string updatedby)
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
                objCmd = new SqlCommand("RRO_PA_Update_NEW", con);
                objCmd.CommandType = CommandType.StoredProcedure;
                objCmd.Parameters.AddWithValue("@Distid", distid);
                objCmd.Parameters.AddWithValue("@Status", status);
                objCmd.Parameters.AddWithValue("@Remarks", remarks);
                objCmd.Parameters.AddWithValue("@Mandalid", mandalid);
                objCmd.Parameters.AddWithValue("@villageid", villagid);
                objCmd.Parameters.AddWithValue("@habitation", habittionid);
                objCmd.Parameters.AddWithValue("@Create_By", updatedby);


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


        public DataSet GetRRORemarks(string Distid, string MandalID, string Villageid, string Habitation)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Remarks_RRO_DT_DEO";
                cmd.Parameters.AddWithValue("@DistID", Distid);
                cmd.Parameters.AddWithValue("@MandalID", MandalID);
                cmd.Parameters.AddWithValue("@VillageID", Villageid);
                cmd.Parameters.AddWithValue("@Habitation", Habitation);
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


        public DataSet GetPARemarks(string Distid, string MandalID, string Villageid, string Habitation)
        {

            SqlConnection con = Connections2.GetConnection();
            DataSet dthistory = new DataSet();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_Remarks_PA_SS_DEO";
                cmd.Parameters.AddWithValue("@DistID", Distid);
                cmd.Parameters.AddWithValue("@MandalID", MandalID);
                cmd.Parameters.AddWithValue("@VillageID", Villageid);
                cmd.Parameters.AddWithValue("@Habitation", Habitation);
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


        #region RRODT procs

        public bool UpdateDeputytahildarApproverejectstatus(string status, string remarks, string distid, string mandalid, string villagid, string habittionid, string updatedby)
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
                objCmd = new SqlCommand("RRO_DT_Update_NEW", con);
                objCmd.CommandType = CommandType.StoredProcedure;
                objCmd.Parameters.AddWithValue("@Distid", distid);
                objCmd.Parameters.AddWithValue("@Status", status);
                objCmd.Parameters.AddWithValue("@Remarks", remarks);
                objCmd.Parameters.AddWithValue("@Mandalid", mandalid);
                objCmd.Parameters.AddWithValue("@villageid", villagid);
                objCmd.Parameters.AddWithValue("@habitation", habittionid);
                objCmd.Parameters.AddWithValue("@Create_By", updatedby);
              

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

        public bool UpdateDEOApproverejectstatus(string status, string remarks, string distid, string mandalid, string villagid, string habittionid, string updatedby)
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
                objCmd = new SqlCommand("RRO_DEO_Update_NEW", con);
                objCmd.CommandType = CommandType.StoredProcedure;
                objCmd.Parameters.AddWithValue("@Distid", distid);
                objCmd.Parameters.AddWithValue("@Status", status);
                objCmd.Parameters.AddWithValue("@Remarks", remarks);
                objCmd.Parameters.AddWithValue("@Mandalid", mandalid);
                objCmd.Parameters.AddWithValue("@villageid", villagid);
                objCmd.Parameters.AddWithValue("@habitation", habittionid);
                objCmd.Parameters.AddWithValue("@Create_By", updatedby);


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

        #region PA
        public bool UpdatetoCOLSchemePR(SchemaDocs sd)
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
                objCmd = new SqlCommand("Update_DRAFT_SCHEME_PA_new", con);
                objCmd.CommandType = CommandType.StoredProcedure;
                objCmd.Parameters.AddWithValue("@StatusID", sd.Status);
                objCmd.Parameters.AddWithValue("@Remarks", sd.Remarks);
                objCmd.Parameters.AddWithValue("@Distid", sd.DistID);
                objCmd.Parameters.AddWithValue("@Mandalid", sd.MandalID);
                objCmd.Parameters.AddWithValue("@Villageid", sd.VillageID);
                objCmd.Parameters.AddWithValue("@Habitation", sd.HabitationID);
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


        public bool UpdatePA_TO_SS_status(string status, string remarks, string distid, string mandalid, string villagid, string habittionid, string updatedby)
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
                objCmd = new SqlCommand("PA_Update_NEW", con);
                objCmd.CommandType = CommandType.StoredProcedure;
                objCmd.Parameters.AddWithValue("@Distid", distid);
                objCmd.Parameters.AddWithValue("@Status", status);
                objCmd.Parameters.AddWithValue("@Remarks", remarks);
                objCmd.Parameters.AddWithValue("@Mandalid", mandalid);
                objCmd.Parameters.AddWithValue("@villageid", villagid);
                objCmd.Parameters.AddWithValue("@habitation", habittionid);
                objCmd.Parameters.AddWithValue("@Create_By", updatedby);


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
        public bool UpdatePASS_TO_DEO_status(string status, string remarks, string distid, string mandalid, string villagid, string habittionid, string updatedby)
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
                objCmd = new SqlCommand("PA_Sec_Supt_Update_NEW", con);
                objCmd.CommandType = CommandType.StoredProcedure;
                objCmd.Parameters.AddWithValue("@Distid", distid);
                objCmd.Parameters.AddWithValue("@Status", status);
                objCmd.Parameters.AddWithValue("@Remarks", remarks);
                objCmd.Parameters.AddWithValue("@Mandalid", mandalid);
                objCmd.Parameters.AddWithValue("@villageid", villagid);
                objCmd.Parameters.AddWithValue("@habitation", habittionid);
                objCmd.Parameters.AddWithValue("@Create_By", updatedby);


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

        public bool UpdatePADEO_SS_Approverejectstatus(string status, string remarks, string distid, string mandalid, string villagid, string habittionid, string updatedby)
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
                objCmd = new SqlCommand("PA_DEO_Update_NEW", con);
                objCmd.CommandType = CommandType.StoredProcedure;
                objCmd.Parameters.AddWithValue("@Distid", distid);
                objCmd.Parameters.AddWithValue("@Status", status);
                objCmd.Parameters.AddWithValue("@Remarks", remarks);
                objCmd.Parameters.AddWithValue("@Mandalid", mandalid);
                objCmd.Parameters.AddWithValue("@villageid", villagid);
                objCmd.Parameters.AddWithValue("@habitation", habittionid);
                objCmd.Parameters.AddWithValue("@Create_By", updatedby);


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
    }
}
