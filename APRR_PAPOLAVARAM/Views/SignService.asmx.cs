using APRR_PAPOLAVARAM.Utillities;
using BAL;
using DAL;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;

namespace APRR_PAPOLAVARAM.Views
{
    /// <summary>
    /// Summary description for SignService
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
     [System.Web.Script.Services.ScriptService]
    public class SignService : System.Web.Services.WebService
    {

        [WebMethod]
        public string HelloWorld()
        {
            return "Hello World";
        }

        [WebMethod(EnableSession =true)]
        
        public string Validate(string tokenid)
        {
            UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
            string userid = portalUser.UserID;
            
            SignBAL sb = new SignBAL();
            if (userid!="" && tokenid!="")
            {
                DataTable dt = sb.ValidateSign(userid, tokenid);
                if (dt.Rows.Count>0)
                {
                    //	[TokenType], [Tokenassignto], [Token_ID], [Issuer_Name], [Serial_Number], [Org_Name], [Address], [label_No], [Valid_From], [Valid_To], [Encryptiontype], [CreatedBy], [CreatedDate], [UpdatedBy], [UpdatedDate], [Is_Active]
                    //string TokenType = dt.Rows[0]["TokenType"].ToString();
                    //string Tokenassignto = dt.Rows[0]["Tokenassignto"].ToString();
                    string Token_ID = dt.Rows[0]["Token_ID"].ToString();
                    //string Issuer_Name = dt.Rows[0]["Issuer_Name"].ToString();
                    //string Serial_Number = dt.Rows[0]["Serial_Number"].ToString();
                    //string Org_Name = dt.Rows[0]["Org_Name"].ToString();
                    //string Address = dt.Rows[0]["Address"].ToString();
                    //string Valid_From = dt.Rows[0]["Valid_From"].ToString();
                    //string Valid_To = dt.Rows[0]["Valid_To"].ToString();
                    //string Key_ID = dt.Rows[0]["KeyID"].ToString();
                    if (Token_ID!="")
                    {
                        if (Token_ID.ToLower().Trim()== tokenid.ToLower().Trim())
                        {
                            return "Success";
                        }
                        else
                        {
                            return "Mismatch";
                        }
                    }
                    else
                    {
                        return "Notexist";
                    }
                  
                }
                else
                {
                    return "Notexist";
                }
            }
           
            return "";
        }


        [WebMethod]
        public  string Insert_UserTokenRegistration(string ProjectID, string UniqueID, string Token_ID, string DigitalTokenKeyID, string SigningText, string HashCode, string CreatedBy)
        {
            //string url = string.Empty;
            //string RowId = Session["RowID"].ToString();
            //string HHSID = Session["HHSID"].ToString();
            string Result = string.Empty;
            DataTable dt = new DataTable();
            try
            {

                TokenEncryBAL obj = new TokenEncryBAL();
                DataTable result = obj.Insert_DigitalToken_UserRecordWiseHashCode_Details(ProjectID, UniqueID, Token_ID, DigitalTokenKeyID, SigningText, HashCode, CreatedBy);


                //sesDropdownBal obj_dal = new sesDropdownBal();
                //string Remarks = "";
                //DataTable dt_upate = obj_dal.UpdatePSConfirmation(RowId, HHSID, Remarks);
                //if (dt.Rows.Count > 0)
                //{
                //    string ID = dt.Rows[0]["ID"].ToString();
                //    if (ID == "1")
                //    {
                //       url = "HHSfamilyConformation.aspx?" + QStringEncDecrypt.Encrypt("HHSID=" + HHSID);

                //    }
                //    else {
                //        url = "";
                //    }

                   
                //}


                if (result.Rows.Count > 0)
                {
                    Result = result.Rows[0]["ID"].ToString();
                    if (result.Rows[0]["ID"].ToString() == "1") // && url != ""
                    {
                       
                        return "Success";
                    }
                    else if (result.Rows[0]["ID"].ToString() == "2")
                    {
                        return "Already Existed";
                    }
                    else
                    {
                        return "Something Went Wrong";
                    }
                }
                else {
                    return "Insertion Failed";
                }


                }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
            return Result;
        }

        

    }
}
