using APRR_PAPOLAVARAM.Utillities;
using BAL;
using DAL;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace APRR_PAPOLAVARAM.Views.SesV3
{
    public partial class PASchemeApproval : System.Web.UI.Page
    {
        SchemeAprrovalBAL aprrovalBAL = new SchemeAprrovalBAL();
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                string ProjectID = "";
                string userId = "", distid = "", mandalid = "", villageid = "";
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
                            hfname.Value = portalUser.UserName.ToString();
                            hfdesignation.Value = portalUser.Designation.ToString();
                            hfuserid.Value = portalUser.UserID.ToString();
                            hfrole.Value = portalUser.RoleID.ToString();
                            ProjectID = portalUser.ProjectID.ToString();
                            distid = portalUser.District_ID.ToString();
                            //BindProjects(hfuserid.Value);
                        }
                        Bindtoken();
                        Binddistricts();
                        ddlDistrict.Items.FindByValue(distid).Selected = true;
                        Bindmandals();
                       // ddlMandal.Items.FindByValue(mandalid).Selected = true;
                       // Bindvillages();
                        //ddlVillage.Items.FindByValue(villageid).Selected = true;
                        //BindHabitations();
                    }

                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public void Bindtoken()
        {
            SignBAL sbal = new SignBAL();
            UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];

            if (portalUser.Sign_Flag == "Y")
            {
                hfSignEnable.Value = "Y";
            }
            else
            {
                hfSignEnable.Value = "N";
            }
            //  hfSignEnable.Value = ConfigurationManager.AppSettings["SignEnable"].ToString();
            DataTable dt = sbal.ValidateSign(hfuserid.Value, "");
            if (dt.Rows.Count > 0)
            {
                hdntokentype.Value = dt.Rows[0]["TokenType"].ToString();
            }
            else
            {
                hdntokentype.Value = "";
            }
        }

        #region bindings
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

                dtvillages = aprrovalBAL.Get_HabitationMaster(ddlDistrict.SelectedValue.ToString(), ddlMandal.SelectedValue.ToString(), ddlVillage.SelectedValue.ToString());
                ddlHabitation.Items.Clear();
                if (dtvillages.Rows.Count > 0)
                {

                    ddlHabitation.DataSource = dtvillages;
                    ddlHabitation.DataTextField = "HABITATION_NAME";
                    ddlHabitation.DataValueField = "HABITATION_ID";
                    ddlHabitation.DataBind();
                }
                ddlHabitation.Items.Insert(0, new ListItem("---Select---", "00"));

            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public string savefile(FileUpload file, string filety)
        {
            string dt = DateTime.Now.ToString("dd_MM_yyyy_hh_mm_ss_tt");
            string pathsave = string.Empty;
            string path = ConfigurationManager.AppSettings["APRRSchemaDocs"] + ddlDistrict.SelectedItem.Text.Trim() + "\\" + ddlMandal.SelectedItem.Text + "\\" + ddlVillage.SelectedItem.Text + "\\"+ddlHabitation.SelectedItem.Text+"\\";
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }

            string fileName = string.Empty;
            if (file.FileName != "")
            {
                fileName = Path.GetFileName(file.FileName);
                string ext = Path.GetFileNameWithoutExtension(file.FileName);
                string ty = Path.GetExtension(file.FileName);
                String ret = Regex.Replace(ext.Trim(), "[^A-Za-z0-9_. ]+", "");


                pathsave = path + "\\" + filety + "_" + ret + dt + ty;
                file.SaveAs(pathsave);
            }

            return pathsave;

        }

        public void Bindremarks()
        {
            DataSet dt = aprrovalBAL.GetPARemarks(ddlDistrict.SelectedValue.ToString(), ddlMandal.SelectedValue.ToString(), ddlVillage.SelectedValue.ToString(),ddlHabitation.SelectedValue.ToString());
            if (dt.Tables[0].Rows.Count > 0)
            {
                string dynamictag = string.Empty;
                if (hdnstatus.Value == "6")
                {
                    foreach (DataRow dr in dt.Tables[0].Rows)
                    {
                        if (dr["Remarks"].ToString() != "")
                        {


                            if (dr["Role"].ToString() == "COL-reject")
                            {
                                dynamictag = dynamictag + "<div> <div class='row m-0' style='overflow:auto;height:267px'> <div class='col-md-12'> <p class='m-0 green'>" + dr["Remarks"].ToString() + "</p>" +
                                                          "<p class='m-0'><b>Date:</b> " + dr["Status_Date"].ToString() + "</p>" +
                                                      "</div> <div class='col-md-12'> <div class='hero-image1'>  <p class='m-0'>" + dr["Name"].ToString() + "</p>" +
                                                              "<p class='m-0'>(" + dr["Designation_ID"].ToString() + ")</p> <img src='../../Images/digitally-signed.png' />" +
                                                          "</div> </div> </div> </div> <hr />";
                                break;
                            }
                            else
                            {
                                dynamictag = dynamictag + "<div> <div class='row m-0' style='overflow:auto;height:267px'> <div class='col-md-12'> <p class='m-0 green'>" + dr["Remarks"].ToString() + "</p>" +
                                                         "<p class='m-0'><b>Date:</b> " + dr["Status_Date"].ToString() + "</p>" +
                                                     "</div> <div class='col-md-12'> <div class='hero-image1'>  <p class='m-0'>" + dr["Name"].ToString() + "</p>" +
                                                             "<p class='m-0'>(" + dr["Designation_ID"].ToString() + ")</p> <img src='../../Images/digitally-signed.png' />" +
                                                         "</div> </div> </div> </div> <hr />";

                            }
                        }
                    }
                }
                else if (hdnstatus.Value == "31" || hdnstatus.Value == "3")
                {
                    foreach (DataRow dr in dt.Tables[0].Rows)
                    {
                        if (dr["Remarks"].ToString() != "")
                        {


                            if (dr["Role"].ToString() == "PAP")
                            {
                                dynamictag = dynamictag + "<div> <div class='row m-0' style='overflow:auto;height:267px'> <div class='col-md-12'> <p class='m-0 green'>" + dr["Remarks"].ToString() + "</p>" +
                                                          "<p class='m-0'><b>Date:</b> " + dr["Status_Date"].ToString() + "</p>" +
                                                      "</div> <div class='col-md-12'> <div class='hero-image1'>  <p class='m-0'>" + dr["Name"].ToString() + "</p>" +
                                                              "<p class='m-0'>(" + dr["Designation_ID"].ToString() + ")</p> <img src='../../Images/digitally-signed.png' />" +
                                                          "</div> </div> </div> </div> <hr />";
                                break;
                            }
                            else
                            {
                                dynamictag = dynamictag + "<div> <div class='row m-0' style='overflow:auto;height:267px'> <div class='col-md-12'> <p class='m-0 green'>" + dr["Remarks"].ToString() + "</p>" +
                                                         "<p class='m-0'><b>Date:</b> " + dr["Status_Date"].ToString() + "</p>" +
                                                     "</div> <div class='col-md-12'> <div class='hero-image1'>  <p class='m-0'>" + dr["Name"].ToString() + "</p>" +
                                                             "<p class='m-0'>(" + dr["Designation_ID"].ToString() + ")</p> <img src='../../Images/digitally-signed.png' />" +
                                                         "</div> </div> </div> </div> <hr />";
                              
                            }
                        }
                    }
                }
                else if (hdnstatus.Value == "32" || hdnstatus.Value == "5")
                {
                    foreach (DataRow dr in dt.Tables[0].Rows)
                    {
                        if (dr["Remarks"].ToString() != "")
                        {


                            if (dr["Role"].ToString() == "PAP-return")
                            {
                                dynamictag = dynamictag + "<div> <div class='row m-0' style='overflow:auto;height:267px'> <div class='col-md-12'> <p class='m-0 green'>" + dr["Remarks"].ToString() + "</p>" +
                                                          "<p class='m-0'><b>Date:</b> " + dr["Status_Date"].ToString() + "</p>" +
                                                      "</div> <div class='col-md-12'> <div class='hero-image1'>  <p class='m-0'>" + dr["Name"].ToString() + "</p>" +
                                                              "<p class='m-0'>(" + dr["Designation_ID"].ToString() + ")</p> <img src='../../Images/digitally-signed.png' />" +
                                                          "</div> </div> </div> </div> <hr />";
                                break;
                            }
                            else
                            {
                                dynamictag = dynamictag + "<div> <div class='row m-0' style='overflow:auto;height:267px'> <div class='col-md-12'> <p class='m-0 green'>" + dr["Remarks"].ToString() + "</p>" +
                                                         "<p class='m-0'><b>Date:</b> " + dr["Status_Date"].ToString() + "</p>" +
                                                     "</div> <div class='col-md-12'> <div class='hero-image1'>  <p class='m-0'>" + dr["Name"].ToString() + "</p>" +
                                                             "<p class='m-0'>(" + dr["Designation_ID"].ToString() + ")</p> <img src='../../Images/digitally-signed.png' />" +
                                                         "</div> </div> </div> </div> <hr />";
                               
                            }
                        }
                    }
                }
                else if (hdnstatus.Value == "4")
                {
                    foreach (DataRow dr in dt.Tables[0].Rows)
                    {
                        if (dr["Remarks"].ToString() != "")
                        {


                            if (dr["Role"].ToString() == "PAP-reject")
                            {
                                dynamictag = dynamictag + "<div> <div class='row m-0' style='overflow:auto;height:267px'> <div class='col-md-12'> <p class='m-0 green'>" + dr["Remarks"].ToString() + "</p>" +
                                                          "<p class='m-0'><b>Date:</b> " + dr["Status_Date"].ToString() + "</p>" +
                                                      "</div> <div class='col-md-12'> <div class='hero-image1'>  <p class='m-0'>" + dr["Name"].ToString() + "</p>" +
                                                              "<p class='m-0'>(" + dr["Designation_ID"].ToString() + ")</p> <img src='../../Images/digitally-signed.png' />" +
                                                          "</div> </div> </div> </div> <hr />";
                                break;
                            }
                            else
                            {
                                dynamictag = dynamictag + "<div> <div class='row m-0' style='overflow:auto;height:267px'> <div class='col-md-12'> <p class='m-0 green'>" + dr["Remarks"].ToString() + "</p>" +
                                                         "<p class='m-0'><b>Date:</b> " + dr["Status_Date"].ToString() + "</p>" +
                                                     "</div> <div class='col-md-12'> <div class='hero-image1'>  <p class='m-0'>" + dr["Name"].ToString() + "</p>" +
                                                             "<p class='m-0'>(" + dr["Designation_ID"].ToString() + ")</p> <img src='../../Images/digitally-signed.png' />" +
                                                         "</div> </div> </div> </div> <hr />";
                               
                            }
                        }
                    }
                   
                }

              
                liremarks.Text = dynamictag;
            }
        }
        public void BindUploads()
        {
            Appendix1Bal abal = new Appendix1Bal();
            DataSet dt = aprrovalBAL.GetScheme(ddlDistrict.SelectedValue.ToString(), ddlMandal.SelectedValue.ToString(), ddlVillage.SelectedValue.ToString(),ddlHabitation.SelectedValue.ToString());
            if (dt.Tables[0].Rows.Count > 0)
            {
                hdnstatus.Value = dt.Tables[0].Rows[0]["PA_Status"].ToString();
                Bindremarks();
               
                if (dt.Tables[0].Rows[0]["PA_Status"].ToString() == "5" || dt.Tables[0].Rows[0]["PA_Status"].ToString() == "4" || dt.Tables[0].Rows[0]["PA_Status"].ToString() == "31")
                {
                    if (dt.Tables[0].Rows[0]["PA_Status"].ToString() == "5")
                    {
                        pnlgramsabha.Visible = true;
                    }
                    else
                    {
                        pnlgramsabha.Visible = false;
                    }
                    hy_rr_scheme.Visible = true;
                    file_rr_scheme.Visible = false;
                    hy_gram_Resolution.Visible = true;
                    file_gramsabha_Resolution.Visible = false;
                    hy_rr_scheme.NavigateUrl = "~/Views/AppendixDocuments.aspx?" + QStringEncDecrypt.Encrypt("col=" + dt.Tables[0].Rows[0]["Draft_RR_Scheme_Path"].ToString());
                    hy_gram_Resolution.NavigateUrl = "~/Views/AppendixDocuments.aspx?" + QStringEncDecrypt.Encrypt("col=" + dt.Tables[0].Rows[0]["Gramasabha_Resolution_Path"].ToString());
                    hyScheme_Tables.Visible = true;
                    hyScheme_Tables.NavigateUrl = "~/Views/AppendixDocuments.aspx?" + QStringEncDecrypt.Encrypt("col=" + dt.Tables[0].Rows[0]["Scheme_tables"].ToString());
                    hyScheme_Proforma.Visible = true;
                    hyScheme_Proforma.NavigateUrl = "~/Views/AppendixDocuments.aspx?" + QStringEncDecrypt.Encrypt("col=" + dt.Tables[0].Rows[0]["Scheme_Proforma"].ToString());
                    hyAnnexure_I.Visible = true;
                    hyAnnexure_I.NavigateUrl = "~/Views/AppendixDocuments.aspx?" + QStringEncDecrypt.Encrypt("col=" + dt.Tables[0].Rows[0]["Annexure_1"].ToString());
                    hyAnnexure_II.Visible = true;
                    hyAnnexure_II.NavigateUrl = "~/Views/AppendixDocuments.aspx?" + QStringEncDecrypt.Encrypt("col=" + dt.Tables[0].Rows[0]["Annexure_2"].ToString());
                    hyAnnexure_III.Visible = true;
                    hyAnnexure_III.NavigateUrl = "~/Views/AppendixDocuments.aspx?" + QStringEncDecrypt.Encrypt("col=" + dt.Tables[0].Rows[0]["Annexure_3"].ToString());
                    hyAnnexure_IV.Visible = true;
                    hyAnnexure_IV.NavigateUrl = "~/Views/AppendixDocuments.aspx?" + QStringEncDecrypt.Encrypt("col=" + dt.Tables[0].Rows[0]["Annexure_4"].ToString());
                    hyAnnexure_V.Visible = true;
                    hyAnnexure_V.NavigateUrl = "~/Views/AppendixDocuments.aspx?" + QStringEncDecrypt.Encrypt("col=" + dt.Tables[0].Rows[0]["Annexure_5"].ToString());
                    hyAnnexure_VI.Visible = true;
                    hyAnnexure_VI.NavigateUrl = "~/Views/AppendixDocuments.aspx?" + QStringEncDecrypt.Encrypt("col=" + dt.Tables[0].Rows[0]["Annexure_6"].ToString());
                    hyAnnexure_VII.Visible = true;
                    hyAnnexure_VII.NavigateUrl = "~/Views/AppendixDocuments.aspx?" + QStringEncDecrypt.Encrypt("col=" + dt.Tables[0].Rows[0]["Annexure_7"].ToString());

                    pnlupload.Visible = true;
                    pnlsign.Visible = true;

                    pnlremarks.Visible = true;
                    lnkaddnotes.Visible = false;
                    lnkviewpdf.Visible = true;
                    txtremarks.Visible = false;
                    lblflowstatus.Text = dt.Tables[0].Rows[0]["PA_Status_Name"].ToString();
                    lblflowstatus.Visible = true;
                    pnlcontent.Visible = true;
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "showhidebutton('5');", true);
                }
                else if (dt.Tables[0].Rows[0]["PA_Status"].ToString() == "3")
                {
                    hy_rr_scheme.Visible = false;
                    file_rr_scheme.Visible = false;
                    hy_gram_Resolution.Visible = false;
                    file_gramsabha_Resolution.Visible = false;
                    hyScheme_Tables.Visible = true;
                    hyScheme_Tables.NavigateUrl = "~/Views/AppendixDocuments.aspx?" + QStringEncDecrypt.Encrypt("col=" + dt.Tables[0].Rows[0]["Scheme_tables"].ToString());
                    hyScheme_Proforma.Visible = true;
                    hyScheme_Proforma.NavigateUrl = "~/Views/AppendixDocuments.aspx?" + QStringEncDecrypt.Encrypt("col=" + dt.Tables[0].Rows[0]["Scheme_Proforma"].ToString());

                    hyAnnexure_I.Visible = true;
                    hyAnnexure_I.NavigateUrl = "~/Views/AppendixDocuments.aspx?" + QStringEncDecrypt.Encrypt("col=" + dt.Tables[0].Rows[0]["Annexure_1"].ToString());
                    hyAnnexure_II.Visible = true;
                    hyAnnexure_II.NavigateUrl = "~/Views/AppendixDocuments.aspx?" + QStringEncDecrypt.Encrypt("col=" + dt.Tables[0].Rows[0]["Annexure_2"].ToString());
                    hyAnnexure_III.Visible = true;
                    hyAnnexure_III.NavigateUrl = "~/Views/AppendixDocuments.aspx?" + QStringEncDecrypt.Encrypt("col=" + dt.Tables[0].Rows[0]["Annexure_3"].ToString());
                    hyAnnexure_IV.Visible = true;
                    hyAnnexure_IV.NavigateUrl = "~/Views/AppendixDocuments.aspx?" + QStringEncDecrypt.Encrypt("col=" + dt.Tables[0].Rows[0]["Annexure_4"].ToString());
                    hyAnnexure_V.Visible = true;
                    hyAnnexure_V.NavigateUrl = "~/Views/AppendixDocuments.aspx?" + QStringEncDecrypt.Encrypt("col=" + dt.Tables[0].Rows[0]["Annexure_5"].ToString());
                    hyAnnexure_VI.Visible = true;
                    hyAnnexure_VI.NavigateUrl = "~/Views/AppendixDocuments.aspx?" + QStringEncDecrypt.Encrypt("col=" + dt.Tables[0].Rows[0]["Annexure_6"].ToString());
                    hyAnnexure_VII.Visible = true;
                    hyAnnexure_VII.NavigateUrl = "~/Views/AppendixDocuments.aspx?" + QStringEncDecrypt.Encrypt("col=" + dt.Tables[0].Rows[0]["Annexure_7"].ToString());

                    pnlupload.Visible = true;
                    pnlsign.Visible = true;
                    pnlremarks.Visible = true;

                    lnkaddnotes.Visible = true;
                    lnkviewpdf.Visible = true;
                    txtremarks.Visible = false;

                    lblflowstatus.Visible = false;
                    pnlcontent.Visible = true;
                    pnlgramsabha.Visible = false;
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "showhidebutton('3');", true);
                }

                else if (dt.Tables[0].Rows[0]["PA_Status"].ToString() == "32")
                {
                    pnlgramsabha.Visible = true;
                    hy_rr_scheme.Visible = false;
                    file_rr_scheme.Visible = true;
                    hy_gram_Resolution.Visible = false;
                    file_gramsabha_Resolution.Visible = true;
                    hyScheme_Tables.Visible = true;
                    hyScheme_Tables.NavigateUrl = "~/Views/AppendixDocuments.aspx?" + QStringEncDecrypt.Encrypt("col=" + dt.Tables[0].Rows[0]["Scheme_tables"].ToString());
                    hyScheme_Proforma.Visible = true;
                    hyScheme_Proforma.NavigateUrl = "~/Views/AppendixDocuments.aspx?" + QStringEncDecrypt.Encrypt("col=" + dt.Tables[0].Rows[0]["Scheme_Proforma"].ToString());
                    hyAnnexure_I.Visible = true;
                    hyAnnexure_I.NavigateUrl = "~/Views/AppendixDocuments.aspx?" + QStringEncDecrypt.Encrypt("col=" + dt.Tables[0].Rows[0]["Annexure_1"].ToString());
                    hyAnnexure_II.Visible = true;
                    hyAnnexure_II.NavigateUrl = "~/Views/AppendixDocuments.aspx?" + QStringEncDecrypt.Encrypt("col=" + dt.Tables[0].Rows[0]["Annexure_2"].ToString());
                    hyAnnexure_III.Visible = true;
                    hyAnnexure_III.NavigateUrl = "~/Views/AppendixDocuments.aspx?" + QStringEncDecrypt.Encrypt("col=" + dt.Tables[0].Rows[0]["Annexure_3"].ToString());
                    hyAnnexure_IV.Visible = true;
                    hyAnnexure_IV.NavigateUrl = "~/Views/AppendixDocuments.aspx?" + QStringEncDecrypt.Encrypt("col=" + dt.Tables[0].Rows[0]["Annexure_4"].ToString());
                    hyAnnexure_V.Visible = true;
                    hyAnnexure_V.NavigateUrl = "~/Views/AppendixDocuments.aspx?" + QStringEncDecrypt.Encrypt("col=" + dt.Tables[0].Rows[0]["Annexure_5"].ToString());
                    hyAnnexure_VI.Visible = true;
                    hyAnnexure_VI.NavigateUrl = "~/Views/AppendixDocuments.aspx?" + QStringEncDecrypt.Encrypt("col=" + dt.Tables[0].Rows[0]["Annexure_6"].ToString());
                    hyAnnexure_VII.Visible = true;
                    hyAnnexure_VII.NavigateUrl = "~/Views/AppendixDocuments.aspx?" + QStringEncDecrypt.Encrypt("col=" + dt.Tables[0].Rows[0]["Annexure_7"].ToString());

                    pnlupload.Visible = true;
                    pnlsign.Visible = true;

                    pnlremarks.Visible = true;
                    lnkaddnotes.Visible = true;
                    lnkviewpdf.Visible = true;
                    txtremarks.Visible = false;
                    lblflowstatus.Visible = false;
                    pnlcontent.Visible = true;
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "showhidebutton('32');", true);
                }
                else if (dt.Tables[0].Rows[0]["PA_Status"].ToString() == "6")
                {

                    hy_rr_scheme.Visible = true;
                    file_rr_scheme.Visible = false;
                    hy_gram_Resolution.Visible = true;
                    file_gramsabha_Resolution.Visible = false;
                    hy_rr_scheme.NavigateUrl = "~/Views/AppendixDocuments.aspx?" + QStringEncDecrypt.Encrypt("col=" + dt.Tables[0].Rows[0]["Draft_RR_Scheme_Path"].ToString());
                    hy_gram_Resolution.NavigateUrl = "~/Views/AppendixDocuments.aspx?" + QStringEncDecrypt.Encrypt("col=" + dt.Tables[0].Rows[0]["Gramasabha_Resolution_Path"].ToString());
                    hyScheme_Tables.Visible = true;
                    hyScheme_Tables.NavigateUrl = "~/Views/AppendixDocuments.aspx?" + QStringEncDecrypt.Encrypt("col=" + dt.Tables[0].Rows[0]["Scheme_tables"].ToString());
                    hyScheme_Proforma.Visible = true;
                    hyScheme_Proforma.NavigateUrl = "~/Views/AppendixDocuments.aspx?" + QStringEncDecrypt.Encrypt("col=" + dt.Tables[0].Rows[0]["Scheme_Proforma"].ToString());
                    hyAnnexure_I.Visible = true;
                    hyAnnexure_I.NavigateUrl = "~/Views/AppendixDocuments.aspx?" + QStringEncDecrypt.Encrypt("col=" + dt.Tables[0].Rows[0]["Annexure_1"].ToString());
                    hyAnnexure_II.Visible = true;
                    hyAnnexure_II.NavigateUrl = "~/Views/AppendixDocuments.aspx?" + QStringEncDecrypt.Encrypt("col=" + dt.Tables[0].Rows[0]["Annexure_2"].ToString());
                    hyAnnexure_III.Visible = true;
                    hyAnnexure_III.NavigateUrl = "~/Views/AppendixDocuments.aspx?" + QStringEncDecrypt.Encrypt("col=" + dt.Tables[0].Rows[0]["Annexure_3"].ToString());
                    hyAnnexure_IV.Visible = true;
                    hyAnnexure_IV.NavigateUrl = "~/Views/AppendixDocuments.aspx?" + QStringEncDecrypt.Encrypt("col=" + dt.Tables[0].Rows[0]["Annexure_4"].ToString());
                    hyAnnexure_V.Visible = true;
                    hyAnnexure_V.NavigateUrl = "~/Views/AppendixDocuments.aspx?" + QStringEncDecrypt.Encrypt("col=" + dt.Tables[0].Rows[0]["Annexure_5"].ToString());
                    hyAnnexure_VI.Visible = true;
                    hyAnnexure_VI.NavigateUrl = "~/Views/AppendixDocuments.aspx?" + QStringEncDecrypt.Encrypt("col=" + dt.Tables[0].Rows[0]["Annexure_6"].ToString());
                    hyAnnexure_VII.Visible = true;
                    hyAnnexure_VII.NavigateUrl = "~/Views/AppendixDocuments.aspx?" + QStringEncDecrypt.Encrypt("col=" + dt.Tables[0].Rows[0]["Annexure_7"].ToString());

                    pnlupload.Visible = true;
                    pnlsign.Visible = true;

                    pnlremarks.Visible = true;
                    lnkaddnotes.Visible = true;
                    lnkviewpdf.Visible = true;
                    txtremarks.Visible = false;
                    lblflowstatus.Text = dt.Tables[0].Rows[0]["PA_Status_Name"].ToString();
                    lblflowstatus.Visible = true;
                    pnlcontent.Visible = true;
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "showhidebutton('3');", true);
                }
                else
                {
                    txtremarks.Text = "";
                    pnlupload.Visible = false;
                    pnlsign.Visible = false;
                    pnlremarks.Visible = false;
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error!','No Records Found','error');", true);

                }
            }

        }

        public void clear()
        {


            txtremarks.Text = "";
            pnlupload.Visible = false;
            pnlsign.Visible = false;
            pnlremarks.Visible = false;
            ddlHabitation.ClearSelection();
        }



        protected void ddlHabitation_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlDistrict.SelectedValue.ToString() != "00" && ddlMandal.SelectedValue != "00" && ddlVillage.SelectedValue.ToString() != "00" && ddlHabitation.SelectedValue.ToString() != "00")
            {
                BindUploads();

            }
        }


        protected void lnkviewpdf_Click(object sender, EventArgs e)
        {
            txtremarks.Visible = false;
            pnlsign.Visible = true;
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "showhidebutton('5');", true);
        }

        protected void lnkaddnotes_Click(object sender, EventArgs e)
        {
            if (hdnstatus.Value == "3")
            {
                txtremarks.Visible = true;

                txtremarks.Focus();
                pnlsign.Visible = false;
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "showhidebutton('3');", true);

            }
            else if (hdnstatus.Value == "32")
            {
                txtremarks.Visible = true;

                txtremarks.Focus();
                pnlsign.Visible = false;
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "showhidebutton('32');", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "showhidebutton('5');", true);
            }
        }

        protected void lnkback_Click(object sender, EventArgs e)
        {
            Response.Redirect(Request.RawUrl);
        }


        #endregion

        protected void btnaccept_Click(object sender, EventArgs e)
        {
            Updatestatus("31", txtremarks.Text);
        }

        protected void btnreject_Click(object sender, EventArgs e)
        {
            Updatestatus("4", txtremarks.Text);
        }


        public void Updatestatus(string status, string remarks)
        {
            SchemeAprrovalBAL objbal = new SchemeAprrovalBAL();

            string user = hfuserid.Value;

            string dt = DateTime.Now.ToString("dd_MM_yyyy_hh_mm_ss_tt");
            bool res = objbal.UpdatePA_TO_SS_status(status, remarks, ddlDistrict.SelectedValue.ToString(), ddlMandal.SelectedValue.ToString(), ddlVillage.SelectedValue.ToString(), ddlHabitation.SelectedValue.ToString(), user);
            SignBAL signBAL = new SignBAL();
            signBAL.Insert_Sign_Details_scheme(user, hfrole.Value, ddlDistrict.SelectedValue.ToString(), ddlMandal.SelectedValue.ToString(), ddlVillage.SelectedValue.ToString(), ddlHabitation.SelectedValue.ToString(), remarks, hdnsignedData.Value, user);
            if (res)
            {
                if (status == "31")
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Updated!','Request Forwarded to Sectio Superintendent Successfully','success');", true);

                    clear();
                }
                if (status == "4")
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Updated!','Request Returned to RRO Successfully','success');", true);

                    clear();
                }

            }

        }

        protected void btnforwardtocol_Click(object sender, EventArgs e)
        {
            RequestsBAL rbal = new RequestsBAL();
            try
            {
                SchemaDocs sd = new SchemaDocs();
                sd.DraftRR_Scheme = savefile(file_rr_scheme, "Draft_RR_Scheme");
                sd.Gramsabharesolution = savefile(file_gramsabha_Resolution, "Gramsabha_Resolution");

                sd.Status = "5";
                sd.Remarks = txtremarks.Text;
                sd.Created_by = hfuserid.Value;
                sd.DistID = ddlDistrict.SelectedValue.ToString();
                sd.MandalID = ddlMandal.SelectedValue.ToString();
                sd.VillageID = ddlVillage.SelectedValue.ToString();
                sd.HabitationID = ddlHabitation.SelectedValue.ToString();
                bool res = aprrovalBAL.UpdatetoCOLSchemePR(sd);
                if (res)
                {
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Updated!','Request Forwarded to Collector Successfully','success');", true);
                        clear();
                    //if (Status == "5")
                    //{
                    //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Updated!','Request Forwarded to Collector Successfully','success');", true);
                    //    clear();
                    //}
                    //if (Status == "4")
                    //{
                    //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Updated!','Request Returned to RRO Successfully','success');", true);
                    //    clear();
                    //}
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Failed!','Request Failed to Process','error');", true);
                    clear();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        protected void ddlMandal_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlDistrict.SelectedValue.ToString() != "00" && ddlMandal.SelectedValue != "00" )
            {
                txtremarks.Text = "";
                pnlupload.Visible = false;
                pnlsign.Visible = false;
                pnlremarks.Visible = false;
                pnlcontent.Visible = false;
                Bindvillages();

            }
          
        }

        protected void ddlVillage_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlDistrict.SelectedValue.ToString() != "00" && ddlMandal.SelectedValue != "00" && ddlVillage.SelectedValue.ToString() != "00")
            {
                txtremarks.Text = "";
                pnlupload.Visible = false;
                pnlsign.Visible = false;
                pnlremarks.Visible = false;
                pnlcontent.Visible = false;
                BindHabitations();

            }
        }
    }
}