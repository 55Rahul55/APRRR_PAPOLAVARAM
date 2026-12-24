using BAL;
using DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace APRR_PAPOLAVARAM.Views.SesV3
{
    public partial class InEligiblePDFReport : System.Web.UI.Page
    {
        MenuBAL obj = new MenuBAL();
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
                        string userId = "";                        

                        if (portalUser != null)
                        {
                            userId = portalUser.UserID.ToString();
                            //  habitationid = portalUser.Habitation_ID.ToString();
                            //   hdnhabitationid.Value = habitationid;
                        }

                        GetInEligiblePdfRptData(userId);

                        //gridtabledata.Visible = false;
                        //gridcomponent.Visible = false;
                        //SavedAminities("COL96");
                        //pcomponent.Visible = false;
                    }
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
                //throw ex;
            }
        }
        public void GetInEligiblePdfRptData(string userId)
        {
            //string Userid = string.Empty;
            //UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];

            //Userid = portalUser.UserID.ToString().Trim();
            DataTable dt = new DataTable();
            try
            {
                dt = obj.GetInEligiblePDFRptData(userId);

                if (dt.Rows.Count > 0)
                {
                    divgrid.Visible = true;
                    divNoRecords.Visible = false;
                    gvIneligiblePdfRpt.DataSource = dt;
                    gvIneligiblePdfRpt.DataBind();
                    gvIneligiblePdfRpt.UseAccessibleHeader = true;
                    gvIneligiblePdfRpt.HeaderRow.TableSection = TableRowSection.TableHeader;
                    //gvColonydetails.FooterRow.TableSection = TableRowSection.TableFooter;
                    ////lblcid.Text = dtcolony.Rows[0]["ColonyID"].ToString();
                }
                else
                {
                    divgrid.Visible = false;
                    divNoRecords.Visible = true;
                    lblEmptyData.Text = "No Records Found";
                }

            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        private void ExportGridToExcel(object sender, EventArgs e)//GridView grd,string filename
        {
            //Response.Clear();
            //Response.Buffer = true;
            //Response.Charset = "";
            //Response.ContentEncoding = System.Text.Encoding.UTF8;
            //Response.BinaryWrite(System.Text.Encoding.UTF8.GetPreamble());                       
            //Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            //Response.AddHeader("content-disposition", "attachment;filename=InEligibilityPDFReport.xls");
            //using (StringWriter sw=new StringWriter())
            //{
            //    using (HtmlTextWriter hw=new HtmlTextWriter(sw))
            //    {
            //        gvIneligiblePdfRpt.RenderControl(hw);
            //        Response.Output.Write(sw.ToString());
            //        Response.Flush();
            //        Response.End();
            //    }
            //}

        }
        public override void VerifyRenderingInServerForm(Control control)
        {
            //base.VerifyRenderingInServerForm(control);
        }

        protected void btnexcel_Click(object sender, EventArgs e)
        {
            Response.Clear();
            Response.Buffer = true;
            Response.Charset = "";
            Response.ContentEncoding = System.Text.Encoding.UTF8;
            Response.BinaryWrite(System.Text.Encoding.UTF8.GetPreamble());
            //Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            Response.ContentType = "application/vnd.ms-excel";
            Response.AddHeader("content-disposition", "attachment;filename=InEligibilityPDFReport.xls");
            using (StringWriter sw = new StringWriter())
            {
                sw.Write("\uFEFF");
                using (HtmlTextWriter hw = new HtmlTextWriter(sw))
                {

                    gvIneligiblePdfRpt.RenderControl(hw);
                    Response.Output.Write(sw.ToString());
                    Response.Flush();
                    Response.End();
                }
            }
        }

        //protected void btnexcel_Click(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        MenuBAL obj = new MenuBAL();
        //        DataTable dttotal = obj.GetInEligiblePDFRptData();
        //        if (dttotal.Rows.Count > 0)
        //        {
        //            Response.ClearContent();
        //            Response.Buffer = true;
        //            Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "InEligibilityPDFReport.xls"));
        //            Response.ContentType = "application/ms-excel";
        //            Response.ContentEncoding = System.Text.Encoding.UTF8;
        //            Response.Charset = "UTF-8";
        //            string str = string.Empty;
        //            foreach (DataColumn dtcol in dttotal.Columns)
        //            {
        //                Response.Write(str + dtcol.ColumnName);
        //                str = "\t\t";
        //            }
        //            Response.Write("\n");
        //            foreach (DataRow dr in dttotal.Rows)
        //            {
        //                str = "";
        //                for (int j = 0; j < dttotal.Columns.Count; j++)
        //                {
        //                    Response.Write(str + HttpUtility.HtmlEncode(Convert.ToString(dr[j])));
        //                    str = "\t";
        //                }
        //                Response.Write("\n");
        //            }
        //            Response.End();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ex.Message.ToString();
        //    }
        //}

        //[WebMethod]
        //public static List<InEligiblePDFRptModel> GetInEligiblePDFRpt()
        //{
        //    List<InEligiblePDFRptModel> lst = new List<InEligiblePDFRptModel>();

        //    string jsonResult = "";

        //    try
        //    {
        //        MenuBAL obj = new MenuBAL();
        //        DataSet dsBoard = new DataSet();
        //        dsBoard = obj.GetsurveyData();

        //        if (dsBoard.Tables[1].Rows.Count > 0)
        //        {

        //            foreach (DataRow row in dsBoard.Tables[1].Rows)
        //            {
        //                InEligiblePDFRptModel lstparams = new InEligiblePDFRptModel();
        //                //SNo	HABITATION_NAME	PDFID	SACHIVALAYAM_CODE	HOUSEHOLD_ID	NAME	AADHAR	RATION_CARD	DATEOFBIRTH	GENDER ClusterID	PS_Remarks	MRO_Remarks
        //                lstparams.SNo = row["SNo"].ToString();
        //                lstparams.HABITATION_NAME = row["HABITATION_NAME"].ToString();
        //                lstparams.PDFID = row["PDFID"].ToString();
        //                lstparams.SACHIVALAYAM_CODE = row["SACHIVALAYAM_CODE"].ToString();
        //                lstparams.HOUSEHOLD_ID = row["HOUSEHOLD_ID"].ToString();
        //                lstparams.NAME = row["NAME"].ToString();
        //                lstparams.AADHAR = row["AADHAR"].ToString();
        //                lstparams.RATION_CARD = row["RATION_CARD"].ToString();
        //                lstparams.DATEOFBIRTH = row["DATEOFBIRTH"].ToString();
        //                lstparams.GENDER = row["GENDER"].ToString();
        //                lstparams.ClusterID = row["ClusterID"].ToString();
        //                lstparams.PS_Remarks = row["PS_Remarks"].ToString();
        //                lstparams.MRO_Remarks = row["MRO_Remarks"].ToString();



        //                //string url = QStringEncDecrypt.Encrypt("ID=" + row["PNID"].ToString() + "&type=PN");

        //                //lstparams.URL = url;
        //                lst.Add(lstparams);
        //            }
        //        }

        //    }

        //    catch (Exception ex)
        //    {

        //        throw ex;
        //    }
        //    return lst;


        //}
    }
}