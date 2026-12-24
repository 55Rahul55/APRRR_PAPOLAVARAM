using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAL
{
   public class BrowserHistoryBAL
    {
        public bool InsertBrowserDetails(string Type, string Browser, string version, string IpAddress, string Platform, string FormUrl, string CreatedBy)
        {
            bool Result = false;
            try
            {
                BrowserHistoryDAL objdal = new BrowserHistoryDAL();
                Result = objdal.InsertBrowserDetails(Type, Browser, version, IpAddress, Platform, FormUrl, CreatedBy);
            }
            catch (Exception Ex)
            {
                //throw new Exception(Ex.Message.ToString());
            }
            return Result;
        }
    }
}
