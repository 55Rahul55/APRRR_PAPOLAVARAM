using System;
using DAL;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using BAL;

namespace APRR_PAPOLAVARAM.Views.SesV3
{
    public partial class PSWiseStatusReport_V3 : System.Web.UI.Page
    {

        #region Global Variables
        string UserId = ""; string VillageId = ""; string DistrictId = ""; string MandalId = "";
        UsersBAL objbal = new UsersBAL();
        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];

            if (portalUser != null)
            {

                UserId = portalUser.UserID.ToString();
                DistrictId = portalUser.District_ID.ToString();
                hdnDist.Value = DistrictId;
                MandalId = portalUser.Mandal_ID.ToString();
                hdnMandal.Value = MandalId;
                VillageId = portalUser.Secreteriat_ID.ToString();
                hdnVillage.Value = VillageId;


            }
            if (!IsPostBack)
            {
                BindSachivalayams(DistrictId, MandalId, VillageId);

            }

        }

        public void BindSachivalayams(string DistrictId, string MandalId, string VillageId)
        {
            try
            {
                //DataTable dtSachivalayam = new DataTable();
                //dtSachivalayam = objbal.Get_Sachivalayams(DistrictId, MandalId, VillageId);
                //if (dtSachivalayam.Rows.Count > 0)
                //{
                //    sachivalayamddl.DataSource = dtSachivalayam;
                //    sachivalayamddl.DataTextField = "SACHIVALAYAM_NAME"; //SachivalayamID SachivalayamName
                //    sachivalayamddl.DataValueField = "SACHIVALAYAM_CODE";
                //    sachivalayamddl.DataBind();
                //}
                // COmmented the above code and binding statically for the new flow of village under PYS login -- Uday
                sachivalayamddl.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "00"));
                sachivalayamddl.Items.Insert(1, new System.Web.UI.WebControls.ListItem(VillageId, VillageId));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void Get_SESSurvey_PendingDetails(string UserId, string DistrictId, string MandalId, string VillageId, string SachiValayamid, string Clusterid)
        {
            try
            {
                UsersBAL objbal = new UsersBAL();
                DataTable dt = objbal.Get_SESSurvey_PendingDetails(UserId, DistrictId, MandalId, VillageId, SachiValayamid, Clusterid);
                sespendinggrid.DataSource = dt;
                sespendinggrid.DataBind();

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void sespendinggrid_PreRender(object sender, EventArgs e)
        {
            if (sespendinggrid.Rows.Count > 0)
            {
                sespendinggrid.UseAccessibleHeader = true;
                sespendinggrid.HeaderRow.TableSection = TableRowSection.TableHeader;
                // sespendinggrid.FooterRow.TableSection = TableRowSection.TableFooter;

            }
        }

        protected void getbtn_Click(object sender, EventArgs e)
        {
            Get_SESSurvey_PendingDetails(UserId, hdnDist.Value, hdnMandal.Value, hdnVillage.Value, sachivalayamddl.SelectedItem.Value, clusterddl.SelectedItem.Value);
        }

        protected void sachivalayamddl_SelectedIndexChanged(object sender, EventArgs e)
        {
            string sachivalayamid = sachivalayamddl.SelectedValue;
            DataTable dtclusters = objbal.get_Clusternames(sachivalayamid, DistrictId, MandalId, VillageId);
            if (dtclusters.Rows.Count > 0)
            {
                clusterddl.DataSource = dtclusters;
                clusterddl.DataTextField = "CLUSTER_NAME"; //SachivalayamID SachivalayamName
                clusterddl.DataValueField = "CLUSTER_ID";
                clusterddl.DataBind();
            }
            clusterddl.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "00"));
        }

    }
}