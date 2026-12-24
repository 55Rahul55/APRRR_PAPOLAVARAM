using APRR_PAPOLAVARAM.Utillities;
using BAL;
using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace APRR_PAPOLAVARAM.Views
{
    public partial class UsrHome : System.Web.UI.Page
    {
        UsersBAL objbal = new UsersBAL();
        int ValidTill = 0;
        protected void Page_Load(object sender, EventArgs e)
        {
            UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
            string Userid = "";

            if (portalUser != null)
            {
                Userid = portalUser.UserID.ToString();


            }
            if (!IsPostBack)
            {
                //ValidTill validTillDate   LastLogin Is_ValidityWarningConsidered

                DataTable dt = objbal.GetUserTokenValidationWarning(Userid);

                if (dt.Rows.Count > 0)
                {
                    if (Convert.ToInt32(dt.Rows[0]["ValidTill"].ToString()) < 8)
                    {

                        if (string.IsNullOrEmpty(dt.Rows[0]["LastLogin"].ToString()))
                        {

                            lblTokenID.Text = dt.Rows[0]["validTillDate"].ToString();
                            ScriptManager.RegisterStartupScript(this, GetType(), "myModal", "$('#exampleModal').modal('show');", true);


                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, GetType(), "myModal", "$('#exampleModal').modal('hide');", true);
                        }
                        if (!string.IsNullOrEmpty(dt.Rows[0]["LastLogin"].ToString()) && Convert.ToInt32(dt.Rows[0]["LastLogin"].ToString()) > 0)
                        {
                            lblTokenID.Text = dt.Rows[0]["validTillDate"].ToString();
                            ScriptManager.RegisterStartupScript(this, GetType(), "myModal", "$('#exampleModal').modal('show');", true);

                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, GetType(), "myModal", "$('#exampleModal').modal('hide');", true);
                        }

                    }

                }



            }

            
        }

        protected void btnValidity_Click(object sender, EventArgs e)
        {
            UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
            DataTable dt1 = objbal.UpdateUserTokenValidationWarning(portalUser.UserID.ToString());

            if (dt1.Rows[0]["ID"].ToString() == "1")
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "myModal", "$('#exampleModal').modal('hide');", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, typeof(Page), "script", "Message('Error','Failed to Update!','error')", true);

            }


        }
    }
}