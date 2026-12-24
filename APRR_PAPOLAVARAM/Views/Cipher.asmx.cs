using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Services;
using emBridge.Models.RequestData;
using emBridge.Models.ResponseData;
using emBridge;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.IO;
using System.Web.Script.Services;

namespace APRR_PAPOLAVARAM.Views
{
    /// <summary>
    /// Summary description for Cipher
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
   [System.Web.Script.Services.ScriptService]
    public class Cipher : System.Web.Services.WebService
    {

        [WebMethod]
        public string HelloWorld()
        {
            return "Hello World";
        }

        [WebMethod]
     
        public  string Encrypt(AjaxRetquest jsonData)
        {
            emBridge.emBridgeLib bridge = new emBridge.emBridgeLib(ConfigurationSettings.AppSettings.Get("licPath"), ConfigurationSettings.AppSettings.Get("logPath"));
            try
            {
                //JObject jObject = JObject.Parse(jsonData);
                //var jData = jObject["datatosend"];
                var jsonReq = "";
                switch (jsonData.Type)
                {
                    case "ListToken":
                        ListTokenRequest listTokenRequest = JsonConvert.DeserializeObject<ListTokenRequest>(jsonData.Data);
                        Request requestToken = bridge.encListToken(listTokenRequest);
                        jsonReq = JsonConvert.SerializeObject(requestToken);
                        break;
                    case "ListCertificate":
                        ListCertificateRequest listCertificateRequest = JsonConvert.DeserializeObject<ListCertificateRequest>(jsonData.Data);
                        Request requestCert = bridge.encListCertificate(listCertificateRequest);
                        jsonReq = JsonConvert.SerializeObject(requestCert);
                        break;
                    case "PKCSSign":
                        PKCSSignRequest pKCSSignRequest = JsonConvert.DeserializeObject<PKCSSignRequest>(jsonData.Data);
                        Request requestSign = bridge.encPKCSSign(pKCSSignRequest);
                        jsonReq = JsonConvert.SerializeObject(requestSign);
                        break;
                    case "PKCSBulkSign":
                        string path = ConfigurationSettings.AppSettings.Get("PdfInputPath");
                        PKCSBulkPdfHashSignRequest pKCSBulkPdfHashSignRequest = JsonConvert.DeserializeObject<PKCSBulkPdfHashSignRequest>(jsonData.Data);
                        pKCSBulkPdfHashSignRequest.TempFolder = ConfigurationSettings.AppSettings.Get("tempDirectory");
                        List<emBridgeSignerInput> bulkInput = new List<emBridgeSignerInput>();
                        if (Directory.Exists(path))
                        {
                            string[] filePaths = Directory.GetFiles(path, "*.pdf");
                            foreach (string filePath in filePaths)
                            {
                                string docID = Path.GetFileName(filePath);
                                byte[] fileBytes = System.IO.File.ReadAllBytes(filePath);
                                string fileBas64 = Convert.ToBase64String(fileBytes);
                                emBridgeSignerInput input = new emBridgeSignerInput(fileBas64,docID, "Bengaluru", "Testing", "eMudhra Limited", true, emBridge.Enum.PageTobeSigned.First, emBridge.Enum.Coordinates.BottomRight);
                                bulkInput.Add(input);
                            }
                        }
                        pKCSBulkPdfHashSignRequest.BulkInput = bulkInput;
                        Request requestPkcsBulkSign = bridge.encPKCSBulkSign(pKCSBulkPdfHashSignRequest);
                        jsonReq = JsonConvert.SerializeObject(requestPkcsBulkSign);
                        break;
                }

                return jsonReq;
            }
            catch (Exception)
            {

                throw;
            }
        }

         [WebMethod]
        public  string Decrypt(AjaxRetquest jsonData)
        {
            emBridge.emBridgeLib bridge = new emBridge.emBridgeLib(ConfigurationSettings.AppSettings.Get("licPath"), ConfigurationSettings.AppSettings.Get("logPath"));
            try
            {
                var jsonReq = "";
                switch (jsonData.Type)
                {
                    case "ListToken":
                        ResponseDataListProviderToken requestToken = bridge.decListToken(jsonData.Data);
                        jsonReq = JsonConvert.SerializeObject(requestToken);
                        break;
                    case "ListCertificate":
                        CertificateFilter filter = new CertificateFilter();
                        filter.isNotExpired = true;
                        ResponseDataListPKCSCertificate requestCert = bridge.decListCertificate(jsonData.Data, filter);
                        jsonReq = JsonConvert.SerializeObject(requestCert);
                        break;
                    case "PKCSSign":
                        ResponseDataPKCSSign requestSign = bridge.decPKCSSign(jsonData.Data);
                        jsonReq = JsonConvert.SerializeObject(requestSign);
                        break;
                    case "PKCSBulkSign":
                        ResponseDataPKCSBulkSign requestBulkSign = bridge.decPKCSBulkSign(jsonData.Data, jsonData.TempFilePath);
                        System.IO.File.Delete(jsonData.TempFilePath);
                        jsonReq = JsonConvert.SerializeObject(requestBulkSign);
                        break;
                }
                return jsonReq;
            }
            catch (Exception)
            {

                throw;
            }
        }

    }

    public class AjaxRetquest
    {
        public string Type { get; set; }
        public string Data { get; set; }
        public string TempFilePath { get; set; }
    }
}
