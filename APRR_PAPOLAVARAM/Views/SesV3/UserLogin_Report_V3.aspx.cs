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
    public partial class UserLogin_Report_V3 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Get_UserLogin_Report();


            }
        }

        public void Get_UserLogin_Report()
        {
            try
            {
                UsersBAL objbal = new UsersBAL();
                DataTable dt = objbal.Get_UserLogin_Report();
                userloginreportgrid.DataSource = dt;
                userloginreportgrid.DataBind();

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

    }
}