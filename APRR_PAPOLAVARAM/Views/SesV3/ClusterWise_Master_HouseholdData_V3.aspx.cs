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
    public partial class ClusterWise_Master_HouseholdData_V3 : System.Web.UI.Page
    {
        
       
        UsersBAL objbal = new UsersBAL();
        protected void Page_Load(object sender, EventArgs e)
        {
            UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
            string VillageId = ""; 
            string DistrictId = "";
            string MandalId = "";
            if (portalUser != null)
            {

                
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

        #region Data Binding Methods
        //Bind sachivalayams dropdown
        public void BindSachivalayams(string DistrictId, string MandalId, string VillageId)
        {
            try
            {
                //DataTable dtSachivalayam = new DataTable();
                //dtSachivalayam = objbal.Get_Sachivalayams(DistrictId, MandalId, VillageId);
                //if (dtSachivalayam.Rows.Count > 0)
                //{
                //    Sachivalayamddl.DataSource = dtSachivalayam;
                //    Sachivalayamddl.DataTextField = "SACHIVALAYAM_NAME"; //SachivalayamID SachivalayamName
                //    Sachivalayamddl.DataValueField = "SACHIVALAYAM_CODE";
                //    Sachivalayamddl.DataBind();
                //}
                Sachivalayamddl.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "00"));
                Sachivalayamddl.Items.Insert(1, new System.Web.UI.WebControls.ListItem(VillageId, VillageId));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        //Get clusters
        public void Get_ClusterWise_Master_HouseholdData_Details(string DistrictId, string MandalId, string VillageId, string SachiValayamId, string ClusterId)
        {
            try
            {
                UsersBAL objbal = new UsersBAL();
                DataTable dt = objbal.Get_ClusterWise_Master_HouseholdData_Details(DistrictId, MandalId, VillageId, SachiValayamId, ClusterId);
                Polavaramexistingmasterdatagrid.DataSource = dt;
                Polavaramexistingmasterdatagrid.DataBind();

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

      
        //protected void Polavaramexistingmasterdatagrid_PreRender(object sender, EventArgs e)
        //{
        //    if (Polavaramexistingmasterdatagrid.Rows.Count > 0)
        //    {
        //        Polavaramexistingmasterdatagrid.UseAccessibleHeader = true;
        //        Polavaramexistingmasterdatagrid.HeaderRow.TableSection = TableRowSection.TableHeader;
        //        //Polavaramexistingmasterdatagrid.FooterRow.TableSection = TableRowSection.TableFooter;

        //    }
        //}
      
              
       
        protected void getbtn_Click(object sender, EventArgs e)
        {
            Get_ClusterWise_Master_HouseholdData_Details(hdnDist.Value, hdnMandal.Value, hdnVillage.Value, Sachivalayamddl.SelectedValue, Clusterddl.SelectedValue);
        }
        protected void Sachivalayamddl_SelectedIndexChanged(object sender, EventArgs e)
        {
            string sachivalayamid = Sachivalayamddl.SelectedValue;
            DataTable dtclusters = objbal.get_Clusternames(sachivalayamid, hdnDist.Value, hdnMandal.Value, hdnVillage.Value);
            if (dtclusters.Rows.Count > 0)
            {
                Clusterddl.DataSource = dtclusters;
                Clusterddl.DataTextField = "CLUSTER_NAME"; //SachivalayamID SachivalayamName
                Clusterddl.DataValueField = "CLUSTER_ID";
                Clusterddl.DataBind();
            }
            Clusterddl.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "00"));
        }
      

    }
}