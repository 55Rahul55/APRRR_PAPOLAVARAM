using BAL;
using DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace APRR_PAPOLAVARAM.Views.SesV3
{
    public partial class OldBrownDataDashboard : System.Web.UI.Page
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
                        Bindmandals();
                        //ddlMandal.Items.FindByValue(MandalId).Selected = true;
                        BindVillages();

                    }
                }
            }
        }
        public void BindVillages()
        {
            try
            {
                DataTable dtDist = new DataTable();
                dtDist = sesDropdownBal.Get_Award_Villages(ddlDistrictName.SelectedValue, ddlMandal.SelectedValue);
                if (dtDist.Rows.Count > 0)
                {
                    ddlVillage.DataSource = dtDist;
                    ddlVillage.DataTextField = "Village_Name";
                    ddlVillage.DataValueField = "Village_ID";
                    ddlVillage.DataBind();
                }
                ddlVillage.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "00"));
            }
            catch
            {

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

                dtDistricts = sesDropdownBal.Get_Award_districts();
                if (dtDistricts.Rows.Count > 0)
                {
                    ddlDistrictName.DataSource = dtDistricts;
                    ddlDistrictName.DataTextField = "District_Name";
                    ddlDistrictName.DataValueField = "District_ID";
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

                dtMandals = sesDropdownBal.Get_Award_Mandals(ddlDistrictName.SelectedValue.ToString());
                if (dtMandals.Rows.Count > 0)
                {
                    ddlMandal.DataSource = dtMandals;
                    ddlMandal.DataTextField = "Mandal_Name";
                    ddlMandal.DataValueField = "Mandal_ID";
                    ddlMandal.DataBind();
                }
                ddlMandal.Items.Insert(0, new ListItem("---Select---", "00"));

            }
            catch (Exception ex)
            {
                throw ex;


            }
        }
        protected void ddlMandal_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindVillages();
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
            DataTable dt = usersBAL.GetOldDatabrowndata(ddlDistrictName.SelectedValue, ddlMandal.SelectedValue, ddlVillage.SelectedValue);

            if (dt.Rows.Count > 0)
            {
                OldHabitationgrid.DataSource = dt;
                OldHabitationgrid.DataBind();
                btnexcel.Visible = true;
            }
            else
            {
                OldHabitationgrid.DataSource = dt;
                OldHabitationgrid.DataBind();
                btnexcel.Visible = false;
            }
        }
      


        public override void VerifyRenderingInServerForm(Control control)
        {
            // Confirms that an HtmlForm control is rendered for the specified ASP.NET server control at run time.
        }

        protected void btnexcel_Click(object sender, EventArgs e)
        {
            Response.Clear();
            Response.Buffer = true;
            Response.ClearContent();
            Response.ClearHeaders();
            Response.Charset = "";

            string FileName = "Details of 54 Submerged Village Awardees in Somasila Project.xls";

            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.ContentType = "application/vnd.ms-excel";
            Response.AddHeader("Content-Disposition", "attachment;filename=" + FileName);

            using (StringWriter sw = new StringWriter())
            {
                using (HtmlTextWriter htw = new HtmlTextWriter(sw))
                {
                    
                    htw.Write("<table border='1' style='border-collapse:collapse;'>");
                    string villagename = "";
                    if (OldHabitationgrid.Rows.Count > 0)
                    {
                        villagename = (OldHabitationgrid.Rows[0].FindControl("lblVillage_Name") as Label)?.Text;
                    }

                    htw.Write("<tr>");
                    htw.Write("<th colspan='13' style='text-align:center; font-size:16px; font-weigth:bold;'>");
                    htw.Write("Details of Awardees in Somasila Project - " + villagename + " Village");
                    htw.Write("</th>");
                    htw.Write("</tr>");

                    htw.Write("<tr style='background-color:#ffffff;color:black;font-weight:bold;text-align:center;'>");
                    htw.Write("<th style='background-color:#074a86;color:white;' rowspan='2'>S.No</th>");
                    htw.Write("<th style='background-color:#074a86;color:white;' rowspan='2'>District Name</th>");
                    htw.Write("<th style='background-color:#074a86;color:white;' rowspan='2'>Mandal Name</th>");
                    htw.Write("<th style='background-color:#074a86;color:white;' rowspan='2'>Revenue Village </th>");
                    htw.Write("<th style='background-color:#074a86;color:white;' rowspan='2'>Reach</th>");
                    htw.Write("<th style='background-color:#074a86;color:white;' rowspan='2'>Unit</th>");
                    htw.Write("<th style='background-color:#074a86;color:white;' rowspan='2'>Award No.</th>");
                    htw.Write("<th style='background-color:#074a86;color:white;' rowspan='2'>Award Date</th>");
                    htw.Write("<th style='background-color:#074a86;color:white;' colspan='2'>Name of the Awardee</th>");
                    htw.Write("<th style='background-color:#074a86;color:white;' rowspan='2'>Father/Husband Name</th>");
                    htw.Write("<th style='background-color:#074a86;color:white;' rowspan='2'>Extent of land (in Ac.cts)</th>");
                    htw.Write("<th style='background-color:#074a86;color:white;' rowspan='2'>Type of Structure</th>");
                    htw.Write("<th style='background-color:#074a86;color:white;' rowspan='2'>Eligible R&R Ex-Gratia as per GO.Ms No.58 Dt:19.03.1980</th>");
                    htw.Write("<th style='background-color:#074a86;color:white;' rowspan='2'>Remarks</th>");
                    htw.Write("</tr>");
                   
                    htw.Write("<tr style='background-color:#ffffff;color:black;font-weight:bold;text-align:center;'>");
                    htw.Write("<th style='background-color:#074a86;color:white;'>Surname</th>");
                    htw.Write("<th style='background-color:#074a86;color:white;'>Name</th>");
                    htw.Write("</tr>");
                   
                    htw.Write("<tr style='background-color:#ffffff;font-weight:bold;text-align:center;'>");
                    htw.Write("<th style='background-color:#074a86;color:white;'>1</th>");
                    htw.Write("<th style='background-color:#074a86;color:white;'>2</th>");
                    htw.Write("<th style='background-color:#074a86;color:white;'>3</th>");
                    htw.Write("<th style='background-color:#074a86;color:white;'>4</th>");
                    htw.Write("<th style='background-color:#074a86;color:white;'>5</th>");
                    htw.Write("<th style='background-color:#074a86;color:white;'>6</th>");
                    htw.Write("<th style='background-color:#074a86;color:white;'>7</th>");
                    htw.Write("<th style='background-color:#074a86;color:white;'>8</th>");
                    htw.Write("<th style='background-color:#074a86;color:white;'>9</th>");
                    htw.Write("<th style='background-color:#074a86;color:white;'>10</th>");
                    htw.Write("<th style='background-color:#074a86;color:white;'>11</th>");
                    htw.Write("<th style='background-color:#074a86;color:white;'>12</th>");
                    htw.Write("<th style='background-color:#074a86;color:white;'>13</th>");
                    htw.Write("<th style='background-color:#074a86;color:white;'>14</th>");
                    htw.Write("<th style='background-color:#074a86;color:white;'>15</th>");
                    htw.Write("</tr>");
                  
                    int rowIndex = 1;
                    foreach (GridViewRow row in OldHabitationgrid.Rows)
                    {
                        htw.Write("<tr>");

                        htw.Write("<td style='text-align:center;'>" + rowIndex + "</td>");
                        htw.Write("<td>" + (row.FindControl("lblDistrict_Name") as Label)?.Text + "</td>");
                        htw.Write("<td>" + (row.FindControl("lblMandal_Name") as Label)?.Text + "</td>");
                        htw.Write("<td>" + (row.FindControl("lblVillage_Name") as Label)?.Text + "</td>");
                        htw.Write("<td>" + (row.FindControl("lblReach") as Label)?.Text + "</td>");
                        htw.Write("<td>" + (row.FindControl("lblUnit") as Label)?.Text + "</td>");
                        htw.Write("<td>" + (row.FindControl("lblAward_No") as Label)?.Text + "</td>");
                        htw.Write("<td style='text-align:center;'>" + (row.FindControl("lblAward_Date") as Label)?.Text + "</td>");
                        htw.Write("<td>" + (row.FindControl("lblSurname") as Label)?.Text + "</td>");
                        htw.Write("<td>" + (row.FindControl("lblFirst_Name") as Label)?.Text + "</td>");
                        htw.Write("<td>" + (row.FindControl("lblRelation_Name") as Label)?.Text + "</td>");
                        htw.Write("<td style='text-align:center;'>" + (row.FindControl("lblExtent_land") as Label)?.Text + "</td>");
                        htw.Write("<td>" + (row.FindControl("lblStructure_Type") as Label)?.Text + "</td>");
                        htw.Write("<td style='text-align:center;'>" + (row.FindControl("lblEligible_ExGratia") as Label)?.Text + "</td>");
                        htw.Write("<td>" + (row.FindControl("lblRemarks") as Label)?.Text + "</td>");

                        htw.Write("</tr>");

                        rowIndex++;
                    }

                    htw.Write("</table>");
                }

                Response.Output.Write(sw.ToString());
                Response.Flush();
                Response.End();
            }
        }



    }
}

