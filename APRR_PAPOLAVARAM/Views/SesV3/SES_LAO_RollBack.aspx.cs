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
    public partial class SES_LAO_RollBack : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnsubmit_Click(object sender, EventArgs e)
        {
            try
            {
                UsersBAL objbal = new UsersBAL();
                addmenu objadd = new addmenu();
                string ID = txtID.Text;
                if (string.IsNullOrEmpty(ID))
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error','Please Enter ID','error');", true);
                    return;
                }
                string aadhar = txtaadhar.Text;
                if (string.IsNullOrEmpty(aadhar))
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error','Please Enter Aadhar','error');", true);
                    return;
                }
                string subdivision = txtsubdivision.Text;
                if (string.IsNullOrEmpty(subdivision))
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error','Please Enter SubDivision','error');", true);
                    return;
                }
                string extent = txtextent.Text;
                if (string.IsNullOrEmpty(extent))
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error','Please Enter Extent','error');", true);
                    return;
                }
                objadd.ID = txtID.Text;
                objadd.aadhar = txtaadhar.Text;
                objadd.subdivision = txtsubdivision.Text;
                objadd.extent = txtextent.Text;
                DataTable dtaddmenu = objbal.update_Deletion(txtID.Text, txtaadhar.Text, txtsubdivision.Text, txtextent.Text);
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('success','Data Submitted Successfully','alert');", true);
                clear();

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public void clear()
        {
           
            txtID.Text = "";
            txtaadhar.Text = "";
            txtsubdivision.Text = "";
            txtextent.Text = "";
        }
    }
}