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
    public partial class HabitationMasterReport : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Get_Habitation_MasterData();
            }
            
        }
        public void Get_Habitation_MasterData()
        {
            try
            {
                UsersBAL objbal = new UsersBAL();
                DataTable dt = objbal.Get_Habitation_MasterData();
                grdhabitationmasterreport.DataSource =dt;
                grdhabitationmasterreport.DataBind();
               
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void grdhabitationmasterreport_PreRender(object sender, EventArgs e)
        {
            if (grdhabitationmasterreport.Rows.Count > 0)
            {
                grdhabitationmasterreport.UseAccessibleHeader = true;
                grdhabitationmasterreport.HeaderRow.TableSection = TableRowSection.TableHeader;


            }
        }
    }
}