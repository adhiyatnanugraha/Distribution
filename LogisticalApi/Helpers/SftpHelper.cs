using Renci.SshNet.Sftp;
using Renci.SshNet;
using LogisticalApi.Services.Universal;
using SharpCompress.Common;
using DocumentFormat.OpenXml.Wordprocessing;

namespace LogisticalApi.Helpers
{
    public class SftpHelper
    {

        private readonly ILogger<SftpHelper> _logger;
        private readonly string baseDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory);
        public SftpHelper(ILogger<SftpHelper> logger)
        {
            _logger = logger;
        }

        public List<object> HandleFileError(SftpClient sftpClient, string ftpInboundDir, List<object> dataErrList, string errorMessage, string? xmlContent = null ,ISftpFile? fileInfo = null, string? dataId = null)
        {
            try
            {
                string filename;
                string errorFolderPath = Path.Combine("/Inbound/Archive/Error", ftpInboundDir);
                if (fileInfo != null)
                {
                    filename = fileInfo.Name;
                    if (!sftpClient.Exists(errorFolderPath))
                    {
                        sftpClient.CreateDirectory(errorFolderPath);
                    }

                    string errorFilePath = Path.Combine(errorFolderPath, filename);
                    if (sftpClient.Exists(errorFilePath))
                    {
                        sftpClient.Delete(errorFilePath);
                    }
                    fileInfo.MoveTo(errorFilePath);
                }else if (xmlContent != null)
                {
                    filename=$"{dataId}.xml";
                    if (!sftpClient.Exists(errorFolderPath))
                    {
                        sftpClient.CreateDirectory(errorFolderPath);
                    }
                    string errorFilePath = Path.Combine(errorFolderPath, filename);
                    if (sftpClient.Exists(errorFilePath))
                    {
                        sftpClient.Delete(errorFilePath);
                    }
                    sftpClient.WriteAllText(errorFolderPath, xmlContent);
                }
                

                _logger.LogError($"Error processing file {fileInfo.Name}: {errorMessage}");
                dataErrList.Add(new Tuple<string, string>(fileInfo.Name, errorMessage));
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to move file {fileInfo.Name} to error folder: {ex.Message}");
                throw;
            }
            return dataErrList;
        }


        public void MoveFileToCompleted(SftpClient sftpClient, string ftpInboundDir, string? xmlContent = null, ISftpFile? fileInfo = null, string? dataId = null)
        {
            string filename;
            string completedFolderPath = Path.Combine("/Completed", ftpInboundDir);
            if(fileInfo != null)
            {
                filename = fileInfo.Name;
                if (!sftpClient.Exists(completedFolderPath))
                {
                    sftpClient.CreateDirectory(completedFolderPath);
                }

                string completedFilePath = Path.Combine(completedFolderPath, filename);
                if (sftpClient.Exists(completedFilePath))
                {
                    sftpClient.Delete(completedFilePath);
                }
                fileInfo.MoveTo(completedFilePath);
            }else if (xmlContent != null)
            {
                filename = $"{dataId}.xml";
                if (!sftpClient.Exists(completedFolderPath))
                {
                    sftpClient.CreateDirectory(completedFolderPath);
                }

                string completedFilePath = Path.Combine(completedFolderPath, filename);
                if (sftpClient.Exists(completedFilePath))
                {
                    sftpClient.Delete(completedFilePath);
                }
                sftpClient.WriteAllText(completedFilePath, xmlContent);
            }

        }

        public void LogXMLErrors(List<object> dataErrList, string ftpInboundDir)
        {
            if (dataErrList.Count == 0) return;

            string baseDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "log", "error_xml_log", ftpInboundDir);

            if (!Directory.Exists(baseDir))
            {
                Directory.CreateDirectory(baseDir);
            }

            int lastIteration = Directory.GetFiles(baseDir, $"{ftpInboundDir}_*.csv")
                .Select(file => Path.GetFileNameWithoutExtension(file))
                .Select(fileName => fileName.Split('_').LastOrDefault())
                .Where(part => int.TryParse(part, out _))
                .Select(int.Parse)
                .DefaultIfEmpty(0)
                .Max();

            int newIteration = lastIteration + 1;
            string newFileName = $"{ftpInboundDir}_{newIteration}.csv";
            string documentsPath = Path.Combine(baseDir, newFileName);

            using var writer = new StreamWriter(documentsPath);
            writer.WriteLine("Data No,ErrorMessage");

            foreach (var dataError in dataErrList)
            {
                if (dataError is Tuple<string, string> error)
                {
                    writer.WriteLine($"{error.Item1},{error.Item2}");
                }
            }
        }



        ///// local save
        ///
        

        public List<object> HandleFileErrorLocal(string dataType,string ftpInboundDir, long timeUsed, int count, List<object> dataErrList, string errorMessage, string? xmlContent = null, string? fileName = null, string? dataId = null)
        {
            try
            {
                
                string logFolderPath = Path.Combine(baseDir,"Log","Error", ftpInboundDir);
                if (!Directory.Exists(logFolderPath))
                {
                    Directory.CreateDirectory(logFolderPath);
                }

                if (!ActiveErrorLogFiles.ContainsKey(ftpInboundDir))
                {
                    string timestamp = DateTime.Now.ToString("yyyyMMddHHmmss");
                    string newLogFileName = $"{ftpInboundDir}_{timestamp}.csv";
                    string newLogFilePath = Path.Combine(logFolderPath, newLogFileName);

                    ActiveErrorLogFiles[ftpInboundDir] = newLogFilePath;

                    File.WriteAllText(newLogFilePath, $"{dataType}Count,{dataType}Id,TimeUsed,ErrorMessage\n");
                }

                string logFilePath = ActiveErrorLogFiles[ftpInboundDir];

                string errorFolderPath = Path.Combine(baseDir,"Backup", ftpInboundDir, "Error");

                if (!Directory.Exists(errorFolderPath))
                {
                    Directory.CreateDirectory(errorFolderPath);
                }

                string errorFilePath;
                dataId = fileName != null ? Path.GetFileNameWithoutExtension(fileName) : "Unknown";

                if (!string.IsNullOrEmpty(fileName))
                {
                    errorFilePath = Path.Combine(errorFolderPath, fileName);

                    if (File.Exists(errorFilePath))
                    {
                        File.Delete(errorFilePath);
                    }

                    File.Move(fileName, errorFilePath);
                }
                else if (xmlContent != null) 
                {
                    errorFilePath = Path.Combine(errorFolderPath, $"{dataId}.xml");

                    if (File.Exists(errorFilePath))
                    {
                        File.Delete(errorFilePath);
                    }

                    File.WriteAllText(errorFilePath, xmlContent);
                }
                string formattedTimeUsed = FormatTimeUsed(timeUsed);
                Console.WriteLine($"Error saving data {count} for {dataType} ID {dataId}, {formattedTimeUsed}");
                File.AppendAllText(logFilePath, $"{count},{dataId},{formattedTimeUsed},{errorMessage.Replace(",", " ")}\n");

                _logger.LogError($"Error processing file {dataId}: {errorMessage}");
                dataErrList.Add(new Tuple<string, string>(dataId, errorMessage));
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to move file {fileName} to error folder: {ex.Message}");
                throw;
            }
            return dataErrList;
        }


        public void MoveFileToCompletedLocal(string dataType,string ftpInboundDir, long timeUsed, int dataCount, string? xmlContent = null, string? fileName = null, string? dataId = null)
        {
            string logFolderPath = Path.Combine(baseDir,"Log","Completed", ftpInboundDir);
            string formattedTimeUsed = FormatTimeUsed(timeUsed);
            if (!Directory.Exists(logFolderPath))
            {
                Directory.CreateDirectory(logFolderPath);
            }

            if (!ActiveLogFiles.ContainsKey(ftpInboundDir))
            {
                string timestamp = DateTime.Now.ToString("yyyyMMddHHmmss");
                string newLogFileName = $"{ftpInboundDir}_{timestamp}.csv";
                string newLogFilePath = Path.Combine(logFolderPath, newLogFileName);

                ActiveLogFiles[ftpInboundDir] = newLogFilePath;

                File.WriteAllText(newLogFilePath, $"{dataType}Count,{dataType}Id,TimeUsed\n");
            }

            string logFilePath = ActiveLogFiles[ftpInboundDir];

            string completedFolderPath = Path.Combine(baseDir,"Backup", ftpInboundDir, "Completed");

            if (!Directory.Exists(completedFolderPath))
            {
                Directory.CreateDirectory(completedFolderPath);
            }

            string completedFilePath;

            if (!string.IsNullOrEmpty(fileName))
            {
                completedFilePath = Path.Combine(completedFolderPath, fileName);
                dataId = Path.GetFileNameWithoutExtension(fileName);

                File.AppendAllText(logFilePath, $"{dataCount}, for  {dataType}  ID ,{formattedTimeUsed}\n");

                Console.WriteLine($"Successfully saved data {dataCount} for {dataType} ID {dataId}, {formattedTimeUsed}");

                if (File.Exists(completedFilePath))
                {
                    File.Delete(completedFilePath);
                }

                File.Move(fileName, completedFilePath);
            }
            else if (xmlContent != null) 
            {
                completedFilePath = Path.Combine(completedFolderPath, $"{dataId}.xml");

                File.AppendAllText(logFilePath, $"{dataCount},{dataId},{formattedTimeUsed}\n");
                Console.WriteLine($"Successfully saved data {dataCount} for {dataType} ID {dataId}, {formattedTimeUsed}");

                if (File.Exists(completedFilePath))
                {
                    File.Delete(completedFilePath);
                }

                
                File.WriteAllText(completedFilePath, xmlContent);
            }
        }

        public void LogXMLErrorsLocal(List<object> dataErrList, string ftpInboundDir)
        {
            if (dataErrList.Count == 0) return;

            // Path folder log
            string errDir = Path.Combine(baseDir,"Backup","Log",ftpInboundDir);

            // Membuat folder jika belum ada
            if (!Directory.Exists(errDir))
            {
                Directory.CreateDirectory(errDir);
            }

            // Cari file log terakhir untuk menentukan iterasi selanjutnya
            int lastIteration = Directory.GetFiles(errDir, $"{ftpInboundDir}_*.csv")
                .Select(file => Path.GetFileNameWithoutExtension(file))
                .Select(fileName => fileName.Split('_').LastOrDefault())
                .Where(part => int.TryParse(part, out _))
                .Select(int.Parse)
                .DefaultIfEmpty(0)
                .Max();

            int newIteration = lastIteration + 1;
            string newFileName = $"{ftpInboundDir}_{newIteration}.csv";
            string documentsPath = Path.Combine(errDir, newFileName);

            // Tulis data error ke file CSV
            using var writer = new StreamWriter(documentsPath);
            writer.WriteLine("Data No,ErrorMessage");

            foreach (var dataError in dataErrList)
            {
                if (dataError is Tuple<string, string> error)
                {
                    writer.WriteLine($"{error.Item1},{error.Item2}");
                }
            }
        }

        

        private static string FormatTimeUsed(long milliseconds)
        {
            double seconds = milliseconds / 1000.0;

            if (seconds < 60)
                return $"{seconds:F1} s"; // 
            else if (seconds < 3600)
                return $"{seconds / 60:F1} min"; 
            else
                return $"{seconds / 3600:F1} h"; 
        }

        private static readonly Dictionary<string, string> ActiveLogFiles = new();

        private static readonly Dictionary<string, string> ActiveErrorLogFiles = new();
    }
}
