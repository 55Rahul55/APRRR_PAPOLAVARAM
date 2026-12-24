using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
   public class TokenEncryDAL
    {

        public DataTable Insert_DigitalToken_UserRecordWiseHashCode_Details(string ProjectID, string UniqueID, string Token_ID, string DigitalTokenKeyID, string SigningText, string HashCode, string CreatedBy)
        {

            SqlConnection con = Connections2.GetAPRRPACKAGEConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Insert_DigitalToken_UserRecordWiseHashCode_Details";
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                cmd.Parameters.AddWithValue("@UniqueID", UniqueID);
               // cmd.Parameters.AddWithValue("@LoginID", Token_Sign_Obj.ProjectID);
                cmd.Parameters.AddWithValue("@Token_ID", Token_ID);
                cmd.Parameters.AddWithValue("@DigitalTokenKeyID", DigitalTokenKeyID);
                cmd.Parameters.AddWithValue("@SigningText", SigningText);
                cmd.Parameters.AddWithValue("@HashCode", HashCode);
                cmd.Parameters.AddWithValue("@CreatedBy", CreatedBy);
                cmd.Connection = con;
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }

        public DataTable InsertSample(string ProjectID, string ProjectName, string TokenNo, string TokenName, string CreatedBy)
        {
            //ProjectID,ProjectName,TokenNo,TokenName,CreatedBy
            SqlConnection con = Connections2.GetAPRRPACKAGEConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Insert_Sample_Test";
                cmd.Parameters.AddWithValue("@ProjectID", ProjectID);
                cmd.Parameters.AddWithValue("@ProjectName", ProjectName);
                cmd.Parameters.AddWithValue("@TokenNo", TokenNo);
                cmd.Parameters.AddWithValue("@TokenName", TokenName);
                cmd.Parameters.AddWithValue("@CreatedBy", CreatedBy);
                cmd.Connection = con;
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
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

    public class UserRecordWiseHashCode_Params
    {
        public string ProjectID { get; set; }
        public string UniqueID { get; set; }
        public string Token_ID { get; set; }
        public string DigitalTokenKeyID { get; set; }
        public string SigningText { get; set; }
        public string HashCode { get; set; }
        public string CreatedBy { get; set; }
       
    }
}
