using BAL;
using DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace APRR_PAPOLAVARAM.Views.SesV3
{
    public partial class RROPdfEligibilityReport : System.Web.UI.Page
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
                    GetRROEligiblePdfRptData();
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
        public void GetRROEligiblePdfRptData()
        {
            //string Userid = string.Empty;
            //UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];

            //Userid = portalUser.UserID.ToString().Trim();
            DataTable dt = new DataTable();
            try
            {
                dt = obj.GetRROEligibePDFReport();

                if (dt.Rows.Count > 0)
                {
                    gvRROeligiblePdfRpt.DataSource = dt;
                    gvRROeligiblePdfRpt.DataBind();
                    gvRROeligiblePdfRpt.UseAccessibleHeader = true;
                    gvRROeligiblePdfRpt.HeaderRow.TableSection = TableRowSection.TableHeader;
                    //gvColonydetails.FooterRow.TableSection = TableRowSection.TableFooter;
                    ////lblcid.Text = dtcolony.Rows[0]["ColonyID"].ToString();
                }

            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
    }
}