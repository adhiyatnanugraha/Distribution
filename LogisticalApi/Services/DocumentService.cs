using CargowiseLibrary.UniversalEvent;
using CargowiseLibrary.UniversalResponse;
using LogisticalApi.Helpers;
using LogisticalApi.Models.CargowiseData;
using LogisticalApi.Models.Settings;
using LogisticalApi.Services.Interface;
using Microsoft.Extensions.Options;
using System.IO.Compression;
using System.Net.Http.Headers;
using System.Text;
using Company = CargowiseLibrary.UniversalEvent.Company;
using DataContext = CargowiseLibrary.UniversalEvent.DataContext;
using DataTarget = CargowiseLibrary.UniversalEvent.DataTarget;

namespace LogisticalApi.Services
{
    public class DocumentService : IDocumentService
    {
        private readonly AppSettings _appSettings;
        private readonly AwsSettings _awsSettings;
        private readonly IMainService _mainService;

        public DocumentService(
           IOptions<AppSettings> appSettings,
           IMainService mainService,
           IOptions<AwsSettings> awsSettings)
        {
            _mainService = mainService;
            _appSettings = appSettings.Value;
            _awsSettings = awsSettings.Value;
        }

        public string UploadFileToAws(string key, string filename, Stream fileData)
        {
            string myBucketName = "controlglobal";
            string s3DirectoryName = "customDeclaration/" + key;
            AmazonUploader myUploader = new ();
            var a = myUploader.sendMyFileToS3(_awsSettings, fileData, myBucketName, s3DirectoryName, filename.Replace(" ", "-"));
            if (a)
            {
                return $"https://{myBucketName}.s3.us-east-2.amazonaws.com/" + s3DirectoryName + "/" + filename.Replace(" ", "-");
            }
            else
            {
                return null;
            }
        }

        private string GenerateUniversalDocumentRequset(CargowiseUniversalDocumentRequest file, string key)
        {
            var newDataTarget = new DataTarget();
            string targetType;
            if (key.Contains("S"))
            {
                targetType = "ForwadingShipment";
            }
            else if (key.Contains("C"))
            {
                targetType = "ForwadingConsol";
            }
            else if (key.Contains("B"))
            {
                targetType = "CustomsDeclaration";
            }
            else
            {
                return null;
            }

            newDataTarget.Type = targetType;
            newDataTarget.Key = key;

            var dataTargetCollection = new DataTarget[1];
            dataTargetCollection[0] = newDataTarget;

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

            var now = DateTime.UtcNow.AddHours(10);

            var documentType = new DocumentType();
            documentType.Code = "PAL";

            var attachedDocument = new AttachedDocument();
            attachedDocument.FileName = file.AttachedDocument.FileName;
            attachedDocument.ImageData = file.AttachedDocument.ImageData;
            attachedDocument.Type = documentType;
            attachedDocument.IsPublished = true;
            attachedDocument.IsPublishedSpecified = true;

            var attachedDocuments = new AttachedDocument[1];
            attachedDocuments[0] = attachedDocument;

            var newEvent = new Event();
            newEvent.DataContext = dataContext;
            newEvent.EventTime = now.ToString("yyyy-MM-ddTHH:mm:ss");
            newEvent.EventType = "DDI";
            newEvent.AttachedDocumentCollection = attachedDocuments;

            var newUniversalEvent = new UniversalEventData();
            newUniversalEvent.Event = newEvent;


            return _mainService.ToXML(newUniversalEvent);
        }

        public UniversalResponseData UploadFileToWiseCloud(CargowiseUniversalDocumentRequest file, string key)
        {
            string content = GenerateUniversalDocumentRequset(file, key);
            if (content == null) return null;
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
    }
}
