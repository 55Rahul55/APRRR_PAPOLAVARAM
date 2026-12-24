using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
  public   class SignDAL
    {
        public DataTable ValidateSign(string UserID,string tokenid)
        {

            SqlConnection con = Connections2.GetAPRRPACKAGEConnection();
            //   string connstring = Connections.connectionstring;
            //  SqlConnection con = new SqlConnection(Connections.connectionstring);
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Get_LoginTokenDetails";
                cmd.Parameters.AddWithValue("@Loginid", UserID);
                cmd.Connection = con;
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }

        public DataTable Insert_Sign_Details(string Userid, string Roleid, string Projectid, string Reqid, string PNID, string DDID, string SignedText, string EncText, string createdby)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Sign_Details_Insert";
                cmd.Parameters.AddWithValue("@Userid", Userid);
                cmd.Parameters.AddWithValue("@Roleid", Roleid);
                // cmd.Parameters.AddWithValue("@LoginID", Token_Sign_Obj.ProjectID);
                cmd.Parameters.AddWithValue("@Projectid", Projectid);
                cmd.Parameters.AddWithValue("@Reqid", Reqid);
                cmd.Parameters.AddWithValue("@PNID", PNID);
                cmd.Parameters.AddWithValue("@DDID", DDID);
                cmd.Parameters.AddWithValue("@SignedText", SignedText);
                cmd.Parameters.AddWithValue("@EncText", EncText);
                cmd.Parameters.AddWithValue("@createdby", createdby);
                cmd.Connection = con;
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }


        public DataTable Insert_Sign_Details_scheme(string Userid, string Roleid, string Distid, string mandalid, string villageid, string habitation, string SignedText, string EncText, string createdby)
        {

            SqlConnection con = Connections2.GetConnection();
            DataTable dthistory = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Sign_Details_Insert_Scheme";
                cmd.Parameters.AddWithValue("@Userid", Userid);
                cmd.Parameters.AddWithValue("@Roleid", Roleid);
                // cmd.Parameters.AddWithValue("@LoginID", Token_Sign_Obj.ProjectID);
                cmd.Parameters.AddWithValue("@Distid", Distid);
                cmd.Parameters.AddWithValue("@mandalid", mandalid);
                cmd.Parameters.AddWithValue("@villageid", villageid);
                cmd.Parameters.AddWithValue("@habitation", habitation);
                cmd.Parameters.AddWithValue("@SignedText", SignedText);
                cmd.Parameters.AddWithValue("@EncText", EncText);
                cmd.Parameters.AddWithValue("@createdby", createdby);
                cmd.Connection = con;
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dthistory);
                return dthistory;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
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
