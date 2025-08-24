using CargowiseLibrary.UniversalShipmentRequest;
using LogisticalApi.Models.Settings;
using LogisticalApi.Services.Interface;
using LogisticalApi.Services.Interface.IUniversal;
using Microsoft.Extensions.Options;
using System.IO.Compression;
using System.Net.Http.Headers;
using System.Text;

namespace LogisticalApi.Services.Universal
{
    public class UniversalShipmentRequestService : IUniversalShipmentRequestService
    {
        private readonly AppSettings _appSettings;
        private readonly IMainService _mainService;

        public UniversalShipmentRequestService(
           IOptions<AppSettings> appSettings,
           IMainService mainService)
        {
            _mainService = mainService;
            _appSettings = appSettings.Value;
        }

        public string GetUniversalShipmentRequestFromCargowise(DataTarget dataTarget)
        {
            string content = GenerateShipmentRequest(dataTarget);
            try
            {
                using (var sourceStream = new MemoryStream(Encoding.UTF8.GetBytes(content)))
                {
                    var response = Post(sourceStream);
                    var responseStatus = response.StatusCode;

                    //NLog.Logger((responseStatus == HttpStatusCode.OK ? "Response Received" : "ERROR RESPONSE RECEIVED") + ", Status:- " + (int)responseStatus + " - " + response.ReasonPhrase);

                    if (response.Content != null)
                    {
                        var stream = response.Content.ReadAsStreamAsync().Result;

                        if (response.Content.Headers.ContentEncoding.Contains("gzip", StringComparer.InvariantCultureIgnoreCase))
                        {
                            stream = new GZipStream(stream, CompressionMode.Decompress);
                        }

                        using (var reader = new StreamReader(stream))
                        {
                            var responseContent = reader.ReadToEnd();
                            var universalResponse = _mainService.LoadUniversalResponseDataFromXMLString(responseContent);
                            if (universalResponse.Status == "PRS")
                            {
                                return universalResponse.Data.OuterXml;
                            }
                        }
                    }
                }
                return null;
            }
            catch (Exception)
            {
                return null;
            }
        }

        private string GenerateShipmentRequest(DataTarget dataTarget)
        {
            var dataTargets = new DataTarget[1];
            dataTargets[0] = dataTarget;

            var company = new Company
            {
                Code = "ITM"
            };

            var dataContext = new DataContext
            {
                DataTargetCollection = dataTargets,
                Company = company,
                EnterpriseID = "SWR",
                ServerID = "TRN"
            };

            var shipmentRequest = new ShipmentRequest
            {
                DataContext = dataContext,
            };

            var ShipmentRequestData = new UniversalShipmentRequestData
            {
                ShipmentRequest = shipmentRequest
            };

            return _mainService.ToXML(ShipmentRequestData);
        }

        public HttpResponseMessage Post(Stream content)
        {
            return Request(HttpMethod.Post, content);
        }
        public HttpResponseMessage Request(HttpMethod method, Stream content)
        {
            var requestUri = new Uri(_appSettings.CWApi);
            var requestCompressedResponse = true;
            var username = _appSettings.CWUsername;
            var password = _appSettings.CWPassword;

            using var client = new HttpClient() { Timeout = TimeSpan.FromSeconds(250) };
            var request = new HttpRequestMessage(method, requestUri);
            request.Content = new StreamContent(content);
            request.Content.Headers.ContentType = MediaTypeHeaderValue.Parse("text/xml; charset=utf-8");
            if (requestCompressedResponse)
            {
                request.Headers.AcceptEncoding.Add(new StringWithQualityHeaderValue("gzip"));
            }
            var authorization = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(Encoding.GetEncoding("iso-8859-1").GetBytes(string.Format("{0}:{1}", username, password))));
            request.Headers.Authorization = authorization;

            var send = client.SendAsync(request);
            return send.Result;
        }
    }
}
