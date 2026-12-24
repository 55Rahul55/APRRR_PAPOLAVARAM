using APRR_PAPOLAVARAM.Utillities;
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
    public partial class BrownDataDashboard : System.Web.UI.Page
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
                        ddlDistrictName.Items.FindByValue(DistrictId).Selected = true;
                        Bindmandals();
                        ddlMandal.Items.FindByValue(MandalId).Selected = true;
                        BindProjects();
                        Bindhabitations();
                        Bindgrid();
                      
                    }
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
                //ddlVillage.Items.Clear();
                ddlHabitation.Items.Clear();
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
        public void Bindhabitations()
        {
            DataTable dthab = new DataTable();
            try
            {
                ddlHabitation.Items.Clear();
                dthab = sesDropdownBal.Get_HabitationMasterBrowndata(ddlDistrictName.SelectedValue.ToString(), ddlMandal.SelectedValue.ToString(),ddlProjectName.SelectedValue.ToString());
                if (dthab.Rows.Count > 0)
                {

                    ddlHabitation.DataSource = dthab;
                    ddlHabitation.DataTextField = "HABITATION_NAME";
                    ddlHabitation.DataValueField = "HABITATION_ID";
                    ddlHabitation.DataBind();
                }
                ddlHabitation.Items.Insert(0, new ListItem("---Select---", "00"));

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

        protected void ddlMandal_SelectedIndexChanged(object sender, EventArgs e)
        {
            Bindhabitations();


        }

        public void Bindgrid()
        {
            UsersBAL usersBAL = new UsersBAL();
            DataTable dt = usersBAL.Getbrowndatauserwise(hdnuserid.Value);
            if (dt.Rows.Count>0)
            {
                Habitationgrid.DataSource = dt;
                Habitationgrid.DataBind();
            }
            else
            {
                Habitationgrid.DataSource = dt;
                Habitationgrid.DataBind();
            }
        }

        protected void Habitationgrid_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName== "viewdet")
            {
                GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
                string Habitationname = (row.FindControl("lblhabitationname") as Label).Text;
                string distname = (row.FindControl("hdndistname") as HiddenField).Value;
                string mandalname = (row.FindControl("hdnmandal") as HiddenField).Value;
                string Url = "~/Views/SesV3/Browndatadashboardhabitationwise.aspx?" + QStringEncDecrypt.Encrypt("HHSNAME=" + Habitationname+"&distname="+distname+"&mandal="+mandalname);
                Response.Redirect(Url, true);
            }
        }

        protected void btnadd_Click(object sender, EventArgs e)
        {
            string Url = "~/Views/SesV3/Browndatadashboardhabitationwise.aspx?" + QStringEncDecrypt.Encrypt("HHSNAME=" + ddlHabitation.SelectedItem.Text + "&distname=" + ddlDistrictName.SelectedItem.Text + "&mandal=" + ddlMandal.SelectedItem.Text);
            Response.Redirect(Url, true);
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
                if (dthab.Rows[0]["ProjectID"].ToString()=="5")
                {
                    ddlProjectName.Items.FindByValue(dthab.Rows[0]["ProjectID"].ToString()).Selected = true;
                    ddlProjectName.Enabled = false;
                }
            }
            catch (Exception ex)
            {

                throw ex; 
            }
        }


        //protected void ddlProjectName_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    BindProjects();
        //}



        //  int total = 0;
        //  int completed = 0;
        //  int pending = 0;       

        //protected void Browndatagrid_RowDataBound(object sender, GridViewRowEventArgs e)
        //{
        //    try
        //    {
        //        if (e.Row.RowType == DataControlRowType.DataRow)
        //        {
        //            total += Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "NoFoRecordsEntry"));
        //            pending += Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "NotSubmited"));
        //            completed  += Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "Submited"));


        //        }
        //        if (e.Row.RowType == DataControlRowType.Footer)
        //        {
        //            //Label lbltotal = (Label)e.Row.FindControl("lblTotal");
        //           // lbltotal.Text = total.ToString();

        //            Label lblpending = (Label)e.Row.FindControl("lblPending");
        //            lblpending.Text = pending.ToString();

        //            Label lblcompleted = (Label)e.Row.FindControl("lblCompleted");
        //            lblcompleted.Text = completed.ToString();

        //        }
        //    }
        //    catch (Exception Ex)
        //    {

        //        throw Ex;
        //    }
        //}

    }
}