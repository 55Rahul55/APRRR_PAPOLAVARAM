using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace APRR_PAPOLAVARAM.Views
{
    public partial class Logout : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            //#region " Browser History "
            //HttpBrowserCapabilities getbrowser = Request.Browser;
            //try
            //{
            //    string Type = getbrowser.Type;
            //    string browsername = getbrowser.Browser;
            //    string version = getbrowser.Version;
            //    string Platform = getbrowser.Platform;
            //    string formurl = HttpContext.Current.Request.Url.AbsoluteUri;
            //    HttpRequest request = base.Request;
            //    string IPAddress = request.UserHostAddress;

            //    bool Result = false;
            //    BrowserHistoryBAL TAction = new BrowserHistoryBAL();
            //    Result = TAction.InsertBrowserDetails(Type, browsername, version, IPAddress.Trim(), Platform, formurl, "Logout");
            //}
            //catch (Exception ex)
            //{


            //}

            //#endregion

            var sd = new SessionIDManager();
            string newsession = sd.CreateSessionID(HttpContext.Current);
            bool isRedirected = false;
            bool isAdded = false;
            sd.SaveSessionID(HttpContext.Current, newsession, out isRedirected, out isAdded);
            //if (!IsPostBack)
            //{
            Session.Clear();
            Session.RemoveAll();
            Session.Abandon();

            if (Session["PortalUser"] != null)
            {
                Session["PortalUser"] = null;
            }
            Response.Redirect("/APRRPACK/Views/Login.aspx");
        }
    }
}