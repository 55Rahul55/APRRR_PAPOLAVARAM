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
    //Developed by Rakshitha on 01-09-2023
    public partial class Ses_MasterData_RollBack : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
           
        }
        protected void btnget_Click(object sender, EventArgs e)
        {
            get_ses_polavarammasterdata_HHSID(txthhsid.Text);
        }
        public void get_ses_polavarammasterdata_HHSID(string hhsid)
        {
            try
            {
                UsersBAL objbal = new UsersBAL();
                DataTable dt = objbal.get_ses_polavarammasterdata_HHSID(hhsid);
                sespolavaramdatagrid.DataSource = dt;
                sespolavaramdatagrid.DataBind();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void sespolavaramdatagrid_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {

                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    Label ispsconfirm = (Label)e.Row.FindControl("lblispsconfirm");
                  //  Label psconfirmeddate = (Label)e.Row.FindControl("lblconfirmeddate");
                    Label psuserid = (Label)e.Row.FindControl("lblusername");
                    LinkButton lnkRollBack = (LinkButton)e.Row.FindControl("lnkRollBack");

                    if (ispsconfirm.Text.ToLower() == "y"  && string.IsNullOrEmpty(psuserid.Text))
                    {
                      lnkRollBack.Enabled = true;
                      // lnkRollBack.Enabled = false;
                    }
                    else
                    {
                        lnkRollBack.Enabled = false;
                       // lnkRollBack.Enabled = true;
                    }

                    
                  
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void sespolavaramdatagrid_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                UsersBAL objBal = new UsersBAL();
                int rowindex = Convert.ToInt32(e.CommandArgument);

                GridViewRow gRow = sespolavaramdatagrid.Rows[rowindex];
                if (e.CommandName == "RollBack")
                {
                    Label HHSID = (Label)gRow.FindControl("lblhouseholdid");
                    
                    HiddenField MemberID = (HiddenField)gRow.FindControl("lblFamilyMemberID");

                    //string script = $"alert('Rollback CLicked_{MemberID.Value + '_' + Name.Text}');";
                    //ClientScript.RegisterStartupScript(this.GetType(), "alert", script, true);

                    // ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success','Member Roll-back Successfully','success');", true);
                    int res = objBal.Ses_RollBack_HHSID_Polavaram(HHSID.Text, MemberID.Value);
                    if (res > 0)
                    {
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success','Member Roll-back Successfully','success');", true);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error','Error Occured while Processing Request','error');", true);
                    }

                }
                get_ses_polavarammasterdata_HHSID(txthhsid.Text);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        
    }




        }
