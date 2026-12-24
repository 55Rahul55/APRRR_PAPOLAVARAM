using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BAL;
using System.Data;
using System.Web.Services;
using DAL;

namespace APRR_PAPOLAVARAM.Views.SesV3
{
    public partial class DashBoard_Report : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        /// <summary>
        /// Gets the habitation Report from and db 
        /// sends the data as list
        /// </summary>
        /// <returns></returns>
        [WebMethod]
        public static List<HabitaionReport> GetHabitationWiseReport()
        {
            List<HabitaionReport> lst = new List<HabitaionReport>();

            string jsonResult = "";

            try
            {
                UsersBAL objbal = new UsersBAL();
                DataTable dt = objbal.Get_Habitation_Wise_Details();

                if (dt != null && dt.Rows.Count > 0)
                {

                    foreach (DataRow row in dt.Rows)
                    {
                        HabitaionReport lstparams = new HabitaionReport();
                        //HouseHole_ID	FamilyMember_ID	DocumentId	Filepath	CreatedBy	CreatedDate	ColumnName	Is_Active
                        lstparams.HABITATION_NAME = row["HABITATION_NAME"].ToString();
                        lstparams.Total_HHSID = row["Total_HHSID"].ToString();
                        lstparams.Total_Family_Members = row["Total_Family_Members"].ToString();
                        lstparams.Ses_Survey_Completed_Members = row["Ses_Survey_Completed_Members"].ToString();
                        lstparams.All_Family_Members_Completed_HHSID_Cnt = row["All_Family_Members_Completed_HHSID_Cnt"].ToString();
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