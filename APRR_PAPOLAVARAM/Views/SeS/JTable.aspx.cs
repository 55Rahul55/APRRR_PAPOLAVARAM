using BAL;
using DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace APRR_PAPOLAVARAM.Views.SeS
{
    public partial class JTable : System.Web.UI.Page
    {
        sesDropdownBal obj = new sesDropdownBal();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
                string userid = "";
                if (portalUser != null)
                {
                    userid = portalUser.UserID.ToString();
                    hnduserId.Value = userid;
                }
                
                //BindSESSurveyReportDataforPS(userid);
            }
            Bind();
            Get_DistrictMaster();
        }

       

        [WebMethod]

        public static List<GetJs> BindSESSurveyReportDataforPS1(string UserID)
        {

            List<GetJs> lst = new List<GetJs>();
            
            try
            {
                UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];

                DataSet ds = new DataSet();
                UsersBAL objBal = new UsersBAL();

                ds = objBal.BindSESSurveyReportDataforJSTable(UserID);

                if (ds.Tables[0].Rows.Count > 0)
                {
                   
                    foreach (DataRow row in ds.Tables[0].Rows)
                    {
                        GetJs lstProfiles = new GetJs();

                        lstProfiles.HHSID = row["HHSID"].ToString();  //DB values
                        lstProfiles.PDFID = row["PDFID"].ToString();
                        lstProfiles.PDFHeadName = row["NAME"].ToString();
                        lstProfiles.NOOFFamilyMembers = row["Members"].ToString();
                        lstProfiles.Gender = row["GENDER"].ToString();
                        lstProfiles.Age = row["Age"].ToString();
                        lstProfiles.SameLocation = row["ResidingSince"].ToString();
                        lst.Add(lstProfiles);
                    }
                }

            }

            catch (Exception ex)
            {

                throw ex;
            }
            return lst;


        }
        //Dynamic Grid Binding
        public void Bind()
        {
            DataTable dt = new DataTable();
            dt.Columns.AddRange(new DataColumn[6] { new DataColumn("PDFID"), new DataColumn("NAME") 
                , new DataColumn("MemberNames") , new DataColumn("Relation") , new DataColumn("Age"), new DataColumn("ResidingSince") });

            dt.Rows.Add("PDF123","Mounitha","Naresh,Mounitha","Wife","25","2");
            dt.Rows.Add("PDF234", "Maneesha", "Maneesha,Mounitha", "Friend", "25", "2");
            dt.Rows.Add("PDF235", "Karthik", "Karthik,Mounitha", "Friend", "26", "2");
            GridPAF.DataSource = dt;
            GridPAF.DataBind();
            ViewState["GridData"] = dt;
        }

        protected void lnkdelete_Click(object sender, EventArgs e)
        {
            
            GridViewRow row = (sender as LinkButton).NamingContainer as GridViewRow;
            DataTable dtdelete = ViewState["GridData"] as DataTable;
            dtdelete.Rows.RemoveAt(row.RowIndex);
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success','Deleted Successfully','success');", true);
            GridPAF.DataSource = dtdelete;
            GridPAF.DataBind();
        }

        protected void lnkedit_Click(object sender, EventArgs e)
        {
            DataTable dt = ViewState["GridData"] as DataTable;
            if (dt.Rows.Count > 0)
            {
                    txtpdfid.Text = dt.Rows[0]["PDFID"].ToString();
                    txtname.Text = dt.Rows[0]["NAME"].ToString();
                    txtmembernames.Text = dt.Rows[0]["MemberNames"].ToString();
                    txtrelation.Text = dt.Rows[0]["Relation"].ToString();
                    txtage.Text = dt.Rows[0]["Age"].ToString();
                    txtresiding.Text = dt.Rows[0]["ResidingSince"].ToString();
                
            }
        }

        //Get Districts
        public void Get_DistrictMaster()
        {
            DataTable dtDistricts = new DataTable();
            try
            {

                dtDistricts = obj.Get_DistrictMaster();
                if (dtDistricts.Rows.Count > 0)
                {
                    ddldistrict.DataSource = dtDistricts;
                    ddldistrict.DataTextField = "DistName"; 
                    ddldistrict.DataValueField = "DistID";
                    ddldistrict.DataBind();
                }
                ddldistrict.Items.Insert(0, new ListItem("---Select---", ""));

            }
            catch (Exception ex)
            {
                throw ex;


            }
          
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            DataTable dt = ViewState["Griddata"] as DataTable;
           
             DataRow dr = dt.NewRow();
            dr["PDFID"] = txtworkerid.Text;
            dr["NAME"] = txtWorkername.Text;
            dr["MemberNames"] = txtAadhaar.Text;
            dr["Relation"] = txttype.Text;
            dr["Age"] = txtConversionCharges.Text;
            dr["ResidingSince"] = txtcharges.Text;
            dt.Rows.Add(dr);
           
            GridPAF.DataSource = dt;
            GridPAF.DataBind();
            

        }
    }
}