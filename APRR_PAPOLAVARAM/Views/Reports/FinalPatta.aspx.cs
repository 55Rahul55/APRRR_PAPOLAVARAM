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
using Microsoft.Reporting.WebForms;

namespace APRR_PAPOLAVARAM.Views.Reports
{
    public partial class FinalPatta : System.Web.UI.Page
    {
        string ID= string.Empty;
        //string Distid = string.Empty;
        //string Mandalid = string.Empty;
        //string HabitationID = string.Empty;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {

                //if (Request.QueryString["?enc"] != "")
                //{
                //    string encryptedqstring = Request.QueryString["?enc"].Replace(" ", "+");
                //    string path = QStringEncDecrypt.Decrypt(encryptedqstring);




                //    string[] QueryStringparameters = path.Split(new char[] { '&' });
                //    if (QueryStringparameters != null)
                //    {
                //        Distid = QueryStringparameters[0].Split('=')[1].ToString().Trim();
                //        Mandalid = QueryStringparameters[1].Split('=')[1].ToString().Trim();
                //        HabitationID = QueryStringparameters[2].Split('=')[1].ToString().Trim();
                //        //getdata(Distid, Mandalid, HabitationID);
                //    }

                    


                //}
                getdata("0");
            }
        }

        public void getdata(string ID)
        {
            try
            {
                divdt.Visible = true;
                string strReportName = ""; strReportName = "FinalPatta";
                ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Remote;
                ReportViewer1.ServerReport.ReportServerUrl = new Uri(ConfigurationManager.AppSettings["SSRSSERVER"]);
                ReportViewer1.ServerReport.ReportPath = ConfigurationManager.AppSettings["SSRSFOLDER"] + strReportName;
                ReportParameter[] parms = new ReportParameter[1];
                parms[0] = new ReportParameter("Aadhaar", ID);
                //parms[1] = new ReportParameter("Mid", MandalID);
                //parms[2] = new ReportParameter("Habitat", habitationtext);
                this.ReportViewer1.ServerReport.SetParameters(parms);
                this.ReportViewer1.ServerReport.Refresh();
                ReportViewer1.AsyncRendering = false;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}