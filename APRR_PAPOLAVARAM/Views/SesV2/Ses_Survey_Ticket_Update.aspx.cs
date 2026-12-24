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
    public partial class Ses_Survey_Ticket_Update : System.Web.UI.Page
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
                //if (ddlstatus.SelectedItem.Text== "Completed")
                //{

                //}
                //else
                //{

                //}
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
               // string ticketid = string.Empty;
                int count = SesSurveyTicketdatagridByStatus.Rows.Count - 1;
                foreach (GridViewRow gvr in SesSurveyTicketdatagridByStatus.Rows)
                {
                    CheckBox chkbox1 = (CheckBox)gvr.Cells[0].FindControl("chkitems");
                    HiddenField ticketid = (HiddenField)gvr.Cells[1].FindControl("hiddenticketid");
                    TextBox resolution = (TextBox)gvr.Cells[7].FindControl("txtresolution");
                    //string status = possessionstatus.Text;
                    if (chkbox1.Checked)
                    {
                        DataTable dtupdateSurveydet = objbal.Update_SesSurveyDetails(ticketid.Value, resolution.Text, createdby);
                        //ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('success','Data Submitted Successfully','success');", true);
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", @"Swal.fire({
                            title: 'Success!',
                            text: 'Submitted Successfully',
                            icon: 'success'

                        }).then((value) => {
                            window.location ='/APRRPACK/Views/SesV2/Ses_Survey_Ticket_Update.aspx';
                        });", true);
                        //return;
                    }

                    #region Old
                    //CheckBox chk = (CheckBox)gvr.FindControl("chkitems");
                    //if (chk != null & chk.Checked)
                    //{
                    //    ticketid = (gvr.Cells[1].FindControl("hiddenticketid") as HiddenField).Value;
                    //    //HiddenField ticketid = (HiddenField)gvr.Cells[1].FindControl("hiddenticketid") as HiddenField;
                    //    //TextBox resolution = (TextBox)gvr.Cells[7].FindControl("txtresolution") as TextBox;
                    //    TextBox resolution = (TextBox)gvr.FindControl("txtresolution");
                    //    DataTable dtupdateSurveydet = objbal.Update_SesSurveyDetails(ticketid, resolution.Text, createdby);
                    //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('success','Data Submitted Successfully','success');", true);
                    //    //ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", @"Swal.fire({
                    //    //    title: 'Success!',
                    //    //    text: 'Submitted Successfully',
                    //    //    icon: 'success'

                    //    //}).then((value) => {
                    //    //    window.location ='/APRRPACK/Views/SesV2/Ses_Survey_Ticket_Update.aspx';
                    //    //});", true);
                    //    //return;
                    //}
                    //else
                    //{
                    //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error','Failed to update record','error');", true);
                    //    return;
                    //}
                    ////else
                    ////{
                    ////    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error','Please Select Atleast one Record','error');", true);
                    ////}
                    #endregion


                }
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
                CheckBox chk = (CheckBox)e.Row.FindControl("chkitems");
                if (statusid == "Completed")
                {
                    labelresolution.Visible = true;
                    txtresolution.Visible = false;
                    updatebtn.Visible = false;
                    chk.Visible = false;
                    //e.Row.Cells[1].Visible = false;
                    SesSurveyTicketdatagridByStatus.Columns[0].Visible = false;
                }
                else
                {
                    txtresolution.Visible = true;
                    updatebtn.Visible = true;
                    labelresolution.Visible = false;
                    chk.Visible = true;
                    SesSurveyTicketdatagridByStatus.Columns[0].Visible = true;
                }

            }
        }

        protected void SesSurveyTicketdatagridByStatus_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName == "viewDoc")
                {
                    //string url = "~/Views/SesV3/Cluster_Details_Report.aspx?" + QStringEncDecrypt.Encrypt("");
                    string url = e.CommandArgument.ToString();
                    GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
                    System.Web.UI.ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "openModal", "window.open('" + url + "' ,'_blank');", true);
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
        }
    }
}