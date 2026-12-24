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
    public partial class SesAdminCaliculation : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                //Random randnumber = new Random();
                //int randumnumbvalue = randnumber.Next(50, 100);
                //Get_SESData1(randumnumbvalue.ToString());
                //Get_SESData(randumnumbvalue.ToString());
            }

        }

        protected void btnsubmit_Click(object sender, EventArgs e)
        {
            Random randnumber = new Random();
            int randumnumbvalue = randnumber.Next(50,100);
           Get_SESData1(randumnumbvalue.ToString());
           Get_SESData(randumnumbvalue.ToString());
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
                    grdData.DataSource = ds.Tables[1];
                    grdData.DataBind();

                }

            }
            catch (Exception ex)
            {
            }


        }
        protected void grdData_PreRender(object sender, EventArgs e)
        {
            if (grdData.Rows.Count > 0)
            {
                grdData.UseAccessibleHeader = true;
                grdData.HeaderRow.TableSection = TableRowSection.TableHeader;
                grdData.FooterRow.TableSection = TableRowSection.TableFooter;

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
                    grdData1.DataSource = ds.Tables[0];
                    grdData1.DataBind();

                }

            }
            catch (Exception ex)
            {
            }


        }
        protected void grdData1_PreRender(object sender, EventArgs e)
        {
            if (grdData1.Rows.Count > 0)
            {
                grdData1.UseAccessibleHeader = true;
                grdData1.HeaderRow.TableSection = TableRowSection.TableHeader;
                grdData1.FooterRow.TableSection = TableRowSection.TableFooter;

            }
        }

    }
}