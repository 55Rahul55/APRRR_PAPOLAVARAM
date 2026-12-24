using APRR_PAPOLAVARAM.Utillities;
using BAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace APRR_PAPOLAVARAM.Views
{
    public partial class Login : System.Web.UI.Page
    {
        string randomno = "0";
        int mLoginAttempt = 0;
        int GlobalVal = 0;
        protected void Page_Load(object sender, EventArgs e)
        {
            txtusername.Value = txtusername.Value;
            txtusername.Focus();

            if (!IsPostBack)
            {

                string ip = Request.ServerVariables["REMOTE_ADDR"];

               

                HttpContext.Current.Session.Add("randomno", 0);
                Random rand = new Random();
                randomno = rand.Next().ToString();
                HttpContext.Current.Session["randomno"] = randomno;
              
                txtpassword.Attributes.Add("onblur", "javascript:return EncryptPassword1(event, " + randomno + ");");
                txtpassword.Attributes.Add("onkeypress", "javascript:return EncryptPassword(event," + randomno + ");");

                if (Request.QueryString != null)
                {
                    if (Request.QueryString.Count > 0)
                    {
                        string message = string.Empty;
                        string encryptedqstring = Request.QueryString["?enc"].Replace(" ", "+");
                        string decryptedqstring = QStringEncDecrypt.Decrypt(encryptedqstring);
                        string[] QueryStringparameters = decryptedqstring.Split(new char[] { '&' });

                        if (QueryStringparameters != null)
                        {
                            message = QueryStringparameters[0].Split('=')[1].ToString().Trim();
                            if (QueryStringparameters.Length > 1)
                            {
                                mLoginAttempt = Convert.ToInt32(QueryStringparameters[1].Split('=')[1].ToString().Trim());
                               
                            }
                        }

                        if (message.Trim() != "")
                        {
                            // //trerror.Visible = true;

                            // //message = Request.QueryString["Msg"];
                            ErrorMessage.Text = message.Trim();
                        }
                        // userMessage.Visible = true;
                        // userMessage.Text = message;
                    }
                    else
                    {
                        // userMessage.Visible = false;
                        // userMessage.Text = "";
                    }
                }


            }
        }


        protected void btnLogin_Click(object sender, EventArgs e)
        {

            string uname = string.Empty;
           // string userName = txtusername.Value.ToUpper().Trim();
            //CheckSessionStatus(userName);

            try
            {
                if (Session["CaptchaImageText"] != null)
                {


                    string captchac = Session["CaptchaImageText"].ToString().ToUpper();
                    if (this.txtcaptcha.Value.ToUpper() == captchac)
                    {
                        if (Request.RequestType.ToUpper().Trim() != "POST")
                        {
                            Response.Redirect("Login.aspx", true);
                        }
                        else
                        {

                            string str = hdnValid.Value;
                            string str1 = hiddenHashMessage.Value;
                            string serialNo = hdnserialNo.Value;

                            uname = txtusername.Value.ToUpper().Trim();
                            string pwd = txtpassword.Value.Trim();
                          
                            if (txtusername.Value != string.Empty && txtpassword.Value != string.Empty)
                            {
                               
                                ////if (Session["PortalUser"] != null)//Anand
                                ////{
                                ////    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error','Please Logout Previous Session','error');", true);

                                ////}
                                ////else
                                //{



                                    // UsersBAL objuserbal = new UsersBAL();
                                    UsersBAL objuserbal = new UsersBAL();

                                    string UserID = txtusername.Value.ToUpper();
                                    DataTable dtuser = objuserbal.GetLoginUserData(UserID);
                                    Random rand = new Random();
                                    randomno = rand.Next().ToString();
                                    HttpContext.Current.Session["randomno"] = randomno;

                                    string RandomNo = HttpContext.Current.Session["randomno"].ToString();

                                    if (dtuser.Rows.Count > 0)
                                    {
                                        SessionIDManager Manager = new SessionIDManager();     // vijay//
                                        string NewID = Manager.CreateSessionID(Context);
                                        string OldID = Context.Session.SessionID;
                                        bool redirected = false;
                                        bool IsAdded = false;
                                        Manager.SaveSessionID(Context, NewID, out redirected, out IsAdded);

                                        //   vijay//

                                        if (RandomNo != null)
                                        {
                                            HttpContext.Current.Session["UserType"] = dtuser.Rows[0]["role_id"].ToString();// txtusername.Value;
                                            HttpContext.Current.Session["LoginUserName"] = txtusername.Value;
                                            HttpContext.Current.Session["PersonName"] = dtuser.Rows[0]["Name"].ToString();
                                            HttpContext.Current.Session["Userdt"] = dtuser;
                                            //string UserName = dtuser.Rows[0]["user_id"].ToString();
                                            string UserName = txtusername.Value.ToUpper().Trim();
                                            //CheckSessionStataus(UserName);
                                            string url = "LoginCheckRedirection.aspx?" + QStringEncDecrypt.Encrypt("userid=" + uname + "&password=" + pwd + "&rno=" + RandomNo + "&mLoginAttempt=" + mLoginAttempt.ToString());
                                            Response.Redirect(url, true);
                                            /* if (GlobalVal == 0)
                                             {
                                                 GlobalVal++;
                                                 string url = "LoginCheckRedirection.aspx?" + QStringEncDecrypt.Encrypt("userid=" + uname + "&password=" + pwd + "&rno=" + RandomNo + "&mLoginAttempt=" + mLoginAttempt.ToString());
                                                 Response.Redirect(url, true);


                                             }
                                             else if (GlobalVal == 1) {
                                                 string UserName = ((DAL.UsersDAL)(Session["PortalUser"])).UserID.ToString();
                                                 // string  UserName = txtusername.Value.ToUpper().Trim();
                                                 CheckSessionStataus(UserName);
                                                 GlobalVal = 0;
                                             }*/


                                        }


                                        else
                                        {
                                            Response.Redirect("Login.aspx", true);
                                            this.txtcaptcha.Value = "";
                                        }
                                    }
                                    else
                                    {
                                        txtcaptcha.Value = "";
                                        ErrorMessage.Text = "Invalid User ID/Password";
                                    }
                                }
                            //}
                            else
                            {
                                txtcaptcha.Value = "";
                                ErrorMessage.Text = "Please Enter Login Credentials";
                            }
                        }
                    }
                    else
                    {
                        txtcaptcha.Value = "";
                        ErrorMessage.Text = "Please Enter Correct Captcha";
                    }

                }
                else
                {
                    txtcaptcha.Value = "";
                    ErrorMessage.Text = "Please Enter Correct Captcha";
                }
            }
            catch (Exception ex)
            {
                //ErrorLog.LogError(ex, Encrypted.EncyptIt(uname));
            }
            finally
            {
                //LogTracer.TracingInformation(Convert.ToString(HttpContext.Current.Session["userid"]));
                // LogTracer.TracingInformation(Encrypted.EncyptIt(uname));
            }
        }

        public void GetIPAddress()
        {
            try
            {

                string HostName = System.Net.Dns.GetHostName();
                string srvrname = string.Empty;

                IPHostEntry ipentrys = System.Net.Dns.GetHostEntry(HostName);

                foreach (IPAddress addrss in ipentrys.AddressList)
                {
                    if (addrss.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                    {
                        srvrname = srvrname + addrss.ToString();
                    }
                }

                //lblipaddrs.InnerText = srvrname;
            }
            catch (Exception ex)
            {

            }
        }

        /* [System.Web.Services.WebMethod]
         public static void CheckIfSessionIsNull()
         {
             if (System.Web.HttpContext.Current.Session["PortalUser"] == null)
             {
                 HttpContext.Current.Response.Redirect("/APRRPACK/Views/Login.aspx");
             }
         }*/
        /*   protected bool CheckSessionStataus(string userId)
           {
               System.Collections.Generic.List<string> d = System.Web.HttpContext.Current.Session["PortalUser"]
                   as System.Collections.Generic.List<string>;
               if (d != null)
               {
                   lock (d)
                   {
                       if (d.Contains(userId))
                       {
                           // User is already logged in!!!
                           string userLoggedIn = Session["UserLoggedIn"] == null ? string.Empty : (string)Session["UserLoggedIn"];
                           if (userLoggedIn == userId)
                           {
                               Session["UserLoggedIn"] = userId;
                               return true;
                           }
                           else
                           {
                               GlobalVal = 0;
                               return false;

                           }

                       }
                       else
                       {
                           string userLoggedIn = Session["UserLoggedIn"] == null ? string.Empty : (string)Session["UserLoggedIn"];

                           if (userLoggedIn != userId)
                           {
                               d.Add(userId);
                           }
                           GlobalVal = 0;
                       }
                   }
               }
               Session["UserLoggedIn"] = userId;
               return true;
           }*/
    }

}
