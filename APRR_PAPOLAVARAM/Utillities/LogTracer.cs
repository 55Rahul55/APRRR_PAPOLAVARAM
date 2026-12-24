using BAL.BusinessObject.Common;
using DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Web;

namespace APRR_PAPOLAVARAM.Utillities
{
    public static class LogTracer
    {
        public static void TracingInformation(string UserId)
        {
            string systemName = string.Empty;
            string systemIPAddress = string.Empty;
            string browserNameandVersion = string.Empty;
            string osName = string.Empty;
            string macAddress = string.Empty;
            string currentPageName = string.Empty;
            string currentPageURL = string.Empty;
            string currentVisitorDetails = string.Empty;
            string currentMethod = string.Empty;

            systemName = Dns.GetHostName();//System Name
            systemIPAddress = Dns.GetHostByName(systemName).AddressList[0].ToString();//System IP Address
            browserNameandVersion = HttpContext.Current.Request.Browser.Browser + " , " + HttpContext.Current.Request.Browser.Version;//Browser Name and Version name            

            OperatingSystem os = Environment.OSVersion;
            osName = os.Platform + " , " + os.Version + " , " + os.VersionString;

            //Find Client MAC Address Start

            foreach (NetworkInterface nic in NetworkInterface.GetAllNetworkInterfaces())
            {
                if (nic.OperationalStatus == OperationalStatus.Up && (!nic.Description.Contains("Virtual") && !nic.Description.Contains("Pseudo")))
                {
                    if (nic.GetPhysicalAddress().ToString() != "")
                    {
                        macAddress = nic.GetPhysicalAddress().ToString();
                    }
                }
            }
            //Find Client MAC Address End         
            currentPageName = GetCurrentPageName();//Current PageName
            currentPageURL = GetCurrentPageUrl();//Current URL
            currentVisitorDetails = GetVisitorDetails();//Virtual IP Address
            ///
            StackTrace stackTrace = new StackTrace();
            StackFrame stackFrame = stackTrace.GetFrame(0);
            currentMethod = stackFrame.GetMethod().Name;//Method Name or Event Name

            //Insert the Error Details into Database Start            
            LogTracerBO objBO = new LogTracerBO();
            objBO.systemName = Convert.ToString(systemName);
            objBO.systemIPAddress = Convert.ToString(systemIPAddress);
            objBO.browserNameandVersion = Convert.ToString(browserNameandVersion);
            objBO.osName = Convert.ToString(osName);
            objBO.macAddress = Convert.ToString(macAddress);
            objBO.currentPageName = Convert.ToString(currentPageName);
            objBO.currentPageURL = Convert.ToString(currentPageURL);
            objBO.currentVisitorDetails = Convert.ToString(currentVisitorDetails);
            objBO.currentMethod = Convert.ToString(currentMethod);
            objBO.CreatedBy = Decrypted.DecryptIt(Convert.ToString(UserId));

            int count = 0;

            using (SqlConnection con = Connections2.GetConnection())
            {
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }

                using (SqlTransaction tx = con.BeginTransaction(IsolationLevel.ReadCommitted))
                {
                    using (SqlCommand cmd = new SqlCommand("LogTracerDetails_INSERT", con, tx))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@P_systemName", objBO.systemName);
                        cmd.Parameters.AddWithValue("@P_systemIPAddress", objBO.systemIPAddress);
                        cmd.Parameters.AddWithValue("@P_browserNameandVersion", objBO.browserNameandVersion);
                        cmd.Parameters.AddWithValue("@P_osName", objBO.osName);
                        cmd.Parameters.AddWithValue("@P_macAddress", objBO.macAddress);
                        cmd.Parameters.AddWithValue("@P_currentPageName", objBO.currentPageName);
                        cmd.Parameters.AddWithValue("@P_currentPageURL", objBO.currentPageURL);
                        cmd.Parameters.AddWithValue("@P_currentVisitorDetails", objBO.currentVisitorDetails);
                        cmd.Parameters.AddWithValue("@P_currentMethod", objBO.currentMethod);
                        cmd.Parameters.AddWithValue("@P_CreatedBy", objBO.CreatedBy);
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

        public static string GetCurrentPageName()
        {
            string Path = System.Web.HttpContext.Current.Request.Url.AbsolutePath;
            System.IO.FileInfo Info = new System.IO.FileInfo(Path);
            string pageName = Info.Name;
            return pageName;
        }

        internal static string GetCurrentPageUrl()
        {
            return HttpContext.Current.Request.Url.AbsoluteUri;
        }
        internal static string GetVisitorDetails()
        {
            string varIPAddress = string.Empty;
            string varVisitorCountry = string.Empty;
            string varIpAddress = string.Empty;
            varIpAddress = HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"];
            if (string.IsNullOrEmpty(varIpAddress))
            {
                if (HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"] != null)
                {
                    varIpAddress = HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"];
                }
            }

            //varIPAddress = (System.Web.UI.Page)Request.ServerVariables["HTTP_X_FORWARDED_FOR"];    
            if (varIPAddress == "" || varIPAddress == null)
            {
                if (HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"] != null)
                {
                    varIpAddress = HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"];
                }
            }
            //varIPAddress = Request.ServerVariables["REMOTE_ADDR"];
            return varIpAddress;
        }
    }
}