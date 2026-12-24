using BAL;
using DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace APRR_PAPOLAVARAM.Views.SesV2
{
    public partial class Menu_Options_Add : System.Web.UI.Page
    {
        UsersBAL objbal = new UsersBAL();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindModules();
                BindRoles();
            }
        }
        public void BindRoles()
        {
            try
            {
                DataTable dtRoles = new DataTable();
                dtRoles = objbal.Get_Roles();
                if (dtRoles.Rows.Count > 0)
                {
                    roleddl.DataSource = dtRoles;
                    roleddl.DataTextField = "Role_Desc"; //SachivalayamID SachivalayamName
                    roleddl.DataValueField = "Role_ID";
                    roleddl.DataBind();
                }
                roleddl.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "00"));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public void BindModules() { 
            try
            {
                DataTable dtModules = new DataTable();
                dtModules = objbal.Get_Modules();
                if (dtModules.Rows.Count > 0)
                {
                    ddlmodule.DataSource = dtModules;
                    ddlmodule.DataTextField = "ModuleName"; //SachivalayamID SachivalayamName
                    ddlmodule.DataValueField = "ModuleID";
                    ddlmodule.DataBind();
                }
                ddlmodule.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "00"));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void ddlmodule_SelectedIndexChanged(object sender, EventArgs e)
        {
            string Moduleid = ddlmodule.SelectedValue;
            DataTable dtclusters = objbal.get_SubModules(Moduleid);
            if (dtclusters.Rows.Count > 0)
            {
                ddlSubModule.DataSource = dtclusters;
                ddlSubModule.DataTextField = "SubModuleName"; //SachivalayamID SachivalayamName
                ddlSubModule.DataValueField = "SubModuleID";
                ddlSubModule.DataBind();
            }
            ddlSubModule.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "00"));
        }

        protected void btnadd_Click(object sender, EventArgs e)
        {
            
            try
            {
                UsersBAL balobj = new UsersBAL();
                Addmenuoptions obj_add = new Addmenuoptions();
                string roleid = roleddl.SelectedItem.Value.Trim();
                if (roleid == "00")
                {      
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error','Please Select Role ID','error');", true);
                    return;
                }
                string optname= txtoptname.Text;
                if (string.IsNullOrEmpty(optname))
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error','Please Enter Option Name','error');", true);
                    return;
                }
                string groupname = txtgrpname.Text;
                if (string.IsNullOrEmpty(groupname))
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error','Please Enter Group Name','error');", true);
                    return;
                }
                string url = txturl.Text;
                if (string.IsNullOrEmpty(url))
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error','Please Enter URL','error');", true);
                    return;
                }
                string moduleval = ddlmodule.SelectedItem.Value.Trim();
                if (moduleval == "00")
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error','Please Select Module ID','error');", true);
                    return;
                }
                string submodule = ddlSubModule.SelectedItem.Value.Trim();
                if (submodule == "00")
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error','Please Select SubModule ID','error');", true);
                    return;
                }
                obj_add.RoleID = roleid;
                obj_add.optionname = optname;
                obj_add.groupname = txtgrpname.Text;
                obj_add.url = txturl.Text;
                obj_add.module = moduleval;
                obj_add.submodule = ddlSubModule.SelectedItem.Value.Trim();
                DataTable dtaddmenuoptions = balobj.Save_AddMenuDetails(obj_add);
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('success','Data Submitted Successfully','alert');", true);
                clear();

            }
            catch(Exception ex)
            {
                throw ex;
            }
           
        }


        public void clear()
        {
            //txtrole.Text = "";
            txtoptname.Text = "";
            txtgrpname.Text = "";
            txturl.Text = "";
            //ddlmodule.SelectedValue = "";
            //ddlSubModule.SelectedValue = "";
        }
    }
}