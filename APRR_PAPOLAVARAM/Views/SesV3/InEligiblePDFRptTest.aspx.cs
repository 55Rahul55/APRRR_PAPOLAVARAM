using BAL;
using DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace APRR_PAPOLAVARAM.Views.SesV3
{
    public partial class InEligiblePDFRptTest : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        [WebMethod]
        public static List<InEligiblePDFRptModel> GetInEligiblePDFRpt()
        {
            List<InEligiblePDFRptModel> lst = new List<InEligiblePDFRptModel>();
            try
            {
                MenuBAL obj = new MenuBAL();
                DataTable dt = new DataTable();
                dt = obj.GetInEligiblePDFRptData("RRO-1520");
                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        InEligiblePDFRptModel lstparams = new InEligiblePDFRptModel();                        
                        lstparams.SNo = row["SNo"].ToString();
                        lstparams.HABITATION_NAME = row["HABITATION_NAME"].ToString();
                        lstparams.PDFID = row["PDFID"].ToString();                        
                        lstparams.HOUSEHOLD_ID = row["HOUSEHOLD_ID"].ToString();
                        lstparams.NAME = row["NAME"].ToString();
                        lstparams.AADHAR = row["AADHAR"].ToString();
                        lstparams.RATION_CARD = row["RATION_CARD"].ToString();
                        lstparams.DATEOFBIRTH = row["DATEOFBIRTH"].ToString();
                        lstparams.GENDER = row["GENDER"].ToString();
                        lstparams.ClusterID = row["ClusterID"].ToString();
                        lstparams.PS_Remarks = row["PS_Remarks"].ToString();
                        lstparams.MRO_Remarks = row["MRO_Remarks"].ToString();
                        lst.Add(lstparams);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lst;
        }
    }
}