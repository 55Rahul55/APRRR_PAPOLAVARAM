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
    public partial class TAH_PetitionReport_Approve : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {



            UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
            if (portalUser != null)
            {
                string UserId = string.Empty;

                UserId = portalUser.UserID.ToString();
                hdnuserid.Value = UserId;

            }
            if (!IsPostBack)
            {
                if (Request.QueryString["?enc"] != "")
                {
                    //string clusterid = string.Empty;
                    //string userid = string.Empty;

                    string encryptedqstring = Request.QueryString["?enc"].Replace(" ", "+");
                    string path = QStringEncDecrypt.Decrypt(encryptedqstring);


                    if (path.Contains("PetitionId") && path.Contains("HouseholdId"))
                    {

                        string[] QueryStringparameters = path.Split(new char[] { '&' });
                        if (QueryStringparameters != null)
                        {
                            Session["PetitionId"] = QueryStringparameters[0].Split('=')[1].ToString().Trim();
                            Session["HouseholdId"] = QueryStringparameters[1].Split('=')[1].ToString().Trim();

                            hdnpetitionid.Value = Session["PetitionId"].ToString();
                            hdnpetitionhhsid.Value = Session["HouseholdId"].ToString();


                        }

                    }
                }
                //btnapprove.Enabled = true;
                //btnreject.Enabled = true;
                //txtremarks.Enabled = true;
                //EnteringDetailsdiv.Visible = true;
                //displayStatus.Visible = false;
                Get_TAH_Petition_Invitation_Details(hdnuserid.Value);
                Get_TAH_Petition_Invitation_HeadMember_Details(hdnpetitionhhsid.Value, hdnpetitionid.Value);
            }
        }
        public void Get_TAH_Petition_Invitation_Details(string userid)
        {
            try
            {
                UsersBAL objbal = new UsersBAL();
                UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
                DataTable dt = objbal.Get_Petition_Invitation_Details(userid);
                if (dt.Rows.Count > 0)
                {
                    string petitionid = hdnpetitionid.Value;

                    DataTable matchingrows = dt.AsEnumerable().Where(r => r.Field<string>("PetitionID") == petitionid).CopyToDataTable();
                    hdnPetitionHabitationID.Value = matchingrows.Rows[0]["Petition_HabitationID"].ToString();
                    if (matchingrows.Rows.Count > 0 && !string.IsNullOrEmpty(matchingrows.Rows[0]["Is_Tah_Approved"].ToString()))
                    {

                        if (matchingrows.Rows[0]["Is_Tah_Approved"].ToString() == "Y")
                        {
                            lblstatus.Text = "Approved";
                        }
                        if (matchingrows.Rows[0]["Is_Tah_Approved"].ToString() == "N")
                        {
                            lblstatus.Text = "Rejected";
                        }
                        lblcreateddate.Text = matchingrows.Rows[0]["Tah_ApprovedDate"].ToString();
                        lbelremarks.Text = matchingrows.Rows[0]["Tah_Remarks"].ToString();

                        displaystatus.Visible = true;
                        displayRROstatus.Visible = false;
                        EnteringDetailsdiv.Visible = true;

                        if (matchingrows.Rows.Count > 0 && !string.IsNullOrEmpty(matchingrows.Rows[0]["Is_RRO_Approved"].ToString()))
                        {
                            displayRROstatus.Visible = true;
                            EnteringDetailsdiv.Visible = false;

                            if (matchingrows.Rows[0]["Is_RRO_Approved"].ToString() == "Y")
                            {
                                lblRROstatus.Text = "Approved";
                            }
                            if (matchingrows.Rows[0]["Is_RRO_Approved"].ToString() == "N")
                            {
                                lblRROstatus.Text = "Rejected";
                            }

                            lblRROcreateddate.Text = matchingrows.Rows[0]["RRO_ApprovedDate"].ToString();
                            lblRROremarks.Text = matchingrows.Rows[0]["RRO_Remarks"].ToString();

                        }

                    }
                    else
                    {
                        if (portalUser.UserID.ToLower().Contains("rro"))
                        {
                            btnapprove.Enabled = false;
                            btnreject.Enabled = false;
                            txtremarks.Enabled = false;
                        }

                    }

                    tahpetitionreportgrid1.DataSource = matchingrows;
                    tahpetitionreportgrid1.DataBind();

                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void Get_TAH_Petition_Invitation_HeadMember_Details(string petitionhhsid, string petitionid)
        {
            try
            {
                UsersBAL objbal = new UsersBAL();
                DataTable dt = objbal.Get_Petition_Invitation_HeadMember_Details(petitionhhsid,petitionid);
                tahpetitionreportgrid2.DataSource = dt;
                tahpetitionreportgrid2.DataBind();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void btnback_Click(object sender, EventArgs e)
        {
            if (Session["PetitionId"] != null && Session["HouseholdId"] != null)
            {

                string Url = "~/Views/SesV3/HHSpetitionReport.aspx";
                Response.Redirect(Url, true);

            }
        }
        //Developed by Anand     Date:05-09-2023//
        protected void btnapprove_Click(object sender, EventArgs e)
        {
            try
            {
                UsersBAL objbal = new UsersBAL();
                UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
                string TahIPAddress = Request.UserHostAddress;
                if (txtremarks.Text == "")
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Failed','Please Enter Remarks','error');", true);
                }
                else
                {


                    if (portalUser.UserID.ToLower().Contains("tah"))
                    {
                        if (hdnpetitionid.Value != null && hdnpetitionhhsid.Value != null && hdnPetitionHabitationID.Value != null && txtremarks.Text != null && TahIPAddress != string.Empty && hdnuserid.Value != null)
                        {
                            DataTable dt = objbal.Update_PetitionByTahsildar(hdnpetitionid.Value, hdnpetitionhhsid.Value, hdnPetitionHabitationID.Value, "Y", txtremarks.Text, TahIPAddress, hdnuserid.Value);

                            if (dt != null && dt.Rows.Count > 0)
                            {
                                if (dt.Rows[0]["ID"].ToString() == "1")
                                {
                                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success','Data Approved Successfully','success');", true);
                                    btnapprove.Enabled = false;
                                    btnreject.Enabled = false;
                                    txtremarks.Enabled = false;
                                }
                                else
                                {
                                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error','Error Occured While Processing Request','error');", true);
                                    btnapprove.Enabled = true;
                                    btnreject.Enabled = true;
                                    txtremarks.Enabled = true;
                                }
                            }

                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error','Failed','error');", true);

                        }
                    }
                    else if (portalUser.UserID.ToLower().Contains("rro"))
                    {
                        if (hdnpetitionid.Value != null && hdnpetitionhhsid.Value != null && hdnPetitionHabitationID.Value != null && txtremarks.Text != null && TahIPAddress != string.Empty && hdnuserid.Value != null)
                        {
                            DataTable dt = objbal.Update_PetitionByrro(hdnpetitionid.Value, hdnpetitionhhsid.Value, hdnPetitionHabitationID.Value, "Y", txtremarks.Text, TahIPAddress, hdnuserid.Value);

                            if (dt != null && dt.Rows.Count > 0)
                            {
                                if (dt.Rows[0]["ID"].ToString() == "1")
                                {
                                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success','Data Approved Successfully','success');", true);
                                    btnapprove.Enabled = false;
                                    btnreject.Enabled = false;
                                    txtremarks.Enabled = false;
                                }
                                else
                                {
                                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error','Error Occured While Processing Request','error');", true);
                                    btnapprove.Enabled = true;
                                    btnreject.Enabled = true;
                                    txtremarks.Enabled = true;
                                }
                            }



                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error','Failed','error');", true);

                        }

                    }

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void btnreject_Click(object sender, EventArgs e)
        {
            try
            {
                UsersBAL objbal = new UsersBAL();
                UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
                string TahIPAddress = Request.UserHostAddress;
                if (txtremarks.Text == "")
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Failed','Please Enter Remarks','error');", true);
                }
                else
                {
                    if (portalUser.UserID.ToLower().Contains("tah"))
                    {
                        if (hdnpetitionid.Value != null && hdnpetitionhhsid.Value != null && hdnPetitionHabitationID.Value != null && txtremarks.Text != null && TahIPAddress != string.Empty && hdnuserid.Value != null)
                        {
                            objbal.Update_PetitionByTahsildar(hdnpetitionid.Value, hdnpetitionhhsid.Value, hdnPetitionHabitationID.Value, "N", txtremarks.Text, TahIPAddress, hdnuserid.Value);
                            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success','Data Rejected Successfully','success');", true);
                            btnapprove.Enabled = false;
                            btnreject.Enabled = false;
                            txtremarks.Enabled = false;

                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error','Failed','error');", true);
                        }
                    }
                    else if (portalUser.UserID.ToLower().Contains("rro"))
                    {
                        if (hdnpetitionid.Value != null && hdnpetitionhhsid.Value != null && hdnPetitionHabitationID.Value != null && txtremarks.Text != null && TahIPAddress != string.Empty && hdnuserid.Value != null)
                        {
                            objbal.Update_PetitionByrro(hdnpetitionid.Value, hdnpetitionhhsid.Value, hdnPetitionHabitationID.Value, "N", txtremarks.Text, TahIPAddress, hdnuserid.Value);
                            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success','Data Rejected Successfully','success');", true);
                            btnapprove.Enabled = false;
                            btnreject.Enabled = false;
                            txtremarks.Enabled = false;

                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error','Failed','error');", true);

                        }

                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
