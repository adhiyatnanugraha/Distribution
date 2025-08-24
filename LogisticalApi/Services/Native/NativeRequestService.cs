using MyNative = CargowiseLibrary.NativeRequest.Native;
using LogisticalApi.Models.Settings;
using LogisticalApi.Services.Interface;
using Microsoft.Extensions.Options;
using System.Net.Http.Headers;
using System.Text;
using CargowiseLibrary.NativeRequest;

namespace LogisticalApi.Services
{
    public class NativeRequestService : INativeRequestService
    {
        private readonly AppSettings _appSettings;
        private readonly IMainService _mainService;
        public NativeRequestService(
            IOptions<AppSettings> appSettings,
            IMainService mainService)
        {
            _appSettings = appSettings.Value;
            _mainService = mainService;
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
        public string GenerateNativeStaffRequest(string Username)
        {
            CriteriaType criteriaType = new();
            criteriaType.Entity = "GlbStaff";
            criteriaType.FieldName = "LoginName";
            criteriaType.Value = Username;

            CriteriaType[] criteriaTypes = new CriteriaType[1];
            criteriaTypes[0] = criteriaType;

            CriteriaGroupType[] criteriaGroupType = new CriteriaGroupType[1];
            criteriaGroupType[0].Criteria = criteriaTypes;

            CriteriaData criteriaData = new();
            criteriaData.CriteriaGroup = criteriaGroupType;

            NativeBody nativeBody = new();
            nativeBody.Item = criteriaData;
            nativeBody.ItemElementName = ItemChoiceType.Staff;

            MyNative native = new();
            native.Body = nativeBody;

            return _mainService.ToXML(native);
        }
        
        /// <summary>
        /// Method receive Code as value for criteriaType.Value.
        /// </summary>
        public string GenerateNativeVesselRequest(string Username)
        {
            CriteriaType criteriaType = new();
            criteriaType.Entity = "RefVessel";
            criteriaType.FieldName = "Code";
            criteriaType.Value = Username;

            CriteriaType[] criteriaTypes = new CriteriaType[1];
            criteriaTypes[0] = criteriaType;

            CriteriaGroupType[] criteriaGroupType = new CriteriaGroupType[1];
            criteriaGroupType[0].Criteria = criteriaTypes;

            CriteriaData criteriaData = new();
            criteriaData.CriteriaGroup = criteriaGroupType;

            NativeBody nativeBody = new();
            nativeBody.Item = criteriaData;
            nativeBody.ItemElementName = ItemChoiceType.Vessel;

            MyNative native = new();
            native.Body = nativeBody;

            return _mainService.ToXML(native);
        }
    }
}
