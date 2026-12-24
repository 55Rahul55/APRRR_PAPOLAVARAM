
using DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace BAL
{
    public class UsersBAL
    {
        //Update_BrownData_PA
        #region Harish(5:20pm 4 jun 2025)
        public DataTable Update_BrownData_PA(BeneficiaryDetails details, int rowid)
        {
            UsersDAL objdal = new UsersDAL();

            return objdal.Update_BrownData_PA(details, rowid);
        }
        public DataTable PA_FinalSubmited_Details(string HabitationName, string TokenID, string KeyID, string SignedText_PA, string HashCode_PA, string CreatedBy, string PA_Remarks)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.PA_FinalSubmited_Details(HabitationName, TokenID, KeyID, SignedText_PA, HashCode_PA, CreatedBy, PA_Remarks);
        }
        #endregion
        public DataTable InsertBeneficiaryDetails(BeneficiaryDetails details)
        {
            UsersDAL objdal = new UsersDAL();

            return objdal.InsertBeneficiaryDetails(details);
        }

        public DataTable submitDetails(BeneficiaryDetails details)
        {
            UsersDAL objdal = new UsersDAL();

            return objdal.submitDataDetails(details);
        }

        public DataTable getBrownDetails(string Aadharno, string RowId)
        {
            UsersDAL obj = new UsersDAL();
            return obj.getBrownDataDetails(Aadharno, RowId);

        }

        public DataTable GetLoginUserData(string Userid)
        {
            UsersDAL obj = new UsersDAL();
            return obj.GetLoginUserData(Userid);
        }

        public DataTable GetUser_MobileDetails(string UserID)
        {
            try
            {
                UsersDAL objUsers = new UsersDAL();
                return objUsers.GetUser_MobileDetails(UserID);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable Insert_Ses_Survey_Pending_Doc_Details(string HHSID, string familymemberid, string PdfId, string Documentid, string Userid, string Remarks)
        {
            try
            {
                UsersDAL objUsers = new UsersDAL();
                return objUsers.Insert_Ses_Survey_Pending_Doc_Details(HHSID, familymemberid, PdfId, Documentid, Userid, Remarks);

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable Insert_UserIdsallowedforeSign(string UserID, string CreatedBy)
        {
            UsersDAL obj = new UsersDAL();
            return obj.Insert_UserIdsallowedforeSign(UserID, CreatedBy);
        }
        public DataTable GetRegisteredesignusers()
        {
            UsersDAL obj = new UsersDAL();
            return obj.GetRegisteredesignusers();
        }

        //asstrro
        public DataTable Get_HhsConformation(string UserID, string Did, string Mid, string Vid)
        {
            UsersDAL obj = new UsersDAL();
            return obj.Get_HhsConformation(UserID, Did, Mid, Vid);
        }

        public DataTable BindLATobeprocessed(string pid)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.BindLATobeprocessed(pid);
        }

        public DataTable Get_TreesStructure_MobileData(string flag)
        {
            UsersDAL obj = new UsersDAL();
            return obj.Get_TreesStructure_MobileData(flag);
        }

        //HhsApprovedben
        public DataTable Get_HhsApprovedBen(string UserID, string Did, string Mid, string Vid)
        {
            UsersDAL obj = new UsersDAL();
            return obj.Get_HhsApprovedBen(UserID, Did, Mid, Vid);
        }

        public int Delete_TreesandStructures(string UniqueId, string Aadhar, string RSR_Subdiv, string Extent)
        {
            UsersDAL obj = new UsersDAL();
            return obj.Delete_TreesandStructures(UniqueId, Aadhar, RSR_Subdiv, Extent);
        }
        public DataSet Get_Treesandstructures_Roolback(string name, string RSRSubdiv)
        {
            UsersDAL obj = new UsersDAL();
            return obj.Get_Treesandstructures_Roolback(name, RSRSubdiv);
        }

        public DataTable Save_HhsConformation(HHS_save_params obj_param)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.Save_HhsConformation(obj_param);
        }

        public DataTable Get_HhsConformation_Villages(string Did, string Mid)
        {
            UsersDAL obj = new UsersDAL();
            return obj.Get_HhsConformation_Villages(Did, Mid);
        }
        public DataTable GetLoginUserProfile(string Userid)
        {
            UsersDAL obj = new UsersDAL();
            return obj.GetLoginUserProfile(Userid);
        }
        public bool SaveUserLoggedDetails(UsersDAL obj)
        {
            //UsersDAL obj = new UsersDAL();
            return obj.SaveUserLoggedDetails(obj);
        }
        public DataTable GetSequenceNumber(string TABLE_NAME)
        {
            UsersDAL obj = new UsersDAL();
            return obj.GetSequenceNumber(TABLE_NAME);
        }

        public static DataTable GetVillagesMstr(string ClusterID)
        {
            UsersDAL obj = new UsersDAL();
            return obj.GetVillagesMstr(ClusterID);
        }

        public static DataTable GetClusterMstr()
        {
            UsersDAL obj = new UsersDAL();
            return obj.GetClusterMstr();
        }
        #region SIA
        //GetProjectName
        public static DataTable GetProject_Name()
        {
            UsersDAL obj = new UsersDAL();
            return obj.GetProjectName();
        }
        public DataTable GetSIAGrid(string ProjectID)
        {
            UsersDAL obj = new UsersDAL();
            return obj.GetSIAExeption(ProjectID);
        }

        //Get_Requisiton_Requests_By_ProjectID

        public DataTable Get_Requisiton_Requests_By_ProjectID(string ProjectID, string did)
        {
            UsersDAL obj = new UsersDAL();
            return obj.Get_Requisiton_Requests_By_ProjectID(ProjectID, did);
        }

        public DataTable Get_Requisiton_Requests_By_ProjectIDCO(string ProjectID, string dist)
        {
            UsersDAL obj = new UsersDAL();
            return obj.Get_Requisiton_Requests_By_ProjectIDCO(ProjectID, dist);
        }
        public DataTable Get_Requisiton_Requests_By_ProjectIDTAH(string ProjectID, string dist)
        {
            UsersDAL obj = new UsersDAL();
            return obj.Get_Requisiton_Requests_By_ProjectIDTAH(ProjectID, dist);
        }
        public DataTable Get_Requisiton_Requests_By_ProjectIDDUPTAH(string ProjectID, string dist)
        {
            UsersDAL obj = new UsersDAL();
            return obj.Get_Requisiton_Requests_By_ProjectIDDUPTAH(ProjectID, dist);
        }
        public DataTable Get_Requisiton_Requests_By_ProjectID_AssignLAO(string ProjectID, string distid)
        {
            UsersDAL obj = new UsersDAL();
            return obj.Get_Requisiton_Requests_By_ProjectID_AssignLAO(ProjectID, distid);
        }

        public DataTable GetSIANonGrid(string ProjectID)
        {
            UsersDAL obj = new UsersDAL();
            return obj.GetSIANonExeption(ProjectID);
        }


        #endregion

        #region Report
        public DataTable GetRequisitionReport()
        {
            UsersDAL obj = new UsersDAL();
            return obj.GetRequisitionReport();
        }
        public DataTable GetLAODD(string laoid, string pid, string did)
        {
            UsersDAL obj = new UsersDAL();
            return obj.GetLAODD(laoid, pid, did);
        }

        public DataTable GetPurpose(string pid, string appid, string pnid)
        {
            UsersDAL obj = new UsersDAL();
            return obj.GetPurpose(pid, appid, pnid);
        }
        public DataSet GetColRequestReport(string DistId, string status, string userid)
        {
            UsersDAL obj = new UsersDAL();
            return obj.GetColRequestReport(DistId, status, userid);
        }
        public DataSet GetSECRequestReport(string userId, string status)
        {
            UsersDAL obj = new UsersDAL();
            return obj.GetSECRequestReport(userId, status);
        }
        public DataSet GETREQUISTION_REQUESTS_COMM(string DistId)
        {
            UsersDAL obj = new UsersDAL();
            return obj.GETREQUISTION_REQUESTS_COMM(DistId);
        }
        public DataSet GetLAORequest(string DistId, string status, string userid)
        {
            UsersDAL obj = new UsersDAL();
            return obj.GetLAORequest(DistId, status, userid);
        }

        public DataSet GetLAORequestEdit(string DistId, string status, string userid)
        {
            UsersDAL obj = new UsersDAL();
            return obj.GetLAORequestEdit(DistId, status, userid);
        }
        #region TAH
        public DataSet GetTahRequestReport(string DistId, string status, string user)
        {
            UsersDAL obj = new UsersDAL();
            return obj.GetTAHRequest(DistId, status, user);
        }

        public DataSet GetTahRequestReportEdit(string DistId, string status, string userid)
        {
            UsersDAL obj = new UsersDAL();
            return obj.GetTahRequestReportEdit(DistId, status, userid);
        }

        public DataSet GetLaoRequestReportLAO(string DistId)
        {
            UsersDAL obj = new UsersDAL();
            return obj.GetLaoRequestReport(DistId);
        }
        #endregion

        public DataSet GetJCRequestReport(string DistId, string status)
        {
            UsersDAL obj = new UsersDAL();
            return obj.GetJCRequestReport(DistId, status);
        }
        public DataSet GetDRORequestReport(string DistId, string status)
        {
            UsersDAL obj = new UsersDAL();
            return obj.GetDRORequestReport(DistId, status);
        }

        public DataSet GetDepTAHRequestReport(string DistId, string status, string userid)
        {
            UsersDAL obj = new UsersDAL();
            return obj.GetDepTAHRequestReport(DistId, status, userid);
        }

        public DataSet GetDepTAHRequestReportEDit(string DistId, string status, string userid)
        {
            UsersDAL obj = new UsersDAL();
            return obj.GetDepTAHRequestReportEDit(DistId, status, userid);
        }

        public DataSet GetAORequestReport(string DistId, string status)
        {
            UsersDAL obj = new UsersDAL();
            return obj.GetAORequestReport(DistId, status);
        }

        public DataSet GetCORequestReport(string DistId, string status, string userid)
        {
            UsersDAL obj = new UsersDAL();
            return obj.GetCOequestReport(DistId, status, userid);
        }

        public DataSet GetCORequestReportEdit(string DistId, string status, string userid)
        {
            UsersDAL obj = new UsersDAL();
            return obj.GetCORequestReportEdit(DistId, status, userid);
        }
        public DataSet GetSECAsstRequestReport(string DistId, string status)
        {
            UsersDAL obj = new UsersDAL();
            return obj.GetSECAsstRequestReport(DistId, status);
        }
        public DataSet GetLAORequestReport(string DistId, string status)
        {
            UsersDAL obj = new UsersDAL();
            return obj.GetAORequestReport(DistId, status);
        }
        public DataSet GetAppendixReportsData(string RegistrationID)
        {
            UsersDAL obj = new UsersDAL();
            return obj.GetAppendixReportsData(RegistrationID);
        }
        public DataSet GetAppendixReportsDataDynamic(string RegistrationID)
        {
            UsersDAL obj = new UsersDAL();
            return obj.GetAppendixReportsDataDynamic(RegistrationID);
        }

        public DataSet GetAppendixReportsDataDynamicPreview(string RegistrationID)
        {
            UsersDAL obj = new UsersDAL();
            return obj.GetAppendixReportsDataDynamicPreview(RegistrationID);
        }
        public DataSet GetAppendixReportsDataLAO(string ProjectID, string DistId, string pnid, string Autoddid)
        {
            UsersDAL obj = new UsersDAL();
            return obj.GetAppendixReportsDataLAO(ProjectID, DistId, pnid, Autoddid);
        }

        public DataSet GetAppendixReportsDataLAODynamic(string ProjectID, string DistId, string pnid, string Autoddid)
        {
            UsersDAL obj = new UsersDAL();
            return obj.GetAppendixReportsDataLAODynamic(ProjectID, DistId, pnid, Autoddid);
        }

        public DataSet GetAbstarctDDDynamic(string ProjectID, string DistId, string mandalID, string villageID)
        {
            UsersDAL obj = new UsersDAL();
            return obj.GetAbstarctDDDynamic(ProjectID, DistId, mandalID, villageID);
        }
        public DataTable GetRCNODate(string idk)
        {
            UsersDAL obj = new UsersDAL();
            return obj.GetRCNODate(idk);
        }

        public DataSet GetFormVIData(string ProjectId)
        {
            UsersDAL obj = new UsersDAL();
            return obj.GetFormVIData(ProjectId);
        }

        #endregion
        public DataTable GetAPSHCLHouseSitePattaDataUIDWise(string UIDNUMBER)
        {
            UsersDAL obj = new UsersDAL();
            return obj.GetAPSHCLHouseSitePattaDataUIDWise(UIDNUMBER);
        }

        public bool UpdatePasswordDetails(string strUserID, string strPassword)
        {
            UsersDAL obj = new UsersDAL();
            return obj.UpdatePasswordDetails(strUserID, strPassword);
        }
        public bool UpdateUser(string username, string emailid, string mobileno, string userid, string createdby, string desig, string cfms, string age, string father, string address)
        {
            UsersDAL obj = new UsersDAL();
            return obj.UpdateUser(username, emailid, mobileno, userid, createdby, desig, cfms, age, father, address);
        }
        public string[] Getlayouts(string prefix)
        {
            UsersDAL obj = new UsersDAL();
            return obj.Getlayouts(prefix);
        }
        public DataTable Getlayoutsdetails(string layoutid)
        {
            UsersDAL obj = new UsersDAL();
            return obj.Getlayoutsdetails(layoutid);
        }
        public DataTable GetSubDivision(string distid, string user)
        {
            UsersDAL obj = new UsersDAL();
            return obj.GetSubDivision(distid, user);
        }
        public DataTable Getmandal(string distid, string user)
        {
            UsersDAL obj = new UsersDAL();
            return obj.Getmandal(distid, user);
        }


        public DataTable Getvillage(string distid, string mid, string user)
        {
            UsersDAL obj = new UsersDAL();
            return obj.Getvillage(distid, mid, user);
        }
        public DataTable GetDistricts()
        {
            UsersDAL obj = new UsersDAL();
            return obj.GetDistricts();
        }
        public DataTable GetDivision(string distid)
        {
            UsersDAL obj = new UsersDAL();
            return obj.GetDivision(distid);
        }
        public DataTable GetLayoutbydist(string distid)
        {
            UsersDAL obj = new UsersDAL();
            return obj.GetLayoutbydist(distid);
        }
        public DataTable Getlayoutsdetailsbyid(string lid)
        {
            UsersDAL obj = new UsersDAL();
            return obj.Getlayoutsdetailsbyid(lid);
        }

        public DataTable GetLayoutbydistroads(string distid)
        {
            UsersDAL obj = new UsersDAL();
            return obj.GetLayoutbydistroads(distid);
        }
        public DataTable Getlayoutsdetailsbyidroads(string lid)
        {
            UsersDAL obj = new UsersDAL();
            return obj.Getlayoutsdetailsbyidroads(lid);
        }
        public bool UpdateLayoutdetails(string distid, string divid, string subdivid, string lid)
        {
            UsersDAL obj = new UsersDAL();
            return obj.UpdateLayoutdetails(distid, divid, subdivid, lid);
        }
        public bool UpdateRoadsLayoutdetails(string distid, string divid, string subdivid, string lid)
        {
            UsersDAL obj = new UsersDAL();
            return obj.UpdateRoadsLayoutdetails(distid, divid, subdivid, lid);
        }


        #region " Dashboard Charts "

        public DataSet GetBeneficiaryProcessData(string distid)
        {
            UsersDAL obj = new UsersDAL();
            return obj.GetBeneficiaryProcessData(distid);
        }
        public DataTable GetDashBoardCRRData()
        {
            UsersDAL obj = new UsersDAL();
            return obj.GetDashBoardCRRData();
        }

        public DataTable GetDoughnutChartsProjects()
        {
            UsersDAL obj = new UsersDAL();
            return obj.GetDoughnutChartsProjects();
        }

        public DataTable GetDoughnutChartsDistricts(string ProjectID)
        {
            UsersDAL obj = new UsersDAL();
            return obj.GetDoughnutChartsDistricts(ProjectID);
        }
        public DataTable GetDoughnutChartsData(string ProjectID, string DistrictID)
        {
            UsersDAL obj = new UsersDAL();
            return obj.GetDoughnutChartsData(ProjectID, DistrictID);
        }


        #endregion


        public int UserPasswordReset(string UserID)
        {
            try
            {
                UsersDAL objUsers = new UsersDAL();
                return objUsers.UserPasswordReset(UserID);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int InsertOTPDetails(string UserID, string OTP)
        {
            try
            {
                UsersDAL objUsers = new UsersDAL();
                return objUsers.InsertOTPDetails(UserID, OTP);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable GetUserOTPAttempts(string UserID)
        {
            UsersDAL obj = new UsersDAL();
            return obj.GetUserOTPAttempts(UserID);
        }

        public int UpdateUserPhonenumber(string UserID, string phonenumber, string updatedby)
        {
            try
            {
                UsersDAL objUsers = new UsersDAL();
                return objUsers.UpdateUserPhonenumber(UserID, phonenumber, updatedby);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }



        #region User Registration

        public DataTable Get_DeptType()
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.Get_DeptType();
        }
        public DataTable GetForm6Data(string idk)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.GetForm6Data(idk);
        }

        public DataSet GetReferenceData(string ProjectId)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.GetReferenceData(ProjectId);
        }

        public DataTable GetProjectIdData(string ProjectId)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.GetProjectIdData(ProjectId);
        }

        public DataTable Get_DeptCategory(string DepartmentId)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.Get_DeptCategory(DepartmentId);
        }

        //public int Save_UserRegistration(UserReg_Params objparams)
        //{
        //    UsersDAL objdal = new UsersDAL();
        //    return objdal.Save_UserRegistration(objparams);
        //}
        public DataTable Save_UserRegistration(UserReg_Params objparams)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.Save_UserRegistration(objparams);
        }

        public DataTable Update_ViewRegDetails(UserReg_Params objparams)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.Update_ViewRegDetails(objparams);
        }


        public DataTable Get_Departments()
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.Get_Departments();
        }

        public DataTable Get_Districts()
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.Get_Districts();
        }
        public DataSet GetPNData(string PId)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.GetPNData(PId);
        }

        public DataSet GetPNDataDynamic(string PId)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.GetPNDataDynamic(PId);
        }
        public DataSet GetCalc(string Distid, string projectid, string Appid, string PIN, string DDID)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.GetCalc(Distid, projectid, Appid, PIN, DDID);
        }

        public DataSet GetVal(string Distid, string projectid, string Appid, string PIN, string DDID)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.GetVal(Distid, projectid, Appid, PIN, DDID);
        }
        public DataTable Get_Mandal(string DistID)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.Get_Mandal(DistID);
        }

        public DataTable Get_Mandal_PN(string DistID, string pid, string regid)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.Get_Mandal_PN(DistID, pid, regid);
        }

        public DataTable Get_Village(string DistID, string MandalID)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.Get_Village(DistID, MandalID);
        }
        public DataTable Get_Village_PN(string DistID, string MandalID, string pid, string regid)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.Get_Village_PN(DistID, MandalID, pid, regid);
        }
        public DataTable Get_Form6A_Survey(string Regid)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.Get_Form6A_Survey(Regid);
        }


        #endregion


        #region AppointmentofLAO

        public DataTable GetProjectID(string did)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.GetProjectID(did);
        }
        public DataTable GetProjectIDPNCoLApprovel(string did, string userid)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.GetProjectIDPNCoLApprovel(did, userid);
        }

        public DataTable GetProjectIDSIACoLApprovel(string did, string userid)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.GetProjectIDSIACoLApprovel(did, userid);
        }
        public DataTable GetProjectIDDDoLApprovel(string did, string userid)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.GetProjectIDDDCoLApprovel(did, userid);
        }
        public DataTable GetProjectIDFormIXColl(string did, string userid)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.GetProjectIDFormIXColl(did, userid);
        }
        public DataTable GetProjectIDForwardedLAO(string did, string userid)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.GetProjectIDForwardedLAO(did, userid);
        }

        public DataTable GetProjectIDForwardedTAH(string did, string userid)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.GetProjectIDForwardedTAH(did, userid);
        }
        public DataTable GetProjectIDForwardedDTAH(string did, string userid)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.GetProjectIDForwardedDTAH(did, userid);
        }

        public DataTable GetProjectIDForwardedCO(string did, string userid)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.GetProjectIDForwardedCO(did, userid);
        }
        //GetProjectsID(string DistID) Fetch_Details
        public DataTable Fetch_Details(string IDK)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.Fetch_Details(IDK);
        }


        //GetProjectsMenu
        public DataTable GetProjectsMenu(string DistID)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.GetProjectsMenu(DistID);
        }


        public DataTable GetProjectsID(string DistID)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.GetProjectsID(DistID);
        }

        public DataTable GetProjectBasedDistricts(string ProjectID)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.GetProjectBasedDistricts(ProjectID);
        }

        public DataTable Save_AppointmentLAO(LAO_Params objparams)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.Save_AppointmentLAO(objparams);
        }


        public int Update_AppointmentLAO(UpdateLAO_Params objparams)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.Update_AppointmentLAO(objparams);
        }

        public int DeleteDetails(string ProjectID)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.DeleteDetails(ProjectID);
        }

        public int Delete_AppointmentDetails(string Unq_UserId, string IDK)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.Delete_AppointmentDetails(Unq_UserId, IDK);
        }
        public DataTable Get_LAODetails(string ProjecId, string did)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.Get_LAODetails(ProjecId, did);
        }
        #endregion

        #region DDEntry
        public DataTable InsertDDEntryDetails(DDEntryParams objParams)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.InsertDDEntryDetails(objParams);
        }
        #endregion


        #region AppointmentofTahsildar
        public DataTable Save_AppointmentTahsildarDetails(AppointmentTahsildar_Params objparams)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.Save_AppointmentTahsildarDetails(objparams);
        }
        public DataTable GetTahsildarDetails(string ProjectID, string DistID)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.GetTahsildarDetails(ProjectID, DistID);
        }
        public DataTable GetProjects(string ProjectID)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.GetProjects(ProjectID);
        }
        public int DeleteTahsildarDetails(string TAHUserID, string AutoId)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.DeleteTahsildarDetails(TAHUserID, AutoId);
        }
        public DataTable FetchTahsildarDetails(string TAHUserID, string AutoId)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.FetchTahsildarDetails(TAHUserID, AutoId);
        }
        public int UpdateTahsildarDetails(AppointmentTahsildar_Params obj)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.UpdateTahsildarDetails(obj);
        }


        public DataTable FetchLaoDetails(string UserId, string AutoId)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.FetchLaoDetails(UserId, AutoId);
        }
        #region GeneratePN
        public DataTable GetPNLAODetails(string ProjectId)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.GetPNLAODetails(ProjectId);
        }
        public DataSet GetPNLAODetailsByID(string PNID)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.GetPNLAODetailsByID(PNID);
        }
        #endregion
        #endregion

        #region AppointmentofDeputyTahsildar
        public DataTable GetProjectByDistID(string did)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.GetProjectByDistID(did);
        }
        public DataTable Save_AppointmentDeputyTahsildarDetails(AppointmentDeputyTahsildar_Params obj)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.Save_AppointmentDeputyTahsildarDetails(obj);

        }

        public DataTable GetDeputyTahsildarDetails(string ProjectID, string DistID)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.GetDeputyTahsildarDetails(ProjectID, DistID);
        }


        public DataTable FetchDeputyTahsildarDetails(string TAHUserID, string AutoId)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.FetchDeputyTahsildarDetails(TAHUserID, AutoId);
        }

        public int UpdateDeputyTahsildarDetails(AppointmentDeputyTahsildar_Params obj)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.UpdateDeputyTahsildarDetails(obj);
        }

        public int DeleteDeputyTahsildarDetails(string TAHUserId, string AutoId)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.DeleteDeputyTahsildarDetails(TAHUserId, AutoId);
        }


        #endregion

        #region AppointmentofComputerOperator
        public DataTable Save_Appointment_CO(Appointment_CO_Params obj)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.Save_Appointment_CO(obj);

        }
        public DataTable Get_Appointment_CO(string ProjectID, string DistID)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.Get_Appointment_CO(ProjectID, DistID);
        }


        public DataTable Fetch_CO(string CO_UserID, string AutoId)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.Fetch_CO(CO_UserID, AutoId);
        }

        public DataSet GetApportionment(string did, string ProjectID, string RequisitionNo, string PIN, string DDID, string AwardNo, string Surveyno, string LandType)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.GetApportionment(did, ProjectID, RequisitionNo, PIN, DDID, AwardNo, Surveyno, LandType);
        }
        public DataSet GetLandtolanddetails(string did, string ProjectID, string RequisitionNo, string PIN, string DDID, string AwardNo, string Surveyno, string LandType)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.GetLandtolanddetails(did, ProjectID, RequisitionNo, PIN, DDID, AwardNo, Surveyno, LandType);
        }
        public DataSet GetbanksFormIX()
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.GetbanksFormIX();
        }
        public DataSet GetApportionmentFormIX(string did, string ProjectID, string RequisitionNo, string PIN, string DDID, string AwardNo, string Surveyno, string LandType)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.GetApportionmentFormIX(did, ProjectID, RequisitionNo, PIN, DDID, AwardNo, Surveyno, LandType);
        }

        public DataSet GetApportionmentFormIXnew(string did, string ProjectID, string RequisitionNo, string PIN, string DDID, string AwardNo, string Surveyno, string LandType)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.GetApportionmentFormIXnew(did, ProjectID, RequisitionNo, PIN, DDID, AwardNo, Surveyno, LandType);
        }
        public DataSet GetApportionmentCOL(string did, string ProjectID, string RequisitionNo, string PIN, string DDID, string AwardNo, string Surveyno, string LandType)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.GetApportionmentCOL(did, ProjectID, RequisitionNo, PIN, DDID, AwardNo, Surveyno, LandType);
        }
        public DataSet GetAwardNo(string did, string ProjectID, string RequisitionNo, string PIN, string DDID, string landtype)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.GetAwardNo(did, ProjectID, RequisitionNo, PIN, DDID, landtype);
        }
        public DataSet GetAwardNoCOL(string did, string ProjectID, string RequisitionNo, string PIN, string DDID, string landtype)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.GetAwardNoCOL(did, ProjectID, RequisitionNo, PIN, DDID, landtype);
        }
        public DataSet GetSurveyNo(string did, string ProjectID, string RequisitionNo, string PIN, string DDID, string ANo, string landtype)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.GetSurveyNo(did, ProjectID, RequisitionNo, PIN, DDID, ANo, landtype);
        }

        public DataSet GetSurveyNoCOL(string did, string ProjectID, string RequisitionNo, string PIN, string DDID, string ANo, string landtype)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.GetSurveyNoCOL(did, ProjectID, RequisitionNo, PIN, DDID, ANo, landtype);
        }
        public int Update_CO(Appointment_CO_Params obj)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.Update_CO(obj);
        }
        public int Delete_CO(string COUserID, string IDK)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.Delete_CO(COUserID, IDK);
        }

        #endregion

        #region FinalParam
        public DataTable GetFinalMVValuation(Valuationparams objparams)
        {
            UsersDAL obj = new UsersDAL();
            return obj.GetFinalMVValuation(objparams);
        }
        #endregion

        #region AwardEnquiry
        public DataTable GetSurveyNo_AwardEnquiryNotice(string DistID, string ProjectID, string ReqID, string PNID, string DDID, string LandType)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.GetSurveyNo_AwardEnquiryNotice(DistID, ProjectID, ReqID, PNID, DDID, LandType);
        }

        public DataTable Save_AwardEnquiryNotice(AwardEnquiryNoticeParams objnotice)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.Save_AwardEnquiryNotice(objnotice);
        }
        public DataSet Get_AwardEnquiryNoticeDetails(string ProjectID, string ReqNo, string PNID, string DDID, string LandType)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.Get_AwardEnquiryNoticeDetails(ProjectID, ReqNo, PNID, DDID, LandType);
        }


        #endregion
        #region PossesionDetails
        public DataTable Save_PossessionHandedDetails(PossessionHandedParams objPossession)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.Save_PossessionHandedDetails(objPossession);
        }
        public DataTable GetAwardNo_PossessionHandedOver(string did, string ProjectID, string RequisitionNo, string PIN, string DDID, string landtype)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.GetAwardNo_PossessionHandedOver(did, ProjectID, RequisitionNo, PIN, DDID, landtype);
        }
        public DataTable Get_PossessionHandedDetails(int LandType, string ProjectID, string ReqNo, string PNID, string DDID, string AwardNo)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.Get_PossessionHandedDetails(LandType, ProjectID, ReqNo, PNID, DDID, AwardNo);
        }
        #endregion

        public DataTable Save_Form6A(Form6A_Params objparams)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.Save_Form6A(objparams);
        }
        public DataTable Save_Form_6B(FormParamsB objparams)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.Save_Form_6B(objparams);
        }
        public DataTable Get_Form_6B(string DistID, string ProjectID, string ReqNo, string PNID)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.Get_Form_6B(DistID, ProjectID, ReqNo, PNID);
        }

        public int Update_QR_Form6b(string idk, byte[] qrbyte, string LandType)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.Update_QRCode6B(idk, qrbyte, LandType);
        }
        public int Update_QR_AwardNotice(string idk, byte[] qrbyte, string LandType)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.Update_QR_AwardNotice(idk, qrbyte, LandType);
        }
        public DataSet Get_Form_6B2(string DistID, string ProjectID, string ReqNo, string PNID)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.Get_Form_6B2(DistID, ProjectID, ReqNo, PNID);
        }
        public DataSet New_Get_Form_6BPN(string ProjectID, string ReqNo, string PNID, string LandType)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.New_Get_Form_6BPN(ProjectID, ReqNo, PNID, LandType);
        }

        public DataTable Get_ProjectName_6B(string DistID, string UserID)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.Get_ProjectName_6B(DistID, UserID);
        }

        //Possession Taken Start

        public DataTable Get_ProjectName_PossessionTaken(string DistID, string UserID)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.Get_ProjectName_PossessionTaken(DistID, UserID);
        }

        public DataTable Get_RequisitionId_PossessionTaken(string ProjectId, string UserID, string DistID)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.Get_RequisitionId_PossessionTaken(ProjectId, UserID, DistID);
        }

        public DataTable Get_PnID_By_RequisitionPossessionTaken(string ProjectID, string ReqNo)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.Get_PnID_By_RequisitionPossessionTaken(ProjectID, ReqNo);
        }

        public DataTable GetDDPossessionTaken(string DistID, string ProjectID, string Req_ID, string PNID)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.GetDDPossessionTaken(DistID, ProjectID, Req_ID, PNID);
        }

        public DataSet GetAwardNoPossessionTaken(string did, string ProjectID, string RequisitionNo, string PIN, string DDID, string landtype)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.GetAwardNoPossessionTaken(did, ProjectID, RequisitionNo, PIN, DDID, landtype);
        }

        public DataTable getpossessiontaken(int Landtype, string Projectid, string Reg_Id, string Pnid, string DDid, string Awardno)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.getpossessiontaken(Landtype, Projectid, Reg_Id, Pnid, DDid, Awardno);
        }

        public DataTable UpdatePossession(PossessionTakenUpdate pt)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.UpdatePossession(pt);
        }

        //Possession Taken End

        //integrationwithamaravathi

        public DataTable Integrationwithamaravathi(Intigrationamaravathi iwa)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.Integrationwithamaravathi_Insert(iwa);
        }
        public DataTable get_HHS_Idsfor_Polavaram()
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.get_HHS_Idsfor_Polavaram();
        }
        public DataTable IntegrationwithamaravathiHHS_Docs_Insert(IntigrationamaravathiHHSDocs iwa)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.IntegrationwithamaravathiHHS_Docs_Insert(iwa);
        }
        public DataTable IntegrationwithamaravathiHHS_Cattle_Insert(IntigrationamaravathiHHSCattle iwa)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.IntegrationwithamaravathiHHS_Cattle_Insert(iwa);
        }
        public DataTable Get_Roles()
        {
            try
            {
                UsersDAL objdal = new UsersDAL();

                DataTable dt = objdal.Get_Roles();
                return dt;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public DataTable Get_Modules()
        {
            try
            {
                UsersDAL objdal = new UsersDAL();

                DataTable dt = objdal.Get_Modules();
                return dt;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public DataTable get_SubModules(string Moduleid)
        {
            try
            {
                UsersDAL objdal = new UsersDAL();

                DataTable dt = objdal.get_SubModules(Moduleid);
                return dt;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public DataTable Get_Habitation_Wise_Details()
        {
            try
            {
                UsersDAL objdal = new UsersDAL();

                DataTable dt = objdal.Get_Habitation_Wise_Details();
                return dt;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public DataTable Get_PYS_ClusterWise_HHS_Details(string userid)
        {
            try
            {
                UsersDAL objdal = new UsersDAL();
                DataTable dt = objdal.Get_PYS_ClusterWise_HHS_Details(userid);
                return dt;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public DataTable Get_Tah_ClusterWise_HHS_Details(string Userid)
        {
            try
            {
                UsersDAL objdal = new UsersDAL();
                DataTable dt = objdal.Get_Tah_ClusterWise_HHS_Details(Userid);
                return dt;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public DataTable Get_RRO_ClusterWise_HHS_Details(string districtid, string Mandalid)
        {
            try
            {
                UsersDAL objdal = new UsersDAL();
                DataTable dt = objdal.Get_RRO_ClusterWise_HHS_Details(districtid, Mandalid);
                return dt;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public DataTable Get_Tah_HHS_Report()
        {
            try
            {
                UsersDAL objdal = new UsersDAL();
                DataTable dt = objdal.Get_Tah_HHS_Report();
                return dt;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }


        public DataTable Get_randrSchemes_Details(string userid)
        {
            try
            {
                UsersDAL objdal = new UsersDAL();
                DataTable dt = objdal.Get_randrSchemes_Details(userid);
                return dt;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }


        public DataTable Get_Petition_Invitation_Details(string userid)
        {
            try
            {
                UsersDAL objdal = new UsersDAL();
                DataTable dt = objdal.Get_Petition_Invitation_Details(userid);
                return dt;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public DataTable Get_Requested_Doc_Report(string userid)
        {
            try
            {
                UsersDAL objdal = new UsersDAL();
                DataTable dt = objdal.Get_Requested_Doc_Report(userid);
                return dt;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public DataTable Get_Petition_Invitation_HeadMember_Details(string petition_hhsid, string petitionid)
        {
            try
            {
                UsersDAL objdal = new UsersDAL();
                DataTable dt = objdal.Get_Petition_Invitation_HeadMember_Details(petition_hhsid, petitionid);
                return dt;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public DataTable Get_PDFWiseOfficerRemarks(string pdfid)
        {
            try
            {
                UsersDAL objdal = new UsersDAL();
                DataTable dt = objdal.Get_PDFWiseOfficerRemarks(pdfid);
                return dt;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public DataSet Get_Monitoringdata(string HabitationId)
        {
            try
            {
                UsersDAL objdal = new UsersDAL();
                DataSet ds = objdal.Get_Monitoringdata(HabitationId);
                return ds;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public DataSet Get_Hourlydata()
        {
            try
            {
                UsersDAL objdal = new UsersDAL();
                DataSet ds = objdal.Get_Hourlydata();
                return ds;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public DataTable Get_Habitation_MasterData()
        {
            try
            {
                UsersDAL objdal = new UsersDAL();
                DataTable dt = objdal.Get_Habitation_MasterData();
                return dt;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public DataTable Get_Surveydata_Family_Remarks(string Userid)
        {
            try
            {
                UsersDAL objdal = new UsersDAL();
                DataTable dt = objdal.Get_Surveydata_Family_Remarks(Userid);
                return dt;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public DataTable Get_HHS_Family_Occupations(string hhsid, int rowid)
        {
            try
            {
                UsersDAL objdal = new UsersDAL();
                DataTable dt = objdal.Get_HHS_Family_Occupations(hhsid, rowid);
                return dt;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public DataTable Get_remarks(string hhsid)
        {
            try
            {
                UsersDAL objdal = new UsersDAL();
                DataTable dt = objdal.Get_remarks(hhsid);
                return dt;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public DataTable Get_ClusterWise_Master_HouseholdData_Details(string DistrictId, string MandalId, string VillageId, string SachiValayamId, string ClusterId)
        {
            try
            {
                UsersDAL objdal = new UsersDAL();

                DataTable dt = objdal.Get_ClusterWise_Master_HouseholdData_Details(DistrictId, MandalId, VillageId, SachiValayamId, ClusterId);
                return dt;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public DataTable Get_ClusterDetails_Report(string ClusterId)
        {
            try
            {
                UsersDAL objdal = new UsersDAL();

                DataTable dt = objdal.Get_ClusterDetails_Report(ClusterId);
                return dt;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public DataTable Get_PDFDetails_Report(string hhsid)
        {
            try
            {
                UsersDAL objdal = new UsersDAL();

                DataTable dt = objdal.Get_PDFDetails_Report(hhsid);
                return dt;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public DataTable Get_PYS_Approve_NotForwardedReport(string HabitationID)
        {
            try
            {
                UsersDAL objdal = new UsersDAL();

                DataTable dt = objdal.Get_PYS_Approve_NotForwardedReport(HabitationID);
                return dt;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public DataTable Update_SES_PDF_Details(string hhsid, string pdfid, string colonyid, string createdby)
        {
            try
            {
                UsersDAL objdal = new UsersDAL();

                DataTable dt = objdal.Update_SES_PDF_Details(hhsid, pdfid, colonyid, createdby);
                return dt;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public DataTable Update_SES_PDFHead_Details(string pdfid, string pdfHead, string createdby)
        {
            try
            {
                UsersDAL objdal = new UsersDAL();

                DataTable dt = objdal.Update_SES_PDFHead_Details(pdfid, pdfHead, createdby);
                return dt;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public DataTable Get_Secretariat_Village_List_Details()
        {
            try
            {
                UsersDAL objdal = new UsersDAL();

                DataTable dt = objdal.Get_Secretariat_Village_List_Details();
                return dt;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public DataTable Get_Register_DigitalToken_Report()
        {
            try
            {
                UsersDAL objdal = new UsersDAL();

                DataTable dt = objdal.Get_Register_DigitalToken_Report();
                return dt;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public DataTable Get_GSWS_Master_Data(/*string DistrictId, string MandalId, string VillageId,*/ string SachiValayamId, string ClusterId)
        {
            try
            {
                UsersDAL objdal = new UsersDAL();

                DataTable dt = objdal.Get_GSWS_Master_Data(/*DistrictId, MandalId, VillageId,*/ SachiValayamId, ClusterId);
                return dt;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public DataTable Get_SESSurvey_PendingDetails(string UserId, string DistrictId, string MandalId, string VillageId, string SachiValayamid, string Clusterid)
        {
            try
            {
                UsersDAL objdal = new UsersDAL();

                DataTable dt = objdal.Get_SESSurvey_PendingDetails(UserId, DistrictId, MandalId, VillageId, SachiValayamid, Clusterid);
                return dt;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public DataTable Get_Sachivalayams(string DistrictId, string MandalId, string VillageId)
        {
            UsersDAL obj = new UsersDAL();
            return obj.Get_Sachivalayams(DistrictId, MandalId, VillageId);
        }
        public DataTable get_Clusternames(string sachivalayamid, string DistrictId, string MandalId, string VillageId)
        {
            UsersDAL obj = new UsersDAL();
            return obj.get_Clusternames(sachivalayamid, DistrictId, MandalId, VillageId);
        }
        public DataTable Get_Sachivalayamsnew(/*string DistrictId, string MandalId, string VillageId*/)
        {
            UsersDAL obj = new UsersDAL();
            return obj.Get_Sachivalayamsnew(/*DistrictId, MandalId, VillageId*/);
        }
        public DataTable get_Clusternamesnew(string sachivalayamid/*, string DistrictId, string MandalId, string VillageId*/)
        {
            UsersDAL obj = new UsersDAL();
            return obj.get_Clusternamesnew(sachivalayamid/*,  DistrictId,  MandalId,  VillageId*/);
        }





        public DataTable Get_Habitation_Cluster_Wise_Details()
        {
            try
            {
                UsersDAL objdal = new UsersDAL();

                DataTable dt = objdal.Get_Habitation_Cluster_Wise_Details();
                return dt;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public DataTable Get_LAO_Wise_Tree()
        {
            try
            {
                UsersDAL objdal = new UsersDAL();

                DataTable dt = objdal.Get_LAO_Wise_Tree();
                return dt;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public DataSet get_Pending_Docs(string habitationid, string clusterid)
        {
            try
            {
                UsersDAL objdal = new UsersDAL();

                DataSet dtpendingdocs = objdal.get_Pending_Docs(habitationid, clusterid);
                return dtpendingdocs;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public DataTable Save_AddMenuDetails(Addmenuoptions objadd)
        {
            try
            {
                UsersDAL objdal = new UsersDAL();
                return objdal.Save_AddMenuDetails(objadd);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable Update_OneHHSID_Another_FamilyID(string HHSID, string familyMemberID)
        {
            try
            {
                UsersDAL objdal = new UsersDAL();
                return objdal.Update_OneHHSID_Another_FamilyID(HHSID, familyMemberID);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable Update_SesSurveyDetails(string ticketid, string resolution, string createdby)
        {
            try
            {
                UsersDAL objdal = new UsersDAL();
                return objdal.Update_SesSurveyDetails(ticketid, resolution, createdby);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable get_polavarammasterdata_HHSID(string hhsid)
        {
            try
            {
                UsersDAL objdal = new UsersDAL();
                return objdal.get_polavarammasterdata_HHSID(hhsid);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable get_sesmasterdata_HHSID(string hhsid)
        {
            try
            {
                UsersDAL objdal = new UsersDAL();
                return objdal.get_sesmasterdata_HHSID(hhsid);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable get_ses_polavarammasterdata_HHSID(string hhsid)
        {
            try
            {
                UsersDAL objdal = new UsersDAL();
                return objdal.get_ses_polavarammasterdata_HHSID(hhsid);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable Get_Polavaram_Data_Search(string searchIn, string searchBy, string searchValue)
        {
            try
            {
                UsersDAL objdal = new UsersDAL();
                return objdal.Get_Polavaram_Data_Search(searchIn, searchBy, searchValue);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable Get_HouseHoldID_Cluster(string habitationID)
        {
            try
            {
                UsersDAL objdal = new UsersDAL();
                return objdal.Get_HouseHoldIds_Cluster(habitationID);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable Get_HouseHoldID_Members(string clusterID, string householdId)
        {
            try
            {
                UsersDAL objdal = new UsersDAL();
                return objdal.Get_HouseHoldIds_Members(clusterID, householdId);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet Get_HouseHoldID_Members_Documents(string householdId, string familymemberID)
        {
            try
            {
                UsersDAL objdal = new UsersDAL();
                return objdal.Get_HouseHoldIds_Members_Documents(householdId, familymemberID);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable Save_HHS_Polavaram(savepolavaramdetailsbyhhsid objsave)
        {
            try
            {
                UsersDAL objdal = new UsersDAL();
                return objdal.Save_HHS_Polavaram(objsave);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable Save_HHS_Sesmasterdata(savepolavaramdetailsbyhhsid objsave)
        {
            try
            {
                UsersDAL objdal = new UsersDAL();
                return objdal.Save_HHS_Sesmasterdata(objsave);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable Save_Userlogin(Userlogin objadd)
        {
            try
            {
                UsersDAL objdal = new UsersDAL();
                return objdal.Save_Userlogin(objadd);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable Save_Ps_HabitationEdit(Pshabitation objsave)
        {
            try
            {
                UsersDAL objdal = new UsersDAL();
                return objdal.Save_Ps_HabitationEdit(objsave);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable Insert_Survey_Ticket_Details(string IssueCategory, string Phonenumber, string issuedesc, string filesavepath, string createdby)
        {
            try
            {
                UsersDAL objdal = new UsersDAL();
                return objdal.Insert_Survey_Ticket_Details(IssueCategory, Phonenumber, issuedesc, filesavepath, createdby);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable Get__Survey_Ticket_Details(string createdby)
        {
            try
            {
                UsersDAL objdal = new UsersDAL();

                DataTable dt = objdal.Get__Survey_Ticket_Details(createdby);
                return dt;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public DataTable Insert_PasswordReset(string UserID)
        {
            try
            {
                UsersDAL objdal = new UsersDAL();
                DataTable dt = objdal.Insert_PasswordReset(UserID);
                return dt;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public DataTable Get_Issue_Category()
        {
            try
            {
                UsersDAL objdal = new UsersDAL();

                DataTable dt = objdal.Get_Issue_Category();
                return dt;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public DataTable Get__Survey_Ticket_Details_ByStatus(string statusid)
        {
            try
            {
                UsersDAL objdal = new UsersDAL();

                DataTable dt = objdal.Get__Survey_Ticket_Details_ByStatus(statusid);
                return dt;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public int RollBack_HHSID_Polavaram(string HHSID, string memberID, string Name)
        {
            try
            {
                UsersDAL objdal = new UsersDAL();
                return objdal.Rollback_Polavaram_HHSID(HHSID, memberID, Name);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public int Ses_RollBack_HHSID_Polavaram(string HHSID, string memberID)
        {
            try
            {
                UsersDAL objdal = new UsersDAL();
                return objdal.Ses_RollBack_HHSID_Polavaram(HHSID, memberID);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int Delete_HHSID_Polavaram(string HHSID)
        {
            try
            {
                UsersDAL objdal = new UsersDAL();
                return objdal.Delete_Polavaram_HHSID(HHSID);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable Get_UserLogin_Report()
        {
            try
            {
                UsersDAL objdal = new UsersDAL();

                DataTable dt = objdal.Get_UserLogin_Report();
                return dt;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public DataTable GetsixbSurveyNumbers(string ProjectID, string ReqNo, string PNID, string LandType)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.GetsixbSurveyNumbers(ProjectID, ReqNo, PNID, LandType);
        }
        public DataTable GetsixbNotice(string LandType, string ProjectID, string RegNo, string Pnid, string SurveyNo)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.GetsixbNotice(LandType, ProjectID, RegNo, Pnid, SurveyNo);
        }
        public DataTable GetAwardEnqNotice(string LandType, string ProjectID, string RegNo, string Pnid, string SurveyNo, string DDID)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.GetAwardEnqNotices(LandType, ProjectID, RegNo, Pnid, SurveyNo, DDID);
        }
        public DataTable GetAwardSurveyNumbers(string ProjectID, string ReqNo, string PNID, string DDID, string LandType)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.GetAwardSurveyNumbers(ProjectID, ReqNo, PNID, DDID, LandType);
        }
        public DataTable Get_RequisitionId_6B(string ProjectId, string UserID, string DistID)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.Get_RequisitionId_6B(ProjectId, UserID, DistID);
        }
        public DataTable Get_PnId_6B(string ReqNum)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.Get_PnId_6B(ReqNum);
        }
        public DataTable Get_PnID_By_Requisition(string ProjectID, string ReqNo)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.Get_PnID_By_Requisition(ProjectID, ReqNo);
        }
        public DataTable Save_FormIX(FormIXParams objparams)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.Save_FormIX(objparams);
        }
        public DataTable Save_FormIX_new(FormIXParams objparams)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.Save_FormIX_new(objparams);
        }
        public DataTable Save_FormIXCOL(FormIXParams objparams)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.Save_FormIXCOL(objparams);
        }

        public DataTable GetDD_PublishedDetails(string DistID, string ProjectID, string ReqNo, string PNID, string DDID)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.Get_PublishedDetails(DistID, ProjectID, ReqNo, PNID, DDID);
        }

        public DataTable Save_PublishedDetails(PublishedDetailsParams objPublishedparams)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.Save_PublishedDetails(objPublishedparams);
        }

        public DataTable Save_PNPublishedDetails(PNPublishedDetailsParams objPN)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.Save_PNPublishedDetails(objPN);
        }

        public DataTable Get_PNPublishedDetails(string DistID, string ProjectID, string ReqNo, string PNID)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.Get_PNPublishedDetails(DistID, ProjectID, ReqNo, PNID);
        }
        public DataTable GetLocality()
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.GetLocality();
        }
        public DataTable GetTimeType()
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.GetTimeType();
        }
        public DataTable GetNewsPaper()
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.GetNewsPaper();
        }
        public DataTable GetSurveyNo_Form6B(string DistID, string ProjectID, string ReqID, string PNID, string LandType)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.GetSurveyNo_Form6B(DistID, ProjectID, ReqID, PNID, LandType);
        }


        public DataTable Save_GenPN(DataTable adt, DataTable nadt)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.Save_GenPN(adt, nadt);
        }

        public DataTable Save_GenDD(string idk, string pnid, DataTable adt, DataTable nadt, string createby, string filepath)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.Save_GenDD(idk, pnid, adt, nadt, createby, filepath);
        }
        public int Save_PNPAth(string pid, string pnid, string path, string Fpath, string user, string idk)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.Save_PNPAth(pid, pnid, path, Fpath, user, idk);
        }

        public int Save_DD(string pid, string ddid, string pnid, string path, string Fpath, string user, string did)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.Save_DD(pid, ddid, pnid, path, Fpath, user, did);
        }
        public int Save_DDPAth(string idk, string path, string user, string appid)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.Save_DDPAth(idk, path, user, appid);
        }
        public DataSet GET_Form6A(string pid)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.Get_Form6A(pid);
        }
        public DataSet GET_Form6A_APPNO(string pid, string userid, string did)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.GET_Form6A_APPNO(pid, userid, did);
        }
        public DataSet GET_DD_APPNO(string pid, string userid, string did)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.GET_DD_APPNO(pid, userid, did);
        }

        public DataSet GET_DD_Draft_PNNO(string regid)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.GET_DD_PNNO(regid);
        }

        public DataSet GET_DD_Draft_COL_PNNO(string regid)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.GET_DD_COL_PNNO(regid);
        }

        public DataSet GET_DD_Final_LAO_PNNO(string regid)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.GET_DD_LAO_FINAL_PNNO(regid);
        }
        public DataSet GET_DD_Approval_LAO_PNNO(string regid)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.GET_DD_LAO_APPROVAL_PNNO(regid);
        }
        public DataSet GET_DD_Final_COL_PNNO(string regid)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.GET_DD_COL_FINAL_PNNO(regid);
        }
        public DataSet GET_APPNO_DD(string pid, string userid, string did)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.GET_APPNO_DD(pid, userid, did);
        }
        public DataSet Get_Form6A_PN(string did, string mid, string vid, string survey, string pid, string appid)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.Get_Form6A_PN(did, mid, vid, survey, pid, appid);
        }
        public DataSet Get_DD_PN(string pnid)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.Get_DD_PN(pnid);
        }
        #region SIA Exemptionand non exemption
        public int SaveSIAExemption(SIAExemption_Params objparams)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.Save_SIADetails(objparams);
        }


        public int SaveSIANonExemption(SIANonExemption_Params objparams)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.Save_SIANonExemptionDetails(objparams);
        }


        #endregion

        #region Non Excemp Flow
        public int UpdateSIANonExemptionCOL(SIANonExemption_Params objparams)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.UpdateSIANonExemptionCOL(objparams);
        }
        public int UpdateSIANonExemptionFinalApprovalCOL(SIAExemption_Params objparams)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.UpdateSIANonExemptionFinalApprovalCOL(objparams);
        }
        public bool UpdateApproverejectstatusCRR(string status, string regid, string remarks, string updateby, string filepath)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.UpdateApproverejectstatusCRR(status, regid, remarks, updateby, filepath);
        }
        public bool UpdateApproverejectstatusJD(string status, string regid, string remarks, string updateby, string filepath)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.UpdateApproverejectstatusJD(status, regid, remarks, updateby, filepath);
        }
        public bool UpdateApproverejectstatusSUPT(string status, string regid, string remarks, string updateby, string filepath)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.UpdateApproverejectstatusSUPT(status, regid, remarks, updateby, filepath);
        }
        public DataTable GetNonsiaExcempbyID(string regid)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.GetNonsiaExcempbyID(regid);
        }
        public DataTable GetRemarks(string regid)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.GetRemarks(regid);
        }
        public DataSet GetRequestsCRR(string status)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.GetRequestsCRR(status);
        }
        public DataSet GetRequestsJD(string status, string userid)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.GetRequestsJD(status, userid);
        }
        public DataSet GetRequestsSUPT(string status)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.GetRequestsSUPT(status);
        }
        #endregion
        public DataTable GetDisputedTypesBAL()
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.GetDisputedTypes();
        }
        public DataTable Get_ProjectName(string UserID)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.Get_ProjectName(UserID);
        }
        public DataTable GetUserLastLoginInfo(string UserID)
        {
            UsersDAL obj = new UsersDAL();
            return obj.GetUserLastLoginInfo(UserID);
        }



        #region R_RPackage
        public DataSet BindSESSurveyReportDataforPS(string UserID, string clusterid)
        {
            UsersDAL obj = new UsersDAL();
            return obj.BindSESSurveyReportDataforPS(UserID, clusterid);
        }

        public DataTable Get_PS_ProjectNames(string userID)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.Get_PS_ProjectNames(userID);
        }

        public DataTable Get_PS_PN_Details(string RegistrationID, string VillageID)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.Get_PS_PN_Details(RegistrationID, VillageID);
        }
        public DataSet BindSESSurveyReportDataforMRO(string UserID, string Flag)
        {
            UsersDAL obj = new UsersDAL();
            return obj.BindSESSurveyReportDataforMRO(UserID, Flag);
        }
        public DataSet BindSESSurveyReportDataforMRO_V3(string UserID, string Flag, string HabitationID)
        {
            UsersDAL obj = new UsersDAL();
            return obj.BindSESSurveyReportDataforMRO_V3(UserID, Flag, HabitationID);
        }
        public DataSet BindSESSurveyReportDataforRRO(string habitationid, string Flag)
        {
            UsersDAL obj = new UsersDAL();
            return obj.BindSESSurveyReportDataforRRO(habitationid, Flag);
        }
        #endregion
        public DataSet BindSESSurveyReportDataforJSTable(string UserID)
        {
            UsersDAL obj = new UsersDAL();
            return obj.BindSESSurveyReportDataforJSTable(UserID);
        }

        public int Update_User_Details(string userid, string password)
        {
            UsersDAL obj = new UsersDAL();
            return obj.Update_UserDetails(userid, password);
        }


        #region RROfficer Flow

        public DataTable GetProjectIDRR(string userid)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.GetProjectIDRR(userid);
        }


        public DataTable Get_Requisiton_RequestsRR(string ProjectID)
        {
            UsersDAL obj = new UsersDAL();
            return obj.Get_Requisiton_RequestsRR(ProjectID);
        }


        public DataSet GET_PNNO_RR(string regid)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.GET_PNNO_RR(regid);
        }
        public DataSet GetSchemeRR(string Pid, string appid, string PNID)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.GetSchemeRR(Pid, appid, PNID);
        }
        public DataTable GetProjectIDPR(string did)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.GetProjectIDPR(did);
        }
        public DataTable Get_Requisiton_RequestsPR(string ProjectID, string userid)
        {
            UsersDAL obj = new UsersDAL();
            return obj.Get_Requisiton_RequestsPR(ProjectID, userid);
        }

        public DataSet GET_PNNO_PR(string regid, string pid, string userid)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.GET_PNNO_PR(regid, pid, userid);
        }

        public DataSet GetSchemePR(string Pid, string appid, string PNID)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.GetSchemePR(Pid, appid, PNID);
        }

        public bool UpdateSchemePR(SchemaDocs sd)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.UpdateSchemePR(sd);
        }

        public DataTable GetProjectIDCOL(string did)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.GetProjectIDCOL(did);
        }
        public DataTable Get_Requisiton_RequestsCOL(string ProjectID)
        {
            UsersDAL obj = new UsersDAL();
            return obj.Get_Requisiton_RequestsCOL(ProjectID);
        }

        public DataSet GET_PNNO_COL(string regid, string pid)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.GET_PNNO_COL(regid, pid);
        }

        public DataSet GetSchemeCOL(string Pid, string appid, string PNID)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.GetSchemeCOL(Pid, appid, PNID);
        }

        public bool UpdateSchemeCOL(SchemaDocs sd)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.UpdateSchemeCOL(sd);
        }

        public DataTable GetProjectIDCRR(string did)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.GetProjectIDCRR(did);
        }
        public DataTable Get_Requisiton_RequestsCRR(string ProjectID)
        {
            UsersDAL obj = new UsersDAL();
            return obj.Get_Requisiton_RequestsCRR(ProjectID);
        }

        public DataSet GET_PNNO_CRR(string regid, string pid)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.GET_PNNO_CRR(regid, pid);
        }

        public DataSet GetSchemeCRR(string Pid, string appid, string PNID)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.GetSchemeCRR(Pid, appid, PNID);
        }

        public bool UpdateSchemeCRR(SchemaDocs sd)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.UpdateSchemeCRR(sd);
        }

        public DataTable GetProjectIDJD(string did)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.GetProjectIDJD(did);
        }
        public DataTable Get_Requisiton_RequestsJD(string ProjectID)
        {
            UsersDAL obj = new UsersDAL();
            return obj.Get_Requisiton_RequestsJD(ProjectID);
        }

        public DataSet GET_PNNO_JD(string regid, string pid)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.GET_PNNO_JD(regid, pid);
        }

        public DataSet GetSchemeJD(string Pid, string appid, string PNID)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.GetSchemeJD(Pid, appid, PNID);
        }

        public bool UpdateSchemeJD(SchemaDocs sd)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.UpdateSchemeJD(sd);
        }

        public DataTable GetProjectIDSUPT(string did)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.GetProjectIDSUPT(did);
        }
        public DataTable Get_Requisiton_RequestsSUPT(string ProjectID)
        {
            UsersDAL obj = new UsersDAL();
            return obj.Get_Requisiton_RequestsSUPT(ProjectID);
        }

        public DataSet GET_PNNO_SUPT(string regid, string pid)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.GET_PNNO_SUPT(regid, pid);
        }

        public DataSet GetSchemeSUPT(string Pid, string appid, string PNID)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.GetSchemeSUPT(Pid, appid, PNID);
        }

        public bool UpdateSchemeSUPT(SchemaDocs sd)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.UpdateSchemeSUPT(sd);
        }
        public DataSet GetRemarks(string Pid, string appid, string PNID)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.GetRemarks(Pid, appid, PNID);
        }



        #endregion

        #region Sesdata
        public DataTable GetDist_Sesdata()
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.GetDist_Sesdata();
        }
        #endregion
        public DataSet GetPNDeclaredvillages(string userid, string landtype, string projectid)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.GetPNDeclaredvillages(userid, landtype, projectid);
        }

        public DataSet GetPNDeclaredvillages_sub(string userid1)
        {
            UsersDAL objdal = new UsersDAL();
            return objdal.GetPNDeclaredvillages_sub(userid1);
        }
        public DataTable SavePndeclaredvillages(PnVillages PnVillages)
        {
            //AppendixDAL adl = new AppendixDAL();
            UsersDAL objdal = new UsersDAL();
            return objdal.SavePndeclaredvillages(PnVillages);

        }

        public int insert_FormX(FormX FormXparams)
        {
            //AppendixDAL adl = new AppendixDAL();
            UsersDAL objdal = new UsersDAL();
            return objdal.Insert_FormX(FormXparams);

        }

        public DataTable Get_FormX(string UserID)
        {
            //AppendixDAL adl = new AppendixDAL();
            UsersDAL objdal = new UsersDAL();
            return objdal.Get_FormX(UserID);

        }
        public DataTable Get_FormXI()
        {
            //AppendixDAL adl = new AppendixDAL();
            UsersDAL objdal = new UsersDAL();
            return objdal.Get_FormXI();

        }

        #region HHSPetitionInvitation
        //GetpetSequenceNumber
        public DataTable GetpetSequenceNumber()
        {
            try
            {
                UsersDAL obj = new UsersDAL();
                DataTable dt = obj.GetpetSequenceNumber();
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataSet GetCheckfamilyPetition(string hhsid)
        {
            try
            {
                UsersDAL objdal = new UsersDAL();
                return objdal.GetCheckfamilyPetition(hhsid);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        //Insert Grid
        public DataTable Insert_PetitionHeadMemberDetails(PetitionHeadMemberDetails petgridsave)
        {
            try
            {
                UsersDAL objdal = new UsersDAL();
                return objdal.Insert_PetitionHeadMemberDetails(petgridsave);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        //Insert PetitionInvitation
        public DataTable Insert_PetitionInvitation(PetitionInvitation petinvitationsave)
        {
            try
            {
                UsersDAL objdal = new UsersDAL();
                return objdal.Insert_PetitionInvitation(petinvitationsave);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        #endregion
        //remarksedit
        public DataTable Update_RemarksEdit(string hhsid, string familymemid, string remarks)
        {
            try
            {
                UsersDAL objdal = new UsersDAL();
                return objdal.Update_RemarksEdit(hhsid, familymemid, remarks);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable Update_Habitation_SchemeGenerateDetails(string rblscheduledarea, string rbldisplacedarea, string userid, string habitationid)
        {
            try
            {
                UsersDAL objdal = new UsersDAL();
                return objdal.Update_Habitation_SchemeGenerateDetails(rblscheduledarea, rbldisplacedarea, userid, habitationid);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public DataTable update_Deletion(string ID, string aadhar, string subdivision, string extent)
        {
            try
            {
                UsersDAL objdal = new UsersDAL();
                return objdal.update_Deletion(ID, aadhar, subdivision, extent);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable GetUserTokenValidationWarning(string userid)
        {
            try
            {
                UsersDAL objdal = new UsersDAL();
                return objdal.GetUserTokenValidationWarning(userid);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable UpdateUserTokenValidationWarning(string userid)
        {
            try
            {
                UsersDAL objdal = new UsersDAL();
                return objdal.UpdateUserTokenValidationWarning(userid);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable Update_PetitionByTahsildar(string PetitionID, string PetitionHhsid, string PetitionHabitationID, string ISApprovedRejected, string TahRemarks, string TahIPAddress, string userid)
        {
            try
            {
                UsersDAL objdal = new UsersDAL();
                return objdal.Update_PetitionByTahsildar(PetitionID, PetitionHhsid, PetitionHabitationID, ISApprovedRejected, TahRemarks, TahIPAddress, userid);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable Update_PetitionByrro(string PetitionID, string PetitionHhsid, string PetitionHabitationID, string ISApprovedRejected, string TahRemarks, string TahIPAddress, string userid)
        {
            try
            {
                UsersDAL objdal = new UsersDAL();
                return objdal.Update_PetitionByrro(PetitionID, PetitionHhsid, PetitionHabitationID, ISApprovedRejected, TahRemarks, TahIPAddress, userid);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable SubmitUnavailableData(SESUnavailableParams obj)
        {
            try
            {
                UsersDAL objdal = new UsersDAL();
                return objdal.SubmitUnavailableData(obj);

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable Getbrowndatauserwise(string userid)
        {
            try
            {
                UsersDAL objdal = new UsersDAL();
                return objdal.Getbrowndatauserwise(userid);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        //GetbrowndataView
        public DataTable GetbrowndataView(string Sno)
        {
            try
            {
                UsersDAL objdal = new UsersDAL();
                return objdal.GetbrowndataView(Sno);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        //GetbrowndataCount
        public DataTable GetbrowndataCount(int did, int mid, int ProjectID ,DateTime? date)
        {
            try
            {
                UsersDAL objdal = new UsersDAL();
                return objdal.GetbrowndataCount(did, mid, ProjectID,date);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        //GetOldDatabrowndata

        public DataTable GetOldDatabrowndata(string did, string mid,string village)
        {
            try
            {
                UsersDAL objdal = new UsersDAL();
                return objdal.GetOldDatabrowndata(did, mid, village);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        //GetbrowndataCount
        public DataTable GetbrowndataCount(string did, string mid, string village)
        {
            try
            {
                UsersDAL objdal = new UsersDAL();
                return objdal.GetbrowndataCount(did, mid, village);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable Get_PA_BrownDataDashboard(int did, int mid)
        {
            try
            {
                UsersDAL objdal = new UsersDAL();
                return objdal.Get_PA_BrownDataDashboard(did, mid);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public DataSet Getbrowndatahabitationwise(string hid, string mandalid)
        {
            try
            {
                UsersDAL objdal = new UsersDAL();
                return objdal.Getbrowndatahabitationwise(hid, mandalid);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataSet Get_BrownEntryData_HabitaionsWise_PA(string hid)
        {
            try
            {
                UsersDAL objdal = new UsersDAL();
                return objdal.Get_BrownEntryData_HabitaionsWise_PA(hid);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public DataTable Insertcutoffdetails1(string habitationName, DataTable tvpData)
        {
            UsersDAL dal = new UsersDAL();
            return dal.Insertcutoffdetails1(habitationName, tvpData);
        }



        public DataTable Insertcutoffdetails(string awarddtoff, string award, string HabitationName, string PN_CutOfDate, string RR_Sechema_FilePath, string Seven_Tables_FilePath, string Annuexurs_FilePath, string RRAward_FilePath, string Remarks, string CreatedBy, string Tokenid, string keyid, string signedtext, string hashcode, string strcolonymap, string strpdflist)
        {
            try
            {
                UsersDAL objdal = new UsersDAL();
                return objdal.Insertcutoffdetails(awarddtoff, award, HabitationName, PN_CutOfDate, RR_Sechema_FilePath, Seven_Tables_FilePath, Annuexurs_FilePath, RRAward_FilePath, Remarks, CreatedBy, Tokenid, keyid, signedtext, hashcode, strcolonymap, strpdflist);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public DataTable uploadSchemesDetails(string habitation, string Distict, string Mandal, string ProjectName, string uploadflist, string CreatedBy, string Subject)
        {
            try
            {
                UsersDAL objdal = new UsersDAL();
                return objdal.uploadSchemes(habitation, Distict, Mandal, ProjectName, uploadflist, CreatedBy, Subject);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public bool DeleteProject(int rowid)
        {
            try
            {
                UsersDAL objdal = new UsersDAL();
                return objdal.DeleteProject(rowid);
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
        public DataTable uploadGetSchemesDetails(string userid)
        {
            try
            {
                UsersDAL objdal = new UsersDAL();
                return objdal.uploadGetSchemes(userid);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable browndataforrandrreport(int did, int mid, string HabitationName)
        {
            try
            {
                UsersDAL objdal = new UsersDAL();
                return objdal.brownreport(did, mid, HabitationName);

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }



    }
}


