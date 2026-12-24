using APRR_PAPOLAVARAM.Utillities;
using BAL;
using DAL;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace APRR_PAPOLAVARAM.Views.SesV3
{
    public partial class BrownDataForRandRModule : System.Web.UI.Page
    {

        string MandalId = string.Empty;
        string DistrictId = string.Empty;
        sesDropdownBal obj = new sesDropdownBal();
        protected void Page_Load(object sender, EventArgs e)
        {

            if (!IsPostBack)
            {

                if (Session["ShowSuccess"] != null)
                {
                    string msg = Session["ShowSuccess"].ToString();
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Message", $"Message('Success','{msg}','success');", true);
                    Session["ShowSuccess"] = null;
                }

                Page.MaintainScrollPositionOnPostBack = true;
                if (Session["LoginUserName"] == null)
                {
                    Response.Redirect("/APRRPACK/Views/Login.aspx");
                }
                if (Request.QueryString["?enc"] != "")
                {
                    UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];

                    string encryptedqstring = Request.QueryString["?enc"].Replace(" ", "+");
                    string path = QStringEncDecrypt.Decrypt(encryptedqstring);
                    hdnuserid.Value = portalUser.UserID;

                    if (path.Contains("HHSNAME") && path.Contains("distname") && path.Contains("mandal") && path.Contains("aadharno") && path.Contains("rowid"))
                    {

                        string[] QueryStringparameters = path.Split(new char[] { '&' });
                        if (QueryStringparameters != null)
                        {
                            txtHabitation.Text = QueryStringparameters[0].Split('=')[1].ToString().Trim();
                            hdnhabitation.Value = QueryStringparameters[0].Split('=')[1].ToString().Trim();

                            DistrictId = QueryStringparameters[1].Split('=')[1].ToString().Trim();
                            MandalId = QueryStringparameters[2].Split('=')[1].ToString().Trim();

                            hdnaadhano.Value = QueryStringparameters[3].Split('=')[1].ToString().Trim();
                            hdnrowid.Value = QueryStringparameters[4].Split('=')[1].ToString().Trim();

                            BindDistrcts();
                            ddlDistict.Items.FindByText(DistrictId).Selected = true;
                            Bindmandals();
                            ddlMandal.Items.FindByText(MandalId).Selected = true;
                            BindCastes();
                            BindRelations();
                            BindOccupations();
                            BindBanks();
                            CalculateBenefits(null, null);

                            divDateofdeath.Visible = false;
                            divCattleshedexisting.Visible = false;
                            divdateofMarriage.Visible = false;

                            divColonyname.Visible = false;
                            divplotnbr.Visible = false;
                            divamountreceive.Visible = false;

                            divothersRationcard.Visible = false;

                            divlandforland.Visible = false;
                            divLandExtend.Visible = false;
                            bindSaveDetails();


                           // divddlAmountSCSTScheduled.Visible = false;
                           // divddlInAndOut.Visible = false;

                            divOnlyForSCST.Visible = false;

                        }

                    }
                    else
                    {
                        string[] QueryStringparameters = path.Split(new char[] { '&' });
                        if (QueryStringparameters != null)
                        {
                            txtHabitation.Text = QueryStringparameters[0].Split('=')[1].ToString().Trim();
                            hdnhabitation.Value = QueryStringparameters[0].Split('=')[1].ToString().Trim();
                            DistrictId = QueryStringparameters[1].Split('=')[1].ToString().Trim();
                            MandalId = QueryStringparameters[2].Split('=')[1].ToString().Trim();


                            BindDistrcts();
                            ddlDistict.Items.FindByText(DistrictId).Selected = true;
                            Bindmandals();
                            ddlMandal.Items.FindByText(MandalId).Selected = true;
                            BindCastes();
                            BindRelations();
                            BindOccupations();
                            BindBanks();
                            CalculateBenefits(null, null);

                            divDateofdeath.Visible = false;
                            divCattleshedexisting.Visible = false;
                            divdateofMarriage.Visible = false;

                            divColonyname.Visible = false;
                            divplotnbr.Visible = false;
                            divamountreceive.Visible = false;

                            divothersRationcard.Visible = false;

                            divlandforland.Visible = false;
                            divLandExtend.Visible = false;
                            hdnaadhano.Value = "";
                            hdnrowid.Value = "";

                           // divddlAmountSCSTScheduled.Visible = false;
                          // divddlInAndOut.Visible = false;

                            divOnlyForSCST.Visible = false;
                        }

                    }
                }


            }
        }

        protected void ddlLandforLand_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlLandforLand.SelectedValue == "Yes")
            {
                divlandforland.Visible = true;
                divLandExtend.Visible = true;
            }
            else
            {
                divlandforland.Visible = false;
                divLandExtend.Visible = false;
            }
        }

        protected void ddlMarried_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (ddlMarried.SelectedValue == "Married")
            {
                divdateofMarriage.Visible = true;
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Married", $"MarriageDate();", true);
               // divmarriagecertificate.Visible = true;

            }
            else
            {
                divdateofMarriage.Visible = false;
               // divmarriagecertificate.Visible = false;
            }
        }

        private void BindCastes()
        {
            sesDropdownBal obj = new sesDropdownBal();
            DataTable dt = obj.GetCaste();
            ddlCaste.Items.Clear();
            if (dt.Rows.Count > 0)
            {
                ddlCaste.DataSource = dt;
                ddlCaste.DataTextField = "Caste";
                ddlCaste.DataValueField = "CastCatID";
                ddlCaste.DataBind();
            }

            ddlCaste.Items.Insert(0, new ListItem("select", "0"));
        }

        protected void ddlCattleOwned_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlCattleOwned.SelectedValue == "Yes")
            {
                divCattleshedexisting.Visible = true;
              //  divcattleshed.Visible = true;
            }
            else
            {
                divCattleshedexisting.Visible = false;
              //  divcattleshed.Visible = false;
            }
        }

        protected void ddlcaste_SelectedIndexChanged(object sender, EventArgs e)
        {
            Bindsubcasts(ddlCaste.SelectedItem.Value);

            //if (caste == "7")
            //{
            //    divcastecertificate.Visible = false;
            //}
            var caste = ddlCaste.SelectedValue;
             if (caste == "9" || caste == "10")
            {
                divddlAmountSCSTScheduled.Visible = true;
                divddlInAndOut.Visible = true;
               // divcastecertificate.Visible = true;
            }
            else
            {
                divddlAmountSCSTScheduled.Visible = false;
                divddlInAndOut.Visible = false;
              //  divcastecertificate.Visible = true;
            }
        }


        private void Bindsubcasts(string CastID)
        {
            sesDropdownBal obj = new sesDropdownBal();
            DataTable dt = obj.GetSubcastes(CastID);
            ddlSubCaste.Items.Clear();
            try
            {
                if (dt.Rows.Count > 0)
                {
                    ddlSubCaste.DataSource = dt;
                    ddlSubCaste.DataTextField = "subcaste";
                    ddlSubCaste.DataValueField = "casteid";
                    ddlSubCaste.DataBind();
                }

                ddlSubCaste.Items.Insert(0, new ListItem("select", "0"));
            }
            catch (Exception ex)
            {

                ex.Message.ToString();
            }

        }

        protected void ddldistricts_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataTable dtMandals = new DataTable();
            try
            {

                dtMandals = obj.Get_MandalMaster(ddlDistict.SelectedValue.ToString());
                if (dtMandals.Rows.Count > 0)
                {
                    ddlMandal.DataSource = dtMandals;
                    ddlMandal.DataTextField = "MandalName";
                    ddlMandal.DataValueField = "MandalID";
                    ddlMandal.DataBind();
                }
                ddlMandal.Items.Insert(0, new ListItem("---Select---", ""));

            }
            catch (Exception ex)
            {
                throw ex;


            }
        }

        public void BindDistrcts()
        {
            DataTable dt = new DataTable();
            try
            {
                dt = obj.Get_DistrictMaster();
                if (dt.Rows.Count > 0)
                {
                    ddlDistict.DataSource = dt;
                    ddlDistict.DataTextField = "DistName";
                    ddlDistict.DataValueField = "DistID";
                    ddlDistict.DataBind();

                }
                ddlDistict.Items.Insert(0, new ListItem("---Select---", ""));

            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
        public void Bindmandals()
        {
            sesDropdownBal sesDropdownBal = new sesDropdownBal();
            DataTable dtMandals = new DataTable();
            try
            {
                ddlMandal.Items.Clear();
                //ddlVillage.Items.Clear();

                dtMandals = sesDropdownBal.Get_MandalMaster(ddlDistict.SelectedValue.ToString());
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

        private void BindOccupations()
        {
            sesDropdownBal obj = new sesDropdownBal();
            DataTable dt = obj.GetOccupations();

            ddlOccupation.Items.Clear();
            try
            {
                if (dt.Rows.Count > 0)
                {
                    ddlOccupation.DataSource = dt;
                    ddlOccupation.DataTextField = "Occupation";
                    ddlOccupation.DataValueField = "Occupationid";
                    ddlOccupation.DataBind();
                }

                ddlOccupation.Items.Insert(0, new ListItem("select", "0"));
            }
            catch (Exception ex)
            {

                ex.Message.ToString();
            }

        }

        protected void ddlLiveDead_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlLiveDead.SelectedValue == "Dead")
            {
                divDateofdeath.Visible = true;
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "deadscript", $"Dateofdead();", true);
               // divdeathcertificate.Visible = true;

            }
            else
            {
                divDateofdeath.Visible = false;
              //  divdeathcertificate.Visible = false;
            }
        }

        private void BindBanks()
        {
            sesDropdownBal obj = new sesDropdownBal();
            DataTable dt = obj.GetBanks();
            ddlNameoftheBank.Items.Clear();
            try
            {
                if (dt.Rows.Count > 0)
                {
                    ddlNameoftheBank.DataSource = dt;
                    ddlNameoftheBank.DataTextField = "NameOfTheBank";
                    ddlNameoftheBank.DataValueField = "BankID";
                    ddlNameoftheBank.DataBind();
                }

                ddlNameoftheBank.Items.Insert(0, new ListItem("select", "0"));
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
            ddlRelation.Items.Clear();
            if (dt.Rows.Count > 0)
            {
                ddlRelation.DataSource = dt;
                ddlRelation.DataTextField = "RelationDesc";
                ddlRelation.DataValueField = "RelationID";
                ddlRelation.DataBind();
            }

            ddlRelation.Items.Insert(0, new ListItem("select", "0"));

        }

        protected void ddlRationcard_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlRationcard.SelectedValue == "Yes")
            {
                divothersRationcard.Visible = true;
            }
            else
            {
                divothersRationcard.Visible = false;
            }
        }
        protected void ddlProvisionFor_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedValue = ddlProvisionFor.SelectedValue;

            if (selectedValue == "2")
            {
                divColonyname.Visible = true;
                divplotnbr.Visible = true;
                divamountreceive.Visible = false;
            }
            else if (selectedValue == "3")
            {
                divColonyname.Visible = true;
                divplotnbr.Visible = true;
                divamountreceive.Visible = true;
            }
            else if (selectedValue == "1")
            {
                divColonyname.Visible = false;
                divplotnbr.Visible = false;
                divamountreceive.Visible = true;
            }
            else
            {
                divColonyname.Visible = false;
                divplotnbr.Visible = false;
                divamountreceive.Visible = false;
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {

            BeneficiaryDetails details = new BeneficiaryDetails()
            {

                Did = ddlDistict.SelectedValue.ToString(),
                Mid = ddlMandal.SelectedValue.ToString(),
                HabitationName = txtHabitation.Text.Trim(),
                CreatedBy = hdnuserid.Value,
                PDFNo = txtpdfno.Text.Trim(),
                SESNo = txtsesno.Text.Trim(),
                BeneficiaryName = txtBenificiaryName.Text.Trim(),
                FatherName = string.IsNullOrWhiteSpace(txtFatherName.Text) ? null : txtFatherName.Text.Trim(),
                HusbandName = string.IsNullOrWhiteSpace(txtHusbendName.Text) ? null : txtHusbendName.Text.Trim(),

                WifeName = string.IsNullOrWhiteSpace(txtWifeName.Text) ? null : txtWifeName.Text.Trim(),
                Gender = ddlGender.SelectedValue.ToString(),
                LiveDead = ddlLiveDead.SelectedValue.ToString(),
                Relation = ddlRelation.SelectedValue.ToString(),

                PeriodOfResidence = string.IsNullOrWhiteSpace(txtPeriodofResidance.Text) ? null : txtPeriodofResidance.Text.Trim(),
                AgeAsPerSES = string.IsNullOrWhiteSpace(txtAgeasperSES.Text) ? null : txtAgeasperSES.Text.Trim(),
                SchoolRecords = string.IsNullOrWhiteSpace(txtSchoolRecords.Text) ? null : txtSchoolRecords.Text.Trim(),

                AgeAsPerPN = string.IsNullOrWhiteSpace(txtAgeasPerPN.Text) ? null : txtAgeasPerPN.Text.Trim(),
                Married = ddlMarried.SelectedValue.ToString(),

                Caste = ddlCaste.SelectedValue.ToString(),
                SubCaste = ddlSubCaste.SelectedValue.ToString(),
                PresentResidence = string.IsNullOrWhiteSpace(txtPresentResidence.Text) ? null : txtPresentResidence.Text.Trim(),

                TatchedHouse = ddlTatchedHouse.SelectedValue.ToString(),
                DoorNo = string.IsNullOrWhiteSpace(txtDoorNo.Text) ? null : txtDoorNo.Text.Trim(),
                KiranaShop = ddlKiranaShop.SelectedValue.ToString(),
                CattleOwned = ddlCattleOwned.SelectedValue.ToString(),
                CattleshedExisting = string.IsNullOrWhiteSpace(txtCattleshedexisting.Text) ? null : txtCattleshedexisting.Text.Trim(),

                AnnualIncomeFamily = decimal.TryParse(txtAnnualIncomeFamily.Text.Trim(), out var income)
    ? (decimal?)income
    : null,


                MMFarmerCategory = ddlMMfarmer.SelectedValue.ToString(),
                MemberInRegisteredCoop = ddlMemberinRegistered.SelectedValue,
                BPLAPL = ddlBPLAPL.SelectedValue,

                RationCardNo = string.IsNullOrWhiteSpace(txtRationCardNo.Text) ? null : txtRationCardNo.Text.Trim(),
                RationCardOrNot = ddlRationCardOrNot.SelectedValue.ToString(),
                Rationcard = ddlRationcard.SelectedValue.ToString(),

                AadharNo = txtAadharNo.Text.Trim(),
                VoterIdNo = string.IsNullOrWhiteSpace(txtVoterId.Text) ? null : txtVoterId.Text.Trim(),
                VoterListDetails = string.IsNullOrWhiteSpace(txtVoterListname.Text) ? null : txtVoterListname.Text.Trim(),
                Occupation = ddlOccupation.SelectedValue.ToString(),
                PhysicallyHandicapped = ddlPhysicallyHandicapped.SelectedValue.ToString(),
                IsWidow = ddlWidow.SelectedValue.ToString(),
                IsDivorced = ddlDivorced.SelectedValue.ToString(),

                NameOfTheBank = ddlNameoftheBank.SelectedValue.ToString(),
                BranchName = string.IsNullOrWhiteSpace(txtBranchName.Text) ? null : txtBranchName.Text.Trim(),
                IFSCCode = string.IsNullOrWhiteSpace(txtIFSCCode.Text) ? null : txtIFSCCode.Text.Trim(),
                AccountNo = string.IsNullOrWhiteSpace(txtAccountNo.Text) ? null : txtAccountNo.Text.Trim(),
                IsAccountInOperation = ddlBankAccount.SelectedValue.ToString(),
                BankRemarks = string.IsNullOrWhiteSpace(txtBankRemarks.Text) ? null : txtBankRemarks.Text.Trim(),

                HousingUnitProvision = ddlProvision.SelectedValue.ToString(),
                LandForLand = ddlLandforLand.SelectedValue.ToString(),

                DevelopedLandOffer = ddlDevelopped.SelectedValue.ToString(),
                AnnuityOrEmployment = ddlAnnuity.SelectedValue.ToString(),
                SubsistenceDropDown = ddlSubsistance.SelectedValue.ToString(),

                TransportationCost = ddlTransportation.SelectedValue.ToString(),

                CattleShedPettyShopCost = ddlCattleShed.SelectedValue.ToString(),
                OneTimeGrant = ddlOnetimegrant.SelectedValue.ToString(),
                FishingRights = ddlFishingRights.SelectedValue.ToString(),
                OneTimeResettlementAmount = ddlResettlement.SelectedValue.ToString(),

                Stamp = ddlStamp.SelectedValue.ToString(),
                OnlyForSCST = string.IsNullOrWhiteSpace(txtOnlyForSCST.Text) ? null : txtOnlyForSCST.Text.Trim(),

                Benefits = hdnTotalBenifits.Value,
                ProvisionFor = ddlProvisionFor.SelectedValue.ToString(),
                Eligible = ddlEligible.SelectedValue.ToString(),
                Remarks = string.IsNullOrWhiteSpace(txtRemarks.Text) ? null : txtRemarks.Text.Trim(),


            };

            if (!string.IsNullOrWhiteSpace(txtDOB.Text))
            {
                if (DateTime.TryParse(txtDOB.Text, out DateTime parseDOB))
                {
                    details.DOB = parseDOB;
                }
            }
            else
            {
                details.DOB = null;
            }


            if (ddlCaste.SelectedValue == "9" || ddlCaste.SelectedValue == "10")
            {
                details.InAndOut = ddlInAndOut.SelectedValue.ToString();

                details.AmountSCSTScheduled = ddlAmountSCSTScheduled.SelectedValue.ToString();
            }
            else
            {
                details.InAndOut = null;
                details.AmountSCSTScheduled = null;
            }

            if (ddlLiveDead.SelectedValue == "Dead")
            {
                if (!string.IsNullOrEmpty(txtDateofdeath.Text))
                {
                    details.DateOfDeath = Convert.ToDateTime(txtDateofdeath.Text);
                }
                else
                {
                    details.DateOfDeath = null;
                }
            }
            else
            {
                details.DateOfDeath = null;
            }

            if (ddlRationcard.SelectedValue == "Yes")
            {
                details.OthersRationcard = txtothersRationcard.Text.Trim();
            }
            else
            {
                details.OthersRationcard = null;
            }

            if (ddlMarried.SelectedValue == "Married")
            {
                if (!string.IsNullOrEmpty(txtdateofMarriage.Text))
                {
                    details.DateOfMarriage = Convert.ToDateTime(txtdateofMarriage.Text);
                }
                else
                {
                    details.DateOfMarriage = null;
                }
            }
            else
            {
                details.DateOfMarriage = null;
            }

            if (ddlLandforLand.SelectedValue == "Yes")
            {
                details.LandSurveyNo = txtLandSurveyNo.Text.Trim();
                details.LandExtent = txtLandExtent.Text.Trim();
            }
            else
            {
                details.LandSurveyNo = null;
                details.LandExtent = null;
            }

            if (ddlProvisionFor.SelectedValue == "2")
            {
                details.amountreceive = null;
                details.Plotnbr = txtPlotnbr.Text.Trim();
                details.Colonyname = txtColonyname.Text.Trim();
            }
            else if (ddlProvisionFor.SelectedValue == "3")
            {
                details.amountreceive = decimal.TryParse(txtamountreceive.Text.Trim(), out var amt) ? (decimal?)amt : null;

                details.Plotnbr = txtPlotnbr.Text.Trim();
                details.Colonyname = txtColonyname.Text.Trim();
            }
            else if (ddlProvisionFor.SelectedValue == "1")
            {
                details.amountreceive = decimal.TryParse(txtamountreceive.Text.Trim(), out var amt) ? (decimal?)amt : null;
                details.Plotnbr = null;
                details.Colonyname = null;
            }
            else
            {
                details.amountreceive = null;
                details.Plotnbr = null;
                details.Colonyname = null;
            }

            //if (fileaadhaar.HasFile)
            //{
            //    details.fileaadhaar = SaveFile("AADHAR_IMAGE", txtHabitation.Text, fileaadhaar);
            //}
            //else if (!String.IsNullOrEmpty(hlaadhaar.NavigateUrl))
            //{
            //    details.fileaadhaar = hlaadhaar.NavigateUrl;
            //}
            //else
            //{
            //    details.fileaadhaar = "";
            //}

            //if (filefrontration.HasFile)
            //{
            //    details.filefrontration = SaveFile("FRONT_RATION_CARD_FILE", txtHabitation.Text, filefrontration);
            //}
            //else if (!String.IsNullOrEmpty(hlfrontrationcardfile.NavigateUrl))
            //{
            //    details.filefrontration = hlfrontrationcardfile.NavigateUrl;
            //}
            //else
            //{
            //    details.filefrontration = "";
            //}
            //if (filebackration.HasFile)
            //{
            //    details.filebackration = SaveFile("BACK_RATION_CARD_FILE", txtHabitation.Text, filebackration);
            //}
            //else if (!String.IsNullOrEmpty(hlbackrationcardfile.NavigateUrl))
            //{
            //    details.filebackration = hlbackrationcardfile.NavigateUrl;
            //}
            //else
            //{
            //    details.filebackration = "";
            //}
            ////
            //if (filehouse.HasFile)
            //{
            //    details.filehouse = SaveFile("HOUSE_FILE", txtHabitation.Text, filehouse);
            //}
            //else if (!String.IsNullOrEmpty(hlhousefile.NavigateUrl))
            //{
            //    details.filehouse = hlhousefile.NavigateUrl;
            //}
            //else
            //{
            //    details.filehouse = "";
            //}
            //if (filepettykiranashop.HasFile)
            //{
            //    details.filepettykiranashop = SaveFile("PETTY_KIRANA_FILE", txtHabitation.Text, filepettykiranashop);
            //}
            //else if (!String.IsNullOrEmpty(hlpettykiranashop.NavigateUrl))
            //{
            //    details.filepettykiranashop = hlpettykiranashop.NavigateUrl;
            //}
            //else
            //{
            //    details.filepettykiranashop = "";
            //}
            //if (filecattleshed.HasFile)
            //{
            //    details.filecattleshed = SaveFile("CATTLESHED_FILE", txtHabitation.Text, filecattleshed);
            //}
            //else if (!String.IsNullOrEmpty(hlcattleshedfile.NavigateUrl))
            //{
            //    details.filecattleshed = hlcattleshedfile.NavigateUrl;
            //}
            //else
            //{
            //    details.filecattleshed = "";
            //}
            ////
            //if (fileelectricityconsumer.HasFile)
            //{
            //    details.fileelectricityconsumer = SaveFile("ELECTRICITY_CONSUMER_NOFILE", txtHabitation.Text, fileelectricityconsumer);
            //}
            //else if (!String.IsNullOrEmpty(hlelectricityfile.NavigateUrl))
            //{
            //    details.fileelectricityconsumer = hlelectricityfile.NavigateUrl;
            //}
            //else
            //{
            //    details.fileelectricityconsumer = "";
            //}
            //if (filetoilets.HasFile)
            //{
            //    details.filetoilets = SaveFile("TOILETS_FILE", txtHabitation.Text, filetoilets);
            //}
            //else if (!String.IsNullOrEmpty(hltoiletfile.NavigateUrl))
            //{
            //    details.filetoilets = hltoiletfile.NavigateUrl;
            //}
            //else
            //{
            //    details.filetoilets = "";
            //}
            //if (filekitchen.HasFile)
            //{
            //    details.filekitchen = SaveFile("KITCHEN_FILE", txtHabitation.Text, filekitchen);
            //}
            //else if (!String.IsNullOrEmpty(hlkitchenfile.NavigateUrl))
            //{
            //    details.filekitchen = hlkitchenfile.NavigateUrl;
            //}
            //else
            //{
            //    details.filekitchen = "";
            //}
            ////
            //if (fileotheassets.HasFile)
            //{
            //    details.fileotheassets = SaveFile("ANYOTHER_ASSETS_FILE", txtHabitation.Text, fileotheassets);
            //}
            //else if (!String.IsNullOrEmpty(hlotherassetsfile.NavigateUrl))
            //{
            //    details.fileotheassets = hlotherassetsfile.NavigateUrl;
            //}
            //else
            //{
            //    details.fileotheassets = "";
            //}
            //if (filehousetaxassessmentnumber1.HasFile)
            //{
            //    details.filehousetaxassessmentnumber1 = SaveFile("HOUSE_TAX_ASSESSMENT_NOFILE", txtHabitation.Text, filehousetaxassessmentnumber1);
            //}
            //else if (!String.IsNullOrEmpty(hlhousetaxassessmentnumber1file.NavigateUrl))
            //{
            //    details.filehousetaxassessmentnumber1 = hlhousetaxassessmentnumber1file.NavigateUrl;
            //}
            //else
            //{
            //    details.filehousetaxassessmentnumber1 = "";
            //}
            //if (filepersonwithdisability.HasFile)
            //{
            //    details.filepersonwithdisability = SaveFile("PERSON_DESIBLITY_FILE", txtHabitation.Text, filepersonwithdisability);
            //}
            //else if (!String.IsNullOrEmpty(hlpersonwithdisabilityfile.NavigateUrl))
            //{
            //    details.filepersonwithdisability = hlpersonwithdisabilityfile.NavigateUrl;
            //}
            //else
            //{
            //    details.filepersonwithdisability = "";
            //}
            ////
            //if (filevoterid.HasFile)
            //{
            //    details.filevoterid = SaveFile("VOTERID_FILE", txtHabitation.Text, filevoterid);
            //}
            //else if (!String.IsNullOrEmpty(hlvoteridfile.NavigateUrl))
            //{
            //    details.filevoterid = hlvoteridfile.NavigateUrl;
            //}
            //else
            //{
            //    details.filevoterid = "";
            //}
            //if (filedrivinglicence.HasFile)
            //{
            //    details.filedrivinglicence = SaveFile("DRIVINGLICENCE_FILE", txtHabitation.Text, filedrivinglicence);
            //}
            //else if (!String.IsNullOrEmpty(hldrivinglicencefile.NavigateUrl))
            //{
            //    details.filedrivinglicence = hldrivinglicencefile.NavigateUrl;
            //}
            //else
            //{
            //    details.filedrivinglicence = "";
            //}
            //if (fileschooltc.HasFile)
            //{
            //    details.fileschooltc = SaveFile("SCHOOL_TC_FILE", txtHabitation.Text, fileschooltc);
            //}
            //else if (!String.IsNullOrEmpty(hlschooltcfile.NavigateUrl))
            //{
            //    details.fileschooltc = hlschooltcfile.NavigateUrl;
            //}
            //else
            //{
            //    details.fileschooltc = "";
            //}
            ////
            //if (filemarkslist.HasFile)
            //{
            //    details.filemarkslist = SaveFile("MARKS_LIST_FILE", txtHabitation.Text, filemarkslist);
            //}
            //else if (!String.IsNullOrEmpty(hlmarkslistfile.NavigateUrl))
            //{
            //    details.filemarkslist = hlmarkslistfile.NavigateUrl;
            //}
            //else
            //{
            //    details.filemarkslist = "";
            //}
            //if (filepancard.HasFile)
            //{
            //    details.filepancard = SaveFile("PANCARD_FILE", txtHabitation.Text, filepancard);
            //}
            //else if (!String.IsNullOrEmpty(hlpancardfile.NavigateUrl))
            //{
            //    details.filepancard = hlpancardfile.NavigateUrl;
            //}
            //else
            //{
            //    details.filepancard = "";
            //}
            //if (filepassport.HasFile)
            //{
            //    details.filepassport = SaveFile("PASSPORT_FILE", txtHabitation.Text, filepassport);
            //}
            //else if (!String.IsNullOrEmpty(hlpassportfile.NavigateUrl))
            //{
            //    details.filepassport = hlpassportfile.NavigateUrl;
            //}
            //else
            //{
            //    details.filepassport = "";
            //}
            ////
            //if (fileotherstudycertificate.HasFile)
            //{
            //    details.fileotherstudycertificate = SaveFile("OTHER_STUDY_CERTIFICATE_FILE", txtHabitation.Text, fileotherstudycertificate);
            //}
            //else if (!String.IsNullOrEmpty(hlotherstudycertificatefile.NavigateUrl))
            //{
            //    details.fileotherstudycertificate = hlotherstudycertificatefile.NavigateUrl;
            //}
            //else
            //{
            //    details.fileotherstudycertificate = "";
            //}
            //if (filemarriagecertificate.HasFile)
            //{
            //    details.filemarriagecertificate = SaveFile("MARRIAGE_CERTIFICATEIMG", txtHabitation.Text, filemarriagecertificate);
            //}
            //else if (!String.IsNullOrEmpty(hlmarriagecertificatefile.NavigateUrl))
            //{
            //    details.filemarriagecertificate = hlmarriagecertificatefile.NavigateUrl;
            //}
            //else
            //{
            //    details.filemarriagecertificate = "";
            //}
            //if (filecastecerificate.HasFile)
            //{
            //    details.filecastecerificate = SaveFile("CASTE_CERTIFICATE", txtHabitation.Text, filecastecerificate);
            //}
            //else if (!String.IsNullOrEmpty(hlcastecerificatefile.NavigateUrl))
            //{
            //    details.filecastecerificate = hlcastecerificatefile.NavigateUrl;
            //}
            //else
            //{
            //    details.filecastecerificate = "";
            //}
            ////
            //if (filebankcerificate.HasFile)
            //{
            //    details.filebankcerificate = SaveFile("BANK_CERTIFICATE", txtHabitation.Text, filebankcerificate);
            //}
            //else if (!String.IsNullOrEmpty(hlbankcerificatefile.NavigateUrl))
            //{
            //    details.filebankcerificate = hlbankcerificatefile.NavigateUrl;
            //}
            //else
            //{
            //    details.filebankcerificate = "";
            //}
            //if (filedeathcerificate.HasFile)
            //{
            //    details.filedeathcerificate = SaveFile("DEATH_CERTIFICATE", txtHabitation.Text, filedeathcerificate);
            //}
            //else if (!String.IsNullOrEmpty(hldeathcerificatefile.NavigateUrl))
            //{
            //    details.filedeathcerificate = hldeathcerificatefile.NavigateUrl;
            //}
            //else
            //{
            //    details.filedeathcerificate = "";
            //}


            UsersBAL bal = new UsersBAL();
            DataTable dt = bal.InsertBeneficiaryDetails(details);

            if (dt.Rows.Count > 0)
            {
                string id = dt.Rows[0]["ID"].ToString();

                if (id == "3")
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Message", $"Message('Success','Aadhaar Already Existed','success');", true);

                }
                else if (id == "2")
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Message", $"Message('Error','An Error Occured while saving the details','error');", true);
                }
                //else
                //{
                //    bindSaveDetails();
                //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Message", $"Message('Success','Details Saved Successfully','success');", true);

                //}
                else
                {
                    bindSaveDetails();
                    Session["ShowSuccess"] = "Details Saved Successfully";
                    Response.Redirect(Request.RawUrl); 
                }

            }
            else
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Message", "Message('Error','Failed to save the Details','error');", true);
            }
        }


        protected void CalculateBenefits(object sender, EventArgs e)
        {
            decimal annuityVal = ParseDecimalOrZero(ddlAnnuity.SelectedValue);
            decimal subsistenceVal = ParseDecimalOrZero(ddlSubsistance.SelectedValue);
            decimal transportVal = ParseDecimalOrZero(ddlTransportation.SelectedValue);
            decimal cattleShedVal = ParseDecimalOrZero(ddlCattleShed.SelectedValue);
            decimal grantVal = ParseDecimalOrZero(ddlOnetimegrant.SelectedValue);
            decimal resettlementVal = ParseDecimalOrZero(ddlResettlement.SelectedValue);
            decimal AmountSCSTScheduled = ParseDecimalOrZero(ddlAmountSCSTScheduled.SelectedValue);

            string caste = ddlCaste.SelectedValue;
            string subsistenceText = ddlSubsistance.SelectedValue;

            String amountinandout = ddlInAndOut.SelectedValue;

            decimal scstBonus = 0;
            decimal baseTotal = annuityVal + subsistenceVal + transportVal + cattleShedVal + grantVal + resettlementVal + AmountSCSTScheduled;

            //if (caste == "9" || caste == "10")
            //{
            if (amountinandout == "OUT")
            {

                scstBonus = baseTotal * 0.25M;
                txtOnlyForSCST.Text = scstBonus.ToString("F2");
            }
            else
            {

                txtOnlyForSCST.Text = "NA";
            }
            //}


            //  decimal total = baseTotal + (subsistenceText != "NA" ? subsistenceVal : 0) + scstBonus;

            decimal total = baseTotal + scstBonus;

            txtBenifits.Text = total.ToString("F2");
            hdnTotalBenifits.Value = total.ToString("F2");
        }

        private decimal ParseDecimalOrZero(string val)
        {
            decimal number;
            if (decimal.TryParse(val, NumberStyles.Any, CultureInfo.InvariantCulture, out number))
            {
                return number;
            }
            return 0;
        }

        private void ClearFields()
        {
            //ddlDistict.SelectedIndex = 0;
            //ddlMandal.SelectedIndex = 0;
            //txtHabitation.Text = "";

            txtpdfno.Text = "";
            txtsesno.Text = "";
            txtBenificiaryName.Text = "";
            txtFatherName.Text = "";
            txtHusbendName.Text = "";
            txtWifeName.Text = "";
            ddlGender.SelectedIndex = 0;
            ddlLiveDead.SelectedIndex = 0;
            ddlRelation.SelectedIndex = 0;

            txtPeriodofResidance.Text = "";
            txtAgeasperSES.Text = "";
            txtSchoolRecords.Text = "";
            txtDOB.Text = "";
            txtAgeasPerPN.Text = "";
            ddlMarried.SelectedIndex = 0;

            ddlCaste.SelectedIndex = 0;
            ddlSubCaste.SelectedIndex = 0;
            ddlAmountSCSTScheduled.SelectedIndex = 0;
            ddlInAndOut.SelectedIndex = 0;

            txtPresentResidence.Text = "";

            ddlTatchedHouse.SelectedIndex = 0;
            txtDoorNo.Text = "";
            ddlKiranaShop.SelectedIndex = 0;
            ddlCattleOwned.SelectedIndex = 0;
            txtCattleshedexisting.Text = "";

            txtAnnualIncomeFamily.Text = "";

            ddlMMfarmer.SelectedIndex = 0;
            ddlMemberinRegistered.SelectedIndex = 0;
            ddlBPLAPL.SelectedIndex = 0;

            txtRationCardNo.Text = "";
            ddlRationCardOrNot.SelectedIndex = 0;
            ddlRationcard.SelectedIndex = 0;
            txtothersRationcard.Text = "";

            txtAadharNo.Text = "";
            txtVoterId.Text = "";
            txtVoterListname.Text = "";
            ddlOccupation.SelectedIndex = 0;
            ddlPhysicallyHandicapped.SelectedIndex = 0;
            ddlWidow.SelectedIndex = 0;
            ddlDivorced.SelectedIndex = 0;

            ddlNameoftheBank.SelectedIndex = 0;
            txtBranchName.Text = "";
            txtIFSCCode.Text = "";
            txtAccountNo.Text = "";
            ddlBankAccount.SelectedIndex = 0;
            txtBankRemarks.Text = "";

            ddlProvision.SelectedIndex = 0;
            ddlLandforLand.SelectedIndex = 0;
            txtLandSurveyNo.Text = "";
            txtLandExtent.Text = "";

            ddlDevelopped.SelectedIndex = 0;
            ddlAnnuity.SelectedIndex = 0;
            ddlSubsistance.SelectedIndex = 0;
            ddlTransportation.SelectedIndex = 0;

            ddlCattleShed.SelectedIndex = 0;
            ddlOnetimegrant.SelectedIndex = 0;
            ddlFishingRights.SelectedIndex = 0;
            ddlResettlement.SelectedIndex = 0;

            ddlStamp.SelectedIndex = 0;
            txtOnlyForSCST.Text = "";

            hdnTotalBenifits.Value = "";
            ddlProvisionFor.SelectedIndex = 0;
            ddlEligible.SelectedIndex = 0;
            txtRemarks.Text = "";

            txtDateofdeath.Text = "";
            txtdateofMarriage.Text = "";
            txtPlotnbr.Text = "";
            txtColonyname.Text = "";
            txtBenifits.Text = "";
            txtamountreceive.Text = "";


        }

        protected void bindSaveDetails()
        {
            UsersBAL bal = new UsersBAL();
            DataTable dt = bal.getBrownDetails(hdnaadhano.Value, hdnrowid.Value);

            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];

                if (row["Finel_Submited"].ToString() == "Y" )
                {
                    btnSave.Enabled = false;
                    btnSubmit.Enabled = false;
                }
                else
                {
                    btnSave.Enabled = true;
                    btnSubmit.Enabled = true;
                }


                if (!string.IsNullOrEmpty(row["R&R Monetary benefits_Status"].ToString()) && row["R&R Monetary benefits_Status"].ToString() == "1")
                {
                    pnlbnkdetails.Visible = true;
                    pnlsecsch.Visible = true;
                }
                else
                {
                    pnlbnkdetails.Visible = false;
                    pnlsecsch.Visible = false;
                }

                ddlDistict.SelectedValue = row["DistrictID"].ToString();
                ddlMandal.SelectedValue = row["MandalID"].ToString();
                txtHabitation.Text = row["HabitationName"].ToString();

                txtpdfno.Text = row["PDFID"].ToString();
                txtsesno.Text = row["SESID"].ToString();
                txtAadharNo.Text = row["AadharNo"].ToString();

                txtBenificiaryName.Text = row["BenificiaryName"].ToString();
                txtFatherName.Text = row["FathersName"].ToString();
                txtHusbendName.Text = row["HusbandName"].ToString();
                txtWifeName.Text = row["WifeName"].ToString();

                if (!string.IsNullOrEmpty(dt.Rows[0]["Gender"].ToString()))
                {
                    ddlGender.ClearSelection();
                    ddlGender.Items.FindByValue(dt.Rows[0]["Gender"].ToString().Trim()).Selected = true;
                }


                if (!string.IsNullOrEmpty(dt.Rows[0]["Alive_Died"].ToString()))
                {
                    string status = dt.Rows[0]["Alive_Died"].ToString().Trim();
                    ddlLiveDead.ClearSelection();
                    ddlLiveDead.Items.FindByValue(dt.Rows[0]["Alive_Died"].ToString().Trim()).Selected = true;

                    divDateofdeath.Visible = (status == "Dead");
                }
                else
                {
                    divDateofdeath.Visible = false;
                }

                if (!string.IsNullOrEmpty(row["Death_Date"].ToString()))
                    txtDateofdeath.Text = Convert.ToDateTime(row["Death_Date"]).ToString("dd/MM/yyyy");


                BindRelations();

                if (!string.IsNullOrEmpty(dt.Rows[0]["Relation"].ToString()))
                {
                    ddlRelation.ClearSelection();
                    ddlRelation.Items.FindByValue(dt.Rows[0]["Relation"].ToString().Trim()).Selected = true;
                }


                txtPeriodofResidance.Text = row["Period of Residence of PDF in the village"].ToString();
                txtAgeasperSES.Text = row["Age_Per_SESData"].ToString();
                txtSchoolRecords.Text = row["Details of Schl Rec (Marks list / TC) for computation of 18yrs age for Major sons and Major daug"].ToString();

                if (!string.IsNullOrEmpty(row["DOB_SSC_TC"].ToString()))

                    txtDOB.Text = Convert.ToDateTime(row["DOB_SSC_TC"]).ToString("dd/MM/yyyy");

                txtAgeasPerPN.Text = row["Age_PN under LA Act for Major sons & Major daug"].ToString();

                if (!string.IsNullOrEmpty(dt.Rows[0]["Marrage_Status"].ToString()))
                {
                    string status = dt.Rows[0]["Marrage_Status"].ToString().Trim();
                    ddlMarried.ClearSelection();
                    ddlMarried.Items.FindByValue(dt.Rows[0]["Marrage_Status"].ToString().Trim()).Selected = true;

                    divdateofMarriage.Visible = (status == "Married");

                }

                else
                {
                    divdateofMarriage.Visible = false;
                }


                if (!string.IsNullOrEmpty(row["Marriage_Date"].ToString()))
                    txtdateofMarriage.Text = Convert.ToDateTime(row["Marriage_Date"]).ToString("dd/MM/yyyy");

                BindCastes();

                if (!string.IsNullOrEmpty(dt.Rows[0]["Caste"].ToString()))
                {
                    ddlCaste.ClearSelection();
                    ddlCaste.Items.FindByValue(dt.Rows[0]["Caste"].ToString().Trim()).Selected = true;

                }
                Bindsubcasts(ddlCaste.SelectedValue.Trim());

                if (!string.IsNullOrEmpty(dt.Rows[0]["Sub_Caste"].ToString()))
                {
                    ddlSubCaste.ClearSelection();
                    ddlSubCaste.SelectedValue = dt.Rows[0]["Sub_Caste"].ToString().Trim();
                }


                txtPresentResidence.Text = row["Pres_Residence"].ToString();

                if (!string.IsNullOrEmpty(dt.Rows[0]["HouseType"].ToString()))
                {
                    ddlTatchedHouse.ClearSelection();
                    ddlTatchedHouse.SelectedValue = dt.Rows[0]["HouseType"].ToString().Trim();
                }


                txtDoorNo.Text = row["DoorNo_HouseTax_AssesmentNo"].ToString();

                if (!string.IsNullOrEmpty(dt.Rows[0]["Wher Petty Kirana_Pan Shop Exist House premises as per SES data and on physic verifi"].ToString()))
                {
                    ddlKiranaShop.ClearSelection();
                    ddlKiranaShop.SelectedValue = dt.Rows[0]["Wher Petty Kirana_Pan Shop Exist House premises as per SES data and on physic verifi"].ToString().Trim();
                }


                if (!string.IsNullOrEmpty(dt.Rows[0]["Owned_Cattle"].ToString()))
                {
                    string status = dt.Rows[0]["Owned_Cattle"].ToString().Trim();

                    ddlCattleOwned.ClearSelection();
                    ddlCattleOwned.SelectedValue = dt.Rows[0]["Owned_Cattle"].ToString().Trim();

                    divCattleshedexisting.Visible = (status == "Yes");
                }

                else
                {

                    divCattleshedexisting.Visible = false;
                }

                txtCattleshedexisting.Text = row["NoOfCattles"].ToString();
                txtCattleshedexisting.Text = row["Wher Cattleshed exis in the house premises as per SES data & on Phys verif"].ToString();
                txtAnnualIncomeFamily.Text = row["Family_AnnualIncome_Head"].ToString();

                if (!string.IsNullOrEmpty(dt.Rows[0]["Former_Type_category"].ToString()))
                {
                    ddlMMfarmer.ClearSelection();
                    ddlMMfarmer.SelectedValue = dt.Rows[0]["Former_Type_category"].ToString().Trim();
                }

                if (!string.IsNullOrEmpty(dt.Rows[0]["Wher Member in Registered Co.Op Fishing Society in the village"].ToString()))
                {
                    ddlMemberinRegistered.ClearSelection();
                    ddlMemberinRegistered.SelectedValue = dt.Rows[0]["Wher Member in Registered Co.Op Fishing Society in the village"].ToString().Trim();
                }

                if (!string.IsNullOrEmpty(dt.Rows[0]["BPL_APL"].ToString()))
                {
                    ddlBPLAPL.ClearSelection();
                    ddlBPLAPL.SelectedValue = dt.Rows[0]["BPL_APL"].ToString().Trim();
                }



                if (!string.IsNullOrEmpty(dt.Rows[0]["Wher Name is included in the Ration card or Not"].ToString()))
                {
                    ddlRationCardOrNot.ClearSelection();
                    ddlRationCardOrNot.SelectedValue = dt.Rows[0]["Wher Name is included in the Ration card or Not"].ToString().Trim();
                }


                txtRationCardNo.Text = row["RationCardNo"].ToString();

                if (!string.IsNullOrEmpty(dt.Rows[0]["Recorded_others_Rationcard"].ToString()))
                {
                    string status = dt.Rows[0]["Recorded_others_Rationcard"].ToString().Trim();
                    ddlRationcard.ClearSelection();
                    ddlRationcard.SelectedValue = dt.Rows[0]["Recorded_others_Rationcard"].ToString().Trim();

                    divothersRationcard.Visible = (status == "Yes");

                }

                else
                {

                    divothersRationcard.Visible = false;
                }

                txtothersRationcard.Text = row["Other_ReationCardNo"].ToString();


                if (!string.IsNullOrEmpty(dt.Rows[0]["Other_Relation"].ToString()))
                {
                    ddlRelation.ClearSelection();
                    ddlRelation.SelectedValue = dt.Rows[0]["Other_Relation"].ToString().Trim();
                }


                txtVoterId.Text = row["VoterID"].ToString();

                txtVoterListname.Text = row["Voters list part / Name of the Constituency /Name of the Grama Panchayth/  Village / Year"].ToString();

                BindOccupations();

                if (!string.IsNullOrEmpty(dt.Rows[0]["Occupation"].ToString()))
                {
                    ddlOccupation.ClearSelection();
                    ddlOccupation.SelectedValue = dt.Rows[0]["Occupation"].ToString().Trim();
                }

                if (!string.IsNullOrEmpty(dt.Rows[0]["Physically_Handicapped"].ToString()))
                {
                    ddlPhysicallyHandicapped.ClearSelection();
                    ddlPhysicallyHandicapped.SelectedValue = dt.Rows[0]["Physically_Handicapped"].ToString().Trim();
                }


                if (!string.IsNullOrEmpty(dt.Rows[0]["IWIDOW"].ToString()))
                {
                    ddlWidow.ClearSelection();
                    ddlWidow.SelectedValue = dt.Rows[0]["IWIDOW"].ToString().Trim();
                }

                if (!string.IsNullOrEmpty(dt.Rows[0]["IDivorced"].ToString()))
                {
                    ddlDivorced.ClearSelection();
                    ddlDivorced.SelectedValue = dt.Rows[0]["IDivorced"].ToString().Trim();
                }
                BindBanks();
                if (!string.IsNullOrEmpty(dt.Rows[0]["BankName"].ToString()))
                {
                    ddlNameoftheBank.ClearSelection();
                    ddlNameoftheBank.Items.FindByValue(dt.Rows[0]["BankName"].ToString().Trim()).Selected = true;
                }


                txtBranchName.Text = row["BranchName"].ToString();
                txtIFSCCode.Text = row["IFSC_Code"].ToString();
                txtAccountNo.Text = row["AccountNo"].ToString();


                if (!string.IsNullOrEmpty(dt.Rows[0]["Wther Bank account Operation force"].ToString()))
                {
                    ddlBankAccount.ClearSelection();
                    ddlBankAccount.Items.FindByValue(dt.Rows[0]["Wther Bank account Operation force"].ToString().Trim()).Selected = true;
                }

                txtBankRemarks.Text = row["Phy_Remarks"].ToString();

                if (!string.IsNullOrEmpty(dt.Rows[0]["Provision of Housing units in case of Displacement"].ToString()))
                {
                    ddlProvision.ClearSelection();
                    ddlProvision.Items.FindByValue(dt.Rows[0]["Provision of Housing units in case of Displacement"].ToString().Trim()).Selected = true;
                }

                if (!string.IsNullOrEmpty(dt.Rows[0]["Land_For_Land"].ToString()))
                {

                    string status = dt.Rows[0]["Land_For_Land"].ToString().Trim();
                    ddlLandforLand.ClearSelection();
                    ddlLandforLand.Items.FindByValue(dt.Rows[0]["Land_For_Land"].ToString().Trim()).Selected = true;

                    divlandforland.Visible = (status == "Yes");
                    divLandExtend.Visible = (status == "Yes");
                }

                else
                {
                    divlandforland.Visible = false;
                    divLandExtend.Visible = false;
                }

                txtLandSurveyNo.Text = row["Land_SurveyNo"].ToString();
                txtLandExtent.Text = row["Land_Extent"].ToString();

                if (!string.IsNullOrEmpty(dt.Rows[0]["Offer for Developped land"].ToString()))
                {
                    ddlDevelopped.ClearSelection();
                    ddlDevelopped.Items.FindByValue(dt.Rows[0]["Offer for Developped land"].ToString().Trim()).Selected = true;
                }


                if (!string.IsNullOrEmpty(dt.Rows[0]["Choice_Annuity_Employement"].ToString()))
                {
                    ddlAnnuity.ClearSelection();
                    ddlAnnuity.Items.FindByValue(dt.Rows[0]["Choice_Annuity_Employement"].ToString().Trim()).Selected = true;
                }


                if (!string.IsNullOrEmpty(dt.Rows[0]["Subsistance Grant for PDF period of One year"].ToString().Trim()))
                {
                    ddlSubsistance.ClearSelection();
                    ddlSubsistance.Items.FindByValue(dt.Rows[0]["Subsistance Grant for PDF period of One year"].ToString().Trim()).Selected = true;
                }
                //

                if (!string.IsNullOrEmpty(dt.Rows[0]["Caste"].ToString()))
                {
                    string status = dt.Rows[0]["Caste"].ToString().Trim();

                    ddlCaste.ClearSelection();

                    if(ddlCaste.Items.FindByValue(status) != null)

                    ddlCaste.SelectedValue = status;

                    bool isscst = (status == "9" || status == "10");

                    divddlAmountSCSTScheduled.Visible = isscst;
                    divddlInAndOut.Visible = isscst;
                    
                    if (isscst)
                    {
                        if (!string.IsNullOrEmpty(dt.Rows[0]["SC_ST_SheduleArea_Amt"].ToString()))
                        {
                            ddlAmountSCSTScheduled.ClearSelection();
                            ddlAmountSCSTScheduled.Items.FindByValue(dt.Rows[0]["SC_ST_SheduleArea_Amt"].ToString().Trim()).Selected = true;
                        }


                        if (!string.IsNullOrEmpty(dt.Rows[0]["SC_ST_Location_In_OutSide"].ToString()))
                        {
                            ddlInAndOut.ClearSelection();
                            ddlInAndOut.Items.FindByValue(dt.Rows[0]["SC_ST_Location_In_OutSide"].ToString().Trim()).Selected = true;
                        }

                    }
                }

                else
                {                  
                    divddlAmountSCSTScheduled.Visible = false;
                    divddlInAndOut.Visible = false;
                }
              

                if (!string.IsNullOrEmpty(dt.Rows[0]["Transportation_Cost_PDF"].ToString()))
                {
                    ddlTransportation.ClearSelection();
                    ddlTransportation.Items.FindByValue(dt.Rows[0]["Transportation_Cost_PDF"].ToString().Trim()).Selected = true;
                }

                if (!string.IsNullOrEmpty(dt.Rows[0]["CattleShed_PettyShop_Cost"].ToString()))
                {
                    ddlCattleShed.ClearSelection();
                    ddlCattleShed.Items.FindByValue(dt.Rows[0]["CattleShed_PettyShop_Cost"].ToString().Trim()).Selected = true;
                }

                if (!string.IsNullOrEmpty(dt.Rows[0]["One-time grant to artisan Small traders and certain others"].ToString()))
                {
                    ddlOnetimegrant.ClearSelection();
                    ddlOnetimegrant.Items.FindByValue(dt.Rows[0]["One-time grant to artisan Small traders and certain others"].ToString().Trim()).Selected = true;
                }


                if (!string.IsNullOrEmpty(dt.Rows[0]["Fishing Rights will be allowed as per guidelines of Govt"].ToString()))
                {
                    ddlFishingRights.ClearSelection();
                    ddlFishingRights.Items.FindByValue(dt.Rows[0]["Fishing Rights will be allowed as per guidelines of Govt"].ToString().Trim()).Selected = true;
                }


                if (!string.IsNullOrEmpty(dt.Rows[0]["One-time Resettlement allowance"].ToString()))
                {
                    ddlResettlement.ClearSelection();
                    ddlResettlement.Items.FindByValue(dt.Rows[0]["One-time Resettlement allowance"].ToString().Trim()).Selected = true;
                }

                if (!string.IsNullOrEmpty(dt.Rows[0]["StampDuty_Registration_Fee"].ToString()))
                {
                    ddlStamp.ClearSelection();
                    ddlStamp.Items.FindByValue(dt.Rows[0]["StampDuty_Registration_Fee"].ToString().Trim()).Selected = true;
                }


                txtOnlyForSCST.Text = row["SC_ST-Out Side District Subsistance Grant for PDF for a period of One year"].ToString();


                CalculateBenefits(null, null);
                txtBenifits.Text = row["Total R&R benefits to be sanctioned"].ToString();


                if (!string.IsNullOrEmpty(dt.Rows[0]["R&R Monetary benefits_Status"].ToString()))
                {
                    ddlEligible.ClearSelection();
                    ddlEligible.Items.FindByValue(dt.Rows[0]["R&R Monetary benefits_Status"].ToString().Trim()).Selected = true;
                }


                ////Documents

                //if (!string.IsNullOrEmpty(dt.Rows[0]["AADHAR_IMAGE"].ToString()))
                //{
                //    hdnfileaadhaar.Value = dt.Rows[0]["AADHAR_IMAGE"].ToString();
                //    hlaadhaar.NavigateUrl = dt.Rows[0]["AADHAR_IMAGE"].ToString();
                //    hlaadhaar.Visible = true;
                //}
                //else
                //{
                //    hlaadhaar.Visible = false;
                //}

                //if (!string.IsNullOrEmpty(dt.Rows[0]["FRONT_RATION_CARD_FILE"].ToString()))
                //{
                //    hdnfilefrontration.Value = dt.Rows[0]["FRONT_RATION_CARD_FILE"].ToString();
                //    hlfrontrationcardfile.NavigateUrl = dt.Rows[0]["FRONT_RATION_CARD_FILE"].ToString();
                //    hlfrontrationcardfile.Visible = true;
                //}
                //else
                //{
                //    hlfrontrationcardfile.Visible = false;
                //}

                //if (!string.IsNullOrEmpty(dt.Rows[0]["BACK_RATION_CARD_FILE"].ToString()))
                //{
                //    hdnfilebackration.Value = dt.Rows[0]["BACK_RATION_CARD_FILE"].ToString();
                //    hlbackrationcardfile.NavigateUrl = dt.Rows[0]["BACK_RATION_CARD_FILE"].ToString();
                //    hlbackrationcardfile.Visible = true;
                //}
                //else
                //{
                //    hlbackrationcardfile.Visible = false;
                //}

                //if (!string.IsNullOrEmpty(dt.Rows[0]["HOUSE_FILE"].ToString()))
                //{
                //    hdnfilehouse.Value = dt.Rows[0]["HOUSE_FILE"].ToString();
                //    hlhousefile.NavigateUrl = dt.Rows[0]["HOUSE_FILE"].ToString();
                //    hlhousefile.Visible = true;
                //}
                //else
                //{
                //    hlhousefile.Visible = false;
                //}

                //if (!string.IsNullOrEmpty(dt.Rows[0]["PETTY_KIRANA_FILE"].ToString()))
                //{
                //    hdnfilepettykiranashop.Value = dt.Rows[0]["PETTY_KIRANA_FILE"].ToString();
                //    hlpettykiranashop.NavigateUrl = dt.Rows[0]["PETTY_KIRANA_FILE"].ToString();
                //    hlpettykiranashop.Visible = true;
                //}
                //else
                //{
                //    hlpettykiranashop.Visible = false;
                //}
                //if (!string.IsNullOrEmpty(dt.Rows[0]["CATTLESHED_FILE"].ToString()))
                //{
                //    hdnfilecattleshed.Value = dt.Rows[0]["CATTLESHED_FILE"].ToString();
                //    hlcattleshedfile.NavigateUrl = dt.Rows[0]["CATTLESHED_FILE"].ToString();
                //    hlcattleshedfile.Visible = true;
                //}
                //else
                //{
                //    hlcattleshedfile.Visible = false;
                //}
                //if (!string.IsNullOrEmpty(dt.Rows[0]["ELECTRICITY_CONSUMER_NOFILE"].ToString()))
                //{
                //    hdnfileelectricityconsumer.Value = dt.Rows[0]["ELECTRICITY_CONSUMER_NOFILE"].ToString();
                //    hlelectricityfile.NavigateUrl = dt.Rows[0]["ELECTRICITY_CONSUMER_NOFILE"].ToString();
                //    hlelectricityfile.Visible = true;
                //}
                //else
                //{
                //    hlelectricityfile.Visible = false;
                //}

                //if (!string.IsNullOrEmpty(dt.Rows[0]["TOILETS_FILE"].ToString()))
                //{
                //    hdnfiletoilets.Value = dt.Rows[0]["TOILETS_FILE"].ToString();
                //    hltoiletfile.NavigateUrl = dt.Rows[0]["TOILETS_FILE"].ToString();
                //    hltoiletfile.Visible = true;
                //}
                //else
                //{
                //    hltoiletfile.Visible = false;
                //}
                //if (!string.IsNullOrEmpty(dt.Rows[0]["KITCHEN_FILE"].ToString()))
                //{
                //    hdnfilekitchen.Value = dt.Rows[0]["KITCHEN_FILE"].ToString();
                //    hlkitchenfile.NavigateUrl = dt.Rows[0]["KITCHEN_FILE"].ToString();
                //    hlkitchenfile.Visible = true;
                //}
                //else
                //{
                //    hlkitchenfile.Visible = false;
                //}

                //if (!string.IsNullOrEmpty(dt.Rows[0]["ANYOTHER_ASSETS_FILE"].ToString()))
                //{
                //    hdnfileotheassets.Value = dt.Rows[0]["ANYOTHER_ASSETS_FILE"].ToString();
                //    hlotherassetsfile.NavigateUrl = dt.Rows[0]["ANYOTHER_ASSETS_FILE"].ToString();
                //    hlotherassetsfile.Visible = true;
                //}
                //else
                //{
                //    hlotherassetsfile.Visible = false;
                //}

                //if (!string.IsNullOrEmpty(dt.Rows[0]["HOUSE_TAX_ASSESSMENT_NOFILE"].ToString()))
                //{
                //    hdnfilehousetaxassessmentnumber1.Value = dt.Rows[0]["HOUSE_TAX_ASSESSMENT_NOFILE"].ToString();
                //    hlhousetaxassessmentnumber1file.NavigateUrl = dt.Rows[0]["HOUSE_TAX_ASSESSMENT_NOFILE"].ToString();
                //    hlhousetaxassessmentnumber1file.Visible = true;
                //}
                //else
                //{
                //    hlhousetaxassessmentnumber1file.Visible = false;
                //}

                //if (!string.IsNullOrEmpty(dt.Rows[0]["PERSON_DESIBLITY_FILE"].ToString()))
                //{
                //    hdnfilepersonwithdisability.Value = dt.Rows[0]["PERSON_DESIBLITY_FILE"].ToString();
                //    hlpersonwithdisabilityfile.NavigateUrl = dt.Rows[0]["PERSON_DESIBLITY_FILE"].ToString();
                //    hlpersonwithdisabilityfile.Visible = true;
                //}
                //else
                //{
                //    hlpersonwithdisabilityfile.Visible = false;
                //}

                //if (!string.IsNullOrEmpty(dt.Rows[0]["VOTERID_FILE"].ToString()))
                //{
                //    hdnfilevoterid.Value = dt.Rows[0]["VOTERID_FILE"].ToString();
                //    hlvoteridfile.NavigateUrl = dt.Rows[0]["VOTERID_FILE"].ToString();
                //    hlvoteridfile.Visible = true;
                //}
                //else
                //{
                //    hlvoteridfile.Visible = false;
                //}

                //if (!string.IsNullOrEmpty(dt.Rows[0]["DRIVINGLICENCE_FILE"].ToString()))
                //{
                //    hdnfiledrivinglicence.Value = dt.Rows[0]["DRIVINGLICENCE_FILE"].ToString();
                //    hldrivinglicencefile.NavigateUrl = dt.Rows[0]["DRIVINGLICENCE_FILE"].ToString();
                //    hldrivinglicencefile.Visible = true;
                //}
                //else
                //{
                //    hldrivinglicencefile.Visible = false;
                //}

                //if (!string.IsNullOrEmpty(dt.Rows[0]["PANCARD_FILE"].ToString()))
                //{
                //    hdnfilepancard.Value = dt.Rows[0]["PANCARD_FILE"].ToString();
                //    hlpancardfile.NavigateUrl = dt.Rows[0]["PANCARD_FILE"].ToString();
                //    hlpancardfile.Visible = true;
                //}
                //else
                //{
                //    hlpancardfile.Visible = false;
                //}

                //if (!string.IsNullOrEmpty(dt.Rows[0]["CASTE_CERTIFICATE"].ToString()))
                //{
                //    hdnfilecastecerificate.Value = dt.Rows[0]["CASTE_CERTIFICATE"].ToString();
                //    hlcastecerificatefile.NavigateUrl = dt.Rows[0]["CASTE_CERTIFICATE"].ToString();
                //    hlcastecerificatefile.Visible = true;
                //}
                //else
                //{
                //    hlcastecerificatefile.Visible = false;
                //}
                //if (!string.IsNullOrEmpty(dt.Rows[0]["PASSPORT_FILE"].ToString()))
                //{
                //    hdnfilepassport.Value = dt.Rows[0]["PASSPORT_FILE"].ToString();
                //    hlpassportfile.NavigateUrl = dt.Rows[0]["PASSPORT_FILE"].ToString();
                //    hlpassportfile.Visible = true;
                //}
                //else
                //{
                //    hlpassportfile.Visible = false;
                //}
                //if (!string.IsNullOrEmpty(dt.Rows[0]["BANK_CERTIFICATE"].ToString()))
                //{
                //    hdnfilebankcerificate.Value = dt.Rows[0]["BANK_CERTIFICATE"].ToString();
                //    hlbankcerificatefile.NavigateUrl = dt.Rows[0]["BANK_CERTIFICATE"].ToString();
                //    hlbankcerificatefile.Visible = true;
                //}
                //else
                //{
                //    hlbankcerificatefile.Visible = false;
                //}

                //if (!string.IsNullOrEmpty(dt.Rows[0]["SCHOOL_TC_FILE"].ToString()))
                //{
                //    hdnfileschooltc.Value = dt.Rows[0]["SCHOOL_TC_FILE"].ToString();
                //    hlschooltcfile.NavigateUrl = dt.Rows[0]["SCHOOL_TC_FILE"].ToString();
                //    hlschooltcfile.Visible = true;
                //}
                //else
                //{
                //    hlschooltcfile.Visible = false;
                //}
                //if (!string.IsNullOrEmpty(dt.Rows[0]["OTHER_STUDY_CERTIFICATE_FILE"].ToString()))
                //{
                //    hdnfileotherstudycertificate.Value = dt.Rows[0]["OTHER_STUDY_CERTIFICATE_FILE"].ToString();
                //    hlotherstudycertificatefile.NavigateUrl = dt.Rows[0]["OTHER_STUDY_CERTIFICATE_FILE"].ToString();
                //    hlotherstudycertificatefile.Visible = true;
                //}
                //else
                //{
                //    hlotherstudycertificatefile.Visible = false;
                //}

                //if (!string.IsNullOrEmpty(dt.Rows[0]["DEATH_CERTIFICATE"].ToString()))
                //{
                //    hdnfiledeathcerificate.Value = dt.Rows[0]["DEATH_CERTIFICATE"].ToString();
                //    hldeathcerificatefile.NavigateUrl = dt.Rows[0]["DEATH_CERTIFICATE"].ToString();
                //    hldeathcerificatefile.Visible = true;
                //}
                //else
                //{
                //    hldeathcerificatefile.Visible = false;
                //}

                //if (!string.IsNullOrEmpty(dt.Rows[0]["MARKS_LIST_FILE"].ToString()))
                //{
                //    hdnfilemarkslist.Value = dt.Rows[0]["MARKS_LIST_FILE"].ToString();
                //    hlmarkslistfile.NavigateUrl = dt.Rows[0]["MARKS_LIST_FILE"].ToString();
                //    hlmarkslistfile.Visible = true;
                //}
                //else
                //{
                //    hlmarkslistfile.Visible = false;
                //}

                //if (!string.IsNullOrEmpty(dt.Rows[0]["MARRIAGE_CERTIFICATEIMG"].ToString()))
                //{
                //    hdnfilemarriagecertificate.Value = dt.Rows[0]["MARRIAGE_CERTIFICATEIMG"].ToString();
                //    hlmarriagecertificatefile.NavigateUrl = dt.Rows[0]["MARRIAGE_CERTIFICATEIMG"].ToString();
                //    hlmarriagecertificatefile.Visible = true;
                //}
                //else
                //{
                //    hlmarriagecertificatefile.Visible = false;
                //}



                if (!string.IsNullOrEmpty(dt.Rows[0]["Provision_Housing"].ToString()))
                {

                    string status = dt.Rows[0]["Provision_Housing"].ToString().Trim();

                    ddlProvisionFor.ClearSelection();
                    ddlProvisionFor.Items.FindByValue(dt.Rows[0]["Provision_Housing"].ToString().Trim()).Selected = true;

                    if (status == "2")
                    {

                        divColonyname.Visible = true;
                        divplotnbr.Visible = true;
                        divamountreceive.Visible = false;

                    }
                    else if (status == "3")
                    {
                        divColonyname.Visible = true;
                        divplotnbr.Visible = true;
                        divamountreceive.Visible = true;

                    }
                    else if (status == "1")
                    {
                        divColonyname.Visible = false;
                        divplotnbr.Visible = false;
                        divamountreceive.Visible = true;

                    }
                    else
                    {
                        divColonyname.Visible = false;
                        divplotnbr.Visible = false;
                        divamountreceive.Visible = false;

                    }
                }

                else
                {
                    divColonyname.Visible = false;
                    divplotnbr.Visible = false;
                    divamountreceive.Visible = false;

                }

                txtRemarks.Text = row["RRO_Remarks"].ToString();
                txtPlotnbr.Text = row["PlotNo"].ToString();
                txtColonyname.Text = row["ColonyName"].ToString();
                txtamountreceive.Text = row["Amount_Receiv_Self_Constr"].ToString();



            }
            else
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Message", "Message('Warning','No data found for this Aadhar number','warning');", true);

            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            //List<string> errors = new List<string>();

            //if (!string.IsNullOrWhiteSpace(txtAadharNo.Text))
            //{
            //    errors.Add("Invalid Aadhar Number");
            //}
            //else if (!Regex.IsMatch(txtAadharNo.Text.Trim(), @"^\d{12}$"))
            //{
            //    errors.Add("Aadhar number must be exactly 12 digits and numbers only allowed");
            //}

            //if (errors.Count > 0)
            //{
            //    string errorMessages = string.Join("<br/>", errors);
            //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "validationErrors",
            //        $"Message('validation Error'),'{errorMessages}','warning');", true);

            //}

            BeneficiaryDetails details = new BeneficiaryDetails()
            {


                Did = ddlDistict.SelectedValue.ToString(),
                Mid = ddlMandal.SelectedValue.ToString(),
                HabitationName = txtHabitation.Text.Trim(),
                CreatedBy = hdnuserid.Value,
                PDFNo = txtpdfno.Text.Trim(),
                SESNo = txtsesno.Text.Trim(),
                BeneficiaryName = txtBenificiaryName.Text.Trim(),
                FatherName = txtFatherName.Text.Trim(),
                HusbandName = txtHusbendName.Text.Trim(),

                WifeName = txtWifeName.Text.Trim(),
                Gender = ddlGender.SelectedValue.ToString(),
                LiveDead = ddlLiveDead.SelectedValue.ToString(),
                Relation = ddlRelation.SelectedValue.ToString(),

                PeriodOfResidence = txtPeriodofResidance.Text.Trim(),
                AgeAsPerSES = txtAgeasperSES.Text.Trim(),
                SchoolRecords = txtSchoolRecords.Text.Trim(),

                AgeAsPerPN = txtAgeasPerPN.Text.Trim(),
                Married = ddlMarried.SelectedValue.ToString(),

                Caste = ddlCaste.SelectedValue.ToString(),
                SubCaste = ddlSubCaste.SelectedValue.ToString(),
                PresentResidence = txtPresentResidence.Text.Trim(),

                TatchedHouse = ddlTatchedHouse.SelectedValue.ToString(),
                DoorNo = txtDoorNo.Text.Trim(),
                KiranaShop = ddlKiranaShop.SelectedValue.ToString(),
                CattleOwned = ddlCattleOwned.SelectedValue.ToString(),
                CattleshedExisting = txtCattleshedexisting.Text.Trim(),

                AnnualIncomeFamily = decimal.TryParse(txtAnnualIncomeFamily.Text.Trim(), out var income)
   ? (decimal?)income
   : null,


                MMFarmerCategory = ddlMMfarmer.SelectedValue.ToString(),
                MemberInRegisteredCoop = ddlMemberinRegistered.SelectedValue,
                BPLAPL = ddlBPLAPL.SelectedValue,

                RationCardNo = txtRationCardNo.Text.Trim(),
                RationCardOrNot = ddlRationCardOrNot.SelectedValue.ToString(),
                Rationcard = ddlRationcard.SelectedValue.ToString(),

                AadharNo = txtAadharNo.Text.Trim(),
                VoterIdNo = txtVoterId.Text.Trim(),
                VoterListDetails = txtVoterListname.Text.Trim(),
                Occupation = ddlOccupation.SelectedValue.ToString(),
                PhysicallyHandicapped = ddlPhysicallyHandicapped.SelectedValue.ToString(),
                IsWidow = ddlWidow.SelectedValue.ToString(),
                IsDivorced = ddlDivorced.SelectedValue.ToString(),

                NameOfTheBank = ddlNameoftheBank.SelectedValue.ToString(),
                BranchName = string.IsNullOrWhiteSpace(txtBranchName.Text) ? null : txtBranchName.Text.Trim(),
                IFSCCode = string.IsNullOrWhiteSpace(txtIFSCCode.Text) ? null : txtIFSCCode.Text.Trim(),
                AccountNo = string.IsNullOrWhiteSpace(txtAccountNo.Text) ? null : txtAccountNo.Text.Trim(),


                IsAccountInOperation = ddlBankAccount.SelectedValue.ToString(),
                BankRemarks = txtBankRemarks.Text.Trim(),

                HousingUnitProvision = ddlProvision.SelectedValue.ToString(),
                LandForLand = ddlLandforLand.SelectedValue.ToString(),
                DevelopedLandOffer = ddlDevelopped.SelectedValue.ToString(),
                AnnuityOrEmployment = ddlAnnuity.SelectedValue.ToString(),
                SubsistenceDropDown = ddlSubsistance.SelectedValue.ToString(),
                TransportationCost = ddlTransportation.SelectedValue.ToString(),
                CattleShedPettyShopCost = ddlCattleShed.SelectedValue.ToString(),
                OneTimeGrant = ddlOnetimegrant.SelectedValue.ToString(),
                FishingRights = ddlFishingRights.SelectedValue.ToString(),
                OneTimeResettlementAmount = ddlResettlement.SelectedValue.ToString(),
                Stamp = ddlStamp.SelectedValue.ToString(),
                ProvisionFor = ddlProvisionFor.SelectedValue.ToString(),
                Eligible = ddlEligible.SelectedValue.ToString(),

                OnlyForSCST = string.IsNullOrWhiteSpace(txtOnlyForSCST.Text) ? null : txtOnlyForSCST.Text.Trim(),

                Benefits = hdnTotalBenifits.Value,

                Remarks = txtRemarks.Text.Trim(),

                Final_Submited = "Y"

            };


            if (!string.IsNullOrWhiteSpace(txtDOB.Text))
            {
                if (DateTime.TryParse(txtDOB.Text, out DateTime parseDOB))
                {
                    details.DOB = parseDOB;
                }
            }
            else
            {
                details.DOB = null;
            }

            if (ddlCaste.SelectedValue == "9" || ddlCaste.SelectedValue == "10")
            {
                details.InAndOut = ddlInAndOut.SelectedValue.ToString();

                details.AmountSCSTScheduled = ddlAmountSCSTScheduled.SelectedValue.ToString();
            }
            else
            {
                details.InAndOut = null;
                details.AmountSCSTScheduled = null;
            }

            if (ddlLiveDead.SelectedValue == "Dead")
            {
                if (!string.IsNullOrEmpty(txtDateofdeath.Text))
                {
                    details.DateOfDeath = Convert.ToDateTime(txtDateofdeath.Text);
                }
                else
                {
                    details.DateOfDeath = null;
                }
            }
            else
            {
                details.DateOfDeath = null;
            }

            if (ddlRationcard.SelectedValue == "Yes")
            {
                details.OthersRationcard = txtothersRationcard.Text.Trim();
            }
            else
            {
                details.OthersRationcard = null;
            }

            if (ddlMarried.SelectedValue == "Married")
            {
                if (!string.IsNullOrEmpty(txtdateofMarriage.Text))
                {
                    details.DateOfMarriage = Convert.ToDateTime(txtdateofMarriage.Text);

                }
                else
                {
                    details.DateOfMarriage = null;
                }
            }
            else
            {
                details.DateOfMarriage = null;
            }

            if (ddlLandforLand.SelectedValue == "Yes")
            {
                details.LandSurveyNo = txtLandSurveyNo.Text.Trim();
                details.LandExtent = txtLandExtent.Text.Trim();
            }
            else
            {
                details.LandSurveyNo = null;
                details.LandExtent = null;
            }

            if (ddlProvisionFor.SelectedValue == "2")
            {
                details.amountreceive = null;
                details.Plotnbr = txtPlotnbr.Text.Trim();
                details.Colonyname = txtColonyname.Text.Trim();
            }
            else if (ddlProvisionFor.SelectedValue == "3")
            {
                details.amountreceive = decimal.TryParse(txtamountreceive.Text.Trim(), out var amt) ? (decimal?)amt : null;

                details.Plotnbr = txtPlotnbr.Text.Trim();
                details.Colonyname = txtColonyname.Text.Trim();
            }
            else if (ddlProvisionFor.SelectedValue == "1")
            {
                details.amountreceive = decimal.TryParse(txtamountreceive.Text.Trim(), out var amt) ? (decimal?)amt : null;
                details.Plotnbr = null;
                details.Colonyname = null;
            }
            else
            {
                details.amountreceive = null;
                details.Plotnbr = null;
                details.Colonyname = null;
            }          

            ////docu
            //if (fileaadhaar.HasFile)
            //{
            //    details.fileaadhaar = SaveFile("AADHAR_IMAGE", txtHabitation.Text, fileaadhaar);
            //}
            //else if (!String.IsNullOrEmpty(hlaadhaar.NavigateUrl))
            //{
            //    details.fileaadhaar = hlaadhaar.NavigateUrl;
            //}
            //else
            //{
            //    details.fileaadhaar = "";
            //}

            //if (filefrontration.HasFile)
            //{
            //    details.filefrontration = SaveFile("FRONT_RATION_CARD_FILE", txtHabitation.Text, filefrontration);
            //}
            //else if (!String.IsNullOrEmpty(hlfrontrationcardfile.NavigateUrl))
            //{
            //    details.filefrontration = hlfrontrationcardfile.NavigateUrl;
            //}
            //else
            //{
            //    details.filefrontration = "";
            //}
            //if (filebackration.HasFile)
            //{
            //    details.filebackration = SaveFile("BACK_RATION_CARD_FILE", txtHabitation.Text, filebackration);
            //}
            //else if (!String.IsNullOrEmpty(hlbackrationcardfile.NavigateUrl))
            //{
            //    details.filebackration = hlbackrationcardfile.NavigateUrl;
            //}
            //else
            //{
            //    details.filebackration = "";
            //}
            ////
            //if (filehouse.HasFile)
            //{
            //    details.filehouse = SaveFile("HOUSE_FILE", txtHabitation.Text, filehouse);
            //}
            //else if (!String.IsNullOrEmpty(hlhousefile.NavigateUrl))
            //{
            //    details.filehouse = hlhousefile.NavigateUrl;
            //}
            //else
            //{
            //    details.filehouse = "";
            //}
            //if (filepettykiranashop.HasFile)
            //{
            //    details.filepettykiranashop = SaveFile("PETTY_KIRANA_FILE", txtHabitation.Text, filepettykiranashop);
            //}
            //else if (!String.IsNullOrEmpty(hlpettykiranashop.NavigateUrl))
            //{
            //    details.filepettykiranashop = hlpettykiranashop.NavigateUrl;
            //}
            //else
            //{
            //    details.filepettykiranashop = "";
            //}
            //if (filecattleshed.HasFile)
            //{
            //    details.filecattleshed = SaveFile("CATTLESHED_FILE", txtHabitation.Text, filecattleshed);
            //}
            //else if (!String.IsNullOrEmpty(hlcattleshedfile.NavigateUrl))
            //{
            //    details.filecattleshed = hlcattleshedfile.NavigateUrl;
            //}
            //else
            //{
            //    details.filecattleshed = "";
            //}
            ////
            //if (fileelectricityconsumer.HasFile)
            //{
            //    details.fileelectricityconsumer = SaveFile("ELECTRICITY_CONSUMER_NOFILE", txtHabitation.Text, fileelectricityconsumer);
            //}
            //else if (!String.IsNullOrEmpty(hlelectricityfile.NavigateUrl))
            //{
            //    details.fileelectricityconsumer = hlelectricityfile.NavigateUrl;
            //}
            //else
            //{
            //    details.fileelectricityconsumer = "";
            //}
            //if (filetoilets.HasFile)
            //{
            //    details.filetoilets = SaveFile("TOILETS_FILE", txtHabitation.Text, filetoilets);
            //}
            //else if (!String.IsNullOrEmpty(hltoiletfile.NavigateUrl))
            //{
            //    details.filetoilets = hltoiletfile.NavigateUrl;
            //}
            //else
            //{
            //    details.filetoilets = "";
            //}
            //if (filekitchen.HasFile)
            //{
            //    details.filekitchen = SaveFile("KITCHEN_FILE", txtHabitation.Text, filekitchen);
            //}
            //else if (!String.IsNullOrEmpty(hlkitchenfile.NavigateUrl))
            //{
            //    details.filekitchen = hlkitchenfile.NavigateUrl;
            //}
            //else
            //{
            //    details.filekitchen = "";
            //}
            ////
            //if (fileotheassets.HasFile)
            //{
            //    details.fileotheassets = SaveFile("ANYOTHER_ASSETS_FILE", txtHabitation.Text, fileotheassets);
            //}
            //else if (!String.IsNullOrEmpty(hlotherassetsfile.NavigateUrl))
            //{
            //    details.fileotheassets = hlotherassetsfile.NavigateUrl;
            //}
            //else
            //{
            //    details.fileotheassets = "";
            //}
            //if (filehousetaxassessmentnumber1.HasFile)
            //{
            //    details.filehousetaxassessmentnumber1 = SaveFile("HOUSE_TAX_ASSESSMENT_NOFILE", txtHabitation.Text, filehousetaxassessmentnumber1);
            //}
            //else if (!String.IsNullOrEmpty(hlhousetaxassessmentnumber1file.NavigateUrl))
            //{
            //    details.filehousetaxassessmentnumber1 = hlhousetaxassessmentnumber1file.NavigateUrl;
            //}
            //else
            //{
            //    details.filehousetaxassessmentnumber1 = "";
            //}
            //if (filepersonwithdisability.HasFile)
            //{
            //    details.filepersonwithdisability = SaveFile("PERSON_DESIBLITY_FILE", txtHabitation.Text, filepersonwithdisability);
            //}
            //else if (!String.IsNullOrEmpty(hlpersonwithdisabilityfile.NavigateUrl))
            //{
            //    details.filepersonwithdisability = hlpersonwithdisabilityfile.NavigateUrl;
            //}
            //else
            //{
            //    details.filepersonwithdisability = "";
            //}
            ////
            //if (filevoterid.HasFile)
            //{
            //    details.filevoterid = SaveFile("VOTERID_FILE", txtHabitation.Text, filevoterid);
            //}
            //else if (!String.IsNullOrEmpty(hlvoteridfile.NavigateUrl))
            //{
            //    details.filevoterid = hlvoteridfile.NavigateUrl;
            //}
            //else
            //{
            //    details.filevoterid = "";
            //}
            //if (filedrivinglicence.HasFile)
            //{
            //    details.filedrivinglicence = SaveFile("DRIVINGLICENCE_FILE", txtHabitation.Text, filedrivinglicence);
            //}
            //else if (!String.IsNullOrEmpty(hldrivinglicencefile.NavigateUrl))
            //{
            //    details.filedrivinglicence = hldrivinglicencefile.NavigateUrl;
            //}
            //else
            //{
            //    details.filedrivinglicence = "";
            //}
            //if (fileschooltc.HasFile)
            //{
            //    details.fileschooltc = SaveFile("SCHOOL_TC_FILE", txtHabitation.Text, fileschooltc);
            //}
            //else if (!String.IsNullOrEmpty(hlschooltcfile.NavigateUrl))
            //{
            //    details.fileschooltc = hlschooltcfile.NavigateUrl;
            //}
            //else
            //{
            //    details.fileschooltc = "";
            //}
            ////
            //if (filemarkslist.HasFile)
            //{
            //    details.filemarkslist = SaveFile("MARKS_LIST_FILE", txtHabitation.Text, filemarkslist);
            //}
            //else if (!String.IsNullOrEmpty(hlmarkslistfile.NavigateUrl))
            //{
            //    details.filemarkslist = hlmarkslistfile.NavigateUrl;
            //}
            //else
            //{
            //    details.filemarkslist = "";
            //}
            //if (filepancard.HasFile)
            //{
            //    details.filepancard = SaveFile("PANCARD_FILE", txtHabitation.Text, filepancard);
            //}
            //else if (!String.IsNullOrEmpty(hlpancardfile.NavigateUrl))
            //{
            //    details.filepancard = hlpancardfile.NavigateUrl;
            //}
            //else
            //{
            //    details.filepancard = "";
            //}
            //if (filepassport.HasFile)
            //{
            //    details.filepassport = SaveFile("PASSPORT_FILE", txtHabitation.Text, filepassport);
            //}
            //else if (!String.IsNullOrEmpty(hlpassportfile.NavigateUrl))
            //{
            //    details.filepassport = hlpassportfile.NavigateUrl;
            //}
            //else
            //{
            //    details.filepassport = "";
            //}
            ////
            //if (fileotherstudycertificate.HasFile)
            //{
            //    details.fileotherstudycertificate = SaveFile("OTHER_STUDY_CERTIFICATE_FILE", txtHabitation.Text, fileotherstudycertificate);
            //}
            //else if (!String.IsNullOrEmpty(hlotherstudycertificatefile.NavigateUrl))
            //{
            //    details.fileotherstudycertificate = hlotherstudycertificatefile.NavigateUrl;
            //}
            //else
            //{
            //    details.fileotherstudycertificate = "";
            //}
            //if (filemarriagecertificate.HasFile)
            //{
            //    details.filemarriagecertificate = SaveFile("MARRIAGE_CERTIFICATEIMG", txtHabitation.Text, filemarriagecertificate);
            //}
            //else if (!String.IsNullOrEmpty(hlmarriagecertificatefile.NavigateUrl))
            //{
            //    details.filemarriagecertificate = hlmarriagecertificatefile.NavigateUrl;
            //}
            //else
            //{
            //    details.filemarriagecertificate = "";
            //}
            //if (filecastecerificate.HasFile)
            //{
            //    details.filecastecerificate = SaveFile("CASTE_CERTIFICATE", txtHabitation.Text, filecastecerificate);
            //}
            //else if (!String.IsNullOrEmpty(hlcastecerificatefile.NavigateUrl))
            //{
            //    details.filecastecerificate = hlcastecerificatefile.NavigateUrl;
            //}
            //else
            //{
            //    details.filecastecerificate = "";
            //}
            ////
            //if (filebankcerificate.HasFile)
            //{
            //    details.filebankcerificate = SaveFile("BANK_CERTIFICATE", txtHabitation.Text, filebankcerificate);
            //}
            //else if (!String.IsNullOrEmpty(hlbankcerificatefile.NavigateUrl))
            //{
            //    details.filebankcerificate = hlbankcerificatefile.NavigateUrl;
            //}
            //else
            //{
            //    details.filebankcerificate = "";
            //}
            //if (filedeathcerificate.HasFile)
            //{
            //    details.filedeathcerificate = SaveFile("DEATH_CERTIFICATE", txtHabitation.Text, filedeathcerificate);
            //}
            //else if (!String.IsNullOrEmpty(hldeathcerificatefile.NavigateUrl))
            //{
            //    details.filedeathcerificate = hldeathcerificatefile.NavigateUrl;
            //}
            //else
            //{
            //    details.filedeathcerificate = "";
            //}

            //

            UsersBAL bal = new UsersBAL();
            DataTable dt = bal.submitDetails(details);


            if (dt.Rows.Count > 0)
            {
                string id = dt.Rows[0]["ID"].ToString();
               // string message = "";

                //if (id == "3")
                //{
                //    message = "Aadhaar Already Existed";
                //}
                //else if (id == "2")
                //{
                //    message = "An Error Occured while saving the details";
                //    ClearFields();
                //}
                //else
                //{
                //    message = "Details Submitted Successfully";
                //    ClearFields();
                //}

                if (id == "3")
                {
                    ClientScript.RegisterStartupScript(this.GetType(), "alertScript", "<script type='text/javascript'>Swal.fire('Success','Aadhaar Already Existed','success');</script>");

                    // ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Message", $"Message('Success','Aadhaar Already Existed','success');", true);
                }
                else if (id == "2")
                {
                    // ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Message", $"Message('Error','An Error Occured while saving the details','error');", true);
                    ClearFields();
                    ClientScript.RegisterStartupScript(this.GetType(), "alertScript", "<script type='text/javascript'>Swal.fire('Error','An Error Occured while saving the details','error');</script>");

                }
                else
                {
                    ClearFields();
                    //ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Message", $"Message('Success','Details Submitted Successfully','success');", true);
                    // ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Message", $"alert('Details Submitted Successfully')", true);
                    ClientScript.RegisterStartupScript(this.GetType(), "alertScript", "<script type='text/javascript'>Swal.fire('Success','Details Submitted Successfully','success');</script>");
                }


                //string alertType = (id == "1") ? "success" : "error";
                //ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Message",
                //    $"Message('{alertType.ToUpper()}', '{message}', '{alertType}');", true);
            }
            else
            {
                //ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Message",
                //    "Message('Error','Data Insertion Failed','error');", true);
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Message", "Message('Error','Failed to save the Details','error');", true);

            }

        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            string Url = "~/Views/SesV3/Browndatadashboardhabitationwise.aspx?" + QStringEncDecrypt.Encrypt("HHSNAME=" + txtHabitation.Text + "&distname=" + ddlDistict.SelectedItem.Text + "&mandal=" + ddlMandal.SelectedItem.Text);
            Response.Redirect(Url, true);
        }

        protected void ddlInAndOut_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (ddlInAndOut.SelectedValue == "OUT")
            {
                divOnlyForSCST.Visible = true;
                CalculateBenefits(null, null);
            }
            else
            {
                divOnlyForSCST.Visible = false;
                CalculateBenefits(null, null);
            }
        }

        public void chkeligibe(bool res)
        {
            if (res)
            {
                ddlBankAccount.Enabled = true;
                ddlNameoftheBank.Enabled = true;
                txtBranchName.Enabled = true;
                txtIFSCCode.Enabled = true;
                txtAccountNo.Enabled = true;
                ddlProvision.Enabled = true;
                ddlLandforLand.Enabled = true;
                txtLandSurveyNo.Enabled = true;
                txtLandExtent.Enabled = true;
                ddlDevelopped.Enabled = true;
                ddlAnnuity.Enabled = true;
                ddlSubsistance.Enabled = true;
                ddlAmountSCSTScheduled.Enabled = true;
                ddlTransportation.Enabled = true;
                ddlCattleShed.Enabled = true;
                ddlOnetimegrant.Enabled = true;
                ddlFishingRights.Enabled = true;
                ddlResettlement.Enabled = true;
                ddlStamp.Enabled = true;
                ddlInAndOut.Enabled = true;
                txtOnlyForSCST.Enabled = true;
                txtBenifits.Enabled = true;
                ddlProvisionFor.Enabled = true;
                txtColonyname.Enabled = true;
                txtPlotnbr.Enabled = true;
                txtamountreceive.Enabled = true;
            }
            else
            {
                ddlBankAccount.Enabled = false;
                ddlNameoftheBank.Enabled = false;
                txtBranchName.Enabled = false;
                txtIFSCCode.Enabled = false;
                txtAccountNo.Enabled = false;
                ddlProvision.Enabled = false;
                ddlLandforLand.Enabled = false;
                txtLandSurveyNo.Enabled = false;
                txtLandExtent.Enabled = false;
                ddlDevelopped.Enabled = false;
                ddlAnnuity.Enabled = false;
                ddlSubsistance.Enabled = false;
                ddlAmountSCSTScheduled.Enabled = false;
                ddlTransportation.Enabled = false;
                ddlCattleShed.Enabled = false;
                ddlOnetimegrant.Enabled = false;
                ddlFishingRights.Enabled = false;
                ddlResettlement.Enabled = false;
                ddlStamp.Enabled = false;
                ddlInAndOut.Enabled = false;
                txtOnlyForSCST.Enabled = false;
                txtBenifits.Enabled = false;
                ddlProvisionFor.Enabled = false;
                txtColonyname.Enabled = false;
                txtPlotnbr.Enabled = false;
                txtamountreceive.Enabled = false;
            }
        }

        protected void ddlEligible_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedValue = ddlEligible.SelectedValue;

            if (selectedValue == "1")
            {
                pnlbnkdetails.Visible = true;
                pnlsecsch.Visible = true;

            }
            else
            {
                pnlbnkdetails.Visible = false;
                pnlsecsch.Visible = false;

            }
        }

        //protected void ddlKiranaShop_SelectedIndexChanged(object sender, EventArgs e)
        //{

        //    if (ddlKiranaShop.SelectedValue == "Yes")
        //    {

        //        divpettykiranashop.Visible = true;
        //    }
        //    else
        //    {

        //        divpettykiranashop.Visible = false;
        //    }
        //}

        //protected void ddlPhysicallyHandicapped_SelectedIndexChanged(object sender, EventArgs e)
        //{

        //    if (ddlPhysicallyHandicapped.SelectedValue == "Yes")
        //    {

        //        divdisability.Visible = true;
        //    }
        //    else
        //    {

        //        divdisability.Visible = false;
        //    }
        //}

        public string SaveFile(string filetype, string habitation, FileUpload file)
        {
            try
            {

                string path = ConfigurationManager.AppSettings["APRRPackagesLMDPR"] + "\\" + "BrownDataRandRSchemesUploads" + "\\" + habitation + "/" + filetype;
                string FinalSavePath = string.Empty;
                string pathsave = string.Empty;
                string AccessPath = "https://elarrm.ap.gov.in/APRRPAKDOCS/";
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }

                string timestp = DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss");

                string fileName = string.Empty;
                if (file.FileName != "")
                {
                    fileName = Path.GetFileNameWithoutExtension(file.FileName);
                    fileName = Regex.Replace(fileName.Trim(), "[^A-Za-z0-9_. ]+", "");
                    String ret = habitation;
                    pathsave = path + "\\" + fileName + timestp + Path.GetExtension(file.FileName);
                    file.SaveAs(pathsave);
                    FinalSavePath = AccessPath + "/" + "BrownDataRandRSchemesUploads" + "/" + habitation + "/" + filetype + "/" + fileName + timestp + Path.GetExtension(file.FileName);
                }

                return FinalSavePath;
            }
            catch (Exception)
            {

                return "";
            }
        }

    }
}





