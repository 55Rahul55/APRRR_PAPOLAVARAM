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

namespace APRR_PAPOLAVARAM.Views.SesV2
{
    public partial class eSignConcept : System.Web.UI.Page
    {
        sesDropdownBal obj = new sesDropdownBal();
        protected void Page_Load(object sender, EventArgs e)
        {
            Get_Remarks();
        }
        public void Get_Remarks()
        {

            try
            {
                string Remarks = string.Empty; string Officername = string.Empty; string officerDesignation = string.Empty; string Date = string.Empty;

                DataTable dtremarks = new DataTable();
                dtremarks = obj.Get_Remarks(); //DB data 

                //Remarks OfficerName OfficerDesignation CreatedDate

                string dynamictag = string.Empty;

                for(int i=0; i<= (dtremarks.Rows.Count-1); i++)
                {
                    //dynamictag = dynamictag + "<p> " + dtremarks.Rows[i]["Remarks"].ToString()  + "</p> <div class='row m-0'> <div class='col-sm-9'> <p><b>Date</b>:- " + dtremarks.Rows[i]["CreatedDate"].ToString() + "</p>" +
                    //                "</div> <div class='col-sm-3'> <div class='hero-image'> " + dtremarks.Rows[i]["OfficerName"].ToString() + " <br /> (<b>" + dtremarks.Rows[i]["OfficerDesignation"].ToString() + " </b>)" +
                    //                    "</div></div></div> <hr />"; 
                    dynamictag = dynamictag + "<div> <div class='row m-0'> <div class='col-md-8'> <p class='m-0 green'>" + dtremarks.Rows[i]["Remarks"].ToString() + "</p>" +
                                            "<p class='m-0'><b>Date:</b> " + dtremarks.Rows[i]["CreatedDate"].ToString() + "</p>" +
                                        "</div> <div class='col-md-4'> <div class='hero-image1'>  <p class='m-0'>" + dtremarks.Rows[i]["OfficerName"].ToString() + "</p>" +
                                                "<p class='m-0'>(" + dtremarks.Rows[i]["OfficerDesignation"].ToString() + ")</p> <img src='Images/digitally-signed.png' />" +
                                            "</div> </div> </div> </div> <hr />";
                }
                lblsetoneremarks.Text=dynamictag;



            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}