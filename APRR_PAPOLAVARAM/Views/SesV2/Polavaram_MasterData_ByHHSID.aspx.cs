using BAL;
using DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace APRR_PAPOLAVARAM.Views.SesV2
{
    public partial class Polavaram_MasterData_ByHHSID : System.Web.UI.Page
    {
        string UserId = ""; string VillageId = ""; string DistrictId = ""; string MandalId = "";
        protected void Page_Load(object sender, EventArgs e)
        {
            UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];

            if (portalUser != null)
            {
                UserId = portalUser.UserID.ToString();
                DistrictId = portalUser.District_ID.ToString();
                MandalId = portalUser.Mandal_ID.ToString();
                VillageId = portalUser.Secreteriat_ID.ToString();
            }
            if (!IsPostBack)
            {
                BindSachivalayams(/*DistrictId, MandalId, VillageId*/);

            }
        }
        UsersBAL objbal = new UsersBAL();
        protected void btnget_Click(object sender, EventArgs e)
        {
            get_polavarammasterdata_HHSID(txthhsid.Text);
        }
        public void get_polavarammasterdata_HHSID(string hhsid)
        {
            try
            {
                UsersBAL objbal = new UsersBAL();
                DataTable dt = objbal.get_polavarammasterdata_HHSID(hhsid);
                polavaramdatagrid.DataSource = dt;
                polavaramdatagrid.DataBind();
                if (dt != null)
                {
                    //bool ses_surveystatus = dt.AsEnumerable().
                    //    Any(row => row.Field<string>("Is_Ses_Survey_Completed") == "");
                    //if (ses_surveystatus)
                    //{
                    //    btnstatus.Visible = true;

                    //}
                    btnstatus.Visible = true;
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        protected void polavaramdatagrid_PreRender(object sender, EventArgs e)
        {
            if (polavaramdatagrid.Rows.Count > 0)
            {
                polavaramdatagrid.UseAccessibleHeader = true;
                polavaramdatagrid.HeaderRow.TableSection = TableRowSection.TableHeader;
                // sespendinggrid.FooterRow.TableSection = TableRowSection.TableFooter;

            }
        }
        public void BindSachivalayams(/*string DistrictId, string MandalId, string VillageId*/)
        {
            try
            {
                DataTable dtSachivalayam = new DataTable();
                dtSachivalayam = objbal.Get_Sachivalayamsnew(/*DistrictId, MandalId, VillageId*/);
                if (dtSachivalayam.Rows.Count > 0)
                {
                    sachivalddl.DataSource = dtSachivalayam;
                    sachivalddl.DataTextField = "SACHIVALAYAM_NAME"; //SachivalayamID SachivalayamName
                    sachivalddl.DataValueField = "SACHIVALAYAM_CODE";
                    sachivalddl.DataBind();
                }

                sachivalddl.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "00"));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void sachivalddl_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                string sachivalayamid = sachivalddl.SelectedValue;
                DataTable dtclusters = objbal.get_Clusternamesnew(sachivalayamid/*, DistrictId, MandalId, VillageId*/);
                if (dtclusters.Rows.Count > 0)
                {
                    clustersddl.DataSource = dtclusters;
                    clustersddl.DataTextField = "CLUSTER_NAME";
                    clustersddl.DataValueField = "CLUSTER_ID";
                    clustersddl.DataBind();
                }
                clustersddl.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "00"));

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void btnstatus_Click(object sender, EventArgs e)
        {
            ddllist.Visible = true;
        }

        protected void btnsave_Click(object sender, EventArgs e)
        {
            try
            {
                UsersBAL balobj = new UsersBAL();
                savepolavaramdetailsbyhhsid obj_save = new savepolavaramdetailsbyhhsid();
                //obj_save.districtid = DistrictId;
                //obj_save.mandalid = MandalId;
                //obj_save.villageid = VillageId;
                obj_save.sachivalayamcode = sachivalddl.SelectedItem.Value.Trim();
                obj_save.clusterid = clustersddl.SelectedItem.Value.Trim();
                obj_save.clustername = clustersddl.SelectedItem.Text.Trim();
                obj_save.hhsid = txthhsid.Text;
                DataTable dtaddmenuoptions = balobj.Save_HHS_Polavaram(obj_save);
                string values = "sachivalayam " + obj_save.sachivalayamcode + "cluster id"
                  + obj_save.clusterid + "cluster name"
                   + obj_save.clustername + "hhsid" + obj_save.hhsid;
                string script = $"alert('Values:{values}');";
                ClientScript.RegisterStartupScript(this.GetType(), "alert", script, true);
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('success','Data Submitted Successfully','alert');", true);
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
    }
}