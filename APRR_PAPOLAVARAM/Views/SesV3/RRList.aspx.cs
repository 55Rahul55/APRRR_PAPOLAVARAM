using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;


namespace APRR_PAPOLAVARAM.Views.SesV3
{
    public partial class RRList : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            getdata();
        }
        public void getdata()
        {
            try
            {


                divdt.Visible = true;
                string strReportName = ""; strReportName = "RRVillagesLists";
                ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Remote;
                ReportViewer1.ServerReport.ReportServerUrl = new Uri(ConfigurationManager.AppSettings["SSRSSERVER"]);
                ReportViewer1.ServerReport.ReportPath = ConfigurationManager.AppSettings["SSRSFOLDER"] + strReportName;
                this.ReportViewer1.ServerReport.Refresh();
                ReportViewer1.AsyncRendering = false;
                //h1report.InnerText = "Test Report";// + " Report";


            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}