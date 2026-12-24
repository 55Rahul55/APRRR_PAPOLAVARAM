using APRR_PAPOLAVARAM.Utillities;
using BAL;
using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace APRR_PAPOLAVARAM.Views
{
    public partial class ChangePassword : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session["PortalUser"] == null)
                {
                    Response.Redirect("/APRRPACK/Views/Login.aspx");
                }
                else
                {
                    if (!IsPostBack)
                    {
                        #region " Browser History "
                        HttpBrowserCapabilities getbrowser = Request.Browser;
                        try
                        {
                            string Type = getbrowser.Type;
                            string browsername = getbrowser.Browser;
                            string version = getbrowser.Version;
                            string Platform = getbrowser.Platform;
                            string formurl = HttpContext.Current.Request.Url.AbsoluteUri;
                            HttpRequest request = base.Request;
                            string IPAddress = request.UserHostAddress;

                            bool Result = false;
                            BrowserHistoryBAL TAction = new BrowserHistoryBAL();
                            Result = TAction.InsertBrowserDetails(Type, browsername, version, IPAddress.Trim(), Platform, formurl, "ChangePassword");
                        }
                        catch (Exception ex)
                        {


                        }

                        #endregion

                    }
                }
            }
            catch (Exception)
            {

                throw;
            }


        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                UsersBAL objUsersBal = new UsersBAL();
                UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
                if (portalUser != null)
                {
                    string UserID = portalUser.UserID;//Convert.ToString(Session["LoginUserName"]);  //.ToString();//txtMobileNo.Text;
                    string dbPassword = portalUser.Password.ToUpper();// dtUserDetails.Rows[0]["password"].ToString();


                    string oldPassword = System.Web.Security.FormsAuthentication.HashPasswordForStoringInConfigFile(txtCurrentPassword.Text, "md5");
                    string newPasswordEnc = System.Web.Security.FormsAuthentication.HashPasswordForStoringInConfigFile(txtNewPassword.Text, "md5");

                    if (dbPassword == oldPassword)
                    {
                        bool result = objUsersBal.UpdatePasswordDetails(UserID, newPasswordEnc);
                        if (result)
                        {

                            txtNewPassword.Text = string.Empty;
                            txtCurrentPassword.Text = string.Empty;
                            txtConfirmPassword.Text = string.Empty;
                            txtCaptchaCode.Text = "";
                            //ScriptManager.RegisterStartupScript(this, GetType(), "SuccessMsg", "SuccessMsg();", true);
                            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alert", "alert('Password Changed Successfully')", true);
                            string url = "Messageform.aspx?" + QStringEncDecrypt.Encrypt("PWD");
                            Response.Redirect(url, true);

                            //ScriptManager.RegisterStartupScript(this, GetType(), "myModal", "$('#exampleModal').modal();", true);
                            //Response.Redirect("/APRRPACK/Views/Login.aspx");

                            //return;
                        }
                    }
                    else
                    {
                        //lblMessage.Text = "Please Enter valid Old Password";
                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alert", "alert('Please Enter Valid Old Password')", true);
                        txtCurrentPassword.Text = string.Empty;
                        txtCaptchaCode.Text = string.Empty;
                        txtCurrentPassword.Focus();
                        //divMessage.Visible = true;
                        return;
                    }
                }
            }
            catch (Exception)
            {

                throw;
            }
        }
    }
}