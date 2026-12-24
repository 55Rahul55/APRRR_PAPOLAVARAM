using BAL;
using DAL;
using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using APRR_PAPOLAVARAM.Utillities;
using System.Configuration;
using System.IO;
using System.Text.RegularExpressions;

namespace APRR_PAPOLAVARAM.Views.SesV3
{
    public partial class LandRequirementForRR : System.Web.UI.Page
    {
        sesDropdownBal obj = new sesDropdownBal();
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session["LoginUserName"] == null)
                {
                    Response.Redirect("/APRRPACK/Views/Login.aspx");
                }
                else
                {
                    if (!IsPostBack)
                    {

                        UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
                        string userId = "";
                        //string habitationid = "";
                        
                        if (portalUser != null)
                        {
                            userId = portalUser.UserID.ToString();
                        }
                        hfuserid.Value = userId.Trim();
                        Get_DistrictMaster();
                        Get_LandRequirementRRDetails();
                    }
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
        }

        public void Get_LandRequirementRRDetails()
        {
            try
            {
                DataTable dtLand = obj.Get_LandRequirementForRR_table4();
                if (dtLand.Rows.Count > 0)
                {
                    grdlandrequeriments.DataSource = dtLand;
                    grdlandrequeriments.DataBind();
                    grdlandrequeriments.UseAccessibleHeader = true;
                    grdlandrequeriments.HeaderRow.TableSection = TableRowSection.TableHeader;
                    grdlandrequeriments.FooterRow.TableSection = TableRowSection.TableFooter;
                    ViewState["Components"] = dtLand;
                }
                else
                {
                    grdlandrequeriments.DataSource = dtLand;
                    grdlandrequeriments.DataBind();
                    ViewState["Components"] = null;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void Get_DistrictMaster()
        {
            DataTable dtDistricts = new DataTable();
            try
            {
                lbl2.Text = Request.Form[hdnvalue.UniqueID];
                dtDistricts = obj.Get_DistrictMaster();
                if (dtDistricts.Rows.Count > 0)
                {
                    ddlDist.DataSource = dtDistricts;
                    ddlDist.DataTextField = "DistName";
                    ddlDist.DataValueField = "DistID";
                    ddlDist.DataBind();
                }
                ddlDist.Items.Insert(0, new ListItem("--Select--", ""));
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
        }

        protected void ddlDist_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataTable dtMandals = new DataTable();
            try
            {
                lbl2.Text = Request.Form[hdnvalue.UniqueID];
                ddlMandal.Items.Clear();
                ddlHabitation.Items.Clear();
                dtMandals = obj.Get_MandalMaster(ddlDist.SelectedValue.ToString());
                if (dtMandals.Rows.Count > 0)
                {
                    ddlMandal.DataSource = dtMandals;
                    ddlMandal.DataTextField = "MandalName";
                    ddlMandal.DataValueField = "MandalID";
                    ddlMandal.DataBind();
                }
                ddlMandal.Items.Insert(0, new ListItem("--Select--", ""));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void ddlMandal_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataTable dtvillages = new DataTable();
            try
            {
                lbl2.Text = Request.Form[hdnvalue.UniqueID];
                ddlHabitation.Items.Clear();
                dtvillages = obj.Get_Habitation(ddlDist.SelectedValue.ToString(), ddlMandal.SelectedValue.ToString());
                if (dtvillages.Rows.Count > 0)
                {
                    ddlHabitation.DataSource = dtvillages;
                    ddlHabitation.DataTextField = "HABITATION_NAME";
                    ddlHabitation.DataValueField = "HABITATION_ID";
                    ddlHabitation.DataBind();
                }
                ddlHabitation.Items.Insert(0, new ListItem("--Select--", "0"));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void btncreate_Click(object sender, EventArgs e)
        {
            string did = string.Empty;
            string mid = string.Empty;
            string vid = string.Empty;
            string msg = string.Empty;
            int Count = 0;
            try
            {
                UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
                foreach (GridViewRow Crow in grdlandrequeriments.Rows)
                {
                    Label lbldistrict = (Label)Crow.FindControl("lblDistId");
                    Label lblmandal = (Label)Crow.FindControl("lblMandalId");
                    Label lblHabi = (Label)Crow.FindControl("lblHabitationId");
                    did = lbldistrict.Text;
                    mid = lblmandal.Text;
                    vid = lblHabi.Text;
                    if (did == ddlDist.SelectedValue.Trim() && mid == ddlMandal.SelectedValue.Trim() && vid == ddlHabitation.SelectedValue.Trim())
                    {
                        Count++;
                    }
                }
                if (Count > 0)
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error','Habitation already exists','error');", true);
                    lbl2.Text = Request.Form[hdnvalue.UniqueID];
                    return;
                }
                else
                {
                   
                    DataTable dthousing = obj.Insert_Land_requirement(ddlDist.SelectedValue.Trim(), ddlMandal.SelectedValue.Trim(), ddlHabitation.SelectedValue.Trim(),txthousing.Text,txtResandSocial.Text,txtLand.Text, portalUser.UserID.ToString());
                    if (dthousing.Rows[0]["ID"].ToString() == "1")
                    {
                        
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success','Data Submitted Successfully','success');", true);
                        Get_LandRequirementRRDetails();
                        Clear();
                        return;
                        
                    }

                    else
                    {

                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error','Failed','error');", true);
                    }
                }

                


                //Karthik Code Start
                //    int Success = Insert_Land();
                //if (Success != 3)
                //{
                //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error','House Component Saving Failed','error');", true);
                //    return;
                //}

                //else
                //{
                //    //ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success','Data Submitted Successfully','success');", true);
                //    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", @"Swal.fire({
                //            title: 'Success!',
                //            text: 'Data Submitted Successfully',
                //            icon: 'success'

                //        }).then((value) => {
                //            window.location ='/APRRPACK/Views/SesV3/LandRequirementForRR.aspx';
                //        });", true);

                //}
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
        }
        public void Clear()
        {
            ddlDist.ClearSelection();
            ddlMandal.ClearSelection();
            ddlHabitation.ClearSelection();
            txthousing.Text = "";
            txtResandSocial.Text = "";
            txtLand.Text = "";
            lbl2.Text = "";
        }
        int Success;
        public int Insert_Land()
        {
            DataTable dataGrid = new DataTable();

            bool itemExists = false;
            if (ViewState["Components"] == null || ViewState["Components"] != null)
            {

                dataGrid = (DataTable)ViewState["Components"];
                if (dataGrid != null && dataGrid.Rows.Count > 0)
                {
                    for (int val = 0; val < dataGrid.Rows.Count; val++)
                    {
                        if (dataGrid.Rows[val]["DistName"].ToString() == ddlDist.SelectedItem.Text.Trim() &&
                            dataGrid.Rows[val]["MandalName"].ToString() == ddlMandal.SelectedItem.Text.Trim() &&
                            dataGrid.Rows[val]["HABITATION_NAME"].ToString() == ddlHabitation.SelectedItem.Text.Trim())
                        {
                            //txthousing.Text = string.Empty;
                            //txtResandSocial.Text = string.Empty;
                            //txtLand.Text = string.Empty;
                            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error !','Data Already Existed','error'); return false;", true);

                            //    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", @"Swal.fire({
                            //    title: 'Success!',
                            //    text: 'Data Already Existed',
                            //    icon: 'success'

                            //}).then((value) => {
                            //    window.location ='/APRRPACK/Views/SesV3/LandRequirementForRR.aspx';
                            //});", true);
                        }


                    }
                }
                else
                {
                    DataTable dataGrids = new DataTable();
                    dataGrids.Columns.AddRange(new DataColumn[5] { new DataColumn("DistName"),
                   new DataColumn("MandalName"),new DataColumn("HABITATION_NAME"), new DataColumn("RR_Component"),
                        new DataColumn("Total_Area_Required")});
                    dataGrids.Rows.Add(ddlDist.SelectedItem.Text, ddlMandal.SelectedItem.Text, ddlHabitation.SelectedItem.Text,
                         lblhouse.Text, txthousing.Text);
                    dataGrids.Rows.Add(ddlDist.SelectedItem.Text, ddlMandal.SelectedItem.Text, ddlHabitation.SelectedItem.Text,
                        lblSocial.Text, txtResandSocial.Text);
                    dataGrids.Rows.Add(ddlDist.SelectedItem.Text, ddlMandal.SelectedItem.Text, ddlHabitation.SelectedItem.Text,
                      lblland.Text, txtLand.Text);
                    string Component = ""; string Total = "";
                    for (int i = 0; i < dataGrids.Rows.Count; i++)
                    {
                        Component = dataGrids.Rows[i]["RR_Component"].ToString();
                        Total = dataGrids.Rows[i]["Total_Area_Required"].ToString();
                        Landrequirement objland = new Landrequirement();
                        objland.District = ddlDist.SelectedValue.Trim();
                        objland.Mandal = ddlMandal.SelectedValue.Trim();
                        objland.Habitation = ddlHabitation.SelectedValue.Trim();
                        objland.Component = Component;
                        objland.RequiredArea = Convert.ToDecimal(Total);
                        objland.Created_By = hfuserid.Value.Trim();

                        //DataTable dt = obj.Insert_Land_requirement(objland);

                        //if (dt.Rows.Count > 0)
                        //{
                        //    if (dt.Rows[0]["ID"].ToString() == "1")
                        //    {
                        //        //Success = Convert.ToInt32(dt.Rows[0]["ID"]);
                        //        Success++;
                        //    }
                        //}
                    }

                }

            }
            return Success;

        }

        protected void grdlandrequeriments_PreRender(object sender, EventArgs e)
        {
            if (grdlandrequeriments.Rows.Count > 0)
            {
                grdlandrequeriments.UseAccessibleHeader = true;
                grdlandrequeriments.HeaderRow.TableSection = TableRowSection.TableHeader;
                grdlandrequeriments.FooterRow.TableSection = TableRowSection.TableFooter;
            }
        }

        decimal Housing1 = 0;
        decimal RBSA1 = 0;
        decimal Land1 = 0;
        protected void grdlandrequeriments_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    Housing1 += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "AreaRequired_Housing"));
                    RBSA1 += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "AreaRequired_RBSA"));
                    Land1+= Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "AreaRequired_Land"));

                }
                if (e.Row.RowType == DataControlRowType.Footer)
                {
                    Label lblhousedetails = (Label)e.Row.FindControl("totalhouse");
                    lblhousedetails.Text = Housing1.ToString();
                    Label lblrbsadetails = (Label)e.Row.FindControl("totalRBSA");
                    lblrbsadetails.Text = RBSA1.ToString();
                    Label lbllanddetails = (Label)e.Row.FindControl("totalLand");
                    lbllanddetails.Text = Land1.ToString();
                }
            }
            catch (Exception Ex)
            {

                throw Ex;
            }
        }
    }
}
