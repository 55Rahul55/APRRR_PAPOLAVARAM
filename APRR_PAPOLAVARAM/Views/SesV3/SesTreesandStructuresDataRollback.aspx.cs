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
    public partial class SesTreesandStructuresDataRollback : System.Web.UI.Page
    {
        UsersBAL obj = new UsersBAL();
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        public void BindAsstGrid(string name, string RSRSubdiv)
        {
            DataSet dt = new DataSet();
            dt = obj.Get_Treesandstructures_Roolback(name, RSRSubdiv);
            if (dt.Tables[0].Rows.Count > 0)
            {
                divStructures.Visible = true;
                GridLAOStructure.DataSource = dt;
                GridLAOStructure.DataBind();
            }

            if (dt.Tables[1].Rows.Count > 0)
            {
                divAggriculture.Visible = true;
                GridLAOAggriculture.DataSource = dt;
                GridLAOAggriculture.DataBind();
            }


            if (dt.Tables[2].Rows.Count > 0)
            {
                divHorticulture.Visible = true;
                GridLAOHorticulture.DataSource = dt;
                GridLAOHorticulture.DataBind();
            }

            if (dt.Tables[3].Rows.Count > 0)
            {
                divForest.Visible = true;
                GridLAOForest.DataSource = dt;
                GridLAOForest.DataBind();
            }

            if (dt.Tables[4].Rows.Count > 0)
            {
                divBoreWells.Visible = true;
                GridLAOBoreWells.DataSource = dt;
                GridLAOBoreWells.DataBind();
            }

            if (dt.Tables[5].Rows.Count > 0)
            {
                divElectricals.Visible = true;
                GridLAOElectricals.DataSource = dt;
                GridLAOElectricals.DataBind();
            }

            if (dt.Tables[5].Rows.Count > 0)
            {
                divOthers.Visible = true;
                GridLAOOthers.DataSource = dt;
                GridLAOOthers.DataBind();
            }

        }

        protected void btnGet_Click(object sender, EventArgs e)
        {
            BindAsstGrid(txtName.Text, txtRsrno.Text);
        }

        protected void lnkDelete_Click(object sender, EventArgs e)
        {
            try
            {

                GridViewRow row = (GridViewRow)((LinkButton)sender).NamingContainer;
                string Uniqueid = (row.FindControl("lblUnique") as Label).Text;
                string aadhar = (row.FindControl("lblAadhar") as Label).Text;
                string rsrsubdivision = (row.FindControl("lblSubdiv") as Label).Text;
                string extent = (row.FindControl("lblExtent") as Label).Text;
                int result = obj.Delete_TreesandStructures(Uniqueid, aadhar, rsrsubdivision, extent);
                if (result > 0)
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success','Deleted Successfully','success');", true);
                    DataSet dt = obj.Get_Treesandstructures_Roolback(txtName.Text, txtRsrno.Text);
                    ViewState["Structures"] = dt.Tables[0];
                    GridLAOStructure.DataSource = ViewState["Structures"];
                    GridLAOStructure.DataBind();
                    return;
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        protected void lnkDelete_Click1(object sender, EventArgs e)
        {
            try
            {
                GridViewRow row = (GridViewRow)((LinkButton)sender).NamingContainer;
                string Uniqueid = (row.FindControl("lblAggriUnique") as Label).Text;
                string aadhar = (row.FindControl("lblAggriAadhar") as Label).Text;
                string rsrsubdivision = (row.FindControl("lblAggriSubdiv") as Label).Text;
                string extent = (row.FindControl("lblAggriExtent") as Label).Text;
                int result = obj.Delete_TreesandStructures(Uniqueid, aadhar, rsrsubdivision, extent);
                if (result > 0)
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success','Deleted Successfully','success');", true);
                    DataSet dt = obj.Get_Treesandstructures_Roolback(txtName.Text, txtRsrno.Text);
                    ViewState["Agriculture"] = dt.Tables[1];
                    GridLAOAggriculture.DataSource = ViewState["Agriculture"];
                    GridLAOAggriculture.DataBind();
                    return;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void lnkDelete_Click2(object sender, EventArgs e)
        {
            try
            {
                GridViewRow row = (GridViewRow)((LinkButton)sender).NamingContainer;
                string Uniqueid = (row.FindControl("lblHortiUnique") as Label).Text;
                string aadhar = (row.FindControl("lblHortiAadhar") as Label).Text;
                string rsrsubdivision = (row.FindControl("lblHortiSubdiv") as Label).Text;
                string extent = (row.FindControl("lblHortiExtent") as Label).Text;
                int result = obj.Delete_TreesandStructures(Uniqueid, aadhar, rsrsubdivision, extent);
                if (result > 0)
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success','Deleted Successfully','success');", true);
                    DataSet dt = obj.Get_Treesandstructures_Roolback(txtName.Text, txtRsrno.Text);
                    ViewState["Agriculture"] = dt.Tables[2];
                    GridLAOAggriculture.DataSource = ViewState["Agriculture"];
                    GridLAOAggriculture.DataBind();
                    return;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void lnkDelete_Click3(object sender, EventArgs e)
        {
            try
            {
                GridViewRow row = (GridViewRow)((LinkButton)sender).NamingContainer;
                string Uniqueid = (row.FindControl("lblForestUnique") as Label).Text;
                string aadhar = (row.FindControl("lblForestAadhar") as Label).Text;
                string rsrsubdivision = (row.FindControl("lblForestSubdiv") as Label).Text;
                string extent = (row.FindControl("lblForestExtent") as Label).Text;
                int result = obj.Delete_TreesandStructures(Uniqueid, aadhar, rsrsubdivision, extent);
                if (result > 0)
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success','Deleted Successfully','success');", true);
                    DataSet dt = obj.Get_Treesandstructures_Roolback(txtName.Text, txtRsrno.Text);
                    ViewState["Forest"] = dt.Tables[3];
                    GridLAOForest.DataSource = ViewState["Forest"];
                    GridLAOForest.DataBind();
                    return;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}