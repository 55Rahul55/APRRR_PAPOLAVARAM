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

namespace APRR_PAPOLAVARAM.Views.SeS
{
    public partial class TempDataTable : System.Web.UI.Page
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

            btnprint.Visible = false;
            dheading.Visible = false;
            dname.Visible = false;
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
                        //DB Values ColonyID , ColonyName 
                        dts.Rows.Add(dtcolony.Rows[i]["ColonyID"].ToString(), dtcolony.Rows[i]["ColonyName"].ToString());
                      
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
                        string ColonyName = dtData.Rows[i]["ColonyName"].ToString();
                        string NoBenf = dtData.Rows[i]["EstimatedBenCount"].ToString();
                        string DistName= dtData.Rows[i]["DistName"].ToString();
                        string MandName = dtData.Rows[i]["MandalName"].ToString();
                        string VillName = dtData.Rows[i]["VillageName"].ToString();
                        string LatitudeName = dtData.Rows[i]["Latitude"].ToString();
                        string LongitudeName = dtData.Rows[i]["Longitude"].ToString();
                        string NoPlots = dtData.Rows[i]["NoofPlotsintheColony"].ToString();
                        string agencyName = dtData.Rows[i]["ExecutingAgency"].ToString();
                        string ColExtent = dtData.Rows[i]["ColonyExtent"].ToString();
                        DataTable dtPrint = new DataTable();
                        dtPrint.Columns.AddRange(new DataColumn[10] { new DataColumn("ColonyName"), new DataColumn("EstimatedBenCount"),
                            new DataColumn("DistName"), new DataColumn("MandalName"), new DataColumn("VillageName"),
                            new DataColumn("Latitude"), new DataColumn("Longitude"), new DataColumn("NoofPlotsintheColony"),
                            new DataColumn("ExecutingAgency"), new DataColumn("ColonyExtent") });

                        dtPrint.Rows.Add(DistName,MandName,VillName,ColonyName,LatitudeName,LongitudeName,NoPlots,NoBenf,agencyName,ColExtent);
                        Session["ColonyDetailsData"] = dtPrint;
                        gvColonydetails.DataSource = dtPrint;
                        gvColonydetails.DataBind();
                        Get_C();
                    }
                }

                btnprint.Visible = true;
                dheading.Visible = true;
                dname.Visible = true;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public void Get_C()
        {
            DataTable dteminities = obj.Get_ColonyAmenities(ddlcolonyId.SelectedItem.Value);
            Session["AminitiesData"] = dteminities;
            if (dteminities.Rows.Count > 0)
            {

                gridtable.DataSource = dteminities;
                gridtable.DataBind();

            }
            else
            {
                gridtable.DataSource = null;
                gridtable.DataBind();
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

        protected void btnprint_Click(object sender, EventArgs e)
        {
            string Url = "PrintForm.aspx?" + Session["ColonyDetailsData"].ToString() + Session["AminitiesData"].ToString();
            Response.Redirect(Url, true);
        }
        protected void ddlpdforpaf_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlpdforpaf.SelectedValue == "PDF")
            {
                // btngroup.Visible = true;
            }
            else
            {
                // btngroup.Visible = false;
            }
        }
        protected void thirdgrid_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                DataTable dtannuity = obj.GetAnnuityTypeMaster();
                DropDownList ddlannuityoption = (e.Row.FindControl("ddlannuityoption") as DropDownList);

                ddlannuityoption.Items.Clear();
                try
                {
                    if (dtannuity.Rows.Count > 0)
                    {
                        ddlannuityoption.DataSource = dtannuity;
                        ddlannuityoption.DataTextField = "AnnuityOptionDesc";
                        ddlannuityoption.DataValueField = "AnnuityOptionID";
                        ddlannuityoption.DataBind();
                    }

                    ddlannuityoption.Items.Insert(0, new ListItem("--Select--", "0"));
                }
                catch (Exception ex)
                {

                    ex.Message.ToString();
                }
            }

        }


        protected void thirdgrid_PreRender(object sender, EventArgs e)
        {
            if (thirdgrid.Rows.Count > 0)
            {
                thirdgrid.UseAccessibleHeader = true;
                thirdgrid.HeaderRow.TableSection = TableRowSection.TableHeader;
                thirdgrid.FooterRow.TableSection = TableRowSection.TableFooter;
            }

        }

    }
}