using APRR_PAPOLAVARAM.Utillities;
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
    public partial class RRO_Colony_Map_PDF : System.Web.UI.Page
    {
        sesDropdownBal obj = new sesDropdownBal();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                //if (Request.QueryString["?enc"] != "")
                //{
                //    string encryptedqstring = Request.QueryString["?enc"].Replace(" ", "+");
                //    string path = QStringEncDecrypt.Decrypt(encryptedqstring);
                //    if (path.Contains("COLONYID"))
                //    {

                //        string[] QueryStringparameters = path.Split(new char[] { '&' });
                //        if (QueryStringparameters != null)
                //        {
                //            Session["COLONYID"] = QueryStringparameters[0].Split('=')[1].ToString().Trim();
                //            hdncolonyid.Value = Session["COLONYID"].ToString();

                //        }

                //    }
                //}
                UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
                string userId = "";
                string MandalId = string.Empty;
                string DistrictId = string.Empty;
                if (portalUser != null)
                {
                    userId = portalUser.UserID.ToString();
                    hdnuserid.Value = userId;
                    MandalId = portalUser.Mandal_ID.ToString();
                    hdnmandalid.Value = MandalId;
                    DistrictId = portalUser.District_ID.ToString();
                    hdndisid.Value = DistrictId;
                }

                //Replace hdncolonyid.Value  with colony ID
                pdfgrdheader.Visible = false;
             
                bindcolonies();
               // Get_ColonyDetails(userId);
               // BindHabitations(hdndisid.Value, hdnmandalid.Value);
               
            }
        }
        //Bind the Colony Details to Grid by passing user id  



        public void bindcolonies()
        {
            DataTable dtColonies = new DataTable() ;
            try
            {
                dtColonies = obj.Get_Colonies();
                if(dtColonies.Rows.Count>0)
                {
                    ddlcolonies.Items.Clear();
                    ddlcolonies.DataSource = dtColonies;
                    ddlcolonies.DataTextField = "ColonyName";// ColonyID,	ColonyName
                    ddlcolonies.DataValueField = "ColonyID";
                    ddlcolonies.DataBind();
                }
               ddlcolonies.Items.Insert(0, new System.Web.UI.WebControls.ListItem("select", "0"));



            }
            catch (Exception ex)
            {

                ex.Message.ToString();
            }

        }
        public void Get_ColonyDetails(string Userid)
        {
            DataTable dtcolony = new DataTable();
            try
            {
                dtcolony = obj.Get_ColonyDetails(Userid);

                if (dtcolony.Rows.Count > 0)
                {
                    divnew.Visible = true;
                    string colonyid = ddlcolonies.SelectedValue;
                    //bind the row based on colony id using LINQ
                    DataTable matchingrows = dtcolony.AsEnumerable().Where(r => r.Field<string>("ColonyID") == colonyid).CopyToDataTable();
                    grdcolonydetails.DataSource = matchingrows;
                    hdnavailplots.Value= matchingrows.Rows[0]["AvailablePlots"].ToString();
                    grdcolonydetails.DataBind();

                }
                else
                {
                    divnew.Visible = false;
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "script", "Message('Error','No Data Found','error')", true);
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        //Bind Habitations to Drop Down List By passing District ID, Mandal ID
        public void BindHabitations(string districtid, string Mandalid)
        {
            try
            {
                UsersBAL objbal = new UsersBAL();
                DataTable dthabitations = objbal.Get_RRO_ClusterWise_HHS_Details(districtid, Mandalid);
                if (dthabitations.Rows.Count > 0)
                {
                    habitationddl.DataSource = dthabitations;
                    habitationddl.DataTextField = "HABITATION_NAME";
                    habitationddl.DataValueField = "HABITATION_ID";
                    habitationddl.DataBind();
                }
                habitationddl.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "00"));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        //Bind PDF Details based on Habitation Selected Value
        protected void habitationddl_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindHeadDetailsforPDF(habitationddl.SelectedItem.Value, "PDF");
        }
        protected void BindHeadDetailsforPDF(string Habitationid, string Flag)
        {
            try
            { 
                DataSet ds = new DataSet(); 
                 UsersBAL objBal = new UsersBAL();
                ds = objBal.BindSESSurveyReportDataforRRO(Habitationid, Flag);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    pdfgrdheader.Visible = true;
                    divgrdPDFRpt.Visible = true;
                    grdPDFReport.DataSource = ds.Tables[0];
                    grdPDFReport.DataBind();
                    //grdPDFReport.UseAccessibleHeader = true;
                    //grdPDFReport.HeaderRow.TableSection = TableRowSection.TableHeader;
                    //grdPDFReport.FooterRow.TableSection = TableRowSection.TableFooter;

                }
                else
                {
                    pdfgrdheader.Visible = false;
                    divgrdPDFRpt.Visible = false;
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "script", "Message('Error','No Data Found','error')", true);
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
        }
        

        protected void btnback_Click(object sender, EventArgs e)
        {
            string Url = "~/Views/SesV3/Costestimates_T3T4_V3.aspx";
            Response.Redirect(Url, true);
        }

        int count = 0;
        protected void btnsavepdfdetails_Click(object sender, EventArgs e)
        {
            try
            {
                UsersBAL objBal = new UsersBAL();
                foreach (GridViewRow row in grdPDFReport.Rows)
                {
                    if (row.RowType == DataControlRowType.DataRow)
                    {
                        CheckBox chclist = (CheckBox)row.FindControl("chkselect");
                        if (chclist.Checked)
                        {
                            Label lblhhsid = (Label)row.FindControl("lblHHSID");
                            Label lblpdfid = (Label)row.FindControl("lblPDFID");
                          DataTable dt=  objBal.Update_SES_PDF_Details(lblhhsid.Text, lblpdfid.Text, ddlcolonies.SelectedValue, hdnuserid.Value);
                            if (dt.Rows[0]["ID"].ToString() == "1")
                            {
                                count++;
                            }
                        }
                    }

                }
                if (count > 0)
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success','Update PDF Details Successfully','success');", true);
                    BindHeadDetailsforPDF(habitationddl.SelectedItem.Value, "PDF");

                    Get_ColonyDetails(hdnuserid.Value);
                }


            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void ddlcolonies_SelectedIndexChanged(object sender, EventArgs e)
        {
            pdfgrdheader.Visible = false;
            divgrdPDFRpt.Visible = false;
            if (ddlcolonies.SelectedValue != "0")
            {
                Get_ColonyDetails(hdnuserid.Value);
                BindHabitations(hdndisid.Value, hdnmandalid.Value);
            }
          
        }
    }
}