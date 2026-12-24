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
    public partial class fetchfamilydetailsGS : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnget_Click(object sender, EventArgs e)
        {
            FetchDetails(txtaadhar.Text);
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
                            if (dtDetails.Rows.Count>0)
                            {
                                grddetails.DataSource = dtDetails;
                                grddetails.DataBind();
                            }
                            else
                            {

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
        public static DataTable CreateDataTableFromModel<T>()
        {
            DataTable dtDet = new DataTable(typeof(T).Name);
            PropertyInfo[] properties = typeof(T).GetProperties();

            foreach (PropertyInfo prop in properties)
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
    }
}