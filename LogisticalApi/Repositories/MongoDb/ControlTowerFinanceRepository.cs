
using LogisticalApi.Dtos;
using LogisticalApi.Models;
using LogisticalApi.Models.CargowiseData;
using LogisticalApi.Models.Settings;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;

namespace LogisticalApi.Repositories.MongoDb
{
    public class ControlTowerFinanceRepository
    {
        private readonly Dictionary<string, string> listKeyGL = new Dictionary<string, string>
            {
                {"revenue", "1010.10,1030.10,1060.10,1020.10,1040.10,1050.10,1070.10,1080.10,1110.10,1200.10,1300.10,1400.10"},
                {"freight gp", "1010.10"},
                {"port and terminal gp", "1030.10"},
                {"handling gp", "1060.10"},
                {"other gp", "1020.10,1040.10,1050.10,1070.10,1080.10,1110.10,1200.10,1300.10,1400.10"},
                {"cost", "1010.20,1030.20,1060.20,1020.20,1040.20,1050.20,1070.20,1080.20,1110.20,1200.20,1300.20,1400.20"},
                {"cost freight gp", "1010.20"},
                {"cost port and terminal gp", "1030.20"},
                {"cost handling gp", "1060.20"},
                {"cost other gp", "1020.20,1040.20,1050.20,1070.20,1080.20,1110.20,1200.20,1300.20,1400.20"},
                {"opex", "3010.00,3299.00,3230.00,3240.00,3250.00,3220.00,3996.00,3998.00"},
                {"human resources", "3010.00"},
                {"marketing", "3299.00"},
                {"travel and entertainment", "3230.00,3240.00,3250.00,3220.00"},
                {"it and telecom", "3996.00,3998.00"},
                {"rent and utility", "3520.00,2050.00,3510.00"},
                {"other opex", "3950.00"},
            };
        private readonly IMongoCollection<CargowiseUniversalShipment> _universalShipmentCollection;
        private readonly IMongoCollection<CargowiseUniversalTransaction> _universalTransactionCollection;
        private readonly IMongoCollection<CargowiseNativeOrganization> _cargowiseNativeOrganizationCollection;

        public ControlTowerFinanceRepository(IMongoClient mongoClient, IOptions<AppSettings> appSettings)
        {
            IMongoDatabase database = mongoClient.GetDatabase(appSettings.Value.DbName);
            _universalShipmentCollection = database.GetCollection<CargowiseUniversalShipment>("UniversalShipments");
            _universalTransactionCollection = database.GetCollection<CargowiseUniversalTransaction>("UniversalTransaction");
            _cargowiseNativeOrganizationCollection = database.GetCollection<CargowiseNativeOrganization>("NativeOrganizations");
        }

        public async Task<FinanceOutstandingDto> GetFinanceInvoiceOutstanding(ControlTowerFilterDto? controlTowerFilter, CargowiseLibrary.UniversalShipment.DateType dateType, string start, string end, string dateSource, string countryCode, string currencyCode)
        {
            OutstandingInvoicesAggregationQuery pipeline = new OutstandingInvoicesAggregationQuery(controlTowerFilter, dateType, countryCode, start, end, dateSource, currencyCode);
            var results = await _universalShipmentCollection.AggregateAsync<BsonDocument>(pipeline.BuildQuery());
            FinanceOutstandingDto financeOutstandingDto = new FinanceOutstandingDto();
            Dictionary<string, OutstandingDto> outstandingList = new Dictionary<string, OutstandingDto>();
            outstandingList.Add("6 month", new OutstandingDto("6 month"));
            outstandingList.Add("3 month", new OutstandingDto("3 month"));
            outstandingList.Add("1 month", new OutstandingDto("1 month"));
            outstandingList.Add("2 week", new OutstandingDto("2 week"));
            outstandingList.Add("1 week", new OutstandingDto("1 week"));
            outstandingList.Add("Within Term", new OutstandingDto("Within Term"));

            var ovShipment = 0;
            var ovAmount = 0.0;

            await results.ForEachAsync(result =>
            {
                var itemDoc = result.AsBsonDocument;
                var name = string.Empty;
                var currency = string.Empty;
                var amount = 0.0;
                var shipment = 0;
                var percent = 0.0;

                var nameValue = itemDoc.GetValue("Name", null);
                if (nameValue != null) name = nameValue.AsString;

                var currencyValue = itemDoc.GetValue("Currency", null);
                if (currencyValue != null) currency = currencyValue.AsString;

                var amountValue = itemDoc.GetValue("Amount", null);
                if (amountValue != null) amount = amountValue.AsDouble;

                var shipmentValue = itemDoc.GetValue("Shipment", null);
                if (shipmentValue != null) shipment = shipmentValue.AsInt32;


                var percentVal = itemDoc.GetValue("Percent", null);
                if (percentVal != null) percent = percentVal.AsDouble;

                var amountOvVal = itemDoc.GetValue("AmountOverall", null);
                if (amountOvVal != null) ovAmount = amountOvVal.AsDouble;

                var shipmentOvVal = itemDoc.GetValue("ShipmentOverall", null);
                if (shipmentOvVal != null) ovShipment = shipmentOvVal.AsInt32;

                if (outstandingList.ContainsKey(name))
                    outstandingList[name] = new OutstandingDto(name, currency, shipment, amount, percent);

            });

            financeOutstandingDto.Items = outstandingList;
            financeOutstandingDto.AmountOverall = ovAmount;
            financeOutstandingDto.ShipmentOverall = ovShipment;

            return financeOutstandingDto;
        }

        private async Task<PnLValueDto> GetProfitAndLossValue(ControlTowerFilterDto? controlTowerFilter, CargowiseLibrary.UniversalTransaction.DateType dateType, string start,
        string end, string countryCode, string currencyCode, string glAccount, string description)
        {
            ProfitAndLostAggregationQuery pipeline = new ProfitAndLostAggregationQuery(controlTowerFilter, dateType, countryCode, start, end, currencyCode, glAccount);
            var results = await _universalTransactionCollection.AggregateAsync<BsonDocument>(pipeline.BuildQuery());
            PnLValueDto pnLRevenueDto = new PnLValueDto();
            pnLRevenueDto.Current = new PeriodItem("Current", description, currencyCode, 0.0);
            pnLRevenueDto.Previous = new PeriodItem("Previous", description, currencyCode, 0.0);
            pnLRevenueDto.Changes = new PeriodChangesItem(0.0, 0.0);

            await results.ForEachAsync(result =>
            {
                var document = result.AsBsonDocument;
                var current = document.GetValue("Current", null);
                if (current != null)
                {
                    var itemDoc = current.AsBsonDocument;
                    // var currency = itemDoc.GetValue("Currency", "").AsString;
                    var period = itemDoc.GetValue("Period", "").AsString;
                    var value = itemDoc.GetValue("Value", 0.0).AsDouble;
                    pnLRevenueDto.Current = new PeriodItem(period, description, currencyCode, value);
                }

                var previous = document.GetValue("Previous", null);
                if (previous != null)
                {
                    var itemDoc = previous.AsBsonDocument;
                    // var currency = itemDoc.GetValue("Currency", "").AsString;
                    var period = itemDoc.GetValue("Period", "").AsString;
                    var desc = itemDoc.GetValue("Description", "").AsString;
                    var value = itemDoc.GetValue("Value", 0.0).AsDouble;
                    pnLRevenueDto.Previous = new PeriodItem(period, description, currencyCode, value);
                }

                var changes = document.GetValue("Changes", null);
                if (changes != null)
                {
                    var percent = 0.0;
                    var value = 0.0;
                    var itemDoc = changes.AsBsonDocument;
                    var theValue = itemDoc.GetValue("Value", 0.0);
                    if(theValue != BsonNull.Value)
                       value = theValue.AsDouble;

                    var percentValue = itemDoc.GetValue("Percent", 0.0);
                    if(percentValue != BsonNull.Value)
                        percent = percentValue.AsDouble;
                    
                    pnLRevenueDto.Changes = new PeriodChangesItem(value, percent);
                }

            });

            return pnLRevenueDto;
        }

        public async Task<PnLValueDto> GetFinancePnLRevenue(ControlTowerFilterDto? controlTowerFilter, CargowiseLibrary.UniversalTransaction.DateType dateType, string start, string end, string countryCode, string currencyCode)
        {
            string glAccount = listKeyGL["revenue"];
            return await GetProfitAndLossValue(controlTowerFilter, dateType, start, end, countryCode
            , currencyCode, glAccount, "Revenue");
        }
        public async Task<PnLValueDto> GetFinancePnLCost(ControlTowerFilterDto? controlTowerFilter, CargowiseLibrary.UniversalTransaction.DateType dateType, string start, string end, string countryCode, string currencyCode)
        {
            string glAccount = listKeyGL["cost"];
            return await GetProfitAndLossValue(controlTowerFilter, dateType, start, end, countryCode,
             currencyCode, glAccount, "Cost");
        }

        public async Task<PnLValueDto> GetFinancePnLFreightGp(ControlTowerFilterDto? controlTowerFilter, CargowiseLibrary.UniversalTransaction.DateType dateType, string start, string end, string countryCode, string currencyCode)
        {
            string glAccount = listKeyGL["freight gp"];
            return await GetProfitAndLossValue(controlTowerFilter, dateType, start, end, countryCode, currencyCode, glAccount, "Freight Gp");
        }
        public async Task<PnLValueDto> GetFinancePnLPortAndTerminalGp(ControlTowerFilterDto? controlTowerFilter, CargowiseLibrary.UniversalTransaction.DateType dateType, string start, string end, string countryCode, string currencyCode)
        {
            string glAccount = listKeyGL["port and terminal gp"];
            return await GetProfitAndLossValue(controlTowerFilter, dateType, start, end, countryCode, currencyCode, glAccount, "Port And Terminal Gp");
        }
        public async Task<PnLValueDto> GetFinancePnLHandlingGp(ControlTowerFilterDto? controlTowerFilter, CargowiseLibrary.UniversalTransaction.DateType dateType, string start, string end, string countryCode, string currencyCode)
        {
            string glAccount = listKeyGL["handling gp"];
            return await GetProfitAndLossValue(controlTowerFilter, dateType, start, end, countryCode, currencyCode, glAccount, "Handling Gp");
        }

        public async Task<PnLValueDto> GetFinancePnLOtherGp(ControlTowerFilterDto? controlTowerFilter, CargowiseLibrary.UniversalTransaction.DateType dateType
        , string start, string end, string countryCode, string currencyCode)
        {
            string glAccount = listKeyGL["other gp"];
            return await GetProfitAndLossValue(controlTowerFilter, dateType, start, end, countryCode, currencyCode, glAccount, "Other Gp");
        }


        public async Task<PnLValueDto> GetFinancePnLCostFreightGp(ControlTowerFilterDto? controlTowerFilter, CargowiseLibrary.UniversalTransaction.DateType dateType, string start, string end, string countryCode, string currencyCode)
        {
            string glAccount = listKeyGL["cost freight gp"];
            return await GetProfitAndLossValue(controlTowerFilter, dateType, start, end, countryCode, currencyCode, glAccount, "Freight Gp");
        }
        public async Task<PnLValueDto> GetFinancePnLCostPortAndTerminalGp(ControlTowerFilterDto? controlTowerFilter, CargowiseLibrary.UniversalTransaction.DateType dateType, string start, string end, string countryCode, string currencyCode)
        {
            string glAccount = listKeyGL["cost port and terminal gp"];
            return await GetProfitAndLossValue(controlTowerFilter, dateType, start, end, countryCode, currencyCode, glAccount, "Port And Terminal Gp");
        }
        public async Task<PnLValueDto> GetFinancePnLCostHandlingGp(ControlTowerFilterDto? controlTowerFilter, CargowiseLibrary.UniversalTransaction.DateType dateType, string start, string end, string countryCode, string currencyCode)
        {
            string glAccount = listKeyGL["cost handling gp"];
            return await GetProfitAndLossValue(controlTowerFilter, dateType, start, end, countryCode, currencyCode, glAccount, "Handling Gp");
        }

        public async Task<PnLValueDto> GetFinancePnLCostOtherGp(ControlTowerFilterDto? controlTowerFilter, CargowiseLibrary.UniversalTransaction.DateType dateType
        , string start, string end, string countryCode, string currencyCode)
        {
            string glAccount = listKeyGL["cost other gp"];
            return await GetProfitAndLossValue(controlTowerFilter, dateType, start, end, countryCode, currencyCode, glAccount, "Other Gp");
        }

        public async Task<PnLValueDto> GetFinancePnLOpexHR(ControlTowerFilterDto? controlTowerFilter, CargowiseLibrary.UniversalTransaction.DateType dateType, string start, string end, string countryCode, string currencyCode)
        {
            string glAccount = listKeyGL["human resources"];
            return await GetProfitAndLossValue(controlTowerFilter, dateType, start, end, countryCode, currencyCode, glAccount, "Human Resource");
        }
        public async Task<PnLValueDto> GetFinancePnLOpexMarketing(ControlTowerFilterDto? controlTowerFilter, CargowiseLibrary.UniversalTransaction.DateType dateType
        , string start, string end, string countryCode, string currencyCode)
        {
            string glAccount = listKeyGL["marketing"];
            return await GetProfitAndLossValue(controlTowerFilter, dateType, start, end, countryCode, currencyCode, glAccount, "Marketing");
        }
        public async Task<PnLValueDto> GetFinancePnLOpexTravel(ControlTowerFilterDto? controlTowerFilter, CargowiseLibrary.UniversalTransaction.DateType dateType, string start, string end, string countryCode, string currencyCode)
        {
            string glAccount = listKeyGL["travel and entertainment"];
            return await GetProfitAndLossValue(controlTowerFilter, dateType, start, end, countryCode, currencyCode, glAccount, "Travel & Entertainment ");
        }
        public async Task<PnLValueDto> GetFinancePnLOpexIT(ControlTowerFilterDto? controlTowerFilter, CargowiseLibrary.UniversalTransaction.DateType dateType, string start, string end, string countryCode, string currencyCode)
        {
            string glAccount = listKeyGL["it and telecom"];
            return await GetProfitAndLossValue(controlTowerFilter, dateType, start, end, countryCode, currencyCode, glAccount, "IT & Telecom");
        }
        public async Task<PnLValueDto> GetFinancePnLOpexRent(ControlTowerFilterDto? controlTowerFilter, CargowiseLibrary.UniversalTransaction.DateType dateType, string start, string end, string countryCode, string currencyCode)
        {
            string glAccount = listKeyGL["rent and utility"];
            return await GetProfitAndLossValue(controlTowerFilter, dateType, start, end, countryCode, currencyCode, glAccount, "Rent & Utility");
        }
        public async Task<PnLValueDto> GetFinancePnLOpexOther(ControlTowerFilterDto? controlTowerFilter, CargowiseLibrary.UniversalTransaction.DateType dateType, string start, string end, string countryCode, string currencyCode)
        {
            string glAccount = listKeyGL["other opex"];
            return await GetProfitAndLossValue(controlTowerFilter, dateType, start, end, countryCode, currencyCode, glAccount, "Other Opex");
        }
        public async Task<PnLValueDto> GetFinancePnLTaxExpense(ControlTowerFilterDto? controlTowerFilter, CargowiseLibrary.UniversalTransaction.DateType dateType, string start, string end, string countryCode, string currencyCode)
        {
            string glAccount = "4610.00.00";
            return await GetProfitAndLossValue(controlTowerFilter, dateType, start, end, countryCode, currencyCode, glAccount, "Tax Expense");
        }

        public async Task<FinanceCreditLimitDto> GetFinanceCreditLimit(ControlTowerFilterDto? controlTowerFilter, CargowiseLibrary.UniversalTransaction.DateType dateType, string start, string end, string countryCode, string currencyCode)
        {
            var pipeline = new BsonDocument[]
            {
                new BsonDocument("$project",
                new BsonDocument
                    {
                        { "Org", "$NativeOrganizationData.Code" },
                        { "OrgCompanyDataCollection", "$NativeOrganizationData.OrgCompanyDataCollection" },
                        { "OrgCompanyCreditLimit",
                            new BsonDocument("$map",
                            new BsonDocument
                            {
                                { "input",
                                    new BsonDocument("$filter",
                                    new BsonDocument
                                    {
                                        { "input", "$NativeOrganizationData.OrgCompanyDataCollection" },
                                        { "as", "credit" },
                                        { "cond",
                                            new BsonDocument("$and",
                                            new BsonArray
                                            {
                                                new BsonDocument("$ne",
                                                new BsonArray
                                                    {
                                                        "$$credit.APDefltCurrency.Code",
                                                        BsonNull.Value
                                                    }),
                                                new BsonDocument("$eq",
                                                new BsonArray
                                                    {
                                                        "$$credit.APDefltCurrency.Code",
                                                        currencyCode
                                                    })
                                            }) }
                                    }) },
                                { "as", "filteredItem" },
                                { "in",
                                 new BsonDocument
                                {
                                    { "Currency", "$$filteredItem.APDefltCurrency.Code" },
                                    { "CreditLimit",
                                    new BsonDocument("$toDouble", "$$filteredItem.APCreditLimit") }
                                } }
                            }) }
                    }),
                new BsonDocument("$match",
                new BsonDocument("OrgCompanyCreditLimit",
                new BsonDocument("$ne",
                new BsonArray()))),
                new BsonDocument("$project",
                new BsonDocument
                    {
                        { "_id", 0 },
                        { "Org", 1 },
                        { "CreditLimit",
                new BsonDocument("$toDouble",
                new BsonDocument("$sum", "$OrgCompanyCreditLimit.CreditLimit")) }
                    }),
                new BsonDocument("$sort",
                new BsonDocument("CreditLimit", -1))
            };

            var results = await _cargowiseNativeOrganizationCollection.AggregateAsync<BsonDocument>(pipeline);
            FinanceCreditLimitDto financeCreditLimitDto = new FinanceCreditLimitDto();
            financeCreditLimitDto.Items = new List<OrgCreditLimit>();

            await results.ForEachAsync(result =>
            {

                var itemDoc = result.AsBsonDocument;

                var org = itemDoc.GetValue("Org", "").AsString;
                var limit = itemDoc.GetValue("CreditLimit", 0.0).AsDouble;

                financeCreditLimitDto.Items.Add(new OrgCreditLimit(org, limit, currencyCode));
            });

            return financeCreditLimitDto;
        }

        private async Task<FinanceAvgMonthlyDto> GetFinanceAverageMonthly(ControlTowerFilterDto? controlTowerFilter, CargowiseLibrary.UniversalTransaction.DateType dateType, string start,
        string end, string countryCode, string currencyCode, string glAccount, string description)
        {
            AvgMonthlyAggregationQuery pipeline = new AvgMonthlyAggregationQuery(controlTowerFilter, dateType, countryCode, start, end, currencyCode, glAccount);
            var results = await _universalTransactionCollection.AggregateAsync<BsonDocument>(pipeline.BuildQuery());
            FinanceAvgMonthlyDto financeAvgMonthlyDto = new FinanceAvgMonthlyDto();
            financeAvgMonthlyDto.Current = new List<MonthlyPeriodItem>();
            financeAvgMonthlyDto.Previous = new List<MonthlyPeriodItem>();
            financeAvgMonthlyDto.TotalCurrentAvg = 0.0;
            financeAvgMonthlyDto.TotalPreviousAvg = 0.0;

            await results.ForEachAsync(result =>
            {
                var document = result.AsBsonDocument;
                financeAvgMonthlyDto.TotalCurrentAvg = document.GetValue("TotalCurrentAvg", 0.0).AsDouble;
                financeAvgMonthlyDto.TotalPreviousAvg = document.GetValue("TotalPreviousAvg", 0.0).AsDouble;

                var current = document.GetValue("Current", null);
                if (current != null)
                {
                    var currentList = new List<MonthlyPeriodItem>();
                    var items = current.AsBsonArray;
                    foreach (var item in items)
                    {
                        var itemDoc = item.AsBsonDocument;
                        var currency = itemDoc.GetValue("Currency", "").AsString;
                        var period = itemDoc.GetValue("Period", "").AsString;
                        var label = itemDoc.GetValue("Label", "").AsString;
                        var value = itemDoc.GetValue("Value", 0.0).AsDouble;
                        var avg = itemDoc.GetValue("Avg", 0.0).AsDouble;

                        currentList.Add(new MonthlyPeriodItem(period, currency, label, value, avg));
                    }
                    financeAvgMonthlyDto.Current = currentList;
                }

                var previous = document.GetValue("Previous", null);
                if (previous != null)
                {
                    var previousList = new List<MonthlyPeriodItem>();
                    var items = previous.AsBsonArray;
                    foreach (var item in items)
                    {
                        var itemDoc = item.AsBsonDocument;
                        var currency = itemDoc.GetValue("Currency", "").AsString;
                        var period = itemDoc.GetValue("Period", "").AsString;
                        var label = itemDoc.GetValue("Label", "").AsString;
                        var value = itemDoc.GetValue("Value", 0.0).AsDouble;
                        var avg = itemDoc.GetValue("Avg", 0.0).AsDouble;

                        previousList.Add(new MonthlyPeriodItem(period, currency, label, value, avg));
                    }
                    financeAvgMonthlyDto.Previous = previousList;
                }



            });

            return financeAvgMonthlyDto;
        }

        public async Task<FinanceAvgMonthlyDto> GetFinanceAvgMonthlyRevenue(ControlTowerFilterDto? controlTowerFilter, CargowiseLibrary.UniversalTransaction.DateType dateType, string start, string end, string countryCode, string currencyCode)
        {
            // string glAccount = "1010.00.00,1030.00.00,1060.00.00,1020.00.00, 1040.00.00, 1050.00.00, 1070.00.00, 1080.00.00, 1110.00.00, 1200.00.00, 1300.00.00, 1400.00.00";
            string glAccount = listKeyGL["revenue"];
            return await GetFinanceAverageMonthly(controlTowerFilter, dateType, start, end, countryCode, currencyCode, glAccount, "Revenue");
        }

        public async Task<FinanceAvgMonthlyDto> GetFinanceAvgMonthlyCost(ControlTowerFilterDto? controlTowerFilter, CargowiseLibrary.UniversalTransaction.DateType dateType, string start, string end, string countryCode, string currencyCode)
        {
            string glAccount = listKeyGL["cost"];
            return await GetFinanceAverageMonthly(controlTowerFilter, dateType, start, end, countryCode, currencyCode, glAccount, "Cost");
        }
        public async Task<FinanceAvgMonthlyDto> GetFinanceAvgMonthlyOpex(ControlTowerFilterDto? controlTowerFilter, CargowiseLibrary.UniversalTransaction.DateType dateType, string start, string end, string countryCode, string currencyCode)
        {
            string glAccount = listKeyGL["opex"];
            return await GetFinanceAverageMonthly(controlTowerFilter, dateType, start, end, countryCode, currencyCode, glAccount, "Tax Expense");
        }

        public async Task<FinanceAvgMonthlyDto> GetFinanceAvgMonthlyTax(ControlTowerFilterDto? controlTowerFilter, CargowiseLibrary.UniversalTransaction.DateType dateType, string start, string end, string countryCode, string currencyCode)
        {
            string glAccount = "4610.00";
            return await GetFinanceAverageMonthly(controlTowerFilter, dateType, start, end, countryCode, currencyCode, glAccount, "Tax Expense");
        }
        public async Task<FinanceAvgMonthlyDto> GetFinanceHistoryDevelopment(ControlTowerFilterDto? controlTowerFilter, CargowiseLibrary.UniversalTransaction.DateType dateType, string start, string end, string countryCode, string currencyCode, string searchKey)
        {
            string glAccount = listKeyGL[searchKey.ToLower()];
            return await GetHistoryDevelopemnt(controlTowerFilter, dateType, start, end, countryCode, currencyCode, glAccount, "");
        }
        
        private async Task<FinanceAvgMonthlyDto> GetHistoryDevelopemnt(ControlTowerFilterDto? controlTowerFilter, CargowiseLibrary.UniversalTransaction.DateType dateType, string start,
        string end, string countryCode, string currencyCode, string glAccount, string description)
        {
            HistoryDevelopmentAggregationQuery pipeline = new HistoryDevelopmentAggregationQuery(controlTowerFilter, dateType, countryCode, start, end, currencyCode, glAccount);
            var results = await _universalTransactionCollection.AggregateAsync<BsonDocument>(pipeline.BuildQuery());
            FinanceAvgMonthlyDto financeAvgMonthlyDto = new FinanceAvgMonthlyDto();
            financeAvgMonthlyDto.Current = new List<MonthlyPeriodItem>();
            financeAvgMonthlyDto.Previous = new List<MonthlyPeriodItem>();
            financeAvgMonthlyDto.TotalCurrentAvg = 0.0;
            financeAvgMonthlyDto.TotalPreviousAvg = 0.0;

            await results.ForEachAsync(result =>
            {
                var document = result.AsBsonDocument;
                financeAvgMonthlyDto.TotalCurrentAvg = document.GetValue("TotalCurrentAvg", 0.0).AsDouble;
                financeAvgMonthlyDto.TotalPreviousAvg = document.GetValue("TotalPreviousAvg", 0.0).AsDouble;

                var current = document.GetValue("Current", null);
                if (current != null)
                {
                    var currentList = new List<MonthlyPeriodItem>();
                    var items = current.AsBsonArray;
                    foreach (var item in items)
                    {
                        var itemDoc = item.AsBsonDocument;
                        var currency = itemDoc.GetValue("Currency", "").AsString;
                        var period = itemDoc.GetValue("Period", "").AsString;
                        var label = itemDoc.GetValue("Label", "").AsString;
                        var value = itemDoc.GetValue("Value", 0.0).AsDouble;
                        var avg = itemDoc.GetValue("Avg", 0.0).AsDouble;

                        currentList.Add(new MonthlyPeriodItem(period, currency, label, value, avg));
                    }
                    financeAvgMonthlyDto.Current = currentList;
                }

                var previous = document.GetValue("Previous", null);
                if (previous != null)
                {
                    var previousList = new List<MonthlyPeriodItem>();
                    var items = previous.AsBsonArray;
                    foreach (var item in items)
                    {
                        var itemDoc = item.AsBsonDocument;
                        var currency = itemDoc.GetValue("Currency", "").AsString;
                        var period = itemDoc.GetValue("Period", "").AsString;
                        var label = itemDoc.GetValue("Label", "").AsString;
                        var value = itemDoc.GetValue("Value", 0.0).AsDouble;
                        var avg = itemDoc.GetValue("Avg", 0.0).AsDouble;

                        previousList.Add(new MonthlyPeriodItem(period, currency, label, value, avg));
                    }
                    financeAvgMonthlyDto.Previous = previousList;
                }



            });

            return financeAvgMonthlyDto;
        }

        public async Task<FinanceHistorySplitDto> GetHistorySplit(ControlTowerFilterDto? controlTowerFilter, CargowiseLibrary.UniversalTransaction.DateType dateType, string start,
        string end, string countryCode, string currencyCode, string keySearch)
        {
            string glAccount = listKeyGL[keySearch.ToLower()];

            HistorySplitAggregationQuery pipeline = new HistorySplitAggregationQuery(controlTowerFilter, dateType, countryCode, start, end, currencyCode, glAccount);
            var results = await _universalTransactionCollection.AggregateAsync<BsonDocument>(pipeline.BuildQuery());
            FinanceHistorySplitDto financeHistorySplitDto = new FinanceHistorySplitDto();
            financeHistorySplitDto.Current = new FinancePeriodHistorySplitDto
            {
                Local = new FinanceItemSplitValue("Current", "Local", currencyCode, 0.0),
                Nominator = new FinanceItemSplitValue("Current", "Nominator", currencyCode, 0.0)
            };
            financeHistorySplitDto.Previous = new FinancePeriodHistorySplitDto
            {
                Local = new FinanceItemSplitValue("Previous", "Local", currencyCode, 0.0),
                Nominator = new FinanceItemSplitValue("Previous", "Nominator", currencyCode, 0.0)
            };
            financeHistorySplitDto.Changes = new FinanceChangesSplitValue(currencyCode, 0.0, 0.0);

            await results.ForEachAsync(result =>
            {
                var document = result.AsBsonDocument;
                var current = document.GetValue("Current", null);
                if (current != null)
                {
                    FinancePeriodHistorySplitDto financePeriodHistorySplitDto = new FinancePeriodHistorySplitDto();

                    var currentDoc = current.AsBsonDocument;
                    var local = currentDoc.GetValue("Local", null);
                    if (local != null)
                    {
                        var itemDoc = local.AsBsonDocument;
                        var currency = itemDoc.GetValue("Currency", "").AsString;
                        var period = itemDoc.GetValue("Period", "").AsString;
                        var value = itemDoc.GetValue("Value", 0.0).AsDouble;
                        var status = itemDoc.GetValue("Status", "").AsString;

                        financePeriodHistorySplitDto.Local = new FinanceItemSplitValue("Current", status, currencyCode, value);
                    }

                    var nominator = currentDoc.GetValue("Nominator", null);
                    if (nominator != null)
                    {
                        var itemDoc = nominator.AsBsonDocument;
                        var currency = itemDoc.GetValue("Currency", "").AsString;
                        var period = itemDoc.GetValue("Period", "").AsString;
                        var value = itemDoc.GetValue("Value", 0.0).AsDouble;
                        var status = itemDoc.GetValue("Status", "").AsString;

                        financePeriodHistorySplitDto.Nominator = new FinanceItemSplitValue("Current", status, currencyCode, value);
                    }

                    financeHistorySplitDto.Current = financePeriodHistorySplitDto;
                }

                var previous = document.GetValue("Previous", null);
                if (previous != null)
                {
                    FinancePeriodHistorySplitDto financePeriodHistorySplitDto = new FinancePeriodHistorySplitDto();
                    var prevDoc = previous.AsBsonDocument;
                    var local = prevDoc.GetValue("Local", null);
                    if (local != null)
                    {
                        var itemDoc = local.AsBsonDocument;
                        var currency = itemDoc.GetValue("Currency", "").AsString;
                        var period = itemDoc.GetValue("Period", "").AsString;
                        var value = itemDoc.GetValue("Value", 0.0).AsDouble;
                        var status = itemDoc.GetValue("Status", "").AsString;

                        financePeriodHistorySplitDto.Local = new FinanceItemSplitValue("Previous", status, currencyCode, value);
                    }

                    var nominator = prevDoc.GetValue("Nominator", null);
                    if (nominator != null)
                    {
                        var itemDoc = nominator.AsBsonDocument;
                        var currency = itemDoc.GetValue("Currency", "").AsString;
                        var period = itemDoc.GetValue("Period", "").AsString;
                        var value = itemDoc.GetValue("Value", 0.0).AsDouble;
                        var status = itemDoc.GetValue("Status", "").AsString;

                        financePeriodHistorySplitDto.Nominator = new FinanceItemSplitValue("Previous", status, currencyCode, value);
                    }
                    financeHistorySplitDto.Previous = financePeriodHistorySplitDto;
                }

                var changes = document.GetValue("Changes", null);
                if (changes != null)
                {
                    var itemDoc = changes.AsBsonDocument;
                    var localValue = itemDoc.GetValue("LocalValue", 0.0).AsDouble;
                    var nominatorValue = itemDoc.GetValue("NominatorValue", 0.0).AsDouble;
                    financeHistorySplitDto.Changes = new FinanceChangesSplitValue(currencyCode, localValue, nominatorValue);
                }

            });

            financeHistorySplitDto.OverviewLocal = financeHistorySplitDto.Current.Local.Value+ financeHistorySplitDto.Previous.Local.Value;
            financeHistorySplitDto.OverviewNominator = financeHistorySplitDto.Current.Nominator.Value + financeHistorySplitDto.Previous.Nominator.Value;

            return financeHistorySplitDto;
        }


    }


}
