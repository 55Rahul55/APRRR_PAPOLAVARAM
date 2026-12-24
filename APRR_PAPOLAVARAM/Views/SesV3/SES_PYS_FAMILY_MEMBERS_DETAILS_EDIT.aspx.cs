using BAL;
using DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace APRR_PAPOLAVARAM.Views.SesV3
{
    public partial class SES_PYS_FAMILY_MEMBERS_DETAILS_EDIT : System.Web.UI.Page
    {
        sesDropdownBal objbal = new sesDropdownBal();

        protected void Page_Load(object sender, EventArgs e)
        {
            string HHSID = "HH69302553742520200220114023710";
            hdnHHSID.Value = HHSID;
         
            if (!IsPostBack)
            {
                BindRelations();
                BindRelationToMember(hdnHHSID.Value);
                BindFamilyMembers(hdnHHSID.Value);

            }

        }

        public void BindFamilyMembers(string HHSID)
        {

            try
            {
                DataTable dtfamilymembers = new DataTable();
                dtfamilymembers = objbal.GetFamilyMember(HHSID);
                if (dtfamilymembers.Rows.Count > 0)
                {

                    // binding the details to gridview
                    gdvFamilyDetails.DataSource = dtfamilymembers;
                    gdvFamilyDetails.DataBind();

                    ddlFam.DataSource = dtfamilymembers;
                    ddlFam.DataTextField = "NAME";
                    ddlFam.DataValueField = "FamilymemberID";
                    ddlFam.DataBind();
                }
                ddlFam.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "00"));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public void BindRelationToMember(string HHSID)
        {

            try
            {
                DataTable dtfamilymembers = new DataTable();
                dtfamilymembers = objbal.GetFamilyMember(HHSID);
                if (dtfamilymembers.Rows.Count > 0)
                {
                    ddlrelationtomember.DataSource = dtfamilymembers;
                    ddlrelationtomember.DataTextField = "NAME";
                    ddlrelationtomember.DataValueField = "FamilymemberID";
                    ddlrelationtomember.DataBind();
                }
                ddlrelationtomember.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "00"));

                // get the ddlFam selected value.

                string getvalue = ddlFam.SelectedValue;
                // Get the row from dtFamilymembers having the ddlFam selected valaue
                DataRow drrow = dtfamilymembers.AsEnumerable().SingleOrDefault(r => r.Field<string>("FamilymemberID") == getvalue);

                //from the above fetched row get the don and married status and bind to hdn fields.
                if (drrow != null)
                {
                    hdnDOB.Value = drrow["DATEOFBIRTH"].ToString();
                    hdnMarriedStatus.Value = drrow["MARRIED_STATUS"].ToString();
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void BindRelations()
        {
            try
            {
                DataTable dtfamilyrelations = new DataTable();
                dtfamilyrelations = objbal.GetRelationsdetailsedit();
                if (dtfamilyrelations.Rows.Count > 0)
                {
                    ddlRel.DataSource = dtfamilyrelations;
                    ddlRel.DataTextField = "RelationDesc"; //SachivalayamID SachivalayamName
                    ddlRel.DataValueField = "RelationID";
                    ddlRel.DataBind();
                }
                ddlRel.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "00"));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void btnadd_Click(object sender, EventArgs e)
        {
            if (ddlFam.SelectedValue == "00")
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "EmptyNumberAlert", "Message('Error','Please Select Family Member.','error');", true);
                return;
            }
            if (ddlRel.SelectedValue == "00")
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "EmptyNumberAlert", "Message('Error','Please Select Relation.','error');", true);
                return;
            }

            if (ddlrelationtomember.SelectedValue == "00")
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "EmptyNumberAlert", "Message('Error','Please Select Relation to Member.','error');", true);
                return;
            }


            if (ddlFam.SelectedValue != "" && ddlRel.SelectedValue != "" && ddlrelationtomember.SelectedValue != "")
            {
                bool isduplicate = false; // check for duplicate aadhar
                for (int row = 0; row < familydeteditgrid.Rows.Count; row++)
                {
                    if (ddlFam.SelectedItem.Value == (familydeteditgrid.Rows[row].FindControl("hdnFamilyMember") as HiddenField).Value && ddlRel.SelectedItem.Value == (familydeteditgrid.Rows[row].FindControl("hdnRelation") as HiddenField).Value && ddlrelationtomember.SelectedItem.Value == (familydeteditgrid.Rows[row].FindControl("hdnRelationtoMember") as HiddenField).Value)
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
                    string isSelf = "";
                    DataTable dt = new DataTable();
                    dt.Columns.Add("FamilyMember");
                    dt.Columns.Add("FamilyMemberValue");
                    dt.Columns.Add("Relation");
                    dt.Columns.Add("RelationValue");
                    dt.Columns.Add("RelationtoFamilyMember");
                    dt.Columns.Add("RelationtoFamilyMemberValue");
                    dt.Columns.Add("ISSelf");

                    for (int row = 0; row < familydeteditgrid.Rows.Count; row++)
                    {
                        DataRow dr = dt.NewRow();

                        dr[0] = (familydeteditgrid.Rows[row].FindControl("lblFamilyMemberText") as Label).Text;
                        dr[1] = (familydeteditgrid.Rows[row].FindControl("hdnFamilyMember") as HiddenField).Value;
                        dr[2] = (familydeteditgrid.Rows[row].FindControl("lblRelationText") as Label).Text;
                        dr[3] = (familydeteditgrid.Rows[row].FindControl("hdnRelation") as HiddenField).Value;
                        dr[4] = (familydeteditgrid.Rows[row].FindControl("lblRelationtoMemberText") as Label).Text;
                        dr[5] = (familydeteditgrid.Rows[row].FindControl("hdnRelationtoMember") as HiddenField).Value;
                        dr[6] = (familydeteditgrid.Rows[row].FindControl("hdnselfstatus") as HiddenField).Value;

                        dt.Rows.Add(dr);
                    }

                    // logincal functionality 

                    //case1
                    // age caluclaton
                    DateTime age = DateTime.ParseExact(hdnDOB.Value.Split(' ')[0], "dd-MM-yyyy", CultureInfo.InvariantCulture);
                    DateTime currentdate = DateTime.Now;
                    int yeardiff = currentdate.Year - age.Year;
                    if (currentdate.Month < age.Month || (currentdate.Month == age.Month && currentdate.Day < age.Day))
                    {
                        yeardiff--;  //ISSelf
                    }


                    isSelf = (hdnMarriedStatus.Value.ToLower() == "yes" && yeardiff > 18) ? "YES" : "NO";
                    if (hdnMarriedStatus.Value.ToLower() == "yes" && yeardiff > 18)
                        dt.Rows.Add(ddlFam.SelectedItem.Text, ddlFam.SelectedItem.Value, ddlRel.SelectedItem.Text, ddlRel.SelectedItem.Value, ddlrelationtomember.SelectedItem.Text, ddlrelationtomember.SelectedItem.Value, "YES");
                    else if (hdnMarriedStatus.Value.ToLower() == "yes" && yeardiff < 18)
                        dt.Rows.Add(ddlrelationtomember.SelectedItem.Text, ddlrelationtomember.SelectedItem.Value, ddlRel.SelectedItem.Text, ddlRel.SelectedItem.Value, ddlFam.SelectedItem.Text, ddlFam.SelectedItem.Value, "NO");
                    else
                        dt.Rows.Add(ddlFam.SelectedItem.Text, ddlFam.SelectedItem.Value, ddlRel.SelectedItem.Text, ddlRel.SelectedItem.Value, ddlrelationtomember.SelectedItem.Text, ddlrelationtomember.SelectedItem.Value, "NO");


                    familydeteditgrid.DataSource = dt;
                    familydeteditgrid.DataBind();
                    ddlFam.SelectedValue = "00";
                    ddlRel.SelectedValue = "00";
                    ddlrelationtomember.SelectedValue = "00";
                }
            }
        }

        protected void familydeteditgrid_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "DeleteRow")
            {
                int rowindex = Convert.ToInt32(e.CommandArgument);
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

        protected void ddlFam_SelectedIndexChanged(object sender, EventArgs e)
        {
            //BindRelation(hdnHHSID.Value);
            string selectedValue = ddlFam.SelectedValue;
            BindRelationToMember(hdnHHSID.Value);
            ddlrelationtomember.Items.Remove(ddlrelationtomember.Items.FindByValue(selectedValue));
        }

        protected void btnsave_Click(object sender, EventArgs e)
        {
            try
            {
                if (familydeteditgrid.Rows.Count == 0)
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "EmptyNumberAlert", "Message('Error','Please Add  Family Member Details.','error');", true);
                    return;

                }
                else if (gdvFamilyDetails.Rows.Count != familydeteditgrid.Rows.Count)
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "EmptyNumberAlert", "Message('Error','Family member count must match exactly to the exisitng family member count','error');", true);
                    return;
                }
                else
                {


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

                    if (objMemberList.Count > 0)
                    {
                        UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
                        string Json = Newtonsoft.Json.JsonConvert.SerializeObject(objMemberList);
                        DataTable dt = Newtonsoft.Json.JsonConvert.DeserializeObject<System.Data.DataTable>(Json);
                        
                      
                        int res = 1; // objbal.Insert_FamilyMembers_SES(dt, portalUser.UserID);
                        if (res > 0)
                        {
                            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success','Data Submitted Successfully','success');", true);
                        }

                    }

                }

            }
            catch (Exception ex)
            {
                throw ex;
            }

            //familydeteditgrid.DataSource = null;
            //familydeteditgrid.DataBind();

        }



    }
}