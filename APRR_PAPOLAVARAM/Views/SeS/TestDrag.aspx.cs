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
using System.Web.Services;
using Newtonsoft.Json;
using System.Web.Script.Serialization;




namespace APRR_PAPOLAVARAM.Views.SeS
{
    public partial class TestDrag : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

            if (!IsPostBack)
            {

                BindOccupations();
            }
          
        }


        private void BindOccupations()
        {
            sesDropdownBal obj = new sesDropdownBal();
            DataTable dt = obj.GetOccupations();

            ListBox1.Items.Clear();
            try
            {
                if (dt.Rows.Count > 0)
                {
                    ListBox1.DataSource = dt;
                    ListBox1.DataTextField = "Occupation";
                    ListBox1.DataValueField = "Occupationid";
                    ListBox1.DataBind();
                }
                //ListBox1.Items.Insert(0,new ListItem("select","0"));
               // ListBox2.Items.Insert(0, new ListItem("selected", "0"));

            }
            catch (Exception ex)
            {

                ex.Message.ToString();
            }

        }






        protected void Button1_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            dt.Columns.AddRange(new DataColumn[1] {new DataColumn ("occupation",typeof(string)) });
           
            foreach(ListItem item in ListBox1.Items)
            {

                if(item.Selected)
                {
                    DataRow _row = dt.NewRow();
                    _row["occupation"] = item.Text.ToString();
                  


                    dt.Rows.Add(_row);
                }

                ListBox2.DataSource = dt;
                ListBox2.DataValueField = "occupation";
                ListBox2.DataBind();
                ViewState["occudata"] = dt;

            }
           
            // dt.Rows.Add();

            //ListBox2.Items.Add(item);
            //ListBox1.Items.Remove(item);


        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            //if (ListBox2.SelectedIndex != -1)
            //{
            //    ListBox1.Items.Add(ListBox2.SelectedItem);
            //    ListBox2.Items.Remove(ListBox2.SelectedItem);
            //}



        }
    }
}
