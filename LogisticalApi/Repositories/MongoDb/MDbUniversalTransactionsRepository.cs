using CargowiseLibrary.UniversalTransaction;
using DocumentFormat.OpenXml.Office2010.Excel;
using LogisticalApi.Aggregations;
using LogisticalApi.Dtos;
using LogisticalApi.Models.CargowiseData;
using LogisticalApi.Models.Settings;
using LogisticalApi.Repositories.Interface;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;
using System.Reactive;

namespace LogisticalApi.Repositories.MongoDb
{
    public class MDbUniversalTransactionsRepository : IMDbUniversalTransactionsRepository
    {
        private const string _collectionName = "UniversalTransaction";
        private readonly IMongoCollection<CargowiseUniversalTransaction> _universalTransactionCollection;
        private readonly GlobalFilter _globalFilter;
        private readonly ControlTowerFinanceRepository _controlTowerFinanceRepository;

        private readonly FilterDefinitionBuilder<CargowiseUniversalTransaction> _filterBuilder = Builders<CargowiseUniversalTransaction>.Filter;
        public MDbUniversalTransactionsRepository(IMongoClient mongoClient, IOptions<AppSettings> appSettings, GlobalFilter globalFilter, ControlTowerFinanceRepository controlTowerFinanceRepository)
        {
            IMongoDatabase database = mongoClient.GetDatabase(appSettings.Value.DbName);
            _universalTransactionCollection = database.GetCollection<CargowiseUniversalTransaction>(_collectionName);
            _globalFilter = globalFilter;
            _controlTowerFinanceRepository = controlTowerFinanceRepository;
        }

        public CargowiseUniversalTransaction CreateUniversalTransaction(CargowiseUniversalTransaction transaction)
        {
            _universalTransactionCollection.InsertOne(transaction);
            return this.GetUniversalTransaction(transaction.Id);
        }

        public async Task<bool> CreateManyUniversalTransactionAsync(List<CargowiseUniversalTransaction> transactions)
        {
            try
            {
                await _universalTransactionCollection.InsertManyAsync(transactions);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                return false;
            }
        }
        public async Task<bool> CreateManyUniversalTransactionAsync(List<CargowiseUniversalTransaction> transactions, bool useTransaction)
        {
            Console.WriteLine($"Transactions count: {transactions?.Count}");

            using var session = await _universalTransactionCollection.Database.Client.StartSessionAsync();

            Console.WriteLine("Session started");

            Console.WriteLine($"Session supports transactions: {session.IsInTransaction}");

            session.StartTransaction();

            Console.WriteLine("Transaction started");

            try
            {
                foreach (var transaction in transactions)
                {
                    Console.WriteLine($"Processing transaction: {transaction.DataSourceKey}");

                    var filter = Builders<CargowiseUniversalTransaction>.Filter.Eq(t => t.DataSourceKey, transaction.DataSourceKey);

                    var updateOptions = new ReplaceOptions { IsUpsert = true };

                    await _universalTransactionCollection.ReplaceOneAsync(
                        session,
                        filter,
                        transaction,
                        updateOptions
                    );

                    Console.WriteLine($"Transaction processed: {transaction.DataSourceKey}");
                }

                Console.WriteLine("Committing transaction");
                await session.CommitTransactionAsync();
                return true;
            }
            catch (Exception ex)
            {
                await session.AbortTransactionAsync();
                Console.WriteLine($"Error: {ex.Message}");
                return false;
            }
        }


        public CargowiseUniversalTransaction GetUniversalTransaction(Guid id)
        {
            var filter = _filterBuilder.Eq(item => item.Id, id);
            return _universalTransactionCollection.Find(filter).SingleOrDefault();
        }

        public CargowiseUniversalTransaction GetUniversalTransactionByInvoiceKey(string invoiceKey)
        {
            var filter = _filterBuilder.Eq(item => item.DataSourceKey, invoiceKey);
            Console.WriteLine("Getting " + invoiceKey);
            return _universalTransactionCollection.Find(filter).SingleOrDefault();
        }

        public CargowiseUniversalTransaction UpdateUniversalTransaction(CargowiseUniversalTransaction transaction)
        {
            var filter = _filterBuilder.Eq(existingUniversalShipment => existingUniversalShipment.Id, transaction.Id);
            _universalTransactionCollection.ReplaceOne(filter, transaction);
            return this.GetUniversalTransaction(transaction.Id);
        }
        public CargowiseUniversalTransaction UpdateUniversalTransactionByInvoiceKey(CargowiseUniversalTransaction transaction)
        {
            var filter = _filterBuilder.Eq(existingUniversalShipment => existingUniversalShipment.DataSourceKey, transaction.DataSourceKey);
            _universalTransactionCollection.ReplaceOne(filter, transaction);
            return this.GetUniversalTransaction(transaction.Id);
        }
        public async Task<object> GetCTFinProfitAndLoss(ControlTowerFilterDto? controlTowerFilter, DateType dateType, string start, string end, string countryCode, string currencyCode)
        {
            var result = _controlTowerFinanceRepository.GetFinancePnLRevenue(controlTowerFilter, dateType, start, end, countryCode, currencyCode);
            var cost = _controlTowerFinanceRepository.GetFinancePnLCost(controlTowerFilter, dateType, start, end, countryCode, currencyCode);
            var freightGp = _controlTowerFinanceRepository.GetFinancePnLFreightGp(controlTowerFilter, dateType, start, end, countryCode, currencyCode);
            var portGp = _controlTowerFinanceRepository.GetFinancePnLPortAndTerminalGp(controlTowerFilter, dateType, start, end, countryCode, currencyCode);
            var handlingGp = _controlTowerFinanceRepository.GetFinancePnLHandlingGp(controlTowerFilter, dateType, start, end, countryCode, currencyCode);
            var otherGp = _controlTowerFinanceRepository.GetFinancePnLOtherGp(controlTowerFilter, dateType, start, end, countryCode, currencyCode);
            var opexHr = _controlTowerFinanceRepository.GetFinancePnLOpexHR(controlTowerFilter, dateType, start, end, countryCode, currencyCode);
            var opexMar = _controlTowerFinanceRepository.GetFinancePnLOpexMarketing(controlTowerFilter, dateType, start, end, countryCode, currencyCode);
            var opexIt = _controlTowerFinanceRepository.GetFinancePnLOpexIT(controlTowerFilter, dateType, start, end, countryCode, currencyCode);
            var opexTravel = _controlTowerFinanceRepository.GetFinancePnLOpexTravel(controlTowerFilter, dateType, start, end, countryCode, currencyCode);
            var opexRent = _controlTowerFinanceRepository.GetFinancePnLOpexRent(controlTowerFilter, dateType, start, end, countryCode, currencyCode);
            var opexOther = _controlTowerFinanceRepository.GetFinancePnLOpexOther(controlTowerFilter, dateType, start, end, countryCode, currencyCode);
            var taxExpense = _controlTowerFinanceRepository.GetFinancePnLTaxExpense(controlTowerFilter, dateType, start, end, countryCode, currencyCode);
            var costFreightGp = _controlTowerFinanceRepository.GetFinancePnLCostFreightGp(controlTowerFilter, dateType, start, end, countryCode, currencyCode);
            var costPortGp = _controlTowerFinanceRepository.GetFinancePnLCostPortAndTerminalGp(controlTowerFilter, dateType, start, end, countryCode, currencyCode);
            var costHandlingGp = _controlTowerFinanceRepository.GetFinancePnLCostHandlingGp(controlTowerFilter, dateType, start, end, countryCode, currencyCode);
            var costOtherGp = _controlTowerFinanceRepository.GetFinancePnLCostOtherGp(controlTowerFilter, dateType, start, end, countryCode, currencyCode);

            var queues = new List<Task<PnLValueDto>>();
            queues.Add(result);
            queues.Add(cost);
            queues.Add(freightGp);
            queues.Add(portGp);
            queues.Add(handlingGp);
            queues.Add(otherGp);
            queues.Add(opexHr);
            queues.Add(opexMar);
            queues.Add(opexIt);
            queues.Add(opexTravel);
            queues.Add(opexRent);
            queues.Add(opexOther);
            queues.Add(taxExpense);
            queues.Add(costFreightGp);
            queues.Add(costPortGp);
            queues.Add(costHandlingGp);
            queues.Add(costOtherGp);

            var response = await Task.WhenAll(queues);

            FinancePnLDto financePnLDto = new FinancePnLDto();
            //financePnLDto.Revenue = response.ElementAt(0); // revenue
            //financePnLDto.Cost = response.ElementAt(1); // cost

            // Gp section   
            FinancePnLListDto financePnLListGp = new FinancePnLListDto();
            List<PnLValueDto> listDetailGp = new List<PnLValueDto>();
            listDetailGp.Add(response.ElementAt(2));
            listDetailGp.Add(response.ElementAt(3));
            listDetailGp.Add(response.ElementAt(4));
            listDetailGp.Add(response.ElementAt(5));

            var currentRev = listDetailGp.Where(x => x.Current != null).Sum(x => x.Current.Value);
            var prevRev = listDetailGp.Where(x => x.Previous != null).Sum(x => x.Previous.Value);
            var valueRev = currentRev - prevRev;
            var percentRev = 0.0;
            if (prevRev > 0) { percentRev = (valueRev / prevRev) * 100; }
            else { if (currentRev > 0) percentRev = 0.00; }

            var changesRev = new PeriodChangesItem(valueRev, percentRev);
            var revenue = new PnLValueDto();
            revenue.Current = new PeriodItem("Current", "Revenue", currencyCode, currentRev);
            revenue.Previous = new PeriodItem("Previous", "Revenue", currencyCode, prevRev);
            revenue.Changes = changesRev;
            financePnLDto.Revenue = revenue;

            // cost section   
            FinancePnLListDto financePnLListCost = new FinancePnLListDto();
            List<PnLValueDto> listDetailCost = new List<PnLValueDto>();
            listDetailCost.Add(response.ElementAt(13));
            listDetailCost.Add(response.ElementAt(14));
            listDetailCost.Add(response.ElementAt(15));
            listDetailCost.Add(response.ElementAt(16));

            var currentCost = listDetailCost.Where(x => x.Current != null).Sum(x => x.Current.Value);
            var prevCost = listDetailCost.Where(x => x.Previous != null).Sum(x => x.Previous.Value);
            var valueCost = currentCost - prevCost;
            var percentCost = 0.0;
            if (prevRev > 0) { percentCost = (valueCost / prevCost) * 100; }
            else { if (currentCost > 0) percentCost = 0.00; }

            // changes
            var changesCost = new PeriodChangesItem(valueCost, percentCost);

            // cost header
            var costHeader = new PnLValueDto();
            costHeader.Current = new PeriodItem("Current", "Cost", currencyCode, currentCost);
            costHeader.Previous = new PeriodItem("Previous", "Cost", currencyCode, prevCost);
            costHeader.Changes = changesCost;
            financePnLListCost.Value = costHeader;
            financePnLListCost.Items = listDetailCost;
            financePnLDto.Cost = financePnLListCost;

            var currentGp = currentRev + currentCost;
            var prevGp = prevRev + prevCost;
            var valueGp = currentGp - prevGp;
            var percentGp = 0.0;
            if (prevGp > 0) { percentGp = (valueGp / prevGp) * 100; }
            else { if (currentGp > 0) percentGp = 0.00; }

            var changesGp = new PeriodChangesItem(valueGp, percentGp);
            // gp header
            var gp = new PnLValueDto();
            gp.Current = new PeriodItem("Current", "Gp", currencyCode, currentGp);
            gp.Previous = new PeriodItem("Previous", "Gp", currencyCode, prevGp);
            gp.Changes = changesGp;

            financePnLListGp.Items = listDetailGp;
            financePnLListGp.Value = gp;

            // Opex section   
            FinancePnLListDto financePnLListOpex = new FinancePnLListDto();
            List<PnLValueDto> listDetailOpex = new List<PnLValueDto>();
            listDetailOpex.Add(response.ElementAt(6));
            listDetailOpex.Add(response.ElementAt(7));
            listDetailOpex.Add(response.ElementAt(8));
            listDetailOpex.Add(response.ElementAt(9));
            listDetailOpex.Add(response.ElementAt(10));
            listDetailOpex.Add(response.ElementAt(11));

            var currentOpex = listDetailOpex.Where(x => x.Current != null).Sum(x => x.Current.Value);
            var prevOpex = listDetailOpex.Where(x => x.Previous != null).Sum(x => x.Previous.Value);
            var valueOpex = currentOpex - prevOpex;
            var percentOpex = 0.0;
            if (prevOpex > 0) { percentOpex = (valueOpex / prevOpex) * 100; }
            else { if (currentOpex > 0) percentOpex = 0.00; }

            var changesOpex = new PeriodChangesItem(valueOpex, percentOpex);

            // opex header
            var opex = new PnLValueDto();
            opex.Current = new PeriodItem("Current", "Opex", currencyCode, currentOpex);
            opex.Previous = new PeriodItem("Previous", "Opex", currencyCode, prevOpex);
            opex.Changes = changesOpex;

            financePnLListOpex.Items = listDetailOpex;
            financePnLListOpex.Value = opex;

            financePnLDto.Gp = financePnLListGp;
            financePnLDto.Opex = financePnLListOpex;

            var expenseTax = response.ElementAt(12);

            var currentNetProfit = (currentRev + currentCost) - currentOpex - expenseTax.Current.Value;
            var prevNetProfit = (prevRev + prevCost) - prevOpex - expenseTax.Previous.Value;
            var changeNetVal = currentNetProfit - prevNetProfit;
            var percentNet = 0.0;
            if (prevNetProfit > 0) { percentNet = (changeNetVal / prevNetProfit) * 100; }
            else { if (currentNetProfit > 0) percentNet = 0.00; }

            var netProfit = new PnLValueDto();
            netProfit.Current = new PeriodItem("Current", "Net Profit", currencyCode, currentNetProfit);
            netProfit.Previous = new PeriodItem("Previous", "Net Profit", currencyCode, prevNetProfit);
            netProfit.Changes = new PeriodChangesItem(changeNetVal, percentNet);

            financePnLDto.NetProfit = netProfit;

            return financePnLDto;
        }

        public async Task<object> GetCTFinCreditLimit(ControlTowerFilterDto? controlTowerFilter, DateType dateType, string start, string end, string countryCode, string currencyCode)
        {
            var results = await _controlTowerFinanceRepository.GetFinanceCreditLimit(controlTowerFilter, dateType, start, end, countryCode, currencyCode);
            return results;
        }

        public async Task<object> GetCTFinAvgMonthly(ControlTowerFilterDto? controlTowerFilter, DateType dateType, string start, string end, string countryCode, string currencyCode)
        {
            var revenueTask = _controlTowerFinanceRepository.GetFinanceAvgMonthlyRevenue(controlTowerFilter, dateType, start, end, countryCode, currencyCode);
            var costTask = _controlTowerFinanceRepository.GetFinanceAvgMonthlyCost(controlTowerFilter, dateType, start, end, countryCode, currencyCode);
            var opexTask = _controlTowerFinanceRepository.GetFinanceAvgMonthlyOpex(controlTowerFilter, dateType, start, end, countryCode, currencyCode);
            var taxTask = _controlTowerFinanceRepository.GetFinanceAvgMonthlyTax(controlTowerFilter, dateType, start, end, countryCode, currencyCode);

            var taskList = new List<Task<FinanceAvgMonthlyDto>>();
            taskList.Add(revenueTask);
            taskList.Add(costTask);
            taskList.Add(opexTask);
            taskList.Add(taxTask);

            var queues = await Task.WhenAll(taskList);

            var listCurrentRevPeriodItem = new List<MonthlyPeriodItem>();
            var listCurrentNetPeriodItem = new List<MonthlyPeriodItem>();
            var revResult = queues[0];
            var costResult = queues[1];
            var opexResult = queues[2];
            var taxResult = queues[3];

            foreach (var item in revResult.Current)
            {
                // find the list from cost, if exist subtract revenue with cost
                var costCurrentPeriod = costResult.Current.Where(x => x != null && x.Label.Equals(item.Label))
                                        .Select(x => x)
                                        .FirstOrDefault(new MonthlyPeriodItem() { avg = 0.0, Currency = currencyCode, Label = "", Period = "", Value = 0.0 });
                var opexCurrentPeriod = opexResult.Current.Where(x => x != null && x.Label.Equals(item.Label))
                                        .Select(x => x)
                                        .FirstOrDefault(new MonthlyPeriodItem() { avg = 0.0, Currency = currencyCode, Label = "", Period = "", Value = 0.0 });
                var taxCurrentPeriod = taxResult.Current.Where(x => x != null && x.Label.Equals(item.Label))
                                        .Select(x => x)
                                        .FirstOrDefault(new MonthlyPeriodItem() { avg = 0.0, Currency = currencyCode, Label = "", Period = "", Value = 0.0 });

                var currentGpValue = item.Value + costCurrentPeriod.Value;
                var netProfitValue = currentGpValue - opexCurrentPeriod.Value - taxCurrentPeriod.Value;
                listCurrentRevPeriodItem.Add(new MonthlyPeriodItem("Current", currencyCode, item.Label, currentGpValue, 0.0));
                listCurrentNetPeriodItem.Add(new MonthlyPeriodItem("Current", currencyCode, item.Label, netProfitValue, 0.0));
            }

            double currentRev = revResult.Current.Where(x => x != null).Select(x => x.Value).Sum();
            double prevRev = revResult.Previous.Where(x => x != null).Select(x => x.Value).Sum();


            double avgRevenue = listCurrentRevPeriodItem.Count > 0 ? (listCurrentRevPeriodItem.Select(x => x.Value).Sum() / listCurrentRevPeriodItem.Count) : 0.0; //revResult.Current.Where(x => x != null).Select(x => x.avg).Sum();
            double changesRevenue = currentRev - prevRev;

            return new { AverageRevenue = avgRevenue, Changes = changesRevenue, Revenue = listCurrentRevPeriodItem, Opex = opexResult.Current, NetProfit = listCurrentNetPeriodItem };
        }

        public async Task<object> GetCTFinHistoryDevelopment(ControlTowerFilterDto? controlTowerFilter, DateType dateType, string start, string end, string countryCode, string currencyCode, string searchKey)
        {
            var results = await _controlTowerFinanceRepository.GetFinanceHistoryDevelopment(controlTowerFilter, dateType, start, end, countryCode, currencyCode, searchKey);
            var currentValue = 0.0;
            var previousValue = 0.0;
            var currents = new List<MonthlyPeriodItem>();
            var previous = new List<MonthlyPeriodItem>();
            var avg = 0.0;

            if (results.Current != null && results.Current.Count > 0)
            {
                currents = results.Current;
                currentValue = currents.Where(x => x != null).Select(x => x.Value).Sum();
                avg = currentValue / currents.Count;
            }

            if (results.Previous != null && results.Previous.Count > 0)
            {
                previous = results.Previous;
                previousValue = previous.Where(x => x != null).Select(x => x.Value).Sum();
            }

            var changes = currentValue - previousValue;

            return new { Current = currents, Previous = previous, Changes = changes, Avg = avg };
        }

        public async Task<object> GetCTFinHistorySplit(ControlTowerFilterDto? controlTowerFilter, DateType dateType, string start, string end, string countryCode, string currencyCode, string keySearch)
        {
            var results = await _controlTowerFinanceRepository.GetHistorySplit(controlTowerFilter, dateType, start, end, countryCode, currencyCode, keySearch);
            return results;
        }
    }
}
