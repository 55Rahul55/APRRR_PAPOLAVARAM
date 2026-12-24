using BAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace APRR_PAPOLAVARAM.Views.SesV3
{
    public partial class HabitationClusterWiseReport_V3 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Get_Habitation_Wise_Details();

            }

        }
        #region Data Binding Method
        public void Get_Habitation_Wise_Details()
        {
            try
            {
                UsersBAL objbal = new UsersBAL();
                DataTable dt = objbal.Get_Habitation_Cluster_Wise_Details();
                grdhabitationreport.DataSource = dt;
                grdhabitationreport.DataBind();
                DateTime currentdate = DateTime.Now;
                string formatdate = currentdate.ToString("dd.MM.yyyy hh:mm tt");
                datelbl.Text = formatdate;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region Gridbinding events
        protected void grdhabitationreport_PreRender(object sender, EventArgs e)
        {
            if (grdhabitationreport.Rows.Count > 0)
            {
                grdhabitationreport.UseAccessibleHeader = true;
                grdhabitationreport.HeaderRow.TableSection = TableRowSection.TableHeader;
                grdhabitationreport.FooterRow.TableSection = TableRowSection.TableFooter;

            }
        }


        decimal Total_Familycnt = 0;
        decimal Total_Familymemcnt = 0;
        decimal Total_Familycomplcnt = 0;
        decimal Total_Familymemcomplcnt = 0;
        protected void grdhabitationreport_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    Total_Familycnt += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "Total_HHSID"));
                    Total_Familymemcnt += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "Total_Family_Members"));
                    Total_Familycomplcnt += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "All_Family_Members_Completed_HHSID_Cnt"));

                    Total_Familymemcomplcnt += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "Ses_Survey_Completed_Members"));

                    // percentage caluclation and binding
                    string percentage = (Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "All_Family_Members_Completed_HHSID_Cnt")) / Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "Total_HHSID"))).ToString("0.00%");
                    Label lblPerCompleted = (Label)e.Row.FindControl("lblPercomp");
                    lblPerCompleted.Text = percentage.ToString(); //
                    double value = double.Parse(percentage.TrimEnd(new[] { '%' }));
                    if (value == 100.00) //percentage == "100.00%"
                    {
                        lblPerCompleted.BackColor = System.Drawing.Color.LightGreen;
                        e.Row.Cells[7].BackColor = System.Drawing.Color.LightGreen;
                    }
                    else if (value < 30.00)
                    {
                        lblPerCompleted.BackColor = System.Drawing.Color.Orange;
                        e.Row.Cells[7].BackColor = System.Drawing.Color.Orange;
                    }

                }
                if (e.Row.RowType == DataControlRowType.Footer)
                {
                    Label lblTotalfamilycnt = (Label)e.Row.FindControl("lblTotalFamilycnt");
                    lblTotalfamilycnt.Text = Total_Familycnt.ToString();
                    Label lblTotalfamilymemcnt = (Label)e.Row.FindControl("lblTotalfamilymemcnt");
                    lblTotalfamilymemcnt.Text = Total_Familymemcnt.ToString();
                    Label lblTotalfamilycnthhscomp = (Label)e.Row.FindControl("lblTotalfamilycnthhscomp");
                    lblTotalfamilycnthhscomp.Text = Total_Familycomplcnt.ToString();
                    Label lblTotalfamilymemcnthhscomp = (Label)e.Row.FindControl("lblTotalfamilymemcnthhscomp");
                    lblTotalfamilymemcnthhscomp.Text = Total_Familymemcomplcnt.ToString();
                }
            }
            catch (Exception Ex)
            {

                throw Ex;
            }
        }

        #endregion

    }
}