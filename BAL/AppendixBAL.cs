using DAL;
using DAL.VModels;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAL
{
    public class AppendixBAL
    {

        public DataTable GetProjectNameAndDeptNameBAL(string regId)
        {
            AppendixDAL adl = new AppendixDAL();
            return adl.GetProJNameAndDeptNameDAL(regId);
        }
        public DataTable Get_Appendix3_Details_BAL(string regId)
        {
            AppendixDAL adl = new AppendixDAL();
            return adl.Get_Appendix3_Details_DAL(regId);
        }
        public DataTable Get_Appendix2_Details_BAL(string regId)
        {
            AppendixDAL adl = new AppendixDAL();
            return adl.Get_Appendix2_Details_DAL(regId);
        }
        public bool InsertAppendixTwoBAL(Appendix2VM apvm)
        {
            AppendixDAL adl = new AppendixDAL();
            return adl.InsertAppendixTwoDAL(apvm);
        }
        public bool InsertAppendix3BAL(string projectname, string depatletter, DateTime? date, decimal estprojectcost, string createdBy, DateTime? CreatedDate, string sysIp,string pid)
        {
            AppendixDAL adl = new AppendixDAL();
            return adl.InsertAppendix3DAL(projectname, depatletter, date, estprojectcost, createdBy, CreatedDate, sysIp,pid);
        }
        public DataTable UpdateAppendix3FinalSubBAL(string projectId,string path)
        {
            AppendixDAL adl = new AppendixDAL();
            return adl.Update_Appendix3_FinalSub_DAL(projectId,path);
        }
    }
}
