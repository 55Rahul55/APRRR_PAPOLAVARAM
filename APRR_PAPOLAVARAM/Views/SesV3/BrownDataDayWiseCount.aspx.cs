using BAL;
using DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace APRR_PAPOLAVARAM.Views.SesV3
{
    public partial class BrownDataDayWiseCount : System.Web.UI.Page
    {
        sesDropdownBal sesDropdownBal = new sesDropdownBal();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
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
                        // ddlDistrictName.Items.FindByValue(DistrictId).Selected = true;
                        //  Bindmandals();
                        // ddlMandal.Items.FindByValue(MandalId).Selected = true;
                        // BindProjects();

                    }
                }
            }
        }

        public void BindProjects()
        {
            DataTable dthab = new DataTable();
            try
            {
                ddlProjectName.Items.Clear();
                dthab = sesDropdownBal.Get_PROJECT(ddlDistrictName.SelectedValue.ToString(), ddlMandal.SelectedValue.ToString());
                if (dthab.Rows.Count > 0)
                {

                    ddlProjectName.DataSource = dthab;
                    ddlProjectName.DataTextField = "ProjectName";
                    ddlProjectName.DataValueField = "ProjectID";
                    ddlProjectName.DataBind();
                }
                ddlProjectName.Items.Insert(0, new ListItem("---Select---", "00"));
                if (dthab.Rows[0]["ProjectID"].ToString() == "5")
                {
                    ddlProjectName.Items.FindByValue(dthab.Rows[0]["ProjectID"].ToString()).Selected = true;
                    //ddlProjectName.Enabled = false;
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        protected void ddlDistrictName_SelectedIndexChanged(object sender, EventArgs e)
        {
            Bindmandals();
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
                ex.Message.ToString();

            }

        }

        public void Bindmandals()
        {
            DataTable dtMandals = new DataTable();
            try
            {
                ddlMandal.Items.Clear();

                dtMandals = sesDropdownBal.Get_MandalMaster(ddlDistrictName.SelectedValue.ToString());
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


        protected void btnback_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Views/SesV3/BrownDataDashboard.aspx");
        }



        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            Bindgrid();
        }

        public void Bindgrid()
        {
            UsersBAL usersBAL = new UsersBAL();
                       
            int did = 0, mid = 0, projectId = 0;

            if (!int.TryParse(ddlDistrictName.SelectedValue, out did) ||
                !int.TryParse(ddlMandal.SelectedValue, out mid) ||
                !int.TryParse(ddlProjectName.SelectedValue, out projectId))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Invalid selection');", true);
                return;
            }

            DateTime? selectedDate = null;
            if (!string.IsNullOrWhiteSpace(txtDate.Text))
            {
                if (DateTime.TryParseExact(txtDate.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parseDate))
                {
                    selectedDate = parseDate;
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Invalid date format');", true);
                    return;
                }
            }

            DataTable dt = usersBAL.GetbrowndataCount(did, mid, projectId, selectedDate);

            Habitationgrid.DataSource = dt;
            Habitationgrid.DataBind();
         

            if (dt.Rows.Count > 0)
            {
                int totalCount = dt.AsEnumerable().Sum(row => row.Field<int>("Total_PDF_Count"));
                if (Habitationgrid.FooterRow != null)
                {
                    Label lblTotalCount = (Label)Habitationgrid.FooterRow.FindControl("lblTotalCount");
                    if (lblTotalCount != null)
                        lblTotalCount.Text = totalCount.ToString();
                }
            }
            //else
            //{                
            //   // ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('No data found');", true);
            //}

        }


        protected void ddlMandal_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindProjects();
        }
    }
}