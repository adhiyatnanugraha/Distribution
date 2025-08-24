using CargowiseLibrary.NativeCompany;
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
using LogisticalApi.Dtos;
using System.Collections.Generic;
using LogisticalApi.Dtos.Pagination;

namespace LogisticalApi.Services
{
    public class NativeCompanyService : INativeCompanyService
    {
        private readonly IMDbNativeCompanyRepository _nativeCompanyRepository;
        private readonly IMainService _mainService;
        private readonly ILogger<NativeCompanyService> _logger;
        private readonly SftpHelper _sftpHelper;
        private readonly AppSettings _appSettings;
        private readonly SftpInboundSettings _sftpInboundSettings;

        public NativeCompanyService(
            IMDbNativeCompanyRepository nativeCompanyRepostitory,
            IMainService mainService,
            ILogger<NativeCompanyService> logger,
            SftpHelper sftpHelper,
            IOptions<SftpInboundSettings> sftpInboundSettings,
            IOptions<AppSettings> appSettings
            )
        {
            _mainService = mainService;
            _logger = logger;
            _sftpInboundSettings = sftpInboundSettings.Value;
            _nativeCompanyRepository = nativeCompanyRepostitory;
            _sftpHelper = sftpHelper;
            _appSettings = appSettings.Value;
        }

        public CargowiseNativeCompanyDto GetNativeCompanyByCode(string code)
        {
            return MapCargowiseNativeCompanyToDto(_nativeCompanyRepository.GetNativeCompanyByCode(code));
        }

        public List<CargowiseNativeCompanySimplifiedDto> GetSimplifiedNativeCompanyByFilter(PaginationFilterDto filter)
        {
            return MapCargowiseNativeCompanyToSimplifiedDto(_nativeCompanyRepository.GetNativeCompanyByFilter(filter));
        }
        public long GetSimplifiedNativeCompanyByFilterCount(PaginationFilterDto filter)
        {
            return _nativeCompanyRepository.GetNativeCompanyByFilterCount(filter);
        }

        public CargowiseNativeCompanyDto GetNativeCompanyByBranchCode(string branchCode)
        {
            return MapCargowiseNativeCompanyToDto(_nativeCompanyRepository.GetNativeCompanyByBranchCode(branchCode));
        }

        public object GetCompanyXMLData()
        {
            object companyCollection;

            string ftpHostName = _sftpInboundSettings.Host;
            int ftpPortNumber = _sftpInboundSettings.Port;
            string ftpUserName = _sftpInboundSettings.Username;
            string ftpPassword = _sftpInboundSettings.Password;
            string ftpInboundDir = _sftpInboundSettings.CompanyInboundDir;
            List<object> companyErrList = new List<object>();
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
                        XmlNodeList NativeCompanyEl = doc.GetElementsByTagName("Company");

                        if (NativeCompanyEl.Count > 0)
                        {
                            foreach (XmlElement element in NativeCompanyEl)
                            {
                                var nativeCompany = _mainService.LoadNativeCompanyFromXMLString(element.OuterXml);

                                orgCode = nativeCompany.GlbCompany.Code;
                                var newNativeCompany = new CargowiseNativeCompany
                                {
                                    Id = new Guid(nativeCompany.GlbCompany.PK),
                                    NativeCompanyData = nativeCompany.GlbCompany,
                                    UpdatedAt = DateTime.Now,
                                    CreatedAt = DateTime.Now,
                                    IsDeleted = false
                                };
                                var nativeVCompanyRepository = _nativeCompanyRepository.CreateOrUpdateNativeCompany(newNativeCompany);
                                Console.WriteLine($"Successfully saved data for Company {nativeVCompanyRepository.NativeCompanyData.Name}");
                                _logger.LogInformation($"Successfully saved data for Company {nativeVCompanyRepository.NativeCompanyData.Name}");
                            }
                        }
                        else
                        {
                            reader.Dispose();
                            companyErrList = _sftpHelper.HandleFileError(sftpClient, ftpInboundDir, companyErrList, "File is not type of Native Company", null, fileInfo, null);
                            error++;
                            continue;
                        }
                        reader.Dispose();
                        _sftpHelper.MoveFileToCompleted(sftpClient, ftpInboundDir, null, fileInfo);
                        success++;
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error saving data for Company Code of {orgCode ?? "Unknown"}");
                        error++;
                        companyErrList = _sftpHelper.HandleFileError(sftpClient, ftpInboundDir, companyErrList, $"Error saving data for Company Code of {orgCode ?? "Unknown"}: {ex.Message}", null, fileInfo, null);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error connecting to SFTP server: {ex.Message}");
                throw;
            }
            List<object> errResult = companyErrList
            .OfType<Tuple<string, string>>()
            .Select(err => (object)new
            {
                DataContext = err.Item1,
                ErrorMsg = err.Item2
            }).ToList();

            _sftpHelper.LogXMLErrors(companyErrList, ftpInboundDir);

            companyCollection = new
            {
                Success = success,
                Error = error,
                ErrorList = errResult
            };

            return companyCollection;
        }
        public List<CargowiseNativeCompanyDto> GenerateCompanyData(Stream fileStream)
        {
            List<CargowiseNativeCompanyDto> companyCollection = new List<CargowiseNativeCompanyDto>();

            try
            {
                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                using (var package = new ExcelPackage(fileStream))
                {
                    var worksheet = package.Workbook.Worksheets[0];
                    int rowCount = worksheet.Dimension.Rows;
                    for (int row = 1; row <= rowCount; row++)
                    {
                        string orgCode = worksheet.Cells[row, 1].Text;
                        var uri = _appSettings.CWApi;
                        var user = _appSettings.CWUsername;
                        var pass = _appSettings.CWPassword;
                        var xmlText = $@"<Native xmlns=""http://www.cargowise.com/Schemas/Native"">
                                            <Body>
                                                <Company>
                                                    <CriteriaGroup Type=""Key"">
                                                        <Criteria Entity=""GlbCompany"" FieldName=""Code"">{orgCode}</Criteria>
                                                    </CriteriaGroup>
                                                </Company>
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

                                            if (doc.DocumentElement == null) continue;

                                            XmlElement root = doc.DocumentElement;
                                            XmlNodeList companyXml = root.GetElementsByTagName("Company");
                                            if (companyXml.Count > 0)
                                            {

                                                foreach (XmlNode companyNode in companyXml)
                                                {
                                                    var nativeCompany = _mainService.LoadNativeCompanyFromXMLString(companyNode.OuterXml);

                                                    var cargowiseNativeCompany = new CargowiseNativeCompany
                                                    {
                                                        Id = new Guid(nativeCompany.GlbCompany.PK),
                                                        NativeCompanyData = nativeCompany.GlbCompany,
                                                    };

                                                    cargowiseNativeCompany = _nativeCompanyRepository.CreateOrUpdateNativeCompany(cargowiseNativeCompany);
                                                    companyCollection.Add(new CargowiseNativeCompanyDto(cargowiseNativeCompany));
                                                    Console.WriteLine("Successfully saved " + cargowiseNativeCompany.NativeCompanyData.Name);
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine($"Error processing row with Key {orgCode}: {ex.Message}", ex);
                                _logger.LogError($"Error processing row with Key {orgCode}: {ex.Message}", ex);
                            }
                        }

                    }
                    string documentsPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "IFB_Companys.xlsx");
                    using (var pckg = new ExcelPackage())
                    {
                        var sheet = pckg.Workbook.Worksheets.Add("Company List");
                        sheet.Cells[1, 1].Value = "Company Code";

                        for (int i = 0; i < companyCollection.Count; i++)
                        {
                            worksheet.Cells[i + 2, 1].Value = companyCollection[i].NativeCompanyData.Code;
                        }

                        package.SaveAs(new FileInfo(documentsPath));
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error while saving data. Please check again.");
                _logger.LogError($"Error while saving data. Please check again");
            }

            return companyCollection;
        }

        private CargowiseNativeCompanyDto MapCargowiseNativeCompanyToDto(CargowiseNativeCompany c)
        {
            CargowiseNativeCompanyDto cargowiseNativeCompanyDto = new CargowiseNativeCompanyDto();
            cargowiseNativeCompanyDto.Id = c.Id;
            cargowiseNativeCompanyDto.NativeCompanyData = c.NativeCompanyData;

            return cargowiseNativeCompanyDto;
        }

        private CargowiseNativeCompanySimplifiedDto MapCargowiseNativeCompanyToSimplifiedDto(CargowiseNativeCompany c)
        {
            CargowiseNativeCompanySimplifiedDto cargowiseNativeCompanyDto = new CargowiseNativeCompanySimplifiedDto
            {
                Code = c.NativeCompanyData.Code,
                Name = c.NativeCompanyData.Name,
                Address1 = c.NativeCompanyData.Address1,
                Address2 = c.NativeCompanyData.Address2,
                City = c.NativeCompanyData.City,
                State = c.NativeCompanyData.State,
                PostCode = c.NativeCompanyData.PostCode,
                CountryCode = c.NativeCompanyData.CountryCode.Code,
                Phone = c.NativeCompanyData.Phone,
                Fax = c.NativeCompanyData.Fax,
                Email = c.NativeCompanyData.Email,
                LocalCurrencyCode = c.NativeCompanyData.LocalCurrency.Code,
            };

            return cargowiseNativeCompanyDto;
        }

        private List<CargowiseNativeCompanySimplifiedDto> MapCargowiseNativeCompanyToSimplifiedDto(List<CargowiseNativeCompany> c)
        {
            List<CargowiseNativeCompanySimplifiedDto> cargowiseNativeCompanyDtos = new List<CargowiseNativeCompanySimplifiedDto>();

            foreach (var citem in c)
            {
                cargowiseNativeCompanyDtos.Add(MapCargowiseNativeCompanyToSimplifiedDto(citem));
            }

            return cargowiseNativeCompanyDtos;
        }
    }
}
