using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using System.Net;
using System.Web.Services;
using BAL;
using DAL;
using System.Diagnostics;
using APRR_PAPOLAVARAM.Utillities;

namespace APRR_PAPOLAVARAM.Views.SeS
{
    public partial class Tables : System.Web.UI.Page
    {
        sesDropdownBal obj = new sesDropdownBal();
        protected void Page_Load(object sender, EventArgs e)
        {
            //BindFamilyDetails();
            BindFamilyDetails("HH21263796232320200215032905690");
        }
        public void BindFamilyDetails(string Houseid)
        {
            try
            {

                DataTable dtfamily = new DataTable();

                dtfamily = obj.Get_HHSWiseData(Houseid);
                if (dtfamily.Rows.Count > 0)
                {
                    ViewState["FamDetails"] = dtfamily;
                    GDisplay.DataSource = dtfamily;
                    GDisplay.DataBind();
                    
                }


            }
            catch (Exception)
            {

                throw;
            }
        }

        
       

        protected void btndelete_Click(object sender, EventArgs e)
        {
            GridViewRow row = (sender as Button).NamingContainer as GridViewRow;
            DataTable dtdelete = ViewState["FamDetails"] as DataTable;
            dtdelete.Rows.RemoveAt(row.RowIndex);
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success','Deleted Successfully','success');", true);
           // ViewState["FamDetails"] = dtdelete;
            //BindFamilyDetails("HH21263796232320200215032905690");
        }
    }

}