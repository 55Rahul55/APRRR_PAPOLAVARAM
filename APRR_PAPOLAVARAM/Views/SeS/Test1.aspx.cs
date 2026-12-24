using BAL;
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

namespace APRR_PAPOLAVARAM.Views.SeS
{
    public partial class Test1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
            }

        }

        protected void btnsubmit_Click(object sender, EventArgs e)
        {
            Get_SESData(txtinput.Text);
        }
        protected void Get_SESData(string percentagevalue)
        {
            try
            {

                DataSet ds = new DataSet();
                sesDropdownBal obj = new sesDropdownBal();

                ds = obj.Get_DynamicSesData(percentagevalue);

                if (ds.Tables[1].Rows.Count > 0)
                {
                    grddata.DataSource = ds.Tables[1];
                    grddata.DataBind();

                }

            }
            catch (Exception ex)
            {
            }


        }

        protected void grdReqReport_PreRender(object sender, EventArgs e)
        {
            if (grddata.Rows.Count > 0)
            {
                grddata.UseAccessibleHeader = true;
                grddata.HeaderRow.TableSection = TableRowSection.TableHeader;
                grddata.FooterRow.TableSection = TableRowSection.TableFooter;

            }
        }
    }
}