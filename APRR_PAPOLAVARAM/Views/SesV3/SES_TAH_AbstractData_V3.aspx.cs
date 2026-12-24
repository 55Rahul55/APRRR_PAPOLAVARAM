using APRR_PAPOLAVARAM.Utillities;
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
    public partial class SES_TAH_AbstractData_V3 : System.Web.UI.Page
    {
        UsersBAL objbal = new UsersBAL();
        protected void Page_Load(object sender, EventArgs e)
        {
            string UserId = string.Empty;
            UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
            if (portalUser != null)
            {
               
                UserId = portalUser.UserID.ToString();
                hdnusrid.Value = UserId;
                
            }
            if (!IsPostBack)
            {

                Get_TAH_ClusterWise_HHS_Details(hdnusrid.Value);

                DataTable dt = objbal.GetUserTokenValidationWarning(UserId);

                if (dt.Rows.Count > 0)
                {
                    if (Convert.ToInt32(dt.Rows[0]["ValidTill"].ToString()) < 8)
                    {

                        if (string.IsNullOrEmpty(dt.Rows[0]["LastLogin"].ToString()))
                        {

                            lblTokenID.Text = dt.Rows[0]["validTillDate"].ToString();
                            ScriptManager.RegisterStartupScript(this, GetType(), "myModal", "$('#exampleModal').modal('show');", true);


                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, GetType(), "myModal", "$('#exampleModal').modal('hide');", true);
                        }
                        if (!string.IsNullOrEmpty(dt.Rows[0]["LastLogin"].ToString()) && Convert.ToInt32(dt.Rows[0]["LastLogin"].ToString()) > 0)
                        {
                            lblTokenID.Text = dt.Rows[0]["validTillDate"].ToString();
                            ScriptManager.RegisterStartupScript(this, GetType(), "myModal", "$('#exampleModal').modal('show');", true);

                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, GetType(), "myModal", "$('#exampleModal').modal('hide');", true);
                        }

                    }

                }


            }
        }
        public void Get_TAH_ClusterWise_HHS_Details(string Userid)
        {
            try
            {
                UsersBAL objbal = new UsersBAL();
                DataTable dt = objbal.Get_Tah_ClusterWise_HHS_Details(Userid);
                Tahabsdatagrid.DataSource = dt;
                Tahabsdatagrid.DataBind();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        int totalhousehold = 0;
        int completed = 0;
        int pending = 0;
        int Submited = 0;
        int totalPDF = 0;
        int holdid = 0;
        protected void Tahabsdatagrid_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    totalhousehold += Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "Total_HouseHoldID"));
                    completed += Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "TahCompleted_HouseHoldID"));
                    pending += Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "Pending_HouseHoldID"));
                    Submited += Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "PSSubmited_HouseHoldID"));
                    totalPDF += Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "TahTotal_HouseHoldID"));
                    holdid += Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "TahHold_HouseHoldID"));

                }
                if (e.Row.RowType == DataControlRowType.Footer)
                {
                    Label lblhouseholdcnt = (Label)e.Row.FindControl("lbltotalhous");
                    lblhouseholdcnt.Text = totalhousehold.ToString();
                    Label lblPSSubcnt = (Label)e.Row.FindControl("lblPSSubcnt");
                    lblPSSubcnt.Text = Submited.ToString();
                    Label lblTotalCompletecnt = (Label)e.Row.FindControl("lblTotalcompletecnt");
                    lblTotalCompletecnt.Text = completed.ToString();
                    Label lblTotalPendingcnt = (Label)e.Row.FindControl("lblpendingcnt");
                    lblTotalPendingcnt.Text = pending.ToString();
                    Label lblTotalTAHcnt = (Label)e.Row.FindControl("lblTahTotalcnt");
                    lblTotalTAHcnt.Text = totalPDF.ToString();
                    Label lblholdcnt = (Label)e.Row.FindControl("lblholdcnt");
                    lblholdcnt.Text = holdid.ToString();

                }
            }
            catch (Exception Ex)
            {

                throw Ex;
            }
        }

        protected void Tahabsdatagrid_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName == "viewdet")
                {

                    GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
                    string HabitationId = (row.FindControl("lblhabitationID") as Label).Text;
                    string Habitationname = (row.FindControl("lblhabitationname") as Label).Text;
                    //Session["HouseID"] = tid;

                    Session["TAH_HabitationID"] = HabitationId;
                    Session["TAH_HabitaionName"] = Habitationname;

                    string Url = "~/Views/SesV3/Mro_List_V3.aspx";
                    Response.Redirect(Url, true);


                }
                if (e.CommandName == "viewfamily")
                {
                    GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
                    string habitationid = (row.FindControl("lblhabitationID") as Label).Text;
                    string Url = "~/Views/SesV3/TAH_RRO_Cluster_Detailed_Report.aspx?" + QStringEncDecrypt.Encrypt("HabitationID=" + habitationid); 
                    Response.Redirect(Url, true);
                }
            }
            catch (Exception ex)
            {

                ex.Message.ToString();
            }
        }

        protected void btnValidity_Click(object sender, EventArgs e)
        {
            UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
            DataTable dt1 = objbal.UpdateUserTokenValidationWarning(portalUser.UserID.ToString());

            if (dt1.Rows[0]["ID"].ToString() == "1")
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "myModal", "$('#exampleModal').modal('hide');", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, typeof(Page), "script", "Message('Error','Failed to Update!','error')", true);

            }
        }
    }
}
