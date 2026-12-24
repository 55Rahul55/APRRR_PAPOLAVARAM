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
namespace APRR_PAPOLAVARAM.Views.SesV3
{
    public partial class RRO_List_V3 : System.Web.UI.Page
    {
        RequestsBAL rbal = new RequestsBAL();
        string DistId = string.Empty;
        private readonly object Element;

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
                        if (Request.QueryString["?enc"] != "")
                        {


                            string encryptedqstring = Request.QueryString["?enc"].Replace(" ", "+");
                            string path = QStringEncDecrypt.Decrypt(encryptedqstring);


                            if (path.Contains("HHSID") && path.Contains("HHSNAME"))
                            {

                                string[] QueryStringparameters = path.Split(new char[] { '&' });
                                if (QueryStringparameters != null)
                                {
                                    Session["HHSID"] = QueryStringparameters[0].Split('=')[1].ToString().Trim();
                                    Session["HHSNAME"] = QueryStringparameters[1].Split('=')[1].ToString().Trim();

                                    hdnhabitationid.Value = Session["HHSID"].ToString();
                                    hdnhabitationname.Value = Session["HHSNAME"].ToString();


                                }

                            }
                        }
                        UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];

                        if (portalUser != null)
                        {
                            hfname.Value = portalUser.UserName.ToString();
                            hfdesignation.Value = portalUser.Designation.ToString();
                            hfuserid.Value = portalUser.UserID.ToString();
                            hfrole.Value = portalUser.RoleID.ToString();
                            DistId = portalUser.District_ID.ToString();
                        }
                        // Radio Button Default Functionality
                        rblfamilytype.SelectedValue = "1";
                        divPDF.Visible = true;
                        divPAF.Visible = false;
                        Session["Radiovalue"] = rblfamilytype.Text;
                        hdnhabitationid.Value = Session["TAH_HabitationID"].ToString();
                        hdnhabitationname.Value = Session["TAH_HabitaionName"].ToString();
                        BindSESSurveyReportDataforPDF(hdnhabitationid.Value, rblfamilytype.SelectedValue.Trim());

                    }
                }
            }
            catch (Exception)
            {

                throw;
            }
        }

        protected void BindSESSurveyReportDataforPS(string UserID)
        {
            try
            {
                //string MROStatus = "";
                //string RROStatus ="";
                //string RRORemarks = "";
                //string RROConfirmDate ="";

                UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
                string DistId = portalUser.District_ID.ToString();
                DataSet ds = new DataSet();
                UsersBAL objBal = new UsersBAL();
                string Flag = rblfamilytype.SelectedItem.Text;
                ds = objBal.BindSESSurveyReportDataforRRO(UserID, Flag);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    grdReqReport.DataSource = ds.Tables[0];
                    grdReqReport.DataBind();
                    grdReqReport.UseAccessibleHeader = true;
                    grdReqReport.HeaderRow.TableSection = TableRowSection.TableHeader;
                    grdReqReport.FooterRow.TableSection = TableRowSection.TableFooter;

                    //for (int k = 0; k > ds.Tables[0].Rows.Count; k++)
                    //{
                    //    MROStatus = ds.Tables[0].Rows[k]["MRO_Status"].ToString();
                    //    RROStatus = ds.Tables[0].Rows[k]["RRO_Status"].ToString();
                    //    RRORemarks = ds.Tables[0].Rows[k]["RRO_Remarks"].ToString();
                    //    RROConfirmDate = ds.Tables[0].Rows[k]["RRO_Conformation_Date"].ToString();



                    foreach (GridViewRow row in grdReqReport.Rows)
                    {
                        //string MROStatus = ds.Tables[0].Rows[0]["MRO_Status"].ToString();
                        //string RROStatus = ds.Tables[0].Rows[0]["RRO_Status"].ToString();
                        //string RRORemarks = ds.Tables[0].Rows[0]["RRO_Remarks"].ToString();
                        //string RROConfirmDate = ds.Tables[0].Rows[0]["RRO_Conformation_Date"].ToString();
                        CheckBox chk = (CheckBox)row.FindControl("chkselect");
                        Label Mrostatus = (Label)row.FindControl("lblmrostatus");
                        Label Rrostatus = (Label)row.FindControl("lblrrostatus");
                        Label RroRemarks = (Label)row.FindControl("lblRemarks");
                        Label RroDate = (Label)row.FindControl("lbldate");

                        if (Mrostatus.Text == "Y" && Rrostatus.Text == "Y")
                        {

                            row.ForeColor = System.Drawing.Color.Green;
                            // chk.Checked = true;
                            chk.Enabled = false;
                            //chk.Checked = true;

                            // btnapprove1.Visible = false;
                            //btnapprove.Visible = false;
                            //   btnreject.Visible = false;
                            //  txtremarks1.Text = RroRemarks.Text;
                            //   lbldatetime.Text = RroDate.Text;
                            //   txtremarks1.Enabled = false;



                        }
                        else if (Mrostatus.Text == "Y" && Rrostatus.Text == "W")
                        {
                            row.ForeColor = System.Drawing.Color.Orange;
                        }
                        else
                        {
                            row.ForeColor = System.Drawing.Color.Red;
                            chk.Checked = false;
                            chk.Enabled = true;
                            txtremarks1.Enabled = true;
                            // btnapprove1.Visible = true;
                            // btnapprove.Visible = true;

                            // btnreject.Visible = true;
                        }
                    }
                }
                // }
                else
                {
                    //grdReqReport.DataSource = ds.Tables[0];
                    //grdReqReport.DataBind();
                    //grdReqReport.UseAccessibleHeader = true;
                    //grdReqReport.HeaderRow.TableSection = TableRowSection.TableHeader;
                    //grdReqReport.FooterRow.TableSection = TableRowSection.TableFooter;
                }


                //if (ds.Tables[1].Rows.Count > 0)
                //{
                //    lblnoofaffectives.Text = ds.Tables[1].Rows[0]["NoofAffectedFamilies"].ToString();
                //    lblmrorejected.Text = ds.Tables[1].Rows[0]["RRRej"].ToString();
                //    lblpsapproved.Text = ds.Tables[1].Rows[0]["NoofPSApproved"].ToString();
                //    lblrejectedbyps.Text = ds.Tables[1].Rows[0]["NoofPSRej"].ToString();

                //}
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }


        }

        protected void BindSESSurveyReportDataforPAF(string UserID, string Flag)
        {
            try
            {
                //string MROStatus = "";
                //string RROStatus ="";
                //string RRORemarks = "";
                //string RROConfirmDate ="";
                txtremarks1.Visible = false;
                lblremarks.Visible = false;
                btnapprove1.Visible = false;
                btnrejectPDF.Visible = false;
                UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
                string DistId = portalUser.District_ID.ToString();
                DataSet ds = new DataSet();
                UsersBAL objBal = new UsersBAL();
                Flag = rblfamilytype.SelectedItem.Text.Trim();

                ds = objBal.BindSESSurveyReportDataforRRO(UserID, Flag);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    grdreqreportPAF.DataSource = ds.Tables[0];
                    grdreqreportPAF.DataBind();
                    //grdreqreportPAF.UseAccessibleHeader = true;
                    //grdreqreportPAF.HeaderRow.TableSection = TableRowSection.TableHeader;
                    //grdreqreportPAF.FooterRow.TableSection = TableRowSection.TableFooter;

                    //for (int k = 0; k > ds.Tables[0].Rows.Count; k++)
                    //{
                    //    MROStatus = ds.Tables[0].Rows[k]["MRO_Status"].ToString();
                    //    RROStatus = ds.Tables[0].Rows[k]["RRO_Status"].ToString();
                    //    RRORemarks = ds.Tables[0].Rows[k]["RRO_Remarks"].ToString();
                    //    RROConfirmDate = ds.Tables[0].Rows[k]["RRO_Conformation_Date"].ToString();



                    foreach (GridViewRow row in grdreqreportPAF.Rows)
                    {
                        //string MROStatus = ds.Tables[0].Rows[0]["MRO_Status"].ToString();
                        //string RROStatus = ds.Tables[0].Rows[0]["RRO_Status"].ToString();
                        //string RRORemarks = ds.Tables[0].Rows[0]["RRO_Remarks"].ToString();
                        //string RROConfirmDate = ds.Tables[0].Rows[0]["RRO_Conformation_Date"].ToString();
                        CheckBox chk = (CheckBox)row.FindControl("chkselectPAF");
                        Label Mrostatus = (Label)row.FindControl("lblmrostatus1");
                        Label Rrostatus = (Label)row.FindControl("lblrrostatus1");
                        Label RroRemarks = (Label)row.FindControl("lblRemarks1");
                        Label RroDate = (Label)row.FindControl("lbldate1");

                        if (Mrostatus.Text == "Y" && Rrostatus.Text == "Y")
                        {
                            row.ForeColor = System.Drawing.Color.Green;
                            chk.Enabled = false;
                        }
                        else
                        {
                            row.ForeColor = System.Drawing.Color.Red;
                            chk.Checked = false;
                            chk.Enabled = true;
                            txtremarks2.Enabled = true;

                        }
                    }
                }
                // }
                else
                {
                    //grdReqReport.DataSource = ds.Tables[0];
                    //grdReqReport.DataBind();
                    //grdReqReport.UseAccessibleHeader = true;
                    //grdReqReport.HeaderRow.TableSection = TableRowSection.TableHeader;
                    //grdReqReport.FooterRow.TableSection = TableRowSection.TableFooter;
                }


                //if (ds.Tables[1].Rows.Count > 0)
                //{
                //    lblnoofaffectives.Text = ds.Tables[1].Rows[0]["NoofAffectedFamilies"].ToString();
                //    lblmrorejected.Text = ds.Tables[1].Rows[0]["RRRej"].ToString();
                //    lblpsapproved.Text = ds.Tables[1].Rows[0]["NoofPSApproved"].ToString();
                //    lblrejectedbyps.Text = ds.Tables[1].Rows[0]["NoofPSRej"].ToString();

                //}
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }


        }
        protected void BindSESSurveyReportDataforPDF(string Habitationid, string Flag)
        {
            try
            {
                //string MROStatus = "";
                //string RROStatus ="";
                //string RRORemarks = "";
                //string RROConfirmDate ="";
                txtremarks1.Visible = true;
                btnapprove1.Visible = true;
                lblremarks.Visible = true;
                btnrejectPDF.Visible = true;
                UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
                string DistId = portalUser.District_ID.ToString();
                DataSet ds = new DataSet();
                UsersBAL objBal = new UsersBAL();
                Flag = rblfamilytype.SelectedItem.Text;
                ds = objBal.BindSESSurveyReportDataforRRO(Habitationid, Flag);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    grdReqReport.DataSource = ds.Tables[0];
                    grdReqReport.DataBind();
                    // grdReqReport.UseAccessibleHeader = true;
                    // grdReqReport.HeaderRow.TableSection = TableRowSection.TableHeader;
                    //grdReqReport.FooterRow.TableSection = TableRowSection.TableFooter;

                    //for (int k = 0; k > ds.Tables[0].Rows.Count; k++)
                    //{
                    //    MROStatus = ds.Tables[0].Rows[k]["MRO_Status"].ToString();
                    //    RROStatus = ds.Tables[0].Rows[k]["RRO_Status"].ToString();
                    //    RRORemarks = ds.Tables[0].Rows[k]["RRO_Remarks"].ToString();
                    //    RROConfirmDate = ds.Tables[0].Rows[k]["RRO_Conformation_Date"].ToString();



                    foreach (GridViewRow row in grdReqReport.Rows)
                    {
                        //string MROStatus = ds.Tables[0].Rows[0]["MRO_Status"].ToString();
                        //string RROStatus = ds.Tables[0].Rows[0]["RRO_Status"].ToString();
                        //string RRORemarks = ds.Tables[0].Rows[0]["RRO_Remarks"].ToString();
                        //string RROConfirmDate = ds.Tables[0].Rows[0]["RRO_Conformation_Date"].ToString();
                        CheckBox chk = (CheckBox)row.FindControl("chkselect");
                        Label Mrostatus = (Label)row.FindControl("lblmrostatus");
                        Label Rrostatus = (Label)row.FindControl("lblrrostatus");
                        Label RroRemarks = (Label)row.FindControl("lblRemarks");
                        Label RroDate = (Label)row.FindControl("lbldate");

                        if (Mrostatus.Text == "Y" && Rrostatus.Text == "Y")
                        {

                            row.ForeColor = System.Drawing.Color.Green;
                            // chk.Checked = true;
                            chk.Enabled = false;
                            //chk.Checked = true;
                           
                            // btnapprove1.Visible = false;
                            //btnapprove.Visible = false;
                            //   btnreject.Visible = false;
                            //  txtremarks1.Text = RroRemarks.Text;
                            //   lbldatetime.Text = RroDate.Text;
                            //   txtremarks1.Enabled = false;



                        }
                        else if (Mrostatus.Text == "Y" && Rrostatus.Text == "W")
                        {
                            row.ForeColor = System.Drawing.Color.Orange;

                        }
                        else
                        {
                            row.ForeColor = System.Drawing.Color.Red;
                            chk.Checked = false;
                            chk.Enabled = true;
                            txtremarks1.Enabled = true;
                            // btnapprove1.Visible = true;
                            // btnapprove.Visible = true;

                            // btnreject.Visible = true;
                        }
                    }
                }
                // }
                else
                {
                    //grdReqReport.DataSource = ds.Tables[0];
                    //grdReqReport.DataBind();
                    //grdReqReport.UseAccessibleHeader = true;
                    //grdReqReport.HeaderRow.TableSection = TableRowSection.TableHeader;
                    //grdReqReport.FooterRow.TableSection = TableRowSection.TableFooter;
                }


                //if (ds.Tables[1].Rows.Count > 0)
                //{
                //    lblnoofaffectives.Text = ds.Tables[1].Rows[0]["NoofAffectedFamilies"].ToString();
                //    lblmrorejected.Text = ds.Tables[1].Rows[0]["RRRej"].ToString();
                //    lblpsapproved.Text = ds.Tables[1].Rows[0]["NoofPSApproved"].ToString();
                //    lblrejectedbyps.Text = ds.Tables[1].Rows[0]["NoofPSRej"].ToString();

                //}
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }


        }

        protected void grdReqReport_RowDataBound(object sender, GridViewRowEventArgs e)
        {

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

        protected void grdreqreportPAF_RowDataBound(object sender, GridViewRowEventArgs e)
        {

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
        protected void lnktotal_Click(object sender, EventArgs e)
        {
            BindSESSurveyReportDataforPS("");
        }

        protected void lnknotviewed_Click(object sender, EventArgs e)
        {
            BindSESSurveyReportDataforPS("1");
        }

        protected void lnkopened_Click(object sender, EventArgs e)
        {
            BindSESSurveyReportDataforPS("2");
        }

        protected void lnkapproved_Click(object sender, EventArgs e)
        {
            BindSESSurveyReportDataforPS("3");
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
                    Response.Redirect("~/Views/SesV3/MRO_Viewfamily.aspx?" + QStringEncDecrypt.Encrypt("RowId=" + tid));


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
                    Session["HHSID"] = tid;
                    
                    //LinkButton pdfid = (row.FindControl("lblPDFID") as LinkButton);
                    Label pdfid = (row.FindControl("lblPDFID") as Label);
                    Session["pdfid"] = pdfid.Text;
                    string Radiovalue = rblfamilytype.SelectedItem.Text;
                    Response.Redirect("~/Views/SesV3/RRO_Viewfamily_V3.aspx?" + QStringEncDecrypt.Encrypt("HHSID=" + tid + "&PDFID=" + pdfid.Text));
                    // Response.Redirect("~/Views/SesV3/RRO_Viewfamily.aspx?" + QStringEncDecrypt.Encrypt("HHSID=" + tid + "&PDFID=" + pdfid.Text +"RValue="+Radiovalue)); // com by LM


                }
                if (e.CommandName == "PdfView")
                {
                    UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
                    PdfPopUP(portalUser.UserID.ToString(), "PDF");
                }
            }
            catch (Exception ex)
            {

                ex.Message.ToString();
            }
        }

        protected void grdreqreportPAF_RowCommand(object sender, GridViewCommandEventArgs e)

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
                    //Response.Redirect("~/Views/SesV3/MRO_Viewfamily.aspx?" + QStringEncDecrypt.Encrypt("RowId=" + tid));


                    DataSet ds = rbal.GetRequestsByCOLid(tid);


                }

                if (e.CommandName == "FamilyTag")
                {
                    GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
                    string tid = e.CommandArgument.ToString();

                    Response.Redirect("~/Views/SeS/Ses_Familytagging.aspx?" + QStringEncDecrypt.Encrypt("HHSID=" + tid));


                }
                if (e.CommandName == "pdfpafupdate1")
                {


                    GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
                    string tid = e.CommandArgument.ToString();
                    LinkButton pafid = (row.FindControl("lblPDFID1") as LinkButton);
                    //string rvalue =Convert.ToString (Session["Radiovalue"]);
                    Response.Redirect("~/Views/SeSV3/RRO_Viewfamily_V3.aspx?" + QStringEncDecrypt.Encrypt("HHSID=" + tid + "&PAFID=" + pafid.Text));


                }
                if (e.CommandName == "PafView")
                {
                    UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
                    PafPopUP(portalUser.UserID.ToString(), "PAF");
                }
            }
            catch (Exception ex)
            {

                ex.Message.ToString();
            }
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
                        BindSESSurveyReportDataforPS("");
                        pnlgrid.Visible = true;
                        pnlform.Visible = false;
                    }
                    if (status == "14")
                    {
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Updated!','Request Approved Successfully','success');", true);
                        //sm.SendMail(lblemail.Text, "Support@aptonline.in", lblprojectName.Text + "," + "Forwarded to JD, R&R", "Dear Team,  </br> Your Request is forwarded to Joint Director, R&R Successfully. </br> Thanks & Regards</br>Superintendent, R&R", "");
                        BindSESSurveyReportDataforPS("");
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

        protected void btnreject_Click(object sender, EventArgs e)
        {
            Updatestatus(hdnregid.Value, "14", txtremarks.Text, "");
        }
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

        protected void lnkback_Click(object sender, EventArgs e)
        {
            pnlgrid.Visible = true;
            pnlform.Visible = false;
            BindSESSurveyReportDataforPS("");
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
                    BindSESSurveyReportDataforPS("");
                }
                else if (e.CommandName == "NotViewed")
                {
                    BindSESSurveyReportDataforPS("1");
                }
                else if (e.CommandName == "Opened")
                {
                    BindSESSurveyReportDataforPS("2");
                }
                else if (e.CommandName == "ForwardedtoJC")
                {
                    BindSESSurveyReportDataforPS("3");
                }
                else if (e.CommandName == "ReturnedfromJC")
                {
                    BindSESSurveyReportDataforPS("4");
                }
                else if (e.CommandName == "Approved")
                {
                    BindSESSurveyReportDataforPS("14");
                }
                else if (e.CommandName == "LAO")
                {
                    BindSESSurveyReportDataforPS("16");
                }
            }
            catch (Exception)
            {

                throw;
            }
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

        protected void grdReqReport_DataBound(object sender, EventArgs e)
        {

        }

        protected void grdReqReport_DataBound1(object sender, EventArgs e)
        {
            if (grdReqReport.Rows.Count > 0)
            {
                grdReqReport.UseAccessibleHeader = true;
                grdReqReport.HeaderRow.TableSection = TableRowSection.TableHeader;
                grdReqReport.FooterRow.TableSection = TableRowSection.TableFooter;
            }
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

        protected void btnapprove1_Click(object sender, EventArgs e)
        {
            sesDropdownBal obj = new sesDropdownBal();

            foreach (GridViewRow item in grdReqReport.Rows)
            {
                CheckBox chk = (CheckBox)item.FindControl("chkselect");
                Label hhid = (Label)item.FindControl("lblHHSID");
                LinkButton pdfid = (LinkButton)item.FindControl("lblPDFID");
                HiddenField hdnrowid = (HiddenField)item.FindControl("hdnrowid");

                if (chk.Checked)
                {
                    UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
                    DataTable dtstatus = new DataTable();
                    dtstatus = obj.Update_RRO_PDF_Family_Status(hhid.Text, pdfid.Text, "Y", txtremarks1.Text.ToString(), portalUser.UserID);
                    if (dtstatus.Rows.Count > 0)
                    {
                        if (dtstatus.Rows[0].ItemArray[0].ToString() == "1")
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", @"Swal.fire({
                            title: 'Success!',
                           text: 'Saved Successfully',
                            icon: 'success'

                        }).then((value) => {
                            window.location ='/APRRPACK/Views/SesV3/RRO_List.aspx';
                        });", true);
                        }
                        if (dtstatus.Rows[0].ItemArray[0].ToString() == "2")
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", @"Swal.fire({
                            title: 'Error!',
                           text: 'PDF ID Not Available',
                            icon: 'error'

                        }).then((value) => {
                            window.location ='/APRRPACK/Views/SesV3/RRO_List.aspx';
                        });", true);
                        }
                        //  string msg = dtstatus.Rows[0]["Msg"].ToString();
                        //ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success!','" + dtstatus.Rows[0]["Msg"].ToString() + "','success');", true);
                        //chk.Enabled = false;
                        //chk.Checked = true;
                        // BindSESSurveyReportDataforPS(portalUser.UserID.ToString());




                    }

                }
                //else if (! chk.Checked )
                //{
                //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error!','Please select atleast one record ','error');", true);

                //}






            }
            //ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success','Approved Successfully','success');", true);

        }
        protected void btnapprove2_Click(object sender, EventArgs e)
        {
            sesDropdownBal obj = new sesDropdownBal();

            foreach (GridViewRow item in grdreqreportPAF.Rows)
            {
                CheckBox chk = (CheckBox)item.FindControl("chkselectPAF");
                Label hhid = (Label)item.FindControl("lblHHSID1");
                LinkButton pdfid = (LinkButton)item.FindControl("lblPDFID1");
                HiddenField hdnrowid = (HiddenField)item.FindControl("hdnrowid1");

                if (chk.Checked)
                {
                    UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
                    DataTable dtstatus = new DataTable();
                    dtstatus = obj.Update_RRO_PDF_Family_Status(hhid.Text, pdfid.Text, "Y", txtremarks2.Text.ToString(), portalUser.UserID);
                    if (dtstatus.Rows.Count > 0)
                    {
                        if (dtstatus.Rows[0].ItemArray[0].ToString() == "1")
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", @"Swal.fire({
                            title: 'Success!',
                           text: 'Saved Successfully',
                            icon: 'success'

                        }).then((value) => {
                            window.location ='/APRRPACK/Views/SesV3/RRO_List.aspx';
                        });", true);
                        }
                        if (dtstatus.Rows[0].ItemArray[0].ToString() == "2")
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", @"Swal.fire({
                            title: 'Error!',
                           text: 'PDF ID Not Available',
                            icon: 'error'

                        }).then((value) => {
                            window.location ='/APRRPACK/Views/SesV3/RRO_List.aspx';
                        });", true);
                        }
                        //  string msg = dtstatus.Rows[0]["Msg"].ToString();
                        //ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success!','" + dtstatus.Rows[0]["Msg"].ToString() + "','success');", true);
                        //chk.Enabled = false;
                        //chk.Checked = true;
                        // BindSESSurveyReportDataforPS(portalUser.UserID.ToString());




                    }

                }
                //else if (! chk.Checked )
                //{
                //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error!','Please select atleast one record ','error');", true);

                //}






            }
            //ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success','Approved Successfully','success');", true);

        }

        protected void grdReqReport_PreRender(object sender, EventArgs e)
        {
            if (grdReqReport.Rows.Count > 0)
            {
                grdReqReport.UseAccessibleHeader = true;
                grdReqReport.HeaderRow.TableSection = TableRowSection.TableHeader;
                grdReqReport.FooterRow.TableSection = TableRowSection.TableFooter;
            }
        }

        protected void grdreqreportPAF_PreRender(object sender, EventArgs e)
        {
            if (grdreqreportPAF.Rows.Count > 0)
            {
                grdreqreportPAF.UseAccessibleHeader = true;
                grdreqreportPAF.HeaderRow.TableSection = TableRowSection.TableHeader;
                grdreqreportPAF.FooterRow.TableSection = TableRowSection.TableFooter;
            }
        }
        protected void rblfamilytype_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (rblfamilytype.SelectedItem.Value == "0")
            {
                UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
                BindSESSurveyReportDataforPAF(portalUser.UserID.ToString(), rblfamilytype.SelectedValue.Trim());
                divPDF.Visible = false;
                divPAF.Visible = true;
                Session["Radiovalue"] = rblfamilytype.Text;

            }
            else if (rblfamilytype.SelectedItem.Value == "1")
            {
                UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
                BindSESSurveyReportDataforPDF(portalUser.UserID.ToString(), rblfamilytype.SelectedValue.Trim());
                divPAF.Visible = false;
                divPDF.Visible = true;
            }

        }

        protected void checkAll_CheckedChanged(object sender, EventArgs e)
        {

            foreach (GridViewRow row in grdReqReport.Rows)
            {

                CheckBox checkAllPdf = (CheckBox)grdReqReport.HeaderRow.FindControl("checkAll");
                CheckBox chkrow = (CheckBox)row.FindControl("chkselect");
                Label Mrostatus = (Label)row.FindControl("lblmrostatus");
                Label Rrostatus = (Label)row.FindControl("lblrrostatus");
                if (Mrostatus.Text == "Y" && Rrostatus.Text == "Y")
                {
                    chkrow.Checked = false;

                    //if (checkAll.Checked == false)
                    //{
                    //    checkAll.Checked = true;
                    //}
                    //else
                    //{
                    //    checkAll.Checked = false;
                    //}
                    if (checkAllPdf.Checked == true)
                    {
                        checkAllPdf.Checked = true;
                    }
                    else
                    {
                        chkrow.Checked = false;
                    }
                }
                else
                {
                    //chkrow.Checked = true;
                }
            }
        }
        protected void checkAllPAf_CheckedChanged(object sender, EventArgs e)
        {
            foreach (GridViewRow row in grdreqreportPAF.Rows)
            {
                CheckBox checkAllpaf = (CheckBox)grdreqreportPAF.HeaderRow.FindControl("checkAllPAf");
                CheckBox chkrow = (CheckBox)row.FindControl("chkselectPAF");
                Label Mrostatus = (Label)row.FindControl("lblmrostatus1");
                Label Rrostatus = (Label)row.FindControl("lblrrostatus1");


                if (Mrostatus.Text == "Y" && Rrostatus.Text == "Y")
                {
                    chkrow.Checked = false;
                    //if (checkAllpaf.Checked == false)
                    //{
                    //    checkAllpaf.Checked = true;
                    //}
                    //else
                    //{
                    //    checkAllpaf.Checked = false;
                    //}

                    if (checkAllpaf.Checked == true)
                    {
                        checkAllpaf.Checked = true;
                    }
                    else
                    {
                        chkrow.Checked = false;
                    }
                }
                else
                {
                    //chkrow.Checked = true;
                }
            }
        }

        protected void btnreject1_Click(object sender, EventArgs e)
        {
            sesDropdownBal obj = new sesDropdownBal();

            foreach (GridViewRow item in grdreqreportPAF.Rows)
            {
                CheckBox chk = (CheckBox)item.FindControl("chkselectPAF");
                Label hhid = (Label)item.FindControl("lblHHSID1");
                LinkButton pdfid = (LinkButton)item.FindControl("lblPDFID1");
                HiddenField hdnrowid = (HiddenField)item.FindControl("hdnrowid1");

                if (chk.Checked)
                {
                    UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
                    DataTable dtstatus = new DataTable();
                    dtstatus = obj.Update_RRO_PDF_Family_Status(hhid.Text, pdfid.Text, "N", txtremarks2.Text.ToString(), portalUser.UserID);
                    if (dtstatus.Rows.Count > 0)
                    {
                        if (dtstatus.Rows[0].ItemArray[0].ToString() == "1")
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", @"Swal.fire({
                                title: 'Success!',
                               text: 'Rejected Successfully',
                                icon: 'success'

                            }).then((value) => {
                                window.location ='/APRRPACK/Views/SesV3/RRO_List.aspx';
                            });", true);
                        }
                        if (dtstatus.Rows[0].ItemArray[0].ToString() == "2")
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", @"Swal.fire({
                                title: 'Error!',
                               text: 'PDF ID Not Available',
                                icon: 'error'

                            }).then((value) => {
                                window.location ='/APRRPACK/Views/SesV3/RRO_List.aspx';
                            });", true);
                        }

                    }

                }
            }
        }

        protected void btnrejectPDF_Click(object sender, EventArgs e)
        {
            sesDropdownBal obj = new sesDropdownBal();

            foreach (GridViewRow item in grdReqReport.Rows)
            {
                CheckBox chk = (CheckBox)item.FindControl("chkselect");
                Label hhid = (Label)item.FindControl("lblHHSID");
                LinkButton pdfid = (LinkButton)item.FindControl("lblPDFID");
                HiddenField hdnrowid = (HiddenField)item.FindControl("hdnrowid");

                if (chk.Checked)
                {
                    UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
                    DataTable dtstatus = new DataTable();
                    dtstatus = obj.Update_RRO_PDF_Family_Status(hhid.Text, pdfid.Text, "N", txtremarks1.Text.ToString(), portalUser.UserID);
                    if (dtstatus.Rows.Count > 0)
                    {
                        if (dtstatus.Rows[0].ItemArray[0].ToString() == "1")
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", @"Swal.fire({
                            title: 'Success!',
                           text: 'Saved Successfully',
                            icon: 'success'

                        }).then((value) => {
                            window.location ='/APRRPACK/Views/SesV3/RRO_List.aspx';
                        });", true);
                        }
                        if (dtstatus.Rows[0].ItemArray[0].ToString() == "2")
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", @"Swal.fire({
                            title: 'Error!',
                           text: 'PDF ID Not Available',
                            icon: 'error'

                        }).then((value) => {
                            window.location ='/APRRPACK/Views/SesV3/RRO_List.aspx';
                        });", true);
                        }

                    }

                }

            }
        }

        private void PdfPopUP(string UserID, string flag)
        {

            UsersBAL obj = new UsersBAL();

            DataSet dtreport = obj.BindSESSurveyReportDataforRRO(UserID, flag);
            if (dtreport.Tables[0].Rows.Count > 0)
            {
                GridView2.Visible = true;
                GridView2.DataSource = dtreport.Tables[0];
                GridView2.DataBind();
                //GridPopUp.HeaderRow.TableSection = TableRowSection.TableHeader;
                //GridPopUp.FooterRow.TableSection = TableRowSection.TableFooter;
                //ClientScript.RegisterStartupScript(this.GetType(), "Pop", "openModalVVLoom();", true); PafView
                ScriptManager.RegisterStartupScript(this, this.GetType(), "pop1", "$('#PopPdf1').modal('show')", true);
                //ClientScript.RegisterStartupScript(this.GetType(), "Pop", "openModalVillageSociety();", true);

            }

        }

        private void PafPopUP(string UserID, string flag)
        {

            UsersBAL obj = new UsersBAL();

            DataSet dtreport = obj.BindSESSurveyReportDataforRRO(UserID, flag);
            if (dtreport.Tables[0].Rows.Count > 0)
            {
                GridView1.Visible = true;
                GridView1.DataSource = dtreport.Tables[0];
                GridView1.DataBind();
                //GridPopUp.HeaderRow.TableSection = TableRowSection.TableHeader;
                //GridPopUp.FooterRow.TableSection = TableRowSection.TableFooter;
                //ClientScript.RegisterStartupScript(this.GetType(), "Pop", "openModalVVLoom();", true); PafView
                ScriptManager.RegisterStartupScript(this, this.GetType(), "pop1", "$('#PopPaf1').modal('show')", true);
                //ClientScript.RegisterStartupScript(this.GetType(), "Pop", "openModalVillageSociety();", true);

            }
        }

        protected void btnback_Click(object sender, EventArgs e)
        {


            string Url = "~/Views/SesV3/SES_RRO_AbstractData_V3.aspx";
            Response.Redirect(Url, true);
        }
    }
}