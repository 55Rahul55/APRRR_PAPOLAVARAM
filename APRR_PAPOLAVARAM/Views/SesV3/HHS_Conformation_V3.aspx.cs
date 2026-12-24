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
    public partial class HHS_Conformation_V3 : System.Web.UI.Page
    {
        Appendix1Bal obj = new Appendix1Bal();
        UsersBAL objbal = new UsersBAL();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
                string userid = ""; string Did = ""; string Mid = "";
                if (portalUser != null)
                {

                    userid = portalUser.UserID.ToString();
                    hnduserId.Value = userid;

                    Did = portalUser.District_ID.ToString();
                    hdnDist.Value = Did;

                    Mid = portalUser.Mandal_ID.ToString();
                    hdnMandal.Value = Mid;
                    //Vid = portalUser.Village_ID.ToString();
                    // BindProjects(Did, userid);
                    //BindAsstGrid(userid, Did, Mid);
                    BindVillages(Did, Mid);
                    // SetInitialRow();
                }
            }
        }

        //public void BindProjects(string Did, string userid)
        //{
        //    try
        //    {


        //        DataTable dtDist = new DataTable();
        //        

        //        dtDist = obj.GetNameoftheProject(Did, userid);
        //        if (dtDist.Rows.Count > 0)
        //        {
        //            ddlProjectname.DataSource = dtDist;
        //            ddlProjectname.DataTextField = "Project_Name"; //ProjectID	Project_Name
        //            ddlProjectname.DataValueField = "ProjectID";
        //            ddlProjectname.DataBind();
        //        }
        //        ddlProjectname.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "00"));


        //    }
        //    catch (Exception)
        //    {

        //        throw;
        //    }
        //}

        //public void BindRequisition(string Did, string userid, string ProjectName)
        //{
        //    try
        //    {


        //        DataTable dtDist = new DataTable();
        //        ddlrequisition.Items.Clear();


        //        dtDist = obj.GetRequisition(Did, userid, ProjectName);
        //        if (dtDist.Rows.Count > 0)
        //        {
        //            ddlrequisition.DataSource = dtDist;
        //            ddlrequisition.DataTextField = "Registration_ID"; //Registration_ID	
        //            ddlrequisition.DataValueField = "Registration_ID";
        //            ddlrequisition.DataBind();
        //        }
        //        ddlrequisition.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "00"));


        //    }
        //    catch (Exception)
        //    {

        //        throw;
        //    }
        //}

        //public void BindPNId(string Did, string userid, string RequisitionId)
        //{
        //    try
        //    {
        //        DataTable dtDist = new DataTable();
        //        ddlPNID.Items.Clear();
        //        dtDist = obj.GetPNId(Did, userid, RequisitionId);
        //        if (dtDist.Rows.Count > 0)
        //        {
        //            ddlPNID.DataSource = dtDist;
        //            ddlPNID.DataTextField = "PNID"; //PNID	PNFinal_FilePath
        //            ddlPNID.DataValueField = "PNID";
        //            ddlPNID.DataBind();
        //        }
        //        ddlPNID.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "00"));
        //    }
        //    catch (Exception)
        //    {

        //        throw;
        //    }
        //}

        //public void BindDDId(string Did, string Projectid, string RequisitionId, string PNID)
        //{
        //    try
        //    {
        //        DataTable dtDist = new DataTable();
        //        ddlDDID.Items.Clear();
        //        dtDist = obj.GetDDId(Did, Projectid, RequisitionId, PNID);
        //        if (dtDist.Rows.Count > 0)
        //        {
        //            ddlDDID.DataSource = dtDist;
        //            ddlDDID.DataTextField = "DDID"; //DDID	PNFinal_FilePath
        //            ddlDDID.DataValueField = "DDID";
        //            ddlDDID.DataBind();
        //        }
        //        ddlDDID.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "00"));
        //    }
        //    catch (Exception)
        //    {
        //        throw;
        //    }
        //}

        //protected void ddlProjectname_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    string ProjectName = ddlProjectname.SelectedValue.Trim();
        //    UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
        //    string userid = portalUser.UserID.ToString();
        //    string Did = portalUser.District_ID.ToString();
        //    BindRequisition(Did, userid, ProjectName);
        //}

        //protected void ddlrequisition_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    string RequisitionId = ddlrequisition.SelectedValue.Trim();
        //    UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
        //    string userid = portalUser.UserID.ToString();
        //    string Did = portalUser.District_ID.ToString();
        //    BindPNId(Did, userid, RequisitionId);
        //}

        //protected void ddlPNID_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    string Projectid = ddlProjectname.SelectedValue.Trim();
        //    string RequisitionId = ddlrequisition.SelectedValue.Trim();
        //    string PNID = ddlPNID.SelectedValue.Trim();
        //    UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
        //    // userid = portalUser.UserID.ToString();
        //    string Did = portalUser.District_ID.ToString();
        //    BindDDId(Did, Projectid, RequisitionId, PNID);
        //}

        //protected void btnGet_Click(object sender, EventArgs e)
        //{

        //}


        //Dynamic Grid Binding
        #region DataBinding Events

        public void BindAsstGrid(string UserID, string Did, string Mid, string Vid)
        {
            DataTable dt = new DataTable();
            dt = objbal.Get_HhsConformation(UserID, Did, Mid, ddlVillages.SelectedValue.Trim());
            HhsConfirmationGrid.DataSource = dt;
            HhsConfirmationGrid.DataBind();
        }
        public void BindVillages(string Did, string Mid)
        {
            try
            {
                DataTable dtDist = new DataTable();
                dtDist = objbal.Get_HhsConformation_Villages(Did, Mid);
                if (dtDist.Rows.Count > 0)
                {
                    ddlVillages.DataSource = dtDist;
                    ddlVillages.DataTextField = "VillageName"; //VillageID	VillageName
                    ddlVillages.DataValueField = "VillageID";
                    ddlVillages.DataBind();
                }
                ddlVillages.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "00"));
            }
            catch
            {

            }
        }
        #endregion

        #region BindGridviewEvents
        public void Bindgrid()
        {
            try
            {
                DataTable dtAG = new DataTable();
                dtAG.Columns.AddRange(new DataColumn[7] {

                    new DataColumn("RowNumber"), new DataColumn("Village"),
                    new DataColumn("HHS Id"),new DataColumn("Name"),new DataColumn("Father Name"),new DataColumn("DOB"),
                    new DataColumn("Aaddhar Number"),


                });

                dtAG.Rows.Add("", "", "", "", "", "", "", "");

                HhsConfirmationGrid.DataSource = dtAG;
                HhsConfirmationGrid.DataBind();

            }
            catch (Exception)
            {
                throw;
            }
        }
        private void AddNewRowToGrid()
        {
            int rowIndex = 0;
            // int count = Convert.ToInt32(txtCount.Text.Trim());
            if (ViewState["CurrentTable"] != null)
            {
                DataTable dtCurrentTable = (DataTable)ViewState["CurrentTable"];
                DataRow drCurrentRow = null;
                if (dtCurrentTable.Rows.Count > 0)
                {
                    for (int i = 1; i <= dtCurrentTable.Rows.Count; i++)
                    {
                        //extract the TextBox values  
                        DropDownList ddlVillage = (DropDownList)HhsConfirmationGrid.Rows[rowIndex].Cells[0].FindControl("ddlVillage");
                        TextBox box1 = (TextBox)HhsConfirmationGrid.Rows[rowIndex].Cells[1].FindControl("txtHhsid");
                        TextBox box2 = (TextBox)HhsConfirmationGrid.Rows[rowIndex].Cells[2].FindControl("txtName");
                        TextBox box3 = (TextBox)HhsConfirmationGrid.Rows[rowIndex].Cells[3].FindControl("txtFName");
                        TextBox box4 = (TextBox)HhsConfirmationGrid.Rows[rowIndex].Cells[4].FindControl("txtDob");
                        TextBox box5 = (TextBox)HhsConfirmationGrid.Rows[rowIndex].Cells[5].FindControl("txtAadhaar");
                        drCurrentRow = dtCurrentTable.NewRow();
                        drCurrentRow["RowNumber"] = i + 1;
                        dtCurrentTable.Rows[i - 1]["Village"] = ddlVillage.SelectedItem.Text;
                        dtCurrentTable.Rows[i - 1]["HHS Id"] = box1.Text;
                        dtCurrentTable.Rows[i - 1]["Name"] = box2.Text;
                        dtCurrentTable.Rows[i - 1]["Father Name"] = box3.Text;
                        dtCurrentTable.Rows[i - 1]["DOB"] = box4.Text;
                        dtCurrentTable.Rows[i - 1]["Aaddhar Number"] = box5.Text;
                        // rowIndex++;
                    }
                    dtCurrentTable.Rows.Add(drCurrentRow);
                    ViewState["CurrentTable"] = dtCurrentTable;
                    HhsConfirmationGrid.DataSource = dtCurrentTable;
                    HhsConfirmationGrid.DataBind();
                }
            }
            else
            {
                Response.Write("ViewState is null");
            }
            //Set Previous Data on Postbacks  
            SetPreviousData();
        }
        #endregion

        #region GridviewEvents
        private void SetPreviousData()
        {
            int rowIndex = 0;
            if (ViewState["CurrentTable"] != null)
            {
                DataTable dt = (DataTable)ViewState["CurrentTable"];
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DropDownList ddlVillage = (DropDownList)HhsConfirmationGrid.Rows[rowIndex].Cells[0].FindControl("ddlVillage");
                        TextBox box1 = (TextBox)HhsConfirmationGrid.Rows[rowIndex].Cells[1].FindControl("txtHhsid");
                        TextBox box2 = (TextBox)HhsConfirmationGrid.Rows[rowIndex].Cells[2].FindControl("txtName");
                        TextBox box3 = (TextBox)HhsConfirmationGrid.Rows[rowIndex].Cells[3].FindControl("txtFName");
                        TextBox box4 = (TextBox)HhsConfirmationGrid.Rows[rowIndex].Cells[4].FindControl("txtDob");
                        TextBox box5 = (TextBox)HhsConfirmationGrid.Rows[rowIndex].Cells[5].FindControl("txtAadhaar");
                        ddlVillage.Text = dt.Rows[i]["Village"].ToString();
                        box1.Text = dt.Rows[i]["HHS Id"].ToString();
                        box2.Text = dt.Rows[i]["Name"].ToString();
                        box3.Text = dt.Rows[i]["Father Name"].ToString();
                        box4.Text = dt.Rows[i]["DOB"].ToString();
                        box5.Text = dt.Rows[i]["Aaddhar Number"].ToString();
                        rowIndex++;
                    }
                }
            }
        }
        private void SetInitialRow()
        {

            DataTable dt = new DataTable();
            if (ViewState["CurrentFamilyTable"] != null)
            {
                //dt = ViewState["CurrentFamilyTable"] as DataTable;
                //grdfamilydetails.DataSource = dt;
                //grdfamilydetails.DataBind();
            }

            else
            {

                DataRow dr = null;

                dt.Columns.Add(new DataColumn("RowNumber", typeof(string)));
                dt.Columns.Add(new DataColumn("Village", typeof(string)));
                dt.Columns.Add(new DataColumn("HHS Id", typeof(string)));
                dt.Columns.Add(new DataColumn("Name", typeof(string)));
                dt.Columns.Add(new DataColumn("Father Name", typeof(string)));
                dt.Columns.Add(new DataColumn("DOB", typeof(string)));
                dt.Columns.Add(new DataColumn("Aaddhar Number", typeof(string)));
                dr = dt.NewRow();
                dr["RowNumber"] = 1;
                dr["Village"] = string.Empty;
                dr["HHS Id"] = string.Empty;
                dr["Name"] = string.Empty;
                dr["Father Name"] = string.Empty;
                dr["DOB"] = string.Empty;
                dr["Aaddhar Number"] = string.Empty;
                dt.Rows.Add(dr);

                //Store the DataTable in ViewState  
                ViewState["CurrentTable"] = dt;
                HhsConfirmationGrid.DataSource = dt;
                HhsConfirmationGrid.DataBind();
            }
        }
        #endregion

        #region Postbackevents
        protected void btnGet_Click(object sender, EventArgs e)
        {
            UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
            string userid = portalUser.UserID.ToString();
            string Did = portalUser.District_ID.ToString();
            string Mid = portalUser.Mandal_ID.ToString();
            BindAsstGrid(userid, Did, Mid, ddlVillages.SelectedValue.Trim());
            divRemarks.Visible = true;
        }

        protected void HhsConfirmationGrid_PreRender(object sender, EventArgs e)
        {
            if (HhsConfirmationGrid.Rows.Count > 0)
            {
                HhsConfirmationGrid.UseAccessibleHeader = true;
                HhsConfirmationGrid.HeaderRow.TableSection = TableRowSection.TableHeader;
                HhsConfirmationGrid.FooterRow.TableSection = TableRowSection.TableFooter;

            }
        }

        protected void btnforwardtopa_Click(object sender, EventArgs e)
        {
            try
            {
                UsersBAL balobj = new UsersBAL();
                DataTable result = new DataTable();
                foreach (GridViewRow row in HhsConfirmationGrid.Rows)
                {
                    //checkAll
                    CheckBox CheckBox1 = (CheckBox)row.FindControl("CheckBox1");

                    if (CheckBox1.Checked)
                    {
                        Label lblUid = (Label)row.FindControl("lblUid");
                        Label lblHhid = (Label)row.FindControl("lblHhid");
                        Label lblName = (Label)row.FindControl("lblName");
                        Label lblDob = (Label)row.FindControl("lblDob");
                        // Label lblProjectno = (Label)row.FindControl("lblProjectno");
                        //Label lblRequisitionno = (Label)row.FindControl("lblRequisitionno");
                        //Label lblPnno = (Label)row.FindControl("lblPnno");
                        //Label lblPndate = (Label)row.FindControl("lblPndate");
                        HHS_save_params Hhs_params = new HHS_save_params();
                        Hhs_params.MemberID = "1234";
                        Hhs_params.HHID = lblHhid.Text;
                        Hhs_params.CITIZEN_NAME = lblName.Text;
                        Hhs_params.DOB_DT = lblDob.Text;
                        Hhs_params.UID_NUM = lblUid.Text;
                        Hhs_params.createdby = hnduserId.Value;
                        Hhs_params.Remarks = txtremarks.Text;
                        Hhs_params.districtid = hdnDist.Value;
                        Hhs_params.mandalID = hdnMandal.Value;
                        Hhs_params.villageID = ddlVillages.SelectedItem.Value.Trim();
                        //Hhs_params.Project_ID = lblProjectno.Text;
                        //Hhs_params.Requisition_ID = lblRequisitionno.Text;
                        //Hhs_params.PNID = lblPnno.Text;
                        //Hhs_params.PN_Date = lblPndate.Text;

                        result = balobj.Save_HhsConformation(Hhs_params);
                    }

                }

                if (result != null)
                {
                    if (result.Rows[0]["ID"].ToString() == "1")
                    {
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Saved!','Saved Successfully','success');", true);
                    }
                    else if (result.Rows[0]["ID"].ToString() == "2")
                    {
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Saved!','Fail','success');", true);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Saved!','Fail','success');", true);
                    }
                }

                else
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Saved!','Please Select Atleast One Record','success');", true);
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }



        }

        protected void btnApprove_Click(object sender, EventArgs e)
        {
            Response.Redirect("HhsApprovedBenficiary_V3.aspx");
        }
        #endregion

        protected void checkAll_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox checkAll = (CheckBox)HhsConfirmationGrid.HeaderRow.FindControl("checkAll");
            foreach (GridViewRow row in HhsConfirmationGrid.Rows)
            {
                CheckBox chkrow = (CheckBox)row.FindControl("CheckBox1");
                if (checkAll.Checked == true)
                {
                    checkAll.Checked = true;
                }
                else
                {
                    chkrow.Checked = false;
                }
            }
        }


    }
}
