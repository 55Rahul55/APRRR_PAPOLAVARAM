using DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAL
{
    public class Appendix1Bal
    {
        Appendix1Dal AppDAL = new Appendix1Dal();
        public DataTable GetProjects(string ProjectID)
        {

            return AppDAL.GetProjects(ProjectID);
        }

        public DataTable GetReqNoByProjectID(string ProjectID)
        {

            return AppDAL.GetReqNoByProjectID(ProjectID);
        }

        public DataTable SaveAppendix1AGDetails(Appendix1Dal appendix1)
        {
            //AppendixDAL adl = new AppendixDAL(); 
            return AppDAL.SaveAppendix1AGDetails(appendix1); 
        }

        public DataSet GetAppendix1SavedDetailsAG(string ProjectID)
        {

            return AppDAL.GetAppendix1SavedDetailsAG(ProjectID);
        }
        public DataSet GetAppendix1SavedDetailsNonAG(string ProjectID)
        {

            return AppDAL.GetAppendix1SavedDetailsNonAG(ProjectID);
        }
        public DataTable GetNonAGType()
        {

            return AppDAL.GetNonAGType();
        }
        public DataTable GetAppendix1AGSubType(string TypeId)
        {

            return AppDAL.GetAppendix1AGSubType(TypeId);
        }
        public DataTable GetNonAGClassificationOfLand()
        {

            return AppDAL.GetNonAGClassificationOfLand();
        }

        public DataTable GetNonAgriClassificationOfLand()
        {

            return AppDAL.GetNonAgriClassificationOfLand();
        }

        public int SaveAppendix1NonAGDetails(Appendix1Dal appendix1)
        {
            //AppendixDAL adl = new AppendixDAL();
            return AppDAL.SaveAppendix1NonAGDetails(appendix1);
        }

        public DataTable GetAppendixDetailsSubmissionFlag(string ProjectID)
        {

            return AppDAL.GetAppendixDetailsSubmissionFlag(ProjectID);
        }

        public DataTable GetAGLandType()
        {

            return AppDAL.GetAGLandType();
        }

        public DataTable GetProjectsLAO(string UserID, string RoleID)
        {

            return AppDAL.GetProjectsLAO(UserID, RoleID);
        }

        public DataTable GetPNIDAG(string DistID, string ProjectID, string Req_ID, string RoleID)
        {

            return AppDAL.GetPNIDAG(DistID, ProjectID, Req_ID, RoleID);
        }

        public DataTable GetPNIDNonAG(string DistID, string ProjectID, string Req_ID, string RoleID)
        {

            return AppDAL.GetPNIDNonAG(DistID, ProjectID, Req_ID, RoleID);
        }

        public DataTable GetProjectsLAODD(string Did, string uid)
        {

            return AppDAL.GetProjectsLAODD(Did, uid);
        }
        public DataSet GetProjectsValidationDD(string Did, string pid)
        {

            return AppDAL.GetProjectsValidationDD(Did, pid);
        }
        public DataTable GetProjectsLAOPN(string Distid, string userid)
        {

            return AppDAL.GetProjectsLAOPN(Distid, userid);
        }

        public DataTable GetProjectsCRRPN(string Distid)
        {

            return AppDAL.GetProjectsCRRPN(Distid);
        }
        public DataTable GetProjectsCRRDD(string Distid)
        {

            return AppDAL.GetProjectsCRRDD(Distid);
        }
        public DataTable GetPNsCRRPN(string Distid,string pid)
        {

            return AppDAL.GetPNsCRRPN(Distid, pid);
        }
        public DataTable GetPNsCRRDD(string Distid, string pid)
        {

            return AppDAL.GetPNsCRRDD(Distid, pid);
        }
        public DataTable GetProjectsLAOEDIT(string Distid, string userid)
        {

            return AppDAL.GetProjectsLAOEDIT(Distid, userid);
        }
        public DataTable GetRequisitionsLAOEDIT(string Distid, string projectid)
        {

            return AppDAL.GetRequisitionsLAOEDIT(Distid, projectid);
        }
        public DataSet GetPNIDLAOEDIT(string APPID)
        {

            return AppDAL.GetPNIDLAOEDIT(APPID);
        }

        public DataSet GetPNIDLAOEDIT_byPNIID(string PNID)
        {

            return AppDAL.GetPNIDLAOEDIT_byPNIID(PNID);
        }


        public DataSet GetPNIDTAHEDIT_byPNIID(string PNID)
        {

            return AppDAL.GetPNIDTAHEDIT_byPNIID(PNID);
        }
        public DataSet GetPNIDDTAHEDIT_byPNIID(string PNID)
        {

            return AppDAL.GetPNIDDTAHEDIT_byPNIID(PNID);
        }

        public DataSet GetPNIDCOEDIT_byPNIID(string PNID)
        {

            return AppDAL.GetPNIDCOEDIT_byPNIID(PNID);
        }
        public DataTable GetProjectsTAHEDIT(string Distid, string userid)
        {

            return AppDAL.GetProjectsTAHEDIT(Distid, userid);
        }

        public DataTable GetProjectspndeclared(string landtype, string userid)
        {

            return AppDAL.GetProjectspndeclared(landtype, userid);
        }

        public DataTable GetNameoftheProject(string Did, string userid)
        {

            return AppDAL.GetNameOftheProject(Did, userid);
        }

        public DataTable GetNameoftheProjectFormX(string userid)
        {

            return AppDAL.GetNameOftheProjectFormX( userid);
        }

        public DataTable GetDistrict(string userid)
        {

            return AppDAL.GetDistrict(userid);
        }
        public DataTable GetMandal(string userid,string District)
        {

            return AppDAL.GetMadal(userid, District);
        }

        public DataTable GetVillage(string userid, string District, string Mandal)
        {

            return AppDAL.GetVillage(userid, District, Mandal);
        }

        public DataTable GetRequisition(string Did, string userid,string ProjectID)
        {

            return AppDAL.GetRequisition(Did, userid, ProjectID);
        }

        public DataTable GetPNId(string Did, string userid, string RequisitionID)
        {

            return AppDAL.GetPNid(Did, userid, RequisitionID);
        }

        public DataTable GetPNIdFormX(string ProjectID)
        {

            return AppDAL.GetPNidFromX(ProjectID);
        }

        public DataTable GetDDId(string Did, string Projectid, string RequisitionID,string PNID)
        {

            return AppDAL.GetDDid(Did, Projectid, RequisitionID, PNID);
        }

        public DataTable GetRequisitionsTAHEDIT(string Distid, string projectid)
        {

            return AppDAL.GetRequisitionsTAHEDIT(Distid, projectid);
        }
        public DataSet GetPNIDTAHEDIT(string APPID)
        {

            return AppDAL.GetPNIDTAHEDIT(APPID);
        }

        
        public DataTable GetProjectsDTAHEDIT(string Distid, string userid)
        {

            return AppDAL.GetProjectsDTAHEDIT(Distid, userid);
        }
        public DataTable GetRequisitionsDTAHEDIT(string Distid, string projectid)
        {

            return AppDAL.GetRequisitionsDTAHEDIT(Distid, projectid);
        }
        public DataSet GetPNIDDTAHEDIT(string APPID)
        {

            return AppDAL.GetPNIDDTAHEDIT(APPID);
        }
        public DataTable GetProjectsCOEDIT(string Distid, string userid)
        {

            return AppDAL.GetProjectsCOEDIT(Distid, userid);
        }
        public DataTable GetRequisitionsCOEDIT(string Distid, string projectid)
        {

            return AppDAL.GetRequisitionsCOEDIT(Distid, projectid);
        }
        public DataSet GetPNIDCOEDIT(string APPID)
        {

            return AppDAL.GetPNIDCOEDIT(APPID);
        }
        public DataTable GetProjectsLAODraftDD(string Distid, string userid)
        {

            return AppDAL.GetProjectsLAODraftDD(Distid, userid);
        }

        public DataSet GetAppendix1ADetailsComp(string ProjectID)
        {

            return AppDAL.GetAppendix1ADetailsComp(ProjectID);
        }

        public DataSet GetAppendix1ADetails(string ProjectID)
        {

            return AppDAL.GetAppendix1ADetails(ProjectID);
        }

        public DataSet GetAppendix1ADetailsCompEdit(string ProjectID,string PNID)
        {

            return AppDAL.GetAppendix1ADetailsCompEdit(ProjectID, PNID);
        }
        public int SaveAppendix1AGComp(Appendix1Dal appendix1)
        {
            //AppendixDAL adl = new AppendixDAL(); 
            return AppDAL.SaveAppendix1AGComp(appendix1);
        }

        public DataSet GetAppendix1BDetailsComp(string ProjectID)
        {

            return AppDAL.GetAppendix1BDetailsComp(ProjectID);
        }
        public DataSet GetAppendix1BDetails(string ProjectID)
        {

            return AppDAL.GetAppendix1BDetails(ProjectID);
        }
        public DataSet GetAppendix1BDetailsCompEdit(string ProjectID,string PNID)
        {

            return AppDAL.GetAppendix1BDetailsCompEdit(ProjectID, PNID);
        }
        public int SaveAppendix1BNonAGComp(Appendix1Dal appendix1)
        {
            //AppendixDAL adl = new AppendixDAL();
            return AppDAL.SaveAppendix1BNonAGComp(appendix1);
        }

     

        public DataTable GetDocTypeAG()
        {

            return AppDAL.GetDocTypeAG();
        }
        public DataTable GetDocTypeNonAG()
        {

            return AppDAL.GetDocTypeNonAG();
        }

        public int UpdateAppendix1AGComp(Appendix1Dal appendix1)
        {
            //AppendixDAL adl = new AppendixDAL(); 
            return AppDAL.UpdateAppendix1AGComp(appendix1);
        }

        public int UpdateAppendix1NAGComp(Appendix1Dal appendix1)
        {
            //AppendixDAL adl = new AppendixDAL(); 
            return AppDAL.UpdateAppendix1NAGComp(appendix1);
        }

        public DataSet GetAppendix1ADetailsDTah(string ProjectID)
        {

            return AppDAL.GetAppendix1ADetailsDTah(ProjectID);
        }

        public int UpdateAppendix1ADTah(Appendix1Dal appendix1)
        {
            //AppendixDAL adl = new AppendixDAL(); 
            return AppDAL.UpdateAppendix1ADTah(appendix1);
        }


        public DataSet GetAppendix1BDetailsDTah(string ProjectID)
        {

            return AppDAL.GetAppendix1BDetailsDTah(ProjectID);
        }

        public int UpdateAppendix1BDTah(Appendix1Dal appendix1)
        {
            //AppendixDAL adl = new AppendixDAL(); 
            return AppDAL.UpdateAppendix1BDTah(appendix1);
        }

        public DataSet GetAppendix1ADetailsTah(string ProjectID)
        {

            return AppDAL.GetAppendix1ADetailsTah(ProjectID);
        }

        public int UpdateAppendix1ATah(Appendix1Dal appendix1)
        {
            //AppendixDAL adl = new AppendixDAL(); 
            return AppDAL.UpdateAppendix1ATah(appendix1);
        }

        public DataSet GetAppendix1BDetailsTah(string ProjectID)
        {

            return AppDAL.GetAppendix1BDetailsTah(ProjectID);
        }

        public int UpdateAppendix1BTah(Appendix1Dal appendix1)
        {
            //AppendixDAL adl = new AppendixDAL(); 
            return AppDAL.UpdateAppendix1BTah(appendix1);
        }

        public DataSet GetAppendix1ADetailsLAO(string ProjectID)
        {

            return AppDAL.GetAppendix1ADetailsLAO(ProjectID);
        }

        public int UpdateAppendix1ALAO(Appendix1Dal appendix1)
        {
            //AppendixDAL adl = new AppendixDAL(); 
            return AppDAL.UpdateAppendix1ALAO(appendix1);
        }

        public DataSet GetAppendix1BDetailsLAO(string ProjectID)
        {

            return AppDAL.GetAppendix1BDetailsLAO(ProjectID);
        }

        public int UpdateAppendix1BLAO(Appendix1Dal appendix1)
        {
            //AppendixDAL adl = new AppendixDAL(); 
            return AppDAL.UpdateAppendix1BLAO(appendix1);
        }


        public DataTable GetAGCategory()
        {

            return AppDAL.GetAGCategory();
        }

        #region PN Flow

        public DataSet GetLAODrafts(string appid, string pnid)
        {
            return AppDAL.GetLAODrafts(appid, pnid);
        }
        public DataSet GetPNDDPATHS(string id, string type)
        {
            return AppDAL.GetPNDDPATHS(id, type);
        }
        public DataSet GetLAODraftsbyid(string appid, string pnid, string ddid)
        {
            return AppDAL.GetLAODraftsbyid(appid, pnid, ddid);
        }
        public DataSet GetCOLDraftsByPNID(string appid, string pnid)
        {
            return AppDAL.GetCOLDraftsByPNID(appid, pnid);
        }

        public DataSet GetLAOFinalByPNID(string appid, string pnid)
        {
            return AppDAL.GetLAOFinalByPNID(appid, pnid);
        }
        public DataSet GetCOLFinalByPNID(string appid, string pnid)
        {
            return AppDAL.GetCOLFinalByPNID(appid, pnid);
        }

        public DataSet GetLAOAPPROVALByPNID(string appid, string pnid)
        {
            return AppDAL.GetLAOAPPROVALByPNID(appid, pnid);
        }
        public DataSet GetLAOCOLPNS(string appid)
        {
            return AppDAL.GetLAOCOLPNS(appid);
        }
        public DataSet GetLAODDDrafts(string appid, string pnid)
        {
            return AppDAL.GetLAODDDrafts(appid, pnid);
        }

        public DataSet GetPNDetails(string appid)
        {
            return AppDAL.GetPNDetails(appid);
        }

        public DataSet GetDDDetails(string appid, string pnid)
        {
            return AppDAL.GetDDDetails(appid, pnid);
        }
        public DataSet GetLAOFINAL(string appid)
        {
            return AppDAL.GetLAOFINAL(appid);
        }
        public DataSet GetLAODDFINAL(string appid, string pnid)
        {
            return AppDAL.GetLAODDFINAL(appid, pnid);
        }
        public DataSet GetLAODDFINALBYDDID(string appid, string pnid, string ddid)
        {
            return AppDAL.GetLAODDFINALBYDDID(appid, pnid, ddid);
        }

        public DataSet GetLAOApprovel(string appid)
        {
            return AppDAL.GetLAOApprovel(appid);
        }

        public DataSet GetLAODDApprovel(string appid, string pnid)
        {
            return AppDAL.GetLAOApprovel(appid, pnid);
        }

        public DataSet GetLAOApprovelbyDDID(string appid, string pnid, string ddid)
        {
            return AppDAL.GetLAOApprovelbyDDID(appid, pnid, ddid);
        }
        public DataSet GetCOLDrafts(string appid)
        {
            return AppDAL.GetCOLDrafts(appid);
        }

        public DataSet GetCOLDDDrafts(string appid, string pnid)
        {
            return AppDAL.GetCOLDDDrafts(appid, pnid);
        }
        public DataSet GetCOLDDDraftsBYddid(string appid, string pnid, String ddid)
        {
            return AppDAL.GetCOLDDDraftsBYddid(appid, pnid, ddid);
        }
        public DataSet GetCOLDDFinal(string appid, string pnid)
        {
            return AppDAL.GetCOLDDFinal(appid, pnid);
        }
        public DataSet GetCOLDDFinalByddid(string appid, string pnid, string ddid)
        {
            return AppDAL.GetCOLDDFinalbyddid(appid, pnid, ddid);
        }
        public DataSet GetCOLFinal(string appid)
        {
            return AppDAL.GetCOLFinal(appid);
        }
        #endregion


        #region " Appendix 1A CO Edit "

        public DataSet GetAppendix1ADetailsCOEdit(string ProjectID, string PNID)
        {

            return AppDAL.GetAppendix1ADetailsCOEdit(ProjectID, PNID);
        }

        public DataSet GetAppendix1ADetailsDTahEdit(string ProjectID, string PNID)
        {

            return AppDAL.GetAppendix1ADetailsDTahEdit(ProjectID, PNID);
        }

        public DataSet GetAppendix1ADetailsTahEdit(string ProjectID, string PNID)
        {

            return AppDAL.GetAppendix1ADetailsTahEdit(ProjectID, PNID);
        }

        public DataSet GetAppendix1ADetailsLAOEdit(string ProjectID, string PNID)
        {

            return AppDAL.GetAppendix1ADetailsLAOEdit(ProjectID, PNID);
        }

        public DataTable UpdateAppendix1ACOEdit(Appendix1Dal appendix1)
        {
            //AppendixDAL adl = new AppendixDAL(); 
            return AppDAL.UpdateAppendix1ACOEdit(appendix1); 
        }
        public DataTable UpdateAppendix1ACOEditNew(Appendix1Dal appendix1)
        {
            //AppendixDAL adl = new AppendixDAL(); 
            return AppDAL.UpdateAppendix1ACOEditNew(appendix1);
        }

        public DataTable SaveAppendix1ASubDivParty(Appendix1Dal appendix1)
        {
            //AppendixDAL adl = new AppendixDAL();
            return AppDAL.SaveAppendix1ASubDivParty(appendix1);
        }


        public DataSet GetAppendix1ASubDivInterestedPartyDetails(string Agri_LAO_Child_ID)
        {

            return AppDAL.GetAppendix1ASubDivInterestedPartyDetails(Agri_LAO_Child_ID);
        }

        public DataTable GetAppendix1ASIDetails(string Agri_LAO_Child_ID)
        {

            return AppDAL.GetAppendix1ASIDetails(Agri_LAO_Child_ID);
        }


        #endregion

        #region " Appendix 1B CO Edit "

        public DataSet GetAppendix1BDetailsCOEdit(string ProjectID, string PNID)
        {

            return AppDAL.GetAppendix1BDetailsCOEdit(ProjectID, PNID);
        }

        public DataSet GetAppendix1BDetailsDTahEdit(string ProjectID, string PNID)
        {

            return AppDAL.GetAppendix1BDetailsDTahEdit(ProjectID, PNID);
        }

        public DataSet GetAppendix1BDetailsTahEdit(string ProjectID, string PNID)
        {

            return AppDAL.GetAppendix1BDetailsTahEdit(ProjectID, PNID);
        }

        public DataSet GetAppendix1BDetailsLAOEdit(string ProjectID, string PNID)
        {

            return AppDAL.GetAppendix1BDetailsLAOEdit(ProjectID, PNID);
        }
        public DataTable UpdateAppendix1BCOEdit(Appendix1Dal appendix1)
        {
            //AppendixDAL adl = new AppendixDAL(); 
            return AppDAL.UpdateAppendix1BCOEdit(appendix1);
        }
        public DataTable UpdateAppendix1BCOEditNew(Appendix1Dal appendix1)
        {
            //AppendixDAL adl = new AppendixDAL(); 
            return AppDAL.UpdateAppendix1BCOEditNew(appendix1);
        }

        public DataTable SaveAppendix1BSubDivParty(Appendix1Dal appendix1)
        {
            //AppendixDAL adl = new AppendixDAL();
            return AppDAL.SaveAppendix1BSubDivParty(appendix1);
        }


        public DataSet GetAppendix1BSubDivInterestedPartyDetails(string Agri_LAO_Child_ID)
        {

            return AppDAL.GetAppendix1BSubDivInterestedPartyDetails(Agri_LAO_Child_ID);
        }
        public DataTable GetAppendix1BSIDetails(string Agri_LAO_Child_ID)
        {

            return AppDAL.GetAppendix1BSIDetails(Agri_LAO_Child_ID);
        }

        #endregion

        #region Payment

        public DataTable GetProjectsPayments(string UserID, string DistID)
        {

            return AppDAL.GetProjectsPayments(UserID, DistID);
        }

        public DataTable GetRequisitionNoPayments(string ProjectID, string UserID, string DistID)
        {

            return AppDAL.GetRequisitionNoPayments(ProjectID, UserID, DistID);
        }

        public DataTable GetPNIDAwardPayments(string UserID, string ProjectID, string DistID)
        {

            return AppDAL.GetPNIDAwardPayment(UserID, ProjectID, DistID);
        }

        public DataTable GetDDPayments(string DistID, string ProjectID, string Req_ID, string PNID)
        {

            return AppDAL.GetDDPayment(DistID, ProjectID, Req_ID, PNID);
        }

        public DataSet GetAwardNoPayments(string did, string ProjectID, string RequisitionNo, string PIN, string DDID, string landtype)
        {
         
            return AppDAL.GetAwardNoPayments(did, ProjectID, RequisitionNo, PIN, DDID, landtype);
        }

        public DataSet GetSurveyNoPayments(string did, string ProjectID, string RequisitionNo, string PIN, string DDID, string ANo, string landtype)
        {
           
            return AppDAL.GetSurveyNoPayments(did, ProjectID, RequisitionNo, PIN, DDID, ANo, landtype);
        }
        public DataSet GetDetailsPayments(string did, string ProjectID, string RequisitionNo, string PIN, string DDID, string AwardNo, string Surveyno, string LandType)
        {
          
            return AppDAL.GetDetailsPayments(did, ProjectID, RequisitionNo, PIN, DDID, AwardNo, Surveyno, LandType);
        }

        public DataTable Update_InitiatePayment(DataTable adt)
        {
            
            return AppDAL.Update_InitiatePayment(adt);
        }

        public DataSet GetPaymentsIDs(DataTable adt)
        {

            return AppDAL.GetPaymentsIDs(adt);
        }

        #endregion

        #region " Award "

        public DataTable GetProjectsAward(string UserID, string DistID)
        {

            return AppDAL.GetProjectsAward(UserID, DistID);
        }
        public DataTable GetProjectsAwardFormIX(string UserID, string DistID)
        {

            return AppDAL.GetProjectsAwardFormIX(UserID, DistID); 
        }
      
        public DataTable GetRequisitionNoAward(string ProjectID, string UserID, string DistID)
        {

            return AppDAL.GetRequisitionNoAward(ProjectID, UserID, DistID);
        }
        public DataTable GetRequisitionNoAwardFormIX(string ProjectID, string UserID, string DistID)
        {

            return AppDAL.GetRequisitionNoAwardFormIX(ProjectID, UserID, DistID);
        }
        public DataTable GetRequisitionNoAwardFormIXCOL(string ProjectID, string UserID, string DistID)
        {

            return AppDAL.GetRequisitionNoAwardFormIXCOL(ProjectID, UserID, DistID);
        }
        public DataTable GetPNIDAward(string UserID, string ProjectID, string DistID)
        {

            return AppDAL.GetPNIDAward(UserID, ProjectID, DistID); 
        }
        public DataTable GetPNIDAwardFormIX(string UserID, string ProjectID, string DistID)
        {

            return AppDAL.GetPNIDAwardFormIX(UserID, ProjectID, DistID);
        }
        public DataTable GetPNIDAwardFormIXCOL(string UserID, string ProjectID, string DistID)
        {

            return AppDAL.GetPNIDAwardFormIXCOL(UserID, ProjectID, DistID);
        }
        public DataTable GetDDAward(string DistID, string ProjectID, string Req_ID, string PNID)
        {

            return AppDAL.GetDDAward(DistID, ProjectID, Req_ID, PNID);
        }
        public DataTable GetDDAwardFormIX(string DistID, string ProjectID, string Req_ID, string PNID)
        {

            return AppDAL.GetDDAwardFormIX(DistID, ProjectID, Req_ID, PNID);
        }

        public DataTable GetDDProceedings(string DistID, string ProjectID, string Req_ID, string PNID)
        {

            return AppDAL.GetDDProceedings(DistID, ProjectID, Req_ID, PNID);
        }

        public DataTable GetDDFormIX(string DistID, string ProjectID, string Req_ID, string PNID)
        {

            return AppDAL.GetDDFormIX(DistID, ProjectID, Req_ID, PNID);
        }

        public DataTable GetDDFormIXCOL(string DistID, string ProjectID, string Req_ID, string PNID)
        {

            return AppDAL.GetDDFormIXCOL(DistID, ProjectID, Req_ID, PNID);
        }
        public DataTable GetSurveyNoAward(string DistID, string ProjectID, string Req_ID, string PNID, string DDID)
        {

            return AppDAL.GetSurveyNoAward(DistID, ProjectID, Req_ID, PNID, DDID);
        }

        public DataTable GetSurveyNoAwardNonAG(string DistID, string ProjectID, string Req_ID, string PNID, string DDID)
        {

            return AppDAL.GetSurveyNoAwardNonAG(DistID, ProjectID, Req_ID, PNID, DDID);
        }

        public DataTable SaveDeterminationofMV(Appendix1Dal appendix1)
        {
            //AppendixDAL adl = new AppendixDAL(); 
            return AppDAL.SaveDeterminationofMV(appendix1); 
        }

        public DataTable SaveDeterminationofMVNew(Appendix1Dal appendix1)
        {
            //AppendixDAL adl = new AppendixDAL(); 
            return AppDAL.SaveDeterminationofMVNew(appendix1);
        }

        public int SaveDeterminationofMVOptions(Appendix1Dal appendix1)
        {
            //AppendixDAL adl = new AppendixDAL(); 
            return AppDAL.SaveDeterminationofMVOptions(appendix1);
        }
        public int SaveDeterminationofMVOptionsNew(Appendix1Dal appendix1)
        {
            //AppendixDAL adl = new AppendixDAL(); 
            return AppDAL.SaveDeterminationofMVOptionsNew(appendix1);
        }


        public DataSet GetDeterminationofMVDetailsAward(string DistID, string ProjectID, string RequisitionNo, string PINID, string DDID, string MVBy, 
                                                        string Land_Parcel_SurveyNo,string LandType)
        {

            return AppDAL.GetDeterminationofMVDetailsAward(DistID, ProjectID, RequisitionNo, PINID, DDID, MVBy, Land_Parcel_SurveyNo, LandType);
        }

        public DataSet GetDeterminationofMVAward(string DistID, string ProjectID, string RequisitionNo, string PINID, string DDID,string Land_Parcel_SurveyNo,string LandType)
        {

            return AppDAL.GetDeterminationofMVAward(DistID, ProjectID, RequisitionNo, PINID, DDID, Land_Parcel_SurveyNo, LandType);
        }
        public DataSet GetDeterminationofMVAwardSingle(string DistID, string ProjectID, string RequisitionNo, string PINID, string DDID, string Land_Parcel_SurveyNo, string LandType)
        {

            return AppDAL.GetDeterminationofMVAwardSingle(DistID, ProjectID, RequisitionNo, PINID, DDID, Land_Parcel_SurveyNo, LandType);
        }
        public DataSet GetDeterminationofFinalMVAward(string DistID, string ProjectID, string RequisitionNo, string PINID, string DDID,
                                                        string Land_Parcel_SurveyNo,string LandType)
        {

            return AppDAL.GetDeterminationofFinalMVAward(DistID, ProjectID, RequisitionNo, PINID, DDID, Land_Parcel_SurveyNo, LandType);
        }

        public DataSet GetDeterminationofFinalMVAwardSingle(string DistID, string ProjectID, string RequisitionNo, string PINID, string DDID, string Land_Parcel_SurveyNo, string LandType)
        {

            return AppDAL.GetDeterminationofFinalMVAwardSingle(DistID, ProjectID, RequisitionNo, PINID, DDID, Land_Parcel_SurveyNo, LandType);
        }
        public DataTable GetLandParcelWiseFinalMVValuation(string DistID, string ProjectID, string RequisitionNo, string PINID, string DDID,
                                                            string Land_Parcel_SurveyNo,string LandType)
        {

            return AppDAL.GetLandParcelWiseFinalMVValuation(DistID, ProjectID, RequisitionNo, PINID, DDID, Land_Parcel_SurveyNo, LandType);
        }
        public DataTable GetLandParcelWiseFinalMVValuationSingle(string DistID, string ProjectID, string RequisitionNo, string PINID, string DDID, string Land_Parcel_SurveyNo,string LandType)
        {

            return AppDAL.GetLandParcelWiseFinalMVValuationSingle(DistID, ProjectID, RequisitionNo, PINID, DDID, Land_Parcel_SurveyNo, LandType);
        }
        public DataTable GetMVDetails(Appendix1Dal.FinalClass obj)
        {

            
            return AppDAL.GetMVDetails(obj);

        }

        public int UpdateLandPacelFinalMV(Appendix1Dal appendix1)
        {

            return AppDAL.UpdateLandPacelFinalMV(appendix1);
        }

        public DataTable GetMultiplicationFactorAward()
        {

            return AppDAL.GetMultiplicationFactorAward();
        }


        public DataTable GetNatureofLandUseAward()
        {
            return AppDAL.GetNatureofLandUseAward();
        }


        public int UpdateConfirmationMV(Appendix1Dal objLvparms)
        {

            return AppDAL.UpdateConfirmationMV(objLvparms);
        }

        public DataTable GetMVSubmissionFlag(string DistrictID, string ProjectID, string RequisitionNo, string PNID, string DD_Id, string LandParcelSurveyNo,string LandType)
        {

            return AppDAL.GetMVSubmissionFlag(DistrictID, ProjectID, RequisitionNo, PNID, DD_Id, LandParcelSurveyNo, LandType);
        }


        public DataTable GetDMVRequests(string UserID)
        {

            return AppDAL.GetDMVRequests(UserID);
        }


        public int DeleteDeterminationofMV(string DistrictID, string ProjectID, string RequisitionNo, string PNID, string DD_Id,
                                            string LandParcelSurveyNo, string AwardNo, string Create_By)
        {

            return AppDAL.DeleteDeterminationofMV(DistrictID, ProjectID, RequisitionNo, PNID, DD_Id, LandParcelSurveyNo, AwardNo, Create_By);
        }

        #endregion

        #region " Sanctions Details "

        public DataTable SaveBudgetSanctionDetails(Appendix1Dal appendix1)
        {
            //AppendixDAL adl = new AppendixDAL(); 
            return AppDAL.SaveBudgetSanctionDetails(appendix1);
        }
        public DataTable SaveASTSDetails(Appendix1Dal appendix1)
        {
            //AppendixDAL adl = new AppendixDAL(); 
            return AppDAL.SaveASTSDetails(appendix1);
        }

        public DataTable SaveBSDetails(Appendix1Dal appendix1)
        {
            //AppendixDAL adl = new AppendixDAL(); 
            return AppDAL.SaveBSDetails(appendix1);
        }

        public DataTable UpdateSanctionDetailsCOL(Appendix1Dal appendix1)
        {
            //AppendixDAL adl = new AppendixDAL(); 
            return AppDAL.UpdateSanctionDetailsCOL(appendix1);
        }
        public DataSet GetBudgetSanctionDetails(string ProjectID, string ReqID)
        {

            return AppDAL.GetBudgetSanctionDetails(ProjectID, ReqID);
        }

        public DataTable GetSanctionsProjectID(string DistID)
        {

            return AppDAL.GetSanctionsProjectID(DistID);
        }
        public DataTable GetSanctionsRequisitionNo(string ProjectID)
        {

            return AppDAL.GetSanctionsRequisitionNo(ProjectID);
        }

        #endregion

        #region " Legal Case "

        public DataTable GetCourtCategory()
        {

            return AppDAL.GetCourtCategory();
        }
        public DataTable GetCourtSubCategory(string CatID)
        {

            return AppDAL.GetCourtSubCategory(CatID);
        }
        public DataTable GetCourtStage()
        {

            return AppDAL.GetCourtStage();
        }
        public DataTable GetCourtRequisitionNo(string ProjectID)
        {

            return AppDAL.GetCourtRequisitionNo(ProjectID);
        }
        public DataTable GetSuveyNoLegal(string ProjectID, string ReqID, string LandType)
        {

            return AppDAL.GetSuveyNoLegal(ProjectID, ReqID, LandType);
        }
        public DataTable GetBenDetailsLegal(string ProjectID, string ReqID, string LandType, string SurveyNo)
        {

            return AppDAL.GetBenDetailsLegal(ProjectID, ReqID, LandType, SurveyNo);
        }

        public DataTable SaveLegalCaseDetails(Appendix1Dal appendix1)
        {
            //AppendixDAL adl = new AppendixDAL(); 
            return AppDAL.SaveLegalCaseDetails(appendix1);
        }
        public DataSet GetLegalCaseDetails(string UserID)
        {

            return AppDAL.GetLegalCaseDetails(UserID);
        }
        public DataSet GetLegalCaseDetailsLAO(string ProjectID, string ReqID)
        {

            return AppDAL.GetLegalCaseDetailsLAO(ProjectID, ReqID);
        }
        public DataTable GetLegalCaseDetailsChild(string UserID, string RSR_SurveyNo)
        {

            return AppDAL.GetLegalCaseDetailsChild(UserID, RSR_SurveyNo);
        }
        public DataTable GetLegalCaseDetailsChildLAO(string ProjectID, string ReqNo, string RSR_SurveyNo)
        {

            return AppDAL.GetLegalCaseDetailsChildLAO(ProjectID, ReqNo, RSR_SurveyNo);
        }

        #endregion

        #region "Profarma"
        public DataTable GetProjectsAwardFormIXLandAquasition(string UserID, string DistID)
        {

            return AppDAL.GetProjectsAwardFormIXLandAquasition(UserID, DistID);
        }

        public DataTable GetRequisitionNoAwardFormIXLandAquasition(string ProjectID, string UserID, string DistID)
        {

            return AppDAL.GetRequisitionNoAwardFormIXLandAquasition(ProjectID, UserID, DistID);
        }
        public DataTable GetPNIDAwardFormIXLandAquasition(string UserID, string ProjectID, string DistID)
        {

            return AppDAL.GetPNIDAwardFormIXLandAquasition(UserID, ProjectID, DistID);
        }
        public DataTable GetDDFormIXLandAquasition(string DistID, string ProjectID, string Req_ID, string PNID)
        {

            return AppDAL.GetDDFormIXLandAquasition(DistID, ProjectID, Req_ID, PNID);
        }

        public DataSet GetAwardNoLandAquasition(string did, string ProjectID, string RequisitionNo, string PIN, string DDID, string Type)
        {

            return AppDAL.GetAwardNoLandAquasition(did, ProjectID, RequisitionNo, PIN, DDID, Type);
        }

        public DataSet GetSurveyNoLandAquasition(string did, string ProjectID, string RequisitionNo, string PIN, string DDID, string ANo,string agtype)
        {

            return AppDAL.GetSurveyNoLandAquasition(did, ProjectID, RequisitionNo, PIN, DDID, ANo, agtype);
        }
        #endregion


        #region PN New FLOW

        public DataSet GetPNCOLNew(string appid)
        {
            return AppDAL.GetPNCOLNew(appid);
        }
        public DataSet GetPNCOLNewByPN(string pnid)
        {
            return AppDAL.GetPNCOLNewByPN(pnid);
        }
        public bool UpdateCOLApproverejectPNstatus(string status, string regid, string remarks, string updateby, string fstatus, string filepath, string PNID,string COLtoLAO_PN_Final_Path)
        {

            return AppDAL.UpdateCOLApproverejectstatus(status, regid, remarks, updateby, fstatus, filepath, PNID, COLtoLAO_PN_Final_Path);
        }

        public DataSet GetPNJCNew(string appid)
        {
            return AppDAL.GetPNJCNew(appid);
        }
        public DataSet GetPNJCNewByPN(string pnid)
        {
            return AppDAL.GetPNJCNewByPN(pnid);
        }
        public bool UpdateJCApproverejectPNstatus(string status, string regid, string remarks, string updateby, string fstatus, string filepath, string PNID)
        {

            return AppDAL.UpdateJCApproverejectstatus(status, regid, remarks, updateby, fstatus, filepath, PNID);
        }


        public DataSet GetPNDRONew(string appid)
        {
            return AppDAL.GetPNDRONew(appid);
        }
        public DataSet GetPNDRONewByPN(string pnid)
        {
            return AppDAL.GetPNDRONewByPN(pnid);
        }
        public bool UpdateDROApproverejectPNstatus(string status, string regid, string remarks, string updateby, string fstatus, string filepath, string PNID)
        {

            return AppDAL.UpdateDROApproverejectstatus(status, regid, remarks, updateby, fstatus, filepath, PNID);
        }

        public DataSet GetPNAONew(string appid)
        {
            return AppDAL.GetPNAONew(appid);
        }
        public DataSet GetPNAONewByPN(string pnid)
        {
            return AppDAL.GetPNAONewByPN(pnid);
        }
        public bool UpdateAOApproverejectPNstatus(string status, string regid, string remarks, string updateby, string fstatus, string filepath, string PNID)
        {

            return AppDAL.UpdateAOApproverejectstatus(status, regid, remarks, updateby, fstatus, filepath, PNID);
        }

        public DataSet GetPNSANew(string appid)
        {
            return AppDAL.GetPNSANew(appid);
        }
        public DataSet GetPNSANewByPN(string pnid)
        {
            return AppDAL.GetPNSANewByPN(pnid);
        }
        public bool UpdateSAApproverejectPNstatus(string status, string regid, string remarks, string updateby, string fstatus, string filepath, string PNID)
        {

            return AppDAL.UpdateSAApproverejectstatus(status, regid, remarks, updateby, fstatus, filepath, PNID);
        }
        #endregion

        #region DD New Flow
        public DataSet GetDDCOLNew(string appid,string PNID)
        {
            return AppDAL.GetDDCOLNew(appid, PNID);
        }
        //public DataSet GetSchemeRR(string Pid, string appid, string PNID)
        //{
        //    return AppDAL.GetSchemeRR(Pid,appid, PNID);
        //}
        public DataSet GetCOLNewByDD(string ddid)
        {
            return AppDAL.GetCOLNewByDD(ddid);
        }
        public bool UpdateCOLApproverejectDDstatus(string status, string regid, string remarks, string updateby, string fstatus, string filepath, string DDID)
        {

            return AppDAL.UpdateCOLApproverejectDDstatus(status, regid, remarks, updateby, fstatus, filepath, DDID);
        }

        public DataSet GetDDJCNew(string appid,string PNID)
        {
            return AppDAL.GetDDJCNew(appid, PNID);
        }
        public DataSet GetJCNewByDD(string pnid)
        {
            return AppDAL.GetJCNewByDD(pnid);
        }
        public bool UpdateJCApproverejectDDstatus(string status, string regid, string remarks, string updateby, string fstatus, string filepath, string DDID)
        {

            return AppDAL.UpdateJCApproverejectDDstatus(status, regid, remarks, updateby, fstatus, filepath, DDID);
        }


        public DataSet GetDDDRONew(string appid,string PNID)
        {
            return AppDAL.GetDDDRONew(appid, PNID);
        }
        public DataSet GetDRONewByDRO(string ddid)
        {
            return AppDAL.GetDDDRONewByPN(ddid);
        }
        public bool UpdateDROApproverejectDDstatus(string status, string regid, string remarks, string updateby, string fstatus, string filepath, string DDID)
        {

            return AppDAL.UpdateDROApproverejectDDstatus(status, regid, remarks, updateby, fstatus, filepath, DDID);
        }

        public DataSet GetDDAONew(string appid,string PNID)
        {
            return AppDAL.GetDDAONew(appid, PNID);
        }
        public DataSet GetAONewByDD(string pnid)
        {
            return AppDAL.GetDDAONewByPN(pnid);
        }
        public bool UpdateAOApproverejectDDstatus(string status, string regid, string remarks, string updateby, string fstatus, string filepath, string DDID)
        {

            return AppDAL.UpdateAOApproverejectDDstatus(status, regid, remarks, updateby, fstatus, filepath, DDID);
        }

        public DataSet GetDDSANew(string appid,string PNID)
        {
            return AppDAL.GetDDSANew(appid,PNID);
        }
        public DataSet GetSANewByDD(string DDid)
        {
            return AppDAL.GetDDSANewByPN(DDid);
        }
        public bool UpdateSAApproverejectDDstatus(string status, string regid, string remarks, string updateby, string fstatus, string filepath, string DDID)
        {

            return AppDAL.UpdateSAApproverejectDDstatus(status, regid, remarks, updateby, fstatus, filepath, DDID);
        }

        #endregion
    }
}
