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
using Microsoft.Reporting.WebForms;

namespace APRR_PAPOLAVARAM.Views.Reports
{
    public partial class RRList : System.Web.UI.Page
    {
        sesDropdownBal obj = new sesDropdownBal();
        protected void Page_Load(object sender, EventArgs e)
        {
            {

                try
                {
                    Page.MaintainScrollPositionOnPostBack = true;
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
                            // string habitationid = "";

                            if (portalUser != null)
                            {
                                userId = portalUser.UserID.ToString();
                                //habitationid = portalUser.Habitation_ID.ToString();
                                //hdnhabitationid.Value = habitationid;
                            }
                            // getdata("15", "21", "0");
                            Get_DistrictAnnexureeI();


                        }
                    }
                }
                catch (Exception ex)
                {
                    ex.Message.ToString();
                    //throw ex;
                }
            }
        }

        #region Data Bind Methods
        //Get Districts
        public void Get_DistrictAnnexureeI()
        {
            DataTable dtDistricts = new DataTable();
            try
            {

                dtDistricts = obj.Get_DistrictAnnx1();
                if (dtDistricts.Rows.Count > 0)
                {
                    ddldistricts.DataSource = dtDistricts;
                    ddldistricts.DataTextField = "DistName";
                    ddldistricts.DataValueField = "DistID";
                    ddldistricts.DataBind();
                }
                ddldistricts.Items.Insert(0, new ListItem("---Select---", "0"));
                ddlmandal.Items.Insert(0, new ListItem("---Select---", "0"));
                ddlhabitation.Items.Insert(0, new ListItem("---Select---", "0"));
            }
            catch (Exception ex)
            {
                // throw ex;
                ex.Message.ToString();


            }

        }

        //Mandals
        protected void ddldistricts_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataTable dtMandals = new DataTable();
            try
            {
                ddlmandal.Items.Clear();
                ddlhabitation.Items.Clear();
                dtMandals = obj.Get_MandalAnnx1(ddldistricts.SelectedValue.ToString());
                if (dtMandals.Rows.Count > 0)
                {
                    ddlmandal.DataSource = dtMandals;
                    ddlmandal.DataTextField = "MandalName";
                    ddlmandal.DataValueField = "MandalID";
                    ddlmandal.DataBind();
                }
                ddlmandal.Items.Insert(0, new ListItem("---Select---", "0"));
                ddlhabitation.Items.Insert(0, new ListItem("---Select---", "0"));

            }
            catch (Exception ex)
            {
                throw ex;


            }
        }
        //Villages
        protected void ddlmandal_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataTable dtHabitats = new DataTable();
            try
            {
                ddlhabitation.Items.Clear();

                dtHabitats = obj.Get_Get_HabitatsDetails(ddldistricts.SelectedValue.ToString(), ddlmandal.SelectedValue.ToString());
                if (dtHabitats.Rows.Count > 0)
                {

                    ddlhabitation.DataSource = dtHabitats;
                    ddlhabitation.DataTextField = "HABITATION_NAME";
                    ddlhabitation.DataValueField = "HABITATION_ID";
                    ddlhabitation.DataBind();
                }
                ddlhabitation.Items.Insert(0, new ListItem("---Select---", "0"));

            }
            catch (Exception ex)
            {

                throw ex;
            }
        }


        protected void btncreate_Click(object sender, EventArgs e)
        {

            // getdata("15","21","0");
           // getdata(ddldistricts.SelectedValue.ToString(), ddlmandal.SelectedValue.ToString(), ddlhabitation.SelectedItem.ToString());
            getdata(ddldistricts.SelectedValue.ToString(), ddlmandal.SelectedValue.ToString(), ddlhabitation.SelectedValue.ToString());
        }

        public void getdata(string DistrictID, string MandalID, string habitationtext)
        {
            try
            {
                divdt.Visible = true;
                string strReportName = ""; strReportName = "RRVillagesLists";
                ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Remote;
                ReportViewer1.ServerReport.ReportServerUrl = new Uri(ConfigurationManager.AppSettings["SSRSSERVER"]);
                ReportViewer1.ServerReport.ReportPath = ConfigurationManager.AppSettings["SSRSFOLDER"] + strReportName;
                ReportParameter[] parms = new ReportParameter[3];
                parms[0] = new ReportParameter("DID", DistrictID);
                parms[1] = new ReportParameter("MID", MandalID);
                parms[2] = new ReportParameter("HID", habitationtext);
                this.ReportViewer1.ServerReport.SetParameters(parms);
                this.ReportViewer1.ServerReport.Refresh();
                ReportViewer1.AsyncRendering = false;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        #endregion
    }
}