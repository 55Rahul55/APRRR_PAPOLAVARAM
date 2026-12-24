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
using System.Web.Services;
using Newtonsoft.Json;
using System.Web.Script.Serialization;
using System.Web.Script.Services;

namespace APRR_PAPOLAVARAM.Views.SesV3
{
    public partial class AddHHSMember_GS : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["PortalUser"] == null)
            {
                Response.Redirect("/APRRPACK/Views/Login.aspx");
            }
            else
            {
                if (!IsPostBack)
                {                    
                    if (Request.QueryString["?enc"] != "")
                    {
                        string encryptedqstring = Request.QueryString["?enc"].Replace(" ", "+");
                        string path = QStringEncDecrypt.Decrypt(encryptedqstring);
                        string RowId = string.Empty;
                        if (path.Contains("ROWID"))
                        {

                            string[] QueryStringparameters = path.Split(new char[] { '&' });
                            if (QueryStringparameters != null)
                            {
                                RowId = QueryStringparameters[0].Split('=')[1].ToString().Trim();
                                Session["RowID"] = RowId;
                            }
                        }


                    }


                    Bindtoken();
                    BindRelations();
                    BindOccupations();
                    BindEducationalQualifications();
                    BindCastes();
                    BindBanks();
                    BindHouseconstructionType();
                    BindOptionTypes();
                    // BindColumnIds(); 
                    GetSkills();
                    GetDisabilitymaster();
                    GeBusinessmaster();
                    BindFamilyDetails(Session["RowID"].ToString());
                    // hdnrowid.Value = Session["RowID"].ToString();
                  //  BindPetitionFamilyDetails(Session["RowID"].ToString());



                }

                //Bindtoken();
                //   BindCattle(RowId, HHSID);
                //BindTrees(Session["RowID"].ToString());
                //approvebenstatus(Session["RowID"].ToString());


            }
        }
        #region Data Binding Methods
        private void BindOccupations()
        {
            sesDropdownBal obj = new sesDropdownBal();
            DataTable dt = obj.GetOccupations();
            ddloccupation.Items.Clear();
            try
            {
                if (dt.Rows.Count > 0)
                {
                    ddloccupation.DataSource = dt;
                    ddloccupation.DataTextField = "Occupation";
                    ddloccupation.DataValueField = "Occupationid";
                    ddloccupation.DataBind();
                }
                ddloccupation.Items.Insert(0, new ListItem("select", "0"));
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
        }
        private void GeBusinessmaster()
        {
            sesDropdownBal obj = new sesDropdownBal();
            DataTable dt = obj.GetTradeorBusinessMaster();
            ddltypeofbusiness.Items.Clear();
            try
            {
                if (dt.Rows.Count > 0)
                {
                    ddltypeofbusiness.DataSource = dt;
                    ddltypeofbusiness.DataTextField = "Trade_Description"; //  		
                    ddltypeofbusiness.DataValueField = "TypeOfTrade";
                    ddltypeofbusiness.DataBind();
                }
                ddltypeofbusiness.Items.Insert(0, new ListItem("select", "0"));
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
        }
        private void GetDisabilitymaster()
        {
            sesDropdownBal obj = new sesDropdownBal();
            DataTable dt = obj.GetTypeofDisabilityMaster();
            ddltypeofdisability.Items.Clear();
            try
            {
                if (dt.Rows.Count > 0)
                {
                    ddltypeofdisability.DataSource = dt;
                    ddltypeofdisability.DataTextField = "Disability_Description"; //  	
                    ddltypeofdisability.DataValueField = "DisabilityID";
                    ddltypeofdisability.DataBind();
                }
                ddltypeofdisability.Items.Insert(0, new ListItem("select", "0"));
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
        }
        private void GetSkills()
        {
            sesDropdownBal obj = new sesDropdownBal();
            DataTable dt = obj.Getskillsknownmaster();
            ddlskillsknown.Items.Clear();
            try
            {
                if (dt.Rows.Count > 0)
                {
                    ddlskillsknown.DataSource = dt;
                    ddlskillsknown.DataTextField = "SkillDesc"; //  	
                    ddlskillsknown.DataValueField = "SkillID";
                    ddlskillsknown.DataBind();
                }
                ddlskillsknown.Items.Insert(0, new ListItem("select", "0"));
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
        }
        private void BindOptionTypes()
        {
            sesDropdownBal obj = new sesDropdownBal();
            DataTable dt = obj.GetOptionTypes();
            ddloptiontype.Items.Clear();
            try
            {
                if (dt.Rows.Count > 0)
                {
                    ddloptiontype.DataSource = dt;
                    ddloptiontype.DataTextField = "OptionType"; //  
                    ddloptiontype.DataValueField = "OptionTypeID";
                    ddloptiontype.DataBind();
                }
                ddloptiontype.Items.Insert(0, new ListItem("select", "0"));
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
        }
        private void BindRelations()
        {
            sesDropdownBal obj = new sesDropdownBal();
            DataTable dt = obj.GetRelations();
            ddlreloffamilymemberwithheadoffamily.Items.Clear();
            try
            {
                if (dt.Rows.Count > 0)
                {
                    ddlreloffamilymemberwithheadoffamily.DataSource = dt;
                    ddlreloffamilymemberwithheadoffamily.DataTextField = "RelationDesc"; // DistID	DistName
                    ddlreloffamilymemberwithheadoffamily.DataValueField = "RelationID";
                    ddlreloffamilymemberwithheadoffamily.DataBind();
                }
                ddlreloffamilymemberwithheadoffamily.Items.Insert(0, new ListItem("select", "0"));
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
        }
        private void BindEducationalQualifications()
        {
            sesDropdownBal obj = new sesDropdownBal();
            DataTable dt = obj.GetEducationQualifications();
            ddleducationqualification.Items.Clear();
            try
            {
                if (dt.Rows.Count > 0)
                {
                    ddleducationqualification.DataSource = dt;
                    ddleducationqualification.DataTextField = "EducationQualification"; // DistID	DistName
                    ddleducationqualification.DataValueField = "EducationID";
                    ddleducationqualification.DataBind();
                }
                ddleducationqualification.Items.Insert(0, new ListItem("select", "0"));
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
        }
        private void BindCastes()
        {
            sesDropdownBal obj = new sesDropdownBal();
            DataTable dt = obj.GetCaste();
            ddlcaste.Items.Clear();
            try
            {
                if (dt.Rows.Count > 0)
                {
                    ddlcaste.DataSource = dt;
                    ddlcaste.DataTextField = "Caste"; // DistID	DistName
                    ddlcaste.DataValueField = "CastCatID";
                    ddlcaste.DataBind();
                }
                ddlcaste.Items.Insert(0, new ListItem("select", "0"));
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
        }
        private void BindBanks()
        {
            sesDropdownBal obj = new sesDropdownBal();
            DataTable dt = obj.GetBanks();
            ddlbank.Items.Clear();
            try
            {
                if (dt.Rows.Count > 0)
                {
                    ddlbank.DataSource = dt;
                    ddlbank.DataTextField = "NameOfTheBank";
                    ddlbank.DataValueField = "BankID";
                    ddlbank.DataBind();
                }
                ddlbank.Items.Insert(0, new ListItem("select", "0"));
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
        }
        private void Bindsubcasts(string CastID)
        {
            sesDropdownBal obj = new sesDropdownBal();
            DataTable dt = obj.GetSubcastes(CastID);
            ddlsubcaste.Items.Clear();
            try
            {
                if (dt.Rows.Count > 0)
                {
                    ddlsubcaste.DataSource = dt;
                    ddlsubcaste.DataTextField = "subcaste";
                    ddlsubcaste.DataValueField = "casteid";//castcatid
                    ddlsubcaste.DataBind();
                }
                ddlsubcaste.Items.Insert(0, new ListItem("select", "0"));
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
        }
        //private void approvebenstatus(string RowID)
        //{
        //    sesDropdownBal obj = new sesDropdownBal();
        //    DataTable dt = obj.GetFamilyDetails(RowID);
        //    if (dt.Rows.Count > 0)
        //    {
        //        if (!string.IsNullOrEmpty(dt.Rows[0]["IS_PS_CONFIRM"].ToString()))
        //        {
        //            if (dt.Rows[0]["IS_PS_CONFIRM"].ToString() == "Y")
        //            {
        //                Response.Redirect("~/Views/SesV3/sesview_V3.aspx?" + QStringEncDecrypt.Encrypt("ROWID=" + RowID));//~/Views/SesV2/
        //                                                                                                                  // txtremarks.Text = dt.Rows[0]["FAMILY_REMARKS"].ToString();
        //                                                                                                                  //   divapproval.Visible = false;
        //            }
        //            else
        //            {
        //            }
        //        }
        //    }
        //}
        private void BindFamilyDetails(string RowID)
        {
            
            string HHSID = string.Empty;
            sesDropdownBal obj = new sesDropdownBal();
            DataTable dt = obj.GetFamilyDetails(RowID);
            
            try
            {
                if (dt.Rows.Count > 0)
                {
                    if (!string.IsNullOrEmpty(dt.Rows[0]["IS_PS_CONFIRM"].ToString()))
                    {
                        if (dt.Rows[0]["IS_PS_CONFIRM"].ToString() == "Y")
                        {
                            Response.Redirect("~/Views/SesV3/sesview_V3.aspx?" + QStringEncDecrypt.Encrypt("ROWID=" + RowID));//~/Views/SesV2/
                                                                                                                              // txtremarks.Text = dt.Rows[0]["FAMILY_REMARKS"].ToString();
                                                                                                                              //   divapproval.Visible = false;
                        }                        
                    }
                    else
                    {
                        //KITCHEN_FILE_Flag --
                        //TOILETS_FILE_Flag--
                        //TREES_FILE_Flag---------------- no field on the ui
                        //PETTY_KIRANA_FILE_Flag--
                        //MARRIAGE_CERTIFICATEIMG_Flag--
                        //PASSPORT_FILE_Flag--
                        //VOTERID_FILE_Flag --
                        //DRIVINGLICENCE_FILE_Flag--
                        //SCHOOL_TC_FILE_Flag --
                        //PANCARD_FILE_Flag --
                        //BANK_DETAILS_FILE_Flag
                        //OTHER_STUDY_CERTIFICATE_FILE_Flag
                        //--------------------------------------------------------------------------------------------
                        //KITCHEN_FILE_Flag----------------
                        //TOILETS_FILE_Flag------------------
                        //TREES_FILE_Flag------NOT THERE-------
                        //HOUSE_FILE_Flag--------------------------
                        //PETTY_KIRANA_FILE_Flag----------------
                        //CATTLESHED_FILE_Flag--------------------
                        //ANYOTHER_ASSETS_FILE_Flag-----------------
                        //HOUSE_TAX_ASSESSMENT_NOFILE_Flag-------------
                        //ELECTRICITY_CONSUMER_NOFILE_Flag---------------
                        //AADHAR_IMAGE_Flag---------------------------
                        //MARRIAGE_CERTIFICATEIMG_Flag-----------------
                        //PASSPORT_FILE_Flag---------------------------
                        //VOTERID_FILE_Flag----------------------------
                        //DRIVINGLICENCE_FILE_Flag---------------------
                        //SCHOOL_TC_FILE_Flag--------------------------
                        //SCHOOL_MARKLIST_Flag-------------------------
                        //PERSON_DESIBLITY_FILE_Flag-----------------------
                        //PANCARD_FILE_Flag----------------------------
                        //CASTE_CERTIFICATE_Flag------------------------
                        //RATION_CARD_FILE_Flag------------------------
                        //DIVORCE_CERTIFICATE_Flag-----------------------
                        //BANK_DETAILS_FILE_Flag-------------------------
                        //OTHER_STUDY_CERTIFICATE_FILE_Flag-------------
                        //OTHER_STUDY_CERTIFICATE_FILE_Flag---------------
                        //DEATH_CERTIFICATE_Flag-------------------------
                        //BACK_RATION_CARD_FILE_Flag---------------------



                        //-------------------------------------------------------------
                        hdnfileaadhaarflag.Value = dt.Rows[0]["AADHAR_IMAGE_Flag"].ToString();
                        hdnfilefrontrationflag.Value = dt.Rows[0]["RATION_CARD_FILE_Flag"].ToString();
                        hdnfilebackrationflag.Value = dt.Rows[0]["BACK_RATION_CARD_FILE_Flag"].ToString();
                        hdnfilehouseflag.Value = dt.Rows[0]["HOUSE_FILE_Flag"].ToString();
                        hdnfilepettykiranashopflag.Value = dt.Rows[0]["PETTY_KIRANA_FILE_Flag"].ToString();
                        hdnfilecattleshedflag.Value = dt.Rows[0]["CATTLESHED_FILE_Flag"].ToString();
                        hdnfileelectricityconsumerflag.Value = dt.Rows[0]["ELECTRICITY_CONSUMER_NOFILE_Flag"].ToString();
                        hdnfiletoiletsflag.Value = dt.Rows[0]["TOILETS_FILE_Flag"].ToString();
                        hdnfilekitchenflag.Value = dt.Rows[0]["KITCHEN_FILE_Flag"].ToString();
                        hdnfileotheassetsflag.Value = dt.Rows[0]["ANYOTHER_ASSETS_FILE_Flag"].ToString();
                        hdnfilehousetaxassessmentnumber1flag.Value = dt.Rows[0]["HOUSE_TAX_ASSESSMENT_NOFILE_Flag"].ToString();
                        hdnfilepersonwithdisabilityflag.Value = dt.Rows[0]["PERSON_DESIBLITY_FILE_Flag"].ToString();
                        hdnfilevoteridflag.Value = dt.Rows[0]["VOTERID_FILE_Flag"].ToString();
                        hdnfiledrivinglicenceflag.Value = dt.Rows[0]["DRIVINGLICENCE_FILE_Flag"].ToString();
                        hdnfileschooltcflag.Value = dt.Rows[0]["SCHOOL_TC_FILE_Flag"].ToString();
                        hdnfilemarkslistflag.Value = dt.Rows[0]["SCHOOL_MARKLIST_Flag"].ToString();
                        hdnfilepancardflag.Value = dt.Rows[0]["PANCARD_FILE_Flag"].ToString();
                        hdnfilepassportflag.Value = dt.Rows[0]["PASSPORT_FILE_Flag"].ToString();
                        hdnfileotherstudycertificateflag.Value = dt.Rows[0]["OTHER_STUDY_CERTIFICATE_FILE_Flag"].ToString();
                        hdnfilemarriagecertificateflag.Value = dt.Rows[0]["MARRIAGE_CERTIFICATEIMG_Flag"].ToString();
                        hdnfilecastecerificateflag.Value = dt.Rows[0]["CASTE_CERTIFICATE_Flag"].ToString();
                        hdnfiledivorcecerificateflag.Value = dt.Rows[0]["DIVORCE_CERTIFICATE_Flag"].ToString();
                        hdnfilebankcerificateflag.Value = dt.Rows[0]["BANK_DETAILS_FILE_Flag"].ToString();
                        hdnfiledeathcerificateflag.Value = dt.Rows[0]["DEATH_CERTIFICATE_Flag"].ToString();
                        //--------------------------------------------------------------------------------------------





                        lblhhsid.InnerText = dt.Rows[0]["HOUSEHOLD_ID"].ToString();
                        HHSID = dt.Rows[0]["HOUSEHOLD_ID"].ToString();
                        Session["HHSID"] = HHSID;
                        hdnHHSID.Value = HHSID;
                        lblmembername.InnerText = dt.Rows[0]["Name"].ToString();
                        // lblmemberrelationwithhead.InnerText = dt.Rows[0]["RELATIONID"].ToString(); //FamilymemberID

                        lblmemberrelationwithhead.InnerText = dt.Rows[0]["RELATIONDESC"].ToString();//RELATIONDESC
                        txtnameoffamilymember.Text = dt.Rows[0]["Name"].ToString();
                        txtfathernamewithsurname.Text = dt.Rows[0]["FATHER_NAME"].ToString();
                        txtmothernamewithsurname.Text = dt.Rows[0]["MOTHER_NAME"].ToString();
                        hdnfammemberid.Value = dt.Rows[0]["FamilymemberID"].ToString();
                        if (!string.IsNullOrEmpty(dt.Rows[0]["RELATIONDESC"].ToString()))
                        {
                            ddlreloffamilymemberwithheadoffamily.ClearSelection();
                            ddlreloffamilymemberwithheadoffamily.Items.FindByText(dt.Rows[0]["RelationDesc"].ToString().Trim()).Selected = true;
                        }
                        if (!string.IsNullOrEmpty(dt.Rows[0]["GENDER"].ToString()))
                        {
                            ddlgender.ClearSelection();
                            ddlgender.Items.FindByText(dt.Rows[0]["GENDER"].ToString().Trim()).Selected = true;
                        }
                        txtaadhar.Text = dt.Rows[0]["AADHAR"].ToString();
                        txtphone.Text = dt.Rows[0]["PHONE_NUMBER"].ToString();
                        txtdateofbirth.Text = dt.Rows[0]["DATE_OF_BIRTH"].ToString();
                        BindCastes();
                        if (!string.IsNullOrEmpty(dt.Rows[0]["CASTEID"].ToString()))
                        {
                            ddlcaste.ClearSelection();
                            ddlcaste.Items.FindByValue(dt.Rows[0]["CASTEID"].ToString().Trim()).Selected = true;
                            //  ddlcaste.SelectedValue = dt.Rows[0]["CASTEID"].ToString().Trim;
                        }
                        Bindsubcasts(ddlcaste.SelectedValue.Trim());
                        if (!string.IsNullOrEmpty(dt.Rows[0]["SUB_CASTEID"].ToString()))
                        {
                            ddlsubcaste.ClearSelection();
                            //ddlsubcaste.Items.FindByValue(dt.Rows[0]["SUB_CASTEID"].ToString().Trim()).Selected = true;
                            ddlsubcaste.SelectedValue = dt.Rows[0]["SUB_CASTEID"].ToString().Trim();
                        }
                        if (!string.IsNullOrEmpty(dt.Rows[0]["MARRIED_STATUS"].ToString()))
                        {
                            ddlmarried.ClearSelection();
                            ddlmarried.Items.FindByText(dt.Rows[0]["MARRIED_STATUS"].ToString().Trim()).Selected = true;
                        }
                        BindBanks();
                        if (!string.IsNullOrEmpty(dt.Rows[0]["NAME_OF_BANK"].ToString()))
                        {
                            ddlbank.ClearSelection();
                            ddlbank.Items.FindByValue(dt.Rows[0]["NAME_OF_BANK"].ToString().Trim()).Selected = true;
                        }
                        if (!string.IsNullOrEmpty(dt.Rows[0]["CATTLSEHED"].ToString()))
                        {
                            ddlcattleshed.ClearSelection();
                            ddlcattleshed.Items.FindByText(dt.Rows[0]["CATTLSEHED"].ToString().Trim()).Selected = true;
                        }
                        //VBKK 
                        //
                        if (!string.IsNullOrEmpty(dt.Rows[0]["IS_MARRIAGE_CERT_AVAILABLE"].ToString()))
                        {
                            ddlmarriagecertificate.ClearSelection();
                            ddlmarriagecertificate.Items.FindByValue(dt.Rows[0]["IS_MARRIAGE_CERT_AVAILABLE"].ToString().Trim()).Selected = true;
                        }
                        if (!string.IsNullOrEmpty(dt.Rows[0]["IS_BANK_DETAILS_AVAILABLE"].ToString()))
                        {
                            ddlbankdetails.ClearSelection();
                            ddlbankdetails.Items.FindByText(dt.Rows[0]["IS_BANK_DETAILS_AVAILABLE"].ToString().Trim()).Selected = true;
                        }
                        if (!string.IsNullOrEmpty(dt.Rows[0]["IS_DISABLED_PERSON"].ToString()))
                        {
                            ddlpersonwithdisability.ClearSelection();
                            ddlpersonwithdisability.Items.FindByText(dt.Rows[0]["IS_DISABLED_PERSON"].ToString().Trim()).Selected = true;
                        }
                        if (!string.IsNullOrEmpty(dt.Rows[0]["IS_VOTERCARD_AVAILABLE"].ToString()))
                        {
                            ddlvoterid.ClearSelection();
                            ddlvoterid.Items.FindByValue(dt.Rows[0]["IS_VOTERCARD_AVAILABLE"].ToString().Trim()).Selected = true;
                        }
                        //VBKK
                        if (!string.IsNullOrEmpty(dt.Rows[0]["HOUSE_CONDITION"].ToString()))
                        {
                            ddlhousecondition.ClearSelection();
                            ddlhousecondition.Items.FindByValue(dt.Rows[0]["HOUSE_CONDITION"].ToString().Trim()).Selected = true;
                        }
                        if (!string.IsNullOrEmpty(dt.Rows[0]["IS_DRIVING_LICENSE_AVAILABLE"].ToString()))
                        {
                            ddldrivinglicence.ClearSelection();
                            ddldrivinglicence.Items.FindByText(dt.Rows[0]["IS_DRIVING_LICENSE_AVAILABLE"].ToString().Trim()).Selected = true;
                        }
                        if (!string.IsNullOrEmpty(dt.Rows[0]["IS_SCHOOL_TC_AVAILABLE"].ToString()))
                        {
                            ddlschooltc.ClearSelection();
                            ddlschooltc.Items.FindByText(dt.Rows[0]["IS_SCHOOL_TC_AVAILABLE"].ToString().Trim()).Selected = true;
                        }
                        if (!string.IsNullOrEmpty(dt.Rows[0]["IS_ANYOTHER_STUDYCERTIFICATE_AVAILABLE"].ToString()))
                        {
                            ddlstudycertificate.ClearSelection();
                            ddlstudycertificate.Items.FindByText(dt.Rows[0]["IS_ANYOTHER_STUDYCERTIFICATE_AVAILABLE"].ToString().Trim()).Selected = true;
                        }

                        if (!string.IsNullOrEmpty(dt.Rows[0]["IS_MARKS_LIST_AVAILABLE"].ToString()))
                        {
                            ddlmarkslist.ClearSelection();
                            ddlmarkslist.Items.FindByText(dt.Rows[0]["IS_MARKS_LIST_AVAILABLE"].ToString().Trim()).Selected = true;
                        }
                        if (!string.IsNullOrEmpty(dt.Rows[0]["IS_PAN_AVAILABLE"].ToString()))
                        {
                            ddlpan.ClearSelection();
                            ddlpan.Items.FindByText(dt.Rows[0]["IS_PAN_AVAILABLE"].ToString().Trim()).Selected = true;
                        }
                        if (!string.IsNullOrEmpty(dt.Rows[0]["IS_PASSPORT_AVAILABLE"].ToString()))
                        {
                            ddlpassportnumber.ClearSelection();
                            ddlpassportnumber.Items.FindByText(dt.Rows[0]["IS_PASSPORT_AVAILABLE"].ToString().Trim()).Selected = true;
                        }
                        if (!string.IsNullOrEmpty(dt.Rows[0]["IS_PRETTY_KIRANA_SHOP_AVAILABLE"].ToString()))
                        {
                            ddlpettykiranashop.ClearSelection();
                            ddlpettykiranashop.Items.FindByText(dt.Rows[0]["IS_PRETTY_KIRANA_SHOP_AVAILABLE"].ToString().Trim()).Selected = true;
                        }
                        if (!string.IsNullOrEmpty(dt.Rows[0]["IS_TOILET_AVAILABLE"].ToString()))
                        {
                            ddltoilet.ClearSelection();
                            ddltoilet.Items.FindByText(dt.Rows[0]["IS_TOILET_AVAILABLE"].ToString().Trim()).Selected = true;
                        }
                        if (!string.IsNullOrEmpty(dt.Rows[0]["IS_KITCHEN_AVAILABLE"].ToString()))
                        {
                            ddlkitchen.ClearSelection();
                            ddlkitchen.Items.FindByText(dt.Rows[0]["IS_KITCHEN_AVAILABLE"].ToString().Trim()).Selected = true;
                        }
                        //if (!string.IsNullOrEmpty(dt.Rows[0]["IS_TREES_AVAILABLE"].ToString()))
                        //{
                        //    ddltrees.ClearSelection();
                        //    ddltrees.Items.FindByText(dt.Rows[0]["IS_TREES_AVAILABLE"].ToString().Trim()).Selected = true;
                        //}
                        if (!string.IsNullOrEmpty(dt.Rows[0]["ANY_OTHER_ASSETS"].ToString()))
                        {
                            ddlotherassests.ClearSelection();
                            ddlotherassests.Items.FindByText(dt.Rows[0]["ANY_OTHER_ASSETS"].ToString().Trim()).Selected = true;
                        }
                        txtrationcardno.Text = dt.Rows[0]["RATION_CARD"].ToString();
                        txtbankbranch.Text = dt.Rows[0]["NAME_OF_BANK_BRANCH"].ToString();
                        txtbankaccountnumber.Text = dt.Rows[0]["BANK_ACCOUNT"].ToString();
                        txtifsccode.Text = dt.Rows[0]["IFSC"].ToString();
                        txtpanchayat.Text = dt.Rows[0]["PANCHAYAT_DR_NO"].ToString();
                        txthousetax.Text = dt.Rows[0]["HOUSE_TAX_ASSESSMENT_NO"].ToString();
                        txtelectricity.Text = dt.Rows[0]["ELECTRICITY_CONSUMER_NO"].ToString();
                        //SADAREM_NUMBER	VOTER_ID	DRIVING_LICENSE_NUMBER	PAN_NUMBER	PASSPORT_NUMBER,
                        txtpannumber.Text = dt.Rows[0]["PAN_NUMBER"].ToString();
                        txtsadaremnumber.Text = dt.Rows[0]["SADAREM_NUMBER"].ToString();
                        txtvoterid.Text = dt.Rows[0]["VOTER_ID"].ToString();
                        txtdrivinglicence.Text = dt.Rows[0]["DRIVING_LICENSE_NUMBER"].ToString();
                        txtpassport.Text = dt.Rows[0]["PASSPORT_NUMBER"].ToString();
                        txtremarks.Text = dt.Rows[0]["FAMILY_REMARKS"].ToString();
                        //   txtDate.Text = dt.Rows[0]["ResidinginsameDoornumbersince"].ToString(); FAMILY_REMARKS
                        //ddlreloffamilymemberwithheadoffamily ddlgender
                        // ddlcaste ddlsubcaste ddlmarried ddlmarriagecertificate
                        // ddlpersonwithdisability ddlbankdetails ddlbank r
                        // ddlvoterid ddldrivinglicence ddlschooltc ddlstudycertificate ddlmarkslist ddlpan
                        //ddlpassportnumber ddleducationqualification ddloccupation txtpanchayat txthousetax txtelectricity
                        //ddlhousecondition ddlpettykiranashop ddlcattleshed ddltoilet ddlkitchen ddlotherassests ddltrees    IS_PS_CONFIRM
                        BindOccupations();
                        if (!string.IsNullOrEmpty(dt.Rows[0]["OCCUPATIONID"].ToString()))
                        {
                            ddloccupation.ClearSelection();
                            ddloccupation.Items.FindByValue(dt.Rows[0]["OCCUPATIONID"].ToString().Trim()).Selected = true;
                        }
                        BindEducationalQualifications();
                        if (!string.IsNullOrEmpty(dt.Rows[0]["EDUCATION_QUALIFICATIONID"].ToString()))
                        {
                            ddleducationqualification.ClearSelection();
                            ddleducationqualification.Items.FindByValue(dt.Rows[0]["EDUCATION_QUALIFICATIONID"].ToString().Trim()).Selected = true;
                        }
                        //SKILLS_KNOWN TYPES_OF_DISABILITY   IS_HAVING_TRADE_OR_BUSINESS TYPE_OF_BUSINESS 
                        //BUSINESS_DESCRIPTION     IS_OWNER_OR_TENANT    AREA_OF_BUSINESSROOM

                        GetDisabilitymaster();
                        if (!string.IsNullOrEmpty(dt.Rows[0]["TYPES_OF_DISABILITY"].ToString()))
                        {
                            ddltypeofdisability.ClearSelection();
                            ddltypeofdisability.Items.FindByValue(dt.Rows[0]["TYPES_OF_DISABILITY"].ToString().Trim()).Selected = true;
                        }
                        if (!string.IsNullOrEmpty(dt.Rows[0]["IS_HAVING_TRADE_OR_BUSINESS"].ToString()))
                        {
                            ddlishavingtradeorbusiness.ClearSelection();
                            ddlishavingtradeorbusiness.Items.FindByText(dt.Rows[0]["IS_HAVING_TRADE_OR_BUSINESS"].ToString().Trim()).Selected = true;
                        }
                        GeBusinessmaster();
                        if (!string.IsNullOrEmpty(dt.Rows[0]["TYPE_OF_BUSINESS"].ToString()))
                        {
                            ddltypeofbusiness.ClearSelection();
                            ddltypeofbusiness.Items.FindByValue(dt.Rows[0]["TYPE_OF_BUSINESS"].ToString().Trim()).Selected = true;
                        }

                        if (!string.IsNullOrEmpty(dt.Rows[0]["IS_OWNER_OR_TENANT"].ToString()))
                        {
                            ddlisownerortenant.ClearSelection();
                            ddlisownerortenant.Items.FindByValue(dt.Rows[0]["IS_OWNER_OR_TENANT"].ToString().Trim()).Selected = true;
                        }
                        txtbusinessdescription.Text = dt.Rows[0]["BUSINESS_DESCRIPTION"].ToString();
                        txtareaofbusinessroom.Text = dt.Rows[0]["AREA_OF_BUSINESSROOM"].ToString();

                        txtannualincomeoffamily.Text = dt.Rows[0]["ANNUAL_INCOME_FAMILY"].ToString();
                        //Documents
                        //IS_Residing_inthesameDoornumber ResidingSince   OtherResidingAddress
                        if (!string.IsNullOrEmpty(dt.Rows[0]["IS_Residing_inthesameDoornumber"].ToString()))
                        {
                            string isResiding = string.Empty;
                            ddlresidonsamedoorno.ClearSelection();
                            if (dt.Rows[0]["IS_Residing_inthesameDoornumber"].ToString() == "Yes")
                            {
                                isResiding = "Yes";
                                ddlresidonsamedoorno.ClearSelection();
                                ddlresidonsamedoorno.Items.FindByText(isResiding.Trim()).Selected = true;
                                txtDate.Text = dt.Rows[0]["ResidingSince"].ToString();
                            }
                            else
                            {
                                isResiding = "No";
                                ddlresidonsamedoorno.ClearSelection();
                                ddlresidonsamedoorno.Items.FindByText(isResiding.Trim()).Selected = true;
                                txtDate.Text = "";
                            }
                            // OtherResidingAddress txtresidancelocation
                            if (dt.Rows[0]["IS_Residing_inthesameDoornumber"].ToString() == "No")
                            {
                                isResiding = "No";
                                ddlresidonsamedoorno.ClearSelection();
                                ddlresidonsamedoorno.Items.FindByText(isResiding.Trim()).Selected = true;
                                txtresidancelocation.Text = dt.Rows[0]["OtherResidingAddress"].ToString();
                            }
                            else
                            {
                                isResiding = "Yes";
                                ddlresidonsamedoorno.ClearSelection();
                                ddlresidonsamedoorno.Items.FindByText(isResiding.Trim()).Selected = true;
                                txtresidancelocation.Text = "";
                            }
                        }
                        GetSkills();
                        if (!string.IsNullOrEmpty(dt.Rows[0]["SKILLS_KNOWN"].ToString()))
                        {
                            ddlskillsknown.ClearSelection();
                            ddlskillsknown.Items.FindByValue(dt.Rows[0]["SKILLS_KNOWN"].ToString().Trim()).Selected = true;
                        }
                    }                    
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
        }

        private void BindPetitionFamilyDetails(string RowID)
        {
            string HHSID = string.Empty;
            string FamilyMemberid = string.Empty;
            sesDropdownBal obj = new sesDropdownBal();
            DataTable dtpetition = obj.Get_Petition_Familydetails(RowID);
            try
            {
                if (dtpetition.Rows.Count > 0)
                {
                    lblmembername.InnerText = dtpetition.Rows[0]["Name"].ToString();
                    txtnameoffamilymember.Text = dtpetition.Rows[0]["NAME"].ToString();
                    txtaadhar.Text = dtpetition.Rows[0]["AADHAR"].ToString();
                    if (dtpetition.Rows[0]["RelationDesc"].ToString() != "")
                    {
                        lblmemberrelationwithhead.InnerText = dtpetition.Rows[0]["RelationDesc"].ToString();
                        ddlreloffamilymemberwithheadoffamily.ClearSelection();
                        ddlreloffamilymemberwithheadoffamily.Items.FindByText(dtpetition.Rows[0]["RelationDesc"].ToString().Trim()).Selected = true;
                    }
                    lblhhsid.InnerText = dtpetition.Rows[0]["HOUSEHOLD_ID"].ToString();
                    if (!string.IsNullOrEmpty(dtpetition.Rows[0]["HOUSEHOLD_ID"].ToString()))
                    {
                        HHSID = dtpetition.Rows[0]["HOUSEHOLD_ID"].ToString();
                        Session["HHSID"] = HHSID;
                        hdnHHSID.Value = HHSID;
                    }
                    if (!string.IsNullOrEmpty(dtpetition.Rows[0]["FamilymemberID"].ToString()))
                    {
                        FamilyMemberid = dtpetition.Rows[0]["FamilymemberID"].ToString();
                        Session["FamilyMemberid"] = FamilyMemberid;
                        hdnfammemberid.Value = FamilyMemberid;
                    }

                    //txtWeaverName.Text = dtaadhaardetails.Tables[0].Rows[0]["WeaverName"].ToString();
                }
            }
            catch
            {

            }
        }
        private void BindCattle(string Rowid, string HHSID)
        {
            sesDropdownBal obj = new sesDropdownBal();
            DataTable dt = obj.GetCattleDetails(Rowid, HHSID);
            try
            {
                if (dt.Rows.Count > 0)
                {
                    // grdCattle.DataSource = dt;
                    // grdCattle.DataBind();
                }
                else
                {
                    // grdCattle.DataSource = null;
                    // grdCattle.DataBind();
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
        }
        //private void BindTrees(string Rowid)
        //{
        //    sesDropdownBal obj = new sesDropdownBal();
        //    DataTable dt = obj.GetTreesDetails(Rowid);
        //    try
        //    {
        //        if (dt.Rows.Count > 0)
        //        {
        //            grdtrees.DataSource = dt;
        //            grdtrees.DataBind();
        //        }
        //        else
        //        {
        //            grdtrees.DataSource = null;
        //            grdtrees.DataBind();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ex.Message.ToString();
        //    }
        //}
        private void BindHouseconstructionType()
        {
            sesDropdownBal obj = new sesDropdownBal();
            DataTable dt = obj.GetHouseconstructionType();
            try
            {
                if (dt.Rows.Count > 0)
                {
                    ddlhousecondition.DataSource = dt;
                    ddlhousecondition.DataTextField = "HouseTypeDesc";
                    ddlhousecondition.DataValueField = "HouseTypeID";
                    ddlhousecondition.DataBind();
                }
                ddlhousecondition.Items.Insert(0, new ListItem("select", "0"));
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
        }
        public void Bindtoken()
        {
            UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
            if (portalUser != null)
            {
                hfuserid.Value = portalUser.UserID.ToString();
            }
            else
            {
                hfuserid.Value = "";
            }
            SignBAL sbal = new SignBAL();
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
        #endregion

        #region PostBack Events

        protected void ddlcaste_SelectedIndexChanged(object sender, EventArgs e)
        {
            Bindsubcasts(ddlcaste.SelectedItem.Value);
        }
        protected void btnback_Click(object sender, EventArgs e)
        {
            string rowid = Session["RowID"].ToString();
            string hhsid = Session["HHSID"].ToString();

            //string sesprojectname = hhpname.Value;
            //string sespid = hhpid.Value;
            //Response.Redirect("~/Views/SesV2/HHSfamilyConformation.aspx?" + QStringEncDecrypt.Encrypt("HHSID=" + HHSID + "&ProjectName=" + sesprojectname + "&PNID=" + sespid));
            Response.Redirect("HHSfamilyConformation_V3.aspx?" + QStringEncDecrypt.Encrypt("HHSID=" + hhsid));
        }
        protected void ddlreloffamilymemberwithheadoffamily_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindFamilyDetails(ddlreloffamilymemberwithheadoffamily.SelectedItem.Value);
        }

        //protected void buttonsave_Click(object sender, EventArgs e)
        //{
        //    sesDropdownBal obj = new sesDropdownBal();
        //    string Remarks = txtremarks.Text;
        //    string rowid = Session["RowID"].ToString();
        //    string hhsid = Session["HHSID"].ToString();
        //    DataTable dt = obj.UpdatePSConfirmation(rowid, hhsid, Remarks);
        //    if (dt.Rows.Count > 0)
        //    {
        //        string ID = dt.Rows[0]["ID"].ToString();
        //        if (ID == "1")
        //        {
        //            string url = "~/Views/SesV3/HHSfamilyConformation_V3.aspx?" + QStringEncDecrypt.Encrypt("HHSID=" + hhsid);
        //            // ScriptManager.RegisterStartupScript(this, typeof(Page), "script", "alert('Approve Successful!')", true);
        //            ScriptManager.RegisterStartupScript(this, typeof(Page), "script", "alert('Approve Successful!');window.location='" + url + "'", true);
        //            // ScriptManager.RegisterStartupScript(this, typeof(Page), "script", "$('#esignpopup').modal('show')", true);
        //        }
        //        else
        //        {
        //            ScriptManager.RegisterStartupScript(this, typeof(Page), "script", "alert('Failed!')", true);
        //        }
        //    }
        //}

        protected void btnreject_Click(object sender, EventArgs e)
        {
            //string rowid = Session["RowID"].ToString();
            //string hhsid = Session["HHSID"].ToString();
            //UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
            //string userid = portalUser.UserID;
            //sesDropdownBal obj = new sesDropdownBal();
            ////DataTable dt = obj.RejectBeneficiary(HHSID, RowId, "N", userid);
            //DataTable dt = obj.RejectBeneficiary(hhsid, rowid, "N", userid);
            //if (dt.Rows[0]["ID"].ToString() == "1")
            //{
            //    //ScriptManager.RegisterStartupScript(this, typeof(Page), "script", "if alert('Beneficiary Rejected!')", true);
            //    Response.Redirect("~/Views/SesV2/HHSfamilyConformation.aspx?" + QStringEncDecrypt.Encrypt("HHSID=" + hhsid));
            //}
            //else
            //{
            //    Response.Write("<script>alert('something went wrong. Please try again!');</script>");
            //}
        }

        protected void btnsign_Click(object sender, EventArgs e)
        {
            sesDropdownBal obj = new sesDropdownBal();
            string Remarks = txtremarks.Text;
            string rowid = Session["RowID"].ToString();

            string hhsid = Session["HHSID"].ToString();
            //DataTable dt = obj.UpdatePSConfirmation(RowId, HHSID, Remarks);
            DataTable dt = obj.UpdatePSConfirmation(rowid, hhsid, Remarks);
            if (dt.Rows.Count > 0)
            {
                string ID = dt.Rows[0]["ID"].ToString();
                if (ID == "1")
                {
                    string url = "HHSfamilyConformation_V3.aspx?" + QStringEncDecrypt.Encrypt("HHSID=" + hhsid);
                    // string url = "HHSfamilyConformation.aspx?" + QStringEncDecrypt.Encrypt("HHSID=" + HHSID);
                    // ScriptManager.RegisterStartupScript(this, typeof(Page), "script", "alert('Approve Successful!')", true);
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "script", "alert('Approve Successful!');window.location='" + url + "'", true);
                    // ScriptManager.RegisterStartupScript(this, typeof(Page), "script", "$('#esignpopup').modal('show')", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "script", "alert('Failed!')", true);
                }
            }
        }


        #endregion
        #region Web Methods

        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public static string GetData(string token, string certificate, string dataType, string dataSign, string encryptedText, string decryptedText)
        {
            string returnResult = string.Empty;
            //// need to implement database saving logic                                                                                                                                                                             
            return returnResult;
        }


        [WebMethod]
        public static string Updatesesdetails(sessurveydetailsparams inputparamJSON)
        {


            string rowid = HttpContext.Current.Session["RowID"].ToString();
            string hhsid = HttpContext.Current.Session["HHSID"].ToString();
            string jsonResult = "";
            try
            {
                string Userid = string.Empty;
                //string RowId = 
                UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
                JavaScriptSerializer js = new JavaScriptSerializer();
                string json = js.Serialize(inputparamJSON);
                sessurveydetailsparams sesdetails = new System.Web.Script.Serialization.JavaScriptSerializer().Deserialize<sessurveydetailsparams>(json);
                sesDropdownBal objbal = new sesDropdownBal();
                DataTable dt_sesdetailsupdate = new DataTable();
                if (portalUser != null)
                {
                    Userid = portalUser.UserID.ToString().Trim();
                    dt_sesdetailsupdate = objbal.updateSESdetails(rowid, sesdetails.ColumnID, sesdetails.Value, Userid, hhsid);
                    if (dt_sesdetailsupdate.Rows.Count > 0)
                    {
                        //string msg = dt_sesdetailsupdate.Rows[0]["Msg"].ToString().Trim();
                        string id = dt_sesdetailsupdate.Rows[0]["ID"].ToString().Trim();
                        jsonResult = JsonConvert.SerializeObject(id);//msg
                        jsonResult.Replace(@"\", string.Empty);
                    }
                }
                else
                {
                }
            }
            catch (Exception ex)
            {
                jsonResult = JsonConvert.SerializeObject(ex.Message.ToString());
                jsonResult.Replace(@"\", string.Empty);
            }
            return jsonResult;
        }

        [WebMethod]
        public static string GetsesDataUpdatedTrack(sesdetailsUpdateTrackparams inputparamJSON)
        {
            string rowid = HttpContext.Current.Session["RowID"].ToString();
            string hhsid = HttpContext.Current.Session["HHSID"].ToString();

            string jsonResult = "";
            try
            {

                string Userid = string.Empty;
                //string RowId = 
                UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
                JavaScriptSerializer js = new JavaScriptSerializer();
                string json = js.Serialize(inputparamJSON);
                sesdetailsUpdateTrackparams sesdetails = new System.Web.Script.Serialization.JavaScriptSerializer().Deserialize<sesdetailsUpdateTrackparams>(json);
                sesDropdownBal objbal = new sesDropdownBal();
                DataTable dt_sesdetailsupdate = new DataTable();
                if (portalUser != null)
                {
                    Userid = portalUser.UserID.ToString().Trim();
                    dt_sesdetailsupdate = objbal.GetsesDataUpdatedTrack(rowid, sesdetails.ColumnID, Userid, hhsid);
                    if (dt_sesdetailsupdate.Rows.Count > 0)
                    {
                        //  string msg = dt_sesdetailsupdate.Rows[0]["Msg"].ToString().Trim();
                        jsonResult = JsonConvert.SerializeObject(dt_sesdetailsupdate);
                        jsonResult.Replace(@"\", string.Empty);
                    }
                }
            }
            catch (Exception ex)
            {
                jsonResult = JsonConvert.SerializeObject(ex.Message.ToString());
                jsonResult.Replace(@"\", string.Empty);
            }
            return jsonResult;
        }
        [WebMethod]
        public static string UpdateCattleCount(CattleCountParams inputparamJSON)
        {
            string rowid = HttpContext.Current.Session["RowID"].ToString();
            string hhsid = HttpContext.Current.Session["HHSID"].ToString();
            string jsonResult = "";
            try
            {
                string Userid = string.Empty;
                //string RowId = 
                UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
                JavaScriptSerializer js = new JavaScriptSerializer();
                string json = js.Serialize(inputparamJSON);
                CattleCountParams cattledetails = new System.Web.Script.Serialization.JavaScriptSerializer().Deserialize<CattleCountParams>(json);
                sesDropdownBal objbal = new sesDropdownBal();
                DataTable dt_cattledetailsupdate = new DataTable();
                if (portalUser != null)
                {
                    Userid = portalUser.UserID.ToString().Trim();
                    dt_cattledetailsupdate = objbal.UpdateCattleCount(rowid, cattledetails.CattleID, cattledetails.CattleCount, Userid, hhsid);
                    if (dt_cattledetailsupdate.Rows.Count > 0)
                    {
                        string msg = dt_cattledetailsupdate.Rows[0]["MSG"].ToString().Trim();
                        string ID = dt_cattledetailsupdate.Rows[0]["ID"].ToString().Trim();
                        jsonResult = JsonConvert.SerializeObject(ID);
                        jsonResult.Replace(@"\", string.Empty);
                    }
                }
            }
            catch (Exception ex)
            {
                jsonResult = JsonConvert.SerializeObject(ex.Message.ToString());
                jsonResult.Replace(@"\", string.Empty);
            }
            return jsonResult;
        }
        [WebMethod]
        public static string UpdateTreeCount(TreeCountParams inputparamJSON)
        {
            string rowid = HttpContext.Current.Session["RowID"].ToString();
            string hhsid = HttpContext.Current.Session["HHSID"].ToString();
            string jsonResult = "";
            try
            {
                string Userid = string.Empty;
                //string RowId = 
                UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
                JavaScriptSerializer js = new JavaScriptSerializer();
                string json = js.Serialize(inputparamJSON);
                TreeCountParams Treedetails = new System.Web.Script.Serialization.JavaScriptSerializer().Deserialize<TreeCountParams>(json);
                sesDropdownBal objbal = new sesDropdownBal();
                DataTable dt_Treedetailsupdate = new DataTable();
                if (portalUser != null)
                {
                    Userid = portalUser.UserID.ToString().Trim();
                    dt_Treedetailsupdate = objbal.UpdateTreeCount(rowid, Treedetails.TreeID, Treedetails.TreeCount, Userid);
                    if (dt_Treedetailsupdate.Rows.Count > 0)
                    {
                        string msg = dt_Treedetailsupdate.Rows[0]["MSG"].ToString().Trim();
                        string ID = dt_Treedetailsupdate.Rows[0]["ID"].ToString().Trim();
                        jsonResult = JsonConvert.SerializeObject(ID);
                        jsonResult.Replace(@"\", string.Empty);
                    }
                }
            }
            catch (Exception ex)
            {
                jsonResult = JsonConvert.SerializeObject(ex.Message.ToString());
                jsonResult.Replace(@"\", string.Empty);
            }
            return jsonResult;
        }


        [WebMethod]
        public static string sign_New(string projectID, string Aadhaar, string tokenid, string Digitaltokenkeyid, string siginingtext, string hashcode, string createdby)
        {
            string jsonResult = "";
            try
            {
                sesDropdownBal obj = new sesDropdownBal();
                DataTable dt = obj.Insert_Hashdata_OnSign_new(projectID, Aadhaar, tokenid, Digitaltokenkeyid, siginingtext, hashcode, createdby);
                if (dt.Rows.Count > 0)
                {
                    string ID = dt.Rows[0]["ID"].ToString();
                    string succ = dt.Rows[0]["Msg"].ToString();
                    //if (ID == "1")
                    //{

                    jsonResult = JsonConvert.SerializeObject(ID);
                    jsonResult.Replace(@"\", string.Empty);
                    // }
                }
            }
            catch (Exception ex)
            {
                jsonResult = JsonConvert.SerializeObject(ex.Message.ToString());
                jsonResult.Replace(@"\", string.Empty);
            }
            return jsonResult;
        }

        [WebMethod]
        public static string Approve(string Remarks)
        {
            string rowid = HttpContext.Current.Session["RowID"].ToString();

            string hhsid = HttpContext.Current.Session["HHSID"].ToString();
            string jsonResult = "";
            try
            {



                sesDropdownBal obj = new sesDropdownBal();
                DataTable dt = obj.UpdatePSConfirmation(rowid, hhsid, Remarks);
                if (dt.Rows.Count > 0)
                {
                    string ID = dt.Rows[0]["ID"].ToString();
                    if (ID == "1")
                    {
                        string url = "success" + "|" + "HHSfamilyConformation_V3.aspx?" + QStringEncDecrypt.Encrypt("HHSID=" + hhsid);
                        // ScriptManager.RegisterStartupScript(this, typeof(Page), "script", "alert('Approve Successful!')", true);
                        //ScriptManager.RegisterStartupScript(this, typeof(Page), "script", "alert('Approve Successful!');window.location='" + url + "'", true);
                        // ScriptManager.RegisterStartupScript(this, typeof(Page), "script", "$('#esignpopup').modal('show')", true);
                        jsonResult = JsonConvert.SerializeObject(url);
                        jsonResult.Replace(@"\", string.Empty);
                    }
                    else
                    {
                        // ScriptManager.RegisterStartupScript(this, typeof(Page), "script", "alert('Failed!')", true);
                    }
                }
            }
            catch (Exception ex)
            {
                jsonResult = JsonConvert.SerializeObject(ex.Message.ToString());
                jsonResult.Replace(@"\", string.Empty);
            }
            return jsonResult;
        }
        [WebMethod]
        public static string Reject(string Remarks)
        {
            string rowid = HttpContext.Current.Session["RowID"].ToString();

            string hhsid = HttpContext.Current.Session["HHSID"].ToString();
            string jsonResult = "";
            try
            {
                UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
                string userid = portalUser.UserID;
                sesDropdownBal obj = new sesDropdownBal();
                DataTable dt = obj.RejectBeneficiary(hhsid, rowid, "N", userid);
                if (dt.Rows[0]["ID"].ToString() == "1")
                {
                    string url = "success" + "|" + "HHSfamilyConformation_V3.aspx?" + QStringEncDecrypt.Encrypt("HHSID=" + hhsid);
                    //ScriptManager.RegisterStartupScript(this, typeof(Page), "script", "if alert('Beneficiary Rejected!')", true);
                    //Response.Redirect("~/Views/SesV2/HHSfamilyConformation.aspx?" + QStringEncDecrypt.Encrypt("HHSID=" + HHSID));
                    jsonResult = JsonConvert.SerializeObject(url);
                    jsonResult.Replace(@"\", string.Empty);
                }
                else
                {
                    //Response.Write("<script>alert('something went wrong. Please try again!');</script>");
                }
            }
            catch (Exception ex)
            {
                jsonResult = JsonConvert.SerializeObject(ex.Message.ToString());
                jsonResult.Replace(@"\", string.Empty);
            }
            return jsonResult;

        }


        #endregion

        protected void buttonsave_Click(object sender, EventArgs e)
        {
            UpdateHhsdetails();





            //sesDropdownBal obj = new sesDropdownBal();
            //string Remarks = txtremarks.Text;
            //string rowid = Session["RowID"].ToString();
            //string hhsid = Session["HHSID"].ToString();

            // DataTable dt = obj.UpdatePSConfirmation(rowid, hhsid, Remarks);
            //if (dt.Rows.Count > 0)
            //{
            //    string ID = dt.Rows[0]["ID"].ToString();
            //    if (ID == "1")
            //    {
            //        //UpdateHhsdetails();
            //        string url = "HHSfamilyConformation_V3.aspx?" + QStringEncDecrypt.Encrypt("HHSID=" + hhsid);
            //        Response.Redirect(url, true);
            //        // ScriptManager.RegisterStartupScript(this, typeof(Page), "script", "alert('Approve Successful!')", true);
            //        //ScriptManager.RegisterStartupScript(this, typeof(Page), "script", "alert('Approve Successful!');window.location='" + url + "'", true);
            //        // ScriptManager.RegisterStartupScript(this, typeof(Page), "script", "$('#esignpopup').modal('show')", true);
            //    }
            //    else
            //    {
            //        ScriptManager.RegisterStartupScript(this, typeof(Page), "script", "alert('Failed!')", true);
            //    }
            //}

        }
        public void UpdateHhsdetails()
        {
            try
            {
                UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];

                sesDropdownBal obj = new sesDropdownBal();
                AddHhhsMemberDetails objParams = new AddHhhsMemberDetails();
                objParams.Rowid = Session["RowID"].ToString();
                objParams.Gender = ddlgender.SelectedItem.Text.Trim();
                objParams.CasteId = ddlcaste.SelectedValue.Trim();
                if (ddlcaste.SelectedValue != "0")
                {
                    objParams.Sub_Casteid = ddlsubcaste.SelectedValue.Trim();
                }
                else if (ddlcaste.SelectedValue == "0")
                {
                    objParams.Sub_Casteid = "";
                }
                objParams.RationCard = txtrationcardno.Text.Trim();
                objParams.OccupationId = ddloccupation.SelectedValue.Trim();
                objParams.Disabled_Person = ddlpersonwithdisability.SelectedItem.Text.Trim();
                if (ddlpersonwithdisability.SelectedValue == "1")
                {
                    objParams.Typesofdisability = ddltypeofdisability.SelectedValue.Trim();
                    objParams.Sadaremnumber = txtsadaremnumber.Text.Trim();
                }
                else
                {
                    objParams.Typesofdisability = "";
                    objParams.Sadaremnumber = "";
                }
                objParams.EQId = ddleducationqualification.SelectedValue.Trim();
                if (ddleducationqualification.SelectedValue == "686")
                {
                    objParams.Ismarkslistavailable = "";
                    objParams.Isschooltcavailable = "";
                    objParams.Isanyotherstudycertificateavailable = "";
                }
                else
                {
                    objParams.Ismarkslistavailable = ddlmarkslist.SelectedItem.Text.Trim();
                    objParams.Isschooltcavailable = ddlschooltc.SelectedItem.Text.Trim();
                    objParams.Isanyotherstudycertificateavailable = ddlstudycertificate.SelectedItem.Text.Trim();
                }
                objParams.Mobileno = txtphone.Text.Trim();
                objParams.BankDetails_Available = ddlbankdetails.SelectedItem.Text.Trim();
                if (ddlbankdetails.SelectedValue == "1")
                {
                    objParams.BankName = ddlbank.SelectedValue.Trim();
                    objParams.BranchName = txtbankbranch.Text.Trim();
                    objParams.BankAccountno = txtbankaccountnumber.Text.Trim();
                    objParams.Ifsc = txtifsccode.Text.Trim();
                }
                else if (ddlbankdetails.SelectedValue == "2")
                {
                    objParams.BankName = "";
                    objParams.BranchName = "";
                    objParams.BankAccountno = "";
                    objParams.Ifsc = "";
                }
                else
                {

                }
                objParams.FatherName = txtfathernamewithsurname.Text.Trim();
                objParams.MotherName = txtmothernamewithsurname.Text.Trim();
                objParams.MarriedStatus = ddlmarried.SelectedItem.Text.Trim();
                if (ddlmarried.SelectedValue == "1" || ddlmarried.SelectedValue == "3" || ddlmarried.SelectedValue == "4")
                {
                    objParams.MarriageCertificate = ddlmarriagecertificate.SelectedItem.Text.Trim();
                }
                else
                {
                    objParams.MarriageCertificate = "";
                }
                objParams.FamilyRemarks = txtremarks.Text.Trim();
                objParams.Skills = ddlskillsknown.SelectedValue.Trim();
                objParams.Panchyat = txtpanchayat.Text.Trim();
                objParams.HNoTax = txthousetax.Text.Trim();
                objParams.EletricityNo = txtelectricity.Text.Trim();
                objParams.HnoCondition = ddlhousecondition.SelectedValue.Trim();
                objParams.cattlsehed = ddlcattleshed.SelectedItem.Text.Trim();
                if (ddlcattleshed.SelectedValue == "1")
                {
                    objParams.Cattleshedfile = ddlcattleshed.SelectedValue.Trim();
                }
                else
                {
                    objParams.Cattleshedfile = "";
                }
                objParams.FamilyIncome = txtannualincomeoffamily.Text.Trim();
                objParams.Iskitchenavailable = ddlkitchen.SelectedItem.Text.Trim();
                objParams.Istoiletavailable = ddltoilet.SelectedItem.Text.Trim();
                objParams.Isprettykiranashopavailable = ddlpettykiranashop.SelectedItem.Text.Trim();
                // objParams.Cattleshedfile = filecattleshed.SelectedValue.Trim();
                //objParams.Housetaxassessment = ddleducationqualification.SelectedValue.Trim();
                // objParams.Electricityconsumernofile = fileelectricityconsumer.Text.Trim();
                // objParams.Aadharimage = fileaadhaar.SelectedValue.Trim();
                //  objParams.Marriagecertificateimg = filemarriagecertificate.SelectedValue.Trim();
                //objParams.Voteridfile = ddlgender.SelectedValue.Trim();
                // objParams.Persondesiblityfile = ddloccupation.SelectedValue.Trim();
                //objParams.Pancardfile = ddlpersonwithdisability.SelectedValue.Trim();
                //objParams.Castecertificate = ddleducationqualification.SelectedValue.Trim();
                //objParams.Rationcardfile = txtphone.Text.Trim();
                //objParams.Divorcecertificate = ddlbankdetails.SelectedValue.Trim();
                //objParams.Bankdetailsfile = ddlbank.SelectedValue.Trim();
                //objParams.Otherstudycertificatefile = txtbankbranch.Text.Trim();
                //objParams.Deathcertificate = txtbankaccountnumber.Text.Trim();
                //objParams.Backrationcardfile = txtifsccode.Text.Trim();
                objParams.Createdby = portalUser.UserID.ToString();
                objParams.Isvotercardavailable = ddlvoterid.SelectedValue.Trim();
                if (ddlvoterid.SelectedValue == "1")
                {
                    objParams.Voterid = txtvoterid.Text.Trim();
                }
                else
                {
                    objParams.Voterid = "";
                }

                objParams.Isdrivinglicenseavailable = ddldrivinglicence.SelectedItem.Text.Trim();
                if (ddldrivinglicence.SelectedValue == "1")
                {
                    objParams.Drivinglicensenumber = txtdrivinglicence.Text.Trim();
                }
                else
                {
                    objParams.Drivinglicensenumber = "";
                }

                objParams.Ispanavailable = ddlpan.SelectedItem.Text.Trim();
                if (ddlpan.SelectedValue == "1")
                {
                    objParams.Pannumber = txtpannumber.Text.Trim();
                }
                else
                {
                    objParams.Pannumber = "";
                }
                objParams.Ispassportavailable = ddlpassportnumber.SelectedItem.Text.Trim();
                if (ddlpassportnumber.SelectedValue == "1")
                {
                    objParams.Passportnumber = txtpassport.Text.Trim();
                }
                else
                {
                    objParams.Passportnumber = "";
                }
                objParams.Anyotherassets = ddlotherassests.SelectedItem.Text.Trim();
                objParams.Dateofbirth = txtdateofbirth.Text.Trim();
                objParams.Isresidinginthesamedoornumber = ddlresidonsamedoorno.SelectedItem.Text.Trim();
                if (ddlresidonsamedoorno.SelectedValue == "1")
                {
                    objParams.ResidinginsameDoornumbersince = txtDate.Text.Trim();
                    objParams.OtherResidingAddress = "";
                }
                if (ddlresidonsamedoorno.SelectedValue == "2")
                {
                    objParams.OtherResidingAddress = txtresidancelocation.Text.Trim();
                    objParams.ResidinginsameDoornumbersince = "";
                }

                objParams.Ishavingtradeorbusiness = ddlishavingtradeorbusiness.SelectedItem.Text.Trim();
                if (ddlishavingtradeorbusiness.SelectedValue == "1")
                {
                    objParams.Typeofbusiness = ddltypeofbusiness.SelectedValue.Trim();
                    objParams.Businessdescription = txtbusinessdescription.Text.Trim();
                    objParams.Isownerortenant = ddlisownerortenant.SelectedItem.Text.Trim();
                    objParams.Areaofbusinessroom = txtareaofbusinessroom.Text.Trim();
                }
                else
                {
                    objParams.Typeofbusiness = "";
                    objParams.Businessdescription = "";
                    objParams.Isownerortenant = "";
                    objParams.Areaofbusinessroom = "";
                }
                DataTable dt = obj.UpdateAddhhsmember_GS(objParams);
                string hhsid = Session["HHSID"].ToString();
                if (dt.Rows.Count > 0)
                {
                    string ID = dt.Rows[0]["ID"].ToString();
                    if (ID == "1")
                    {
                        //UpdateHhsdetails();
                        string url = "HHSfamilyConformation_V3.aspx?" + QStringEncDecrypt.Encrypt("HHSID=" + hhsid);
                        Response.Redirect(url, true);
                        // ScriptManager.RegisterStartupScript(this, typeof(Page), "script", "alert('Approve Successful!')", true);
                        //ScriptManager.RegisterStartupScript(this, typeof(Page), "script", "alert('Approve Successful!');window.location='" + url + "'", true);
                        // ScriptManager.RegisterStartupScript(this, typeof(Page), "script", "$('#esignpopup').modal('show')", true);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "script", "alert('Failed!')", true);
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error!','Failed','error');", true);
                }


            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
        }

        protected void buttonsavemain_Click(object sender, EventArgs e)
        {
            UpdateHhsdetails();
        }
    }
}