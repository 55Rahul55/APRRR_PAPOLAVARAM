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

namespace APRR_PAPOLAVARAM.Views.SeS
{
    public partial class Test : System.Web.UI.Page
    {
        UsersBAL objbal = new UsersBAL();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
                string userid = ""; string Did = ""; string Mid = "";
                if (portalUser != null)
                {
                    userid = portalUser.UserID.ToString();
                    hnduserId.Value = userid;
                    Did = portalUser.District_ID.ToString();
                    hdnDist.Value = Did;
                    Mid = portalUser.Mandal_ID.ToString();
                    hdnMandal.Value = Mid;
                    BindVillages(Did, Mid);
                    DivTest.Visible = false;
                }
            }
        }
        public void BindVillages(string Did, string Mid)
        {
            try
            {
                DataTable dtDist = new DataTable();
                dtDist = objbal.Get_HhsConformation_Villages(Did, Mid);
                if (dtDist.Rows.Count > 0)
                {
                    ddlVillages.DataSource = dtDist;
                    ddlVillages.DataTextField = "VillageName"; //VillageID	VillageName
                    ddlVillages.DataValueField = "VillageID";
                    ddlVillages.DataBind();
                }
                ddlVillages.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "00"));
            }
            catch
            {

            }
        }

        [WebMethod]
        public static List<TestParams> GetTestDetails(string userid, string Distid, string Mandalid, string Villageid)
        {
            List<TestParams> lst = new List<TestParams>();
            try
            {
                UsersBAL obj = new UsersBAL();
               // UsersBAL objbal = new UsersBAL();
                DataTable dtreport = obj.Get_HhsApprovedBen(userid, Distid, Mandalid, Villageid);
                if (dtreport.Rows.Count > 0)
                {
                    foreach (DataRow row in dtreport.Rows)
                    {
                        TestParams lstProfiles = new TestParams();
                        lstProfiles.MemberID = row["MemberID"].ToString();
                        lstProfiles.HHID = row["HHID"].ToString();
                        lstProfiles.CitizenName = row["CITIZEN_NAME"].ToString();
                        lstProfiles.DOB = row["DOB_DT"].ToString();
                        lstProfiles.Unumber = row["UID_NUM"].ToString();
                        lstProfiles.MroDate = row["MRO_Conformed_Date"].ToString();
                        lstProfiles.Mroremarks = row["MRO_Remarks"].ToString();
                        lst.Add(lstProfiles);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lst;
        }
        protected void ddlVillages_SelectedIndexChanged(object sender, EventArgs e)
        {
            UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
            GetTestDetails(hnduserId.Value, hdnDist.Value, hdnMandal.Value, ddlVillages.SelectedValue.Trim());
            DivTest.Visible = true;
        }
    }
}