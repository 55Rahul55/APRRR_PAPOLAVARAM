using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAL.BusinessObject.Common
{
    public class CommonBO
    {
        public string IPAddress { get; set; }
        public string CreatedBy { get; set; }

        //--------------Web Service related Properties Start--------------------------//
        //Web Service related Properties Start
        public string URI { get; set; }

        public string result { get; set; }

        public string WebServiceUserId { get; set; }
        public string WebServicePassword { get; set; }

        //Web Service related Properties End

        //-----------------------Related Properties-------------------------------//

        //Exception Related Properties Start

        public string ErrorMessage { get; set; }
        public string ErrorStackTrace { get; set; }
        public string ErrorSource { get; set; }
        public string ErrorTargetSite { get; set; }
        public string ErrorURL { get; set; }

        //Exception Related Properties End


        //Signin/Login Related Properties Start
        public string UserId { get; set; }
        public string Password { get; set; }

        public string Rno { get; set; }

        public string Successflag { get; set; }

        public DateTime LastLogin { get; set; }
        //Signin/Login Related Properties End


        //Event Tracer Logs Related Properties Start
        //systemName, systemIPAddress, browserNameandVersion, osName, macAddress, currentPageName, currentPageURL, currentVisitorDetails, currentMethod
        public string systemName { get; set; }
        public string systemIPAddress { get; set; }
        public string browserNameandVersion { get; set; }
        public string osName { get; set; }
        public string macAddress { get; set; }
        public string currentPageName { get; set; }
        public string currentPageURL { get; set; }
        public string currentVisitorDetails { get; set; }
        public string currentMethod { get; set; }

        //Event Tracer Logs Related Properties End

    }
}
