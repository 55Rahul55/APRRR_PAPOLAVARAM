using DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAL
{
   public class SignBAL
    {
        public DataTable ValidateSign(string Userid,string tokenid)
        {
            SignDAL obj = new SignDAL();
            return obj.ValidateSign(Userid,tokenid);
        }
        public DataTable Insert_Sign_Details(string Userid, string Roleid, string Projectid, string Reqid, string PNID, string DDID, string SignedText, string EncText, string createdby)
        {
            SignDAL obj = new SignDAL();
            return obj.Insert_Sign_Details(Userid, Roleid, Projectid, Reqid, PNID, DDID, SignedText, EncText, createdby);
        }
        public DataTable Insert_Sign_Details_scheme(string Userid, string Roleid, string Distid, string mandalid, string villageid, string habitation, string SignedText, string EncText, string createdby)
        {
            SignDAL obj = new SignDAL();
            return obj.Insert_Sign_Details_scheme(Userid, Roleid, Distid, mandalid, villageid, habitation, SignedText, EncText, createdby);
        }
    }
}
