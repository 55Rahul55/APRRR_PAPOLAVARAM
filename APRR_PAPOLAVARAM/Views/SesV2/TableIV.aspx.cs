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
using System.Web.Services;
using Newtonsoft.Json;
using System.Web.Script.Serialization;

namespace APRR_PAPOLAVARAM.Views.SesV2
{
    public partial class TableIV : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["PortalUser"] == null)
            {
                Response.Redirect("/APRR_PAPOLAVARAM/Views/Login.aspx");
            }
            else
            {
                GetReqLand();
            }
        }


        private void GetReqLand()
        {
            try
            {
                sesDropdownBal obj = new sesDropdownBal();
                DataTable dt = obj.GetAbstractOfHabitationsSocialstatus();
                if (dt.Rows.Count > 0)
                {
                    gvreqland.DataSource = dt;
                    gvreqland.DataBind();
                }
                else
                {
                    gvreqland.DataSource = null;
                    gvreqland.DataBind();

                }
            }
            catch (Exception ex)
            {

                ex.Message.ToString();
            }

        }

        decimal total_acres = 0;
        protected void gvreqland_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {

                    total_acres += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "PDF_SC"));
                }
                if (e.Row.RowType == DataControlRowType.Footer)
                {
                   
                    Label lbltotalaceres = (Label)e.Row.FindControl("lbltotalaceres");
                    lbltotalaceres.Text = total_acres.ToString();
                }
            }
            catch (Exception Ex)
            {

                Ex.Message.ToString();
            }
        }
    }
}