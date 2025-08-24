using LogisticalApi.Models.CargowiseData;
using MongoDB.Bson;
using MongoDB.Driver;
using LogisticalApi.Dtos;
using CargowiseLibrary.UniversalShipment;
using LogisticalApi.Models.Settings;
using Microsoft.Extensions.Options;


namespace LogisticalApi.Aggregations.TradeLanes
{
    public class TableAggregations
    {

        private readonly IMongoCollection<CargowiseUniversalShipment> _universalShipmentCollection;
        private const string _collectionName = "UniversalShipments";
        public TableAggregations(IMongoClient mongoClient, IOptions<AppSettings> appSettings)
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

        public async Task<List<CountryCTDTO>> GetCountry(ControlTowerFilterDto? controlTowerFilter,
      DateType dateType, string countryCode, string start, string end
      )

        {

            DateTime startDate = DateTime.Parse(start);
            DateTime endDate = DateTime.Parse(end);
            DateTime prevStartDate = startDate.AddYears(-1);
            DateTime prevEndDate = endDate.AddYears(-1);
            var listCountryDTO = new List<CountryCTDTO>();

            try
            {
                var condExpShipment = new BsonDocument("$and",
    new BsonArray{
         new BsonDocument("$eq",
             new BsonArray
             {
                "$$item.AddressType",
                "ConsignorPickupDeliveryAddress"
             }
         ),
         new BsonDocument("$eq",
             new BsonArray
             {
                 "$$item.Country.Code",
                 countryCode
             }
         )
    }
);

                var condImpShipment = new BsonDocument("$and",
                    new BsonArray{
         new BsonDocument("$eq",
             new BsonArray
             {
                "$$item.AddressType",
                "ConsigneePickupDeliveryAddress"
             }
         ),
         new BsonDocument("$eq",
             new BsonArray
             {
                 "$$item.Country.Code",
                 countryCode
             }
         )
                    }
                );
                var condBothImpExp = new BsonDocument("$or",
                     new BsonArray{
         condImpShipment,
         condExpShipment
                    }
                );

                var filterDocument = new BsonDocument();

                if (controlTowerFilter.ShipmentEvent != null)
                {
                    if (controlTowerFilter.ShipmentEvent.IMP && controlTowerFilter.ShipmentEvent.EXP)
                    {
                        filterDocument = condBothImpExp;
                    }
                    else if (controlTowerFilter.ShipmentEvent.CrossTrade)
                    {
                        // todo with crosstrade
                    }
                    else if (controlTowerFilter.ShipmentEvent.EXP)
                    {
                        filterDocument = condExpShipment;
                    }
                    else
                    {
                        filterDocument = condImpShipment;
                    }
                }

                var jobCostingNotNull = new BsonDocument
 {
     {
         "$match",
             new BsonDocument("$and",
             new BsonArray
                 {
                     new BsonDocument("Shipment.JobCosting",
                     new BsonDocument("$ne",
                     new BsonDocument())),
                     new BsonDocument("Shipment.JobCosting",
                     new BsonDocument("$ne", BsonNull.Value))
                 })
     }
 };

                var projectionBase = new BsonDocument
 {
     {
     "$project",
         new BsonDocument
         {
             { "DateCollection",
                 new BsonDocument("$mergeObjects",
                 new BsonDocument("$filter",
                 new BsonDocument
                 {
                     { "input", "$Shipment.DateCollection" },
                     { "as", "item" },
                     { "cond",
                         new BsonDocument("$and",
                             new BsonArray
                                     {
                                         new BsonDocument("$ne",
                                         new BsonArray
                                             {
                                                 "$$item.Value",
                                                 ""
                                             }),
                                         new BsonDocument("$eq",
                                             new BsonArray
                                                 {
                                                     "$$item.Type",
                                                     dateType
                                                 })
                                     })
                     }

                 }))
             },
             { "JobCosting", "$Shipment.JobCosting" },
             { "Volume", "$Shipment.TotalVolume" },
             { "OrganizationAddressCollection", "$Shipment.OrganizationAddressCollection" }
         }
     }
 };

                var addNewFieldDate = new BsonDocument
 {
     {
         "$addFields",
             new BsonDocument("DateFilter",
             new BsonDocument("$dateFromString",
             new BsonDocument("dateString", "$DateCollection.Value")))
     }
 };

                var filterByRangeDate = new BsonDocument
 {
     {
         "$match",
             new BsonDocument("$and",
                  new BsonArray
                 {
                     new BsonDocument("DateFilter",
                     new BsonDocument("$ne", BsonNull.Value)),
                     new BsonDocument("DateFilter",
                         new BsonDocument
                         {
                             { "$gte", startDate },
                             { "$lte", endDate }
                         })
         })
     }
 };

                // shipment event : "IMP" , "EXP", "CROSS TRADE"
                var filterByShipmentEvent = new BsonDocument
 {
     {
         "$project",
             new BsonDocument
                 {
                     { "Volume", 1 },
                     { "JobCosting", 1 },
                     { "DateCollection", 1 },
                     { "Organization",
                         new BsonDocument("$filter",
                         new BsonDocument
                                     {
                                         { "input", "$OrganizationAddressCollection" },
                                         { "as", "item" },
                                         { "cond",
                                             filterDocument
                                         }
                                      })
                     }
                 }
     }
 };

                var filterOrgNotNull = new BsonDocument
 {
     {
         "$match",
             new BsonDocument("Organization",
             new BsonDocument("$ne",
                 new BsonArray()))
     }
 };

                var unwindOrganisation = new BsonDocument
 {
     {
         "$unwind",
         new BsonDocument("path", "$Organization")
     }
 };

                var groupByCountry = new BsonDocument
 {
     {
         "$group",
             new BsonDocument
             {
                 { "_id",  // group by organization country and period
                     new BsonDocument
                     {
                         { "Country", "$Organization.Country.Name" },
                         { "Period", "Current" }
                     }
                 },
                 { "Shipment",
                     new BsonDocument("$count",
                         new BsonDocument())
                 },
                 { "Revenue",
                     new BsonDocument("$sum",
                     new BsonDocument("$toDouble", "$JobCosting.TotalRevenue"))
                 },
                 { "Volume",
                     new BsonDocument("$sum",
                     new BsonDocument("$toDouble", "$Volume"))
                 },
                 { "Gp",
                     new BsonDocument("$sum",
                     new BsonDocument("$toDouble", "$JobCosting.TotalJobProfit"))
                 }
             }
     }
 };

                var projectionFirstStage = new BsonDocument
 {
     {
         "$project",
             new BsonDocument
             {
                     { "_id", 0 },
                     { "Name", "$_id.Country" },
                     { "Period", "$_id.Period" },
                     { "Items",
                         new BsonDocument
                         {
                             { "Shipment", "$Shipment" },
                             { "Revenue", "$Revenue" },
                             { "Volume", "$Volume" },
                             { "Gp", "$Gp" }
                         }
                     }
             }
     }
 };

                var unionWith = new BsonDocument
 {
     {
         "$unionWith",
         new BsonDocument
         {
             { "coll", "UniversalShipments" },
             { "pipeline",
                 new BsonArray
                 {
                     jobCostingNotNull,
                     projectionBase,
                     addNewFieldDate,
                     new BsonDocument("$match",
                         new BsonDocument("$and",
                             new BsonArray
                                     {
                                         new BsonDocument("DateFilter",
                                         new BsonDocument("$ne", BsonNull.Value)),
                                         new BsonDocument("DateFilter",
                                                 new BsonDocument
                                                 {
                                                     { "$gte", prevStartDate },
                                                     { "$lte", prevEndDate }
                                                 })
                                     }
                         )
                     ),
                     filterByShipmentEvent,
                     filterOrgNotNull,
                     unwindOrganisation,
                     new BsonDocument("$group",
                         new BsonDocument
                             {
                                 { "_id",
                                     new BsonDocument
                                     {
                                         { "Country", "$Organization.Country.Name" },
                                         { "Period", "Previous" }
                                     }
                                 },
                                 { "Shipment",
                                     new BsonDocument("$count", new BsonDocument())
                                 },
                                 { "Revenue",
                                     new BsonDocument("$sum",
                                         new BsonDocument("$toDouble", "$JobCosting.TotalRevenue"))
                                 },
                                 { "Volume",
                                     new BsonDocument("$sum",
                                         new BsonDocument("$toDouble", "$Volume"))
                                 },
                                 { "Gp",
                                     new BsonDocument("$sum",
                                         new BsonDocument("$toDouble", "$JobCosting.TotalJobProfit"))
                                 }
                             }),
                     new BsonDocument("$project",
                             new BsonDocument
                             {
                                 { "_id", 0 },
                                 { "Name", "$_id.Country" },
                                 { "Period", "$_id.Period" },
                                 { "Items",
                                     new BsonDocument
                                             {
                                                 { "Shipment", "$Shipment" },
                                                 { "Revenue", "$Revenue" },
                                                 { "Volume", "$Volume" },
                                                 { "Gp", "$Gp" }
                                             }
                                 }
                             })
                 }
             }
         }
     }
 };

                var groupByCountryName = new BsonDocument
 {
     {
         "$group",
                 new BsonDocument
                     {
                         { "_id", "$Name" },
                         { "Items",
                          new BsonDocument("$push",
                                 new BsonDocument
                                 {
                                     //{ "Period", "$Period" }, 
                                     { "Shipment", "$Items.Shipment" },
                                     { "Revenue", "$Items.Revenue" },
                                     { "Volume", "$Items.Volume" },
                                     { "Gp", "$Items.Gp" }
                                 })
                         }
                     }
     }
 };

                var projectionIntoCurrentAndPrev = new BsonDocument
 {
     {
         "$project",
         new BsonDocument
             {
                 { "_id", 0 },
                 { "Name", "$_id" },
                 { "Current",
                     new BsonDocument("$ifNull",
                         new BsonArray
                         {
                             new BsonDocument("$arrayElemAt",
                             new BsonArray { "$Items",0 }),
                             new BsonDocument
                             {
                                 { "Shipment", 0 },
                                 { "Revenue", 0.0 },
                                 { "Volume", 0.0 },
                                 { "Gp", 0.0 }
                             }
                         })
                 },
                 { "Previous",
                     new BsonDocument("$ifNull",
                         new BsonArray
                         {
                             new BsonDocument("$arrayElemAt", new BsonArray { "$Items",1}),
                             new BsonDocument
                             {
                                 { "Shipment", 0 },
                                 { "Revenue", 0.0 },
                                 { "Volume", 0.0 },
                                 { "Gp", 0.0 }
                             }
                         })
                 }
             }
     }
 };

                var projectionWithChanges = new BsonDocument
 {
     {
         "$project",
             new BsonDocument
             {
                 { "Name", 1 },
                 { "Current", 1 },
                 { "Previous", 1 },
                 { "Change",
                     new BsonDocument
                     {
                         { "Shipment",
                             new BsonDocument
                             {
                                 { "Value",
                                     new BsonDocument("$subtract",
                                     new BsonArray
                                     {
                                         "$Current.Shipment",
                                         "$Previous.Shipment"
                                     })
                                 },
                                 { "Percentage",
                                     new BsonDocument("$ifNull",
                                         new BsonArray{
                                             new BsonDocument("$cond",
                                                new BsonDocument
                                                {
                                                     {
                                                         "if",
                                                         new BsonDocument("$eq",
                                                             new BsonArray{
                                                                 "$Previous.Shipment",
                                                                 0.0
                                                             }
                                                         )
                                                     },
                                                     {
                                                         "then",
                                                         100.00
                                                     },
                                                     {
                                                         "else",
                                                         new BsonDocument("$multiply",
                                                             new BsonArray
                                                             {
                                                                 new BsonDocument("$divide",
                                                                     new BsonArray
                                                                         {
                                                                             new BsonDocument("$subtract",
                                                                                 new BsonArray { "$Current.Shipment","$Previous.Shipment"}),
                                                                             "$Previous.Shipment"
                                                                         }),
                                                                 100
                                                             })
                                                     }
                                                }
                                             ),
                                             0.0
                                         }
                                     )

                                 }
                             }
                         },
                         { "Revenue",
                             new BsonDocument
                             {
                                 { "Value",
                                     new BsonDocument("$subtract",
                                     new BsonArray
                                     {
                                         "$Current.Revenue",
                                         "$Previous.Revenue"
                                     })
                                 },
                                 { "Percentage",
                                     new BsonDocument("$ifNull",
                                         new BsonArray{
                                             new BsonDocument("$cond",
                                                 new BsonDocument{
                                                     {
                                                         "if",
                                                         new BsonDocument("$eq",
                                                             new BsonArray{
                                                                 "$Previous.Revenue",
                                                                 0.0
                                                             }
                                                         )
                                                     },
                                                     {
                                                         "then",
                                                         100.00
                                                     },
                                                     {
                                                         "else",
                                                         new BsonDocument("$multiply",
                                                         new BsonArray
                                                         {
                                                             new BsonDocument("$divide",
                                                                 new BsonArray
                                                                 {
                                                                     new BsonDocument("$subtract",
                                                                         new BsonArray
                                                                             {
                                                                                 "$Current.Revenue",
                                                                                 "$Previous.Revenue"
                                                                             }),
                                                                     "$Previous.Revenue"
                                                                 }),
                                                             100
                                                         })
                                                     }
                                                 }
                                             ),
                                             0.0
                                         }
                                     )
                                 }
                             }
                         },
                         { "Volume",
                                 new BsonDocument
                                 {
                                     { "Value",
                                         new BsonDocument("$subtract",
                                         new BsonArray
                                         {
                                             "$Current.Volume",
                                             "$Previous.Volume"
                                         })
                                     },
                                     { "Percentage",
                                         new BsonDocument("$ifNull",
                                             new BsonArray{
                                                 new BsonDocument("$cond",
                                                     new BsonDocument
                                                     {
                                                         {
                                                             "if",
                                                             new BsonDocument("$eq",
                                                                 new BsonArray{
                                                                    "$Previous.Volume",
                                                                    0.0
                                                                 }
                                                             )
                                                         },
                                                         {
                                                             "then", 100.00
                                                         },
                                                         {
                                                             "else",
                                                             new BsonDocument("$multiply",
                                                                 new BsonArray
                                                                 {
                                                                     new BsonDocument("$divide",
                                                                     new BsonArray
                                                                         {
                                                                             new BsonDocument("$subtract",
                                                                             new BsonArray
                                                                                 {
                                                                                     "$Current.Volume",
                                                                                     "$Previous.Volume"
                                                                                 }),
                                                                             "$Previous.Volume"
                                                                         }),
                                                                     100
                                                                 })
                                                         }
                                                     }
                                                 )
                                                 ,
                                                 0.0
                                             }
                                         )

                                     }
                                 }
                         },
                         { "Gp",
                             new BsonDocument
                             {
                                 { "Value",
                                     new BsonDocument("$subtract",
                                         new BsonArray
                                         {
                                             "$Current.Gp",
                                             "$Previous.Gp"
                                         })
                                 },
                                 { "Percentage",
                                     new BsonDocument("$ifNull",
                                         new BsonArray {
                                             new BsonDocument("$cond",
                                                 new BsonDocument{
                                                     {
                                                         "if",
                                                         new BsonDocument("$eq",
                                                             new BsonArray{
                                                                 "$Previous.Gp",
                                                                 0.0
                                                             }
                                                         )
                                                     },
                                                     {
                                                         "then", 100.00
                                                     },
                                                     {
                                                         "else",
                                                         new BsonDocument("$multiply",
                                                             new BsonArray
                                                             {
                                                                 new BsonDocument("$divide",
                                                                     new BsonArray
                                                                         {
                                                                             new BsonDocument("$subtract",
                                                                                 new BsonArray
                                                                                 {
                                                                                     "$Current.Gp",
                                                                                     "$Previous.Gp"
                                                                                 }),
                                                                             "$Previous.Volume"
                                                                         }),
                                                                 100
                                                             })
                                                     }
                                                 }
                                             ),
                                             0.0
                                         }
                                     )
                                 }
                             }
                         }
                     }
                 }
             }
     }
 };

                var pipeline = new List<BsonDocument>();
                pipeline.Add(addShipmentForwarding);
                pipeline.Add(addMatchingSubShipments);
                pipeline.Add(addShipment);
                pipeline.Add(jobCostingNotNull);
                pipeline.Add(projectionBase);
                pipeline.Add(addNewFieldDate);
                pipeline.Add(filterByRangeDate);
                pipeline.Add(filterByShipmentEvent);
                pipeline.Add(filterOrgNotNull);
                pipeline.Add(unwindOrganisation);
                pipeline.Add(groupByCountry);
                pipeline.Add(projectionFirstStage);
                pipeline.Add(unionWith);
                pipeline.Add(groupByCountryName);
                pipeline.Add(projectionIntoCurrentAndPrev);
                pipeline.Add(projectionWithChanges);

                var results = await _universalShipmentCollection.AggregateAsync<BsonDocument>(pipeline.ToArray());
                

                await results.ForEachAsync(result =>
                {
                    var current = result.GetValue("Current").AsBsonDocument;
                    var change = result.GetValue("Change").AsBsonDocument;

                    var changeShipment = change.GetValue("Shipment").AsBsonDocument;
                    var changeRevenue = change.GetValue("Revenue").AsBsonDocument;
                    var changeVolume = change.GetValue("Volume").AsBsonDocument;
                    var changeGp = change.GetValue("Gp").AsBsonDocument;

                    double shipment = current.GetValue("Shipment").AsInt32;
                    double revenue = current.GetValue("Revenue").AsDouble;
                    double volume = current.GetValue("Volume").AsDouble;
                    double gp = current.GetValue("Gp").AsDouble;


                    double shipmentVal = changeShipment.GetValue("Value").AsInt32;
                    double shipmentPercent = changeShipment.GetValue("Percentage").AsDouble;
                    double revVal = changeRevenue.GetValue("Value").AsDouble;
                    double revPercent = changeRevenue.GetValue("Percentage").AsDouble;
                    double volVal = changeVolume.GetValue("Value").AsDouble;
                    double volPercent = changeVolume.GetValue("Percentage").AsDouble;
                    double gpVal = changeGp.GetValue("Value").AsDouble;
                    double gpPercent = changeGp.GetValue("Percentage").AsDouble;

                    var changeStatus = new ChangesDto();
                    changeStatus.Shipment = new PercentageValue(shipmentVal, shipmentPercent);
                    changeStatus.Revenue = new PercentageValue(revVal, revPercent);
                    changeStatus.Volume = new PercentageValue(volVal, volPercent);
                    changeStatus.Gp = new PercentageValue(gpVal, gpPercent);

                    CountryCTDTO countryCTDTO = new CountryCTDTO();
                    countryCTDTO.Name = result.GetValue("Name").AsString;
                    countryCTDTO.Changes = changeStatus;
                    countryCTDTO.Current = new PeriodStatus(shipment, revenue, volume, gp);

                    var prevElement = result.GetValue("Previous", null).AsBsonDocument;
                    if (prevElement != null)
                    {
                        var prev = prevElement.AsBsonDocument;
                        double prevShipment = prev.GetValue("Shipment").AsInt32;
                        double prevRevenue = prev.GetValue("Revenue").AsDouble;
                        double prevVolume = prev.GetValue("Volume").AsDouble;
                        double prevGp = prev.GetValue("Gp").AsDouble;
                        countryCTDTO.Previous = new PeriodStatus(prevShipment, prevRevenue, prevVolume, prevGp);
                    }

                    listCountryDTO.Add(countryCTDTO);
                });

            }

            catch (Exception ex) {
                throw new InvalidOperationException("An error occurred while getting countries.", ex);
            }
            return listCountryDTO;

        }

    }
}
