using CargowiseLibrary.UniversalDocumentRequest;
using CargowiseLibrary.UniversalEvent;
using CargowiseLibrary.UniversalResponse;
using LogisticalApi.Helpers;
using LogisticalApi.Models.CargowiseData;
using LogisticalApi.Models.Settings;
using LogisticalApi.Repositories.Interface;
using LogisticalApi.Services.Interface;
using LogisticalApi.Services.Interface.IUniversal;
using Microsoft.Extensions.Options;
using System.IO.Compression;
using System.Net.Http.Headers;
using System.Text;
using DataTarget = CargowiseLibrary.UniversalDocumentRequest.DataTarget;
using DataContext = CargowiseLibrary.UniversalDocumentRequest.DataContext;
using Company = CargowiseLibrary.UniversalDocumentRequest.Company;
using AttachedDocument = CargowiseLibrary.UniversalEvent.AttachedDocument;

using LogisticalApi.Repositories.MongoDb;
using Microsoft.AspNetCore.Mvc;
using System.Xml.Serialization;
using System.Xml;

namespace LogisticalApi.Services.Universal
{
    public class UniversalDocumentRequestService : IUniversalDocumentRequestService
    {
        private readonly AppSettings _appSettings;
        private readonly IMainService _mainService;
        private readonly IMDbUniversalDocumentRequestRepository _universalDocumentRequestRepository;
        private readonly IMDbUniversalShipmentsRepository _universalShipmentsRepository;
        private readonly IMDbBookingShipmentsRepository _bookingShipmentRepository;
        private readonly IMDbShipInstructionRepository _shipInstructionRepository;
        private readonly IMDbVendorBookingRepository _vendorBookingRepository;
        private readonly IMDbSimpleUniversalDocumentRequestRepository _universalSimpleDocumentRequestRepository;
        private readonly CurrentStaffHelper _currentStaffHelper;
        private readonly IMDbNativeCompanyRepository _nativeCompanyRepository;
        private readonly IMDbNativeStaffRepository _nativeStaffRepository;
        private readonly ILogger<UniversalDocumentRequestService> _logger;

        public UniversalDocumentRequestService(
           IOptions<AppSettings> appSettings,
           IMainService mainService,
           IMDbUniversalDocumentRequestRepository repository,
           CurrentStaffHelper currentStaffHelper,
           IMDbNativeCompanyRepository nativeCompanyRepository,
           IMDbNativeStaffRepository nativeStaffRepository,
           ILogger<UniversalDocumentRequestService> logger,
           IMDbUniversalDocumentRequestRepository universalDocumentRequestRepository,
           IMDbUniversalShipmentsRepository universalShipmentsRepository,
           IMDbBookingShipmentsRepository bookingShipmentRepository,
           IMDbVendorBookingRepository vendorBookingRepository,
        IMDbSimpleUniversalDocumentRequestRepository universalSimpleDocumentRequestRepository
           )
        {
            _mainService = mainService;
            _appSettings = appSettings.Value;
            _universalDocumentRequestRepository = repository;
            _currentStaffHelper = currentStaffHelper;
            _nativeCompanyRepository = nativeCompanyRepository;
            _nativeStaffRepository = nativeStaffRepository;
            _universalDocumentRequestRepository = universalDocumentRequestRepository;
            _universalSimpleDocumentRequestRepository = universalSimpleDocumentRequestRepository;
            _universalShipmentsRepository = universalShipmentsRepository;
            _bookingShipmentRepository = bookingShipmentRepository;
            _vendorBookingRepository = vendorBookingRepository;
            _logger = logger;
        }

        private string GenerateUniversalDocument(DataTarget data)
        {
            var dataTargetCollection = new DataTarget[1];
            dataTargetCollection[0] = data;

            var company = new Company
            {
                Code = "ITM"
            };

            var dataContext = new DataContext
            {
                DataTargetCollection = dataTargetCollection,
                Company = company,
                EnterpriseID = "SWR",
                ServerID = "TRN"
            };

            var filter = new DocumentFilter
            {
                Type = DocumentFilterType.IsPublished,
                Value = "True"
            };

            var filterCollection = new DocumentFilter[1];
            filterCollection[0] = filter;

            var documentRequest = new DocumentRequest();
            documentRequest.DataContext = dataContext;
            documentRequest.FilterCollection = filterCollection;

            var universalDocumentRequestData = new UniversalDocumentRequestData();
            universalDocumentRequestData.DocumentRequest = documentRequest;
            return _mainService.ToXML(universalDocumentRequestData);
        }
        public UniversalResponseData GetUniversalDocumentFromCargowise(DataTarget dataTarget)
        {
            string content = GenerateUniversalDocument(dataTarget);
            //Stream streamedContent = generateStream(content);
            byte[] bytedContent = Encoding.Default.GetBytes(content);
            var contentUtf8 = Encoding.UTF8.GetBytes(content);
            try
            {
                using (var sourceStream = new MemoryStream(bytedContent))
                {
                    var response = Post(sourceStream);
                    var responseStatus = response.StatusCode;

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
                                return universalResponse;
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

        public CargowiseUniversalDocumentRequest GetUniversalDocumentByCustomDeclarationKeyAndFileName(string customDeclarationKey, string fileName)
        {
            return _universalDocumentRequestRepository.GetUniversalDocumentRequestByCustomDeclarationKeyAndFileName(customDeclarationKey, fileName);
        }

        public CargowiseUniversalDocumentRequest CreateUniversalDocument(CargowiseUniversalDocumentRequest newCargowiseUniversalDocument)
        {
            return _universalDocumentRequestRepository.CreateUniversalDocumentRequest(newCargowiseUniversalDocument);
        }

        public CargowiseUniversalDocumentRequest UpdateUniversalDocument(CargowiseUniversalDocumentRequest cargowiseUniversalDocument)
        {
            return _universalDocumentRequestRepository.UpdateUniversalDocumentRequest(cargowiseUniversalDocument);
        }

        public List<CargowiseSimpleUniversalDocumentRequest> GetUniversalDocumentRequestByJobKey(string jobKey)
        {
            return _universalSimpleDocumentRequestRepository.GetUniversalDocumentRequestByJobKey(jobKey);
        }

        public CargowiseSimpleUniversalDocumentRequest UploadUniversalDocumentToWiseCloudAndDatabase(CargowiseUniversalDocumentCreate doc)
        {
            try
            {
                // Check if job exist
                var actualJobType = GetActualJobType(doc.JobKey, doc.JobType);
                if (actualJobType == null)
                {
                    throw new KeyNotFoundException($"Document {doc.JobKey} of type {doc.JobType} does not exist.");
                }

                // Check if document type available
                if (String.IsNullOrEmpty(DocumentCodeLookup.GetDocumentDescription(doc.DocumentTypeCode)))
                {
                    throw new ArgumentException($"There is no document type of: {doc.DocumentTypeCode}");
                }

                // Extract file information
                var fileName = doc.File.FileName;
                var fileSize = doc.File.Length;

                // Check if file size exceeds 5MB (5 * 1024 * 1024 bytes)
                if (fileSize > 5 * 1024 * 1024)
                {
                    throw new InvalidOperationException("File size cannot exceed 5MB.");
                }

                byte[] fileData;

                try
                {
                    using (var memoryStream = new MemoryStream())
                    {
                        doc.File.CopyTo(memoryStream);
                        fileData = memoryStream.ToArray();
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("Error reading file data.", ex);
                }

                // Prepare data context
                CargowiseLibrary.UniversalEvent.DataContext dataContext;
                try
                {
                    var jobKey = doc.JobKey;

                    // TODO: CHANGE IT AFTER FINISHING MANAGE USER
                    var companyCode = _currentStaffHelper.GetCurrentUser()?.CompanyCode;

                    if (string.IsNullOrWhiteSpace(companyCode)) throw new Exception("Company code could not be retrieved.");

                    dataContext = new CargowiseLibrary.UniversalEvent.DataContext
                    {
                        DataTargetCollection = new[]
                        {
                            new CargowiseLibrary.UniversalEvent.DataTarget
                            {
                                Type = actualJobType?.ToString(),
                                Key = jobKey
                            }
                        },
                        Company = new CargowiseLibrary.UniversalEvent.Company
                        {
                            Code = companyCode
                        },
                        EnterpriseID = _appSettings.CWEnterpriseID,
                        ServerID = _appSettings.CWServer
                    };
                }
                catch (Exception ex)
                {
                    throw new Exception("Failed to create data context.", ex);
                }

                // Create event and serialize to XML
                string xml;
                try
                {
                    var ue = new Event
                    {
                        DataContext = dataContext,
                        EventTime = DateTime.UtcNow.ToString("yyyy-MM-dd'T'HH:mm:ss.ff"),
                        EventType = "DDI",
                        IsEstimate = false,
                        AttachedDocumentCollection = new[]
                        {
                            new AttachedDocument
                            {
                                FileName = fileName,
                                ImageData = fileData,
                                Type = new CargowiseLibrary.UniversalEvent.DocumentType
                                {
                                    Code = doc.DocumentTypeCode
                                },
                                IsPublished = true,
                            }
                        }
                    };

                    var universalEventData = new UniversalEventData { Event = ue };
                    xml = _mainService.ToXML(universalEventData);
                }
                catch (Exception ex)
                {
                    throw new Exception("Failed to create XML payload.", ex);
                }

                // Upload to Cargowise API
                var retrievedFileName = String.Empty;
                try
                {
                    var uri = new Uri(_appSettings.CWApi);
                    var client = new HttpXmlClient(uri, true, _appSettings.CWUsername, _appSettings.CWPassword);

                    using (var stream = new MemoryStream(Encoding.UTF8.GetBytes(xml)))
                    {
                        var response = client.Post(stream);

                        var universalResponseData = GetUniversalResponseData(response);
                        var universalEventData = MapXMLToUniversalEvent(universalResponseData?.Data);

                        // Check whether the response is success
                        var processingStatusValue = universalEventData?
                            .Event
                            .ContextCollection
                            .Where(
                                context =>
                                    string.Equals(context.Type.Value.ToString(), "processingstatuscode", StringComparison.OrdinalIgnoreCase)
                            )
                            .FirstOrDefault()
                            ?.Value ?? "DCD";

                        // Fail to download
                        if (universalResponseData?.Status != "PRS" || processingStatusValue != "PRS")
                        {
                            // Retrieve failure reason if available in the event structure
                            var failureReason = universalEventData?
                                .Event
                                .ContextCollection
                                .Where(
                                    context =>
                                        string.Equals(context.Type.Value.ToString(), "failurereason", StringComparison.OrdinalIgnoreCase)
                                )
                                .FirstOrDefault()
                                ?.Value ?? null;

                            if (failureReason == null) _logger.LogError(failureReason);
                            throw new Exception($"Failed to upload to CargoWise. Please contact your system administrator.");
                        }

                        // Get the process log
                        var processingLogValue = universalEventData?
                            .Event
                            .ContextCollection
                            .Where(
                                context =>
                                    string.Equals(context.Type.Value.ToString(), "ProcessingLog", StringComparison.OrdinalIgnoreCase)
                            )
                            .FirstOrDefault()
                            ?.Value ?? String.Empty;

                        // Get filename
                        retrievedFileName = FileHelper.ExtractFileNameFromProcessingLog(processingLogValue);

                        // As a fail safe
                        if (retrievedFileName == null)
                        {
                            retrievedFileName = fileName;
                        }
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("Failed to upload document to Cargowise API.", ex);
                }

                // Upload to local database 
                try
                {
                    CargowiseSimpleUniversalDocumentRequest cwDoc = new CargowiseSimpleUniversalDocumentRequest()
                    {
                        FileName = retrievedFileName,
                        FileType = doc.File.ContentType,
                        JobKey = doc.JobKey,
                        JobType = doc.JobType,
                        DocumentType = new CargowiseLibrary.UniversalEvent.DocumentType
                        {
                            Code = doc.DocumentTypeCode,
                            Description = DocumentCodeLookup.GetDocumentDescription(doc.DocumentTypeCode)
                        }
                    };

                    var savedEntity = _universalSimpleDocumentRequestRepository.CreateUniversalDocumentRequest(cwDoc);
                    return savedEntity;
                }
                catch (Exception ex)
                {
                    throw new Exception("Failed to save document metadata to database.", ex);
                }
            }
            catch (KeyNotFoundException)
            {
                throw;
            }
            catch (InvalidOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                // Log full exception here, or return structured error result
                 _logger.LogError(ex, "UploadUniversalDocumentToWiseCloudAndDatabase failed.");
                throw new Exception("An error occurred during universal document upload process.", ex);
            }
        }

        public CargowiseSimpleUniversalDocumentRequest UploadUniversalDocumentToDatabase(CargowiseUniversalDocumentCreate doc)
        {
            try
            {
                // Check if job exist
                var actualJobType = GetActualJobType(doc.JobKey, doc.JobType);
                if (actualJobType == null)
                {
                    throw new KeyNotFoundException($"Document {doc.JobKey} of type {doc.JobType} does not exist.");
                }

                // Check if document type available
                if (String.IsNullOrEmpty(DocumentCodeLookup.GetDocumentDescription(doc.DocumentTypeCode)))
                {
                    throw new ArgumentException($"There is no document type of: {doc.DocumentTypeCode}");
                }

                // Extract file information
                var fileName = doc.File.FileName;
                var fileSize = doc.File.Length;

                // Check if file size exceeds 5MB (5 * 1024 * 1024 bytes)
                if (fileSize > 5 * 1024 * 1024)
                {
                    throw new InvalidOperationException("File size cannot exceed 5MB.");
                }

                byte[] fileData;

                try
                {
                    using (var memoryStream = new MemoryStream())
                    {
                        doc.File.CopyTo(memoryStream);
                        fileData = memoryStream.ToArray();
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("Error reading file data.", ex);
                }

                // Prepare data context
                CargowiseLibrary.UniversalEvent.DataContext dataContext;
                try
                {
                    var jobKey = doc.JobKey;
                    var companyCode = _currentStaffHelper.GetCurrentUser()?.CompanyCode;

                    if (string.IsNullOrWhiteSpace(companyCode)) throw new Exception("Company code could not be retrieved.");

                    dataContext = new CargowiseLibrary.UniversalEvent.DataContext
                    {
                        DataTargetCollection = new[]
                        {
                            new CargowiseLibrary.UniversalEvent.DataTarget
                            {
                                Type = doc.JobType.ToString(),
                                Key = jobKey
                            }
                        },
                        Company = new CargowiseLibrary.UniversalEvent.Company
                        {
                            Code = companyCode
                        },
                        EnterpriseID = _appSettings.CWEnterpriseID,
                        ServerID = _appSettings.CWServer
                    };
                }
                catch (Exception ex)
                {
                    throw new Exception("Failed to create data context.", ex);
                }

                // Create event and serialize to XML
                string xml;
                try
                {
                    var ue = new Event
                    {
                        DataContext = dataContext,
                        EventTime = DateTime.UtcNow.ToString("yyyy-MM-dd'T'HH:mm:ss.ff"),
                        EventType = "DDI",
                        IsEstimate = false,
                        AttachedDocumentCollection = new[]
                        {
                            new AttachedDocument
                            {
                                FileName = fileName,
                                ImageData = fileData,
                                Type = new CargowiseLibrary.UniversalEvent.DocumentType
                                {
                                    Code = doc.DocumentTypeCode
                                },
                                IsPublished = true,
                            }
                        }
                    };

                    var universalEventData = new UniversalEventData { Event = ue };
                    xml = _mainService.ToXML(universalEventData);
                }
                catch (Exception ex)
                {
                    throw new Exception("Failed to create XML payload.", ex);
                }

                // Get filename
                List<string> existingFileNames = _universalSimpleDocumentRequestRepository.GetFileNamesFromJobKey(doc.JobKey);
                var retrievedFileName = FileHelper.GetUniqueFileName(fileName, existingFileNames);

                // Upload to local database 
                try
                {
                    CargowiseSimpleUniversalDocumentRequest cwDoc = new CargowiseSimpleUniversalDocumentRequest()
                    {
                        FileName = retrievedFileName,
                        FileType = doc.File.ContentType,
                        JobKey = doc.JobKey,
                        JobType = doc.JobType,
                        FileData = fileData,
                        DocumentType = new CargowiseLibrary.UniversalEvent.DocumentType
                        {
                            Code = doc.DocumentTypeCode,
                            Description = DocumentCodeLookup.GetDocumentDescription(doc.DocumentTypeCode)
                        }
                    };

                    var savedEntity = _universalSimpleDocumentRequestRepository.CreateUniversalDocumentRequest(cwDoc);
                    return savedEntity;
                }
                catch (Exception ex)
                {
                    throw new Exception("Failed to save document metadata to database.", ex);
                }
            }
            catch (Exception ex) when (ex is KeyNotFoundException || ex is InvalidOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                // Log full exception here, or return structured error result
                _logger.LogError(ex, "UploadUniversalDocumentToDatabase failed.");
                throw new Exception("An error occurred during universal document upload process.", ex);
            }
        }

        public List<CargowiseSimpleUniversalDocumentRequest> MoveEDocsToCargowise(string oldJobKey, string newJobKey)
        {
            try
            {
                // Get all edocs if availables
                var eDocs = _universalSimpleDocumentRequestRepository.GetUniversalDocumentRequestByJobKey(oldJobKey);

                var savedDocument = new List<CargowiseSimpleUniversalDocumentRequest>();

                if (eDocs != null)
                {
                    // Move to cargowise
                    foreach (var eDoc in eDocs)
                    {
                        // Create create object
                        CargowiseUniversalDocumentCreate cargowiseUniversalDocumentCreate = new CargowiseUniversalDocumentCreate()
                        {
                            JobKey = newJobKey,
                            JobType = eDoc.JobType,
                            DocumentTypeCode = eDoc.DocumentType.Code,
                            File = ConvertByteArrayToFormFile(eDoc.FileData, eDoc.FileName, eDoc.FileType),
                        };

                        var uploadedFile = UploadUniversalDocumentToWiseCloudAndDatabase(cargowiseUniversalDocumentCreate);

                        // Removed the stored file after success
                        _universalSimpleDocumentRequestRepository.DeleteUniversalDocumentRequestByJobKeyAndFileName(oldJobKey, eDoc.FileName);

                        savedDocument.Add(uploadedFile);
                    }
                }

                return savedDocument;

            } catch (Exception ex)
            {
                _logger.LogError($"Unable to move all edocs to Cargowise: {ex.Message}");
                throw new Exception("Unable to move all edocs to CargoWise. Please contact your server administrator.");
            }
        }

        public FileContentResult GetUniversalDocumentRequestByDocumentName(string jobKey, string fileName)
        {
            // Retrieve the document metadata
            var document = _universalSimpleDocumentRequestRepository.GetUniversalDocumentRequestByDocumentName(jobKey, fileName);
            if (document == null)
            {
                return null;
            }

            CargowiseLibrary.UniversalDocumentRequest.DataContext dataContext;
            try
            {
                // Prepare data context for the document request
                dataContext = new CargowiseLibrary.UniversalDocumentRequest.DataContext
                {
                    DataTargetCollection = new[]
                    {
                        new CargowiseLibrary.UniversalDocumentRequest.DataTarget
                        {
                            Type = document.JobType.ToString(),
                            Key = jobKey
                        }
                    },
                    EnterpriseID = _appSettings.CWEnterpriseID,
                    ServerID = _appSettings.CWServer
                };
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to create data context.", ex);
            }

            UniversalDocumentRequestData documentRequestData;
            try
            {
                var filters = new List<CargowiseLibrary.UniversalDocumentRequest.DocumentFilter>
                {
                    new CargowiseLibrary.UniversalDocumentRequest.DocumentFilter
                    {
                        Type = DocumentFilterType.FileName,
                        Value = fileName,
                    }
                };

                documentRequestData = new UniversalDocumentRequestData
                {
                    DocumentRequest = new DocumentRequest
                    {
                        DataContext = dataContext,
                        FilterCollection = filters.ToArray()
                    }
                };
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to prepare document request data.", ex);
            }

            string xmlString;
            try
            {
                // Serialize request data to XML
                xmlString = _mainService.ToXML(documentRequestData);
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to serialize document request to XML.", ex);
            }

            byte[] documentBytes;
            try
            {
                var uri = new Uri(_appSettings.CWApi);
                var client = new HttpXmlClient(uri, true, _appSettings.CWUsername, _appSettings.CWPassword);

                using (var stream = new MemoryStream(Encoding.UTF8.GetBytes(xmlString)))
                {
                    var response = client.Post(stream);
                    var universalResponse = GetUniversalResponseData(response);

                    if (universalResponse?.Status != "PRS")
                    {
                        throw new Exception("Cargowise API error. Please contact your system administrator.");
                    }

                    var universalEvent = MapXMLToUniversalEvent(universalResponse.Data);
                    var imageData = universalEvent?.Event.AttachedDocumentCollection
                        .FirstOrDefault(doc => doc.FileName == fileName)?
                        .ImageData;

                    documentBytes = imageData ?? Array.Empty<byte>();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to fetch document from Cargowise API.", ex);
            }

            return new FileContentResult(documentBytes, document.FileType)
            {
                FileDownloadName = fileName
            };
        }

        #region Helper Function
        private CargowiseJobType? GetActualJobType(string jobKey, CargowiseJobType jobType)
        {
            switch (jobType)
            {
                /*
                 * This logic determines the actual CargowiseJobType based on the given jobKey.
                 * 
                 * Although the requested type is ForwardingBooking, we first check if a corresponding
                 * ForwardingShipment already exists. This is because bookings or instructions may have
                 * already been converted (synced) into a shipment.
                 * 
                 * The check order reflects the priority:
                 * 1. If a UniversalShipment exists, we treat the job as a ForwardingShipment.
                 * 2. Otherwise, we check for the existence of a BookingShipment, VendorBooking, 
                 *    or ShipInstruction — any of which would indicate a ForwardingBooking.
                 * 
                 * This approach ensures that we always return the most up-to-date and accurate job type,
                 * considering possible transitions from booking to shipment.
                 */

                case CargowiseJobType.ForwardingBooking:
                    if (_universalShipmentsRepository.GetUniversalShipmentByShipmentNo(jobKey) != null)
                        return CargowiseJobType.ForwardingShipment; // it's a shipment even if the jobType asked was Booking

                    if (_bookingShipmentRepository.GetBookingShipmentByBookNo(jobKey) != null)
                        return CargowiseJobType.ForwardingBooking;

                    if (_vendorBookingRepository.GetVendorBookingByBookNo(jobKey) != null)
                        return CargowiseJobType.ForwardingBooking;

                    if (_shipInstructionRepository.GetShipInstructionByBookNo(jobKey) != null)
                        return CargowiseJobType.ForwardingBooking;

                    return null;

                case CargowiseJobType.ForwardingShipment:
                    if (_universalShipmentsRepository.GetUniversalShipmentByShipmentNo(jobKey) != null)
                        return CargowiseJobType.ForwardingShipment;

                    return null;

                default:
                    throw new ArgumentException("Functionality for this job type is not implemented.");
            }
        }

        private UniversalResponseData? GetUniversalResponseData(HttpResponseMessage? response)
        {
            if (response == null) return null;

            Stream stream = response.Content.ReadAsStream();

            if (response.Content.Headers.ContentEncoding.Contains("gzip", StringComparer.InvariantCultureIgnoreCase))
            {
                stream = new GZipStream(stream, CompressionMode.Decompress);
            }

            using var reader = new StreamReader(stream);
            string xmlContent = reader.ReadToEnd();

            var serializer = new XmlSerializer(typeof(UniversalResponseData));
            using var stringReader = new StringReader(xmlContent);
            return serializer.Deserialize(stringReader) as UniversalResponseData;
        }

        private UniversalEventData? MapXMLToUniversalEvent(XmlElement? dataElement)
        {
            if (dataElement == null)
                return null;

            var serializer = new XmlSerializer(typeof(UniversalEventData));
            using var nodeReader = new XmlNodeReader(dataElement);
            return serializer.Deserialize(nodeReader) as UniversalEventData;
        }

        private IFormFile ConvertByteArrayToFormFile(byte[] fileBytes, string fileName, string contentType = "application/octet-stream")
        {
            var stream = new MemoryStream(fileBytes);
            return new FormFile(stream, 0, fileBytes.Length, "file", fileName)
            {
                Headers = new HeaderDictionary(),
                ContentType = contentType
            };
        }

        private HttpResponseMessage Post(Stream content)
        {
            return Request(HttpMethod.Post, content);
        }

        private HttpResponseMessage Request(HttpMethod method, Stream content)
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
        #endregion
    }
}
