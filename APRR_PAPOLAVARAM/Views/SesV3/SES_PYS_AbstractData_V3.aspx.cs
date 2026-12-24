using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using APRR_PAPOLAVARAM.Utillities;
using BAL;
using DAL;

namespace APRR_PAPOLAVARAM.Views.SesV3
{
    public partial class SES_PYS_AbstractData : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
            if (portalUser != null)
            {
                string UserId = string.Empty; 
                UserId = portalUser.UserID.ToString();               
                hdnusrid.Value = UserId;
              
            }
            if (!IsPostBack)
            {
                                
                Get_PYS_ClusterWise_HHS_Details(hdnusrid.Value);
            }
        }
        public void Get_PYS_ClusterWise_HHS_Details(string userid)
        {
            try
            {
                UsersBAL objbal = new UsersBAL();
                DataTable dt = objbal.Get_PYS_ClusterWise_HHS_Details(userid);
                pysabsdatagrid.DataSource = dt;
                pysabsdatagrid.DataBind();              
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

       
        protected void pysabsdatagrid_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName == "viewdet")
                {

                    GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
                    string Clusterid = (row.FindControl("lblclusterID") as Label).Text;
                    string Secretariatid = (row.FindControl("lblSecID") as Label).Text;
                    string Habitationname = (row.FindControl("lblhabitationname") as Label).Text;
                    //Session["HouseID"] = tid;
                    string Url = "~/Views/ViewSESSurveyData.aspx?" + QStringEncDecrypt.Encrypt( "secretariatid="+ Secretariatid + "&clusterid=" + Clusterid+"&habitation_name="+ Habitationname);
                    Response.Redirect(Url, true);


                }
                if (e.CommandName == "viewfamilycmd")
                {

                    GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
                    string Clusterid = (row.FindControl("lblclusterID") as Label).Text;
                    
                    string HabitationId = (row.FindControl("lblhabitationID") as Label).Text;
                    //Session["HouseID"] = tid;
                    string Url = "~/Views/SesV3/Cluster_Details_Report.aspx?" + QStringEncDecrypt.Encrypt("clusterid=" + Clusterid + "&habitation_id=" + HabitationId);
                    Response.Redirect(Url, true);


                }

            }
            catch (Exception ex)
            {

                ex.Message.ToString();
            }
        }
        int totalhousehold = 0;
        int completed = 0;
        int pending = 0;
        protected void pysabsdatagrid_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    totalhousehold += Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "Total_HouseHoldID"));
                    completed += Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "Completed_HouseHoldID"));
                    pending += Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "Pending_HouseHoldID"));

                 

                }
                if (e.Row.RowType == DataControlRowType.Footer)
                {
                    Label lblhouseholdcnt = (Label)e.Row.FindControl("lblTotalHouseCnt");
                    lblhouseholdcnt.Text = totalhousehold.ToString();

                    Label lblTotalCompletecnt = (Label)e.Row.FindControl("lblTotalcompletecnt");
                    lblTotalCompletecnt.Text = completed.ToString();
                    Label lblTotalPendingcnt = (Label)e.Row.FindControl("lblpendingcnt");
                    lblTotalPendingcnt.Text = pending.ToString();
                    
                }
            }
            catch (Exception Ex)
            {

                throw Ex;
            }
        }
    }
    
}