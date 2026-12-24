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
    public partial class LAO_TreeStructures_Abstract_Report : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Get_LAO_Wise_Tree();

            }

        }
        public void Get_LAO_Wise_Tree()
        {
            try
            {
                UsersBAL objbal = new UsersBAL();
                DataTable dt = objbal.Get_LAO_Wise_Tree();
                grdlaotreewisestruct.DataSource = dt;
                grdlaotreewisestruct.DataBind();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void grdlaotreewisestruct_PreRender(object sender, EventArgs e)
        {
            if (grdlaotreewisestruct.Rows.Count > 0)
            {
                grdlaotreewisestruct.UseAccessibleHeader = true;
                grdlaotreewisestruct.HeaderRow.TableSection = TableRowSection.TableHeader;
               // grdlaotreewisestruct.FooterRow.TableSection = TableRowSection.TableFooter;

            }

        }
    }
}