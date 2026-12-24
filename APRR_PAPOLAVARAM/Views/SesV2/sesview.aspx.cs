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

namespace APRR_PAPOLAVARAM.Views.SesV2
{
    public partial class sesview : System.Web.UI.Page
    {
        public static string RowId = string.Empty;
        public static string HHSID = string.Empty;
        public static string Remarks = string.Empty;
        string projectName = "";
        string PNid = "";
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["PortalUser"] == null)
            {
                Response.Redirect("/APRRPACK/Views/Login.aspx");
            }
            else
            {
                if (Request.QueryString["?enc"] != "")
                {
                    string encryptedqstring = Request.QueryString["?enc"].Replace(" ", "+");
                    string path = QStringEncDecrypt.Decrypt(encryptedqstring);
                    if (path.Contains("ROWID"))
                    // if (path.Contains("ROWID") && path.Contains("ProjectName") && path.Contains("PNID"))
                    {
                        //string ID = "";
                        // string pid = "";
                        string[] QueryStringparameters = path.Split(new char[] { '&' });
                        if (QueryStringparameters != null)
                        {
                            RowId = QueryStringparameters[0].Split('=')[1].ToString().Trim();
                            // projectName = QueryStringparameters[1].Split('=')[1].ToString().Trim();
                            // PNid = QueryStringparameters[2].Split('=')[1].ToString().Trim();
                            //hhpname.Value = projectName;
                            //hhpid.Value = PNid;
                        }
                    }
                }
                if (!IsPostBack)
                {
                  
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
                    BindFamilyDetails(RowId);
                }
                //Bindtoken();
                //   BindCattle(RowId, HHSID);
                BindTrees(RowId);
               
                Session["RowID"] = RowId;
                hdnrowid.Value = RowId;
            }
        }
        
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
        private void approvebenstatus(string RowID)
        {
            sesDropdownBal obj = new sesDropdownBal();
            DataTable dt = obj.GetFamilyDetails(RowID);
            if (dt.Rows.Count > 0)
            {
                if (!string.IsNullOrEmpty(dt.Rows[0]["IS_PS_CONFIRM"].ToString()))
                {
                    if (dt.Rows[0]["IS_PS_CONFIRM"].ToString() == "Y")
                    {
                        Response.Redirect("~/Views/SesV2/sesview.aspx?" + QStringEncDecrypt.Encrypt("ROWID=" + RowID));//~/Views/SesV2/
                                                                                                                       // txtremarks.Text = dt.Rows[0]["FAMILY_REMARKS"].ToString();
                                                                                                                       //   divapproval.Visible = false;
                    }
                    else
                    {
                    }
                }
            }
        }
        private void BindFamilyDetails(string RowID)
        {
            sesDropdownBal obj = new sesDropdownBal();
            DataTable dt = obj.GetFamilyDetails(RowID);
            try
            {
                if (dt.Rows.Count > 0)
                {
                    lblhhsid.InnerText = dt.Rows[0]["HOUSEHOLD_ID"].ToString();
                    HHSID = dt.Rows[0]["HOUSEHOLD_ID"].ToString();
                    Session["HHSID"] = HHSID;
                    hdnHHSID.Value = HHSID;
                    lblmembername.InnerText = dt.Rows[0]["Name"].ToString();
                    // lblmemberrelationwithhead.InnerText = dt.Rows[0]["RELATIONID"].ToString();
                    lblmemberrelationwithhead.InnerText = dt.Rows[0]["RELATIONDESC"].ToString();//RELATIONDESC
                    txtnameoffamilymember.Text = dt.Rows[0]["Name"].ToString();
                    txtfathernamewithsurname.Text = dt.Rows[0]["FATHER_NAME"].ToString();
                    txtmothernamewithsurname.Text = dt.Rows[0]["MOTHER_NAME"].ToString();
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
                        ddlmarriagecertificate.Items.FindByText(dt.Rows[0]["IS_MARRIAGE_CERT_AVAILABLE"].ToString().Trim()).Selected = true;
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
                        ddlvoterid.Items.FindByText(dt.Rows[0]["IS_VOTERCARD_AVAILABLE"].ToString().Trim()).Selected = true;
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
                    if (!string.IsNullOrEmpty(dt.Rows[0]["IS_TREES_AVAILABLE"].ToString()))
                    {
                        ddltrees.ClearSelection();
                        ddltrees.Items.FindByText(dt.Rows[0]["IS_TREES_AVAILABLE"].ToString().Trim()).Selected = true;
                    }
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

                    if (!string.IsNullOrEmpty(dt.Rows[0]["EDUCATION_QUALIFICATIONID"].ToString()))
                    {
                        ddleducationqualification.ClearSelection();
                        ddleducationqualification.Items.FindByValue(dt.Rows[0]["EDUCATION_QUALIFICATIONID"].ToString().Trim()).Selected = true;
                    }
                    //SKILLS_KNOWN TYPES_OF_DISABILITY   IS_HAVING_TRADE_OR_BUSINESS TYPE_OF_BUSINESS 
                    //BUSINESS_DESCRIPTION     IS_OWNER_OR_TENANT    AREA_OF_BUSINESSROOM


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
                            ddlresidonsamedoorno.Items.FindByText(isResiding.Trim()).Selected = true;
                            txtDate.Text = dt.Rows[0]["ResidingSince"].ToString();
                        }
                        else
                        {
                            isResiding = "No";
                            ddlresidonsamedoorno.Items.FindByText(isResiding.Trim()).Selected = true;
                            txtDate.Text = "";
                        }
                        // OtherResidingAddress txtresidancelocation
                        if (dt.Rows[0]["IS_Residing_inthesameDoornumber"].ToString() == "No")
                        {
                            isResiding = "No";
                            ddlresidonsamedoorno.Items.FindByText(isResiding.Trim()).Selected = true;
                            txtresidancelocation.Text = dt.Rows[0]["OtherResidingAddress"].ToString();
                        }
                        else
                        {
                            isResiding = "Yes";
                            ddlresidonsamedoorno.Items.FindByText(isResiding.Trim()).Selected = true;
                            txtresidancelocation.Text = "";
                        }
                    }
                    if (!string.IsNullOrEmpty(dt.Rows[0]["SKILLS_KNOWN"].ToString()))
                    {
                        ddlskillsknown.ClearSelection();
                        ddlskillsknown.Items.FindByValue(dt.Rows[0]["SKILLS_KNOWN"].ToString().Trim()).Selected = true;
                    }
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
        }
        protected void ddlcaste_SelectedIndexChanged(object sender, EventArgs e)
        {
            Bindsubcasts(ddlcaste.SelectedItem.Value);
        }
        protected void btnback_Click(object sender, EventArgs e)
        {
            //string sesprojectname = hhpname.Value;
            //string sespid = hhpid.Value;
            //Response.Redirect("~/Views/SesV2/HHSfamilyConformation.aspx?" + QStringEncDecrypt.Encrypt("HHSID=" + HHSID + "&ProjectName=" + sesprojectname + "&PNID=" + sespid));
            Response.Redirect("HHSfamilyConformation.aspx?" + QStringEncDecrypt.Encrypt("HHSID=" + HHSID));

        }
        protected void ddlreloffamilymemberwithheadoffamily_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindFamilyDetails(ddlreloffamilymemberwithheadoffamily.SelectedItem.Value);
        }
        public static string savefile(string RowID, string ColumnID, System.Web.UI.WebControls.FileUpload file)//colum iD 
        {
            // string dt = DateTime.Now.ToString("dd_MM_yyyy_hh_mm_ss_tt");
            string FinalSavePath = string.Empty;
            string pathsave = string.Empty;
            string AccessPath = "https://elarrmuat.ap.gov.in/APRRPAKDOCS/HHSDocuments";
            //https://uat-apcrda.aptonline.in:8443/APRRPackagesDocs/222/55/55.jpg    //rowID/AAdhar(column ID)/filename(columnID.jpg)
            string path = ConfigurationManager.AppSettings["APRRPackagesDocs"] + "\\" + RowId + "\\" + ColumnID;
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            string fileName = string.Empty;
            if (file.FileName != "")
            {
                fileName = Path.GetFileNameWithoutExtension(file.FileName);
                //String ret = Regex.Replace(fileName.Trim(), "[^A-Za-z0-9_. ]+", "");
                String ret = ColumnID;
                pathsave = path + "\\" + ret + Path.GetExtension(file.FileName);
                file.SaveAs(pathsave);
                FinalSavePath = AccessPath + "/" + RowId + "/" + ColumnID + Path.GetExtension(file.FileName);
            }
            return FinalSavePath;
        }
        protected void buttonsave_Click(object sender, EventArgs e)
        {
            //sesDropdownBal obj = new sesDropdownBal();
            //string Remarks = txtremarks.Text;
            ////if  hdnsuccess.Value == "S";
            //DataTable dt = obj.UpdatePSConfirmation(RowId, HHSID, Remarks);
            //if (dt.Rows.Count > 0)
            //{
            //    string ID = dt.Rows[0]["ID"].ToString();
            //    if (ID == "1")
            //    {
            //        string url = "HHSfamilyConformation.aspx?" + QStringEncDecrypt.Encrypt("HHSID=" + HHSID);
            //        // ScriptManager.RegisterStartupScript(this, typeof(Page), "script", "alert('Approve Successful!')", true);
            //        ScriptManager.RegisterStartupScript(this, typeof(Page), "script", "alert('Approve Successful!');window.location='" + url + "'", true);
            //        // ScriptManager.RegisterStartupScript(this, typeof(Page), "script", "$('#esignpopup').modal('show')", true);
            //    }
            //    else
            //    {
            //        ScriptManager.RegisterStartupScript(this, typeof(Page), "script", "alert('Failed!')", true);
            //    }
            //}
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
        private void BindTrees(string Rowid)
        {
            sesDropdownBal obj = new sesDropdownBal();
            DataTable dt = obj.GetTreesDetails(Rowid);
            try
            {
                if (dt.Rows.Count > 0)
                {
                    grdtrees.DataSource = dt;
                    grdtrees.DataBind();
                }
                else
                {
                    grdtrees.DataSource = null;
                    grdtrees.DataBind();
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
        }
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
        public void BindColumnIds()
        {
            sesDropdownBal obj = new sesDropdownBal();
            DataTable dt = obj.GetColumnsIds();
            try
            {
                if (dt.Rows.Count > 0)
                {
                    //Basic Details
                    hdnnameoffamilymember.Value = dt.Rows[5]["ColumnID"].ToString();
                    hdnfathernamewithsurname.Value = dt.Rows[22]["ColumnID"].ToString();
                    hdnmothernamewithsurname.Value = dt.Rows[23]["ColumnID"].ToString();
                    hdnreloffamilymemberwithheadoffamily.Value = dt.Rows[14]["ColumnID"].ToString();
                    hdngender.Value = dt.Rows[7]["ColumnID"].ToString();
                    hdnaadhar.Value = dt.Rows[10]["ColumnID"].ToString();
                    hdnphone.Value = dt.Rows[16]["ColumnID"].ToString();
                    hdndateofbirth.Value = dt.Rows[6]["ColumnID"].ToString();
                    hdncaste.Value = dt.Rows[8]["ColumnID"].ToString();
                    hdnsubcaste.Value = dt.Rows[9]["ColumnID"].ToString();
                    hdnmarried.Value = dt.Rows[24]["ColumnID"].ToString();
                    hdnmarriagecertificate.Value = dt.Rows[25]["ColumnID"].ToString();
                    hdnrationcardno.Value = dt.Rows[11]["ColumnID"].ToString();
                    hdnpersonwithdisability.Value = dt.Rows[13]["ColumnID"].ToString();
                    hdnvoterid.Value = dt.Rows[86]["ColumnID"].ToString();
                    hdndrivinglicence.Value = dt.Rows[87]["ColumnID"].ToString();
                    hdnschooltc.Value = dt.Rows[88]["ColumnID"].ToString();
                    hdnstudycertificate.Value = dt.Rows[89]["ColumnID"].ToString();
                    hdnmarkslist.Value = dt.Rows[90]["ColumnID"].ToString();
                    hdnpan.Value = dt.Rows[91]["ColumnID"].ToString();
                    hdnpassportnumber.Value = dt.Rows[92]["ColumnID"].ToString();
                    hdneducationqualification.Value = dt.Rows[15]["ColumnID"].ToString();
                    hdnoccupation.Value = dt.Rows[12]["ColumnID"].ToString();
                    //Bank Details
                    hdnbankdetails.Value = dt.Rows[17]["ColumnID"].ToString();
                    hdnbank.Value = dt.Rows[18]["ColumnID"].ToString();
                    hdnbankaccountnumber.Value = dt.Rows[20]["ColumnID"].ToString();
                    hdnbankbranch.Value = dt.Rows[19]["ColumnID"].ToString();
                    hdnifsccode.Value = dt.Rows[21]["ColumnID"].ToString();
                    // Houselevel details
                    hdnpanchayat.Value = dt.Rows[35]["ColumnID"].ToString();
                    hdnhousetax.Value = dt.Rows[36]["ColumnID"].ToString();
                    hdnelectricity.Value = dt.Rows[50]["ColumnID"].ToString();
                    hdnhousecondition.Value = dt.Rows[38]["ColumnID"].ToString();
                    hdnpettykiranashop.Value = dt.Rows[93]["ColumnID"].ToString();
                    hdncattleshed.Value = dt.Rows[39]["ColumnID"].ToString();
                    hdntoilet.Value = dt.Rows[94]["ColumnID"].ToString();
                    hdnkitchen.Value = dt.Rows[95]["ColumnID"].ToString();
                    hdnotherassests.Value = dt.Rows[97]["ColumnID"].ToString();
                    hdntrees.Value = dt.Rows[96]["ColumnID"].ToString();
                    hdnannualincomeoffamily.Value = dt.Rows[40]["ColumnID"].ToString();
                    //  hdnotherassests.
                    // hdnresidonsamedoorno hdndate hdnresidancelocation
                    //Documents
                    hdnfileaadhaar.Value = dt.Rows[54]["ColumnID"].ToString();
                    hdnfilefrontration.Value = dt.Rows[64]["ColumnID"].ToString();
                    hdnfilebackration.Value = dt.Rows[69]["ColumnID"].ToString();
                    hdnfilehouse.Value = dt.Rows[45]["ColumnID"].ToString();
                    hdnfilepettykiranashop.Value = dt.Rows[46]["ColumnID"].ToString();
                    hdnfilecattleshed.Value = dt.Rows[47]["ColumnID"].ToString();
                    hdnfileelectricityconsumer.Value = dt.Rows[50]["ColumnID"].ToString();
                    hdnfiletoilets.Value = dt.Rows[43]["ColumnID"].ToString();
                    hdnfilekitchen.Value = dt.Rows[42]["ColumnID"].ToString();
                    hdnfiletrees.Value = dt.Rows[44]["ColumnID"].ToString();
                    hdnfileotheassets.Value = dt.Rows[48]["ColumnID"].ToString();
                    hdnfilehousetaxassessmentnumber1.Value = dt.Rows[49]["ColumnID"].ToString();
                    hdnfilepersonwithdisability.Value = dt.Rows[61]["ColumnID"].ToString();
                    hdnfilevoterid.Value = dt.Rows[57]["ColumnID"].ToString();
                    hdnfiledrivinglicence.Value = dt.Rows[58]["ColumnID"].ToString();
                    hdnfileschooltc.Value = dt.Rows[59]["ColumnID"].ToString();
                    hdnfilemarkslist.Value = dt.Rows[60]["ColumnID"].ToString();
                    hdnfilepancard.Value = dt.Rows[62]["ColumnID"].ToString();
                    hdnfilepassport.Value = dt.Rows[56]["ColumnID"].ToString();
                    hdnfileotherstudycertificate.Value = dt.Rows[67]["ColumnID"].ToString();
                    hdnfilemarriagecertificate.Value = dt.Rows[55]["ColumnID"].ToString();
                    hdnfilecastecerificate.Value = dt.Rows[63]["ColumnID"].ToString();
                    hdnfiledivorcecerificate.Value = dt.Rows[65]["ColumnID"].ToString();
                    hdnfilebankcerificate.Value = dt.Rows[66]["ColumnID"].ToString();
                    hdnfiledeathcerificate.Value = dt.Rows[68]["ColumnID"].ToString();
                    //1   MANDAL_NAME
                    //2   SACHIVALAYAM_NAME
                    //3   SACHIVALAYAM_CODE
                    //4   HABITATION_NAME
                    //5   HOUSEHOLD_ID
                    //6   NAME
                    //7   DATE_OF_BIRTH
                    //8   GENDER
                    //9   CASTEID
                    //10  SUB_CASTEID
                    //11  AADHAR
                    //12  RATION_CARD
                    //13  OCCUPATIONID
                    //14  IS_DISABLED_PERSON
                    //15  RELATIONID
                    //16  EDUCATION_QUALIFICATIONID
                    //17  PHONE_NUMBER
                    //18  IS_BANK_DETAILS_AVAILABLE
                    //19  NAME_OF_BANK
                    //20  NAME_OF_BANK_BRANCH
                    //21  BANK_ACCOUNT
                    //22  IFSC
                    //23  FATHER_NAME
                    //24  MOTHER_NAME
                    //25  MARRIED_STATUS
                    //26  IS_MARRIAGE_CERT_AVAILABLE
                    //27  FAMILY_REMARKS
                    //28  SKILLS_REQUIRED
                    //29  SKILLS_KNOWN
                    //30  TRIBAL_TYPE
                    //31  TRIBAL_OPTION
                    //32  PREFERTO_MANDAL
                    //33  PREFERTO_HABITATIONS
                    //34  PREFERTO_COLONY
                    //35  PANCHAYAT_REMARKS
                    //36  PANCHAYAT_DR_NO
                    //37  HOUSE_TAX_ASSESSMENT_NO
                    //38  ELECTRICITY_CONSUMER_NO
                    //39  HOUSE_CONDITION
                    //40  CATTLSEHED
                    //41  ANNUAL_INCOME_FAMILY
                    //42  CATTLE_LIST_ARRY
                    //43  KITCHEN_FILE
                    //44  TOILETS_FILE
                    //45  TREES_FILE
                    //46  HOUSE_FILE
                    //47  PETTY_KIRANA_FILE
                    //48  CATTLESHED_FILE
                    //49  ANYOTHER_ASSETS_FILE
                    //50  HOUSE_TAX_ASSESSMENT_NOFILE
                    //51  ELECTRICITY_CONSUMER_NOFILE
                    //52  HOUSE_TAX_ASSESSMENT_NOSTATUS2
                    //53  HOUSE_TAX_ASSESSMENT_NOSTATUS3
                    //54  HOUSE_TAX_ASSESSMENT_NOSTATUS4
                    //55  AADHAR_IMAGE
                    //56  MARRIAGE_CERTIFICATEIMG
                    //57  PASSPORT_FILE
                    //58  VOTERID_FILE
                    //59  DRIVINGLICENCE_FILE
                    //60  SCHOOL_TC_FILE
                    //61  SCHOOL_MARKLIST
                    //62  PERSON_DESIBLITY_FILE
                    //63  PANCARD_FILE
                    //64  CASTE_CERTIFICATE
                    //65  RATION_CARD_FILE
                    //66  DIVORCE_CERTIFICATE
                    //67  BANK_DETAILS_FILE
                    //68  OTHER_STUDY_CERTIFICATE_FILE
                    //69  DEATH_CERTIFICATE
                    //70  BACK_RATION_CARD_FILE
                    //71  CREATED_DATE
                    //72  CREATED_BY
                    //73  UPDATED_DATE
                    //74  UPDATED_BY
                    //75  ISACTIVE
                    //76  IS_PDF_PAF
                    //77  IS_PS_CONFIRM
                    //78  PS_CONFIRMED_DATE
                    //79  PS_USER_ID
                    //80  IS_MRO_CONFIRM
                    //81  MRO_CONFIRMED_DATE
                    //82  MRO_USERID
                    //83  IS_RRO_CONFIRM
                    //84  RRO_CONFIRMED_DATE
                    //85  RRO_USER_ID
                    //86  ROWID
                    //87  IS_VOTERCARD_AVAILABLE
                    //88  IS_DRIVING_LICENSE_AVAILABLE
                    //89  IS_SCHOOL_TC_AVAILABLE
                    //90  IS_ANYOTHER_STUDYCERTIFICATE_AVAILABLE
                    //91  IS_MARKS_LIST_AVAILABLE
                    //92  IS_PAN_AVAILABLE
                    //93  IS_PASSPORT_AVAILABLE
                    //94  IS_PRETTY_KIRANA_SHOP_AVAILABLE
                    //95  IS_TOILET_AVAILABLE
                    //96  IS_KITCHEN_AVAILABLE
                    //97  IS_TREES_AVAILABLE
                    //98  ANY_OTHER_ASSETS
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
        }
       
        [WebMethod]
        public static string GetsesDataUpdatedTrack(sesdetailsUpdateTrackparams inputparamJSON)
        {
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
                    dt_sesdetailsupdate = objbal.GetsesDataUpdatedTrack(RowId, sesdetails.ColumnID, Userid,HHSID);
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
      
       

      
      
       





    }
}