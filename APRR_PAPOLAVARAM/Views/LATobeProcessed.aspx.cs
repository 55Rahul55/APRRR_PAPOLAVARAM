using BAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace APRR_PAPOLAVARAM.Views
{
    public partial class LATobeProcessed : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["PortalUser"] == null)
            {
                Response.Redirect("/APRRPACK/Views/Login.aspx");
            }
            else
            {
                if (!IsPostBack)
                {

                }
            }
        }

        protected void grdlatobeprocessed_PreRender(object sender, EventArgs e)
        {
            if (grdlatobeprocessed.Rows.Count > 0)
            {
                grdlatobeprocessed.UseAccessibleHeader = true;
                grdlatobeprocessed.HeaderRow.TableSection = TableRowSection.TableHeader;
                grdlatobeprocessed.FooterRow.TableSection = TableRowSection.TableFooter;
            }
        }

        protected void btngetdetails_Click(object sender, EventArgs e)
        {
            UsersBAL objbal = new UsersBAL();
            DataTable dtgriddata = new DataTable();
            grdlatobeprocessed.DataSource = null;
            grdlatobeprocessed.DataBind();
            divlatobeprocessed.Visible = true;
            try
            {
                if (ddlprojectname.SelectedValue == "00" || ddlprojectname.SelectedValue == null)
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Failed','Please Select Project Name','Error');", true);
                    return;
                }
                else
                {
                    dtgriddata = objbal.BindLATobeprocessed(ddlprojectname.SelectedValue.Trim());
                    if (dtgriddata.Rows.Count > 0)
                    {
                        grdlatobeprocessed.DataSource = dtgriddata;
                        grdlatobeprocessed.DataBind();
                        grdlatobeprocessed.UseAccessibleHeader = true;
                        grdlatobeprocessed.HeaderRow.TableSection = TableRowSection.TableHeader;
                        grdlatobeprocessed.FooterRow.TableSection = TableRowSection.TableFooter;
                    }
                    else
                    {
                        DataTable dt = new DataTable();
                        grdlatobeprocessed.DataSource = dt;
                        grdlatobeprocessed.DataBind();
                        grdlatobeprocessed.UseAccessibleHeader = true;
                        grdlatobeprocessed.HeaderRow.TableSection = TableRowSection.TableHeader;
                    }


                }


            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void btnexcel_Click(object sender, ImageClickEventArgs e)
        {
            Response.Clear();
            Response.Buffer = true;
            Response.ClearContent();
            Response.ClearHeaders();
            Response.Charset = "";
            string FileName = "LATobeProcessed" + ".xls";
            StringWriter strwritter = new StringWriter();
            HtmlTextWriter htmltextwrtter = new HtmlTextWriter(strwritter);
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.ContentType = "application/vnd.ms-excel";
            Response.AddHeader("Content-Disposition", "attachment;filename=" + FileName);
            grdlatobeprocessed.GridLines = GridLines.Both;
            grdlatobeprocessed.HeaderStyle.Font.Bold = true;
            grdlatobeprocessed.RenderControl(htmltextwrtter);
            Response.Write(strwritter.ToString());
            Response.End();
        }
        public override void VerifyRenderingInServerForm(Control control)
        {
            //base.VerifyRenderingInServerForm(control);
        }


        decimal Pre_PN = 0;
        decimal PN = 0;
        decimal DD = 0;
        decimal Award = 0;
        decimal Total = 0;
        protected void grdlatobeprocessed_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {

                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    Pre_PN += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "Pre_PN"));
                    PN += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "PN"));
                    DD += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "DD"));
                    Award += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "Award"));
                    Total += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "Total_Extent"));
                }
                if (e.Row.RowType == DataControlRowType.Footer)
                {
                    Label prepn = (Label)e.Row.FindControl("lblprepn1");
                    Label pn = (Label)e.Row.FindControl("lblpn1");
                    Label dd = (Label)e.Row.FindControl("lbldd1");
                    Label award = (Label)e.Row.FindControl("lblaward1");
                    Label Total1 = (Label)e.Row.FindControl("lbltotal");

                    prepn.Text = Pre_PN.ToString();
                    pn.Text = PN.ToString();
                    dd.Text = DD.ToString();
                    award.Text = Award.ToString();
                    Total1.Text = Total.ToString();
                }
            }
            catch (Exception Ex)
            {
                throw Ex;
            }
        }
    }
}