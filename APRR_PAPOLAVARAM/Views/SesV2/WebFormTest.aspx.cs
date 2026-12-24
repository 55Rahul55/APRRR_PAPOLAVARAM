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

namespace APRR_PAPOLAVARAM.Views.SesV2
{
    public partial class WebFormTest : System.Web.UI.Page
    {
        sesDropdownBal obj = new sesDropdownBal();
        protected void Page_Load(object sender, EventArgs e)
        {
            UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
            string userID = string.Empty;
            if (portalUser != null)
            {
                userID = portalUser.UserID.ToString();
            }
            if (!IsPostBack)
            {
                Bind_ColonyDetails(userID);
            }

        }
        public void Bind_ColonyDetails(string Userid)
        {
            DataTable dtcolony = new DataTable();
            try
            {
                dtcolony = obj.Get_ColonyDetails(Userid);
                DataTable dts = new DataTable();
                dts.Columns.AddRange(new DataColumn[2] { new DataColumn("ColID"), new DataColumn("ColName") });
                if (dtcolony.Rows.Count > 0)
                {

                    for (int i = 0; i < dtcolony.Rows.Count; i++)
                    {
                        dts.Rows.Add(dtcolony.Rows[i]["ColonyID"].ToString(), dtcolony.Rows[i]["ColonyName"].ToString());   // DB Values
                  }
                //    ddlcolonyId.DataSource = dts;
                //    ddlcolonyId.DataTextField = "ColName";  // ColonyID ColonyName
                //    ddlcolonyId.DataValueField = "ColID";
                //    ddlcolonyId.DataBind();

                }
                //ddlcolonyId.Items.Insert(0, new ListItem("--Select--", ""));
            }
            catch (Exception ex)
            {
                throw ex;

            }
        }
    }
}