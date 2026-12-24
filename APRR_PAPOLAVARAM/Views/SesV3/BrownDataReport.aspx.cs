using BAL;
using DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.IO;
using System.Text.RegularExpressions;
using Microsoft.Reporting.WebForms;


namespace APRR_PAPOLAVARAM.Views.SesV3
{
    public partial class BrownDataReport : System.Web.UI.Page
    {
        sesDropdownBal obj = new sesDropdownBal();
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                string ProjectID = "", DistID = "";
                string RegistrationID = "", PNID = "";
                Page.MaintainScrollPositionOnPostBack = true;
                if (Session["LoginUserName"] == null)
                {
                    Response.Redirect("/APRR/Views/Login.aspx");
                }
                else
                {
                    if (!IsPostBack)
                    {
                        UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
                        if (portalUser != null)
                        {
                            //hfname.Value = portalUser.UserName.ToString();
                            //hfdesignation.Value = portalUser.Designation.ToString();
                            //hfuserid.Value = portalUser.UserID.ToString();
                            //hfrole.Value = portalUser.RoleID.ToString();
                            ProjectID = portalUser.ProjectID.ToString();
                            DistID = portalUser.District_ID.ToString();
                            Get_DistrictMaster();
                        }
                    }

                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }



        public void Get_DistrictMaster()
        {
            DataTable dtDistricts = new DataTable();
            try
            {

                dtDistricts = obj.Get_DistrictMaster();
                if (dtDistricts.Rows.Count > 0)
                {
                    ddlDistrictName.DataSource = dtDistricts;
                    ddlDistrictName.DataTextField = "DistName"; //RRComponentID	RRComponentName
                    ddlDistrictName.DataValueField = "DistID";
                    ddlDistrictName.DataBind();
                }
                ddlDistrictName.Items.Insert(0, new ListItem("---Select---", ""));

            }
            catch (Exception ex)
            {
                // throw ex;
                ex.Message.ToString();


            }
            //dt = obj.Get_RRComponent();
            //grdData1.DataSource = dt;
            //grdData1.DataBind();
        }

        protected void ddlDistrictName_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataTable dtMandals = new DataTable();
            try
            {
                ddlMandal.Items.Clear();
                //ddlVillage.Items.Clear();
                ddlHabitation.Items.Clear();
                dtMandals = obj.Get_MandalMaster(ddlDistrictName.SelectedValue.ToString());
                if (dtMandals.Rows.Count > 0)
                {
                    ddlMandal.DataSource = dtMandals;
                    ddlMandal.DataTextField = "MandalName";
                    ddlMandal.DataValueField = "MandalID";
                    ddlMandal.DataBind();
                }
                ddlMandal.Items.Insert(0, new ListItem("---Select---", ""));
                ddlHabitation.Items.Insert(0, new ListItem("---Select---", ""));

            }
            catch (Exception ex)
            {
                throw ex;


            }
        }

        protected void ddlMandal_SelectedIndexChanged(object sender, EventArgs e)
        {
            
            DataTable dthab = new DataTable();
            try
            {
                ddlHabitation.Items.Clear();
                dthab = obj.Get_HabitationMaster(ddlDistrictName.SelectedValue.ToString(), ddlMandal.SelectedValue.ToString());
                if (dthab.Rows.Count > 0)
                {

                    ddlHabitation.DataSource = dthab;
                    ddlHabitation.DataTextField = "HABITATION_NAME";
                    ddlHabitation.DataValueField = "HABITATION_ID";
                    ddlHabitation.DataBind();
                }
                ddlHabitation.Items.Insert(0, new ListItem("---Select---", ""));

            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        protected void btnDetails_Click(object sender, EventArgs e)
        {

            // getdata("15","21","1522038","Dharmatallagudem");
            //getdata();
            getdata(ddlDistrictName.SelectedValue, ddlMandal.SelectedValue, ddlHabitation.SelectedItem.Text);

        }

        public void getdata(string did, string mid, string HabitationName)
        //public void getdata()
        {
            try
            {
                divdt.Visible = true;
                // string strReportName = ""; strReportName = "SESDataReport";
                string strReportName = ""; strReportName = "BrownDataReport";
                ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Remote;
                ReportViewer1.ServerReport.ReportServerUrl = new Uri(ConfigurationManager.AppSettings["SSRSSERVER"]);
                ReportViewer1.ServerReport.ReportPath = ConfigurationManager.AppSettings["SSRSFOLDER"] + strReportName;
                ReportParameter[] parms = new ReportParameter[3];
                //parms[0] = new ReportParameter("DistrictID", did);
                //parms[1] = new ReportParameter("MandalID", mid);              
                //parms[2] = new ReportParameter("HabitationName", HabitationName);
                //parms[0] = new ReportParameter("did", "0");
                //parms[1] = new ReportParameter("mid", "0");
                //parms[2] = new ReportParameter("HabitationName", "0");

                parms[0] = new ReportParameter("did", did);
                parms[1] = new ReportParameter("mid", mid);
                parms[2] = new ReportParameter("HabitationName", HabitationName);

                this.ReportViewer1.ServerReport.SetParameters(parms);
                this.ReportViewer1.ServerReport.Refresh();
                ReportViewer1.AsyncRendering = false;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


    }
}