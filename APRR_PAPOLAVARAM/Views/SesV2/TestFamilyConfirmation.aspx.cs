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

namespace APRR_PAPOLAVARAM.Views.SesV2
{
    public partial class TestFamilyConfirmation : System.Web.UI.Page
    {
      public  string HHSId = "HH21263796232320200215032905690";
        sesDropdownBal obj = new sesDropdownBal();
        protected void Page_Load(object sender, EventArgs e)
        {
            divgrid.Visible = true;
            BindFamilyDetails(HHSId);
            if (!IsPostBack)
            {
                Session["groupeddatatobindtest"] = null;
                Session["GroupedRowidtest"] = null;
                //if (Request.QueryString["?enc"] != "")
                //{
                //    string encryptedqstring = Request.QueryString["?enc"].Replace(" ", "+");
                //    string path = QStringEncDecrypt.Decrypt(encryptedqstring);


                //    if (path.Contains("HHSID"))

                //    {

                //        string[] QueryStringparameters = path.Split(new char[] { '&' });
                //        if (QueryStringparameters != null)
                //        {
                //            HHSId = QueryStringparameters[0].Split('=')[1].ToString().Trim();
                //            // RowId = QueryStringparameters[1].Split('=')[1].ToString().Trim();
                //            hhId.Value = HHSId;
                //        }
                //        divgrid.Visible = true;
                //        BindFamilyDetails(HHSId);

                //    }

                //}

            }


        }

        public void BindFamilyDetails(string Houseid)
        {
            try
            {

                DataTable dtfamily = new DataTable();

                dtfamily = obj.Get_HHSWiseData(Houseid);
                if (dtfamily.Rows.Count > 0)
                {
                    ViewState["FamDetailsTest"] = dtfamily;
                    hdnrowcount.Value = dtfamily.Rows.Count.ToString();
                    grddisplay.DataSource = dtfamily;
                    grddisplay.DataBind();


                    lblhhsid.Text = dtfamily.Rows[0]["HOSEHOLD_ID"].ToString();
                    lblFamilyheadname.Text = dtfamily.Rows[0]["Name"].ToString();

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

        protected void btngroup_Click(object sender, EventArgs e)
        {

            DataTable dtNew = new DataTable();
            DataTable dtfamily = new DataTable();
            DataTable dtGroupedFamilyMembers = new DataTable();
            if (Session["groupeddatatobindtest"] != null)
            {
                //already data is available in the secind grid
                dtNew = (DataTable)Session["groupeddatatobindtest"];
            }
            else
            {
                //no data is grouped till now

                dtNew.Columns.AddRange(new DataColumn[3] { new DataColumn("PDFID"), new DataColumn("Nooffamilymembers"), new DataColumn("MembersNames") });
            }
            if (ViewState["FamDetailsTest"] != null)
            {
                //already data is available in the secind grid
                dtfamily = (DataTable)Session["FamDetailsTest"];
            }



            if (Session["GroupedRowidtest"] != null)
            {
                dtGroupedFamilyMembers = (DataTable)Session["GroupedRowidtest"];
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
            divsecondgrid.Visible = true;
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

                    //int cmd = 0;
                    #region GroupedRowidtests begin
                    DataRow _RowGrouped = dtGroupedFamilyMembers.NewRow();
                    _RowGrouped["RowID"] = lblRowID.Text.ToString();
                    _RowGrouped["PDFID"] = PDFGroupid;
                    dtGroupedFamilyMembers.Rows.Add(_RowGrouped);
                    Session["GroupedRowidtest"] = dtGroupedFamilyMembers;

                    grddisplay.Rows[row.RowIndex].Visible = false;
                    int hdncount = Convert.ToInt32(hdnrowcount.Value);
                    //--hdncount;
                    hdncount = hdncount - count;
                    hdnrowcount.Value = hdncount.ToString();
                    //foreach (GridViewRow cmd in grddisplay.Rows)
                    //{
                    //   if(grddisplay.HasAttributes)
                    //    {
                    //        grddisplay.EmptyDataText = "No Records Found";
                    //    }
                    //}

                    // grddisplay.EmptyDataText = "No Records Found";
                    //dtGroupedFamilyMembers.Rows.RemoveAt(row.RowIndex);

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
            Session["groupeddatatobindtest"] = dtNew;
            secondgrid.DataSource = dtNew;
            secondgrid.DataBind();

        }

        protected void btnback_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Views/ViewSESSurveyData.aspx");
        }

        protected void grddisplay_RowCommand(object sender, GridViewCommandEventArgs e)
        {

            try
            {

                if (e.CommandName == "rid")
                {
                    GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
                    string rowid = e.CommandArgument.ToString();

                    Response.Redirect("~/Views/SesV2/sesHHDetailsView.aspx?" + QStringEncDecrypt.Encrypt("ROWID=" + rowid));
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
                DataTable dt = obj.GetOptionTypes(); //obj.GetEntitlement_Master();
                DropDownList ddloption = (e.Row.FindControl("ddloption") as DropDownList);

                ddloption.Items.Clear();
                try
                {
                    if (dt.Rows.Count > 0)
                    {
                        ddloption.DataSource = dt;
                        ddloption.DataTextField = "OptionType";// "Entitlement_Description";
                        ddloption.DataValueField = "OptionTypeID"; //"Entitlement_OptionID";
                        ddloption.DataBind();
                    }

                    ddloption.Items.Insert(0, new ListItem("select", "0"));
                }
                catch (Exception ex)
                {

                    ex.Message.ToString();
                }
                #endregion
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

                    ddlannuityoption.Items.Insert(0, new ListItem("select", "0"));
                }
                catch (Exception ex)
                {

                    ex.Message.ToString();
                }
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

        //Repalcing removed records

        protected void btndelete_Click1(object sender, EventArgs e)
        {
            try
            {

                if (Session["GroupedRowidtest"] != null)
                {
                    DataTable dtGroupedDataSession = Session["GroupedRowidtest"] as DataTable;
                    Button btn = (Button)sender;
                    GridViewRow gvr = (GridViewRow)btn.NamingContainer;
                    string Pdffamilyid = (gvr.FindControl("lblpdfID") as Label).Text;
                    int index = gvr.RowIndex;

                    DataTable dttblnew = dtGroupedDataSession.Clone();
                    foreach (DataRow drtableOld in dtGroupedDataSession.Rows)
                    {
                        string pdfid = drtableOld["PDFID"].ToString();
                        string benRowID = drtableOld["RowID"].ToString();

                        if (Pdffamilyid == pdfid)
                        {
                            foreach (GridViewRow row in grddisplay.Rows)
                            {
                                Label lblRowID = (Label)row.FindControl("lblrowID");
                                if (lblRowID.Text == benRowID)
                                {
                                    grddisplay.Rows[row.RowIndex].Visible = true;
                                    //int hdncount = Convert.ToInt32(hdnrowcount.Value);
                                    //hdncount++;
                                    int hdncount = Convert.ToInt32(hdnrowcount.Value);
                                    //--hdncount;
                                    hdncount = hdncount + 1;
                                    hdnrowcount.Value = hdncount.ToString();
                                }

                            }
                        }
                    }


                    DataTable dtGroupedDataSessiontoremove = Session["groupeddatatobindtest"] as DataTable;
                    DataRow[] rows;
                    rows = dtGroupedDataSessiontoremove.Select("PDFID = '" + Pdffamilyid + "'");
                    foreach (DataRow row in rows)
                        dtGroupedDataSessiontoremove.Rows.Remove(row);


                    Session["groupeddatatobindtest"] = null;
                    Session["groupeddatatobindtest"] = dtGroupedDataSessiontoremove;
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

        }



        protected void btnsave_Click(object sender, EventArgs e)
        {
            try
            {
                UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
                string Createdby = "";

                if (portalUser != null)
                {
                    Createdby = portalUser.CreatedBy.ToString();

                }
                //    RowID PDFID   HHSID CreatedBY   CreatedDate Is_Active   Entitlement_OptionID Entitlement_SubOptionID
                //DataTable dttype = Session["GroupedRowidtest"] as DataTable;

                DataTable dtcolumns = new DataTable();
                dtcolumns.Columns.AddRange(new DataColumn[5] {new DataColumn("Ses_RowID"),new DataColumn("PDFID"),
                            new DataColumn("HHSID"), new DataColumn("Entitlement_Housing_OptionID"),new DataColumn("Entitlement_Annuity_OptionID")
                            //Entitlement_Housing_OptionID,Entitlement_Annuity_OptionID
                        });

                if (Session["GroupedRowidtest"] != null)
                {
                    DataTable dttype = Session["GroupedRowidtest"] as DataTable;
                    for (int i = 0; i < dttype.Rows.Count; i++)
                    {
                        int rowindex = 0;
                        string RowID = "";
                        string PDFId = "";
                        RowID = dttype.Rows[i]["RowID"].ToString();
                        PDFId = dttype.Rows[i]["PDFID"].ToString();
                        //foreach (GridViewRow row in secondgrid.Rows)
                        //{
                        GridViewRow row = (sender as Button).NamingContainer as GridViewRow;
                        DropDownList ddloption = (DropDownList)secondgrid.Rows[rowindex].Cells[3].FindControl("ddloption");
                        DropDownList ddlannuityoption = (DropDownList)secondgrid.Rows[rowindex].Cells[4].FindControl("ddlannuityoption");
                        //DropDownList ddloption = (DropDownList)row.FindControl("ddloption");
                        //DropDownList ddlannuityoption = (DropDownList)row.FindControl("ddlannuityoption");
                        //string Option = ddloption.SelectedItem.Value;
                        dtcolumns.Rows.Add(RowID, PDFId, hhId.Value, ddloption.SelectedItem.Value, ddlannuityoption.SelectedItem.Value);

                        //}
                    }

                }
                Saveparams objparams = new Saveparams();
                DataTable dtdetails = new DataTable();
                objparams.flag = ddlpdforpaf.SelectedItem.Value;
                objparams.HHSID = hhId.Value;
                objparams.SES_PDFDetails_Type = dtcolumns;
                objparams.CreatedBy = Createdby;
                dtdetails = obj.InsertDetails(objparams);
                if (dtdetails.Rows.Count > 0)
                {
                    foreach (GridViewRow row in grddisplay.Rows)
                    {
                        Label lblflag = (Label)row.FindControl("lblstatusflag");
                        string flag = lblflag.Text;
                        int hdcount = Convert.ToInt32(hdnrowcount.Value);
                        if (flag == "N")
                        {
                            hdcount = 0;
                        }
                        else
                        {
                            hdcount = Convert.ToInt32(hdnrowcount.Value);
                            // hdcount++;  if (flag == "Y")
                        }

                        if (hdcount <= 0)
                        {
                            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success','Details Saved Successfully','success');", true);
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Failed','Please Group Remaining Family Members','error');", true);
                        }

                    }

                }
            }
            catch
            {

            }
        }


        protected void grddisplay_RowDataBound1(object sender, GridViewRowEventArgs e)
        {
            foreach (GridViewRow row in grddisplay.Rows)
            {
                CheckBox chk = (CheckBox)row.FindControl("chselect");
                Label lblflag = (Label)row.FindControl("lblstatusflag");
                string flag = lblflag.Text;
                if (flag == "N")
                {
                    chk.Enabled = false;
                    row.BackColor = System.Drawing.Color.Khaki;
                }
                else
                {
                    chk.Enabled = true;

                }
            }


        }

    }
}