using BAL;
using DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace APRR_PAPOLAVARAM.Views.SesV3
{
    public partial class TableSixEstimatesforRR : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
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
                        //string habitationid = "";
                        if (portalUser != null)
                        {
                            userId = portalUser.UserID.ToString();
                        }
                        Get_Districts();
                        bindData();
                    }
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
        }
        sesDropdownBal obj = new sesDropdownBal();
        public void Get_Districts()
        {
            DataTable dtDistricts = new DataTable();
            try
            {
                dtDistricts = obj.Get_DistrictMaster();
                if (dtDistricts.Rows.Count > 0)
                {
                    ddlDist.DataSource = dtDistricts;
                    ddlDist.DataTextField = "DistName";
                    ddlDist.DataValueField = "DistID";
                    ddlDist.DataBind();
                }
                ddlDist.Items.Insert(0, new ListItem("--Select--", ""));
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
        }

        public void Get_Mandals()
        {
            DataTable dtMandals = new DataTable();
            try
            {
                ddlMandal.Items.Clear();
                ddlHabitation.Items.Clear();
                dtMandals = obj.Get_MandalMaster(ddlDist.SelectedValue.ToString());
                if (dtMandals.Rows.Count > 0)
                {
                    ddlMandal.DataSource = dtMandals;
                    ddlMandal.DataTextField = "MandalName";
                    ddlMandal.DataValueField = "MandalID";
                    ddlMandal.DataBind();
                }
                ddlMandal.Items.Insert(0, new ListItem("--Select--", ""));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public void Get_Villages()
        {
            DataTable dtvillages = new DataTable();
            try
            {
                ddlHabitation.Items.Clear();
                dtvillages = obj.Get_Habitation(ddlDist.SelectedValue.ToString(), ddlMandal.SelectedValue.ToString());
                if (dtvillages.Rows.Count > 0)
                {
                    ddlHabitation.DataSource = dtvillages;
                    ddlHabitation.DataTextField = "HABITATION_NAME";
                    ddlHabitation.DataValueField = "HABITATION_ID";
                    ddlHabitation.DataBind();
                }
                ddlHabitation.Items.Insert(0, new ListItem("---Select---", ""));

            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        protected void ddlDist_SelectedIndexChanged(object sender, EventArgs e)
        {
            Get_Mandals();
        }

        protected void ddlMandal_SelectedIndexChanged(object sender, EventArgs e)
        {
            Get_Villages();
        }

        protected void btnsave_Click(object sender, EventArgs e)
        {
            UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
            string DID = ddlDist.SelectedItem.Value.Trim();
            string MID = ddlMandal.SelectedValue.Trim();
            string HID = ddlHabitation.SelectedValue.Trim();
            decimal ConstructionOfHousing = Convert.ToDecimal(txtHousing.Text.Trim());
            decimal Taxes_and_Provisions = Convert.ToDecimal(txtaxes.Text.Trim());
            string Remarks = txtremarks.Text.Trim();
            string CreatedBy = portalUser.UserID.ToString();
            DataTable dtres = obj.Insert_LandRequirementforRR_Table6(DID, MID, HID, ConstructionOfHousing, Taxes_and_Provisions, Remarks, CreatedBy);
            if (dtres.Rows[0]["ID"].ToString() == "1")
            {
                //ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Saved!','Saved Successfully','success');", true);

                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", @"Swal.fire({
                            title: 'Success!',
                            text: 'Data Submitted Successfully',
                            icon: 'success'

                        }).then((value) => {
                            window.location ='/APRRPACK/Views/SesV3/TableSixEstimatesforRR.aspx';
                        });", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Failed!','Data Insertion Failed!','error');", true);
            }

        }

    

        public void bindData()
        {
            try
            {

                UsersBAL obj = new UsersBAL();
                UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
                string User_ID = portalUser.UserID;

                DataTable Taggedata = obj.Get_FormXI();
                if (Taggedata.Rows.Count > 0)
                {
                    // txtloomno.Text = Taggedno.Rows[0]["GEO_TaggedLoomNo"].ToString();

                    grdDetails.DataSource = Taggedata;
                    grdDetails.DataBind();
                    grdDetails.HeaderRow.TableSection = TableRowSection.TableHeader;
                    grdDetails.FooterRow.TableSection = TableRowSection.TableFooter;
                }
                else
                {
                    DataTable dt = new DataTable();
                    grdDetails.DataSource = dt;
                    grdDetails.DataBind();
                    grdDetails.HeaderRow.TableSection = TableRowSection.TableHeader;
                    grdDetails.FooterRow.TableSection = TableRowSection.TableFooter;

                    //ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error !','No Data Found !','error');", true);
                    //return;

                }

               

            }
            catch (Exception)
            {

                throw;
            }
        }

      
        decimal ConstructionOfHousingAmount = 0;
        decimal TaxesandProvisions = 0;
        //ConstructioOfHousing_Amount
        protected void grdDetails_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    ConstructionOfHousingAmount += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "ConstructionOfHousing_Amount"));
                    TaxesandProvisions += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "Taxes_and_Provisions")); 
                   

                }
                if (e.Row.RowType == DataControlRowType.Footer)
                {
                   
                    Label HOUCON = (Label)e.Row.FindControl("lblhouseCon");
                    Label TAXS = (Label)e.Row.FindControl("lbltaxs");

                   
                    HOUCON.Text = ConstructionOfHousingAmount.ToString();
                    TAXS.Text = TaxesandProvisions.ToString();
                   

                }
            }
            catch (Exception Ex)
            {

                throw Ex;
            }
        }

        protected void BtnDBDelete_Click(object sender, EventArgs e)
        {
            //try
            //{
            //    // UsersBAL obj = new UsersBAL();
            //    UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
            //    string User_ID = portalUser.UserID;

            //    GridViewRow row = (GridViewRow)((LinkButton)sender).NamingContainer;
            //    // int IDK = Convert.ToInt32((row.FindControl("lblIDK") as Label).Text);
            //    string DistID = ((row.FindControl("District_ID") as Label).Text);
            //    string MandalID = ((row.FindControl("Mandal_ID") as Label).Text);
            //    string HabitationID = ((row.FindControl("Habitation_ID") as Label).Text);

            //    DataTable dtres = obj.Delete_LandRequirementforRR_Table6();
            //    if (dtres.Rows[0]["ID"].ToString() == "1")
            //    {


            //        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", @"Swal.fire({
            //                title: 'Deleted!',
            //                text: 'Deleted Successfully',
            //                icon: 'success'

            //            }).then((value) => {
            //                window.location ='/APRRPACK/Views/SesV3/TableSixEstimatesforRR.aspx';
            //            });", true);

            //        return;

            //    }
            //    else
            //    {
            //        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Failed!','Data Deletion Failed!','error');", true);
            //    }

            //}
            //catch (Exception ex)
            //{

            //    throw ex;
            //}
        }

        protected void grdDetails_PreRender(object sender, EventArgs e)
        {
            if (grdDetails.Rows.Count > 0)
            {
                grdDetails.UseAccessibleHeader = true;
                grdDetails.HeaderRow.TableSection = TableRowSection.TableHeader;
                grdDetails.FooterRow.TableSection = TableRowSection.TableFooter;
            }
        }
    }
}