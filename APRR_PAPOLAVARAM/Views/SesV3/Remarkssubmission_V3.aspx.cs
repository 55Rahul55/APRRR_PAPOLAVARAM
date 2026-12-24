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

namespace APRR_PAPOLAVARAM.Views.SesV3
{
    public partial class Remarkssubmission_V3 : System.Web.UI.Page
    {
        sesDropdownBal obj = new sesDropdownBal();
        protected void Page_Load(object sender, EventArgs e)
        {
            // divheading.Visible = false;
            if (!IsPostBack)

            {


            }

        }

        protected void btnsubmit_Click(object sender, EventArgs e)
        {
            //  divheading.Visible = true;
            try
            {
                string Userid = string.Empty;
                UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
                Userid = portalUser.UserID.ToString().Trim();

                Remarks_Params rparams = new Remarks_Params();
                rparams.Remarks = txtremarks.Text.Trim();
                rparams.OfficerName = txtofficername.Text.Trim();
                rparams.OfficerDesignation = txtofficerdesignation.Text.Trim();
                rparams.CreatedBy = Userid;
                int result = obj.Insert_Remarks(rparams);
                if (result > 0)

                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Saved!',' Data Inserted Successfully','success');", true);
                    Get_Remarks();
                    ClearControls();
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Failed',' Failed','Error');", true);
                    return;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public void Get_Remarks()
        {

            try
            {
                string Remarks = string.Empty; string Officername = string.Empty; string officerDesignation = string.Empty; string Date = string.Empty;

                DataTable dtremarks = new DataTable();
                dtremarks = obj.Get_Remarks(); //DB data 

                DataTable dttempdata = new DataTable();
                dttempdata.Columns.AddRange(new DataColumn[4] { new DataColumn("Remarks"), new DataColumn("OfficerName"),
                new DataColumn("OfficerDesignation"), new DataColumn("CreatedDate") });
                foreach (DataRow drf in dtremarks.Rows)

                {
                    Remarks = drf["Remarks"].ToString();
                    Officername = drf["OfficerName"].ToString();
                    officerDesignation = drf["OfficerDesignation"].ToString();
                    string dateformat = drf["CreatedDate"].ToString();
                    string[] date1 = dateformat.Split(' ');
                    Date = date1[0];
                    dttempdata.Rows.Add(Remarks, Officername, officerDesignation, Date);
                }


                Gvremarks.DataSource = dttempdata;
                Gvremarks.DataBind();

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public void ClearControls()
        {

            txtremarks.Text = "";
            txtofficername.Text = "";
            txtofficerdesignation.Text = "";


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
    }
}