using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BAL;
using DAL;

namespace APRR_PAPOLAVARAM.Views.SesV2
{
    public partial class TimerDetails : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                divtimer.Visible = false;
            }
        }

        protected void timer_Tick(object sender, EventArgs e)
        {
            string time = lblTimer.Text;
            TimeSpan result = TimeSpan.FromSeconds(TimeSpan.Parse(time).TotalSeconds - 1);
            string formatstring = result.ToString(@"hh\:mm\:ss");

            lblTimer.Text = formatstring;
        }

        protected void btnTimer_Click(object sender, EventArgs e)
        {
            divtimer.Visible = true;
            

            sesDropdownBal sesDropdownBal = new sesDropdownBal();
            UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
                        
            int timeLeft = sesDropdownBal.Get_HHS_TimeSpend_Details(txtHHSID.Text, "HHSID");

            TimeSpan result = TimeSpan.FromSeconds(timeLeft * 60);
            string formatstring = result.ToString(@"hh\:mm\:ss");

            lblTimer.Text = formatstring;

        }

    }
}