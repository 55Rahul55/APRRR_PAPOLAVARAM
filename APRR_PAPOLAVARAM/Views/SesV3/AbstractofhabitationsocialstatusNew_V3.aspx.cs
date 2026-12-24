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
    public partial class AbstractofhabitationsocialstatusNew_V3 : System.Web.UI.Page
    {
        UsersBAL objbal = new UsersBAL();
        protected void Page_Load(object sender, EventArgs e)
        {
            UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
            string Userid = "";

            if (portalUser != null)
            {
                Userid = portalUser.UserID.ToString();

                hnduserid.Value = Userid;
            }
            if (!IsPostBack)
            {
                GetHabitationsSocialStatusNew();
               // Get_Habitation(Userid);
            }

        }

        private void GetHabitationsSocialStatusNew()
        {
            try
            {
                sesDropdownBal obj = new sesDropdownBal();
                UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
                hdndistrictID.Value = portalUser.District_ID;
                hdnmandalID.Value = portalUser.Mandal_ID;
                DataTable dt = obj.GetAbstractOfHabitationsSocialstatusNew(portalUser.District_ID, portalUser.Mandal_ID);
                //DataTable dt = obj.GetAbstractOfHabitationsSocialstatusNew("15", "21");
                if (dt.Rows.Count > 0)
                {
                    grdhabitationnew.DataSource = dt;
                    grdhabitationnew.DataBind();

                }
                else
                {
                    grdhabitationnew.DataSource = null;
                    grdhabitationnew.DataBind();

                }
            }
            catch (Exception ex)
            {

                ex.Message.ToString();
            }

        }
        #region label count starts
        int otherpdf = 0;
        int Sc = 0;
        int St = 0;
        protected void grdhabitationnew_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                sesDropdownBal obj = new sesDropdownBal();
                UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
                DataTable dt = obj.GetAbstractOfHabitationsSocialstatusNew(portalUser.District_ID, portalUser.Mandal_ID);
                int i = 0;
                if (dt.Rows.Count > 0)
                {
                    foreach (GridViewRow gr in grdhabitationnew.Rows)
                    {

                        RadioButtonList rbl3 = (RadioButtonList)gr.FindControl("rblIsHabitationScheduledArea");
                        RadioButtonList rbl4 = (RadioButtonList)gr.FindControl("rblIsEntireRelocation");

                        if (dt.Rows[i]["Is_ScheduledArea"].ToString().Trim() == "Yes")
                        {
                            rbl3.SelectedValue = "Y";
                            rbl3.Enabled = false;
                            //rbl3.BackColor = System.Drawing.Color.Green;

                        }
                        
                        if (dt.Rows[i]["Is_ScheduledArea"].ToString().Trim() == "No")
                        {
                            rbl3.SelectedValue = "N";
                            rbl3.Enabled = false;
                           // rbl3.BackColor = System.Drawing.Color.Green;
                        }

                        if (dt.Rows[i]["Is_HHS_Displaced_WithIntheDistrictOrOutside"].ToString().Trim() == "Yes")
                        {
                            rbl4.SelectedValue = "1";
                            rbl4.Enabled = false;
                            //rbl4.BackColor = System.Drawing.Color.Green;
                        }
                        if (dt.Rows[i]["Is_HHS_Displaced_WithIntheDistrictOrOutside"].ToString().Trim() == "No")
                        {
                            rbl4.SelectedValue = "0";
                            rbl4.Enabled = false;
                            //rbl4.BackColor = System.Drawing.Color.Green;
                        }
                        i++;
                    }

                }

                if (e.Row.RowType == DataControlRowType.DataRow)
                {

                    otherpdf += Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "Oth_PDFs"));
                    Sc += Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "SC_PDFs"));
                    St += Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "ST_PDFs"));
                   

                }
                if (e.Row.RowType == DataControlRowType.Footer)
                {

                    Label lblothercastecnt = (Label)e.Row.FindControl("lblothercastecnt");
                    lblothercastecnt.Text = otherpdf.ToString();
                    Label lblsccastecnt = (Label)e.Row.FindControl("lblsccastecnt");
                    lblsccastecnt.Text = Sc.ToString();
                    Label lblstcaste = (Label)e.Row.FindControl("lblstcastecnt");
                    lblstcaste.Text = St.ToString();

                }
            }
            catch (Exception Ex)
            {

                throw Ex;
            }
        }
        #endregion

        protected void grdhabitationnew_RowCommand(object sender, GridViewCommandEventArgs e)
        {

            /*Generate scheme is not being used*/
            if (e.CommandName == "GenerateScheme")
            {
                int rowindex = Convert.ToInt32(e.CommandArgument);
                GridViewRow row = grdhabitationnew.Rows[rowindex];
                RadioButtonList rblscheduledarea = (RadioButtonList)row.FindControl("rblIsHabitationScheduledArea");
                HiddenField hidnhabitationid = (HiddenField)row.FindControl("hdnHabitationID");
                RadioButtonList rdndisplacedarea = (RadioButtonList)row.FindControl("rblIsEntireRelocation");

                if (rblscheduledarea != null && rblscheduledarea.SelectedItem == null)
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error','Please Select Schedule Area option','error');", true);
                }
                else if (rdndisplacedarea != null && rdndisplacedarea.SelectedItem == null)
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error','Please Select Displaced Option','error');", true);
                }
                else
                {
                   objbal.Update_Habitation_SchemeGenerateDetails(rblscheduledarea.SelectedItem.Text, rdndisplacedarea.SelectedItem.Text, hnduserid.Value, hidnhabitationid.Value);
                   
                    
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success','Data Submitted Successfully','success');", true);
                }


            }


            if (e.CommandName == "viewscheme")
            {
                int rowindex = Convert.ToInt32(e.CommandArgument);
                GridViewRow row = grdhabitationnew.Rows[rowindex];
                RadioButtonList rblscheduledarea = (RadioButtonList)row.FindControl("rblIsHabitationScheduledArea");
                HiddenField hidnhabitationid = (HiddenField)row.FindControl("hdnHabitationID");
                Label hidnhabitationname = (Label)row.FindControl("lblhabitation");
                RadioButtonList rdndisplacedarea = (RadioButtonList)row.FindControl("rblIsEntireRelocation");

                if (rblscheduledarea != null && rblscheduledarea.SelectedItem == null)
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error','Please Select Schedule Area option','error');", true);
                }
                else if (rdndisplacedarea != null && rdndisplacedarea.SelectedItem == null)
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error','Please Select Displaced Option','error');", true);
                }
                else
                {

                    string url = "/APRRPack/Views/Reports/RRSchemeProformaDataNew.aspx?" + QStringEncDecrypt.Encrypt("did=" + hdndistrictID.Value.ToString() + "&mid=" + hdnmandalID.Value.ToString() + "&hid=" + hidnhabitationname.Text.ToString()); ;
                    DataTable dt1 = objbal.Update_Habitation_SchemeGenerateDetails(rblscheduledarea.SelectedItem.Text, rdndisplacedarea.SelectedItem.Text, hnduserid.Value, hidnhabitationid.Value);
                    if (dt1.Rows[0]["ID"].ToString() == "1")
                    {
                        sesDropdownBal obj = new sesDropdownBal();
                        UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
                        DataTable dt = obj.GetAbstractOfHabitationsSocialstatusNew(portalUser.District_ID, portalUser.Mandal_ID);
                        int i = 0;
                        if (dt.Rows.Count > 0)
                        {
                            foreach (GridViewRow gr in grdhabitationnew.Rows)
                            {

                                RadioButtonList rbl3 = (RadioButtonList)gr.FindControl("rblIsHabitationScheduledArea");
                                RadioButtonList rbl4 = (RadioButtonList)gr.FindControl("rblIsEntireRelocation");

                                if (dt.Rows[i]["Is_ScheduledArea"].ToString().Trim() == "Yes")
                                {
                                    rbl3.SelectedValue = "Y";
                                    rbl3.Enabled = false;
                                    //rbl3.BackColor = System.Drawing.Color.Green;

                                }

                                if (dt.Rows[i]["Is_ScheduledArea"].ToString().Trim() == "No")
                                {
                                    rbl3.SelectedValue = "N";
                                    rbl3.Enabled = false;
                                    // rbl3.BackColor = System.Drawing.Color.Green;
                                }

                                if (dt.Rows[i]["Is_HHS_Displaced_WithIntheDistrictOrOutside"].ToString().Trim() == "Yes")
                                {
                                    rbl4.SelectedValue = "1";
                                    rbl4.Enabled = false;
                                    //rbl4.BackColor = System.Drawing.Color.Green;
                                }
                                if (dt.Rows[i]["Is_HHS_Displaced_WithIntheDistrictOrOutside"].ToString().Trim() == "No")
                                {
                                    rbl4.SelectedValue = "0";
                                    rbl4.Enabled = false;
                                    //rbl4.BackColor = System.Drawing.Color.Green;
                                }
                                i++;
                            }

                        }

                        //ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", @"Swal.fire({
                        //                                                                                    title: 'Success',
                        //                                                                                    text: 'Data submitted Successfully',
                        //                                                                                    icon: 'success'
                        //                                                                        }).then((value) =>{
                        //                                                                          window.location = " + url + "  });", true);

                        string scr = "<script>window.open('" + url + "','_blank');</script>";

                        Response.Write(scr);

                       

                    }


                }


            }


        }

    }
}



