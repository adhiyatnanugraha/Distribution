using LogisticalApi.Models.CargowiseData;
using MongoDB.Bson.Serialization;
using MongoDB.Bson;
using MongoDB.Driver;
using LogisticalApi.Dtos;
using System.Reactive;
using CargowiseLibrary.UniversalShipment;
using System.Dynamic;
using System.Text.Json;
using Microsoft.Extensions.Hosting;

namespace LogisticalApi.Aggregations.Analytics
{
    public class CostAggregations
    {

        public async Task<object> TotalCostByModes(
            FilterDefinition<CargowiseUniversalShipment> filterDefinition,
            IMongoCollection<CargowiseUniversalShipment> _universalShipmentCollection,
            string currency
        )
        {
            BsonDocument[] pipeline;
            object costs = new object();
            List<object> transports = new List<object>();
            try
            {
                var serializer = BsonSerializer.SerializerRegistry.GetSerializer<CargowiseUniversalShipment>();
                var matchStage = filterDefinition.Render(serializer, BsonSerializer.SerializerRegistry);
                pipeline = new BsonDocument[]
                {
                    new BsonDocument("$match", matchStage),
                    new BsonDocument("$match",
                    new BsonDocument()),
                    new BsonDocument("$project",
                    new BsonDocument
                        {
                            { "TransportMode", "$UniversalShipmentData.Shipment.TransportMode" },
                            { "JobCosting",
                    new BsonDocument("$ifNull",
                    new BsonArray
                                {
                                    "$UniversalShipmentData.Shipment.JobCosting",
                                    "$UniversalShipmentData.Shipment.SubShipmentCollection.JobCosting"
                                }) }
                        }),
                    new BsonDocument("$match",
                    new BsonDocument
                        {
                            { "JobCosting.ChargeLineCollection",
                    new BsonDocument("$ne", BsonNull.Value) },
                            { "JobCosting.ChargeLineCollection.CostIsPosted", true }
                        }),
                    new BsonDocument("$match",
                    new BsonDocument("JobCosting.ChargeLineCollection",
                    new BsonDocument("$elemMatch",
                    new BsonDocument("CostOSCurrency.Code", $"{currency}")))),
                    new BsonDocument("$match",
                    new BsonDocument("$expr",
                    new BsonDocument("$gte",
                    new BsonArray
                                {
                                    new BsonDocument("$size", "$JobCosting.ChargeLineCollection"),
                                    1
                                }))),
                    new BsonDocument("$project",
                    new BsonDocument
                        {
                            { "TransportMode.Code", 1 },
                            { "JobCosting.ChargeLineCollection", 1 }
                        }),
                    new BsonDocument("$project",
                    new BsonDocument
                        {
                            { "transportMode", "$TransportMode.Code" },
                            { "chargeLineCollection",
                    new BsonDocument("$map",
                    new BsonDocument
                                {
                                    { "input", "$JobCosting.ChargeLineCollection" },
                                    { "as", "collection" },
                                    { "in",
                    new BsonDocument
                                    {
                                        { "line", "$$collection" },
                                        { "currency", "$$collection.CostOSCurrency.Code" },
                                        { "amount",
                    new BsonDocument("$convert",
                    new BsonDocument
                                            {
                                                { "input", "$$collection.CostLocalAmount" },
                                                { "to", "double" },
                                                { "onError", BsonNull.Value },
                                                { "onNull", BsonNull.Value }
                                            }) }
                                    } }
                                }) }
                        }),
                    new BsonDocument("$project",
                    new BsonDocument
                        {
                            { "transportMode", 1 },
                            { "totalAmount",
                    new BsonDocument("$sum", "$chargeLineCollection.amount") },
                            { "currency", "$chargeLineCollection.currency" }
                        }),
                    new BsonDocument("$unwind",
                    new BsonDocument("path", "$currency")),
                    new BsonDocument("$group",
                    new BsonDocument
                        {
                            { "_id", "$transportMode" },
                            { "totalAmount",
                    new BsonDocument("$sum", "$totalAmount") },
                            { "shipment",
                    new BsonDocument("$sum", 1) }
                        }),
                    new BsonDocument("$group",
                    new BsonDocument
                        {
                            { "_id", BsonNull.Value },
                            { "transport",
                    new BsonDocument("$push",
                    new BsonDocument
                                {
                                    { "mode", "$_id" },
                                    { "shipmentCount", "$shipment" },
                                    { "amount", "$totalAmount" }
                                }) },
                            { "totalShipment",
                    new BsonDocument("$sum", "$shipment") },
                            { "overalAmount",
                    new BsonDocument("$sum", "$totalAmount") }
                        }),
                    new BsonDocument("$unwind", "$transport"),
                    new BsonDocument("$addFields",
                    new BsonDocument("transport.percentage",
                    new BsonDocument("$multiply",
                    new BsonArray
                                {
                                    new BsonDocument("$divide",
                                    new BsonArray
                                        {
                                            "$transport.amount",
                                            "$overalAmount"
                                        }),
                                    100
                                }))),
                    new BsonDocument("$project",
                    new BsonDocument
                        {
                            { "_id", 0 },
                            { "transport", 1 },
                            { "totalShipment", 1 },
                            { "overalAmount", 1 }
                        })
                };
                if (pipeline != null && pipeline.Length > 0)
                {
                    var result = await _universalShipmentCollection.AggregateAsync<BsonDocument>(pipeline);
                    int totalShipment = 0;
                    double overalAmount = 0;
                    await result.ForEachAsync(doc =>
                    {
                        var transport = doc.GetValue("transport", null).AsBsonDocument;
                        var transportObject = new
                        {
                            mode = transport.GetValue("mode", "").AsString, // Get the 'mode'
                            shipmentCount = transport.GetValue("shipmentCount", 0).AsInt32, // Get the 'shipmentCount'
                            amount = transport.GetValue("amount", 0).ToDouble(), // Get the 'amount'
                            percentage = transport.GetValue("percentage", 0).AsDouble
                        };
                        if (transport != null)
                        {
                            transports.Add(transportObject);
                        }

                        // Extract TotalShipment and OveralAmount from the first document only
                        if (totalShipment == 0 && overalAmount == 0)
                        {
                            totalShipment = doc.GetValue("totalShipment", 0).AsInt32;
                            overalAmount = doc.GetValue("overalAmount", 0).AsDouble;
                        }
                    });
                    costs = new
                    {
                        TotalShipment = totalShipment,
                        OveralAmount = overalAmount,
                        Transports = transports
                    };
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("An error occurred while counting ports group.", ex);
            }
            return costs;
        }


        public async Task<object> PortCharges(
            FilterDefinition<CargowiseUniversalShipment> filterDefinition,
            IMongoCollection<CargowiseUniversalShipment> _universalShipmentCollection,
            string currency
        )
        {
            BsonDocument[] pipeline;
            List<object> costs = new List<object>();
            object portCharges = new object();
            double overalAmount = 0;
            try
            {
                var serializer = BsonSerializer.SerializerRegistry.GetSerializer<CargowiseUniversalShipment>();
                var matchStage = filterDefinition.Render(serializer, BsonSerializer.SerializerRegistry);
                pipeline = new BsonDocument[]
                {
                    new BsonDocument("$match", matchStage),
                    new BsonDocument("$match",
                    new BsonDocument("UniversalShipmentData.Shipment.JobCosting",
                    new BsonDocument("$ne", BsonNull.Value))),
                    new BsonDocument("$match",
                    new BsonDocument("UniversalShipmentData.Shipment.JobCosting.ChargeLineCollection",
                    new BsonDocument("$ne", BsonNull.Value))),
                    new BsonDocument("$match",
                    new BsonDocument("UniversalShipmentData.Shipment.JobCosting.ChargeLineCollection",
                    new BsonDocument("$elemMatch",
                    new BsonDocument("CostOSCurrency.Code", $"{currency}")))),
                    new BsonDocument("$project",
                    new BsonDocument
                        {
                            { "UniversalShipmentData.Shipment.JobCosting.ChargeLineCollection", 1 },
                            { "MainFreight",
                    new BsonDocument("$map",
                    new BsonDocument
                                {
                                    { "input", "$UniversalShipmentData.Shipment.JobCosting.ChargeLineCollection" },
                                    { "as", "item" },
                                    { "in",
                    new BsonDocument
                                    {
                                        { "chargeCode",
                    new BsonDocument("$cond",
                    new BsonDocument
                                            {
                                                { "if",
                    new BsonDocument("$eq",
                    new BsonArray
                                                    {
                                                        "$$item.ChargeCodeGroup.Code",
                                                        "ORG"
                                                    }) },
                                                { "then", "Loading Cost" },
                                                { "else",
                    new BsonDocument("$cond",
                    new BsonDocument
                                                    {
                                                        { "if",
                    new BsonDocument("$eq",
                    new BsonArray
                                                            {
                                                                "$$item.ChargeCodeGroup.Code",
                                                                "FRT"
                                                            }) },
                                                        { "then", "Main Freight" },
                                                        { "else", "Discharge Cost" }
                                                    }) }
                                            }) },
                                        { "amount",
                    new BsonDocument("$convert",
                    new BsonDocument
                                            {
                                                { "input", "$$item.CostOSAmount" },
                                                { "to", "double" },
                                                { "onError", BsonNull.Value },
                                                { "onNull", BsonNull.Value }
                                            }) }
                                    } }
                                }) }
                        }),
                    new BsonDocument("$unwind",
                    new BsonDocument("path", "$MainFreight")),
                    new BsonDocument("$group",
                    new BsonDocument
                        {
                            { "_id", "$MainFreight.chargeCode" },
                            { "TotalAmount",
                    new BsonDocument("$sum", "$MainFreight.amount") }
                        }),
                    new BsonDocument("$group",
                    new BsonDocument
                        {
                            { "_id", BsonNull.Value },
                            { "PortCharges",
                    new BsonDocument("$push",
                    new BsonDocument
                                {
                                    { "ChargeGroup", "$_id" },
                                    { "Amount", "$TotalAmount" }
                                }) },
                            { "OveralAmount",
                    new BsonDocument("$sum", "$TotalAmount") }
                        }),
                    new BsonDocument("$unwind", "$PortCharges"),
                    new BsonDocument("$addFields",
                    new BsonDocument("PortCharges.Percentage",
                    new BsonDocument("$cond",
                    new BsonDocument
                                {
                                    { "if",
                    new BsonDocument("$eq",
                    new BsonArray
                                        {
                                            "$OveralAmount",
                                            0
                                        }) },
                                    { "then", 0 },
                                    { "else",
                    new BsonDocument("$multiply",
                    new BsonArray
                                        {
                                            new BsonDocument("$divide",
                                            new BsonArray
                                                {
                                                    "$PortCharges.Amount",
                                                    "$OveralAmount"
                                                }),
                                            100
                                        }) }
                                }))),
                    new BsonDocument("$project",
                    new BsonDocument
                        {
                            { "_id", 0 },
                            { "PortCharges", 1 },
                            { "OveralAmount", 1 }
                        })
                };
                if (pipeline != null && pipeline.Length > 0)
                {
                    var result = await _universalShipmentCollection.AggregateAsync<BsonDocument>(pipeline);

                    await result.ForEachAsync(doc =>
                    {
                        var portChargesValue = doc.GetValue("PortCharges", null);
                        if (overalAmount == 0) overalAmount = doc.GetValue("OveralAmount", 0).AsDouble;
                        var cost = new
                        {
                            ChargesGroup = "",
                            Amount = 0.0,
                            Persentage = 0.0
                        };
                        if (portChargesValue != null && portChargesValue.IsBsonDocument)
                        {
                            var portCharges = portChargesValue.AsBsonDocument;
                            cost = new
                            {
                                ChargesGroup = portCharges.GetValue("ChargeGroup", "").AsString,
                                Amount = portCharges.GetValue("Amount", 0).ToDouble(),
                                Persentage = portCharges.GetValue("Percentage", 0).ToDouble()
                            };
                            
                        }
                        costs.Add(cost);
                        
                        

                        

                    });

                }
                portCharges = new
                {
                    OveralAmount = overalAmount,
                    Costs = costs
                };
            }

            catch (Exception ex)
            {
                throw new InvalidOperationException("An error occurred while counting ports group.", ex);
            }
            return portCharges;
        }

        public async Task<List<dynamic>> GetMonthlyCost(
          FilterDefinition<CargowiseUniversalShipment> filterDefinition,
          IMongoCollection<CargowiseUniversalShipment> _universalShipmentCollection,
          string currency,
          string startDateStr,
          string endDateStr,
          DateType type,
          bool isEstimate
      )
        {
            BsonDocument[] pipeline;
            List<dynamic> costs = new List<dynamic>();
            try
            {
                var serializer = BsonSerializer.SerializerRegistry.GetSerializer<CargowiseUniversalShipment>();
                var matchStage = filterDefinition.Render(serializer, BsonSerializer.SerializerRegistry);
                pipeline = new BsonDocument[]
                {
                    new BsonDocument("$match", matchStage),
                    new BsonDocument("$match",
                    new BsonDocument("$and",
                    new BsonArray
                            {
                                new BsonDocument("$or",
                                new BsonArray
                                    {
                                        new BsonDocument("UniversalShipmentData.Shipment.JobCosting.ChargeLineCollection.CostIsPosted", true),
                                        new BsonDocument("UniversalShipmentData.Shipment.SubShipmentCollection.JobCosting.ChargeLineCollection.CostIsPosted", true)
                                    }),
                                new BsonDocument("$or",
                                new BsonArray
                                    {
                                        new BsonDocument("UniversalShipmentData.Shipment.JobCosting.ChargeLineCollection.CostOSCurrency.Code", $"{currency}"),
                                        new BsonDocument("UniversalShipmentData.Shipment.SubShipmentCollection.JobCosting.ChargeLineCollection.CostOSCurrency.Code", $"{currency}")
                                    })
                            })),
                    new BsonDocument("$project",
                    new BsonDocument
                        {
                            { "TransactionDate",
                    new BsonDocument("$cond",
                    new BsonDocument
                                {
                                    { "if",
                    new BsonDocument("$ne",
                    new BsonArray
                                        {
                                            new BsonDocument("$filter",
                                            new BsonDocument
                                                {
                                                    { "input", "$UniversalShipmentData.Shipment.DateCollection" },
                                                    { "as", "date" },
                                                    { "cond",
                                            new BsonDocument("$and",
                                            new BsonArray
                                                        {
                                                            new BsonDocument("$eq",
                                                            new BsonArray
                                                                {
                                                                    "$$date.IsEstimate",
                                                                    isEstimate
                                                                }),
                                                            new BsonDocument("$eq",
                                                            new BsonArray
                                                                {
                                                                    "$$date.Type",
                                                                    type
                                                                })
                                                        }) }
                                                }),
                                            new BsonArray()
                                        }) },
                                    { "then",
                    new BsonDocument("$arrayElemAt",
                    new BsonArray
                                        {
                                            new BsonDocument("$map",
                                            new BsonDocument
                                                {
                                                    { "input",
                                            new BsonDocument("$filter",
                                            new BsonDocument
                                                        {
                                                            { "input", "$UniversalShipmentData.Shipment.DateCollection" },
                                                            { "as", "date" },
                                                            { "cond",
                                            new BsonDocument("$and",
                                            new BsonArray
                                                                {
                                                                    new BsonDocument("$eq",
                                                                    new BsonArray
                                                                        {
                                                                            "$$date.IsEstimate",
                                                                            isEstimate
                                                                        }),
                                                                    new BsonDocument("$eq",
                                                                    new BsonArray
                                                                        {
                                                                            "$$date.Type",
                                                                            type
                                                                        })
                                                                }) }
                                                        }) },
                                                    { "as", "filteredDate" },
                                                    { "in", "$$filteredDate.Value" }
                                                }),
                                            0
                                        }) },
                                    { "else", BsonNull.Value }
                                }) },
                            { "JobCosting",
                    new BsonDocument("$cond",
                    new BsonDocument
                                {
                                    { "if",
                    new BsonDocument("$ne",
                    new BsonArray
                                        {
                                            "$UniversalShipmentData.Shipment.JobCosting",
                                            BsonNull.Value
                                        }) },
                                    { "then", "$UniversalShipmentData.Shipment.JobCosting" },
                                    { "else", "$UniversalShipmentData.Shipment.SubShipmentCollection.JobCosting" }
                                }) },
                            { "TransportMode",
                    new BsonDocument("$cond",
                    new BsonDocument
                                {
                                    { "if",
                    new BsonDocument("$ne",
                    new BsonArray
                                        {
                                            "$UniversalShipmentData.Shipment.TransportMode.Code",
                                            BsonNull.Value
                                        }) },
                                    { "then", "$UniversalShipmentData.Shipment.TransportMode.Code" },
                                    { "else", "$UniversalShipmentData.Shipment.SubShipmentCollection.TransportMode.Code" }
                                }) }
                        }),
                    new BsonDocument("$match",
                    new BsonDocument("TransactionDate",
                    new BsonDocument("$ne", BsonNull.Value))),
                    new BsonDocument("$unwind", "$TransactionDate"),
                    new BsonDocument("$project",
                    new BsonDocument
                        {
                            { "TransactionDate",
                    new BsonDocument("$dateFromString",
                    new BsonDocument("dateString", "$TransactionDate")) },
                            { "JobCosting.ChargeLineCollection", 1 },
                            { "TransportMode", 1 }
                        }),
                    new BsonDocument("$project",
                    new BsonDocument
                        {
                            { "transportMode", "$TransportMode" },
                            { "transactionDate", "$TransactionDate" },
                            { "chargeLineCollection",
                    new BsonDocument("$map",
                    new BsonDocument
                                {
                                    { "input", "$JobCosting.ChargeLineCollection" },
                                    { "as", "collection" },
                                    { "in",
                    new BsonDocument
                                    {
                                        { "line", "$$collection" },
                                        { "currency", "$$collection.CostOSCurrency.Code" },
                                        { "amount",
                    new BsonDocument("$convert",
                    new BsonDocument
                                            {
                                                { "input", "$$collection.CostLocalAmount" },
                                                { "to", "double" },
                                                { "onError", BsonNull.Value },
                                                { "onNull", BsonNull.Value }
                                            }) }
                                    } }
                                }) }
                        }),
                    new BsonDocument("$project",
                    new BsonDocument
                        {
                            { "transportMode", 1 },
                            { "transactionDate", 1 },
                            { "totalAmount",
                    new BsonDocument("$sum", "$chargeLineCollection.amount") },
                            { "currency", "$chargeLineCollection.currency" }
                        }),
                    new BsonDocument("$group",
                    new BsonDocument
                        {
                            { "_id",
                    new BsonDocument
                            {
                                { "year",
                    new BsonDocument("$year", "$transactionDate") },
                                { "month",
                    new BsonDocument("$month", "$transactionDate") },
                                { "transportMode", "$transportMode" }
                            } },
                            { "totalAmount",
                    new BsonDocument("$sum", "$totalAmount") }
                        }),
                    new BsonDocument("$group",
                    new BsonDocument
                        {
                            { "_id", "$_id.transportMode" },
                            { "data",
                    new BsonDocument("$push",
                    new BsonDocument
                                {
                                    { "Month", "$_id.month" },
                                    { "Year", "$_id.year" },
                                    { "TotalAmount", "$totalAmount" }
                                }) }
                        }),
                    new BsonDocument("$project",
                    new BsonDocument
                        {
                            { "TransportMode", "$_id" },
                            { "Data",
                    new BsonDocument("$sortArray",
                    new BsonDocument
                                {
                                    { "input", "$data" },
                                    { "sortBy",
                    new BsonDocument
                                    {
                                        { "Year", 1 },
                                        { "Month", 1 }
                                    } }
                                }) },
                            { "_id", 0 }
                        })
                };
                if (pipeline != null && pipeline.Length > 0)
                {

                    var result = await _universalShipmentCollection.AggregateAsync<BsonDocument>(pipeline);
                    var startDate = new DateTime(DateTime.Now.Year, 1, 1);
                    var endDate = DateTime.Now;

                    if (!string.IsNullOrEmpty(startDateStr) && !string.IsNullOrEmpty(endDateStr))
                    {
                        startDate = DateTime.Parse(startDateStr);
                        endDate = DateTime.Parse(endDateStr);
                    }

                    var months = Enumerable.Range(0, (endDate.Year - startDate.Year) * 12 + endDate.Month - startDate.Month + 1)
                        .Select(i => new
                        {
                            Year = startDate.Year + (startDate.Month + i - 1) / 12,
                            Month = (startDate.Month + i - 1) % 12 + 1
                        })
                        .ToList();

                    var transportModeData = new Dictionary<string, List<(int Year, int Month, double TotalAmount)>>();

                    await result.ForEachAsync(doc =>
                    {
                        var transportMode = doc.GetValue("TransportMode", "").AsString;
                        var dataArray = doc.GetValue("Data").AsBsonArray;

                        foreach (var dataItem in dataArray)
                        {
                            var dataDoc = dataItem.AsBsonDocument;
                            var year = dataDoc.GetValue("Year", 0).AsInt32;
                            var month = dataDoc.GetValue("Month", 0).AsInt32;
                            var totalAmount = Math.Round(dataDoc.GetValue("TotalAmount", 0).AsDouble, 2);

                            if (!transportModeData.ContainsKey(transportMode))
                            {
                                transportModeData[transportMode] = new List<(int Year, int Month, double TotalAmount)>();
                            }

                            transportModeData[transportMode].Add((year, month, totalAmount));
                        }
                    });


                    foreach (var month in months)
                    {
                        foreach (var mode in transportModeData.Keys)
                        {
                            var totalAmount = transportModeData[mode].FirstOrDefault(x => x.Year == month.Year && x.Month == month.Month).TotalAmount;

                            dynamic resultObject = new ExpandoObject();
                            resultObject.TransportMode = mode;
                            resultObject.Data = new List<object>
                            {
                                new
                                {
                                    month.Month,
                                    month.Year,
                                    TotalAmount = totalAmount == 0 ? 0.0 : totalAmount
                                }
                            };

                            costs.Add(resultObject);
                        }
                    }

                    costs = costs
                    .GroupBy(x => x.TransportMode)
                    .Select(g =>
                    {
                        dynamic groupResult = new ExpandoObject();
                        groupResult.TransportMode = g.Key;
                        groupResult.Data = g.SelectMany(d => (List<object>)d.Data).ToList();
                        return groupResult;
                    }).ToList();
                }




            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("An error occurred while counting ports group.", ex);
            }
            return costs;
        }


        public async Task<object> TotalCostByPort(
            FilterDefinition<CargowiseUniversalShipment> filterDefinition,
            IMongoCollection<CargowiseUniversalShipment> _universalShipmentCollection,
            string currency
        )
        {
            BsonDocument[] pipeline;
            List<object> costs = new List<object>();
            try
            {
                var serializer = BsonSerializer.SerializerRegistry.GetSerializer<CargowiseUniversalShipment>();
                var matchStage = filterDefinition.Render(serializer, BsonSerializer.SerializerRegistry);
                pipeline = new BsonDocument[]
                {
                    new BsonDocument("$match", matchStage),
                    new BsonDocument("$match",
                    new BsonDocument("UniversalShipmentData.Shipment.JobCosting",
                    new BsonDocument("$ne", BsonNull.Value))),
                    new BsonDocument("$match",
                    new BsonDocument("UniversalShipmentData.Shipment.JobCosting.ChargeLineCollection",
                    new BsonDocument("$ne", BsonNull.Value))),
                    new BsonDocument("$match",
                    new BsonDocument("UniversalShipmentData.Shipment.JobCosting.ChargeLineCollection",
                    new BsonDocument("$elemMatch",
                    new BsonDocument("CostOSCurrency.Code", $"{currency}")))),
                    new BsonDocument("$project",
                    new BsonDocument
                        {
                            { "UniversalShipmentData.Shipment.JobCosting.ChargeLineCollection", 1 },
                            { "MainFreight",
                    new BsonDocument("$map",
                    new BsonDocument
                                {
                                    { "input", "$UniversalShipmentData.Shipment.JobCosting.ChargeLineCollection" },
                                    { "as", "item" },
                                    { "in",
                    new BsonDocument
                                    {
                                        { "chargeCode",
                    new BsonDocument("$cond",
                    new BsonDocument
                                            {
                                                { "if",
                    new BsonDocument("$eq",
                    new BsonArray
                                                    {
                                                        "$$item.ChargeCodeGroup.Code",
                                                        "ORG"
                                                    }) },
                                                { "then", "Loading Cost" },
                                                { "else",
                    new BsonDocument("$cond",
                    new BsonDocument
                                                    {
                                                        { "if",
                    new BsonDocument("$eq",
                    new BsonArray
                                                            {
                                                                "$$item.ChargeCodeGroup.Code",
                                                                "FRT"
                                                            }) },
                                                        { "then", "Main Freight" },
                                                        { "else", "Discharge Cost" }
                                                    }) }
                                            }) },
                                        { "amount",
                                        new BsonDocument("$convert",
                                        new BsonDocument
                                        {
                                            { "input", "$$item.CostOSAmount" },
                                            { "to", "double" },
                                            { "onError", BsonNull.Value },
                                            { "onNull", BsonNull.Value }
                                        }) }
                                    } }
                                }) },
                            { "Ports",
                            new BsonDocument("$setUnion",
                            new BsonArray
                            {
                                new BsonArray
                                {
                                    new BsonDocument("$ifNull",
                                    new BsonArray
                                        {
                                            "$UniversalShipmentData.Shipment.PortOfOrigin.Code",
                                            "$UniversalShipmentData.Shipment.SubShipmentCollection.PortOfDestination.Code"
                                        })
                                },
                                new BsonArray
                                {
                                    new BsonDocument("$ifNull",
                                    new BsonArray
                                        {
                                            "$UniversalShipmentData.Shipment.PortOfDestination.Code",
                                            "$UniversalShipmentData.Shipment.SubShipmentCollection.PortOfDestination.Code"
                                        })
                                }
                            }) }
                    }),
                    new BsonDocument("$unwind", "$Ports"),
                    new BsonDocument("$unwind",
                    new BsonDocument("path", "$MainFreight")),
                    new BsonDocument("$group",
                    new BsonDocument
                    {
                        { "_id",
                        new BsonDocument
                        {
                            { "cost", "$MainFreight.chargeCode" },
                            { "port", "$Ports" }
                        } },
                        { "TotalAmount",
                        new BsonDocument("$sum", "$MainFreight.amount") }
                    }),
                    new BsonDocument("$sort",
                    new BsonDocument
                        {
                            { "TotalAmount", -1 },
                            { "_id.port", 1 }
                        }),
                    new BsonDocument("$group",
                    new BsonDocument
                    {
                        { "_id", "$_id.port" },
                        { "costs",
                            new BsonDocument("$push",
                            new BsonDocument
                            {
                                { "cost", "$_id.cost" },
                                { "amount", "$TotalAmount" }
                            }) },
                        { "total", new BsonDocument("$sum", "$TotalAmount") }
                    }),
                    new BsonDocument("$sort", new BsonDocument("total", -1)),
                    new BsonDocument("$limit", 10)
                };
                
                if (pipeline != null && pipeline.Length > 0)
                {
                    var result = await _universalShipmentCollection.AggregateAsync<BsonDocument>(pipeline);

                    await result.ForEachAsync(doc =>
                    {
                        var portCode = doc.GetValue("_id", null).AsString;
                        var costsArray = doc.GetValue("costs", null).AsBsonArray;

                        var parsedCosts = new List<dynamic>();

                        foreach (var costItem in costsArray)
                        {
                            var costDoc = costItem.AsBsonDocument;
                            var chargeGroup = costDoc.GetValue("cost", "").AsString;
                            var amount = costDoc.GetValue("amount", 0).AsDouble;

                            if (amount == 0) continue;

                            parsedCosts.Add(new
                            {
                                chargeGroup,
                                amount
                            });
                        }

                        costs.Add(new
                        {
                            Port = portCode,
                            Costs = parsedCosts
                        });
                    });

                }

            }

            catch (Exception ex)
            {
                throw new InvalidOperationException("An error occurred while counting ports group.", ex);
            }
            return costs;
        }

        public async Task<object> TotalCostByRoute(
            FilterDefinition<CargowiseUniversalShipment> filterDefinition,
            IMongoCollection<CargowiseUniversalShipment> _universalShipmentCollection,
            string currency
        )
        {
            BsonDocument[] pipeline;
            List<object> costs = new List<object>();
            try
            {
                var serializer = BsonSerializer.SerializerRegistry.GetSerializer<CargowiseUniversalShipment>();
                var matchStage = filterDefinition.Render(serializer, BsonSerializer.SerializerRegistry);
                pipeline = new BsonDocument[]
                {
                    new BsonDocument("$match", matchStage),
                    new BsonDocument("$match",
                    new BsonDocument("UniversalShipmentData.Shipment.JobCosting",
                    new BsonDocument("$ne", BsonNull.Value))),
                    new BsonDocument("$match",
                    new BsonDocument("UniversalShipmentData.Shipment.JobCosting.ChargeLineCollection",
                    new BsonDocument("$ne", BsonNull.Value))),
                    new BsonDocument("$match",
                    new BsonDocument("UniversalShipmentData.Shipment.JobCosting.ChargeLineCollection",
                    new BsonDocument("$elemMatch",
                    new BsonDocument("CostOSCurrency.Code", $"{currency}")))),
                    new BsonDocument(
                        "$project",
                        new BsonDocument
                        {
                            { "Origin", new BsonDocument("$ifNull", new BsonArray { "$UniversalShipmentData.Shipment.PortOfOrigin.Code", new BsonDocument("$arrayElemAt", new BsonArray { "$UniversalShipmentData.Shipment.SubShipmentCollection.PortOfOrigin.Code", 0 }) }) },
                            { "Destination", new BsonDocument("$ifNull", new BsonArray { "$UniversalShipmentData.Shipment.PortOfDestination.Code", new BsonDocument("$arrayElemAt", new BsonArray { "$UniversalShipmentData.Shipment.SubShipmentCollection.PortOfDestination.Code", 0 }) }) },
                            { "UniversalShipmentData.Shipment.JobCosting.ChargeLineCollection", 1 },
                            {
                                "MainFreight",
                                new BsonDocument(
                                    "$map",
                                    new BsonDocument
                                    {
                                        { "input", "$UniversalShipmentData.Shipment.JobCosting.ChargeLineCollection" },
                                        { "as", "item" },
                                        {
                                            "in",
                                            new BsonDocument
                                            {
                                                {
                                                    "chargeCode",
                                                    new BsonDocument(
                                                        "$cond",
                                                        new BsonDocument
                                                        {
                                                            { "if", new BsonDocument("$eq", new BsonArray { "$$item.ChargeCodeGroup.Code", "ORG" }) },
                                                            { "then", "Loading Cost" },
                                                            {
                                                                "else",
                                                                new BsonDocument(
                                                                    "$cond",
                                                                    new BsonDocument
                                                                    {
                                                                        { "if", new BsonDocument("$eq", new BsonArray { "$$item.ChargeCodeGroup.Code", "FRT" }) },
                                                                        { "then", "Main Freight" },
                                                                        { "else", "Discharge Cost" },
                                                                    }
                                                                )
                                                            },
                                                        }
                                                    )
                                                },
                                                {
                                                    "amount",
                                                    new BsonDocument(
                                                        "$convert",
                                                        new BsonDocument
                                                        {
                                                            { "input", "$$item.CostOSAmount" },
                                                            { "to", "double" },
                                                            { "onError", BsonNull.Value },
                                                            { "onNull", BsonNull.Value },
                                                        }
                                                    )
                                                },
                                            }
                                        },
                                    }
                                )
                            },
                        }
                    ),
                    new BsonDocument("$unwind", new BsonDocument("path", "$MainFreight")),
                    new BsonDocument(
                        "$group",
                        new BsonDocument
                        {
                            {
                                "_id",
                                new BsonDocument
                                {
                                    { "cost", "$MainFreight.chargeCode" },
                                    { "origin", "$Origin" },
                                    { "destination", "$Destination" },
                                }
                            },
                            { "TotalAmount", new BsonDocument("$sum", "$MainFreight.amount") },
                        }
                    ),
                    new BsonDocument(
                        "$group",
                        new BsonDocument
                        {
                            {
                                "_id",
                                new BsonDocument { { "origin", "$_id.origin" }, { "destination", "$_id.destination" } }
                            },
                            { "costs", new BsonDocument("$push", new BsonDocument { { "cost", "$_id.cost" }, { "amount", "$TotalAmount" } }) },
                            { "total", new BsonDocument("$sum", "$TotalAmount") },
                        }
                    ),
                    new BsonDocument("$sort", new BsonDocument { { "total", -1 }, { "_id.origin", 1 } }),
                    new BsonDocument("$skip", 0),
                    new BsonDocument("$limit", 10),
                };

                if (pipeline != null && pipeline.Length > 0)
                {
                    var result = await _universalShipmentCollection.AggregateAsync<BsonDocument>(pipeline);

                    await result.ForEachAsync(doc =>
                    {
                        var id = doc.GetValue("_id", BsonNull.Value).AsBsonDocument;
                        var portOfOrigin = id.GetValue("origin", "-").AsString;
                        var portOfDestination = id.GetValue("destination", "-").AsString;
                        var costsArray = doc.GetValue("costs", null).AsBsonArray;

                        var parsedCosts = new List<dynamic>();

                        foreach (var costItem in costsArray)
                        {
                            var costDoc = costItem.AsBsonDocument;
                            var chargeGroup = costDoc.GetValue("cost", "").AsString;
                            var amount = costDoc.GetValue("amount", 0).AsDouble;

                            if (amount == 0) continue;

                            parsedCosts.Add(new
                            {
                                chargeGroup,
                                amount
                            });
                        }

                        costs.Add(new
                        {
                            portOfOrigin,
                            portOfDestination,
                            Costs = parsedCosts
                        });
                    });

                }

            }

            catch (Exception ex)
            {
                throw new InvalidOperationException("An error occurred while counting ports group.", ex);
            }
            return costs;
        }
    }

}
