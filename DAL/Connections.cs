using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace DAL
{
    public class Connections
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

        //


        public static SqlConnection GetTestConnection()
        {
            // LIVE
            return GetConnection("10.96.61.42", "housing", "H0u$!ng$2021", "APSHCHousing");//Live DB 42 

            //  UAT    
            //return GetConnection("10.96.61.47", "sa", "sa@12345", "APSHCHousing");//UAT DB 47
        }

        public static SqlConnection GetConnection()
        {
            //  LIVE    
            return GetConnection("10.96.61.42", "housing", "H0u$!ng$2021", "APSHCHousing");//Live DB 42   

            //  UAT         
            //return GetConnection("10.96.61.47", "sa", "sa@12345", "APSHCHousing");//UAT DB 47
        }

        //public static SqlConnection GetConnection_Housing()
        //{
        //    //LIVE
        //    //return GetConnection("10.96.61.42", "housing", "H0u$!ng$2021", "APSHCHousing");//Live DB 42

        //    //UAT
        //    return GetConnection("10.96.61.47", "sa", "sa@12345", "APSHCHousing");//UAT DB 47
        //}
        public static SqlConnection GetConnectionLIVE()
        {
            //LIVE      
            return GetConnection("10.96.61.42", "housing", "H0u$!ng$2021", "APSHCHousing");//Live DB 42

        }



    }
}
