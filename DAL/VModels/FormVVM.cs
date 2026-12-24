using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.VModels
{
    public class FormVVM
    {
        public string ProjectID { get; set; }
        public DateTime? DateOfConsent { get; set; }
        public string NoOfOwners { get; set; }
        public string AadhaarNo { get; set; }
        public string LandOwnerName { get; set; }
        public string MobileNO { get; set; }
        public string SpouseName { get; set; }
        public string NameOfFather_Mother { get; set; }
        public string District { get; set; }
        public string Mandal { get; set; }
        public string Panchayat { get; set; }
        public string Village { get; set; }

        public string DoorNo { get; set; }
        public string PinCode { get; set; }
        public string AgreeOfAcquisition { get; set; }
        public string CreatedBy { get; set; }
        public string SystemIP { get; set; }
        public string FilePath { get; set; }
        public List<FamilyDetails> FamilyDetails { get; set; }
        public DataTable Form_V_FamilyDetails_Type { get; set; }
        public List<AgricultureLand> AgricultureDetails { get; set; }
        public DataTable Form_V_AgricultureLandDetails_Type { get; set; }
        public List<NonAgricultureLand> NonAgricultureDetails { get; set; }
        public DataTable Form_V_Non_AgricultureLandDetails_Type { get; set; }
    }
    public class FamilyDetails
    {
        //public string ProjectID { get; set; }
        public string Name { get; set; }
        public string Gender { get; set; }
        public string Relation { get; set; }
        public DateTime? DateOfBirth { get; set; }
        //public string ParentIDK { get; set; }
        //public string CreatedBy { get; set; }
        //public string ProjectID { get; set; }

    }
    public class AgricultureLand
    {
        public string SurveyNo { get; set; }
        public string ExtentLandOwnedINAcres { get; set; }
        public string ExtentUnderAcquisitionINAcres { get; set; }
        public string B_PattaRegistrationDocumentNo { get; set; }
        public string DisputedLandsIfAny { get; set; }
        public string DisputeType { get; set; }
        public string DisputeRemarks { get; set; }
    }
    public class NonAgricultureLand
    {
        public string SurveyNo { get; set; }
        public string ExtentLandOwnedINSqYards { get; set; }
        public string ExtentUnderAcquisitionINSqYards { get; set; }
        public string B_PattaRegistrationDocumentNo { get; set; }
        public string DisputedLandsIfAny { get; set; }
        public string DisputeType { get; set; }
        public string DisputeRemarks { get; set; }

    }
}