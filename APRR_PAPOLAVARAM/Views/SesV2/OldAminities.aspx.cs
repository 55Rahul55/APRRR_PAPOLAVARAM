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
    public partial class OldAminities : System.Web.UI.Page
    {
        sesDropdownBal obj = new sesDropdownBal();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Get_RRComponent();
            }
        }
        public void Get_RRComponent()
        {
            DataTable dtcomponent = new DataTable();
            try
            {
                dtcomponent = obj.Get_RRComponent();
                if (dtcomponent.Rows.Count > 0)
                {
                    ddlcomponent1.DataSource = dtcomponent;
                    //RRComponentID	RRComponentName
                    ddlcomponent1.DataTextField = "RRComponentName";
                    ddlcomponent1.DataValueField = "RRComponentID";
                    ddlcomponent1.DataBind();
                }
                ddlcomponent1.Items.Insert(0, new ListItem("--Select--", ""));

            }
            catch (Exception ex)
            {
                throw ex;

            }
            
        }

        protected void btnsave_Click(object sender, EventArgs e)
        {

            ParamsOLD opram = new ParamsOLD();
            opram.ComponentName = ddlcomponent1.SelectedItem.Text.Trim();
            //opram.ComponentName = ddlcomponent1.SelectedValue;
            opram.Description = txtdescription.Text.Trim();
            opram.Area = txtarearequired.Text.Trim();
            opram.Cost = txtcost.Text.Trim();
            opram.Remarks = txtremarks.Text.Trim();
            int result = obj.Insert_OldAminities(opram);
            if (result > 0)
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Saved!','Saved Successfully','success');", true);
                ClearControls();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Failed!','Data Insertion Failed!','error');", true);
            }
       
        //Insert_OldAminities
    }
        public void ClearControls()
        {
            ddlcomponent1.SelectedIndex = 0;
            txtdescription.Text = "";
            txtarearequired.Text = "";
            txtcost.Text = "";
            txtremarks.Text = "";

        }
    }
}