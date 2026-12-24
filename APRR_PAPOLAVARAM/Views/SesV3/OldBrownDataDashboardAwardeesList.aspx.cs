using APRR_PAPOLAVARAM.Utillities;
using BAL;
using DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace APRR_PAPOLAVARAM.Views.SesV3
{
    public partial class OldBrownDataDashboardAwardeesList : System.Web.UI.Page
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
                        // Bindgrid();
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
                // ddlVillage.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "00"));
                ddlVillage.Items.Insert(0, new ListItem("ALL", ""));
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
                // ddlDistrictName.Items.Insert(0, new ListItem("---Select---", "00"));
                ddlDistrictName.Items.Insert(0, new ListItem("ALL", ""));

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
                ddlMandal.Items.Insert(0, new ListItem("All", ""));
                // ddlMandal.Items.Insert(1, new ListItem("ALL", ""));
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


        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            Bindgrid();
        }

        public void Bindgrid()
        {
            UsersBAL usersBAL = new UsersBAL();
            DataTable dt = usersBAL.GetbrowndataCount(ddlDistrictName.SelectedValue, ddlMandal.SelectedValue, ddlVillage.SelectedValue);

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

      
        //protected void btnexcel_Click(object sender, EventArgs e)
        //{
        //    Response.Clear();
        //    Response.Buffer = true;
        //    Response.Charset = "";
        //    Response.ContentEncoding = System.Text.Encoding.UTF8;
        //    Response.BinaryWrite(System.Text.Encoding.UTF8.GetPreamble());
        //    Response.ContentType = "application/vnd.ms-excel";
        //    Response.AddHeader("content-disposition", "attachment;filename=Repeated List of Awardees in Somasila Project.xls");
        //    using (StringWriter sw = new StringWriter())
        //    {
        //        sw.Write("\uFEFF");
        //        using (HtmlTextWriter hw = new HtmlTextWriter(sw))
        //        {

        //            OldHabitationgrid.RenderControl(hw);
        //            Response.Output.Write(sw.ToString());
        //            Response.Flush();
        //            Response.End();
        //        }
        //    }
        //}



        protected void Habitationgrid_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Sno")
            {
                GridViewRow row = (GridViewRow)((Control)e.CommandSource).NamingContainer;
              
                string duplicateSnos = (row.FindControl("hfDuplicateSnos") as HiddenField).Value;
               
                string snoValue = string.IsNullOrEmpty(duplicateSnos)
                                    ? e.CommandArgument.ToString()
                                    : duplicateSnos;

                hfSno.Value = snoValue;

                BindPopupGrid(snoValue);

                ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", "openPopup();", true);
            }
        }

        protected void Habitationgrid_RowCommand2(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Sno")
            {
                string snoValue = e.CommandArgument.ToString();

                hfSno.Value = snoValue;

                BindPopupGrid(snoValue);

                ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", "openPopup();", true);
            }
        }

        private void BindPopupGrid(string sno)
        {
            UsersBAL usersBAL = new UsersBAL();
            DataTable dt = usersBAL.GetbrowndataView(sno);

            grdPopupData.DataSource = dt;
            grdPopupData.DataBind();
        }


        public override void VerifyRenderingInServerForm(Control control)
        {
            // This is required for GridView export to work
        }

        protected void btnexcel_Click(object sender, EventArgs e)
        {
            Response.Clear();
            Response.Buffer = true;
            Response.ClearContent();
            Response.ClearHeaders();
            Response.Charset = "";

            string FileName = "Repeated List of Awardees in Somasila Project.xls";

            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.ContentType = "application/vnd.ms-excel";
            Response.AddHeader("Content-Disposition", "attachment;filename=" + FileName);

            using (StringWriter sw = new StringWriter())
            {
                using (HtmlTextWriter htw = new HtmlTextWriter(sw))
                {

                    htw.Write("<table border='1' style='border-collapse:collapse;'>");

                    htw.Write("<tr>");
                    htw.Write("<th colspan='15' style='text-align:center; font-size:16px; font-weigth:bold;'>");
                    htw.Write("Repeated List of Awardees in 54 Submerged Villages in Somasila Project");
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
                    htw.Write("<th style='background-color:#074a86;color:white;' rowspan='2'>Repeated S.No</th>");
                    htw.Write("<th style='background-color:#074a86;color:white;' rowspan='2'>Structured Details</th>");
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
                    htw.Write("<th style='background-color:#074a86;color:white;'>16</th>");
                    htw.Write("<th style='background-color:#074a86;color:white;'>17</th>");
                    htw.Write("</tr>");

                    int rowIndex = 1;
                    foreach (GridViewRow row in OldHabitationgrid.Rows)
                    {
                        htw.Write("<tr>");

                        htw.Write("<td style='text-align:center;'>" + (row.FindControl("lblRowNumber") as Label)?.Text + "</td>");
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
                        htw.Write("<td>" + (row.FindControl("hfDuplicateSnos") as HiddenField)?.Value + "</td>");
                        htw.Write("<td>" + (row.FindControl("lblStructureDetails") as Label)?.Text + "</td>");                       
                            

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