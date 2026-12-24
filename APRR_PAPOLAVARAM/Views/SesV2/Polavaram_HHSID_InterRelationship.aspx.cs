using BAL;
using DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace APRR_PAPOLAVARAM.Views.SesV2
{
    public partial class Polavaram_HHSID_InterRelationship : System.Web.UI.Page
    {
       
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {

            } 
        }
        UsersBAL objbal = new UsersBAL();
        protected void btnget_Click(object sender, EventArgs e)
        {
            get_polavaramdata_HHSID(txthhsid.Text);
        }
        public void get_polavaramdata_HHSID(string hhsid)
        {
            try
            {
                UsersBAL objbal = new UsersBAL();
                DataTable dt = objbal.get_polavarammasterdata_HHSID(hhsid);
                polavaramdatagrid.DataSource = dt;
                polavaramdatagrid.DataBind();
                if (dt.Rows.Count > 0)
                {
                    updatehhsid.Visible = true;
                }
                else
                {
                    updatehhsid.Visible = false;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void btnupdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txthhsidnew.Text))
                {
                    // int rowcnt = 0;
                    string familyid = string.Empty;
                    foreach (GridViewRow gvr in polavaramdatagrid.Rows)
                    {

                        CheckBox chk = (CheckBox)gvr.FindControl("chkitems");
                        if (chk != null & chk.Checked)
                        {
                            familyid = (gvr.Cells[2].FindControl("lblfamilyid") as Label).Text;
                            DataTable dtsavepoldetails = objbal.Update_OneHHSID_Another_FamilyID(txthhsidnew.Text, familyid);
                        }

                    }

                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('success','Data Submitted Successfully','alert');", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error','Please Enter Updated HouseHoleID','error');", true);
                }
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }
    }
}