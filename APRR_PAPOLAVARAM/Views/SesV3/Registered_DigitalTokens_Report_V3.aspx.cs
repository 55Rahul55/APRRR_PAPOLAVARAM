using BAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace APRR_PAPOLAVARAM.Views.SesV3
{
    public partial class Registered_DigitalTokens_Report : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {


                Get_RegisterDigitalToken();
            }
        }
        public void Get_RegisterDigitalToken()
        {
            try
            {
                UsersBAL objbal = new UsersBAL();
                DataTable dt = objbal.Get_Register_DigitalToken_Report();
                RegisterDigitalToken.DataSource = dt;
                RegisterDigitalToken.DataBind();

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}