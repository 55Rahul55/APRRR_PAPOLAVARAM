using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
namespace APRR_PAPOLAVARAM.Views.SesV3
{
    public partial class PYS_FAMILY_MEMBERS_DETAILS_EDIT_NEW : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        
        public void gridcoloumns()
        {
            DataTable dt = new DataTable();
            DataRow dr = null;

            dt.Columns.Add(new DataColumn("RowNumber", typeof(string)));
            dt.Columns.Add(new DataColumn("headoffamily", typeof(string)));
            dt.Columns.Add(new DataColumn("Relation", typeof(string)));
            dt.Columns.Add(new DataColumn("RelationMember", typeof(string)));
            dr = dt.NewRow();

            dr["RowNumber"] = 1;
            dr["headoffamily"] = ddlhead.SelectedItem.Text;
            dr["Relation"] = string.Empty;
            dr["RelationMember"] = string.Empty;

            dt.Rows.Add(dr);
            ViewState["Grid"] = dt;
            headsavegrid.DataSource = dt;
            headsavegrid.DataBind();
        }

        protected void btnheadsave_Click(object sender, EventArgs e)
        {
            gridcoloumns();
        }

        protected void headsavegrid_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        }
    }
}