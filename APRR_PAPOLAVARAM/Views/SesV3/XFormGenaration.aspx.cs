using System;
using System.Linq;
using System.Web.UI.WebControls;
using BAL;
using DAL;
using System.Data;
using Microsoft.Reporting.WebForms;
using System.Web.UI;
using System.IO;
using System.Configuration;
using System.Web;
using APRR_PAPOLAVARAM.Utillities;

namespace APRR_PAPOLAVARAM.Views.SesV3
{
    public partial class XFormGenaration : System.Web.UI.Page
    {
        string aadhar = string.Empty;
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {

                if (!IsPostBack)
                {

                    string encryptedqstring = Request.QueryString["?enc"].Replace(" ", "+");
                    UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
                    string decryptedqstring = QStringEncDecrypt.Decrypt(encryptedqstring);
                    string[] QueryStringparameters = decryptedqstring.Split(new char[] { '&' });
                    if (QueryStringparameters != null)
                    {

                        aadhar = QueryStringparameters[0].Split('=')[1];

                        getdata(aadhar);
                    }

                }
            }

            catch (Exception)
            {

                throw;
            }

        }
        public void getdata(string aadhar)
        {
            try
            {

                divdt.Visible = true;
                string strReportName = ""; strReportName = "XForm";
                ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Remote;
                ReportViewer1.ServerReport.ReportServerUrl = new Uri(ConfigurationManager.AppSettings["SSRSSERVER"]);
                ReportViewer1.ServerReport.ReportPath = ConfigurationManager.AppSettings["SSRSFOLDER"] + strReportName;
                ReportParameter[] parms = new ReportParameter[1];
                parms[0] = new ReportParameter("Aadhaar", aadhar);
                this.ReportViewer1.ServerReport.SetParameters(parms);
                this.ReportViewer1.ServerReport.Refresh();
                ReportViewer1.AsyncRendering = false;
                // h1report.InnerText = "Test Report";// + " Report";


            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}