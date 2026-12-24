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
    public partial class Test2 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                
            }
        }

        protected void btnsubmit_Click(object sender, EventArgs e)
        {
            Get_SESData1(txtinput.Text);
            Get_SESData(txtinput.Text);
            
        }
        protected void gridData_PreRender(object sender, EventArgs e)
        {
            if (gridData.Rows.Count > 0)
            {
                gridData.UseAccessibleHeader = true;
                gridData.HeaderRow.TableSection = TableRowSection.TableHeader;
                gridData.FooterRow.TableSection = TableRowSection.TableFooter;

            }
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
                    gridData.DataSource = ds.Tables[1];
                    gridData.DataBind();

                }

            }
            catch (Exception ex)
            {
            }


        }
        protected void Get_SESData1(string percentagevalue)
        {
            try
            {

                DataSet ds = new DataSet();
                sesDropdownBal obj = new sesDropdownBal();

                ds = obj.Get_DynamicSesData(percentagevalue);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    gvdata1.DataSource = ds.Tables[0];
                    gvdata1.DataBind();

                }

            }
            catch (Exception ex)
            {
            }


        }
        protected void Get_SESData2(string percentagevalue)
        {
            try
            {

                DataSet ds = new DataSet();
                sesDropdownBal obj = new sesDropdownBal();

                ds = obj.Get_DynamicSesData(percentagevalue);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    grdData2.DataSource = ds.Tables[0];
                    grdData2.DataBind();

                }

            }
            catch (Exception ex)
            {
            }


        }

        protected void DropDownList1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (DropDownList1.Text == "2")
            {
                Get_SESData2(txtinput.Text);
            }
            else
            {

            }
            


        }
    }
}