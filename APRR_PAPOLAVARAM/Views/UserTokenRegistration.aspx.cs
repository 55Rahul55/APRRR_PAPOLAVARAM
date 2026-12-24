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
    public partial class UserTokenRegistration : System.Web.UI.Page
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
                            string userId  = portalUser.UserID.ToString();
                            hdnUserID.Value = userId;

                        }
                        
                    }
                }
            }
            catch (Exception)
            {

                throw;
            }
        }

        [WebMethod]
        public static string Insert_UserTokenRegistration(string Token_ID, string Issuer_Name, string Serial_Number,
                                                      string Org_Name, string Address, string label_No,
                                                    DateTime Valid_From, DateTime Valid_To, string Createdby,
                                                    string TokenType, string Tokenassignto, string Encryptiontype, string KeyID)
        {
            // List<ListItem> lst = new List<ListItem>();
            string Result = string.Empty;
            DataTable dt = new DataTable();
            try
            {
                
                    RequestsBAL obj = new RequestsBAL();
                    dt = obj.Insert_UserTokenRegistration(Token_ID, Issuer_Name, Serial_Number, Org_Name, Address, label_No, Valid_From, Valid_To, Createdby, TokenType, Tokenassignto, Encryptiontype, KeyID);
                
                Result = dt.Rows[0]["ID"].ToString();
                
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
            return Result;
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            //UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
            //RequestsBAL obj = new RequestsBAL();
            
            //string Token_ID = hdntokenid.Value;
            //string Issuer_Name = hdnissuerName.Value;
            //string Serial_Number = hdnSerialNo.Value;
            //string Org_Name = hdnOrgName.Value;
            //string Address = hdnAddress.Value;
            //string label_No = hdnLblNum.Value;
            //string Valid_From = hdnValidFrom.Value;
            //string Valid_To = hdnValidTo.Value;
            //string Createdby = portalUser.UserID;
            //string Is_Active = "";

            //  int result = obj.Insert_UserTokenRegistration(Token_ID, Issuer_Name, Serial_Number,Org_Name,Address,label_No,Valid_From,Valid_To,Createdby,Is_Active);
            //if (result > 0)

            //{
            //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Saved!',' Data Inserted Successfully','success');", true);
                
            //}
            //else
            //{
            //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Failed',' Failed','Error');", true);
            //    return;
            //}


        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            Response.Redirect("UserTokenRegistration.aspx");
        }
    }
}