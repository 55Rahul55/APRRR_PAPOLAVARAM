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
    public partial class HHSpetitionInvitation : System.Web.UI.Page
    {
        sesDropdownBal objbal = new sesDropdownBal();
        
        protected void Page_Load(object sender, EventArgs e)
        {
            UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];


            if (portalUser != null)
            {
                string createdby = portalUser.UserID.ToString();
                hdnCreatedby.Value = createdby;
            }
            if (!IsPostBack)
            {
                BindFamilyRelations();
                BindHabitations();
                Seqnumber();
                divFamily.Visible = false;
               
            }
        }
        public void Seqnumber()
        {
            try
            {
                UsersBAL objbal = new UsersBAL();
                DataTable dt = new DataTable();
                dt = objbal.GetpetSequenceNumber();
                string mid = dt.Rows[0]["SEQNO"].ToString();
                string seqno = "PET" + mid.ToString().PadLeft(7, '0');
                hdnpetition.Value = seqno;
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        #region BindData
        public void BindFamilyRelations()
        {
            try
            {
                DataTable dtfamilyrelations = new DataTable();
                dtfamilyrelations = objbal.GetRelations();
                for (int i = 0; i < dtfamilyrelations.Rows.Count; i++)
                {
                    DataRow dr = dtfamilyrelations.Rows[i];
                    if (dr["RelationID"].ToString() == "18")
                    {
                        dr.Delete();
                    }
                }
                dtfamilyrelations.AcceptChanges();
                if (dtfamilyrelations.Rows.Count > 0)
                {
                    ddlrelation.DataSource = dtfamilyrelations;
                    ddlrelation.DataTextField = "RelationDesc"; //SachivalayamID SachivalayamName
                    ddlrelation.DataValueField = "RelationID";
                    ddlrelation.DataBind();
                }
                ddlrelation.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "00"));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public void BindHabitations()
        {
            try
            {
                DataTable dtfamilyrelations = new DataTable();
                dtfamilyrelations = objbal.GetHabitations();
                if (dtfamilyrelations.Rows.Count > 0)
                {
                    ddlhabitation.DataSource = dtfamilyrelations;
                    ddlhabitation.DataTextField = "HABITATION_NAME"; //SachivalayamID SachivalayamName
                    ddlhabitation.DataValueField = "HABITATION_ID";
                    ddlhabitation.DataBind();
                }
                ddlhabitation.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "00"));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        protected void ddlhabitation_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindCluster();
        }
        public void BindCluster()
        {
            try
            {
                DataTable dtfamilyrelations = new DataTable();
                dtfamilyrelations = objbal.GetCluster(ddlhabitation.SelectedValue.ToString());
                if (dtfamilyrelations.Rows.Count > 0)
                {
                    ddlcluster.DataSource = dtfamilyrelations;
                    ddlcluster.DataTextField = "CLUSTER_ID"; //SachivalayamID SachivalayamName
                    ddlcluster.DataValueField = "CLUSTER_ID";
                    ddlcluster.DataBind();
                }
                ddlcluster.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "00"));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region PostBack Events
        protected void btnadd_Click(object sender, EventArgs e)
        {

            string FamilyMemberName = txtfammemname.Text;
            if (string.IsNullOrEmpty(FamilyMemberName))
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "EmptyNumberAlert", "Message('Error','Please Enter Family Member Name.','error');", true);
                return;
            }
            string FamilyMemberAadhar = txtfammemaadhar.Text;
            if (string.IsNullOrEmpty(FamilyMemberAadhar))
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "EmptyNumberAlert", "Message('Error','Please Enter Family Member Aadhar.','error');", true);
                return;
            }
            if (FamilyMemberAadhar.Length < 12)
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "InvalidNumberAlert", "Message('Error','Please ENter 12 Digits Aadhar.','error');", true);
                return;
            }
            Regex regex = new Regex("^[0-9]+$");
            if (!regex.IsMatch(FamilyMemberAadhar))
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "InvalidNumberAlert", "Message('Error','Invalid Aadhar Number.','error');", true);
                return;
            }


            if (ddlrelation.SelectedValue == "00")
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "EmptyNumberAlert", "Message('Error','Please Select Relation to Head of the Family Member.','error');", true);
                return;
            }


            if (txtfammemname.Text != string.Empty && txtfammemaadhar.Text != string.Empty && ddlrelation.SelectedValue != "")
            {
                UsersBAL obj = new UsersBAL();
                DataSet dtPetition = obj.GetCheckfamilyPetition(txthhsid.Text);
                bool isduplicate = false; // check for duplicate aadhar
                for (int row = 0; row < familydetgrid.Rows.Count; row++)
                {
                    if (txtfammemaadhar.Text == familydetgrid.Rows[row].Cells[1].Text)
                    {
                        isduplicate = true;
                        break;
                    }
                }

                DataTable dt1 = dtPetition.Tables[1];

                if (dt1.Rows.Count > 0)
                {
                    for (int i = 0; i < dt1.Rows.Count; i++)
                    {
                        if (txtfammemaadhar.Text == dt1.Rows[i]["AADHAR"].ToString())
                        {
                            isduplicate = true;
                            break;
                        }

                    }
                }
                if (dtPetition.Tables[0].Rows.Count > 0)
                {
                    if (txtfammemaadhar.Text == dtPetition.Tables[0].Rows[0]["AADHAR"].ToString())
                    {
                        //ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "EmptyNumberAlert", "Message('Error','Aadhar Number Already Exists for Family Head!','error');", true);
                        //return;
                        isduplicate = true;
                    }
                }
                

                if (isduplicate)
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "EmptyNumberAlert", "Message('Error','Aadhar Number Already Exists !','error');", true);
                    return;
                }
                else
                {
                    DataTable dt = new DataTable();
                    dt.Columns.Add("Family Members Name");
                    dt.Columns.Add("Family Member Aadhar");
                    dt.Columns.Add("RelationtoHeadofFamilyMember");
                    dt.Columns.Add("RelationtoHeadValue");
                    for (int row = 0; row < familydetgrid.Rows.Count; row++)
                    {
                        DataRow dr = dt.NewRow();
                        dr[0] = familydetgrid.Rows[row].Cells[0].Text;
                        dr[1] = familydetgrid.Rows[row].Cells[1].Text;
                        dr[2] = (familydetgrid.Rows[row].FindControl("lblHeadRelationText") as Label).Text;
                        dr[3] = (familydetgrid.Rows[row].FindControl("hdnrelation") as HiddenField).Value;
                        dt.Rows.Add(dr);
                    }
                    dt.Rows.Add(txtfammemname.Text, txtfammemaadhar.Text, ddlrelation.SelectedItem.Text, ddlrelation.SelectedItem.Value);
                    familydetgrid.DataSource = dt;
                    familydetgrid.DataBind();
                    divfamilydetails.Visible = true;
                    txtfammemname.Text = string.Empty;
                    txtfammemaadhar.Text = string.Empty;
                    ddlrelation.SelectedValue = "00";
                    
                }
            }
        }
        protected void btnsave_Click(object sender, EventArgs e)
        {
            try
            {
                if (rblfamily.SelectedValue == "1")
                {
                    UsersBAL obj = new UsersBAL();
                    DataTable dt = obj.Get_Petition_Invitation_Details("0");
                    if (dt.Rows.Count > 0)
                    {
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            if (txthhsid.Text == dt.Rows[i]["Petition_HHSID"].ToString())
                            {
                                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "EmptyNumberAlert", "Message('Error','HouseHold ID Already Exists !','error');", true);
                                return;
                            }

                        }
                    }
                }
                else
                {

                }
                UsersBAL balobj = new UsersBAL();
                PetitionInvitation objptsave = new PetitionInvitation();
                PetitionHeadMemberDetails objphmsave = new PetitionHeadMemberDetails();

                #region validations
                if (ddlhabitation.SelectedValue == "00")
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "EmptyNumberAlert", "Message('Error','Please Select Habitation.','error');", true);
                    return;
                }
                if (ddlcluster.SelectedValue == "00")
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "EmptyNumberAlert", "Message('Error','Please Select Cluster.','error');", true);
                    return;
                }

                string hhsid = txthhsid.Text;
                if (string.IsNullOrEmpty(hhsid))
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "EmptyNumberAlert", "Message('Error','Please Enter HHSID.','error');", true);
                    return;
                }
                string aadhar = txtaadhar.Text;
                if (string.IsNullOrEmpty(aadhar))
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "EmptyNumberAlert", "Message('Error','Please Enter Family Head Aadhar.','error');", true);
                    return;
                }
                Regex regex = new Regex("^[0-9]+$");
                if (!regex.IsMatch(aadhar))
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "InvalidNumberAlert", "Message('Error','Invalid Aadhar Number.','error');", true);
                    return;
                }
                string name = txtname.Text;
                if (string.IsNullOrEmpty(name))
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "EmptyNumberAlert", "Message('Error','Please Enter Family Head Name.','error');", true);
                    return;
                }

                if (familydetgrid.Rows.Count == 0)
                {
                    //string FamilyMemberName = txtfammemname.Text;
                    //string FamilyMemberAadhar = txtfammemaadhar.Text;

                    //if (string.IsNullOrEmpty(FamilyMemberName))
                    //{
                    //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "EmptyNumberAlert", "Message('Error','Please Enter Family Member Details.','error');", true);
                    //    return;
                    //}

                    //if (string.IsNullOrEmpty(FamilyMemberAadhar))
                    //{
                    //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "EmptyNumberAlert", "Message('Error','Please Enter Family Member Aadhar.','error');", true);
                    //    return;
                    //}
                    //Regex regexx = new Regex("^[0-9]+$");
                    //if (!regexx.IsMatch(FamilyMemberAadhar))
                    //{
                    //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "InvalidNumberAlert", "Message('Error','Invalid Aadhar Number.','error');", true);
                    //    return;
                    //}

                    //if (ddlrelation.SelectedValue == "00")
                    //{
                    //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "EmptyNumberAlert", "Message('Error','Please Select Relation to Head of the Family Member.','error');", true);
                    //    return;
                    //}

                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "EmptyNumberAlert", "Message('Error','Please Add  Family Member Details.','error');", true);
                    return;
                }
                #endregion

                string FinalSavePath = string.Empty;
                if (txtAttach.HasFile)
                {
                    string fileextension = Path.GetExtension(txtAttach.FileName);
                    long filesize = txtAttach.PostedFile.ContentLength;
                    if (fileextension.ToLower() != ".pdf")
                    {
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error','Please Upload PDF File','error');", true);
                        return;
                    }
                    if (filesize > (3 * 1024 * 1024))
                    {
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error','Supporting File Size Should be Less Than or Equal to 3MB','error');", true);
                        return;
                    }
                    try
                    {
                        string path = ConfigurationManager.AppSettings["APRRPackagesDocs"] + "\\" + hhsId.Value + "\\HHS_Petition";
                        string pathsave = string.Empty;
                        string AccessPath = "https://elarrm.ap.gov.in/APRRPAKDOCS/HHSDocuments";
                        //https://uat-apcrda.aptonline.in:8443/APRR_PAPOLAVARAMPAKDOCS/222/55/55.jpg  //rowID/AAdhar(column ID)/filename(columnID.jpg)
                        if (!Directory.Exists(path))
                        {
                            Directory.CreateDirectory(path);
                        }
                        string[] filepaths = Directory.GetFiles(path);
                        //@"E://APRR_PAPOLAVARAMPackages"
                        int filecount = filepaths.Length + 1;
                        string fileName = string.Empty;
                        if (txtAttach.FileName != "")
                        {
                            fileName = Path.GetFileNameWithoutExtension(txtAttach.FileName);
                            //String ret = Regex.Replace(fileName.Trim(), "[^A-Za-z0-9_. ]+", "");
                            string ret = "HHS_Petition";
                            pathsave = path + "\\" + ret + "_" + filecount.ToString() + Path.GetExtension(txtAttach.FileName);
                            txtAttach.SaveAs(pathsave);
                            FinalSavePath = AccessPath + "/" + hhsId.Value + "/" + "HHS_Petition/" + "HHS_Petition" + "_" + filecount.ToString() + Path.GetExtension(txtAttach.FileName);
                        }
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error','Please Upload Aadhaar File','error');", true);
                    return;
                }



                string Remarks = txtremarks.Text;
                if (string.IsNullOrEmpty(Remarks))
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "EmptyNumberAlert", "Message('Error','Please Enter Remarks.','error');", true);
                    return;
                }



                objptsave.PetitionID = hdnpetition.Value;
                objptsave.PetitionHabitationID = ddlhabitation.SelectedValue;
                objptsave.ClusterID = ddlcluster.SelectedValue;
                objptsave.PetitionHHSID = hhsid;
                objptsave.PetitionAadhar = aadhar;
                objptsave.PetitionName = txtname.Text;
                objptsave.PetitionRemarks = Remarks;
                objptsave.PetitionSupportingDoc = FinalSavePath;
                objptsave.CreatedBy = hdnCreatedby.Value;
                if (rblfamily.SelectedItem.Value == "1")
                {
                    objptsave.Isentirefamily = "Y";
                }
                else
                {
                    objptsave.Isentirefamily = "N";
                }

                DataTable dtaddpshabitation = balobj.Insert_PetitionInvitation(objptsave);
                if (familydetgrid.Rows.Count != 0)
                {
                    foreach (GridViewRow row in familydetgrid.Rows)
                    {
                        objphmsave.PetitionID = hdnpetition.Value;
                        objphmsave.PetitionHabitationID = ddlhabitation.SelectedValue;
                        objphmsave.ClusterId = ddlcluster.SelectedValue;
                        objphmsave.PetitionHHSID = hhsid;
                        objphmsave.FamilyMemberName = row.Cells[0].Text;
                        objphmsave.FamilyMemberAadhar = row.Cells[1].Text;
                        objphmsave.FamilyMembeRelationtoHead = (row.FindControl("hdnrelation") as HiddenField).Value;
                        objphmsave.CreatedBy = hdnCreatedby.Value;
                        balobj.Insert_PetitionHeadMemberDetails(objphmsave);
                    }
                }
                //ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success','Data Submitted Successfully','success');", true);
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", @"Swal.fire({
                title: 'Success!',
                text: 'Data Submitted Successfully',
                icon: 'success'
            
            }).then((value) => {
                window.location ='HHSpetitionInvitation.aspx';
            });", true);
                clear();
                //familydetgrid.DataSource = null;
                //familydetgrid.DataBind();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion
        protected void familydetgrid_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "DeleteRow")
            {
                int rowindex = Convert.ToInt32(e.CommandArgument);
                DataTable dt = new DataTable();
                dt.Columns.Add("Family Members Name");
                dt.Columns.Add("Family Member Aadhar");
                dt.Columns.Add("RelationtoHeadofFamilyMember");
                dt.Columns.Add("RelationtoHeadValue");
                for (int row = 0; row < familydetgrid.Rows.Count; row++)
                {
                    if (row != rowindex)
                    {
                        DataRow dr = dt.NewRow();
                        dr[0] = familydetgrid.Rows[row].Cells[0].Text;
                        dr[1] = familydetgrid.Rows[row].Cells[1].Text;
                        dr[2] = (familydetgrid.Rows[row].FindControl("lblHeadRelationText") as Label).Text;
                        dr[3] = (familydetgrid.Rows[row].FindControl("hdnrelation") as HiddenField).Value;
                        dt.Rows.Add(dr);
                    }
                }
                familydetgrid.DataSource = dt;
                familydetgrid.DataBind();
                //divfamilydetails.Visible = true;
            }
        }
        public void clear()
        {
            ddlhabitation.SelectedValue = "00";
            txthhsid.Text = string.Empty;
            txtaadhar.Text = string.Empty;
            txtname.Text = string.Empty;
            ddlrelation.SelectedValue = "00";
            txtremarks.Text = string.Empty;
        }

        public void clear_onpetitiontypechange()
        {
            ddlhabitation.SelectedValue = "00";
            ddlcluster.SelectedValue = "00";
            txthhsid.Text = string.Empty;
            txtaadhar.Text = string.Empty;
            txtname.Text = string.Empty;
            ddlrelation.SelectedValue = "00";
            txtremarks.Text = string.Empty;
            txtfammemaadhar.Text = string.Empty;
            txtfammemname.Text = string.Empty;
            divfamilydetails.Visible = false;
        }

        protected void txthhsid_TextChanged(object sender, EventArgs e)
        {
            
            if (rblfamily.SelectedValue == "1")
            {
                UsersBAL obj = new UsersBAL();
                DataTable dt = obj.Get_Petition_Invitation_Details("0");
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        if (txthhsid.Text == dt.Rows[i]["Petition_HHSID"].ToString())
                        {
                            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "EmptyNumberAlert", "Message('Error','House HoldID Already Exists !','error');", true);
                            return;
                        }

                    }
                }
            }
            else if (rblfamily.SelectedValue == "2")
            {
                familyPetition(txthhsid.Text);
            }
        }

        public void familyPetition(string hhsid)
        {
            try
            {
                UsersBAL obj = new UsersBAL();
                DataSet dtPetition = obj.GetCheckfamilyPetition(hhsid);
                //HABITATION_NAME,	HABITATION_ID,	HOUSEHOLD_ID,	RELATION_NAME,	AADHAR,	AADHAR_NAME,	HIERARCHY
                ddlhabitation.ClearSelection();
                if (dtPetition.Tables[0].Rows[0]["HABITATION_NAME"].ToString() != "")
                {
                    BindHabitations();
                    ddlhabitation.Items.FindByText(dtPetition.Tables[0].Rows[0]["HABITATION_NAME"].ToString()).Selected = true;
                    hdnhabitation.Value = dtPetition.Tables[0].Rows[0]["HABITATION_NAME"].ToString();
                }
                else
                {
                    ddlhabitation.SelectedValue = "0";
                }
                if (dtPetition.Tables[0].Rows[0]["ClusterID"].ToString() != "")
                {
                    ddlcluster.ClearSelection();
                    BindCluster();
                    ddlcluster.Items.FindByText(dtPetition.Tables[0].Rows[0]["ClusterID"].ToString()).Selected = true;
                    hdncluster.Value = dtPetition.Tables[0].Rows[0]["ClusterID"].ToString();
                }
                else
                {
                    ddlcluster.SelectedValue = "0";
                }
                txtaadhar.Text = dtPetition.Tables[0].Rows[0]["AADHAR"].ToString();
                txtname.Text = dtPetition.Tables[0].Rows[0]["AADHAR_NAME"].ToString();

            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
        }

        protected void rblfamily_SelectedIndexChanged(object sender, EventArgs e)
        {
            UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
            if ((portalUser.RoleID.ToUpper()=="PYS" && rblfamily.SelectedItem.Value== "1")|| (portalUser.RoleID.ToUpper() == "TAH" && rblfamily.SelectedItem.Value == "1"))
            {
                divsave.Visible = true;
                btnsave.Enabled = false;
            }
            else
            {
                divsave.Visible = true;
                btnsave.Enabled = true;
            }            
            clear_onpetitiontypechange();
            if (rblfamily.SelectedValue == "2")
            {
                divFamily.Visible = true;
                ddlhabitation.Enabled = false;
                ddlcluster.Enabled = false;
                txtaadhar.Enabled = false;
                txtname.Enabled = false;
            }
            else
            {
                divFamily.Visible = true;
                ddlhabitation.Enabled = true;
                ddlcluster.Enabled = true;
                txtaadhar.Enabled = true;
                txtname.Enabled = true;
            }
        }

    }
}
