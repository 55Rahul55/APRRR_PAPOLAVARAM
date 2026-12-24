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
//Developed by Anand     Date:28-08-2023//
namespace APRR_PAPOLAVARAM.Views.SesV3
{
    public partial class HHSpetitionReport : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
            if (portalUser != null)
            {
                string UserId = string.Empty;
                UserId = portalUser.UserID.ToString();
                hdnuserid.Value = UserId;
            }
            if (!IsPostBack)
            {
                string user = hdnuserid.Value.ToLower().Contains("admin") ? "0" : hdnuserid.Value;
                Get_Petition_Invitation_Details(user);
            }


        }
        public void Get_Petition_Invitation_Details(string userid)
        {
            try
            {
                UsersBAL objbal = new UsersBAL();
                DataTable dt = objbal.Get_Petition_Invitation_Details(userid);
                sespetitiongrid.DataSource = dt;
                sespetitiongrid.DataBind();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public void Get_Petition_Invitation_HeadMember_Details(string petition_hhsid, string petitionid)
        {
            try
            {
                UsersBAL objbal = new UsersBAL();
                DataTable dt = objbal.Get_Petition_Invitation_HeadMember_Details(petition_hhsid, petitionid);
                PetitionInvitionGrid.DataSource = dt;
                PetitionInvitionGrid.DataBind();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        protected void sespetitiongrid_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName == "GetHeadDetails")
                {
                    GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
                    string hhsid = e.CommandArgument.ToString();
                    string petitionid = (row.FindControl("lblpetitionid") as Label).Text;
                    Get_Petition_Invitation_HeadMember_Details(hhsid, petitionid);
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "ModalShow", "$('#PetitionMembersModal').modal('show');", true);

                }

                if (e.CommandName == "viewdet")
                {

                    GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
                    string PETITIONID = (row.FindControl("lblpetitionid") as Label).Text;
                    string HOUSEHOLDID = (row.FindControl("lblpetitionhhsid") as LinkButton).Text;

                    //Session["HouseID"] = tid;
                    string Url = "~/Views/SesV3/TAH_PetitionReport_Approve.aspx?" + QStringEncDecrypt.Encrypt("PetitionId=" + PETITIONID + "&HouseholdId=" + HOUSEHOLDID);
                    Response.Redirect(Url, true);


                }
            }
            catch (Exception ex)
            {

                ex.Message.ToString();
            }
        }

        protected void sespetitiongrid_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {

                if (hdnuserid.Value.ToLower().Contains("tah") || hdnuserid.Value.ToLower().Contains("rro"))
                {

                    sespetitiongrid.Columns[10].Visible = true;
                }
                else
                {
                    sespetitiongrid.Columns[10].Visible = false;
                }



            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }

}