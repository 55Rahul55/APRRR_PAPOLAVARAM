using BAL;
using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DAL;

namespace APRR_PAPOLAVARAM.Views.SesV3
{
    public partial class Ses_HHS_Pending_Docs_Report : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            
            if (!IsPostBack)
            {
                string habitationid = string.Empty;
                UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];
                if (portalUser != null)
                {
                    habitationid = portalUser.Habitation_ID.ToString();
                    hdnhabitationid.Value = habitationid;
                }
                BindClusters(habitationid);  
            }
        }
        public void BindClusters(string habitationid)
        {
            sesDropdownBal obj = new sesDropdownBal();

            DataTable dtclusters = obj.Get_ClusterNames(habitationid);
            if (dtclusters.Rows.Count > 0)
            {
                clusterddl.DataSource = dtclusters;
                clusterddl.DataTextField = "CLUSTER_ID";
                clusterddl.DataValueField = "CLUSTER_ID";
                clusterddl.DataBind();
            }
            clusterddl.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "00"));
        }
        protected void clusterddl_SelectedIndexChanged(object sender, EventArgs e)
        {
            get_Pending_Docs(hdnhabitationid.Value, clusterddl.SelectedValue);
        }
        public void get_Pending_Docs(string habitationid,string clusterid)
        {
            
            try
            {
                UsersBAL objbal = new UsersBAL();
                DataSet dtpendingdocs = objbal.get_Pending_Docs(habitationid, clusterid);
                grdpendingdocs.DataSource = dtpendingdocs.Tables[0];
                grdpendingdocs.DataBind();
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }

        protected void btnback_Click(object sender, EventArgs e)
        {
            string Url = "~/Views/SesV3/TAH_FamilyMembers_FileUploads.aspx";
            Response.Redirect(Url, true);
        }
        protected void grdpendingdocs_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                LinkButton viewkitchenfile = (LinkButton)e.Row.FindControl("kitchenfilelink");
                Label lblKitchenText = (Label)e.Row.FindControl("lblkitchenfile");              
                string kitchenfilepath = DataBinder.Eval(e.Row.DataItem, "KITCHEN_FILE") as string;

                if (kitchenfilepath != null && kitchenfilepath != string.Empty)
                {
                    viewkitchenfile.Visible = true;
                    lblKitchenText.Visible = false;
                }
                else
                {
                    viewkitchenfile.Visible = false;
                    lblKitchenText.Visible = true;
                }

                LinkButton viewtoiletfile = (LinkButton)e.Row.FindControl("toiletsfilelink");
                Label lblToiletText = (Label)e.Row.FindControl("lbltoiletsfile");
                string toiletfilepath = DataBinder.Eval(e.Row.DataItem, "TOILETS_FILE") as string;

                if (toiletfilepath != null && toiletfilepath != string.Empty)
                {
                    viewtoiletfile.Visible = true;
                    lblToiletText.Visible = false;
                }
                else
                {
                    viewtoiletfile.Visible = false;
                    lblToiletText.Visible = true;
                }

                LinkButton viewtreefile = (LinkButton)e.Row.FindControl("treesfilelink");
                Label lblTreeText = (Label)e.Row.FindControl("lbltreesfile");
                string treefilepath = DataBinder.Eval(e.Row.DataItem, "TREES_FILE") as string;

                if (treefilepath != null && treefilepath != string.Empty)
                {
                    viewtreefile.Visible = true;
                    lblTreeText.Visible = false;
                }
                else
                {
                    viewtreefile.Visible = false;
                    lblTreeText.Visible = true;
                }

                LinkButton viewHousefile = (LinkButton)e.Row.FindControl("housefilelink");
                Label lblHouseText = (Label)e.Row.FindControl("lblhousefile");
                string housefilepath = DataBinder.Eval(e.Row.DataItem, "HOUSE_FILE") as string;

                if (housefilepath != null && housefilepath != string.Empty)
                {
                    viewHousefile.Visible = true;
                    lblHouseText.Visible = false;
                }
                else
                {
                    viewHousefile.Visible = false;
                    lblHouseText.Visible = true;
                }

                LinkButton viewkiranafile = (LinkButton)e.Row.FindControl("kiranafilelink");
                Label lblKiranaText = (Label)e.Row.FindControl("lblkiranafile");
                string Kiranafilepath = DataBinder.Eval(e.Row.DataItem, "PETTY_KIRANA_FILE") as string;

                if (Kiranafilepath != null && Kiranafilepath != string.Empty)
                {
                    viewkiranafile.Visible = true;
                    lblKiranaText.Visible = false;
                }
                else
                {
                    viewkiranafile.Visible = false;
                    lblKiranaText.Visible = true;
                }

                LinkButton viewcattlefile = (LinkButton)e.Row.FindControl("cattlefilelink");
                Label lblCattleText = (Label)e.Row.FindControl("lblcattlefile");
                string cattlefilepath = DataBinder.Eval(e.Row.DataItem, "CATTLESHED_FILE") as string;

                if (cattlefilepath != null && cattlefilepath != string.Empty)
                {
                    viewcattlefile.Visible = true;
                    lblCattleText.Visible = false;
                }
                else
                {
                    viewcattlefile.Visible = false;
                    lblCattleText.Visible = true;
                }

                LinkButton viewassetsfile = (LinkButton)e.Row.FindControl("anotassetsfilelink");
                Label lblassetsText = (Label)e.Row.FindControl("lblanotassetsfile");
                string assetsfilepath = DataBinder.Eval(e.Row.DataItem, "ANYOTHER_ASSETS_FILE") as string;

                if (assetsfilepath != null && assetsfilepath != string.Empty)
                {
                    viewassetsfile.Visible = true;
                    lblassetsText.Visible = false;
                }
                else
                {
                    viewassetsfile.Visible = false;
                    lblassetsText.Visible = true;
                }

                LinkButton viewhousetaxfile = (LinkButton)e.Row.FindControl("housetaxfilelink");
                Label lblhousetaxfileText = (Label)e.Row.FindControl("lblhousetaxfile");
                string housetaxfilepath = DataBinder.Eval(e.Row.DataItem, "HOUSE_TAX_ASSESSMENT_NOFILE") as string;

                if (housetaxfilepath != null && housetaxfilepath != string.Empty)
                {
                    viewhousetaxfile.Visible = true;
                    lblhousetaxfileText.Visible = false;
                }
                else
                {
                    viewhousetaxfile.Visible = false;
                    lblhousetaxfileText.Visible = true;
                }

                LinkButton viewelectricityfile = (LinkButton)e.Row.FindControl("electricfilelink");
                Label lblelectricityText = (Label)e.Row.FindControl("lblelectricfile");
                string electricityfilepath = DataBinder.Eval(e.Row.DataItem, "ELECTRICITY_CONSUMER_NOFILE") as string;

                if (electricityfilepath != null && electricityfilepath != string.Empty)
                {
                    viewelectricityfile.Visible = true;
                    lblelectricityText.Visible = false;
                }
                else
                {
                    viewelectricityfile.Visible = false;
                    lblelectricityText.Visible = true;
                }

                LinkButton viewaadharfile  = (LinkButton)e.Row.FindControl("aadharfilelink");
                Label lblaadharText = (Label)e.Row.FindControl("lblaadharfile");
                string aadharfilepath = DataBinder.Eval(e.Row.DataItem, "AADHAR_IMAGE") as string;

                if (aadharfilepath != null && aadharfilepath != string.Empty)
                {
                    viewaadharfile.Visible = true;
                    lblaadharText.Visible = false;
                }
                else
                {
                    viewaadharfile.Visible = false;
                    lblaadharText.Visible = true;
                }

                LinkButton viewmaariagefile = (LinkButton)e.Row.FindControl("marriageimglink");
                Label lblmarraigeText = (Label)e.Row.FindControl("lblmarriageimg");
                string marriagefilepath = DataBinder.Eval(e.Row.DataItem, "MARRIAGE_CERTIFICATEIMG") as string;

                if (marriagefilepath != null && marriagefilepath != string.Empty)
                {
                    viewmaariagefile.Visible = true;
                    lblmarraigeText.Visible = false;
                }
                else
                {
                    viewmaariagefile.Visible = false;
                    lblmarraigeText.Visible = true;
                }

                LinkButton viewpassportfile = (LinkButton)e.Row.FindControl("passportfilelink");
                Label lblpassportText = (Label)e.Row.FindControl("lblpassportfile");
                string passportfilepath = DataBinder.Eval(e.Row.DataItem, "PASSPORT_FILE") as string;

                if (passportfilepath != null && passportfilepath != string.Empty)
                {
                    viewpassportfile.Visible = true;
                    lblpassportText.Visible = false;
                }
                else
                {
                    viewpassportfile.Visible = false;
                    lblpassportText.Visible = true;
                }
                LinkButton viewvoteridtfile = (LinkButton)e.Row.FindControl("voteridfilelink");
                Label lblvoteridText = (Label)e.Row.FindControl("lblvoteridfile");
                string voteridfilepath = DataBinder.Eval(e.Row.DataItem, "VOTERID_FILE") as string;

                if (voteridfilepath != null && voteridfilepath != string.Empty)
                {
                    viewvoteridtfile.Visible = true;
                    lblvoteridText.Visible = false;
                }
                else
                {
                    viewvoteridtfile.Visible = false;
                    lblvoteridText.Visible = true;
                }
                LinkButton viewdrivinglicfile = (LinkButton)e.Row.FindControl("drivinglicencelink");
                Label lbldrivinglicText = (Label)e.Row.FindControl("lbldrivinglicence");
                string drivinglicfilepath = DataBinder.Eval(e.Row.DataItem, "DRIVINGLICENCE_FILE") as string;

                if (drivinglicfilepath != null && drivinglicfilepath != string.Empty)
                {
                    viewdrivinglicfile.Visible = true;
                    lbldrivinglicText.Visible = false;
                }
                else
                {
                    viewdrivinglicfile.Visible = false;
                    lbldrivinglicText.Visible = true;
                }
                LinkButton viewschooltcfile = (LinkButton)e.Row.FindControl("schooltcfilelink");
                Label lblschooltcText = (Label)e.Row.FindControl("lblschooltcfile");
                string schooltcfilepath = DataBinder.Eval(e.Row.DataItem, "SCHOOL_TC_FILE") as string;

                if (schooltcfilepath != null && schooltcfilepath != string.Empty)
                {
                    viewschooltcfile.Visible = true;
                    lblschooltcText.Visible = false;
                }
                else
                {
                    viewschooltcfile.Visible = false;
                    lblschooltcText.Visible = true;
                }
                LinkButton viewschoolmarksfile = (LinkButton)e.Row.FindControl("schoolmarksfilelink");
                Label lblschoolmarksText = (Label)e.Row.FindControl("lblschoolmarksfile");
                string schoolmarksfilepath = DataBinder.Eval(e.Row.DataItem, "SCHOOL_MARKLIST") as string;

                if (schoolmarksfilepath != null && schoolmarksfilepath != string.Empty)
                {
                    viewschoolmarksfile.Visible = true;
                    lblschoolmarksText.Visible = false;
                }
                else
                {
                    viewschoolmarksfile.Visible = false;
                    lblschoolmarksText.Visible = true;
                }
                LinkButton viewpersondisabilityfile = (LinkButton)e.Row.FindControl("persondisabilityfilelink");
                Label lblpersondisabilityText = (Label)e.Row.FindControl("lblpersondisabilityfile");
                string persondisabilityfilepath = DataBinder.Eval(e.Row.DataItem, "PERSON_DESIBLITY_FILE") as string;

                if (persondisabilityfilepath != null && persondisabilityfilepath != string.Empty)
                {
                    viewpersondisabilityfile.Visible = true;
                    lblpersondisabilityText.Visible = false;
                }
                else
                {
                    viewpersondisabilityfile.Visible = false;
                    lblpersondisabilityText.Visible = true;
                }
                LinkButton viewpanfile = (LinkButton)e.Row.FindControl("panfilelink");
                Label lblpanText = (Label)e.Row.FindControl("lblpanfile");
                string panfilepath = DataBinder.Eval(e.Row.DataItem, "PANCARD_FILE") as string;

                if (panfilepath != null && panfilepath != string.Empty)
                {
                    viewpanfile.Visible = true;
                    lblpanText.Visible = false;
                }
                else
                {
                    viewpanfile.Visible = false;
                    lblpanText.Visible = true;
                }
                LinkButton viewcastefile = (LinkButton)e.Row.FindControl("castefilelink");
                Label lblcasteText = (Label)e.Row.FindControl("lblcastefile");
                string castefilepath = DataBinder.Eval(e.Row.DataItem, "CASTE_CERTIFICATE") as string;

                if (castefilepath != null && castefilepath != string.Empty)
                {
                    viewcastefile.Visible = true;
                    lblcasteText.Visible = false;
                }
                else
                {
                    viewcastefile.Visible = false;
                    lblcasteText.Visible = true;
                }

                LinkButton viewrationfile = (LinkButton)e.Row.FindControl("rationcardfilelink");
                Label lblrationText = (Label)e.Row.FindControl("lblrationcardfile");
                string rationfilepath = DataBinder.Eval(e.Row.DataItem, "RATION_CARD_FILE") as string;

                if (rationfilepath != null && rationfilepath != string.Empty)
                {
                    viewrationfile.Visible = true;
                    lblrationText.Visible = false;
                }
                else
                {
                    viewrationfile.Visible = false;
                    lblrationText.Visible = true;
                }


                LinkButton viewdivrocefile = (LinkButton)e.Row.FindControl("divorcefilelink");
                Label lbldivorceText = (Label)e.Row.FindControl("lbldivorcefile");
                string divorcefilepath = DataBinder.Eval(e.Row.DataItem, "DIVORCE_CERTIFICATE") as string;

                if (divorcefilepath != null && divorcefilepath != string.Empty)
                {
                    viewdivrocefile.Visible = true;
                    lbldivorceText.Visible = false;
                }
                else
                {
                    viewdivrocefile.Visible = false;
                    lbldivorceText.Visible = true;
                }

                LinkButton viewbankdetfile = (LinkButton)e.Row.FindControl("bankdetailslink");
                Label lblbankdetText = (Label)e.Row.FindControl("lblbankdetails");
                string bankdetfilepath = DataBinder.Eval(e.Row.DataItem, "BANK_DETAILS_FILE") as string;

                if (bankdetfilepath != null && bankdetfilepath != string.Empty)
                {
                    viewbankdetfile.Visible = true;
                    lblbankdetText.Visible = false;
                }
                else
                {
                    viewbankdetfile.Visible = false;
                    lblbankdetText.Visible = true;
                }

                LinkButton viewotherstudyfile = (LinkButton)e.Row.FindControl("othercertlink");
                Label lblotherstudyText = (Label)e.Row.FindControl("lblothercert");
                string otherstudyfilepath = DataBinder.Eval(e.Row.DataItem, "OTHER_STUDY_CERTIFICATE_FILE") as string;

                if (otherstudyfilepath != null && otherstudyfilepath != string.Empty)
                {
                    viewotherstudyfile.Visible = true;
                    lblotherstudyText.Visible = false;
                }
                else
                {
                    viewotherstudyfile.Visible = false;
                    lblotherstudyText.Visible = true;
                }

                LinkButton viewdeathfile = (LinkButton)e.Row.FindControl("deathlink");
                Label lbldeathText = (Label)e.Row.FindControl("lbldeathfile");
                string deathfilepath = DataBinder.Eval(e.Row.DataItem, "DEATH_CERTIFICATE") as string;

                if (deathfilepath != null && deathfilepath != string.Empty)
                {
                    viewdeathfile.Visible = true;
                    lbldeathText.Visible = false;
                }
                else
                {
                    viewdeathfile.Visible = false;
                    lbldeathText.Visible = true;
                }

                LinkButton viewbackrationfile = (LinkButton)e.Row.FindControl("backrationfilelink");
                Label lblbackrationText = (Label)e.Row.FindControl("lblbackrationfile");
                string backrationfilepath = DataBinder.Eval(e.Row.DataItem, "BACK_RATION_CARD_FILE") as string;

                if (backrationfilepath != null && backrationfilepath != string.Empty)
                {
                    viewbackrationfile.Visible = true;
                    lblbackrationText.Visible = false;
                }
                else
                {
                    viewbackrationfile.Visible = false;
                    lblbackrationText.Visible = true;
                }
            }
        }      
    }
}