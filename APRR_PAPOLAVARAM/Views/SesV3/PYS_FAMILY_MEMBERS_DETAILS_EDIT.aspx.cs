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
    public partial class PYS_FAMILY_MEMBERS_DETAILS_EDIT : System.Web.UI.Page
    {
        sesDropdownBal objbal = new sesDropdownBal();
        protected void Page_Load(object sender, EventArgs e)
        {
            string HHSID = "";
            if (!IsPostBack)
            {
                if (Session["HouseID"] != null && Session["HouseID"].ToString() != "")
                {
                    HHSID = Session["HouseID"].ToString();
                    hdnHHSID.Value = HHSID;
                    lblhhsid.Text = HHSID;
                    BindHead(hdnHHSID.Value);
                    divSave.Visible = false;
                }
                else
                {
                    Response.Redirect("/APRRPACK/Views/Login.aspx");
                }
            }
        }
        #region DataBinding
        //for binding family member list(family head)
        public void BindHead(string HHSID)
        {
            try
            {
                DataTable dtfamilymembers = new DataTable();
                dtfamilymembers = objbal.GetFamilyMember(HHSID);
                if (dtfamilymembers.Rows.Count > 0)
                {
                    ddlhead.DataSource = dtfamilymembers;
                    ddlhead.DataTextField = "NAME";
                    ddlhead.DataValueField = "FamilymemberID";
                    ddlhead.DataBind();
                }
                //for (int i = 0; i < ddlhead.Items.Count; i++)
                //{
                //    ListItem item = ddlhead.Items[i];
                //    item.Attributes["Age"] = dtfamilymembers.Rows[i]["Age as on PN Date"].ToString();
                //}
                ddlhead.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "00"));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region gridevents
        // for adding rows to grid
        protected void headsavegrid_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "AddRow")
            {
                int rowindex = Convert.ToInt32(e.CommandArgument);
                string HeadMemberId = (headsavegrid.Rows[rowindex].FindControl("hdnheadofthefamily") as HiddenField).Value;
                string ddlRelation = (headsavegrid.Rows[rowindex].FindControl("ddlRelation") as DropDownList).SelectedValue;
                string ddlMemberID = (headsavegrid.Rows[rowindex].FindControl("ddlrelationmember") as DropDownList).SelectedValue;
                string HeadMemberName = (headsavegrid.Rows[rowindex].FindControl("lblheadoffamily") as Label).Text;
                string ddlRelationName = (headsavegrid.Rows[rowindex].FindControl("ddlRelation") as DropDownList).SelectedItem.Text;
                string ddlMemberIDName = (headsavegrid.Rows[rowindex].FindControl("ddlrelationmember") as DropDownList).SelectedItem.Text;
                if (ddlRelation == "00")
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "EmptyNumberAlert", "Message('Error','Please Select Relation.','error');", true);
                    return;
                }

                else if (ddlMemberID == "Select")
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "EmptyNumberAlert", "Message('Error','Please Select  Member.','error');", true);
                    return;
                }
                else
                {
                    DataTable dt = new DataTable();
                    dt.Columns.Add("FamilyMember");
                    dt.Columns.Add("FamilyMemberValue");
                    dt.Columns.Add("Relation");
                    dt.Columns.Add("RelationValue");
                    dt.Columns.Add("RelationtoFamilyMember");
                    dt.Columns.Add("RelationtoFamilyMemberValue");

                    for (int row = 0; row < familydeteditgrid.Rows.Count; row++)
                    {
                        DataRow dr = dt.NewRow();

                        dr[0] = (familydeteditgrid.Rows[row].FindControl("lblFamilyMemberText") as Label).Text;
                        dr[1] = (familydeteditgrid.Rows[row].FindControl("hdnFamilyMember") as HiddenField).Value;
                        dr[2] = (familydeteditgrid.Rows[row].FindControl("lblRelationText") as Label).Text;
                        dr[3] = (familydeteditgrid.Rows[row].FindControl("hdnRelation") as HiddenField).Value;
                        dr[4] = (familydeteditgrid.Rows[row].FindControl("lblRelationtoMemberText") as Label).Text;
                        dr[5] = (familydeteditgrid.Rows[row].FindControl("hdnRelationtoMember") as HiddenField).Value;
                            dt.Rows.Add(dr);
                    }
                    hdnHeadList.Value += ddlMemberID + ",";
                    dt.Rows.Add(HeadMemberName, HeadMemberId, ddlRelationName, ddlRelation, ddlMemberIDName, ddlMemberID);
                    familydeteditgrid.DataSource = dt;
                    familydeteditgrid.DataBind();

                    //remove items in members dropdown which are in grid
                    foreach (GridViewRow row in headsavegrid.Rows)
                    {
                        DropDownList ddlsRelation = row.FindControl("ddlrelationmember") as DropDownList;
                        ListItem MemberitemToRemove = ddlsRelation.Items.FindByValue(ddlMemberID);
                        if (MemberitemToRemove != null)
                        {
                            ddlsRelation.Items.Remove(MemberitemToRemove);
                        }
                    }
                    DropDownList ddlrelationtoMember = headsavegrid.Rows[rowindex].FindControl("ddlrelationmember") as DropDownList;
                    ddlrelationtoMember.Items.Remove(ddlrelationtoMember.Items.FindByValue(ddlrelationtoMember.SelectedItem.Text));
                    ddlhead.SelectedValue = "00";
                }

            }

            if (e.CommandName == "Deletehead")
            {
                int rowindex = Convert.ToInt32(e.CommandArgument);
                DataTable dt = new DataTable();
                dt.Columns.Add("headoffamily");
                dt.Columns.Add("headoffamilyValue");
                for (int row = 0; row < headsavegrid.Rows.Count; row++)
                {
                    if (row != rowindex)
                    {
                        DataRow dr = dt.NewRow();
                        dr[0] = (headsavegrid.Rows[row].FindControl("lblheadoffamily") as Label).Text;
                        dr[1] = (headsavegrid.Rows[row].FindControl("hdnheadofthefamily") as HiddenField).Value;
                        dt.Rows.Add(dr);
                    }
                    else
                    {
                        string memberId = (headsavegrid.Rows[row].FindControl("hdnheadofthefamily") as HiddenField).Value;
                        hdnHeadList.Value = hdnHeadList.Value.Replace(memberId + ",", "");
                    }
                }
                headsavegrid.DataSource = dt;
                headsavegrid.DataBind();
            }


        }

        //for removing and binding dropdownlists
        protected void headsavegrid_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                sesDropdownBal obj = new sesDropdownBal();
                DropDownList ddlRelation = (e.Row.FindControl("ddlRelation") as DropDownList);
                ddlRelation.Items.Clear();
                // Relation Binding 
                try
                {
                    DataTable dtfamilyrelations = new DataTable();
                    dtfamilyrelations = objbal.GetRelationsdetailsedit();
                    if (dtfamilyrelations.Rows.Count > 0)
                    {
                        ddlRelation.DataSource = dtfamilyrelations;
                        ddlRelation.DataTextField = "RelationDesc";
                        ddlRelation.DataValueField = "RelationID";
                        ddlRelation.DataBind();
                    }
                    ddlRelation.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "00"));
                }

                catch (Exception ex)
                {
                    throw ex;
                }

                // Family Members binding
                DropDownList ddlrelationmember = (e.Row.FindControl("ddlrelationmember") as DropDownList);
                DataTable dtfamilymembers = new DataTable();
                dtfamilymembers = objbal.GetFamilyMember(hdnHHSID.Value);
                if (dtfamilymembers.Rows.Count > 0)
                {
                    ddlrelationmember.DataSource = dtfamilymembers;
                    ddlrelationmember.DataTextField = "NAME";
                    ddlrelationmember.DataValueField = "FamilymemberID";
                    ddlrelationmember.DataBind();
                }
                ddlrelationmember.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "00"));
                // get the head of the family value.
                string getvalue = (e.Row.FindControl("lblheadoffamily") as Label).Text;
                // Get the row from dtFamilymembers having the ddlFam selected valaue
                DataRow drrow = dtfamilymembers.AsEnumerable().SingleOrDefault(r => r.Field<string>("NAME") == getvalue);
                //from the above fetched row get the don and married status and bind to hdn fields.
                if (drrow != null)
                {

                    hdnMarriedStatus.Value = drrow["MARRIED_STATUS"].ToString();
                }
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    var familyhead = e.Row.FindControl("lblheadoffamily") as Label;
                    var relation = e.Row.FindControl("ddlRelation") as DropDownList;
                    var relationmember = e.Row.FindControl("ddlrelationmember") as DropDownList;
                    var addbutton = e.Row.Cells[e.Row.Cells.Count - 2].Controls[0] as Button;
                    var deletebutton = e.Row.Cells[e.Row.Cells.Count - 1].Controls[0] as Button;
                    if (hdnMarriedStatus.Value.ToLower() != "no")
                    {
                        familyhead.Enabled = true;
                        relation.Enabled = true;
                        relationmember.Enabled = true;
                        addbutton.Enabled = true;
                        deletebutton.Enabled = true;
                    }
                    else
                    {
                        familyhead.Enabled = false;
                        relation.Enabled = false;
                        relationmember.Enabled = false;
                        addbutton.Enabled = false;
                        deletebutton.Enabled = true;
                    }
                }
                string[] selectdMembers = hdnHeadList.Value.Split(',');
                for (int i = 0; i < selectdMembers.Length - 1; i++)
                {
                    ListItem MemberitemToRemove = ddlrelationmember.Items.FindByValue(selectdMembers[i]);
                    if (MemberitemToRemove != null)
                    {
                        ddlrelationmember.Items.Remove(MemberitemToRemove);
                    }
                }
                divSave.Visible = true;
            }
        }

        //Delete rows in second grid
        protected void familydeteditgrid_RowCommand1(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "DeleteRow")
            {
                int rowindex = Convert.ToInt32(e.CommandArgument);
                //remove items in members dropdown which are in grid
                foreach (GridViewRow row in headsavegrid.Rows)
                {
                    DropDownList ddlsRelation = row.FindControl("ddlrelationmember") as DropDownList;
                    string memberId = (familydeteditgrid.Rows[rowindex].FindControl("hdnRelationtoMember") as HiddenField).Value;
                    string memberName = (familydeteditgrid.Rows[rowindex].FindControl("lblRelationtoMemberText") as Label).Text;
                    ddlsRelation.Items.Insert(1, new System.Web.UI.WebControls.ListItem(memberName, memberId));
                    hdnHeadList.Value = hdnHeadList.Value.Replace(memberId + ",", "");
                }
                DataTable dt = new DataTable();
                dt.Columns.Add("FamilyMember");
                dt.Columns.Add("FamilyMemberValue");
                dt.Columns.Add("Relation");
                dt.Columns.Add("RelationValue");
                dt.Columns.Add("RelationtoFamilyMember");
                dt.Columns.Add("RelationtoFamilyMemberValue");
                for (int row = 0; row < familydeteditgrid.Rows.Count; row++)
                {
                    if (row != rowindex)
                    {
                        DataRow dr = dt.NewRow();
                        dr[0] = (familydeteditgrid.Rows[row].FindControl("lblFamilyMemberText") as Label).Text;
                        dr[1] = (familydeteditgrid.Rows[row].FindControl("hdnFamilyMember") as HiddenField).Value;
                        dr[2] = (familydeteditgrid.Rows[row].FindControl("lblRelationText") as Label).Text;
                        dr[3] = (familydeteditgrid.Rows[row].FindControl("hdnRelation") as HiddenField).Value;
                        dr[4] = (familydeteditgrid.Rows[row].FindControl("lblRelationtoMemberText") as Label).Text;
                        dr[5] = (familydeteditgrid.Rows[row].FindControl("hdnRelationtoMember") as HiddenField).Value;
                        dt.Rows.Add(dr);
                    }
                }
                familydeteditgrid.DataSource = dt;
                familydeteditgrid.DataBind();
            }
        }

        #endregion

        #region Postback events
        //redirect to HHS Family Conformation
        protected void btnback_Click(object sender, EventArgs e)
        {
            string hhsid = Session["HouseID"].ToString();
            Response.Redirect("HHSfamilyConformation_V3.aspx?" + QStringEncDecrypt.Encrypt("HHSID=" + hhsid));
        }
        //db save button
        protected void btnsave_Click(object sender, EventArgs e)
        {
            try
            {
                //if (familydeteditgrid.Rows.Count == 0)
                //{
                //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "EmptyNumberAlert", "Message('Error','Please Add  Family Member Details.','error');", true);
                //    return;

                //}
                List<FamilyRelationTable_Params> objMemberList = new List<FamilyRelationTable_Params>();

                foreach (GridViewRow row in familydeteditgrid.Rows)
                {
                    FamilyRelationTable_Params objParam = new FamilyRelationTable_Params();
                    objParam.HHSID = hdnHHSID.Value;
                    objParam.SubFamilyHeadRowID = (row.FindControl("hdnFamilyMember") as HiddenField).Value;
                    objParam.RelationID = (row.FindControl("hdnRelation") as HiddenField).Value;
                    objParam.Relationto_SESRowID = (row.FindControl("hdnRelationtoMember") as HiddenField).Value;
                    objMemberList.Add(objParam);

                }

                foreach (GridViewRow row in headsavegrid.Rows)
                {
                    FamilyRelationTable_Params objheadParam = new FamilyRelationTable_Params();
                    objheadParam.HHSID = hdnHHSID.Value;
                    objheadParam.SubFamilyHeadRowID = (row.FindControl("hdnheadofthefamily") as HiddenField).Value;
                    objheadParam.RelationID = "18";
                    objheadParam.Relationto_SESRowID = (row.FindControl("hdnheadofthefamily") as HiddenField).Value;
                    objMemberList.Add(objheadParam);

                }

                if (objMemberList.Count > 0)
                {
                    UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
                    string Json = Newtonsoft.Json.JsonConvert.SerializeObject(objMemberList);
                    DataTable dt = Newtonsoft.Json.JsonConvert.DeserializeObject<System.Data.DataTable>(Json);
                    int res = objbal.Insert_FamilyMembers_SES(dt, portalUser.UserID);
                    if (res > 0)
                    {
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success','Data Submitted Successfully','success');", true);
                    }

                }

            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
        //head save
        protected void btnheadsave_Click(object sender, EventArgs e)
        {

            if (ddlhead.SelectedValue == "00")
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "EmptyNumberAlert", "Message('Error','Please Select Head of the Family.','error');", true);
                return;
            }
            if (ddlhead.SelectedValue != "")
            {
                bool isduplicate = false; // check for member exists or not              
                foreach (string memberid in hdnHeadList.Value.Split(','))
                {
                    if (ddlhead.SelectedItem.Value == memberid)
                    {
                        isduplicate = true;
                        break;
                    }
                }
                if (isduplicate)
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "EmptyNumberAlert", "Message('Error','Already Exists.','error');", true);
                    return;
                }
                else
                {
                    //binding head of the family to grid
                    DataTable dt = new DataTable();
                    dt.Columns.Add("headoffamily");
                    dt.Columns.Add("headoffamilyValue");
                    for (int row = 0; row < headsavegrid.Rows.Count; row++)
                    {
                        DataRow dr = dt.NewRow();
                        dr[0] = (headsavegrid.Rows[row].FindControl("lblheadoffamily") as Label).Text;
                        dr[1] = (headsavegrid.Rows[row].FindControl("hdnheadofthefamily") as HiddenField).Value;
                        dt.Rows.Add(dr);
                    }


                    hdnHeadList.Value += ddlhead.SelectedItem.Value + ",";//storing the selected values list in hidden field
                    dt.Rows.Add(ddlhead.SelectedItem.Text, ddlhead.SelectedItem.Value);
                    headsavegrid.DataSource = dt;
                    headsavegrid.DataBind();
                }
            }
        }
        #endregion     
    }
}


