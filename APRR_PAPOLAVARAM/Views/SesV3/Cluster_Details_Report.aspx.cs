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
    public partial class Cluster_Details_Report : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        
            if (!IsPostBack)
            {
                 //This session values are coming from SES_PYS_AbstractData_V3.aspx
                    if (Request.QueryString["?enc"] != "")
                    {
                        string encryptedqstring = Request.QueryString["?enc"].Replace(" ", "+");
                        string path = QStringEncDecrypt.Decrypt(encryptedqstring);
                        if (path.Contains("clusterid") && path.Contains("habitation_id"))
                        {

                            string[] QueryStringparameters = path.Split(new char[] { '&' });
                            if (QueryStringparameters != null)
                            {
                                Session["clusterid"] = QueryStringparameters[0].Split('=')[1].ToString().Trim();
                            Session["habitation_id"] = QueryStringparameters[1].Split('=')[1].ToString().Trim();
                            hdnclusterid.Value = Session["clusterid"].ToString();
                            hdnhabitationid.Value = Session["habitation_id"].ToString();
                            }

                    }  //This session values are coming from SES_TAH_AbstractData_V3.aspx and SES_RRO_AbstractData_V3.aspx
                    if (path.Contains("HabitationID"))
                        {
                            string[] QueryStringparameters = path.Split(new char[] { '&' });
                            if (QueryStringparameters != null)
                            {
                                Session["HabitationID"] = QueryStringparameters[0].Split('=')[1].ToString().Trim();                              
                                hdnhabitationid.Value = Session["HabitationID"].ToString();
                            }
                        }
                    }
                   
              
                BindClustersNames(hdnhabitationid.Value);

           }
        }
        //Bind clusterid's dropdown(clusterddl), if the values coming from query string it show that query string values in dropdown or data will bind from db
        public void BindClustersNames(string hhsid)
        {
            try
            {
                sesDropdownBal obj = new sesDropdownBal();
               //if clusterid which is coming from query string is null or empty, dropdown values bind from db 
                if (string.IsNullOrEmpty(hdnclusterid.Value))
                {
                    DataTable dtclusters = obj.Get_ClusterNames(hhsid);
                    clusterddl.Visible = true;
                    if (dtclusters.Rows.Count > 0)
                    {
                        clusterddl.DataSource = dtclusters;
                        clusterddl.DataTextField = "CLUSTER_ID";
                        clusterddl.DataValueField = "CLUSTER_ID";
                        clusterddl.DataBind();
                    }
                    clusterddl.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "00"));
                   
                }
                //or else it shows clusterid coming from query string
                else
                {
                    clusterddl.Visible = true;
                    clusterddl.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "00"));
                    clusterddl.Items.Insert(1, new System.Web.UI.WebControls.ListItem(hdnclusterid.Value, hdnclusterid.Value));
                    //clusterddl.SelectedValue = "00";
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        //Bind first grid (clustdetailsreportgrid) 
        public void Get_ClusterDetails_Report(string ClusterId)
        {
            try
            {
                UsersBAL objbal = new UsersBAL();
                DataTable dt = objbal.Get_ClusterDetails_Report(ClusterId);
                clustdetailsreportgrid.DataSource = dt;
                clustdetailsreportgrid.DataBind();

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        //Bind nested grid(grdpdfdetails) by sending hhsid as parameter
        protected void clustdetailsreportgrid_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                UsersBAL objbal = new UsersBAL();              
                GridView pdfgrid = (GridView)e.Row.FindControl("grdpdfdetails");
                Label hhsid = (Label)e.Row.FindControl("lblhhsid");
                DataTable dtpdfdetails = objbal.Get_PDFDetails_Report(hhsid.Text);
                pdfgrid.DataSource= dtpdfdetails;
                pdfgrid.DataBind();
            }
        }
        //Grid shows on selected index change of clusterddl 
        protected void clusterddl_SelectedIndexChanged(object sender, EventArgs e)
        {
            Get_ClusterDetails_Report(clusterddl.SelectedValue);
        }
    }
}