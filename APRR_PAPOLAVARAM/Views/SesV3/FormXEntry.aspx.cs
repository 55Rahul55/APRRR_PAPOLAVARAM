using BAL;
using DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace APRR_PAPOLAVARAM.Views.SesV3
{
    public partial class FormXEntry : System.Web.UI.Page
    {
        Appendix1Bal objbal = new Appendix1Bal();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
                string userid = ""; string Did = "";
                if (portalUser != null)
                {

                    userid = portalUser.UserID.ToString();
                    Did = portalUser.District_ID.ToString();
                    // string Did = ddldist.SelectedValue.Trim();
                    BindDistrict(userid);
                    BindProjects(userid);


                    hnduserId.Value = userid;

                }
            }
        }

        public void BindDistrict(string userid)
        {
            try
            {


                DataTable dtDist = new DataTable();
                ddldist.Items.Clear();

                dtDist = objbal.GetDistrict(userid);
                if (dtDist.Rows.Count > 0)
                {
                    ddldist.DataSource = dtDist;
                    ddldist.DataTextField = "DistName"; //DistId	DistName
                    ddldist.DataValueField = "DistId";
                    ddldist.DataBind();
                }
                ddldist.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "00"));


            }
            catch (Exception)
            {

                throw;
            }
        }

        public void BindMandal(string userid, string District)
        {
            try
            {


                DataTable dtDist = new DataTable();
                ddlMandal.Items.Clear();

                dtDist = objbal.GetMandal(userid, District);
                if (dtDist.Rows.Count > 0)
                {
                    ddlMandal.DataSource = dtDist;
                    ddlMandal.DataTextField = "MandalName"; //MandalID	MandalName
                    ddlMandal.DataValueField = "MandalID";
                    ddlMandal.DataBind();
                }
                ddlMandal.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "00"));


            }
            catch (Exception)
            {

                throw;
            }
        }
        public void BindVillage(string userid, string District, string Mandal)
        {
            try
            {


                DataTable dtDist = new DataTable();
                ddlvillage.Items.Clear();

                dtDist = objbal.GetVillage(userid, District, Mandal);
                if (dtDist.Rows.Count > 0)
                {
                    ddlvillage.DataSource = dtDist;
                    ddlvillage.DataTextField = "VillageName"; //VillageID	VillageName
                    ddlvillage.DataValueField = "VillageID";
                    ddlvillage.DataBind();
                }
                ddlvillage.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "00"));


            }
            catch (Exception)
            {

                throw;
            }
        }
        public void BindProjects(string userid)
        {
            try
            {


                DataTable dtDist = new DataTable();
                ddlpName.Items.Clear();

                dtDist = objbal.GetNameoftheProjectFormX(userid);
                if (dtDist.Rows.Count > 0)
                {
                    ddlpName.DataSource = dtDist;
                    ddlpName.DataTextField = "Project_Name"; //Registration_ID	Project_Name
                    ddlpName.DataValueField = "Registration_ID";
                    ddlpName.DataBind();
                }
                ddlpName.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "00"));


            }
            catch (Exception)
            {

                throw;
            }
        }

        //public void BindRequisition(string Did, string userid, string ProjectName)
        //{
        //    try
        //    {


        //        DataTable dtDist = new DataTable();
        //        ddlrequisition.Items.Clear();


        //        dtDist = objbal.GetRequisition(Did, userid, ProjectName);
        //        if (dtDist.Rows.Count > 0)
        //        {
        //            ddlrequisition.DataSource = dtDist;
        //            ddlrequisition.DataTextField = "Registration_ID"; //Registration_ID	
        //            ddlrequisition.DataValueField = "Registration_ID";
        //            ddlrequisition.DataBind();
        //        }
        //        ddlrequisition.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "00"));


        //    }
        //    catch (Exception)
        //    {

        //        throw;
        //    }
        //}

        public void BindPNId(string ProjectID)
        {
            try
            {


                DataTable dtDist = new DataTable();
                ddlpnid.Items.Clear();

                //DistId    MandalID    VillageID       PNID            ProjectID   PN_Date
                //15        20          1520053         PN2023125001    2023125     2023 - 04 - 21
                //15        21          1521023         PN2023125002    2023125     2023 - 04 - 21
                //15        21          1521045         PN2023125003    2023125     2023 - 04 - 21
                //15        21          1521046         PN2023125004    2023125     2023 - 04 - 21
                //15        22          1522001         PN2023125007    2023125     2023 - 04 - 21
                //15        22          1522027         PN2023125006    2023125     2023 - 04 - 21
                //15        22          1522028         PN2023125005    2023125     2023 - 04 - 21
                //15        22          1522038         PN2023125009    2023125     2023 - 04 - 21
                //15        22          1522042         PN2023125008    2023125     2023 - 04 - 21


                dtDist = objbal.GetPNIdFormX(ProjectID);
                if (dtDist.Rows.Count > 0)
                {
                    ddlpnid.DataSource = dtDist;
                    ddlpnid.DataTextField = "PNID"; //PNID	PNFinal_FilePath
                    ddlpnid.DataValueField = "PNID";
                    ddlpnid.DataBind();
                }
                ddlpnid.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "00"));

                DataRow[] searchrows = dtDist.Select("VillageID = " + ddlvillage.SelectedValue.ToString());
                ddlpnid.SelectedValue = searchrows[0][3].ToString();
                ddlpnid.Enabled = false;

            }
            catch (Exception)
            {

                throw;
            }
        }

        //public void BindDDId(string Did, string Projectid, string RequisitionId, string PNID)
        //{
        //    try
        //    {


        //        DataTable dtDist = new DataTable();
        //        ddlDD.Items.Clear();


        //        dtDist = objbal.GetDDId(Did, Projectid, RequisitionId, PNID);
        //        if (dtDist.Rows.Count > 0)
        //        {
        //            ddlDD.DataSource = dtDist;
        //            ddlDD.DataTextField = "DDID"; //DDID	PNFinal_FilePath
        //            ddlDD.DataValueField = "DDID";
        //            ddlDD.DataBind();
        //        }
        //        ddlDD.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "00"));


        //    }
        //    catch (Exception)
        //    {

        //        throw;
        //    }
        //}

        protected void ddldist_SelectedIndexChanged(object sender, EventArgs e)
        {

            UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
            string userid = portalUser.UserID.ToString();
            string District = ddldist.SelectedValue.Trim();

            BindMandal(userid, District);
        }

        protected void ddlMandal_SelectedIndexChanged(object sender, EventArgs e)
        {
            UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
            string userid = portalUser.UserID.ToString();
            string District = ddldist.SelectedValue.Trim();
            string Mandal = ddlMandal.SelectedValue.Trim();

            BindVillage(userid, District, Mandal);
        }
        protected void ddlpName_SelectedIndexChanged(object sender, EventArgs e)
        {

            UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
            string userid = portalUser.UserID.ToString();
            string ProjectName = ddlpName.SelectedValue.Trim();

            BindPNId(ProjectName);
        }

        protected void ddlrequisition_SelectedIndexChanged(object sender, EventArgs e)
        {
            // string RequisitionId = ddlrequisition.SelectedValue.Trim();
            UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
            string userid = portalUser.UserID.ToString();
            string Did = portalUser.District_ID.ToString();

            // BindPNId(Did, userid, RequisitionId);
        }

        protected void ddlpnid_SelectedIndexChanged(object sender, EventArgs e)
        {
            string Projectid = ddlpName.SelectedValue.Trim();
            //string RequisitionId = ddlrequisition.SelectedValue.Trim();
            string PNID = ddlpnid.SelectedValue.Trim();
            UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
            // userid = portalUser.UserID.ToString();
            string Did = portalUser.District_ID.ToString();

            //BindDDId(Did, Projectid, RequisitionId, PNID);
        }

        protected void btnsubmit_Click(object sender, EventArgs e)
        {
            UsersBAL objbsal = new UsersBAL();
            FormX FormX = new FormX();
            FormX.District = ddldist.SelectedValue.Trim();
            FormX.Mandal = ddlMandal.SelectedValue.Trim();
            FormX.village = ddlvillage.SelectedValue.Trim();
            FormX.ProjectID = ddlpName.SelectedValue.Trim();
            FormX.NameOfTheProject = ddlpName.SelectedItem.ToString();
            //FormX.Requisition = ddlrequisition.SelectedValue.Trim();
            FormX.PNID = ddlpnid.SelectedValue.Trim();
            // FormX.DDID = ddlDD.SelectedValue.Trim();
            FormX.RRSchemeID = ddlschimeid.SelectedValue.Trim();


            string DateofRR = txtdateofRRapproved.Text;
            string[] DOIRR = DateofRR.Split('/');
            string convertedDOIRR = DOIRR[1] + "/" + DOIRR[0] + "/" + DOIRR[2];

            FormX.DateOfRRScheme = convertedDOIRR;

            FormX.GazettePublication = txtGpublicationNo.Text;

            string Gpublication = txtdateodGpublication.Text;
            string[] DOGpublication = Gpublication.Split('/');
            string convertedDOGpublication = DOGpublication[1] + "/" + DOGpublication[0] + "/" + DOGpublication[2];

            FormX.DateOfGazettePublication = convertedDOGpublication;

            if (txtfRights.Text != "")
            {
                FormX.fishingRights = txtfRights.Text;
            }
            else
            {
                FormX.fishingRights = "NA";
            }


            UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
            string userid = portalUser.UserID.ToString();
            FormX.createdby = userid;
            // FormX.Isactive = "";

            int result = objbsal.insert_FormX(FormX);

            if (result > 0)
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success','Successfully Inserted','success');", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error !','Insertion Faild!','error');", true);
            }

        }

        [WebMethod]

        public static List<FormX> GetFormXDetails(string UserID)
        {

            List<FormX> lst = new List<FormX>();
            //List<DashboardColumns> lstcolumns = new List<DashboardColumns>();
            //string jsonResult = "";
            try
            {

                UsersBAL obj = new UsersBAL();
                //DataTable dt = new DataTable();

                UsersBAL objbal = new UsersBAL();
                DataTable dtreport = obj.Get_FormX(UserID);


                if (dtreport.Rows.Count > 0)
                {

                    foreach (DataRow row in dtreport.Rows)
                    {
                        FormX lstProfiles = new FormX();

                        //NameOfTheProject,Requistion,PNID,DDID,RRSchemeID,DateOfRRSchemeApproved,GazettePubilicationNo    
                        //, DateOfGazettePublication, FishingRights,

                        //lstProfiles.Sno = row["Sno"].ToString();
                        lstProfiles.NameOfTheProject = row["NameOfTheProject"].ToString();
                        lstProfiles.DistName = row["DistName"].ToString();
                        lstProfiles.MandalName = row["MandalName"].ToString();
                        lstProfiles.VillageName = row["VillageName"].ToString();

                        lstProfiles.Requisition = row["Requistion"].ToString();
                        lstProfiles.PNID = row["PNID"].ToString();
                        lstProfiles.DDID = row["DDID"].ToString();
                        lstProfiles.RRSchemeID = row["RRSchemeID"].ToString();

                        string DateofRR = row["DateOfRRSchemeApproved"].ToString();
                        //string[] DateofRRS = DateofRR.Split(' ');
                        //string[] DORR = DateofRRS[0].Split('/');
                        //string convertedDORR = DORR[1] + "/" + DORR[0] + "/" + DORR[2];

                        lstProfiles.DateOfRRScheme = DateofRR;
                        lstProfiles.GazettePublication = row["GazettePubilicationNo"].ToString();

                        string DateofGazettePublication = row["DateOfGazettePublication"].ToString();
                        //string[] DateofGP = DateofGazettePublication.Split(' ');
                        //string[] DOGP = DateofGP[0].Split('/');
                        //string convertedDOGP = DOGP[1] + "/" + DOGP[0] + "/" + DOGP[2];

                        lstProfiles.DateOfGazettePublication = DateofGazettePublication;
                        lstProfiles.fishingRights = row["FishingRights"].ToString();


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


    }
}
    