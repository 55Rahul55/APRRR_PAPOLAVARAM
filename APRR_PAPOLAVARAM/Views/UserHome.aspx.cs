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

namespace APRR_PAPOLAVARAM.Views
{
    public partial class UserHome : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
               
              
                CRRDashBoard();
            }


        }

        public void CRRDashBoard()
        {
            UsersBAL objbal = new UsersBAL();
            DataTable dtDashboard = new DataTable();
            try
            {
                dtDashboard = objbal.GetDashBoardCRRData();
                if (dtDashboard.Rows.Count > 0)
                {
                    //lbltotalregistrations.Text=dtDashboard.Rows["0"][].ToString();
                    lbltotalregistrations.Text = dtDashboard.Rows[0]["Total_Registrations"].ToString();
                    lblResettlement.Text = dtDashboard.Rows[0]["Resettlement"].ToString();
                    lblApproved.Text = dtDashboard.Rows[0]["Approved"].ToString();
                    lblRejected.Text = dtDashboard.Rows[0]["Rejected"].ToString();
                }
            }
            catch (Exception ex)
            {

            }

        }
    }
}