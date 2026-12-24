using System.Data.SqlClient;

namespace DAL
{
    public class Connections2
    {
        private static SqlConnection GetConnection(string server, 
                                                    string userName,
                                                    string password,
                                                    string database)
        {
            string connectionString = "server=" + server + ";"
                    + "uid=" + userName + ";"
                    + "pwd=" + password + ";"
                    + "database=" + database + "; Pooling= false";
            return (new SqlConnection(connectionString));
        }
                
        public static SqlConnection GetConnection()
        {
            //  LIVE    
            //return GetConnection("10.96.43.86", "sa", "sa@12345", "APRR");//Live DB 86   
            //  return GetConnection("10.96.43.86", "sa", "sa@12345", "APRR_Packages");
            //  UAT         
            return GetConnection("10.10.120.224\\TMSDB", "tmsstguser", "Tm$T621Ogin0O9", "APRR");//Live DB 86
        }
        public static SqlConnection GetAPRRPACKAGEConnection()
        {
            //  LIVE    
            //return GetConnection("10.96.43.86", "sa", "sa@12345", "APRR_Packages");//Live DB 86    
            //  return GetConnection("APOTPT-UATDB04", "APCRDAUAT", "1qaz!QAZ", "APRR_Packages");//UAT DB 101.86
            //  UAT              
            return GetConnection("10.10.120.224\\TMSDB", "tmsstguser", "Tm$T621Ogin0O9", "APRR_Packages");//Live DB 86
        }

    }
}
