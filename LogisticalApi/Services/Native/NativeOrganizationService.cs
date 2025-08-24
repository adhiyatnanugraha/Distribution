using CargowiseLibrary.NativeOrganization;
using LogisticalApi.Models;
using LogisticalApi.Models.CargowiseData;
using LogisticalApi.Models.Settings;
using LogisticalApi.Repositories.Interface;
using LogisticalApi.Services.Interface.INative;
using Renci.SshNet.Common;
using Renci.SshNet;
using System.Xml;
using LogisticalApi.Services.Interface;
using Microsoft.Extensions.Options;
using System.Text;
using OfficeOpenXml;
using System.IO;
using LogisticalApi.Helpers;
using System.Xml.Linq;
using System.IO.Compression;
using LicenseContext = OfficeOpenXml.LicenseContext;
using CargowiseLibrary.UniversalShipment;
using LogisticalApi.Dtos.Pagination;
using LogisticalApi.Dtos;
using System.Collections.Generic;

namespace LogisticalApi.Services
{
    public class NativeOrganizationService : INativeOrganizationService
    {
        private readonly IMDbNativeOrganizationRepository _nativeOrganizationRepository;
        private readonly IMainService _mainService;
        private readonly ILogger<NativeOrganizationService> _logger;
        private readonly SftpHelper _sftpHelper;
        private readonly AppSettings _appSettings;
        private readonly SftpInboundSettings _sftpInboundSettings;

        public NativeOrganizationService(
            IMDbNativeOrganizationRepository nativeOrganizationRepository,
            IMainService mainService,
            ILogger<NativeOrganizationService> logger,
            SftpHelper sftpHelper,
            IOptions<SftpInboundSettings> sftpInboundSettings,
            IOptions<AppSettings> appSettings
            )
        {
            _nativeOrganizationRepository = nativeOrganizationRepository;
            _mainService = mainService;
            _logger = logger;
            _sftpInboundSettings = sftpInboundSettings.Value;
            _sftpHelper = sftpHelper;
            _appSettings = appSettings.Value;
        }
        public CargowiseNativeOrganization CreateOrUpdateNativeOrganization(CargowiseNativeOrganization cargowiseNativeOrganizatio)
        {
            return _nativeOrganizationRepository.CreateOrUpdateNativeOrganization(cargowiseNativeOrganizatio);
        }

        public OrganizationData GetNativeOrganizationByCode(string code)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<CargowiseNativeOrganization> GetNativeOrganizations()
        {
            return _nativeOrganizationRepository.GetNativeOrganizations();
        }

        public IEnumerable<CargowiseNativeOrganization> GetNativeOrganizationsSearch(string search)
        {
            return _nativeOrganizationRepository.GetNativeOrganizationsSearch(search);
        }
        public IEnumerable<CargowiseNativeOrganizationSimplifiedDto> GetNativeOrganizationsSearch(PaginationFilterDto paginationFilterDto, string? addressType = "")
        {
            var dtos = _nativeOrganizationRepository.GetNativeOrganizationsSearch(paginationFilterDto, addressType);
            return MapToSimplifiedDto(dtos.ToList());
        }

        public long GetNativeOrganizationsSearchCount(PaginationFilterDto paginationFilterDto, string? addressType = "")
        {
            return _nativeOrganizationRepository.GetNativeOrganizationsSearchCount(paginationFilterDto, addressType);
        }

        /*public object GetOrganizationXMLData()
        {
            object organizationCollection = new object();

            string ftpHostName = _sftpInboundSettings.Host;
            int ftpPortNumber = _sftpInboundSettings.Port;
            string ftpUserName = _sftpInboundSettings.Username;
            string ftpPassword = _sftpInboundSettings.Password;
            string ftpInboundDir = _sftpInboundSettings.OrganizationInboundDir;
            List<string> organizationErrList = new List<string>();
            int success = 0;
            int error = 0;
            string organizationNo = null;
            try
            {
                using (SftpClient sftpClient = new SftpClient(ftpHostName, ftpPortNumber, ftpUserName, ftpPassword))
                {
                    sftpClient.HostKeyReceived += (object s, HostKeyEventArgs e) =>
                    {
                        e.CanTrust = true;
                    };

                    sftpClient.Connect();

                    var filesInbound = sftpClient.ListDirectory("/Inbound/" + ftpInboundDir);

                    foreach (var fileInfo in filesInbound)
                    {
                        if (fileInfo.IsDirectory) continue;
                        using (var fileStream = sftpClient.OpenRead(fileInfo.FullName))
                        using (var reader = new StreamReader(fileStream))
                        {
                            string xmlText = reader.ReadToEnd();

                            var doc = _mainService.XmlDoc(xmlText);
                            XmlNodeList NativeOrganizationEl = doc.GetElementsByTagName("Organization");
                            if (NativeOrganizationEl.Count > 0)
                            {

                                foreach (XmlNode organizationNode in NativeOrganizationEl)
                                {
                                    var nativeOrganization = _mainService.LoadNativeOrganizationFromXMLString(organizationNode.OuterXml);
                                    organizationNo = nativeOrganization.OrgHeader.Code;
                                    var newNativeOrganization = new CargowiseNativeOrganization
                                    {
                                        Id = new Guid(nativeOrganization.OrgHeader.PK),
                                        NativeOrganizationData = nativeOrganization.OrgHeader,
                                        UpdatedAt = DateTime.Now,
                                        CreatedAt = DateTime.Now,
                                        IsDeleted = false
                                    };
                                    var nativeVOrganizationRepository = _nativeOrganizationRepository.CreateOrUpdateNativeOrganization(newNativeOrganization);
                                    Console.WriteLine($"Successfully saved data for Organization {nativeVOrganizationRepository.NativeOrganizationData.FullName}");
                                    _logger.LogInformation($"Successfully saved data for Organization {nativeVOrganizationRepository.NativeOrganizationData.FullName}");
                                }
                            }
                            
                        }
                        if (sftpClient.Exists(Path.Combine("Completed", ftpInboundDir, fileInfo.Name)))
                        {
                            sftpClient.DeleteFile(Path.Combine("Completed", ftpInboundDir, fileInfo.Name));
                        }
                        fileInfo.MoveTo(Path.Combine("Completed", ftpInboundDir, fileInfo.Name));
                        success++;
                    }
                }


            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving data for Organization ID {organizationNo}");
                _logger.LogError($"Error saving data for Organization ID {organizationNo}");
                error++;
                organizationErrList.Add(organizationNo);
            }
            if (organizationErrList.Count > 0)
            {
                string baseDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "log", "error_xml_log", _sftpInboundSettings.OrganizationInboundDir);

                if (!Directory.Exists(baseDir))
                {
                    Directory.CreateDirectory(baseDir);
                }

                string[] files = Directory.GetFiles(baseDir, $"{_sftpInboundSettings.OrganizationInboundDir}_*.csv");
                int lastIteration = Directory.GetFiles(baseDir, $"{_sftpInboundSettings.OrganizationInboundDir}_*.csv")
                    .Select(file => Path.GetFileNameWithoutExtension(file))
                    .Select(fileName => fileName.Split('_').LastOrDefault())
                    .Where(part => int.TryParse(part, out _))
                    .Select(part => int.Parse(part))
                    .DefaultIfEmpty(0)
                    .Max();

                int newIteration = lastIteration + 1;
                string newFileName = $"{_sftpInboundSettings.OrganizationInboundDir}_{newIteration}.csv";
                string documentsPath = Path.Combine(baseDir, newFileName);

                using (var writer = new StreamWriter(documentsPath))
                {
                    writer.WriteLine("Organization Code");

                    foreach (var orgError in organizationErrList)
                    {
                        writer.WriteLine(orgError);
                    }
                }

            }
            organizationCollection = new
            {
                Success = success,
                Error = error,
                ErrorList = organizationErrList
            };
            return organizationCollection;
        }*/

        public object GetOrganizationXMLData()
        {
            object organizationCollection;

            string ftpHostName = _sftpInboundSettings.Host;
            int ftpPortNumber = _sftpInboundSettings.Port;
            string ftpUserName = _sftpInboundSettings.Username;
            string ftpPassword = _sftpInboundSettings.Password;
            string ftpInboundDir = _sftpInboundSettings.OrganizationInboundDir;
            List<object> organizationErrList = new List<object>();
            int success = 0;
            int error = 0;

            try
            {
                using var sftpClient = new SftpClient(ftpHostName, ftpPortNumber, ftpUserName, ftpPassword);
                sftpClient.HostKeyReceived += (s, e) => e.CanTrust = true;
                sftpClient.Connect();

                var filesInbound = sftpClient.ListDirectory($"/Inbound/{ftpInboundDir}");

                foreach (var fileInfo in filesInbound)
                {
                    if (fileInfo.IsDirectory) continue;

                    string orgCode = null;

                    try
                    {
                        using var fileStream = sftpClient.OpenRead(fileInfo.FullName);
                        using var reader = new StreamReader(fileStream);
                        string xmlText = reader.ReadToEnd();

                        var doc = _mainService.XmlDoc(xmlText);
                        XmlNodeList NativeOrganizationEl = doc.GetElementsByTagName("Organization");

                        if (NativeOrganizationEl.Count > 0)
                        {
                            foreach (XmlElement element in NativeOrganizationEl)
                            {
                                var nativeOrganization = _mainService.LoadNativeOrganizationFromXMLString(element.OuterXml);

                                orgCode = nativeOrganization.OrgHeader.Code;
                                var newNativeOrganization = new CargowiseNativeOrganization
                                {
                                    Id = new Guid(nativeOrganization.OrgHeader.PK),
                                    NativeOrganizationData = nativeOrganization.OrgHeader,
                                    UpdatedAt = DateTime.Now,
                                    CreatedAt = DateTime.Now,
                                    IsDeleted = false
                                };
                                var nativeVOrganizationRepository = _nativeOrganizationRepository.CreateOrUpdateNativeOrganization(newNativeOrganization);
                                Console.WriteLine($"Successfully saved data for Organization {nativeVOrganizationRepository.NativeOrganizationData.FullName}");
                                _logger.LogInformation($"Successfully saved data for Organization {nativeVOrganizationRepository.NativeOrganizationData.FullName}");
                            }
                        }
                        else
                        {
                            reader.Dispose();
                            organizationErrList = _sftpHelper.HandleFileError(sftpClient, ftpInboundDir, organizationErrList, "File is not type of Native Organization", null, fileInfo, null);
                            error++;
                            continue;
                        }
                        reader.Dispose();
                        _sftpHelper.MoveFileToCompleted(sftpClient, ftpInboundDir, null, fileInfo);
                        success++;
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error saving data for Organization Code of {orgCode ?? "Unknown"}");
                        error++;
                        organizationErrList = _sftpHelper.HandleFileError(sftpClient, ftpInboundDir, organizationErrList, $"Error saving data for Organization Code of {orgCode ?? "Unknown"}: {ex.Message}", null, fileInfo, null);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error connecting to SFTP server: {ex.Message}");
                throw;
            }
            List<object> errResult = organizationErrList
            .OfType<Tuple<string, string>>()
            .Select(err => (object)new
            {
                DataContext = err.Item1,
                ErrorMsg = err.Item2
            }).ToList();

            _sftpHelper.LogXMLErrors(organizationErrList, ftpInboundDir);

            organizationCollection = new
            {
                Success = success,
                Error = error,
                ErrorList = errResult
            };

            return organizationCollection;
        }
        public CargowiseNativeOrganization GenerateOrganizationData(Stream fileStream)
        {
            CargowiseNativeOrganization cworganization = new CargowiseNativeOrganization();
            string OrgCode = null;
            try
            {
                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                using (var package = new ExcelPackage(fileStream))
                {
                    var worksheet = package.Workbook.Worksheets[0];
                    int rowCount = worksheet.Dimension.Rows;
                    var nativeOrganizations = new List<CargowiseNativeOrganization>();
                    for (int row = 1; row <= rowCount; row++)
                    {
                        string orgCode = worksheet.Cells[row, 1].Text;
                        var uri = _appSettings.CWApi;
                        var user = _appSettings.CWUsername;
                        var pass = _appSettings.CWPassword;
                        var xmlText = $@"<Native xmlns=""http://www.cargowise.com/Schemas/Native"">
                                            <Body>
                                                <Organization>
                                                    <CriteriaGroup Type=""Key"">
                                                        <Criteria Entity=""OrgHeader"" FieldName=""Code"">{orgCode}</Criteria>
                                                    </CriteriaGroup>
                                                </Organization>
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
                                            XmlNodeList organizationXml = root.GetElementsByTagName("Organization");
                                            if (organizationXml.Count > 0)
                                            {

                                                foreach (XmlNode organizationNode in organizationXml)
                                                {
                                                    var nativeOrganization = _mainService.LoadNativeOrganizationFromXMLString(organizationNode.OuterXml);
                                                    var newNativeOrganization = new CargowiseNativeOrganization
                                                    {
                                                        Id = new Guid(nativeOrganization.OrgHeader.PK),
                                                        NativeOrganizationData = nativeOrganization.OrgHeader,
                                                        UpdatedAt = DateTime.Now,
                                                        CreatedAt = DateTime.Now,

                                                    };
                                                    var nativeVOrganizationRepository = _nativeOrganizationRepository.CreateOrUpdateNativeOrganization(newNativeOrganization);
                                                    nativeOrganizations.Add(nativeVOrganizationRepository);
                                                    Console.WriteLine("Successfully created " + nativeVOrganizationRepository.NativeOrganizationData.FullName);
                                                }
                                            }
                                        }

                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine($"Error processing row with Key {OrgCode}: {ex.Message}", ex);
                                _logger.LogError($"Error processing row with Key {OrgCode}: {ex.Message}", ex);
                            }
                        }

                    }
                    string documentsPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "IFB_Organizations.xlsx");
                    using (var pckg = new ExcelPackage())
                    {
                        var sheet = pckg.Workbook.Worksheets.Add("Organization List");
                        sheet.Cells[1, 1].Value = "Consol No";

                        for (int i = 0; i < nativeOrganizations.Count; i++)
                        {
                            worksheet.Cells[i + 2, 1].Value = nativeOrganizations[i];
                        }

                        package.SaveAs(new FileInfo(documentsPath));
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving data for Organization ID {OrgCode}");
                _logger.LogError($"Error saving data for Organization ID {OrgCode}");

            }


            return cworganization;
        }

        private CargowiseNativeOrganizationSimplifiedDto MapToSimplifiedDto(CargowiseNativeOrganization nativeOrganization)
        {
            var organizationAddress = nativeOrganization.NativeOrganizationData.OrgAddressCollection.Length > 0
                    ? nativeOrganization.NativeOrganizationData.OrgAddressCollection[0]
                    : null;

            CargowiseNativeOrganizationSimplifiedDto cargowiseNativeOrganizationSimplifiedDto = new CargowiseNativeOrganizationSimplifiedDto()
            {
                Code = nativeOrganization.NativeOrganizationData.Code,
                Name = nativeOrganization.NativeOrganizationData.FullName,
                Address1 = organizationAddress?.Address1 ?? String.Empty,
                Address2 = organizationAddress?.Address2 ?? String.Empty,
                City = organizationAddress?.City ?? String.Empty,
                State = organizationAddress?.State ?? String.Empty,
                PostCode = organizationAddress?.PostCode ?? String.Empty,
                CountryCode = organizationAddress?.CountryCode.Code ?? String.Empty,
                CountryName = CountryLookup.GetCountryName(organizationAddress?.CountryCode.Code ?? String.Empty),
                Phone = organizationAddress?.Phone ?? String.Empty,
                Fax = organizationAddress?.Fax ?? String.Empty,
                Email = organizationAddress?.Email ?? String.Empty,
            };

            return cargowiseNativeOrganizationSimplifiedDto;
        }

        private List<CargowiseNativeOrganizationSimplifiedDto> MapToSimplifiedDto(List<CargowiseNativeOrganization> organizationDtos)
        {
            List<CargowiseNativeOrganizationSimplifiedDto> dtos = new List<CargowiseNativeOrganizationSimplifiedDto>();

            foreach (var organizationDto in organizationDtos)
            {
                dtos.Add(MapToSimplifiedDto(organizationDto));
            }

            return dtos;
        }
    }
}
