using LogisticalApi.Models.CargowiseData;
using MongoDB.Bson;
using MongoDB.Driver;
using LogisticalApi.Dtos;
using CargowiseLibrary.UniversalShipment;
using LogisticalApi.Models.Settings;
using Microsoft.Extensions.Options;
using System.Collections;
using System.Globalization;
using LogisticalApi.Helpers;
using System.Drawing.Drawing2D;
using DocumentFormat.OpenXml.Vml;
using DocumentFormat.OpenXml.Office2013.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using System.Text;

namespace LogisticalApi.Aggregations.ControlTower
{
    public class TradeLaneAggregation
    {

        private readonly IMongoCollection<CargowiseUniversalShipment> _universalShipmentCollection;
        private const string _collectionName = "UniversalShipments";
        public TradeLaneAggregation(IMongoClient mongoClient, IOptions<AppSettings> appSettings)
        {
            IMongoDatabase database = mongoClient.GetDatabase(appSettings.Value.DbName);
            _universalShipmentCollection = database.GetCollection<CargowiseUniversalShipment>(_collectionName);
        }

        #region Table
        public async Task<List<CountryCTDTO>> GetCountry(ControlTowerFilterDto? controlTowerFilter, DateType dateType, string countryCode, string currencyCode, string start, string end)
        {
            var listCountryDTO = new List<CountryCTDTO>();

            try
            {
                var pipeline = ShipmentPreparationStages(controlTowerFilter, dateType, start, end, countryCode, currencyCode).Concat(CountryPortTableAggregationFilter(controlTowerFilter, Type.Country)).ToArray();
                
                var results = await _universalShipmentCollection.AggregateAsync<BsonDocument>(pipeline);

                await results.ForEachAsync(result =>
                {
                    CountryCTDTO countryDto = new CountryCTDTO();
                    countryDto.Name = result.Contains("_id") && !result["_id"].IsBsonNull
                        ? result["_id"].AsString
                        : "-";

                    countryDto.Current = new PeriodStatus(result.GetValue("CurrentShipment").AsDouble, result.GetValue("CurrentRevenue").AsDouble, result.GetValue("CurrentVolume").AsDouble, result.GetValue("CurrentGP").AsDouble);
                    countryDto.Previous = new PeriodStatus(result.GetValue("PreviousShipment").AsDouble, result.GetValue("PreviousRevenue").AsDouble, result.GetValue("PreviousVolume").AsDouble, result.GetValue("PreviousGP").AsDouble);

                    double changeShipment = result.GetValue("ShipmentDifference").AsDouble;
                    double changeRevenue = result.GetValue("RevenueDifference").AsDouble;
                    double changeVolume = result.GetValue("VolumeDifference").AsDouble;
                    double changeGp = result.GetValue("GrossProfitDifference").AsDouble;

                    double shipmentDifPercentage = countryDto.Previous.Shipment == 0 ? 0 : (changeShipment) * 100 / (countryDto.Previous.Shipment);
                    double revenueDifPercentage = countryDto.Previous.Revenue == 0 ? 0 : (changeRevenue) * 100 / (countryDto.Previous.Revenue);
                    double volumeDifPercentage = countryDto.Previous.Volume == 0 ? 0 : (changeVolume) * 100 / (countryDto.Previous.Volume);
                    double gpDifPercentage = countryDto.Previous.Gp == 0 ? 0 : (changeGp) * 100 / (countryDto.Previous.Gp);

                    countryDto.Changes = new ChangesDto(
                        new PercentageValue(changeShipment, shipmentDifPercentage), // Shipment
                        new PercentageValue(changeRevenue, revenueDifPercentage), // Revenue
                        new PercentageValue(changeVolume, volumeDifPercentage), // Volume
                        new PercentageValue(changeGp, gpDifPercentage) // GP
                    );

                    listCountryDTO.Add(countryDto);
                });
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("An error occurred while getting countries.", ex);
            }
            return listCountryDTO;
        }

        public async Task<List<PortCTDTO>> GetPort(ControlTowerFilterDto? controlTowerFilter, DateType dateType, string countryCode, string currencyCode, string start, string end)
        {
            var listPortDTO = new List<PortCTDTO>();

            try
            {
                var pipeline = ShipmentPreparationStages(controlTowerFilter, dateType, start, end, countryCode, currencyCode).Concat(CountryPortTableAggregationFilter(controlTowerFilter, Type.Port)).ToArray();

                var results = await _universalShipmentCollection.AggregateAsync<BsonDocument>(pipeline);

                await results.ForEachAsync(result =>
                {
                    string name = result.Contains("_id") && !result["_id"].IsBsonNull
                        ? result["_id"].AsString
                        : "-";

                    PortCTDTO portCTDTO = new PortCTDTO();
                    portCTDTO.Name = name;
                    portCTDTO.Current = new PeriodStatus(result.GetValue("CurrentShipment").AsDouble, result.GetValue("CurrentRevenue").AsDouble, result.GetValue("CurrentVolume").AsDouble, result.GetValue("CurrentGP").AsDouble);
                    portCTDTO.Previous = new PeriodStatus(result.GetValue("PreviousShipment").AsDouble, result.GetValue("PreviousRevenue").AsDouble, result.GetValue("PreviousVolume").AsDouble, result.GetValue("PreviousGP").AsDouble);

                    double changeShipment = result.GetValue("ShipmentDifference").AsDouble;
                    double changeRevenue = result.GetValue("RevenueDifference").AsDouble;
                    double changeVolume = result.GetValue("VolumeDifference").AsDouble;
                    double changeGp = result.GetValue("GrossProfitDifference").AsDouble;

                    double shipmentDifPercentage = portCTDTO.Previous.Shipment == 0 ? 0 : (changeShipment) * 100 / (portCTDTO.Previous.Shipment);
                    double revenueDifPercentage = portCTDTO.Previous.Revenue == 0 ? 0 : (changeRevenue) * 100 / (portCTDTO.Previous.Revenue);
                    double volumeDifPercentage = portCTDTO.Previous.Volume == 0 ? 0 : (changeVolume) * 100 / (portCTDTO.Previous.Volume);
                    double gpDifPercentage = portCTDTO.Previous.Gp == 0 ? 0 : (changeGp) * 100 / (portCTDTO.Previous.Gp);

                    portCTDTO.Changes = new ChangesDto(
                        new PercentageValue(changeShipment, shipmentDifPercentage), // Shipment
                        new PercentageValue(changeRevenue, revenueDifPercentage), // Revenue
                        new PercentageValue(changeVolume, volumeDifPercentage), // Volume
                        new PercentageValue(changeGp, gpDifPercentage) // GP
                    );

                    listPortDTO.Add(portCTDTO);
                });
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("An error occurred while getting ports.", ex);
            }
            return listPortDTO;
        }

        public async Task<List<LaneCTDTO>> GetLane(ControlTowerFilterDto? controlTowerFilter, DateType dateType, string countryCode, string currencyCode, string start, string end)
        {
            var listLaneDTO = new List<LaneCTDTO>();

            try
            {
                // Extra fields
                var extraElements = new BsonDocument[]
                {
                new BsonDocument(
                    "Shipment.ControllingAgent",
                    new BsonDocument(
                        "$arrayElemAt",
                        new BsonArray
                        {
                            new BsonDocument(
                                "$filter",
                                new BsonDocument
                                {
                                    { "input", "$Shipment.OrganizationAddressCollection" },
                                    { "as", "address" },
                                    { "cond", new BsonDocument("$and", new BsonArray { new BsonDocument("$eq", new BsonArray { "$$address.AddressType", "ControllingAgent" }) }) },
                                }
                            ),
                            0,
                        }
                    )
                ),
                new BsonDocument(
                    "Shipment.SendersLocalClient",
                    new BsonDocument(
                        "$arrayElemAt",
                        new BsonArray
                        {
                            new BsonDocument(
                                "$filter",
                                new BsonDocument
                                {
                                    { "input", "$Shipment.OrganizationAddressCollection" },
                                    { "as", "address" },
                                    { "cond", new BsonDocument("$and", new BsonArray { new BsonDocument("$eq", new BsonArray { "$$address.AddressType", "SendersLocalClient" }) }) },
                                }
                            ),
                            0,
                        }
                    )
                ),
                };

                var pipeline = ShipmentPreparationStages(controlTowerFilter, dateType, start, end, countryCode, currencyCode, extraElements).Concat(LanesTableAggregationFilter(controlTowerFilter)).ToArray();

                var results = await _universalShipmentCollection.AggregateAsync<BsonDocument>(pipeline);

                await results.ForEachAsync(result =>
                {
                    LaneCTDTO laneCTDTO = new LaneCTDTO();
                    laneCTDTO.Name = result.GetValue("_id").AsString;
                    laneCTDTO.Current = new PeriodStatus(result.GetValue("CurrentShipment").AsDouble, result.GetValue("CurrentRevenue").AsDouble, result.GetValue("CurrentVolume").AsDouble, result.GetValue("CurrentGP").AsDouble);
                    laneCTDTO.Previous = new PeriodStatus(result.GetValue("PreviousShipment").AsDouble, result.GetValue("PreviousRevenue").AsDouble, result.GetValue("PreviousVolume").AsDouble, result.GetValue("PreviousGP").AsDouble);

                    double changeShipment = result.GetValue("ShipmentDifference").AsDouble;
                    double changeRevenue = result.GetValue("RevenueDifference").AsDouble;
                    double changeVolume = result.GetValue("VolumeDifference").AsDouble;
                    double changeGp = result.GetValue("GrossProfitDifference").AsDouble;

                    double shipmentDifPercentage = laneCTDTO.Previous.Shipment == 0 ? 0 : (changeShipment) * 100 / (laneCTDTO.Previous.Shipment);
                    double revenueDifPercentage = laneCTDTO.Previous.Revenue == 0 ? 0 : (changeRevenue) * 100 / (laneCTDTO.Previous.Revenue);
                    double volumeDifPercentage = laneCTDTO.Previous.Volume == 0 ? 0 : (changeVolume) * 100 / (laneCTDTO.Previous.Volume);
                    double gpDifPercentage = laneCTDTO.Previous.Gp == 0 ? 0 : (changeGp) * 100 / (laneCTDTO.Previous.Gp);

                    laneCTDTO.Changes = new ChangesDto(
                        new PercentageValue(changeShipment, shipmentDifPercentage), // Shipment
                        new PercentageValue(changeRevenue, revenueDifPercentage), // Revenue
                        new PercentageValue(changeVolume, volumeDifPercentage), // Volume
                        new PercentageValue(changeGp, gpDifPercentage) // GP
                    );

                    listLaneDTO.Add(laneCTDTO);
                });
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("An error occurred while getting lanes.", ex);
            }
            return listLaneDTO;
        }
        #endregion

        public async Task<HistoryDevelopmentDto> GetHistoryDevelopmentByCountries(ControlTowerFilterDto? controlTowerFilter,
            DateType dateType, string countryName, string start, string end, string countryCode, string currencyCode
        )
        {
            HistoryDevelopmentDto historyDevelopmentDto = new HistoryDevelopmentDto();

            try
            {
                var pipeline = ShipmentPreparationStages(controlTowerFilter, dateType, start, end, countryCode, currencyCode).Concat(CountryPortHistoryDevelopmentAggregationFilter(Type.Country, countryName)).ToArray();

                var results = await _universalShipmentCollection.AggregateAsync<BsonDocument>(pipeline);

                await results.ForEachAsync(result =>
                {
                    historyDevelopmentDto = MapHistoryDevelopment(result);
                });
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("An error occurred while counting History Development by Countries.", ex);
            }
            return historyDevelopmentDto;
        }

        private HistoryDevelopmentDto MapHistoryDevelopment(BsonDocument result)
        {

            HistoryDevelopmentDto historyDevelopmentDto = new HistoryDevelopmentDto();

            var id = result.GetValue("_id", null);
            var data = result.GetValue("Data", null);
            ItemID itemID = new ItemID();
            var listCountryData = new List<ItemData>();

            if (id != null)
            {
                var item = id.AsBsonDocument;
                string name = item.Contains("Name") && !item["Name"].IsBsonNull
                    ? item["Name"].AsString
                    : "-"; 
                double avgCurrentRevenue = item.GetValue("avgCurrentRevenue", 0.0).AsDouble;
                double avgCurrentGp = item.GetValue("avgCurrentGp", 0.0).AsDouble;
                double avgCurrentShipment = item.GetValue("avgCurrentShipment", 0.0).AsDouble;
                double avgCurrentVolume = item.GetValue("avgCurrentVolume", 0.0).AsDouble;
                itemID.Name = name;
                itemID.AvgCurrentGp = avgCurrentGp;
                itemID.AvgCurrentRevenue = avgCurrentRevenue;
                itemID.AvgCurrentShipment = avgCurrentShipment;
                itemID.AvgCurrentVolume = avgCurrentVolume;
                itemID.AvgGpDiff = avgCurrentGp - item.GetValue("avgPreviousGp", 0.0).AsDouble;
                itemID.AvgRevenueDiff = avgCurrentRevenue - item.GetValue("avgPreviousRevenue", 0.0).AsDouble;
                itemID.AvgShipmentDiff = avgCurrentShipment - item.GetValue("avgPreviousShipment", 0.0).AsDouble;
                itemID.AvgVolumeDiff = avgCurrentVolume - item.GetValue("avgPreviousVolume", 0.0).AsDouble;
            }

            if (data != null)
            {
                var items = data.AsBsonArray;
                foreach (var item in items)
                {
                    ItemData countryData = new ItemData();

                    var element = item.AsBsonDocument;
                    var year = element.GetValue("Year", string.Empty).AsString;
                    var month = element.GetValue("Month", string.Empty).AsString;
                    var currentDoc = element.GetValue("Current", null);
                    var prevDoc = element.GetValue("Previous", null);

                    countryData.Year = year;
                    countryData.Month = month;

                    if (currentDoc != null)
                    {
                        var currentItem = currentDoc.AsBsonDocument;
                        var revenue = currentItem.GetValue("Revenue", 0.0).AsDouble;
                        var gp = currentItem.GetValue("Gp", 0.0).AsDouble;
                        var volume = currentItem.GetValue("Volume", 0.0).AsDouble;
                        var shipment = currentItem.GetValue("Shipment", 0.0).AsInt32;
                        var current = new ItemPeriod(shipment, revenue, volume, gp);
                        countryData.Current = current;
                    }

                    if (prevDoc != null)
                    {
                        var prevItem = prevDoc.AsBsonDocument;
                        var prevRevenue = prevItem.GetValue("Revenue", 0.0).AsDouble;
                        var prevGp = prevItem.GetValue("Gp", 0.0).AsDouble;
                        var prevVolume = prevItem.GetValue("Volume", 0.0).AsDouble;
                        var prevShipment = prevItem.GetValue("Shipment", 0.0).AsInt32;
                        var previous = new ItemPeriod(prevShipment, prevRevenue, prevVolume, prevGp);
                        countryData.Previous = previous;
                    }

                    listCountryData.Add(countryData);
                }
            }

            historyDevelopmentDto.ItemId = itemID;
            historyDevelopmentDto.Data = listCountryData;

            return historyDevelopmentDto;
        }

        public async Task<HistoryDevelopmentDto> GetHistoryDevelopmentByPort(ControlTowerFilterDto? controlTowerFilter,
            DateType dateType, string portName, string start, string end, string countryCode, string currencyCode
        )
        {
            HistoryDevelopmentDto historyDevelopmentDto = new HistoryDevelopmentDto();

            try
            {
                var pipeline = ShipmentPreparationStages(controlTowerFilter, dateType, start, end, countryCode, currencyCode).Concat(CountryPortHistoryDevelopmentAggregationFilter(Type.Port, portName)).ToArray();
                var results = await _universalShipmentCollection.AggregateAsync<BsonDocument>(pipeline);

                await results.ForEachAsync(result =>
                {
                    historyDevelopmentDto = MapHistoryDevelopment(result);
                });
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("An error occurred while counting History Development by Ports.", ex);
            }
            return historyDevelopmentDto;
        }

        public async Task<HistoryDevelopmentDto> GetHistoryDevelopmentByLane(ControlTowerFilterDto? controlTowerFilter,
            DateType dateType, string regionName, string start, string end, string countryCode, string currencyCode
        )
        {
            HistoryDevelopmentDto historyDevelopmentDto = new HistoryDevelopmentDto();

            try
            {
                var pipeline = ShipmentPreparationStages(controlTowerFilter, dateType, start, end, countryCode, currencyCode).Concat(LanesHistoryDevelopmentAggregationFilter(regionName)).ToArray();

                var results = await _universalShipmentCollection.AggregateAsync<BsonDocument>(pipeline);

                await results.ForEachAsync(result =>
                {
                    historyDevelopmentDto = MapHistoryDevelopment(result);
                });
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("An error occurred while counting History Development by Lanes.", ex);
            }
            return historyDevelopmentDto;
        }


        public async Task<TradeLanesCarrierDto> GetCarrierAggregation(
            ControlTowerFilterDto? controlTowerFilter,
            DateType dateType,
            string start,
            string end,
            string countryCode,
            string currencyCode
        )
        {
            // Parse the start and end dates
            DateTime startDate = DateTime.Parse(start).Date; // Set to start of the day (00:00)
            DateTime endDate = DateTime.Parse(end).Date.AddDays(1).AddTicks(-1); // Set to end of the day (23:59:59)
            DateTime prevStartDate = startDate.AddYears(-1);
            DateTime prevEndDate = endDate.AddYears(-1);

            TradeLanesCarrierDto tradeLanesCarrierDto = new TradeLanesCarrierDto();

            // Extra fields
            var extraElements = new BsonDocument[]
            {
                new BsonDocument("Shipment.TransportLegCollection", 1)
            };

            var pipeline = ShipmentPreparationStages(controlTowerFilter, dateType, start, end, countryCode, currencyCode, extraElements).Concat(CarrierAggregationFilter(controlTowerFilter)).ToArray();
            var json = pipeline.ToJson();

            try
            {
                var results = await _universalShipmentCollection.AggregateAsync<BsonDocument>(pipeline);

                await results.ForEachAsync(result =>
                {
                    // Extract top-level fields from the BSON document
                    var summaryValue = result.GetValue("Summary", null);
                    var summary = summaryValue?.AsBsonDocument;  // This will set 'summary' to null if 'summaryValue' is null

                    var queryResults = result.GetValue("QueryResults", null).AsBsonArray;

                    // Get summary data
                    if (summary != null)
                    {
                        tradeLanesCarrierDto.OverallShipment = summary.GetValue("OverallShipment", 0).AsInt32;
                        tradeLanesCarrierDto.OverallRevenue = summary.GetValue("OverallRevenue", 0.0).AsDecimal;
                        tradeLanesCarrierDto.OverallVolume = summary.GetValue("OverallVolume", 0.0).AsDecimal;
                        tradeLanesCarrierDto.OverallGP = summary.GetValue("OverallGP", 0.0).AsDecimal;

                        tradeLanesCarrierDto.LastShipment = summary.GetValue("PreviousShipment", 0).AsInt32;
                        tradeLanesCarrierDto.LastRevenue = summary.GetValue("PreviousRevenue", 0.0).AsDecimal;
                        tradeLanesCarrierDto.LastVolume = summary.GetValue("PreviousVolume", 0.0).AsDecimal;
                        tradeLanesCarrierDto.LastGP = summary.GetValue("PreviousGP", 0.0).AsDecimal;

                        tradeLanesCarrierDto.OverallShipmentDifference = summary.GetValue("OverallShipmentDifference", 0).AsInt32;
                        tradeLanesCarrierDto.OverallRevenueDifference = summary.GetValue("OverallRevenueDifference", 0.0).AsDecimal;
                        tradeLanesCarrierDto.OverallVolumeDifference = summary.GetValue("OverallVolumeDifference", 0.0).AsDecimal;
                        tradeLanesCarrierDto.OverallGPDifference = summary.GetValue("OverallGPDifference", 0.0).AsDecimal;
                    }

                    // Get query result
                    var max = 7;
                    QueryResultDto others = new QueryResultDto { Id = "OTHERS" };

                    for (int i = 0; i < queryResults.Count; i++)
                    {
                        BsonDocument res = queryResults[i].AsBsonDocument;

                        QueryResultDto queryResultDto = new QueryResultDto
                        {
                            Id = res.GetValue("_id", null).AsString,
                            TotalShipmentCurrentPeriod = res.GetValue("CurrentShipment", 0).AsInt32,
                            TotalVolumeCurrentPeriod = res.GetValue("CurrentVolume", 0.0M).AsDecimal,
                            TotalRevenueCurrentPeriod = res.GetValue("CurrentRevenue", 0.0M).AsDecimal,
                            TotalGPCurrentPeriod = res.GetValue("CurrentGP", 0.0M).AsDecimal,

                            TotalShipmentLastPeriod = res.GetValue("PreviousShipment", 0).AsInt32,
                            TotalVolumeLastPeriod = res.GetValue("PreviousVolume", 0.0M).AsDecimal,
                            TotalRevenueLastPeriod = res.GetValue("PreviousRevenue", 0.0M).AsDecimal,
                            TotalGPLastPeriod = res.GetValue("PreviousGP", 0.0M).AsDecimal,

                            PercentageShipmentCurrentPeriod = res.GetValue("percentageShipmentCurrentPeriod", 0.0M).AsDecimal,
                            PercentageGPCurrentPeriod = res.GetValue("percentageGPCurrentPeriod", 0.0M).AsDecimal,
                            PercentageVolumeCurrentPeriod = res.GetValue("percentageVolumeCurrentPeriod", 0.0M).AsDecimal,
                            PercentageRevenueCurrentPeriod = res.GetValue("percentageRevenueCurrentPeriod", 0.0M).AsDecimal
                        };

                        if (i < max)
                        {
                            // Add first max (7) records normally
                            tradeLanesCarrierDto.QueryResults.Add(queryResultDto);
                        }
                        else
                        {
                            // Aggregate values for "Others"
                            others.TotalShipmentCurrentPeriod += queryResultDto.TotalShipmentCurrentPeriod;
                            others.TotalVolumeCurrentPeriod += queryResultDto.TotalVolumeCurrentPeriod;
                            others.TotalRevenueCurrentPeriod += queryResultDto.TotalRevenueCurrentPeriod;
                            others.TotalGPCurrentPeriod += queryResultDto.TotalGPCurrentPeriod;

                            others.TotalShipmentLastPeriod += queryResultDto.TotalShipmentLastPeriod;
                            others.TotalVolumeLastPeriod += queryResultDto.TotalVolumeLastPeriod;
                            others.TotalRevenueLastPeriod += queryResultDto.TotalRevenueLastPeriod;
                            others.TotalGPLastPeriod += queryResultDto.TotalGPLastPeriod;

                            others.PercentageShipmentCurrentPeriod += queryResultDto.PercentageShipmentCurrentPeriod;
                            others.PercentageGPCurrentPeriod += queryResultDto.PercentageGPCurrentPeriod;
                            others.PercentageVolumeCurrentPeriod += queryResultDto.PercentageVolumeCurrentPeriod;
                            others.PercentageRevenueCurrentPeriod += queryResultDto.PercentageRevenueCurrentPeriod;
                        }
                    }

                    // Add "Others" category if there are more than max (7) entries
                    if (queryResults.Count > max)
                    {
                        tradeLanesCarrierDto.QueryResults.Add(others);
                    }
                });
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("An error occurred while counting Carrier.", ex);
            }
            return tradeLanesCarrierDto;
        }

        #region History Split
        public async Task<HistorySplitDto> GetHistorySplitByCountry(
            ControlTowerFilterDto? controlTowerFilter,
            DateType dateType,
            string countryName,
            string countryCode,
            string currencyCode,
            string start,
            string end
        )
        {
            HistorySplitDto historySplitDto = new HistorySplitDto();

            try
            {
                // Extra fields
                var extraElements = new BsonDocument[]
                {
                new BsonDocument(
                    "Shipment.ControllingAgent",
                    new BsonDocument(
                        "$arrayElemAt",
                        new BsonArray
                        {
                            new BsonDocument(
                                "$filter",
                                new BsonDocument
                                {
                                    { "input", "$Shipment.OrganizationAddressCollection" },
                                    { "as", "address" },
                                    { "cond", new BsonDocument("$and", new BsonArray { new BsonDocument("$eq", new BsonArray { "$$address.AddressType", "ControllingAgent" }) }) },
                                }
                            ),
                            0,
                        }
                    )
                ),
                new BsonDocument(
                    "Shipment.SendersLocalClient",
                    new BsonDocument(
                        "$arrayElemAt",
                        new BsonArray
                        {
                            new BsonDocument(
                                "$filter",
                                new BsonDocument
                                {
                                    { "input", "$Shipment.OrganizationAddressCollection" },
                                    { "as", "address" },
                                    { "cond", new BsonDocument("$and", new BsonArray { new BsonDocument("$eq", new BsonArray { "$$address.AddressType", "SendersLocalClient" }) }) },
                                }
                            ),
                            0,
                        }
                    )
                ),
                };

                var pipeline = ShipmentPreparationStages(controlTowerFilter, dateType, start, end, countryCode, currencyCode, extraElements)
                    .Concat(CountryPortHistorySplitAggregationFilter(Type.Country, countryName, countryCode))
                    .ToArray();

                var results = await _universalShipmentCollection.AggregateAsync<BsonDocument>(pipeline);

                await results.ForEachAsync(result =>
                {
                    historySplitDto = MapHistorySplit(result);
                });
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("An error occurred while getting history split by country.", ex);
            }

            return historySplitDto;
        }

        public async Task<HistorySplitDto> GetHistorySplitByPort(
            ControlTowerFilterDto? controlTowerFilter,
            DateType dateType,
            string portName,
            string countryCode,
            string currencyCode,
            string start,
            string end
        )
        {
            HistorySplitDto historySplitDto = new HistorySplitDto();

            try
            {
                var extraElements = new BsonDocument[]
                {
                new BsonDocument(
                    "Shipment.ControllingAgent",
                    new BsonDocument(
                        "$arrayElemAt",
                        new BsonArray
                        {
                            new BsonDocument(
                                "$filter",
                                new BsonDocument
                                {
                                    { "input", "$Shipment.OrganizationAddressCollection" },
                                    { "as", "address" },
                                    { "cond", new BsonDocument("$and", new BsonArray { new BsonDocument("$eq", new BsonArray { "$$address.AddressType", "ControllingAgent" }) }) },
                                }
                            ),
                            0,
                        }
                    )
                ),
                new BsonDocument(
                    "Shipment.SendersLocalClient",
                    new BsonDocument(
                        "$arrayElemAt",
                        new BsonArray
                        {
                            new BsonDocument(
                                "$filter",
                                new BsonDocument
                                {
                                    { "input", "$Shipment.OrganizationAddressCollection" },
                                    { "as", "address" },
                                    { "cond", new BsonDocument("$and", new BsonArray { new BsonDocument("$eq", new BsonArray { "$$address.AddressType", "SendersLocalClient" }) }) },
                                }
                            ),
                            0,
                        }
                    )
                ),
                };

                var pipeline = ShipmentPreparationStages(controlTowerFilter, dateType, start, end, countryCode, currencyCode, extraElements)
                    .Concat(CountryPortHistorySplitAggregationFilter(Type.Port, portName, countryCode))
                    .ToArray();

                var results = await _universalShipmentCollection.AggregateAsync<BsonDocument>(pipeline);

                await results.ForEachAsync(result =>
                {
                    historySplitDto = MapHistorySplit(result);
                });
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("An error occurred while getting history split by port.", ex);
            }

            return historySplitDto;
        }

        public async Task<HistorySplitDto> GetHistorySplitByLanes(
            ControlTowerFilterDto? controlTowerFilter,
            DateType dateType,
            string regionName,
            string countryCode,
            string currencyCode,
            string start,
            string end
        )
        {
            HistorySplitDto historySplitDto = new HistorySplitDto();

            try
            {
                var extraElements = new BsonDocument[]
                {
                new BsonDocument(
                    "Shipment.ControllingAgent",
                    new BsonDocument(
                        "$arrayElemAt",
                        new BsonArray
                        {
                            new BsonDocument(
                                "$filter",
                                new BsonDocument
                                {
                                    { "input", "$Shipment.OrganizationAddressCollection" },
                                    { "as", "address" },
                                    { "cond", new BsonDocument("$and", new BsonArray { new BsonDocument("$eq", new BsonArray { "$$address.AddressType", "ControllingAgent" }) }) },
                                }
                            ),
                            0,
                        }
                    )
                ),
                new BsonDocument(
                    "Shipment.SendersLocalClient",
                    new BsonDocument(
                        "$arrayElemAt",
                        new BsonArray
                        {
                            new BsonDocument(
                                "$filter",
                                new BsonDocument
                                {
                                    { "input", "$Shipment.OrganizationAddressCollection" },
                                    { "as", "address" },
                                    { "cond", new BsonDocument("$and", new BsonArray { new BsonDocument("$eq", new BsonArray { "$$address.AddressType", "SendersLocalClient" }) }) },
                                }
                            ),
                            0,
                        }
                    )
                ),
                };

                var pipeline = ShipmentPreparationStages(controlTowerFilter, dateType, start, end, countryCode, currencyCode, extraElements)
                    .Concat(LanesHistorySplitAggregationFilter(regionName, countryCode))
                    .ToArray();

                var results = await _universalShipmentCollection.AggregateAsync<BsonDocument>(pipeline);

                await results.ForEachAsync(result =>
                {
                    historySplitDto = MapHistorySplit(result);
                });
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("An error occurred while getting history split by port.", ex);
            }

            return historySplitDto;
        }

        private HistorySplitDto MapHistorySplit(BsonDocument result)
        {
            HistorySplitDto historySplitDto = new HistorySplitDto();

            // Map LastPeriod
            var previousPeriodDoc = result.GetValue("PreviousPeriod", null)?.AsBsonDocument;
            var previousPeriodLocalAgent = previousPeriodDoc?.GetValue("LocalAgent", null)?.AsBsonDocument;
            var lastPeriodNomination = previousPeriodDoc?.GetValue("Nomination", null)?.AsBsonDocument;

            if (previousPeriodLocalAgent != null)
            {
                historySplitDto.LastPeriod.LocalAgent = new PeriodData
                {
                    TotalShipment = previousPeriodLocalAgent.GetValue("TotalShipment", 0).ToInt32(),
                    TotalGP = previousPeriodLocalAgent.GetValue("TotalGP", 0).ToDecimal(),
                    TotalRevenue = previousPeriodLocalAgent.GetValue("TotalRevenue", 0).ToDecimal(),
                    TotalVolume = previousPeriodLocalAgent.GetValue("TotalVolume", 0).ToDecimal(),
                };
            }

            if (lastPeriodNomination != null)
            {
                historySplitDto.LastPeriod.Nomination = new PeriodData
                {
                    TotalShipment = lastPeriodNomination.GetValue("TotalShipment", 0).ToInt32(),
                    TotalGP = lastPeriodNomination.GetValue("TotalGP", 0).ToDecimal(),
                    TotalRevenue = lastPeriodNomination.GetValue("TotalRevenue", 0).ToDecimal(),
                    TotalVolume = lastPeriodNomination.GetValue("TotalVolume", 0).ToDecimal(),
                };
            }

            // Map CurrentPeriod
            var currentPeriodDoc = result.GetValue("CurrentPeriod", null)?.AsBsonDocument;
            var currentPeriodLocalAgent = currentPeriodDoc?.GetValue("LocalAgent", null)?.AsBsonDocument;
            var currentPeriodNomination = currentPeriodDoc?.GetValue("Nomination", null)?.AsBsonDocument;

            if (currentPeriodLocalAgent != null)
            {
                historySplitDto.CurrentPeriod.LocalAgent = new PeriodData
                {
                    TotalShipment = currentPeriodLocalAgent.GetValue("TotalShipment", 0).ToInt32(),
                    TotalGP = currentPeriodLocalAgent.GetValue("TotalGP", 0).ToDecimal(),
                    TotalRevenue = currentPeriodLocalAgent.GetValue("TotalRevenue", 0).ToDecimal(),
                    TotalVolume = currentPeriodLocalAgent.GetValue("TotalVolume", 0).ToDecimal(),
                };
            }

            if (currentPeriodNomination != null)
            {
                historySplitDto.CurrentPeriod.Nomination = new PeriodData
                {
                    TotalShipment = currentPeriodNomination.GetValue("TotalShipment", 0).ToInt32(),
                    TotalGP = currentPeriodNomination.GetValue("TotalGP", 0).ToDecimal(),
                    TotalRevenue = currentPeriodNomination.GetValue("TotalRevenue", 0).ToDecimal(),
                    TotalVolume = currentPeriodNomination.GetValue("TotalVolume", 0).ToDecimal(),
                };
            }

            // Compute grand totals
            historySplitDto.Summary.Nomination.TotalShipment = historySplitDto.CurrentPeriod.Nomination.TotalShipment + historySplitDto.LastPeriod.Nomination.TotalShipment;
            historySplitDto.Summary.Nomination.TotalVolume = historySplitDto.CurrentPeriod.Nomination.TotalVolume + historySplitDto.LastPeriod.Nomination.TotalVolume;
            historySplitDto.Summary.Nomination.TotalRevenue = historySplitDto.CurrentPeriod.Nomination.TotalRevenue + historySplitDto.LastPeriod.Nomination.TotalRevenue;
            historySplitDto.Summary.Nomination.TotalGP = historySplitDto.CurrentPeriod.Nomination.TotalGP + historySplitDto.LastPeriod.Nomination.TotalGP;

            historySplitDto.Summary.LocalAgent.TotalShipment = historySplitDto.CurrentPeriod.LocalAgent.TotalShipment + historySplitDto.LastPeriod.LocalAgent.TotalShipment;
            historySplitDto.Summary.LocalAgent.TotalVolume = historySplitDto.CurrentPeriod.LocalAgent.TotalVolume + historySplitDto.LastPeriod.LocalAgent.TotalVolume;
            historySplitDto.Summary.LocalAgent.TotalRevenue = historySplitDto.CurrentPeriod.LocalAgent.TotalRevenue + historySplitDto.LastPeriod.LocalAgent.TotalRevenue;
            historySplitDto.Summary.LocalAgent.TotalGP = historySplitDto.CurrentPeriod.LocalAgent.TotalGP + historySplitDto.LastPeriod.LocalAgent.TotalGP;

            // DIFFERENCE
            historySplitDto.Difference.Nomination.TotalShipment = historySplitDto.CurrentPeriod.Nomination.TotalShipment - historySplitDto.LastPeriod.Nomination.TotalShipment;
            historySplitDto.Difference.Nomination.TotalVolume = historySplitDto.CurrentPeriod.Nomination.TotalVolume - historySplitDto.LastPeriod.Nomination.TotalVolume;
            historySplitDto.Difference.Nomination.TotalRevenue = historySplitDto.CurrentPeriod.Nomination.TotalRevenue - historySplitDto.LastPeriod.Nomination.TotalRevenue;
            historySplitDto.Difference.Nomination.TotalGP = historySplitDto.CurrentPeriod.Nomination.TotalGP - historySplitDto.LastPeriod.Nomination.TotalGP;

            historySplitDto.Difference.LocalAgent.TotalShipment = historySplitDto.CurrentPeriod.LocalAgent.TotalShipment - historySplitDto.LastPeriod.LocalAgent.TotalShipment;
            historySplitDto.Difference.LocalAgent.TotalVolume = historySplitDto.CurrentPeriod.LocalAgent.TotalVolume - historySplitDto.LastPeriod.LocalAgent.TotalVolume;
            historySplitDto.Difference.LocalAgent.TotalRevenue = historySplitDto.CurrentPeriod.LocalAgent.TotalRevenue - historySplitDto.LastPeriod.LocalAgent.TotalRevenue;
            historySplitDto.Difference.LocalAgent.TotalGP = historySplitDto.CurrentPeriod.LocalAgent.TotalGP - historySplitDto.LastPeriod.LocalAgent.TotalGP;

            return historySplitDto;
        }

        #endregion
      
        #region Region
        public async Task<TradeLanesRegionDto> GetRegionAggregation(
            ControlTowerFilterDto? controlTowerFilter,
            DateType dateType,
            string countryCode, string currencyCode,
            string start,
            string end
        )
        {
            // Parse the start and end dates
            DateTime startDate = DateTime.Parse(start).Date; // Set to start of the day (00:00)
            DateTime endDate = DateTime.Parse(end).Date.AddDays(1).AddTicks(-1); // Set to end of the day (23:59:59)
            DateTime prevStartDate = startDate.AddYears(-1);
            DateTime prevEndDate = endDate.AddYears(-1);
            TradeLanesRegionDto tradeLanesRegionDto = new TradeLanesRegionDto();

            try
            {
                // Extra fields
                var extraElements = new BsonDocument[]
                {
                    new BsonDocument(
                        "Shipment.ControllingAgent",
                        new BsonDocument(
                            "$arrayElemAt",
                            new BsonArray
                            {
                                new BsonDocument(
                                    "$filter",
                                    new BsonDocument
                                    {
                                        { "input", "$Shipment.OrganizationAddressCollection" },
                                        { "as", "address" },
                                        { "cond", new BsonDocument("$and", new BsonArray { new BsonDocument("$eq", new BsonArray { "$$address.AddressType", "ControllingAgent" }) }) },
                                    }
                                ),
                                0,
                            }
                        )
                    ),
                    new BsonDocument(
                    "Shipment.SendersLocalClient",
                    new BsonDocument(
                        "$arrayElemAt",
                        new BsonArray
                        {
                            new BsonDocument(
                                "$filter",
                                new BsonDocument
                                {
                                    { "input", "$Shipment.OrganizationAddressCollection" },
                                    { "as", "address" },
                                    { "cond", new BsonDocument("$and", new BsonArray { new BsonDocument("$eq", new BsonArray { "$$address.AddressType", "SendersLocalClient" }) }) },
                                }
                            ),
                            0,
                        }
                    )
                ),
                };

                var perChart = new BsonDocument(
                    "$facet",
                    new BsonDocument
                    {
                        {
                            "Region",
                            new BsonArray { new BsonDocument("$limit", 7) }
                        },
                        {
                            "Others",
                            new BsonArray
                            {
                                new BsonDocument("$skip", 7),
                                new BsonDocument(
                                    "$group",
                                    new BsonDocument
                                    {
                                        { "_id", "Others" },
                                        { "PreviousShipment", new BsonDocument("$sum", "$PreviousShipment") },
                                        { "CurrentShipment", new BsonDocument("$sum", "$CurrentShipment") },
                                        { "PreviousGP", new BsonDocument("$sum", "$PreviousGP") },
                                        { "CurrentGP", new BsonDocument("$sum", "$CurrentGP") },
                                        { "PreviousRevenue", new BsonDocument("$sum", "$PreviousRevenue") },
                                        { "CurrentRevenue", new BsonDocument("$sum", "$CurrentRevenue") },
                                        { "PreviousVolume", new BsonDocument("$sum", "$PreviousVolume") },
                                        { "CurrentVolume", new BsonDocument("$sum", "$CurrentVolume") },
                                    }
                                ),
                            }
                        },
                        {
                            "Summary",
                            new BsonArray
                            {
                                new BsonDocument(
                                    "$group",
                                    new BsonDocument
                                    {
                                        { "_id", BsonNull.Value },
                                        { "OverallRegions", new BsonDocument("$sum", new BsonDocument("$cond", new BsonArray { new BsonDocument("$gt", new BsonArray { "$CurrentShipment", 0 }), 1, 0 })) },
                                        { "PrevRegions", new BsonDocument("$sum", new BsonDocument("$cond", new BsonArray { new BsonDocument("$gt", new BsonArray { "$PreviousShipment", 0 }), 1, 0 })) },
                                        { "OverallShipments", new BsonDocument("$sum", "$CurrentShipment") },
                                        { "PrevShipments", new BsonDocument("$sum", "$PreviousShipment") },
                                    }
                                ),
                            }
                        },
                    }
                );
                var pipeline = ShipmentPreparationStages(controlTowerFilter, dateType, start, end, countryCode, currencyCode, extraElements)
                    .Concat(LanesTableAggregationFilter(controlTowerFilter))
                    .Append(perChart)
                    .ToArray();

                var json = pipeline.ToJson();
                var results = await _universalShipmentCollection.AggregateAsync<BsonDocument>(pipeline);

                await results.ForEachAsync(result =>
                {
                    List<RegionDto> regionDtos = new List<RegionDto>();

                    // Loop through top 7 regions
                    foreach (BsonDocument region in result.GetValue("Region").AsBsonArray)
                    {
                        RegionDto regionDto = new RegionDto();
                        regionDto.Id = region.GetValue("_id").ToString().ToUpper();
                        regionDto.RegionName = region.GetValue("_id").ToString().ToUpper();
                        regionDto.TotalShipmentPrev = region.GetValue("PreviousShipment").ToInt32();
                        regionDto.TotalShipmentCurrent = region
                            .GetValue("CurrentShipment")
                            .ToInt32();
                        regionDto.TotalRevenuePrev = region.GetValue("PreviousRevenue").ToDecimal();
                        regionDto.TotalRevenueCurrent = region
                            .GetValue("CurrentRevenue")
                            .ToDecimal();
                        regionDto.TotalGPPrev = region.GetValue("PreviousGP").ToDecimal();
                        regionDto.TotalGPCurrent = region.GetValue("CurrentGP").ToDecimal();
                        regionDto.TotalVolumePrev = region.GetValue("PreviousVolume").ToDouble();
                        regionDto.TotalVolumeCurrent = region.GetValue("CurrentVolume").ToDouble();

                        regionDtos.Add(regionDto);
                    }

                    // Get "Others"
                    RegionDto othersDto = new RegionDto();
                    BsonArray othersJson = result.GetValue("Others", null).AsBsonArray;
                    
                    if (othersJson != null && othersJson.Count > 0)
                    {
                        BsonDocument otherDoc = othersJson[0].AsBsonDocument;

                        othersDto.Id = otherDoc.GetValue("_id").ToString();
                        othersDto.RegionName = otherDoc.GetValue("_id").ToString();
                        othersDto.TotalShipmentPrev = otherDoc.GetValue("PreviousShipment").ToInt32();
                        othersDto.TotalShipmentCurrent = otherDoc
                            .GetValue("CurrentShipment")
                            .ToInt32();
                        othersDto.TotalRevenuePrev = otherDoc.GetValue("PreviousRevenue").ToDecimal();
                        othersDto.TotalRevenueCurrent = otherDoc
                            .GetValue("CurrentRevenue")
                            .ToDecimal();
                        othersDto.TotalGPPrev = otherDoc.GetValue("PreviousGP").ToDecimal();
                        othersDto.TotalGPCurrent = otherDoc.GetValue("CurrentGP").ToDecimal();
                        othersDto.TotalVolumePrev = otherDoc.GetValue("PreviousVolume").ToDouble();
                        othersDto.TotalVolumeCurrent = otherDoc.GetValue("CurrentVolume").ToDouble();
                    }

                    // Get "Region Summary"
                    RegionAggSummary regionAggSummary = new RegionAggSummary();
                    BsonArray summaryArray = result.GetValue("Summary").AsBsonArray;
                    
                    if (summaryArray != null && summaryArray.Count > 0)
                    {
                        BsonDocument summaryJson = summaryArray[0].AsBsonDocument;

                        regionAggSummary.OverallShipments = summaryJson.GetValue("OverallShipments").ToInt32();
                        regionAggSummary.ShipmentDifference = regionAggSummary.OverallShipments - summaryJson.GetValue("PrevShipments").ToInt32();
                        regionAggSummary.OverallRegions = summaryJson.GetValue("OverallRegions").ToInt32();
                        regionAggSummary.RegionDifference = regionAggSummary.OverallRegions - summaryJson.GetValue("PrevRegions").ToInt32();

                        tradeLanesRegionDto.Region = regionDtos;
                        tradeLanesRegionDto.Others = othersDto;
                        tradeLanesRegionDto.Summary = regionAggSummary;
                    }
                });
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("An error occurred while getting region .", ex);
            }

            return tradeLanesRegionDto;
        }

        public async Task<TradeLanesRegionDto> GetRegionAggregation(
            ControlTowerFilterDto? controlTowerFilter,
            PerformanceFilterDto performanceFilter,
            string countryCode, string currencyCode            
        )
        {
            TradeLanesRegionDto tradeLanesRegionDto = new TradeLanesRegionDto();
            ControlTowerParameter parameter = new ControlTowerParameter(controlTowerFilter,performanceFilter,countryCode,currencyCode);
            TradeLaneRegionAggregationQuery pipeline = new TradeLaneRegionAggregationQuery(parameter);
            var results = await _universalShipmentCollection.AggregateAsync<BsonDocument>(pipeline.BuildQuery());
            
            return tradeLanesRegionDto;
        }
        #endregion

        #region HELPER METHOD
        private BsonDocument[] ShipmentPreparationStages(ControlTowerFilterDto? controlTowerFilterDto, DateType dateType, string start, string end, String loginCode, string currencyCode)
        {
            return ShipmentPreparationStages(controlTowerFilterDto, dateType, start, end, loginCode, currencyCode, null);
        }
        private BsonDocument[] ShipmentPreparationStages(ControlTowerFilterDto? controlTowerFilterDto, DateType dateType, string start, string end, String loginCode, string currencyCode, BsonDocument[]? extraShipmentFields)
        {
            const string CONSIGNOR = "ConsignorDocumentaryAddress";
            const string CONSIGNEE = "ConsigneeDocumentaryAddress";
            // Handle dates
            DateTime startDate = DateTime.Parse(start).Date; // Set to start of the day (00:00)
            DateTime endDate = DateTime.Parse(end).Date.AddDays(1).AddTicks(-1); // Set to end of the day (23:59:59)
            DateTime prevStartDate = startDate.AddYears(-1);
            DateTime prevEndDate = endDate.AddYears(-1);

            // Handle ShipmentEvent filter
            BsonArray shipmentEventArray = new BsonArray();
            BsonArray shipmentEventConditions = new BsonArray();

            if (controlTowerFilterDto?.ShipmentEvent?.IMP == true)
            {
                shipmentEventArray.Add("IMP");
                shipmentEventConditions.Add(
                    new BsonDocument("$expr", new BsonDocument("$eq", new BsonArray { "$Shipment.ConsigneeDocumentaryAddress.Country.Code", loginCode }))
                );
            }
            if (controlTowerFilterDto?.ShipmentEvent?.EXP == true)
            {
                shipmentEventArray.Add("EXP");
                shipmentEventConditions.Add(
                    new BsonDocument("$expr", new BsonDocument("$eq", new BsonArray { "$Shipment.ConsignorDocumentaryAddress.Country.Code", loginCode }))
                );
            }
            if (controlTowerFilterDto?.ShipmentEvent?.CrossTrade == true)
            {
                shipmentEventArray.Add("CROSS");
                shipmentEventConditions.Add(
                    new BsonDocument(
                                "$expr",
                                new BsonDocument(
                                    "$and",
                                    new BsonArray
                                    {
                                        new BsonDocument("$ne", new BsonArray { "$Shipment.ConsigneeDocumentaryAddress.Country.Code", loginCode }),
                                        new BsonDocument("$ne", new BsonArray { "$Shipment.ConsignorDocumentaryAddress.Country.Code", loginCode }),
                                    }
                                )
                            )
                );
            }
            if (controlTowerFilterDto?.ShipmentEvent?.Domestic == true)
            {
                shipmentEventArray.Add("DOMESTIC");
                shipmentEventConditions.Add(
                    new BsonDocument(
                                "$expr",
                                new BsonDocument(
                                    "$and",
                                    new BsonArray
                                    {
                                        new BsonDocument("$eq", new BsonArray { "$Shipment.ConsigneeDocumentaryAddress.Country.Code", loginCode }),
                                        new BsonDocument("$eq", new BsonArray { "$Shipment.ConsignorDocumentaryAddress.Country.Code", loginCode }),
                                    }
                                )
                            )
                );
            }

            BsonArray filteredOrg = new BsonArray();

            if(string.IsNullOrEmpty(controlTowerFilterDto?.Company))
            {
                filteredOrg = new BsonArray
                {
                    new BsonDocument("AddressType", CONSIGNOR),
                    new BsonDocument("AddressType", CONSIGNEE)
                };
            }
            else
            {
               filteredOrg = new BsonArray
                {
                    new BsonDocument
                    {
                        { "AddressType", "ConsignorDocumentaryAddress" }, 
                        { "CompanyName", controlTowerFilterDto?.Company }
                    },
                    new BsonDocument
                    {
                        { "AddressType", "ConsigneeDocumentaryAddress" }, 
                        { "CompanyName", controlTowerFilterDto?.Company }
                    }
                };
            }

            // stage 0
            BsonDocument initialFilterStage = new BsonDocument("$match",
    new BsonDocument("$and",
    new BsonArray
            {
                new BsonDocument("$or",
                new BsonArray
                    {
                        new BsonDocument("UniversalShipmentData.Shipment.DateCollection",
                        new BsonDocument("$elemMatch",
                        new BsonDocument
                                {
                                    { "Type", dateType },
                                    { "Value",
                        new BsonDocument("$ne", "") }
                                })),
                        new BsonDocument("UniversalShipmentData.Shipment.SubShipmentCollection",
                        new BsonDocument("$elemMatch",
                        new BsonDocument("DateCollection",
                        new BsonDocument("$elemMatch",
                        new BsonDocument
                                        {
                                            { "Type", dateType },
                                            { "Value",
                        new BsonDocument("$ne", "") }
                                        }))))
                    }),
                new BsonDocument("$or",
                new BsonArray
                    {
                        new BsonDocument("UniversalShipmentData.Shipment.SubShipmentCollection",
                        new BsonDocument("$elemMatch",
                        new BsonDocument("OrganizationAddressCollection",
                        new BsonDocument("$elemMatch",
                        new BsonDocument("$or",
                        filteredOrg))))),
                        new BsonDocument("UniversalShipmentData.Shipment.OrganizationAddressCollection",
                        new BsonDocument("$elemMatch",
                        new BsonDocument("$or",
                        filteredOrg)))
                    }),
                new BsonDocument("$or",
                new BsonArray
                    {
                        new BsonDocument("UniversalShipmentData.Shipment.JobCosting.Currency.Code", currencyCode),
                        new BsonDocument("UniversalShipmentData.Shipment.SubShipmentCollection.JobCosting.Currency.Code", currencyCode)
                    })
            }));

            // Stage 1
            BsonDocument addShipmentForwarding = new BsonDocument(
                "$addFields",
                new BsonDocument(
                    "shipmentForwarding",
                    new BsonDocument(
                        "$filter",
                        new BsonDocument
                        {
                        { "input", "$UniversalShipmentData.Shipment.DataContext.DataSourceCollection" },
                        { "as", "shipmentData" },
                        { "cond", new BsonDocument("$eq", new BsonArray { "$$shipmentData.Type", "ForwardingShipment" }) },
                        }
                    )
                )
            );

            // Stage 2
            BsonDocument addMatchingSubShipments = new BsonDocument(
                "$addFields",
                new BsonDocument(
                    "matchingSubShipments",
                    new BsonDocument(
                        "$filter",
                        new BsonDocument
                        {
                        { "input", "$UniversalShipmentData.Shipment.SubShipmentCollection" },
                        { "as", "subShipment" },
                        {
                            "cond",
                            new BsonDocument(
                                "$and",
                                new BsonArray
                                {
                                    new BsonDocument(
                                        "$anyElementTrue",
                                        new BsonDocument(
                                            "$map",
                                            new BsonDocument
                                            {
                                                { "input", "$$subShipment.DataContext.DataSourceCollection" },
                                                { "as", "dataSource" },
                                                {
                                                    "in",
                                                    new BsonDocument(
                                                        "$and",
                                                        new BsonArray
                                                        {
                                                            new BsonDocument("$eq", new BsonArray { "$$dataSource.Type", "ForwardingShipment" }),
                                                            new BsonDocument(
                                                                "$eq",
                                                                new BsonArray { "$$dataSource.Key", new BsonDocument("$arrayElemAt", new BsonArray { "$shipmentForwarding.Key", 0 }) }
                                                            ),
                                                        }
                                                    )
                                                },
                                            }
                                        )
                                    ),
                                }
                            )
                        },
                        }
                    )
                )
            );

            // Stage 3
            BsonDocument addShipment = new BsonDocument(
                "$addFields",
                new BsonDocument(
                    "Shipment",
                    new BsonDocument(
                        "$cond",
                        new BsonDocument
                        {
                        { "if", new BsonDocument("$gt", new BsonArray { new BsonDocument("$size", new BsonDocument("$ifNull", new BsonArray { "$matchingSubShipments", new BsonArray() })), 0 }) },
                        { "then", new BsonDocument("$arrayElemAt", new BsonArray { "$matchingSubShipments", 0 }) },
                        { "else", "$UniversalShipmentData.Shipment" },
                        }
                    )
                )
            );

            // stage projection base
            BsonDocument projectionBase = new BsonDocument("$project", new BsonDocument("Shipment", "$UniversalShipmentData.Shipment"));
            // Stage 4
            //var matchShipmentFilters = new BsonDocument(
            //    "$match",
            //    new BsonDocument
            //    {
            //    { "Shipment.DateCollection", new BsonDocument("$elemMatch", new BsonDocument { { "Type", dateType }, { "Value", new BsonDocument("$ne", "") } }) },
            //    { "Shipment.JobCosting", new BsonDocument("$ne", BsonNull.Value) },
            //    }
            //);

            // Stage 5
            var projectShipmentDocuments = new BsonDocument
                {
                { "Shipment.TransportMode", 1 },
                { "Shipment.ContainerMode", 1 },
                { "Shipment.TotalVolume", 1 },
                { "Shipment.TotalVolumeUnit", 1 },
                { "Shipment.Currency", "$Shipment.JobCosting.Currency" },
                { "Shipment.TotalGP", "$Shipment.JobCosting.TotalJobProfit" },
                { "Shipment.TotalRevenue", "$Shipment.JobCosting.TotalRevenue" },
                {
                    "Shipment.Date",
                    new BsonDocument(
                        "$let",
                        new BsonDocument
                        {
                            {
                                "vars",
                                new BsonDocument(
                                    "filteredDate",
                                    new BsonDocument(
                                        "$arrayElemAt",
                                        new BsonArray
                                        {
                                            new BsonDocument(
                                                "$filter",
                                                new BsonDocument
                                                {
                                                    { "input", "$Shipment.DateCollection" },
                                                    { "as", "item" },
                                                    { "cond", new BsonDocument("$eq", new BsonArray { "$$item.Type", dateType }) },
                                                }
                                            ),
                                            0,
                                        }
                                    )
                                )
                            },
                            { "in", new BsonDocument("$dateFromString", new BsonDocument("dateString", "$$filteredDate.Value")) },
                        }
                    )
                },
                {
                    "Shipment.ConsigneeDocumentaryAddress",
                    new BsonDocument(
                        "$arrayElemAt",
                        new BsonArray
                        {
                            new BsonDocument(
                                "$filter",
                                new BsonDocument
                                {
                                    { "input", "$Shipment.OrganizationAddressCollection" },
                                    { "as", "address" },
                                    { "cond", new BsonDocument("$and", new BsonArray { new BsonDocument("$eq", new BsonArray { "$$address.AddressType", CONSIGNEE }) }) },
                                }
                            ),
                            0,
                        }
                    )
                },
                {
                    "Shipment.ConsignorDocumentaryAddress",
                    new BsonDocument(
                        "$arrayElemAt",
                        new BsonArray
                        {
                            new BsonDocument(
                                "$filter",
                                new BsonDocument
                                {
                                    { "input", "$Shipment.OrganizationAddressCollection" },
                                    { "as", "address" },
                                    { "cond", new BsonDocument("$and", new BsonArray { new BsonDocument("$eq", new BsonArray { "$$address.AddressType", CONSIGNOR }) }) },
                                }
                            ),
                            0,
                        }
                    )
                },
                };

            // Add extraShipmentFields dynamically to projectShipmentDocuments
            if (extraShipmentFields != null)
            {
                foreach (var extraElement in extraShipmentFields)
                {
                    foreach (var item in extraElement)
                    {
                        projectShipmentDocuments.Add(item.Name, item.Value);
                    }
                }
            }

            var projectShipmentFields = new BsonDocument(
                "$project",
                projectShipmentDocuments
            );

            // Stage 6
            var matchConditions = new BsonDocument();

            if (!string.IsNullOrEmpty(controlTowerFilterDto?.ContainerMode?.ToString()))
            {
                matchConditions.Add("Shipment.ContainerMode.Code", controlTowerFilterDto.ContainerMode.ToString());
            }

            if (!string.IsNullOrEmpty(controlTowerFilterDto?.TransportMode?.ToString()))
            {
                matchConditions.Add("Shipment.TransportMode.Code", controlTowerFilterDto.TransportMode.ToString());
            }

            if (shipmentEventConditions != null && shipmentEventConditions.Count > 0)
            {
                matchConditions.Add("$and", new BsonArray { new BsonDocument("$or", shipmentEventConditions), new BsonDocument("$or", new BsonArray { new BsonDocument("Shipment.Date", new BsonDocument { { "$gte", startDate }, { "$lte", endDate } }), new BsonDocument("Shipment.Date", new BsonDocument { { "$gte", prevStartDate }, { "$lte", prevEndDate } }) }) });
            }
            else
            {
                matchConditions.Add("$and", new BsonArray { new BsonDocument("$or", new BsonArray { new BsonDocument("Shipment.Date", new BsonDocument { { "$gte", startDate }, { "$lte", endDate } }), new BsonDocument("Shipment.Date", new BsonDocument { { "$gte", prevStartDate }, { "$lte", prevEndDate } }) }) });
            }

            var matchTransportAndCountry = new BsonDocument("$match", matchConditions);

            // Stage 7
            var addShipmentTypeFlags = new BsonDocument(
                "$addFields",
                new BsonDocument
                {
                { 
                    "isIMP",
                    new BsonDocument(
                        "$and",
                        new BsonArray
                        {
                            new BsonDocument("$eq", new BsonArray { "$Shipment.ConsigneeDocumentaryAddress.Country.Code", loginCode }),
                            new BsonDocument("$ne", new BsonArray { "$Shipment.ConsignorDocumentaryAddress.Country.Code", loginCode }),
                        }
                    )
                },
                {
                    "isEXP",
                    new BsonDocument(
                        "$and",
                        new BsonArray
                        {
                            new BsonDocument("$ne", new BsonArray { "$Shipment.ConsigneeDocumentaryAddress.Country.Code", loginCode }),
                            new BsonDocument("$eq", new BsonArray { "$Shipment.ConsignorDocumentaryAddress.Country.Code", loginCode }),
                        }
                    )
                },
                {
                    "isCROSS",
                    new BsonDocument(
                        "$and",
                        new BsonArray
                        {
                            new BsonDocument("$ne", new BsonArray { "$Shipment.ConsigneeDocumentaryAddress.Country.Code", loginCode }),
                            new BsonDocument("$ne", new BsonArray { "$Shipment.ConsignorDocumentaryAddress.Country.Code", loginCode }),
                        }
                    )
                },
                {
                    "isDOMESTIC",
                    new BsonDocument(
                        "$and",
                        new BsonArray
                        {
                            new BsonDocument("$eq", new BsonArray { "$Shipment.ConsigneeDocumentaryAddress.Country.Code", loginCode }),
                            new BsonDocument("$eq", new BsonArray { "$Shipment.ConsignorDocumentaryAddress.Country.Code", loginCode }),
                        }
                    )
                },
                }
            );

            // Stage 8
            var addShipmentPeriodAndCase = new BsonDocument(
                "$addFields",
                new BsonDocument
                {
                {
                    "Shipment.Period",
                    new BsonDocument(
                        "$cond",
                        new BsonDocument
                        {
                            {
                                "if",
                                new BsonDocument(
                                    "$and",
                                    new BsonArray { new BsonDocument("$gte", new BsonArray { "$Shipment.Date", startDate }), new BsonDocument("$lte", new BsonArray { "$Shipment.Date", endDate }) }
                                )
                            },
                            { "then", "current" },
                            {
                                "else",
                                new BsonDocument(
                                    "$cond",
                                    new BsonDocument
                                    {
                                        {
                                            "if",
                                            new BsonDocument(
                                                "$and",
                                                new BsonArray
                                                {
                                                    new BsonDocument("$gte", new BsonArray { "$Shipment.Date", prevStartDate }),
                                                    new BsonDocument("$lte", new BsonArray { "$Shipment.Date", prevEndDate }),
                                                }
                                            )
                                        },
                                        { "then", "previous" },
                                        { "else", BsonNull.Value },
                                    }
                                )
                            },
                        }
                    )
                },
                {
                    "Case",
                    new BsonDocument(
                        "$cond",
                        new BsonDocument
                        {
                            {
                                "if",
                                new BsonDocument(
                                    "$or",
                                    new BsonArray
                                    {
                                        new BsonDocument(
                                            "$and",
                                            new BsonArray { new BsonDocument("$in", new BsonArray { "IMP", shipmentEventArray }), new BsonDocument("$eq", new BsonArray { "$isIMP", true }) }
                                        ),
                                        new BsonDocument(
                                            "$and",
                                            new BsonArray { new BsonDocument("$in", new BsonArray { "EXP", shipmentEventArray }), new BsonDocument("$eq", new BsonArray { "$isEXP", true }) }
                                        ),
                                        new BsonDocument(
                                            "$and",
                                            new BsonArray { new BsonDocument("$in", new BsonArray { "CROSS", shipmentEventArray }), new BsonDocument("$eq", new BsonArray { "$isCROSS", true }) }
                                        ),
                                        new BsonDocument(
                                            "$and",
                                            new BsonArray { new BsonDocument("$in", new BsonArray { "DOMESTIC", shipmentEventArray }), new BsonDocument("$eq", new BsonArray { "$isDOMESTIC", true }) }
                                        ),
                                    }
                                )
                            },
                            {
                                "then",
                                new BsonDocument(
                                    "$cond",
                                    new BsonDocument
                                    {
                                        { "if", new BsonDocument("$eq", new BsonArray { "$isDOMESTIC", true }) },
                                        {
                                            "then",
                                            new BsonDocument { { "Type", "DOMESTIC" }, { "Address", "$Shipment.ConsignorDocumentaryAddress" } }
                                        },
                                        {
                                            "else",
                                            new BsonDocument(
                                                "$cond",
                                                new BsonDocument
                                                {
                                                    { "if", new BsonDocument("$eq", new BsonArray { "$isIMP", true }) },
                                                    {
                                                        "then",
                                                        new BsonDocument { { "Type", "IMP" }, { "Address", "$Shipment.ConsignorDocumentaryAddress" } }
                                                    },
                                                    {
                                                        "else",
                                                        new BsonDocument(
                                                            "$cond",
                                                            new BsonDocument
                                                            {
                                                                { "if", new BsonDocument("$eq", new BsonArray { "$isEXP", true }) },
                                                                {
                                                                    "then",
                                                                    new BsonDocument { { "Type", "EXP" }, { "Address", "$Shipment.ConsigneeDocumentaryAddress" } }
                                                                },
                                                                {
                                                                    "else",
                                                                    new BsonDocument(
                                                                        "$cond",
                                                                        new BsonDocument
                                                                        {
                                                                            { "if", new BsonDocument("$eq", new BsonArray { "$isCROSS", true }) },
                                                                            {
                                                                                "then",
                                                                                new BsonDocument { { "Type", "CROSS" }, { "Address", "$Shipment.ConsigneeDocumentaryAddress" } }
                                                                            },
                                                                            { "else", BsonNull.Value },
                                                                        }
                                                                    )
                                                                },
                                                            }
                                                        )
                                                    },
                                                }
                                            )
                                        },
                                    }
                                )
                            },
                            { "else", BsonNull.Value },
                        }
                    )
                },
                }
            );

            // Stage 9
            var filterValidCases = new BsonDocument("$match", new BsonDocument { { "Case", new BsonDocument("$ne", BsonNull.Value) }, { "Case.Address", new BsonDocument("$ne", BsonNull.Value) } });
            
            // Stage 10
            var finalResult = new BsonDocument[]
            {
                initialFilterStage,
                addShipmentForwarding,
                addMatchingSubShipments,
                addShipment,
                //projectionBase,
                //matchShipmentFilters, 
                projectShipmentFields, matchTransportAndCountry,
                addShipmentTypeFlags, addShipmentPeriodAndCase, filterValidCases
            };

            return finalResult;
        }

        private BsonDocument[] CountryPortTableAggregationFilter(ControlTowerFilterDto? controlTowerFilter, Type type)
        {
            // Stage 10
            String groupByKey;

            switch (type)
            {
                case Type.Port:
                    groupByKey = "$Case.Address.Port.Name";
                    break;
                default:
                    groupByKey = "$Case.Address.Country.Name";
                    break;
            }

            var groupByType = new BsonDocument(
                "$group",
                new BsonDocument
                {
                { 
                    "_id",
                    groupByKey
                },
                {
                    "CurrentVolume",
                    new BsonDocument(
                        "$sum",
                        new BsonDocument(
                            "$cond",
                            new BsonArray
                            {
                                new BsonDocument("$eq", new BsonArray { "$Shipment.Period", "current" }),
                                new BsonDocument("$toDouble", new BsonDocument("$ifNull", new BsonArray { "$Shipment.TotalVolume", 0.0 })),
                                0.0,
                            }
                        )
                    )
                },
                {
                    "CurrentRevenue",
                    new BsonDocument(
                        "$sum",
                        new BsonDocument(
                            "$cond",
                            new BsonArray
                            {
                                new BsonDocument("$eq", new BsonArray { "$Shipment.Period", "current" }),
                                new BsonDocument("$toDouble", new BsonDocument("$ifNull", new BsonArray { "$Shipment.TotalRevenue", 0.0 })),
                                0.0,
                            }
                        )
                    )
                },
                {
                    "CurrentGP",
                    new BsonDocument(
                        "$sum",
                        new BsonDocument(
                            "$cond",
                            new BsonArray
                            {
                                new BsonDocument("$eq", new BsonArray { "$Shipment.Period", "current" }),
                                new BsonDocument("$toDouble", new BsonDocument("$ifNull", new BsonArray { "$Shipment.TotalGP", 0.0 })),
                                0.0,
                            }
                        )
                    )
                },
                { "CurrentShipment", new BsonDocument("$sum", new BsonDocument("$cond", new BsonArray { new BsonDocument("$eq", new BsonArray { "$Shipment.Period", "current" }), 1.0, 0.0 })) },
                {
                    "PreviousVolume",
                    new BsonDocument(
                        "$sum",
                        new BsonDocument(
                            "$cond",
                            new BsonArray
                            {
                                new BsonDocument("$eq", new BsonArray { "$Shipment.Period", "previous" }),
                                new BsonDocument("$toDouble", new BsonDocument("$ifNull", new BsonArray { "$Shipment.TotalVolume", 0.0 })),
                                0.0,
                            }
                        )
                    )
                },
                {
                    "PreviousRevenue",
                    new BsonDocument(
                        "$sum",
                        new BsonDocument(
                            "$cond",
                            new BsonArray
                            {
                                new BsonDocument("$eq", new BsonArray { "$Shipment.Period", "previous" }),
                                new BsonDocument("$toDouble", new BsonDocument("$ifNull", new BsonArray { "$Shipment.TotalRevenue", 0.0 })),
                                0.0,
                            }
                        )
                    )
                },
                {
                    "PreviousGP",
                    new BsonDocument(
                        "$sum",
                        new BsonDocument(
                            "$cond",
                            new BsonArray
                            {
                                new BsonDocument("$eq", new BsonArray { "$Shipment.Period", "previous" }),
                                new BsonDocument("$toDouble", new BsonDocument("$ifNull", new BsonArray { "$Shipment.TotalGP", 0.0 })),
                                0.0,
                            }
                        )
                    )
                },
                { "PreviousShipment", new BsonDocument("$sum", new BsonDocument("$cond", new BsonArray { new BsonDocument("$eq", new BsonArray { "$Shipment.Period", "previous" }), 1.0, 0.0 })) },
                }
            );

            // Stage 11
            var addDifferences = new BsonDocument(
                "$addFields",
                new BsonDocument
                {
                { "VolumeDifference", new BsonDocument("$subtract", new BsonArray { "$CurrentVolume", "$PreviousVolume" }) },
                { "RevenueDifference", new BsonDocument("$subtract", new BsonArray { "$CurrentRevenue", "$PreviousRevenue" }) },
                { "GrossProfitDifference", new BsonDocument("$subtract", new BsonArray { "$CurrentGP", "$PreviousGP" }) },
                { "ShipmentDifference", new BsonDocument("$subtract", new BsonArray { "$CurrentShipment", "$PreviousShipment" }) },
                }
            );

            // Stage 12
            var key = controlTowerFilter?.DataCategory switch
            {
                { Shipments: true } => "CurrentShipment",
                { Revenue: true } => "CurrentRevenue",
                { GrossProfit: true } => "CurrentGP",
                _ => "CurrentVolume"
            };

            var sortByKey = new BsonDocument("$sort", new BsonDocument(key, -1));

            return new BsonDocument[]
            {
                groupByType, addDifferences, sortByKey
            };
        }

        private BsonDocument[] LanesTableAggregationFilter(ControlTowerFilterDto controlTowerFilter)
        {
            // Stage 10
            var groupByCountryName = new BsonDocument("$group", new BsonDocument { { "_id", "$Case.Address.Country.Name" }, { "Shipment", new BsonDocument("$push", "$Shipment") } });

            // Stage 11
            var lookupRegionName = new BsonDocument(
                "$lookup",
                new BsonDocument
                {
                { "from", "Region" },
                { "localField", "_id" },
                { "foreignField", "CountryName" },
                { "as", "Region" },
                }
            );

            // Stage 12
            var unwindRegionCollection = new BsonDocument("$unwind", new BsonDocument("path", "$Region"));

            // Stage 13
            var filterRegionName = new BsonDocument("$match", new BsonDocument("Region.RegionName", new BsonDocument("$not", new BsonDocument { { "$regex", "\\(RATE\\)" }, { "$options", "i" } })));

            // Stage 14
            var unwindShipmentCollection = new BsonDocument("$unwind", new BsonDocument("path", "$Shipment"));

            // Stage 15
            var groupByRegion = new BsonDocument(
                "$group",
                new BsonDocument
                {
                { "_id", "$Region.RegionName" },
                {
                    "CurrentVolume",
                    new BsonDocument(
                        "$sum",
                        new BsonDocument(
                            "$cond",
                            new BsonArray { new BsonDocument("$eq", new BsonArray { "$Shipment.Period", "current" }), new BsonDocument("$toDouble", new BsonDocument("$ifNull", new BsonArray { "$Shipment.TotalVolume", 0.0 })), 0.0 }
                        )
                    )
                },
                {
                    "CurrentRevenue",
                    new BsonDocument(
                        "$sum",
                        new BsonDocument(
                            "$cond",
                            new BsonArray { new BsonDocument("$eq", new BsonArray { "$Shipment.Period", "current" }), new BsonDocument("$toDouble", new BsonDocument("$ifNull", new BsonArray { "$Shipment.TotalRevenue", 0.0 })), 0.0 }
                        )
                    )
                },
                {
                    "CurrentGP",
                    new BsonDocument(
                        "$sum",
                        new BsonDocument("$cond", new BsonArray { new BsonDocument("$eq", new BsonArray { "$Shipment.Period", "current" }), new BsonDocument("$toDouble", new BsonDocument("$ifNull", new BsonArray { "$Shipment.TotalGP", 0.0 })), 0.0 })
                    )
                },
                { "CurrentShipment", new BsonDocument("$sum", new BsonDocument("$cond", new BsonArray { new BsonDocument("$eq", new BsonArray { "$Shipment.Period", "current" }), 1.0, 0.0 })) },
                {
                    "PreviousVolume",
                    new BsonDocument(
                        "$sum",
                        new BsonDocument(
                            "$cond",
                            new BsonArray { new BsonDocument("$eq", new BsonArray { "$Shipment.Period", "previous" }), new BsonDocument("$toDouble", new BsonDocument("$ifNull", new BsonArray { "$Shipment.TotalVolume", 0.0 })), 0.0 }
                        )
                    )
                },
                {
                    "PreviousRevenue",
                    new BsonDocument(
                        "$sum",
                        new BsonDocument(
                            "$cond",
                            new BsonArray { new BsonDocument("$eq", new BsonArray { "$Shipment.Period", "previous" }), new BsonDocument("$toDouble", new BsonDocument("$ifNull", new BsonArray { "$Shipment.TotalRevenue", 0.0 })), 0.0 }
                        )
                    )
                },
                {
                    "PreviousGP",
                    new BsonDocument(
                        "$sum",
                        new BsonDocument("$cond", new BsonArray { new BsonDocument("$eq", new BsonArray { "$Shipment.Period", "previous" }), new BsonDocument("$toDouble", new BsonDocument("$ifNull", new BsonArray { "$Shipment.TotalGP", 0.0 })), 0.0 })
                    )
                },
                { "PreviousShipment", new BsonDocument("$sum", new BsonDocument("$cond", new BsonArray { new BsonDocument("$eq", new BsonArray { "$Shipment.Period", "previous" }), 1.0, 0.0 })) },
                }
            );

            // Stage 16
            var addDifferences = new BsonDocument(
                "$addFields",
                new BsonDocument
                {
                { "VolumeDifference", new BsonDocument("$subtract", new BsonArray { "$CurrentVolume", "$PreviousVolume" }) },
                { "RevenueDifference", new BsonDocument("$subtract", new BsonArray { "$CurrentRevenue", "$PreviousRevenue" }) },
                { "GrossProfitDifference", new BsonDocument("$subtract", new BsonArray { "$CurrentGP", "$PreviousGP" }) },
                { "ShipmentDifference", new BsonDocument("$subtract", new BsonArray { "$CurrentShipment", "$PreviousShipment" }) },
                }
            );

            // Stage 17
            var key = controlTowerFilter?.DataCategory switch
            {
                { Shipments: true } => "CurrentShipment",
                { Revenue: true } => "CurrentRevenue",
                { GrossProfit: true } => "CurrentGP",
                _ => "CurrentVolume"
            };

            var sortByKey = new BsonDocument("$sort", new BsonDocument(key, -1));

            return new BsonDocument[] { groupByCountryName, lookupRegionName, unwindRegionCollection, filterRegionName, unwindShipmentCollection, groupByRegion, addDifferences, sortByKey };
        }

        private BsonDocument[] CountryPortHistorySplitAggregationFilter(Type type, String filterValue, String loginCode)
        {
            String groupByKey;

            switch (type)
            {
                case Type.Port:
                    groupByKey = "Case.Address.Port.Name";
                    break;
                default:
                    groupByKey = "Case.Address.Country.Name";
                    break;
            }

            // Stage 9
            var filterValidCases = new BsonDocument(
                "$match",
                new BsonDocument
                {
                    { groupByKey, filterValue },
                }
            );

            // Stage 10
            var addAgent = new BsonDocument(
                "$addFields",
                new BsonDocument
                {
                {
                    "LocalAgent",
                    new BsonDocument(
                        "$switch",
                        new BsonDocument
                        {
                            {
                                "branches",
                                new BsonArray
                                {
                                    new BsonDocument
                                    {
                                        {
                                            "case",
                                            new BsonDocument(
                                                "$and",
                                                new BsonArray
                                                {
                                                    new BsonDocument(
                                                        "$or",
                                                        new BsonArray
                                                        {
                                                            new BsonDocument(
                                                                "$eq",
                                                                new BsonArray
                                                                {
                                                                    "$Case.Type",
                                                                    "EXP",
                                                                }
                                                            ),
                                                            new BsonDocument(
                                                                "$eq",
                                                                new BsonArray
                                                                {
                                                                    "$Case.Type",
                                                                    "CROSS",
                                                                }
                                                            ),
                                                            new BsonDocument(
                                                                "$eq",
                                                                new BsonArray
                                                                {
                                                                    "$Case.Type",
                                                                    "DOMESTIC",
                                                                }
                                                            ),
                                                        }
                                                    ),
                                                    new BsonDocument(
                                                        "$eq",
                                                        new BsonArray
                                                        {
                                                            new BsonDocument(
                                                                "$ifNull",
                                                                new BsonArray
                                                                {
                                                                    "$Shipment.ControllingAgent.Country.Code",
                                                                    new BsonDocument(
                                                                        "$ifNull",
                                                                        new BsonArray
                                                                        {
                                                                            "$Shipment.SendersLocalClient.Country.Code",
                                                                            "$Shipment.ConsignorDocumentaryAddress.Country.Code",
                                                                        }
                                                                    ),
                                                                }
                                                            ),
                                                            loginCode,
                                                        }
                                                    ),
                                                }
                                            )
                                        },
                                        { "then", true },
                                    },
                                    new BsonDocument
                                    {
                                        {
                                            "case",
                                            new BsonDocument(
                                                "$and",
                                                new BsonArray
                                                {
                                                    new BsonDocument(
                                                        "$eq",
                                                        new BsonArray { "$Case.Type", "IMP" }
                                                    ),
                                                    new BsonDocument(
                                                        "$eq",
                                                        new BsonArray
                                                        {
                                                            new BsonDocument(
                                                                "$ifNull",
                                                                new BsonArray
                                                                {
                                                                    "$Shipment.ControllingAgent.Country.Code",
                                                                    new BsonDocument(
                                                                        "$ifNull",
                                                                        new BsonArray
                                                                        {
                                                                            "$Shipment.SendersLocalClient.Country.Code",
                                                                            "$Shipment.ConsigneeDocumentaryAddress.Country.Code",
                                                                        }
                                                                    ),
                                                                }
                                                            ),
                                                            loginCode,
                                                        }
                                                    ),
                                                }
                                            )
                                        },
                                        { "then", true },
                                    },
                                }
                            },
                            { "default", false },
                        }
                    )
                },
                {
                    "Nomination",
                    new BsonDocument(
                        "$switch",
                        new BsonDocument
                        {
                            {
                                "branches",
                                new BsonArray
                                {
                                    new BsonDocument
                                    {
                                        {
                                            "case",
                                            new BsonDocument(
                                                "$and",
                                                new BsonArray
                                                {
                                                    new BsonDocument(
                                                        "$or",
                                                        new BsonArray
                                                        {
                                                            new BsonDocument(
                                                                "$eq",
                                                                new BsonArray
                                                                {
                                                                    "$Case.Type",
                                                                    "EXP",
                                                                }
                                                            ),
                                                            new BsonDocument(
                                                                "$eq",
                                                                new BsonArray
                                                                {
                                                                    "$Case.Type",
                                                                    "CROSS",
                                                                }
                                                            ),
                                                            new BsonDocument(
                                                                "$eq",
                                                                new BsonArray
                                                                {
                                                                    "$Case.Type",
                                                                    "DOMESTIC",
                                                                }
                                                            ),
                                                        }
                                                    ),
                                                    new BsonDocument(
                                                        "$ne",
                                                        new BsonArray
                                                        {
                                                            new BsonDocument(
                                                                "$ifNull",
                                                                new BsonArray
                                                                {
                                                                    "$Shipment.ControllingAgent.Country.Code",
                                                                    new BsonDocument(
                                                                        "$ifNull",
                                                                        new BsonArray
                                                                        {
                                                                            "$Shipment.SendersLocalClient.Country.Code",
                                                                            "$Shipment.ConsigneeDocumentaryAddress.Country.Code",
                                                                        }
                                                                    ),
                                                                }
                                                            ),
                                                            loginCode,
                                                        }
                                                    ),
                                                }
                                            )
                                        },
                                        { "then", true },
                                    },
                                    new BsonDocument
                                    {
                                        {
                                            "case",
                                            new BsonDocument(
                                                "$and",
                                                new BsonArray
                                                {
                                                    new BsonDocument(
                                                        "$eq",
                                                        new BsonArray { "$Case.Type", "IMP" }
                                                    ),
                                                    new BsonDocument(
                                                        "$ne",
                                                        new BsonArray
                                                        {
                                                            new BsonDocument(
                                                                "$ifNull",
                                                                new BsonArray
                                                                {
                                                                    "$Shipment.ControllingAgent.Country.Code",
                                                                    new BsonDocument(
                                                                        "$ifNull",
                                                                        new BsonArray
                                                                        {
                                                                            "$Shipment.SendersLocalClient.Country.Code",
                                                                            "$Shipment.ConsignorDocumentaryAddress.Country.Code",
                                                                        }
                                                                    ),
                                                                }
                                                            ),
                                                            loginCode,
                                                        }
                                                    ),
                                                }
                                            )
                                        },
                                        { "then", true },
                                    },
                                }
                            },
                            { "default", false },
                        }
                    )
                },
                }
            );

            // Stage 11
            var facetByAgent = new BsonDocument(
                "$facet",
                new BsonDocument
                {
                {
                    "Nomination",
                    new BsonArray
                    {
                        new BsonDocument("$match", new BsonDocument("Nomination", true)),
                        new BsonDocument(
                            "$group",
                            new BsonDocument
                            {
                                { "_id", BsonNull.Value },
                                {
                                    "CurrentVolume",
                                    new BsonDocument(
                                        "$sum",
                                        new BsonDocument(
                                            "$cond",
                                            new BsonArray
                                            {
                                                new BsonDocument(
                                                    "$eq",
                                                    new BsonArray { "$Shipment.Period", "current" }
                                                ),
                                                new BsonDocument(
                                                    "$toDecimal",
                                                    new BsonDocument(
                                                        "$ifNull",
                                                        new BsonArray { "$Shipment.TotalVolume", 0 }
                                                    )
                                                ),
                                                0,
                                            }
                                        )
                                    )
                                },
                                {
                                    "CurrentRevenue",
                                    new BsonDocument(
                                        "$sum",
                                        new BsonDocument(
                                            "$cond",
                                            new BsonArray
                                            {
                                                new BsonDocument(
                                                    "$eq",
                                                    new BsonArray { "$Shipment.Period", "current" }
                                                ),
                                                new BsonDocument(
                                                    "$toDecimal",
                                                    new BsonDocument(
                                                        "$ifNull",
                                                        new BsonArray
                                                        {
                                                            "$Shipment.TotalRevenue",
                                                            0,
                                                        }
                                                    )
                                                ),
                                                0,
                                            }
                                        )
                                    )
                                },
                                {
                                    "CurrentGP",
                                    new BsonDocument(
                                        "$sum",
                                        new BsonDocument(
                                            "$cond",
                                            new BsonArray
                                            {
                                                new BsonDocument(
                                                    "$eq",
                                                    new BsonArray { "$Shipment.Period", "current" }
                                                ),
                                                new BsonDocument(
                                                    "$toDecimal",
                                                    new BsonDocument(
                                                        "$ifNull",
                                                        new BsonArray { "$Shipment.TotalGP", 0 }
                                                    )
                                                ),
                                                0,
                                            }
                                        )
                                    )
                                },
                                {
                                    "CurrentShipment",
                                    new BsonDocument(
                                        "$sum",
                                        new BsonDocument(
                                            "$cond",
                                            new BsonArray
                                            {
                                                new BsonDocument(
                                                    "$eq",
                                                    new BsonArray { "$Shipment.Period", "current" }
                                                ),
                                                1,
                                                0,
                                            }
                                        )
                                    )
                                },
                                {
                                    "PreviousVolume",
                                    new BsonDocument(
                                        "$sum",
                                        new BsonDocument(
                                            "$cond",
                                            new BsonArray
                                            {
                                                new BsonDocument(
                                                    "$eq",
                                                    new BsonArray { "$Shipment.Period", "previous" }
                                                ),
                                                new BsonDocument(
                                                    "$toDecimal",
                                                    new BsonDocument(
                                                        "$ifNull",
                                                        new BsonArray { "$Shipment.TotalVolume", 0 }
                                                    )
                                                ),
                                                0,
                                            }
                                        )
                                    )
                                },
                                {
                                    "PreviousRevenue",
                                    new BsonDocument(
                                        "$sum",
                                        new BsonDocument(
                                            "$cond",
                                            new BsonArray
                                            {
                                                new BsonDocument(
                                                    "$eq",
                                                    new BsonArray { "$Shipment.Period", "previous" }
                                                ),
                                                new BsonDocument(
                                                    "$toDecimal",
                                                    new BsonDocument(
                                                        "$ifNull",
                                                        new BsonArray
                                                        {
                                                            "$Shipment.TotalRevenue",
                                                            0,
                                                        }
                                                    )
                                                ),
                                                0,
                                            }
                                        )
                                    )
                                },
                                {
                                    "PreviousGP",
                                    new BsonDocument(
                                        "$sum",
                                        new BsonDocument(
                                            "$cond",
                                            new BsonArray
                                            {
                                                new BsonDocument(
                                                    "$eq",
                                                    new BsonArray { "$Shipment.Period", "previous" }
                                                ),
                                                new BsonDocument(
                                                    "$toDecimal",
                                                    new BsonDocument(
                                                        "$ifNull",
                                                        new BsonArray { "$Shipment.TotalGP", 0 }
                                                    )
                                                ),
                                                0,
                                            }
                                        )
                                    )
                                },
                                {
                                    "PreviousShipment",
                                    new BsonDocument(
                                        "$sum",
                                        new BsonDocument(
                                            "$cond",
                                            new BsonArray
                                            {
                                                new BsonDocument(
                                                    "$eq",
                                                    new BsonArray { "$Shipment.Period", "previous" }
                                                ),
                                                1,
                                                0,
                                            }
                                        )
                                    )
                                },
                            }
                        ),
                    }
                },
                {
                    "LocalAgent",
                    new BsonArray
                    {
                        new BsonDocument("$match", new BsonDocument("LocalAgent", true)),
                        new BsonDocument(
                            "$group",
                            new BsonDocument
                            {
                                { "_id", BsonNull.Value },
                                {
                                    "CurrentVolume",
                                    new BsonDocument(
                                        "$sum",
                                        new BsonDocument(
                                            "$cond",
                                            new BsonArray
                                            {
                                                new BsonDocument(
                                                    "$eq",
                                                    new BsonArray { "$Shipment.Period", "current" }
                                                ),
                                                new BsonDocument(
                                                    "$toDecimal",
                                                    new BsonDocument(
                                                        "$ifNull",
                                                        new BsonArray { "$Shipment.TotalVolume", 0 }
                                                    )
                                                ),
                                                0,
                                            }
                                        )
                                    )
                                },
                                {
                                    "CurrentRevenue",
                                    new BsonDocument(
                                        "$sum",
                                        new BsonDocument(
                                            "$cond",
                                            new BsonArray
                                            {
                                                new BsonDocument(
                                                    "$eq",
                                                    new BsonArray { "$Shipment.Period", "current" }
                                                ),
                                                new BsonDocument(
                                                    "$toDecimal",
                                                    new BsonDocument(
                                                        "$ifNull",
                                                        new BsonArray
                                                        {
                                                            "$Shipment.TotalRevenue",
                                                            0,
                                                        }
                                                    )
                                                ),
                                                0,
                                            }
                                        )
                                    )
                                },
                                {
                                    "CurrentGP",
                                    new BsonDocument(
                                        "$sum",
                                        new BsonDocument(
                                            "$cond",
                                            new BsonArray
                                            {
                                                new BsonDocument(
                                                    "$eq",
                                                    new BsonArray { "$Shipment.Period", "current" }
                                                ),
                                                new BsonDocument(
                                                    "$toDecimal",
                                                    new BsonDocument(
                                                        "$ifNull",
                                                        new BsonArray { "$Shipment.TotalGP", 0 }
                                                    )
                                                ),
                                                0,
                                            }
                                        )
                                    )
                                },
                                {
                                    "CurrentShipment",
                                    new BsonDocument(
                                        "$sum",
                                        new BsonDocument(
                                            "$cond",
                                            new BsonArray
                                            {
                                                new BsonDocument(
                                                    "$eq",
                                                    new BsonArray { "$Shipment.Period", "current" }
                                                ),
                                                1,
                                                0,
                                            }
                                        )
                                    )
                                },
                                {
                                    "PreviousVolume",
                                    new BsonDocument(
                                        "$sum",
                                        new BsonDocument(
                                            "$cond",
                                            new BsonArray
                                            {
                                                new BsonDocument(
                                                    "$eq",
                                                    new BsonArray { "$Shipment.Period", "previous" }
                                                ),
                                                new BsonDocument(
                                                    "$toDecimal",
                                                    new BsonDocument(
                                                        "$ifNull",
                                                        new BsonArray { "$Shipment.TotalVolume", 0 }
                                                    )
                                                ),
                                                0,
                                            }
                                        )
                                    )
                                },
                                {
                                    "PreviousRevenue",
                                    new BsonDocument(
                                        "$sum",
                                        new BsonDocument(
                                            "$cond",
                                            new BsonArray
                                            {
                                                new BsonDocument(
                                                    "$eq",
                                                    new BsonArray { "$Shipment.Period", "previous" }
                                                ),
                                                new BsonDocument(
                                                    "$toDecimal",
                                                    new BsonDocument(
                                                        "$ifNull",
                                                        new BsonArray
                                                        {
                                                            "$Shipment.TotalRevenue",
                                                            0,
                                                        }
                                                    )
                                                ),
                                                0,
                                            }
                                        )
                                    )
                                },
                                {
                                    "PreviousGP",
                                    new BsonDocument(
                                        "$sum",
                                        new BsonDocument(
                                            "$cond",
                                            new BsonArray
                                            {
                                                new BsonDocument(
                                                    "$eq",
                                                    new BsonArray { "$Shipment.Period", "previous" }
                                                ),
                                                new BsonDocument(
                                                    "$toDecimal",
                                                    new BsonDocument(
                                                        "$ifNull",
                                                        new BsonArray { "$Shipment.TotalGP", 0 }
                                                    )
                                                ),
                                                0,
                                            }
                                        )
                                    )
                                },
                                {
                                    "PreviousShipment",
                                    new BsonDocument(
                                        "$sum",
                                        new BsonDocument(
                                            "$cond",
                                            new BsonArray
                                            {
                                                new BsonDocument(
                                                    "$eq",
                                                    new BsonArray { "$Shipment.Period", "previous" }
                                                ),
                                                1,
                                                0,
                                            }
                                        )
                                    )
                                },
                            }
                        ),
                    }
                },
                }
            );

            // Stage 12
            var projectFinalOutput = new BsonDocument(
                "$project",
                new BsonDocument
                {
                {
                    "CurrentPeriod",
                    new BsonDocument
                    {
                        {
                            "Nomination",
                            new BsonDocument
                            {
                                {
                                    "TotalVolume",
                                    new BsonDocument(
                                        "$arrayElemAt",
                                        new BsonArray { "$Nomination.CurrentVolume", 0 }
                                    )
                                },
                                {
                                    "TotalRevenue",
                                    new BsonDocument(
                                        "$arrayElemAt",
                                        new BsonArray { "$Nomination.CurrentRevenue", 0 }
                                    )
                                },
                                {
                                    "TotalGP",
                                    new BsonDocument(
                                        "$arrayElemAt",
                                        new BsonArray { "$Nomination.CurrentGP", 0 }
                                    )
                                },
                                {
                                    "TotalShipment",
                                    new BsonDocument(
                                        "$arrayElemAt",
                                        new BsonArray { "$Nomination.CurrentShipment", 0 }
                                    )
                                },
                            }
                        },
                        {
                            "LocalAgent",
                            new BsonDocument
                            {
                                {
                                    "TotalVolume",
                                    new BsonDocument(
                                        "$arrayElemAt",
                                        new BsonArray { "$LocalAgent.CurrentVolume", 0 }
                                    )
                                },
                                {
                                    "TotalRevenue",
                                    new BsonDocument(
                                        "$arrayElemAt",
                                        new BsonArray { "$LocalAgent.CurrentRevenue", 0 }
                                    )
                                },
                                {
                                    "TotalGP",
                                    new BsonDocument(
                                        "$arrayElemAt",
                                        new BsonArray { "$LocalAgent.CurrentGP", 0 }
                                    )
                                },
                                {
                                    "TotalShipment",
                                    new BsonDocument(
                                        "$arrayElemAt",
                                        new BsonArray { "$LocalAgent.CurrentShipment", 0 }
                                    )
                                },
                            }
                        },
                    }
                },
                {
                    "PreviousPeriod",
                    new BsonDocument
                    {
                        {
                            "Nomination",
                            new BsonDocument
                            {
                                {
                                    "TotalVolume",
                                    new BsonDocument(
                                        "$arrayElemAt",
                                        new BsonArray { "$Nomination.PreviousVolume", 0 }
                                    )
                                },
                                {
                                    "TotalRevenue",
                                    new BsonDocument(
                                        "$arrayElemAt",
                                        new BsonArray { "$Nomination.PreviousRevenue", 0 }
                                    )
                                },
                                {
                                    "TotalGP",
                                    new BsonDocument(
                                        "$arrayElemAt",
                                        new BsonArray { "$Nomination.PreviousGP", 0 }
                                    )
                                },
                                {
                                    "TotalShipment",
                                    new BsonDocument(
                                        "$arrayElemAt",
                                        new BsonArray { "$Nomination.PreviousShipment", 0 }
                                    )
                                },
                            }
                        },
                        {
                            "LocalAgent",
                            new BsonDocument
                            {
                                {
                                    "TotalVolume",
                                    new BsonDocument(
                                        "$arrayElemAt",
                                        new BsonArray { "$LocalAgent.PreviousVolume", 0 }
                                    )
                                },
                                {
                                    "TotalRevenue",
                                    new BsonDocument(
                                        "$arrayElemAt",
                                        new BsonArray { "$LocalAgent.PreviousRevenue", 0 }
                                    )
                                },
                                {
                                    "TotalGP",
                                    new BsonDocument(
                                        "$arrayElemAt",
                                        new BsonArray { "$LocalAgent.PreviousGP", 0 }
                                    )
                                },
                                {
                                    "TotalShipment",
                                    new BsonDocument(
                                        "$arrayElemAt",
                                        new BsonArray { "$LocalAgent.PreviousShipment", 0 }
                                    )
                                },
                            }
                        },
                    }
                },
                }
            );

            return new BsonDocument[] { filterValidCases,
                addAgent, facetByAgent, projectFinalOutput 
            };
        }

        private BsonDocument[] LanesHistorySplitAggregationFilter(String regionName, String loginCode)
        {
            // Stage 10
            var lookupCaseRegion = new BsonDocument(
                "$lookup",
                new BsonDocument
                {
                { "from", "Region" },
                { "localField", "Case.Address.Country.Name" },
                { "foreignField", "CountryName" },
                { "as", "Case.Region" },
                }
            );

            // Stage 11
            var matchRegionName = new BsonDocument("$match", new BsonDocument("Case.Region.RegionName", new BsonDocument("$in", new BsonArray { regionName })));

            // Stage 12
            var getResposibleAgent = new BsonDocument(
                "$addFields",
                new BsonDocument(
                    "Agent",
                    new BsonDocument(
                        "$switch",
                        new BsonDocument
                        {
                        {
                            "branches",
                            new BsonArray
                            {
                                new BsonDocument
                                {
                                    { "case", new BsonDocument("$or", new BsonArray { new BsonDocument("$eq", new BsonArray { "$Case.Type", "IMP" }), new BsonDocument("$eq", new BsonArray { "$Case.Type", "DOMESTIC" }), new BsonDocument("$eq", new BsonArray { "$Case.Type", "CROSS" }) }) },
                                    { "then", new BsonDocument("$ifNull", new BsonArray { "$Shipment.ControllingAgent", new BsonDocument("$ifNull", new BsonArray { "$Shipment.SendersLocalClient", "$Shipment.ConsignorDocumentaryAddress" }) }) },
                                },
                                new BsonDocument { { "case", new BsonDocument("$or", new BsonArray { new BsonDocument("$eq", new BsonArray { "$Case.Type", "EXP" }) }) }, { "then", new BsonDocument("$ifNull", new BsonArray { "$Shipment.ControllingAgent", new BsonDocument("$ifNull", new BsonArray { "$Shipment.SendersLocalClient", "$Shipment.ConsigneeDocumentaryAddress" }) }) } },
                            }
                        },
                        { "default", false },
                        }
                    )
                )
            );

            // Stage 13
            var lookupAgentRegion = new BsonDocument(
                "$lookup",
                new BsonDocument
                {
                { "from", "Region" },
                { "localField", "Agent.Country.Name" },
                { "foreignField", "CountryName" },
                { "as", "Agent.Region" },
                }
            );

            // Stage 14
            var addAgent = new BsonDocument("$addFields", new BsonDocument("LocalAgent", new BsonDocument("$eq", new BsonArray { "$Agent.Country.Code", loginCode })));

            // Stage 15
            var facetByAgent = new BsonDocument(
                "$facet",
                new BsonDocument
                {
                {
                    "Nomination",
                    new BsonArray
                    {
                        new BsonDocument("$match", new BsonDocument("LocalAgent", false)),
                        new BsonDocument(
                            "$group",
                            new BsonDocument
                            {
                                { "_id", BsonNull.Value },
                                { "CurrentVolume", new BsonDocument("$sum", new BsonDocument("$cond", new BsonArray { new BsonDocument("$eq", new BsonArray { "$Shipment.Period", "current" }), new BsonDocument("$toDecimal", new BsonDocument("$ifNull", new BsonArray { "$Shipment.TotalVolume", 0 })), 0.0 })) },
                                { "CurrentRevenue", new BsonDocument("$sum", new BsonDocument("$cond", new BsonArray { new BsonDocument("$eq", new BsonArray { "$Shipment.Period", "current" }), new BsonDocument("$toDecimal", new BsonDocument("$ifNull", new BsonArray { "$Shipment.TotalRevenue", 0 })), 0.0 })) },
                                { "CurrentGP", new BsonDocument("$sum", new BsonDocument("$cond", new BsonArray { new BsonDocument("$eq", new BsonArray { "$Shipment.Period", "current" }), new BsonDocument("$toDecimal", new BsonDocument("$ifNull", new BsonArray { "$Shipment.TotalGP", 0 })), 0.0 })) },
                                { "CurrentShipment", new BsonDocument("$sum", new BsonDocument("$cond", new BsonArray { new BsonDocument("$eq", new BsonArray { "$Shipment.Period", "current" }), 1, 0.0 })) },
                                { "PreviousVolume", new BsonDocument("$sum", new BsonDocument("$cond", new BsonArray { new BsonDocument("$eq", new BsonArray { "$Shipment.Period", "previous" }), new BsonDocument("$toDecimal", new BsonDocument("$ifNull", new BsonArray { "$Shipment.TotalVolume", 0 })), 0.0 })) },
                                { "PreviousRevenue", new BsonDocument("$sum", new BsonDocument("$cond", new BsonArray { new BsonDocument("$eq", new BsonArray { "$Shipment.Period", "previous" }), new BsonDocument("$toDecimal", new BsonDocument("$ifNull", new BsonArray { "$Shipment.TotalRevenue", 0 })), 0.0 })) },
                                { "PreviousGP", new BsonDocument("$sum", new BsonDocument("$cond", new BsonArray { new BsonDocument("$eq", new BsonArray { "$Shipment.Period", "previous" }), new BsonDocument("$toDecimal", new BsonDocument("$ifNull", new BsonArray { "$Shipment.TotalGP", 0 })), 0.0 })) },
                                { "PreviousShipment", new BsonDocument("$sum", new BsonDocument("$cond", new BsonArray { new BsonDocument("$eq", new BsonArray { "$Shipment.Period", "previous" }), 1, 0.0 })) },
                            }
                        ),
                    }
                },
                {
                    "LocalAgent",
                    new BsonArray
                    {
                        new BsonDocument("$match", new BsonDocument("LocalAgent", true)),
                        new BsonDocument(
                            "$group",
                            new BsonDocument
                            {
                                { "_id", BsonNull.Value },
                                { "CurrentVolume", new BsonDocument("$sum", new BsonDocument("$cond", new BsonArray { new BsonDocument("$eq", new BsonArray { "$Shipment.Period", "current" }), new BsonDocument("$toDecimal", new BsonDocument("$ifNull", new BsonArray { "$Shipment.TotalVolume", 0 })), 0.0 })) },
                                { "CurrentRevenue", new BsonDocument("$sum", new BsonDocument("$cond", new BsonArray { new BsonDocument("$eq", new BsonArray { "$Shipment.Period", "current" }), new BsonDocument("$toDecimal", new BsonDocument("$ifNull", new BsonArray { "$Shipment.TotalRevenue", 0 })), 0.0 })) },
                                { "CurrentGP", new BsonDocument("$sum", new BsonDocument("$cond", new BsonArray { new BsonDocument("$eq", new BsonArray { "$Shipment.Period", "current" }), new BsonDocument("$toDecimal", new BsonDocument("$ifNull", new BsonArray { "$Shipment.TotalGP", 0 })), 0.0 })) },
                                { "CurrentShipment", new BsonDocument("$sum", new BsonDocument("$cond", new BsonArray { new BsonDocument("$eq", new BsonArray { "$Shipment.Period", "current" }), 1, 0.0 })) },
                                { "PreviousVolume", new BsonDocument("$sum", new BsonDocument("$cond", new BsonArray { new BsonDocument("$eq", new BsonArray { "$Shipment.Period", "previous" }), new BsonDocument("$toDecimal", new BsonDocument("$ifNull", new BsonArray { "$Shipment.TotalVolume", 0 })), 0.0 })) },
                                { "PreviousRevenue", new BsonDocument("$sum", new BsonDocument("$cond", new BsonArray { new BsonDocument("$eq", new BsonArray { "$Shipment.Period", "previous" }), new BsonDocument("$toDecimal", new BsonDocument("$ifNull", new BsonArray { "$Shipment.TotalRevenue", 0 })), 0.0 })) },
                                { "PreviousGP", new BsonDocument("$sum", new BsonDocument("$cond", new BsonArray { new BsonDocument("$eq", new BsonArray { "$Shipment.Period", "previous" }), new BsonDocument("$toDecimal", new BsonDocument("$ifNull", new BsonArray { "$Shipment.TotalGP", 0 })), 0.0 })) },
                                { "PreviousShipment", new BsonDocument("$sum", new BsonDocument("$cond", new BsonArray { new BsonDocument("$eq", new BsonArray { "$Shipment.Period", "previous" }), 1, 0.0 })) },
                            }
                        ),
                    }
                },
                }
            );

            // Stage 16
            var projectFinalOutput = new BsonDocument(
                "$project",
                new BsonDocument
                {
                {
                    "CurrentPeriod",
                    new BsonDocument
                    {
                        {
                            "Nomination",
                            new BsonDocument
                            {
                                { "TotalVolume", new BsonDocument("$arrayElemAt", new BsonArray { "$Nomination.CurrentVolume", 0 }) },
                                { "TotalRevenue", new BsonDocument("$arrayElemAt", new BsonArray { "$Nomination.CurrentRevenue", 0 }) },
                                { "TotalGP", new BsonDocument("$arrayElemAt", new BsonArray { "$Nomination.CurrentGP", 0 }) },
                                { "TotalShipment", new BsonDocument("$arrayElemAt", new BsonArray { "$Nomination.CurrentShipment", 0 }) },
                            }
                        },
                        {
                            "LocalAgent",
                            new BsonDocument
                            {
                                { "TotalVolume", new BsonDocument("$arrayElemAt", new BsonArray { "$LocalAgent.CurrentVolume", 0 }) },
                                { "TotalRevenue", new BsonDocument("$arrayElemAt", new BsonArray { "$LocalAgent.CurrentRevenue", 0 }) },
                                { "TotalGP", new BsonDocument("$arrayElemAt", new BsonArray { "$LocalAgent.CurrentGP", 0 }) },
                                { "TotalShipment", new BsonDocument("$arrayElemAt", new BsonArray { "$LocalAgent.CurrentShipment", 0 }) },
                            }
                        },
                    }
                },
                {
                    "PreviousPeriod",
                    new BsonDocument
                    {
                        {
                            "Nomination",
                            new BsonDocument
                            {
                                { "TotalVolume", new BsonDocument("$arrayElemAt", new BsonArray { "$Nomination.PreviousVolume", 0 }) },
                                { "TotalRevenue", new BsonDocument("$arrayElemAt", new BsonArray { "$Nomination.PreviousRevenue", 0 }) },
                                { "TotalGP", new BsonDocument("$arrayElemAt", new BsonArray { "$Nomination.PreviousGP", 0 }) },
                                { "TotalShipment", new BsonDocument("$arrayElemAt", new BsonArray { "$Nomination.PreviousShipment", 0 }) },
                            }
                        },
                        {
                            "LocalAgent",
                            new BsonDocument
                            {
                                { "TotalVolume", new BsonDocument("$arrayElemAt", new BsonArray { "$LocalAgent.PreviousVolume", 0 }) },
                                { "TotalRevenue", new BsonDocument("$arrayElemAt", new BsonArray { "$LocalAgent.PreviousRevenue", 0 }) },
                                { "TotalGP", new BsonDocument("$arrayElemAt", new BsonArray { "$LocalAgent.PreviousGP", 0 }) },
                                { "TotalShipment", new BsonDocument("$arrayElemAt", new BsonArray { "$LocalAgent.PreviousShipment", 0 }) },
                            }
                        },
                    }
                },
                }
            );

            return new BsonDocument[]
            {
                lookupCaseRegion, 
                matchRegionName, 
                getResposibleAgent, 
                lookupAgentRegion, 
                addAgent, 
                facetByAgent, 
                projectFinalOutput
            };
        }

        private BsonDocument[] CountryPortHistoryDevelopmentAggregationFilter(Type type, String filterValue)
        {
            String groupByKey;

            switch (type)
            {
                case Type.Port:
                    groupByKey = "Case.Address.Port.Name";
                    break;
                default:
                    groupByKey = "Case.Address.Country.Name";
                    break;
            }

            // Stage 10
            var filterValidCases = new BsonDocument(
                "$match",
                new BsonDocument
                {
                    { groupByKey, filterValue == "-" ? BsonNull.Value : filterValue },
                }
            );

            // Stage 11
            var addYearMonth = new BsonDocument(
                    "$addFields",
                    new BsonDocument
                    {
                    { "Year", new BsonDocument("$dateToString", new BsonDocument { { "format", "%Y" }, { "date", "$Shipment.Date" } }) },
                    { "Month", new BsonDocument("$dateToString", new BsonDocument { { "format", "%m" }, { "date", "$Shipment.Date" } }) },
                    }
                );

            // Stage 12
            var groupMetric = new BsonDocument(
                "$group",
                new BsonDocument
                {
                    {
                        "_id",
                        new BsonDocument
                        {
                            {
                                "Year",
                                new BsonDocument("$toString", new BsonDocument(
                                    "$cond",
                                    new BsonDocument
                                    {
                                        {
                                            "if",
                                            new BsonDocument(
                                                "$eq",
                                                new BsonArray { "$Shipment.Period", "previous" }
                                            )
                                        },
                                        {
                                            "then",
                                            new BsonDocument(
                                                "$add",
                                                new BsonArray { new BsonDocument("$toInt", "$Year"), 1 }
                                            )
                                        },
                                        { "else", "$Year" },
                                    }
                                ))
                            },
                            { "Month", "$Month" },
                            { "Name", "$" + groupByKey },
                        }
                    },
                    {
                        "totalCurrentRevenue",
                        new BsonDocument(
                            "$sum",
                            new BsonDocument(
                                "$cond",
                                new BsonArray
                                {
                                    new BsonDocument("$eq", new BsonArray { "$Shipment.Period", "current" }),
                                    new BsonDocument("$toDouble", new BsonDocument("$ifNull", new BsonArray { "$Shipment.TotalRevenue", 0 })),
                                    new BsonDocument("$toDouble", 0),
                                }
                            )
                        )
                    },
                    {
                        "totalCurrentGp",
                        new BsonDocument(
                            "$sum",
                            new BsonDocument(
                                "$cond",
                                new BsonArray
                                {
                                    new BsonDocument("$eq", new BsonArray { "$Shipment.Period", "current" }),
                                    new BsonDocument("$toDouble", new BsonDocument("$ifNull", new BsonArray { "$Shipment.TotalGP", 0 })),
                                     new BsonDocument("$toDouble", 0),
                                }
                            )
                        )
                    },
                    {
                        "totalCurrentVolume",
                        new BsonDocument(
                            "$sum",
                            new BsonDocument(
                                "$cond",
                                new BsonArray
                                {
                                    new BsonDocument("$eq", new BsonArray { "$Shipment.Period", "current" }),
                                    new BsonDocument("$toDouble", new BsonDocument("$ifNull", new BsonArray { "$Shipment.TotalVolume", 0 })),
                                    new BsonDocument("$toDouble", 0),
                                }
                            )
                        )
                    },
                    { "totalCurrentShipment", new BsonDocument("$sum", new BsonDocument("$cond", new BsonArray { new BsonDocument("$eq", new BsonArray { "$Shipment.Period", "current" }), 1, 0 })) },
                    {
                        "totalPreviousRevenue",
                        new BsonDocument(
                            "$sum",
                            new BsonDocument(
                                "$cond",
                                new BsonArray
                                {
                                    new BsonDocument("$eq", new BsonArray { "$Shipment.Period", "previous" }),
                                    new BsonDocument("$toDouble", new BsonDocument("$ifNull", new BsonArray { "$Shipment.TotalRevenue", 0 })),
                                    new BsonDocument("$toDouble", 0),
                                }
                            )
                        )
                    },
                    {
                        "totalPreviousGp",
                        new BsonDocument(
                            "$sum",
                            new BsonDocument(
                                "$cond",
                                new BsonArray
                                {
                                    new BsonDocument("$eq", new BsonArray { "$Shipment.Period", "previous" }),
                                    new BsonDocument("$toDouble", new BsonDocument("$ifNull", new BsonArray { "$Shipment.TotalGP", 0 })),
                                    new BsonDocument("$toDouble", 0),
                                }
                            )
                        )
                    },
                    {
                        "totalPreviousVolume",
                        new BsonDocument(
                            "$sum",
                            new BsonDocument(
                                "$cond",
                                new BsonArray
                                {
                                    new BsonDocument("$eq", new BsonArray { "$Shipment.Period", "previous" }),
                                    new BsonDocument("$toDouble", new BsonDocument("$ifNull", new BsonArray { "$Shipment.TotalVolume", 0 })),
                                    new BsonDocument("$toDouble", 0),
                                }
                            )
                        )
                    },
                    { "totalPreviousShipment", new BsonDocument("$sum", new BsonDocument("$cond", new BsonArray { new BsonDocument("$eq", new BsonArray { "$Shipment.Period", "previous" }), 1, 0 })) },
                }
            );

            // Stage 13
            var groupMonthYear = new BsonDocument(
                "$group",
                new BsonDocument
                {
                    { "_id", new BsonDocument("Name", "$_id.Name") },
                    {
                        "Data",
                        new BsonDocument(
                            "$push",
                            new BsonDocument
                            {
                                { "Year", "$_id.Year" },
                                { "Month", "$_id.Month" },
                                {
                                    "Current",
                                    new BsonDocument
                                    {
                                        { "Revenue", "$totalCurrentRevenue" },
                                        { "Gp", "$totalCurrentGp" },
                                        { "Volume", "$totalCurrentVolume" },
                                        { "Shipment", "$totalCurrentShipment" },
                                    }
                                },
                                {
                                    "Previous",
                                    new BsonDocument
                                    {
                                        { "Revenue", "$totalPreviousRevenue" },
                                        { "Gp", "$totalPreviousGp" },
                                        { "Volume", "$totalPreviousVolume" },
                                        { "Shipment", "$totalPreviousShipment" },
                                    }
                                },
                            }
                        )
                    },
                }
            );

            // Stage 14
            var averageResult = new BsonDocument(
                "$project",
                new BsonDocument
                {
                    {
                        "_id",
                        new BsonDocument
                        {
                            { "Name", "$_id.Name" },
                            { "avgCurrentRevenue", new BsonDocument("$avg", "$Data.Current.Revenue") },
                            { "avgCurrentGp", new BsonDocument("$avg", "$Data.Current.Gp") },
                            { "avgCurrentShipment", new BsonDocument("$avg", "$Data.Current.Shipment") },
                            { "avgCurrentVolume", new BsonDocument("$avg", "$Data.Current.Volume") },
                            { "avgPreviousRevenue", new BsonDocument("$avg", "$Data.Previous.Revenue") },
                            { "avgPreviousGp", new BsonDocument("$avg", "$Data.Previous.Gp") },
                            { "avgPreviousShipment", new BsonDocument("$avg", "$Data.Previous.Shipment") },
                            { "avgPreviousVolume", new BsonDocument("$avg", "$Data.Previous.Volume") },

                        }
                    },
                    { "Data", "$Data" },
                }
            );

            return new BsonDocument[]
            {
                filterValidCases, addYearMonth, groupMetric, groupMonthYear, averageResult
            };
        }

        private BsonDocument[] LanesHistoryDevelopmentAggregationFilter(String filterValue)
        {
            // Stage 10
            var lookupRegion = new BsonDocument(
                "$lookup",
                new BsonDocument
                {
                { "from", "Region" },
                { "localField", "Case.Address.Country.Code" },
                { "foreignField", "CountryCode" },
                { "as", "Region" },
                }
            );

            // Stage 11
            var unwindRegion = new BsonDocument("$unwind", new BsonDocument("path", "$Region"));

            // Stage 12
            var matchRegion = new BsonDocument("$match", new BsonDocument("Region.RegionName", filterValue ));

            // Stage 13
            var addDateField = new BsonDocument("$addFields", new BsonDocument { { "Year", new BsonDocument("$dateToString", new BsonDocument { { "format", "%Y" }, { "date", "$Shipment.Date" } }) }, { "Month", new BsonDocument("$dateToString", new BsonDocument { { "format", "%m" }, { "date", "$Shipment.Date" } }) } });

            // Stage 14
            var groupByPeriod = new BsonDocument(
                "$group",
                new BsonDocument
                {
                {
                    "_id",
                    new BsonDocument
                    {
                        {
                            "Year",
                            new BsonDocument("$toString", new BsonDocument(
                                "$cond",
                                new BsonDocument
                                {
                                    {
                                        "if",
                                        new BsonDocument(
                                            "$eq",
                                            new BsonArray { "$Shipment.Period", "previous" }
                                        )
                                    },
                                    {
                                        "then",
                                        new BsonDocument(
                                            "$add",
                                            new BsonArray { new BsonDocument("$toInt", "$Year"), 1 }
                                        )
                                    },
                                    { "else", "$Year" },
                                }
                            ))
                        },
                        { "Month", "$Month" },
                        { "Region", "$Region.RegionName" },
                    }
                },
                { "totalCurrentRevenue", new BsonDocument("$sum", new BsonDocument("$cond", new BsonArray { new BsonDocument("$eq", new BsonArray { "$Shipment.Period", "current" }), new BsonDocument("$toDouble", new BsonDocument("$ifNull", new BsonArray { "$Shipment.TotalRevenue", 0 })), new BsonDocument("$toDouble", 0) })) },
                { "totalCurrentGp", new BsonDocument("$sum", new BsonDocument("$cond", new BsonArray { new BsonDocument("$eq", new BsonArray { "$Shipment.Period", "current" }), new BsonDocument("$toDouble", new BsonDocument("$ifNull", new BsonArray { "$Shipment.TotalGP", 0 })), new BsonDocument("$toDouble", 0) })) },
                { "totalCurrentVolume", new BsonDocument("$sum", new BsonDocument("$cond", new BsonArray { new BsonDocument("$eq", new BsonArray { "$Shipment.Period", "current" }), new BsonDocument("$toDouble", new BsonDocument("$ifNull", new BsonArray { "$Shipment.TotalVolume", 0 })), new BsonDocument("$toDouble", 0) })) },
                { "totalCurrentShipment", new BsonDocument("$sum", new BsonDocument("$cond", new BsonArray { new BsonDocument("$eq", new BsonArray { "$Shipment.Period", "current" }), 1, 0 })) },
                { "totalPreviousRevenue", new BsonDocument("$sum", new BsonDocument("$cond", new BsonArray { new BsonDocument("$eq", new BsonArray { "$Shipment.Period", "previous" }), new BsonDocument("$toDouble", new BsonDocument("$ifNull", new BsonArray { "$Shipment.TotalRevenue", 0 })), new BsonDocument("$toDouble", 0) })) },
                { "totalPreviousGp", new BsonDocument("$sum", new BsonDocument("$cond", new BsonArray { new BsonDocument("$eq", new BsonArray { "$Shipment.Period", "previous" }), new BsonDocument("$toDouble", new BsonDocument("$ifNull", new BsonArray { "$Shipment.TotalGP", 0 })), new BsonDocument("$toDouble", 0) })) },
                { "totalPreviousVolume", new BsonDocument("$sum", new BsonDocument("$cond", new BsonArray { new BsonDocument("$eq", new BsonArray { "$Shipment.Period", "previous" }), new BsonDocument("$toDouble", new BsonDocument("$ifNull", new BsonArray { "$Shipment.TotalVolume", 0 })), new BsonDocument("$toDouble", 0) })) },
                { "totalPreviousShipment", new BsonDocument("$sum", new BsonDocument("$cond", new BsonArray { new BsonDocument("$eq", new BsonArray { "$Shipment.Period", "previous" }), 1, 0 })) },
                }
            );

            // Stage 15
            var groupByRegion = new BsonDocument(
                "$group",
                new BsonDocument
                {
                { "_id", new BsonDocument("Region", "$_id.Region") },
                {
                    "Data",
                    new BsonDocument(
                        "$push",
                        new BsonDocument
                        {
                            { "Year", "$_id.Year" },
                            { "Month", "$_id.Month" },
                            {
                                "Current",
                                new BsonDocument
                                {
                                    { "Revenue", "$totalCurrentRevenue" },
                                    { "Gp", "$totalCurrentGp" },
                                    { "Volume", "$totalCurrentVolume" },
                                    { "Shipment", "$totalCurrentShipment" },
                                }
                            },
                            {
                                "Previous",
                                new BsonDocument
                                {
                                    { "Revenue", "$totalPreviousRevenue" },
                                    { "Gp", "$totalPreviousGp" },
                                    { "Volume", "$totalPreviousVolume" },
                                    { "Shipment", "$totalPreviousShipment" },
                                }
                            },
                        }
                    )
                },
                }
            );

            // Stage 16
            var projectFinalOutput = new BsonDocument(
                "$project",
                new BsonDocument
                {
                {
                    "_id",
                    new BsonDocument
                    {
                        { "Name", "$_id.Region" },
                        { "avgCurrentRevenue", new BsonDocument("$avg", "$Data.Current.Revenue") },
                        { "avgCurrentGp", new BsonDocument("$avg", "$Data.Current.Gp") },
                        { "avgCurrentShipment", new BsonDocument("$avg", "$Data.Current.Shipment") },
                        { "avgCurrentVolume", new BsonDocument("$avg", "$Data.Current.Volume") },
                        { "avgPreviousRevenue", new BsonDocument("$avg", "$Data.Previous.Revenue") },
                        { "avgPreviousGp", new BsonDocument("$avg", "$Data.Previous.Gp") },
                        { "avgPreviousShipment", new BsonDocument("$avg", "$Data.Previous.Shipment") },
                        { "avgPreviousVolume", new BsonDocument("$avg", "$Data.Previous.Volume") },
                    }
                },
                { "Data", "$Data" },
                }
            );

            return new BsonDocument[] { lookupRegion, unwindRegion, matchRegion, addDateField, groupByPeriod, groupByRegion, projectFinalOutput };
        }
        private BsonDocument[] CarrierAggregationFilter(ControlTowerFilterDto? controlTowerFilter)
        {
            var key = controlTowerFilter?.DataCategory switch
            {
                { Shipments: true } => "CurrentShipment",
                { Revenue: true } => "CurrentRevenue",
                { GrossProfit: true } => "CurrentGP",
                _ => "CurrentVolume"
            };

            // Stage 10 - 15
            var filterForCarrier = new BsonDocument("$unwind", "$Shipment.TransportLegCollection.TransportLeg");
            var matchExistingCompany = new BsonDocument(
                        "$match",
                        new BsonDocument(
                            "Shipment.TransportLegCollection.TransportLeg.Carrier.CompanyName",
                            new BsonDocument
                            {
                    { "$exists", true },
                    {
                        "$nin",
                        new BsonArray { BsonNull.Value, "" }
                    },
                            }
                        )
                    );
            var groupByCarrierCompanyName = new BsonDocument(
                "$group",
                new BsonDocument
                {
                { "_id", "$Shipment.TransportLegCollection.TransportLeg.Carrier.CompanyName" },
                { "CurrentVolume", new BsonDocument("$sum", new BsonDocument("$cond", new BsonArray { new BsonDocument("$eq", new BsonArray { "$Shipment.Period", "current" }), new BsonDocument("$toDecimal", new BsonDocument("$ifNull", new BsonArray { "$Shipment.TotalVolume", 0 })), new BsonDocument("$toDecimal", 0) })) },
                { "CurrentRevenue", new BsonDocument("$sum", new BsonDocument("$cond", new BsonArray { new BsonDocument("$eq", new BsonArray { "$Shipment.Period", "current" }), new BsonDocument("$toDecimal", new BsonDocument("$ifNull", new BsonArray { "$Shipment.TotalRevenue", 0 })), new BsonDocument("$toDecimal", 0) })) },
                { "CurrentGP", new BsonDocument("$sum", new BsonDocument("$cond", new BsonArray { new BsonDocument("$eq", new BsonArray { "$Shipment.Period", "current" }), new BsonDocument("$toDecimal", new BsonDocument("$ifNull", new BsonArray { "$Shipment.TotalGP", 0 })), new BsonDocument("$toDecimal", 0) })) },
                { "CurrentShipment", new BsonDocument("$sum", new BsonDocument("$cond", new BsonArray { new BsonDocument("$eq", new BsonArray { "$Shipment.Period", "current" }), 1, 0 })) },
                { "PreviousVolume", new BsonDocument("$sum", new BsonDocument("$cond", new BsonArray { new BsonDocument("$eq", new BsonArray { "$Shipment.Period", "previous" }), new BsonDocument("$toDecimal", new BsonDocument("$ifNull", new BsonArray { "$Shipment.TotalVolume", 0 })), new BsonDocument("$toDecimal", 0) })) },
                { "PreviousRevenue", new BsonDocument("$sum", new BsonDocument("$cond", new BsonArray { new BsonDocument("$eq", new BsonArray { "$Shipment.Period", "previous" }), new BsonDocument("$toDecimal", new BsonDocument("$ifNull", new BsonArray { "$Shipment.TotalRevenue", 0 })), new BsonDocument("$toDecimal", 0) })) },
                { "PreviousGP", new BsonDocument("$sum", new BsonDocument("$cond", new BsonArray { new BsonDocument("$eq", new BsonArray { "$Shipment.Period", "previous" }), new BsonDocument("$toDecimal", new BsonDocument("$ifNull", new BsonArray { "$Shipment.TotalGP", 0 })), new BsonDocument("$toDecimal", 0) })) },
                { "PreviousShipment", new BsonDocument("$sum", new BsonDocument("$cond", new BsonArray { new BsonDocument("$eq", new BsonArray { "$Shipment.Period", "previous" }), 1, 0 })) },
                }
            );
            var sortByKey = new BsonDocument("$sort", new BsonDocument(key, -1));
            var summarizeField = new BsonDocument(
                "$facet",
                new BsonDocument
                {
                {
                    "Summary",
                    new BsonArray
                    {
                        new BsonDocument(
                            "$group",
                            new BsonDocument
                            {
                                { "_id", BsonNull.Value },
                                { "OverallShipment", new BsonDocument("$sum", "$CurrentShipment") },
                                { "OverallRevenue", new BsonDocument("$sum", "$CurrentRevenue") },
                                { "OverallGP", new BsonDocument("$sum", "$CurrentGP") },
                                { "OverallVolume", new BsonDocument("$sum", "$CurrentVolume") },
                                { "PreviousShipment", new BsonDocument("$sum", "$PreviousShipment") },
                                { "PreviousRevenue", new BsonDocument("$sum", "$PreviousRevenue") },
                                { "PreviousGP", new BsonDocument("$sum", "$PreviousGP") },
                                { "PreviousVolume", new BsonDocument("$sum", "$PreviousVolume") },
                                { "OverallShipmentDifference", new BsonDocument("$sum", new BsonDocument("$subtract", new BsonArray { "$CurrentShipment", "$PreviousShipment" })) },
                                { "OverallRevenueDifference", new BsonDocument("$sum", new BsonDocument("$subtract", new BsonArray { "$CurrentRevenue", "$PreviousRevenue" })) },
                                { "OverallGPDifference", new BsonDocument("$sum", new BsonDocument("$subtract", new BsonArray { "$CurrentGP", "$PreviousGP" })) },
                                { "OverallVolumeDifference", new BsonDocument("$sum", new BsonDocument("$subtract", new BsonArray { "$CurrentVolume", "$PreviousVolume" })) },
                                { "OverallCarrier", new BsonDocument("$sum", new BsonDocument("$cond", new BsonArray { new BsonDocument("$gt", new BsonArray { key, 0 }), 1, 0 })) },
                            }
                        ),
                    }
                },
                { "QueryResults", new BsonArray() },
                }
            );
            var projectField = new BsonDocument(
                "$project",
                new BsonDocument
                {
                { "Summary", new BsonDocument("$first", "$Summary") },
                {
                    "QueryResults",
                    new BsonDocument(
                        "$map",
                        new BsonDocument
                        {
                            { "input", new BsonDocument("$concatArrays", new BsonArray { "$QueryResults" }) },
                            { "as", "company" },
                            {
                                "in",
                                new BsonDocument
                                {
                                    { "_id", "$$company._id" },
                                    { "CurrentVolume", "$$company.CurrentVolume" },
                                    { "PreviousVolume", "$$company.PreviousVolume" },
                                    { "CurrentShipment", "$$company.CurrentShipment" },
                                    { "PreviousShipment", "$$company.PreviousShipment" },
                                    { "CurrentRevenue", "$$company.CurrentRevenue" },
                                    { "PreviousRevenue", "$$company.PreviousRevenue" },
                                    { "CurrentGP", "$$company.CurrentGP" },
                                    { "PreviousGP", "$$company.PreviousGP" },
                                }
                            },
                        }
                    )
                },
                }
            );
            var finalOutput = new BsonDocument(
                "$addFields",
                new BsonDocument(
                    "QueryResults",
                    new BsonDocument(
                        "$map",
                        new BsonDocument
                        {
                        { "input", "$QueryResults" },
                        { "as", "result" },
                        {
                            "in",
                            new BsonDocument(
                                "$mergeObjects",
                                new BsonArray
                                {
                                    "$$result",
                                    new BsonDocument
                                    {
                                        {
                                            "percentageVolumeCurrentPeriod",
                                            new BsonDocument(
                                                "$abs",
                                                new BsonDocument(
                                                    "$toDecimal",
                                                    new BsonDocument(
                                                        "$cond",
                                                        new BsonDocument
                                                        {
                                                            { "if", new BsonDocument("$gt", new BsonArray { "$Summary.OverallVolume", new BsonDocument("$toDecimal", 0) }) },
                                                            { "then", new BsonDocument("$multiply", new BsonArray { new BsonDocument("$toDecimal", new BsonDocument("$divide", new BsonArray { "$$result.CurrentVolume", "$Summary.OverallVolume" })), 100 }) },
                                                            { "else", new BsonDocument("$toDecimal", 0) },
                                                        }
                                                    )
                                                )
                                            )
                                        },
                                        {
                                            "percentageRevenueCurrentPeriod",
                                            new BsonDocument(
                                                "$abs",
                                                new BsonDocument(
                                                    "$toDecimal",
                                                    new BsonDocument(
                                                        "$cond",
                                                        new BsonDocument
                                                        {
                                                            { "if", new BsonDocument("$gt", new BsonArray { "$Summary.OverallRevenue", new BsonDocument("$toDecimal", 0) }) },
                                                            { "then", new BsonDocument("$multiply", new BsonArray { new BsonDocument("$toDecimal", new BsonDocument("$divide", new BsonArray { "$$result.CurrentRevenue", "$Summary.OverallRevenue" })), 100 }) },
                                                            { "else", new BsonDocument("$toDecimal", 0) },
                                                        }
                                                    )
                                                )
                                            )
                                        },
                                        {
                                            "percentageShipmentCurrentPeriod",
                                            new BsonDocument(
                                                "$abs",
                                                new BsonDocument(
                                                    "$toDecimal",
                                                    new BsonDocument(
                                                        "$cond",
                                                        new BsonDocument
                                                        {
                                                            { "if", new BsonDocument("$gt", new BsonArray { "$Summary.OverallShipment", new BsonDocument("$toDecimal", 0) }) },
                                                            { "then", new BsonDocument("$multiply", new BsonArray { new BsonDocument("$toDecimal", new BsonDocument("$divide", new BsonArray { "$$result.CurrentShipment", "$Summary.OverallShipment" })), 100 }) },
                                                            { "else", new BsonDocument("$toDecimal", 0) },
                                                        }
                                                    )
                                                )
                                            )
                                        },
                                        {
                                            "percentageGPCurrentPeriod",
                                            new BsonDocument(
                                                "$abs",
                                                new BsonDocument(
                                                    "$toDecimal",
                                                    new BsonDocument(
                                                        "$cond",
                                                        new BsonDocument
                                                        {
                                                            { "if", new BsonDocument("$gt", new BsonArray { "$Summary.OverallGP", new BsonDocument("$toDecimal", 0) }) },
                                                            { "then", new BsonDocument("$multiply", new BsonArray { new BsonDocument("$toDecimal", new BsonDocument("$divide", new BsonArray { "$$result.CurrentGP", "$Summary.OverallGP" })), 100 }) },
                                                            { "else", new BsonDocument("$toDecimal", 0) },
                                                        }
                                                    )
                                                )
                                            )
                                        },
                                    },
                                }
                            )
                        },
                        }
                    )
                )
            );

            return new BsonDocument[] { filterForCarrier, matchExistingCompany, groupByCarrierCompanyName, sortByKey, summarizeField, projectField, finalOutput };
        }
        private enum Type
        {
            Country, Port, Lane
        }

        #endregion
    }
}
