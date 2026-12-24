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

namespace APRR_PAPOLAVARAM.Views.SesV2
{
    public partial class Costestimates_T3T4 : System.Web.UI.Page
    {
        sesDropdownBal obj = new sesDropdownBal();
        protected void Page_Load(object sender, EventArgs e)
        {
            pcomponent.Visible = false;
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

                        if (portalUser != null)
                        {
                            userId = portalUser.UserID.ToString();

                        }
                        Get_DistrictMaster();
                        Get_RRComponent();
                        Get_ColonyDetails(userId);
                        gridtabledata.Visible = false;
                        //gridcomponent.Visible = false;
                       // SavedAminities("COL96");
                    }
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
                //throw ex;
            }
        }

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
            cparams.Estimatedbenf = txtebeneficiary.Text.Trim();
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

            DataTable result = obj.Insert_ColonyDetails(cparams);
            if (result.Rows.Count > 0)

            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Saved!',' Colony Created Successfully','success');", true);
                Get_ColonyDetails(Userid);
                ClearControlsfor_CreatedColony();

            }
            else
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Failed','Colony Creating Failed','Error');", true);
                return;
            }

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
                    //lblcid.Text = dtcolony.Rows[0]["ColonyID"].ToString();
                }

            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        //Delete Created Colony from Db
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
                string Userid = portalUser.UserID.ToString().Trim();
                //GridViewRow row = (GridViewRow)((Button)sender).NamingContainer;
                //string colid = (row.FindControl("ComId") as Label).Text;
                //int result = obj.Delete_ColonyDetails(colid, Userid);
                //if (result > 0)
                //{
                //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success','Deleted Successfully','success');", true);
                //    Get_ColonyDetails(Userid);

                //    return;



                //}
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        //Add Aminities 
        protected void btnaddAmenities_Click1(object sender, EventArgs e)
        {

            divcIdCname.Visible = false;
            pcomponent.Visible = true;
            GridViewRow row = (GridViewRow)((Button)sender).NamingContainer;
            string colid = (row.FindControl("ComId") as Label).Text;
            //Get_C(colid);
            btnsave.Visible = false;
            //divsavebtn.Visible = true;
            ClearControls();
        }

        //Get_saved Aminities
        public void Get_C(string colid)
        {
            //string colid1 = lblcid.Text;

            DataTable dteminities = obj.Get_ColonyAmenities(colid);

            if (dteminities.Rows.Count > 0)
            {
                gridtable.DataSource = dteminities;
                gridtable.DataBind();
                gridtabledata.Visible = true;

                //GridDisplaysavedAmenities.DataSource = dteminities;
                //GridDisplaysavedAmenities.DataBind();
            }
            else
            {
                gridtable.DataSource = null;
                gridtable.DataBind();
            }
            ViewState["ExistedData"] = dteminities;


        }

        //Code for Saved Data Binding to the GridView TextBoxes
        public void SavedAminities(string colid)
        {

            string CompID = ""; string CompName = "";
            DataTable dteminities = obj.Get_ColonyAmenities(colid);

            foreach (GridViewRow row in GridComponents.Rows)
            {
                Label lblcompID = (Label)row.FindControl("lblrrcompid");
                Label lblrrcomName = (Label)row.FindControl("lblrrcomName");
                TextBox txtdesc1 = (TextBox)row.FindControl("txtdesc1");
                TextBox txtarea1 = (TextBox)row.FindControl("txtarea1");
                TextBox txtcost1 = (TextBox)row.FindControl("txtcost1");
                TextBox txtremarks1 = (TextBox)row.FindControl("txtremarks1");
                CompID = lblcompID.Text;
                CompName = lblrrcomName.Text;
                for (int i = 0; i < dteminities.Rows.Count; i++)
                {
                    string DBCompId = dteminities.Rows[i]["ComponentID"].ToString();
                    if (DBCompId == CompID)
                    {
                        //  Desc Area Cost Remarks (DB values)
                        txtdesc1.Text= dteminities.Rows[i]["Desc"].ToString();
                        txtarea1.Text = dteminities.Rows[i]["Area"].ToString();
                        txtcost1.Text = dteminities.Rows[i]["Cost"].ToString();
                        txtremarks1.Text = dteminities.Rows[i]["Remarks"].ToString();

                    }
                }
            }
        }

        //R&R Component DropDown Binding
        public void Get_RRComponent()
        {
            DataTable dtcomponent = new DataTable();
            try
            {
                dtcomponent = obj.Get_RRComponent();
                if (dtcomponent.Rows.Count > 0)
                {
                    GridComponents.DataSource = dtcomponent;
                    GridComponents.DataBind();
                    ViewState["CompnentADD"] = dtcomponent;

                }


            }
            catch (Exception ex)
            {
                throw ex;

            }

        }

        //Add Button
        protected void btnadd_Click(object sender, EventArgs e)
        {
            //  ColonyID ComponentID ComponentName Desc    Area Cost    Remarks CreatedBy   CreatedDate IsActive
            DataTable dataGrid = new DataTable();
            dataGrid.Columns.AddRange(new DataColumn[5] { new DataColumn("ComponentName"), new DataColumn("Desc"),
                    new DataColumn("Area"), new DataColumn("Cost"),new DataColumn("Remarks") });//For Binding Grid

            #region Dynamic
            DataTable dataADD = new DataTable();
            dataADD.Columns.AddRange(new DataColumn[6] { new DataColumn("ComponentID"),new DataColumn("ComponentName"), new DataColumn("Desc"),
                    new DataColumn("Area"), new DataColumn("Cost"),new DataColumn("Remarks") });//Temperary Data for insertion

            int ComponentID = 0; string ComponentName = ""; string Description = ""; decimal Area = 0; decimal Cost = 0; string Remarks = "";
            foreach (GridViewRow row in GridComponents.Rows)
            {
                //lblrrcompid
                Label lblCompID = (Label)row.FindControl("lblrrcompid");
                Label lblCompName = (Label)row.FindControl("lblrrcomName");
                TextBox textDesc = (TextBox)row.FindControl("txtdesc1");
                TextBox textarea = (TextBox)row.FindControl("txtarea1");
                TextBox textcost = (TextBox)row.FindControl("txtcost1");
                TextBox textremarks = (TextBox)row.FindControl("txtremarks1");
                //if (textDesc.Text == null || textDesc.Text == "" && textarea.Text == null || textarea.Text == "" && textcost.Text == null || textcost.Text == "")
                //{
                //}
                //else
                //{
                ComponentID = Convert.ToInt32(lblCompID.Text);
                ComponentName = lblCompName.Text;
                Description = textDesc.Text;
                Area = Convert.ToDecimal(textarea.Text);
                Cost = Convert.ToDecimal(textcost.Text);
                Remarks = textremarks.Text;
                dataADD.Rows.Add(ComponentID, ComponentName, Description, Area, Cost, Remarks);
                // dataGrid.Rows.Add(ComponentName, Description, Area, Cost, Remarks);
                //}


            }
            //dataADD.Rows.Add(ddlcomponentRR.SelectedValue.ToString(), ddlcomponentRR.SelectedItem.Text, txtdescription.Text,
            //     txtarearequired.Text, txtcost.Text, txtremarks.Text);//For Insertion
            //dataGrid.Rows.Add(ddlcomponentRR.SelectedItem.Text, txtdescription.Text,
            //   txtarearequired.Text, txtcost.Text, txtremarks.Text);//For Displaying
            ViewState["TempData"] = dataADD;
            // ViewState["TempData"] = dataGrid;

            #endregion

            //int DBComponentID = 0; string DBComponentName = ""; string DBDescription = ""; decimal DBArea = 0; decimal DBCost = 0; string DBRemarks = "";
            DataTable dts = (DataTable)ViewState["ExistedData"];
            //foreach(DataRow drow in dts.Rows)
            //{
            //    DBComponentID = Convert.ToInt32(drow["ComponentID"]);
            //    DBComponentName = drow["ComponentName"].ToString();
            //    DBDescription = drow["Desc"].ToString();
            //    DBArea = Convert.ToDecimal(drow["Area"]);
            //    DBCost = Convert.ToDecimal(drow["Cost"]);
            //    DBRemarks = drow["Remarks"].ToString();
            //    dataGrid.Rows.Add(DBComponentName, DBDescription, DBArea, DBCost, DBRemarks);

            //}
            //ViewState["BindingData"] = dataGrid;


            btnsave.Visible = true;

            #region comment
            //if (ViewState["TempData"] == null)
            //{
            //    DataTable dataRR = new DataTable();
            //    dataRR.Columns.AddRange(new DataColumn[6] { new DataColumn("ComponentID"),new DataColumn("ComponentName"), new DataColumn("Desc"),
            //        new DataColumn("Area"), new DataColumn("Cost"),new DataColumn("Remarks") });
            //    ViewState["TempData"] = dataRR;
            //}
            //DataTable dt1 = (DataTable)ViewState["TempData"]; //Newly entered data
            //  DataTable dt = (DataTable)ViewState["ExistedData"]; // Already Existed Data
            //dt.Rows.Add(1,ComponentID, ComponentName, Description, Area, Cost, Remarks);
            //dt.Rows.Add(1, ddlcomponent.SelectedValue.ToString(), ddlcomponent.SelectedItem.Text, txtdescription.Text, txtarearequired.Text, txtcost.Text, txtremarks.Text);

            // dt1.Rows.Add(ddlcomponent.SelectedValue.ToString(), ddlcomponent.SelectedItem.Text, txtdescription.Text, txtarearequired.Text, txtcost.Text, txtremarks.Text);

            //  ViewState["TempData"] = dt1;
            // ViewState["TempData"] = dataADD;
            // ViewState["ExistedData"] = dt1;// Already Existed Data & Newly entered data   
            // ViewState["ExistedData"] = dataADD;
            Session["Aminitieas"] = dts;
            this.BindGrid();
            ClearControls();
            gridtabledata.Visible = true;
            pcomponent.Visible = true;

            //}
            #endregion
        }

        //Dynamic Grid Adding
        protected void BindGrid()
        {
            try
            {

                // gridtable.DataSource = (DataTable)ViewState["ExistedData"]; //Already EXisted Data in Viewstate
                gridtable.DataSource = (DataTable)ViewState["BindingData"];
                gridtable.DataBind();

            }
            catch (Exception ex)
            {
                throw ex;
            }


        }

        // Delete Aminities  Record From the DB
        protected void lnkdelete_Click1(object sender, EventArgs e)
        {
            try
            {
                // Record  Delete code for Dynamically Based on RowIndex
                //GridViewRow row = (GridViewRow)((LinkButton)sender).NamingContainer;
                //DataTable dtdelete = ViewState["ExistedData"] as DataTable;
                //dtdelete.Rows.RemoveAt(row.RowIndex);
                //ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success','Deleted Successfully','success');", true);
                //ViewState["ExistedData"] = dtdelete;
                //gridtable.DataSource = ViewState["ExistedData"];
                //gridtable.DataBind();

                string colid = lblcid.Text;
                int result = obj.Delete_ColonyAminities(colid);
                if (result > 0)
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success','Deleted Successfully','success');", true);
                    // divcIdCname.Visible = true;
                    DataTable dteminities = obj.Get_ColonyAmenities(colid);
                    ViewState["RRData"] = dteminities;
                    gridtable.DataSource = ViewState["RRData"];
                    gridtable.DataBind();
                    gridtabledata.Visible = true;
                    return;
                }
                //else
                //{
                //    DataTable dteminities = obj.Get_ColonyAmenities(colid);
                //    ViewState["RRData"] = dteminities;
                //    BindGrid();
                //}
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
            foreach (GridViewRow row in GridComponents.Rows)
            {
                //lblrrcompid
                Label lblCompID = (Label)row.FindControl("lblrrcompid");
                Label lblCompName = (Label)row.FindControl("lblrrcomName");
                TextBox textDesc = (TextBox)row.FindControl("txtdesc1");
                TextBox textarea = (TextBox)row.FindControl("txtarea1");
                TextBox textcost = (TextBox)row.FindControl("txtcost1");
                TextBox textremarks = (TextBox)row.FindControl("txtremarks1");

                if (textDesc.Text == null || textDesc.Text == "" && textarea.Text == null || textarea.Text == "" && textcost.Text == null || textcost.Text == "")
                {
                    textDesc.Text = "Null";
                    textarea.Text = "0";
                    textcost.Text = "0";
                    textremarks.Text = "Null";

                }
                else
                {
                    ComponentID = Convert.ToInt32(lblCompID.Text);
                    ComponentName = lblCompName.Text;
                    Description = textDesc.Text;

                    Area = Convert.ToDecimal(textarea.Text);
                    Cost = Convert.ToDecimal(textcost.Text);
                    Remarks = textremarks.Text;
                    //  dataGrid.Rows.Add(ComponentID, ComponentName, Description, Area, Cost, Remarks);
                }
                dataGrid.Rows.Add(lblCompID.Text, "", textDesc.Text, textarea.Text, textcost.Text, textremarks.Text);
            }

            ViewState["TempData"] = dataGrid;
            UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
            DataTable dt = (DataTable)ViewState["TempData"];   //Newly Entered Data

            costparams cparam = new costparams();
            string cid = lblcid.Text;
            string cname = lblname.Text;
            lblCID1.Text = cid;
            lblCName.Text = cname;
            cparam.ColID = cid;
            cparam.Colony_CostEstimatesT3T4_Type = dt;
            cparam.CreatedBy = portalUser.UserID.Trim();

            DataTable result = obj.InsertCostEstimates(cparam);

            if (result.Rows.Count > 0)
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Saved!','Saved Successfully','success');", true);

                ClearControls();
                //string Url = "SaveAminities.aspx?" + Session["Aminitieas"].ToString()+ cid.ToString();
                //Response.Redirect(Url, true);
                //Get_C(cid);
                //DataTable dtss = obj.Get_ColonyAmenities(cid);
                //GridComponents.DataSource = dtss;
                //GridComponents.DataBind();
                //divsavebtn.Visible = false;
                ClearControls();
                btnsave.Visible = false;
                ViewState["TempData"] = null;
                divcIdCname.Visible = true;
            }
            else
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Failed!','Data Insertion Failed!','error');", true);
                divcIdCname.Visible = false;
                return;
            }


        }



        //Clear Control For Gridview TextBoxs
        public void ClearControls()
        {
            foreach (GridViewRow row in GridComponents.Rows)
            {
                foreach (TableCell tc in row.Cells)
                {
                    if (tc.HasControls())
                    {
                        for (int i = 0; i < tc.Controls.Count; i++)
                        {
                            if (tc.Controls[i] is TextBox)
                            {
                                TextBox tb = (TextBox)tc.Controls[i];
                                tb.Text = "";


                            }
                        }
                    }
                }
            }
            //ddlcomponentRR.SelectedIndex = 0;
            //txtdescription.Text = "";
            //txtarearequired.Text = "";
            //txtcost.Text = "";
            //txtremarks.Text = "";

        }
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
            txtebeneficiary.Text = "";

        }

        // Grid Total Area and Cost
        decimal Totalarea = 0;
        decimal Totalcost = 0;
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

        decimal Totalcount1 = 0;
        decimal totalestimatedarea = 0;
        protected void gvColonydetails_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    Totalcount1 += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "EstimatedBenCount"));
                    totalestimatedarea += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "ColonyExtent"));

                }
                if (e.Row.RowType == DataControlRowType.Footer)
                {
                    Label lblcount = (Label)e.Row.FindControl("totalnoofestimatedbenf");
                    lblcount.Text = Totalcount1.ToString();
                    Label lblcolonyextent = (Label)e.Row.FindControl("totaestimatedarea");
                    lblcolonyextent.Text = totalestimatedarea.ToString();
                }
            }
            catch (Exception Ex)
            {

                throw Ex;
            }

        }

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

        // Grid Pre_Renders
        protected void gvColonydetails_PreRender(object sender, EventArgs e)
        {
            if (gvColonydetails.Rows.Count > 0)
            {
                gvColonydetails.UseAccessibleHeader = true;
                gvColonydetails.HeaderRow.TableSection = TableRowSection.TableHeader;
                gvColonydetails.FooterRow.TableSection = TableRowSection.TableFooter;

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
                Nestimatedbenf = (row.FindControl("lblcolebenf") as Label).Text;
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
                 SavedAminities(ColID);
            }
        }

        protected void btnupdate_Click(object sender, EventArgs e)
        {

        }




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