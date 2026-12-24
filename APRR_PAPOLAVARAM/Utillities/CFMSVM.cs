using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace APRR_PAPOLAVARAM.Utillities
{
    public class Root
    {
        public MsgHdr MsgHdr { get; set; }
        public MsgBdy MsgBdy { get; set; }
    }
    public class MsgBdy
    {
        public List<Bnf> Bnf { get; set; }
        public Adjustment Adjustment { get; set; }
        //public Invoice Invoice { get; set; }
        //public Adjustment Adjustment { get; set; }
    }
    public class Bnf
    {
        public BnfHdr BnfHdr { get; set; }

    }

    public class MsgHdr
    {
        public string FLAG { get; set; }
        public string TID { get; set; }
        public string DDO { get; set; }
        public string STYPE { get; set; }
        public string HOA { get; set; }
        public string VCATEG { get; set; }
        public string DMODE { get; set; }
        public string TGAMT { get; set; }
        public string TDAMT { get; set; }
        public string TNAMT { get; set; }
        public string SDESC { get; set; }
        public string TBNF { get; set; }
    }
    public class BnfHdr
    {
        public string BCODE { get; set; }
        public string RRNo { get; set; }
        public string BNAME { get; set; }
        public string ACCNO { get; set; }
        public string IFSC { get; set; }
        public int GAMT { get; set; }
        //public string GSTIN { get; set; }
        public int DAMT { get; set; }
        public int NAMT { get; set; }
        public int TDCNT { get; set; }
    }
    public class Adjustment
    {
        public string DDO { get; set; }
        public string HOA { get; set; }
        public int GAMT { get; set; }
    }

    public class BaseResponse
    {
        public int StatusCode { get; set; }
        public string ResponseMessage { get; set; }
    }
    public class BaseClient
    {
        readonly HttpClient client;
        readonly BaseResponse baseresponse;

        public BaseClient(string baseAddress, string username, string password)
        {
            //HttpClientHandler handler = new HttpClientHandler()
            //{
            //    Proxy = new WebProxy("http://127.0.0.1:8888"),
            //    UseProxy = false,
            //};

            client = new HttpClient();
            client.BaseAddress = new Uri(baseAddress);
            client.DefaultRequestHeaders.Accept.Clear();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            var byteArray = Encoding.ASCII.GetBytes(username + ":" + password);

            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));

            baseresponse = new BaseResponse();

        }

        public async Task<BaseResponse> GetCallAsync(string endpoint, Root rts)
        {
            try
            {
                ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
                Root rt = rts;
                string con = Newtonsoft.Json.JsonConvert.SerializeObject(rt);
                var stringcontent = new StringContent(con, Encoding.UTF8, "application/json");
                HttpResponseMessage response = await client.PostAsync(endpoint + "/", stringcontent).ConfigureAwait(false);
                if (response.IsSuccessStatusCode)
                {
                    baseresponse.ResponseMessage = await response.Content.ReadAsStringAsync();
                    baseresponse.StatusCode = (int)response.StatusCode;
                }
                else
                {
                    baseresponse.ResponseMessage = await response.Content.ReadAsStringAsync();
                    baseresponse.StatusCode = (int)response.StatusCode;
                }
                return baseresponse;
            }
            catch (Exception ex)
            {
                baseresponse.StatusCode = 0;
                baseresponse.ResponseMessage = (ex.Message ?? ex.InnerException.ToString());
            }
            return baseresponse;
        }

        public Root Getmodel()
        {
            Root rt = new Root();
            MsgHdr mh = new MsgHdr();
            mh.FLAG = "50021";
            mh.TID = "APCOSBeqwI191131821";
            mh.DDO = "05010702001";
            mh.STYPE = "302";
            mh.HOA = "2014001140010010011VN";
            mh.VCATEG = "Z006,Z001,ZP";
            mh.DMODE = "113";
            mh.TGAMT = "37408";
            mh.TDAMT = "1582";
            mh.TNAMT = "35826";
            mh.SDESC = "APCOS BILL-6110604";
            mh.TBNF = "3";
            rt.MsgHdr = mh;
            Adjustment adj = new Adjustment();
            adj.DDO = "05010702001";
            adj.HOA = "8009601030130001001VN";
            adj.GAMT = Convert.ToInt32("314");
            List<Bnf> lstbn = new List<Bnf>();

            MsgBdy mb = new MsgBdy();

            DataTable dt = GetBenfs();
            foreach (DataRow dr in dt.Rows)
            {
                Bnf bn = new Bnf();
                BnfHdr nh = new BnfHdr();
                nh.BCODE = dr["BCODE"].ToString();
                nh.RRNo = dr["RRNo"].ToString();
                nh.BNAME = dr["BNAME"].ToString();
                nh.ACCNO = dr["ACCNO"].ToString();
                nh.IFSC = dr["IFSC"].ToString();
                nh.GAMT = Convert.ToInt32(dr["GAMT"].ToString());
                nh.DAMT = Convert.ToInt32(dr["DAMT"].ToString());
                nh.NAMT = Convert.ToInt32(dr["NAMT"].ToString());
                nh.TDCNT = Convert.ToInt32(dr["TDCNT"].ToString());
                bn.BnfHdr = nh;
                lstbn.Add(bn);

            }
            mb.Bnf = lstbn;
            mb.Adjustment = adj;
            rt.MsgBdy = mb;
            return rt;
        }

        public DataTable GetBenfs()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("BCODE");
            dt.Columns.Add("RRNo");
            dt.Columns.Add("BNAME");
            dt.Columns.Add("ACCNO");
            dt.Columns.Add("IFSC");
            dt.Columns.Add("GAMT");

            dt.Columns.Add("DAMT");
            dt.Columns.Add("NAMT");
            dt.Columns.Add("TDCNT");
            dt.Rows.Add("800019", "APCOSRRNO", "APCOSOFFICE", "34195558768798", "SBIN0012909", "13537", "1268", "12269", "0");
            dt.Rows.Add("1000022554", "1008155165", "MADHURI DULIPUDI", "3266587699", "SBIN0007953", "13087", "0", "13087", "0");
            dt.Rows.Add("1000048034", "1008174556", "VENKATAMMA KADIRI", "4871010012346", "SBIN0002764", "10470", "0", "10470", "0");

            return dt;
        }
    }
    //public class BnfItem
    //{
    //    public string DHOA { get; set; }
    //    public string DHAMT { get; set; }
    //    public string DCD { get; set; }
    //    public string DHDES { get; set; }
    //    public string LAON1 { get; set; }
    //    public string LOAN2 { get; set; }
    //}
}