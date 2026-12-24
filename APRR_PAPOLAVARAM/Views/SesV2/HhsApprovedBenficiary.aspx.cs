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
    public partial class HhsApprovedBenficiary : System.Web.UI.Page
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
                    BindVillages(Did,Mid);
                }
            }
        }

        public void BindAsstGrid(string UserID, string Did, string Mid, string Vid)
        {
            DataTable dt = new DataTable();
            dt = objbal.Get_HhsApprovedBen(UserID, Did, Mid, ddlVillages.SelectedValue.Trim());
            GrdHhsapprovedben.DataSource = dt;
            GrdHhsapprovedben.DataBind();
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

        protected void ddlVillages_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
                
                BindAsstGrid(hnduserId.Value, hdnDist.Value, hdnMandal.Value,ddlVillages.SelectedValue.Trim());
            }
            catch(Exception ex)
            {
                ex.Message.ToString();
            }
        }

        protected void GrdHhsapprovedben_PreRender(object sender, EventArgs e)
        {
            if (GrdHhsapprovedben.Rows.Count > 0)
            {
                GrdHhsapprovedben.UseAccessibleHeader = true;
                GrdHhsapprovedben.HeaderRow.TableSection = TableRowSection.TableHeader;
                GrdHhsapprovedben.FooterRow.TableSection = TableRowSection.TableFooter;
            }
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Response.Redirect("HHS_Conformation.aspx");
        }
    }
}