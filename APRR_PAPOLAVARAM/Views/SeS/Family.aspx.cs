using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using System.Net;
using System.Web.Services;
using BAL;
using DAL;
using System.Diagnostics;
using APRR_PAPOLAVARAM.Utillities;

namespace APRR_PAPOLAVARAM.Views.SeS
{
    public partial class Family : System.Web.UI.Page
    {
        sesDropdownBal obj = new sesDropdownBal();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Session["groupeddatatobind"] = null;
                Session["GroupedRowid"] = null;
                BindFamilyDetails("HH21263796232320200215032905690");
            }
        }

        public void BindFamilyDetails(string Houseid)
        {
            try
            {

                DataTable dtfamily = new DataTable();

                UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];

                dtfamily = obj.Get_HHSWiseData(Houseid, portalUser.Habitation_ID);
                if (dtfamily.Rows.Count > 0)
                {
                    ViewState["FamDetails"] = dtfamily;
                    grddisplay.DataSource = dtfamily;
                    grddisplay.DataBind();
                    

                }


            }
            catch (Exception)
            {

                throw;
            }
        }

        protected void grddisplay_PreRender(object sender, EventArgs e)
        {
            if (grddisplay.Rows.Count > 0)
            {
                grddisplay.UseAccessibleHeader = true;
                grddisplay.HeaderRow.TableSection = TableRowSection.TableHeader;
                grddisplay.FooterRow.TableSection = TableRowSection.TableFooter;
            }
        }
        protected void grddisplay_RowCommand(object sender, GridViewCommandEventArgs e)
        {

            try
            {

                if (e.CommandName == "rid")
                {
                    GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
                    string rowid = e.CommandArgument.ToString();

                    Response.Redirect("~/Views/SeS/SesHHDetailsView.aspx?" + QStringEncDecrypt.Encrypt("ROWID=" + rowid));
                }
            }
            catch (Exception ex)
            {

                ex.Message.ToString();
            }

        }

        protected void secondgrid_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                #region constructiontypebegin
                sesDropdownBal obj = new sesDropdownBal();
                DataTable dt = obj.GetEntitlement_Master();

                DropDownList ddloption = (e.Row.FindControl("ddloption") as DropDownList);

                ddloption.Items.Clear();
                try
                {
                    if (dt.Rows.Count > 0)
                    {
                        ddloption.DataSource = dt;
                        ddloption.DataTextField = "Entitlement_Description";
                        ddloption.DataValueField = "Entitlement_OptionID";
                        ddloption.DataBind();
                    }

                    ddloption.Items.Insert(0, new ListItem("select", "0"));
                }
                catch (Exception ex)
                {

                    ex.Message.ToString();
                }
                #endregion

            }
        }

        protected void secondgrid_PreRender(object sender, EventArgs e)
        {
            if (secondgrid.Rows.Count > 0)
            {
                secondgrid.UseAccessibleHeader = true;
                secondgrid.HeaderRow.TableSection = TableRowSection.TableHeader;
                secondgrid.FooterRow.TableSection = TableRowSection.TableFooter;
            }

        }

        protected void btngroup_Click1(object sender, EventArgs e)
        {
            DataTable dtNew = new DataTable();
            DataTable dtGroupedFamilyMembers = new DataTable();
            if (Session["groupeddatatobind"]!=null)
            {
                //already data is available in the secind grid
                dtNew = (DataTable)Session["groupeddatatobind"];
            }
            else
            {
                //no data is grouped till now
                
                dtNew.Columns.AddRange(new DataColumn[3] { new DataColumn("PDFID"), new DataColumn("Nooffamilymembers"), new DataColumn("MembersNames") });
            }

            if (Session["GroupedRowid"] != null)
            {
                dtGroupedFamilyMembers = (DataTable)Session["GroupedRowid"];
            }
            else
            {
                dtGroupedFamilyMembers.Columns.AddRange(new DataColumn[2] { new DataColumn("RowID"), new DataColumn("PDFID") });
            }



            Random rnd = new Random();
            int rnd_number = rnd.Next(100, 200);
            string PDFGroupid = "PDFN" + DateTime.Now.ToString("yyyyMMddHHmmss") + rnd_number.ToString();
            
            int count = 0;
            secondgrid.Visible = true;
            string statusflag = string.Empty;

            //Running all lines of grid  
            string membernames = string.Empty;

            foreach (GridViewRow row in grddisplay.Rows)
            {
                CheckBox chk = (CheckBox)row.FindControl("chselect");
                Label lblRowID = (Label)row.FindControl("lblrowID");

                if (chk.Checked)
                {
                    count++;
                    #region groupedrowids begin
                    DataRow _RowGrouped = dtGroupedFamilyMembers.NewRow();
                    _RowGrouped["RowID"] = lblRowID.Text.ToString();
                    _RowGrouped["PDFID"] = PDFGroupid;
                    dtGroupedFamilyMembers.Rows.Add(_RowGrouped);
                    Session["GroupedRowid"] = dtGroupedFamilyMembers;
                    grddisplay.Rows[row.RowIndex].Visible = false;
                    #endregion
                    if (membernames == "")
                    {
                        membernames = ((Label)row.FindControl("lblname")).Text;
                    }
                    else
                    {
                        membernames = membernames + ", " + ((Label)row.FindControl("lblname")).Text;
                    }
                    chk.Checked = false;
                }
            }

            if (count > 0)
            {
                DataRow _Row = dtNew.NewRow();
                _Row["PDFID"] = PDFGroupid;
                _Row["Nooffamilymembers"] = count.ToString();
                _Row["MembersNames"] = membernames;
                dtNew.Rows.Add(_Row);
            }
            Session["groupeddatatobind"] = dtNew;
            secondgrid.DataSource = dtNew;
            secondgrid.DataBind();



            ////removing rows from the Gridview 

            //int allmembersgrouped = 0;
            //foreach (GridViewRow gr in grddisplay.Rows)
            //{
            //    var ch = gr.FindControl("chselect") as CheckBox;

            //    if (ch.Checked)
            //    {
            //        grddisplay.Rows[gr.RowIndex].Visible = false;
            //        ch.Checked = false;
            //        allmembersgrouped = allmembersgrouped + 1;
            //    }

            //}
             

        }

        protected void btndelete_Click1(object sender, EventArgs e)
        {
            try
            {

                if(Session["GroupedRowid"] !=null)
                {
                    //DataTable dt = ViewState["Gdata"] as DataTable;
                    DataTable dtGroupedDataSession = Session["GroupedRowid"] as DataTable;
                    Button btn = (Button)sender;
                    GridViewRow gvr = (GridViewRow)btn.NamingContainer;
                    string Pdffamilyid = (gvr.FindControl("lblpdfID") as Label).Text;
                    int index = gvr.RowIndex;

                    DataTable dttblnew = dtGroupedDataSession.Clone();
                    foreach(DataRow drtableOld in dtGroupedDataSession.Rows)
                    {
                        string pdfid = drtableOld["PDFID"].ToString();
                        string benRowID = drtableOld["RowID"].ToString();

                        if(Pdffamilyid==pdfid)
                        {
                            foreach (GridViewRow row in grddisplay.Rows)
                            {
                                Label lblRowID = (Label)row.FindControl("lblrowID");
                                if (lblRowID.Text == benRowID)
                                {
                                    grddisplay.Rows[row.RowIndex].Visible = true;
                                }

                            }
                        }
                    }

                     
                    DataTable dtGroupedDataSessiontoremove = Session["groupeddatatobind"] as DataTable;
                    DataRow[] rows;
                    rows = dtGroupedDataSessiontoremove.Select("PDFID = '" + Pdffamilyid + "'");
                    foreach (DataRow row in rows)
                        dtGroupedDataSessiontoremove.Rows.Remove(row);
                         

                    Session["groupeddatatobind"] = null;
                    Session["groupeddatatobind"] = dtGroupedDataSessiontoremove;
                    secondgrid.DataSource = dtGroupedDataSessiontoremove;
                    secondgrid.DataBind();

                     
                }
                else
                {

                }



                
            }
            catch (Exception ex)
            {
                throw ex;
            }

            //divsecondgrid.Visible = false;
            //secondgrid.Visible = false;


        }

        protected void ddloption_SelectedIndexChanged(object sender, EventArgs e)
        {
            #region annuitymasterbegin

            DropDownList ddlentitlmentoption = (DropDownList)sender;

            if (ddlentitlmentoption.SelectedValue == "1")
            {
                //Housing
                DataTable dthouseoptiontypes = obj.GetOptionTypes();
                GridViewRow Crow = (GridViewRow)ddlentitlmentoption.NamingContainer;
                DropDownList ddlannuityoption = (DropDownList)Crow.FindControl("ddlannuityoption");

                ddlannuityoption.Items.Clear();
                try
                {
                    if (dthouseoptiontypes.Rows.Count > 0)
                    {
                        ddlannuityoption.DataSource = dthouseoptiontypes;
                        ddlannuityoption.DataTextField = "OptionType";
                        ddlannuityoption.DataValueField = "OptionTypeID";
                        ddlannuityoption.DataBind();
                    }

                    ddlannuityoption.Items.Insert(0, new ListItem("select", "0"));
                }
                catch (Exception ex)
                {

                    ex.Message.ToString();
                }
            }
            else if (ddlentitlmentoption.SelectedValue == "3")
            {
                //Annuity
                DataTable dtannuity = obj.GetAnnuityTypeMaster();
                GridViewRow Crow = (GridViewRow)ddlentitlmentoption.NamingContainer;
                DropDownList ddlannuityoption = (DropDownList)Crow.FindControl("ddlannuityoption");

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

                    ddlannuityoption.Items.Insert(0, new ListItem("select", "0"));
                }
                catch (Exception ex)
                {

                    ex.Message.ToString();
                }
            }
            else
            {
                //Land to Land - 3
                DataTable dtlandtoland = new DataTable();
                dtlandtoland.Columns.AddRange(new DataColumn[2] { new DataColumn("LtLID"), new DataColumn("LtLDesc") });
                DataRow _Row = dtlandtoland.NewRow();
                _Row["LtLID"] = "99";
                _Row["LtLDesc"] = "Land to Land";
                dtlandtoland.Rows.Add(_Row);



                GridViewRow Crow = (GridViewRow)ddlentitlmentoption.NamingContainer;
                DropDownList ddlannuityoption = (DropDownList)Crow.FindControl("ddlannuityoption");

                ddlannuityoption.Items.Clear();
                try
                {
                    if (dtlandtoland.Rows.Count > 0)
                    {
                        ddlannuityoption.DataSource = dtlandtoland;
                        ddlannuityoption.DataTextField = "LtLDesc";
                        ddlannuityoption.DataValueField = "LtLID";
                        ddlannuityoption.DataBind();
                    }

                    ddlannuityoption.Items.Insert(0, new ListItem("select", "0"));
                }
                catch (Exception ex)
                {

                    ex.Message.ToString();
                }
            }


            #endregion
        }
    }
}