using LogisticalApi.Repositories.Interface;
using LogisticalApi.Services.Interface;
using LogisticalApi.Models;
using CargowiseLibrary.UniversalShipment;
using LogisticalApi.Dtos.Pagination;
using MongoDB.Driver;
using LogisticalApi.Dtos.ContainerData;
using System.ComponentModel;
using Container = CargowiseLibrary.UniversalShipment.Container;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using LogisticalApi.Helpers;
using LogisticalApi.Models.Settings;
using Renci.SshNet.Common;
using Renci.SshNet;
using System.Text;
using System.Xml.Linq;
using LogisticalApi.Services.Universal;
using System.IO.Compression;
using Microsoft.Extensions.Options;
using LogisticalApi.Models.CargowiseData;
using System.Xml;
using LogisticalApi.Dtos;
using LogisticalApi.Repositories.MongoDb;
using System.IO;
using System;
using OfficeOpenXml;
using LicenseContext = OfficeOpenXml.LicenseContext;
using DocumentFormat.OpenXml.Presentation;
using System.Diagnostics;

namespace LogisticalApi.Services
{
    public class ConsolService : IConsolService
    {
        private readonly IMDbUniversalShipmentsRepository _universalShipmentsRepository;
        private readonly IMDbConsolRepository _consolRepository;
        private readonly SftpInboundSettings _sftpInboundSettings;
        private readonly IMainService _mainService;
        private readonly SftpHelper _sftpHelper;
        private readonly ILogger<UniversalShipmentService> _logger;
        private readonly AppSettings _appSettings;

        public ConsolService(
           IMDbUniversalShipmentsRepository universalShipmentsRepository,
           IMDbConsolRepository consolRepository,
            IOptions<SftpInboundSettings> sftpInboundSettings,
            IMainService mainService,
            SftpHelper sftpHelper,
            ILogger<UniversalShipmentService> logger,
            IOptions<AppSettings> appSettings
           )
        {
            _universalShipmentsRepository = universalShipmentsRepository;
            _consolRepository = consolRepository;
            _sftpInboundSettings = sftpInboundSettings.Value;
            _mainService = mainService;
            _logger = logger;
            _sftpHelper = sftpHelper;
            _appSettings = appSettings.Value;
        }

        public LoglinesContainerDetails GetContainerByNumber(string containerNumber)
        {
            var getShipmentData = _universalShipmentsRepository.GetShipmentByContainerNumber(containerNumber);
            var shipment = getShipmentData.UniversalShipmentData.Shipment;

            var containerByNumber = shipment?.ContainerCollection?.Container?.FirstOrDefault(co => co.ContainerNumber == containerNumber);
            var transportLeg = shipment?.TransportLegCollection?.TransportLeg?.FirstOrDefault();

            LoglinesContainerDetails mapDetails = mapContainerDetails(shipment, containerByNumber, transportLeg);
            return mapDetails;
        }

        public async Task<IEnumerable<ConsolContainer>> GetCcs(PaginationFilterDto filter, ContainerFilterDto container)
        {
            var getContainers = await _consolRepository.GetCcs(filter, container);
            List<ConsolContainer> listContainerData = getContainers.ToList();

            List<ConsolContainer> newContainerData = new List<ConsolContainer>();

            foreach (var containerItem in listContainerData)
            {
                ConsolContainer containerObj = containerItem;
                containerObj.LastMilestoneStatus = EventStatusLookup.GetStatus(containerItem?.ContainerMilestone?[0]?.EventCode ?? "");

                newContainerData.Add(containerObj);
            }

            return newContainerData;
        }

        public int GetCcTotal(PaginationFilterDto filter, ContainerFilterDto container)
        {
            return _consolRepository.GetCcTotal(filter, container);
        }

        public Dictionary<string, int> GetCcStats(PaginationFilterDto filter, ContainerFilterDto container)
        {
            var result = _consolRepository.GetCcStats(filter, container);
            return result.ToDictionary(stat => stat.Key, stat => stat.Value);
        }

        public List<LoglinesContainer> GetConsols(PaginationFilterDto paginationFilter, ContainerFilterSummaryDto? summaryFilter)
        {
            List<LoglinesContainer> consols = new List<LoglinesContainer>();
            var getConsols = _universalShipmentsRepository.GetContainers(paginationFilter, summaryFilter);
            List<string> transportModeLand = new List<string> { "COU", "RAI", "ROA" };

            foreach (var container in getConsols)
            {
                LoglinesContainer data = new LoglinesContainer();
                Shipment shipment = container.UniversalShipmentData.Shipment;
                var shipmentExist = shipment?.DataContext?.DataSourceCollection?
                       .Where(dc => dc.Type?.ToLower() == "forwardingconsol")
                       .Select(dc => dc.Key)
                       .FirstOrDefault() ?? string.Empty;

                var containerList = shipment?.ContainerCollection?.Container;
                if (shipmentExist == string.Empty || containerList == null) continue;

                foreach (var cont in containerList)
                {
                    data.ContainerID = cont.ContainerNumber;
                    data.ContainerMode = shipment?.ContainerMode?.Code ?? string.Empty;
                    data.TransportMode = transportModeLand.Contains(shipment?.TransportMode?.Code)
                        ? "LAND"
                        : shipment?.TransportMode?.Code
                        ?? string.Empty;
                    data.Weight = cont.GrossWeight;
                    data.Carrier = shipment?.TransportLegCollection?.TransportLeg?.FirstOrDefault()?.Carrier?.CompanyName ?? string.Empty;
                    data.Vessel = shipment?.TransportLegCollection?.TransportLeg?.Where(tl => tl.VesselName != null).Select(vn => vn.VesselName).FirstOrDefault() ?? string.Empty;
                    data.VoyageFlightTruckRef = shipment?.TransportLegCollection?.TransportLeg?.Where(tl => tl.VoyageFlightNo != null).Select(vn => vn.VoyageFlightNo)?.FirstOrDefault() ?? string.Empty;
                    data.GrossWeightVerificationMethod = cont?.GrossWeightVerificationType?.Code ?? string.Empty;
                    data.TrackingHistoryMilestone = shipment?.MilestoneCollection;
                }
                consols.Add(data);
            }
            return consols;
        }

        public IEnumerable<dynamic> GetStatusCounts(PaginationFilterDto? paginationFilter)
        {
            return _universalShipmentsRepository.GetStatusCountByTransportMode(paginationFilter);
        }

        public LoglinesContainerDetails mapContainerDetails(Shipment? shipment, Container? container, TransportLeg? transportLeg)
        {
            LoglinesContainerDetails loglinesShipmentTracking = new LoglinesContainerDetails();
            var shipmentId = shipment?.DataContext?.DataSourceCollection?
                    .Where(dc => dc.Type?.ToLower() == "forwardingshipment")
                    .Select(dc => dc.Key)
                    .FirstOrDefault() ?? string.Empty;
            loglinesShipmentTracking.ContainerNo = container.ContainerNumber ?? string.Empty;
            loglinesShipmentTracking.ContainerType = container?.ContainerType.Code ?? string.Empty;
            loglinesShipmentTracking.ContainerMode = container?.FCL_LCL_AIR.Description ?? string.Empty;
            loglinesShipmentTracking.DeliveryMode = container?.DeliveryMode ?? string.Empty;
            loglinesShipmentTracking.RelatedShipmentNumbers = shipment?.DataContext?.DataSourceCollection?
                .Where(dc => dc.Type?.ToLower() == "forwardingshipment" && container?.ContainerNumber == loglinesShipmentTracking.ContainerNo)
                .Select(dc => dc.Key)
                .ToList() ?? new List<string>();
            loglinesShipmentTracking.ConsolNo = shipment?.DataContext?.DataSourceCollection?
                    .Where(dc => dc.Type?.ToLower() == "forwardingconsol")
                    .Select(dc => dc.Key)
                    .FirstOrDefault() ?? string.Empty;
            var subShipment = shipment?.SubShipmentCollection?.FirstOrDefault(s => s.DataContext.DataSourceCollection
            .Where(dc => dc.Type?.ToLower() == "forwardingshipment").Select(dc => dc.Key).FirstOrDefault() == shipmentId) ?? null;
            loglinesShipmentTracking.SealNo = container?.Seal ?? string.Empty;
            loglinesShipmentTracking.VesselName = subShipment?.TransportLegCollection?.TransportLeg.FirstOrDefault(tl => tl.LegType == TransportLegLegType.Main)?.VesselName ?? string.Empty;
            loglinesShipmentTracking.VoyageNo = subShipment?.TransportLegCollection?.TransportLeg.FirstOrDefault(tl => tl.LegType == TransportLegLegType.Main)?.VoyageFlightNo ?? string.Empty;
            loglinesShipmentTracking.EmptyReturnedOn = container?.EmptyReturnedBy ?? string.Empty;
            loglinesShipmentTracking.ContainerETD = subShipment?.TransportLegCollection?.TransportLeg.FirstOrDefault(tl => tl.LegType == TransportLegLegType.Main)?.EstimatedDeparture ?? string.Empty;
            loglinesShipmentTracking.ContainerETA = subShipment?.TransportLegCollection?.TransportLeg.FirstOrDefault(tl => tl.LegType == TransportLegLegType.Main)?.EstimatedArrival ?? string.Empty;
            loglinesShipmentTracking.PortOfLoadingCode = subShipment?.TransportLegCollection?.TransportLeg.FirstOrDefault(tl => tl.LegType == TransportLegLegType.Main)?.PortOfLoading.Code ?? string.Empty;
            loglinesShipmentTracking.PortOfLoadingDesc = subShipment?.TransportLegCollection?.TransportLeg.FirstOrDefault(tl => tl.LegType == TransportLegLegType.Main)?.PortOfLoading.Name ?? string.Empty;
            loglinesShipmentTracking.PortOfDischargeCode = subShipment?.TransportLegCollection?.TransportLeg.FirstOrDefault(tl => tl.LegType == TransportLegLegType.Main)?.PortOfDischarge.Code ?? string.Empty;
            loglinesShipmentTracking.PortOfDischargeDesc = subShipment?.TransportLegCollection?.TransportLeg.FirstOrDefault(tl => tl.LegType == TransportLegLegType.Main)?.PortOfDischarge.Name ?? string.Empty;
            loglinesShipmentTracking.Weight = container?.GrossWeight ?? 0;



            return loglinesShipmentTracking;
        }

        public PackLinesContainer MapPackLineContainer(Shipment? shipment, Container? containerByNumber, TransportLeg? transportLeg)
        {
            PackLinesContainer packLineContainer = new PackLinesContainer();

            packLineContainer.PackageCount = shipment.TotalNoOfPacks;
            packLineContainer.PackTypeCode = shipment.TotalNoOfPacksPackageType.Code;
            packLineContainer.PackTypeDescription = shipment.TotalNoOfPacksPackageType.Description;
            packLineContainer.ActualWeight = shipment.TotalWeight;
            packLineContainer.ActualWeightUQ = shipment.TotalWeightUnit.Code;
            packLineContainer.ActualVolume = shipment.TotalVolume;
            packLineContainer.ActualVolumeUQ = shipment.TotalVolumeUnit.Code;
            packLineContainer.ContainerNo = containerByNumber.ContainerNumber;
            packLineContainer.ConsolPOL = shipment.PortOfLoading.Code;
            packLineContainer.ShipmentDestination = shipment.PortOfLoading.Code;
            packLineContainer.HouseBill = shipment.SubShipmentCollection.FirstOrDefault(subShip => subShip.WayBillType.Code == "HWB").WayBillNumber;
            packLineContainer.MasterBillNo = shipment.WayBillNumber;
            packLineContainer.Vessel = shipment.VesselName;
            packLineContainer.VoyageFlight = shipment.VoyageFlightNo;
            packLineContainer.ETD = transportLeg?.EstimatedDeparture;
            packLineContainer.ATD = transportLeg?.ActualDeparture;
            packLineContainer.ETA = transportLeg?.EstimatedArrival;
            packLineContainer.ATA = transportLeg?.ActualArrival;
            packLineContainer.DEP = transportLeg?.ScheduledDeparture;
            packLineContainer.ARV = transportLeg?.ScheduledArrival;
            packLineContainer.ContainerPackingOrder = shipment.ContainerCount;


            return packLineContainer;
        }

        public object RequestConsolFromCW(List<string> consolList)
        {
            object consolCollection;
            string ftpInboundDir = _sftpInboundSettings.ConsolInboundDir;
            List<object> consolErrList = new List<object>();
            string consolNo;
            int success = 0;
            int error = 0;
            int consolCount = 1;
            string xmlContent = null;
            Stopwatch totalStopwatch = new Stopwatch();
            totalStopwatch.Start();

            try
            {
                foreach (var consol in consolList)
                {
                    var uri = _appSettings.CWApi;
                    var user = _appSettings.CWUsername;
                    var pass = _appSettings.CWPassword;
                    var xmlText = @"<UniversalShipmentRequest xmlns=""http://www.cargowise.com/Schemas/Universal/2011/11"" version=""1.1"">
                          <ShipmentRequest>
                            <DataContext>
                              <DataTargetCollection>
                                <DataTarget>
                                  <Type>ForwardingConsol</Type>
                                  <Key>" + consol + @"</Key>
                                </DataTarget>
                              </DataTargetCollection>

                              <Company>
                                <Code>" + _appSettings.CWCompanyCode + @"</Code>
                              </Company>
                              <EnterpriseID>" + _appSettings.CWEnterpriseID + @"</EnterpriseID>
                              <ServerID>" + _appSettings.CWServer + @"</ServerID>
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
                                var reader = new StreamReader(streams);
                                xmlContent = reader.ReadToEnd();
                                var doc = _mainService.XmlDoc(xmlContent);
                                XmlNodeList universalShipmentElements = doc.GetElementsByTagName("UniversalShipment");
                                string filename = $"{consol}.xml";
                                if (universalShipmentElements.Count > 0)
                                {
                                    foreach (XmlElement element in universalShipmentElements)
                                    {
                                        UniversalShipmentData universalShipmentData = _mainService.LoadUniversalShipmentFromXMLString(element.OuterXml);
                                        CargowiseLibrary.UniversalShipment.Branch eventBranch = new CargowiseLibrary.UniversalShipment.Branch();
                                        eventBranch.Code = _appSettings.CWBranchCode;
                                        eventBranch.Name = BranchLookup.GetBranchName(_appSettings.CWBranchCode);
                                        universalShipmentData.Shipment.DataContext.EventBranch = eventBranch;

                                        consolNo = universalShipmentData.Shipment.DataContext?.DataSourceCollection?.FirstOrDefault(s => s.Type == "ForwardingConsol")?.Key;

                                        if (consolNo != null)
                                        {
                                            var existingConsol = _consolRepository.GetConsolByConsolNoAndEventBranch(consolNo, eventBranch.Code);
                                            
                                            if (existingConsol != null)
                                            {
                                                existingConsol.UniversalShipmentData = universalShipmentData;
                                                existingConsol.SftpFileName = $"{consolNo}.xml";
                                                _consolRepository.UpdateConsol(existingConsol);
                                            }

                                            else
                                            {
                                                var newShipment = new CargowiseUniversalShipment
                                                {
                                                    Id = Guid.NewGuid(),
                                                    UniversalShipmentData = universalShipmentData,
                                                    DataSourceConsolKey = consolNo,
                                                    CreatedAt = DateTime.Now,
                                                    UpdatedAt = DateTime.Now,
                                                    SftpFileName = filename
                                                };
                                                _consolRepository.CreateConsol(newShipment);
                                            }

                                            _logger.LogInformation($"Successfully saved data for Container ID {consolNo}");
                                        }
                                    }
                                }
                                else
                                {
                                    consolErrList = _sftpHelper.HandleFileErrorLocal("Consol", ftpInboundDir, totalStopwatch.ElapsedMilliseconds, consolCount, consolErrList, $"File is not type of Forwarding Consol {consol ?? "Unknown"}", xmlContent, null, consol);
                                    error++;
                                    consolCount++;
                                    continue;
                                }
                                _sftpHelper.MoveFileToCompletedLocal("Consol", ftpInboundDir, totalStopwatch.ElapsedMilliseconds, consolCount, xmlContent, null, consol);
                                success++;
                                consolCount++;
                            }
                        }
                        catch (Exception ex)
                        {
                            error++;
                            consolErrList = _sftpHelper.HandleFileErrorLocal("Consol", ftpInboundDir, totalStopwatch.ElapsedMilliseconds, consolCount, consolErrList, $"Error saving data for Container ID {consol ?? "Unknown"}: {ex.Message}", xmlContent, null, consol);
                            consolCount++;
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                _logger.LogError($"Error connecting to SFTP server: {ex.Message}");
                throw;
            }
            List<object> errResult = consolErrList
            .OfType<Tuple<string, string>>()
            .Select(err => (object)new
            {
                DataContext = err.Item1,
                ErrorMsg = err.Item2
            }).ToList();

            _sftpHelper.LogXMLErrors(consolErrList, ftpInboundDir);

            totalStopwatch.Stop();
            double seconds = totalStopwatch.ElapsedMilliseconds / 1000.0;
            string timeUsed = null;
            if (seconds < 60)
                timeUsed = $"{seconds:F1} s"; // 
            else if (seconds < 3600)
                timeUsed = $"{seconds / 60:F1} min";
            else
                timeUsed = $"{seconds / 3600:F1} h";

            consolCollection = new
            {
                Success = success,
                TotalTimeUsed = timeUsed,
                Error = error,
                ErrorLogPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "log", "error_xml_log", ftpInboundDir)
            };


            return consolCollection;
        }

        public object GetConsolXMLData()
        {
            object consolCollection;

            string ftpHostName = _sftpInboundSettings.Host;
            int ftpPortNumber = _sftpInboundSettings.Port;
            string ftpUserName = _sftpInboundSettings.Username;
            string ftpPassword = _sftpInboundSettings.Password;
            string ftpInboundDir = _sftpInboundSettings.ConsolInboundDir;
            List<object> consolErrList = new List<object>();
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

                    string consolNo = null;

                    try
                    {
                        using var fileStream = sftpClient.OpenRead(fileInfo.FullName);
                        using var reader = new StreamReader(fileStream);
                        string xmlText = reader.ReadToEnd();

                        var doc = _mainService.XmlDoc(xmlText);
                        XmlNodeList universalShipmentElements = doc.GetElementsByTagName("UniversalShipment");

                        if (universalShipmentElements.Count > 0)
                        {
                            foreach (XmlElement element in universalShipmentElements)
                            {
                                UniversalShipmentData universalShipmentData = _mainService.LoadUniversalShipmentFromXMLString(element.OuterXml);

                                consolNo = universalShipmentData.Shipment.DataContext?.DataSourceCollection?.FirstOrDefault(s => s.Type == "ForwardingConsol")?.Key;

                                if (consolNo != null)
                                {
                                    var existingConsol = _consolRepository.GetConsolByConsolNo(consolNo);

                                    if (existingConsol != null)
                                    {
                                        existingConsol.UniversalShipmentData = universalShipmentData;
                                        existingConsol.SftpFileName = fileInfo.FullName;
                                        _consolRepository.UpdateConsol(existingConsol);
                                    }
                                    else
                                    {
                                        var newShipment = new CargowiseUniversalShipment
                                        {
                                            Id = Guid.NewGuid(),
                                            UniversalShipmentData = universalShipmentData,
                                            DataSourceConsolKey = consolNo,
                                            CreatedAt = DateTime.Now,
                                            UpdatedAt = DateTime.Now,
                                            SftpFileName = fileInfo.FullName
                                        };
                                        _consolRepository.CreateConsol(newShipment);
                                    }

                                    Console.WriteLine($"Successfully saved data for Consol ID {consolNo}");
                                    _logger.LogInformation($"Successfully saved data for Consol ID {consolNo}");
                                }
                            }
                        }
                        else
                        {
                            reader.Dispose();
                            consolErrList = _sftpHelper.HandleFileError(sftpClient, ftpInboundDir, consolErrList, "File is not type of Forwarding Consol", null, fileInfo, null);
                            error++;
                            continue;
                        }
                        reader.Dispose();
                        _sftpHelper.MoveFileToCompleted(sftpClient, ftpInboundDir, null, fileInfo);
                        success++;
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error saving data for Container ID {consolNo ?? "Unknown"}");
                        error++;
                        consolErrList = _sftpHelper.HandleFileError(sftpClient, ftpInboundDir, consolErrList, $"Error saving data for Container ID {consolNo ?? "Unknown"}: {ex.Message}", null, fileInfo, null);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error connecting to SFTP server: {ex.Message}");
                throw;
            }
            List<object> errResult = consolErrList
            .OfType<Tuple<string, string>>()
            .Select(err => (object)new
            {
                DataContext = err.Item1,
                ErrorMsg = err.Item2
            }).ToList();

            _sftpHelper.LogXMLErrors(consolErrList, ftpInboundDir);

            consolCollection = new
            {
                Success = success,
                Error = error,
                ErrorList = errResult
            };

            return consolCollection;
        }

        private string GetCellValue(Cell cell, WorkbookPart workbookPart)
        {
            string value = cell.CellValue?.InnerText;
            if (cell.DataType != null && cell.DataType.Value == CellValues.SharedString)
            {
                return workbookPart.SharedStringTablePart.SharedStringTable.ChildElements[Int32.Parse(value)].InnerText;
            }
            return value;
        }

    }
}
