using System;
using System.Collections.Generic;
using System.Linq;
using BAL;
using DAL;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using APRR_PAPOLAVARAM.Utillities;

namespace APRR_PAPOLAVARAM.Views.SesV3
{
    public partial class PA_BrownDataDashboard : System.Web.UI.Page
    {
        sesDropdownBal sesDropdownBal = new sesDropdownBal();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                try
                {
                    UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
                    string userId = "";
                    string MandalId = string.Empty;
                    string DistrictId = string.Empty;
                    Page.MaintainScrollPositionOnPostBack = true;
                    if (Session["LoginUserName"] == null)
                    {
                        Response.Redirect("/APRRPACK/Views/Login.aspx");
                    }
                    else
                    {
                        if (portalUser != null)
                        {
                            userId = portalUser.UserID.ToString();
                            hdnuserid.Value = userId;
                            MandalId = portalUser.Mandal_ID.ToString();
                            hdnmandalid.Value = MandalId;
                            DistrictId = portalUser.District_ID.ToString();
                            hdndisid.Value = DistrictId;
                            Get_DistrictMaster();
                            ddlDistrictName.Items.FindByValue(DistrictId).Selected = true;
                            Bindmandals();
                            //ddlMandal.Items.FindByValue(MandalId).Selected = true;
                            Bindgrid();
                        }
                    }
                }
                catch(Exception ex)
                {
                    throw ex;
                }
                
            }
            
        }
        public void Get_DistrictMaster()
        {
            DataTable dtDistricts = new DataTable();
            try
            {

                dtDistricts = sesDropdownBal.Get_DistrictMaster();
                if (dtDistricts.Rows.Count > 0)
                {
                    ddlDistrictName.DataSource = dtDistricts;
                    ddlDistrictName.DataTextField = "DistName"; 
                    ddlDistrictName.DataValueField = "DistID";
                    ddlDistrictName.DataBind();
                }
                ddlDistrictName.Items.Insert(0, new ListItem("---Select---", "00"));

            }
            catch (Exception ex)
            {
                // throw ex;
                ex.Message.ToString();


            }
            //dt = obj.Get_RRComponent();
            //grdData1.DataSource = dt;
            //grdData1.DataBind();
        }

        public void Bindmandals()
        {
            DataTable dtMandals = new DataTable();
            try
            {
                ddlMandal.Items.Clear();
                dtMandals = sesDropdownBal.Get_MandalMaster_PA(int.Parse(ddlDistrictName.SelectedValue.ToString()));
                if (dtMandals.Rows.Count > 0)
                {
                    ddlMandal.DataSource = dtMandals;
                    ddlMandal.DataTextField = "MandalName";
                    ddlMandal.DataValueField = "MandalID";
                    ddlMandal.DataBind();
                }
                ddlMandal.Items.Insert(0, new ListItem("---Select---", "00"));

            }
            catch (Exception ex)
            {
                throw ex;


            }
        }
        public void Bindgrid()
        {
            UsersBAL usersBAL = new UsersBAL();
            DataTable dt = usersBAL.Get_PA_BrownDataDashboard(int.Parse(ddlDistrictName.SelectedValue.ToString()),int.Parse(ddlMandal.SelectedValue.ToString()));
            if (dt.Rows.Count > 0)
            {
                PA_BrownDataGrid.DataSource = dt;
                PA_BrownDataGrid.DataBind();
            }
            else
            {
                PA_BrownDataGrid.DataSource = dt;
                PA_BrownDataGrid.DataBind();
            }
        }

        protected void ddlDistrictName_SelectedIndexChanged(object sender, EventArgs e)
        {
            Bindmandals();
        }
        protected void ddlMandal_SelectedIndexChanged(object sender, EventArgs e)
        {
            Bindgrid();
        }
        protected void Habitationgrid_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "viewdet")
            {
                GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
                string Habitationname = (row.FindControl("lblhabitationname") as Label).Text;
                string distname = (row.FindControl("hdndistname") as HiddenField).Value;
                string mandalname = (row.FindControl("hdnmandal") as HiddenField).Value;
                string Url = "~/Views/SesV3/PA_Browndatadashboardhabitationwise.aspx?" + QStringEncDecrypt.Encrypt("HHSNAME=" + Habitationname + "&distname=" + distname + "&mandal=" + mandalname);
                Response.Redirect(Url, true);
            }
        }
    }
}