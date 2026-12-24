using DAL;
using DAL.VModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAL
{
    public class FormVBAL
    {
        public int InsertFormVBAL(FormVVM formv)
        {
            FormVDAL fdal = new FormVDAL();
            return fdal.InsertFormVDetailsDAL(formv);
        }
    }
}
