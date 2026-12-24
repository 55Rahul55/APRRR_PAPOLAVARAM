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
    public partial class RROSchemeApproval : System.Web.UI.Page
    {
        SchemeAprrovalBAL aprrovalBAL = new SchemeAprrovalBAL();
        protected void Page_Load(object sender, EventArgs e)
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
                        string userId = "",distid="",mandalid="",villageid="";
                        // string habitationid = "";

                        if (portalUser != null)
                        {
                            userId = portalUser.UserID.ToString();
                            hfuserid.Value = userId;
                            distid = portalUser.District_ID.ToString();
                            mandalid = portalUser.Mandal_ID.ToString();
                            villageid = portalUser.Village_ID.ToString();
                        }
                        Bindtoken();
                        Binddistricts();
                        ddlDistrict.Items.FindByValue(distid).Selected = true;
                        Bindmandals();
                        ddlMandal.Items.FindByValue(mandalid).Selected = true;
                        Bindvillages();
                       // ddlVillage.Items.FindByValue(villageid).Selected = true;
                        //BindHabitations();
                    }
                }
            }
            catch (Exception)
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

                dtvillages = aprrovalBAL.Get_HabitationMaster(ddlDistrict.SelectedValue.ToString(), ddlMandal.SelectedValue.ToString(),ddlVillage.SelectedValue.ToString());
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
          
            DataSet dt = aprrovalBAL.GetScheme(ddlDistrict.SelectedValue.ToString(), ddlMandal.SelectedValue.ToString(), ddlVillage.SelectedValue.ToString(),ddlHabitation.SelectedValue.ToString());
            if (dt.Tables[0].Rows.Count > 0)
            {
                hdnstatus.Value = dt.Tables[0].Rows[0]["RRO_Status"].ToString();
                Bindremarks();
                //string dynamictag = string.Empty;
                //dynamictag = dynamictag + "<div> <div class='row m-0' style='overflow:auto;height:267px'> <div class='col-md-12'> <p class='m-0 green'>" + dt.Tables[0].Rows[0]["RRO_Remarks"].ToString() + "</p>" +
                //                                          "<p class='m-0'><b>Date:</b> " + dt.Tables[0].Rows[0]["CreatedDate"].ToString() + "</p>" +
                //                                      "</div> <div class='col-md-12'> <div class='hero-image1'>  <p class='m-0'>" +hfname.Value + "</p>" +
                //                                              "<p class='m-0'>(" + hfdesignation.Value + ")</p> <img src='../Images/digitally-signed.png' />" +
                //                                          "</div> </div> </div> </div> <hr />";

                file_Scheme_Proforma.Visible = false;
                file_Scheme_Tables.Visible = false;
                file_Annexure_I.Visible = false;
                file_Annexure_II.Visible = false;
                file_Annexure_III.Visible = false;
                file_Annexure_IV.Visible = false;
                file_Annexure_V.Visible = false;
                file_Annexure_VI.Visible = false;
                file_Annexure_VII.Visible = false;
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
               
                if (dt.Tables[0].Rows[0]["RRO_Status"].ToString() == "24")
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
               else if (dt.Tables[0].Rows[0]["RRO_Status"].ToString() == "2")
                {
                    file_Scheme_Proforma.Visible = true;
                    file_Scheme_Tables.Visible = true;
                    file_Annexure_I.Visible = true;
                    file_Annexure_II.Visible = true;
                    file_Annexure_III.Visible = true;
                    file_Annexure_IV.Visible = true;
                    file_Annexure_V.Visible = true;
                    file_Annexure_VI.Visible = true;
                    file_Annexure_VII.Visible = true;
                    pnlupload.Visible = true;
                    pnlsign.Visible = true;
                    pnlremarks.Visible = true;
                    lblflowstatus.Visible = false;
                    lnkaddnotes.Visible = true;
                    lnkviewpdf.Visible = true;
                    txtremarks.Visible = false;
                    pnlcontent.Visible = true;
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "hidereturnbutton('show');", true);
                }
                else if (dt.Tables[0].Rows[0]["RRO_Status"].ToString() == "23")
                {
                    pnlupload.Visible = true;
                    pnlsign.Visible = true;

                    pnlremarks.Visible = true;
                    pnlcontent.Visible = true;
                    lnkaddnotes.Visible = false;
                    lnkviewpdf.Visible = true;
                    txtremarks.Visible = false;
                    lblflowstatus.Text = dt.Tables[0].Rows[0]["RRO_Status_Name"].ToString();
                    lblflowstatus.Visible = true;
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "hideforwardbutton('hide');", true);
                }
                else
                {
                    pnlupload.Visible = true;
                    pnlsign.Visible = true;

                    pnlremarks.Visible = true;
                    pnlcontent.Visible = true;
                    lnkaddnotes.Visible = false;
                    lnkviewpdf.Visible = true;
                    txtremarks.Visible = false;
                    lblflowstatus.Text = dt.Tables[0].Rows[0]["RRO_Status_Name"].ToString();
                    lblflowstatus.Visible = true;
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "hideforwardbutton('hide');", true);
                }

            }
            else
            {

                hdnstatus.Value = "1";
                file_Scheme_Proforma.Visible = true;
                file_Scheme_Tables.Visible = true;
                file_Annexure_I.Visible = true;
                file_Annexure_II.Visible = true;
                file_Annexure_III.Visible = true;
                file_Annexure_IV.Visible = true;
                file_Annexure_V.Visible = true;
                file_Annexure_VI.Visible = true;
                file_Annexure_VII.Visible = true;
                hyScheme_Tables.Visible = false;
                hyScheme_Proforma.Visible = false;
                hyAnnexure_I.Visible = false;
                hyAnnexure_II.Visible = false;
                hyAnnexure_III.Visible = false;
                hyAnnexure_IV.Visible = false;
                hyAnnexure_V.Visible = false;
                hyAnnexure_VI.Visible = false;
                hyAnnexure_VII.Visible = false;
                pnlupload.Visible = true;
                pnlsign.Visible = false;
                pnlremarks.Visible = true;
                lblflowstatus.Visible = false;
                lnkaddnotes.Visible = true;
                lnkviewpdf.Visible = false;
                txtremarks.Visible = true;
                pnlcontent.Visible = true;
               
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "hideforwardbutton('show');", true);
            }

        }



        #endregion

        public void Bindremarks()
        {
            DataSet dt = aprrovalBAL.GetRRORemarks(ddlDistrict.SelectedValue.ToString(), ddlMandal.SelectedValue.ToString(), ddlVillage.SelectedValue.ToString(), ddlHabitation.SelectedValue.ToString());
            if (dt.Tables[0].Rows.Count > 0)
            {

                string dynamictag = string.Empty;
                if (hdnstatus.Value == "23")
                {
                    dynamictag = dynamictag + "<div> <div class='row m-0' style='overflow:auto;height:267px'> <div class='col-md-12'> <p class='m-0 green'>" + dt.Tables[0].Rows[0]["Remarks"].ToString() + "</p>" +
                                                                 "<p class='m-0'><b>Date:</b> " + dt.Tables[0].Rows[0]["Status_Date"].ToString() + "</p>" +
                                                             "</div> <div class='col-md-12'> <div class='hero-image1'>  <p class='m-0'>" + dt.Tables[0].Rows[0]["Name"].ToString() + "</p>" +
                                                                     "<p class='m-0'>(" + dt.Tables[0].Rows[0]["Designation_ID"].ToString() + ")</p> <img src='../../Images/digitally-signed.png' />" +
                                                                 "</div> </div> </div> </div> <hr />";
                }
                else if (hdnstatus.Value == "24" || hdnstatus.Value == "1")
                {
                    foreach (DataRow dr in dt.Tables[0].Rows)
                    {
                        if (dr["Remarks"].ToString() != "")
                        {
                            dynamictag = dynamictag + "<div> <div class='row m-0' style='overflow:auto;height:267px'> <div class='col-md-12'> <p class='m-0 green'>" + dr["Remarks"].ToString() + "</p>" +
                                                                  "<p class='m-0'><b>Date:</b> " + dr["Status_Date"].ToString() + "</p>" +
                                                              "</div> <div class='col-md-12'> <div class='hero-image1'>  <p class='m-0'>" + dr["Name"].ToString() + "</p>" +
                                                                      "<p class='m-0'>(" + dr["Designation_ID"].ToString() + ")</p> <img src='../../Images/digitally-signed.png' />" +
                                                                  "</div> </div> </div> </div> <hr />";

                        }
                    }

                }
                liremarks.Text = dynamictag;
            }
        }
        public string savefile(FileUpload file, string filety)
        {
            string dt = DateTime.Now.ToString("dd_MM_yyyy_hh_mm_ss_tt");
            string pathsave = string.Empty;
            string path = ConfigurationManager.AppSettings["APRRPackagesLMDPR"] +"\\"+"Draftschemeapprovaldocs"+"\\"+ ddlDistrict.SelectedItem.Text + "\\" + ddlMandal.SelectedItem.Text + "\\" + ddlVillage.SelectedItem.Text + "\\" + "\\" + ddlHabitation.SelectedItem.Text + "\\";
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
        public void clear()
        {
           
            file_Scheme_Proforma.Dispose();
            file_Scheme_Tables.Dispose();
            file_Annexure_I.Dispose();
            file_Annexure_II.Dispose();
            file_Annexure_III.Dispose();
            file_Annexure_IV.Dispose();
            file_Annexure_V.Dispose();
            file_Annexure_VI.Dispose();
            file_Annexure_VII.Dispose();
            txtremarks.Text = "";
            pnlupload.Visible = false;
            pnlsign.Visible = false;
            pnlremarks.Visible = false;
           // ddlMandal.ClearSelection();
            ddlVillage.Items.Clear();
            ddlHabitation.Items.Clear();
        }



        protected void btnaccept_Click(object sender, EventArgs e)
        {
          
            try
            {
                SchemaDocs sd = new SchemaDocs();
                sd.Scheme_Proforma = savefile(file_Scheme_Proforma, "Scheme_Proforma");
                sd.Scheme_tables = savefile(file_Scheme_Tables, "Scheme_Tables");
                sd.Annexure_1 = savefile(file_Annexure_I, "Annexure_I");
                sd.Annexure_2 = savefile(file_Annexure_II, "Annexure_II");
                sd.Annexure_3 = savefile(file_Annexure_III, "Annexure_III");
                sd.Annexure_4 = savefile(file_Annexure_IV, "Annexure_IV");
                sd.Annexure_5 = savefile(file_Annexure_V, "Annexure_V");
                sd.Annexure_6 = savefile(file_Annexure_VI, "Annexure_VI");
                sd.Annexure_7 = savefile(file_Annexure_VII, "Annexure_VII");
                sd.Remarks = txtremarks.Text;
                sd.Created_by = hfuserid.Value;
                sd.DistID = ddlDistrict.SelectedValue.ToString();
                sd.MandalID = ddlMandal.SelectedValue.ToString();
                sd.VillageID = ddlVillage.SelectedValue.ToString();
                sd.HabitationID = ddlHabitation.SelectedValue.ToString();
                sd.ProjectID = "";
                sd.RequisitionNo ="";
                sd.PNID = "";
                SignBAL signBAL = new SignBAL();
                signBAL.Insert_Sign_Details_scheme(hfuserid.Value, hfrole.Value, ddlDistrict.SelectedValue.ToString(), ddlMandal.SelectedValue.ToString(), ddlVillage.SelectedValue.ToString(), ddlHabitation.SelectedValue, txtremarks.Text, hdnsignedData.Value, hfuserid.Value);

                bool res = aprrovalBAL.InsertSchemaRR(sd);
                if (res)
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success!','Request Forwarded to Deputy Tahsildhar Successfully','success');", true);
                    clear();
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Failed!','Request Failed to Forward','error');", true);
                    clear();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        protected void lnkback_Click(object sender, EventArgs e)
        {
            Response.Redirect(Request.RawUrl);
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
            if (hdnstatus.Value == "1")
            {
                txtremarks.Visible = true;

                txtremarks.Focus();
                pnlsign.Visible = false;
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "hideforwardbutton('show');", true);

            }
            else if (hdnstatus.Value == "24")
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

        protected void btnreject_Click(object sender, EventArgs e)
        {
            SchemeAprrovalBAL objbal = new SchemeAprrovalBAL();

            string user = hfuserid.Value;

            string dt = DateTime.Now.ToString("dd_MM_yyyy_hh_mm_ss_tt");
            bool res = objbal.UpdateRROApproverejectstatus("1", txtremarks.Text, ddlDistrict.SelectedValue.ToString(), ddlMandal.SelectedValue.ToString(), ddlVillage.SelectedValue.ToString(), ddlHabitation.SelectedValue.ToString(), user);
            SignBAL signBAL = new SignBAL();
            //signBAL.Insert_Sign_Details_scheme(user, hfrole.Value, ddlDistrict.SelectedValue.ToString(), ddlMandal.SelectedValue.ToString(), ddlVillage.SelectedValue.ToString(), ddlHabitation.SelectedValue.ToString(), remarks, hdnsignedData.Value, user);
            if (res)
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Updated!','Request Submitted to Project Adminstrator Successfully','success');", true);

                clear();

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