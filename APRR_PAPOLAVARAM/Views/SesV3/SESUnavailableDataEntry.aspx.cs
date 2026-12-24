using BAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Configuration;
using System.IO;
using APRR_PAPOLAVARAM.Utillities;
using System.Text.RegularExpressions;
using DAL;
using System.Globalization;

namespace APRR_PAPOLAVARAM.Views.SesV3
{
    public partial class SESUnavailableDataEntry : System.Web.UI.Page
    {
        sesDropdownBal obj = new sesDropdownBal();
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
                        string Hid = string.Empty;

                        if (path.Contains("ROWID"))
                        // if (path.Contains("ROWID") && path.Contains("ProjectName") && path.Contains("PNID"))
                        {
                            //string ID = "";
                            // string pid = "";
                            string[] QueryStringparameters = path.Split(new char[] { '&' });
                            if (QueryStringparameters != null)
                            {
                                RowId = QueryStringparameters[0].Split('=')[1].ToString().Trim();
                                //Hid = QueryStringparameters[].Split('=')[].ToString().Trim();
                                Session["RowID"] = RowId;
                                hdnHHSid.Value = Session["HouseID"].ToString();
                                hdnrowid.Value = RowId;
                                BindBanks();
                                BindLabels(Session["RowID"].ToString());
                                BindData(Session["RowID"].ToString());
                                BindRelations();
                                // projectName = QueryStringparameters[1].Split('=')[1].ToString().Trim();
                                // PNid = QueryStringparameters[2].Split('=')[1].ToString().Trim();
                                //hhpname.Value = projectName;
                                //hhpid.Value = PNid;
                            }
                        }
                        

                    }
                }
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
        protected void BindData(string rowid)
        {
            DataTable dt = obj.GetSesSurveyUnavailableData(rowid);
            try
            {
                if (dt.Rows.Count > 0)
                {
                    txthusbandname.Text = !String.IsNullOrEmpty(dt.Rows[0]["Husb_Nam_wit_Surname"].ToString()) ? dt.Rows[0]["Husb_Nam_wit_Surname"].ToString().Trim() : "";
                    txtwifename.Text = !String.IsNullOrEmpty(dt.Rows[0]["Wife_Name_wit_Mother_Surname"].ToString()) ? dt.Rows[0]["Wife_Name_wit_Mother_Surname"].ToString().Trim() : "";
                    txtMrgDate.Text = !String.IsNullOrEmpty(dt.Rows[0]["DateofMarriage"].ToString()) ? dt.Rows[0]["DateofMarriage"].ToString().Trim() : "";
                    txtRationNo.Text = !String.IsNullOrEmpty(dt.Rows[0]["Ration_cad_no"].ToString()) ? dt.Rows[0]["Ration_cad_no"].ToString().Trim() : "";
                    txtSnoPhotograph.Text = !String.IsNullOrEmpty(dt.Rows[0]["S_no_Record_Photo_tab"].ToString()) ? dt.Rows[0]["S_no_Record_Photo_tab"].ToString().Trim() : "";
                   // txtOfferForLand.Text = !String.IsNullOrEmpty(dt.Rows[0]["Offer_for_developed_lnd"].ToString()) ? dt.Rows[0]["Offer_for_developed_lnd"].ToString().Trim() : "";
                    txtRSRSurveyNo.Text = !String.IsNullOrEmpty(dt.Rows[0]["Land_for_land_surveyNo"].ToString()) ? dt.Rows[0]["Land_for_land_surveyNo"].ToString().Trim() : "";
                    txtExtent.Text = !String.IsNullOrEmpty(dt.Rows[0]["Land_for_land_Extent"].ToString()) ? dt.Rows[0]["Land_for_land_Extent"].ToString().Trim() : "";
                    txtVoterList.Text = !String.IsNullOrEmpty(dt.Rows[0]["Vouters_lst_partnm_grms_oth"].ToString()) ? dt.Rows[0]["Vouters_lst_partnm_grms_oth"].ToString().Trim() : "";
                    txtdateofbirth.Text = !String.IsNullOrEmpty(dt.Rows[0]["Date_Of_Birth"].ToString()) ? dt.Rows[0]["Date_Of_Birth"].ToString().Trim() : "";
                    txtpresentaddress.Text= !String.IsNullOrEmpty(dt.Rows[0]["OtherResidingAddress"].ToString()) ? dt.Rows[0]["OtherResidingAddress"].ToString().Trim() : "";
                    txtbankaccountnumber.Text= !String.IsNullOrEmpty(dt.Rows[0]["BANK_ACCOUNT"].ToString()) ? dt.Rows[0]["BANK_ACCOUNT"].ToString().Trim() : "";
                    txtifsccode.Text= !String.IsNullOrEmpty(dt.Rows[0]["IFSC"].ToString()) ? dt.Rows[0]["IFSC"].ToString().Trim() : "";
                    txtbankbranch.Text= !String.IsNullOrEmpty(dt.Rows[0]["NAME_OF_BANK_BRANCH"].ToString()) ? dt.Rows[0]["NAME_OF_BANK_BRANCH"].ToString().Trim() : "";
                    if (!string.IsNullOrEmpty(dt.Rows[0]["Provisn_of_Housing_Unit_Displacemnt"].ToString()))
                    {
                        ddlProvisionOfHousingUnits.ClearSelection();
                        ddlProvisionOfHousingUnits.Items.FindByText(dt.Rows[0]["Provisn_of_Housing_Unit_Displacemnt"].ToString().Trim()).Selected = true;
                    }
                    if (!string.IsNullOrEmpty(dt.Rows[0]["LandForLand"].ToString()))
                    {
                        ddllandforland.ClearSelection();
                        ddllandforland.Items.FindByValue(dt.Rows[0]["LandForLand"].ToString().Trim()).Selected = true;
                    }
                    else
                    {

                    }
                    if (!string.IsNullOrEmpty(dt.Rows[0]["NAME_OF_BANK"].ToString()))
                    {
                        ddlbank.ClearSelection();
                        ddlbank.Items.FindByValue(dt.Rows[0]["NAME_OF_BANK"].ToString().Trim()).Selected = true;
                    }
                    if (!string.IsNullOrEmpty(dt.Rows[0]["Offer_for_developed_lnd"].ToString()))
                    {
                        ddlofferforland.ClearSelection();
                        ddlofferforland.Items.FindByValue(dt.Rows[0]["Offer_for_developed_lnd"].ToString().Trim()).Selected = true;
                    }
                    if (!String.IsNullOrEmpty(dt.Rows[0]["APL_BPL"].ToString()))
                    {
                        if (dt.Rows[0]["APL_BPL"].ToString() == "APL")
                            ddlAPLBPL.SelectedValue = "1";
                        else if (dt.Rows[0]["APL_BPL"].ToString() == "BPL")
                            ddlAPLBPL.SelectedValue = "2";
                        else
                            ddlAPLBPL.SelectedValue = "0";
                    }
                    else
                        ddlAPLBPL.SelectedValue = "0";
                    if (!String.IsNullOrEmpty(dt.Rows[0]["Wet_Name_inclded_Rationcrd_not"].ToString()))
                    {
                        if (dt.Rows[0]["Wet_Name_inclded_Rationcrd_not"].ToString() == "Yes")
                            ddlNameinRationCard.SelectedValue = "Yes";
                        else if (dt.Rows[0]["Wet_Name_inclded_Rationcrd_not"].ToString() == "No")
                            ddlNameinRationCard.SelectedValue = "No";
                        else
                            ddlNameinRationCard.SelectedValue = "0";
                    }
                    else
                        ddlNameinRationCard.SelectedValue = "0";
                    if (!String.IsNullOrEmpty(dt.Rows[0]["If_Name_in_other_ration_crd"].ToString()))
                    {
                        if (dt.Rows[0]["If_Name_in_other_ration_crd"].ToString() == "Yes")
                            ddlRationCard.SelectedValue = "Yes";
                        else if (dt.Rows[0]["If_Name_in_other_ration_crd"].ToString() == "No")
                            ddlRationCard.SelectedValue = "No";
                        else
                            ddlRationCard.SelectedValue = "0";
                    }
                    else
                        ddlRationCard.SelectedValue = "0";
                    if (!String.IsNullOrEmpty(dt.Rows[0]["Wet_Member_REG_Co_Op_Fs_Scty"].ToString()))
                    {
                        if (dt.Rows[0]["Wet_Member_REG_Co_Op_Fs_Scty"].ToString() == "Yes")
                            ddlRegisteredCoopFishing.SelectedValue = "Yes";
                        else if (dt.Rows[0]["Wet_Member_REG_Co_Op_Fs_Scty"].ToString() == "No")
                            ddlRegisteredCoopFishing.SelectedValue = "No";
                        else
                            ddlRegisteredCoopFishing.SelectedValue = "0";
                    }
                    else
                        ddlRegisteredCoopFishing.SelectedValue = "0";
                    if (!String.IsNullOrEmpty(dt.Rows[0]["Wet_BankAcc_Opertn"].ToString()))
                    {
                        if (dt.Rows[0]["Wet_BankAcc_Opertn"].ToString() == "Yes")
                            ddlBankAcc.SelectedValue = "Yes";
                        else if (dt.Rows[0]["Wet_BankAcc_Opertn"].ToString() == "No")
                            ddlBankAcc.SelectedValue = "No";
                        else
                            ddlBankAcc.SelectedItem.Value = "0";
                    }
                    else
                        ddlBankAcc.SelectedItem.Value = "0";
                    //if (!String.IsNullOrEmpty(dt.Rows[0]["Wet_Cattleshed_existng_Hous_prems"].ToString()))
                    //{
                    //    if (dt.Rows[0]["Wet_Cattleshed_existng_Hous_prems"].ToString() == "Yes")
                    //        ddlCattleShed.SelectedValue = "Yes";
                    //    else if (dt.Rows[0]["Wet_Cattleshed_existng_Hous_prems"].ToString() == "No")
                    //        ddlCattleShed.SelectedValue = "No";
                    //    else
                    //        ddlCattleShed.SelectedValue = "0";
                    //}
                    //else
                    //    ddlCattleShed.SelectedValue = "0";

                    if (dt.Rows[0]["CATTLSEHED"].ToString() == "No")
                    {
                        txtCattleSheddetails.Enabled = false;
                        txtCattleSheddetails.Text = "NA";
                    }
                    else
                    {
                        txtCattleSheddetails.Enabled = true;
                        txtCattleSheddetails.Text = dt.Rows[0]["Wet_Cattleshed_existng_Hous_prems"].ToString();
                    }
                  
                    if (!String.IsNullOrEmpty(dt.Rows[0]["Wet_PDF_Major_SOn_Daughtr"].ToString()))
                    {
                        if (dt.Rows[0]["Wet_PDF_Major_SOn_Daughtr"].ToString() == "Small Farmer")
                            ddlPDF.SelectedValue = "1";
                        else if (dt.Rows[0]["Wet_PDF_Major_SOn_Daughtr"].ToString() == "Marginal Farmer")
                            ddlPDF.SelectedValue = "2";
                        else if (dt.Rows[0]["Wet_PDF_Major_SOn_Daughtr"].ToString() == "Big Farmer")
                            ddlPDF.SelectedValue = "3";
                        else if (dt.Rows[0]["Wet_PDF_Major_SOn_Daughtr"].ToString() == "Land Less")
                            ddlPDF.SelectedValue = "4";
                        else
                            ddlPDF.SelectedValue = "0";
                    }
                    else
                        ddlPDF.SelectedValue = "0";
                    if (!String.IsNullOrEmpty(dt.Rows[0]["Details_of_Schol_Rec"].ToString()))
                    {
                        if (dt.Rows[0]["Details_of_Schol_Rec"].ToString() == "SSC")
                            ddlSSC_TC.SelectedValue = "1";
                        else if (dt.Rows[0]["Details_of_Schol_Rec"].ToString() == "TC")
                            ddlSSC_TC.SelectedValue = "2";
                        else if (dt.Rows[0]["Details_of_Schol_Rec"].ToString() == "Illiterate")  
                            ddlSSC_TC.SelectedValue = "3";
                    }
                    else
                        ddlSSC_TC.SelectedValue = "0";
                    if (dt.Rows[0]["Details_of_Schol_Rec"].ToString() == "SSC" || dt.Rows[0]["Details_of_Schol_Rec"].ToString() == "TC")
                    {
                        divDob.Visible = true;
                        divSup_doc.Visible = true;
                        divillterate.Visible = false;
                    }
                    else if (dt.Rows[0]["Details_of_Schol_Rec"].ToString() == "Illiterate")
                    {
                        divDob.Visible = true;
                        divSup_doc.Visible = true;
                        divillterate.Visible = true;
                        if (dt.Rows[0]["Details_of_Schol_Rec_illiterate"].ToString() == "Voter ID")
                        {
                            ddldobproofillterate.SelectedValue = "1";
                        }
                        else if (dt.Rows[0]["Details_of_Schol_Rec_illiterate"].ToString() == "Ration Card")
                        {
                            ddldobproofillterate.SelectedValue = "2";
                        }
                        else
                        {
                            ddldobproofillterate.SelectedValue = "0";
                        }
                    }
                    else
                    {
                        divDob.Visible = false;
                        divSup_doc.Visible = false;
                        divillterate.Visible = false;
                    }
                    BindRelations();
                    if (!String.IsNullOrEmpty(dt.Rows[0]["Relation"].ToString()))
                    {
                        ddlRelation.SelectedValue = dt.Rows[0]["Relation"].ToString();
                    }

                    string filePathFromDB = dt.Rows[0]["Supporting_Doc"].ToString();
                    if (!String.IsNullOrEmpty(filePathFromDB))
                    {
                        hdnFilePath.Value = filePathFromDB;
                    }
                    else
                    {
                        hdnFilePath.Value = "";
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        protected void BindLabels(string rid)
        {
            
            DataTable dt = obj.GetFamilyDetails(rid);
            try
            {
                if (dt.Rows.Count > 0)
                {
                    lblhhsid.InnerText = dt.Rows[0]["HOUSEHOLD_ID"].ToString();
                    lblmembername.InnerText = dt.Rows[0]["Name"].ToString();
                    lblmemberrelationwithhead.InnerText = dt.Rows[0]["RELATIONDESC"].ToString();//RELATIONDESC
                }
            }
            catch(Exception ex)
            {
                throw ex;
            }
            }
        private void BindRelations()
        {
            sesDropdownBal obj = new sesDropdownBal();
            DataTable dt = obj.GetRelations();
            ddlRelation.Items.Clear();
            try
            {
                if (dt.Rows.Count > 0)
                {
                    ddlRelation.DataSource = dt;
                    ddlRelation.DataTextField = "RelationDesc"; // DistID	DistName
                    ddlRelation.DataValueField = "RelationID";
                    ddlRelation.DataBind();
                }

                ddlRelation.Items.Insert(0, new ListItem("select", "0"));
            }
            catch (Exception ex)
            {

                ex.Message.ToString();
            }


        }
        //protected void ddlSSC_TC_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //   if(ddlSSC_TC.SelectedItem.Text=="SSC")
        //    {
        //        divDob.Visible = true;
        //        divSup_doc.Visible = true;
        //        lblDoB.InnerText = "Date Of Birth as per SSC";                
        //    }
        //    else if (ddlSSC_TC.SelectedItem.Text == "TC")
        //    {
        //        divDob.Visible = true;
        //        divSup_doc.Visible = true;
        //        lblDoB.InnerText = "Date Of Birth as per TC";                
        //    }
        //    else
        //    {
        //        divDob.Visible = false;
        //        divSup_doc.Visible = false;
        //    }
        //}

        //protected void ddlRationCard_SelectedIndexChanged1(object sender, EventArgs e)
        //{
        //    if(ddlRationCard.SelectedItem.Text=="Yes")
        //    {
        //        divRationNo.Visible = true;
        //        divrelation.Visible = true;
        //    }
        //    else if(ddlRationCard.SelectedItem.Text == "No")
        //    {
        //        divRationNo.Visible = false;
        //        divrelation.Visible = false;
        //    }
        //}

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
            UsersBAL objbal = new UsersBAL();
            SESUnavailableParams obj = new SESUnavailableParams();
            string colid = string.Empty;
            if (ddlSSC_TC.SelectedItem.Text == "SSC")
            {
                colid = hdnColIdSSC.Value;
            }
            else if (ddlSSC_TC.SelectedItem.Text == "TC")
            {
                colid = hdnColIdTC.Value;
            }
            else if (ddlSSC_TC.SelectedItem.Text == "Illiterate")
            {
                if (ddldobproofillterate.SelectedItem.Text== "Voter ID")
                {
                    colid = hdnColIdillterate.Value;
                }
                else if (ddldobproofillterate.SelectedItem.Text == "Ration Card")
                {
                    colid = hdnColIdrationcard.Value;
                }
                else
                {
                    colid = "";
                }

            }
            else
            {
                colid = "";
            }
            string filepath = SaveFile(fupSSC_TC, colid);
            obj.ROWID = hdnrowid.Value;
            obj.Husb_Nam_wit_Surname = txthusbandname.Text;
            obj.Wife_Name_wit_Mother_Surname = txtwifename.Text;
            if (ddlSSC_TC.SelectedValue == "0" || ddlSSC_TC.SelectedItem.Text == "Select")
            {
                obj.Details_of_Schol_Rec = "";
            }
            else
            {
                obj.Details_of_Schol_Rec = ddlSSC_TC.SelectedItem.Text;
            }
            if (ddlSSC_TC.SelectedValue == "3")
            {
                if (ddldobproofillterate.SelectedValue=="0" || ddldobproofillterate.SelectedItem.Text == "Select")
                {
                    obj.Details_of_Schol_Rec_illiterate = "";
                }
                else
                {
                    obj.Details_of_Schol_Rec_illiterate = ddldobproofillterate.SelectedItem.Text;
                }
            }
            else
            {
                obj.Details_of_Schol_Rec_illiterate = "";
            }
            string inputDob = txtdateofbirth.Text;
            if (inputDob == "")
            {
                obj.Date_Of_Birth = "";
            }
            else
            {
                DateTime parsedDob = DateTime.ParseExact(inputDob, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                string formattedDob = parsedDob.ToString("yyyy-MM-dd");
                obj.Date_Of_Birth = formattedDob;
            }
            string inputMrg = txtMrgDate.Text;
            if (inputMrg == "")
            {
                obj.Date_Of_Marriage = "";
            }
            else
            {
                DateTime parsedMrg = DateTime.ParseExact(inputMrg, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                string formattedMrg = parsedMrg.ToString("yyyy-MM-dd");
                obj.Date_Of_Marriage = formattedMrg;
            }

            if (ddlRegisteredCoopFishing.SelectedValue == "0" || ddlRegisteredCoopFishing.SelectedItem.Text == "Select")
            {
                obj.Wet_Member_REG_Co_Op_Fs_Scty = "";
            }
            else
            {
                obj.Wet_Member_REG_Co_Op_Fs_Scty = ddlRegisteredCoopFishing.SelectedItem.Text;
            }
            if (ddlAPLBPL.SelectedValue == "0" || ddlAPLBPL.SelectedItem.Text == "Select")
            {
                obj.APL_BPL = "";
            }
            else
            {
                obj.APL_BPL = ddlAPLBPL.SelectedItem.Text;
            }

            if (ddlNameinRationCard.SelectedValue == "0" || ddlNameinRationCard.SelectedItem.Text == "Select")
            {
                obj.Wet_Name_inclded_Rationcrd_not = "";
            }
            else
            {
                obj.Wet_Name_inclded_Rationcrd_not = ddlNameinRationCard.Text;
            }
            if (ddlRationCard.SelectedValue == "0" || ddlRationCard.SelectedItem.Text == "Select")
            {
                obj.If_Name_in_other_ration_crd = "";
            }
            else
            {
                obj.If_Name_in_other_ration_crd = ddlRationCard.SelectedItem.Text;
            }
            obj.Ration_cad_no = txtRationNo.Text;
            obj.S_no_Record_Photo_tab = txtSnoPhotograph.Text;
            if (ddlRelation.SelectedValue == "0" || ddlRelation.SelectedItem.Text == "Select")
            {
                obj.Relation = "";
            }
            else
            {
                obj.Relation = ddlRelation.SelectedItem.Value;
            }
            obj.Offer_for_developed_lnd = ddlofferforland.SelectedValue.ToString();
            if (ddlBankAcc.SelectedValue == "0" || ddlBankAcc.SelectedItem.Text == "Select")
            {
                obj.Wet_BankAcc_Opertn = "";
            }
            else
            {
                obj.Wet_BankAcc_Opertn = ddlBankAcc.SelectedItem.Text;
            }
            if (ddlProvisionOfHousingUnits.SelectedValue == "0" || ddlProvisionOfHousingUnits.SelectedItem.Text == "Select")
            {
                obj.Provisn_of_Housing_Unit_Displacemnt = "";
            }
            else
            {
                obj.Provisn_of_Housing_Unit_Displacemnt = ddlProvisionOfHousingUnits.SelectedItem.Text;
            }
            obj.Land_for_land_surveyNo = txtRSRSurveyNo.Text;
            obj.Land_for_land_Extent = txtExtent.Text;
            if (txtCattleSheddetails.Text=="NA")
            {
                obj.Wet_Cattleshed_existng_Hous_prems = "No";
            }
            else
            {
                obj.Wet_Cattleshed_existng_Hous_prems = txtCattleSheddetails.Text;
            }
            if (ddlPDF.SelectedValue == "0" || ddlPDF.SelectedItem.Text == "Select")
            {
                obj.Wet_PDF_Major_SOn_Daughtr = "";
            }
            else
            {
                obj.Wet_PDF_Major_SOn_Daughtr = ddlPDF.SelectedItem.Text;
            }
            obj.Vouters_lst_partnm_grms_oth = txtVoterList.Text;
            obj.Present_address = txtpresentaddress.Text;
            //if(filepath !="")
            //{
            //    obj.Supporting_Doc = filepath;
            //}
            //else
            if (filepath == "" && hdnFilePath.Value != "")
            {
                obj.Supporting_Doc = hdnFilePath.Value;
            }
            else
            {
                obj.Supporting_Doc = filepath;
            }
            obj.BankName = ddlbank.SelectedValue.ToString();
            obj.BranchName = txtbankbranch.Text;
            obj.Ifsc = txtifsccode.Text;
            obj.BankAccountno = txtbankaccountnumber.Text;
            obj.Updated_userID = portalUser.UserID;
            obj.LandForLand = ddllandforland.SelectedValue.ToString();
            obj.Flag = "Y";
            try
            {
                DataTable dt = objbal.SubmitUnavailableData(obj);
                if(dt.Rows[0]["ID"].ToString()=="1")
                {                   
                    ClientScript.RegisterStartupScript(this.GetType(), "alert", "showAlertAndReload();", true);                                        
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "script", "alert('Failed to Update!')", true);
                    //Failed to submit
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        public string SaveFile(FileUpload file,string colId)
        {
            try
            {
                string path = ConfigurationManager.AppSettings["APRRPackagesDocs"] + "\\" + hdnHHSid.Value + "\\" + hdnrowid.Value + "\\" + colId;
                string FinalSavePath = string.Empty;
                string pathsave = string.Empty;
                string AccessPath = "https://elarrm.ap.gov.in/APRRPAKDOCS/HHSDocuments";
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }
                string[] filepaths = Directory.GetFiles(path);

                int filecount = filepaths.Length + 1;
                string fileName = string.Empty;
                //string extension = "";
                if (file.FileName != "")
                {                    
                        fileName = Path.GetFileNameWithoutExtension(file.FileName);
                        fileName = Regex.Replace(fileName.Trim(), "[^A-Za-z0-9_. ]+", "");
                        String ret = colId;
                        pathsave = path + "\\" + ret + "_" + filecount.ToString() + Path.GetExtension(file.FileName);
                        file.SaveAs(pathsave);
                        FinalSavePath = AccessPath + "/" + hdnHHSid.Value + "/" + hdnrowid.Value + "/" + colId + "/" + colId + "_" + filecount.ToString() + Path.GetExtension(file.FileName);                    
                }

                return FinalSavePath;
            }
            catch (Exception)
            {

                return "";
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            Session["HouseID"] = hdnHHSid.Value;
            Response.Redirect("~/Views/SesV3/SESUnavailableDataEntry.aspx?" + QStringEncDecrypt.Encrypt("ROWID=" + Session["RowID"].ToString()));
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            //string rowid = Session["RowID"].ToString();
            //string hhsid = Session["HHSID"].ToString();

            //string sesprojectname = hhpname.Value;
            //string sespid = hhpid.Value;
            //Response.Redirect("~/Views/SesV2/HHSfamilyConformation.aspx?" + QStringEncDecrypt.Encrypt("HHSID=" + HHSID + "&ProjectName=" + sesprojectname + "&PNID=" + sespid));
            Response.Redirect("~/Views/SesV3/HHSfamilyConformation_V3.aspx?" + QStringEncDecrypt.Encrypt("ROWID=" + Session["RowID"].ToString()));
            //Response.Redirect("HHSfamilyConformation_V3.aspx?" + QStringEncDecrypt.Encrypt("HHSID=" + Session["HouseID"].ToString()));
        }
        protected void ddlSSC_TC_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlSSC_TC.SelectedValue == "1")
            {
                divillterate.Visible = false;
                divDob.Visible = true;
                divSup_doc.Visible = true;
                lblDoB.InnerText = "Date Of Birth As Per SSC";
            }
            else if (ddlSSC_TC.SelectedValue == "2")
            {
                divillterate.Visible = false;
                divDob.Visible = true;
                divSup_doc.Visible = true;
                lblDoB.InnerText = "Date Of Birth As Per TC";
            }
         else if(ddlSSC_TC.SelectedValue=="3")
            {
                divillterate.Visible = true;
                divDob.Visible = false;
                divSup_doc.Visible = false;
            }
        }

        protected void ddldobproofillterate_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlSSC_TC.SelectedValue == "3" && ddldobproofillterate.SelectedValue!="0")
            {
                if (ddldobproofillterate.SelectedValue=="1")
                {
                    divDob.Visible = true;
                    divSup_doc.Visible = true;
                    lblDoB.InnerText = "Date Of Birth As Per Voter ID";
                }
                else if (ddldobproofillterate.SelectedValue == "2")
                {
                    divDob.Visible = true;
                    divSup_doc.Visible = true;
                    lblDoB.InnerText = "Date Of Birth As Per Ration Card";
                }
                else
                {
                    divDob.Visible = false;
                    divSup_doc.Visible = false;
                }
            }
            else
            {
                divDob.Visible = false;
                divSup_doc.Visible = false;
            }
        }

        protected void ddllandforland_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddllandforland.SelectedValue.ToString()!="0")
            {
                if (ddllandforland.SelectedValue.ToString()=="3" || ddllandforland.SelectedValue.ToString() == "4" || ddllandforland.SelectedValue.ToString() == "2")
                {
                    txtRSRSurveyNo.Text = "NA";
                    txtExtent.Text = "NA";
                    txtRSRSurveyNo.Enabled = false;
                    txtExtent.Enabled = false;
                }
                else
                {
                    txtRSRSurveyNo.Text = "";
                    txtExtent.Text = "";
                    txtRSRSurveyNo.Enabled = true;
                    txtExtent.Enabled = true;
                }
            }
            else
            {
                txtRSRSurveyNo.Text = "";
                txtExtent.Text = "";
                txtRSRSurveyNo.Enabled = true;
                txtExtent.Enabled = true;
            }
        }
    }
}