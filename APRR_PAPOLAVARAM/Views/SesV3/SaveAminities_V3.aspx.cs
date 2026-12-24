using BAL;
using DAL;
using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using APRR_PAPOLAVARAM.Utillities;
using System.Configuration;
using System.IO;
using System.Text.RegularExpressions;

namespace APRR_PAPOLAVARAM.Views.SesV3
{
    public partial class SaveAminities_V3 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            DataTable dtaminities = Session["Aminitieas"] as DataTable;
            gridtable.DataSource = dtaminities;
            gridtable.DataBind();
        }

        decimal Totalarea = 0;
        decimal Totalcost = 0;

        #region Gridview Events

        protected void gridtable_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    Totalarea += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "Area"));
                    Totalcost += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "Cost"));
                }
                if (e.Row.RowType == DataControlRowType.Footer)
                {
                    Label lblcount = (Label)e.Row.FindControl("totalarea");
                    lblcount.Text = Totalarea.ToString();
                    Label lblcost = (Label)e.Row.FindControl("totalcost");
                    lblcost.Text = Totalcost.ToString();
                }
            }
            catch (Exception Ex)
            {

                throw Ex;
            }

        }
        protected void gridtable_PreRender(object sender, EventArgs e)
        {
            if (gridtable.Rows.Count > 0)
            {
                gridtable.UseAccessibleHeader = true;
                gridtable.HeaderRow.TableSection = TableRowSection.TableHeader;
                gridtable.FooterRow.TableSection = TableRowSection.TableFooter;

            }
        }

        #endregion


    }
}