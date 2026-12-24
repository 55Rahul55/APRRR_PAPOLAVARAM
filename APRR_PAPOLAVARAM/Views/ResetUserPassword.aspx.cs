using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BAL;

namespace APRR_PAPOLAVARAM.Views
{
    public partial class ResetUserPassword : System.Web.UI.Page
    {
        sesDropdownBal obj = new sesDropdownBal();
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            if (txtUser.Text != "")
            {
                DataTable dt = obj.ResetUserPwdByAdmin(txtUser.Text);
                if(dt.Rows.Count>0)
                {
                    string Id = dt.Rows[0]["ID"].ToString();
                    if(Id=="1")
                    {
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success','Password Reset Successful.','success');", true);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error','Failed to Reset Password','error');", true);
                    }
                }
            }
        }
    }
}