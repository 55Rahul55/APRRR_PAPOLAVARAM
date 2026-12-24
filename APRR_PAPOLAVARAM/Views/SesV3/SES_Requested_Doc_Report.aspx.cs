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
    public partial class SES_Requested_Doc_Report : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
            if (portalUser != null)
            {
                string UserId = string.Empty;
                UserId = portalUser.UserID.ToString();
                hdncreatedby.Value = UserId;
            }
            if (!IsPostBack)
            {

                Get_Requested_Doc_Report(hdncreatedby.Value);

            }

        }

        public void Get_Requested_Doc_Report(string userid)
        {
            try
            {
                UsersBAL objbal = new UsersBAL();
                DataTable dt = objbal.Get_Requested_Doc_Report(userid);
                requesteddocgrid.DataSource = dt;
                requesteddocgrid.DataBind();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}