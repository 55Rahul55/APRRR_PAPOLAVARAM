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

namespace APRR_PAPOLAVARAM.Views.SeS
{
    public partial class Ses_Familytagging : System.Web.UI.Page
    {
        string HHSId = "";
        sesDropdownBal obj = new sesDropdownBal();
        protected void Page_Load(object sender, EventArgs e)
        {

            if (!IsPostBack)
            {
                if (Request.QueryString["?enc"] != "")
                {
                    string encryptedqstring = Request.QueryString["?enc"].Replace(" ", "+");
                    string path = QStringEncDecrypt.Decrypt(encryptedqstring);


                    if (path.Contains("HHSID"))
                    {
                        //string ID = "";
                        // string pid = "";

                        string[] QueryStringparameters = path.Split(new char[] { '&' });
                        if (QueryStringparameters != null)
                        {
                            HHSId = QueryStringparameters[0].Split('=')[1].ToString().Trim();
                        }
                        divgrid.Visible = true;
                        BindFamilyDetails(HHSId);

                    }

                }

            }


        }
        protected void grddisplay_PreRender(object sender, EventArgs e)
        {
            if (grddisplay.Rows.Count > 0)
            {
                grddisplay.UseAccessibleHeader = true;
                grddisplay.HeaderRow.TableSection = TableRowSection.TableHeader;
                grddisplay.FooterRow.TableSection = TableRowSection.TableFooter;
            }
        }
        protected void grddisplay_RowCommand(object sender, GridViewCommandEventArgs e)
        {

            try
            {

                if (e.CommandName == "rid")
                {
                    GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
                    string rowid = e.CommandArgument.ToString();

                    Response.Redirect("~/Views/SeS/SesHHDetailsView.aspx?" + QStringEncDecrypt.Encrypt("ROWID=" + rowid));
                }
            }
            catch (Exception ex)
            {

                ex.Message.ToString();
            }

        }
        protected void btnback_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Views/ViewSESSurveyData.aspx");
        }

        public void BindFamilyDetails(string Houseid)
        {
            try
            {

                DataTable dtfamily = new DataTable();
                UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];

                dtfamily = obj.Get_HHSWiseData(Houseid,portalUser.Habitation_ID);
                if (dtfamily.Rows.Count > 0)
                {
                    grddisplay.DataSource = dtfamily;
                    grddisplay.DataBind();


                    lblhhsid.Text = dtfamily.Rows[0]["HOSEHOLD_ID"].ToString();
                    lblFamilyheadname.Text = dtfamily.Rows[0]["Name"].ToString();

                }


            }
            catch (Exception)
            {

                throw;
            }
        }
    }
}