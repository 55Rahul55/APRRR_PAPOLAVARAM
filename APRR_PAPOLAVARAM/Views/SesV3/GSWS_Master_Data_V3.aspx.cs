using BAL;
using DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace APRR_PAPOLAVARAM.Views.SesV3
{
    public partial class GSWS_Master_Data_V3 : System.Web.UI.Page
    {
       
        UsersBAL objbal = new UsersBAL();
        protected void Page_Load(object sender, EventArgs e)
        {
            UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
            if (portalUser != null)
            {
                string VillageId = string.Empty; string DistrictId = string.Empty; ; string MandalId = string.Empty;
                //UserId = portalUser.UserID.ToString();
                DistrictId = portalUser.District_ID.ToString();
                hdnDist.Value = DistrictId;
                MandalId = portalUser.Mandal_ID.ToString();
                hdnMandal.Value = MandalId;
                VillageId = portalUser.Secreteriat_ID.ToString();
                hdnVillage.Value = VillageId;
            }
            if (!IsPostBack)
            {
                BindSachivalayams(hdnDist.Value, hdnMandal.Value, hdnVillage.Value);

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
                //    ddlSachivalayam.DataSource = dtSachivalayam;
                //    ddlSachivalayam.DataTextField = "SACHIVALAYAM_NAME"; //SachivalayamID SachivalayamName
                //    ddlSachivalayam.DataValueField = "SACHIVALAYAM_CODE";
                //    ddlSachivalayam.DataBind();
                //}
                //ddlSachivalayam.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "00"));
                ddlSachivalayam.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "00"));
                ddlSachivalayam.Items.Insert(1, new System.Web.UI.WebControls.ListItem(VillageId, VillageId));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #region DataBinding Method
        public void Get_GSWS_Master_Data(/*string DistrictId, string MandalId, string VillageId,*/ string SachiValayamId, string ClusterId)
        {
            try
            {
                UsersBAL objbal = new UsersBAL();
                DataTable dt = objbal.Get_GSWS_Master_Data(/*DistrictId, MandalId, VillageId,*/ SachiValayamId, ClusterId);
                GSWSMaterDataGrid.DataSource = dt;
                GSWSMaterDataGrid.DataBind();

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        #endregion 
        protected void GSWSMaterDataGrid_PreRender(object sender, EventArgs e)
        {
            if (GSWSMaterDataGrid.Rows.Count > 0)
            {
                GSWSMaterDataGrid.UseAccessibleHeader = true;
                GSWSMaterDataGrid.HeaderRow.TableSection = TableRowSection.TableHeader;
                GSWSMaterDataGrid.FooterRow.TableSection = TableRowSection.TableFooter;

            }

        }

        protected void getbtn_Click(object sender, EventArgs e)
        {
            Get_GSWS_Master_Data(ddlSachivalayam.SelectedValue, ddlCluster.SelectedValue);
        }

        #region Dropdownlist Method
        protected void ddlSachivalayam_SelectedIndexChanged(object sender, EventArgs e)
        {

            string sachivalayamid = ddlSachivalayam.SelectedValue;
            DataTable dtclusters = objbal.get_Clusternames(sachivalayamid, hdnDist.Value, hdnMandal.Value, hdnVillage.Value);
            if (dtclusters.Rows.Count > 0)
            {
                ddlCluster.DataSource = dtclusters;
                ddlCluster.DataTextField = "CLUSTER_NAME"; //SachivalayamID SachivalayamName
                ddlCluster.DataValueField = "CLUSTER_ID";
                ddlCluster.DataBind();
            }
            ddlCluster.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "00"));
        }
        #endregion 

    }
}
