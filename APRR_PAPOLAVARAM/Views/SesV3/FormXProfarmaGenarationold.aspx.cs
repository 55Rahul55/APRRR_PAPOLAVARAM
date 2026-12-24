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
    public partial class FormXProfarmaGenarationold : System.Web.UI.Page
    {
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
                        }
                        BindProjects();



                    }
                }
            }
            catch (Exception)
            {

                throw;
            }
        }

        public void BindProjects()
        {
            try
            {
                Appendix1Bal objbal = new Appendix1Bal();

                DataTable dtDist = new DataTable();
                ddlProjectName.Items.Clear();

                UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];

                if (portalUser != null)
                {
                    dtDist = objbal.GetProjectsAwardFormIXLandAquasition(hfuserid.Value.Trim(), portalUser.District_ID.Trim());
                    if (dtDist.Rows.Count > 0)
                    {
                        ddlProjectName.DataSource = dtDist;
                        ddlProjectName.DataTextField = "Project_Name"; //ProjectID,UPPER(Project_Name) AS Project_Name
                        ddlProjectName.DataValueField = "ProjectID";
                        ddlProjectName.DataBind();
                    }
                }
                ddlProjectName.Items.Insert(0, new ListItem("Select", "00"));


            }
            catch (Exception)
            {

                throw;
            }
        }

        public void BindReqNo()
        {
            try
            {
                Appendix1Bal objbal = new Appendix1Bal();

                DataTable dtDist = new DataTable();
                ddlReqNo.Items.Clear();

                UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];

                if (portalUser != null)
                {
                    dtDist = objbal.GetRequisitionNoAwardFormIXLandAquasition(ddlProjectName.SelectedValue.Trim(), hfuserid.Value.Trim(), portalUser.District_ID.Trim());
                    if (dtDist.Rows.Count > 0)
                    {
                        ddlReqNo.DataSource = dtDist;
                        ddlReqNo.DataTextField = "Registration_ID"; //ProjectID,UPPER(Project_Name) AS Project_Name
                        ddlReqNo.DataValueField = "Registration_ID";
                        ddlReqNo.DataBind();
                    }
                }
                ddlReqNo.Items.Insert(0, new ListItem("Select", "00"));


            }
            catch (Exception)
            {

                throw;
            }
        }

        public void BindPNID()
        {
            try
            {
                Appendix1Bal objbal = new Appendix1Bal();

                DataTable dtDist = new DataTable();
                ddlPN.Items.Clear();

                UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];

                if (portalUser != null)
                {
                    dtDist = objbal.GetPNIDAwardFormIXLandAquasition(hfuserid.Value.Trim(), ddlReqNo.SelectedValue.Trim(), portalUser.District_ID.Trim());
                    if (dtDist.Rows.Count > 0)
                    {
                        ddlPN.DataSource = dtDist;
                        ddlPN.DataTextField = "PNID"; //ProjectID,UPPER(Project_Name) AS Project_Name
                        ddlPN.DataValueField = "PNID";
                        ddlPN.DataBind();
                    }
                }
                ddlPN.Items.Insert(0, new ListItem("Select", "00"));


            }
            catch (Exception)
            {

                throw;
            }
        }

        public void BindDDID()
        {
            try
            {
                Appendix1Bal objbal = new Appendix1Bal();

                DataTable dtDist = new DataTable();
                ddlDDID.Items.Clear();

                UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];

                if (portalUser != null)
                {
                    dtDist = objbal.GetDDFormIXLandAquasition(portalUser.District_ID.Trim(), ddlProjectName.SelectedValue.Trim(), ddlReqNo.SelectedValue.Trim(),
                                                        ddlPN.SelectedValue.Trim());
                    if (dtDist.Rows.Count > 0)
                    {
                        ddlDDID.DataSource = dtDist;
                        ddlDDID.DataTextField = "DDID"; //ProjectID,UPPER(Project_Name) AS Project_Name
                        ddlDDID.DataValueField = "DDID";
                        ddlDDID.DataBind();
                    }
                }
                ddlDDID.Items.Insert(0, new ListItem("Select", "00"));


            }
            catch (Exception)
            {

                throw;
            }
        }

        public void BindAwards()
        {
            //UsersBAL ubal = new UsersBAL();
            Appendix1Bal objbal = new Appendix1Bal();
            string did = hdndistid.Value;
            string pid = ddlProjectName.SelectedValue.ToString();
            string Appid = ddlReqNo.SelectedValue.ToString();
            string PNID = ddlPN.SelectedValue.ToString();
            string DDID = ddlDDID.SelectedValue.ToString();
            string Type = rbtnlstAGNonAG.SelectedValue.ToString();
            DataSet adt = objbal.GetAwardNoLandAquasition(did, pid, Appid, PNID, DDID, Type);
            ddlaward.Items.Clear();
            if (adt.Tables[0].Rows.Count > 0)
            {
                ddlaward.DataSource = adt.Tables[0];
                ddlaward.DataTextField = "Award_No"; //ProjectID,UPPER(Project_Name) AS Project_Name
                ddlaward.DataValueField = "Award_No";
                ddlaward.DataBind();
            }
            ddlaward.Items.Insert(0, new ListItem("Select", "00"));
        }

        public void BindSurveys()
        {
            //UsersBAL ubal = new UsersBAL();
            Appendix1Bal objbal = new Appendix1Bal();
            string did = hdndistid.Value;
            string pid = ddlProjectName.SelectedValue.ToString();
            string Appid = ddlReqNo.SelectedValue.ToString();
            string PNID = ddlPN.SelectedValue.ToString();
            string DDID = ddlDDID.SelectedValue.ToString();
            string Aid = ddlaward.SelectedValue.ToString();
            string agtype = rbtnlstAGNonAG.SelectedValue.ToString();
            DataSet adt = objbal.GetSurveyNoLandAquasition(did, pid, Appid, PNID, DDID, Aid, agtype);
            ddlsurveyno.Items.Clear();
            if (adt.Tables[0].Rows.Count > 0)
            {
                ddlsurveyno.DataSource = adt.Tables[0];
                ddlsurveyno.DataTextField = "value"; //ProjectID,UPPER(Project_Name) AS Project_Name
                ddlsurveyno.DataValueField = "value";
                ddlsurveyno.DataBind();
            }
            ddlsurveyno.Items.Insert(0, new ListItem("Select", "00"));
        }

        protected void ddlProjectName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlProjectName.SelectedValue.ToString() != "00")
            {
                BindReqNo();
                ddlPN.Items.Clear();
                ddlDDID.Items.Clear();
                ddlaward.Items.Clear();
                ddlsurveyno.Items.Clear();
                ddlDDID.Items.Clear();
                divdt.Visible = false;
                //pnlform.Visible = false;
            }
            else
            {
                ddlReqNo.Items.Clear();
                ddlPN.Items.Clear();
                ddlDDID.Items.Clear();
                ddlaward.Items.Clear();
                ddlsurveyno.Items.Clear();
                divdt.Visible = false;
                //pnlform.Visible = false;
            }

        }

        protected void ddlReqNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlProjectName.SelectedValue.ToString() != "00" && ddlReqNo.SelectedValue.ToString() != "00")
            {
                BindPNID();
                ddlDDID.Items.Clear();
                ddlaward.Items.Clear();
                ddlsurveyno.Items.Clear();
                divdt.Visible = false;
                // pnlform.Visible = false;
            }
        }

        protected void ddlPN_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlProjectName.SelectedValue.ToString() != "00" && ddlReqNo.SelectedValue.ToString() != "00" && ddlPN.SelectedValue.ToString() != "00")
            {
                BindDDID();

                ddlaward.Items.Clear();
                ddlsurveyno.Items.Clear();
                divdt.Visible = false;
                //pnlform.Visible = false;

            }
        }

        protected void ddlDDID_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlProjectName.SelectedValue.ToString() != "00" && ddlReqNo.SelectedValue.ToString() != "00" && ddlPN.SelectedValue.ToString() != "00" && ddlDDID.SelectedValue.ToString() != "00")
            {
                BindAwards();

                ddlsurveyno.Items.Clear();
                divdt.Visible = false;
                // pnlform.Visible = false;

            }
        }

        protected void ddlaward_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (ddlProjectName.SelectedValue.ToString() != "00" && ddlReqNo.SelectedValue.ToString() != "00" && ddlPN.SelectedValue.ToString() != "00" && ddlDDID.SelectedValue.ToString() != "00" && ddlaward.SelectedValue.ToString() != "00")
                {
                    BindSurveys();
                    divdt.Visible = false;
                    //pnlform.Visible = false;
                }
            }
            catch (Exception)
            {

                throw;
            }
        }

        protected void ddlsurveyno_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (ddlProjectName.SelectedValue.ToString() != "00" && ddlReqNo.SelectedValue.ToString() != "00" && ddlPN.SelectedValue.ToString() != "00" && ddlDDID.SelectedValue.ToString() != "00" && ddlaward.SelectedValue.ToString() != "00" && ddlsurveyno.SelectedValue.ToString() != "00")
                {
                    // BindData();
                }
            }
            catch (Exception)
            {

                throw;
            }
        }

        protected void rbtnlstAGNonAG_SelectedIndexChanged(object sender, EventArgs e)
        {
            ddlProjectName.ClearSelection();
            ddlReqNo.Items.Clear();
            ddlPN.Items.Clear();
            ddlDDID.Items.Clear();
            ddlaward.Items.Clear();
            ddlsurveyno.Items.Clear();
            ddlDDID.Items.Clear();
            divdt.Visible = false;
        }

        public void getdata(string did, string ProjectID, string RequisitionNo, string PIN, string DDID, string Land_Parcel_SurveyNo, string AwardNo, string Type)
        {
            try
            {
                //(@did ,@ProjectID ,@RequisitionNo ,@PIN ,@DDID , @Land_Parcel_SurveyNo ,@AwardNo)

                divdt.Visible = true;
                string strReportName = ""; strReportName = "XForm";
                ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Remote;
                ReportViewer1.ServerReport.ReportServerUrl = new Uri(ConfigurationManager.AppSettings["SSRSSERVER"]);
                ReportViewer1.ServerReport.ReportPath = ConfigurationManager.AppSettings["SSRSFOLDER"] + strReportName;
                ReportParameter[] parms = new ReportParameter[8];
                parms[0] = new ReportParameter("did", did);
                parms[1] = new ReportParameter("ProjectID", ProjectID);
                parms[2] = new ReportParameter("RequisitionNo", RequisitionNo);
                parms[3] = new ReportParameter("PIN", PIN);
                parms[4] = new ReportParameter("DDID", DDID);
                parms[5] = new ReportParameter("Land_Parcel_SurveyNo", Land_Parcel_SurveyNo);
                parms[6] = new ReportParameter("AwardNo", AwardNo);
                parms[7] = new ReportParameter("Type", Type);
                this.ReportViewer1.ServerReport.SetParameters(parms);
                this.ReportViewer1.ServerReport.Refresh();
                ReportViewer1.AsyncRendering = false;
                // h1report.InnerText = "Test Report";// + " Report";
                ExportPDF(ReportViewer1, "PDF", "X Form");

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public bool ExportPDF(ReportViewer viewer, string exportType, string reportsTitle)

        {

            try

            {

                Warning[] warnings = null;

                string[] streamIds = null;

                string mimeType = string.Empty;

                string encoding = string.Empty;

                string extension = string.Empty;

                string filetype = string.Empty;

                // just gets the Report title... make your own method

                //ReportViewer needs a specific type (not always the same as the extension)



                filetype = exportType == "PDF" ? "PDF" : exportType;

                byte[] bytes = viewer.ServerReport.Render(filetype, null, // deviceinfo not needed for csv

                out mimeType, out encoding, out extension, out streamIds, out warnings);

                //System.Web.HttpContext.Current.Response.Buffer = true;

                //System.Web.HttpContext.Current.Response.Clear();

                //System.Web.HttpContext.Current.Response.ContentType = mimeType;

                //System.Web.HttpContext.Current.Response.AddHeader("content-disposition", "attachment;filename=" + reportsTitle + "." + exportType);

                //System.Web.HttpContext.Current.Response.BinaryWrite(bytes);
                string path = ConfigurationManager.AppSettings["APRRDDEntryDOC"].ToString() + "\\" + ddlPN.SelectedValue.ToString() + "\\" + ddlDDID.SelectedValue.ToString() + "\\";

                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }

                FileStream fs = new FileStream(path + "//" + ddlaward.SelectedValue.ToString() + ".PDF", FileMode.OpenOrCreate);



                fs.Write(bytes, 0, bytes.Length);

                fs.Close();



                // System.Web.HttpContext.Current.Response.Flush();

                // System.Web.HttpContext.Current.Response.End();

            }

            catch (Exception ex)

            {

            }

            return true;

        }

        protected void btnGenerate_Click(object sender, EventArgs e)
        {
            try
            {
                string Distid = string.Empty;

                UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
                Distid = portalUser.District_ID.ToString();

                getdata(Distid,
                ddlProjectName.SelectedValue.ToString(),
                ddlReqNo.SelectedValue.ToString(),
                ddlPN.SelectedValue.ToString(),
                ddlDDID.SelectedValue.ToString(),
                ddlsurveyno.SelectedValue.ToString(),
                ddlaward.SelectedValue.ToString(),
                rbtnlstAGNonAG.SelectedValue.ToString());


            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

    }
}