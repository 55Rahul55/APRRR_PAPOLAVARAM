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
    public partial class HHSfamilyConformation : System.Web.UI.Page
    {
        string HHSId = "";
        string projectName = "";
        string PNid = "";
        sesDropdownBal obj = new sesDropdownBal();
        protected void Page_Load(object sender, EventArgs e)
        {

            if (!IsPostBack)
            {
                Session["groupeddatatobind"] = null;
                Session["GroupedRowid"] = null;
                //if (Request.QueryString[Session["HouseID"].ToString()] != "" && Request.QueryString[Session["Pname"].ToString()] != "" && Request.QueryString[Session["PId"].ToString()] != "")
                //{
                //    string encryptedqstring = Request.QueryString[Session["HouseID"].ToString()].Replace(" ", "+");
                //    string encryptedqstring1 = Request.QueryString[Session["Pname"].ToString()].Replace(" ", "+");
                //    string encryptedqstring2 = Request.QueryString[Session["PId"].ToString()].Replace(" ", "+");
                //    string path = QStringEncDecrypt.Decrypt(encryptedqstring);
                //}
                //    // Session["HHSid"].ToString() + Session["Pname"].ToString() + Session["PId"].ToString()
                if (Session["HouseID"] != null && Session["Pname"] != null && Session["PId"] != null)
                {

                    hhpname.Value = Session["Pname"].ToString();
                    hhpid.Value = Session["PId"].ToString();
                    hhId.Value = Session["HouseID"].ToString();
                    divgrid.Visible = true;
                    BindFamilyDetails(Session["HouseID"].ToString());
                    Flag();
                    if (ddlpdforpaf.SelectedValue == "PAF")
                    {
                        secondgrid.Visible = false;
                        thirdgrid.Visible = true;

                    }
                    else
                    {
                        secondgrid.Visible = true;
                        thirdgrid.Visible = false;
                    }
                }
            }
        }
        public void Flag()
        {

            foreach (GridViewRow row in grddisplay.Rows)
            {
                Label lblflag = (Label)row.FindControl("lblstatusflag");
                string flag = lblflag.Text;
                if (flag == "N")
                {
                    divpdfpaf.Visible = false;
                }
                else
                {

                }
            }

        }



        public void BindFamilyDetails(string Houseid)
        {
            try
            {

                DataTable dtfamily = new DataTable();
                UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];

                dtfamily = obj.Get_HHSWiseData(Houseid,portalUser.Habitation_ID);
                if (dtfamily.Rows.Count > 0)
                {
                    if (dtfamily.Rows[0]["PDFConformationStatus"].ToString() != "NA")
                    {
                        ddlpdforpaf.SelectedValue = dtfamily.Rows[0]["PDFConformationStatus"].ToString();
                        ddlpdforpaf.Enabled = false;
                        // btngroup.Enabled = false;
                        btnsave.Enabled = false;
                    }
                    else
                    {
                        ddlpdforpaf.Enabled = true;
                        //btngroup.Enabled = true;
                        // btnsave.Enabled = true;
                        btnsave.Enabled = false;
                    }
                    ViewState["FamDetails"] = dtfamily;
                    hdnrowcount.Value = dtfamily.Rows.Count.ToString();
                    grddisplay.DataSource = dtfamily;
                    grddisplay.DataBind();


                    //lblhhsid.Text = dtfamily.Rows[0]["HOSEHOLD_ID"].ToString();
                    //lblFamilyheadname.Text = dtfamily.Rows[0]["Name"].ToString();


                    foreach (DataRow drf in dtfamily.Rows)
                    {
                        if (drf["RELATION"].ToString().ToUpper() == "SELF")
                        {
                            lblhhsid.Text = drf["HOSEHOLD_ID"].ToString();
                            lblFamilyheadname.Text = drf["Name"].ToString();
                        }
                    }
                    //PDF
                    //DataTable dtnew = new DataTable();
                    //dtnew = obj.Get_PDFfamilies(Houseid);
                    //secondgrid.DataSource = dtnew;
                    //secondgrid.DataBind();
                    ////PAF
                    //DataTable dtnew1 = new DataTable();
                    //dtnew1 = obj.Get_PDFfamilies(Houseid);
                    //thirdgrid.DataSource = dtnew1;
                    //thirdgrid.DataBind();

                    // ViewState["SaveData"] = dtnew;
                }

                if (dtfamily.Rows[0]["PS_CONFIRMEDSTATUS"].ToString() == "Y")
                {
                    DataTable dtDDs = new DataTable();
                    dtDDs = obj.Get_PDFDDData(Houseid);

                    DataTable dtDDs1 = new DataTable();
                    dtDDs1 = obj.Get_PDFDDData(Houseid);
                    //PDF
                    if (ddlpdforpaf.SelectedValue == "PDF")
                    {

                        //PDF
                        DataTable dtnew = new DataTable();
                        dtnew = obj.Get_PDFfamilies(Houseid, "PDF");
                        secondgrid.DataSource = dtnew;
                        secondgrid.DataBind();


                        if (dtDDs.Rows.Count > 0)
                        {
                            for (int i = 0; i < dtDDs.Rows.Count; i++)
                            {
                                foreach (GridViewRow gvr in secondgrid.Rows)
                                {
                                    //ddloption ddlannuityoption HousingOptionID	AnnuityOptionID

                                    Label lblpdfID = (Label)secondgrid.Rows[gvr.RowIndex].Cells[1].FindControl("lblpdfID");
                                    DropDownList ddloption = (DropDownList)secondgrid.Rows[gvr.RowIndex].Cells[4].FindControl("ddloption");

                                    DropDownList ddlannuityoption = (DropDownList)secondgrid.Rows[gvr.RowIndex].Cells[5].FindControl("ddlannuityoption");

                                    if (dtDDs.Rows[i]["PDFID"].ToString() == lblpdfID.Text)
                                    {
                                        ddloption.ClearSelection();
                                        ddlannuityoption.ClearSelection();
                                        ddloption.Items.FindByValue(dtDDs.Rows[i]["HousingOptionID"].ToString()).Selected = true;
                                        ddlannuityoption.Items.FindByValue(dtDDs.Rows[i]["AnnuityOptionID"].ToString()).Selected = true;

                                    }

                                    ddloption.Enabled = false;
                                    ddlannuityoption.Enabled = false;
                                }


                            }
                            foreach (GridViewRow row in secondgrid.Rows)
                            {

                                Button btn_delete = (Button)row.FindControl("btndelete");
                                btn_delete.Enabled = false;
                                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Data is Already Submitted and forwarded to MRO');", true);
                            }

                        }
                    }
                    //PAF  
                    else if (ddlpdforpaf.SelectedValue == "PAF")
                    { ////PAF
                        DataTable dtnew1 = new DataTable();
                        dtnew1 = obj.Get_PDFfamilies(Houseid, "PAF");
                        thirdgrid.DataSource = dtnew1;
                        thirdgrid.DataBind();

                        if (dtDDs1.Rows.Count > 0)
                        {
                            for (int i = 0; i < dtDDs1.Rows.Count; i++)
                            {
                                foreach (GridViewRow gvr in thirdgrid.Rows)
                                {
                                    Label lblpdfID = (Label)thirdgrid.Rows[gvr.RowIndex].Cells[1].FindControl("lblpafID");
                                    DropDownList ddlannuityoption = (DropDownList)thirdgrid.Rows[gvr.RowIndex].Cells[5].FindControl("ddlannuityoption");

                                    if (dtDDs1.Rows[i]["PDFID"].ToString() == lblpdfID.Text)
                                    {

                                        ddlannuityoption.ClearSelection();
                                        ddlannuityoption.Items.FindByValue(dtDDs.Rows[i]["AnnuityOptionID"].ToString()).Selected = true;
                                    }

                                    ddlannuityoption.Enabled = false;
                                }
                            }
                            foreach (GridViewRow row in thirdgrid.Rows)
                            {

                                Button btn_delete = (Button)row.FindControl("btndelete");
                                btn_delete.Enabled = false;
                                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Data is Already Submitted and forwarded to MRO');", true);
                            }
                        }

                        else
                        {

                        }
                    }

                }
                else
                {

                    //foreach (GridViewRow row in secondgrid.Rows)
                    //{

                    //    Button btn_delete = (Button)row.FindControl("btndelete");
                    //    btn_delete.Enabled = true;

                    //}
                }

            }
            catch (Exception ex)
            {
                // MessageBox.Show(ex.Message);
                throw ex;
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

        //protected void btngroup_Click(object sender, EventArgs e)
        //{

        //    DataTable dtNew = new DataTable();
        //    DataTable dtfamily = new DataTable();
        //    DataTable dtGroupedFamilyMembers = new DataTable();
        //    if (Session["groupeddatatobind"] != null)
        //    {
        //        //already data is available in the secind grid
        //        dtNew = (DataTable)Session["groupeddatatobind"];
        //    }
        //    else
        //    {
        //        //no data is grouped till now

        //        dtNew.Columns.AddRange(new DataColumn[3] { new DataColumn("PDFID"), new DataColumn("Nooffamilymembers"), new DataColumn("MembersNames") });
        //    }
        //    if (ViewState["FamDetails"] != null)
        //    {
        //        //already data is available in the secind grid
        //        dtfamily = (DataTable)Session["FamDetails"];
        //    }



        //    if (Session["GroupedRowid"] != null)
        //    {
        //        dtGroupedFamilyMembers = (DataTable)Session["GroupedRowid"];
        //    }
        //    else
        //    {
        //        dtGroupedFamilyMembers.Columns.AddRange(new DataColumn[2] { new DataColumn("RowID"), new DataColumn("PDFID") });
        //    }


        //    Random rnd = new Random();
        //    int rnd_number = rnd.Next(100, 200);
        //    string PDFGroupid = "PDFN" + DateTime.Now.ToString("yyyyMMddHHmmss") + rnd_number.ToString();

        //    int count = 0;
        //    secondgrid.Visible = true;
        //    divsecondgrid.Visible = true;
        //    string statusflag = string.Empty;

        //    //Running all lines of grid  
        //    string membernames = string.Empty;

        //    foreach (GridViewRow row in grddisplay.Rows)
        //    {
        //        CheckBox chk = (CheckBox)row.FindControl("chselect");
        //        Label lblRowID = (Label)row.FindControl("lblrowID");

        //        if (chk.Checked)
        //        {
        //            count++;

        //            //int cmd = 0;
        //            #region groupedrowids begin
        //            DataRow _RowGrouped = dtGroupedFamilyMembers.NewRow();
        //            _RowGrouped["RowID"] = lblRowID.Text.ToString();
        //            _RowGrouped["PDFID"] = PDFGroupid;
        //            dtGroupedFamilyMembers.Rows.Add(_RowGrouped);
        //            Session["GroupedRowid"] = dtGroupedFamilyMembers;

        //            grddisplay.Rows[row.RowIndex].Visible = false;
        //            int hdncount = Convert.ToInt32(hdnrowcount.Value);
        //            //--hdncount;
        //            hdncount = hdncount - count;
        //            hdnrowcount.Value = hdncount.ToString();
        //            //foreach (GridViewRow cmd in grddisplay.Rows)
        //            //{
        //            //   if(grddisplay.HasAttributes)
        //            //    {
        //            //        grddisplay.EmptyDataText = "No Records Found";
        //            //    }
        //            //}

        //            // grddisplay.EmptyDataText = "No Records Found";
        //            //dtGroupedFamilyMembers.Rows.RemoveAt(row.RowIndex);

        //            #endregion
        //            if (membernames == "")
        //            {
        //                membernames = ((Label)row.FindControl("lblname")).Text;
        //            }
        //            else
        //            {
        //                membernames = membernames + ", " + ((Label)row.FindControl("lblname")).Text;
        //            }
        //            chk.Checked = false;

        //        }
        //    }

        //    if (count > 0)
        //    {
        //        DataRow _Row = dtNew.NewRow();
        //        _Row["PDFID"] = PDFGroupid;
        //        _Row["Nooffamilymembers"] = count.ToString();
        //        _Row["MembersNames"] = membernames;
        //        dtNew.Rows.Add(_Row);
        //    } 
        //    Session["groupeddatatobind"] = dtNew;
        //    secondgrid.DataSource = dtNew;
        //    secondgrid.DataBind();

        //}


        protected void btnback_Click(object sender, EventArgs e)
        {

            //  Response.Redirect("~/Views/ViewSESSurveyData.aspx");

            //Response.Redirect("~/Views/ViewSESSurveyData.aspx?"  + QStringEncDecrypt.Encrypt("ProjectName=" + hhpname.Value.Trim()) + QStringEncDecrypt.Encrypt("PNID=" + hhpid.Value.Trim()));

            // Response.Redirect("~/Views/ViewSESSurveyData.aspx?" + QStringEncDecrypt.Encrypt("ProjectName=" + hhpname.Value.Trim() + "&PNID=" + hhpid.Value.Trim()));
            string Url = "~/Views/ViewSESSurveyData.aspx?" + QStringEncDecrypt.Encrypt(Session["Pname"].ToString()) + ',' + QStringEncDecrypt.Encrypt(Session["PId"].ToString());
            Response.Redirect(Url, true);

        }

        protected void grddisplay_RowCommand(object sender, GridViewCommandEventArgs e)
        {

            try
            {

                if (e.CommandName == "rid")
                {
                    GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
                    string rowid = e.CommandArgument.ToString();
                    string hid = lblhhsid.Text;
                    string name = lblFamilyheadname.Text;
                    Response.Redirect("~/Views/SesV2/sesHHDetailsView.aspx?" + QStringEncDecrypt.Encrypt("ROWID=" + rowid));
                    //  Response.Redirect("~/Views/SesV2/sesHHDetailsView.aspx?" + QStringEncDecrypt.Encrypt("ROWID=" + rowid + "&ProjectName=" + hhpname.Value.Trim() + "&PNID=" + hhpid.Value.Trim()));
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

                    ddloption.Items.Insert(0, new ListItem("--Select--", "0"));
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

                    ddlannuityoption.Items.Insert(0, new ListItem("--Select--", "0"));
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

        //Repalcing removed records

        protected void btndelete_Click1(object sender, EventArgs e)
        {
            try
            {

                if (Session["GroupedRowid"] != null)
                {
                    DataTable dtGroupedDataSession = Session["GroupedRowid"] as DataTable;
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

        }



        protected void btnsave1_Click(object sender, EventArgs e)
        {
            try
            {
                string Createdby = "";
                UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];

                if (portalUser != null)
                {
                    Createdby = portalUser.CreatedBy.ToString();
                }
                Saveparams objparams = new Saveparams();
                if (ddlpdforpaf.SelectedItem.Value == "PDF")
                {
                    DataTable dtpdf = new DataTable();
                    dtpdf.Columns.AddRange(new DataColumn[5] {new DataColumn("Ses_RowID"),new DataColumn("PDFID"),
                            new DataColumn("HHSID"), new DataColumn("Entitlement_Housing_OptionID"),new DataColumn("Entitlement_Annuity_OptionID")

                        });

                    foreach (GridViewRow srow1 in secondgrid.Rows)
                    {

                        Label lblrow1 = (Label)srow1.FindControl("lblsubfamilypdf");
                        Label lblpdf1 = (Label)srow1.FindControl("lblpdfID");
                        DropDownList ddloption = (DropDownList)srow1.FindControl("ddloption");
                        DropDownList ddlannuityoption = (DropDownList)srow1.FindControl("ddlannuityoption");
                        dtpdf.Rows.Add(lblrow1.Text, lblpdf1.Text, hhId.Value, ddloption.SelectedItem.Value, ddlannuityoption.SelectedItem.Value);
                        ddloption.Enabled = false;
                        ddlannuityoption.Enabled = false;

                        //save pdf ids for each family member in the family


                        //Label lblcount1 = (Label)srow1.FindControl("lblfmember");
                        //int Nooffamilymemberspdf = Convert.ToInt32(lblcount1.Text);
                        //for (int i = 0; i <= Nooffamilymemberspdf - 1; i++)
                        //{
                        //    Label lblpdf1 = (Label)srow1.FindControl("lblpdfID");
                        //    DropDownList ddloption = (DropDownList)srow1.FindControl("ddloption");
                        //    DropDownList ddlannuityoption = (DropDownList)srow1.FindControl("ddlannuityoption");
                        //    dtpdf.Rows.Add(lblrow1.Text, lblpdf1.Text, hhId.Value, ddloption.SelectedItem.Value, ddlannuityoption.SelectedItem.Value);
                        //    ddloption.Enabled = false;
                        //    ddlannuityoption.Enabled = false;
                        //}

                    }
                    if (dtpdf.Rows.Count > 0)
                    {
                        objparams.flag = ddlpdforpaf.SelectedItem.Value;
                        objparams.HHSID = hhId.Value;
                        objparams.SES_PDFDetails_Type = dtpdf;
                        objparams.CreatedBy = Createdby;
                    }
                }
                else if (ddlpdforpaf.SelectedItem.Value == "PAF")
                {

                    DataTable dtpaf = new DataTable();
                    dtpaf.Columns.AddRange(new DataColumn[5] {new DataColumn("Ses_RowID"),new DataColumn("PDFID"),
                            new DataColumn("HHSID"), new DataColumn("Entitlement_Housing_OptionID"),new DataColumn("Entitlement_Annuity_OptionID")

                        });

                    foreach (GridViewRow srow in thirdgrid.Rows)
                    {

                        Label lblrow = (Label)srow.FindControl("lblpafsubfamily");
                        Label lblpdf = (Label)srow.FindControl("lblpafID");
                        DropDownList ddloption = (DropDownList)srow.FindControl("ddloption"); /*ddloption.SelectedItem.Value*/
                        DropDownList ddlannuityoption = (DropDownList)srow.FindControl("ddlannuityoption");
                        dtpaf.Rows.Add(lblrow.Text, lblpdf.Text, hhId.Value, "0", ddlannuityoption.SelectedItem.Value);
                        ddlannuityoption.Enabled = false;

                        //save paf ids for each family member in the family

                        //Label lblcount = (Label)srow.FindControl("lblpaffmember");
                        //int Nooffamilymembers =Convert.ToInt32(lblcount.Text);
                        //for(int i = 0; i <= Nooffamilymembers-1; i++)
                        //{
                        //    Label lblpdf = (Label)srow.FindControl("lblpafID");
                        //    DropDownList ddloption = (DropDownList)srow.FindControl("ddloption"); /*ddloption.SelectedItem.Value*/
                        //    DropDownList ddlannuityoption = (DropDownList)srow.FindControl("ddlannuityoption");
                        //    dtpaf.Rows.Add(lblrow.Text, lblpdf.Text, hhId.Value, "0", ddlannuityoption.SelectedItem.Value);
                        //    ddlannuityoption.Enabled = false;
                        //}

                    }
                    if (dtpaf.Rows.Count > 0)
                    {
                        objparams.flag = ddlpdforpaf.SelectedItem.Value;
                        objparams.HHSID = hhId.Value;
                        objparams.SES_PDFDetails_Type = dtpaf;
                        objparams.CreatedBy = Createdby;
                    }

                }


                DataTable dtdetails = new DataTable();

                dtdetails = obj.InsertDetails(objparams);
                if (dtdetails.Rows.Count > 0)
                {

                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success','Details Saved Successfully','success');", true);
                    divsave_and_frwd.Visible = false;
                    ddlpdforpaf.Enabled = false;


                }
            }
            catch (Exception ex)
            {
                throw ex;

            }
        }


        protected void grddisplay_RowDataBound1(object sender, GridViewRowEventArgs e)
        {
            foreach (GridViewRow row in grddisplay.Rows)
            {
                //CheckBox chk = (CheckBox)row.FindControl("chselect");
                Label lblflag = (Label)row.FindControl("lblstatusflag");
                string flag = lblflag.Text;
                if (flag == "N")
                {
                    //chk.Enabled = false;
                    row.BackColor = System.Drawing.Color.Khaki;
                    row.ForeColor = System.Drawing.Color.Red;
                }
                else
                {
                    row.ForeColor = System.Drawing.Color.Green;
                    //chk.Enabled = true;

                }
            }


        }

        protected void ddlpdforpaf_SelectedIndexChanged(object sender, EventArgs e)
        {
            string HHID = hhId.Value;

            //PDF
            try
            {
                DataTable dtnew = new DataTable();
                dtnew = obj.Get_PDFfamilies(HHID, ddlpdforpaf.SelectedItem.Value);
                secondgrid.DataSource = dtnew;
                secondgrid.DataBind();
                //PAF
                DataTable dtnew1 = new DataTable();
                dtnew1 = obj.Get_PDFfamilies(HHID, ddlpdforpaf.SelectedItem.Value);
                thirdgrid.DataSource = dtnew1;
                thirdgrid.DataBind();

                // ViewState["SaveData"] = dtnew;
                if (ddlpdforpaf.SelectedValue == "PAF")
                {
                    thirdgrid.Visible = true;
                    secondgrid.Visible = false;

                    // DataTable dtnew = new DataTable();

                    //dtnew = obj.Get_PDFfamilies(HHID);
                    //secondgrid.DataSource = dtnew;
                    //secondgrid.DataBind();
                    //divsecondgrid.Visible = true;
                    //divPAF.Visible = false;
                    btnsave.Enabled = true;
                }
                else
                {
                    secondgrid.Visible = true;
                    thirdgrid.Visible = false;
                    btnsave.Enabled = true;
                    //DataTable dtnew1 = new DataTable();

                    //dtnew1 = obj.Get_PDFfamilies(HHID);
                    //thirdgrid.DataSource = dtnew1;
                    //thirdgrid.DataBind();
                    //divsecondgrid.Visible = false;
                    //divPAF.Visible = true;
                    // btngroup.Visible = false;
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }

        }


        //public void BindFamily(string Houseid)
        //{
        //    DataTable dtfamilydata = new DataTable();
        //    dtfamilydata = obj.Get_HHSWiseData(Houseid);
        //    ddlpdforpaf.DataTextField = "AAA";
        //    ddlpdforpaf.DataValueField = "2";
        //    ddlpdforpaf.DataSource = dtfamilydata;
        //    ddlpdforpaf.DataBind();
        //}

        public void Bind_SESDetails()
        {
            DataTable dt = obj.Get_SesPdfdetails(hhId.Value);


        }

        protected void btnfamilyedit_Click(object sender, EventArgs e)
        {

            Response.Redirect("EditFamilyRelations.aspx");
        }
       
    }
}
