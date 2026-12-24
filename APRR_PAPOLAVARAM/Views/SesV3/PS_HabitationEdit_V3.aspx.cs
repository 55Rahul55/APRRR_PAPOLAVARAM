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
    public partial class PS_HabitationEdit_V3 : System.Web.UI.Page
    {
       
        UsersBAL objbal = new UsersBAL();
        protected void Page_Load(object sender, EventArgs e)
        {

            UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
            string createdby = ""; string VillageId = ""; string DistrictId = ""; string MandalId = "";

            if (portalUser != null)
            {
                createdby = portalUser.UserID.ToString();
                hdnCreatedby.Value = createdby;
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
            //    DataTable dtSachivalayam = new DataTable();
            //    dtSachivalayam = objbal.Get_Sachivalayams(DistrictId, MandalId, VillageId);
            //    if (dtSachivalayam.Rows.Count > 0)
            //    {
            //        ddlsachivalayam.DataSource = dtSachivalayam;
            //        ddlsachivalayam.DataTextField = "SACHIVALAYAM_NAME"; //SachivalayamID SachivalayamName
            //        ddlsachivalayam.DataValueField = "SACHIVALAYAM_CODE";
            //        ddlsachivalayam.DataBind();
            //    }
                ddlsachivalayam.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "00"));
            ddlsachivalayam.Items.Insert(1, new System.Web.UI.WebControls.ListItem(VillageId, VillageId));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void ddlsecrater_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                string sachivalayamid = ddlsachivalayam.SelectedValue;
                DataTable dtclusters = objbal.get_Clusternames(sachivalayamid, hdnDist.Value, hdnMandal.Value, hdnVillage.Value );
                if (dtclusters.Rows.Count > 0)
                {
                    ddlcluster.DataSource = dtclusters;
                    ddlcluster.DataTextField = "CLUSTER_NAME";
                    ddlcluster.DataValueField = "CLUSTER_ID";
                    ddlcluster.DataBind();
                }
                ddlcluster.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "00"));

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void btnadd_Click(object sender, EventArgs e)
        {
            try
            {

                UsersBAL balobj = new UsersBAL();
                Pshabitation objsave = new Pshabitation();
                string Sachivalayam = ddlsachivalayam.SelectedItem.Value;
                if (Sachivalayam == "00")
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "EmptySachivalayamAlert", "Message('Error','Please Select Sachivalyam.','error');", true);
                    return;
                }

                string cluster = ddlcluster.SelectedItem.Value;
                if (cluster == "00")
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "EmptyClusterAlert", "Message('Error','Please Select Cluster.','error');", true);
                    return;
                }
                string habitation = txthabitation.Text;
                if (string.IsNullOrEmpty(habitation))
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "EmptyNameAlert", "Message('Error','Please Enter Habitation.','error');", true);
                    return;
                }

                objsave.districtid = hdnDist.Value;
                objsave.mandalid = hdnMandal.Value;
                objsave.villageid = hdnVillage.Value;
                objsave.sachivalayamid = Sachivalayam;
                objsave.habitationname = habitation;
                objsave.clusterid = cluster;
                objsave.clustername = ddlcluster.SelectedItem.Text;
                objsave.createdby = hdnCreatedby.Value;

                DataTable dtaddpshabitation = balobj.Save_Ps_HabitationEdit(objsave);
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success','Data Submitted Successfully','success');", true);
                Clear();

            }
            catch (Exception ex)
            {
                throw ex;
            }

        }



        public void Clear()
        {
            txthabitation.Text = "";
            ddlcluster.SelectedIndex = 0;
            ddlsachivalayam.SelectedIndex = 0;
        }
    }
}