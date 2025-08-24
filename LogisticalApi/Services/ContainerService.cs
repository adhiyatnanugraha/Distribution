using CargowiseLibrary.UniversalShipment;
using LogisticalApi.Helpers;
using LogisticalApi.Models.CargowiseData;
using LogisticalApi.Models.Settings;
using LogisticalApi.Services.Interface;
using System.Diagnostics;
using System.Text;
using System.Xml.Linq;
using System.Xml;
using System.IO.Compression;
using LogisticalApi.Repositories.Interface;
using LogisticalApi.Services.Universal;
using Microsoft.Extensions.Options;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml;

namespace LogisticalApi.Services
{
    public class ContainerService : IContainerService
    {
        private readonly IMDbContainerShipmentRepository _containerRepository;
        private readonly IMDbUniversalShipmentsRepository _universalShipmentsRepository;
        private readonly ILogger<ContainerService> _logger;
        private readonly AppSettings _appSettings;
        private readonly IMainService _mainService;
        private readonly SftpHelper _sftpHelper;
        private readonly SftpInboundSettings _ftpInboundSettings;
        public ContainerService(
            IMDbContainerShipmentRepository containerRepository,
            IMDbUniversalShipmentsRepository universalShipmentsRepository,
            ILogger<ContainerService> logger,
            IOptions<AppSettings> appSettings,
            IMainService mainService,
            SftpHelper sftpHelper,
            IOptions<SftpInboundSettings> ftpInboundSettings)
        {
            _containerRepository = containerRepository;
            _universalShipmentsRepository = universalShipmentsRepository;   
            _logger = logger;
            _appSettings = appSettings.Value;
            _mainService = mainService;
            _sftpHelper = sftpHelper;
            _ftpInboundSettings = ftpInboundSettings.Value;
        }
        public CargowiseContainerShipment GetContainer(Guid id)
        {
            return _containerRepository.GetContainerShipment(id);
        }

        public CargowiseContainerShipment GetContainerByContainerNumber(string containerNumber)
        {
            return _containerRepository.GetContainerByContainerNumber(containerNumber);
        }
        public CargowiseContainerShipment UpdateContainerShipment(CargowiseContainerShipment container)
        {
            return _containerRepository.UpdateContainerShipment(container);
        }
        public CargowiseContainerShipment CreateContainerShipment(CargowiseContainerShipment container)
        {
            return _containerRepository.CreateContainerShipment(container);
        }

        public object GetContainerFromCW(List<object> containerNumbers)
        {
            object containerCollection;
            List<object> containerErrList = new List<object>();
            string ftpInboundDir = _ftpInboundSettings.ShipmentInboundDir;
            int success = 0;
            int error = 0;
            string xmlContent = null;
            int containerCount = 1;
            Stopwatch totalStopwatch = new Stopwatch();
            totalStopwatch.Start();
            try
            {
                foreach (dynamic container in containerNumbers)
                {
                    var uri = _appSettings.CWApi;
                    var user = _appSettings.CWUsername;
                    var pass = _appSettings.CWPassword;
                    var xmlText = @"<UniversalShipmentRequest xmlns=""http://www.cargowise.com/Schemas/Universal/2011/11"" version=""1.1"">
                        <ShipmentRequest>
                        <DataContext>
                            <DataTargetCollection>
                            <DataTarget>
                                <Type>ForwardingContainer</Type>
                                <Key>" + container.ContainerNumber + @"</Key>
                            </DataTarget>
                            </DataTargetCollection>

                            <Company>
                            <Code>" + container.CompanyCode + @"</Code>
                            </Company>
                            <EnterpriseID>" + container.EnterpriseId + @"</EnterpriseID>
                            <ServerID>" + container.Server + @"</ServerID>
                        </DataContext>
                        </ShipmentRequest>
                    </UniversalShipmentRequest>";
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

                                using var reader = new StreamReader(streams);
                                string readXML = reader.ReadToEnd();
                                xmlContent = readXML;
                                string filename = $"{container}.xml";
                                XDocument xmlDoc = XDocument.Parse(readXML);

                                XNamespace ns = "http://www.cargowise.com/Schemas/Universal/2011/11";

                                var universalShipmentElement = xmlDoc.Root.Element(ns + "Data").Element(ns + "UniversalShipment");



                                if (universalShipmentElement != null)
                                {

                                    string universalShipmentXml = universalShipmentElement.ToString();
                                    var doc = _mainService.XmlDoc(readXML);

                                    XmlNodeList UniversalShipmentEl = doc.GetElementsByTagName("UniversalShipment");

                                    if (UniversalShipmentEl.Count > 0)
                                    {
                                        foreach (XmlElement element in UniversalShipmentEl)
                                        {
                                            UniversalShipmentData universalShipmentData = _mainService.LoadUniversalShipmentFromXMLString(element.OuterXml);
                                            CargowiseLibrary.UniversalShipment.Branch eventBranch = new CargowiseLibrary.UniversalShipment.Branch();
                                            eventBranch.Code = _appSettings.CWBranchCode;
                                            eventBranch.Name = BranchLookup.GetBranchName(_appSettings.CWBranchCode);
                                            universalShipmentData.Shipment.DataContext.EventBranch = eventBranch;

                                            string key = null;

                                            // PATTERN 1: Standalone Shipment
                                            // - Shipment's ForwardingShipment DataSourceCollection contains **1 key**
                                            //     This key matches the current shipment (e.g., "S000099").
                                            // - SubShipmentCollection contains the same key (e.g., "S000099").
                                            //
                                            // PATTERN 2: Sub-shipment of a Master Shipment
                                            // - Shipment's ForwardingShipment DataSourceCollection contains **2 keys**
                                            //     First key: master shipment (e.g., "S000001")
                                            //     Second key: current sub-shipment (e.g., "S000099").
                                            // - SubShipmentCollection includes only the sub-shipment key (e.g., "S000099"), not the master key.
                                            //
                                            // Use this logic to distinguish whether the current shipment is standalone or part of a consolidated shipment.

                                            // Get all ForwardingShipment keys from main shipment
                                            var forwardingShipmentKeys = universalShipmentData.Shipment.DataContext?.DataSourceCollection?
                                                .Where(ds => ds.Type == "ForwardingShipment")
                                                .Select(ds => ds.Key)
                                                .ToList();

                                            // Pattern 1: Only one key
                                            if (forwardingShipmentKeys?.Count == 1)
                                            {
                                                key = forwardingShipmentKeys.First();
                                            }
                                            else if (forwardingShipmentKeys?.Count > 1)
                                            {
                                                // Pattern 2: multiple keys, find sub-shipment key in SubShipmentCollection
                                                var subshipmentKeys = universalShipmentData.Shipment.SubShipmentCollection?
                                                    .SelectMany(sub => sub.DataContext?.DataSourceCollection ?? Enumerable.Empty<DataSource>())
                                                    .Where(ds => ds.Type == "ForwardingContainer")
                                                    .Select(ds => ds.Key)
                                                    .Distinct()
                                                    .ToList();

                                                key = forwardingShipmentKeys.Intersect(subshipmentKeys ?? new List<string>()).FirstOrDefault();
                                            }

                                            if (key != null)
                                            {
                                                CargowiseContainerShipment cwContainer = _containerRepository.GetContainerByContainerNumber(key);

                                                // Check whether the shipment number and branch already stored or not, if yes then update the shipment.
                                                if (cwContainer != null)
                                                {
                                                    cwContainer.UniversalShipmentData = universalShipmentData;
                                                    cwContainer.SftpFileName = "-";
                                                    _containerRepository.UpdateContainerShipment(cwContainer);
                                                    continue;
                                                }
                                                cwContainer = new CargowiseContainerShipment();
                                                cwContainer.Id = new Guid();
                                                cwContainer.UniversalShipmentData = universalShipmentData;
                                                cwContainer.DatasourceContainerKey = key;
                                                cwContainer.CreatedAt = DateTime.Now;
                                                cwContainer.SftpFileName = "-";
                                                CreateContainerShipment(cwContainer);
                                            }
                                            _logger.LogInformation($"Successfully saved data for shipment ID {container}");

                                        }
                                    }
                                    else
                                    {
                                        containerErrList = _sftpHelper.HandleFileErrorLocal("container", ftpInboundDir, totalStopwatch.ElapsedMilliseconds, containerCount, containerErrList, "XML is not type of Forwarding Shipment", xmlContent, null, container);
                                        error++;
                                        containerCount++;
                                        continue;
                                    }

                                    _sftpHelper.MoveFileToCompletedLocal("Container", ftpInboundDir, totalStopwatch.ElapsedMilliseconds, containerCount, xmlContent, null, container);
                                    containerCount++;
                                    success++;
                                }

                            }
                        }
                        catch (Exception ex)
                        {
                            error++;
                            containerCount++;
                            containerErrList = _sftpHelper.HandleFileErrorLocal("Container", ftpInboundDir, totalStopwatch.ElapsedMilliseconds, containerCount, containerErrList, $"Error saving data for container ID {container ?? "Unknown"}: {ex.Message}", xmlContent, null, container);
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                _logger.LogError($"Error connecting to SFTP server: {ex.Message}");
                throw;
            }

            List<object> errResult = containerErrList
            .OfType<Tuple<string, string>>()
            .Select(err => (object)new
            {
                DataContext = err.Item1,
                ErrorMsg = err.Item2
            }).ToList();

            _sftpHelper.LogXMLErrorsLocal(containerErrList, ftpInboundDir);

            totalStopwatch.Stop();
            double seconds = totalStopwatch.ElapsedMilliseconds / 1000.0;
            string timeUsed = null;
            if (seconds < 60)
                timeUsed = $"{seconds:F1} s"; // 
            else if (seconds < 3600)
                timeUsed = $"{seconds / 60:F1} min";
            else
                timeUsed = $"{seconds / 3600:F1} h";

            containerCollection = new
            {
                Success = success,
                TotalTimeUsed = timeUsed,
                Error = error,
                ErrorLogPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "log", "error_xml_log", ftpInboundDir)
            };
            return containerCollection;
        }

        public async Task<object> GetAllContainers()
        {
            List<object> containers = new List<object>();
            string folderPath = @"C:\Users\alean\OneDrive\Dokumen\Project\Loglines\IFB\ContainerData";
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }
            string fileName = $"containers_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
            string fullPath = Path.Combine(folderPath, fileName);
            containers = await _universalShipmentsRepository.GetAllContainers();
            ExportContainersToExcel_OpenXml(containers, fullPath);

            return new { test = "test" };
        }
        private void ExportContainersToExcel_OpenXml(List<object> containers, string filePath)
        {
            using (SpreadsheetDocument document = SpreadsheetDocument.Create(filePath, SpreadsheetDocumentType.Workbook))
            {
                WorkbookPart workbookPart = document.AddWorkbookPart();
                workbookPart.Workbook = new Workbook();

                WorksheetPart worksheetPart = workbookPart.AddNewPart<WorksheetPart>();
                SheetData sheetData = new SheetData();
                worksheetPart.Worksheet = new Worksheet(sheetData);

                Sheets sheets = document.WorkbookPart.Workbook.AppendChild(new Sheets());
                Sheet sheet = new Sheet()
                {
                    Id = document.WorkbookPart.GetIdOfPart(worksheetPart),
                    SheetId = 1,
                    Name = "Containers"
                };
                sheets.Append(sheet);

                // Buat header (ContainerNumber, Server, EnterpriseId, CompanyCode)
                Row headerRow = new Row();
                headerRow.Append(
                    CreateTextCell("Container Number"),
                    CreateTextCell("Server"),
                    CreateTextCell("Enterprise ID"),
                    CreateTextCell("Company Code")
                );
                sheetData.AppendChild(headerRow);

                // Isi data
                foreach (dynamic container in containers)
                {
                    Row row = new Row();
                    row.Append(
                        CreateTextCell(container.ContainerNumber),
                        CreateTextCell(container.Server),
                        CreateTextCell(container.EnterpriseId),
                        CreateTextCell(container.CompanyCode)
                    );
                    sheetData.AppendChild(row);
                }

                workbookPart.Workbook.Save();
            }
        }
        private Cell CreateTextCell(string text)
        {
            return new Cell
            {
                DataType = CellValues.String,
                CellValue = new CellValue(text ?? "")
            };
        }
    }
}
