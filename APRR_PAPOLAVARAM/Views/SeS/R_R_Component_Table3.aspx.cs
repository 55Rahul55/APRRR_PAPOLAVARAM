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
    public partial class R_R_Component_Table3 : System.Web.UI.Page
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
                    Response.Redirect("/APRR_PAPOLAVARAM/Views/Login.aspx");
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
                        Get_RRComponent();
                        Get_ColonyDetails(userId);
                        gridtabledata.Visible = false;
                    }
                }
            }
            catch (Exception)
            {

                throw;
            }
        }
          



        //DropDown Binding
        public void Get_RRComponent()
        {
            DataTable dtcomponent = new DataTable();
            try
            {
                dtcomponent = obj.Get_RRComponent();
                if (dtcomponent.Rows.Count > 0)
                {
                    ddlcomponent.DataSource = dtcomponent;
                    ddlcomponent.DataTextField = "RRComponentName"; //RRComponentID	RRComponentName
                    ddlcomponent.DataValueField = "RRComponentID";
                    ddlcomponent.DataBind();
                }
                ddlcomponent.Items.Insert(0, new ListItem("Select", ""));

            }
            catch (Exception ex)
            {


            }
            //dt = obj.Get_RRComponent();
            //grdData1.DataSource = dt;
            //grdData1.DataBind();
        }


        //Dynamic Grid Adding
        protected void BindGrid()
        {
            try
            {
                gridtable.DataSource = (DataTable)ViewState["RRData"];
                gridtable.DataBind();
            }
            catch (Exception ex)
            {
            }


        }

        //Add Button
        protected void btnadd_Click(object sender, EventArgs e)
        {
            if (ViewState["RRData"] == null)
            {
                DataTable dataRR = new DataTable();
                dataRR.Columns.AddRange(new DataColumn[3] { new DataColumn("R & R Component"), new DataColumn("Description"), new DataColumn("Area") });
                ViewState["RRData"] = dataRR;
            }
            DataTable dt = (DataTable)ViewState["RRData"];
            dt.Rows.Add(ddlcomponent.SelectedItem.Text, txtdescription.Text, txtarearequired.Text);
            ViewState["RRData"] = dt;

            this.BindGrid();
            ClearControls();
            gridtabledata.Visible = true;

            pcomponent.Visible = true;
            //bool ifexist = false;
            //if (dt != null && dt.Rows.Count > 0)
            //{
            //    for (int i = 0; i < dt.Rows.Count; i++)
            //    {
            //        if (
            //            dt.Rows[i]["R & R Component"].ToString().Trim().ToUpper() == ddlcomponent.SelectedItem.Text.ToUpper())

            //        {

            //            ifexist = true;
            //            ScriptManager.RegisterStartupScript(this, GetType(), "AlertCode111", "alert('Already R & R Component is Existed..');", true);
            //            ClearControls();
            //            gridtabledata.Visible = true;
            //        }
            //    }
            //}

            //if (!ifexist)
            //{
               


            //}

        }




        //Clear Controls
        public void ClearControls()
        {
            ddlcomponent.SelectedIndex = 0;
            txtdescription.Text = "";
            txtarearequired.Text = "";

        }

        // Dynamic Delete
        protected void lnkdelete_Click(object sender, EventArgs e)
        {
            GridViewRow row = (sender as LinkButton).NamingContainer as GridViewRow;
            string Rowid = (row.FindControl("lblrownumber") as Label).Text;
            DataTable dtDelete = ViewState["RRData"] as DataTable;
            dtDelete.Rows.RemoveAt(row.RowIndex);
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success','Deleted Successfully','success');", true);
            ViewState["RRData"] = dtDelete;
            BindGrid();
            gridtabledata.Visible = true;
        }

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

        protected void btnsave_Click(object sender, EventArgs e)
        {

            DataTable dt = (DataTable)ViewState["RRData"];
            RRTable3_Params RRParam = new RRTable3_Params();
            RRParam.RRComponentID = ddlcomponent.SelectedItem.Value;
            RRParam.RRcomponentDes = txtdescription.Text.Trim();
            RRParam.Area = txtarearequired.Text.Trim();
            
            //  DataTable result = obj.Insert_RRComponent(RRParam);
            int result = obj.Insert_RRComponent(RRParam);
            // if (result.Rows.Count > 0)
            if (result > 0)
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Saved!','Saved Successfully','success');", true);
                ClearControls();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Failed!','Data Insertion Failed!','error');", true);
                return;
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
        decimal Totalcount = 0;

        protected void gridtable_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    Totalcount += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "Area"));
                }
                if (e.Row.RowType == DataControlRowType.Footer)
                {
                    Label lblcount = (Label)e.Row.FindControl("totalvalue");
                    lblcount.Text = Totalcount.ToString();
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

        //Colony Insertion
        protected void btncreate_Click(object sender, EventArgs e)
        {
            string Userid = string.Empty;
            UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
          
            
            Userid = portalUser.UserID.ToString().Trim();
            ColonyParams cparams = new ColonyParams();
            string Tablename = "COLONY";
            DataTable dtseq = obj.Get_Seqnum(Tablename);
            string cId="COL"+ dtseq.Rows[0]["SEQNO"].ToString();//SEQNO
            cparams.ColonyId = cId;
            
            cparams.ColonyName = txtcname.Text.Trim();
            cparams.Estimatedbenf = txtebeneficiary.Text.Trim();
           
            cparams.CreatedBy = Userid;
            DataTable result = obj.Insert_ColonyDetails(cparams);
            if (result.Rows.Count > 0)
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Saved!',' Colony Created Successfully','success');", true);
                Get_ColonyDetails(Userid);
               
            }
            else
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Failed','Colony Creating Failed','Error');", true);
                return;
            }

        }

        //Colony Grid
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


    
        protected void gvColonydetails_PreRender(object sender, EventArgs e)
        {
            if (gvColonydetails.Rows.Count > 0)
            {
                gvColonydetails.UseAccessibleHeader = true;
                gvColonydetails.HeaderRow.TableSection = TableRowSection.TableHeader;
                gvColonydetails.FooterRow.TableSection = TableRowSection.TableFooter;

            }
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
                string Userid = portalUser.UserID.ToString().Trim();
               
                //GridViewRow row = (GridViewRow)((Button)sender).NamingContainer;
                //string colid = (row.FindControl("ComId") as Label).Text;
                //int result = obj.Delete_ColonyDetails(colid,Userid);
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

        protected void btnadd_Click1(object sender, EventArgs e)
        {
            //DataTable dtcolony = new DataTable();           
            pcomponent.Visible = true;

        }

        protected void gvColonydetails_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if(e.CommandName== "AddAmi")
            {
                int RowIndex = Convert.ToInt32(e.CommandArgument);
                GridViewRow row = gvColonydetails.Rows[RowIndex];
                string ColID = (row.FindControl("ComId") as Label).Text;//  ComId
                string ColName = (row.FindControl("lblconame") as Label).Text;
                lblcid.Text = ColID;
                lblname.Text= ColName; 
            }
        }

        //decimal Totalcount = 0;
        //protected void gridtable_RowDataBound(object sender, GridViewRowEventArgs e)
        //{
        //    try
        //    {
        //        if (e.Row.RowType == DataControlRowType.DataRow)
        //        {
        //            Totalcount += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "Area"));
        //        }
        //        if (e.Row.RowType == DataControlRowType.Footer)
        //        {
        //            Label lblcount = (Label)e.Row.FindControl("lblcount");
        //            lblcount.Text = Totalcount.ToString();
        //        }
        //    }
        //    catch (Exception Ex)
        //    {

        //        throw Ex;
        //    }

        //}


    }
}