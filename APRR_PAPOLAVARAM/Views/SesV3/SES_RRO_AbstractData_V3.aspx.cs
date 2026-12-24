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
    public partial class SES_RRO_AbstrsctData_V3 : System.Web.UI.Page
    {
        UsersBAL objbal = new UsersBAL();

        protected void Page_Load(object sender, EventArgs e)
        {
            string UserId = string.Empty;
            UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
            if (portalUser != null)
            {
              
                string MandalId= string.Empty;
                string DistrictId= string.Empty;
                UserId = portalUser.UserID.ToString();
                hdnusrid.Value = UserId;
                MandalId = portalUser.Mandal_ID.ToString();
                hdnmandalid.Value = MandalId;
                DistrictId = portalUser.District_ID.ToString();
                hdndisid.Value = DistrictId;


            }
            if (!IsPostBack)
            {

               
                Get_RRO_ClusterWise_HHS_Details(hdndisid.Value, hdnmandalid.Value);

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


        public void Get_RRO_ClusterWise_HHS_Details(string districtid,string Mandalid)
        {
            try
            {
                UsersBAL objbal = new UsersBAL();
                DataTable dt = objbal.Get_RRO_ClusterWise_HHS_Details(districtid, Mandalid);
                RROdatagrid.DataSource = dt;
                RROdatagrid.DataBind();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
       int totalhousehold = 0;
        int completed = 0;
        int pendingAtRRO = 0;
        int Submited = 0;
        int totalPDF = 0;
        int Inelligible = 0;
        int approvedByRRO = 0;
        protected void RROdatagrid_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    totalhousehold += Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "PDFsGeneratedByPS"));
                    completed += Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "PDFsApprovedByTahsildar"));
                  
                 approvedByRRO += Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "PDFsApprovedByRRO"));
                    pendingAtRRO += Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "PDFsPendingByRRO"));
                    //totalPDF += Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "RROTotal_HouseHoldID"));
                    Inelligible += Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "PDFsIneligibleByRRO"));

                }
                if (e.Row.RowType == DataControlRowType.Footer)
                {
                    Label lblhouseholdcnt = (Label)e.Row.FindControl("lbltotalhouscnt");
                    lblhouseholdcnt.Text = totalhousehold.ToString();
                    Label lblPSSubcnt = (Label)e.Row.FindControl("lblPSSubcnt");
                    lblPSSubcnt.Text = completed.ToString();
                 
                    //Label lblTotalPendingcnt = (Label)e.Row.FindControl("lblpendingcnt");
                    //lblTotalPendingcnt.Text = pending.ToString();
                    Label lblRROTotalcnt = (Label)e.Row.FindControl("lblRROTotalcnt");
                    lblRROTotalcnt.Text = approvedByRRO.ToString();
                    Label lblTotalCompletecnt = (Label)e.Row.FindControl("lblTotalcompletecnt");
                    lblTotalCompletecnt.Text = pendingAtRRO.ToString();
                    Label lblineligiblecnt = (Label)e.Row.FindControl("lblineligiblecnt");
                    lblineligiblecnt.Text = Inelligible.ToString();
                }
            }
            catch (Exception Ex)
            {

                throw Ex;
            }
        }

        protected void RROdatagrid_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName == "viewdet")
                {

                    GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
                    string HabitationId = (row.FindControl("hdnhabitionid") as HiddenField).Value;
                    string Habitationname = (row.FindControl("lblhabitationname") as Label).Text;
                    //Session["HouseID"] = tid;

                    Session["TAH_HabitationID"] = HabitationId;
                    Session["TAH_HabitaionName"] = Habitationname;

                    string Url = "~/Views/SesV3/RRO_List_V3.aspx?" + QStringEncDecrypt.Encrypt("HHSID=" + HabitationId + "&HHSNAME=" + Habitationname);
                    Response.Redirect(Url, true);
                   


                }
                if (e.CommandName == "viewfamilycmd")
                {
                    GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
                    string habitationid = (row.FindControl("hdnhabitionid") as HiddenField).Value;
                    // string Url = "~/Views/SesV3/TAH_RRO_Cluster_Detailed_Report.aspx?" + QStringEncDecrypt.Encrypt("HabitationID=" + habitationid);
                    string Url = "~/Views/SesV3/TAH_RRO_Cluster_Detailed_Report.aspx";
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