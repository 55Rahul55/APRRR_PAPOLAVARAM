using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
  public  class BrowserHistoryDAL
    {
        public bool InsertBrowserDetails(string Type, string Browser, string version, string IpAddress, string Platform, string FormUrl, string CreatedBy)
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
                objCmd = new SqlCommand("Insert_Browser", con);
                objCmd.CommandType = CommandType.StoredProcedure;
                
                objCmd.Parameters.Add("@Type", Type.Trim());
                objCmd.Parameters.Add("@Browser", Browser.Trim());
                objCmd.Parameters.Add("@version", version.Trim());
                objCmd.Parameters.Add("@IpAddress", IpAddress.Trim());
                objCmd.Parameters.Add("@Platform", Platform.Trim());
                objCmd.Parameters.Add("@FormUrl", FormUrl.Trim());
                objCmd.Parameters.Add("@CreatedBy", CreatedBy.Trim());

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
    }
}
