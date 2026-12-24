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
    public partial class TAH_RRO_Cluster_Detailed_Report : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
            if (portalUser != null)
            {
                string UserId = string.Empty;
                UserId = portalUser.UserID.ToString();
                hdnuserid.Value = UserId;

            }
            if (!IsPostBack)
            {
                //if (Request.QueryString["?enc"] != "")
                //{
                //    string encryptedqstring = Request.QueryString["?enc"].Replace(" ", "+");
                //    string path = QStringEncDecrypt.Decrypt(encryptedqstring);

                //    if (path.Contains("HabitationID"))
                //    {
                //        string[] QueryStringparameters = path.Split(new char[] { '&' });
                //        if (QueryStringparameters != null)
                //        {
                //            Session["HabitationID"] = QueryStringparameters[0].Split('=')[1].ToString().Trim();
                //            hdnhabitationid.Value = Session["HabitationID"].ToString();
                //        }
                //    }
                //}

                BindHabitations();

            }
        }

        //Bind Habitation dropdown based on users(tah and rro)
        public void BindHabitations()
        {
            try
            {

                UsersBAL objbal = new UsersBAL();
                DataTable dthabitations = new DataTable();
                UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];

                if (portalUser.UserID.ToLower().Contains("tah"))
                {
                    dthabitations = objbal.Get_Tah_ClusterWise_HHS_Details(portalUser.UserID);

                    if (dthabitations.Rows.Count > 0)
                    {
                        ddlhabitationid.DataSource = dthabitations;
                        ddlhabitationid.DataTextField = "HABITATION_NAME";
                        ddlhabitationid.DataValueField = "HabitationID";
                        ddlhabitationid.DataBind();
                    }
                    ddlhabitationid.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "00"));
                }
                else if (portalUser.UserID.ToLower().Contains("rro"))
                {
                    dthabitations = objbal.Get_RRO_ClusterWise_HHS_Details(portalUser.District_ID, portalUser.Mandal_ID);

                    if (dthabitations.Rows.Count > 0)
                    {
                        ddlhabitationid.DataSource = dthabitations;
                        ddlhabitationid.DataTextField = "HABITATION_NAME";
                        ddlhabitationid.DataValueField = "HABITATION_ID";
                        ddlhabitationid.DataBind();
                    }
                    ddlhabitationid.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "00"));
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        //bind clusterid's(clusterddl) dropdown based on selectedindex change of first habitationiddropdown (ddlhabitationid)
        protected void ddlhabitationid_SelectedIndexChanged(object sender, EventArgs e)
        {
           sesDropdownBal obj = new sesDropdownBal();

            DataTable dtclusters = obj.Get_ClusterNames(ddlhabitationid.SelectedValue.ToString());
            if (dtclusters.Rows.Count > 0)
            {
                clusterddl.DataSource = dtclusters;
                clusterddl.DataTextField = "CLUSTER_ID";
                clusterddl.DataValueField = "CLUSTER_ID";
                clusterddl.DataBind();
            }
            clusterddl.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "00"));
        }

        //db code to Bind first grid(Tahclustdetailsreportgrid)
        public void Get_ClusterDetails_Report(string ClusterId)
        {
            try
            {
                UsersBAL objbal = new UsersBAL();
                DataTable dt = objbal.Get_ClusterDetails_Report(ClusterId);
                Tahclustdetailsreportgrid.DataSource = dt;
                Tahclustdetailsreportgrid.DataBind();

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        // show first grid(Tahclustdetailsreportgrid) on selectedindex change of second dropdown clusterddl
        protected void clusterddl_SelectedIndexChanged(object sender, EventArgs e)
        {
            Get_ClusterDetails_Report(clusterddl.SelectedValue);
        }

        //Nested Grid(grdpdfdetails) Binding by passing hhsid as a parameter
        protected void Tahclustdetailsreportgrid_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                UsersBAL objbal = new UsersBAL();
                GridView pdfgrid = (GridView)e.Row.FindControl("grdpdfdetails");
                Label hhsid = (Label)e.Row.FindControl("lblhhsid");
                DataTable dtpdfdetails = objbal.Get_PDFDetails_Report(hhsid.Text);
                pdfgrid.DataSource = dtpdfdetails;
                pdfgrid.DataBind();
            }
        }
    }
}
