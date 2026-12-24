using APRR_PAPOLAVARAM.Utillities;
using BAL;
using DAL;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace APRR_PAPOLAVARAM.Views
{
    public partial class ViewSESSurveyData : System.Web.UI.Page
    {
        RequestsBAL rbal = new RequestsBAL();
        UsersBAL objBal = new UsersBAL();
        string DistId = string.Empty;
        private readonly object Element;
        string projectName = "";
        string PNid = "";

        protected void Page_Load(object sender, EventArgs e)
        {

            try
            {

                //SendSMSService sm = new SendSMSService();
                //sm.Sendmessage();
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
                        //Get_PS_ProjectNames(portalUser.UserID.ToString());

                        if (portalUser != null)
                        {
                            hfname.Value = portalUser.UserName.ToString();
                            hfdesignation.Value = portalUser.Designation.ToString();
                            hfuserid.Value = portalUser.UserID.ToString();
                            hfrole.Value = portalUser.RoleID.ToString();
                            DistId = portalUser.District_ID.ToString();
                            hdnvillage.Value = portalUser.Village_ID.ToString();
                            Session["Pname"] = "abc";
                            Session["PId"] = "123";

                            if (Request.QueryString["?enc"] != "")
                            {
                                //string clusterid = string.Empty;
                                //string userid = string.Empty;

                                string encryptedqstring = Request.QueryString["?enc"].Replace(" ", "+");
                                string path = QStringEncDecrypt.Decrypt(encryptedqstring);


                                if (path.Contains("clusterid")&& path.Contains("secretariatid")&& path.Contains("habitation_name"))
                                {

                                    string[] QueryStringparameters = path.Split(new char[] { '&' });
                                    if (QueryStringparameters != null)
                                    {
                                        Session["secretariatid"] = QueryStringparameters[0].Split('=')[1].ToString().Trim();
                                        Session["clusterid"] = QueryStringparameters[1].Split('=')[1].ToString().Trim();
                                        Session["habitation_name"]= QueryStringparameters[2].Split('=')[1].ToString().Trim();
                                        lblsecid.Text = Session["secretariatid"].ToString();
                                        lblclusterid.Text=Session["clusterid"].ToString();
                                            lblhabitationName.Text = Session["habitation_name"].ToString();
                                        //clusterid = QueryStringparameters[1].Split('=')[1].ToString().Trim();
                                        hdnclusterid.Value = Session["clusterid"].ToString();
                                        //hdnPDFID.Value = PDFId;
                                        //hdnAdhar.Value = Aadhar;

                                    }

                                }
                            }

                            //hdnclusterid.Value = "10491263001";

                            BindSESSurveyReportDataforPS(portalUser.UserID.ToString(), Session["clusterid"].ToString());
                        }
                       
                            //    if (Session["Pname"] != null && Session["PId"] != null)
                            //    {
                            //        hdnprojectName.Value = Session["Pname"].ToString();
                            //        hdnPnId.Value = Session["PId"].ToString();
                            //        ddlpName.ClearSelection();
                            //        ddlpName.Items.FindByValue(Session["Pname"].ToString()).Selected = true;
                            //        ddlpnid.ClearSelection();
                            //        BindPNID(ddlpName.SelectedValue.ToString(),hdnvillage.Value);
                            //        ddlpnid.Items.FindByValue(Session["PId"].ToString()).Selected = true;
                            //        BindSESSurveyReportDataforPS(portalUser.UserID.ToString());
                            //        //Get_PS_ProjectNames(portalUser.UserID.ToString());

                            //    }
                            //    else
                            //    {
                            //        BindTables(portalUser.UserID.ToString());
                            //        //BindSESSurveyReportDataforPS(portalUser.UserID.ToString());
                            //    }
                            //    //    ddlpName.ClearSelection();
                            //    //    ddlpName.Items.FindByValue(hhpname.Value.Trim()).Selected = true;
                            //    //    ddlpnid.ClearSelection();
                            //    //    ddlpnid.Items.FindByValue(hhpid.Value.Trim()).Selected = true;
                            //    //if (ddlpName.SelectedValue.Trim()!="" && ddlpnid.SelectedValue.Trim()!="")
                            //    //{
                            //    //    BindSESSurveyReportDataforPS(portalUser.UserID.ToString());

                            //    //}

                        }
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        #region DataBindEvents
        protected void BindTables(string UserID)
        {
            try
            {
                UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
                string DistId = portalUser.District_ID.ToString();
                DataSet ds = new DataSet();
                UsersBAL objBal = new UsersBAL();

                ds = objBal.BindSESSurveyReportDataforPS(UserID, hdnclusterid.Value);

                //if (ds.Tables[0].Rows.Count > 0)
                //{
                //    grdReqReport.DataSource = ds.Tables[0];
                //    grdReqReport.DataBind();

                //}
                //else
                //{
                //    grdReqReport.DataSource = ds.Tables[0];
                //    grdReqReport.DataBind();
                //    //grdReqReport.UseAccessibleHeader = true;
                //    //grdReqReport.HeaderRow.TableSection = TableRowSection.TableHeader;
                //    //grdReqReport.FooterRow.TableSection = TableRowSection.TableFooter;
                //}


                if (ds.Tables[1].Rows.Count > 0)
                {
                    //lblnoofaffectives.Text = ds.Tables[1].Rows[0]["NoofAffectedFamilies"].ToString();
                    //lblmrorejected.Text = ds.Tables[1].Rows[0]["MRORej"].ToString();
                    //lblpsapproved.Text = ds.Tables[1].Rows[0]["NoofPSApproved"].ToString();
                    //lblrejectedbyps.Text = ds.Tables[1].Rows[0]["NoofPSRej"].ToString();
                    int total, pending, completed, PSrejected, MRORejected, MROApproved = 0;

                    total = int.Parse(ds.Tables[1].Rows[0]["NoofAffectedFamilies"].ToString());
                    lblpstotal.Text = total.ToString();

                    completed = int.Parse(ds.Tables[1].Rows[0]["NoofPSApproved"].ToString());
                    lblpsapproved.Text = completed.ToString();

                    PSrejected = int.Parse(ds.Tables[1].Rows[0]["NoofPSRej"].ToString());
                    lblpsrejected.Text = PSrejected.ToString();

                    pending = total - completed;
                    lblpspending.Text = pending.ToString();

                    //MRORejected = int.Parse(ds.Tables[1].Rows[0]["MRORej"].ToString());
                    //lblRejectedMro.Text = MRORejected.ToString();

                    //MROApproved = int.Parse(ds.Tables[1].Rows[0]["MROApproved"].ToString());
                    //lblmroapprovedcount.Text = MROApproved.ToString();
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }

        }
        protected void BindSESSurveyReportDataforPS(string UserID, string clusterid)
        {
            try
            {
                UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
                string DistId = portalUser.District_ID.ToString();
                DataSet ds = new DataSet();
                UsersBAL objBal = new UsersBAL();

                ds = objBal.BindSESSurveyReportDataforPS(UserID, clusterid);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    grdReqReport.DataSource = ds.Tables[0];
                    grdReqReport.DataBind();

                }
                else
                {
                    grdReqReport.DataSource = ds.Tables[0];
                    grdReqReport.DataBind();
                    grdReqReport.UseAccessibleHeader = true;
                    grdReqReport.HeaderRow.TableSection = TableRowSection.TableHeader;
                    // grdReqReport.FooterRow.TableSection = TableRowSection.TableFooter;
                }


                /////made by vbkk oon 27042023
                //if (ds.Tables[1].Rows.Count > 0)
                //{
                //    //lblnoofaffectives.Text = ds.Tables[1].Rows[0]["NoofAffectedFamilies"].ToString();
                //    //lblmrorejected.Text = ds.Tables[1].Rows[0]["MRORej"].ToString();
                //    //lblpsapproved.Text = ds.Tables[1].Rows[0]["NoofPSApproved"].ToString();
                //    //lblrejectedbyps.Text = ds.Tables[1].Rows[0]["NoofPSRej"].ToString();
                //}


                if (ds.Tables[1].Rows.Count > 0)
                {

                    int total, pending, completed, PSrejected, MRORejected, MROApproved = 0;

                    total = int.Parse(ds.Tables[1].Rows[0]["NoofAffectedFamilies"].ToString());
                    lblpstotal.Text = total.ToString();

                    completed = int.Parse(ds.Tables[1].Rows[0]["NoofPSApproved"].ToString());
                    lblpsapproved.Text = completed.ToString();

                    PSrejected = int.Parse(ds.Tables[1].Rows[0]["NoofPSRej"].ToString());
                    lblpsrejected.Text = PSrejected.ToString();

                    pending = total - completed ;
                    lblpspending.Text = pending.ToString();

                    //MRORejected = int.Parse(ds.Tables[1].Rows[0]["MRORej"].ToString());
                    //lblRejectedMro.Text = MRORejected.ToString();

                    //MROApproved = int.Parse(ds.Tables[1].Rows[0]["MROApproved"].ToString());
                    //lblmroapprovedcount.Text = MROApproved.ToString();
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }

        }
        //public void Get_PS_ProjectNames(string userID)
        //{
        //    DataTable dtprojectName = new DataTable();
        //    try
        //    {
        //        dtprojectName = objBal.Get_PS_ProjectNames(userID);
        //        if (dtprojectName.Rows.Count > 0)
        //        {
        //            ddlpName.DataSource = dtprojectName;
        //            ddlpName.DataTextField = "Project_Name"; //Registration_ID Project_Name
        //            ddlpName.DataValueField = "Registration_ID";
        //            ddlpName.DataBind();
        //        }
        //        ddlpName.Items.Insert(0, new System.Web.UI.WebControls.ListItem("---Select---", ""));

        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }

        //}
        //public void BindPNID(string pname, string villageID)
        //{
        //    DataTable dtpndetails = new DataTable();
        //    try
        //    {
        //        dtpndetails = objBal.Get_PS_PN_Details(pname, villageID);
        //        if (dtpndetails.Rows.Count > 0)
        //        {
        //            ddlpnid.DataSource = dtpndetails;
        //            ddlpnid.DataTextField = "PNID";
        //            ddlpnid.DataValueField = "PNID";
        //            ddlpnid.DataBind();
        //        }
        //        ddlpnid.Items.Insert(0, new System.Web.UI.WebControls.ListItem("---Select---", ""));

        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;

        //    }
        //}

        //protected void ddlpName_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    // dtpndetails = objBal.Get_PS_PN_Details(ddlpName.SelectedValue.ToString(), hdnvillage.Value);
        //    BindPNID(ddlpName.SelectedValue.ToString(), hdnvillage.Value);
        //}
        #endregion
        #region PostBackEvents
        protected void btnback_Click(object sender, EventArgs e)
        {
            if (Session["clusterid"] != null && Session["secretariatid"] != null && Session["habitation_name"] != null)
            {
                
                string Url = "~/Views/SesV3/SES_PYS_AbstractData_V3.aspx";
                Response.Redirect(Url, true);

            }
            
        }
        protected void lnktotal_Click(object sender, EventArgs e)
        {
            BindSESSurveyReportDataforPS("", hdnclusterid.Value);
        }
        protected void lnknotviewed_Click(object sender, EventArgs e)
        {
            BindSESSurveyReportDataforPS("1", hdnclusterid.Value);
        }
        protected void lnkopened_Click(object sender, EventArgs e)
        {
            BindSESSurveyReportDataforPS("2", hdnclusterid.Value);
        }
        protected void lnkapproved_Click(object sender, EventArgs e)
        {
            BindSESSurveyReportDataforPS("3", hdnclusterid.Value);
        }
        protected void btnaccept_Click(object sender, EventArgs e)
        {
            try
            {
                Updatestatus(hdnregid.Value, "3", txtremarks.Text, "1");
                //string forward = ddlforwardto.SelectedValue.ToString();
                //if (forward=="1")
                //{
                //    Updatestatus(hdnregid.Value, "3", txtremarks.Text, "1");
                //}
                //else if (forward == "2")
                //{
                //    Updatestatus(hdnregid.Value, "4", txtremarks.Text, "2");
                //}
                //else if (forward == "3")
                //{
                //    Updatestatus(hdnregid.Value, "5", txtremarks.Text, "3");

                //}

            }
            catch (Exception ex)
            {

            }
        }
        protected void btnreject_Click(object sender, EventArgs e)
        {
            Updatestatus(hdnregid.Value, "14", txtremarks.Text, "");
        }
        protected void lnkback_Click(object sender, EventArgs e)
        {
            pnlgrid.Visible = true;
            pnlform.Visible = false;
            BindSESSurveyReportDataforPS("", hdnclusterid.Value);
        }
        protected void lnkaddnotes_Click(object sender, EventArgs e)
        {
            if (hdnflow.Value == "F")
            {
                txtremarks.Visible = true;

                ipdf.Visible = false;
                txtremarks.Focus();
                if (hdnstatus.Value == "1" || hdnstatus.Value == "2")
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "hidebutton('show');", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "hidebutton('hide');", true);
                }
            }
            if (hdnflow.Value == "R")
            {

                if (hdnstatus.Value == "4" || hdnstatus.Value == "14")
                {
                    txtremarks.Visible = true;

                    txtremarks.Focus();
                    ipdf.Visible = false;
                    if (hdnstatus.Value == "4")
                    {
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "hidereturnbutton('show');", true);
                    }
                    else if (hdnstatus.Value == "14")
                    {
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "hidelaobutton('show');", true);
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "hidereturnbutton('hide');", true);
                }

            }
        }
        protected void lnkviewpdf_Click(object sender, EventArgs e)
        {
            txtremarks.Visible = false;
            ipdf.Visible = true;
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "hidebutton('hide');", true);

        }
        protected void btnfowardLAO_Click(object sender, EventArgs e)
        {
            try 
            {
                DataSet ds = rbal.GetRequestsByCOLid(hdnregid.Value);
                if (ds.Tables[0].Rows[0]["Exemption_Flag"].ToString() == "Y" || ds.Tables[0].Rows[0]["NonExemption_Flag"].ToString() == "Y")
                {
                    string dt = DateTime.Now.ToString("dd_MM_yyyy_hh_mm_ss_tt");
                    string regid = hdnregid.Value;
                    DataSet dspath = rbal.GetRequestsByCOLid(regid);
                    string apppath = dspath.Tables[0].Rows[0]["COL_Approval_FilePath"].ToString();
                    string newfile = regid + "_" + dt + "_COLForwardNotes.pdf";
                    string n = Path.GetDirectoryName(apppath) + "\\" + newfile;
                    string Forwardnewpath = AddDataToNewPageForward(apppath, n);


                    string user = hfuserid.Value;
                    string path = "";
                    path = GenerateNotesCOLtoLAO(regid);

                    bool res = rbal.UpdateCOLTOLAOApproverejectstatus("16", hdnregid.Value, txtremarks.Text, hfuserid.Value, "", Forwardnewpath, path);
                    if (res)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", @"Swal.fire({
                title: 'Updated!',
                text: 'Request Forwarded Successfully, Please Assign LAO to the Project',
                icon: 'success'
            
            }).then((value) => {
                window.location ='AppointmentofLAO.aspx';
            });", true);
                        //ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Updated!','Request Forwarded to LAO Successfully','success');", true);
                        //sm.SendMail(lblemail.Text, "Support@aptonline.in", lblprojectName.Text + "," + "Forwarded to JD, R&R", "Dear Team,  </br> Your Request is forwarded to Joint Director, R&R Successfully. </br> Thanks & Regards</br>Superintendent, R&R", "");
                        //BindColRequestReport("");
                        //pnlgrid.Visible = true;
                        //pnlform.Visible = false;

                        //Response.Redirect("AppointmentofLAO.aspx");

                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "hidelaobuttonforwardclick('show');", true);

                    return;
                }
            }
            catch (Exception)
            {

                throw;
            }


        }

        //protected void btnget_Click1(object sender, EventArgs e)
        //{
        //    UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
        //    BindSESSurveyReportDataforPS(portalUser.UserID.ToString());
        //    Session["Pname"] = ddlpName.SelectedValue.Trim();
        //    Session["PId"] = ddlpnid.SelectedValue.Trim();


        //}

        //protected void btnget_Click(object sender, EventArgs e)
        //{
        //    UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];

        //    if (portalUser != null)
        //    {
        //        hfname.Value = portalUser.UserName.ToString();
        //        hfdesignation.Value = portalUser.Designation.ToString();
        //        hfuserid.Value = portalUser.UserID.ToString();
        //        hfrole.Value = portalUser.RoleID.ToString();
        //        DistId = portalUser.District_ID.ToString();
        //    }
        //    BindSESSurveyReportDataforPS(portalUser.UserID.ToString());

        //}
        #endregion
        public void Updatestatus(string regid, string status, string remarks, string fstatus)
        {
            string dt = DateTime.Now.ToString("dd_MM_yyyy_hh_mm_ss_tt");
            string newfile = "", jcpath = "";
            string user = hfuserid.Value;
            string path = "";
            if (hdnflow.Value == "F")
            {
                path = GenerateNotes(regid);
            }
            else
            {
                newfile = regid + "_" + dt + "_COLReturnNotes.pdf";
                path = hdnfilepath.Value;

            }

            //string dt = DateTime.Now.ToString("dd_MM_yyyy_hh_mm_ss_tt");
            //string filename = Path.GetFileNameWithoutExtension(path);
            //string newfile = filename+"_"+dt + "_COL.pdf";
            //string n=Path.GetDirectoryName(path)+"\\"+ newfile;
            //string npath = path.Replace(filename, newfile);
            if (File.Exists(path))
            {
                if (hdnflow.Value == "R")
                {
                    string n = Path.GetDirectoryName(path) + "\\" + newfile;
                    path = AddDataToNewPageReturn(path, n);
                }
                //string oldFile = path;
                //string newFile = npath;
                //string colpath=  AddDataToNewPage(oldFile, n);
                bool res = rbal.UpdateCOLApproverejectstatus(status, regid, remarks, user, fstatus, path);
                if (res)
                {
                    if (status == "3")
                    {
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Updated!','Request Forwarded to JC Successfully','success');", true);
                        //sm.SendMail(lblemail.Text, "Support@aptonline.in", lblprojectName.Text + "," + "Forwarded to JD, R&R", "Dear Team,  </br> Your Request is forwarded to Joint Director, R&R Successfully. </br> Thanks & Regards</br>Superintendent, R&R", "");
                        BindSESSurveyReportDataforPS("", hdnclusterid.Value);
                        pnlgrid.Visible = true;
                        pnlform.Visible = false;
                    }
                    if (status == "14")
                    {
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Updated!','Request Approved Successfully','success');", true);
                        //sm.SendMail(lblemail.Text, "Support@aptonline.in", lblprojectName.Text + "," + "Forwarded to JD, R&R", "Dear Team,  </br> Your Request is forwarded to Joint Director, R&R Successfully. </br> Thanks & Regards</br>Superintendent, R&R", "");
                        BindSESSurveyReportDataforPS("", hdnclusterid.Value);
                        pnlgrid.Visible = true;
                        pnlform.Visible = false;
                    }


                }
                //using (var reader = new PdfReader(oldFile))
                //{
                //    using (var fileStream = new FileStream(newFile, FileMode.OpenOrCreate, FileAccess.Write))
                //    {
                //        var document = new iTextSharp.text.Document(reader.GetPageSizeWithRotation(1));
                //        var writer = PdfWriter.GetInstance(document, fileStream);

                //        document.Open();
                //        document.NewPage();
                //        Paragraph p2 = new Paragraph("This is Second Page");
                //        document.Add(p2);
                //        //Add the paragarh to the document  
                //                         //int pageno = reader.NumberOfPages;
                //                         //for (var i = 1; i <= reader.NumberOfPages; i++)
                //                         //{


                //        //    var baseFont = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
                //        //    var importedPage = writer.GetImportedPage(reader, i);

                //        //    var contentByte = writer.DirectContent;
                //        //    contentByte.BeginText();
                //        //    contentByte.SetFontAndSize(baseFont, 8);
                //        //    if (i == pageno)
                //        //    {

                //        //        contentByte.ShowTextAligned(PdfContentByte.ALIGN_LEFT, txtremarks.Text, 50, 750, 0);
                //        //        //var multiLineString = "Hello,\r\nWorld!".Split('\n');

                //        //        //foreach (var line in multiLineString)
                //        //        //{
                //        //        //    contentByte.ShowTextAligned(PdfContentByte.ALIGN_LEFT, line, 200, 200, 0);
                //        //        //}

                //        //    }

                //        //    contentByte.EndText();
                //        //    contentByte.AddTemplate(importedPage, 0, 0);
                //        //}

                //        document.Close();
                //        writer.Close();
                //    }
                //}

            }



        }
        #region GenerateFiles
        public string GenerateNotes(string id)
        {
            string dt = DateTime.Now.ToString("dd_MM_yyyy_hh_mm_ss_tt");
            string createdby = hfcreatedby.Value;
            string folder = ConfigurationManager.AppSettings["APRR_PAPOLAVARAMRBRAppendixDocs"] + "\\" + createdby + "\\" + id;
            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }
            string fpath = ConfigurationManager.AppSettings["APRR_PAPOLAVARAMRBRAppendixDocs"] + "\\" + createdby + "\\" + id + "\\" + id + dt + "_COLNotes.pdf";

            BaseFont font = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
            BaseFont Boldfont = BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
            using (FileStream fs = new FileStream(fpath, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                using (iTextSharp.text.Document doc = new iTextSharp.text.Document(PageSize.A4, 2, 2, 10, 10))
                {
                    PdfContentByte overContent;
                    using (PdfWriter writer = PdfWriter.GetInstance(doc, fs))
                    {
                        //Open document for writing
                        doc.Open();
                        //Insert page
                        doc.NewPage();
                        //Alias to DirectContent
                        overContent = writer.DirectContent;
                        overContent.SaveState();
                        overContent.BeginText();
                        //Set the font and size
                        iTextSharp.text.Font chunkfont = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 7f, iTextSharp.text.Font.NORMAL);
                        iTextSharp.text.Font boldchunkfont = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 7f, iTextSharp.text.Font.BOLD);
                        ColumnText ct = new ColumnText(overContent);
                        ColumnText ct1 = new ColumnText(overContent);
                        ColumnText ct2 = new ColumnText(overContent);
                        iTextSharp.text.Font f = new iTextSharp.text.Font();
                        ct.SetSimpleColumn(new Phrase(new Chunk(DateTime.Now.ToString("dd-MM-yyyy hh:mm:ss tt") + "\n\n" + txtremarks.Text, chunkfont)), 30, 820, 550, 36, 10, iTextSharp.text.Element.ALIGN_JUSTIFIED_ALL | iTextSharp.text.Element.ALIGN_TOP);
                        ct1.SetSimpleColumn(new Phrase(new Chunk(hfname.Value, boldchunkfont)), 400, 750, 550, 36, 10, iTextSharp.text.Element.ALIGN_RIGHT | iTextSharp.text.Element.ALIGN_TOP);
                        ct2.SetSimpleColumn(new Phrase(new Chunk("(" + hfdesignation.Value + ")", boldchunkfont)), 350, 740, 560, 36, 10, iTextSharp.text.Element.ALIGN_RIGHT | iTextSharp.text.Element.ALIGN_TOP);

                        ct.Go();
                        ct1.Go();
                        ct2.Go();
                        //overContent.SaveState();
                        //overContent.BeginText();
                        //overContent.SetFontAndSize(font, 8);
                        //overContent.ShowTextAligned(PdfContentByte.ALIGN_LEFT, "Date: " + DateTime.Now.ToString("dd-MM-yyyy hh:mm:ss tt"), 40, 800, 0);
                        //overContent.ShowTextAligned(PdfContentByte.ALIGN_LEFT, "Remarks: " + txtremarks.Text, 40, 785, 0);

                        //overContent.SetFontAndSize(Boldfont, 8);
                        //overContent.ShowTextAligned(PdfContentByte.ALIGN_RIGHT, hfname.Value, 500, 785, 0);
                        //overContent.ShowTextAligned(PdfContentByte.ALIGN_RIGHT, "(" + hfdesignation.Value + ")", 500, 775, 0);

                        // overContent.ShowText("This is new text added in page " + (pagenumbers + 1));
                        overContent.EndText();
                        overContent.RestoreState();

                        doc.Close();
                    }
                }
            }
            return fpath;
        }
        public string GenerateNotesCOLtoLAO(string id)
        {

            string createby = hfcreatedby.Value;
            string dt = DateTime.Now.ToString("dd_MM_yyyy_hh_mm_ss_tt");
            string folder = ConfigurationManager.AppSettings["APRR_PAPOLAVARAMRBRAppendixDocs"] + "\\" + createby + "\\" + id;
            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }
            string fpath = ConfigurationManager.AppSettings["APRR_PAPOLAVARAMRBRAppendixDocs"] + "\\" + createby + "\\" + id + "\\" + id + dt + "_COLtoLAONotes.pdf";

            BaseFont font = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
            BaseFont Boldfont = BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
            using (FileStream fs = new FileStream(fpath, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                using (iTextSharp.text.Document doc = new iTextSharp.text.Document(PageSize.A4, 2, 2, 10, 10))
                {
                    PdfContentByte overContent;
                    using (PdfWriter writer = PdfWriter.GetInstance(doc, fs))
                    {
                        //Open document for writing
                        doc.Open();
                        //Insert page
                        doc.NewPage();
                        //Alias to DirectContent
                        overContent = writer.DirectContent;
                        overContent.SaveState();
                        overContent.BeginText();
                        //Set the font and size
                        iTextSharp.text.Font chunkfont = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 7f, iTextSharp.text.Font.NORMAL);
                        iTextSharp.text.Font boldchunkfont = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 7f, iTextSharp.text.Font.BOLD);
                        ColumnText ct = new ColumnText(overContent);
                        ColumnText ct1 = new ColumnText(overContent);
                        ColumnText ct2 = new ColumnText(overContent);
                        iTextSharp.text.Font f = new iTextSharp.text.Font();
                        ct.SetSimpleColumn(new Phrase(new Chunk(DateTime.Now.ToString("dd-MM-yyyy hh:mm:ss tt") + "\n\n" + txtremarks.Text, chunkfont)), 30, 820, 550, 36, 10, iTextSharp.text.Element.ALIGN_JUSTIFIED_ALL | iTextSharp.text.Element.ALIGN_TOP);
                        ct1.SetSimpleColumn(new Phrase(new Chunk(hfname.Value, boldchunkfont)), 400, 750, 550, 36, 10, iTextSharp.text.Element.ALIGN_RIGHT | iTextSharp.text.Element.ALIGN_TOP);
                        ct2.SetSimpleColumn(new Phrase(new Chunk("(" + hfdesignation.Value + ")", boldchunkfont)), 350, 740, 560, 36, 10, iTextSharp.text.Element.ALIGN_RIGHT | iTextSharp.text.Element.ALIGN_TOP);

                        ct.Go();
                        ct1.Go();
                        ct2.Go();
                        //overContent.SaveState();
                        //overContent.BeginText();
                        //overContent.SetFontAndSize(font, 8);
                        //overContent.ShowTextAligned(PdfContentByte.ALIGN_LEFT, "Date: " + DateTime.Now.ToString("dd-MM-yyyy hh:mm:ss tt"), 40, 800, 0);
                        //overContent.ShowTextAligned(PdfContentByte.ALIGN_LEFT, "Remarks: " + txtremarks.Text, 40, 785, 0);

                        //overContent.SetFontAndSize(Boldfont, 8);
                        //overContent.ShowTextAligned(PdfContentByte.ALIGN_RIGHT, hfname.Value, 500, 785, 0);
                        //overContent.ShowTextAligned(PdfContentByte.ALIGN_RIGHT, "(" + hfdesignation.Value + ")", 500, 775, 0);

                        // overContent.ShowText("This is new text added in page " + (pagenumbers + 1));
                        overContent.EndText();
                        overContent.RestoreState();

                        doc.Close();
                    }
                }
            }
            return fpath;
        }
        public string GeneratePdfs(string id)
        {
            string dt = DateTime.Now.ToString("dd_MM_yyyy_hh_mm_ss_tt");
            string fpath = ConfigurationManager.AppSettings["APRR_PAPOLAVARAMRBRAppendixDocs"] + "\\" + id + "\\" + id + ".pdf";
            bool result = false;
            string url = string.Empty;
            if (!Directory.Exists(ConfigurationManager.AppSettings["APRR_PAPOLAVARAMRBRAppendixDocs"].ToString() + "\\" + id))
            {
                Directory.CreateDirectory(ConfigurationManager.AppSettings["APRR_PAPOLAVARAMRBRAppendixDocs"].ToString() + "\\" + id);
            }
            if (!File.Exists(fpath))
            {
                try
                {
                    DateTime cretaedDate = DateTime.Now.Date;
                    url = "http://localhost/Views/Form1.aspx?t=" + id;


                    string path = ConfigurationManager.AppSettings["APRR_PAPOLAVARAMRBRAppendixDocs"];


                    string pathEXE = ConfigurationManager.AppSettings["PDFEXE"];

                    var wkhtmlDir = path + "\\" + id;
                    var wkhtml = pathEXE + "Amaravathiack.exe";

                    //   var wkhtmlDir = @"D:\Pdf\ICG\";
                    //   var wkhtml = @"D:\PDFEXE\IncomeGen.exe";

                    using (var p = new Process())
                    {
                        p.StartInfo.CreateNoWindow = true;
                        p.StartInfo.RedirectStandardOutput = true;
                        p.StartInfo.RedirectStandardError = true;
                        p.StartInfo.RedirectStandardInput = true;
                        p.StartInfo.UseShellExecute = false;
                        p.StartInfo.FileName = wkhtml;
                        p.StartInfo.WorkingDirectory = wkhtmlDir;

                        string switches = "";
                        switches += "--print-media-type ";
                        switches += "--margin-top 5mm --margin-bottom 5mm --margin-right 10mm --margin-left 10mm ";
                        switches += "--page-size A4 ";
                        switches += "--disable-smart-shrinking";
                        p.StartInfo.Arguments = switches + " " + url + " " + id + ".pdf";
                        try
                        {
                            p.Start();
                            //read output
                            byte[] buffer = new byte[327689];
                            byte[] file;
                            using (var ms = new MemoryStream())
                            {
                                while (true)
                                {
                                    int read = p.StandardOutput.BaseStream.Read(buffer, 0, buffer.Length);

                                    if (read <= 0)
                                    {
                                        break;
                                    }
                                    ms.Write(buffer, 0, read);
                                }
                                file = ms.ToArray();
                            }
                            // wait or exit
                            p.WaitForExit();
                            //InsertStatus(lblAppNo.Text.Trim(), servicetype, pdfcretaedDate, service_id, 'Y', "SUCCESS");
                            // read the exit code, close process
                            int returnCode = p.ExitCode;
                            p.Close();
                            result = true;
                        }
                        catch (Exception ex)
                        {

                            //InsertStatus(lblAppNo.Text.Trim(), servicetype, pdfcretaedDate, service_id, 'N', ex.Message.ToString());
                            p.Close();
                            //result = false;
                        }
                    }
                }
                catch (Exception ex)
                {
                    //InsertStatus(lblAppNo.Text.Trim(), servicetype, pdfcretaedDate, service_id, 'N', ex.Message.ToString());
                    ex.Message.ToString();
                    result = false;
                }


            }

            return fpath;
        }
        #endregion
        protected string AddDataToNewPage(string opath, string newpath)
        {
            String pathin = opath;
            String pathout = newpath;
            FileInfo fi = new FileInfo(pathin);

            using (PdfReader reader = new PdfReader(pathin))
            {


                using (PdfStamper stamper = new PdfStamper(reader, new FileStream(pathout, FileMode.OpenOrCreate)))
                {


                    PdfPCell cell = null;
                    PdfPTable table = null;

                    ColumnText ct = new ColumnText(stamper.GetOverContent(1));

                    iTextSharp.text.Rectangle rect = new iTextSharp.text.Rectangle(46, 190, 530, 36);
                    ct.SetSimpleColumn(36, 36, PageSize.A4.Width - 36, PageSize.A4.Height - 175);
                    ct.Go();
                    iTextSharp.text.Rectangle rectangle = reader.GetPageSize(1);
                    int HfPgNumber = 1;
                    int pagenumbers = reader.NumberOfPages;
                    stamper.InsertPage(Convert.ToInt16(1), rectangle);
                    BaseFont font = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
                    BaseFont Boldfont = BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
                    PdfContentByte overContent = stamper.GetOverContent(pagenumbers + 1);

                    overContent.SaveState();
                    overContent.BeginText();
                    overContent.SetFontAndSize(font, 8);
                    overContent.ShowTextAligned(PdfContentByte.ALIGN_LEFT, "Remarks: " + txtremarks.Text, 40, 770, 0);
                    overContent.ShowTextAligned(PdfContentByte.ALIGN_LEFT, "Date: " + DateTime.Now.ToString("dd-MM-yyyy hh:mm:ss tt"), 40, 755, 0);
                    overContent.SetFontAndSize(Boldfont, 8);
                    overContent.ShowTextAligned(PdfContentByte.ALIGN_RIGHT, hfname.Value, 500, 755, 0);
                    overContent.ShowTextAligned(PdfContentByte.ALIGN_RIGHT, "(" + hfdesignation.Value + ")", 500, 745, 0);

                    // overContent.ShowText("This is new text added in page " + (pagenumbers + 1));
                    overContent.EndText();
                    overContent.RestoreState();
                    stamper.Close();
                    reader.Close();
                }
            }
            return newpath;
        }
        protected string AddDataToNewPageReturn(string opath, string newpath)
        {
            String pathin = opath;
            String pathout = newpath;
            FileInfo fi = new FileInfo(pathin);

            using (PdfReader reader = new PdfReader(pathin))
            {


                using (PdfStamper stamper = new PdfStamper(reader, new FileStream(pathout, FileMode.OpenOrCreate)))
                {


                    PdfPCell cell = null;
                    PdfPTable table = null;




                    iTextSharp.text.Rectangle rectangle = reader.GetPageSize(1);
                    int HfPgNumber = 1;
                    int pagenumbers = reader.NumberOfPages;

                    BaseFont font = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
                    BaseFont Boldfont = BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
                    PdfContentByte overContent = stamper.GetOverContent(pagenumbers);


                    overContent.SaveState();
                    overContent.BeginText();
                    //Set the font and size
                    iTextSharp.text.Font chunkfont = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 7f, iTextSharp.text.Font.NORMAL);
                    iTextSharp.text.Font boldchunkfont = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 7f, iTextSharp.text.Font.BOLD);
                    ColumnText c = new ColumnText(overContent);
                    ColumnText ct1 = new ColumnText(overContent);
                    ColumnText ct2 = new ColumnText(overContent);
                    iTextSharp.text.Font f = new iTextSharp.text.Font();
                    c.SetSimpleColumn(new Phrase(new Chunk(DateTime.Now.ToString("dd-MM-yyyy hh:mm:ss tt") + "\n\n" + txtremarks.Text, chunkfont)), 30, 310, 550, 36, 10, iTextSharp.text.Element.ALIGN_JUSTIFIED_ALL | iTextSharp.text.Element.ALIGN_TOP);
                    ct1.SetSimpleColumn(new Phrase(new Chunk(hfname.Value, boldchunkfont)), 400, 240, 550, 36, 10, iTextSharp.text.Element.ALIGN_RIGHT | iTextSharp.text.Element.ALIGN_TOP);
                    ct2.SetSimpleColumn(new Phrase(new Chunk("(" + hfdesignation.Value + ")", boldchunkfont)), 350, 230, 540, 36, 10, iTextSharp.text.Element.ALIGN_RIGHT | iTextSharp.text.Element.ALIGN_TOP);


                    c.Go();
                    ct1.Go();
                    ct2.Go();
                    stamper.Close();
                    reader.Close();
                }
            }
            return newpath;
        }
        protected string AddDataToNewPageForward(string opath, string newpath)
        {
            String pathin = opath;
            String pathout = newpath;
            FileInfo fi = new FileInfo(pathin);

            using (PdfReader reader = new PdfReader(pathin))
            {


                using (PdfStamper stamper = new PdfStamper(reader, new FileStream(pathout, FileMode.OpenOrCreate)))
                {


                    PdfPCell cell = null;
                    PdfPTable table = null;




                    iTextSharp.text.Rectangle rectangle = reader.GetPageSize(1);
                    int HfPgNumber = 1;
                    int pagenumbers = reader.NumberOfPages;

                    BaseFont font = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
                    BaseFont Boldfont = BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
                    PdfContentByte overContent = stamper.GetOverContent(pagenumbers);


                    overContent.SaveState();
                    overContent.BeginText();
                    //Set the font and size
                    iTextSharp.text.Font chunkfont = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 7f, iTextSharp.text.Font.NORMAL);
                    iTextSharp.text.Font boldchunkfont = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 7f, iTextSharp.text.Font.BOLD);
                    ColumnText c = new ColumnText(overContent);
                    ColumnText ct1 = new ColumnText(overContent);
                    ColumnText ct2 = new ColumnText(overContent);
                    iTextSharp.text.Font f = new iTextSharp.text.Font();

                    c.SetSimpleColumn(new Phrase(new Chunk(DateTime.Now.ToString("dd-MM-yyyy hh:mm:ss tt") + "\n\n" + txtremarks.Text, chunkfont)), 30, 140, 550, 36, 10, iTextSharp.text.Element.ALIGN_JUSTIFIED_ALL | iTextSharp.text.Element.ALIGN_TOP);
                    ct1.SetSimpleColumn(new Phrase(new Chunk(hfname.Value, boldchunkfont)), 400, 70, 550, 36, 10, iTextSharp.text.Element.ALIGN_RIGHT | iTextSharp.text.Element.ALIGN_TOP);
                    ct2.SetSimpleColumn(new Phrase(new Chunk("(" + hfdesignation.Value + ")", boldchunkfont)), 350, 60, 540, 36, 10, iTextSharp.text.Element.ALIGN_RIGHT | iTextSharp.text.Element.ALIGN_TOP);

                    c.Go();
                    ct1.Go();
                    ct2.Go();
                    stamper.Close();
                    reader.Close();
                }
            }
            return newpath;
        }
        protected string AddDataToNewPageReturnCOLtoLAO(string opath, string newpath)
        {
            String pathin = opath;
            String pathout = newpath;
            FileInfo fi = new FileInfo(pathin);

            using (PdfReader reader = new PdfReader(pathin))
            {


                using (PdfStamper stamper = new PdfStamper(reader, new FileStream(pathout, FileMode.OpenOrCreate)))
                {


                    PdfPCell cell = null;
                    PdfPTable table = null;




                    iTextSharp.text.Rectangle rectangle = reader.GetPageSize(1);
                    int HfPgNumber = 1;
                    int pagenumbers = reader.NumberOfPages;

                    BaseFont font = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
                    BaseFont Boldfont = BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
                    PdfContentByte overContent = stamper.GetOverContent(pagenumbers);


                    overContent.SaveState();
                    overContent.BeginText();
                    //Set the font and size
                    iTextSharp.text.Font chunkfont = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 7f, iTextSharp.text.Font.NORMAL);
                    iTextSharp.text.Font boldchunkfont = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 7f, iTextSharp.text.Font.BOLD);
                    ColumnText c = new ColumnText(overContent);
                    ColumnText ct1 = new ColumnText(overContent);
                    ColumnText ct2 = new ColumnText(overContent);
                    iTextSharp.text.Font f = new iTextSharp.text.Font();
                    c.SetSimpleColumn(new Phrase(new Chunk(DateTime.Now.ToString("dd-MM-yyyy hh:mm:ss tt") + "\n\n" + txtremarks.Text, chunkfont)), 30, 310, 550, 36, 10, iTextSharp.text.Element.ALIGN_JUSTIFIED_ALL | iTextSharp.text.Element.ALIGN_TOP);
                    ct1.SetSimpleColumn(new Phrase(new Chunk(hfname.Value, boldchunkfont)), 400, 240, 550, 36, 10, iTextSharp.text.Element.ALIGN_RIGHT | iTextSharp.text.Element.ALIGN_TOP);
                    ct2.SetSimpleColumn(new Phrase(new Chunk("(" + hfdesignation.Value + ")", boldchunkfont)), 350, 230, 540, 36, 10, iTextSharp.text.Element.ALIGN_RIGHT | iTextSharp.text.Element.ALIGN_TOP);


                    c.Go();
                    ct1.Go();
                    ct2.Go();
                    stamper.Close();
                    reader.Close();
                }
            }
            return newpath;
        }
        private static PdfPCell PhraseCell(Phrase phrase, int align)
        {
            PdfPCell cell = new PdfPCell(phrase);
            cell.BorderColor = iTextSharp.text.BaseColor.WHITE;
            cell.VerticalAlignment = PdfPCell.ALIGN_TOP;
            cell.HorizontalAlignment = align;
            cell.PaddingBottom = 2f;
            cell.PaddingTop = 0f;
            return cell;
        }     
        #region GridViewEvents
        protected void grdReqReport_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            foreach (GridViewRow row in grdReqReport.Rows)
            {
                Label lblflag = (Label)row.FindControl("lblstatus_flag");
                string flag = lblflag.Text;
                if (flag == "N" || flag == "" || flag == null || flag == "NULL")
                {
                    row.ForeColor = System.Drawing.Color.Red;
                }
                else if (flag == "Y")
                {
                    row.ForeColor = System.Drawing.Color.Green;
                }
                else
                {
                    row.ForeColor = System.Drawing.Color.Red;
                }
                //if (flag == "Y")
                //{
                //    row.ForeColor = System.Drawing.Color.Green;
                //}
                //else
                //{
                //    row.ForeColor = System.Drawing.Color.Red;
                //}

            }

            //GridViewRow gvRow = e.Row;
            //if (gvRow.RowType == DataControlRowType.Header)
            //{
            //    if (gvRow.Cells[5].Text == "Agriculture Land (In Acrs.)")
            //    {
            //        gvRow.Cells.Remove(gvRow.Cells[5]);
            //        GridViewRow gvHeader = new GridViewRow(0, 0, DataControlRowType.Header, DataControlRowState.Insert);
            //        TableCell headerCell0 = new TableCell()
            //        {
            //            Text = "Total Land area Required",
            //            HorizontalAlign = HorizontalAlign.Center,
            //            RowSpan = 2
            //        };

            //        gvHeader.Cells.Add(headerCell0);

            //        grdReqReport.Controls[0].Controls.AddAt(5, gvHeader);
            //    }
            //}
            //if (e.Row.RowType == DataControlRowType.DataRow)
            //{
            //    HiddenField hdnregid = (HiddenField)e.Row.FindControl("hdnregid");
            //    if (hdnregid.Value != "")
            //    {
            //        HyperLink lnkupdate = (HyperLink)e.Row.FindControl("hlDocumentView");
            //        lnkupdate.NavigateUrl = "~/Views/AppendixDocuments.aspx?t=" + Encrypted.EncyptIt(hdnregid.Value);
            //    }
            //}
        }
        protected void grdReqReport_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName == "Submitview")
                {


                    GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
                    string tid = e.CommandArgument.ToString();
                    //string RowId = row.Cells[1].Text;
                    //string HHId = row.Cells[2].Text;
                    //Response.Redirect("~/Views/SeS/SesHHDetailsView.aspx?" + QStringEncDecrypt.Encrypt("ID=" + tid + "&RowId=" + RowId));
                    Response.Redirect("~/Views/SeS/SesHHDetailsView.aspx?" + QStringEncDecrypt.Encrypt("RowId=" + tid));
                    DataSet ds = rbal.GetRequestsByCOLid(tid);


                }

                if (e.CommandName == "FamilyTag")
                {
                    GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
                    string tid = e.CommandArgument.ToString();

                    Response.Redirect("~/Views/SeS/Ses_Familytagging.aspx?" + QStringEncDecrypt.Encrypt("HHSID=" + tid));


                }
                if (e.CommandName == "pdfpafupdate")
                {

                    GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
                    string tid = e.CommandArgument.ToString();
                    Session["HouseID"] = tid;

                    //Response.Redirect("~/Views/Sesv2/HHSfamilyConformation.aspx?" + QStringEncDecrypt.Encrypt("HHSID=" + tid + "&ProjectName=" + ddlpName.SelectedValue.Trim() + "&PNID=" + ddlpnid.SelectedValue.Trim()));
                    // Response.Redirect("~/Views/Sesv2/HHSfamilyConformation.aspx?" + QStringEncDecrypt.Encrypt("HHSID=" + tid) + QStringEncDecrypt.Encrypt("ProjectName=" + ddlpName.SelectedValue.Trim()) + QStringEncDecrypt.Encrypt("PNID=" + ddlpnid.SelectedValue.Trim()));

                    string Url = "~/Views/SesV3/HHSfamilyConformation_V3.aspx?" + QStringEncDecrypt.Encrypt(Session["HouseID"].ToString()) + ',' + QStringEncDecrypt.Encrypt(Session["Pname"].ToString()) + ',' + QStringEncDecrypt.Encrypt(Session["PId"].ToString());
                    Response.Redirect(Url, true);


                }
                //if (e.CommandName == "cattle")
                //{


                //    GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
                //    string tid = e.CommandArgument.ToString();
                //    Session["HouseID"] = tid;


                //    string Url = "~/Views/SesV3/viewandeditcattle_V3.aspx?" + QStringEncDecrypt.Encrypt("HHSID=" + tid);
                //    Response.Redirect(Url, true);


                //}
            }
            catch (Exception ex)
            {

                ex.Message.ToString();
            }
        }
        protected void grdstatus_PreRender(object sender, EventArgs e)
        {
            if (grdstatus.Rows.Count > 0)
            {
                grdstatus.UseAccessibleHeader = true;
                grdstatus.HeaderRow.TableSection = TableRowSection.TableHeader;
                grdstatus.FooterRow.TableSection = TableRowSection.TableFooter;

            }
        }
        protected void grdstatus_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName == "Total")
                {
                    BindSESSurveyReportDataforPS("", hdnclusterid.Value);
                }
                else if (e.CommandName == "NotViewed")
                {
                    BindSESSurveyReportDataforPS("1", hdnclusterid.Value);
                }
                else if (e.CommandName == "Opened")
                {
                    BindSESSurveyReportDataforPS("2", hdnclusterid.Value);
                }
                else if (e.CommandName == "ForwardedtoJC")
                {
                    BindSESSurveyReportDataforPS("3", hdnclusterid.Value);
                }
                else if (e.CommandName == "ReturnedfromJC")
                {
                    BindSESSurveyReportDataforPS("4", hdnclusterid.Value);
                }
                else if (e.CommandName == "Approved")
                {
                    BindSESSurveyReportDataforPS("14", hdnclusterid.Value);
                }
                else if (e.CommandName == "LAO")
                {
                    BindSESSurveyReportDataforPS("16", hdnclusterid.Value);
                }
            }
            catch (Exception)
            {

                throw;
            }
        }
        protected void grdReqReport_DataBound1(object sender, EventArgs e)
        {

            GridViewRow row = new GridViewRow(0, 0, DataControlRowType.Header, DataControlRowState.Normal);
            TableHeaderCell cell = new TableHeaderCell();
            cell.Text = "Customers";
            cell.ColumnSpan = 2;
            row.Controls.Add(cell);

            cell = new TableHeaderCell();
            cell.ColumnSpan = 2;
            cell.Text = "Employees";
            row.Controls.Add(cell);

            row.BackColor = ColorTranslator.FromHtml("#3AC0F2");
            grdReqReport.HeaderRow.Parent.Controls.AddAt(0, row);
        }
        protected void grdReqReport_RowCreated(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                GridView HeaderGrid = (GridView)sender;
                GridViewRow HeaderGridRow = new GridViewRow(0, 4, DataControlRowType.Header,
                                                            DataControlRowState.Insert);  //creating new Header Type 
                TableCell HeaderCell = new TableCell(); //creating HeaderCell
                HeaderCell.Text = "Department";
                HeaderCell.ColumnSpan = 2;
                HeaderGridRow.Cells.Add(HeaderCell);//Adding HeaderCell to header.



                grdReqReport.Controls[0].Controls.AddAt(0, HeaderGridRow);
            }
        }
        protected void grdReqReport_PreRender1(object sender, EventArgs e)
        {
            if (grdReqReport.Rows.Count > 0)
            {
                grdReqReport.UseAccessibleHeader = true;
                grdReqReport.HeaderRow.TableSection = TableRowSection.TableHeader;
                grdReqReport.FooterRow.TableSection = TableRowSection.TableFooter;
            }
        }
        #endregion

       

       
    }
}