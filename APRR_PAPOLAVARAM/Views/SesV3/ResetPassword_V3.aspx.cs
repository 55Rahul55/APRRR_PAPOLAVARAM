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
    public partial class ResetPassword_V3 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btn_Click(object sender, EventArgs e)
        {
            UsersBAL balobj = new UsersBAL();
            try
            {
                string userid = txtuserid.Text;
                if (string.IsNullOrEmpty(userid))
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "EmptyuseridAlert", "Message('Error','Please Enter User ID.','error');", true);
                    return;
                }
                DataTable dtresetpassword = balobj.Insert_PasswordReset(txtuserid.Text);
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success','Data Submitted Successfully','success');", true);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        
          }
    }
}