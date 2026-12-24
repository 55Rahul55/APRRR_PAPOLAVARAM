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
    public partial class SES_PYS_RemarksEdit : System.Web.UI.Page
    {
        UsersBAL objbal = new UsersBAL();
        protected void Page_Load(object sender, EventArgs e)
        {
            UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
            string Userid = "";

            if (portalUser != null)
            {
                Userid = portalUser.UserID.ToString();

                hnduserid.Value = Userid;
            }
            if (!IsPostBack)
            {
                Get_Surveydata_Family_Remarks(hnduserid.Value);
            }
        }
        public void Get_Surveydata_Family_Remarks(string Userid)
        {
            try
            {
                
                DataTable dt = objbal.Get_Surveydata_Family_Remarks(Userid);
                familygrid.DataSource = dt;
                familygrid.DataBind();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void familygrid_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "EditRemarks")
            {
                int rowindex = Convert.ToInt32(e.CommandArgument);
                GridViewRow row = familygrid.Rows[rowindex];
                Label lblremarks = (Label)row.FindControl("lblremarks");
                TextBox textremarks = (TextBox)row.FindControl("txtremarks");
                Button editbutton = (Button)row.FindControl("btnedit");
                Button cancelbutton = (Button)row.FindControl("btnsubmit");
                Button submitbutton = (Button)row.FindControl("btncancel");

                if (lblremarks != null && textremarks != null)
                {
                    lblremarks.Visible = !lblremarks.Visible;
                    textremarks.Visible = !textremarks.Visible;
                    editbutton.Visible = false;
                    cancelbutton.Visible = true;
                    submitbutton.Visible = true;
                }
            }
            if (e.CommandName == "CancelRemarks")
            {
                int rowindex = Convert.ToInt32(e.CommandArgument);
                GridViewRow row = familygrid.Rows[rowindex];
                Label lblremarks = (Label)row.FindControl("lblremarks");
                TextBox textremarks = (TextBox)row.FindControl("txtremarks");
                Button editbutton = (Button)row.FindControl("btnedit");
                Button cancelbutton = (Button)row.FindControl("btnsubmit");
                Button submitbutton = (Button)row.FindControl("btncancel");
                if (lblremarks != null && textremarks != null)
                {
                    lblremarks.Visible = !lblremarks.Visible;
                    textremarks.Visible = !textremarks.Visible;
                    editbutton.Visible = true;
                    cancelbutton.Visible = false;
                    submitbutton.Visible = false;
                }
            }
            if (e.CommandName == "SubmitRemarks")
            {
                int rowindex = Convert.ToInt32(e.CommandArgument);
                GridViewRow row = familygrid.Rows[rowindex];
                Label lblhhsid = (Label)row.FindControl("lblhhsid");
                HiddenField lblfamilymemid = (HiddenField)row.FindControl("lblfamilymemberid");
                Label lblremarks = (Label)row.FindControl("lblremarks");
                TextBox textremarks = (TextBox)row.FindControl("txtremarks");
                Button editbutton = (Button)row.FindControl("btnedit");
                Button cancelbutton = (Button)row.FindControl("btnsubmit");
                Button submitbutton = (Button)row.FindControl("btncancel");
                
                if (lblremarks != null && textremarks != null)
                {
                    lblremarks.Text = textremarks.Text;
                    lblremarks.Visible = true;
                    textremarks.Visible = false;
                    editbutton.Visible = true;
                    cancelbutton.Visible = false;
                    submitbutton.Visible = false;
                }

                if (familygrid.Rows.Count != 0)
                {
                    objbal.Update_RemarksEdit(lblhhsid.Text, lblfamilymemid.Value, lblremarks.Text);
                }

            }
        }

       
    }
}