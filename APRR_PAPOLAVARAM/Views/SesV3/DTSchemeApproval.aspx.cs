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
    public partial class DTSchemeApproval : System.Web.UI.Page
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
                            mandalid = portalUser.Mandal_ID.ToString();
                            villageid = portalUser.Village_ID.ToString();
                            //BindProjects(hfuserid.Value);
                        }
                        Bindtoken();
                        Binddistricts();
                        ddlDistrict.Items.FindByValue(distid).Selected = true;
                        Bindmandals();
                        ddlMandal.Items.FindByValue(mandalid).Selected = true;
                        Bindvillages();
                       // ddlVillage.Items.FindByValue(villageid).Selected = true;
                       // BindHabitations();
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


        public void BindUploads()
        {

            DataSet dt = aprrovalBAL.GetScheme(ddlDistrict.SelectedValue.ToString(), ddlMandal.SelectedValue.ToString(), ddlVillage.SelectedValue.ToString(), ddlHabitation.SelectedValue.ToString());
            if (dt.Tables[0].Rows.Count > 0)
            {
                hdnstatus.Value = dt.Tables[0].Rows[0]["RRO_Deputy_Tahsildar_Status"].ToString();
                Bindremarks();
                //string dynamictag = string.Empty;
                //dynamictag = dynamictag + "<div> <div class='row m-0' style='overflow:auto;height:267px'> <div class='col-md-12'> <p class='m-0 green'>" + dt.Tables[0].Rows[0]["RRO_Remarks"].ToString() + "</p>" +
                //                                          "<p class='m-0'><b>Date:</b> " + dt.Tables[0].Rows[0]["CreatedDate"].ToString() + "</p>" +
                //                                      "</div> <div class='col-md-12'> <div class='hero-image1'>  <p class='m-0'>" +hfname.Value + "</p>" +
                //                                              "<p class='m-0'>(" + hfdesignation.Value + ")</p> <img src='../Images/digitally-signed.png' />" +
                //                                          "</div> </div> </div> </div> <hr />";

              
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
               
                if (dt.Tables[0].Rows[0]["RRO_Deputy_Tahsildar_Status"].ToString() == "28" )
                {
                    pnlupload.Visible = true;
                    pnlsign.Visible = true;
                    pnlremarks.Visible = true;
                    lblflowstatus.Visible = false;
                    lnkaddnotes.Visible = true;
                    lnkviewpdf.Visible = true;
                    txtremarks.Visible = false;
                    pnlcontent.Visible = true;
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "hidereturnbutton('hide');", true);
                }
                else  if (dt.Tables[0].Rows[0]["RRO_Deputy_Tahsildar_Status"].ToString() == "25")
                {
                    pnlupload.Visible = true;
                    pnlsign.Visible = true;
                    pnlremarks.Visible = true;
                    lblflowstatus.Visible = false;
                    lnkaddnotes.Visible = true;
                    lnkviewpdf.Visible = true;
                    txtremarks.Visible = false;
                    pnlcontent.Visible = true;
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "hideforwardbutton('hide');", true);
                }
                else if(dt.Tables[0].Rows[0]["RRO_Deputy_Tahsildar_Status"].ToString() == "26" || dt.Tables[0].Rows[0]["RRO_Deputy_Tahsildar_Status"].ToString() == "27")
                {
                    pnlupload.Visible = true;
                    pnlsign.Visible = true;

                    pnlremarks.Visible = true;
                    pnlcontent.Visible = true;
                    lnkaddnotes.Visible = false;
                    lnkviewpdf.Visible = true;
                    txtremarks.Visible = false;
                    lblflowstatus.Text = dt.Tables[0].Rows[0]["RRO_Deputy_Tahsildar_Name"].ToString();
                    lblflowstatus.Visible = true;
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "hideforwardbutton('hide');", true);
                }
                else
                {
                    pnlupload.Visible = false;
                    pnlsign.Visible = false;
                    pnlremarks.Visible = false;
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error!','No Records Found','success');", true);

                }

            }
            else
            {
                pnlupload.Visible = false;
                pnlsign.Visible = false;
                pnlremarks.Visible = false;
                pnlcontent.Visible = false;
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error!','No Records Found','error');", true);


                //hdnstatus.Value = "1";

                //hyScheme_Tables.Visible = false;
                //hyScheme_Proforma.Visible = false;
                //hyAnnexure_I.Visible = false;
                //hyAnnexure_II.Visible = false;
                //hyAnnexure_III.Visible = false;
                //hyAnnexure_IV.Visible = false;
                //hyAnnexure_V.Visible = false;
                //hyAnnexure_VI.Visible = false;
                //hyAnnexure_VII.Visible = false;
                //pnlupload.Visible = true;
                //pnlsign.Visible = false;
                //pnlremarks.Visible = true;
                //lblflowstatus.Visible = false;
                //lnkaddnotes.Visible = true;
                //lnkviewpdf.Visible = false;
                //txtremarks.Visible = true;
                //pnlcontent.Visible = true;

                //ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "hideforwardbutton('show');", true);

            }

        }

        public void Bindremarks()
        {
            DataSet dt = aprrovalBAL.GetRRORemarks(ddlDistrict.SelectedValue.ToString(), ddlMandal.SelectedValue.ToString(), ddlVillage.SelectedValue.ToString(), ddlHabitation.SelectedValue.ToString());
            if (dt.Tables[0].Rows.Count > 0)
            {
                string dynamictag = string.Empty;
                if (hdnstatus.Value == "25" || hdnstatus.Value == "27")
                {
                    foreach (DataRow dr in (dt.Tables[0].Rows))
                    {
                        if (dr["Remarks"].ToString() != "")
                        {
                            if (dr["Role"].ToString().ToLower() == "rrodt")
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
                else if (hdnstatus.Value == "26" || hdnstatus.Value == "28")
                {
                    foreach (DataRow dr in (dt.Tables[0].Rows))
                    {
                        if (dr["Remarks"].ToString() != "")
                        {
                            if (dr["Role"].ToString().ToLower() == "rrodt_return")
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

        public void clear()
        {

          
            txtremarks.Text = "";
            pnlupload.Visible = false;
            pnlsign.Visible = false;
            pnlremarks.Visible = false;
            ddlHabitation.ClearSelection();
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
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "hidebutton('hide');", true);
        }

        protected void lnkaddnotes_Click(object sender, EventArgs e)
        {
            if (hdnstatus.Value == "25")
            {
                txtremarks.Visible = true;

                txtremarks.Focus();
                pnlsign.Visible = false;
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "hideforwardbutton('show');", true);

            }
            else if (hdnstatus.Value == "28")
            {
                txtremarks.Visible = true;

                txtremarks.Focus();
                pnlsign.Visible = false;
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "hidereturnbutton('show');", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "hideforwardbutton('hide');", true);
            }
        }

        protected void lnkback_Click(object sender, EventArgs e)
        {
            Response.Redirect(Request.RawUrl);
        }


        #endregion

        protected void btnaccept_Click(object sender, EventArgs e)
        {
            Updatestatus("27", txtremarks.Text);
        }

        protected void btnreject_Click(object sender, EventArgs e)
        {
            Updatestatus("26", txtremarks.Text);
        }


        public void Updatestatus(string status, string remarks)
        {
            SchemeAprrovalBAL objbal = new SchemeAprrovalBAL();
           
            string user = hfuserid.Value;
          
            string dt = DateTime.Now.ToString("dd_MM_yyyy_hh_mm_ss_tt");
            bool res = objbal.UpdateDeputytahildarApproverejectstatus(status, remarks, ddlDistrict.SelectedValue.ToString(),ddlMandal.SelectedValue.ToString(),ddlVillage.SelectedValue.ToString(),ddlHabitation.SelectedValue.ToString(),user);
            SignBAL signBAL = new SignBAL();
            signBAL.Insert_Sign_Details_scheme(user, hfrole.Value, ddlDistrict.SelectedValue.ToString(), ddlMandal.SelectedValue.ToString(), ddlVillage.SelectedValue.ToString(), ddlHabitation.SelectedValue.ToString(), remarks, hdnsignedData.Value, user);
            if (res)
            {
                if (status == "27")
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Updated!','Request Forwarded to DEO Successfully','success');", true);
                   
                    clear();
                }
                if (status == "26")
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Updated!','Request Returned to RRO Successfully','success');", true);
                   
                    clear();
                }



            }





        }
    }
}