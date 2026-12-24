using BAL.BusinessObject.Common;
using DAL;
using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Web;

namespace APRR_PAPOLAVARAM.Utillities
{
    public static class ErrorLog
    {

        public static void LogError(Exception ex, string UserId)
        {
            string message = string.Format("Time: {0}", DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss tt"));
            message += Environment.NewLine;
            message += "-----------------------------------------------------------";
            message += Environment.NewLine;
            message += string.Format("Message: {0}", Convert.ToString(ex.Message));
            message += Environment.NewLine;
            message += string.Format("StackTrace: {0}", Convert.ToString(ex.StackTrace));
            message += Environment.NewLine;
            message += string.Format("Source: {0}", Convert.ToString(ex.Source));
            message += Environment.NewLine;
            message += string.Format("TargetSite: {0}", Convert.ToString(ex.TargetSite));
            message += Environment.NewLine;
            message += "-----------------------------------------------------------";
            message += Environment.NewLine;

            //string path = @"E:\APSHCLPMU_ErrorLog";
        
            //if (!Directory.Exists(path))
            //{
            //    Directory.CreateDirectory(path);
            //}

            //path = path + "\\" +"ErrorLog"+DateTime.Now.ToString("-dd-MM-yyyy-(hh-mm-ss)")+".txt";

            //if (!File.Exists(path))
            //{
            //    File.Create(path);
            //}

            //using (StreamWriter writer = File.AppendText(path))
            //{
            //    writer.WriteLine(message);
            //    writer.Close();
            //}

            #region Commented without "using" logic Start

            ////Insert the Error Details into Database Start
            //ExceptionBO objBO = new ExceptionBO();

            //objBO.ErrorMessage = Convert.ToString(ex.Message);
            //objBO.ErrorStackTrace = Convert.ToString(ex.StackTrace);
            //objBO.ErrorSource = Convert.ToString(ex.Source);
            //objBO.ErrorTargetSite = Convert.ToString(ex.TargetSite);
            //objBO.CreatedBy = Convert.ToString(UserId);
            //objBO.IPAddress = Convert.ToString(getclientIP());
            //objBO.ErrorURL = Convert.ToString(HttpContext.Current.Request.Url);

            //int count = 0;
            //SqlConnection con = Connection.GetConnection();
            //if (con.State == ConnectionState.Closed)
            //{
            //    con.Open();
            //}

            //SqlTransaction tx = con.BeginTransaction(IsolationLevel.ReadCommitted);
            //SqlCommand cmd = new SqlCommand("ExceptionDetails_INSERT", con, tx);
            //cmd.CommandType = CommandType.StoredProcedure;
            //cmd.Parameters.AddWithValue("@P_ErrorMessage", objBO.ErrorMessage);
            //cmd.Parameters.AddWithValue("@P_ErrorSource", objBO.ErrorSource);
            //cmd.Parameters.AddWithValue("@P_ErrorStackTrace", objBO.ErrorStackTrace);
            //cmd.Parameters.AddWithValue("@P_ErrorTargetSite", objBO.ErrorTargetSite);
            //cmd.Parameters.AddWithValue("@P_ExceptionURL", objBO.ErrorURL);
            //cmd.Parameters.AddWithValue("@P_CreatedBy", objBO.CreatedBy);
            //cmd.Parameters.AddWithValue("@P_IPAddress", objBO.IPAddress);
            //count = cmd.ExecuteNonQuery();

            //if (count > 0)
            //{
            //    tx.Commit();
            //}
            //else
            //{
            //    tx.Rollback();
            //}
            //con.Close();
            ////Insert the Error Details into Database End

            #endregion

            //Insert the Error Details into Database Start            
            ExceptionBO objBO = new ExceptionBO();
            objBO.ErrorMessage = Convert.ToString(ex.Message);
            objBO.ErrorStackTrace = Convert.ToString(ex.StackTrace);
            objBO.ErrorSource = Convert.ToString(ex.Source);
            objBO.ErrorTargetSite = Convert.ToString(ex.TargetSite);
            objBO.CreatedBy = Decrypted.DecryptIt(Convert.ToString(UserId));//Convert.ToString(UserId);
            objBO.IPAddress = Convert.ToString(getclientIP());
            objBO.ErrorURL = Convert.ToString(HttpContext.Current.Request.Url);

            int count = 0;

            using (SqlConnection con = Connections2.GetConnection())
            {
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }

                using (SqlTransaction tx = con.BeginTransaction(IsolationLevel.ReadCommitted))
                {
                    using (SqlCommand cmd = new SqlCommand("ExceptionDetails_INSERT", con, tx))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@P_ErrorMessage", objBO.ErrorMessage);
                        cmd.Parameters.AddWithValue("@P_ErrorSource", objBO.ErrorSource);
                        cmd.Parameters.AddWithValue("@P_ErrorStackTrace", objBO.ErrorStackTrace);
                        cmd.Parameters.AddWithValue("@P_ErrorTargetSite", objBO.ErrorTargetSite);
                        cmd.Parameters.AddWithValue("@P_ExceptionURL", objBO.ErrorURL);
                        cmd.Parameters.AddWithValue("@P_CreatedBy", objBO.CreatedBy);
                        cmd.Parameters.AddWithValue("@P_IPAddress", objBO.IPAddress);
                        count = cmd.ExecuteNonQuery();

                        if (count > 0)
                        {
                            tx.Commit();
                        }
                        else
                        {
                            tx.Rollback();
                        }
                        con.Close();
                    }
                }
            }
            //Insert the Error Details into Database End
        }

        public static string getclientIP()
        {
            string result = string.Empty;
            try
            {
                string ip = HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"];
                if (!string.IsNullOrEmpty(ip))
                {
                    string[] ipRange = ip.Split(',');
                    int le = ipRange.Length - 1;
                    result = ipRange[0];
                }
                else
                {
                    result = HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"];
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return result;
        }
    }
}