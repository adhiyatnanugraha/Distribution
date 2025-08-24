using LogisticalApi.Helpers;
using LogisticalApi.Models;
using LogisticalApi.Models.CargowiseData;
using LogisticalApi.Models.Settings;
using LogisticalApi.Repositories.Interface;
using LogisticalApi.Services.Interface;
using LogisticalApi.Services.Interface.INative;
using Microsoft.Extensions.Options;
using OfficeOpenXml;
using System.IO.Compression;
using System.Text;
using System.Xml;

namespace LogisticalApi.Services.Native
{
    public class NativeCountryService : INativeCountryService
    {
        private readonly IMDbNativeCountryRepository _nativeCountryRepository;
        private readonly IMDbNativeCountryStateRepository _nativeCountryStateRepository;
        private readonly AppSettings _appSettings;
        private readonly IMainService _mainService;
        private readonly ILogger<NativeCountryService> _logger;
        public NativeCountryService(
            IMDbNativeCountryRepository nativeCountryRepository,
            IMDbNativeCountryStateRepository nativeCountryStateRepository,
            IOptions<AppSettings> appSettings,
            IMainService mainService,
            ILogger<NativeCountryService> logger)
        {
            _nativeCountryRepository = nativeCountryRepository;
            _nativeCountryStateRepository = nativeCountryStateRepository;
            _appSettings = appSettings.Value;
            _mainService = mainService;
            _logger = logger;
        }

        public CargowiseNativeCountry CreateOrUpdateNativeCountry(CargowiseNativeCountry nativeCountry)
        {
            return _nativeCountryRepository.CreateOrUpdateNativeCountry(nativeCountry);
        }

        public CargowiseNativeCountryState CreateOrUpdateNativeCountryState(CargowiseNativeCountryState nativeCountry)
        {
            return _nativeCountryStateRepository.CreateOrUpdateNativeCountryState(nativeCountry);
        }

        public IEnumerable<CargowiseNativeCountry> GetNativeCountries()
        {
            return _nativeCountryRepository.GetNativeCountries();
        }
        public CargowiseNativeCountry GetNativeCountry(string countryCode)
        {
            return _nativeCountryRepository.GetNativeCountryByCode(countryCode);
        }

        public CargowiseNativeCountry GenerateCountryData(string countryCode)
        {
            CargowiseNativeCountry newNativeCountry = new CargowiseNativeCountry();
            try
            {
                var uri = _appSettings.CWApi;
                var user = _appSettings.CWUsername;
                var pass = _appSettings.CWPassword;
                var xmlText = $@"<Native xmlns=""http://www.cargowise.com/Schemas/Native"">
                                    <Body>
                                        <Country>
                                            <CriteriaGroup Type=""Key"">
                                                <Criteria Entity=""RefCountry"" FieldName=""Code"">{countryCode}</Criteria>
                                            </CriteriaGroup>
                                        </Country>
                                    </Body>
                                </Native>";
                var url = new Uri(uri);
                var client = new HttpXmlClient(url, true, user, pass);
                using (var sourceStream = new MemoryStream(Encoding.UTF8.GetBytes(xmlText)))
                {
                    try
                    {
                        var response = client.Post(sourceStream);
                        var responseStatus = response.StatusCode;
                        if (response.Content != null)
                        {
                            var streams = response.Content.ReadAsStreamAsync().Result;

                            if (response.Content.Headers.ContentEncoding.Contains("gzip", StringComparer.InvariantCultureIgnoreCase))
                            {
                                streams = new GZipStream(streams, CompressionMode.Decompress);
                            }

                            using (var reader = new StreamReader(streams))
                            {
                                string readXML = reader.ReadToEnd();


                                if (readXML != null)
                                {
                                    XmlDocument doc = new();
                                    doc.LoadXml(readXML);

                                    XmlElement root = doc.DocumentElement;
                                    XmlNodeList countryXml = root.GetElementsByTagName("Country");
                                    if (countryXml.Count > 0)
                                    {

                                        foreach (XmlNode countryNode in countryXml)
                                        {
                                            var nativeCountry = _mainService.LoadNativeCountryFromXMLString(countryNode.OuterXml);
                                            newNativeCountry = new CargowiseNativeCountry
                                            {
                                                Id = new Guid(nativeCountry.RefCountry.PK),
                                                NativeCountryData = nativeCountry.RefCountry,
                                                UpdatedAt = DateTime.Now,
                                                CreatedAt = DateTime.Now,

                                            };
                                            var nativeCountryRepository = CreateOrUpdateNativeCountry(newNativeCountry);
                                            Console.WriteLine("Successfully created " + nativeCountryRepository.NativeCountryData.Desc);
                                        }
                                    }
                                }

                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error processing row with Key {countryCode}: {ex.Message}", ex);
                        _logger.LogError($"Error processing row with Key {countryCode}: {ex.Message}", ex);
                    }
                }

                   
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving data for Country Code {countryCode}");
                _logger.LogError($"Error saving data for Country Code {countryCode}");

            }


            return newNativeCountry;
        }

        
    }
}
