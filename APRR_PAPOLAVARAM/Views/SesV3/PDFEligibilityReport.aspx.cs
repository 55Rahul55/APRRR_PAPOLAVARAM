using BAL;
using DAL;
using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using APRR_PAPOLAVARAM.Utillities;
using System.Configuration;
using System.IO;

using System.Text.RegularExpressions;
using System.Web.Services;
using Newtonsoft.Json;
using System.Web.Script.Serialization;

namespace APRR_PAPOLAVARAM.Views.SesV3
{
    public partial class PDFEligibilityReport : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["PortalUser"] == null)
            {
                Response.Redirect("/APRRPACK/Views/Login.aspx");
            }
            else
            {
                GetPDFEligibilityReport();


            }
        }


        private void GetPDFEligibilityReport()
        {
            try
            {
                sesDropdownBal obj = new sesDropdownBal();
                DataTable dt = obj.GetPDFEligibilityReport();
                //ViewState["Total_data"]= dt;
                if (dt.Rows.Count > 0)
                {


                    //DataTable dtm = dt.Clone();
                    //for (int i = 0; i <= 100; i++)
                    //{
                    //    DataRow row = dt.Rows[i];
                    //    dtm.Rows.Add(row);
                    //}
                    //gvPDFEligibilityReport.DataSource = dtm;
                    //gvPDFEligibilityReport.DataBind();

                    DataTable dtn = dt.Clone();
                    dtn = dt.Rows.Cast<System.Data.DataRow>().Take(100).CopyToDataTable();
                    if (dtn.Rows.Count > 0)
                    {
                        gvPDFEligibilityReport.DataSource = dtn;
                        gvPDFEligibilityReport.DataBind();
                    }
                    else
                    {
                        gvPDFEligibilityReport.DataSource = null;
                        gvPDFEligibilityReport.DataBind();
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "EmptyNumberAlert", "Message('Error','No Data Found','error');", true);
                    return;
                }
                
                
            }
            catch (Exception ex)
            {

                ex.Message.ToString();
            }

        }

        protected void btnexcel_Click(object sender, EventArgs e)
        {
            //                DISTRICTID,	DistName,	MANDALID,	MandalName,	VILLAGEID,	VillageName,	HABITATION_NAME,	ClusterID,	HHSID,
            //NAME,	Ses_RowID,	PDFID,	MRO_Status,	MRO_UserID,	MRO_Confirmation_Date,	MRO_Remarks,	CASTEID,	Cast_Desc,
            //Status,	OptionType,	AnnuityOptionDesc
            try
            {
                sesDropdownBal obj = new sesDropdownBal();
                DataTable dttotal = obj.GetPDFEligibilityReport();
                dttotal.Columns.Remove("DISTRICTID");
                dttotal.Columns.Remove("MANDALID");
                dttotal.Columns.Remove("VILLAGEID");
                dttotal.Columns.Remove("Ses_RowID");
                dttotal.Columns.Remove("PDFID");
                dttotal.Columns.Remove("MRO_Status");
                dttotal.Columns.Remove("MRO_UserID");
                dttotal.Columns.Remove("MRO_Confirmation_Date");//If wanted to enable give in DD-MM-YYYY format from database
                dttotal.Columns.Remove("MRO_Remarks");
                dttotal.Columns.Remove("CASTEID");

                if (dttotal.Rows.Count > 0)
                {

                    Response.ClearContent();
                    Response.Buffer = true;
                    Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "PDFEligibilityReport.xls"));
                    Response.ContentType = "application/ms-excel";

                    string str = string.Empty;
                    foreach (DataColumn dtcol in dttotal.Columns)
                    {
                        Response.Write(str + dtcol.ColumnName);
                        str = "\t";
                    }
                    Response.Write("\n");
                    foreach (DataRow dr in dttotal.Rows)
                    {
                        str = "";
                        for (int j = 0; j < dttotal.Columns.Count; j++)
                        {
                            Response.Write(str + Convert.ToString(dr[j]));
                            str = "\t";
                        }
                        Response.Write("\n");
                    }
                    Response.End();
                }
            }
            catch(Exception ex)
            {
                ex.Message.ToString();
            }
        }
    }
}