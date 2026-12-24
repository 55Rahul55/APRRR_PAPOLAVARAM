using DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace BAL
{

    public class TokenEncryBAL
    {
        public DataTable Insert_DigitalToken_UserRecordWiseHashCode_Details(string ProjectID, string UniqueID, string Token_ID, string DigitalTokenKeyID, string SigningText, string HashCode, string CreatedBy)
        {
            TokenEncryDAL obj = new TokenEncryDAL();
            return obj.Insert_DigitalToken_UserRecordWiseHashCode_Details( ProjectID,  UniqueID,  Token_ID,  DigitalTokenKeyID,  SigningText,  HashCode,  CreatedBy);
        }
        public DataTable InsertSample(string ProjectID, string ProjectName, string TokenNo, string TokenName, string CreatedBy)
        {
            TokenEncryDAL obj = new TokenEncryDAL();
            return obj.InsertSample(ProjectID, ProjectName, TokenNo, TokenName, CreatedBy);
        }

    }

    
}
