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
namespace APRR_PAPOLAVARAM.Views.SeS
{
    public partial class SesSurveyDetails : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindRelations();
                BindOccupations();
                BindEducationalQualifications();
                BindCastes();
                BindBanks();
                BindHouseconstructionType();
            }
        }

        private void BindOccupations()
        {
            sesDropdownBal obj = new sesDropdownBal();
            DataTable dt = obj.GetOccupations();
            ddloccupation.Items.Clear();
            if (dt.Rows.Count > 0)
            {
                ddloccupation.DataSource = dt;
                ddloccupation.DataTextField = "Occupation";//Occupationid	Occupation
                ddloccupation.DataValueField = "Occupationid";
                ddloccupation.DataBind();
            }

            ddloccupation.Items.Insert(0, new ListItem("select", "0"));
        }

        private void BindRelations()
        {
            sesDropdownBal obj = new sesDropdownBal();
            DataTable dt = obj.GetRelations();
            ddlreloffamilymemberwithheadoffamily.Items.Clear();
            if (dt.Rows.Count > 0)
            {
                ddlreloffamilymemberwithheadoffamily.DataSource = dt;
                ddlreloffamilymemberwithheadoffamily.DataTextField = "RelationDesc"; // RelationID	RelationDesc
                ddlreloffamilymemberwithheadoffamily.DataValueField = "RelationID";
                ddlreloffamilymemberwithheadoffamily.DataBind();
            }

            ddlreloffamilymemberwithheadoffamily.Items.Insert(0, new ListItem("select", "0"));

        }

        private void BindEducationalQualifications()
        {
            sesDropdownBal obj = new sesDropdownBal();
            DataTable dt = obj.GetEducationQualifications();
            ddleducationqualification.Items.Clear();
            if (dt.Rows.Count > 0)
            {
                ddleducationqualification.DataSource = dt;
                ddleducationqualification.DataTextField = "EducationQualification"; // EducationID	EducationQualification
                ddleducationqualification.DataValueField = "EducationID";
                ddleducationqualification.DataBind();
            }


            ddleducationqualification.Items.Insert(0, new ListItem("select", "0"));
        }

        private void BindCastes()
        {
            sesDropdownBal obj = new sesDropdownBal();
            DataTable dt = obj.GetCaste();
            ddlcaste.Items.Clear();
            if (dt.Rows.Count > 0)
            {
                ddlcaste.DataSource = dt;
                ddlcaste.DataTextField = "Caste"; // CastCatID	Caste
                ddlcaste.DataValueField = "CastCatID";
                ddlcaste.DataBind();
            }

            ddlcaste.Items.Insert(0, new ListItem("select", "0"));
        }

        private void BindBanks()
        {
            sesDropdownBal obj = new sesDropdownBal();
            DataTable dt = obj.GetBanks();
            ddlbank.Items.Clear();
            if (dt.Rows.Count > 0)
            {
                ddlbank.DataSource = dt;
                ddlbank.DataTextField = "NameOfTheBank";//BankID	NameOfTheBank
                ddlbank.DataValueField = "BankID";
                ddlbank.DataBind();
            }

            ddlbank.Items.Insert(0, new ListItem("select", "0"));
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
                    ddlsubcaste.DataValueField = "castcatid";
                    ddlsubcaste.DataBind();
                }

                ddlsubcaste.Items.Insert(0, new ListItem("select", "0"));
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
                else
                {

                    ddlhousecondition.DataSource = null;
                    ddlhousecondition.DataBind();
                }
                ddlhousecondition.Items.Insert(0, new ListItem("select", "0"));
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

        protected void btnsave_Click(object sender, EventArgs e)
        {
            try
            {
                sesDropdownBal obj = new sesDropdownBal();
                SesSurveyDetails_Params survey_params = new SesSurveyDetails_Params();
                survey_params.Name = txtnameoffamilymember.Text.Trim();
                survey_params.FATHER_NAME = txtfathernamewithsurname.Text.Trim();
                survey_params.MOTHER_NAME = txtmothernamewithsurname.Text.Trim();
                survey_params.RELATION = ddlreloffamilymemberwithheadoffamily.SelectedItem.Value.Trim();
                survey_params.GENDER = ddlgender.SelectedItem.Text.Trim();
                survey_params.AADHAR = txtaadhar.Text;
                survey_params.PHONE_NUMBER = txtphone.Text.Trim();
                survey_params.DATE_OF_BIRTH = txtdateofbirth.Text.Trim();
                survey_params.CASTE = ddlcaste.SelectedItem.Value;
                survey_params.SUB_CASTE = ddlsubcaste.SelectedItem.Value.Trim();
                survey_params.MARRIED_STATUS = ddlmarried.SelectedItem.Text.Trim();
                survey_params.IS_MARRIAGE_CERT_AVAILABLE = ddlmarriagecertificate.SelectedItem.Text.Trim();
                survey_params.Ration_Card = txtrationcardno.Text;
                survey_params.Is_Disabled_Person = ddlpersonwithdisability.SelectedItem.Text.Trim();
                survey_params.IS_BANK_DETAILS_AVAILABLE = ddlbankdetails.SelectedItem.Text.Trim();
                survey_params.NAME_OF_BANK = ddlbank.SelectedItem.Value.Trim();
                survey_params.NAME_OF_BANK_BRANCH = txtbankbranch.Text.Trim();
                survey_params.BANK_ACCOUNT = txtbankaccountnumber.Text.Trim();
                survey_params.IFSC = txtifsccode.Text.Trim();
                survey_params.Is_VoterCardAvailable = ddlvoterid.SelectedItem.Text;
                survey_params.Is_Driving_license_Available = ddldrivinglicence.SelectedItem.Text.Trim();
                survey_params.Is_School_TC_Available = ddlschooltc.SelectedItem.Text.Trim();
                survey_params.IsAnyOther_StudyCertificate_Available = ddlstudycertificate.SelectedItem.Text;
                survey_params.Is_Marks_list_Available = ddlmarkslist.SelectedItem.Text.Trim();
                survey_params.Is_Pan_Available = ddlpan.SelectedItem.Text.Trim();
                survey_params.Is_Passport_Available = ddlpassportnumber.SelectedItem.Text;
                survey_params.EDUCATION_QUALIFICATION = ddleducationqualification.SelectedItem.Value.Trim();
                survey_params.OCCUPATION = ddloccupation.SelectedItem.Value.Trim();
                survey_params.panchayat_dr_no = txtpanchayat.Text.Trim();
                survey_params.house_tax_assessment_no = txthousetax.Text.Trim();
                survey_params.electricity_consumer_no = txtelectricity.Text.Trim();
                survey_params.house_condition = ddlhousecondition.SelectedItem.Value.Trim();
                survey_params.Is_Pretty_Kirana_Shop_Available = ddlpettykiranashop.SelectedItem.Text.Trim();
                survey_params.cattleshed = ddlcattleshed.SelectedItem.Text.Trim();
                survey_params.Is_Toilet_Available = ddltoilet.SelectedItem.Text;
                survey_params.Is_Kitchen_Available = ddlkitchen.SelectedItem.Text.Trim();
                survey_params.Any_Other_Assets = ddlotherassests.SelectedItem.Text.Trim();
                survey_params.Is_Trees_Available = ddltrees.SelectedItem.Text.Trim();
                survey_params.annual_income_family = txtannualincomeoffamily.Text;
               // survey_params.createdBY = txtnameoffamilymember.Text;
               // survey_params.ISACTIVE = "Y";

                DataTable result = obj.SesSurveyDetails_Insert(survey_params);

                if (result.Rows.Count > 0)
               //if(result > 0)
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Saved!','Submitted Successfully','success');", true);

                }
                else
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Failed','Data Insertion Failed','Error');", true);
                    return;
                }


            }
            catch (Exception ex)
            {
               //  ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "alert( ex.Message.ToString() );", true);
            }

        }
    }
}