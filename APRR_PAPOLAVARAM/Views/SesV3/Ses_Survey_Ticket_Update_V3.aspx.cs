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
    public partial class Ses_Survey_Ticket_Update_V3 : System.Web.UI.Page
    {

        string createdby = "";

        protected void Page_Load(object sender, EventArgs e)
        {
            UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];

            if (portalUser != null)
            {
                createdby = portalUser.UserID.ToString();

            }
            if (!IsPostBack)
            {
                updatebtn.Visible = false;
            }
        }

        protected void ddlstatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                UsersBAL objbal = new UsersBAL();
                string statusid = ddlstatus.SelectedValue;
                DataTable dt = objbal.Get__Survey_Ticket_Details_ByStatus(statusid);
                SesSurveyTicketdatagridByStatus.DataSource = dt;
                SesSurveyTicketdatagridByStatus.DataBind();

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void updatebtn_Click(object sender, EventArgs e)
        {
            try
            {
                UsersBAL objbal = new UsersBAL();

                // if (!string.IsNullOrEmpty(txthhsidnew.Text))

                // int rowcnt = 0;
                string ticketid = string.Empty;
                string resolution = string.Empty;
                foreach (GridViewRow gvr in SesSurveyTicketdatagridByStatus.Rows)
                {

                    CheckBox chk = (CheckBox)gvr.FindControl("chkitems");
                    if (chk != null & chk.Checked)
                    {
                        ticketid = (gvr.Cells[1].FindControl("hiddenticketid") as HiddenField).Value;
                        //resolution = (gvr.Cells[6].FindControl("txtresolution") as TextBox).Text;
                        resolution = (gvr.FindControl("txtresolution") as TextBox).Text;
                        DataTable dtupdateSurveydet = objbal.Update_SesSurveyDetails(ticketid, resolution, createdby);
                    }

                }
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('success','Data Submitted Successfully','success');", true);

                //else
                //{
                //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error','Please Enter Updated HouseHoleID','error');", true);
                //}
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void SesSurveyTicketdatagridByStatus_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                string statusid = ddlstatus.SelectedValue;
                Label labelresolution = (Label)e.Row.FindControl("lblresoln");
                TextBox txtresolution = (TextBox)e.Row.FindControl("txtresolution");
                if (statusid == "Completed")
                {
                    labelresolution.Visible = true;
                    txtresolution.Visible = false;
                    updatebtn.Visible = false;
                }
                else
                {
                    txtresolution.Visible = true;
                    updatebtn.Visible = true;
                    labelresolution.Visible = false;
                }
            }
        }


    }
}