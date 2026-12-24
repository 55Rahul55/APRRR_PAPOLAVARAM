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
namespace APRR_PAPOLAVARAM.Views.SeS
{
    public partial class Addrow : System.Web.UI.Page
    {
        sesDropdownBal obj = new sesDropdownBal();
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                Page.MaintainScrollPositionOnPostBack = true;
                if (Session["LoginUserName"] == null)
                {
                    Response.Redirect("/APRR_PAPOLAVARAM/Views/Login.aspx");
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

                        }
                     
                       Get_ColonyDetails(userId);
                       
                    }
                }
            }
            catch (Exception)
            {

                throw;
            }
        }


        public void Get_ColonyDetails(string Userid)
        {
            
            DataTable dtcolony = new DataTable();
            try
            {
                dtcolony = obj.Get_ColonyDetails(Userid);

                if (dtcolony.Rows.Count > 0)
                {

                    gvColonydetails.DataSource = dtcolony;
                    gvColonydetails.DataBind();
                    
                }

            }
            catch (Exception ex)
            {
                throw ex;

            }
        }

        protected void gvColonydetails_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Addrow")
            {
                GridViewRow row = (GridViewRow)(((Button)e.CommandSource).NamingContainer);
                string rid = e.CommandArgument.ToString();
            }

        }

        protected void btnadd_Click(object sender, EventArgs e)
        {
            addmethod();
          
        }
        private void addmethod()
        {
            DataTable dt = new DataTable();
            DataRow dr = null;
            dt.Columns.Add(new DataColumn("rownumber", typeof(string)));
            dt.Columns.Add(new DataColumn("District", typeof(string)));
            dt.Columns.Add(new DataColumn("Mandal", typeof(string)));
            dr = dt.NewRow();
            dr["rownumber"] = 1;
            dr["District"] = string.Empty;
            dr["Mandal"] = string.Empty;
            //DataRow newrow = dt.NewRow();
            //dt.Rows.Add(newrow);
            gvColonydetails.DataSource = dt;
            gvColonydetails.DataBind();
        }
    }
}