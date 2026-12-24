using DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace BAL
{
    public class MenuBAL
    {
        public DataSet GetROlebasedmultilevellinks(string RoleID, string ModuleID, string SubModuleID, string UserID)
        {
            MenuDAL obj = new MenuDAL();
            return obj.GetROlebasedmultilevellinks(RoleID, ModuleID, SubModuleID, UserID);
        }

        public long GetSequenceNumber(string TableName)
        {
            long seqno;
            try
            {
                MenuDAL CommonDB = new MenuDAL();
                seqno = CommonDB.GetSequenceNumber(TableName);
            }
            catch (Exception)
            {
                // throw new Exception(ex.Message);
                seqno = 00;
            }
            return seqno;
        }

        public DataSet GetRequests(string DistID, string ProjectID)
        {
            MenuDAL obj = new MenuDAL();
            return obj.GetRequests(DistID, ProjectID);
        }


        #region AllDashboardRequests
        public DataSet GetCOLDashboardRequests(string DistID)
        {
            MenuDAL obj = new MenuDAL();
            return obj.GetCOLDashboardRequests(DistID);
        }
        public DataSet GetDashboardRequestsStatelevel()
        {
            MenuDAL obj = new MenuDAL();
            return obj.GetDashboardRequestsStatelevel();
        }
        public DataSet GetProjectWiseApprovedPNs()
        {
            MenuDAL obj = new MenuDAL();
            return obj.GetProjectWiseApprovedPNs();
        }
        public DataSet GetProjectWiseApprovedPNsHome()
        {
            MenuDAL obj = new MenuDAL();
            return obj.GetProjectWiseApprovedPNsHome();
        }
        public DataSet GetProjectWiseApprovedDDs()
        {
            MenuDAL obj = new MenuDAL();
            return obj.GetProjectWiseApprovedDDs();
        }
        public DataSet GetProjectWiseApprovedDDsHome()
        {
            MenuDAL obj = new MenuDAL();
            return obj.GetProjectWiseApprovedDDsHome();
        }


        public DataSet GetProjectWiseApprovedPNsHomeScroll()
        {
            MenuDAL obj = new MenuDAL();
            return obj.GetProjectWiseApprovedPNsHomeScroll();
        }
        public DataSet GetProjectWiseApprovedDDsHomeScroll()
        {
            MenuDAL obj = new MenuDAL();
            return obj.GetProjectWiseApprovedDDsHomeScroll();
        }

        public DataSet GetJC_DashboardRequests(string DistID)
        {
            MenuDAL obj = new MenuDAL();
            return obj.GetJC_DashboardRequests(DistID);
        }
        public DataSet GetDRO_DashboardRequests(string DistID)
        {
            MenuDAL obj = new MenuDAL();
            return obj.GetDRO_DashboardRequests(DistID);
        }
        public DataSet GetLASUPT_DashboardRequests(string DistID)
        {
            MenuDAL obj = new MenuDAL();
            return obj.GetLASUPT_DashboardRequests(DistID);
        }
        public DataSet GetSA_DashboardRequests(string DistID)
        {
            MenuDAL obj = new MenuDAL();
            return obj.GetSA_DashboardRequests(DistID);
        }
        public DataSet GetCRRDashboardRequests(string DistID)
        {
            MenuDAL obj = new MenuDAL();
            return obj.GetCRRDashboardRequests(DistID);
        }
        public DataSet GetLAODashboardRequests(string UserId)
        {
            MenuDAL obj = new MenuDAL();
            return obj.GetLAODashboardRequests(UserId);
        }
        #endregion

        public DataSet GetRequestsPage(DashboardParams objPms)
        {
            MenuDAL obj = new MenuDAL();
            return obj.GetRequestsPage(objPms);
        }
        public DataSet GetsurveyData()
        {
            MenuDAL obj = new MenuDAL();
            return obj.GetsurveyData();
        }
        public DataTable GetInEligiblePDFRptData(string userid)
        {
            MenuDAL obj = new MenuDAL();
            return obj.GetIneligibilityPDFRptData(userid);
        }
        public DataTable GetRROEligibePDFReport()
        {
            MenuDAL obj = new MenuDAL();
            return obj.GetRROEligibePDFReport();
        }
    }
}
