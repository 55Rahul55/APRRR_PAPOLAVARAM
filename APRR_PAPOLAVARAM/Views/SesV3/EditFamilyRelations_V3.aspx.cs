using BAL;
using DAL;
using APRR_PAPOLAVARAM.Utillities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;

namespace APRR_PAPOLAVARAM.Views.SesV3
{
    public partial class EditFamilyRelations_V3 : System.Web.UI.Page
    {
        sesDropdownBal obj = new sesDropdownBal();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string HHSID = string.Empty;
                if (Session["HouseID"] != null && Session["HouseID"].ToString() != "")
                {
                    HHSID = Session["HouseID"].ToString();
                    Getfamilyrelationsdata(HHSID);
                }
                else
                {
                    Response.Redirect("/APRRPACK/Views/Login.aspx");
                }
            }
        }

      private void Getfamilyrelationsdata(string HouseHoldID)
        {

            DataTable dt = obj.GetFamilyDetailsforEdit(HouseHoldID);
            if (dt.Rows.Count > 0)
            {
                grdfamilyrelations.DataSource = dt;
                grdfamilyrelations.DataBind();
            }
            else
            {
                grdfamilyrelations.DataSource = null;
                grdfamilyrelations.DataBind();
            }


        }
    
        //  FamilymemberID FamilymemberName

        private DataTable familymembersdatatable()
        {
            string HHSID = Session["HouseID"].ToString();
            string memberid = string.Empty;
            string membername = string.Empty;
            DataTable dtfamilymembers = new DataTable();
            dtfamilymembers.Columns.Add("FamilymemberID", typeof(string));
            dtfamilymembers.Columns.Add("FamilymemberName", typeof(string));

            sesDropdownBal obj = new sesDropdownBal();
            DataTable dt = obj.GetFamilyDetailsforEdit(HHSID);
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    memberid = dt.Rows[i]["FamilymemberID"].ToString();
                    membername = dt.Rows[i]["FamilymemberName"].ToString();
                    dtfamilymembers.Rows.Add(memberid, membername);
                }
            }

            return dtfamilymembers;
        }

        protected void grdfamilyrelations_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                DropDownList ddlrelatedto = e.Row.FindControl("ddlrelatedto") as DropDownList;

                ddlrelatedto.DataSource = familymembersdatatable();
                ddlrelatedto.DataValueField = "FamilymemberID";
                ddlrelatedto.DataTextField = "FamilymemberName";
                ddlrelatedto.DataBind();
                ddlrelatedto.Items.Insert(0, new ListItem("Select", "0"));


                string familymemberid = (e.Row.FindControl("lblrelatedto") as Label).Text;
                ddlrelatedto.Items.FindByValue(familymemberid).Selected = true;


                sesDropdownBal obj = new sesDropdownBal();
                DataTable dtrelations = obj.GetRelations();
                DropDownList ddlrelations = e.Row.FindControl("ddlrelations") as DropDownList;

                if (dtrelations.Rows.Count > 0)
                {
                    ddlrelations.DataSource = dtrelations;
                    ddlrelations.DataTextField = "RelationDesc"; // DistID	DistName
                    ddlrelations.DataValueField = "RelationID";
                    ddlrelations.DataBind();
                }

                ddlrelations.Items.Insert(0, new ListItem("select", "0"));

                string relationid = (e.Row.FindControl("lblrelation") as Label).Text;
                ddlrelations.Items.FindByValue(relationid).Selected = true;

            }


        }
       protected void btnsavefamily_Click(object sender, EventArgs e)
        {
            string HHSID = Session["HouseID"].ToString();
            UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];

            DataTable dt = new DataTable();
            dt.Columns.AddRange(new DataColumn[4] { new DataColumn("HHSID"), new DataColumn("SubFamilyheadRowID"), new DataColumn("RelationID"), new DataColumn("Relationto_SESRowID") });

            foreach (GridViewRow dr in grdfamilyrelations.Rows)
            {
                DropDownList ddlrelatedto = (DropDownList)dr.FindControl("ddlrelatedto");
                DropDownList ddlrelations = (DropDownList)dr.FindControl("ddlrelations");
                Label lblfamheadid = (Label)dr.FindControl("lblfamheadid");
                dt.Rows.Add(HHSID, ddlrelatedto.SelectedValue, ddlrelations.SelectedValue, lblfamheadid.Text);

            }

            DataTable dtsave = obj.FamilyDetails_Insert(dt, portalUser.UserID);
            if (dtsave.Rows[0]["ID"].ToString() == "1")
            {
                string HouseHoldID = Session["HouseID"].ToString();
                Getfamilyrelationsdata(HouseHoldID);
                ScriptManager.RegisterStartupScript(this, typeof(Page), "script", "alert('Update Successful!')", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, typeof(Page), "script", "alert('Update Failed!')", true);
                return;
            }

        }
        protected void btnback_Click(object sender, EventArgs e)
        {
            string HHSID = Session["HouseID"].ToString();
            Response.Redirect("HHSfamilyConformation_V3.aspx?" + QStringEncDecrypt.Encrypt("HHSID=" + HHSID));
        }
    }
}