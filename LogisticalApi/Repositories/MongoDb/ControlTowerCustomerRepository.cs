using CargowiseLibrary.UniversalShipment;
using DocumentFormat.OpenXml.Spreadsheet;
using LogisticalApi.Dtos;
using LogisticalApi.Models.CargowiseData;
using MongoDB.Bson;
using MongoDB.Driver;

namespace LogisticalApi.Repositories.MongoDb
{
    public class ControlTowerCustomerRepository
    {
        private readonly IMongoCollection<CargowiseUniversalShipment> _universalShipmentCollection;

        public ControlTowerCustomerRepository(IMongoCollection<CargowiseUniversalShipment> universalShipmentCollection)
        {
            this._universalShipmentCollection = universalShipmentCollection;
        }


        public async Task<OverallCustomer> GetOverallCustomer(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter, string currencyCode, string countryCode)
        {

            ControlTowerParameter parameter = new ControlTowerParameter(controlTowerFilter, performanceFilter, countryCode, currencyCode);
            OverallCustListRevGpAggregationQuery revGp = new OverallCustListRevGpAggregationQuery(parameter);

            var listqueue = await _universalShipmentCollection.AggregateAsync<BsonDocument>(revGp.BuildQuery());

            List<ItemListOrgChargeDto> listItemOrgCharge = new List<ItemListOrgChargeDto>();
            var overAllShipment = new CustOverallOrgShipmentDto();
            var overallRev = new CustOverallOrgRevGpDto();

            await listqueue.ForEachAsync(result =>
            {
                var doc = result.AsBsonDocument;
                var currentDoc = doc.GetValue("Current", null);
                var prevDoc = doc.GetValue("Previous", null);
                if (currentDoc != null)
                {
                    double revenue = 0.0;
                    double gp = 0.0;
                    int shipment = 0;
                    double volume = 0.0;
                    var listCurrent = currentDoc.AsBsonArray;
                    foreach (var item in listCurrent)
                    {
                        var unitVol = string.Empty;
                        ItemListOrgChargeDto itemList = new ItemListOrgChargeDto();
                        var itemDoc = item.AsBsonDocument;
                        var period = itemDoc.GetValue("Period", "").AsString;
                        revenue = itemDoc.GetValue("Revenue", 0.0).AsDouble;
                        gp = itemDoc.GetValue("Gp", 0.0).AsDouble;
                        shipment = itemDoc.GetValue("Shipment", 0.0).AsInt32;
                        volume = itemDoc.GetValue("Volume", 0.0).AsDouble;
                        var debtor = itemDoc.GetValue("Debtor", "").AsBsonArray;


                        var volumeUnit = "";
                        var unitVolume = itemDoc.GetValue("VolumeUnit", "").AsBsonDocument;

                        if (unitVolume != null)
                        {
                            volumeUnit = unitVolume.GetValue("Code", "").AsString;
                        }
                        PeriodCharge periodCharge = new PeriodCharge(period, revenue, gp, volume, shipment, volumeUnit);
                        itemList.Currency = currencyCode;

                        var debtorName = "";
                        if (debtor != null && debtor.Count > 0)
                        {
                            debtorName = debtor.Select(x => x.AsString).FirstOrDefault();
                        }

                        itemList.Name = debtorName;
                        itemList.Current = periodCharge;
                        ChangesPeriod changesPeriod = new ChangesPeriod();
                        changesPeriod.Shipment = new ChangesPercentage();
                        changesPeriod.Revenue = new ChangesPercentage();
                        changesPeriod.Volume = new ChangesPercentage();
                        changesPeriod.Gp = new ChangesPercentage();

                        itemList.Changes = changesPeriod;
                        listItemOrgCharge.Add(itemList);
                    }
                }

                if (prevDoc != null)
                {
                    double revenue = 0;
                    double gp = 0.0;
                    int shipment = 0;
                    double volume = 0.0;
                    var listCurrent = prevDoc.AsBsonArray;
                    foreach (var item in listCurrent)
                    {
                        var unitVol = string.Empty;
                        ItemListOrgChargeDto itemList = new ItemListOrgChargeDto();
                        var itemDoc = item.AsBsonDocument;
                        var period = itemDoc.GetValue("Period", "").AsString;
                        revenue = itemDoc.GetValue("Revenue", 0.0).AsDouble;
                        gp = itemDoc.GetValue("Gp", 0.0).AsDouble;
                        shipment = itemDoc.GetValue("Shipment", 0.0).AsInt32;
                        volume = itemDoc.GetValue("Volume", 0.0).AsDouble;

                        var debtor = itemDoc.GetValue("Debtor", "").AsBsonArray;
                        var volumeUnit = "";
                        var unitvolume = itemDoc.GetValue("VolumeUnit", "").AsBsonDocument;
                        if (unitvolume != null)
                        {
                            volumeUnit = unitvolume.GetValue("Code", "").AsString;
                        }

                        PeriodCharge periodCharge = new PeriodCharge(period, revenue, gp, volume, shipment, volumeUnit);
                        var debtorName = "";
                        if (debtor != null && debtor.Count > 0)
                        {
                            debtorName = debtor.Select(x => x.AsString).FirstOrDefault();
                        }

                        int index = listItemOrgCharge.FindIndex(x => x.Name.Equals(debtorName));
                        if (index > -1)
                        {
                            var itemObj = listItemOrgCharge.ElementAt(index);
                            itemObj.Previous = periodCharge;
                        }


                    }
                }

            });

            List<CustomerOverallDto> listCustomerOverallDto = new List<CustomerOverallDto>();

            OverallCustomer overallCustomer = new OverallCustomer();

            /*
            await results.ForEachAsync(result =>
            {
                var itemDoc = result.AsBsonDocument;
                var current = itemDoc.GetValue("Current", null);
                if (current != null)
                {
                    List<CustomerChargeLine> listCurrentCharge = new List<CustomerChargeLine>();
                    var shipment = 0;
                    var volume = 0.0;
                    var volumeUnit = string.Empty;
                    var currentDoc = current.AsBsonDocument;
                    var list = currentDoc.GetValue("List", null).AsBsonArray;
                    foreach (var item in list)
                    {
                        var doc = item.AsBsonDocument;
                        var cVolume = doc.GetValue("Volume", 0.0).AsDouble;
                        var cVolumeUnit = doc.GetValue("VolumeUnit", "").AsString;

                        volumeUnit = cVolumeUnit;
                        shipment += 1;
                        volume += cVolume;

                        var cChargeLines = doc.GetValue("ChargeLineCollection", null).AsBsonArray;
                        if (cChargeLines != null)
                        {
                            foreach (var chargeItem in cChargeLines)
                            {
                                var chargeDoc = chargeItem.AsBsonDocument;
                                var debtorDoc = chargeDoc.GetValue("Debtor", null);
                                var debtorKey = string.Empty;
                                if (debtorDoc != null)
                                {
                                    var debtor = debtorDoc.AsBsonDocument;
                                     debtorKey = debtor.GetValue("Key", null).AsString;
                                }
                                if(string.IsNullOrEmpty(debtorKey)) debtorKey = "undefined";

                                var sellLocalAmount = chargeDoc.GetValue("SellLocalAmount", null).AsString;
                                var costLocalAmount = chargeDoc.GetValue("CostLocalAmount", null).AsString;
                                var index = listCurrentCharge.FindIndex(x => x.Key.Equals(debtorKey));
                                if (index > -1)
                                {
                                    var obj = listCurrentCharge.ElementAt(index);
                                    if (obj != null)
                                    {
                                        double sellLocal = Double.Parse(sellLocalAmount);
                                        double costLocal = Double.Parse(costLocalAmount);
                                        double gp = sellLocal - costLocal;
                                        obj.SellLocalAmount += sellLocal;
                                        obj.CostLocalAmount += costLocal;
                                        obj.Gp += gp;
                                    }
                                }
                                else
                                {
                                    listCurrentCharge.Add(new CustomerChargeLine
                                    {
                                        Key = debtorKey,
                                        SellLocalAmount = Double.Parse(sellLocalAmount),
                                        CostLocalAmount = Double.Parse(costLocalAmount),
                                        Shipment = 1
                                    });
                                }
                            }
                        }
                    }

                }
                // var orgName = string.Empty;
                // var currencyCode = string.Empty;

                // var org = itemDoc.GetValue("Org", null);
                // if (org != null) orgName = org.AsString;

                // var currency = itemDoc.GetValue("Currency", null);
                // if (currency != null) currencyCode = currency.AsString;

                // var current = itemDoc.GetValue("Current", null);
                // var currentRev = 0.0;
                // var currentGp = 0.0;
                // var currentVol = 0.0;
                // var currentShipment = 0;
                // var currentPeriod = string.Empty;
                // var currentVolUnit = string.Empty;
                // if (current != null)
                // {
                //     var doc = current.AsBsonDocument;
                //     var period = doc.GetValue("Period", null);
                //     if (period != null) currentPeriod = period.AsString;

                //     var rev = doc.GetValue("Revenue", null);
                //     if (rev != null) currentRev = rev.AsDouble;

                //     var gepe = doc.GetValue("Gp", null);
                //     if (gepe != null) currentGp = gepe.AsDouble;

                //     var vol = doc.GetValue("Volume", null);
                //     if (vol != null) currentVol = vol.AsDouble;

                //     var ship = doc.GetValue("Shipment", null);
                //     if (ship != null) currentShipment = ship.AsInt32;

                //     var volUnit = doc.GetValue("VolumeUnit", null);
                //     if (volUnit != null) currentVolUnit = volUnit.AsString;

                // }

                // var prevDoc = itemDoc.GetValue("Previous", null);
                // var prevRev = 0.0;
                // var prevGp = 0.0;
                // var prevVol = 0.0;
                // var prevShipment = 0;
                // var prevPeriod = string.Empty;
                // var prevVolUnit = string.Empty;

                // if (prevDoc != null)
                // {
                //     var doc = prevDoc.AsBsonDocument;
                //     var period = doc.GetValue("Period", null);
                //     if (period != null) prevPeriod = period.AsString;

                //     var rev = doc.GetValue("Revenue", null);
                //     if (rev != null) prevRev = rev.AsDouble;

                //     var gepe = doc.GetValue("Gp", null);
                //     if (gepe != null) prevGp = gepe.AsDouble;

                //     var vol = doc.GetValue("Volume", null);
                //     if (vol != null) prevVol = vol.AsDouble;

                //     var ship = doc.GetValue("Shipment", null);
                //     if (ship != null) prevShipment = ship.AsInt32;

                //     var volUnit = doc.GetValue("VolumeUnit", null);
                //     if (volUnit != null) prevVolUnit = volUnit.AsString;

                // }

                // var shipValue = 0;
                // var shipPercent = 0.0;
                // var revValue = 0.0;
                // var revPercent = 0.0;
                // var gpValue = 0.0;
                // var gpPercent = 0.0;
                // var volValue = 0.0;
                // var volPercent = 0.0;

                // var change = itemDoc.GetValue("Changes", null);
                // if (change != null)
                // {
                //     var changeDoc = change.AsBsonDocument;
                //     var shipmentDoc = changeDoc.GetValue("Shipment", null);
                //     if (shipmentDoc != null)
                //     {
                //         var shipDoc = shipmentDoc.AsBsonDocument;
                //         shipValue = shipDoc.GetValue("Value", 0).AsInt32;
                //         shipPercent = Math.Round(shipDoc.GetValue("Percent", 0).AsDouble, 2);
                //     }

                //     var revDoc = changeDoc.GetValue("Revenue", null);
                //     if (revDoc != null)
                //     {
                //         var revenueDoc = revDoc.AsBsonDocument;
                //         revValue = revenueDoc.GetValue("Value", 0.0).AsDouble;
                //         revPercent = Math.Round(revenueDoc.GetValue("Percent", 0.0).AsDouble, 2);
                //     }

                //     var grossprofit = changeDoc.GetValue("Gp", null);
                //     if (grossprofit != null)
                //     {
                //         var gpDoc = grossprofit.AsBsonDocument;
                //         gpValue = gpDoc.GetValue("Value", 0.0).AsDouble;
                //         gpPercent = Math.Round(gpDoc.GetValue("Percent", 0.0).AsDouble, 2);
                //     }

                //     var volumeDoc = changeDoc.GetValue("Volume", null);

                //     if (volumeDoc != null)
                //     {
                //         var volDoc = volumeDoc.AsBsonDocument;
                //         volValue = volDoc.GetValue("Value", 0.0).AsDouble;
                //         volPercent = Math.Round(volDoc.GetValue("Percent", 0.0).AsDouble, 2);
                //     }
                // }

                // var ovRevPercentage = 0.0;
                // var ovGpPercentage = 0.0;
                // var ovVolumePercentage = 0.0;
                // var avgPerShipment = 0.0;

                // ItemListOrgChargeDto itemOrgCharge = new ItemListOrgChargeDto();
                // itemOrgCharge.Currency = currencyCode;
                // itemOrgCharge.Name = orgName;
                // itemOrgCharge.RevenuePercentage = ovRevPercentage;
                // itemOrgCharge.GpPercentage = ovGpPercentage;
                // itemOrgCharge.VolumePercentage = ovVolumePercentage;
                // itemOrgCharge.AvgPerShipment = avgPerShipment;
                // itemOrgCharge.Current = new PeriodCharge(currentPeriod, currentRev, currentGp, currentVol, currentShipment,currentVolUnit);
                // itemOrgCharge.Previous = new PeriodCharge(prevPeriod, prevRev, prevGp, prevVol, prevShipment,prevVolUnit);
                // itemOrgCharge.Changes = new ChangesPeriod
                // {
                //     Shipment = new ChangesPercentage(shipValue, shipPercent),
                //     Revenue = new ChangesPercentage(revValue, revPercent),
                //     Gp = new ChangesPercentage(gpValue, gpPercent),
                //     Volume = new ChangesPercentage(volValue, volPercent)
                // };

                // listItemOrgCharge.Add(itemOrgCharge);

            });
            **/
            var currentTotalVolume = 0.0;
            var currentTotalRevenue = 0.0;
            var currentTotalGp = 0.0;
            var prevTotalVolume = 0.0;
            var prevTotalRevenue = 0.0;
            var prevTotalGp = 0.0;
            var changesTotalVolume = 0.0;
            var changesTotalRevenue = 0.0;
            var changesTotalGp = 0.0;

            if (listItemOrgCharge.Count > 0)
            {
                var shipment = listItemOrgCharge.Where(x => x.Current != null).Select(x => x.Current.shipment).Sum();
                var prevShipment = listItemOrgCharge.Where(x => x.Previous != null).Select(x => x.Previous.shipment).Sum();
                var revenue = listItemOrgCharge.Where(x => x.Current != null).Select(x => x.Current.Revenue).Sum();
                var gp = listItemOrgCharge.Where(x => x.Current != null).Select(x => x.Current.Gp).Sum();
                var volume = listItemOrgCharge.Where(x => x.Current != null).Select(x => x.Current.volume).Sum();

                prevTotalVolume = listItemOrgCharge.Where(x => x.Previous != null).Select(x => x.Previous.volume).Sum();
                prevTotalRevenue = listItemOrgCharge.Where(x => x.Previous != null).Select(x => x.Previous.Revenue).Sum();
                prevTotalGp = listItemOrgCharge.Where(x => x.Previous != null).Select(x => x.Previous.Gp).Sum();

                var shipChanges = shipment - prevShipment;
                overAllShipment.Current = new OverallShipment("Current", shipment);
                overAllShipment.Changes = new OverallShipment("Changes", shipChanges);

                currentTotalVolume = volume;
                currentTotalRevenue = revenue;
                currentTotalGp = gp;
                var currentVolUnit = listItemOrgCharge.Where(x => x.Current != null).Select(x => x.Current.VolumeUnit).FirstOrDefault();
                changesTotalVolume = currentTotalVolume - prevTotalVolume;
                changesTotalRevenue = currentTotalRevenue - prevTotalRevenue;
                changesTotalGp = currentTotalGp - prevTotalGp;

                overallRev.Current = new OverallRevGp("Current", currentTotalRevenue, currentTotalGp, currentTotalVolume);
                overallRev.VolumeUnit = currentVolUnit != null ? currentVolUnit : "";
                overallRev.Previous = new OverallRevGp("Previous", prevTotalRevenue, prevTotalGp, prevTotalVolume);
                overallRev.Changes = new OverallRevGp("Changes", changesTotalRevenue, changesTotalGp, changesTotalVolume);
                overallRev.Currency = currencyCode;
            }

            var totalShipment = overAllShipment.Current != null ? overAllShipment.Current.TotalShipment : 0;

            listItemOrgCharge.ForEach(x =>
            {
                var percent = 0.0; var revPercent = 0.0; var gpPercent = 0.0; var volPercent = 0.0;
                if (totalShipment > 0) percent = (x.Current.shipment / (double)totalShipment) * 100;
                if (currentTotalRevenue > 0) revPercent = (x.Current.Revenue / (double)currentTotalRevenue) * 100;
                if (currentTotalGp > 0) gpPercent = (x.Current.Gp / (double)currentTotalRevenue) * 100;
                if (currentTotalVolume > 0) volPercent = (x.Current.volume / (double)currentTotalVolume) * 100;
                // if (totalShipment > 0)
                // {

                //     if (x.Current.shipment > totalShipment) percent = 100.00;
                // }
                // else
                // {
                //     percent = (x.Current.shipment / (double)totalShipment) * 100;
                // }

                // if (currentTotalRevenue <= 0)
                // {
                //     if (x.Current.Revenue > currentTotalRevenue) revPercent = 100.00;
                // }
                // else
                // {
                //     revPercent = (x.Current.Revenue / (double)currentTotalRevenue) * 100;
                // }

                // if (currentTotalGp <= 0)
                // {
                //     if (x.Current.Gp > currentTotalGp) gpPercent = 100.00;
                // }
                // else
                // {
                //     gpPercent = (x.Current.Gp / (double)currentTotalGp) * 100;
                // }

                // if (currentTotalVolume <= 0)
                // {
                //     if (x.Current.volume > currentTotalVolume) volPercent = 100.00;
                // }
                // else
                // {
                //     volPercent = (x.Current.volume / (double)currentTotalVolume) * 100;
                // }

                var avgShipment = x.Current.Gp / x.Current.shipment;

                var changesShipmentVal = 0;
                var changesShipmentPercent = 0.0;
                var changesRevVal = 0.0;
                var changesRevPercent = 0.0;
                var changesGpVal = 0.0;
                var changesGpPercent = 0.0;
                var changesVolVal = 0.0;
                var changesVolPercent = 0.0;

                if (x.Current != null)
                {
                    var shipmentPrevVal = x.Previous != null ? x.Previous.shipment : 0;
                    changesShipmentVal = x.Current.shipment - shipmentPrevVal;
                    if (shipmentPrevVal <= 0)
                        changesShipmentPercent = 0.0;
                    else
                        changesShipmentPercent = (changesShipmentVal / shipmentPrevVal) * 100;

                    x.Changes.Shipment.Value = changesShipmentVal;
                    x.Changes.Shipment.Percent = changesShipmentPercent;

                    var revPrevVal = x.Previous != null ? x.Previous.Revenue : 0.0;
                    changesRevVal = x.Current.Revenue - revPrevVal;
                    if (revPrevVal <= 0)
                        changesRevPercent = 0.0;
                    else
                        changesRevPercent = (changesRevVal / revPrevVal) * 100;

                    x.Changes.Revenue.Value = changesRevVal;
                    x.Changes.Revenue.Percent = changesRevPercent;

                    var gpPrevVal = x.Previous != null ? x.Previous.Gp : 0.0;
                    changesGpVal = x.Current.Gp - gpPrevVal;
                    if (gpPrevVal <= 0)
                        changesGpPercent = 0.0;
                    else
                        changesGpPercent = (changesGpVal / gpPrevVal) * 100;

                    x.Changes.Gp.Value = changesGpVal;
                    x.Changes.Gp.Percent = changesGpPercent;

                    var volPrevVal = x.Previous != null ? x.Previous.volume : 0.0;
                    changesVolVal = x.Current.volume - volPrevVal;
                    if (volPrevVal <= 0)
                        changesVolPercent = 0.0;
                    else
                        changesVolPercent = (changesVolVal / volPrevVal) * 100;

                    x.Changes.Volume.Value = changesVolVal;
                    x.Changes.Volume.Percent = changesVolPercent;

                }

                // var changesPeriod = new ChangesPeriod();
                // changesPeriod.Shipment = new ChangesPercentage(changesShipmentVal,changesShipmentPercent);
                // changesPeriod.Gp = new ChangesPercentage(changesGpVal,changesGpPercent);
                // changesPeriod.Revenue = new ChangesPercentage(changesRevVal,changesRevPercent);
                // changesPeriod.Volume = new ChangesPercentage(changesVolVal,changesVolPercent);

                // x.Changes = changesPeriod;

                x.ShipmentPercentage = percent;
                x.RevenuePercentage = revPercent;
                x.GpPercentage = gpPercent;
                x.VolumePercentage = volPercent;
                x.AvgPerShipment = avgShipment;

            });

            List<ItemListOrgChargeDto> sortedListOrg =
            controlTowerFilter?.DataCategory switch
            {
                { Shipments: true } => listItemOrgCharge.OrderByDescending(x => x.Current.shipment).ToList(),
                { Revenue: true } => listItemOrgCharge.OrderByDescending(x => x.Current.Revenue).ToList(),
                { Volume: true } => listItemOrgCharge.OrderByDescending(x => x.Current.volume).ToList(),
                { GrossProfit: true } => listItemOrgCharge.OrderByDescending(x => x.Current.Gp).ToList(),
                _ => listItemOrgCharge
            };

            listItemOrgCharge.OrderByDescending(x => x.Current.volume).ToList();
            overallCustomer.Charge = overallRev;
            overallCustomer.Shipment = overAllShipment;
            overallCustomer.ListOrganization = sortedListOrg;

            return overallCustomer;
        }


        public async Task<OrgHistorySplitDto> GetOrgHistorySplit(ControlTowerFilterDto? controlTowerFilter, DateType dateType, string start, string end, string companyName, string countryCode, string currencyCode)
        {
            List<BsonDocument> pipeline = new List<BsonDocument>();

            OrgHistorySplitShipVolAggregationQuery query = new OrgHistorySplitShipVolAggregationQuery(controlTowerFilter, dateType, countryCode, start, end, companyName, currencyCode);
            pipeline = query.BuildQuery();

            var results = await _universalShipmentCollection.AggregateAsync<BsonDocument>(pipeline);
            OrgHistorySplitDto orgHistorySplitDto = null;

            await results.ForEachAsync(result =>
             {
                 orgHistorySplitDto = new OrgHistorySplitDto();
                 var document = result.AsBsonDocument;

                 int currentShipment = 0;
                 double currentRev = 0.0;
                 double currentGp = 0.0;
                 double currentVolume = 0.0;
                 var current = document.GetValue("Current", null);
                 if (current == null)
                 {
                     OrgHistoryItemDto currentHistory = new OrgHistoryItemDto();
                     currentHistory.Local = new OrgHistorySplitItem("Current", "Local", 0, 0.0, 0.0, 0.0);
                     currentHistory.Nominator = new OrgHistorySplitItem("Current", "Nominator", 0, 0.0, 0.0, 0.0);
                     orgHistorySplitDto.Current = currentHistory;
                 }
                 else
                 {
                     OrgHistoryItemDto currentHistory = new OrgHistoryItemDto();
                     var currentDoc = current.AsBsonDocument;

                     var localDoc = currentDoc.GetValue("Local", null);
                     if (localDoc == null)
                         currentHistory.Local = new OrgHistorySplitItem("Current", "Local", 0, 0.0, 0.0, 0.0);
                     else
                     {
                         var local = localDoc.AsBsonDocument;
                         var shipment = local.GetValue("Shipment", 0).AsInt32;
                         var revenue = local.GetValue("Revenue", 0.0).AsDouble;
                         var gp = local.GetValue("Gp", 0.0).AsDouble;
                         var volume = local.GetValue("Volume", 0.0).AsDouble;
                         currentShipment = shipment;
                         currentRev = revenue;
                         currentVolume = volume;
                         currentGp = gp;
                         currentHistory.Local = new OrgHistorySplitItem("Current", "Local", shipment, revenue, volume, gp);
                     }


                     var nominatorDoc = currentDoc.GetValue("Nominator", null);
                     if (nominatorDoc == null)
                         currentHistory.Nominator = new OrgHistorySplitItem("Current", "Nominator", 0, 0.0, 0.0, 0.0);
                     else
                     {
                         var nominator = nominatorDoc.AsBsonDocument;
                         var shipment = nominator.GetValue("Shipment", 0).AsInt32;
                         var revenue = nominator.GetValue("Revenue", 0.0).AsDouble;
                         var gp = nominator.GetValue("Gp", 0.0).AsDouble;
                         var volume = nominator.GetValue("Volume", 0.0).AsDouble;
                         currentShipment += shipment;
                         currentRev += revenue;
                         currentVolume += volume;
                         currentGp += gp;

                         currentHistory.Nominator = new OrgHistorySplitItem("Current", "Nominator", shipment, revenue, volume, gp);
                     }

                     orgHistorySplitDto.Current = currentHistory;
                 }


                 var previous = document.GetValue("Prev", null);
                 if (previous == null)
                 {
                     OrgHistoryItemDto prevHistory = new OrgHistoryItemDto();
                     prevHistory.Local = new OrgHistorySplitItem("Previous", "Local", 0, 0.0, 0.0, 0.0);
                     prevHistory.Nominator = new OrgHistorySplitItem("Previous", "Nominator", 0, 0.0, 0.0, 0.0);
                     orgHistorySplitDto.Previous = prevHistory;
                 }
                 else
                 {
                     OrgHistoryItemDto prevHistory = new OrgHistoryItemDto();
                     var previousDoc = previous.AsBsonDocument;
                     var localDoc = previousDoc.GetValue("Local", null);
                     if (localDoc == null)
                         prevHistory.Local = new OrgHistorySplitItem("Previous", "Local", 0, 0.0, 0.0, 0.0);
                     else
                     {
                         var local = localDoc.AsBsonDocument;
                         var shipment = local.GetValue("Shipment", 0).AsInt32;
                         var revenue = local.GetValue("Revenue", 0.0).AsDouble;
                         var gp = local.GetValue("Gp", 0.0).AsDouble;
                         var volume = local.GetValue("Volume", 0.0).AsDouble;
                         prevHistory.Local = new OrgHistorySplitItem("Previous", "Local", shipment, revenue, volume, gp);
                     }

                     var nominatorDoc = previousDoc.GetValue("Nominator", null);
                     if (nominatorDoc == null)
                         prevHistory.Nominator = new OrgHistorySplitItem("Previous", "Nominator", 0, 0.0, 0.0, 0.0);
                     else
                     {
                         var nominator = nominatorDoc.AsBsonDocument;
                         var shipment = nominator.GetValue("Shipment", 0).AsInt32;
                         var revenue = nominator.GetValue("Revenue", 0.0).AsDouble;
                         var gp = nominator.GetValue("Gp", 0.0).AsDouble;
                         var volume = nominator.GetValue("Volume", 0.0).AsDouble;
                         prevHistory.Nominator = new OrgHistorySplitItem("Previous", "Nominator", shipment, revenue, volume, gp);
                     }

                     orgHistorySplitDto.Previous = prevHistory;
                 }


                 var changes = document.GetValue("Changes", null);
                 if (changes == null)
                 {
                     OrgHistoryItemDto changeHistory = new OrgHistoryItemDto();
                     changeHistory.Local = new OrgHistorySplitItem("Changes", "Local", 0, 0.0, 0.0, 0.0);
                     changeHistory.Nominator = new OrgHistorySplitItem("Changes", "Nominator", 0, 0.0, 0.0, 0.0);
                     orgHistorySplitDto.Changes = changeHistory;
                 }
                 else
                 {
                     OrgHistoryItemDto changeHistory = new OrgHistoryItemDto();
                     var changesDoc = changes.AsBsonDocument;
                     var localDoc = changesDoc.GetValue("Local", null);
                     if (localDoc == null)
                         changeHistory.Local = new OrgHistorySplitItem("Changes", "Local", 0, 0.0, 0.0, 0.0);
                     else
                     {
                         var local = localDoc.AsBsonDocument;
                         var shipment = local.GetValue("Shipment", 0).AsInt32;
                         var revenue = local.GetValue("Revenue", 0.0).AsDouble;
                         var gp = local.GetValue("Gp", 0.0).AsDouble;
                         var volume = local.GetValue("Volume", 0.0).AsDouble;
                         changeHistory.Local = new OrgHistorySplitItem("Changes", "Local", shipment, revenue, volume, gp);
                     }

                     var nominatorDoc = changesDoc.GetValue("Nominator");
                     if (nominatorDoc == null)
                         changeHistory.Nominator = new OrgHistorySplitItem("Changes", "Nominator", 0, 0.0, 0.0, 0.0);
                     else
                     {
                         var nominator = nominatorDoc.AsBsonDocument;
                         var shipment = nominator.GetValue("Shipment", 0).AsInt32;
                         var revenue = nominator.GetValue("Revenue", 0.0).AsDouble;
                         var gp = nominator.GetValue("Gp", 0.0).AsDouble;
                         var volume = nominator.GetValue("Volume", 0.0).AsDouble;

                         changeHistory.Nominator = new OrgHistorySplitItem("Changes", "Nominator", shipment, revenue, volume, gp);
                     }

                     orgHistorySplitDto.Changes = changeHistory;

                 }

                 orgHistorySplitDto.OverallShipment = currentShipment;
                 orgHistorySplitDto.OverallRevenue = currentRev;
                 orgHistorySplitDto.OverallVolume = currentVolume;
                 orgHistorySplitDto.OverallGp = currentGp;
             });

            if (orgHistorySplitDto == null)
            {
                orgHistorySplitDto = new OrgHistorySplitDto();
                OrgHistoryItemDto currentHistory = new OrgHistoryItemDto();
                currentHistory.Local = new OrgHistorySplitItem("Current", "Local", 0, 0.0, 0.0, 0.0);
                currentHistory.Nominator = new OrgHistorySplitItem("Current", "Nominator", 0, 0.0, 0.0, 0.0);
                orgHistorySplitDto.Current = currentHistory;

                OrgHistoryItemDto prevHistory = new OrgHistoryItemDto();
                prevHistory.Local = new OrgHistorySplitItem("Previous", "Local", 0, 0.0, 0.0, 0.0);
                prevHistory.Nominator = new OrgHistorySplitItem("Previous", "Nominator", 0, 0.0, 0.0, 0.0);
                orgHistorySplitDto.Previous = prevHistory;

                OrgHistoryItemDto changesHistory = new OrgHistoryItemDto();
                changesHistory.Local = new OrgHistorySplitItem("Changes", "Local", 0, 0.0, 0.0, 0.0);
                changesHistory.Nominator = new OrgHistorySplitItem("Changes", "Nominator", 0, 0.0, 0.0, 0.0);
                orgHistorySplitDto.Changes = changesHistory;
            }

            return orgHistorySplitDto;
        }

        public async Task<OrgHistoryDevelopmentDto> GetCompanyHistoryDevelopment(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter, string companyName, string countryCode, string currency)
        {
            List<PeriodHistItem> listCurrent = new List<PeriodHistItem>();
            List<PeriodHistItem> listPrevious = new List<PeriodHistItem>();

            ControlTowerParameter parameter = new ControlTowerParameter(controlTowerFilter, performanceFilter, countryCode, currency);
            var pipeline = new OrgHistoryDevelopmentAggregationQuery(parameter, companyName);

            var results = await _universalShipmentCollection.AggregateAsync<BsonDocument>(pipeline.BuildQuery());
            OrgHistoryDevelopmentDto orgHistoryDevelopmentDto = new OrgHistoryDevelopmentDto();

            await results.ForEachAsync(result =>
             {
                 var document = result.AsBsonDocument;

                 var currentDoc = document.GetValue("Current", BsonNull.Value);
                 if (currentDoc != BsonNull.Value)
                 {
                     var currents = currentDoc.AsBsonArray;
                     foreach (var current in currents)
                     {
                         var currentItem = current.AsBsonDocument;
                         var period = currentItem.GetValue("Period", "").AsString;
                         var year = currentItem.GetValue("Year", 0).AsInt32;
                         var month = currentItem.GetValue("Month", 0).AsInt32;
                         var revenue = currentItem.GetValue("Revenue", 0.0).AsDouble;
                         var gp = currentItem.GetValue("Gp", 0.0).AsDouble;
                         var volume = currentItem.GetValue("Volume", 0.0).AsDouble;
                         var shipment = currentItem.GetValue("Shipment", 0).AsInt32;
                         var unitvolume = currentItem.GetValue("VolumeUnit", BsonNull.Value);
                         var unitcode = string.Empty;
                         if (unitvolume != BsonNull.Value)
                         {
                             var volumeDoc = unitvolume.AsBsonDocument;
                             unitcode = volumeDoc.GetValue("Code", "").AsString;

                         }

                         listCurrent.Add(new PeriodHistItem(period, $"{year}-{month}", Math.Round(revenue, 2), Math.Round(volume, 2), Math.Round(gp, 2), shipment));
                     }

                 }

                 var prevDoc = document.GetValue("Previous", BsonNull.Value);
                 if (prevDoc != BsonNull.Value)
                 {
                     var previous = prevDoc.AsBsonArray;
                     foreach (var prevItem in previous)
                     {
                         var item = prevItem.AsBsonDocument;
                         var period = item.GetValue("Period", "").AsString;
                         var year = item.GetValue("Year", 0).AsInt32;
                         var month = item.GetValue("Month", 0).AsInt32;
                         var revenue = item.GetValue("Revenue", 0.0).AsDouble;
                         var gp = item.GetValue("Gp", 0.0).AsDouble;
                         var volume = item.GetValue("Volume", 0.0).AsDouble;
                         var shipment = item.GetValue("Shipment", 0).AsInt32;
                         var unitvolume = item.GetValue("VolumeUnit", BsonNull.Value);
                         var unitcode = string.Empty;
                         if (unitvolume != BsonNull.Value)
                         {
                             var volumeDoc = unitvolume.AsBsonDocument;
                             unitcode = volumeDoc.GetValue("Code", "").AsString;

                         }

                         listPrevious.Add(new PeriodHistItem(period, $"{year}-{month}", Math.Round(revenue, 2), Math.Round(volume, 2), Math.Round(gp, 2), shipment));
                     }

                 }

                 orgHistoryDevelopmentDto.Currents = listCurrent;
                 orgHistoryDevelopmentDto.Previous = listPrevious;

             });


            orgHistoryDevelopmentDto.Name = companyName;
            orgHistoryDevelopmentDto.AvgCurrentGp = listCurrent.Count > 0 ? Math.Round(listCurrent.Average(x => x.Gp), 2) : 0.0;
            orgHistoryDevelopmentDto.AvgCurrentRevenue = listCurrent.Count > 0 ? Math.Round(listCurrent.Average(x => x.Revenue), 2) : 0.0;
            orgHistoryDevelopmentDto.AvgCurrentVolume = listCurrent.Count > 0 ? Math.Round(listCurrent.Average(x => x.Volume), 2) : 0.0;
            orgHistoryDevelopmentDto.AvgCurrentShipment = listCurrent.Count > 0 ? Math.Round(listCurrent.Average(x => x.Shipment), 2) : 0.0;

            var gpChanges = listCurrent.Count > 0 ? (listCurrent.Sum(x => x.Gp) - listPrevious.Sum(x => x.Gp)) : 0.0;
            var revChanges = listCurrent.Count > 0 ? (listCurrent.Sum(x => x.Revenue) - listPrevious.Sum(x => x.Revenue)) : 0.0;
            var shipmentChanges = listCurrent.Count > 0 ? (listCurrent.Sum(x => x.Shipment) - listPrevious.Sum(x => x.Shipment)) : 0;
            var volChanges = listCurrent.Count > 0 ? (listCurrent.Sum(x => x.Volume) - listPrevious.Sum(x => x.Volume)) : 0.0; ;

            orgHistoryDevelopmentDto.Changes = new PeriodHistItem("Changes", "", Math.Round(revChanges, 2), Math.Round(volChanges, 2), Math.Round(gpChanges, 2), shipmentChanges);


            return orgHistoryDevelopmentDto;
        }

        public async Task<OrgHistorySplitDto> GetOrgHistorySplit(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter, string companyName, string countryCode, string currencyCode)
        {
            OrgHistorySplitDto orgHistorySplitDto = new OrgHistorySplitDto();
            ControlTowerParameter parameter = new ControlTowerParameter(controlTowerFilter,performanceFilter,countryCode,currencyCode);
            var pipeline = new OrgHistorySplitAggregationQuery(parameter, companyName);

            orgHistorySplitDto.Current = new OrgHistoryItemDto{
                Local = new OrgHistorySplitItem("Current", "Local", 0, 0.0, 0.0, 0.0),
                Nominator = new OrgHistorySplitItem("Current", "Nominator", 0, 0.0, 0.0, 0.0)
            };

            orgHistorySplitDto.Previous = new OrgHistoryItemDto{
                Local = new OrgHistorySplitItem("Previous", "Local", 0, 0.0, 0.0, 0.0),
                Nominator = new OrgHistorySplitItem("Previous", "Nominator", 0, 0.0, 0.0, 0.0)
            };

            orgHistorySplitDto.Changes = new OrgHistoryItemDto{
                Local = new OrgHistorySplitItem("Changes", "Local", 0, 0.0, 0.0, 0.0),
                Nominator = new OrgHistorySplitItem("Changes", "Nominator", 0, 0.0, 0.0, 0.0)
            };

            var results = await _universalShipmentCollection.AggregateAsync<BsonDocument>(pipeline.BuildQuery());

            await results.ForEachAsync(result =>
            {
                var itemDocument = result.AsBsonDocument;
                var currentDoc = itemDocument.GetValue("Current", BsonNull.Value);
                if (currentDoc != BsonNull.Value)
                {
                    var currents = currentDoc.AsBsonArray;
                    foreach (var current in currents)
                    {
                        var currentItem = current.AsBsonDocument;
                        var period = currentItem.GetValue("Period", "").AsString;
                        var status = currentItem.GetValue("Status", string.Empty).AsString;

                        var revenue = currentItem.GetValue("Revenue", 0.0).AsDouble;
                        var gp = currentItem.GetValue("Gp", 0.0).AsDouble;
                        var volume = currentItem.GetValue("Volume", 0.0).AsDouble;
                        var shipment = currentItem.GetValue("Shipment", 0).AsInt32;
                        if (status.ToLower().Equals("local"))
                        {
                            orgHistorySplitDto.Current.Local = new OrgHistorySplitItem("Current", "Local", shipment,Math.Round(revenue,2),Math.Round(volume,2),Math.Round(gp,2));
                        }
                        else if (status.ToLower() == "nominator")
                        {
                            orgHistorySplitDto.Current.Nominator = new OrgHistorySplitItem("Current", "Nominator", shipment, Math.Round(revenue,2),Math.Round(volume,2),Math.Round(gp,2));
                        }
                    }
                }

                var previousDoc = itemDocument.GetValue("Previous", BsonNull.Value);
                if (previousDoc != BsonNull.Value)
                {
                    var previous = previousDoc.AsBsonArray;
                    foreach (var prev in previous)
                    {
                        var prevItem = prev.AsBsonDocument;
                        var period = prevItem.GetValue("Period", "").AsString;
                        var status = prevItem.GetValue("Status", string.Empty).AsString;

                        var revenue = prevItem.GetValue("Revenue", 0.0).AsDouble;
                        var gp = prevItem.GetValue("Gp", 0.0).AsDouble;
                        var volume = prevItem.GetValue("Volume", 0.0).AsDouble;
                        var shipment = prevItem.GetValue("Shipment", 0).AsInt32;
                        if (status.ToLower().Equals("local"))
                        {
                            orgHistorySplitDto.Previous.Local = new OrgHistorySplitItem("Current", "Local", shipment, Math.Round(revenue,2),Math.Round(volume,2),Math.Round(gp,2));
                        }
                        else if (status.ToLower() == "nominator")
                        {
                            orgHistorySplitDto.Previous.Nominator = new OrgHistorySplitItem("Current", "Nominator", shipment, Math.Round(revenue,2),Math.Round(volume,2),Math.Round(gp,2));
                        }
                    }
                }
                
            });

            var ovShipment = orgHistorySplitDto.Current.Local.Shipment + orgHistorySplitDto.Previous.Nominator.Shipment;
            var ovRevenue = orgHistorySplitDto.Current.Local.Revenue + orgHistorySplitDto.Previous.Nominator.Revenue;
            var ovVolume = orgHistorySplitDto.Current.Local.Volume + orgHistorySplitDto.Previous.Nominator.Volume;
            var ovGp = orgHistorySplitDto.Current.Local.Gp + orgHistorySplitDto.Previous.Nominator.Gp;

            orgHistorySplitDto.OverallShipment = ovShipment;
            orgHistorySplitDto.OverallRevenue = ovRevenue;
            orgHistorySplitDto.OverallVolume = ovVolume;
            orgHistorySplitDto.OverallGp = ovGp;

            var changesShipment = orgHistorySplitDto.Current.Local.Shipment - orgHistorySplitDto.Previous.Local.Shipment;
            var changesRevenue = orgHistorySplitDto.Current.Local.Revenue - orgHistorySplitDto.Previous.Local.Revenue;
            var changesVolume = orgHistorySplitDto.Current.Local.Volume - orgHistorySplitDto.Previous.Local.Volume;
            var changesGp = orgHistorySplitDto.Current.Local.Gp - orgHistorySplitDto.Previous.Local.Gp;

            var changesShipmentN = orgHistorySplitDto.Current.Nominator.Shipment - orgHistorySplitDto.Previous.Nominator.Shipment;
            var changesRevenueN = orgHistorySplitDto.Current.Nominator.Revenue - orgHistorySplitDto.Previous.Nominator.Revenue;
            var changesVolumeN = orgHistorySplitDto.Current.Nominator.Volume - orgHistorySplitDto.Previous.Nominator.Volume;
            var changesGpN = orgHistorySplitDto.Current.Nominator.Gp - orgHistorySplitDto.Previous.Nominator.Gp;

            orgHistorySplitDto.Changes.Local = new OrgHistorySplitItem("Changes", "Local", changesShipment, changesRevenue, changesVolume, changesGp);
            orgHistorySplitDto.Changes.Nominator = new OrgHistorySplitItem("Changes", "Nominator", changesShipmentN, changesRevenueN, changesVolumeN, changesGpN);

            return orgHistorySplitDto;
        }

        
    }
}
