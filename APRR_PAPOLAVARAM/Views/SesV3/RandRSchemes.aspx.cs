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
    public partial class RandRSchemes : System.Web.UI.Page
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
                string user = hdnuserid.Value.ToLower().Contains("admin") ? "0" : hdnuserid.Value;
                Get_randrSchemes_Details(user);
            }
        }


        public void Get_randrSchemes_Details(string userid)
        {
            try
            {
                UsersBAL objbal = new UsersBAL();
                DataTable dt = objbal.Get_randrSchemes_Details(userid);
                randrgrid.DataSource = dt;
                randrgrid.DataBind();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}