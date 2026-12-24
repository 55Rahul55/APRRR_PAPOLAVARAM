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
    public partial class Costestimates_T3T4_V3 : System.Web.UI.Page
    {
        sesDropdownBal obj = new sesDropdownBal();
        protected void Page_Load(object sender, EventArgs e)
        {
            {
                //pcomponent.Visible = false;
                try
                {
                    Page.MaintainScrollPositionOnPostBack = true;
                    if (Session["LoginUserName"] == null)
                    {
                        Response.Redirect("/APRRPACK/Views/Login.aspx");
                    }
                    else
                    {
                        if (!IsPostBack)
                        {
                            UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
                            string userId = "";
                            string habitationid = "";

                            if (portalUser != null)
                            {
                                userId = portalUser.UserID.ToString();
                                //  habitationid = portalUser.Habitation_ID.ToString();
                                //   hdnhabitationid.Value = habitationid;
                            }
                            Get_DistrictMaster();

                            Get_ColonyDetails(userId);
                            //gridtabledata.Visible = false;
                            //gridcomponent.Visible = false;
                            //SavedAminities("COL96");
                            pcomponent.Visible = false;
                        }
                    }
                }
                catch (Exception ex)
                {
                    ex.Message.ToString();
                    //throw ex;
                }
            }
        }

        #region Data Bind Methods
        //Get Districts
        public void Get_DistrictMaster()
        {
            DataTable dtDistricts = new DataTable();
            try
            {

                dtDistricts = obj.Get_DistrictMaster();
                if (dtDistricts.Rows.Count > 0)
                {
                    ddldistricts.DataSource = dtDistricts;
                    ddldistricts.DataTextField = "DistName"; //RRComponentID	RRComponentName
                    ddldistricts.DataValueField = "DistID";
                    ddldistricts.DataBind();
                }
                ddldistricts.Items.Insert(0, new ListItem("---Select---", ""));

            }
            catch (Exception ex)
            {
                // throw ex;
                ex.Message.ToString();


            }
            //dt = obj.Get_RRComponent();
            //grdData1.DataSource = dt;
            //grdData1.DataBind();
        }

        //Get Colony Grid
        public void Get_ColonyDetails(string Userid)
        {
            //string Userid = string.Empty;
            //UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];

            //Userid = portalUser.UserID.ToString().Trim();
            DataTable dtcolony = new DataTable();
            try
            {
                dtcolony = obj.Get_ColonyDetails(Userid);

                if (dtcolony.Rows.Count > 0)
                {

                    gvColonydetails.DataSource = dtcolony;
                    gvColonydetails.DataBind();
                    gvColonydetails.UseAccessibleHeader = true;
                    gvColonydetails.HeaderRow.TableSection = TableRowSection.TableHeader;
                    gvColonydetails.FooterRow.TableSection = TableRowSection.TableFooter;
                    //lblcid.Text = dtcolony.Rows[0]["ColonyID"].ToString();
                }

            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        //Get_saved Aminities
        //public void Get_C(string colid)
        //{
        //    //string colid1 = lblcid.Text;

        //    DataTable dteminities = obj.Get_ColonyAmenities(colid);

        //    if (dteminities.Rows.Count > 0)
        //    {
        //        gridtable.DataSource = dteminities;
        //        gridtable.DataBind();
        //        gridtabledata.Visible = true;

        //        //GridDisplaysavedAmenities.DataSource = dteminities;
        //        //GridDisplaysavedAmenities.DataBind();
        //    }
        //    else
        //    {
        //        gridtable.DataSource = null;
        //        gridtable.DataBind();
        //    }
        //    ViewState["ExistedData"] = dteminities;


        //}





        //Sequence Number Generation
        public void Get_SEQ()
        {
            DataTable dtseq = new DataTable();
            try
            {
                string Tablename = "COLONY";
                dtseq = obj.Get_Seqnum(Tablename);
                if (dtseq.Rows.Count > 0)
                {
                    //ddlcomponent.DataSource = dtseq;


                    //ddlcomponent.DataTextField = "RRComponentName"; //SEQNO
                    //ddlcomponent.DataValueField = "SEQNO";
                    //ddlcomponent.DataBind();
                }

            }
            catch (Exception ex)
            {


            }
        }

        #endregion

        #region PostBack Events
        //Mandals
        protected void ddldistricts_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataTable dtMandals = new DataTable();
            try
            {

                dtMandals = obj.Get_MandalMaster(ddldistricts.SelectedValue.ToString());
                if (dtMandals.Rows.Count > 0)
                {
                    ddlmandal.DataSource = dtMandals;
                    ddlmandal.DataTextField = "MandalName";
                    ddlmandal.DataValueField = "MandalID";
                    ddlmandal.DataBind();
                }
                ddlmandal.Items.Insert(0, new ListItem("---Select---", ""));

            }
            catch (Exception ex)
            {
                throw ex;


            }
        }
        //Villages
        protected void ddlmandal_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataTable dtvillages = new DataTable();
            try
            {

                dtvillages = obj.Get_VillageMaster(ddldistricts.SelectedValue.ToString(), ddlmandal.SelectedValue.ToString());
                if (dtvillages.Rows.Count > 0)
                {

                    ddlhabitation.DataSource = dtvillages;
                    ddlhabitation.DataTextField = "VillageName";
                    ddlhabitation.DataValueField = "VillageID";
                    ddlhabitation.DataBind();
                }
                ddlhabitation.Items.Insert(0, new ListItem("---Select---", ""));

            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        //Colony Create Insertion
        protected void btncreate_Click(object sender, EventArgs e)
        {

            string Userid = string.Empty;
            UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];

            Userid = portalUser.UserID.ToString().Trim();
            ColonyParams cparams = new ColonyParams();
            string Tablename = "COLONY";
            DataTable dtseq = obj.Get_Seqnum(Tablename);
            string cId = "COL" + dtseq.Rows[0]["SEQNO"].ToString();   //SEQNO
            cparams.ColonyId = cId;
            cparams.ColonyName = txtcname.Text.Trim();
            //cparams.Estimatedbenf = txtebeneficiary.Text.Trim();
            cparams.CreatedBy = Userid;

            //@DistrictID nvarchar(50), @MandalID nvarchar(50), @VillageID nvarchar(50), @ColonyExtent decimal(18,2), @Latitude nvarchar(50), 
            //@Longitude nvarchar(50), @NoofPlotsintheColony int, @ExecutingAgency    Cost Remarks

            cparams.DistrictID = ddldistricts.SelectedValue.ToString();
            cparams.MandalID = ddlmandal.SelectedValue.ToString();
            cparams.VillageID = ddlhabitation.SelectedValue.ToString();
            cparams.ColonyExtent = decimal.Parse(txtextent.Text.ToString());
            cparams.Latitude = txtlatitude.Text.ToString();
            cparams.Longitude = txtlongitude.Text.ToString();
            cparams.NoofPlotsintheColony = int.Parse(txtnoofplots.Text.ToString());
            cparams.ExecutingAgency = txtexecagency.Text.ToString();
          
            string layoutmap  = SaveFile("LayoutMap", cId, filelayoutmap);
            if (!(layoutmap == ""))
            {
                cparams.layoutmap = layoutmap;
            }
            else
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error!','Unable to upload LayoutMap.','Error');", true);
                return;
            }

            string dpr = SaveFile("DPR", cId, filedpr);
            if (!(dpr == ""))
            {
                cparams.dpr = dpr;
            }
            else
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error!','Unable to upload DPR','Error');", true);
                return;
            }

            DataTable result = obj.Insert_ColonyDetails(cparams);
            if (result.Rows[0]["ID"].ToString() == "1")

            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Saved!','Colony Created Successfully','success');", true);
                Get_ColonyDetails(Userid);
                ClearControlsfor_CreatedColony();

            }
            else if (result.Rows[0]["ID"].ToString() == "2")
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error!','Colony name already exists','Error');", true);


                return;
            }
            else
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Failed','Colony Creating Failed','Error');", true);
                return;
            }


        }

        public string SaveFile(string filetype, string ColonyID, FileUpload file)
        {
            try
            {
               
                string path = ConfigurationManager.AppSettings["APRRPackagesLMDPR"] + "\\" + filetype + "\\" + ColonyID;
                string FinalSavePath = string.Empty;
                string pathsave = string.Empty;
                string AccessPath = "https://elarrm.ap.gov.in/APRRPAKDOCS/";
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }
                //string[] filepaths = Directory.GetFiles(path);

                //int filecount = filepaths.Length + 1;
                string fileName = string.Empty;
                if (file.FileName != "")
                {
                    fileName = Path.GetFileNameWithoutExtension(file.FileName);
                    fileName = Regex.Replace(fileName.Trim(), "[^A-Za-z0-9_. ]+", "");
                    String ret = ColonyID;
                    pathsave = path + "\\" + fileName + Path.GetExtension(file.FileName);
                    file.SaveAs(pathsave);
                    FinalSavePath = AccessPath + "/" + filetype + "/" + ColonyID + "/" + fileName + Path.GetExtension(file.FileName);
                }

                return FinalSavePath;
            }
            catch (Exception)
            {
               
                return "";
            }
        }

        //Delete Created Colony from Db
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {

                UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
                string Userid = portalUser.UserID.ToString().Trim();
                GridViewRow row = (GridViewRow)((Button)sender).NamingContainer;
                string colid = (row.FindControl("ComId") as Label).Text;
                DataTable result = obj.Delete_ColonyDetails(colid, Userid);
                if (result.Rows[0]["ID"].ToString() == "1")
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success','Deleted Successfully','success');", true);
                    Get_ColonyDetails(Userid);

                    return;
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error','Delete Failed!','error');", true);
                    return;
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }





        //Final Save Button
        protected void btnsavecomponents_Click(object sender, EventArgs e)
        {
            DataTable dataGrid = new DataTable();
            dataGrid.Columns.AddRange(new DataColumn[6] {new DataColumn("ComponentID"), new DataColumn("ComponentName"), new DataColumn("Desc"),
                    new DataColumn("Area"), new DataColumn("Cost"),new DataColumn("Remarks") });//For Binding Grid
            int ComponentID = 0; string ComponentName = ""; string Description = ""; decimal Area = 0; decimal Cost = 0; string Remarks = "";
            foreach (GridViewRow row in GridRRComponents.Rows)
            {
                //lblrrcompid

                HiddenField lblCompID = (HiddenField)row.FindControl("hdncomponentvalue");
                Label lblCompName = (Label)row.FindControl("lblcomponentname");
                Label lblDesc = (Label)row.FindControl("lbldescriptionname");
                Label lblarea = (Label)row.FindControl("lblAreaName");
                Label lblcost = (Label)row.FindControl("lblCostName");
                Label lblremarks = (Label)row.FindControl("lblRemarksName");


                ComponentID = Convert.ToInt32(lblCompID.Value);
                ComponentName = lblCompName.Text;
                Description = lblDesc.Text;

                Area = Convert.ToDecimal(lblarea.Text);
                Cost = Convert.ToDecimal(lblcost.Text);
                Remarks = lblremarks.Text;


                dataGrid.Rows.Add(lblCompID.Value, "", lblDesc.Text, lblarea.Text, lblcost.Text, lblremarks.Text);
            }

            ViewState["TempData"] = dataGrid;
            UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
            DataTable dt = (DataTable)ViewState["TempData"];   //Newly Entered Data

            costparams cparam = new costparams();
            string cid = lblcid.Text;
            string cname = lblname.Text;

            cparam.ColID = cid;
            cparam.Colony_CostEstimatesT3T4_Type = dt;
            cparam.CreatedBy = portalUser.UserID.Trim();

            foreach (ListItem item in ddlrrcomp.Items)
            {
                if (item.Value == "99" || item.Value == "00")
                {
                    continue;
                }
                //if (!hiddenselectedvalue.Value.Contains(item.Value))
                //{
                //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "EmptyNumberAlert", "Message('Error','Please Select All Components.','error');", true);
                //    return;
                //}
            }

            DataTable result = obj.InsertCostEstimates(cparam);

            if (result.Rows.Count > 0)
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Saved!','Saved Successfully','success');", true);


                //string Url = "SaveAminities.aspx?" + Session["Aminitieas"].ToString()+ cid.ToString();
                //Response.Redirect(Url, true);
                //Get_C(cid);
                //DataTable dtss = obj.Get_ColonyAmenities(cid);
                //GridComponents.DataSource = dtss;
                //GridComponents.DataBind();
                //divsavebtn.Visible = false;


                ViewState["TempData"] = null;
                //divcIdCname.Visible = true;
            }
            else
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Failed!','Data Insertion Failed!','error');", true);

                return;
            }


        }

        //Add Button

        protected void btnaddcomponent_Click1(object sender, EventArgs e)
        {

            if (ddlrrcomp.SelectedValue == "00")
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "EmptyNumberAlert", "Message('Error','Please Select R & R Component.','error');", true);
                return;
            }

            string description = txtdescription.Text;
            if (string.IsNullOrEmpty(description))
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "EmptyNumberAlert", "Message('Error','Please Enter Description.','error');", true);
                return;
            }
            string area = txtarea.Text;
            if (string.IsNullOrEmpty(area))
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "EmptyNumberAlert", "Message('Error','Please Enter Area.','error');", true);
                return;
            }

            string cost = txtcost.Text;

            if (string.IsNullOrEmpty(cost))
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "EmptyNumberAlert", "Message('Error','Please Enter Cost.','error');", true);
                return;
            }
            string remarks = txtremark.Text;
            if (string.IsNullOrEmpty(remarks))
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "EmptyNumberAlert", "Message('Error','Please Enter Remarks.','error');", true);
                return;
            }


            if (txtdescription.Text != string.Empty && txtarea.Text != string.Empty &&
                txtcost.Text != string.Empty && txtremark.Text != string.Empty && ddlrrcomp.SelectedValue != "")
            {
                //List<string> selectedValues = new List<string>();
                //foreach (ListItem item in ddlrrcomp.Items)
                //{
                //    if (item.Selected)
                //    {
                //        selectedValues.Add(item.Value);
                //    }
                //}RRComponentName	subcomponent	Area	Cost	Remarks

                // hiddenselectedvalue.Value += hiddenselectedvalue.Value.Contains(ddlrrcomp.SelectedItem.Value) ? "" : ddlrrcomp.SelectedItem.Value + ",";

                DataTable dt = new DataTable();
                //dt.Columns.Add("Sno");
                dt.Columns.Add("ComponentName");
                dt.Columns.Add("ComponentID");
                dt.Columns.Add("Desc");
                dt.Columns.Add("Area");
                dt.Columns.Add("Cost");
                dt.Columns.Add("Remarks");
                for (int row = 0; row < GridRRComponents.Rows.Count; row++)
                {
                    DataRow dr = dt.NewRow();

                    //dr[0] = (GridRRComponents.Rows[row].FindControl("lblrownumber") as Label).Text;
                    dr[0] = (GridRRComponents.Rows[row].FindControl("lblcomponentname") as Label).Text;
                    dr[1] = (GridRRComponents.Rows[row].FindControl("hdncomponentvalue") as HiddenField).Value;
                    dr[2] = (GridRRComponents.Rows[row].FindControl("lbldescriptionname") as Label).Text;

                    dr[3] = (GridRRComponents.Rows[row].FindControl("lblAreaName") as Label).Text;
                    dr[4] = (GridRRComponents.Rows[row].FindControl("lblCostName") as Label).Text;
                    dr[5] = (GridRRComponents.Rows[row].FindControl("lblRemarksName") as Label).Text;

                    dt.Rows.Add(dr);
                }
                dt.Rows.Add(ddlrrcomp.SelectedItem.Text, ddlrrcomp.SelectedItem.Value, txtdescription.Text,
                txtarea.Text, txtcost.Text, txtremark.Text);
                GridRRComponents.DataSource = dt;
                GridRRComponents.DataBind();
                GridRRComponents.UseAccessibleHeader = true;
                GridRRComponents.HeaderRow.TableSection = TableRowSection.TableHeader;
                GridRRComponents.FooterRow.TableSection = TableRowSection.TableFooter;
                txtdescription.Text = string.Empty;
                txtarea.Text = string.Empty;
                txtcost.Text = string.Empty;
                txtremark.Text = string.Empty;
                ddlrrcomp.SelectedValue = "00";
                btnsavecomponents.Visible = true;
                ViewState["Amenities"] = dt;
            }




        }


        #endregion

        #region GridView Events
        // Grid Total Area and Cost
        decimal Totalarea = 0;
        decimal Totalcost = 0;


        //decimal Totalcount1 = 0;
        decimal noofplots = 0;
        decimal Availableplots = 0;
        decimal totalestimatedarea = 0;
        protected void gvColonydetails_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    noofplots += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "NoofPlotsintheColony"));
                    Availableplots += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "AvailablePlots"));
                    totalestimatedarea += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "ColonyExtent"));

                }
                if (e.Row.RowType == DataControlRowType.Footer)
                {
                    Label lblplots = (Label)e.Row.FindControl("lblplotsincolony");
                    lblplots.Text = noofplots.ToString();
                    Label lblAvailable = (Label)e.Row.FindControl("lblavailableplots");
                    lblAvailable.Text = Availableplots.ToString();
                    Label lblcolonyextent = (Label)e.Row.FindControl("totaestimatedarea");
                    lblcolonyextent.Text = totalestimatedarea.ToString();
                    
                }
            }
            catch (Exception Ex)
            {

                throw Ex;
            }

        }

        // Grid Pre_Renders
        protected void gvColonydetails_PreRender(object sender, EventArgs e)
        {
            if (gvColonydetails.Rows.Count > 0)
            {
                gvColonydetails.UseAccessibleHeader = true;
                gvColonydetails.HeaderRow.TableSection = TableRowSection.TableHeader;
                //gvColonydetails.FooterRow.TableSection = TableRowSection.TableFooter;

            }
        }

        //Add Aminities 



        protected void gvColonydetails_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            string ColID = string.Empty; string ColName = string.Empty;
            string Nestimatedbenf = string.Empty; string District = string.Empty;
            string Mandal = string.Empty; string Village = string.Empty; string Latitude = string.Empty; string Longitude = string.Empty;
            string Noofplots = string.Empty; string ExecutingAgencyname = string.Empty; string Colonyextent = string.Empty;
            if (e.CommandName == "AddAmi")
            {
                int RowIndex = Convert.ToInt32(e.CommandArgument);
                GridViewRow row = gvColonydetails.Rows[RowIndex];
                ColID = (row.FindControl("ComId") as Label).Text;//  ComId
                ColName = (row.FindControl("lblconame") as Label).Text;
                //Nestimatedbenf = (row.FindControl("lblcolebenf") as Label).Text;
                District = (row.FindControl("lbldistrict") as Label).Text;
                Mandal = (row.FindControl("lblmandalname") as Label).Text;
                Village = (row.FindControl("lblvillage") as Label).Text;
                Latitude = (row.FindControl("lbllatitude") as Label).Text;
                Longitude = (row.FindControl("lbllongitude") as Label).Text;
                Noofplots = (row.FindControl("lblnoofplotsinthecolony") as Label).Text;
                ExecutingAgencyname = (row.FindControl("lblexecutingagencyName") as Label).Text;
                Colonyextent = (row.FindControl("lblearea") as Label).Text;
                lblcid.Text = ColID;
                lblname.Text = ColName;
                Get_ColonyAmenitiesByCOLID(ColID);
                BindRRComponents();
                pcomponent.Visible = true;
                btnsavecomponents.Visible = true;
            }
            /*The below code is not being used*/
            if (e.CommandName == "mappdfscmd")
            {

                GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);

                string colonyid = (row.FindControl("ComId") as Label).Text;

                Session["RRO_ColonyID"] = colonyid;

                string Url = "~/Views/SesV3/RRO_Colony_Map_PDF.aspx?" + QStringEncDecrypt.Encrypt("COLONYID=" + colonyid);
                Response.Redirect(Url, true);



            }
        }
        public void BindRRComponents()
        {
            try
            {
                DataTable dtrrcomponents = obj.Get_RRComponent();
                if (dtrrcomponents.Rows.Count > 0)
                {
                    ddlrrcomp.DataSource = dtrrcomponents;
                    ddlrrcomp.DataTextField = "RRComponentName"; //SachivalayamID SachivalayamName
                    ddlrrcomp.DataValueField = "RRComponentID";
                    ddlrrcomp.DataBind();
                }
                ddlrrcomp.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "00"));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        #endregion

        //Dynamic Grid Adding


        //Clear Control For Gridview TextBoxs
        //public void ClearControls()
        //{
        //    //foreach (GridViewRow row in GridComponents.Rows)
        //    //{
        //    //    foreach (TableCell tc in row.Cells)
        //    //    {
        //    //        if (tc.HasControls())
        //    //        {
        //    //            for (int i = 0; i < tc.Controls.Count; i++)
        //    //            {
        //    //                if (tc.Controls[i] is TextBox)
        //    //                {
        //    //                    TextBox tb = (TextBox)tc.Controls[i];
        //    //                    tb.Text = "";


        //    //                }
        //    //            }
        //    //        }
        //    //    }
        //    //}
        //    //ddlcomponentRR.SelectedIndex = 0;
        //    //txtdescription.Text = "";
        //    //txtarearequired.Text = "";
        //    //txtcost.Text = "";
        //    //txtremarks.Text = "";

        //}
        public void ClearControlsfor_CreatedColony()
        {
            ddldistricts.SelectedIndex = 0;
            ddlmandal.SelectedIndex = 0;
            ddlhabitation.SelectedIndex = 0;
            txtcname.Text = "";
            txtextent.Text = "";
            txtlatitude.Text = "";
            txtlongitude.Text = "";
            txtnoofplots.Text = "";
            txtexecagency.Text = "";
           //txtebeneficiary.Text = "";

        }

        //03-10-2023
        private void ResetRowIds(DataTable dt)
        {
            int RowNumber = 1;
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    row["RowNumber"] = RowNumber;
                    RowNumber++;
                }
            }
        }

        protected void lnkDelete_Click(object sender, EventArgs e)
        {
            try
            {

                DataTable dtFamily = new DataTable();

                LinkButton lnk = (LinkButton)sender;
                GridViewRow gvr = (GridViewRow)lnk.NamingContainer;
                int colcount = GridRRComponents.Columns.Count;
                int rowcount = GridRRComponents.Rows.Count;
                int RowId = gvr.RowIndex;
                if (ViewState["Amenities"] != null)
                {
                    dtFamily = (DataTable)ViewState["Amenities"];
                    if (dtFamily.Rows.Count > 0)
                    {
                        if (gvr.RowIndex <= dtFamily.Rows.Count - 1)

                        {
                            dtFamily.Rows.Remove(dtFamily.Rows[RowId]);
                            //ResetRowIds(dtFamily);
                            //ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success','Record Deleted Successfully','success');", true);
                        }

                    }
                    ViewState["Amenities"] = dtFamily;
                    if (dtFamily.Rows.Count > 0)
                    {
                        GridRRComponents.DataSource = dtFamily;
                        GridRRComponents.DataBind();
                        GridRRComponents.UseAccessibleHeader = true;
                        GridRRComponents.HeaderRow.TableSection = TableRowSection.TableHeader;
                        GridRRComponents.FooterRow.TableSection = TableRowSection.TableFooter;
                    }
                    else
                    {
                        //    //DataTable dataGrid = new DataTable();
                        //    //dataGrid.Columns.AddRange(new DataColumn[6] {new DataColumn("Sno"), new DataColumn("District"), new DataColumn("Mandal"),
                        //    //new DataColumn("Village"), new DataColumn("ComponentName"),new DataColumn("TotalArea")});//For Binding Grid

                        //    //DataTable dtnew = new DataTable();
                        GridRRComponents.DataSource = dtFamily;
                        GridRRComponents.DataBind();
                        GridRRComponents.HeaderRow.TableSection = TableRowSection.TableHeader;
                        GridRRComponents.FooterRow.TableSection = TableRowSection.TableFooter;
                        //    int colcount_A = GridRRComponents.Columns.Count;
                        //    int rowcount_A = GridRRComponents.Rows.Count;
                        //    //ScriptManager.RegisterClientScriptBlock(this.Page, this.GetType(), "script", "Tyakhil();", true);
                        //    //ClientScript.RegisterStartupScript(this.GetType(), "script", "Tyakhil()", true);
                    }


                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();

            }
        }

        public void Get_ColonyAmenitiesByCOLID(string colID)
        {

            try
            {
                DataTable dtcolony = obj.Get_ColonyAmenities(colID);
                if (dtcolony.Rows.Count > 0)
                {
                    GridRRComponents.DataSource = dtcolony;
                    GridRRComponents.DataBind();
                    GridRRComponents.UseAccessibleHeader = true;
                    GridRRComponents.HeaderRow.TableSection = TableRowSection.TableHeader;
                    GridRRComponents.FooterRow.TableSection = TableRowSection.TableFooter;
                    ViewState["Amenities"] = dtcolony;

                }
                else
                {
                    ViewState["Amenities"] = null;
                    GridRRComponents.DataSource = null;
                    GridRRComponents.DataBind();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        decimal AreasTotal = 0;
        decimal totalcost = 0;
        private string path;

        protected void GridRRComponents_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    AreasTotal += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "Area"));
                    totalcost += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "Cost"));

                }
                if (e.Row.RowType == DataControlRowType.Footer)
                {
                    Label lblAreaName = (Label)e.Row.FindControl("tarea");
                    lblAreaName.Text = AreasTotal.ToString();
                    Label lblCostName = (Label)e.Row.FindControl("tcost");
                    lblCostName.Text = totalcost.ToString();
                }
            }
            catch (Exception Ex)
            {

                throw Ex;
            }
        }

        //protected void GridRRComponents_PreRender(object sender, EventArgs e)
        //{
        //    if (GridRRComponents.Rows.Count > 0)
        //    {
        //        GridRRComponents.UseAccessibleHeader = true;
        //        GridRRComponents.HeaderRow.TableSection = TableRowSection.TableHeader;
        //        GridRRComponents.FooterRow.TableSection = TableRowSection.TableFooter;
        //    }
        //    else
        //    {
        //        GridRRComponents.HeaderRow.TableSection = TableRowSection.TableHeader;
        //        GridRRComponents.FooterRow.TableSection = TableRowSection.TableFooter;
        //    }

        //}
        // Dynamic Delete


        //protected void lnkdelete_Click(object sender, EventArgs e)
        //{

        //    try
        //    {
        //      GridViewRow row = (sender as LinkButton).NamingContainer as GridViewRow;
        //      DataTable dtdelete = ViewState["DisplayData"] as DataTable;
        //      dtdelete.Rows.RemoveAt(row.RowIndex);
        //      ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success','Deleted Successfully','success');", true);
        //      grddisplay.DataSource = dtdelete;
        //      grddisplay.DataBind();

        //        GridViewRow row = (GridViewRow)((LinkButton)sender).NamingContainer;
        //        string colid = lblcid.Text;

        //        int result = obj.Delete_ColonyAminities(colid);
        //        if (result > 0)
        //        {
        //            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success','Deleted Successfully','success');", true);
        //            BindGrid();
        //            gridtabledata.Visible = true;
        //            return;

        //        }
        //    }
        //    catch (Exception ex)
        //    {

        //        throw ex;
        //    }

        //}

        //Grid styles
        //protected void gridtable_PreRender(object sender, EventArgs e)
        //{

        //    if (gridtable.Rows.Count > 0)
        //    {
        //        gridtable.UseAccessibleHeader = true;
        //        gridtable.HeaderRow.TableSection = TableRowSection.TableHeader;
        //        gridtable.FooterRow.TableSection = TableRowSection.TableFooter;

        //    }
        //}
        //protected void grdData1_PreRender(object sender, EventArgs e)
        //{

        //    if (grdData1.Rows.Count > 0)
        //    {
        //        grdData1.UseAccessibleHeader = true;
        //        grdData1.HeaderRow.TableSection = TableRowSection.TableHeader;
        //        grdData1.FooterRow.TableSection = TableRowSection.TableFooter; 

        //    }
        //}
    }
}
