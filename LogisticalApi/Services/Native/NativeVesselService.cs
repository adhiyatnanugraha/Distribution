using CargowiseLibrary.NativeVessel;
using LogisticalApi.Models.CargowiseData;
using LogisticalApi.Repositories.Interface;
using LogisticalApi.Services.Interface;
using System.IO.Compression;
using System.Text;

namespace LogisticalApi.Services
{
    public class NativeVesselService : INativeVesselService
    {
        private readonly IMainService _mainService;
        private readonly INativeRequestService _nativeRequestService;
        private readonly IMDbNativeVesselRepository _nativeVesselRepository;
        public NativeVesselService(
            IMainService mainService,
            INativeRequestService nativeRequestService,
            IMDbNativeVesselRepository nativeVesselRepository)
        {
            _mainService = mainService;
            _nativeRequestService = nativeRequestService;
            _nativeVesselRepository = nativeVesselRepository;
        }

        public CargowiseNativeVessel CreateOrUpdateNativeVessel(CargowiseNativeVessel nativeVessel)
        {
            return _nativeVesselRepository.CreateOrUpdateNativeVessel(nativeVessel);
        }

        public VesselData GetNativeVesselByCode(string code)
        {
            string content = _nativeRequestService.GenerateNativeVesselRequest(code);
            try
            {
                using (var sourceStream = new MemoryStream(Encoding.UTF8.GetBytes(content)))
                {
                    var response = _nativeRequestService.Post(sourceStream);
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
                                var doc = _mainService.XmlDoc(universalResponse.Data.OuterXml);
                                var nativeVessel = doc.GetElementsByTagName("Vessel");
                                if (nativeVessel.Count > 0)
                                {
                                    return _mainService.LoadNativeVesselFromXMLString(nativeVessel.Item(0).OuterXml);
                                }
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

        IEnumerable<CargowiseNativeVessel> INativeVesselService.GetNativeVessels()
        {
            return _nativeVesselRepository.GetNativeVessels();
        }

        IEnumerable<CargowiseNativeVessel> INativeVesselService.GetNativeVesselsSearch(string search)
        {
            return _nativeVesselRepository.GetNativeVesselsSearch(search);
        }
    }
}
