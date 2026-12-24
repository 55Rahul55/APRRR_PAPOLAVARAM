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
    public partial class Polavaram_Data_Search_V3 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        protected void btnget_Click(object sender, EventArgs e)
        {
            try
            {
                if (ddlSearchIn.SelectedIndex == 0 && ddlSearchList.SelectedIndex == 0 && string.IsNullOrEmpty(txthhsid.Text))
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error','Please Fill the Required Fields','error');", true);
                }
                else if (ddlSearchIn.SelectedIndex == 0)
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error','Please Select the SearchIn Dropdown','error');", true);
                    ddlSearchIn.Focus();
                }
                else if (ddlSearchList.SelectedIndex == 0)
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error','Please Select the SearchBy Dropdown','error');", true);
                    ddlSearchList.Focus();
                }
                else if (string.IsNullOrEmpty(txthhsid.Text))
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error','Please Enter the Search Term','error');", true);
                    txthhsid.Focus();
                }
                else
                {
                    GetSearchDetails(ddlSearchIn.SelectedItem.Value, ddlSearchList.SelectedItem.Value, txthhsid.Text);
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        private void GetSearchDetails(string SearchIn, string SearchBy, string SearchValue)
        {
            try
            {
                UsersBAL objbal = new UsersBAL();
                DataTable dt = objbal.Get_Polavaram_Data_Search(SearchIn, SearchBy, SearchValue);
                if (SearchIn == "1")
                {
                    gd_SearchData.DataSource = dt;
                    gd_SearchData.DataBind();
                    divSesData.Visible = false;
                    divnew.Visible = true;
                }
                else if (SearchIn == "2")
                {
                    gd_SearchData_Ses.DataSource = dt;
                    gd_SearchData_Ses.DataBind();
                    divnew.Visible = false;
                    divSesData.Visible = true;
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        protected void gd_SearchData_PreRender(object sender, EventArgs e)
        {
            if (gd_SearchData.Rows.Count > 0)
            {
                gd_SearchData.UseAccessibleHeader = true;
                gd_SearchData.HeaderRow.TableSection = TableRowSection.TableHeader;
                // sespendinggrid.FooterRow.TableSection = TableRowSection.TableFooter; 

            }
        }

        protected void gd_SearchData_Ses_PreRender(object sender, EventArgs e)
        {
            if (gd_SearchData.Rows.Count > 0)
            {
                gd_SearchData.UseAccessibleHeader = true;
                gd_SearchData.HeaderRow.TableSection = TableRowSection.TableHeader;
                // sespendinggrid.FooterRow.TableSection = TableRowSection.TableFooter; gd_SearchData_Ses_PreRender

            }
        }

    }
}