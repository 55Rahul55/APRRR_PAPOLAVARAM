using BAL;
using DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace APRR_PAPOLAVARAM.Views
{
    public partial class APRR_PAPOLAVARAMMaster : System.Web.UI.MasterPage
    {
        MenuBAL wbal = new MenuBAL();
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {


                string UserRole = string.Empty;

                if (Session["LoginUserName"] == null)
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
                            Result = TAction.InsertBrowserDetails(Type, browsername, version, IPAddress.Trim(), Platform, formurl, "APSHCLInfra");
                        }
                        catch (Exception ex)
                        {


                        }

                        #endregion
                        UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
                        string userid = Session["LoginUserName"].ToString() ;
                        // lbluser.Text = portalUser.UserID;
                        UserRole = portalUser.RoleID.ToString();
                        string ispasswordFlag = (string)HttpContext.Current.Session["IscHPWD"].ToString();

                        lblUserName.Text = portalUser.DesignationUI;

                        #region " Last Login Info "
                        UsersBAL objbal = new UsersBAL();
                        DataTable dt = new DataTable();
                        dt = objbal.GetUserLastLoginInfo(userid);
                        //string IsPWDExpiry = "";
                        if (dt.Rows.Count > 0 && !string.IsNullOrEmpty(dt.Rows[0]["Login_Date"].ToString()))
                        {
                            lblLastLoginInfo.Text = dt.Rows[0]["Login_Date"].ToString().Trim();
                        }
                        else
                        {
                            lblLastLoginInfo.Text = "";
                        }

                        #endregion


                        //******* Dymanic Menu End*********************//

                        #region Dynamic Menu 


                        //*Dynamic menu begin*//
                        DataSet dsset = new DataSet();
                        DataTable dtmoduleone = new DataTable();
                        DataTable dtmoduletwo = new DataTable();
                        DataTable dtmodulethree = new DataTable();
                        DataTable dtmodulefour = new DataTable();
                        DataTable dtmodulefive = new DataTable();

                        #region New_menu_Begin
                        string dynamicmenulinks = string.Empty;
                        string dynamicmenulinksfirstlevel = string.Empty;
                        string dynamicmenulinksSecondlevel = string.Empty;
                        string modulelinks = string.Empty;
                        string submodulelinks = string.Empty;
                        DataSet dsmultilinks = wbal.GetROlebasedmultilevellinks(UserRole, "", "", portalUser.UserID);
                        DataTable dtmlnames = dsmultilinks.Tables[0];

                        //MODULE
                        for (int i = 0; i <= (dtmlnames.Rows.Count - 1); i++)
                        {
                            DataSet dsmultilinksfirstlevel = wbal.GetROlebasedmultilevellinks(UserRole, dtmlnames.Rows[i]["ModuleID"].ToString(), "", userid);
                            DataTable dtmlnamesfirstlevel = dsmultilinksfirstlevel.Tables[1];
                            //SUB Module
                            #region submodule
                            for (int j = 0; j <= (dtmlnamesfirstlevel.Rows.Count - 1); j++)
                            {

                                DataSet dsmultilinksSecondlevel = wbal.GetROlebasedmultilevellinks(UserRole, dtmlnamesfirstlevel.Rows[j]["ModuleID"].ToString(),
                                    dtmlnamesfirstlevel.Rows[j]["SubModuleID"].ToString(), userid);
                                DataTable dtmlnamesSecondlevel = dsmultilinksSecondlevel.Tables[2];
                                if (dtmlnamesSecondlevel.Rows.Count>0)
                                {
                                    for (int k = 0; k <= (dtmlnamesSecondlevel.Rows.Count - 1); k++)
                                    {
                                        //LINKS

                                        dynamicmenulinksSecondlevel = dynamicmenulinksSecondlevel + " <li><a runat='server' href='"
                                            + dtmlnamesSecondlevel.Rows[k]["url"].ToString() + "' id='Distreports'> "
                                            + dtmlnamesSecondlevel.Rows[k]["option_name"].ToString() + "</a></li>";

                                    }
                                }
                                else
                                {
                                    dynamicmenulinksSecondlevel = "";
                                    submodulelinks = "";
                                }
                             

                                //links



                                //dynamicmenulinksfirstlevel = "<li runat='server' id='liReports'> " +
                                //                                   "<a href='" + dtmlnamesfirstlevel.Rows[j]["url"].ToString() + "'>" + dtmlnamesfirstlevel.Rows[j]["SubModuleName"].ToString() + "</a>" +
                                //                                "</li>";

                                submodulelinks = submodulelinks + dynamicmenulinksSecondlevel;

                                dynamicmenulinksSecondlevel = "";
                                dynamicmenulinksfirstlevel = "";
                            }
                            if (submodulelinks!="")
                            {
                                dynamicmenulinksSecondlevel = " <ul class='mb-0 list-unstyled'> " + submodulelinks + "</ul>";
                            }
                            else
                            {
                                dynamicmenulinksSecondlevel = "";
                            }
                            
                            #endregion

                            //  <li class='menu-item-has-children'><a href='javascript:void(0);' title=''>About US</a>                                                         "+
                            //    <ul class='mb-0 list-unstyled'>                                                                                                              " +
                            //        <li><a href='#' title=''>R&R</a></li>                                                                                                    " +
                            //        <li><a href='#' title=''>Project</a></li>                                                                                                " +
                            //                                                                                                                                                 " +
                            //    </ul>                                                                                                                                        " +
                            //</li>  
                            if (dtmlnames.Rows[i]["ModuleName"].ToString().ToLower() == "dashboard")
                            {
                                if (UserRole== "COMM" )
                                {
                                    modulelinks = modulelinks + "<li class=''><a href='/APRR_PAPOLAVARAM/Views/CRRDashboard.aspx' title=''><i class='" + dtmlnames.Rows[i]["ICON"].ToString() + "'></i>&nbsp;" + dtmlnames.Rows[i]["ModuleName"].ToString() + " </a> </li>";

                                }
                                //else if (UserRole == "SUPT")
                                //{
                                //    modulelinks = modulelinks + "<li class=''><a href='/APRR_PAPOLAVARAM/Views/Dashboard.aspx' title=''><i class='" + dtmlnames.Rows[i]["ICON"].ToString() + "'></i>&nbsp;" + dtmlnames.Rows[i]["ModuleName"].ToString() + " </a> </li>";

                                //}
                                //else if (UserRole == "JD")
                                //{
                                //    modulelinks = modulelinks + "<li class=''><a href='/APRR_PAPOLAVARAM/Views/Dashboard.aspx' title=''><i class='" + dtmlnames.Rows[i]["ICON"].ToString() + "'></i>&nbsp;" + dtmlnames.Rows[i]["ModuleName"].ToString() + " </a> </li>";

                                //}
                                else if (UserRole == "COL")
                                {
                                    modulelinks = modulelinks + "<li class=''><a href='/APRR_PAPOLAVARAM/Views/CLDashboard.aspx' title=''><i class='" + dtmlnames.Rows[i]["ICON"].ToString() + "'></i>&nbsp;" + dtmlnames.Rows[i]["ModuleName"].ToString() + " </a> </li>";

                                }
                                else if (UserRole == "JC")
                                {
                                    modulelinks = modulelinks + "<li class=''><a href='/APRR_PAPOLAVARAM/Views/JCDashboard.aspx' title=''><i class='" + dtmlnames.Rows[i]["ICON"].ToString() + "'></i>&nbsp;" + dtmlnames.Rows[i]["ModuleName"].ToString() + " </a> </li>";

                                }
                                else if (UserRole == "DRO")
                                {
                                    modulelinks = modulelinks + "<li class=''><a href='/APRR_PAPOLAVARAM/Views/DRODashboard.aspx' title=''><i class='" + dtmlnames.Rows[i]["ICON"].ToString() + "'></i>&nbsp;" + dtmlnames.Rows[i]["ModuleName"].ToString() + " </a> </li>";

                                }
                                else if (UserRole == "AO")
                                {
                                    modulelinks = modulelinks + "<li class=''><a href='/APRR_PAPOLAVARAM/Views/LASuptDashboard.aspx' title=''><i class='" + dtmlnames.Rows[i]["ICON"].ToString() + "'></i>&nbsp;" + dtmlnames.Rows[i]["ModuleName"].ToString() + " </a> </li>";

                                }
                                else if (UserRole == "SA")
                                {
                                    modulelinks = modulelinks + "<li class=''><a href='/APRR_PAPOLAVARAM/Views/SADashboard.aspx' title=''><i class='" + dtmlnames.Rows[i]["ICON"].ToString() + "'></i>&nbsp;" + dtmlnames.Rows[i]["ModuleName"].ToString() + " </a> </li>";

                                }
                                else if (UserRole == "LAO")
                                {
                                    modulelinks = modulelinks + "<li class=''><a href='/APRR_PAPOLAVARAM/Views/LAODashboard.aspx' title=''><i class='" + dtmlnames.Rows[i]["ICON"].ToString() + "'></i>&nbsp;" + dtmlnames.Rows[i]["ModuleName"].ToString() + " </a> </li>";
                                }
                                else if (UserRole == "USER")
                                {
                                    modulelinks = modulelinks + "<li class=''><a href='/APRR_PAPOLAVARAM/Views/ReqrptDashBoard.aspx' title=''><i class='" + dtmlnames.Rows[i]["ICON"].ToString() + "'></i>&nbsp;Home</a> </li>";
                                }
                                else
                                {
                                    modulelinks = modulelinks + "<li class=''><a href='/APRR_PAPOLAVARAM/Views/UsrHome.aspx' title=''><i class='" + dtmlnames.Rows[i]["ICON"].ToString() + "'></i>&nbsp;Home</a> </li>";
                                }

                            }
                            else
                            {
                                modulelinks = modulelinks + "<li class='menu-item-has-children'><a href='javascript:void(0);' title=''><i class='"+dtmlnames.Rows[i]["ICON"].ToString()+"'></i>&nbsp;" + dtmlnames.Rows[i]["ModuleName"].ToString() + " </a> " +

                                                              dynamicmenulinksSecondlevel + "</li>";

                            }


                            submodulelinks = "";
                            dynamicmenulinksSecondlevel = "";
                        }
                        #endregion

                        lblmultilevelmenu.Text = modulelinks;
                        ////if (UserRole.ToLower().Contains("admin") || UserRole.ToLower().Trim() == "jc" || UserRole.ToLower().Trim() == "pd" || UserRole.ToLower().Trim() == "SECA")
                        //if (UserRole.ToString() == "ADMIN" || UserRole.ToString() == "JC" || UserRole.ToString() == "PD" || UserRole.ToString() == "SECA")
                        //{
                        //    pnldashboard.Visible = true;

                        //    lidashboard.Visible = true;
                        //    lblmultilevelmenu.Visible = true;
                        //}
                        //else
                        //{
                        //    pnldashboard.Visible = false;

                        //    lidashboard.Visible = false;
                        //    lblmultilevelmenu.Visible = true;

                        //}

                        ////pnldashboard.Visible = true;



                        //MyprofilePage.Visible = true;
                        //sidebar1_menu.Visible = true;

                        //string IsDefaultPwd = portalUser.IsDefaultPWD;
                        //if (IsDefaultPwd == "Y")
                        //{
                        //    MyprofilePage.Visible = false;
                        //    sidebar1_menu.Visible = false;
                        //}

                        //string IsProfileUpdate = portalUser.IsProfileupdate;
                        //if (IsProfileUpdate == "N")
                        //{
                        //    //MyprofilePage.Visible = false;
                        //    sidebar1_menu.Visible = false;
                        //}








                        //******* Dymanic Menu End*********************//




                        #endregion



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