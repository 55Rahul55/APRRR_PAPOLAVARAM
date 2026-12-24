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
    public partial class TokenValidation : System.Web.UI.Page
    {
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
                            hfuserid.Value = userId;
                            Bindtoken();
                        }

                    }
                }
            }
            catch (Exception)
            {

                throw;
            }
        }
        public void Bindtoken()
        {
            SignBAL sbal = new SignBAL();
            DataTable dt = sbal.ValidateSign(hfuserid.Value, "");
            if (dt.Rows.Count > 0)
            {
                hdntokentype.Value = dt.Rows[0]["TokenType"].ToString();
            }
            else
            {
                hdntokentype.Value = "";
            }
        }
        //protected void btnSign_Click(object sender, EventArgs e)
        //{
        //    //ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Saved!',' Data Inserted Successfully','success');", true);
        //    try
        //    {
        //        TokenEncryBAL obj = new TokenEncryBAL();
        //        UserRecordWiseHashCode_Params TokenParams = new UserRecordWiseHashCode_Params();
        //        Random r = new Random();
        //        string RandomID = r.Next(10000, 99999).ToString("D5");


        //        TokenParams.ProjectID = "";
        //        TokenParams.UniqueID = RandomID;
        //        TokenParams.Token_ID = hdnKeyID.Value;
        //        TokenParams.DigitalTokenKeyID = hdntokenID.Value;
        //        TokenParams.SigningText = hdnUserData.Value;
        //        TokenParams.HashCode = hdnsignedData.Value; 
        //        TokenParams.CreatedBy = hdnUserID.Value;
        //        DataTable result = obj.Insert_DigitalToken_UserRecordWiseHashCode_Details(TokenParams);


        //        if (result.Rows.Count > 0)  
        //        {
        //            if (result.Rows[0]["ID"].ToString() == "1")
        //            {

        //                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Saved!',' Data Inserted Successfully','success');", true);
        //            }
        //            else if (result.Rows[0]["ID"].ToString() == "2")
        //            {
        //                //Unique Code already Available

        //                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Saved!',' Unique Code already Available !','success');", true);
        //            }
        //            else
        //            {
        //                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error','Something Went Wrong ','error');", true);
        //            }

        //        }
        //        else
        //        {
        //            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error','Data Insertion Failed ','error');", true);
        //        }

        //    }
        //    catch (Exception ex)
        //    {

        //        throw;
        //    }
        //}

    }
}