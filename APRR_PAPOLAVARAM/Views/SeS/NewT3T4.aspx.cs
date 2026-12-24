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

namespace APRR_PAPOLAVARAM.Views.SeS
{
    public partial class NewT3T4 : System.Web.UI.Page
    {
        sesDropdownBal obj = new sesDropdownBal();
        protected void Page_Load(object sender, EventArgs e)
        {
            BindDistrcts();
        }
        protected void btnsubmit_Click(object sender, EventArgs e)
        {

            if (ViewState["TempData"] == null)
            {
                DataTable dataRR = new DataTable();
                dataRR.Columns.AddRange(new DataColumn[5] { new DataColumn("Remarks"), new DataColumn("OfficerName"), new DataColumn("OfficerDesignation"),new DataColumn("District"),new DataColumn("Mandal")});
                ViewState["TempData"] = dataRR;
            }
            DataTable dt1 = (DataTable)ViewState["TempData"];
            dt1.Rows.Add(txtremarks.Text, txtofficername.Text, txtofficerdesignation.Text,ddldistricts.SelectedItem.Text,ddlmandal.SelectedItem.Text);
            Gvremarks.DataSource = dt1;
            Gvremarks.DataBind();
            clear();

        }

        // Record  Delete code for Dynamically Based on RowIndex
        protected void btndelete_Click(object sender, EventArgs e)
        {

            GridViewRow row = (GridViewRow)((Button)sender).NamingContainer;
            DataTable dtdelete = ViewState["TempData"] as DataTable;
            dtdelete.Rows.RemoveAt(row.RowIndex);
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success','Deleted Successfully','success');", true);
            Gvremarks.DataSource = dtdelete;
            Gvremarks.DataBind();
            //ViewState["RemainData"] = dtdelete;
            //Gvremarks.DataSource = ViewState["RemainData"];
            //Gvremarks.DataBind();
        }

        protected void Gvremarks_PreRender(object sender, EventArgs e)
        {
            if (Gvremarks.Rows.Count > 0)
            {
                Gvremarks.UseAccessibleHeader = true;
                Gvremarks.HeaderRow.TableSection = TableRowSection.TableHeader;
                Gvremarks.FooterRow.TableSection = TableRowSection.TableFooter;

            }
        }
        public void clear()
        {
            txtremarks.Text = "";
            txtofficername.Text = "";
            txtofficerdesignation.Text = "";
        }
        public void BindDistrcts()
        {
            DataTable dt = new DataTable();
            try
            {
                dt = obj.Get_DistrictMaster();
                if (dt.Rows.Count > 0)
                {
                    ddldistricts.DataSource = dt;
                    ddldistricts.DataTextField = "DistName";
                    ddldistricts.DataValueField = "DistID";
                    ddldistricts.DataBind();

                }
                ddldistricts.Items.Insert(0, new ListItem("---Select---", ""));

            }
            catch (Exception ex)
            {
                throw ex;
            }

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

        protected void Gvremarks_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName == "pdfpafupdate")
                {


                    GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
                    string tid = e.CommandArgument.ToString();
                   // LinkButton pdfid = (row.FindControl("lblPDFID") as LinkButton);
                    Response.Redirect("~/Views/SeS/JTable.aspx?" + QStringEncDecrypt.Encrypt("HHSID=" + tid));
                }

            }
            catch(Exception ex)
            {
                throw ex;
            }
           
        }
    }
}
