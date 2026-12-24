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

namespace APRR_PAPOLAVARAM.Views.SesV3
{
    public partial class Costestimatesforaminities_V3 : System.Web.UI.Page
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

        #region Data Binding Methods
        //Aminities Data
        public void Get_C()
        {
            DataTable dteminities = obj.Get_ColonyAmenities(ddlcolonyId.SelectedItem.Value);
            Session["EminitiesData"] = dteminities;
            if (dteminities.Rows.Count > 0)
            {

                gridtable.DataSource = dteminities;
                gridtable.DataBind();
                divviewordownoad.Visible = true;
                divgrid.Visible = true;

            }
            else
            {
                divviewordownoad.Visible = false;
                divgrid.Visible = false;
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error!','No Data Found','error');", true);
                //gridtable.DataSource = null;
                //gridtable.DataBind();
            }

        }

        //Drop Down Filling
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
                        dts.Rows.Add(dtcolony.Rows[i]["ColonyID"].ToString(), dtcolony.Rows[i]["ColonyName"].ToString());//DB Values ColonyID ColonyName 
                    }
                    ddlcolonyId.DataSource = dts;
                    ddlcolonyId.DataTextField = "ColName";
                    ddlcolonyId.DataValueField = "ColID";
                    ddlcolonyId.DataBind();

                }
                ddlcolonyId.Items.Insert(0, new ListItem("--Select--", ""));
            }
            catch (Exception ex)
            {
                throw ex;

            }
        }

        #endregion

        #region GridView Events
        decimal Totalarea = 0; decimal Totalcost = 0;
        //Count Purpose
        protected void gridtable_RowDataBound(object sender, GridViewRowEventArgs e)
        {
           
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    Totalarea += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "Area"));
                    Totalcost += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "Cost"));
                }
                if (e.Row.RowType == DataControlRowType.Footer)
                {
                    Label lblcount = (Label)e.Row.FindControl("totalarea");
                    lblcount.Text = Totalarea.ToString();
                    Label lblcost = (Label)e.Row.FindControl("totalcost");
                    lblcost.Text = Totalcost.ToString();
                }
            }
            catch (Exception Ex)
            {

                throw Ex;
            }

        }

        protected void gridtable_PreRender(object sender, EventArgs e)
        {
            if (gridtable.Rows.Count > 0)
            {
                gridtable.UseAccessibleHeader = true;
                gridtable.HeaderRow.TableSection = TableRowSection.TableHeader;
                gridtable.FooterRow.TableSection = TableRowSection.TableFooter;

            }
        }
        #endregion

        #region Postback Events
        protected void ddlcolonyId_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
                DataTable dtData = new DataTable();
                dtData = obj.Get_ColonyDetails(portalUser.UserID.Trim());
                string colonyID = ddlcolonyId.SelectedItem.Value;

                for (int i = 0; i < dtData.Rows.Count; i++)
                {
                    if (colonyID == dtData.Rows[i]["ColonyID"].ToString())
                    {
                        lblColonyName.Text = dtData.Rows[i]["ColonyName"].ToString();
                       // lblNoBenf.Text = dtData.Rows[i]["EstimatedBenCount"].ToString();
                        lblDistName.Text = dtData.Rows[i]["DistName"].ToString();
                        lblMandName.Text = dtData.Rows[i]["MandalName"].ToString();
                        lblVillName.Text = dtData.Rows[i]["VillageName"].ToString();
                        lblLatitudeName.Text = dtData.Rows[i]["Latitude"].ToString();
                        lblLongitudeName.Text = dtData.Rows[i]["Longitude"].ToString();
                        lblNoPlots.Text = dtData.Rows[i]["NoofPlotsintheColony"].ToString();
                        lblagencyName.Text = dtData.Rows[i]["ExecutingAgency"].ToString();
                        lblColExtent.Text = dtData.Rows[i]["ColonyExtent"].ToString();
                        DataTable dtPrint = new DataTable();
                        //, new DataColumn("EstimatedBenCount")
                        dtPrint.Columns.AddRange(new DataColumn[9] { new DataColumn("ColonyName"),
                            new DataColumn("DistName"), new DataColumn("MandalName"), new DataColumn("VillageName"),
                            new DataColumn("Latitude"), new DataColumn("Longitude"), new DataColumn("NoofPlotsintheColony"),
                            new DataColumn("ExecutingAgency"), new DataColumn("ColonyExtent") });

                        dtPrint.Rows.Add(lblColonyName.Text, lblDistName.Text, lblMandName.Text, lblVillName.Text, lblLatitudeName.Text, lblLongitudeName.Text,
                            lblNoPlots.Text, lblagencyName.Text, lblColExtent.Text);
                        Session["PrintData"] = dtPrint;
                        break;

                    }
                }
                Get_C();
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        protected void btnprint_Click(object sender, EventArgs e)
        {
            
            string Url = "PrintWebform_V3.aspx?" + Session["EminitiesData"].ToString() + Session["PrintData"].ToString();
            Response.Redirect(Url, true);
        }
        #endregion
    }


  
}