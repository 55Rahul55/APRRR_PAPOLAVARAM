using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Net;
using System.Web.Script.Serialization;
using System.Text;
using Newtonsoft.Json;
using System.IO;
using System.Web.Services;
using APRR_PAPOLAVARAM.Utillities;
using DAL;
using BAL;

namespace APRR_PAPOLAVARAM.Views
{
    public partial class TreesStructuresMobileData : System.Web.UI.Page
    {
        UsersBAL obj = new UsersBAL();
        protected void Page_Load(object sender, EventArgs e)
        {

        }


        [WebMethod]
        public static string Get_TreesStructure_MobileData(string Singleparam)
        {
            string jsonResult = "";
            try
            {

                UsersBAL obj = new UsersBAL();
                JavaScriptSerializer js = new JavaScriptSerializer();
                string json = js.Serialize(Singleparam);

                DataTable dt = obj.Get_TreesStructure_MobileData(Singleparam);
                if (dt.Rows.Count > 0)
                {
                    jsonResult = JsonConvert.SerializeObject(dt);
                    jsonResult.Replace(@"\", string.Empty);
                }

            

            }

            catch (Exception ex)
            {

                jsonResult = JsonConvert.SerializeObject(ex.Message.ToString());
                jsonResult.Replace(@"\", string.Empty);
            }
            return jsonResult;


        }
    }
}