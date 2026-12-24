using APRR_PAPOLAVARAM.Utillities;
using System.Configuration;
using System.IO;
using BAL;
using DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Newtonsoft.Json;
using System.Web.Services;

namespace APRR_PAPOLAVARAM.Views.SesV3
{
    public partial class HHSfamilyConformation_V3 : System.Web.UI.Page
    {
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
                    string HHSId = string.Empty;
                    string projectName = string.Empty;
                    string PNid = string.Empty;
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


        public void Getfamilydata()
        {
            string hhsid = HttpContext.Current.Session["HouseID"].ToString();
            //HOUSEHOLD_ID FamilymemberID  ROWID NAME    FATHER_NAME DATEOFBIRTH GENDER MarriedstatusID MARRIED_STATUS AADHAR  CASTEID Cast_Desc   SubCastDesc IS_Residing_inthesameDoornumber ResidinginsameDoornumbersince CATTLSEHED


            sesDropdownBal obj = new sesDropdownBal();

            DataTable dtfamily = obj.GetsesfamilydetailsforHash(hhsid);
            UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
            //createdby = portalUser.UserID;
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
                            lblPnDate.Text = drf["PNDate"].ToString();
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
                   

                    lblststus.Text = dtfamily.Rows[0]["PS_FLAG"].ToString();
                    lblremarks1.Text = dtfamily.Rows[0]["PS_Remarks"].ToString();
                    lbldate.Text = dtfamily.Rows[0]["PS_CONFIRMED_DATE"].ToString();

                    //PDF
                    if (ddlpdforpaf.SelectedValue == "PDF")
                    {

                        //PDF
                        DataTable dtnew = new DataTable();
                        dtnew = obj.Get_PDFfamilies(Houseid, "PDF");
                       
                        if (dtnew.Rows.Count>0)
                        {
                            secondgrid.DataSource = dtnew;
                            secondgrid.DataBind();
                        }
                        else
                        {
                            secondgrid.DataSource = dtnew;
                            secondgrid.DataBind();
                            secondgrid.UseAccessibleHeader = true;
                            secondgrid.HeaderRow.TableSection = TableRowSection.TableHeader;
                        }

                        if (dtDDs.Rows.Count > 0)
                        {
                            for (int i = 0; i < dtDDs.Rows.Count; i++)
                            {
                                foreach (GridViewRow gvr in secondgrid.Rows)
                                {
                                    //ddloption ddlannuityoption HousingOptionID	AnnuityOptionID

                                    Label lblpdfID = (Label)secondgrid.Rows[gvr.RowIndex].Cells[1].FindControl("lblpdfID");

                                    DropDownList ddlheadoffamily = (DropDownList)secondgrid.Rows[gvr.RowIndex].Cells[4].FindControl("ddlheadofthefamily");

                                    DropDownList ddloption = (DropDownList)secondgrid.Rows[gvr.RowIndex].Cells[5].FindControl("ddloption");


                                    DropDownList ddlannuityoption = (DropDownList)secondgrid.Rows[gvr.RowIndex].Cells[6].FindControl("ddlannuityoption");

                                    if (dtDDs.Rows[i]["PDFID"].ToString() == lblpdfID.Text)
                                    {
                                        ddloption.ClearSelection();
                                        ddlannuityoption.ClearSelection();
                                        ddlheadoffamily.ClearSelection();
                                        ddloption.Items.FindByValue(dtDDs.Rows[i]["HousingOptionID"].ToString()).Selected = true;
                                        ddlannuityoption.Items.FindByValue(dtDDs.Rows[i]["AnnuityOptionID"].ToString()).Selected = true;
                                        ddlheadoffamily.Items.FindByValue(dtDDs.Rows[i]["PDFHead"].ToString()).Selected = true;

                                    }

                                    ddloption.Enabled = false;
                                    ddlannuityoption.Enabled = false;
                                    ddlheadoffamily.Enabled = false;
                                }


                            }


                            foreach (GridViewRow row in secondgrid.Rows)
                            {

                                Button btn_delete = (Button)row.FindControl("btndelete");
                                btn_delete.Enabled = false;


                                divbeforeApproval.Visible = false;
                                divafterapproval.Visible = true;

                                btnsave.Enabled = false;
                                btnfamilyedit.Enabled = false;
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
                    divbeforeApproval.Visible = true;
                    divafterapproval.Visible = false;

                
                }

                //foreach(GridViewRow r in grddisplay.Rows)
                //{
                //    LinkButton Update = (LinkButton)r.FindControl("lnkbtnUpdate");
                //    if(dtfamily.Rows[0]["PS_CONFIRMEDSTATUS"].ToString() == "Y")
                //    {
                //        Update.Visible = false;
                //    }
                //    else
                //    {
                //        Update.Visible = true;
                //    }
                //}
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



        #region Gridview Events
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
                   // Response.Redirect("~/Views/SesV3/sesHHDetailsView_V3.aspx?" + QStringEncDecrypt.Encrypt("ROWID=" + rowid));
                    //HiddenField hdnPit = ((HiddenField)row.FindControl("hdnPetitionRecord"));
                    HiddenField hdnGs = ((HiddenField)row.FindControl("hdnGsRecord"));
                    if (hdnGs.Value == "Y")//(hdnPit.Value == "Y")
                    {
                        //Response.Redirect("~/Views/SesV3/AddHHSMember.aspx?" + QStringEncDecrypt.Encrypt("ROWID=" + rowid));
                        Response.Redirect("~/Views/SesV3/AddHHSMember_GS.aspx?" + QStringEncDecrypt.Encrypt("ROWID=" + rowid));
                    }
                    else
                    {
                        //Response.Redirect("~/Views/SesV3/AddHHSMember_GS.aspx?" + QStringEncDecrypt.Encrypt("ROWID=" + rowid));
                           Response.Redirect("~/Views/SesV3/sesHHDetailsView_V3.aspx?" + QStringEncDecrypt.Encrypt("ROWID=" + rowid));
                    }
                    //  Response.Redirect("~/Views/SesV2/sesHHDetailsView.aspx?" + QStringEncDecrypt.Encrypt("ROWID=" + rowid + "&ProjectName=" + hhpname.Value.Trim() + "&PNID=" + hhpid.Value.Trim()));
                }
                if (e.CommandName == "Update")
                {
                    GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
                    string rowid = e.CommandArgument.ToString();                    
                    string hid = lblhhsid.Text;
                    //string name = lblFamilyheadname.Text;                                       
                    Response.Redirect("~/Views/SesV3/SESUnavailableDataEntry.aspx?" + QStringEncDecrypt.Encrypt("ROWID=" + rowid));
                  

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

                #region HeadOfthefamily
                Label lblpdfid = (e.Row.FindControl("lblpdfID") as Label);

                // Label lblpdfid = (e.Row.FindControl("lblpafsubfamily") as Label);
                Label lblhhsid = (e.Row.FindControl("lblhouseid") as Label);
                DropDownList ddlheadoffamily = (e.Row.FindControl("ddlheadofthefamily") as DropDownList);
                DataTable headdt = obj.Get_Headofthefamily(lblpdfid.Text.Replace("PDF", ""), lblhhsid.Text);
                //DataTable headdt = obj.Get_Headofthefamily(lblpdfid.Text, lblhhsid.Text);
                ddlheadoffamily.Items.Clear();
                try
                {
                    if (headdt.Rows.Count > 0)
                    {
                        ddlheadoffamily.DataSource = headdt;
                        ddlheadoffamily.DataTextField = "Name";
                        ddlheadoffamily.DataValueField = "FamilymemberID";
                        ddlheadoffamily.DataBind();
                    }

                    ddlheadoffamily.Items.Insert(0, new ListItem("--Select--", "0"));
                }
                catch (Exception ex)
                {

                    ex.Message.ToString();
                }

                #endregion

                #region Annuity options Binding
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
                #endregion

                #region Family Head Binding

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

                    //ddlannuityoption.Items.Insert(0, new ListItem("--Select--", "0"));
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
        #endregion

        //Repalcing removed records
        #region Postback events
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


        protected void btnback_Click(object sender, EventArgs e)
        {
            if (Session["clusterid"] != null && Session["secretariatid"] != null && Session["habitation_name"] != null)
            {
                string Clusterid = Session["clusterid"].ToString();
                string SecretariatID = Session["secretariatid"].ToString();
                string habitationname = Session["habitation_name"].ToString();
                string Url = "~/Views/ViewSESSurveyData.aspx?" + QStringEncDecrypt.Encrypt("secretariatid=" + SecretariatID + "&clusterid=" + Clusterid + "&habitation_name=" + habitationname);
                Response.Redirect(Url, true);

            }

            //  Response.Redirect("~/Views/ViewSESSurveyData.aspx");

            //Response.Redirect("~/Views/ViewSESSurveyData.aspx?"  + QStringEncDecrypt.Encrypt("ProjectName=" + hhpname.Value.Trim()) + QStringEncDecrypt.Encrypt("PNID=" + hhpid.Value.Trim()));

            // Response.Redirect("~/Views/ViewSESSurveyData.aspx?" + QStringEncDecrypt.Encrypt("ProjectName=" + hhpname.Value.Trim() + "&PNID=" + hhpid.Value.Trim()));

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
                    dtpdf.Columns.AddRange(new DataColumn[6] {new DataColumn("Ses_RowID"),new DataColumn("PDFID"),
                            new DataColumn("HHSID"), new DataColumn("PDF_Head"),new DataColumn("Entitlement_Housing_OptionID"),new DataColumn("Entitlement_Annuity_OptionID")

                        });

                    foreach (GridViewRow srow1 in secondgrid.Rows)
                    {

                        Label lblrow1 = (Label)srow1.FindControl("lblsubfamilypdf");
                        Label lblpdf1 = (Label)srow1.FindControl("lblpdfID");
                        DropDownList ddlheadofthefamily = (DropDownList)srow1.FindControl("ddlheadofthefamily");
                        DropDownList ddloption = (DropDownList)srow1.FindControl("ddloption");
                        DropDownList ddlannuityoption = (DropDownList)srow1.FindControl("ddlannuityoption");


                        dtpdf.Rows.Add(lblrow1.Text, lblpdf1.Text, hhId.Value, ddlheadofthefamily.SelectedValue, ddloption.SelectedItem.Value, ddlannuityoption.SelectedItem.Value);

                        ddlheadofthefamily.Enabled = false;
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

                string FinalSavePath = string.Empty;
                if (fileremark.HasFile)
                {
                    string path = ConfigurationManager.AppSettings["APRRPackagesDocs"] + "\\" + hhId.Value + "\\119";
                    string pathsave = string.Empty;
                    string AccessPath = "https://elarrm.ap.gov.in/APRRPAKDOCS/HHSDocuments";
                    //https://uat-apcrda.aptonline.in:8443/APRR_PAPOLAVARAMPAKDOCS/222/55/55.jpg  //rowID/AAdhar(column ID)/filename(columnID.jpg)
                    if (!Directory.Exists(path))
                    {
                        Directory.CreateDirectory(path);
                    }

                    //string[] filepaths = Directory.GetFiles(context.Server.MapPath("~/APRR_PAPOLAVARAMPackagesDocs/" + RowId + "/" + columnID));
                    //string[] filepaths = Directory.GetFiles(@"E:\APRRPackagesDocs\HHSDocuments\"+ HHSID+"\\" + RowId + "\\" + columnID);
                    string[] filepaths = Directory.GetFiles(path);
                    //@"E://APRR_PAPOLAVARAMPackages"
                    int filecount = filepaths.Length + 1;
                    string fileName = string.Empty;
                    if (fileremark.FileName != "")
                    {
                        fileName = Path.GetFileNameWithoutExtension(fileremark.FileName);
                        //String ret = Regex.Replace(fileName.Trim(), "[^A-Za-z0-9_. ]+", "");
                        String ret = "119";
                        pathsave = path + "\\" + ret + "_" + filecount.ToString() + Path.GetExtension(fileremark.FileName);
                        fileremark.SaveAs(pathsave);
                        FinalSavePath = AccessPath + "/" + hhId.Value + "/" + "119/" + "119" + "_" + filecount.ToString() + Path.GetExtension(fileremark.FileName);
                    }
                }
                // commented the below code since upload is not mandatory
                //else
                //{
                //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error','Please Upload The Report File','error');", true);
                //    return;
                //}
                string remarks = txtremarks.Text;
                if (string.IsNullOrEmpty(remarks))
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error','Please Enter Remarks','error');", true);
                    return;
                }

                DataTable dtdetails = new DataTable();

               dtdetails = obj.InsertDetails(objparams, FinalSavePath, remarks);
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
        #endregion


        protected void grddisplay_RowDataBound1(object sender, GridViewRowEventArgs e)
        {
            bool ispending = true;

            foreach (GridViewRow row in grddisplay.Rows)
            {
                //CheckBox chk = (CheckBox)row.FindControl("chselect");
                Label lblflag = (Label)row.FindControl("lblstatusflag");
                LinkButton update = (LinkButton)row.FindControl("lnkbtnUpdate");
                string flag = lblflag.Text;

                string IsMajorMinor = ((HiddenField)row.FindControl("hndIsMajorMinor")).Value;


                Label lblIsMajorMinor = (Label)row.FindControl("lblIsMajorMinor");

                if (IsMajorMinor == "0")
                {
                    lblIsMajorMinor.Text = "Minor";
                    lblIsMajorMinor.BackColor = System.Drawing.Color.Red;
                    lblIsMajorMinor.ForeColor = System.Drawing.Color.White;
                }
                else
                {
                    lblIsMajorMinor.Visible = false;
                }



                if (flag == "N")
                {
                    update.Visible = true;
                    ispending = false;
                    //chk.Enabled = false;
                    row.BackColor = System.Drawing.Color.Khaki;
                    row.ForeColor = System.Drawing.Color.Red;
                }
                else
                {
                    update.Visible = false;
                    row.ForeColor = System.Drawing.Color.Green;
                    ddlpdforpaf.Visible = false;
                    ddlpdforpaf.SelectedValue = "PDF";
                    secondgrid.Visible = true;
                    thirdgrid.Visible = false;
                    //btnsave.Enabled = true;
                    //chk.Enabled = true;

                }
                UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
                DataTable dt  = obj.Get_HHSWiseData(Session["HouseID"].ToString(), portalUser.Habitation_ID);
                
                //if (dt.Rows[0]["PS_CONFIRMEDSTATUS"].ToString() == "Y")
                //{
                //    update.Visible = false;
                //}
                //else
                //{
                //    update.Visible = true;
                //}

            }

            btnsave.Enabled = ispending == true ? true : false;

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

            //Response.Redirect("EditFamilyRelations_V3.aspx");
            Response.Redirect("PYS_FAMILY_MEMBERS_DETAILS_EDIT.aspx");
        }

        protected void btncattlentrees_Click(object sender, EventArgs e)
        {
            string hhsid = Session["HouseID"].ToString();
            string Url = "~/Views/SesV3/viewandeditcattle_V3.aspx?" + QStringEncDecrypt.Encrypt("HHSID=" + hhsid);
            Response.Redirect(Url, true);

        }

        protected void SelectedIndexChanged(object sender, EventArgs e)
        {
            UsersBAL balobj = new UsersBAL();
            DropDownList dropdownoption = sender as DropDownList;
            GridViewRow row = (GridViewRow)dropdownoption.NamingContainer;
            Label lblhhsid = row.FindControl("lblhouseid") as Label;
            DropDownList ddlheadoffamily = row.FindControl("ddlheadofthefamily") as DropDownList;
            string hhsid = lblhhsid.Text;
            string headfamily = ddlheadoffamily.SelectedValue;
            int rowid = Convert.ToInt32(headfamily);
            DataTable dt = balobj.Get_HHS_Family_Occupations(hhsid, rowid);
            if (dt != null && dt.Rows.Count > 0)
            {
                string flag = dt.Rows[0]["Is_GOVTJOB_Holder"].ToString();
                if (flag == "Y")
                {
                    DropDownList ddlannuityoption = (row.FindControl("ddlannuityoption") as DropDownList);
                    ddlannuityoption.Enabled = false;
                    HiddenField hdnIsGov = row.FindControl("hdnIsGovEmployee") as HiddenField;
                    hdnIsGov.Value = "Y";
                }

            }

        }

        protected void btneditremarks_Click(object sender, EventArgs e)
        {
            Response.Redirect("SES_PYS_RemarksEdit.aspx");
        }
        #region Modal popup
        //developed by Anand   Date:20-09-2023//
        protected void remarkshistoryLink_Click(object sender, EventArgs e)
        {
            try
            {
                UsersBAL objbal = new UsersBAL();
                string hhsid = hhId.Value;

                DataTable dt = objbal.Get_remarks(hhsid);
                grdremarks.DataSource = dt;
                grdremarks.DataBind();
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "ModalShow", "$('#remarks').modal('show');", true);

            }

            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        
    }
}



