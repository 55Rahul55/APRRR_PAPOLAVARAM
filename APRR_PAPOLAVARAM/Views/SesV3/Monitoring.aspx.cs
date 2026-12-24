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

    public partial class Monitoring : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
            if (portalUser != null)
            {
                string HabitationId = string.Empty;
                HabitationId = portalUser.Habitation_ID.ToString();
                hdnhabitationid.Value = HabitationId;
            }
            if (!IsPostBack)
            {
                Get_Monitoringdata(hdnhabitationid.Value);
            }
        }

        public void Get_Monitoringdata(string HabitationId)
        {
            try
            {
                UsersBAL objbal = new UsersBAL();
                DataSet ds = objbal.Get_Monitoringdata(HabitationId);
                Monitoringgrid1.DataSource = ds.Tables[0];
                Monitoringgrid1.DataBind();
                Monitoringgrid1.Visible = true;
                Monitoringgrid1.UseAccessibleHeader = true;
                Monitoringgrid1.HeaderRow.TableSection = TableRowSection.TableHeader;
                Monitoringgrid2.DataSource = ds.Tables[1];
                Monitoringgrid2.DataBind();
                Monitoringgrid2.Visible = true;
                Monitoringgrid2.UseAccessibleHeader = true;
                Monitoringgrid2.HeaderRow.TableSection = TableRowSection.TableHeader;
                Monitoringgrid3.DataSource = ds.Tables[2];
                Monitoringgrid3.DataBind();
                Monitoringgrid3.Visible = true;
                Monitoringgrid3.UseAccessibleHeader = true;
                Monitoringgrid3.HeaderRow.TableSection = TableRowSection.TableHeader;
                Monitoringgrid4.DataSource = ds.Tables[3];
                Monitoringgrid4.DataBind();
                Monitoringgrid4.Visible = true;
                Monitoringgrid4.UseAccessibleHeader = true;
                Monitoringgrid4.HeaderRow.TableSection = TableRowSection.TableHeader;
                Monitoringgrid5.DataSource = ds.Tables[4];
                Monitoringgrid5.DataBind();
                Monitoringgrid5.Visible = true;
                Monitoringgrid5.UseAccessibleHeader = true;
                Monitoringgrid5.HeaderRow.TableSection = TableRowSection.TableHeader;
                Monitoringgrid6.DataSource = ds.Tables[5];
                Monitoringgrid6.DataBind();
                Monitoringgrid6.Visible = true;
                Monitoringgrid6.UseAccessibleHeader = true;
                Monitoringgrid6.HeaderRow.TableSection = TableRowSection.TableHeader;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void Monitoringgrid1_PreRender(object sender, EventArgs e)
        {
            if (Monitoringgrid1.Rows.Count > 0)
            {
                Monitoringgrid1.UseAccessibleHeader = true;
                Monitoringgrid1.HeaderRow.TableSection = TableRowSection.TableHeader;


            }
        }

        protected void Monitoringgrid2_PreRender(object sender, EventArgs e)
        {
            if (Monitoringgrid2.Rows.Count > 0)
            {
                Monitoringgrid2.UseAccessibleHeader = true;
                Monitoringgrid2.HeaderRow.TableSection = TableRowSection.TableHeader;


            }
        }

        protected void Monitoringgrid4_PreRender(object sender, EventArgs e)
        {
            if (Monitoringgrid4.Rows.Count > 0)
            {
                Monitoringgrid4.UseAccessibleHeader = true;
                Monitoringgrid4.HeaderRow.TableSection = TableRowSection.TableHeader;


            }
        }
        protected void Monitoringgrid3_PreRender(object sender, EventArgs e)
        {
            if (Monitoringgrid3.Rows.Count > 0)
            {
                Monitoringgrid3.UseAccessibleHeader = true;
                Monitoringgrid3.HeaderRow.TableSection = TableRowSection.TableHeader;


            }
        }
        protected void Monitoringgrid5_PreRender(object sender, EventArgs e)
        {
            if (Monitoringgrid5.Rows.Count > 0)
            {
                Monitoringgrid5.UseAccessibleHeader = true;
                Monitoringgrid5.HeaderRow.TableSection = TableRowSection.TableHeader;


            }
        }
        

             protected void Monitoringgrid6_PreRender(object sender, EventArgs e)
        {
            if (Monitoringgrid6.Rows.Count > 0)
            {
                Monitoringgrid6.UseAccessibleHeader = true;
                Monitoringgrid6.HeaderRow.TableSection = TableRowSection.TableHeader;


            }
        }
    }
}