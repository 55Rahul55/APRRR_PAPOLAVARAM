using Newtonsoft.Json;
using Pirate_Cell;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;
using BAL;
using DAL;
using System.Reflection;

namespace APRR_PAPOLAVARAM.Views.SesV3
{
    public partial class SesHHINDDetails_GS : System.Web.UI.Page
    {
        sesDropdownBal obj = new sesDropdownBal();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindHabitations();
                ViewState["FamilyDetails"] = null;
            }

            UsersDAL portalUser = (UsersDAL)HttpContext.Current.Session["PortalUser"];


            if (portalUser != null)
            {
                string createdby = portalUser.UserID.ToString();
                hdnCreatedby.Value = createdby;
            }
        }

        public void BindHabitations()
        {
            try
            {
                DataTable dtHabitations = new DataTable();

                dtHabitations = obj.GetHabitations();

                //for(int i=0; i < dtHabitations.Rows.Count; i++)
                //{
                //    dtHabitations.Rows[i]["HABITATION_NAME"] = dtHabitations.Rows[i]["HABITATION_NAME"].ToString().ToUpper();
                //}
                if (dtHabitations.Rows.Count > 0)
                {
                    ddlhabitation.DataSource = dtHabitations;
                    ddlhabitation.DataTextField = "HABITATION_NAME"; //SachivalayamID SachivalayamName
                    ddlhabitation.DataValueField = "HABITATION_ID";
                    ddlhabitation.DataBind();
                }
                ddlhabitation.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "00"));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        protected void ddlhabitation_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindCluster();
        }
        public void BindCluster()
        {
            try
            {
                DataTable dtfamilyrelations = new DataTable();
                dtfamilyrelations = obj.GetCluster(ddlhabitation.SelectedValue.ToString());
                if (dtfamilyrelations.Rows.Count > 0)
                {
                    ddlcluster.DataSource = dtfamilyrelations;
                    ddlcluster.DataTextField = "CLUSTER_ID"; //SachivalayamID SachivalayamName
                    ddlcluster.DataValueField = "CLUSTER_ID";
                    ddlcluster.DataBind();
                }
                ddlcluster.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "00"));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected async void btnGetData_Click(object sender, EventArgs e)
        {
            string aadhar = txtAadharNo.Text.Trim();
            FetchDetails(aadhar);
            BindExistingDetails();
            //string apiResponse = await FetchDetails(aadhar);

        }

        public void BindExistingDetails()
        {
            try
            {
                DataTable dt = new DataTable();

                if (txthhsid.Text != "")
                {
                    dt = obj.Get_HHSWiseData_SES(txthhsid.Text);
                }

                if(dt.Rows.Count > 0)
                {
                    divExistFam.Visible = true;
                    ExistFamGrid.DataSource = dt;
                    ExistFamGrid.DataBind();
                    btnsave.Enabled = false;

                    divFamDet.Visible = false;
                    btnsave.Visible = false;
                }
                else
                {
                    divExistFam.Visible = false;
                    ExistFamGrid.DataSource = null;
                    ExistFamGrid.DataBind();
                    btnsave.Enabled = true;

                    divFamDet.Visible = true;
                    btnsave.Visible = true;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void FetchDetails(string aadharno)
        {
            DataTable dtDetails = CreateDataTableFromModel<AadharDetailsModel>();


            

            try
            {

                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12
                                                 | SecurityProtocolType.Tls11
                                                 | SecurityProtocolType.Tls;


                using (HttpClient client = new HttpClient())
                {
                    try
                    {

                        HttpRequestMessage request = new HttpRequestMessage();
                        request.Method = HttpMethod.Post;
                        request.RequestUri = new Uri("https://gramawardsachivalayam.ap.gov.in/GSWSAPINew/api/thirdparty/getHHdetailsbyUIDOther");

                        request.Headers.Add("dept", "RANDRWATER");
                        request.Headers.Add("key", "79743E5143862FA21ACAA143A4D418788BCA843BAC5A7956BEEB476469");

                        var input = new
                        {
                            aadhaarNum = aadharno

                        };
                        var inputJson = (new JavaScriptSerializer()).Serialize(input);
                        request.Content = new StringContent(inputJson, System.Text.Encoding.UTF8, "application/json");
                        HttpResponseMessage response = client.SendAsync(request).GetAwaiter().GetResult();

                        if (response.IsSuccessStatusCode)
                        {
                            string jsonResponse = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
                            if (jsonResponse != "")
                            {
                                ResponseDTO resdto = JsonConvert.DeserializeObject<ResponseDTO>(jsonResponse);
                                if (resdto != null && resdto.Result.Count > 0)
                                {
                                    foreach (var item in resdto.Result)
                                    {
                                        var decrypteddata = cipher._DecryptDES(Convert.ToString(item.encryptedData), "eJFJ3buUuiqWGMEmZL+CsLQff5/0rhDhd+FoZrpKkXuXgvjMq9euWgwA/8VJxEr7");
                                        AadharDetailsModel aadharDetails = JsonConvert.DeserializeObject<AadharDetailsModel>(decrypteddata);
                                        AddModelToDataTable(dtDetails, aadharDetails);
                                        //InsertData(aadharDetails);
                                    }
                                }
                            }

                            if (dtDetails.Rows.Count > 0)
                            {
                                txthhsid.Text = "";
                                //txtGSWSHabitation.Text = "";
                                //txtGSWSCluster.Text = "";
                                ddlhabitation.ClearSelection();
                                ddlcluster.ClearSelection();
                                familydetgrid.DataSource = null;
                                familydetgrid.DataBind();

                                ViewState["FamilyDetails"] = dtDetails;
                                txthhsid.Text = dtDetails.Rows[0]["HHID"].ToString().Trim();
                                //txtGSWSHabitation.Text = dtDetails.Rows[0]["HABITATION_NAME"].ToString().Trim();
                                //txtGSWSCluster.Text = dtDetails.Rows[0]["CLUSTERCODE"].ToString().Trim();

                                if (!string.IsNullOrEmpty(Convert.ToString(dtDetails.Rows[0]["HABITATION_NAME"])))
                                {
                                    DataTable dtHabitations = obj.GetHabitations();
                                    DataTable dt_ses_gsws_habitations = obj.Get_SES_GSWSAPI_Habitations();
                                    if (dtHabitations.Rows.Count > 0)
                                    {
                                        for(int i=0; i < dt_ses_gsws_habitations.Rows.Count; i++)
                                        {
                                            if (!string.IsNullOrEmpty(Convert.ToString(dt_ses_gsws_habitations.Rows[i]["GSWS_API_HABITATION_NAME"])))
                                            {
                                                if (dt_ses_gsws_habitations.Rows[i]["GSWS_API_HABITATION_NAME"].ToString().Trim() == dtDetails.Rows[0]["HABITATION_NAME"].ToString().Trim())
                                                {
                                                    ddlhabitation.Items.FindByValue(dt_ses_gsws_habitations.Rows[i]["HABITATION_ID"].ToString()).Selected = true;
                                                    BindCluster();
                                                }
                                            }
                                        }
                                    }
                                    
                                    if(ddlcluster.Items.Count > 0)
                                    {
                                        if (dtDetails.Rows[0]["CLUSTERCODE"].ToString().Trim() != "")
                                        {
                                            if (ddlcluster.Items.FindByText(dtDetails.Rows[0]["CLUSTERCODE"].ToString().Trim())!=null)
                                            {
                                                ddlcluster.Items.FindByText(dtDetails.Rows[0]["CLUSTERCODE"].ToString().Trim()).Selected = true;
                                            }
                                          
                                        }
                                    }
                                }

                                familydetgrid.DataSource = dtDetails;
                                familydetgrid.DataBind();

                                btnsave.Visible = true;
                            }
                        }
                        else
                        {
                            string error = $"Error: {response.StatusCode} - {response.ReasonPhrase}";


                        }
                    }
                    catch (HttpRequestException httpEx)
                    {
                        string error = $"HTTP Request Exception: {httpEx.Message}";


                    }
                    catch (Exception ex)
                    {
                        string error = $"General Exception: {ex.Message}\nStack Trace: {ex.StackTrace}";


                    }
                }
            }
            catch (Exception ex)
            {


            }
        }


        public void InsertData(AadharDetailsModel aadharDetails)
        {
            try
            {
                DataTable dt = obj.InsertData(aadharDetails);
                if(dt.Rows.Count > 0)
                {
                    if(dt.Rows[0]["ID"].ToString().Trim() == "1")
                    {
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success','Inserted Successfully','success');", true);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Error','Failed to Insert','error');", true);
                    }
                    
                }
            }
            catch (Exception ex)
            {
                string error = $"General Exception: {ex.Message}\nStack Trace: {ex.StackTrace}";
            }
        }


        public static DataTable CreateDataTableFromModel<T>()
        {
            DataTable dtDet = new DataTable(typeof(T).Name);
            PropertyInfo[] properties = typeof(T).GetProperties();

            foreach(PropertyInfo prop in properties)
            {
                dtDet.Columns.Add(prop.Name, Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType);
            }
            return dtDet;
        }

        public static void AddModelToDataTable<T>(DataTable table, T model)
        {
            DataRow row = table.NewRow();

            foreach (PropertyInfo prop in typeof(T).GetProperties())
            {
                object value = prop.GetValue(model) ?? DBNull.Value;
                row[prop.Name] = value;
            }
            table.Rows.Add(row);
        }

        protected void familydetgrid_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if(e.Row.RowType == DataControlRowType.DataRow)
            {
                DropDownList ddlRelation = (DropDownList)e.Row.FindControl("ddlRelation");

                if(ddlRelation != null)
                {
                    DataTable dt = obj.GetRelations();

                    ddlRelation.DataSource = dt;
                    ddlRelation.DataTextField = "RelationDesc";
                    ddlRelation.DataValueField = "RelationID";
                    ddlRelation.DataBind();
                }
                ddlRelation.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "00"));
            }
        }

        protected void btnsave_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dtDetails = ViewState["FamilyDetails"] as DataTable;
                for (int i = 0; i < familydetgrid.Rows.Count; i++)
                {
                    GridViewRow row = familydetgrid.Rows[i];

                    DropDownList ddlRelationship = (DropDownList)row.FindControl("ddlRelation");

                    if(ddlRelationship != null)
                    {
                      
                        dtDetails.Rows[i]["RELATIONSHIP"] = ddlRelationship.SelectedItem.Text.Trim();
                    }
                }

                foreach(DataRow row in dtDetails.Rows)
                {
                    AadharDetailsModel aadhaarDetails = MaptoModel<AadharDetailsModel>(row);
                    aadhaarDetails.CREATED_BY = hdnCreatedby.Value;
                    aadhaarDetails.SES_HABITATION_NAME = ddlhabitation.SelectedItem.Text.ToString().Trim();
                    aadhaarDetails.SES_CLUSTER_ID = ddlcluster.SelectedValue.ToString().Trim();
                    InsertData(aadhaarDetails);
                }
                obj.InsertDataSubtables(dtDetails.Rows[0]["HHID"].ToString());
            }
            catch (Exception ex)
            {
                string error = $"General Exception: {ex.Message}\nStack Trace: {ex.StackTrace}";
            }
        }

        public T  MaptoModel<T>(DataRow row) where T : new()
        {
            T obj = new T();
            foreach(var prop in typeof(T).GetProperties())
            {
                if (!prop.CanWrite) continue;

                if(row.Table.Columns.Contains(prop.Name) && row[prop.Name] != DBNull.Value)
                {
                    try
                    {
                        var propType = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;
                        object safeValue = Convert.ChangeType(row[prop.Name], propType);
                        prop.SetValue(obj, safeValue);
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                }
            }
            return obj;
        }
    }



    public class ApiResponse
    {
        public int Status { get; set; }
        public string Message { get; set; }
        public List<AadharDetailsModel> Result { get; set; }
    }
    public class ResponseDTO
    {

        public string status { get; set; }
        public string Reason { get; set; }
        public List<Result> Result { get; set; }
    }
    public class Result
    {
        public string encryptedData { get; set; }
    }

}