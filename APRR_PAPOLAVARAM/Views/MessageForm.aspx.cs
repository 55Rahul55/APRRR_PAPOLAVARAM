using APRR_PAPOLAVARAM.Utillities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace APRR_PAPOLAVARAM.Views
{
    public partial class MessageForm : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                divChangePWD.Visible = false;
                divProfile.Visible = false;
                try
                {
                    if (Request != null && Request.QueryString["?enc"] != null)
                    {
                        string encryptedqstring = Request.QueryString["?enc"].Replace(" ", "+");
                        string decryptedqstring = QStringEncDecrypt.Decrypt(encryptedqstring);
                        string[] QueryStringparameters = decryptedqstring.Split(new char[] { '&' });
                        if (QueryStringparameters != null && QueryStringparameters[0] == "PWD")
                        {
                            divChangePWD.Visible = true;
                        }
                        else if (QueryStringparameters != null && QueryStringparameters[0] == "PRO")
                        {
                            divProfile.Visible = true;
                        }
                    }

                }
                catch (Exception)
                {

                    throw;
                }
            }
        }
    }
}