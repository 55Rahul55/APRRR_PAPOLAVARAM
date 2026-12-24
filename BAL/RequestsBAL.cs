using DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAL
{
   public class RequestsBAL
    {
        RequestsDAL rDAL = new RequestsDAL();
        public DataSet GetRequests(string status)
        {
          
            return rDAL.GetRequests(status);
        }
        public DataSet GetAppointmentscount(string pid,string did,string role)
        {

            return rDAL.GetAppointmentscount(pid,did,role);
        }
        public DataSet GetAppRequests(string userid)
        {

            return rDAL.GetAppRequests(userid);
        }

        public DataSet GetRequestsSUP(string status)
        {

            return rDAL.GetRequestsSUP(status);
        }

        public DataSet GetRequestsJoint(string status,string userid)
        {

            return rDAL.GetRequestsJoint(status, userid);
        }
        public DataSet GetRequestsByid(string Regid,string role)
        {

            return rDAL.GetRequestsbyid(Regid,role);
        }
        public DataSet GetRequestsByidSign(string Regid)
        {

            return rDAL.GetRequestsbyidSign(Regid);
        }
        public DataSet GetRequisionSign(string Regid,string distid)
        {

            return rDAL.GetRequisionSign(Regid,distid);
        }

        public DataSet GetRequisionSignPN(string Regid, string distid,string PNID)
        {

            return rDAL.GetRequisionSignPN(Regid, distid, PNID);
        }
        public DataSet GetRequisionSignDD(string Regid, string distid, string PNID,string ddid)
        {

            return rDAL.GetRequisionSignDD(Regid, distid, PNID,ddid);
        }
        public DataSet GetRequisionLAOtoCOSign(string Regid, string distid)
        {

            return rDAL.GetRequisionLAOtoCOSign(Regid, distid);
        }
        public DataSet GetRequisionLAOtoCOSignPN(string Regid, string distid,string PNID)
        {

            return rDAL.GetRequisionLAOtoCOSignPN(Regid, distid,PNID);
        }

        public DataSet GetRequisionLAOtoCOPNDRAFTSign(string Regid, string distid,string pnid)
        {

            return rDAL.GetRequisionLAOtoCOPNDRAFTSign(Regid, distid, pnid);
        }

        public DataSet GetRequisionLAOtoCODDDRAFTSign(string Regid, string distid, string pnid,string DDID)
        {

            return rDAL.GetRequisionLAOtoCODDDRAFTSign(Regid, distid, pnid,DDID);
        }
        public DataSet GetRequestsByCOLid(string Regid)
        {

            return rDAL.GetRequestsByCOLid(Regid);
        }

        public DataSet GetRequestsBySECid(string Regid)
        {

            return rDAL.GetRequestsBySECid(Regid);
        }
        public DataSet GetSplcollectorDetails(string Projectid, string regid)
        {

            return rDAL.GetSplcollectorDetails(Projectid,regid);
        }
        public DataSet GetExcemptiondetails(string pid, string regid, string type)
        {

            return rDAL.GetExcemptiondetails(pid,regid,type);
        }
        public DataSet GetRequestByLAOid(string Regid)
        {

            return rDAL.GetRequestByLAOid(Regid);
        }

        public DataSet GetRequestByLAOidEdit(string Regid)
        {

            return rDAL.GetRequestByLAOidEdit(Regid);
        }
        #region TAHReqRpt
        public DataSet GetRequestsByTAHid(string Regid)
        {

            return rDAL.GetRequestsByTAHid(Regid);
        }

        public DataSet GetRequestsByTAHidEdit(string Regid)
        {

            return rDAL.GetRequestsByTAHidEdit(Regid);
        }
        #endregion
        public DataSet GetRequestsByJCid(string Regid)
        {

            return rDAL.GetRequestsByJCid(Regid);
        }
        public DataSet GetRequestsByDROid(string Regid)
        {

            return rDAL.GetRequestsByDROid(Regid);
        }


        public DataSet GetRequestsByDepTAhid(string Regid)
        {

            return rDAL.GetRequestsByDepTAhid(Regid);
        }

        public DataSet GetRequestsByDepTAhidEdit(string Regid)
        {

            return rDAL.GetRequestsByDepTAhidEdit(Regid);
        }
        public DataSet GetRequestsByAOid(string Regid)
        {

            return rDAL.GetRequestsByAOid(Regid);
        }
        public DataSet GetRequestsByCOid(string Regid)
        {

            return rDAL.GetRequestsByCOid(Regid);
        }

        public DataSet GetRequestsByCOidEdit(string Regid)
        {

            return rDAL.GetRequestsByCOidEdit(Regid);
        }
        public DataSet GetRequestsBySECAsstid(string Regid)
        {

            return rDAL.GetRequestsBySECAsstid(Regid);
        }
        public DataSet GetRequestsByLAOid(string Regid)
        {

            return rDAL.GetRequestsByLAOid(Regid);
        }

        public bool UpdateSplCol(string gonumber, string godate, string gopath, string name, string phnno, string email,string pid,string reqid,string createby)
        {

            return rDAL.UpdateSplCol(gonumber, godate, gopath, name, phnno, email,pid,reqid,createby);
        }
        public bool UpdateCOLApproverejectstatus(string status, string regid, string remarks, string updateby,string fstatus,string filepath)
        {

            return rDAL.UpdateCOLApproverejectstatus(status, regid, remarks, updateby, fstatus, filepath);
        }

        public bool UpdateSECApproverejectstatus(string regid, string remarks, string updateby)
        {

            return rDAL.UpdateSECApproverejectstatus(regid, remarks, updateby);
        }
        public bool UpdateLAOApproverejectstatus(string status, string regid, string remarks, string updateby, string fstatus, string filepath)
        {

            return rDAL.UpdateLAOApproverejectstatus(status, regid, remarks, updateby, fstatus, filepath);
        }
        public bool UpdateLAOApproverejectstatusEdit(string status, string regid, string remarks, string updateby, string fstatus, string filepath)
        {

            return rDAL.UpdateLAOApproverejectstatusEdit(status, regid, remarks, updateby, fstatus, filepath);
        }

        public bool UpdateLAOApproverejectstatusEdit_PNID(string status, string pnid, string remarks, string updateby, string fstatus, string filepath)
        {

            return rDAL.UpdateLAOApproverejectstatusEdit_PNID(status, pnid, remarks, updateby, fstatus, filepath);
        }
        public bool UpdateLAOTOCOlPNstatus(string regid, string remarks, string updateby, string filepath, string PNID, string LAO_Inspection, string Field_Verification, string Surveyors_Field_Verification, string Combined_Sketch, string RSRFLR, string othername, string otherpath)
        {

            return rDAL.UpdateLAOTOCOlPNstatus(regid, remarks, updateby, filepath,PNID, LAO_Inspection, Field_Verification, Surveyors_Field_Verification, Combined_Sketch,RSRFLR,othername,otherpath);
        }

        public bool UpdateLAOTOCOlDDstatus(DataTable dt ,string updateby, string Notice152_Filepath, string Remarks152_Filepath, string Decision152_Filepath, string Subdivision_Rescored_Filepath, string otherfilename, string otherfilepath)
        {

            return rDAL.UpdateLAOTOCOlDDstatus(dt, updateby, Notice152_Filepath,Remarks152_Filepath,Decision152_Filepath,Subdivision_Rescored_Filepath,otherfilename,otherfilepath);
        }
        public bool UpdateLAOTOCOlGeneratePNstatus(string regid, string remarks, string updateby, string filepath,string Pnid)
        {

            return rDAL.UpdateLAOTOCOlGeneratePNstatus(regid, remarks, updateby, filepath,Pnid);
        }
        public bool UpdateLAOTOCOlGenerateDDstatus(DataTable dt, string updateby)
        {

            return rDAL.UpdateLAOTOCOlGenerateDDstatus(dt, updateby);
        }

        public bool UpdateLAOAPPROVELPNstatus(string regid, string remarks, string updateby, string filepath)
        {

            return rDAL.UpdateLAOAPPROVELPNstatus(regid, remarks, updateby, filepath);
        }
        public bool UpdateCOLTOLAODRAFTPNstatus(string regid, string remarks, string updateby, string filepath,string PNID)
        {

            return rDAL.UpdateCOLTOLAODRAFTPNstatus(regid, remarks, updateby, filepath,PNID);
        }

        public bool UpdateCOLTOLAODRAFTDDstatus(DataTable dt,string updateby)
        {

            return rDAL.UpdateCOLTOLAODRAFTDDstatus(dt, updateby);
        }
        public bool UpdateCOLFINALDDstatus(DataTable dt, string updateby)
        {

            return rDAL.UpdateCOLFINALDDstatus(dt, updateby);
        }


        public bool UpdatePNAPPROVEstatus(string regid, string remarks, string updateby, string filepath,string coltolaopath,string pnid)
        {

            return rDAL.UpdatePNAPPROVEstatus(regid, remarks, updateby, filepath, coltolaopath, pnid);
        }
        public bool UpdateCOLTOLAOApproverejectstatus(string status, string regid, string remarks, string updateby, string fstatus, string Colfinalfilepath, string Coltolaofilepath)
        {

            return rDAL.UpdateCOLTOLAOApproverejectstatus(status, regid, remarks, updateby, fstatus, Colfinalfilepath, Coltolaofilepath);
        }
        public bool UpdateJCApproverejectstatus(string status, string regid, string remarks, string updateby,string fstatus, string filepath)
        {

            return rDAL.UpdateJCApproverejectstatus(status, regid, remarks, updateby, fstatus, filepath);
        }

        public bool UpdateTAHApproverejectstatus(string status, string regid, string remarks, string updateby, string fstatus, string filepath)
        {

            return rDAL.UpdateTAHApproverejectstatus(status, regid, remarks, updateby, fstatus, filepath);
        }
        public bool UpdateTAHApproverejectstatusEdit(string status, string regid, string remarks, string updateby, string fstatus, string filepath)
        {

            return rDAL.UpdateTAHApproverejectstatusEdit(status, regid, remarks, updateby, fstatus, filepath);
        }
        public bool UpdateTAHApproverejectstatusEdit_PNID(string status, string pnid, string remarks, string updateby, string fstatus, string filepath)
        {

            return rDAL.UpdateTAHApproverejectstatusEdit_PNID(status, pnid, remarks, updateby, fstatus, filepath);
        }
        public bool UpdateDROApproverejectstatus(string status, string regid, string remarks, string updateby, string fstatus, string filepath)
        {

            return rDAL.UpdateDROApproverejectstatus(status, regid, remarks, updateby, fstatus, filepath);
        }

        public bool UpdateDepTAHApproverejectstatus(string status, string regid, string remarks, string updateby, string fstatus, string filepath)
        {

            return rDAL.UpdateDepTAHApproverejectstatus(status, regid, remarks, updateby, fstatus, filepath);
        }

        public bool UpdateDepTAHApproverejectstatusEdit(string status, string regid, string remarks, string updateby, string fstatus, string filepath)
        {

            return rDAL.UpdateDepTAHApproverejectstatusEdit(status, regid, remarks, updateby, fstatus, filepath);
        }

        public bool UpdateDepTAHApproverejectstatusEditPNID(string status, string PNID, string remarks, string updateby, string fstatus, string filepath)
        {

            return rDAL.UpdateDepTAHApproverejectstatusEditPNID(status, PNID, remarks, updateby, fstatus, filepath);
        }
        public bool UpdateAOApproverejectstatus(string status, string regid, string remarks, string updateby, string fstatus, string filepath)
        {

            return rDAL.UpdateAOApproverejectstatus(status, regid, remarks, updateby, fstatus, filepath);
        }

        public bool UpdateCOApproverejectstatus(string status, string regid, string remarks, string updateby, string fstatus, string filepath)
        {

            return rDAL.UpdateCOApproverejectstatus(status, regid, remarks, updateby, fstatus, filepath);
        }

        public bool UpdateCOApproverejectstatusEdit(string status, string regid, string remarks, string updateby, string fstatus, string filepath)
        {

            return rDAL.UpdateCOApproverejectstatusEdit(status, regid, remarks, updateby, fstatus, filepath);
        }
        public bool UpdateSECAsstApproverejectstatus(string status, string regid, string remarks, string updateby, string fstatus, string filepath)
        {

            return rDAL.UpdateSECAsstApproverejectstatus(status, regid, remarks, updateby, fstatus, filepath);
        }
        public bool UpdateLAOApproverejectstatus(string status, string regid, string remarks, string updateby)
        {

            return rDAL.UpdateLAOApproverejectstatus(status, regid, remarks, updateby);
        }
        public DataSet GetRequestsfilebyid(string Regid)
        {

            return rDAL.GetRequestsfilebyid(Regid);
        }
        public DataSet GetProjects(string Regid)
        {

            return rDAL.GetProjects(Regid);
        }
        public DataSet GetProjectsCRR()
        {

            return rDAL.GetProjectsCRR();
        }

        public bool UpdateApproverejectstatus(string status, string regid,string remarks,string updateby,string filepath)
        {

            return rDAL.UpdateApproverejectstatus(status, regid,remarks, updateby,filepath);
        }

        public bool UpdatePNLAOApproverejectstatus(string regid, string remarks, string updateby)
        {

            return rDAL.UpdatePNLAOApproverejectstatus(regid, remarks, updateby);
        }

        public bool UpdateApproverejectstatusSUP(string status, string regid, string remarks, string updateby,string filepath)
        {

            return rDAL.UpdateApproverejectstatusSUP(status, regid, remarks, updateby, filepath);
        }
        public bool UpdateApproverejectstatusJoint(string status, string regid, string remarks, string updateby,string filepath)
        {

            return rDAL.UpdateApproverejectstatusJoint(status, regid, remarks, updateby,filepath);
        }


        public bool InsertSchemaRR(SchemaDocs sd)
        {

            return rDAL.InsertSchemaRR(sd);
        }

        //Token reg start Naresh
        public DataTable Insert_UserTokenRegistration(string Token_ID, string Issuer_Name, string Serial_Number,
                                                      string Org_Name, string Address, string label_No,
                                                    DateTime Valid_From, DateTime Valid_To, string Createdby,
                                                     string TokenType, string Tokenassignto, string Encryptiontype, string KeyID)
        {
       return rDAL.Insert_UserTokenRegistration(Token_ID, Issuer_Name, Serial_Number,Org_Name,Address,label_No,Valid_From,Valid_To,Createdby,TokenType,Tokenassignto,Encryptiontype, KeyID);
        }

        //Token reg end Naresh


        //Token validating start Naresh
        public DataTable GetTokenDetails(string userid)
        {
            return rDAL.GetTokenDetails(userid);
        }
            //Token validating end Naresh
        }
}
