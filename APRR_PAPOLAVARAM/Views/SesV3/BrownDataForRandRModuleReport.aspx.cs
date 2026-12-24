using BAL;
using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace APRR_PAPOLAVARAM.Views.SesV3
{
    public partial class BrownDataForRandRModuleReport : System.Web.UI.Page
    {
        sesDropdownBal obj = new sesDropdownBal();
       
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {            
                Page.MaintainScrollPositionOnPostBack = true;

                if (Session["LoginUserName"] == null)
                {
                    Response.Redirect("/APRR/Views/Login.aspx");
                }
                else
                {
                    if (!IsPostBack)
                    {
                        UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];

                        hdnHabitationName.Value = portalUser.UserID.ToString();                       
                    }

                  //  BindGrid();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        protected void browndatarandrgrid_PreRender(object sender, EventArgs e)
        {
            if (browndatarandrgrid.Rows.Count > 0)
            {
                browndatarandrgrid.UseAccessibleHeader = true;
                browndatarandrgrid.HeaderRow.TableSection = TableRowSection.TableHeader;

            }
        }

        //private void BindGrid()
        //{
        //    UsersBAL objbal = new UsersBAL();
        //    browndatarandrgrid.DataSource = objbal.browndataforrandrreport(did, mid, HabitationName);
        //    browndatarandrgrid.DataBind();
        //}

    }
}