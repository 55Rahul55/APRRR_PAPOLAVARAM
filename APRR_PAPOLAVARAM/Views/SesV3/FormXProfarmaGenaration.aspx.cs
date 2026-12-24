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
using System.Configuration;
using Microsoft.Reporting.WebForms;
using System.IO;

namespace APRR_PAPOLAVARAM.Views.SesV3
{
    public partial class FormXProfarmaGenaration : System.Web.UI.Page
    {
        SchemeAprrovalBAL aprrovalBAL = new SchemeAprrovalBAL();
        protected void Page_Load(object sender, EventArgs e)

        {
            try
            {
                Page.MaintainScrollPositionOnPostBack = true;
                if (Session["LoginUserName"] == null)
                {
                    // Response.Redirect("/APRR/Views/Login.aspx");
                    Response.Redirect("/APRRPACK/Views/Login.aspx");
                }
                else
                {
                    if (!IsPostBack)
                    {

                        UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
                        //string ProjectID = "", DistID = "";

                        string DistID = "", ProjectID = "", RequisitionNo = "", PNID = "", DDID = "";


                        if (portalUser != null)
                        {
                            hfuserid.Value = portalUser.UserID.ToString();
                            hfrole.Value = portalUser.RoleID.ToString();
                            //  ProjectID = portalUser.UserID.ToString();
                            hdndistid.Value = portalUser.District_ID.Trim();
                            Binddistricts();
                        }
                        //BindProjects();

                        //         getdata(Distid,
                        //ddlProjectName.SelectedValue.ToString(),
                        //ddlReqNo.SelectedValue.ToString(),
                        //ddlPN.SelectedValue.ToString(),
                        //ddlDDID.SelectedValue.ToString(),
                        //ddlsurveyno.SelectedValue.ToString(),
                        //ddlaward.SelectedValue.ToString(),
                        //rbtnlstAGNonAG.SelectedValue.ToString());
                       // getdata();
                    }
                }
            }
            catch (Exception)
            {

                throw;
            }
        }


        public void Binddistricts()
        {
            DataTable dtDistricts = new DataTable();
            try
            {

                dtDistricts = aprrovalBAL.Get_DistrictMaster();
                if (dtDistricts.Rows.Count > 0)
                {
                    ddlDistrict.DataSource = dtDistricts;
                    ddlDistrict.DataTextField = "DistName";
                    ddlDistrict.DataValueField = "DistID";
                    ddlDistrict.DataBind();
                }
                ddlDistrict.Items.Insert(0, new ListItem("---Select---", "00"));


            }
            catch (Exception ex)
            {
                // throw ex;
                ex.Message.ToString();


            }

        }

        public void Bindmandals()
        {
            DataTable dtMandals = new DataTable();
            try
            {

                dtMandals = aprrovalBAL.Get_MandalMaster(ddlDistrict.SelectedValue.ToString());
                ddlMandal.Items.Clear();
                if (dtMandals.Rows.Count > 0)
                {
                    ddlMandal.DataSource = dtMandals;
                    ddlMandal.DataTextField = "MandalName";
                    ddlMandal.DataValueField = "MandalID";
                    ddlMandal.DataBind();
                }
                ddlMandal.Items.Insert(0, new ListItem("---Select---", "00"));


            }
            catch (Exception ex)
            {
                throw ex;


            }

        }

        public void Bindvillages()
        {
            DataTable dtvillages = new DataTable();
            try
            {

                dtvillages = aprrovalBAL.Get_VillageMaster(ddlDistrict.SelectedValue.ToString(), ddlMandal.SelectedValue.ToString());
                ddlVillage.Items.Clear();
                if (dtvillages.Rows.Count > 0)
                {

                    ddlVillage.DataSource = dtvillages;
                    ddlVillage.DataTextField = "VillageName";
                    ddlVillage.DataValueField = "VillageID";
                    ddlVillage.DataBind();
                }
                ddlVillage.Items.Insert(0, new ListItem("---Select---", "00"));


            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public void BindHabitations()
        {
            DataTable dtvillages = new DataTable();
            try
            {

                //dtvillages = aprrovalBAL.Get_HabitationMaster(ddlDistrict.SelectedValue.ToString(), ddlMandal.SelectedValue.ToString(), ddlVillage.SelectedValue.ToString());
                //ddlHabitation.Items.Clear();
                //if (dtvillages.Rows.Count > 0)
                //{

                //    ddlHabitation.DataSource = dtvillages;
                //    ddlHabitation.DataTextField = "HABITATION_NAME";
                //    ddlHabitation.DataValueField = "HABITATION_ID";
                //    ddlHabitation.DataBind();
                //}
                ddlHabitation.Items.Clear();
                ddlHabitation.Items.Insert(0, new ListItem("---Select---", "00"));

            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        //public void getdata(string did, string ProjectID, string RequisitionNo, string PIN, string DDID, string Land_Parcel_SurveyNo, string AwardNo, string Type)
        public void getdata()
        {
            try
            {
                //(@did ,@ProjectID ,@RequisitionNo ,@PIN ,@DDID , @Land_Parcel_SurveyNo ,@AwardNo)

                divdt.Visible = true;
                string strReportName = ""; strReportName = "XForm";
                ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Remote;
                ReportViewer1.ServerReport.ReportServerUrl = new Uri(ConfigurationManager.AppSettings["SSRSSERVER"]);
                ReportViewer1.ServerReport.ReportPath = ConfigurationManager.AppSettings["SSRSFOLDER"] + strReportName;
                //ReportParameter[] parms = new ReportParameter[8];
                //parms[0] = new ReportParameter("did", did);
                //parms[1] = new ReportParameter("ProjectID", ProjectID);
                //parms[2] = new ReportParameter("RequisitionNo", RequisitionNo);
                //parms[3] = new ReportParameter("PIN", PIN);
                //parms[4] = new ReportParameter("DDID", DDID);
                //parms[5] = new ReportParameter("Land_Parcel_SurveyNo", Land_Parcel_SurveyNo);
                //parms[6] = new ReportParameter("AwardNo", AwardNo);
                //parms[7] = new ReportParameter("Type", Type);
                //this.ReportViewer1.ServerReport.SetParameters(parms);
                this.ReportViewer1.ServerReport.Refresh();
                ReportViewer1.AsyncRendering = false;
                // h1report.InnerText = "Test Report";// + " Report";
               // ExportPDF(ReportViewer1, "PDF", "X Form");

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void ddlDistrict_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlDistrict.SelectedValue.ToString() != "00")
            {
                Bindmandals();
            }
            else
            {
                divdt.Visible = false;
            }
        }
        protected void ddlMandal_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlDistrict.SelectedValue.ToString() != "00" && ddlMandal.SelectedValue != "00")
            {
              
                Bindvillages();

            }

        }

        protected void ddlVillage_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlDistrict.SelectedValue.ToString() != "00" && ddlMandal.SelectedValue != "00" && ddlVillage.SelectedValue.ToString() != "00")
            {
              
                BindHabitations();

            }
        }

        protected void ddlawardee_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void ddlHabitation_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}