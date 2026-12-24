using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using System.Net;
using System.Web.Services;
using BAL;
using DAL;
using System.Diagnostics;
using APRR_PAPOLAVARAM.Utillities;
using System.Text;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Web.Security;

namespace APRR_PAPOLAVARAM.Views
{
    public partial class User_Registration : System.Web.UI.Page
    {

        string RegistrtionID = string.Empty;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // txtDeptCategory.Visible = false;
                //divsbuc.Visible = false;
                Bind_DeptType();
                Bind_Districts();
                Bind_Departments();
            }
        }
        public void Bind_DeptType()
        {
            UsersBAL objbal = new UsersBAL();
            DataTable dtDept = new DataTable();
            ddlDept.Items.Clear();
            try
            {

                dtDept = objbal.Get_DeptType();
                if (dtDept.Rows.Count > 0)
                {
                    ddlDept.DataSource = dtDept;
                    ddlDept.DataTextField = "DepartmentName"; //DepartmentId	DepartmentName	
                    ddlDept.DataValueField = "DepartmentId";
                    ddlDept.DataBind();
                }
                ddlDept.Items.Insert(0, new ListItem("--Select--", "0"));

            }
            catch (Exception ex)
            {


            }

        }

        public void Bind_Districts()
        {
            UsersBAL objbal = new UsersBAL();
            DataTable dtDist = new DataTable();
            ddlDistrict.Items.Clear();
            try
            {
                dtDist = objbal.Get_Districts();
                if (dtDist.Rows.Count > 0)
                {
                    ddlDistrict.DataSource = dtDist;
                    ddlDistrict.DataTextField = "DistName"; //DistID	DistName	
                    ddlDistrict.DataValueField = "DistID";
                    ddlDistrict.DataBind();
                }
                ddlDistrict.Items.Insert(0, new ListItem("--Select--", "0"));

            }
            catch (Exception ex)
            {


            }

        }

        public void Bind_Departments()
        {
            UsersBAL objbal = new UsersBAL();
            DataTable dtDept = new DataTable();
            ddldepartment.Items.Clear();
            try
            {
                dtDept = objbal.Get_Departments();
                if(dtDept.Rows.Count>0)
                {
                    ddldepartment.DataSource = dtDept;
                    ddldepartment.DataTextField = "Dept_Name"; //Dept_Id,Dept_Name
                    ddldepartment.DataValueField = "Dept_Id";
                    ddldepartment.DataBind();
                        
                }
                ddldepartment.Items.Insert(0, new ListItem("--Select--", "0"));
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }


        public void ClearControls()
        {
            ddlprojectc.SelectedIndex = 0;
            ddlsubc.SelectedIndex = 0;
            hdnmandal.Value = "";
            hdnDistrict.Value = "";
            hdnvillage.Value = "";
            txtAgentname.Text = "";
            txtprojectName.Text = "";
            ddlDept.SelectedIndex = 0;
            ddlDeptCat.Items.Clear();
            txtName.Text = "";
            txtemail.Text = "";
            txtDesig.Text = "";
            txtConemail.Text = "";
            txtstreet.Text = "";
            ddlDistrict.SelectedIndex = 0;
            ddlvillage.Items.Clear();
            ddlmandal.Items.Clear();
            txtmobile.Text = "";
            txtconmobile.Text = "";
           // txtstate.Text = "";
            txtpincode.Text = "";
            checknote.Checked = false;
            txtotp.Text = "";
            txtsecname.Text = "";
            txtsecdes.Text = "";
            txtsecemail.Text = "";
            txtsecconemail.Text = "";
            txtsecmobile.Text = "";
            txtsecconmobile.Text = "";
            ddldepartment.SelectedIndex = 0;
            ScriptManager.RegisterStartupScript(this.Page,this.GetType(),"Script", "Resend()",true);

        }

        public string GetIP()
        {
            string ipaddress = string.Empty;
            ipaddress = Request.ServerVariables["HTTP_X_FORWARDED_FOR"];
            if (ipaddress == "" || ipaddress == null)
                ipaddress = Request.ServerVariables["REMOTE_ADDR"];

            return ipaddress;
        }

        //public void Bind_Mandal(string District)
        //{
        //    UsersBAL objbal = new UsersBAL();
        //    District = ddlDistrict.SelectedItem.Value;
        //    DataTable dtMandal = new DataTable();
        //    try
        //    {
        //        dtMandal = objbal.Get_Mandal(District);
        //        if (dtMandal.Rows.Count > 0)
        //        {
        //            ddlmandal.DataSource = dtMandal;
        //            ddlmandal.DataTextField = "MandalName"; //DistID	MandalID	MandalName
        //            ddlmandal.DataValueField = "MandalID";
        //            ddlmandal.DataBind();
        //        }
        //        ddlmandal.Items.Insert(0, new ListItem("--Select--", "0"));
        //        // ddlmandal.Items.Insert(0, new ListItem("ALL", "00"));
        //    }
        //    catch (Exception ex)
        //    {


        //    }

        //}



        public string savefile(string filetype, FileUpload file)
        {
            string dt = DateTime.Now.ToString("dd-MM-yyyy");
            string pathsave = string.Empty;
            try
            {
                string path = ConfigurationManager.AppSettings["APRR_PAPOLAVARAMRBRDOCs"] + "\\" + dt + "\\";
                // string path = ConfigurationManager.AppSettings["OTSPDF"] + "\\" + ddlJurisdiction.SelectedValue.ToString();
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }

                string fileName = string.Empty;
                if (file.FileName != "")
                {
                    fileName = Path.GetFileNameWithoutExtension(file.FileName);
                    String ret = Regex.Replace(fileName.Trim(), "[^A-Za-z0-9_. ]+", "");
                    pathsave = path + "\\" + ret + DateTime.Now.ToString("yyyyMMddHHmmssfff") + ".pdf";
                    file.SaveAs(pathsave);
                }
                return pathsave;
            }
            catch (Exception ex)
            {
                LogException logex = new LogException();
                Random rnErrorID = new Random();
                string SC = rnErrorID.Next(102, 999).ToString();
                logex.Log(new StackTrace(ex, true).ToString(), SC, ex.Message.Replace("\n", " "));
            }
            return pathsave;
        }


        protected void btnsubmit_Click(object sender, EventArgs e)
        {
            try
            {
                if (hdnotp.Value!="")
                {
                    if (txtotp.Text == hdnotp.Value)
                    {

                        if (fileproject.HasFile)
                        {
                            string filename = Path.GetFileName(fileproject.PostedFile.FileName);
                            string contentType = fileproject.PostedFile.ContentType;
                            using (Stream fs = fileproject.PostedFile.InputStream)
                            {
                                using (BinaryReader br = new BinaryReader(fs))
                                {
                                    UsersBAL obj = new UsersBAL();
                                    UserReg_Params regparams = new UserReg_Params();
                                   
                                    regparams.Agent_Dept_Name = txtAgentname.Text.Trim();
                                    regparams.Project_Name = txtprojectName.Text.Trim();
                                    regparams.Department_Type_ID = hdnDept.Value;
                                    // regparams.Department_Type_ID = ddlDept.SelectedItem.Value;
                                    // string Dept = ddlDept.SelectedItem.Value;
                                    if (ddlDept.SelectedItem.Value == "4")
                                    {
                                        regparams.Dept_Ctg_Other_Name = txtDeptCategory.Text.Trim();
                                        regparams.Department_Category_ID = "0";
                                    }
                                    else
                                    {
                                        regparams.Department_Category_ID = hdnDeptCategory.Value;
                                        // regparams.Department_Category_ID = ddlDeptCat.SelectedItem.Value;
                                        regparams.Dept_Ctg_Other_Name = "";
                                    }
                                    regparams.Authorized_Person_Name = txtName.Text.Trim();
                                    regparams.Designation = txtDesig.Text.Trim();
                                    regparams.Email = txtConemail.Text.Trim();
                                    regparams.Mobile = txtconmobile.Text.Trim();
                                    regparams.DNo_Street = txtstreet.Text.Trim();
                                    regparams.Village = hdnvillage.Value;
                                    // regparams.Village = ddlvillage.SelectedItem.Value;
                                    regparams.Mandal = hdnmandal.Value;
                                    // regparams.Mandal = ddlmandal.SelectedItem.Value;
                                    regparams.District = hdnDistrict.Value;
                                    // regparams.District = ddlDistrict.SelectedItem.Value;
                                    regparams.State = txtstate.Text.Trim();
                                    regparams.PinCode = txtpincode.Text.Trim();
                                    regparams.IPAddress = GetIP();
                                    regparams.File_Path = savefile("", fileproject);
                                    int size = Convert.ToInt32(Math.Round(((decimal)fileproject.PostedFile.ContentLength / (decimal)1024), 2));
                                    regparams.File_Size = size.ToString();
                                     regparams.Project_Category = ddlprojectc.SelectedValue.Trim();
                                    if(ddlprojectc.SelectedValue=="2")
                                    { 
                                        regparams.Project_Sub_Category = ddlsubc.SelectedValue.Trim();
                                    }
                                    else
                                    {
                                        regparams.Project_Sub_Category = DBNull.Value.ToString();
                                    }

                                    regparams.Govt_Name_Sec = txtsecname.Text.Trim();
                                    regparams.Govt_Designation = txtsecdes.Text.Trim();
                                    regparams.Govt_Mail_ID = txtsecemail.Text.Trim();
                                    regparams.Govt_Confirm_Mail = txtsecconemail.Text.Trim();
                                    regparams.Govt_Mobile_No = txtsecmobile.Text.Trim();
                                    regparams.Govt_Confirm_Mobile = txtsecconmobile.Text.Trim();
                                    regparams.Department = ddldepartment.SelectedValue.Trim();

                                    DataTable result = obj.Save_UserRegistration(regparams);
                                    //if (result > 0)

                                    if (result.Rows.Count > 0)  //@Registration_ID as ReturnValue 
                                    {
                                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Saved!','Submitted Successfully','success');", true);
                                        //Response.Redirect("Submitted Successfully");
                                        // lblRegID.Text = "Your Project ID/ Reference Number is " + result.Rows[0]["ReturnValue"].ToString()+", Please Note this Number for Future Correspondence";
                                        lblRegID.Text = "Your Project ID/ Reference Number is " + result.Rows[0]["ReturnValue"].ToString() + ", Please Note this Number for Future Correspondence";
                                        string msg = string.Format(SMSTemplates.ReferenceNo, txtprojectName.Text.Trim(), result.Rows[0]["ReturnValue"].ToString());
                                        string refnumber= result.Rows[0]["ReturnValue"].ToString();
                                        Session["RefNumber"] = refnumber;
                                        SendSMSService.Sendmessage(msg, txtconmobile.Text.Trim());
                                        //sendemail();
                                        ClearControls();
                                    }
                                    else
                                    {
                                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Failed','Data Insertion Failed','Error');", true);
                                        return;
                                    }
                                }
                            }
                        }
                    }
                    else
                    {

                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Invalid OTP!','Please enter Valid OTP','error');", true);
                    }
                }
             
            }
            catch (Exception ex)
            {
                //  ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Failed!','" + ex.Message.ToString() + "','error');", true);
            }

        }

      
        //email
        private void sendemail()
        {
            try
            {
               
                Sendmail sm = new Sendmail();
                //string toAddress, string fromAddress, string subject, string mailContent, string fullfilepat

                var Normaltext = Encoding.UTF8.GetBytes(Session["RefNumber"].ToString());
                var encryptedcode = MachineKey.Encode(Normaltext,MachineKeyProtection.All);


                string result = sm.SendMail(txtemail.Text.Trim(), "Support@aptonline.in","Update Password", " Please <a href=\"http://uat-apcrda.aptonline.in:8443/APRR_PAPOLAVARAM/Views/PasswordUpdate.aspx?ref="  + encryptedcode + "\">Click Here</a>  To Update Your Password", "");
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }

        
        protected void btnclear_Click(object sender, EventArgs e)
        {
            lblRegID.Text = "";
            ClearControls();
        }

        #region comment

        [WebMethod]
        public static List<ListItem> GetMandals(string did)
        {
            List<ListItem> lstmandal = new List<ListItem>();
            string jsonResult = "";
            try
            {

                UsersBAL objbal = new UsersBAL();
                DataTable ddtrev = objbal.Get_Mandal(did);

                try
                {

                    if (ddtrev.Rows.Count > 0)
                    {
                        foreach (DataRow dr in ddtrev.Rows)
                        {
                            lstmandal.Add(new ListItem { Value = dr["MandalID"].ToString(), Text = dr["MandalName"].ToString() });
                        }
                    }

                }
                catch (Exception ex)
                {


                }


            }
            catch (Exception ex)
            {
                throw;

            }

            return (lstmandal);
        }

        [WebMethod]
        public static List<ListItem> GetVillage(string did, string mid)
        {
            List<ListItem> lstmandal = new List<ListItem>();
            string jsonResult = "";
            try
            {

                UsersBAL objbal = new UsersBAL();
                DataTable ddtrev = objbal.Get_Village(did, mid);

                try
                {

                    if (ddtrev.Rows.Count > 0)
                    {
                        foreach (DataRow dr in ddtrev.Rows)
                        {
                            lstmandal.Add(new ListItem { Value = dr["VillageID"].ToString(), Text = dr["VillageName"].ToString() });
                        }
                    }

                }
                catch (Exception ex)
                {


                }


            }
            catch (Exception ex)
            {
                throw;

            }

            return (lstmandal);
        }

        [WebMethod]
        public static List<ListItem> GetDeptCategory(string DepartmentId)
        {
            List<ListItem> lstDept = new List<ListItem>();
            string jsonResult = "";
            try
            {
                UsersBAL objbal = new UsersBAL();
                DataTable ddtrev = objbal.Get_DeptCategory(DepartmentId);

                try
                {

                    if (ddtrev.Rows.Count > 0)
                    {
                        foreach (DataRow dr in ddtrev.Rows)
                        {

                            lstDept.Add(new ListItem { Value = dr["CategoryId"].ToString(), Text = dr["CategoryName"].ToString() });
                        }
                    }

                }
                catch (Exception ex)
                {


                }


            }
            catch (Exception ex)
            {
                throw;

            }

            return (lstDept);
        }


        #endregion

        #region Javascript Email OTP
        [WebMethod(EnableSession =true)]
        public static string SendOTP(string email,string projectName,string mobile)
        {
            Random randonNumber = new Random();
            string OTP = randonNumber.Next(0, 1000000).ToString("D6");
            HttpContext.Current.Session["OTP"] = OTP;
            string msg = string.Format(SMSTemplates.Verificationcode, OTP);
            SendSMSService.Sendmessage(msg, mobile);
            Sendmail sm = new Sendmail();
            string result = sm.SendMail(email, "Support@aptonline.in", projectName + "," + "OTP for Requiring Body registration, AP R&R", "Dear User," + " <br/>" + "<br/>" + "<br/>" + " Your OTP for Requiring body registration is " + OTP + "." + "<br/>" + "Do not share with anyone." + "<br/>" + "<br/>" + "<br/>" + "Thanks & Regards" + "<br/>" + "Superintendent, R&R", "");
            if (result.Trim() == "True")
            {
                return OTP;

            }
            else
            {

                return "Fail";
            }
        }

        #endregion

        #region Aspx OTP for Email
        protected void btnotp_Click(object sender, EventArgs e)
        {
            try
            {
               GetOTP();
            }
            catch(Exception ex)
            {

            }
        }
       
        private void GetOTP()
        {
            try
            {
                string EmailId = txtemail.Text;
                string ConEmailId = txtConemail.Text;
                if (EmailId == ConEmailId)
                {
                    bool validationflag = false;
                    //validationflag = CheckOTPValidations();
                    if (validationflag == false)
                    {
                        string Email = txtConemail.Text;
                        if (Email == txtemail.Text.Trim())
                        {

                            Random randonNumber = new Random();
                            string OTP = randonNumber.Next(0, 1000000).ToString("D6");
                            ViewState["OTPForgetPWD"] = OTP;


                            Sendmail sm = new Sendmail();
                            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('OTP Sent!','Please Check your Email.','success');", true);
                            string result = sm.SendMail(txtemail.Text, "Support@aptonline.in", txtprojectName.Text + "," + "OTP for Requiring Body registration, AP R&R", "Dear User," + " <br/>" + "<br/>" + "<br/>" + " Your OTP for Requiring body registration is " + OTP + "." + "<br/>" + "Do not share with anyone." + "<br/>" + "<br/>" + "<br/>" + "Thanks & Regards" + "<br/>" + "Superintendent, R&R", "");


                            if (result.Trim() == "True")
                            {
                                //result = "OTP is sent to " + txtemail.Text.Trim() + " Email ID";
                                //result = "OTP is sent to Email ID";
                                string Sentmail= "OTP is sent to your Mobile Number & Email ID";
                                lblmsg.Text = Sentmail;
                            }
                            else
                            {

                                //  lblotp.Text = result;
                                lblmsg.Text = result;
                            }



                        }
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Failed','OTP Sent Failed','Error');", true);
                    return;
                }
            }
            catch (Exception ex)
            {

                throw;
            }



            //private bool CheckOTPValidations()
            //{

            //    bool flag = false;
            //    try
            //    {
            //        string Name = txtname.Text;
            //        char[] SpecialChars = "`~!@#$%^&*()_+-=[{]}".ToCharArray();
            //        if (string.IsNullOrEmpty(Name))
            //        {
            //            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alert", "alert('Please Enter User Name')", true);
            //            txtname.Focus();
            //            flag = true;
            //            return flag;
            //        }
            //        else if (!string.IsNullOrEmpty(Name))
            //        {
            //            char[] firstcharofProjectName = Name.Substring(0, 1).ToCharArray();
            //            int indexof = firstcharofProjectName[0].ToString().IndexOfAny(SpecialChars);
            //            if (indexof != -1)
            //            {
            //                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alert", "alert('User Name First Character Should not allow Special Characters')", true);
            //                txtname.Focus();
            //                flag = true;
            //                return flag;
            //            }

            //        }

            //        if (string.IsNullOrEmpty(txtmobileno.Text))
            //        {
            //            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alert", "alert('Please Enter Mobile No')", true);
            //            txtmobileno.Focus();
            //            flag = true;
            //            return flag;
            //        }
            //        else if (!string.IsNullOrEmpty(txtmobileno.Text))
            //        {
            //            string firstchar = txtmobileno.Text.Substring(0, 1);
            //            string patternForMobile = @"^\d{10}$";

            //            Regex rgx = new Regex(patternForMobile, RegexOptions.IgnoreCase);
            //            MatchCollection matches = rgx.Matches(txtmobileno.Text);
            //            if (matches.Count > 0)
            //            {

            //            }
            //            else
            //            {
            //                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alert", "alert('Please Enter valid Mobile No')", true);
            //                txtmobileno.Focus();
            //                flag = true;
            //                return flag;
            //            }

            //            if (!(firstchar == "6" || firstchar == "7" || firstchar == "8" || firstchar == "9"))
            //            {
            //                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alert", "alert('Mobile No should start with 6/7/8/9 only')", true);
            //                txtmobileno.Focus();
            //                flag = true;
            //                return flag;
            //            }
            //        }

            //    }
            //    catch (Exception ex)
            //    {


            //    }

            //    return flag;
            //}


        }
        #endregion

        //protected void ddlprojectc_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    if(ddlprojectc.SelectedValue=="2")
        //    {
        //        divsbuc.Visible = true;
        //    }
        //    else
        //    {
        //        divsbuc.Visible = false;
        //    }
        //}
    }
}




