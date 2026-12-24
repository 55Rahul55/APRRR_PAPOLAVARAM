using DAL.VModels;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class FormVDAL
    {
        public int InsertFormVDetailsDAL(FormVVM formv)
        {
            SqlConnection con = Connections2.GetConnection();
            //DataTable dthistory = new DataTable(); 
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Form_V_Insert";
                cmd.Parameters.AddWithValue("@ProjectID", formv.ProjectID);
                cmd.Parameters.AddWithValue("@DateOfConsent", formv.DateOfConsent);
                cmd.Parameters.AddWithValue("@NoOfOwners", formv.NoOfOwners);
                cmd.Parameters.AddWithValue("@AadhaarNo", formv.AadhaarNo);
                cmd.Parameters.AddWithValue("@LandOwnerName", formv.AadhaarNo);
                cmd.Parameters.AddWithValue("@MobileNO", formv.MobileNO);
                cmd.Parameters.AddWithValue("@SpouseName", formv.SpouseName);
                cmd.Parameters.AddWithValue("@NameOfFather_Mother", formv.NameOfFather_Mother);
                cmd.Parameters.AddWithValue("@District", formv.District);
                cmd.Parameters.AddWithValue("@Mandal", formv.Mandal);
                cmd.Parameters.AddWithValue("@Panchayat", formv.Panchayat);
                cmd.Parameters.AddWithValue("@Village", formv.Village);
                cmd.Parameters.AddWithValue("@DoorNo", formv.DoorNo);
                cmd.Parameters.AddWithValue("@PinCode", formv.PinCode);
                cmd.Parameters.AddWithValue("@AgreeOfAcquisition", formv.AgreeOfAcquisition);
                cmd.Parameters.AddWithValue("@CreatedBy", formv.CreatedBy);
                cmd.Parameters.AddWithValue("@SystemIP", formv.SystemIP);
                cmd.Parameters.AddWithValue("@FamilyDetails", formv.Form_V_FamilyDetails_Type);
                cmd.Parameters.AddWithValue("@AgricultureDetails", formv.Form_V_AgricultureLandDetails_Type);
                cmd.Parameters.AddWithValue("@NonAgricultureDetails", formv.Form_V_Non_AgricultureLandDetails_Type);
                cmd.Parameters.AddWithValue("@FilePath", formv.FilePath);
                //cmd.Parameters.AddWithValue("@FileName", formv.DoorNo);
                //@UserID
                cmd.Connection = con;
                con.Open();
                int result = cmd.ExecuteNonQuery();
                //SqlDataAdapter da = new SqlDataAdapter(cmd);
                //da.Fill(dthistory);
                //return dthistory;
                return result;
            }
            catch (SqlException sqx)
            {
                throw sqx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }
        }
    }
}
