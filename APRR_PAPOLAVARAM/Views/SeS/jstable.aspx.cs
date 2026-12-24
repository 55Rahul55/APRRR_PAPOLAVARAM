using BAL;
using DAL;
using System;
using System.Data;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Script.Serialization;
using System.Web.Services;
using APRR_PAPOLAVARAM.Utillities;
using System.Configuration;
using System.IO;
using System.Text.RegularExpressions;


namespace APRR_PAPOLAVARAM.Views.SeS
{
    public partial class jstable : System.Web.UI.Page
    {
        sesDropdownBal obj = new sesDropdownBal();
        protected void Page_Load(object sender, EventArgs e)
        {
            
        }
        [WebMethod]
        public static string Get_DistrictMaster()
        {
            string js = "";
            DataTable dtDistricts = new DataTable();
            try
            {
                sesDropdownBal obj = new sesDropdownBal();
                dtDistricts = obj.Get_DistrictMaster();
                if (dtDistricts.Rows.Count > 0)
                {
                    js = JsonConvert.SerializeObject(dtDistricts);
                    js.Replace(@"\", string.Empty);  
                }
            }
            catch (Exception ex)
            {
                js = JsonConvert.SerializeObject(ex.Message.ToString());
                js.Replace(@"\", string.Empty);
            }
            return js;
        }

        [WebMethod]
        public static string Get_Mandal()
        {
            string js = "";
            DataTable dtDistricts = new DataTable();
            try
            {
                if (dtDistricts.Rows.Count > 0)
                {
                    js = JsonConvert.SerializeObject(dtDistricts);
                    js.Replace(@"\", string.Empty);
                }
            }
            catch (Exception ex)
            {
                js = JsonConvert.SerializeObject(ex.Message.ToString());
                js.Replace(@"\", string.Empty);
            }
            return js;
        }



    }
}



    
       