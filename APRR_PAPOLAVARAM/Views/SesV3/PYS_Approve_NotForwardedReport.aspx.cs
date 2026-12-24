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
    public partial class PYS_Approve_NotForwardedReport : System.Web.UI.Page
    {
        UsersBAL objbal = new UsersBAL();
        protected void Page_Load(object sender, EventArgs e)
        {
            UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
            string HabitationID = "";
           
            if (portalUser != null)
            {
                HabitationID = portalUser.Habitation_ID.ToString();
                hdnhabitationid.Value = HabitationID;
            }
            if (!IsPostBack)
            {
                Get_PYS_Approve_NotForwardedReport(HabitationID);


            }
        }

        public void Get_PYS_Approve_NotForwardedReport(string HabitationID)
        {
            try
            {
                UsersBAL objbal = new UsersBAL();
                DataTable dt = objbal.Get_PYS_Approve_NotForwardedReport(HabitationID);
                notforwardedreportgrid.DataSource = dt;
                notforwardedreportgrid.DataBind();

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void notforwardedreportgrid_PreRender(object sender, EventArgs e)
        {
            if (notforwardedreportgrid.Rows.Count > 0)
            {
                notforwardedreportgrid.UseAccessibleHeader = true;
                notforwardedreportgrid.HeaderRow.TableSection = TableRowSection.TableHeader;


            }
        }
    }
}