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
using iTextSharp.text;
using iTextSharp.text.html.simpleparser;
using iTextSharp.text.pdf;
using Newtonsoft.Json;

namespace APRR_PAPOLAVARAM.Views.SeS
{
    public partial class PrintForm : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            DataTable dtprint = Session["ColonyDetailsData"] as DataTable;
            gvColonydetails.DataSource = dtprint;
            gvColonydetails.DataBind();


           
            DataTable dtprint2 = Session["AminitiesData"] as DataTable;
            gridtable.DataSource = dtprint2;
            gridtable.DataBind();

        }
    }
}