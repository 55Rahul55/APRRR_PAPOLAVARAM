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
    public partial class Hourly_Report : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Get_Hourlydata();
        }
        public void Get_Hourlydata()
        {
            try
            {
                UsersBAL objbal = new UsersBAL();
                DataSet ds = objbal.Get_Hourlydata();
                pyshourlygrid.DataSource = ds.Tables[0];
                pyshourlygrid.DataBind();

                Mrohourlygrid.DataSource = ds.Tables[1];
                Mrohourlygrid.DataBind();

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        
        protected void pyshourlygrid_PreRender(object sender, EventArgs e)
        {
            if (pyshourlygrid.Rows.Count > 0)
            {
                pyshourlygrid.UseAccessibleHeader = true;
                pyshourlygrid.HeaderRow.TableSection = TableRowSection.TableHeader;


            }
        }
        protected void Mrohourlygrid_PreRender(object sender, EventArgs e)
        {
            if (Mrohourlygrid.Rows.Count > 0)
            {
                Mrohourlygrid.UseAccessibleHeader = true;
                Mrohourlygrid.HeaderRow.TableSection = TableRowSection.TableHeader;


            }
        }

    }
}