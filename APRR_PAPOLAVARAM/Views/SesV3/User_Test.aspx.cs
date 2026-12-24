using BAL;
using DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace APRR_PAPOLAVARAM.obj.Release.Package.PackageTmp.Views.SesV3
{
    public partial class User_Test : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Get_Secretariat_Village_List_Details();

            }
           
        }
        public void Get_Secretariat_Village_List_Details()
        {
            try
            {
                UsersBAL objbal = new UsersBAL();
                DataTable dt = objbal.Get_Secretariat_Village_List_Details();
                SecVillageListGrid.DataSource = dt;
                SecVillageListGrid.DataBind();

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}