using BAL;
using DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;
namespace APRR_PAPOLAVARAM.Views
{
    public partial class ValidatingToken : System.Web.UI.Page
    {
        RequestsBAL obj = new RequestsBAL();
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                Page.MaintainScrollPositionOnPostBack = true;
                if (Session["LoginUserName"] == null)
                {
                    Response.Redirect("/APRRPACK/Views/Login.aspx");
                }
                else
                {
                    if (!IsPostBack)
                    {
                        UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];


                        if (portalUser != null)
                        {
                            string userId = portalUser.UserID.ToString();
                            hdnUserID.Value = userId;
                            Get_TokenData(userId);
                        }

                    }
                }
            }
            catch (Exception)
            {

                throw;
            }
        }

        public void Get_TokenData(string userid)
        {
            try
            {
                DataTable dtToken = new DataTable();


                dtToken = obj.GetTokenDetails(hdnUserID.Value);
                if (dtToken.Rows.Count > 0)
                {
                    if (hdntokenID.Value.ToString() == "")
                    {
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Failed',' No Digital Sign Device is Connected, Please Connect Device','Error');", true);
                    }
                    else
                    {
                        if (dtToken.Rows[0]["Token_ID"].ToString() == hdntokenID.Value.ToString())
                        {
                            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Saved!','Token Matched','success');", true);
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Failed',' Token Not Matched','Error');", true);
                        }
                    }


                }


                }
            catch (Exception)
            {

                throw;
            }
        }

        protected void btnSign_Click(object sender, EventArgs e)
        {

        }
    }
}