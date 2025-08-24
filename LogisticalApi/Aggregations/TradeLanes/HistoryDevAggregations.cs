using LogisticalApi.Models.CargowiseData;
using MongoDB.Bson;
using MongoDB.Driver;
using LogisticalApi.Dtos;
using CargowiseLibrary.UniversalShipment;
using LogisticalApi.Models.Settings;
using Microsoft.Extensions.Options;


namespace LogisticalApi.Aggregations.TradeLanes
{
    public class HistoryDevAggregations
    {

        private readonly IMongoCollection<CargowiseUniversalShipment> _universalShipmentCollection;
        private const string _collectionName = "UniversalShipments";
        public HistoryDevAggregations(IMongoClient mongoClient, IOptions<AppSettings> appSettings)
        {
            IMongoDatabase database = mongoClient.GetDatabase(appSettings.Value.DbName);
            _universalShipmentCollection = database.GetCollection<CargowiseUniversalShipment>(_collectionName);
        }


        BsonDocument addShipmentForwarding =
                    new BsonDocument("$addFields",
                    new BsonDocument("shipmentForwarding",
                    new BsonDocument("$filter",
                    new BsonDocument
                                {
                                    { "input", "$UniversalShipmentData.Shipment.DataContext.DataSourceCollection" },
                                    { "as", "shipmentData" },
                                    { "cond",
                     new BsonDocument("$eq",
                     new BsonArray
                                        {
                                            "$$shipmentData.Type",
                                            "ForwardingShipment"
                                        }) }
                               })));


        BsonDocument addMatchingSubShipments =
            new BsonDocument("$addFields",
            new BsonDocument("matchingSubShipments",
            new BsonDocument("$filter",
            new BsonDocument
                        {
                                    { "input", "$UniversalShipmentData.Shipment.SubShipmentCollection" },
                                    { "as", "subShipment" },
                                    { "cond",
                    new BsonDocument("$and",
                    new BsonArray
                                        {
                                            new BsonDocument("$anyElementTrue",
                                            new BsonDocument("$map",
                                            new BsonDocument
                                                    {
                                                        { "input", "$$subShipment.DataContext.DataSourceCollection" },
                                                        { "as", "dataSource" },
                                                        { "in",
                                            new BsonDocument("$and",
                                            new BsonArray
                                                            {
                                                                new BsonDocument("$eq",
                                                                new BsonArray
                                                                    {
                                                                        "$$dataSource.Type",
                                                                        "ForwardingShipment"
                                                                    }),
                                                                new BsonDocument("$eq",
                                                                new BsonArray
                                                                    {
                                                                        "$$dataSource.Key",
                                                                        new BsonDocument("$arrayElemAt",
                                                                        new BsonArray
                                                                            {
                                                                                "$shipmentForwarding.Key",
                                                                                0
                                                                            })
                                                                    })
                                                            }) }
                                                    }))
                                        }) }
                        })));

        BsonDocument addShipment =
            new BsonDocument("$addFields",
            new BsonDocument("Shipment",
            new BsonDocument("$cond",
            new BsonDocument
                        {
                                    { "if",
                    new BsonDocument("$gt",
                    new BsonArray
                                        {
                                            new BsonDocument("$size",
                                            new BsonDocument("$ifNull",
                                            new BsonArray
                                                    {
                                                        "$matchingSubShipments",
                                                        new BsonArray()
                                                    })),
                                            0
                                        }) },
                                    { "then",
                    new BsonDocument("$arrayElemAt",
                    new BsonArray
                                        {
                                            "$matchingSubShipments",
                                            0
                                        }) },
                                    { "else", "$UniversalShipmentData.Shipment" }
                        })));

        public async Task<CountriesHistoryDevelopmentDto> GetHistoryDevelopmentByCountries(ControlTowerFilterDto? controlTowerFilter,
        DateType dateType, string countryCode, string start, string end
        )
        {
            DateTime startDate = DateTime.Parse(start);
            DateTime endDate = DateTime.Parse(end);
            DateTime prevStartDate = startDate.AddYears(-1);
            DateTime prevEndDate = endDate.AddYears(-1);
            CountriesHistoryDevelopmentDto countriesHistoryDevelopmentDto = new CountriesHistoryDevelopmentDto();

            try
            {
                var matchDateType =
                   new BsonDocument("$match",
                   new BsonDocument
                       {
                           { "Shipment.DateCollection",
                   new BsonDocument("$elemMatch",
                   new BsonDocument
                               {
                                   { "Type", dateType },
                                   { "Value",
                   new BsonDocument("$ne", "") }
                               }) },
                           { "Shipment.JobCosting",
                   new BsonDocument("$ne", BsonNull.Value) },
                           { "Shipment",
                   new BsonDocument("$ne", BsonNull.Value) }
                       });


                var baseProjection =
                  new BsonDocument("$project",
                  new BsonDocument
                      {
                          { "Shipment.JobCosting", 1 },
                          { "Shipment.TransportMode", 1 },
                          { "Shipment.ContainerMode", 1 },
                          { "Shipment.TotalVolume", 1 },
                          { "Shipment.TotalVolumeUnit", 1 },
                          { "Shipment.TotalWeight", 1 },
                          { "Shipment.TotalWeightUnit", 1 },
                          { "Shipment.Branch", "$Shipment.DataContext.Company.Code" },
                          { "Shipment.OrganizationAddressCollection", 1 },
                          { "Shipment.DateCollection",
                  new BsonDocument("$mergeObjects",
                  new BsonDocument("$filter",
                  new BsonDocument
                                  {
                                      { "input", "$Shipment.DateCollection" },
                                      { "as", "item" },
                                      { "cond",
                  new BsonDocument("$eq",
                  new BsonArray
                                          {
                                              "$$item.Type",
                                              dateType
                                          }) }
                                  })) }
                      });

                var getDateString =
                      new BsonDocument("$project",
                      new BsonDocument
                          {
                              { "Shipment.JobCosting", 1 },
                              { "Shipment.TransportMode", 1 },
                              { "Shipment.ContainerMode", 1 },
                              { "Shipment.TotalVolume", 1 },
                              { "Shipment.TotalVolumeUnit", 1 },
                              { "Shipment.TotalWeight", 1 },
                              { "Shipment.TotalWeightUnit", 1 },
                              { "Shipment.Branch", 1 },
                              { "Shipment.AddressCollection", "$Shipment.OrganizationAddressCollection" },
                              { "Shipment.DateCollection",
                      new BsonDocument("$dateFromString",
                      new BsonDocument("dateString", "$Shipment.DateCollection.Value")) }
                          });


                var getOrgAddresses =
                   new BsonDocument("$project",
                   new BsonDocument
                       {
                           { "Shipment.JobCosting", 1 },
                           { "Shipment.TransportMode", 1 },
                           { "Shipment.ContainerMode", 1 },
                           { "Shipment.TotalVolume", 1 },
                           { "Shipment.TotalVolumeUnit", 1 },
                           { "Shipment.TotalWeight", 1 },
                           { "Shipment.TotalWeightUnit", 1 },
                           { "Shipment.Branch", 1 },
                           { "Shipment.DateCollection", 1 },
                           { "Shipment.OrganizationAddressCollection", 1 },
                           { "Shipment.ConsignorAddress",
                   new BsonDocument("$arrayElemAt",
                   new BsonArray
                               {
                                   new BsonDocument("$filter",
                                   new BsonDocument
                                       {
                                           { "input", "$Shipment.AddressCollection" },
                                           { "as", "address" },
                                           { "cond",
                                   new BsonDocument("$eq",
                                   new BsonArray
                                               {
                                                   "$$address.AddressType",
                                                   "ConsignorPickupDeliveryAddress"
                                               }) }
                                       }),
                                   0
                               }) },
                           { "Shipment.ConsigneeAddress",
                   new BsonDocument("$arrayElemAt",
                   new BsonArray
                               {
                                   new BsonDocument("$filter",
                                   new BsonDocument
                                       {
                                           { "input", "$Shipment.AddressCollection" },
                                           { "as", "address" },
                                           { "cond",
                                   new BsonDocument("$eq",
                                   new BsonArray
                                               {
                                                   "$$address.AddressType",
                                                   "ConsigneePickupDeliveryAddress"
                                               }) }
                                       }),
                                   0
                               }) }
                       });


                var addDateFilter = //Add Filter
                    new BsonDocument("$match",
                    new BsonDocument
                        {
                            { "Shipment.DateCollection",
                    new BsonDocument
                            {
                                { "$gte",
                    startDate },
                                { "$lt",
                    endDate }
                            } },
                            { "Shipment.ConsignorAddress",
                    new BsonDocument("$ne", BsonNull.Value) },
                            { "Shipment.ConsigneeAddress",
                    new BsonDocument("$ne", BsonNull.Value) }
                        });


                var addMonthYear =
                    new BsonDocument("$project",
                    new BsonDocument
                        {
                            { "Shipment.JobCosting", 1 },
                            { "Shipment.TransportMode", 1 },
                            { "Shipment.ContainerMode", 1 },
                            { "Shipment.TotalVolume", 1 },
                            { "Shipment.TotalVolumeUnit", 1 },
                            { "Shipment.TotalWeight", 1 },
                            { "Shipment.TotalWeightUnit", 1 },
                            { "Shipment.Branch", 1 },
                            { "Shipment.OrganizationAddressCollection", 1 },
                            { "Shipment.AddressCollection", 1 },
                            { "Shipment.ConsignorAddress", 1 },
                            { "Shipment.ConsigneeAddress", 1 },
                            { "Year",
                    new BsonDocument("$dateToString",
                    new BsonDocument
                                {
                                    { "format", "%Y" },
                                    { "date", "$Shipment.DateCollection" }
                                }) },
                            { "Month",
                    new BsonDocument("$dateToString",
                    new BsonDocument
                                {
                                    { "format", "%m" },
                                    { "date", "$Shipment.DateCollection" }
                                }) }
                        });

                var groupMetrics =
                         new BsonDocument("$group",
                    new BsonDocument
                        {
                            { "_id",
                    new BsonDocument
                            {
                                { "Year", "$Year" },
                                { "Month", "$Month" },
                                { "Country", "$Shipment.ConsignorAddress.Country.Code" }
                            } },
                            { "totalRevenue",
                    new BsonDocument("$sum",
                    new BsonDocument("$toDouble", "$Shipment.JobCosting.TotalRevenue")) },
                            { "totalGp",
                    new BsonDocument("$sum",
                    new BsonDocument("$toDouble", "$Shipment.JobCosting.TotalJobProfit")) },
                            { "totalWeight",
                    new BsonDocument("$sum",
                    new BsonDocument("$toDouble", "$Shipment.TotalWeight")) },
                            { "totalVolume",
                    new BsonDocument("$sum",
                    new BsonDocument("$toDouble", "$Shipment.TotalVolume")) },
                            { "shipmentsCount",
                    new BsonDocument("$count",
                    new BsonDocument()) }
                         });

                var groupByCountry =
                    new BsonDocument("$group",
                    new BsonDocument
                        {
                            { "_id",
                    new BsonDocument("Country", "$_id.Country") },
                            { "Data",
                    new BsonDocument("$push",
                    new BsonDocument
                                {
                                    { "Year", "$_id.Year" },
                                    { "Month", "$_id.Month" },
                                    { "Current",
                    new BsonDocument
                                    {
                                        { "Revenue", "$totalRevenue" },
                                        { "Gp", "$totalGp" },
                                        { "Weight", "$totalWeight" },
                                        { "Volume", "$totalVolume" },
                                        { "Shipment", "$shipmentsCount" }
                                    } }
                                }) }
                        });

                var unionWith =
                    new BsonDocument("$unionWith",
                    new BsonDocument
                        {
                            { "coll", "UniversalShipments" },
                            { "pipeline",
                    new BsonArray
                            {
                                new BsonDocument("$addFields",
                                new BsonDocument("shipmentForwarding",
                                new BsonDocument("$filter",
                                new BsonDocument
                                            {
                                                { "input", "$UniversalShipmentData.Shipment.DataContext.DataSourceCollection" },
                                                { "as", "shipmentData" },
                                                { "cond",
                                new BsonDocument("$eq",
                                new BsonArray
                                                    {
                                                        "$$shipmentData.Type",
                                                        "ForwardingShipment"
                                                    }) }
                                            }))),
                                new BsonDocument("$addFields",
                                new BsonDocument("matchingSubShipments",
                                new BsonDocument("$filter",
                                new BsonDocument
                                            {
                                                { "input", "$UniversalShipmentData.Shipment.SubShipmentCollection" },
                                                { "as", "subShipment" },
                                                { "cond",
                                new BsonDocument("$and",
                                new BsonArray
                                                    {
                                                        new BsonDocument("$anyElementTrue",
                                                        new BsonDocument("$map",
                                                        new BsonDocument
                                                                {
                                                                    { "input", "$$subShipment.DataContext.DataSourceCollection" },
                                                                    { "as", "dataSource" },
                                                                    { "in",
                                                        new BsonDocument("$and",
                                                        new BsonArray
                                                                        {
                                                                            new BsonDocument("$eq",
                                                                            new BsonArray
                                                                                {
                                                                                    "$$dataSource.Type",
                                                                                    "ForwardingShipment"
                                                                                }),
                                                                            new BsonDocument("$eq",
                                                                            new BsonArray
                                                                                {
                                                                                    "$$dataSource.Key",
                                                                                    new BsonDocument("$arrayElemAt",
                                                                                    new BsonArray
                                                                                        {
                                                                                            "$shipmentForwarding.Key",
                                                                                            0
                                                                                        })
                                                                                })
                                                                        }) }
                                                                }))
                                                    }) }
                                            }))),
                                new BsonDocument("$addFields",
                                new BsonDocument("Shipment",
                                new BsonDocument("$cond",
                                new BsonDocument
                                            {
                                                { "if",
                                new BsonDocument("$gt",
                                new BsonArray
                                                    {
                                                        new BsonDocument("$size",
                                                        new BsonDocument("$ifNull",
                                                        new BsonArray
                                                                {
                                                                    "$matchingSubShipments",
                                                                    new BsonArray()
                                                                })),
                                                        0
                                                    }) },
                                                { "then",
                                new BsonDocument("$arrayElemAt",
                                new BsonArray
                                                    {
                                                        "$matchingSubShipments",
                                                        0
                                                    }) },
                                                { "else", "$UniversalShipmentData.Shipment" }
                                            }))),
                                new BsonDocument("$match",
                                new BsonDocument
                                    {
                                        { "Shipment.DateCollection",
                                new BsonDocument("$elemMatch",
                                new BsonDocument
                                            {
                                                { "Type", dateType },
                                                { "Value",
                                new BsonDocument("$ne", "") }
                                            }) },
                                        { "Shipment.JobCosting",
                                new BsonDocument("$ne", BsonNull.Value) },
                                        { "Shipment",
                                new BsonDocument("$ne", BsonNull.Value) }
                                    }),
                                new BsonDocument("$project",
                                new BsonDocument
                                    {
                                        { "Shipment.JobCosting", 1 },
                                        { "Shipment.TransportMode", 1 },
                                        { "Shipment.ContainerMode", 1 },
                                        { "Shipment.TotalVolume", 1 },
                                        { "Shipment.TotalVolumeUnit", 1 },
                                        { "Shipment.TotalWeight", 1 },
                                        { "Shipment.TotalWeightUnit", 1 },
                                        { "Shipment.Branch", "$Shipment.DataContext.Company.Code" },
                                        { "Shipment.OrganizationAddressCollection", 1 },
                                        { "Shipment.DateCollection",
                                new BsonDocument("$mergeObjects",
                                new BsonDocument("$filter",
                                new BsonDocument
                                                {
                                                    { "input", "$Shipment.DateCollection" },
                                                    { "as", "item" },
                                                    { "cond",
                                new BsonDocument("$eq",
                                new BsonArray
                                                        {
                                                            "$$item.Type",
                                                            dateType
                                                        }) }
                                                })) }
                                    }),
                                new BsonDocument("$project",
                                new BsonDocument
                                    {
                                        { "Shipment.JobCosting", 1 },
                                        { "Shipment.TransportMode", 1 },
                                        { "Shipment.ContainerMode", 1 },
                                        { "Shipment.TotalVolume", 1 },
                                        { "Shipment.TotalVolumeUnit", 1 },
                                        { "Shipment.TotalWeight", 1 },
                                        { "Shipment.TotalWeightUnit", 1 },
                                        { "Shipment.Branch", 1 },
                                        { "Shipment.AddressCollection", "$Shipment.OrganizationAddressCollection" },
                                        { "Shipment.DateCollection",
                                new BsonDocument("$dateFromString",
                                new BsonDocument("dateString", "$Shipment.DateCollection.Value")) }
                                    }),
                                new BsonDocument("$project",
                                new BsonDocument
                                    {
                                        { "Shipment.JobCosting", 1 },
                                        { "Shipment.TransportMode", 1 },
                                        { "Shipment.ContainerMode", 1 },
                                        { "Shipment.TotalVolume", 1 },
                                        { "Shipment.TotalVolumeUnit", 1 },
                                        { "Shipment.TotalWeight", 1 },
                                        { "Shipment.TotalWeightUnit", 1 },
                                        { "Shipment.Branch", 1 },
                                        { "Shipment.DateCollection", 1 },
                                        { "Shipment.OrganizationAddressCollection", 1 },
                                        { "Shipment.ConsignorAddress",
                                new BsonDocument("$arrayElemAt",
                                new BsonArray
                                            {
                                                new BsonDocument("$filter",
                                                new BsonDocument
                                                    {
                                                        { "input", "$Shipment.AddressCollection" },
                                                        { "as", "address" },
                                                        { "cond",
                                                new BsonDocument("$eq",
                                                new BsonArray
                                                            {
                                                                "$$address.AddressType",
                                                                "ConsignorPickupDeliveryAddress"
                                                            }) }
                                                    }),
                                                0
                                            }) },
                                        { "Shipment.ConsigneeAddress",
                                new BsonDocument("$arrayElemAt",
                                new BsonArray
                                            {
                                                new BsonDocument("$filter",
                                                new BsonDocument
                                                    {
                                                        { "input", "$Shipment.AddressCollection" },
                                                        { "as", "address" },
                                                        { "cond",
                                                new BsonDocument("$eq",
                                                new BsonArray
                                                            {
                                                                "$$address.AddressType",
                                                                "ConsigneePickupDeliveryAddress"
                                                            }) }
                                                    }),
                                                0
                                            }) }
                                    }),
                                new BsonDocument("$match",
                                new BsonDocument
                                    {
                                        { "Shipment.DateCollection",
                                new BsonDocument
                                        {
                                            { "$gte",
                                prevStartDate },
                                            { "$lt",
                                prevEndDate }
                                        } },
                                        { "Shipment.ConsignorAddress",
                                new BsonDocument("$ne", BsonNull.Value) },
                                        { "Shipment.ConsigneeAddress",
                                new BsonDocument("$ne", BsonNull.Value) }
                                    }),
                                new BsonDocument("$project",
                                new BsonDocument
                                    {
                                        { "Shipment.JobCosting", 1 },
                                        { "Shipment.TransportMode", 1 },
                                        { "Shipment.ContainerMode", 1 },
                                        { "Shipment.TotalVolume", 1 },
                                        { "Shipment.TotalVolumeUnit", 1 },
                                        { "Shipment.TotalWeight", 1 },
                                        { "Shipment.TotalWeightUnit", 1 },
                                        { "Shipment.Branch", 1 },
                                        { "Shipment.OrganizationAddressCollection", 1 },
                                        { "Shipment.AddressCollection", 1 },
                                        { "Shipment.ConsignorAddress", 1 },
                                        { "Shipment.ConsigneeAddress", 1 },
                                        { "Year",
                                new BsonDocument("$dateToString",
                                new BsonDocument
                                            {
                                                { "format", "%Y" },
                                                { "date", "$Shipment.DateCollection" }
                                            }) },
                                        { "Month",
                                new BsonDocument("$dateToString",
                                new BsonDocument
                                            {
                                                { "format", "%m" },
                                                { "date", "$Shipment.DateCollection" }
                                            }) }
                                    }),
                                new BsonDocument("$group",
                                new BsonDocument
                                    {
                                        { "_id",
                                new BsonDocument
                                        {
                                            { "Year", "$Year" },
                                            { "Month", "$Month" },
                                            { "Country", "$Shipment.ConsignorAddress.Country.Code" }
                                        } },
                                        { "totalRevenue",
                                new BsonDocument("$sum",
                                new BsonDocument("$toDouble", "$Shipment.JobCosting.TotalRevenue")) },
                                        { "totalGp",
                                new BsonDocument("$sum",
                                new BsonDocument("$toDouble", "$Shipment.JobCosting.TotalJobProfit")) },
                                        { "totalWeight",
                                new BsonDocument("$sum",
                                new BsonDocument("$toDouble", "$Shipment.TotalWeight")) },
                                        { "totalVolume",
                                new BsonDocument("$sum",
                                new BsonDocument("$toDouble", "$Shipment.TotalVolume")) },
                                        { "shipmentsCount",
                                new BsonDocument("$count",
                                new BsonDocument()) }
                                    }),
                                new BsonDocument("$group",
                                new BsonDocument
                                    {
                                        { "_id",
                                new BsonDocument("Country", "$_id.Country") },
                                        { "Data",
                                new BsonDocument("$push",
                                new BsonDocument
                                            {
                                                { "Year", "$_id.Year" },
                                                { "Month", "$_id.Month" },
                                                { "Previous",
                                new BsonDocument
                                                {
                                                    { "Revenue", "$totalRevenue" },
                                                    { "Gp", "$totalGp" },
                                                    { "Weight", "$totalWeight" },
                                                    { "Volume", "$totalVolume" },
                                                    { "Shipment", "$shipmentsCount" }
                                                } }
                                            }) }
                                    })
                            } }
                        });

                var unwindData =
                       new BsonDocument("$unwind", "$Data");

                var groupMergedDataByMonthYearCountry =
                    new BsonDocument("$group",
                    new BsonDocument
                        {
                            { "_id",
                    new BsonDocument
                            {
                                { "Country", "$_id.Country" },
                                { "Year", "$Data.Year" },
                                { "Month", "$Data.Month" }
                            } },
                            { "combinedData",
                    new BsonDocument("$mergeObjects", "$Data") }
                        });

                var groupMergedDataByCountry =
                    new BsonDocument("$group",
                    new BsonDocument
                        {
                            { "_id",
                    new BsonDocument("Country", "$_id.Country") },
                            { "Data",
                    new BsonDocument("$push", "$combinedData") }
                        });

                var projectResults =
                    new BsonDocument("$project",
                    new BsonDocument
                        {
                            { "_id",
                    new BsonDocument
                            {
                                { "Country", "$_id.Country" },
                                { "avgCurrentRevenue",
                    new BsonDocument("$avg", "$Data.Current.Revenue") },
                                { "avgCurrentGp",
                    new BsonDocument("$avg", "$Data.Current.Gp") },
                                { "avgCurrentShipment",
                    new BsonDocument("$avg", "$Data.Current.Shipment") },
                                { "avgCurrentWeight",
                    new BsonDocument("$avg", "$Data.Current.Weight") },
                                { "avgCurrentVolume",
                    new BsonDocument("$avg", "$Data.Current.Volume") }
                            } },
                            { "Data", "$Data" }
                        });

                var matchCountry =
                        new BsonDocument("$match",
                        new BsonDocument("_id.Country", countryCode));

                var pipeline = new List<BsonDocument>();

                pipeline.Add(addShipmentForwarding);
                pipeline.Add(addMatchingSubShipments);
                pipeline.Add(addShipment);
                pipeline.Add(matchDateType);
                pipeline.Add(baseProjection);
                pipeline.Add(getDateString);
                pipeline.Add(getOrgAddresses);
                pipeline.Add(addDateFilter);
                pipeline.Add(addMonthYear);
                pipeline.Add(groupMetrics);
                pipeline.Add(groupByCountry);
                pipeline.Add(unionWith);
                pipeline.Add(unwindData);
                pipeline.Add(groupMergedDataByMonthYearCountry);
                pipeline.Add(groupMergedDataByCountry);
                pipeline.Add(projectResults);
                pipeline.Add(matchCountry);

                var results = await _universalShipmentCollection.AggregateAsync<BsonDocument>(pipeline.ToArray());

                await results.ForEachAsync(result =>
                {
                    var id = result.GetValue("_id", null);
                    var data = result.GetValue("Data", null);
                    CountryItemID countryItemID = new CountryItemID();
                    var listCountryData = new List<CountryData>();

                    if (id != null)
                    {
                        var item = id.AsBsonDocument;
                        string country = item.GetValue("Country", string.Empty).AsString;
                        double avgCurrentRevenue = item.GetValue("avgCurrentRevenue", 0.0).AsDouble;
                        double avgCurrentGp = item.GetValue("avgCurrentGp", 0.0).AsDouble;
                        double avgCurrentShipment = item.GetValue("avgCurrentShipment", 0.0).AsDouble;
                        double avgCurrentWeight = item.GetValue("avgCurrentWeight", 0.0).AsDouble;
                        double avgCurrentVolume = item.GetValue("avgCurrentVolume", 0.0).AsDouble;
                        countryItemID.Country = country;
                        countryItemID.AvgCurrentGp = avgCurrentGp;
                        countryItemID.AvgCurrentRevenue = avgCurrentRevenue;
                        countryItemID.AvgCurrentShipment = avgCurrentShipment;
                        countryItemID.AvgCurrentVolume = avgCurrentVolume;
                        countryItemID.AvgCurrentWeight = avgCurrentWeight;
                    }

                    if (data != null)
                    {
                        var items = data.AsBsonArray;
                        foreach (var item in items)
                        {
                            CountryData countryData = new CountryData();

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
                                var weight = currentItem.GetValue("Weight", 0.0).AsDouble;
                                var volume = currentItem.GetValue("Volume", 0.0).AsDouble;
                                var shipment = currentItem.GetValue("Shipment", 0.0).AsInt32;
                                var current = new ItemPeriod(shipment, revenue, volume, gp);
                                countryData.Current = current;
                            }

                            if (prevDoc != null)
                            {
                                var prevItem = prevDoc.AsBsonDocument;
                                var revenue = prevItem.GetValue("Revenue", 0.0).AsDouble;
                                var gp = prevItem.GetValue("Gp", 0.0).AsDouble;
                                var weight = prevItem.GetValue("Weight", 0.0).AsDouble;
                                var volume = prevItem.GetValue("Volume", 0.0).AsDouble;
                                var shipment = prevItem.GetValue("Shipment", 0.0).AsInt32;
                                var previous = new ItemPeriod(shipment, revenue, volume, gp);
                                countryData.Previous = previous;
                            }

                            listCountryData.Add(countryData);
                        }
                    }

                    countriesHistoryDevelopmentDto.Country = countryItemID;
                    countriesHistoryDevelopmentDto.Data = listCountryData;

                });

            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("An error occurred while counting History Development by Countries.", ex);
            }
            return countriesHistoryDevelopmentDto;

        }

        public async Task<PortHistoryDevelopmentDto> GetHistoryDevelopmentByPort(ControlTowerFilterDto? controlTowerFilter,
      DateType dateType, string portCode, string start, string end
      )
        {
            DateTime startDate = DateTime.Parse(start);
            DateTime endDate = DateTime.Parse(end);
            DateTime prevStartDate = startDate.AddYears(-1);
            DateTime prevEndDate = endDate.AddYears(-1);
            PortHistoryDevelopmentDto portHistoryDevelopmentDto = new PortHistoryDevelopmentDto();

            try
            {
                var matchDateType =
   new BsonDocument("$match",
   new BsonDocument
       {
                   { "Shipment.DateCollection",
           new BsonDocument("$elemMatch",
           new BsonDocument
                       {
                           { "Type", dateType },
                           { "Value",
           new BsonDocument("$ne", "") }
                       }) },
                   { "Shipment.JobCosting",
           new BsonDocument("$ne", BsonNull.Value) },
                   { "Shipment",
           new BsonDocument("$ne", BsonNull.Value) }
       });


                var baseProjection =
                  new BsonDocument("$project",
                  new BsonDocument
                      {
                  { "Shipment.JobCosting", 1 },
                  { "Shipment.TransportMode", 1 },
                  { "Shipment.ContainerMode", 1 },
                  { "Shipment.TotalVolume", 1 },
                  { "Shipment.TotalVolumeUnit", 1 },
                  { "Shipment.TotalWeight", 1 },
                  { "Shipment.TotalWeightUnit", 1 },
                  { "Shipment.Branch", "$Shipment.DataContext.Company.Code" },
                  { "Shipment.OrganizationAddressCollection", 1 },
                  { "Shipment.DateCollection",
          new BsonDocument("$mergeObjects",
          new BsonDocument("$filter",
          new BsonDocument
                          {
                              { "input", "$Shipment.DateCollection" },
                              { "as", "item" },
                              { "cond",
          new BsonDocument("$eq",
          new BsonArray
                                  {
                                      "$$item.Type",
                                      dateType
                                  }) }
                          })) }
                      });

                var getDateString =
                      new BsonDocument("$project",
                      new BsonDocument
                          {
                      { "Shipment.JobCosting", 1 },
                      { "Shipment.TransportMode", 1 },
                      { "Shipment.ContainerMode", 1 },
                      { "Shipment.TotalVolume", 1 },
                      { "Shipment.TotalVolumeUnit", 1 },
                      { "Shipment.TotalWeight", 1 },
                      { "Shipment.TotalWeightUnit", 1 },
                      { "Shipment.Branch", 1 },
                      { "Shipment.AddressCollection", "$Shipment.OrganizationAddressCollection" },
                      { "Shipment.DateCollection",
              new BsonDocument("$dateFromString",
              new BsonDocument("dateString", "$Shipment.DateCollection.Value")) }
                          });


                var getOrgAddresses =
                   new BsonDocument("$project",
                   new BsonDocument
                       {
                   { "Shipment.JobCosting", 1 },
                   { "Shipment.TransportMode", 1 },
                   { "Shipment.ContainerMode", 1 },
                   { "Shipment.TotalVolume", 1 },
                   { "Shipment.TotalVolumeUnit", 1 },
                   { "Shipment.TotalWeight", 1 },
                   { "Shipment.TotalWeightUnit", 1 },
                   { "Shipment.Branch", 1 },
                   { "Shipment.DateCollection", 1 },
                   { "Shipment.OrganizationAddressCollection", 1 },
                   { "Shipment.ConsignorAddress",
           new BsonDocument("$arrayElemAt",
           new BsonArray
                       {
                           new BsonDocument("$filter",
                           new BsonDocument
                               {
                                   { "input", "$Shipment.AddressCollection" },
                                   { "as", "address" },
                                   { "cond",
                           new BsonDocument("$eq",
                           new BsonArray
                                       {
                                           "$$address.AddressType",
                                           "ConsignorPickupDeliveryAddress"
                                       }) }
                               }),
                           0
                       }) },
                   { "Shipment.ConsigneeAddress",
           new BsonDocument("$arrayElemAt",
           new BsonArray
                       {
                           new BsonDocument("$filter",
                           new BsonDocument
                               {
                                   { "input", "$Shipment.AddressCollection" },
                                   { "as", "address" },
                                   { "cond",
                           new BsonDocument("$eq",
                           new BsonArray
                                       {
                                           "$$address.AddressType",
                                           "ConsigneePickupDeliveryAddress"
                                       }) }
                               }),
                           0
                       }) }
                       });


                var addDateFilter = //Add Filter
                    new BsonDocument("$match",
                    new BsonDocument
                        {
                    { "Shipment.DateCollection",
            new BsonDocument
                    {
                        { "$gte",
            startDate },
                        { "$lt",
            endDate }
                    } },
                    { "Shipment.ConsignorAddress",
            new BsonDocument("$ne", BsonNull.Value) },
                    { "Shipment.ConsigneeAddress",
            new BsonDocument("$ne", BsonNull.Value) }
                        });


                var addMonthYear =
                    new BsonDocument("$project",
                    new BsonDocument
                        {
                    { "Shipment.JobCosting", 1 },
                    { "Shipment.TransportMode", 1 },
                    { "Shipment.ContainerMode", 1 },
                    { "Shipment.TotalVolume", 1 },
                    { "Shipment.TotalVolumeUnit", 1 },
                    { "Shipment.TotalWeight", 1 },
                    { "Shipment.TotalWeightUnit", 1 },
                    { "Shipment.Branch", 1 },
                    { "Shipment.OrganizationAddressCollection", 1 },
                    { "Shipment.AddressCollection", 1 },
                    { "Shipment.ConsignorAddress", 1 },
                    { "Shipment.ConsigneeAddress", 1 },
                    { "Year",
            new BsonDocument("$dateToString",
            new BsonDocument
                        {
                            { "format", "%Y" },
                            { "date", "$Shipment.DateCollection" }
                        }) },
                    { "Month",
            new BsonDocument("$dateToString",
            new BsonDocument
                        {
                            { "format", "%m" },
                            { "date", "$Shipment.DateCollection" }
                        }) }
                        });

                var groupMetrics =
                         new BsonDocument("$group",
                    new BsonDocument
                        {
                    { "_id",
            new BsonDocument
                    {
                        { "Year", "$Year" },
                        { "Month", "$Month" },
                        { "Port", "$Shipment.ConsignorAddress.Port.Code" }
                    } },
                    { "totalRevenue",
            new BsonDocument("$sum",
            new BsonDocument("$toDouble", "$Shipment.JobCosting.TotalRevenue")) },
                    { "totalGp",
            new BsonDocument("$sum",
            new BsonDocument("$toDouble", "$Shipment.JobCosting.TotalJobProfit")) },
                    { "totalWeight",
            new BsonDocument("$sum",
            new BsonDocument("$toDouble", "$Shipment.TotalWeight")) },
                    { "totalVolume",
            new BsonDocument("$sum",
            new BsonDocument("$toDouble", "$Shipment.TotalVolume")) },
                    { "shipmentsCount",
            new BsonDocument("$count",
            new BsonDocument()) }
                         });

                var groupByPort =
                    new BsonDocument("$group",
                    new BsonDocument
                        {
                    { "_id",
            new BsonDocument("Port", "$_id.Port") },
                    { "Data",
            new BsonDocument("$push",
            new BsonDocument
                        {
                            { "Year", "$_id.Year" },
                            { "Month", "$_id.Month" },
                            { "Current",
            new BsonDocument
                            {
                                { "Revenue", "$totalRevenue" },
                                { "Gp", "$totalGp" },
                                { "Weight", "$totalWeight" },
                                { "Volume", "$totalVolume" },
                                { "Shipment", "$shipmentsCount" }
                            } }
                        }) }
                        });

                var unionWith =
                    new BsonDocument("$unionWith",
                    new BsonDocument
                        {
                    { "coll", "UniversalShipments" },
                    { "pipeline",
            new BsonArray
                    {
                        new BsonDocument("$addFields",
                        new BsonDocument("shipmentForwarding",
                        new BsonDocument("$filter",
                        new BsonDocument
                                    {
                                        { "input", "$UniversalShipmentData.Shipment.DataContext.DataSourceCollection" },
                                        { "as", "shipmentData" },
                                        { "cond",
                        new BsonDocument("$eq",
                        new BsonArray
                                            {
                                                "$$shipmentData.Type",
                                                "ForwardingShipment"
                                            }) }
                                    }))),
                        new BsonDocument("$addFields",
                        new BsonDocument("matchingSubShipments",
                        new BsonDocument("$filter",
                        new BsonDocument
                                    {
                                        { "input", "$UniversalShipmentData.Shipment.SubShipmentCollection" },
                                        { "as", "subShipment" },
                                        { "cond",
                        new BsonDocument("$and",
                        new BsonArray
                                            {
                                                new BsonDocument("$anyElementTrue",
                                                new BsonDocument("$map",
                                                new BsonDocument
                                                        {
                                                            { "input", "$$subShipment.DataContext.DataSourceCollection" },
                                                            { "as", "dataSource" },
                                                            { "in",
                                                new BsonDocument("$and",
                                                new BsonArray
                                                                {
                                                                    new BsonDocument("$eq",
                                                                    new BsonArray
                                                                        {
                                                                            "$$dataSource.Type",
                                                                            "ForwardingShipment"
                                                                        }),
                                                                    new BsonDocument("$eq",
                                                                    new BsonArray
                                                                        {
                                                                            "$$dataSource.Key",
                                                                            new BsonDocument("$arrayElemAt",
                                                                            new BsonArray
                                                                                {
                                                                                    "$shipmentForwarding.Key",
                                                                                    0
                                                                                })
                                                                        })
                                                                }) }
                                                        }))
                                            }) }
                                    }))),
                        new BsonDocument("$addFields",
                        new BsonDocument("Shipment",
                        new BsonDocument("$cond",
                        new BsonDocument
                                    {
                                        { "if",
                        new BsonDocument("$gt",
                        new BsonArray
                                            {
                                                new BsonDocument("$size",
                                                new BsonDocument("$ifNull",
                                                new BsonArray
                                                        {
                                                            "$matchingSubShipments",
                                                            new BsonArray()
                                                        })),
                                                0
                                            }) },
                                        { "then",
                        new BsonDocument("$arrayElemAt",
                        new BsonArray
                                            {
                                                "$matchingSubShipments",
                                                0
                                            }) },
                                        { "else", "$UniversalShipmentData.Shipment" }
                                    }))),
                        new BsonDocument("$match",
                        new BsonDocument
                            {
                                { "Shipment.DateCollection",
                        new BsonDocument("$elemMatch",
                        new BsonDocument
                                    {
                                        { "Type", dateType },
                                        { "Value",
                        new BsonDocument("$ne", "") }
                                    }) },
                                { "Shipment.JobCosting",
                        new BsonDocument("$ne", BsonNull.Value) },
                                { "Shipment",
                        new BsonDocument("$ne", BsonNull.Value) }
                            }),
                        new BsonDocument("$project",
                        new BsonDocument
                            {
                                { "Shipment.JobCosting", 1 },
                                { "Shipment.TransportMode", 1 },
                                { "Shipment.ContainerMode", 1 },
                                { "Shipment.TotalVolume", 1 },
                                { "Shipment.TotalVolumeUnit", 1 },
                                { "Shipment.TotalWeight", 1 },
                                { "Shipment.TotalWeightUnit", 1 },
                                { "Shipment.Branch", "$Shipment.DataContext.Company.Code" },
                                { "Shipment.OrganizationAddressCollection", 1 },
                                { "Shipment.DateCollection",
                        new BsonDocument("$mergeObjects",
                        new BsonDocument("$filter",
                        new BsonDocument
                                        {
                                            { "input", "$Shipment.DateCollection" },
                                            { "as", "item" },
                                            { "cond",
                        new BsonDocument("$eq",
                        new BsonArray
                                                {
                                                    "$$item.Type",
                                                    dateType
                                                }) }
                                        })) }
                            }),
                        new BsonDocument("$project",
                        new BsonDocument
                            {
                                { "Shipment.JobCosting", 1 },
                                { "Shipment.TransportMode", 1 },
                                { "Shipment.ContainerMode", 1 },
                                { "Shipment.TotalVolume", 1 },
                                { "Shipment.TotalVolumeUnit", 1 },
                                { "Shipment.TotalWeight", 1 },
                                { "Shipment.TotalWeightUnit", 1 },
                                { "Shipment.Branch", 1 },
                                { "Shipment.AddressCollection", "$Shipment.OrganizationAddressCollection" },
                                { "Shipment.DateCollection",
                        new BsonDocument("$dateFromString",
                        new BsonDocument("dateString", "$Shipment.DateCollection.Value")) }
                            }),
                        new BsonDocument("$project",
                        new BsonDocument
                            {
                                { "Shipment.JobCosting", 1 },
                                { "Shipment.TransportMode", 1 },
                                { "Shipment.ContainerMode", 1 },
                                { "Shipment.TotalVolume", 1 },
                                { "Shipment.TotalVolumeUnit", 1 },
                                { "Shipment.TotalWeight", 1 },
                                { "Shipment.TotalWeightUnit", 1 },
                                { "Shipment.Branch", 1 },
                                { "Shipment.DateCollection", 1 },
                                { "Shipment.OrganizationAddressCollection", 1 },
                                { "Shipment.ConsignorAddress",
                        new BsonDocument("$arrayElemAt",
                        new BsonArray
                                    {
                                        new BsonDocument("$filter",
                                        new BsonDocument
                                            {
                                                { "input", "$Shipment.AddressCollection" },
                                                { "as", "address" },
                                                { "cond",
                                        new BsonDocument("$eq",
                                        new BsonArray
                                                    {
                                                        "$$address.AddressType",
                                                        "ConsignorPickupDeliveryAddress"
                                                    }) }
                                            }),
                                        0
                                    }) },
                                { "Shipment.ConsigneeAddress",
                        new BsonDocument("$arrayElemAt",
                        new BsonArray
                                    {
                                        new BsonDocument("$filter",
                                        new BsonDocument
                                            {
                                                { "input", "$Shipment.AddressCollection" },
                                                { "as", "address" },
                                                { "cond",
                                        new BsonDocument("$eq",
                                        new BsonArray
                                                    {
                                                        "$$address.AddressType",
                                                        "ConsigneePickupDeliveryAddress"
                                                    }) }
                                            }),
                                        0
                                    }) }
                            }),
                        new BsonDocument("$match",
                        new BsonDocument
                            {
                                { "Shipment.DateCollection",
                        new BsonDocument
                                {
                                    { "$gte",
                        prevStartDate },
                                    { "$lt",
                        prevEndDate }
                                } },
                                { "Shipment.ConsignorAddress",
                        new BsonDocument("$ne", BsonNull.Value) },
                                { "Shipment.ConsigneeAddress",
                        new BsonDocument("$ne", BsonNull.Value) }
                            }),
                        new BsonDocument("$project",
                        new BsonDocument
                            {
                                { "Shipment.JobCosting", 1 },
                                { "Shipment.TransportMode", 1 },
                                { "Shipment.ContainerMode", 1 },
                                { "Shipment.TotalVolume", 1 },
                                { "Shipment.TotalVolumeUnit", 1 },
                                { "Shipment.TotalWeight", 1 },
                                { "Shipment.TotalWeightUnit", 1 },
                                { "Shipment.Branch", 1 },
                                { "Shipment.OrganizationAddressCollection", 1 },
                                { "Shipment.AddressCollection", 1 },
                                { "Shipment.ConsignorAddress", 1 },
                                { "Shipment.ConsigneeAddress", 1 },
                                { "Year",
                        new BsonDocument("$dateToString",
                        new BsonDocument
                                    {
                                        { "format", "%Y" },
                                        { "date", "$Shipment.DateCollection" }
                                    }) },
                                { "Month",
                        new BsonDocument("$dateToString",
                        new BsonDocument
                                    {
                                        { "format", "%m" },
                                        { "date", "$Shipment.DateCollection" }
                                    }) }
                            }),
                        new BsonDocument("$group",
                        new BsonDocument
                            {
                                { "_id",
                        new BsonDocument
                                {
                                    { "Year", "$Year" },
                                    { "Month", "$Month" },
                                    { "Port", "$Shipment.ConsignorAddress.Port.Code" }
                                } },
                                { "totalRevenue",
                        new BsonDocument("$sum",
                        new BsonDocument("$toDouble", "$Shipment.JobCosting.TotalRevenue")) },
                                { "totalGp",
                        new BsonDocument("$sum",
                        new BsonDocument("$toDouble", "$Shipment.JobCosting.TotalJobProfit")) },
                                { "totalWeight",
                        new BsonDocument("$sum",
                        new BsonDocument("$toDouble", "$Shipment.TotalWeight")) },
                                { "totalVolume",
                        new BsonDocument("$sum",
                        new BsonDocument("$toDouble", "$Shipment.TotalVolume")) },
                                { "shipmentsCount",
                        new BsonDocument("$count",
                        new BsonDocument()) }
                            }),
                        new BsonDocument("$group",
                        new BsonDocument
                            {
                                { "_id",
                        new BsonDocument("Port", "$_id.Port") },
                                { "Data",
                        new BsonDocument("$push",
                        new BsonDocument
                                    {
                                        { "Year", "$_id.Year" },
                                        { "Month", "$_id.Month" },
                                        { "Previous",
                        new BsonDocument
                                        {
                                            { "Revenue", "$totalRevenue" },
                                            { "Gp", "$totalGp" },
                                            { "Weight", "$totalWeight" },
                                            { "Volume", "$totalVolume" },
                                            { "Shipment", "$shipmentsCount" }
                                        } }
                                    }) }
                            })
                    } }
                        });

                var unwindData =
                       new BsonDocument("$unwind", "$Data");

                var groupMergedDataByMonthYearPort =
                    new BsonDocument("$group",
                    new BsonDocument
                        {
                    { "_id",
            new BsonDocument
                    {
                        { "Port", "$_id.Port" },
                        { "Year", "$Data.Year" },
                        { "Month", "$Data.Month" }
                    } },
                    { "combinedData",
            new BsonDocument("$mergeObjects", "$Data") }
                        });

                var groupMergedDataByPort =
                    new BsonDocument("$group",
                    new BsonDocument
                        {
                    { "_id",
            new BsonDocument("Port", "$_id.Port") },
                    { "Data",
            new BsonDocument("$push", "$combinedData") }
                        });

                var projectResults =
                    new BsonDocument("$project",
                    new BsonDocument
                        {
                    { "_id",
            new BsonDocument
                    {
                        { "Port", "$_id.Port" },
                        { "avgCurrentRevenue",
            new BsonDocument("$avg", "$Data.Current.Revenue") },
                        { "avgCurrentGp",
            new BsonDocument("$avg", "$Data.Current.Gp") },
                        { "avgCurrentShipment",
            new BsonDocument("$avg", "$Data.Current.Shipment") },
                        { "avgCurrentWeight",
            new BsonDocument("$avg", "$Data.Current.Weight") },
                        { "avgCurrentVolume",
            new BsonDocument("$avg", "$Data.Current.Volume") }
                    } },
                    { "Data", "$Data" }
                        });

                var matchPort =
                        new BsonDocument("$match",
                        new BsonDocument("_id.Port", portCode));

                var pipeline = new List<BsonDocument>();

                pipeline.Add(addShipmentForwarding);
                pipeline.Add(addMatchingSubShipments);
                pipeline.Add(addShipment);
                pipeline.Add(matchDateType);
                pipeline.Add(baseProjection);
                pipeline.Add(getDateString);
                pipeline.Add(getOrgAddresses);
                pipeline.Add(addDateFilter);
                pipeline.Add(addMonthYear);
                pipeline.Add(groupMetrics);
                pipeline.Add(groupByPort);
                pipeline.Add(unionWith);
                pipeline.Add(unwindData);
                pipeline.Add(groupMergedDataByMonthYearPort);
                pipeline.Add(groupMergedDataByPort);
                pipeline.Add(projectResults);
                pipeline.Add(matchPort);

                var results = await _universalShipmentCollection.AggregateAsync<BsonDocument>(pipeline.ToArray());

                await results.ForEachAsync(result =>
                {
                    var id = result.GetValue("_id", null);
                    var data = result.GetValue("Data", null);
                    PortItemID portItemID = new PortItemID();
                    var listPortData = new List<PortData>();

                    if (id != null)
                    {
                        var item = id.AsBsonDocument;
                        string port = item.GetValue("Port", string.Empty).AsString;
                        double avgCurrentRevenue = item.GetValue("avgCurrentRevenue", 0.0).AsDouble;
                        double avgCurrentGp = item.GetValue("avgCurrentGp", 0.0).AsDouble;
                        double avgCurrentShipment = item.GetValue("avgCurrentShipment", 0.0).AsDouble;
                        double avgCurrentWeight = item.GetValue("avgCurrentWeight", 0.0).AsDouble;
                        double avgCurrentVolume = item.GetValue("avgCurrentVolume", 0.0).AsDouble;
                        portItemID.Port = port;
                        portItemID.AvgCurrentGp = avgCurrentGp;
                        portItemID.AvgCurrentRevenue = avgCurrentRevenue;
                        portItemID.AvgCurrentShipment = avgCurrentShipment;
                        portItemID.AvgCurrentVolume = avgCurrentVolume;
                        portItemID.AvgCurrentWeight = avgCurrentWeight;
                    }

                    if (data != null)
                    {
                        var items = data.AsBsonArray;
                        foreach (var item in items)
                        {
                            PortData portData = new PortData();

                            var element = item.AsBsonDocument;
                            var year = element.GetValue("Year", string.Empty).AsString;
                            var month = element.GetValue("Month", string.Empty).AsString;
                            var currentDoc = element.GetValue("Current", null);
                            var prevDoc = element.GetValue("Previous", null);

                            portData.Year = year;
                            portData.Month = month;

                            if (currentDoc != null)
                            {
                                var currentItem = currentDoc.AsBsonDocument;
                                var revenue = currentItem.GetValue("Revenue", 0.0).AsDouble;
                                var gp = currentItem.GetValue("Gp", 0.0).AsDouble;
                                var weight = currentItem.GetValue("Weight", 0.0).AsDouble;
                                var volume = currentItem.GetValue("Volume", 0.0).AsDouble;
                                var shipment = currentItem.GetValue("Shipment", 0.0).AsInt32;
                                var current = new ItemPeriod(shipment, revenue, volume, gp);
                                portData.Current = current;
                            }

                            if (prevDoc != null)
                            {
                                var prevItem = prevDoc.AsBsonDocument;
                                var revenue = prevItem.GetValue("Revenue", 0.0).AsDouble;
                                var gp = prevItem.GetValue("Gp", 0.0).AsDouble;
                                var weight = prevItem.GetValue("Weight", 0.0).AsDouble;
                                var volume = prevItem.GetValue("Volume", 0.0).AsDouble;
                                var shipment = prevItem.GetValue("Shipment", 0.0).AsInt32;
                                var previous = new ItemPeriod(shipment, revenue, volume, gp);
                                portData.Previous = previous;
                            }

                            listPortData.Add(portData);
                        }
                    }

                    portHistoryDevelopmentDto.Port = portItemID;
                    portHistoryDevelopmentDto.Data = listPortData;

                });

            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("An error occurred while counting History Development by Port.", ex);
            }
            return portHistoryDevelopmentDto;








        }

    }
}
