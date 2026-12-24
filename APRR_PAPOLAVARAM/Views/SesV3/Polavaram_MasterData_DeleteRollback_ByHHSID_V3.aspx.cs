using BAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace APRR_PAPOLAVARAM.Views.SesV3
{
    public partial class Polavaram_MasterData_DeleteRollback_ByHHSID_V3 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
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
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        //protected void polavaramdatagrid_PreRender(object sender, EventArgs e)
        //{
        //    if (polavaramdatagrid.Rows.Count > 0)
        //    {
        //        polavaramdatagrid.UseAccessibleHeader = true;
        //        polavaramdatagrid.HeaderRow.TableSection = TableRowSection.TableHeader;
        //        // sespendinggrid.FooterRow.TableSection = TableRowSection.TableFooter;

        //    }
        //}

        //protected void lnkdelete_Click(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        GridViewRow row = (GridViewRow)((LinkButton)sender).NamingContainer;
        //        //string remarks = (row.FindControl("AADHAR") as Label).Text;
        //        string script = $"alert('Values:{row.Cells[2].Text}');";
        //        ClientScript.RegisterStartupScript(this.GetType(), "alert", script, true);
        //        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success','Member Deleted Successfully','success');", true);
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}

        //protected void lnkRollBack_Click(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success','RollBack Successfull','success');", true);
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}

        protected void polavaramdatagrid_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {

                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    Label isSurveyCompleted = (Label)e.Row.FindControl("lblsessurveystatus");

                    LinkButton lnkdelete = (LinkButton)e.Row.FindControl("lnkdelete");
                    LinkButton lnkRollBack = (LinkButton)e.Row.FindControl("lnkRollBack");

                    if (isSurveyCompleted.Text == "Y")
                    {
                        lnkdelete.Visible = false;
                        lnkRollBack.Visible = true;
                    }
                    else
                    {
                        lnkRollBack.Visible = false;
                        lnkdelete.Visible = true;
                    }

                    // string script = $"alert('Surevye:{isSurveyCompleted.Text}');";
                    // ClientScript.RegisterStartupScript(this.GetType(), "alert", script, true);
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void polavaramdatagrid_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                UsersBAL objBal = new UsersBAL();
                int rowindex = Convert.ToInt32(e.CommandArgument);

                GridViewRow gRow = polavaramdatagrid.Rows[rowindex];
                if (e.CommandName == "Remove")
                {
                    Label HHSID = (Label)gRow.FindControl("lblhouseholdid");
                    Label Name = (Label)gRow.FindControl("lblname");

                    // string script = $"alert('Delete Clicked_{HHSID.Text + ',' + Name.Text}');";

                    int res = objBal.Delete_HHSID_Polavaram(HHSID.Text);

                    if (res > 0)
                    {
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success','Member Deleted Successfully','success');", true);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error','Error Occured while Processing Request','error');", true);
                    }
                    //ClientScript.RegisterStartupScript(this.GetType(), "alert", script, true);
                }
                else if (e.CommandName == "RollBack")
                {
                    Label HHSID = (Label)gRow.FindControl("lblhouseholdid");
                    Label Name = (Label)gRow.FindControl("lblname");
                    HiddenField MemberID = (HiddenField)gRow.FindControl("lblFamilyMemberID");

                    //string script = $"alert('Rollback CLicked_{MemberID.Value + '_' + Name.Text}');";
                    //ClientScript.RegisterStartupScript(this.GetType(), "alert", script, true);

                    int res = objBal.RollBack_HHSID_Polavaram(HHSID.Text, MemberID.Value, Name.Text);
                    if (res > 0)
                    {
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success','Member Roll-back Successfully','success');", true);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error','Error Occured while Processing Request','error');", true);
                    }

                }
                get_polavarammasterdata_HHSID(txthhsid.Text);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}