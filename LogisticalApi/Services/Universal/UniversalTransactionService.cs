using CargowiseLibrary.UniversalTransaction;
using CargowiseLibrary.UniversalTransactionBatch;
using LogisticalApi.Helpers;
using LogisticalApi.Models.CargowiseData;
using LogisticalApi.Models.Settings;
using LogisticalApi.Repositories.Interface;
using LogisticalApi.Services.Interface;
using Microsoft.Extensions.Options;
using MongoDB.Driver.Core.Servers;
using Renci.SshNet;
using System.Diagnostics;
using System.IO.Compression;
using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace LogisticalApi.Services.Universal
{
    public class UniversalTransactionService : IUniversalTransactionService
    {
        private readonly ILogger<UniversalTransactionService> _logger;
        private readonly SftpInboundSettings _sftpInboundSettings;
        private readonly IMainService _mainService;
        private readonly IMDbUniversalTransactionsRepository _universalTransaction;
        private readonly SftpHelper _sftpHelper;
        private readonly AppSettings _appSettings;

        public UniversalTransactionService(
            ILogger<UniversalTransactionService> logger,
            IOptions<AppSettings> appSettings,
            IOptions<SftpInboundSettings> sftpInboundSettings,
            IMainService mainService,
            IMDbUniversalTransactionsRepository universalTransactionRepository,
            SftpHelper sftpHelper
            )
        {
            _logger = logger;
            _appSettings = appSettings.Value;
            _sftpInboundSettings = sftpInboundSettings.Value;
            _mainService = mainService;
            _universalTransaction = universalTransactionRepository;
            _sftpHelper = sftpHelper;
        }

        public CargowiseUniversalTransaction CreateUniversalTransaction(CargowiseUniversalTransaction transaction)
        {
            var universalTransaction = _universalTransaction.CreateUniversalTransaction(transaction);
            return universalTransaction;
        }
        public CargowiseUniversalTransaction UpdateUniversalTransaction(CargowiseUniversalTransaction CargowiseUniversalTransaction)
        {
            var universalTransaction = _universalTransaction.UpdateUniversalTransaction(CargowiseUniversalTransaction);
            return universalTransaction;
        }

        public object GetUniversalTransactionXMLData()
        {
            object transactionCollection;

            string ftpHostName = _sftpInboundSettings.Host;
            int ftpPortNumber = _sftpInboundSettings.Port;
            string ftpUserName = _sftpInboundSettings.Username;
            string ftpPassword = _sftpInboundSettings.Password;
            string ftpInboundDir = _sftpInboundSettings.FinanceInboundDir;
            List<object> transactiontErrList = new List<object>();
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

                    string transactionNo = null;

                    try
                    {
                        using var fileStream = sftpClient.OpenRead(fileInfo.FullName);
                        using var reader = new StreamReader(fileStream);
                        string xmlText = reader.ReadToEnd();

                        var doc = _mainService.XmlDoc(xmlText);
                        XmlNodeList universalTransactionElements = doc.GetElementsByTagName("UniversalTransaction");

                        if (universalTransactionElements.Count > 0)
                        {
                            foreach (XmlElement element in universalTransactionElements)
                            {
                                UniversalTransactionData universalTransactionData = _mainService.LoadUniversalTransactionFromXMLString(element.OuterXml);

                                transactionNo = universalTransactionData.TransactionInfo.DataContext?.DataSourceCollection?.FirstOrDefault(s => s.Type == "AccountingInvoice")?.Key;

                                if (transactionNo != null)
                                {
                                    var existingTransaction = _universalTransaction.GetUniversalTransactionByInvoiceKey(transactionNo);

                                    if (existingTransaction != null)
                                    {
                                        existingTransaction.UniversalTransactionData = universalTransactionData;
                                        existingTransaction.LedgerType = universalTransactionData.TransactionInfo.Ledger;
                                        existingTransaction.JobKey = universalTransactionData.TransactionInfo.Job.Key;
                                        existingTransaction.SftpFileName = fileInfo.FullName;
                                        UpdateUniversalTransaction(existingTransaction);
                                    }
                                    else
                                    {
                                        var newTransaction = new CargowiseUniversalTransaction
                                        {
                                            Id = Guid.NewGuid(),
                                            UniversalTransactionData = universalTransactionData,
                                            LedgerType = universalTransactionData.TransactionInfo.Ledger,
                                            DataSourceKey = transactionNo,
                                            JobKey = universalTransactionData.TransactionInfo.Job.Key,
                                            CreatedAt = DateTime.Now,
                                            UpdatedAt = DateTime.Now,
                                            SftpFileName = fileInfo.FullName
                                        };
                                        CreateUniversalTransaction(newTransaction);
                                    }

                                    Console.WriteLine($"Successfully saved data for Invoice ID {transactionNo}");
                                    _logger.LogInformation($"Successfully saved data for Invoice ID {transactionNo}");
                                }
                            }
                        }
                        else
                        {
                            reader.Dispose();
                            transactiontErrList = _sftpHelper.HandleFileError(sftpClient, ftpInboundDir, transactiontErrList, "File is not type of Accounting Invoice", null, fileInfo, null);
                            error++;
                            continue;
                        }
                        reader.Dispose();
                        _sftpHelper.MoveFileToCompleted(sftpClient, ftpInboundDir, null, fileInfo);
                        success++;
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error saving data for Invoice ID {transactionNo ?? "Unknown"}");
                        error++;
                        transactiontErrList = _sftpHelper.HandleFileError(sftpClient, ftpInboundDir, transactiontErrList, $"Error saving data for Invoice ID {transactionNo ?? "Unknown"}: {ex.Message}", null, fileInfo, null);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error connecting to SFTP server: {ex.Message}");
                throw;
            }
            List<object> errResult = transactiontErrList
            .OfType<Tuple<string, string>>()
            .Select(err => (object)new
            {
                DataContext = err.Item1,
                ErrorMsg = err.Item2
            }).ToList();

            _sftpHelper.LogXMLErrors(transactiontErrList, ftpInboundDir);

            transactionCollection = new
            {
                Success = success,
                Error = error,
                ErrorList = errResult
            };

            return transactionCollection;
        }

        public object RequestTransactionFromCW()
        {
            object shipmentCollection;
            string ftpInboundDir = _sftpInboundSettings.ShipmentInboundDir;
            List<object> shipmentErrList = new List<object>();
            int success = 0;
            int error = 0;
            string shipmentId = null;
            string xmlContent = null;
            int shipmentCount = 1;
            Stopwatch totalStopwatch = new Stopwatch();
            totalStopwatch.Start();
            try
            {
                var uri = _appSettings.CWApi;
                var user = _appSettings.CWUsername;
                var pass = _appSettings.CWPassword;
                var xmlText = @"<UniversalTransactionBatchRequest xmlns=""http://www.cargowise.com/Schemas/Universal/2011/11"">
                                        <TransactionBatchRequest>
                                            <DataContext>
                                                <DataTargetCollection>
                                                    <DataTarget>
                                                        <Type> BatchNumber </Type>
                                                        <Key>1</Key>
                                                    </DataTarget>
                                                </DataTargetCollection>
                                                <Company>
                                                    <Code>" + _appSettings.CWCompanyCode + @"</Code >
                                                </Company>
                                                <EnterpriseID>" + _appSettings.CWEnterpriseID + @"</EnterpriseID>
                                                <ServerID>" + _appSettings.CWServer + @"</ServerID>
                                            </DataContext>
                                            <ActionType>
                                                <Code>EXP</Code>
                                            </ActionType>
                                        </TransactionBatchRequest>
                                    </UniversalTransactionBatchRequest> ";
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
                            //string filename = $"{shipment}.xml";
                            XDocument xmlDoc = XDocument.Parse(readXML);

                            XNamespace ns = "http://www.cargowise.com/Schemas/Universal/2011/11";

                            var universalTransactionBatchElement = xmlDoc.Root.Element(ns + "Data").Element(ns + "UniversalTransactionBatch");



                            if (universalTransactionBatchElement != null)
                            {

                                string universalTransactionXml = universalTransactionBatchElement.ToString();
                                var doc = _mainService.XmlDoc(readXML);

                                XmlNodeList UniversalTransactionBatchEl = doc.GetElementsByTagName("UniversalTransactionBatch");

                                if (UniversalTransactionBatchEl.Count > 0)
                                {
                                    foreach (XmlElement element in UniversalTransactionBatchEl)
                                    {
                                        UniversalTransactionBatchData batchData = _mainService.LoadUniversalTransactionBatchFromXMLString(element.OuterXml);

                                        var transactions = batchData.TransactionBatch.TransactionCollection;
                                        List<CargowiseUniversalTransaction> transactionList = new List<CargowiseUniversalTransaction>();
                                        if (transactions != null)
                                        {
                                            var context = batchData.TransactionBatch.DataContext;
                                            foreach (var transaction in transactions)
                                            {

                                                CargowiseLibrary.UniversalTransaction.Country country = new CargowiseLibrary.UniversalTransaction.Country()
                                                {
                                                    Code = context.Company.Country.Code,
                                                    Name = context.Company.Country.Name
                                                };
                                                CargowiseLibrary.UniversalTransaction.Company company = new CargowiseLibrary.UniversalTransaction.Company()
                                                {
                                                    Code = context.Company.Code,
                                                    Country = country,
                                                    Name = context.Company.Name
                                                };
                                                CargowiseLibrary.UniversalTransaction.Branch eventBranch = new CargowiseLibrary.UniversalTransaction.Branch()
                                                {
                                                    Code = context.EventBranch?.Code ?? "",
                                                    Name = context.EventBranch?.Name ?? ""
                                                };
                                                CargowiseLibrary.UniversalTransaction.Department eventDepartment = new CargowiseLibrary.UniversalTransaction.Department()
                                                {
                                                    Code = context.EventDepartment?.Code ?? "",
                                                    Name = context.EventDepartment?.Name ?? ""
                                                };

                                                var dataSources = new[]
                                                {
                                                    new CargowiseLibrary.UniversalTransaction.DataSource
                                                    {
                                                        Type = "AccountingInvoice",
                                                        Key = $"{transaction.Ledger} INV {transaction.Job?.Key ?? string.Empty}"
                                                    }
                                                };

                                                CargowiseLibrary.UniversalTransaction.DataContext dataContext = new CargowiseLibrary.UniversalTransaction.DataContext()
                                                {
                                                    DataSourceCollection = dataSources,
                                                    Company = company,
                                                    DataProvider = context.DataProvider,
                                                    EnterpriseID = context.EnterpriseID,
                                                    ServerID = context.ServerID,
                                                    EventBranch = eventBranch,
                                                    EventDepartment = eventDepartment
                                                };
                                                CargowiseLibrary.UniversalTransaction.TransactionInfo transactionInfo = new CargowiseLibrary.UniversalTransaction.TransactionInfo();
                                                transactionInfo.DataContext = dataContext;

                                                CargowiseLibrary.UniversalTransaction.CodeDescriptionPair apAccountGroup = new CargowiseLibrary.UniversalTransaction.CodeDescriptionPair()
                                                {
                                                    Code = transaction.APAccountGroup?.Code ?? "",
                                                    Description = transaction.APAccountGroup?.Description ?? ""
                                                };
                                                transactionInfo.APAccountGroup = apAccountGroup;

                                                CargowiseLibrary.UniversalTransaction.CodeDescriptionPair arAccountGroup = new CargowiseLibrary.UniversalTransaction.CodeDescriptionPair()
                                                {
                                                    Code = transaction.ARAccountGroup?.Code ?? "",
                                                    Description = transaction.ARAccountGroup?.Description ?? ""
                                                };
                                                transactionInfo.ARAccountGroup = arAccountGroup;


                                                CargowiseLibrary.UniversalTransaction.Branch branch = new CargowiseLibrary.UniversalTransaction.Branch()
                                                {
                                                    Code = transaction.Branch?.Code ?? "",
                                                    Name = transaction.Branch?.Name ?? ""
                                                };
                                                transactionInfo.Branch = branch;

                                                CargowiseLibrary.UniversalTransaction.UNLOCO port = new CargowiseLibrary.UniversalTransaction.UNLOCO()
                                                {
                                                    Code = transaction.BranchAddress?.Port?.Code ?? "",
                                                    Name = transaction.BranchAddress?.Port?.Name ?? ""
                                                };

                                                CargowiseLibrary.UniversalTransaction.CodeDescriptionPair screeningStatus = new CargowiseLibrary.UniversalTransaction.CodeDescriptionPair()
                                                {
                                                    Code = transaction.BranchAddress?.ScreeningStatus?.Code ?? "",
                                                    Description = transaction.BranchAddress?.ScreeningStatus?.Description ?? ""
                                                };

                                                CargowiseLibrary.UniversalTransaction.OrganizationAddressState state = new CargowiseLibrary.UniversalTransaction.OrganizationAddressState()
                                                {
                                                    Description = transaction.BranchAddress?.State?.Description ?? "",
                                                    Value = transaction.BranchAddress?.State?.Value ?? ""
                                                };

                                                CargowiseLibrary.UniversalTransaction.OrganizationAddress branchAddress = new CargowiseLibrary.UniversalTransaction.OrganizationAddress();
                                                int i = 0;
                                                if (transaction.BranchAddress != null)
                                                {
                                                    int registrationCount = transaction.BranchAddress?.RegistrationNumberCollection?.Length ?? 0;
                                                    CargowiseLibrary.UniversalTransaction.RegistrationNumber[] registrationNumbers = new CargowiseLibrary.UniversalTransaction.RegistrationNumber[registrationCount];

                                                    if (transaction.BranchAddress?.RegistrationNumberCollection != null)
                                                    {

                                                        foreach (var registrationNumber in transaction.BranchAddress.RegistrationNumberCollection)
                                                        {
                                                            CargowiseLibrary.UniversalTransaction.RegistrationNumberType regType = new CargowiseLibrary.UniversalTransaction.RegistrationNumberType()
                                                            {
                                                                Code = registrationNumber.Type?.Code ?? "",
                                                                Description = registrationNumber.Type?.Description ?? ""
                                                            };
                                                            CargowiseLibrary.UniversalTransaction.Country countryOfIssue = new CargowiseLibrary.UniversalTransaction.Country()
                                                            {
                                                                Code = registrationNumber.CountryOfIssue?.Code ?? "",
                                                                Name = registrationNumber.CountryOfIssue?.Name ?? ""
                                                            };
                                                            CargowiseLibrary.UniversalTransaction.RegistrationNumber registration = new CargowiseLibrary.UniversalTransaction.RegistrationNumber()
                                                            {
                                                                Type = regType,
                                                                CountryOfIssue = countryOfIssue,
                                                                Value = registrationNumber.Value
                                                            };
                                                            registrationNumbers[i] = registration;
                                                            i++;
                                                        }
                                                        i = 0;
                                                    }
                                                    branchAddress = new CargowiseLibrary.UniversalTransaction.OrganizationAddress()
                                                    {
                                                        AddressType = transaction.BranchAddress?.AddressType ?? "",
                                                        Address1 = transaction.BranchAddress?.Address1 ?? "",
                                                        Address2 = transaction.BranchAddress?.Address2 ?? "",
                                                        AddressOverride = transaction.BranchAddress!.AddressOverride,
                                                        AddressShortCode = transaction.BranchAddress?.AddressShortCode ?? "",
                                                        City = transaction.BranchAddress?.City ?? "",
                                                        CompanyName = transaction.BranchAddress?.CompanyName ?? "",
                                                        Country = country,
                                                        Email = transaction.BranchAddress?.Email ?? "",
                                                        Fax = transaction.BranchAddress?.Fax ?? "",
                                                        OrganizationCode = transaction.BranchAddress?.OrganizationCode ?? "",
                                                        Phone = transaction.BranchAddress?.Phone ?? "",
                                                        Port = port,
                                                        Postcode = transaction.BranchAddress?.Postcode ?? "",
                                                        ScreeningStatus = screeningStatus,
                                                        State = state,
                                                        RegistrationNumberCollection = registrationNumbers
                                                    };
                                                }



                                                transactionInfo.BranchAddress = branchAddress;
                                                transactionInfo.Category = transaction.Category;
                                                transactionInfo.CheckDrawer = transaction.CheckDrawer;
                                                transactionInfo.CheckNumberOrPaymentRef = transaction.CheckNumberOrPaymentRef;
                                                transactionInfo.CreateTime = transaction.CreateTime;

                                                CargowiseLibrary.UniversalTransaction.StaffUsingAttributes createUser = new CargowiseLibrary.UniversalTransaction.StaffUsingAttributes()
                                                {
                                                    Name = transaction.CreateUser?.Name ?? "",
                                                    Value = transaction.CreateUser?.Value ?? ""
                                                };
                                                transactionInfo.CreateUser = createUser;

                                                CargowiseLibrary.UniversalTransaction.Department department = new CargowiseLibrary.UniversalTransaction.Department()
                                                {
                                                    Code = transaction.Department?.Code ?? "",
                                                    Name = transaction.Department?.Name ?? "",
                                                };
                                                transactionInfo.Department = department;

                                                transactionInfo.Description = transaction.Description;
                                                transactionInfo.DrawerBank = transaction.DrawerBank;
                                                transactionInfo.DrawerBranch = transaction.DrawerBranch;
                                                transactionInfo.DueDate = transaction.DueDate;
                                                transactionInfo.ExchangeRate = transaction.ExchangeRate;
                                                transactionInfo.FullyPaidDate = transaction.FullyPaidDate;
                                                string invoiceTermString = transaction.InvoiceTerm.ToString();
                                                if (Enum.TryParse(invoiceTermString, out CargowiseLibrary.UniversalTransaction.TransactionInfoInvoiceTerm invoiceTermParsed))
                                                {
                                                    transactionInfo.InvoiceTerm = invoiceTermParsed;
                                                }

                                                transactionInfo.InvoiceTermDays = transaction.InvoiceTermDays;
                                                transactionInfo.IsCancelled = transaction.IsCancelled;
                                                transactionInfo.IsCreatedByMatchingProcess = transaction.IsCreatedByMatchingProcess;
                                                transactionInfo.IsPrinted = transaction.IsPrinted;

                                                CargowiseLibrary.UniversalTransaction.EntityReference job = new CargowiseLibrary.UniversalTransaction.EntityReference()
                                                {
                                                    Key = transaction.Job?.Key ?? "",
                                                    Type = transaction.Job?.Type ?? ""
                                                };
                                                transactionInfo.Job = job;
                                                transactionInfo.Ledger = transaction.Ledger;
                                                transactionInfo.LocalExVATAmount = transaction.LocalExVATAmount;
                                                transactionInfo.LocalTotal = transaction.LocalTotal;

                                                CargowiseLibrary.UniversalTransaction.Currency osCurrency = new CargowiseLibrary.UniversalTransaction.Currency()
                                                {
                                                    Code = transaction.OSCurrency?.Code ?? "",
                                                    Description = transaction.OSCurrency?.Description ?? ""
                                                };
                                                transactionInfo.OSCurrency = osCurrency;
                                                transactionInfo.OSExGSTVATAmount = transaction.OSExGSTVATAmount;
                                                transactionInfo.OSTotal = transaction.OSTotal;
                                                transactionInfo.PostDate = transaction.PostDate;
                                                transactionInfo.TransactionDate = transaction.TransactionDate;


                                                string transactionType = transaction.TransactionType.ToString();
                                                if (Enum.TryParse(transactionType, out CargowiseLibrary.UniversalTransaction.TransactionInfoTransactionType transactionTypeParsed))
                                                {
                                                    transactionInfo.TransactionType = transactionTypeParsed;
                                                }
                                                int postJournalLength = transaction.PostingJournalCollection?.Length ?? 0;
                                                CargowiseLibrary.UniversalTransaction.PostingJournal[] postingJournals = new CargowiseLibrary.UniversalTransaction.PostingJournal[postJournalLength];
                                                if (transaction.PostingJournalCollection != null)
                                                {
                                                    foreach (var postingJournal in transaction.PostingJournalCollection)
                                                    {
                                                        CargowiseLibrary.UniversalTransaction.Branch journalBranch = new CargowiseLibrary.UniversalTransaction.Branch()
                                                        {
                                                            Code = postingJournal.Branch?.Code ?? "",
                                                            Name = postingJournal.Branch?.Name ?? ""
                                                        };

                                                        CargowiseLibrary.UniversalTransaction.CodeDescriptionPair chargeType = new CargowiseLibrary.UniversalTransaction.CodeDescriptionPair()
                                                        {
                                                            Code = postingJournal.ChargeCode?.ChargeType?.Code ?? "",
                                                            Description = postingJournal.ChargeCode?.ChargeType?.Description ?? ""
                                                        };

                                                        CargowiseLibrary.UniversalTransaction.CodeDescriptionPair classType = new CargowiseLibrary.UniversalTransaction.CodeDescriptionPair()
                                                        {
                                                            Code = postingJournal.ChargeCode?.Class?.Code ?? "",
                                                            Description = postingJournal.ChargeCode?.Class?.Description ?? ""
                                                        };
                                                        CargowiseLibrary.UniversalTransaction.ChargeCode chargeCode = new CargowiseLibrary.UniversalTransaction.ChargeCode()
                                                        {
                                                            Code = postingJournal.ChargeCode?.Code ?? "",
                                                            ChargeType = chargeType,
                                                            Class = classType,
                                                            Description = postingJournal.ChargeCode?.Description ?? "",

                                                        };
                                                        CargowiseLibrary.UniversalTransaction.Department departmentPostingJournal = new CargowiseLibrary.UniversalTransaction.Department()
                                                        {
                                                            Code = postingJournal.Department?.Code ?? "",
                                                            Name = postingJournal.Department?.Name ?? ""
                                                        };
                                                        CargowiseLibrary.UniversalTransaction.GLAccount gLAccount = new CargowiseLibrary.UniversalTransaction.GLAccount()
                                                        {
                                                            AccountCode = postingJournal.GLAccount?.AccountCode ?? "",
                                                            Description = postingJournal.GLAccount?.Description ?? ""
                                                        };
                                                        CargowiseLibrary.UniversalTransaction.EntityReference postingJournalJob = new CargowiseLibrary.UniversalTransaction.EntityReference()
                                                        {
                                                            Key = postingJournal.Job?.Key ?? "",
                                                            Type = postingJournal.Job?.Type ?? ""
                                                        };
                                                        CargowiseLibrary.UniversalTransaction.Currency localCurrency = new CargowiseLibrary.UniversalTransaction.Currency()
                                                        {
                                                            Code = postingJournal.LocalCurrency?.Code ?? "",
                                                            Description = postingJournal.LocalCurrency?.Description ?? ""
                                                        };
                                                        CargowiseLibrary.UniversalTransaction.Currency osCurrencyJournal = new CargowiseLibrary.UniversalTransaction.Currency()
                                                        {
                                                            Code = postingJournal.OSCurrency?.Code ?? "",
                                                            Description = postingJournal.OSCurrency?.Description ?? ""
                                                        };

                                                        string revenueRecognitionType = postingJournal.RevenueRecognitionType.ToString();
                                                        CargowiseLibrary.UniversalTransaction.PostingJournalRevenueRecognitionType revType = new CargowiseLibrary.UniversalTransaction.PostingJournalRevenueRecognitionType();
                                                        if (Enum.TryParse(revenueRecognitionType, out CargowiseLibrary.UniversalTransaction.PostingJournalRevenueRecognitionType revTypeParsed))
                                                        {
                                                            revType = revTypeParsed;
                                                        }

                                                        string transactionTypeJournal = postingJournal.TransactionType.ToString();
                                                        CargowiseLibrary.UniversalTransaction.PostingJournalTransactionType trnType = new CargowiseLibrary.UniversalTransaction.PostingJournalTransactionType();
                                                        if (Enum.TryParse(transactionTypeJournal, out CargowiseLibrary.UniversalTransaction.PostingJournalTransactionType trnTypeParsed))
                                                        {
                                                            trnType = trnTypeParsed;
                                                        }

                                                        CargowiseLibrary.UniversalTransaction.PostingJournalDetail[] postDetails = new CargowiseLibrary.UniversalTransaction.PostingJournalDetail[postingJournal.PostingJournalDetailCollection.Length];
                                                        int j = 0;
                                                        foreach (var postDetail in postingJournal.PostingJournalDetailCollection)
                                                        {
                                                            CargowiseLibrary.UniversalTransaction.GLAccount creditGL = new CargowiseLibrary.UniversalTransaction.GLAccount()
                                                            {
                                                                AccountCode = postDetail.CreditGLAccount?.AccountCode ?? "",
                                                                Description = postDetail.CreditGLAccount?.Description ?? ""
                                                            };
                                                            CargowiseLibrary.UniversalTransaction.GLAccount debitGL = new CargowiseLibrary.UniversalTransaction.GLAccount()
                                                            {
                                                                AccountCode = postDetail.DebitGLAccount?.AccountCode ?? "",
                                                                Description = postDetail.DebitGLAccount?.Description ?? ""
                                                            };
                                                            CargowiseLibrary.UniversalTransaction.Currency postCurrency = new CargowiseLibrary.UniversalTransaction.Currency()
                                                            {
                                                                Code = postDetail.PostingCurrency?.Code ?? "",
                                                                Description = postDetail.PostingCurrency?.Description ?? ""
                                                            };
                                                            CargowiseLibrary.UniversalTransaction.PostingJournalDetail postingJournalDetail = new CargowiseLibrary.UniversalTransaction.PostingJournalDetail()
                                                            {
                                                                CreditGLAccount = creditGL,
                                                                DebitGLAccount = debitGL,
                                                                PostingAmount = postDetail.PostingAmount,
                                                                PostingCurrency = postCurrency,
                                                                PostingDate = postDetail.PostingDate,
                                                                PostingPeriod = postDetail.PostingPeriod,
                                                            };

                                                            postDetails[j] = postingJournalDetail;
                                                            j++;
                                                        }
                                                        j = 0;
                                                        CargowiseLibrary.UniversalTransaction.PostingJournal post = new CargowiseLibrary.UniversalTransaction.PostingJournal()
                                                        {
                                                            BatchSequence = postingJournal.BatchSequence,
                                                            Branch = journalBranch,
                                                            ChargeCode = chargeCode,
                                                            Department = departmentPostingJournal,
                                                            Description = postingJournal.Description,
                                                            GLAccount = gLAccount,
                                                            GLPostDate = postingJournal.GLPostDate,
                                                            Job = postingJournalJob,
                                                            JobRecognitionDate = postingJournal.JobRecognitionDate,
                                                            LocalAmount = postingJournal.LocalAmount,
                                                            LocalCurrency = localCurrency,
                                                            LocalTotalAmount = postingJournal.LocalTotalAmount,
                                                            OSAmount = postingJournal.OSAmount,
                                                            OSCurrency = osCurrencyJournal,
                                                            OSTotalAmount = postingJournal.OSTotalAmount,
                                                            RevenueRecognitionType = revType,
                                                            Sequence = postingJournal.Sequence,
                                                            TransactionType = trnType,
                                                            PostingJournalDetailCollection = postDetails
                                                        };

                                                        postingJournals[i] = post;
                                                        i++;
                                                    }
                                                    i = 0;

                                                    transactionInfo.PostingJournalCollection = postingJournals;
                                                }




                                                CargowiseUniversalTransaction cwTransaction = new CargowiseUniversalTransaction();
                                                cwTransaction.UniversalTransactionData = new UniversalTransactionData();
                                                cwTransaction.UniversalTransactionData.version = batchData.version;
                                                cwTransaction.UniversalTransactionData.TransactionInfo = transactionInfo;
                                                cwTransaction.DataSourceKey = dataSources[0].Key;
                                                cwTransaction.LedgerType = transaction.Ledger;
                                                cwTransaction.JobKey = transaction.Job?.Key ?? "";
                                                cwTransaction.SftpFileName = $"{dataSources[0].Key}";
                                                transactionList.Add(cwTransaction);
                                            }
                                            DateTime startDate = new DateTime(2024, 12, 1);
                                            DateTime endDate = new DateTime(2025, 1, 31);

                                            transactionList = transactionList.Where(t =>
                                                t.UniversalTransactionData.TransactionInfo.PostingJournalCollection != null &&
                                                t.UniversalTransactionData.TransactionInfo.PostingJournalCollection.Any(j =>
                                                    DateTime.TryParse(j.JobRecognitionDate, out DateTime jobDate) &&
                                                    jobDate >= startDate && jobDate <= endDate
                                                )
                                            ).ToList();

                                            _universalTransaction.CreateManyUniversalTransactionAsync(transactionList);
                                            success = transactionList.Count();
                                        }

                                    }
                                }

                            }

                        }
                    }
                    catch (Exception ex)
                    {
                        throw new ApplicationException("An error occurred while saving transactions.", ex);
                    }
                }

            }
            catch (Exception ex)
            {
                _logger.LogError($"Error connecting to SFTP server: {ex.Message}");
                throw;
            }


            totalStopwatch.Stop();
            double seconds = totalStopwatch.ElapsedMilliseconds / 1000.0;
            string timeUsed = null;
            if (seconds < 60)
                timeUsed = $"{seconds:F1} s"; // 
            else if (seconds < 3600)
                timeUsed = $"{seconds / 60:F1} min";
            else
                timeUsed = $"{seconds / 3600:F1} h";

            shipmentCollection = new
            {
                Success = success,
                TotalTimeUsed = timeUsed,
                Error = error
            };
            return shipmentCollection;
        }

        public CargowiseUniversalTransaction GetUniversalTransaction(Guid id)
        {
            throw new NotImplementedException();
        }

        public object InsertTransactionFromCW(List<IFormFile> xmlFiles)
        {
            Console.WriteLine("Starting insert transaction");

            var resultSummary = new List<object>();

            List<object> transactionErrList = new List<object>();
            object transactionCollection = new object();
            List<string> errors = new List<string>();

            Stopwatch totalStopwatch = new Stopwatch();
            totalStopwatch.Start();

            foreach (var file in xmlFiles)
            {
                int fileSuccess = 0;
                int fileError = 0;
                var transactionTypeCount = new Dictionary<string, int>();
                var fileErrors = new List<string>();
                var includedTransactions = new List<string>();
                var excludedTransactions = new List<string>();

                try
                {
                    using var reader = new StreamReader(file.OpenReadStream());
                    string xmlContent = reader.ReadToEnd();

                    XDocument xmlDoc = XDocument.Parse(xmlContent);

                    XNamespace ns = "http://www.cargowise.com/Schemas/Universal/2011/11";

                    var universalTransactionBatchElement = xmlDoc.Root.Element(ns + "Data").Element(ns + "UniversalTransactionBatch");

                    if (universalTransactionBatchElement != null)
                    {
                        string universalTransactionXml = universalTransactionBatchElement.ToString();
                        var doc = _mainService.XmlDoc(xmlContent);

                        XmlNodeList UniversalTransactionBatchEl = doc.GetElementsByTagName("UniversalTransactionBatch");

                        if (UniversalTransactionBatchEl.Count > 0)
                        {
                            foreach (XmlElement element in UniversalTransactionBatchEl)
                            {
                                UniversalTransactionBatchData batchData = _mainService.LoadUniversalTransactionBatchFromXMLString(element.OuterXml);

                                var transactions = batchData.TransactionBatch.TransactionCollection;
                                List<CargowiseUniversalTransaction> transactionList = new List<CargowiseUniversalTransaction>();
                                if (transactions != null)
                                {
                                    var context = batchData.TransactionBatch.DataContext;
                                    foreach (var transaction in transactions)
                                    {
                                        transactionTypeCount[transaction.TransactionType.ToString()] = transactionTypeCount.ContainsKey(transaction.TransactionType.ToString()) ? transactionTypeCount[transaction.TransactionType.ToString()] + 1 : 1;

                                        if (
                                            transaction.TransactionType == CargowiseLibrary.UniversalTransactionBatch.TransactionInfoTransactionType.WIP ||
                                            transaction.TransactionType == CargowiseLibrary.UniversalTransactionBatch.TransactionInfoTransactionType.ACR
                                        )
                                        {
                                            continue;
                                        }

                                        CargowiseLibrary.UniversalTransaction.Country country = new CargowiseLibrary.UniversalTransaction.Country() { Code = context.Company.Country.Code, Name = context.Company.Country.Name };
                                        CargowiseLibrary.UniversalTransaction.Company company = new CargowiseLibrary.UniversalTransaction.Company()
                                        {
                                            Code = context.Company.Code,
                                            Country = country,
                                            Name = context.Company.Name,
                                        };
                                        CargowiseLibrary.UniversalTransaction.Branch eventBranch = new CargowiseLibrary.UniversalTransaction.Branch() { Code = context.EventBranch?.Code ?? "", Name = context.EventBranch?.Name ?? "" };
                                        CargowiseLibrary.UniversalTransaction.Department eventDepartment = new CargowiseLibrary.UniversalTransaction.Department() { Code = context.EventDepartment?.Code ?? "", Name = context.EventDepartment?.Name ?? "" };

                                        var dataSources = new[]
                                        {
                                            new CargowiseLibrary.UniversalTransaction.DataSource { Type = "AccountingInvoice", Key = $"{transaction.Ledger} {transaction.TransactionType} { transaction.Number ?? transaction.JobInvoiceNumber ?? transaction.Job?.Key ?? string.Empty}" },
                                        };

                                        CargowiseLibrary.UniversalTransaction.DataContext dataContext = new CargowiseLibrary.UniversalTransaction.DataContext()
                                        {
                                            DataSourceCollection = dataSources,
                                            Company = company,
                                            DataProvider = context.DataProvider,
                                            EnterpriseID = context.EnterpriseID,
                                            ServerID = context.ServerID,
                                            EventBranch = eventBranch,
                                            EventDepartment = eventDepartment,
                                        };
                                        CargowiseLibrary.UniversalTransaction.TransactionInfo transactionInfo = new CargowiseLibrary.UniversalTransaction.TransactionInfo();
                                        transactionInfo.DataContext = dataContext;

                                        CargowiseLibrary.UniversalTransaction.CodeDescriptionPair apAccountGroup = new CargowiseLibrary.UniversalTransaction.CodeDescriptionPair()
                                        {
                                            Code = transaction.APAccountGroup?.Code ?? "",
                                            Description = transaction.APAccountGroup?.Description ?? "",
                                        };
                                        transactionInfo.APAccountGroup = apAccountGroup;

                                        CargowiseLibrary.UniversalTransaction.CodeDescriptionPair arAccountGroup = new CargowiseLibrary.UniversalTransaction.CodeDescriptionPair()
                                        {
                                            Code = transaction.ARAccountGroup?.Code ?? "",
                                            Description = transaction.ARAccountGroup?.Description ?? "",
                                        };
                                        transactionInfo.ARAccountGroup = arAccountGroup;

                                        CargowiseLibrary.UniversalTransaction.Branch branch = new CargowiseLibrary.UniversalTransaction.Branch() { Code = transaction.Branch?.Code ?? "", Name = transaction.Branch?.Name ?? "" };
                                        transactionInfo.Branch = branch;

                                        CargowiseLibrary.UniversalTransaction.UNLOCO port = new CargowiseLibrary.UniversalTransaction.UNLOCO() { Code = transaction.BranchAddress?.Port?.Code ?? "", Name = transaction.BranchAddress?.Port?.Name ?? "" };

                                        CargowiseLibrary.UniversalTransaction.CodeDescriptionPair screeningStatus = new CargowiseLibrary.UniversalTransaction.CodeDescriptionPair()
                                        {
                                            Code = transaction.BranchAddress?.ScreeningStatus?.Code ?? "",
                                            Description = transaction.BranchAddress?.ScreeningStatus?.Description ?? "",
                                        };

                                        CargowiseLibrary.UniversalTransaction.OrganizationAddressState state = new CargowiseLibrary.UniversalTransaction.OrganizationAddressState()
                                        {
                                            Description = transaction.BranchAddress?.State?.Description ?? "",
                                            Value = transaction.BranchAddress?.State?.Value ?? "",
                                        };

                                        CargowiseLibrary.UniversalTransaction.OrganizationAddress branchAddress = new CargowiseLibrary.UniversalTransaction.OrganizationAddress();
                                        int i = 0;
                                        if (transaction.BranchAddress != null)
                                        {
                                            int registrationCount = transaction.BranchAddress?.RegistrationNumberCollection?.Length ?? 0;
                                            CargowiseLibrary.UniversalTransaction.RegistrationNumber[] registrationNumbers = new CargowiseLibrary.UniversalTransaction.RegistrationNumber[registrationCount];

                                            if (transaction.BranchAddress?.RegistrationNumberCollection != null)
                                            {
                                                foreach (var registrationNumber in transaction.BranchAddress.RegistrationNumberCollection)
                                                {
                                                    CargowiseLibrary.UniversalTransaction.RegistrationNumberType regType = new CargowiseLibrary.UniversalTransaction.RegistrationNumberType()
                                                    {
                                                        Code = registrationNumber.Type?.Code ?? "",
                                                        Description = registrationNumber.Type?.Description ?? "",
                                                    };
                                                    CargowiseLibrary.UniversalTransaction.Country countryOfIssue = new CargowiseLibrary.UniversalTransaction.Country()
                                                    {
                                                        Code = registrationNumber.CountryOfIssue?.Code ?? "",
                                                        Name = registrationNumber.CountryOfIssue?.Name ?? "",
                                                    };
                                                    CargowiseLibrary.UniversalTransaction.RegistrationNumber registration = new CargowiseLibrary.UniversalTransaction.RegistrationNumber()
                                                    {
                                                        Type = regType,
                                                        CountryOfIssue = countryOfIssue,
                                                        Value = registrationNumber.Value,
                                                    };
                                                    registrationNumbers[i] = registration;
                                                    i++;
                                                }
                                                i = 0;
                                            }
                                            branchAddress = new CargowiseLibrary.UniversalTransaction.OrganizationAddress()
                                            {
                                                AddressType = transaction.BranchAddress?.AddressType ?? "",
                                                Address1 = transaction.BranchAddress?.Address1 ?? "",
                                                Address2 = transaction.BranchAddress?.Address2 ?? "",
                                                AddressOverride = transaction.BranchAddress!.AddressOverride,
                                                AddressShortCode = transaction.BranchAddress?.AddressShortCode ?? "",
                                                City = transaction.BranchAddress?.City ?? "",
                                                CompanyName = transaction.BranchAddress?.CompanyName ?? "",
                                                Country = country,
                                                Email = transaction.BranchAddress?.Email ?? "",
                                                Fax = transaction.BranchAddress?.Fax ?? "",
                                                OrganizationCode = transaction.BranchAddress?.OrganizationCode ?? "",
                                                Phone = transaction.BranchAddress?.Phone ?? "",
                                                Port = port,
                                                Postcode = transaction.BranchAddress?.Postcode ?? "",
                                                ScreeningStatus = screeningStatus,
                                                State = state,
                                                RegistrationNumberCollection = registrationNumbers,
                                            };
                                        }

                                        transactionInfo.BranchAddress = branchAddress;
                                        transactionInfo.Category = transaction.Category;
                                        transactionInfo.CheckDrawer = transaction.CheckDrawer;
                                        transactionInfo.CheckNumberOrPaymentRef = transaction.CheckNumberOrPaymentRef;
                                        transactionInfo.CreateTime = transaction.CreateTime;

                                        CargowiseLibrary.UniversalTransaction.StaffUsingAttributes createUser = new CargowiseLibrary.UniversalTransaction.StaffUsingAttributes()
                                        {
                                            Name = transaction.CreateUser?.Name ?? "",
                                            Value = transaction.CreateUser?.Value ?? "",
                                        };
                                        transactionInfo.CreateUser = createUser;

                                        CargowiseLibrary.UniversalTransaction.Department department = new CargowiseLibrary.UniversalTransaction.Department() { Code = transaction.Department?.Code ?? "", Name = transaction.Department?.Name ?? "" };
                                        transactionInfo.Department = department;

                                        transactionInfo.Description = transaction.Description;
                                        transactionInfo.DrawerBank = transaction.DrawerBank;
                                        transactionInfo.DrawerBranch = transaction.DrawerBranch;
                                        transactionInfo.DueDate = transaction.DueDate;
                                        transactionInfo.ExchangeRate = transaction.ExchangeRate;
                                        transactionInfo.FullyPaidDate = transaction.FullyPaidDate;
                                        string invoiceTermString = transaction.InvoiceTerm.ToString();
                                        if (Enum.TryParse(invoiceTermString, out CargowiseLibrary.UniversalTransaction.TransactionInfoInvoiceTerm invoiceTermParsed))
                                        {
                                            transactionInfo.InvoiceTerm = invoiceTermParsed;
                                        }

                                        transactionInfo.InvoiceTermDays = transaction.InvoiceTermDays;
                                        transactionInfo.IsCancelled = transaction.IsCancelled;
                                        transactionInfo.IsCreatedByMatchingProcess = transaction.IsCreatedByMatchingProcess;
                                        transactionInfo.IsPrinted = transaction.IsPrinted;

                                        CargowiseLibrary.UniversalTransaction.EntityReference job = new CargowiseLibrary.UniversalTransaction.EntityReference() { Key = transaction.Job?.Key ?? "", Type = transaction.Job?.Type ?? "" };
                                        transactionInfo.Job = job;
                                        transactionInfo.JobInvoiceNumber = transaction.JobInvoiceNumber ?? "";
                                        transactionInfo.Ledger = transaction.Ledger;
                                        transactionInfo.LocalExVATAmount = transaction.LocalExVATAmount;
                                        transactionInfo.LocalTotal = transaction.LocalTotal;

                                        transactionInfo.Number = transaction.Number;

                                        CargowiseLibrary.UniversalTransaction.Currency osCurrency = new CargowiseLibrary.UniversalTransaction.Currency()
                                        {
                                            Code = transaction.OSCurrency?.Code ?? "",
                                            Description = transaction.OSCurrency?.Description ?? "",
                                        };
                                        transactionInfo.OSCurrency = osCurrency;
                                        transactionInfo.OSExGSTVATAmount = transaction.OSExGSTVATAmount;
                                        transactionInfo.OSTotal = transaction.OSTotal;
                                        transactionInfo.PostDate = transaction.PostDate;
                                        transactionInfo.TransactionDate = transaction.TransactionDate;

                                        string transactionType = transaction.TransactionType.ToString();
                                        if (Enum.TryParse(transactionType, out CargowiseLibrary.UniversalTransaction.TransactionInfoTransactionType transactionTypeParsed))
                                        {
                                            transactionInfo.TransactionType = transactionTypeParsed;
                                        }
                                        int postJournalLength = transaction.PostingJournalCollection?.Length ?? 0;
                                        CargowiseLibrary.UniversalTransaction.PostingJournal[] postingJournals = new CargowiseLibrary.UniversalTransaction.PostingJournal[postJournalLength];
                                        if (transaction.PostingJournalCollection != null)
                                        {
                                            foreach (var postingJournal in transaction.PostingJournalCollection)
                                            {
                                                CargowiseLibrary.UniversalTransaction.Branch journalBranch = new CargowiseLibrary.UniversalTransaction.Branch() { Code = postingJournal.Branch?.Code ?? "", Name = postingJournal.Branch?.Name ?? "" };

                                                CargowiseLibrary.UniversalTransaction.CodeDescriptionPair chargeType = new CargowiseLibrary.UniversalTransaction.CodeDescriptionPair()
                                                {
                                                    Code = postingJournal.ChargeCode?.ChargeType?.Code ?? "",
                                                    Description = postingJournal.ChargeCode?.ChargeType?.Description ?? "",
                                                };

                                                CargowiseLibrary.UniversalTransaction.CodeDescriptionPair classType = new CargowiseLibrary.UniversalTransaction.CodeDescriptionPair()
                                                {
                                                    Code = postingJournal.ChargeCode?.Class?.Code ?? "",
                                                    Description = postingJournal.ChargeCode?.Class?.Description ?? "",
                                                };
                                                CargowiseLibrary.UniversalTransaction.ChargeCode chargeCode = new CargowiseLibrary.UniversalTransaction.ChargeCode()
                                                {
                                                    Code = postingJournal.ChargeCode?.Code ?? "",
                                                    ChargeType = chargeType,
                                                    Class = classType,
                                                    Description = postingJournal.ChargeCode?.Description ?? "",
                                                };
                                                CargowiseLibrary.UniversalTransaction.Department departmentPostingJournal = new CargowiseLibrary.UniversalTransaction.Department()
                                                {
                                                    Code = postingJournal.Department?.Code ?? "",
                                                    Name = postingJournal.Department?.Name ?? "",
                                                };
                                                CargowiseLibrary.UniversalTransaction.GLAccount gLAccount = new CargowiseLibrary.UniversalTransaction.GLAccount()
                                                {
                                                    AccountCode = postingJournal.GLAccount?.AccountCode ?? "",
                                                    Description = postingJournal.GLAccount?.Description ?? "",
                                                };
                                                CargowiseLibrary.UniversalTransaction.EntityReference postingJournalJob = new CargowiseLibrary.UniversalTransaction.EntityReference()
                                                {
                                                    Key = postingJournal.Job?.Key ?? "",
                                                    Type = postingJournal.Job?.Type ?? "",
                                                };
                                                CargowiseLibrary.UniversalTransaction.Currency localCurrency = new CargowiseLibrary.UniversalTransaction.Currency()
                                                {
                                                    Code = postingJournal.LocalCurrency?.Code ?? "",
                                                    Description = postingJournal.LocalCurrency?.Description ?? "",
                                                };
                                                CargowiseLibrary.UniversalTransaction.Currency osCurrencyJournal = new CargowiseLibrary.UniversalTransaction.Currency()
                                                {
                                                    Code = postingJournal.OSCurrency?.Code ?? "",
                                                    Description = postingJournal.OSCurrency?.Description ?? "",
                                                };

                                                string revenueRecognitionType = postingJournal.RevenueRecognitionType.ToString();
                                                CargowiseLibrary.UniversalTransaction.PostingJournalRevenueRecognitionType revType = new CargowiseLibrary.UniversalTransaction.PostingJournalRevenueRecognitionType();
                                                if (Enum.TryParse(revenueRecognitionType, out CargowiseLibrary.UniversalTransaction.PostingJournalRevenueRecognitionType revTypeParsed))
                                                {
                                                    revType = revTypeParsed;
                                                }

                                                string transactionTypeJournal = postingJournal.TransactionType.ToString();
                                                CargowiseLibrary.UniversalTransaction.PostingJournalTransactionType trnType = new CargowiseLibrary.UniversalTransaction.PostingJournalTransactionType();
                                                if (Enum.TryParse(transactionTypeJournal, out CargowiseLibrary.UniversalTransaction.PostingJournalTransactionType trnTypeParsed))
                                                {
                                                    trnType = trnTypeParsed;
                                                }

                                                CargowiseLibrary.UniversalTransaction.PostingJournalDetail[] postDetails = new CargowiseLibrary.UniversalTransaction.PostingJournalDetail[postingJournal.PostingJournalDetailCollection.Length];
                                                int j = 0;
                                                foreach (var postDetail in postingJournal.PostingJournalDetailCollection)
                                                {
                                                    CargowiseLibrary.UniversalTransaction.GLAccount creditGL = new CargowiseLibrary.UniversalTransaction.GLAccount()
                                                    {
                                                        AccountCode = postDetail.CreditGLAccount?.AccountCode ?? "",
                                                        Description = postDetail.CreditGLAccount?.Description ?? "",
                                                    };
                                                    CargowiseLibrary.UniversalTransaction.GLAccount debitGL = new CargowiseLibrary.UniversalTransaction.GLAccount()
                                                    {
                                                        AccountCode = postDetail.DebitGLAccount?.AccountCode ?? "",
                                                        Description = postDetail.DebitGLAccount?.Description ?? "",
                                                    };
                                                    CargowiseLibrary.UniversalTransaction.Currency postCurrency = new CargowiseLibrary.UniversalTransaction.Currency()
                                                    {
                                                        Code = postDetail.PostingCurrency?.Code ?? "",
                                                        Description = postDetail.PostingCurrency?.Description ?? "",
                                                    };
                                                    CargowiseLibrary.UniversalTransaction.PostingJournalDetail postingJournalDetail = new CargowiseLibrary.UniversalTransaction.PostingJournalDetail()
                                                    {
                                                        CreditGLAccount = creditGL,
                                                        DebitGLAccount = debitGL,
                                                        PostingAmount = postDetail.PostingAmount,
                                                        PostingCurrency = postCurrency,
                                                        PostingDate = postDetail.PostingDate,
                                                        PostingPeriod = postDetail.PostingPeriod,
                                                    };

                                                    postDetails[j] = postingJournalDetail;
                                                    j++;
                                                }
                                                j = 0;
                                                CargowiseLibrary.UniversalTransaction.PostingJournal post = new CargowiseLibrary.UniversalTransaction.PostingJournal()
                                                {
                                                    BatchSequence = postingJournal.BatchSequence,
                                                    Branch = journalBranch,
                                                    ChargeCode = chargeCode,
                                                    Department = departmentPostingJournal,
                                                    Description = postingJournal.Description,
                                                    GLAccount = gLAccount,
                                                    GLPostDate = postingJournal.GLPostDate,
                                                    Job = postingJournalJob,
                                                    JobRecognitionDate = postingJournal.JobRecognitionDate,
                                                    LocalAmount = postingJournal.LocalAmount,
                                                    LocalCurrency = localCurrency,
                                                    LocalTotalAmount = postingJournal.LocalTotalAmount,
                                                    OSAmount = postingJournal.OSAmount,
                                                    OSCurrency = osCurrencyJournal,
                                                    OSTotalAmount = postingJournal.OSTotalAmount,
                                                    RevenueRecognitionType = revType,
                                                    Sequence = postingJournal.Sequence,
                                                    TransactionType = trnType,
                                                    PostingJournalDetailCollection = postDetails,
                                                };

                                                postingJournals[i] = post;
                                                i++;
                                            }
                                            i = 0;

                                            transactionInfo.PostingJournalCollection = postingJournals;
                                        }

                                        CargowiseUniversalTransaction cwTransaction = new CargowiseUniversalTransaction();
                                        cwTransaction.UniversalTransactionData = new UniversalTransactionData();
                                        cwTransaction.UniversalTransactionData.version = batchData.version;
                                        cwTransaction.UniversalTransactionData.TransactionInfo = transactionInfo;
                                        cwTransaction.DataSourceKey = dataSources[0].Key;
                                        cwTransaction.LedgerType = transaction.Ledger;
                                        cwTransaction.JobKey = transaction.Job?.Key ?? "";
                                        cwTransaction.SftpFileName = $"{dataSources[0].Key}";
                                        cwTransaction.CreatedAt = DateTime.UtcNow;
                                        cwTransaction.UpdatedAt = DateTime.UtcNow;

                                        transactionList.Add(cwTransaction);
                                    }
                                    DateTime startDate = new DateTime(2024, 1, 1);
                                    DateTime endDate = new DateTime(2025, 5, 2);

                                    // Keep a copy of the original list
                                    var originalList = transactionList.ToList();

                                    // Select the first valid JobRecognitionDate from the PostingJournalCollection
                                    var firstTransaction = transactionList.FirstOrDefault();
                                    var jobRecognitionDate = firstTransaction?.UniversalTransactionData.TransactionInfo.PostingJournalCollection
                                        .Select(j => j.JobRecognitionDate)
                                        .FirstOrDefault(date => DateTime.TryParse(date, out DateTime jobDate) && jobDate >= startDate && jobDate <= endDate);

                                    // Filter the transactions
                                    transactionList = transactionList
                                        .Where(t =>
                                            t.UniversalTransactionData.TransactionInfo.PostingJournalCollection != null
                                            && t.UniversalTransactionData.TransactionInfo.PostingJournalCollection.Any(j => DateTime.TryParse(j.JobRecognitionDate, out DateTime jobDate) && jobDate >= startDate && jobDate <= endDate)
                                        )
                                        .ToList();

                                    // Get DataSourceKeys
                                    includedTransactions = transactionList.Select(t => $"{t.DataSourceKey}").ToList();
                                    excludedTransactions = originalList.Select(t => $"{t.DataSourceKey}")
                                                                   .Except(includedTransactions)
                                                                   .ToList();

                                    _universalTransaction.CreateManyUniversalTransactionAsync(transactionList);

                                    fileSuccess += transactionList.Count;
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    fileError++;
                    fileErrors.Add($"{ex.Message}");
                    throw new ApplicationException("An error occurred while saving transactions.", ex);
                }

                resultSummary.Add(new
                {
                    FileName = file.FileName,
                    SuccessCount = fileSuccess,
                    ErrorCount = fileError,
                    TransactionTypeCounts = transactionTypeCount,

                    IncludedTransactions = includedTransactions,
                    ExcludedTransactions = excludedTransactions,
                    Errors = fileErrors
                });
            }

            totalStopwatch.Stop();
            double seconds = totalStopwatch.ElapsedMilliseconds / 1000.0;
            string timeUsed = null;
            if (seconds < 60)
                timeUsed = $"{seconds:F1} s"; //
            else if (seconds < 3600)
                timeUsed = $"{seconds / 60:F1} min";
            else
                timeUsed = $"{seconds / 3600:F1} h";

            Console.WriteLine("Finished transaction");
            return resultSummary;
        }
    }
}
