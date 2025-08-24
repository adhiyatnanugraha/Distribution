using Minio;
using Minio.DataModel.Args;
using LogisticalApi.Services.Interface;
using Minio.Exceptions;
using LogisticalApi.Models.Settings;
using Microsoft.Extensions.Options;
using LogisticalApi.Models;
using LogisticalApi.Repositories.Interface;
using CargowiseLibrary.UniversalShipment;
using System.IO;

namespace LogisticalApi.Services
{
    public class MinioService : IMinioService
    {
        private readonly IMinioClient _minio;
        private readonly MinioSettings _minioSettings;
        private readonly IMDbFileUploadRepository _fileUploadRepository;
        public MinioService(IOptions<MinioSettings> minioSettings, IMDbFileUploadRepository fileUploadRepository)
        {
            _minioSettings = minioSettings.Value;
            _minio = new MinioClient()
                .WithEndpoint(_minioSettings.EndPoint)
                .WithRegion(_minioSettings.Region)
                .WithCredentials(_minioSettings.AccessKey, _minioSettings.SecretKey)
                .Build();
            _fileUploadRepository = fileUploadRepository;
        }

        
        public EDocumentation GetAllEDocsInfo()
        {
            return _fileUploadRepository.GetAllEDocsInfo();
        }

        public EDocumentation GetEDocumentation(string id)
        {
            return _fileUploadRepository.GetEDocumentation(id);
        }

        public EDocumentation GetEDocumentationByFileName(string fileName)
        {
            return _fileUploadRepository.GetEDocumentationByFileName(fileName);
        }

        public async Task UploadFileAsync(string objectName, Stream stream, string fileType, string? shipmentNo, string? documentType)
        {
            EDocumentation eDoc = new EDocumentation();
            var fileName = objectName;
            if (!string.IsNullOrEmpty(shipmentNo))
            {
                string folderName = shipmentNo.EndsWith("/") ? shipmentNo : shipmentNo + "/";

                objectName = folderName + objectName;
            }

            var args = new PutObjectArgs()
                .WithBucket(_minioSettings.Bucket)
                .WithObject(objectName)
                .WithStreamData(stream)
                .WithObjectSize(stream.Length)
                .WithContentType(fileType);

            await _minio.PutObjectAsync(args);

            DateTime utcTime = DateTime.UtcNow;

            TimeZoneInfo jakartaTimeZone = TimeZoneInfo.FindSystemTimeZoneById("SE Asia Standard Time");


            string formattedTime = TimeZoneInfo.ConvertTimeFromUtc(utcTime, jakartaTimeZone).ToString();
            eDoc.Id = Guid.NewGuid();
            eDoc.FileName = fileName;
            eDoc.DocumentType = documentType;
            eDoc.DatedAdded = formattedTime;
            eDoc.ShipmentNo = shipmentNo;
            _fileUploadRepository.SaveFileInfoToDb(eDoc);
        }
        public async Task<Stream> DownloadFileAsync(string objectName, string? shipmentNo)
        {
            if(shipmentNo != null) objectName = shipmentNo + "/" + objectName;
            var memoryStream = new MemoryStream();

            bool objectExists = await ObjectExistsAsync(objectName);
            if (!objectExists)
            {
                var file = GetEDocumentationByFileName(objectName);
                if (file == null) return null;
                _fileUploadRepository.DeleteEDocumentation(file.Id.ToString());
                return null;
            }
            GetObjectArgs args = new GetObjectArgs()
                    .WithBucket(_minioSettings.Bucket)
                    .WithObject(objectName)
                    .WithCallbackStream((stream) =>
                    {
                        stream.CopyTo(memoryStream);
                    });
            await _minio.GetObjectAsync(args);

            memoryStream.Position = 0;

            return memoryStream;
        }

        public async Task DeleteFileAsync(string id,string objectName, string? shipmentNo)
        {
            if (!string.IsNullOrEmpty(shipmentNo))
            {
                string folderName = shipmentNo.EndsWith("/") ? shipmentNo : shipmentNo + "/";
                objectName = folderName + objectName;
            }
            RemoveObjectArgs args = new RemoveObjectArgs()
                    .WithBucket(_minioSettings.Bucket)
                    .WithObject(objectName);

            await _minio.RemoveObjectAsync(args);

            _fileUploadRepository.DeleteEDocumentation(id);
        }

        private async Task<bool> ObjectExistsAsync(string objectName)
        {
            try
            {
                StatObjectArgs args = new StatObjectArgs()
                    .WithBucket(_minioSettings.Bucket)
                    .WithObject(objectName);

                var stat = await _minio.StatObjectAsync(args);

                if(stat.Size == 0) return false;

                return stat != null;
            }
            catch (MinioException ex)
            {
                Console.WriteLine("Error while checking object existence: " + ex.Message);
                return false;
            }
        }

    }
}
