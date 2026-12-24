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

namespace APRR_PAPOLAVARAM.Views.SesV3
{
    public partial class RROView_V3 : System.Web.UI.Page

    {
        string PDFId = "";
        string PAFId = "";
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
                    string rowid = string.Empty;
                    if (Request.QueryString["?enc"] != "")
                    {
                        string encryptedqstring = Request.QueryString["?enc"].Replace(" ", "+");
                        string path = QStringEncDecrypt.Decrypt(encryptedqstring);


                        if (path.Contains("ROWID") && path.Contains("PDFID"))
                        {
                            //string ID = "";
                            // string pid = "";

                            string[] QueryStringparameters = path.Split(new char[] { '&' });
                            if (QueryStringparameters != null)
                            {
                                rowid = QueryStringparameters[0].Split('=')[1].ToString().Trim();

                                Session["RowID"] = rowid;
                                //   HHSId = QueryStringparameters[1].Split('=')[1].ToString().Trim();
                                PDFId = QueryStringparameters[1].Split('=')[1].ToString().Trim();
                                // hhId.Value = HHSId;
                                hpdfid.Value = PDFId;
                            }
                        }
                        else if (path.Contains("ROWID") && path.Contains("PAFID"))
                        {
                            string[] QueryStringparameters = path.Split(new char[] { '&' });
                            if (QueryStringparameters != null)
                            {
                                rowid = QueryStringparameters[0].Split('=')[1].ToString().Trim();

                                Session["RowID"] = rowid;
                                PAFId = QueryStringparameters[1].Split('=')[1].ToString().Trim();
                                hpafid.Value = PAFId;
                            }

                        }
                    }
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

                    BindFamilyDetails(rowid);
                }


            }

  // Bindtoken();


            //BindTrees(Session["RowID"].ToString());


        }

        //protected void btnback_Click(object sender, EventArgs e)
        //{
        //    string hhsId = lblhhsid.InnerText;
        //    // string hhMemberName = lblmembername.InnerText;
        //    string PdfId = hpdfid.Value;
        //    string PafId = hpafid.Value;
        //    if (PafId != "")
        //    {
        //        Response.Redirect("~/Views/SeSV3/RRO_Viewfamily_V3.aspx?" + QStringEncDecrypt.Encrypt("HHSID=" + hhsId + "&PAFID=" + PafId));
        //    }
        //    else
        //    {
        //        Response.Redirect("~/Views/SeSV3/RRO_Viewfamily_V3.aspx?" + QStringEncDecrypt.Encrypt("HHSID=" + hhsId + "&PDFID=" + PdfId));
        //    }

        //    //  Mro_List.aspx
        //    //Response.Redirect("~/Views/SeSV2/RRO_List.aspx");//HHSID  + "&PDFID=" + PdfId
        //    //Response.Redirect("~/Views/SesV2/HHSfamilyConformation.aspx?" + QStringEncDecrypt.Encrypt("HHSID=" + HHSID));
        //}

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

           private void BindFamilyDetails(string RowID)
        {
            string HHSID = string.Empty;
            sesDropdownBal obj = new sesDropdownBal();
            DataTable dt = obj.GetFamilyDetails(RowID);

            //try
            //{


            if (dt.Rows.Count > 0)
            {


                //foreach (DataRow drf in dt.Rows)
                //{
                //    if (drf["RELATION"].ToString() == "SELF")
                //    {
                //        lblheadname.InnerText = drf["Name"].ToString();
                //    }
                //}


                lblhhsid.InnerText = dt.Rows[0]["HOUSEHOLD_ID"].ToString();

                HHSID = dt.Rows[0]["HOUSEHOLD_ID"].ToString();
                Session["HHSID"] = HHSID;
                lblmembername.InnerText = dt.Rows[0]["Name"].ToString();
                // lblmemberrelationwithhead.InnerText = dt.Rows[0]["RELATIONID"].ToString();
                lblmemberrelationwithhead.InnerText = dt.Rows[0]["RELATIONDESC"].ToString();//RELATIONDESC
                txtnameoffamilymember.Text = dt.Rows[0]["Name"].ToString();
                txtfathernamewithsurname.Text = dt.Rows[0]["FATHER_NAME"].ToString();
                txtmothernamewithsurname.Text = dt.Rows[0]["MOTHER_NAME"].ToString(); // MRO_Remarks
                txtremarks.Text = dt.Rows[0]["MRO_Remarks"].ToString();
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
                if (!string.IsNullOrEmpty(dt.Rows[0]["SKILLS_KNOWN"].ToString()))
                {
                    ddlskillsknown.ClearSelection();
                    ddlskillsknown.Items.FindByValue(dt.Rows[0]["SKILLS_KNOWN"].ToString().Trim()).Selected = true;

                }



                if (!string.IsNullOrEmpty(dt.Rows[0]["TYPES_OF_DISABILITY"].ToString()))
                {
                    ddltypeofdisability.ClearSelection();
                    ddltypeofdisability.Items.FindByValue(dt.Rows[0]["TYPES_OF_DISABILITY"].ToString().Trim()).Selected = true;

                }

                if (!string.IsNullOrEmpty(dt.Rows[0]["TYPE_OF_BUSINESS"].ToString()))
                {
                    ddltypeofbusiness.ClearSelection();
                    ddltypeofbusiness.Items.FindByValue(dt.Rows[0]["TYPE_OF_BUSINESS"].ToString().Trim()).Selected = true;

                }

                if (!string.IsNullOrEmpty(dt.Rows[0]["IS_HAVING_TRADE_OR_BUSINESS"].ToString()))
                {
                    ddlishavingtradeorbusiness.ClearSelection();
                    ddlishavingtradeorbusiness.Items.FindByText(dt.Rows[0]["IS_HAVING_TRADE_OR_BUSINESS"].ToString().Trim()).Selected = true;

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
                        ddlresidonsamedoorno.ClearSelection();
                        isResiding = "Yes";
                        ddlresidonsamedoorno.Items.FindByText(isResiding.Trim()).Selected = true;
                        txtDate.Text = dt.Rows[0]["ResidingSince"].ToString();
                    }
                    else
                    {
                        ddlresidonsamedoorno.ClearSelection();
                        isResiding = "No";
                        ddlresidonsamedoorno.Items.FindByText(isResiding.Trim()).Selected = true;
                        txtDate.Text = "";
                    }
                    // OtherResidingAddress txtresidancelocation
                    if (dt.Rows[0]["IS_Residing_inthesameDoornumber"].ToString() == "No")
                    {
                        ddlresidonsamedoorno.ClearSelection();
                        isResiding = "No";
                        ddlresidonsamedoorno.Items.FindByText(isResiding.Trim()).Selected = true;
                        txtresidancelocation.Text = dt.Rows[0]["OtherResidingAddress"].ToString();
                    }
                    else
                    {
                        ddlresidonsamedoorno.ClearSelection();
                        isResiding = "Yes";
                        ddlresidonsamedoorno.Items.FindByText(isResiding.Trim()).Selected = true;
                        txtresidancelocation.Text = "";
                    }

                }



            }

            //}
            //catch (Exception ex)
            //{


            //    ex.Message.ToString();
            //}

        }

        protected void ddlcaste_SelectedIndexChanged(object sender, EventArgs e)
        {
            Bindsubcasts(ddlcaste.SelectedItem.Value);
        }


        protected void ddlreloffamilymemberwithheadoffamily_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindFamilyDetails(ddlreloffamilymemberwithheadoffamily.SelectedItem.Value);
        }
        //    private void BindTrees(string Rowid)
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



        [WebMethod]
        public static string Updatesesdetails(sessurveydetailsparams inputparamJSON)
        {
            string jsonResult = "";

            try
            {
                string Userid = string.Empty;
                string RowId = HttpContext.Current.Session["RowID"].ToString();
                string hhsid = HttpContext.Current.Session["HHSID"].ToString();

                UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];




                JavaScriptSerializer js = new JavaScriptSerializer();
                string json = js.Serialize(inputparamJSON);
                sessurveydetailsparams sesdetails = new System.Web.Script.Serialization.JavaScriptSerializer().Deserialize<sessurveydetailsparams>(json);

                sesDropdownBal objbal = new sesDropdownBal();


                DataTable dt_sesdetailsupdate = new DataTable();
                if (portalUser != null)
                {
                    Userid = portalUser.UserID.ToString().Trim();
                    dt_sesdetailsupdate = objbal.updateSESdetails(RowId, sesdetails.ColumnID, sesdetails.Value, Userid, hhsid);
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


        //[WebMethod]
        //public static string Updatesesdocuments(string ColID, FileUpload fileaadhaar)
        //{
        //    string jsonResult = "";

        //    try
        //    {
        //        string accesspath = savefile(RowId, ColID, fileaadhaar);
        //        string Userid = string.Empty;
        //        //string RowId = 


        //        UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];




        //        //JavaScriptSerializer js = new JavaScriptSerializer();
        //        //string json = js.Serialize(inputparamJSON);
        //        //sessurveydetailsdocumentsparams sesdocumentdetails = new System.Web.Script.Serialization.JavaScriptSerializer().Deserialize<sessurveydetailsdocumentsparams>(json);

        //        sesDropdownBal objbal = new sesDropdownBal();





        //        DataTable dt_sesdetailsupdate = new DataTable();
        //        if (portalUser != null)
        //        {
        //            Userid = portalUser.UserID.ToString().Trim();

        //            dt_sesdetailsupdate = objbal.updateSESdetails(RowId, ColID, accesspath, Userid);
        //            if (dt_sesdetailsupdate.Rows.Count > 0)
        //            {

        //                string msg = dt_sesdetailsupdate.Rows[0]["Msg"].ToString().Trim();

        //                jsonResult = JsonConvert.SerializeObject(msg);
        //                jsonResult.Replace(@"\", string.Empty);

        //            }
        //        }
        //        else
        //        {

        //        }


        //    }
        //    catch (Exception ex)
        //    {
        //        jsonResult = JsonConvert.SerializeObject(ex.Message.ToString());
        //        jsonResult.Replace(@"\", string.Empty);
        //    }
        //    return jsonResult;
        //}


        [WebMethod]
        public static string GetsesDataUpdatedTrack(sesdetailsUpdateTrackparams inputparamJSON)
        {
            string jsonResult = "";
            string rowid = HttpContext.Current.Session["RowID"].ToString();
            string hhsid = HttpContext.Current.Session["HHSID"].ToString();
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

        protected void btnback_Click(object sender, EventArgs e)
        {
            string hhsId = lblhhsid.InnerText;
            // string hhMemberName = lblmembername.InnerText;
            string PdfId = hpdfid.Value;
            string PafId = hpafid.Value;
            if (PafId != "")
            {
                Response.Redirect("~/Views/SeSV3/RRO_Viewfamily_V3.aspx?" + QStringEncDecrypt.Encrypt("HHSID=" + hhsId + "&PAFID=" + PafId));
            }
            else
            {
                Response.Redirect("~/Views/SeSV3/RRO_Viewfamily_V3.aspx?" + QStringEncDecrypt.Encrypt("HHSID=" + hhsId + "&PDFID=" + PdfId));
            }

            //  Mro_List.aspx
            //Response.Redirect("~/Views/SeSV2/RRO_List.aspx");//HHSID  + "&PDFID=" + PdfId
            //Response.Redirect("~/Views/SesV2/HHSfamilyConformation.aspx?" + QStringEncDecrypt.Encrypt("HHSID=" + HHSID));

        }
    }
}

