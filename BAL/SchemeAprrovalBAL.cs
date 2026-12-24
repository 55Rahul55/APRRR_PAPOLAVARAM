using DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAL
{
   public class SchemeAprrovalBAL
    {
        SchemeAprrovalDAL obj = new SchemeAprrovalDAL();
        public DataTable Get_DistrictMaster()
        {
            return obj.Get_DistrictMaster();
        }
        public DataTable Get_MandalMaster(string DistrictID)
        {
            return obj.Get_MandalMaster(DistrictID);
        }
        public DataTable Get_VillageMaster(string DistrictID, string MandalID)
        {
            return obj.Get_VillageMaster(DistrictID, MandalID);
        }
        public DataTable Get_HabitationMaster(string DistrictID, string MandalID,string villageid)
        {
            return obj.Get_HabitationMaster(DistrictID, MandalID,villageid);
        }
        public DataSet GetScheme(string Distid, string MandalID, string Villageid,string Habitation)
        {
          
            return obj.GetScheme(Distid, MandalID, Villageid,Habitation);
        }
       
        #region RRO Methods
        public bool InsertSchemaRR(SchemaDocs sd)
        {

            return obj.InsertSchemaRR(sd);
        }
        public DataSet GetRRORemarks(string Distid, string MandalID, string Villageid, string Habitation)
        {

            return obj.GetRRORemarks(Distid, MandalID, Villageid, Habitation);
        }
        public DataSet GetPARemarks(string Distid, string MandalID, string Villageid, string Habitation)
        {

            return obj.GetPARemarks(Distid, MandalID, Villageid, Habitation);
        }
        #endregion

        #region RRODT
        public bool UpdateDeputytahildarApproverejectstatus(string status, string remarks, string distid, string mandalid, string villagid, string habittionid, string updatedby)
        {

            return obj.UpdateDeputytahildarApproverejectstatus(status, remarks, distid, mandalid, villagid, habittionid, updatedby);
        }
        public bool UpdateDEOApproverejectstatus(string status, string remarks, string distid, string mandalid, string villagid, string habittionid, string updatedby)
        {

            return obj.UpdateDEOApproverejectstatus(status, remarks, distid, mandalid, villagid, habittionid, updatedby);
        }
        public bool UpdateRROApproverejectstatus(string status, string remarks, string distid, string mandalid, string villagid, string habittionid, string updatedby)
        {

            return obj.UpdateRROPAApproverejectstatus(status, remarks, distid, mandalid, villagid, habittionid, updatedby);
        }
        #endregion

        #region PA
        public bool UpdatetoCOLSchemePR(SchemaDocs sd)
        {
           
            return obj.UpdatetoCOLSchemePR(sd);
        }
        public bool UpdatePA_TO_SS_status(string status, string remarks, string distid, string mandalid, string villagid, string habittionid, string updatedby)
        {

            return obj.UpdatePA_TO_SS_status(status, remarks, distid, mandalid, villagid, habittionid, updatedby);
        }

        public bool UpdatePASS_TO_DEO_status(string status, string remarks, string distid, string mandalid, string villagid, string habittionid, string updatedby)
        {

            return obj.UpdatePASS_TO_DEO_status(status, remarks, distid, mandalid, villagid, habittionid, updatedby);
        }
        public bool UpdatePADEO_SS_Approverejectstatus(string status, string remarks, string distid, string mandalid, string villagid, string habittionid, string updatedby)
        {

            return obj.UpdatePADEO_SS_Approverejectstatus(status, remarks, distid, mandalid, villagid, habittionid, updatedby);
        }
        #endregion
    }
}
