using DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAL
{
    public class sesDropdownBal
    {
        sesDropdownDal obj = new sesDropdownDal();
        public DataSet GetAllTableFormats()
        {
            return obj.GetAllTableFormats();

        }


        public DataTable GetAbstractOfHabitationsSocialstatus()
        {
            return obj.GetAbstractOfHabitationsSocialstatus();

        }

        public DataTable GetPDFEligibilityReport()
        {
            return obj.GetPDFEligibilityReport();

        }

        public DataTable GetAbstractOfHabitationsSocialstatusNew(string DistrictID, string MandalID)
        {
            return obj.GetAbstractOfHabitationsSocialstatusNew(DistrictID, MandalID);

        }

        public DataTable GetRRSchemeProforma()

        {

            return obj.GetRRSchemeProforma();
        }

        public DataTable GetFamilyDetailsforEdit(string HouseholdID)
        {
            return obj.GetFamilyDetailsforEdit(HouseholdID);
        }
        public DataTable GetPDFDetails(string pdfID)
        {
            return obj.GetPDFDetails(pdfID);
        }

        public DataTable UpdatePDFRROConfirmation(string pdfID, string memberID, string remarks, string userID)
        {
            return obj.updatePDFRROdetails(pdfID, memberID, remarks, userID);
        }

        public DataTable updatePDFRROApprovedetails(sesRROApproveParams objsesRROApproveParams)
        {
            return obj.updatePDFRROApprovedetails(objsesRROApproveParams);
        }

        public DataTable GetColumnsIds()
        {
            return obj.GetColumnsIds();
        }

        public DataTable UpdateCattleCount(string RowID, string CattleID, string CattleCount, string CreatedBy, string hhsID)
        {
            return obj.UpdateCattleCount(RowID, CattleID, CattleCount, CreatedBy, hhsID);
        }

        public DataTable UpdateTreeCount(string RowID, string TreeID, string TreeCount, string CreatedBy)
        {
            return obj.UpdateTreeCount(RowID, TreeID, TreeCount, CreatedBy);
        }

        public DataTable UpdatePSConfirmation(string RowID, string HHSID, string Remarks)
        {

            return obj.UpdatePSConfirmation(RowID, HHSID, Remarks);
        }

        public DataTable UpdateAddhhsmember(AddHhhsMemberDetails objAddhhs)
        {
            return obj.UpdateAddhhsmember(objAddhhs);
        }
        public DataTable UpdateAddhhsmember_GS(AddHhhsMemberDetails objAddhhs)
        {
            return obj.UpdateAddhhsmember_GS(objAddhhs);
        }
        public DataTable ResetUserPwdByAdmin(string UserId)
        {
            return obj.ResetUserPwdByAdmin(UserId);
        }


        public DataTable updateSESdetails(string RowID, string columnID, string value, string userID, string HHSID)
        {
            return obj.updateSESdetails(RowID, columnID, value, userID, HHSID);
        }
        public DataTable GetsesDataUpdatedTrack(string RowID, string columnID, string userID, string HHSID)
        {
            return obj.GetsesDataUpdatedTrack(RowID, columnID, userID, HHSID);
        }


        #region sesBasicDetails

        public DataTable RejectBeneficiary(string HHSID, string RowID, string flag, string CreatedBy)
        {

            return obj.RejectBeneficiary(HHSID, RowID, flag, CreatedBy);

        }
        public DataTable GetOccupations()
        {
            return obj.GetOccupations();
        }
        //GetTradeorBusinessMaster
        public DataTable GetTradeorBusinessMaster()
        {
            return obj.GetTradeorBusinessMaster();
        }
        public DataTable GetTypeofDisabilityMaster()
        {
            return obj.GetTypeofDisabilityMaster();
        }
        public DataTable Getskillsknownmaster()
        {
            return obj.Getskillsknownmaster();
        }
        public DataTable GetRelations()
        {
            return obj.GetRelations();
        }
        public DataTable GetRelationsdetailsedit()
        {
            return obj.GetRelationsdetailsedit();
        }

        public int Insert_FamilyMembers_SES(DataTable param, string createdBy)
        {
            return obj.Insert_FamilyRelation_Ses(param, createdBy);
        }

        public DataTable GetHabitations()
        {
            return obj.GetHabitations();
        }
        public DataTable Get_SES_GSWSAPI_Habitations()
        {
            return obj.Get_SES_GSWSAPI_Habitations();
        }
        public DataTable GetCluster(string HID)
        {
            return obj.GetCluster(HID);
        }
        public DataTable GetEducationQualifications()
        {
            return obj.GetEducationQualifications();
        }

        public DataTable GetCaste()
        {
            return obj.GetCaste();
        }
        public DataTable GetSubcastes(string castId)
        {
            return obj.GetSubcastes(castId);
        }

        public DataTable GetFamilyMember(string HHSID)
        {
            return obj.GetFamilyMember(HHSID);
        }

        public DataTable GetBanks()
        {
            return obj.GetBanks();
        }
        public DataTable GetFamilyDetails(string RowId)
        {
            return obj.Get_Familydetails(RowId);
        }
        public DataTable GetSesSurveyUnavailableData(string RowId)
        {
            return obj.GetSesSurveyUnavailableData(RowId);
        }
        public DataTable Get_Petition_Familydetails(string RowId)
        {
            return obj.Get_Petition_Familydetails(RowId);
        }
        #endregion

        #region HouselevelDetails
        //GetOptionTypes
        public DataTable GetOptionTypes()
        {
            return obj.GetOptionTypes();
        }
        public DataTable GetEntitlement_Master()
        {
            return obj.GetEntitlement_Master();
        }
        public DataTable GetAnnuityTypeMaster()
        {
            return obj.GetAnnuityTypeMaster();
        }
        public DataTable getPdfids(string HHSID)
        {
            return obj.getPdfids(HHSID);
        }

        public DataTable GetCattleDetails(string rowid, string HHSID)
        {
            return obj.GetCattleDetails(rowid, HHSID);
        }

        public DataTable GetTreesDetails(string rowid)
        {
            return obj.GetTreesDetails(rowid);
        }


        public DataTable GetHouseconstructionType()
        {
            return obj.GetHouseconstructionType();
        }
        #endregion

        public DataTable Get_Headofthefamily(string pdfid, string HHSID)
        {
            return obj.Get_Headofthefamily(pdfid, HHSID);
        }

        #region SesAdminData

        public DataSet Get_DynamicSesData(string percentagevalue)
        {
            return obj.Get_DynamicSesData(percentagevalue);
        }
        public DataTable Get_RRComponent()
        {
            return obj.Get_RRComponent();
        }
        public int Insert_RRComponent(RRTable3_Params param)
        {
            return obj.Insert_RRComponent(param);
        }
        public DataTable Insert_ColonyDetails(ColonyParams cparam)
        {
            return obj.Insert_ColonyDetails(cparam);
        }
        public int Insert_Remarks(Remarks_Params rparam)
        {
            return obj.Insert_Remarks(rparam);
        }
        public DataTable Get_Remarks()
        {
            return obj.Get_Remarks();
        }

        public DataTable InsertCostEstimates(costparams objparams)
        {
            return obj.InsertCostEstimatesT3T4(objparams);
        }
        public DataTable Get_Amenities(string ColonyId)
        {
            return obj.Get_Amenities(ColonyId);
        }
        public DataTable Get_Seqnum(string tablename)
        {
            return obj.Get_Seqnum(tablename);
        }
        public DataTable Get_ColonyDetails(string CreatedBy)
        {
            return obj.Get_ColonyDetails(CreatedBy);
        }
       
        public DataTable Get_Colonies()
        {
            return obj.Get_Colonies();
        }
        public DataTable Get_ColonyAmenities(string ColnyId)
        {
            return obj.Get_ColonyAminities(ColnyId);
        }

        public DataTable Delete_ColonyDetails(string ColonyID, string UserID)
        {
            return obj.Delete_ColonyDetails(ColonyID, UserID);
        }
        public int Delete_ColonyAminities(string ColonyID)
        {
            return obj.Delete_ColonyAminities(ColonyID);
        }
        public DataTable Get_HHSWiseData(string Houseid, string HabitationID = "")
        {
            return obj.Get_HHSWiseData(Houseid, HabitationID);
        }
        public DataTable Get_PDFfamilies(string HouseId, string Flag)
        {
            return obj.Get_PDFfamilies(HouseId, Flag);
        }
        public DataTable Get_PDFDDData(string HouseId)
        {
            return obj.Get_PDFDDData(HouseId);
        }
        public DataTable Get_PDFWisefamilydetails(string PDFID)
        {
            return obj.Get_PDFWisefamilydetails(PDFID);
        }
        public DataTable Get_ClusterNames(string hhsid)
        {
            return obj.Get_ClusterNames(hhsid);
        }

        public DataTable Get_HHS_FamilyWise(string HouseId, string RowID)
        {
            return obj.Get_HHS_FamilyWise(HouseId, RowID);
        }

        public DataTable Update_RRO_PDF_Family_Status(string HHSID, string PDFID, string Flag, string Remarks, string Createdby)
        {
            return obj.Update_RRO_PDF_Family_Status(HHSID, PDFID, Flag, Remarks, Createdby);
        }
        public DataTable Update_MRO_PDF_Family_Status(string HHSID, string PDFID, string Flag, string Remarks, string familymemberid, string CreatedBy)
        {
            return obj.Update_MRO_PDF_Family_Status(HHSID, PDFID, Flag, Remarks, familymemberid, CreatedBy);
        }
        public DataTable Update_MRO_PDF_Family_Relations(string HHSID, string PDFID, string RowID, string RelationID)
        {
            return obj.Update_MRO_PDF_Family_Relations(HHSID, PDFID, RowID, RelationID);
        }
        public DataTable InsertDetails(Saveparams objparams, string filepath = "", string remarks = "")
        {
            return obj.InsertDetails(objparams, filepath, remarks);
        }

        public DataTable Get_SesPdfdetails(string HSSID)
        {
            return obj.Get_SesPdfdetails(HSSID);
        }
        #endregion

        public DataTable SesSurveyDetails_Insert(SesSurveyDetails_Params param)
        {
            return obj.SesSurveyDetails_Insert(param);
        }

        public DataTable FamilyDetails_Insert(DataTable dtfamily, string createdby)
        {
            return obj.FamilyDetails_Insert(dtfamily, createdby);
        }

        public DataTable Get_DistrictMaster()
        {
            return obj.Get_DistrictMaster();
        }
        //Get_Award_districts

        public DataTable Get_Award_districts()
        {
            return obj.Get_Award_districts();
        }
        public DataTable Get_DistrictMaster_PA()
        {
            return obj.Get_DistrictMaster_PA();
        }
        public DataTable Get_MandalMaster(string DistrictID)
        {
            return obj.Get_MandalMaster(DistrictID);
        }
        //Get_Award_Mandals
        public DataTable Get_Award_Mandals(string DistrictID)
        {
            return obj.Get_Award_Mandals(DistrictID);
        }
        public DataTable Get_MandalMaster_PA(int DistrictID)
        {
            return obj.Get_MandalMaster_PA(DistrictID);
        }

        public DataTable Get_DistrictAnnx1()
        {
            return obj.Get_DistrictAnnx1();
        }
        public DataTable Get_MandalAnnx1(string DistrictID)
        {
            return obj.Get_MandalAnnx1(DistrictID);
        }


        public DataTable Get_Get_HabitatsDetails(string DistrictID, string MandalID)
        {
            return obj.Get_Get_HabitatsDetails(DistrictID, MandalID);
        }
        public DataTable Get_VillageMaster(string DistrictID, string MandalID)
        {
            return obj.Get_VillageMaster(DistrictID, MandalID);
        }

        //Get_Award_Villages

        public DataTable Get_Award_Villages(string DistrictID, string MandalID)
        {
            return obj.Get_Award_Villages(DistrictID, MandalID);
        }


        public DataTable Get_HabitationMaster(string DistrictID, string MandalID)
        {
            return obj.Get_HabitationMaster(DistrictID, MandalID);
        }
        public DataTable Get_HabitationMasterBrowndata(string DistrictID, string MandalID,string ProjectID)
        {
            return obj.Get_HabitationMasterBrowndata(DistrictID, MandalID, ProjectID);
        }
        //Get_PROJECT

        public DataTable Get_PROJECT(string DistrictID, string MandalID)
        {
            return obj.Get_PROJECTDETAILS(DistrictID, MandalID);
        }
        public DataTable Get_Habitation(string DistrictID, string MandalID)
        {
            return obj.Get_Habitation(DistrictID, MandalID);
        }
        public DataTable Get_LandRequirementForRR_table4()
        {
            return obj.Get_LandRequirementForRR_table4();
        }
        public DataTable Insert_Land_requirement(string District, string Mandal, string Habitation, string Housing, string RBSA, string Land, string createdby)
        {
            return obj.Insert_Land_requirement(District, Mandal, Habitation, Housing, RBSA, Land, createdby);
        }

        public int Insert_OldAminities(ParamsOLD objparams)
        {
            return obj.Insert_OldAminities(objparams);
        }

        public int Get_HHS_TimeSpend_Details(string userID, string hhsID)
        {
            return obj.Get_HHS_TimeSpend_Details(userID, hhsID);
        }
        public DataTable GetsesfamilydetailsforHash(string HHSID)
        {
            return obj.GetsesfamilydetailsforHash(HHSID);
        }

        public DataTable Insert_Hashdata_OnSign(string projectID, string HHSID, string FamilyMemberID, string NameofFamilyMember, string FatherName, string DateofBirth,
                                           string Gender, string Is_Married, string Aadhaar, string caste, string IsResiding_in_samedoorNo, string sincewhen,
                                           string iscattleshedavailable, string Hashcode, string createdby)
        {
            return obj.Insert_Hashdata_OnSign(projectID, HHSID, FamilyMemberID, NameofFamilyMember, FatherName, DateofBirth,
                                                Gender, Is_Married, Aadhaar, caste, IsResiding_in_samedoorNo, sincewhen,
                                                iscattleshedavailable, Hashcode, createdby);
        }

        public DataTable Insert_Hashdata_OnSign_new(string projectID, string aadhaar, string tokenid, string Digitaltokenkeyid, string siginingtext, string hashcode, string createdby)
        {
            return obj.Insert_Hashdata_OnSign_new(projectID, aadhaar, tokenid, Digitaltokenkeyid, siginingtext, hashcode, createdby);
        }
        public DataTable Insert_LandRequirementforRR_Table6(string DID, string MID, string HID, decimal ConstructionOfHousing, decimal Taxes_and_Provisions, string Remarks,String CreatedBy)
        {
            return obj.Insert_LandRequirementforRR_Table6(DID, MID, HID, ConstructionOfHousing, Taxes_and_Provisions, Remarks,CreatedBy);
        }
        public DataTable Delete_LandRequirementforRR_Table6()
        {
            return obj.Delete_LandRequirementforRR_Table6();
        }

        public DataTable Insertlayoutmap(string cname, string distid, string mandalid, string habtid, string filepath, string userid)
        {
            return obj.Insertlayoutmap(cname, distid, mandalid, habtid, filepath, userid);
        }

        public DataTable InsertData(AadharDetailsModel objData)
        {
            return obj.InsertData(objData);
        }
        public DataTable InsertDataSubtables(string hid)
        {
            return obj.InsertDataSubtables(hid);
        }
        public DataTable Get_HHSWiseData_SES(string HHSID)
        {
            return obj.Get_HHSWiseData_SES(HHSID);
        }
    }
}
