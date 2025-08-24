using CargowiseLibrary.UniversalShipment;
using DocumentFormat.OpenXml.Office2013.Excel;
using LogisticalApi.Dtos;
using LogisticalApi.Helpers;
using LogisticalApi.Models.CargowiseData;
using LogisticalApi.Models.Staff;
using Microsoft.AspNetCore.Http;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;
using Stripe;
using System.Linq;

namespace LogisticalApi.Aggregations
{
    public class ShipmentAggregation
    {
        private readonly GlobalFilter _globalFilter;

        public ShipmentAggregation (GlobalFilter globalFilter)
        {
            _globalFilter = globalFilter;
        }

        public async Task<object> GetMilestoneStatusCounts(
         IMongoCollection<CargowiseUniversalShipment> _universalShipmentCollection,
         BsonDocument[] dashboardFilter,
         BsonDocument[] dataViewCondition
        )
        {
            
            BsonDocument[] pipeline;
            //object statusCounts = new object();
           var statusCounts = new Dictionary<string, int>();
            try
            {
                pipeline = new BsonDocument[]
                {
                     new BsonDocument("$match",
                    new BsonDocument("$or",
                    new BsonArray
                            {
                                new BsonDocument("UniversalShipmentData.Shipment.MilestoneCollection",
                                new BsonDocument("$ne", BsonNull.Value)),
                                new BsonDocument("UniversalShipmentData.Shipment.SubShipmentCollection.MilestoneCollection",
                                new BsonDocument("$ne", BsonNull.Value))
                            })),
                    new BsonDocument("$project",
                    new BsonDocument
                        {
                            { "Milestones",
                    new BsonDocument("$filter",
                    new BsonDocument
                                {
                                    { "input",
                    new BsonDocument("$concatArrays",
                    new BsonArray
                                        {
                                            new BsonDocument("$ifNull",
                                            new BsonArray
                                                {
                                                    "$UniversalShipmentData.Shipment.MilestoneCollection",
                                                    new BsonArray()
                                                }),
                                            new BsonDocument("$reduce",
                                            new BsonDocument
                                                {
                                                    { "input",
                                            new BsonDocument("$ifNull",
                                            new BsonArray
                                                        {
                                                            "$UniversalShipmentData.Shipment.SubShipmentCollection",
                                                            new BsonArray()
                                                        }) },
                                                    { "initialValue",
                                            new BsonArray() },
                                                    { "in",
                                            new BsonDocument("$concatArrays",
                                            new BsonArray
                                                        {
                                                            "$$value",
                                                            new BsonDocument("$ifNull",
                                                            new BsonArray
                                                                {
                                                                    "$$this.MilestoneCollection",
                                                                    new BsonArray()
                                                                })
                                                        }) }
                                                })
                                        }) },
                                    { "as", "milestone" },
                                    { "cond",
                    new BsonDocument("$and",
                    new BsonArray
                                        {
                                            new BsonDocument("$ne",
                                            new BsonArray
                                                {
                                                    "$$milestone.ActualDate",
                                                    ""
                                                }),
                                            new BsonDocument("$ne",
                                            new BsonArray
                                                {
                                                    "$$milestone.ActualDate",
                                                    BsonNull.Value
                                                })
                                        }) }
                                }) },
                            { "_id", 1 }
                        }),
                    new BsonDocument("$unwind", "$Milestones"),
                    new BsonDocument("$sort",
                    new BsonDocument("Milestones.ActualDate", -1)),
                    new BsonDocument("$group",
                    new BsonDocument
                        {
                            { "_id", "$_id" },
                            { "LatestMilestone",
                    new BsonDocument("$first", "$Milestones") }
                        }),
                    new BsonDocument("$group",
                    new BsonDocument
                        {
                            { "_id", "$LatestMilestone.Description" },
                            { "count",
                    new BsonDocument("$sum", 1) }
                        }),
                    new BsonDocument("$project",
                    new BsonDocument
                        {
                            { "_id", 0 },
                            { "status", "$_id" },
                            { "count", 1 }
                        }),
                    new BsonDocument("$sort",
                    new BsonDocument("count", -1)),
                    new BsonDocument("$limit", 4)
                };
                var pipelineUnion = dataViewCondition.Concat(dashboardFilter).Concat(pipeline).ToList();
                var result = _universalShipmentCollection.Aggregate<BsonDocument>(pipelineUnion).ToList();

                foreach (var doc in result)
                {
                    statusCounts[doc["status"].AsString] = doc["count"].AsInt32;
                }

            }
            catch (Exception ex) 
            {
                throw new InvalidOperationException("An error occurred while counting milestone status counts.", ex);
            }
            return statusCounts; ;
        }

        public async Task<IEnumerable<CargowiseUniversalShipment>> GetShipmentByStatus(
        FilterDefinition<CargowiseUniversalShipment> filterDefinition,
        BsonDocument[] shipmentViewCondition,
        IMongoCollection<CargowiseUniversalShipment> _universalShipmentCollection,
        string status,
        int page,
        int pageSize
)
        {
            try
            {
                var serializer = BsonSerializer.SerializerRegistry.GetSerializer<CargowiseUniversalShipment>();
                var matchStage = filterDefinition.Render(serializer, BsonSerializer.SerializerRegistry);
                var pipeline = new List<BsonDocument>();

                if (matchStage != null && matchStage.ElementCount > 0)
                    pipeline = new List<BsonDocument> { new BsonDocument("$match", matchStage) };

                pipeline.AddRange(shipmentViewCondition);
                pipeline.AddRange(new List<BsonDocument>
                {
                    new BsonDocument("$addFields", new BsonDocument("Shipment.MilestoneCollection",
                        new BsonDocument("$map", new BsonDocument {
                            { "input", new BsonDocument("$setUnion", new BsonArray
                            {
                                new BsonDocument("$ifNull", new BsonArray
                                {
                                    "$Shipment.MilestoneCollection",
                                    new BsonArray()
                                }),
                                new BsonDocument("$ifNull", new BsonArray
                                {
                                    "$UniversalShipmentData.Shipment.MilestoneCollection",
                                    new BsonArray()
                                })
                            }) },
                            { "as", "milestone" },
                            { "in", new BsonDocument("$mergeObjects", new BsonArray {
                                "$$milestone",
                                new BsonDocument {
                                    { "ActualDate", new BsonDocument("$cond", new BsonDocument {
                                        { "if", new BsonDocument("$in", new BsonArray { "$$milestone.ActualDate", new BsonArray { BsonNull.Value, "" } }) },
                                        { "then", "" },
                                        { "else", new BsonDocument("$toDate", "$$milestone.ActualDate") }
                                    })},
                                    { "EstimatedDate", new BsonDocument("$cond", new BsonDocument {
                                        { "if", new BsonDocument("$in", new BsonArray { "$$milestone.EstimatedDate", new BsonArray { BsonNull.Value, "" } }) },
                                        { "then", "" },
                                        { "else", new BsonDocument("$toDate", "$$milestone.EstimatedDate") }
                                    })}
                                }
                            })}
                        }))
                    ),
                    new BsonDocument("$addFields", new BsonDocument("latestMilestone",
                        new BsonDocument("$arrayElemAt", new BsonArray {
                            new BsonDocument("$sortArray", new BsonDocument {
                                { "input", "$Shipment.MilestoneCollection" },
                                { "sortBy", new BsonDocument {
                                    { "ActualDate", -1 },
                                    { "EstimatedDate", -1 },
                                    { "Sequence", 1 }
                                }}
                            }),
                            0
                        }))
                    ),
                    new BsonDocument(
                        "$match",
                        status.ToLower() == "all" || string.IsNullOrEmpty(status)
                            ? new BsonDocument()
                            : new BsonDocument(
                                "latestMilestone.EventCode",
                                new BsonDocument(
                                    "$in",
                                    new BsonArray(
                                        EventStatusLookup.GetCodesByStatus(status.ToUpper())
                                    )
                                )
                            )
                    ),
                    new BsonDocument("$skip", (page - 1) * pageSize),
                    new BsonDocument("$limit", pageSize),
                    new BsonDocument("$project",
                        new BsonDocument
                        {
                            { "shipmentForwarding", 0 },
                            { "matchingSubShipments", 0 },
                            { "latestMilestone", 0 },
                            { "Shipment", 0 }
                        })
                });
                var result = await _universalShipmentCollection.Aggregate<BsonDocument>(pipeline).ToListAsync();
                return result.Select(doc => BsonSerializer.Deserialize<CargowiseUniversalShipment>(doc)).ToList();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error occurred while retrieving shipment data.", ex);
            }
        }


        public async Task<Dictionary<string, int>> GetShipmentMilestoneStatusCounts(
         FilterDefinition<CargowiseUniversalShipment> filterDefinition,
         BsonDocument[] dashboardCondition,
         BsonDocument[] subShipmentCondition,
         IMongoCollection<CargowiseUniversalShipment> _universalShipmentCollection
        )
        {
            try
            {
                var serializer = BsonSerializer.SerializerRegistry.GetSerializer<CargowiseUniversalShipment>();
                var statusCounts = new Dictionary<string, int>();
                var matchStage = filterDefinition.Render(serializer, BsonSerializer.SerializerRegistry);
                var pipeline = new List<BsonDocument>();

                if (matchStage != null && matchStage.ElementCount > 0)
                    pipeline = new List<BsonDocument> { new BsonDocument("$match", matchStage) };

                pipeline.AddRange(subShipmentCondition);
                if (dashboardCondition != null && dashboardCondition.Length > 0) pipeline.AddRange(dashboardCondition);
                pipeline.AddRange(new List<BsonDocument>
                {
                    new BsonDocument("$addFields", new BsonDocument("Shipment.MilestoneCollection",
                        new BsonDocument("$map", new BsonDocument {
                            { "input", new BsonDocument("$setUnion", new BsonArray
                            {
                                new BsonDocument("$ifNull", new BsonArray
                                {
                                    "$Shipment.MilestoneCollection",
                                    new BsonArray()
                                }),
                                new BsonDocument("$ifNull", new BsonArray
                                {
                                    "$UniversalShipmentData.Shipment.MilestoneCollection",
                                    new BsonArray()
                                })
                            }) },
                            { "as", "milestone" },
                            { "in", new BsonDocument("$mergeObjects", new BsonArray {
                                "$$milestone",
                                new BsonDocument {
                                    { "ActualDate", new BsonDocument("$cond", new BsonDocument {
                                        { "if", new BsonDocument("$in", new BsonArray { "$$milestone.ActualDate", new BsonArray { BsonNull.Value, "" } }) },
                                        { "then", "" },
                                        { "else", new BsonDocument("$toDate", "$$milestone.ActualDate") }
                                    })},
                                    { "EstimatedDate", new BsonDocument("$cond", new BsonDocument {
                                        { "if", new BsonDocument("$in", new BsonArray { "$$milestone.EstimatedDate", new BsonArray { BsonNull.Value, "" } }) },
                                        { "then", "" },
                                        { "else", new BsonDocument("$toDate", "$$milestone.EstimatedDate") }
                                    })}
                                }
                            })}
                        }))
                    ),
                    new BsonDocument("$addFields", new BsonDocument("latestMilestone",
                        new BsonDocument("$arrayElemAt", new BsonArray {
                            new BsonDocument("$sortArray", new BsonDocument {
                                { "input", "$Shipment.MilestoneCollection" },
                                { "sortBy", new BsonDocument {
                                    { "ActualDate", -1 },
                                    { "EstimatedDate", -1 },
                                    { "Sequence", 1 }
                                }}
                            }),
                            0
                        }))
                    ),
                    new BsonDocument("$group",
                    new BsonDocument
                        {
                            { "_id", "$latestMilestone.EventCode" },
                            { "Count",
                    new BsonDocument("$sum", 1) }
                        }),
                    new BsonDocument("$sort",
                    new BsonDocument("Count", -1))
                });

                if (pipeline != null)
                {
                    var test = pipeline.ToJson();
                    var result = _universalShipmentCollection.Aggregate<BsonDocument>(pipeline).ToList();

                    statusCounts = result.ToDictionary(
                        doc => doc["_id"].IsBsonNull ? "undefined" : doc["_id"].AsString, // Others
                        doc => doc.Contains("Count")
                            ? (doc["Count"].BsonType == BsonType.Int32 ? doc["Count"].AsInt32
                                : doc["Count"].BsonType == BsonType.Int64 ? (int)doc["Count"].AsInt64
                                : doc["Count"].BsonType == BsonType.Double ? (int)doc["Count"].AsDouble
                                : 0)
                            : 0
                    );
                }
                return statusCounts;
            }
            catch(Exception ex)
            {
                throw new InvalidOperationException();
            }
            
        }

        public async Task<object> GetBookingMilestoneStatusCounts(
         FilterDefinition<CargowiseBookingShipment> filterDefinition,
         IMongoCollection<CargowiseBookingShipment> _universalShipmentCollection,
         DashboardFilterDto dashboardFilter
        )
        {
            int dayInMonth = DateTime.DaysInMonth(DateTime.Parse(dashboardFilter.EndMonth).Year,
                                                DateTime.Parse(dashboardFilter.EndMonth).Month);

            var startDate = new DateTime(DateTime.Parse(dashboardFilter.StartMonth).Year,
                                         DateTime.Parse(dashboardFilter.StartMonth).Month,
                                         1);

            var endDate = new DateTime(DateTime.Parse(dashboardFilter.EndMonth).Year,
                                        DateTime.Parse(dashboardFilter.EndMonth).Month,
                                        dayInMonth
                                        );

            string startDateStr = startDate.ToString("yyyy-MM-ddTHH:mm:ss");
            string endDateStr = endDate.ToString("yyyy-MM-ddTHH:mm:ss");

            string transportModeCode = string.IsNullOrEmpty(dashboardFilter.TransportModeCode) ? "SEA" : dashboardFilter.TransportModeCode;

            int dateType = 0;
            if (!string.IsNullOrEmpty(dashboardFilter.ShipmentDateBy))
            {
                if (dashboardFilter.ShipmentDateBy.ToLower().Equals("eta"))
                    dateType = (int)DateType.Arrival;

                if (dashboardFilter.ShipmentDateBy.ToLower().Equals("etd"))
                    dateType = (int)DateType.Departure;
            }
            BsonDocument[] pipeline;
            //object statusCounts = new object();
            var statusCounts = new Dictionary<string, int>();
            try
            {
                pipeline = new BsonDocument[]
                            {

                                new BsonDocument("$match",
                                        new BsonDocument("UniversalShipmentData.Shipment.DateCollection",
                                        new BsonDocument("$elemMatch",
                                        new BsonDocument
                                                    {
                                            { "IsEstimate", true },
                                                        { "Type", dateType },
                                                        { "Value",
                                        new BsonDocument
                                                        {
                                                            { "$gte", startDateStr },
                                                            { "$lte", endDateStr }
                                                        } }
                                            }))),


                                new BsonDocument("$match",
                                        new BsonDocument
                                    {
                                        { "UniversalShipmentData.Shipment.MilestoneCollection",
                                new BsonDocument("$ne", BsonNull.Value) },
                                        { "UniversalShipmentData.Shipment.TransportMode.Code", transportModeCode }
                                    }),

                                new BsonDocument("$project",
                                new BsonDocument
                                    {
                                        { "Milestones",
                                new BsonDocument("$filter",
                                new BsonDocument
                                            {
                                                { "input", "$UniversalShipmentData.Shipment.MilestoneCollection" },
                                                { "as", "milestone" },
                                                { "cond",
                                new BsonDocument("$and",
                                new BsonArray
                                                    {
                                                        new BsonDocument("$ne",
                                                        new BsonArray
                                                            {
                                                                "$$milestone.ActualDate",
                                                                ""
                                                            }),
                                                        new BsonDocument("$ne",
                                                        new BsonArray
                                                            {
                                                                "$$milestone.ActualDate",
                                                                BsonNull.Value
                                                            })
                                                    }) }
                                            }) },
                                        { "_id", 1 }
                                    }),

                                new BsonDocument("$unwind", "$Milestones"),

                                new BsonDocument("$sort",
                                        new BsonDocument("Milestones.ActualDate", -1)),

                                new BsonDocument("$group",
                                        new BsonDocument
                                            {
                                                { "_id", "$_id" },
                                                { "LatestMilestone",
                                        new BsonDocument("$first", "$Milestones") }
                                            }),

                                new BsonDocument("$group",
                                        new BsonDocument
                                            {
                                                { "_id", "$LatestMilestone.Description" },
                                                { "count",
                                        new BsonDocument("$sum", 1) }
                                            }),

                                new BsonDocument("$project",
                                        new BsonDocument
                                            {
                                                { "_id", 0 },
                                                { "status", "$_id" },
                                                { "count", 1 }
                                            }),

                                new BsonDocument("$sort",
                                        new BsonDocument("Count", -1)),

                                new BsonDocument("$limit", 4)
                            };

                var result = _universalShipmentCollection.Aggregate<BsonDocument>(pipeline).ToList();

                foreach (var doc in result)
                {
                    statusCounts[doc["status"].AsString] = doc["count"].AsInt32;
                }

            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("An error occurred while counting milestone status counts.", ex);
            }
            return statusCounts; ;
        }

        public async Task<object> GetTotalShipmentsbyInvoicePaid(
            FilterDefinition<CargowiseUniversalShipment> filterDefinition,
            IMongoCollection<CargowiseUniversalShipment> _universalShipmentCollection,
            DashboardFilterDto dashboardFilter,
            BsonDocument[] dashboardCondition ,
            string currencyCode,
            string orgName
        )
        {
            object invoice = new
            {
                Header = new
                {
                    TotalInvoicePaid = 0m,
                    TotalPaidAmount = 0m,
                    Average = 0m
                },
                PerMonth = Enumerable.Empty<object>()
            };

            BsonDocument[] pipeline;
            try
            {
                DateTime startDate = DateTime.Parse(dashboardFilter.StartMonth).Date; 
                DateTime endDate = DateTime.Parse(dashboardFilter.EndMonth).Date.AddDays(1).AddTicks(-1);

                var dateType = DateType.Arrival;
                if (dashboardFilter.ShipmentDateBy?.ToLower() == "etd") dateType = DateType.Departure;

                var serializer = BsonSerializer.SerializerRegistry.GetSerializer<CargowiseUniversalShipment>();
                var matchStage = filterDefinition.Render(serializer, BsonSerializer.SerializerRegistry);
                var subShipmentCondition = _globalFilter.SubShipmentCondition(orgName);
                subShipmentCondition = subShipmentCondition.Concat(dashboardCondition).ToArray();
                
                var matchShipmentFilters = new BsonDocument(
                    "$match",
                    new BsonDocument
                    {
                        { "Date.Value", new BsonDocument { { "$gte", startDate }, { "$lte", endDate } } },
                        { "Shipment.JobCosting.ChargeLineCollection", new BsonDocument("$ne", BsonNull.Value) },
                    }
                );

                if (!String.IsNullOrEmpty(currencyCode))
                {
                    matchShipmentFilters["$match"].AsBsonDocument.Add(
                        "Shipment.JobCosting.Currency.Code", currencyCode.ToUpper()
                    );
                }

                if (!String.IsNullOrEmpty(dashboardFilter.TransportModeCode))
                {
                    matchShipmentFilters["$match"].AsBsonDocument.Add(
                        "Shipment.TransportMode.Code", dashboardFilter.TransportModeCode.ToUpper()
                    );
                }

                pipeline = new BsonDocument[]
                {
                    new BsonDocument(
                        "$addFields",
                        new BsonDocument(
                            "Date",
                            new BsonDocument(
                                "$let",
                                new BsonDocument
                                {
                                    {
                                        "vars",
                                        new BsonDocument(
                                            "filteredDates",
                                            new BsonDocument(
                                                "$filter",
                                                new BsonDocument
                                                {
                                                    { "input", "$Shipment.DateCollection" },
                                                    { "as", "date" },
                                                    { "cond", new BsonDocument("$and", new BsonArray { new BsonDocument("$eq", new BsonArray { "$$date.Type", dateType }), new BsonDocument("$ne", new BsonArray { "$$date.Value", "" }) }) },
                                                }
                                            )
                                        )
                                    },
                                    { "in", new BsonDocument("Value", new BsonDocument("$dateFromString", new BsonDocument("dateString", new BsonDocument("$arrayElemAt", new BsonArray { "$$filteredDates.Value", 0 })))) },
                                }
                            )
                        )
                    ),
                    matchShipmentFilters,
                    new BsonDocument(
                        "$project",
                        new BsonDocument
                        {
                            {
                                "Revenue",
                                new BsonDocument(
                                    "$ifNull",
                                    new BsonArray
                                    {
                                        new BsonDocument(
                                            "$convert",
                                            new BsonDocument
                                            {
                                                { "input", "$Shipment.JobCosting.TotalRevenue" },
                                                { "to", "decimal" },
                                                { "onError", 0.0 },
                                                { "onNull", 0.0 },
                                            }
                                        ),
                                        0.0,
                                    }
                                )
                            },
                            { "Currency", "$Shipment.JobCosting.Currency" },
                            { "Charges", "$Shipment.JobCosting.ChargeLineCollection" },
                        }
                    ),
                    new BsonDocument("$unwind", new BsonDocument("path", "$Charges")),
                    new BsonDocument("$match", new BsonDocument { { "Charges.SellIsPosted", true }, { "Charges.SellPostedTransaction.FullyPaidDate", new BsonDocument("$nin", new BsonArray { "", BsonNull.Value }) } }),
                    new BsonDocument(
                        "$addFields",
                        new BsonDocument
                        {
                            {
                                "Year",
                                new BsonDocument(
                                    "$let",
                                    new BsonDocument
                                    {
                                        { "vars", new BsonDocument("dateValue", new BsonDocument("$ifNull", new BsonArray { "$Charges.SellPostedTransaction.FullyPaidDate", "" })) },
                                        {
                                            "in",
                                            new BsonDocument(
                                                "$cond",
                                                new BsonDocument
                                                {
                                                    { "if", new BsonDocument("$or", new BsonArray { new BsonDocument("$eq", new BsonArray { "$$dateValue", "" }), new BsonDocument("$eq", new BsonArray { "$$dateValue", BsonNull.Value }) }) },
                                                    { "then", BsonNull.Value },
                                                    { "else", new BsonDocument("$year", new BsonDocument("$toDate", "$$dateValue")) },
                                                }
                                            )
                                        },
                                    }
                                )
                            },
                            {
                                "Month",
                                new BsonDocument(
                                    "$let",
                                    new BsonDocument
                                    {
                                        { "vars", new BsonDocument("dateValue", new BsonDocument("$ifNull", new BsonArray { "$Charges.SellPostedTransaction.FullyPaidDate", "" })) },
                                        {
                                            "in",
                                            new BsonDocument(
                                                "$cond",
                                                new BsonDocument
                                                {
                                                    { "if", new BsonDocument("$or", new BsonArray { new BsonDocument("$eq", new BsonArray { "$$dateValue", "" }), new BsonDocument("$eq", new BsonArray { "$$dateValue", BsonNull.Value }) }) },
                                                    { "then", BsonNull.Value },
                                                    { "else", new BsonDocument("$month", new BsonDocument("$toDate", "$$dateValue")) },
                                                }
                                            )
                                        },
                                    }
                                )
                            },
                        }
                    ),
                    new BsonDocument(
                        "$group",
                        new BsonDocument
                        {
                            {
                                "_id",
                                new BsonDocument
                                {
                                    { "TransactionNumber", "$Charges.SellPostedTransactionNumber" },
                                    { "Year", "$Year" },
                                    { "Month", "$Month" },
                                    { "Currency", "$Currency.Code" },
                                }
                            },
                            { "TotalPaidAmount", new BsonDocument("$first", "$Revenue") },
                        }
                    ),
                    new BsonDocument(
                        "$group",
                        new BsonDocument
                        {
                            {
                                "_id",
                                new BsonDocument { { "Year", "$_id.Year" }, { "Month", "$_id.Month" } }
                            },
                            { "TotalInvoiceCount", new BsonDocument("$count", new BsonDocument()) },
                            { "TotalPaidAmount", new BsonDocument("$sum", new BsonDocument("$toDecimal", "$TotalPaidAmount")) },
                        }
                    ),
                    new BsonDocument(
                        "$group",
                        new BsonDocument
                        {
                            { "_id", BsonNull.Value },
                            { "TotalInvoicePaid", new BsonDocument("$sum", "$TotalInvoiceCount") },
                            { "TotalPaidAmount", new BsonDocument("$sum", "$TotalPaidAmount") },
                            {
                                "PerMonth",
                                new BsonDocument(
                                    "$push",
                                    new BsonDocument
                                    {
                                        { "year", "$_id.Year" },
                                        { "month", "$_id.Month" },
                                        { "invoice", "$TotalPaidAmount" },
                                    }
                                )
                            },
                        }
                    ),
                    new BsonDocument(
                        "$project",
                        new BsonDocument
                        {
                            {
                                "Headers",
                                new BsonDocument { { "TotalInvoicePaid", "$TotalInvoicePaid" }, { "TotalPaidAmount", "$TotalPaidAmount" } }
                            },
                            { "PerMonth", 1 },
                        }
                    ),
                };

                pipeline = subShipmentCondition.Concat(pipeline).ToArray();
                if (pipeline != null && pipeline.Length > 0)
                {
                    var result = await _universalShipmentCollection.AggregateAsync<BsonDocument>(pipeline);

                    await result.ForEachAsync(doc =>
                    {
                        var header = doc.GetValue("Headers", new BsonDocument()).AsBsonDocument;
                        var perMonth = doc.GetValue("PerMonth", new BsonArray()).AsBsonArray;

                        var perMonthList = perMonth.Select(invoice => new
                        {
                            Year = invoice["year"].AsInt32,
                            Month = invoice["month"].AsInt32,
                            Invoice = invoice["invoice"].IsBsonNull ? 0m : Math.Round(invoice["invoice"].AsDecimal, 2),
                        });

                        var PerMonth = GetRangeOfMonth(perMonthList,dashboardFilter.StartMonth,dashboardFilter.EndMonth);

                        var Header = new
                        {
                            TotalInvoicePaid = Math.Round((header.GetValue("TotalInvoicePaid")?.ToDecimal() ?? 0), 2),
                            TotalPaidAmount = Math.Round((header.GetValue("TotalPaidAmount")?.ToDecimal() ?? 0), 2),
                            Average = Math.Round((header.GetValue("TotalPaidAmount")?.ToDecimal() ?? 0) / (PerMonth.Count > 0 ? PerMonth.Count : 1), 2)
                        };

                        invoice = new
                        {
                            Header,
                            PerMonth
                        };
                    });
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("An error occurred while counting Shipment Invoice.", ex);
            }
            return invoice;
        }

        public async Task<object> GetMilestoneConcat(
            IMongoCollection<CargowiseUniversalShipment> _universalShipmentCollection,
            BsonDocument[] subShipmentCondition,
            string shipmentId,
            string companyCode
        )
        {
            List<object> shipmentMilestoneCollcetion = new List<object>();
            List<object> consolMilestoneCollcetion = new List<object>();
            List<object> containerMilestoneCollcetion = new List<object>();
            object milestones = new object();
            string shipmentNo = null;
            string consolNo = null;

            BsonDocument[] pipeline;
            BsonDocument[] matchShipments = new BsonDocument[]
            {
                new BsonDocument("$match",
                new BsonDocument
                    {
                        { "UniversalShipmentData.Shipment.DataContext.DataSourceCollection.Key", shipmentId },
                        { "UniversalShipmentData.Shipment.DataContext.Company.Code", companyCode }
                    })
            };

            pipeline = new BsonDocument[]
            {
                new BsonDocument("$addFields",
                new BsonDocument
                    {
                        { "MilestoneShipment", "$Shipment.MilestoneCollection" },
                        { "MilestoneSubShipment", "$Shipment.SubShipmentCollection.MilestoneCollection" }
                    }),
                new BsonDocument("$lookup",
                new BsonDocument
                    {
                        { "from", "ContainerCollection" },
                        { "let",
                new BsonDocument("shipmentKeys", "$UniversalShipmentData.Shipment.DataContext.DataSourceCollection") },
                        { "pipeline",
                new BsonArray
                        {
                            new BsonDocument("$match",
                            new BsonDocument("$expr",
                            new BsonDocument("$gt",
                            new BsonArray
                                        {
                                            new BsonDocument("$size",
                                            new BsonDocument("$filter",
                                            new BsonDocument
                                                    {
                                                        { "input", "$UniversalShipmentData.Shipment.DataContext.DataSourceCollection" },
                                                        { "as", "ds" },
                                                        { "cond",
                                            new BsonDocument("$and",
                                            new BsonArray
                                                            {
                                                                new BsonDocument("$eq",
                                                                new BsonArray
                                                                    {
                                                                        "$$ds.Type",
                                                                        "ForwardingConsol"
                                                                    }),
                                                                new BsonDocument("$in",
                                                                new BsonArray
                                                                    {
                                                                        "$$ds.Key",
                                                                        new BsonDocument("$map",
                                                                        new BsonDocument
                                                                            {
                                                                                { "input",
                                                                        new BsonDocument("$filter",
                                                                        new BsonDocument
                                                                                    {
                                                                                        { "input", "$$shipmentKeys" },
                                                                                        { "as", "sk" },
                                                                                        { "cond",
                                                                        new BsonDocument("$eq",
                                                                        new BsonArray
                                                                                            {
                                                                                                "$$sk.Type",
                                                                                                "ForwardingConsol"
                                                                                            }) }
                                                                                    }) },
                                                                                { "as", "k" },
                                                                                { "in", "$$k.Key" }
                                                                            })
                                                                    })
                                                            }) }
                                                    })),
                                            0
                                        })))
                        } },
                        { "as", "Consol" }
                    }),
                new BsonDocument("$addFields",
                new BsonDocument
                    {
                        { "MilestoneConsol",
                new BsonDocument("$arrayElemAt",
                new BsonArray
                            {
                                "$Consol.UniversalShipmentData.Shipment.MilestoneCollection",
                                0
                            }) },
                        { "MilestoneSubShipmentConsol",
                new BsonDocument("$let",
                new BsonDocument
                            {
                                { "vars",
                new BsonDocument("firstConsol",
                new BsonDocument("$arrayElemAt",
                new BsonArray
                                        {
                                            "$Consol",
                                            0
                                        })) },
                                { "in",
                new BsonDocument("$let",
                new BsonDocument
                                    {
                                        { "vars",
                new BsonDocument("firstSubShipment",
                new BsonDocument("$arrayElemAt",
                new BsonArray
                                                {
                                                    "$$firstConsol.UniversalShipmentData.Shipment.SubShipmentCollection",
                                                    0
                                                })) },
                                        { "in", "$$firstSubShipment.MilestoneCollection" }
                                    }) }
                            }) },
                        { "MilestoneContainer",
                new BsonDocument("$let",
                new BsonDocument
                            {
                                { "vars",
                new BsonDocument("firstConsol",
                new BsonDocument("$cond",
                new BsonArray
                                        {
                                            new BsonDocument("$isArray", "$Consol"),
                                            new BsonDocument("$arrayElemAt",
                                            new BsonArray
                                                {
                                                    "$Consol",
                                                    0
                                                }),
                                            "$Consol"
                                        })) },
                                { "in",
                new BsonDocument("$map",
                new BsonDocument
                                    {
                                        { "input", "$$firstConsol.UniversalShipmentData.Shipment.ContainerCollection.Container" },
                                        { "as", "containerItem" },
                                        { "in",
                new BsonDocument
                                        {
                                            { "ContainerNumber",
                new BsonDocument("$cond",
                new BsonArray
                                                {
                                                    new BsonDocument("$isArray", "$$containerItem.ContainerNumber"),
                                                    new BsonDocument("$arrayElemAt",
                                                    new BsonArray
                                                        {
                                                            "$$containerItem.ContainerNumber",
                                                            0
                                                        }),
                                                    "$$containerItem.ContainerNumber"
                                                }) },
                                            { "Milestones",
                new BsonDocument("$cond",
                new BsonArray
                                                {
                                                    new BsonDocument("$isArray",
                                                    new BsonDocument("$arrayElemAt",
                                                    new BsonArray
                                                            {
                                                                "$$containerItem.MilestoneCollection",
                                                                0
                                                            })),
                                                    new BsonDocument("$reduce",
                                                    new BsonDocument
                                                        {
                                                            { "input", "$$containerItem.MilestoneCollection" },
                                                            { "initialValue",
                                                    new BsonArray() },
                                                            { "in",
                                                    new BsonDocument("$concatArrays",
                                                    new BsonArray
                                                                {
                                                                    "$$value",
                                                                    "$$this"
                                                                }) }
                                                        }),
                                                    "$$containerItem.MilestoneCollection"
                                                }) }
                                        } }
                                    }) }
                            }) }
                    }),
                new BsonDocument("$project",
                new BsonDocument
                    {
                        { "ShipmentNumber", "$DataSourceShipmentKey" },
                        { "ConsolNumber",
                new BsonDocument("$arrayElemAt",
                new BsonArray
                            {
                                "$Consol.DataSourceConsolKey",
                                0
                            }) },
                        { "ShipmentMilestoneCollection",
                new BsonDocument("$sortArray",
                new BsonDocument
                            {
                                { "input",
                new BsonDocument("$setUnion",
                new BsonArray
                                    {
                                        new BsonDocument("$ifNull",
                                        new BsonArray
                                            {
                                                "$MilestoneShipment",
                                                new BsonArray()
                                            }),
                                        new BsonDocument("$ifNull",
                                        new BsonArray
                                            {
                                                new BsonDocument("$reduce",
                                                new BsonDocument
                                                    {
                                                        { "input", "$MilestoneSubShipment" },
                                                        { "initialValue",
                                                new BsonArray() },
                                                        { "in",
                                                new BsonDocument("$concatArrays",
                                                new BsonArray
                                                            {
                                                                "$$value",
                                                                new BsonDocument("$cond",
                                                                new BsonDocument
                                                                    {
                                                                        { "if",
                                                                new BsonDocument("$isArray", "$$this") },
                                                                        { "then", "$$this" },
                                                                        { "else",
                                                                new BsonArray
                                                                        {
                                                                            "$$this"
                                                                        } }
                                                                    })
                                                            }) }
                                                    }),
                                                new BsonArray()
                                            })
                                    }) },
                                { "sortBy",
                new BsonDocument("Sequence", 1) }
                            }) },
                        { "ConsolMilestoneCollection",
                new BsonDocument("$sortArray",
                new BsonDocument
                            {
                                { "input",
                new BsonDocument("$setUnion",
                new BsonArray
                                    {
                                        new BsonDocument("$ifNull",
                                        new BsonArray
                                            {
                                                "$MilestoneConsol",
                                                new BsonArray()
                                            }),
                                        new BsonDocument("$ifNull",
                                        new BsonArray
                                            {
                                                new BsonDocument("$reduce",
                                                new BsonDocument
                                                    {
                                                        { "input", "$MilestoneSubShipmentConsol" },
                                                        { "initialValue",
                                                new BsonArray() },
                                                        { "in",
                                                new BsonDocument("$concatArrays",
                                                new BsonArray
                                                            {
                                                                "$$value",
                                                                new BsonDocument("$cond",
                                                                new BsonDocument
                                                                    {
                                                                        { "if",
                                                                new BsonDocument("$isArray", "$$this") },
                                                                        { "then", "$$this" },
                                                                        { "else",
                                                                new BsonArray
                                                                        {
                                                                            "$$this"
                                                                        } }
                                                                    })
                                                            }) }
                                                    }),
                                                new BsonArray()
                                            })
                                    }) },
                                { "sortBy",
                new BsonDocument("Sequence", 1) }
                            }) },
                        { "ContainerMilestone", "$MilestoneContainer" }
                    }),
                SetMilestoneStatus("ShipmentMilestoneCollection"),
                SetMilestoneStatus("ConsolMilestoneCollection"),
                SetMilestoneStatus("ContainerMilestone")
            };

            var pipelineUnion = matchShipments;
            pipelineUnion = pipelineUnion.Concat(subShipmentCondition).ToArray();
            pipelineUnion = pipelineUnion.Concat(pipeline).ToArray();
            var test = pipeline.ToJson();
            if (pipelineUnion != null && pipelineUnion.Length > 0)
            {
                var result = await _universalShipmentCollection.AggregateAsync<BsonDocument>(pipelineUnion);

                await result.ForEachAsync(doc =>
                {
                    var shipmentMilestoneArray = doc.Contains("ShipmentMilestoneCollection") && doc["ShipmentMilestoneCollection"].IsBsonArray
                        ? doc["ShipmentMilestoneCollection"].AsBsonArray
                        : new BsonArray();

                    var consolMilestoneArray = doc.Contains("ConsolMilestoneCollection") && doc["ConsolMilestoneCollection"].IsBsonArray
                        ? doc["ConsolMilestoneCollection"].AsBsonArray
                        : new BsonArray();

                    var containerMilestoneArray = doc.Contains("ContainerMilestone") && doc["ContainerMilestone"].IsBsonArray
                        ? doc["ContainerMilestone"].AsBsonArray
                        : new BsonArray();

                    shipmentNo = doc.Contains("ShipmentNumber") && !doc["ShipmentNumber"].IsBsonNull ? doc["ShipmentNumber"].ToString() : string.Empty;
                    consolNo = doc.Contains("ConsolNumber") && !doc["ConsolNumber"].IsBsonNull ? doc["ConsolNumber"].ToString() : string.Empty;

                    foreach (var item in shipmentMilestoneArray)
                    {
                        var docItem = item.AsBsonDocument;
                        shipmentMilestoneCollcetion.Add(new
                        {
                            Description = docItem.Contains("Description") ? docItem["Description"].ToString() : null,
                            EventCode = docItem.Contains("EventCode") ? docItem["EventCode"].ToString() : null,
                            Sequence = docItem.Contains("Sequence") && docItem["Sequence"].IsInt32 ? docItem["Sequence"].AsInt32 : 0,
                            ActualDate = docItem.Contains("ActualDate") && !docItem["ActualDate"].IsBsonNull ? docItem["ActualDate"].ToString() : null,
                            EstimatedDate = docItem.Contains("EstimatedDate") && !docItem["EstimatedDate"].IsBsonNull ? docItem["EstimatedDate"].ToString() : null,
                            Status = docItem.Contains("Status") && !item["Status"].IsBsonNull ? item["Status"].ToString() : null
                        });
                    }

                    foreach (var item in consolMilestoneArray)
                    {
                        var docItem = item.AsBsonDocument;
                        consolMilestoneCollcetion.Add(new
                        {
                            Description = docItem.Contains("Description") ? docItem["Description"].ToString() : null,
                            EventCode = docItem.Contains("EventCode") ? docItem["EventCode"].ToString() : null,
                            Sequence = docItem.Contains("Sequence") && docItem["Sequence"].IsInt32 ? docItem["Sequence"].AsInt32 : 0,
                            ActualDate = docItem.Contains("ActualDate") && !docItem["ActualDate"].IsBsonNull ? docItem["ActualDate"].ToString() : null,
                            EstimatedDate = docItem.Contains("EstimatedDate") && !docItem["EstimatedDate"].IsBsonNull ? docItem["EstimatedDate"].ToString() : null,
                            Status = docItem.Contains("Status") && !docItem["Status"].IsBsonNull ? docItem["Status"].ToString() : null
                        });
                    }

                    foreach (var item in containerMilestoneArray)
                    {
                        var docItem = item.AsBsonDocument;
                        var containerNo = docItem.Contains("ContainerNumber") ? docItem["ContainerNumber"].ToString() : null;
                        var containerMilestones = docItem.Contains("Milestones") && docItem["Milestones"].IsBsonArray
                            ? item["Milestones"].AsBsonArray
                            : new BsonArray();

                        List<object> arrayMilestone = new List<object>();

                        foreach (var item2 in containerMilestones)
                        {
                            docItem = item2.AsBsonDocument;
                            arrayMilestone.Add(new
                            {
                                Description = docItem.Contains("Description") ? docItem["Description"].ToString() : null,
                                EventCode = docItem.Contains("EventCode") ? docItem["EventCode"].ToString() : null,
                                Sequence = docItem.Contains("Sequence") && docItem["Sequence"].IsInt32 ? docItem["Sequence"].AsInt32 : 0,
                                ActualDate = docItem.Contains("ActualDate") && !docItem["ActualDate"].IsBsonNull ? docItem["ActualDate"].ToString() : null,
                                EstimatedDate = docItem.Contains("EstimatedDate") && !docItem["EstimatedDate"].IsBsonNull ? docItem["EstimatedDate"].ToString() : null,
                                Status = docItem.Contains("Status") && !docItem["Status"].IsBsonNull ? docItem["Status"].ToString() : null
                            });
                        }

                        containerMilestoneCollcetion.Add(new
                        {
                            ContainerNumber = containerNo,
                            Milestones = arrayMilestone,
                        });
                    }
                    var shipmentMilestone = new
                    {
                        ShipmentNumber = shipmentNo,
                        ShipmentMilestone = shipmentMilestoneCollcetion
                    };
                    var consolMilestone = new
                    {
                        ConsolNumber = consolNo,
                        ConsolMilestone = consolMilestoneCollcetion
                    };
                    milestones = new
                    {
                        Shipment = shipmentMilestone,
                        Consol = consolMilestone,
                        ContainerMilestone = containerMilestoneCollcetion
                    };
                });


            }
            return milestones;
        }

            public async Task<object> GetInvoicePaid(
            FilterDefinition<CargowiseUniversalShipment> filterDefinition,
            IMongoCollection<CargowiseUniversalShipment> _universalShipmentCollection,
            DashboardFilterDto dashboardFilter,
            BsonDocument[] dasboardCondition,
            DateTime? overrideRefDate,
            string orgName
        )
        {
            InvoicePaid invoice = new InvoicePaid();
            var today = overrideRefDate ?? DateTime.UtcNow;

            BsonDocument[] pipeline;
            try
            {
                var subShipmentCondition = _globalFilter.SubShipmentCondition(orgName);
                pipeline = new BsonDocument[]
                {
                new BsonDocument("$addFields",
                new BsonDocument("Date",
                new BsonDocument("$filter",
                new BsonDocument
                            {
                                { "input", "$Shipment.DateCollection" },
                                { "as", "date" },
                                { "cond",
                new BsonDocument("$and",
                new BsonArray
                                    {
                                        new BsonDocument("$eq",
                                        new BsonArray
                                            {
                                                "$$date.Type",
                                                3
                                            }),
                                        new BsonDocument("$ne",
                                        new BsonArray
                                            {
                                                "$$date.Value",
                                                ""
                                            })
                                    }) }
                            }))),
                new BsonDocument("$project",
                new BsonDocument
                    {
                        { "Date", 1 },
                        { "Invoice", "$Shipment.JobCosting.ChargeLineCollection.SellPostedTransaction" }
                    }),
                new BsonDocument("$unwind", "$Invoice"),
                new BsonDocument("$match",
                new BsonDocument("Invoice.TransactionDate",
                new BsonDocument("$nin",
                new BsonArray
                            {
                                "",
                                BsonNull.Value
                            }))),
                new BsonDocument("$match",
                new BsonDocument("Invoice.OutstandingAmount",
                new BsonDocument("$exists", true))),
                new BsonDocument("$addFields",
                new BsonDocument
                    {
                        { "TransactionDate",
                new BsonDocument("$cond",
                new BsonDocument
                            {
                                { "if",
                new BsonDocument("$and",
                new BsonArray
                                    {
                                        new BsonDocument("$ne",
                                        new BsonArray
                                            {
                                                "$Invoice.TransactionDate",
                                                ""
                                            }),
                                        new BsonDocument("$ne",
                                        new BsonArray
                                            {
                                                "$Invoice.TransactionDate",
                                                BsonNull.Value
                                            })
                                    }) },
                                { "then",
                new BsonDocument("$dateFromString",
                new BsonDocument("dateString", "$Invoice.TransactionDate")) },
                                { "else", BsonNull.Value }
                            }) },
                        { "DueDate",
                new BsonDocument("$cond",
                new BsonDocument
                            {
                                { "if",
                new BsonDocument("$and",
                new BsonArray
                                    {
                                        new BsonDocument("$ne",
                                        new BsonArray
                                            {
                                                "$Invoice.DueDate",
                                                ""
                                            }),
                                        new BsonDocument("$ne",
                                        new BsonArray
                                            {
                                                "$Invoice.DueDate",
                                                BsonNull.Value
                                            })
                                    }) },
                                { "then",
                new BsonDocument("$dateFromString",
                new BsonDocument("dateString", "$Invoice.DueDate")) },
                                { "else", BsonNull.Value }
                            }) }
                    }),
                new BsonDocument("$match",
                new BsonDocument
                    {
                        { "DueDate",
                new BsonDocument("$nin",
                new BsonArray
                            {
                                BsonNull.Value,
                                "",
                                new BsonArray()
                            }) },
                        { "TransactionDate",
                new BsonDocument("$nin",
                new BsonArray
                            {
                                BsonNull.Value,
                                "",
                                new BsonArray()
                            }) }
                    }),
                new BsonDocument("$addFields",
                new BsonDocument("DayDiff",
                new BsonDocument("$dateDiff",
                new BsonDocument
                            {
                                { "startDate", "$DueDate" },
                                { "endDate",
                new BsonDocument("$toDate", today) },
                                { "unit", "day" }
                            }))),
                new BsonDocument("$addFields",
                new BsonDocument("PaymentStatus",
                new BsonDocument("$switch",
                new BsonDocument
                            {
                                { "branches",
                new BsonArray
                                {
                                    new BsonDocument
                                    {
                                        { "case",
                                    new BsonDocument("$lt",
                                    new BsonArray
                                            {
                                                "$DayDiff",
                                                0
                                            }) },
                                        { "then", "WITHIN" }
                                    },
                                    new BsonDocument
                                    {
                                        { "case",
                                    new BsonDocument("$lt",
                                    new BsonArray
                                            {
                                                "$DayDiff",
                                                7
                                            }) },
                                        { "then", "ONEWEEK" }
                                    },
                                    new BsonDocument
                                    {
                                        { "case",
                                    new BsonDocument("$lt",
                                    new BsonArray
                                            {
                                                "$DayDiff",
                                                14
                                            }) },
                                        { "then", "TWOWEEK" }
                                    },
                                    new BsonDocument
                                    {
                                        { "case",
                                    new BsonDocument("$lt",
                                    new BsonArray
                                            {
                                                "$DayDiff",
                                                30
                                            }) },
                                        { "then", "ONEMONTH" }
                                    },
                                    new BsonDocument
                                    {
                                        { "case",
                                    new BsonDocument("$lt",
                                    new BsonArray
                                            {
                                                "$DayDiff",
                                                60
                                            }) },
                                        { "then", "TWOMONTH" }
                                    }
                                } },
                                { "default", "UNKNOWN" }
                            }))),
                new BsonDocument("$group",
                new BsonDocument
                    {
                        { "_id", "$PaymentStatus" },
                        { "TotalOpenInvoice",
                new BsonDocument("$sum", 1) },
                        { "TotalOpenInvoiceAmount",
                new BsonDocument("$sum",
                new BsonDocument("$toDecimal", "$Invoice.OutstandingAmount")) }
                    }),
                new BsonDocument("$match",
                new BsonDocument("_id",
                new BsonDocument("$ne", "UNKNOWN"))),
                new BsonDocument("$group",
                new BsonDocument
                    {
                        { "_id", BsonNull.Value },
                        { "TotalOpenInvoice",
                new BsonDocument("$sum", "$TotalOpenInvoice") },
                        { "TotalOpenInvoiceAmount",
                new BsonDocument("$sum", "$TotalOpenInvoiceAmount") },
                        { "Within",
                new BsonDocument("$sum",
                new BsonDocument("$cond",
                new BsonArray
                                {
                                    new BsonDocument("$eq",
                                    new BsonArray
                                        {
                                            "$_id",
                                            "WITHIN"
                                        }),
                                    "$TotalOpenInvoiceAmount",
                                    0
                                })) },
                        { "OneWeek",
                new BsonDocument("$sum",
                new BsonDocument("$cond",
                new BsonArray
                                {
                                    new BsonDocument("$eq",
                                    new BsonArray
                                        {
                                            "$_id",
                                            "ONEWEEK"
                                        }),
                                    "$TotalOpenInvoiceAmount",
                                    0
                                })) },
                        { "TwoWeek",
                new BsonDocument("$sum",
                new BsonDocument("$cond",
                new BsonArray
                                {
                                    new BsonDocument("$eq",
                                    new BsonArray
                                        {
                                            "$_id",
                                            "TWOWEEK"
                                        }),
                                    "$TotalOpenInvoiceAmount",
                                    0
                                })) },
                        { "OneMonth",
                new BsonDocument("$sum",
                new BsonDocument("$cond",
                new BsonArray
                                {
                                    new BsonDocument("$eq",
                                    new BsonArray
                                        {
                                            "$_id",
                                            "ONEMONTH"
                                        }),
                                    "$TotalOpenInvoiceAmount",
                                    0
                                })) },
                        { "TwoMonth",
                new BsonDocument("$sum",
                new BsonDocument("$cond",
                new BsonArray
                                {
                                    new BsonDocument("$eq",
                                    new BsonArray
                                        {
                                            "$_id",
                                            "TWOMONTH"
                                        }),
                                    "$TotalOpenInvoiceAmount",
                                    0
                                })) }
                    })
                };
                subShipmentCondition = subShipmentCondition.Concat(dasboardCondition).ToArray();
                pipeline = subShipmentCondition.Concat(pipeline).ToArray();
                if (pipeline != null && pipeline.Length > 0)
                {
                    var result = await _universalShipmentCollection.AggregateAsync<BsonDocument>(pipeline);

                    await result.ForEachAsync(doc =>
                    {
                        // Summary
                        var totalOpenInvoice = doc.GetValue("TotalOpenInvoice", 0).AsInt32;
                        var totalOpenInvoiceAmount = doc.GetValue("TotalOpenInvoiceAmount", new BsonDecimal128(0)).ToDecimal();
                        var withinInvoice = doc.GetValue("Within", new BsonDecimal128(0)).ToDecimal();
                        var oneWeekInvoice = doc.GetValue("OneWeek", new BsonDecimal128(0)).ToDecimal();
                        var twoWeekInvoice = doc.GetValue("TwoWeek", new BsonDecimal128(0)).ToDecimal();
                        var oneMonthInvoice = doc.GetValue("OneMonth", new BsonDecimal128(0)).ToDecimal();

                        var twoMonthInvoice = doc.GetValue("TwoMonth", new BsonDecimal128(0)).ToDecimal();
                        var threeMonthInvoice = doc.GetValue("ThreeMonth", new BsonDecimal128(0)).ToDecimal();
                        var moreThanThreeMonthInvoice = doc.GetValue("MoreThanThreeMonth", new BsonDecimal128(0)).ToDecimal();

                        invoice.TotalOpenInvoice = totalOpenInvoice;
                        invoice.TotalOpenInvoiceAmount = totalOpenInvoiceAmount;

                        invoice.WithinPaymentTerm.Amount = withinInvoice;
                        invoice.WithinPaymentTerm.Percent = totalOpenInvoiceAmount != 0
                            ? (withinInvoice * 100 / totalOpenInvoiceAmount)
                            : 0;

                        invoice.OneWeek.Amount = oneWeekInvoice;
                        invoice.OneWeek.Percent = totalOpenInvoiceAmount != 0
                            ? (oneWeekInvoice * 100 / totalOpenInvoiceAmount)
                            : 0;

                        invoice.TwoWeek.Amount = twoWeekInvoice;
                        invoice.TwoWeek.Percent = totalOpenInvoiceAmount != 0
                            ? (twoWeekInvoice * 100 / totalOpenInvoiceAmount)
                            : 0;

                        invoice.OneMonth.Amount = oneMonthInvoice;
                        invoice.OneMonth.Percent = totalOpenInvoiceAmount != 0
                            ? (oneMonthInvoice * 100 / totalOpenInvoiceAmount)
                            : 0;

                        invoice.TwoMonth.Amount = twoMonthInvoice;
                        invoice.TwoMonth.Percent = totalOpenInvoiceAmount != 0
                            ? (twoMonthInvoice * 100 / totalOpenInvoiceAmount)
                            : 0;

                        invoice.ThreeMonth.Amount = threeMonthInvoice;
                        invoice.ThreeMonth.Percent = totalOpenInvoiceAmount != 0
                            ? (threeMonthInvoice * 100 / totalOpenInvoiceAmount)
                            : 0;

                    });
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("An error occurred while counting Shipment Invoice.", ex);
            }
            return invoice;
        }

        public async Task<List<object>> GetAllContainerNumbers(
            IMongoCollection<CargowiseUniversalShipment> _universalShipmentCollection
        )
        {
            List<object> containerNumbers = new List<object>();
            BsonDocument[] pipeline;
            try
            {
                pipeline = new BsonDocument[]
                {
                new BsonDocument("$addFields",
                new BsonDocument("ContainerNumber",
                new BsonDocument("$concatArrays",
                new BsonArray
                            {
                                new BsonDocument("$map",
                                new BsonDocument
                                    {
                                        { "input",
                                new BsonDocument("$ifNull",
                                new BsonArray
                                            {
                                                "$UniversalShipmentData.Shipment.ContainerCollection.Container",
                                                new BsonArray()
                                            }) },
                                        { "as", "container" },
                                        { "in", "$$container.ContainerNumber" }
                                    }),
                                new BsonDocument("$reduce",
                                new BsonDocument
                                    {
                                        { "input",
                                new BsonDocument("$ifNull",
                                new BsonArray
                                            {
                                                "$UniversalShipmentData.Shipment.SubShipmentCollection",
                                                new BsonArray()
                                            }) },
                                        { "initialValue",
                                new BsonArray() },
                                        { "in",
                                new BsonDocument("$concatArrays",
                                new BsonArray
                                            {
                                                "$$value",
                                                new BsonDocument("$map",
                                                new BsonDocument
                                                    {
                                                        { "input",
                                                new BsonDocument("$ifNull",
                                                new BsonArray
                                                            {
                                                                "$$this.ContainerCollection.Container",
                                                                new BsonArray()
                                                            }) },
                                                        { "as", "subContainer" },
                                                        { "in", "$$subContainer.ContainerNumber" }
                                                    })
                                            }) }
                                    })
                            }))),
                new BsonDocument("$project",
                new BsonDocument
                    {
                        { "_id", 0 },
                        { "ContainerNumber", 1 },
                        { "Server", "$UniversalShipmentData.Shipment.DataContext.ServerID" },
                        { "EnterpriseId", "$UniversalShipmentData.Shipment.DataContext.EnterpriseID" },
                        { "CompanyCode", "$UniversalShipmentData.Shipment.DataContext.Company.Code" }
                    }),
                new BsonDocument("$unwind", "$ContainerNumber"),
                new BsonDocument("$match",
                new BsonDocument("Server", "PRD")),
                new BsonDocument("$group",
                new BsonDocument
                    {
                        { "_id",
                new BsonDocument
                        {
                            { "ContainerNumber", "$ContainerNumber" },
                            { "CompanyCode", "$CompanyCode" },
                            { "Server", "$Server" }
                        } },
                        { "EnterpriseId",
                new BsonDocument("$first", "$EnterpriseId") }
                    }),
                new BsonDocument("$project",
                new BsonDocument
                    {
                        { "_id", 0 },
                        { "ContainerNumber", "$_id.ContainerNumber" },
                        { "EnterpriseId", "$EnterpriseId" },
                        { "CompanyCode", "$_id.CompanyCode" },
                        { "Server", "$_id.Server" }
                    })
                };
                if (pipeline != null && pipeline.Length > 0)
                {
                    var result = await _universalShipmentCollection.AggregateAsync<BsonDocument>(pipeline);
                    await result.ForEachAsync(doc =>
                    {

                        containerNumbers.Add(new
                        {
                            ContainerNumber = doc.GetValue("ContainerNumber", "").AsString,
                            Server = doc.GetValue("Server", "").AsString,
                            EnterpriseId = doc.GetValue("EnterpriseId", "").AsString,
                            CompanyCode = doc.GetValue("CompanyCode", "").AsString,
                        });
                    });
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("An error occurred while counting Shipment Invoice.", ex);
            }
            return containerNumbers;
        }

        private BsonDocument SetMilestoneStatus(string collectionName)
        {
            BsonDocument bsonElements = new BsonDocument("$addFields",
            new BsonDocument(collectionName,
            new BsonDocument("$map",
            new BsonDocument
                        {
                            { "input", $"${collectionName}" },
                            { "as", "milestone" },
                            { "in",
            new BsonDocument("$mergeObjects",
            new BsonArray
                                {
                                    "$$milestone",
                                    new BsonDocument
                                    {
                                        { "SortDate",
                                    new BsonDocument("$cond",
                                    new BsonDocument
                                            {
                                                { "if",
                                    new BsonDocument("$ne",
                                    new BsonArray
                                                    {
                                                        "$$milestone.ActualDate",
                                                        ""
                                                    }) },
                                                { "then", "$$milestone.ActualDate" },
                                                { "else", "$$milestone.EstimatedDate" }
                                            }) },
                                        { "Status",
                                    new BsonDocument("$switch",
                                    new BsonDocument
                                            {
                                                { "branches",
                                    new BsonArray
                                                {
                                                    new BsonDocument
                                                    {
                                                        { "case",
                                                    new BsonDocument("$and",
                                                    new BsonArray
                                                            {
                                                                new BsonDocument("$ne",
                                                                new BsonArray
                                                                    {
                                                                        "$$milestone.ActualDate",
                                                                        BsonNull.Value
                                                                    }),
                                                                new BsonDocument("$ne",
                                                                new BsonArray
                                                                    {
                                                                        "$$milestone.ActualDate",
                                                                        ""
                                                                    }),
                                                                new BsonDocument("$ne",
                                                                new BsonArray
                                                                    {
                                                                        "$$milestone.EstimatedDate",
                                                                        BsonNull.Value
                                                                    }),
                                                                new BsonDocument("$ne",
                                                                new BsonArray
                                                                    {
                                                                        "$$milestone.EstimatedDate",
                                                                        ""
                                                                    }),
                                                                new BsonDocument("$gt",
                                                                new BsonArray
                                                                    {
                                                                        "$$milestone.ActualDate",
                                                                        "$$milestone.EstimatedDate"
                                                                    })
                                                            }) },
                                                        { "then", "Delayed" }
                                                    },
                                                    new BsonDocument
                                                    {
                                                        { "case",
                                                    new BsonDocument("$and",
                                                    new BsonArray
                                                            {
                                                                new BsonDocument("$ne",
                                                                new BsonArray
                                                                    {
                                                                        "$$milestone.ActualDate",
                                                                        BsonNull.Value
                                                                    }),
                                                                new BsonDocument("$ne",
                                                                new BsonArray
                                                                    {
                                                                        "$$milestone.ActualDate",
                                                                        ""
                                                                    }),
                                                                new BsonDocument("$lt",
                                                                new BsonArray
                                                                    {
                                                                        "$$milestone.ActualDate",
                                                                        "$$NOW"
                                                                    })
                                                            }) },
                                                        { "then", "Completed" }
                                                    },
                                                    new BsonDocument
                                                    {
                                                        { "case",
                                                    new BsonDocument("$and",
                                                    new BsonArray
                                                            {
                                                                new BsonDocument("$in",
                                                                new BsonArray
                                                                    {
                                                                        "$$milestone.ActualDate",
                                                                        new BsonArray
                                                                        {
                                                                            BsonNull.Value,
                                                                            ""
                                                                        }
                                                                    }),
                                                                new BsonDocument("$ne",
                                                                new BsonArray
                                                                    {
                                                                        "$$milestone.EstimatedDate",
                                                                        BsonNull.Value
                                                                    }),
                                                                new BsonDocument("$ne",
                                                                new BsonArray
                                                                    {
                                                                        "$$milestone.EstimatedDate",
                                                                        ""
                                                                    })
                                                            }) },
                                                        { "then", "Pending" }
                                                    }
                                                } },
                                                { "default", "Unknown" }
                                            }) }
                                    }
                                }) }
                        })));
            if (collectionName == "ContainerMilestone")
            {
                bsonElements = new BsonDocument("$addFields",
                new BsonDocument("ContainerMilestone",
                new BsonDocument("$map",
                new BsonDocument
                            {
                                { "input", "$ContainerMilestone" },
                                { "as", "container" },
                                { "in",
                new BsonDocument("$mergeObjects",
                new BsonArray
                                    {
                                        "$$container",
                                        new BsonDocument("Milestones",
                                        new BsonDocument("$map",
                                        new BsonDocument
                                                {
                                                    { "input", "$$container.Milestones" },
                                                    { "as", "milestone" },
                                                    { "in",
                                        new BsonDocument("$mergeObjects",
                                        new BsonArray
                                                        {
                                                            "$$milestone",
                                                            new BsonDocument
                                                            {
                                                                { "SortDate",
                                                            new BsonDocument("$cond",
                                                            new BsonDocument
                                                                    {
                                                                        { "if",
                                                            new BsonDocument("$ne",
                                                            new BsonArray
                                                                            {
                                                                                "$$milestone.ActualDate",
                                                                                ""
                                                                            }) },
                                                                        { "then", "$$milestone.ActualDate" },
                                                                        { "else", "$$milestone.EstimatedDate" }
                                                                    }) },
                                                                { "Status",
                                                            new BsonDocument("$switch",
                                                            new BsonDocument
                                                                    {
                                                                        { "branches",
                                                            new BsonArray
                                                                        {
                                                                            new BsonDocument
                                                                            {
                                                                                { "case",
                                                                            new BsonDocument("$and",
                                                                            new BsonArray
                                                                                    {
                                                                                        new BsonDocument("$ne",
                                                                                        new BsonArray
                                                                                            {
                                                                                                "$$milestone.ActualDate",
                                                                                                BsonNull.Value
                                                                                            }),
                                                                                        new BsonDocument("$ne",
                                                                                        new BsonArray
                                                                                            {
                                                                                                "$$milestone.ActualDate",
                                                                                                ""
                                                                                            }),
                                                                                        new BsonDocument("$ne",
                                                                                        new BsonArray
                                                                                            {
                                                                                                "$$milestone.EstimatedDate",
                                                                                                BsonNull.Value
                                                                                            }),
                                                                                        new BsonDocument("$ne",
                                                                                        new BsonArray
                                                                                            {
                                                                                                "$$milestone.EstimatedDate",
                                                                                                ""
                                                                                            }),
                                                                                        new BsonDocument("$gt",
                                                                                        new BsonArray
                                                                                            {
                                                                                                "$$milestone.ActualDate",
                                                                                                "$$milestone.EstimatedDate"
                                                                                            })
                                                                                    }) },
                                                                                { "then", "Delayed" }
                                                                            },
                                                                            new BsonDocument
                                                                            {
                                                                                { "case",
                                                                            new BsonDocument("$and",
                                                                            new BsonArray
                                                                                    {
                                                                                        new BsonDocument("$ne",
                                                                                        new BsonArray
                                                                                            {
                                                                                                "$$milestone.ActualDate",
                                                                                                BsonNull.Value
                                                                                            }),
                                                                                        new BsonDocument("$ne",
                                                                                        new BsonArray
                                                                                            {
                                                                                                "$$milestone.ActualDate",
                                                                                                ""
                                                                                            }),
                                                                                        new BsonDocument("$lt",
                                                                                        new BsonArray
                                                                                            {
                                                                                                "$$milestone.ActualDate",
                                                                                                "$$NOW"
                                                                                            })
                                                                                    }) },
                                                                                { "then", "Completed" }
                                                                            },
                                                                            new BsonDocument
                                                                            {
                                                                                { "case",
                                                                            new BsonDocument("$and",
                                                                            new BsonArray
                                                                                    {
                                                                                        new BsonDocument("$in",
                                                                                        new BsonArray
                                                                                            {
                                                                                                "$$milestone.ActualDate",
                                                                                                new BsonArray
                                                                                                {
                                                                                                    BsonNull.Value,
                                                                                                    ""
                                                                                                }
                                                                                            }),
                                                                                        new BsonDocument("$ne",
                                                                                        new BsonArray
                                                                                            {
                                                                                                "$$milestone.EstimatedDate",
                                                                                                BsonNull.Value
                                                                                            }),
                                                                                        new BsonDocument("$ne",
                                                                                        new BsonArray
                                                                                            {
                                                                                                "$$milestone.EstimatedDate",
                                                                                                ""
                                                                                            })
                                                                                    }) },
                                                                                { "then", "Pending" }
                                                                            }
                                                                        } },
                                                                        { "default", "Unknown" }
                                                                    }) }
                                                            }
                                                        }) }
                                                }))
                                    }) }
                            })));
            }
            return bsonElements;
        }

        private List<object> GetRangeOfMonth(IEnumerable<object> invoiceList, string startDate, string endDate)
        {
            DateTime start = DateTime.Parse(startDate);
            DateTime end = DateTime.Parse(endDate);

            var result = new List<object>();

            var monthNames = new[] { "JAN", "FEB", "MAR", "APR", "MAY", "JUN", "JUL", "AUG", "SEP", "OCT", "NOV", "DEC" };


            for (var currentDate = new DateTime(start.Year, start.Month, 1);
            currentDate <= end;
            currentDate = currentDate.AddMonths(1))
            {
                var matchingInvoice = invoiceList.FirstOrDefault(v =>
                    ((dynamic)v).Year == currentDate.Year &&
                    ((dynamic)v).Month == currentDate.Month);

                if (matchingInvoice == null)
                {
                    matchingInvoice = new
                    {
                        currentDate.Year,
                        currentDate.Month,
                        Invoice = 0m
                    };
                }

                var monthAbbreviation = monthNames[currentDate.Month - 1];

                var updatedInvoice = new
                {
                    currentDate.Year,
                    Month = monthAbbreviation,
                    ((dynamic)matchingInvoice).Invoice
                };

                result.Add(updatedInvoice);
                
            }


            result = result
                .OrderBy(v => ((dynamic)v).Year)
                .ThenBy(v => Array.IndexOf(monthNames, ((dynamic)v).Month))
                .ToList();

            return result;
        }


    }
}
