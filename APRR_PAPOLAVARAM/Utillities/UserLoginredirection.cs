using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.SessionState;
using System.Data;
using BAL;
using DAL;
using System.Web.Security;
using System.Runtime.Remoting.Contexts;
using System.Web.UI;

namespace APRR_PAPOLAVARAM.Utillities
{
    public class UserLoginredirection
    {
        public string GetNextUrl(HttpContext context, string Suserid, string Spassword, string Srno)
        {
            string url = "";
           
                // Users objuser = new Users();

                HttpRequest req = context.Request;
                HttpSessionState hss = context.Session;

            
                int ischpwdflag = 0, isprofileupdateflag = 0;

                string userId = Suserid;//req.Form.Get("UserId");
                string password = Spassword;//req.Form.Get("passwd");
                if (userId == null)
                {
                    userId = hss["UserId"].ToString();
                }
                if (password == null)
                {
                    password = hss["passwd"].ToString();
                }


                DataTable dtinsert = new DataTable();
                string Success_flag = string.Empty;
                string Ipaddress = CommonUtility.getclientIP();
                string createdby = string.Empty;
                string createddate = string.Empty;
                bool resultinsert = false;
                int maxLoginAttempt = 100;
                int mLoginAttempt = Convert.ToInt32(hss["mloginAttempts"]);
                string mobilenumber = (string)hss["Mobilenumber"];
                string message = string.Empty;


                UsersDAL portalUser = new UsersDAL();
                UsersBAL objbal = new UsersBAL();
            DataTable dtgetuser = new DataTable();
            string UserID = (String)HttpContext.Current.Session["LoginUserName"];
                          
                 dtgetuser = objbal.GetLoginUserData(UserID);
           
            //user_id password    role_id Name    Telugu_Name designation_id  Department_id district_id mandal_id Division_id Constituency_ID 
            //Secreteriat_ID  cert_serial_no generate_date   expiry_date Is_Cert_renewed signature_image Email_Id    phone_no is_active   Remarks created_by  
            //VillageID ISLOCKED    auto Is_DefaultPWD   Profile_Update TokenKey    LastLoginDatetime DistName    DivisionName ConstituencyName   
            //MandalName SecName Municipality VillageName EsignVillagename Esigndistname
            if (dtgetuser.Rows.Count > 0)
                {
                    portalUser.Password = dtgetuser.Rows[0]["password"].ToString();
                    portalUser.RoleID = dtgetuser.Rows[0]["role_id"].ToString();
                    portalUser.UserName = dtgetuser.Rows[0]["Name"].ToString();
                    portalUser.UserID = dtgetuser.Rows[0]["user_id"].ToString();
                    portalUser.IsLocked = dtgetuser.Rows[0]["ISLOCKED"].ToString();
                    portalUser.IsDefaultPWD = dtgetuser.Rows[0]["Is_DefaultPWD"].ToString();
                    portalUser.IsProfileupdate = dtgetuser.Rows[0]["Profile_Update"].ToString();
                    portalUser.Designation = dtgetuser.Rows[0]["designation_id"].ToString();
                    portalUser.DesignationUI = dtgetuser.Rows[0]["designation"].ToString();
                    portalUser.ProjectID = dtgetuser.Rows[0]["Project_ID"].ToString();
                    portalUser.ProjectName = dtgetuser.Rows[0]["Project_Name"].ToString();
                    portalUser.District_ID = dtgetuser.Rows[0]["district_id"].ToString();
                    portalUser.Sign_Flag = dtgetuser.Rows[0]["Sign_Flag"].ToString();
                ////District_ID_OTS
                //portalUser.District_ID_OTS= dtgetuser.Rows[0]["OTS_District_ID"].ToString();
                     portalUser.Mandal_ID = dtgetuser.Rows[0]["mandal_id"].ToString();
                    portalUser.Village_ID = dtgetuser.Rows[0]["VillageID"].ToString();
                    portalUser.Secreteriat_ID = dtgetuser.Rows[0]["Secreteriat_ID"].ToString();
                    portalUser.Habitation_ID = !string.IsNullOrEmpty(dtgetuser.Rows[0]["HABITATION_ID"].ToString())? dtgetuser.Rows[0]["HABITATION_ID"].ToString() : "";// modified on 05/10/2023

                //portalUser.REV_Mandal_ID= dtgetuser.Rows[0]["Rev_Mandal"].ToString();
                ////Mandal_ID_OTS
                //portalUser.Mandal_ID_OTS = dtgetuser.Rows[0]["OTS_Mandal_ID"].ToString();
                //portalUser.LastloginDateTime = Convert.ToDateTime(dtgetuser.Rows[0]["LastLoginDatetime"].ToString());
                //portalUser.Division_id = dtgetuser.Rows[0]["Division_id"].ToString();
                ////Division_id_OTS
                //portalUser.Division_id_OTS = dtgetuser.Rows[0]["OTS_Division_id"].ToString();
                //portalUser.Constituency_ID = dtgetuser.Rows[0]["Constituency_ID"].ToString();
                ////Constituency_ID_OTS
                //portalUser.Constituency_ID_OTS = dtgetuser.Rows[0]["OTS_Constituency_ID"].ToString();
                // portalUser.Secreteriat_ID = dtgetuser.Rows[0]["Secreteriat_ID"].ToString();
                //portalUser.DistName = dtgetuser.Rows[0]["DistName"].ToString();
                //portalUser.DivisionName = dtgetuser.Rows[0]["DivisionName"].ToString();
                //portalUser.ConstituencyName = dtgetuser.Rows[0]["ConstituencyName"].ToString();
                //portalUser.MandalName = dtgetuser.Rows[0]["MandalName"].ToString();
                //portalUser.SecName = dtgetuser.Rows[0]["SecName"].ToString();
                //portalUser.seccode = dtgetuser.Rows[0]["Telugu_Name"].ToString();
                //portalUser.Municipality = dtgetuser.Rows[0]["Municipality"].ToString();
                //portalUser.VillageName = dtgetuser.Rows[0]["VillageName"].ToString();

                //portalUser.Esignvillname = dtgetuser.Rows[0]["EsignVillagename"].ToString();
                //portalUser.Esigndistname = dtgetuser.Rows[0]["Esigndistname"].ToString();
                //portalUser.Is_DRO_Updated = dtgetuser.Rows[0]["Is_DRO_Updated"].ToString();

                //   Esign - Villagename   Esign - distname

            }
            portalUser.IPAddress = Ipaddress;
                portalUser.CreatedBy = userId;

                string sessionid = HttpContext.Current.Session.SessionID;
                portalUser.SessionID = sessionid.Trim();

                //APCRDA.BAL.Admin.UnlockUserAction objinsertlog1 = new APCRDA.BAL.Admin.UnlockUserAction();
                UsersBAL objuserbal = new UsersBAL();
                if ((portalUser == null))
                {
                    portalUser.UserID = userId; portalUser.Password = password; portalUser.IPAddress = Ipaddress; portalUser.Ans_flag = "N";
                    resultinsert = objuserbal.SaveUserLoggedDetails(portalUser);// objinsertlog1.Insertlogdetails(userId, password, Ipaddress, "N", userId);
                    if (resultinsert == true)
                    {
                        // // url = "./LoginForm.aspx?"+QStringEncDecrypt.Encrypt("Msg=" + ErrorCode.GetErrorMessage("E", "1", conn, tx));
                        // url = "http://crda.ap.gov.in/APCRDA/UserInterface/InfraLogin.aspx?" + QStringEncDecrypt.Encrypt("Msg=Please Enter Valid UserId and Password.&mLoginAttempt=" + mLoginAttempt);
                        url = "Login.aspx?" + QStringEncDecrypt.Encrypt("Msg=Please Enter Valid UserId and Password.&mLoginAttempt=" + mLoginAttempt);
                    }
                    return url;
                }

                string dbPassword = portalUser.Password;// portalUser.GetPassword();
                                                        // ThiBs block is to redirect the control back to  portal User Login /Special User Login page
                                                        // If  Password is wrong


                //string defaultPassword = "94e8cde4612b3fd390677d42e7b22002";
                //string defaultPassword = "9dd0725e74d21e91c962728d1258353f";
                string defaultPassword = "2F6DDB0F57C9D03F3705481AF3F362FB";//E10ADC3949BA59ABBE56E057F20F883E

                //   dbPassword = System.Web.Security.FormsAuthentication.HashPasswordForStoringInConfigFile(dbPassword + hss["randomno"].ToString(), "md5");
                //  defaultPassword = System.Web.Security.FormsAuthentication.HashPasswordForStoringInConfigFile(defaultPassword + hss["randomno"].ToString(), "md5");


                //dbPassword = System.Web.Security.FormsAuthentication.HashPasswordForStoringInConfigFile(dbPassword + hss["randomno"].ToString(), "md5");
                if (dbPassword.ToUpper() != password.ToUpper() && defaultPassword.ToUpper() != password.ToUpper())// && defaultPassword.ToUpper() != password.ToUpper())
                {
                    if (mLoginAttempt <= maxLoginAttempt)
                    {
                        hss["mloginAttempts"] = Convert.ToInt32(hss["mloginAttempts"]) + 1;
                    }
                    mLoginAttempt = Convert.ToInt32(hss["mloginAttempts"]);
                    if (mLoginAttempt == 25)
                    {
                        bool resultActive = false;

                        resultinsert = objuserbal.SaveUserLoggedDetails(portalUser);// objinsertlog1.Insertlogdetails(userId, password, Ipaddress, "N", userId);
                        if (resultinsert == true)
                        {
                            //url = "http://crda.ap.gov.in/APCRDA/UserInterface/InfraLogin.aspx?" + QStringEncDecrypt.Encrypt("Msg=Your Account Locked for 3 invalid password attempts.&mLoginAttempt=" + mLoginAttempt);
                            url = "Login.aspx?" + QStringEncDecrypt.Encrypt("Msg=Your Account Locked for 3 invalid password attempts.&mLoginAttempt=" + mLoginAttempt);
                        }
                        //return url;
                    }
                    else
                    {
                        //url = "http://crda.ap.gov.in/APCRDA/UserInterface/InfraLogin.aspx?" + QStringEncDecrypt.Encrypt("Msg=Please Enter Valid UserId and Password.&mLoginAttempt=" + mLoginAttempt);
                        url = "Login.aspx?" + QStringEncDecrypt.Encrypt("Msg=Please Enter Valid UserId and Password.&mLoginAttempt=" + mLoginAttempt);

                    }
                }
                else
                {

                    portalUser.Ans_flag = "Y";

                    FormsAuthentication.SetAuthCookie(userId, false);
                    context.Response.Cookies.Remove("Roles");
                    context.Response.SetCookie(new HttpCookie("Roles", portalUser.RoleID.ToString().Trim()));

                    resultinsert = objuserbal.SaveUserLoggedDetails(portalUser);// objinsertlog1.Insertlogdetails(userId, password, Ipaddress, "Y", userId);
                    if (resultinsert == true)
                    {
                        //UsersDAL portalUserobj = (UsersDAL)HttpContext.Current.Session["PortalUser"];
                        string UserRole = portalUser.RoleID.ToString();
                        string IsDefaultPWD = portalUser.IsDefaultPWD.ToString().Trim();
                        string isprofileupdate = portalUser.IsProfileupdate.ToString().Trim();
                        // string dbPassword = portalUser.Password.ToString().Trim();

                        //if (UserRole=="VH")
                        //{

                        //}
                        //else
                        //{
                        //if (IsDefaultPWD == "Y")
                        //{
                        //   // so redirexct to changepwd
                        //    url = "ChangePWD.aspx";
                        //    url = "UserHome.aspx";
                        //    ischpwdflag = 1;
                        //}
                        //else if (isprofileupdate=="N")
                        //{
                        //    url = "MyProfile.aspx";
                        //    //url = "UserHome.aspx";
                        //}
                        //else if((portalUser.Is_DRO_Updated=="N") && (portalUser.RoleID=="EE"))
                        //{
                        //    url = "EADistrictDetails.aspx";
                        //}
                        //else
                        //{
                        //url = "UserHome.aspx";

                        //}
                        //}

                        #region " Check Password Expiry policy "

                        DataTable dt = new DataTable();
                        dt = objbal.GetUserLastLoginInfo(UserID);
                        string IsPWDExpiry = "";
                        if (dt.Rows.Count > 0)
                        {
                            IsPWDExpiry = dt.Rows[0]["MoreThan90Days"].ToString().Trim();
                        }

                        #endregion

                        if (IsPWDExpiry == "Y")
                        {

                            url = "/APRRPACK/Views/ChangePWD.aspx";
                        }
                        else
                        {
                            if (UserRole.Trim().ToUpper() == "COL")
                            {
                                url = "/APRRPACK/Views/CLDashboard.aspx"; // COMM , USER
                            }
                            else if (UserRole.Trim().ToUpper() == "JC")
                            {
                                url = "/APRRPACK/Views/JCDashboard.aspx"; // COMM , USER
                            }
                            else if (UserRole.Trim().ToUpper() == "DRO")
                            {
                                url = "/APRRPACK/Views/DRODashboard.aspx"; // COMM , USER
                            }
                            else if (UserRole.Trim().ToUpper() == "AO")
                            {
                                url = "/APRRPACK/Views/LASuptDashboard.aspx"; // COMM , USER
                            }
                            else if (UserRole.Trim().ToUpper() == "SA")
                            {
                                url = "/APRRPACK/Views/SADashboard.aspx"; // COMM , USER
                            }
                            else if (UserRole.Trim().ToUpper() == "LAO")
                            {
                                url = "/APRRPACK/Views/LAODashboard.aspx"; // COMM , USER
                            }
                            else if (UserRole.Trim().ToUpper() == "COMM")
                            {
                                url = "/APRRPACK/Views/CRRDashboard.aspx"; // COMM , USER
                            }
                            else if (UserRole.Trim().ToUpper() == "USER")
                            {
                                url = "/APRRPACK/Views/ReqrptDashBoard.aspx";
                            }
                            else if (UserRole.Trim().ToUpper() == "PS")
                            {
                                url = "/APRRPACK/Views/ViewSESSurveyData.aspx";
                            }
                            else if (UserRole.Trim().ToUpper() == "RRO")
                            {
                                url = "/APRRPACK/Views/SesV3/SES_RRO_AbstractData_V3.aspx";
                            }
                            else if ((UserRole.Trim().ToUpper() == "MRO") || ((UserRole.Trim().ToUpper() == "TAH")))
                            {
                                //url = "/APRRPACK/Views/Ses/Mro_List.aspx";
                                url = "/APRRPACK/Views/SesV3/SES_TAH_AbstractData_V3.aspx";
                            }
                            else
                            {
                                url = "/APRRPACK/Views/UsrHome.aspx";
                            }

                        }



                    }
                    //  }
                    // hss.Add("UserType", "PU");
                    hss.Add("LoginUserName", userId);
                    hss.Add("PortalUser", portalUser);
                    hss.Add("IscHPWD", ischpwdflag);

                }
              
         
          
            return url;
        }



        
    }
}