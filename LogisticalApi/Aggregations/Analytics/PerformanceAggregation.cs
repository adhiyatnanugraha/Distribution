using LogisticalApi.Models.CargowiseData;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;
using System.Text.Json;

namespace LogisticalApi.Aggregations.Analytics
{
    public class PerformanceAggregation
    {
        private readonly GlobalFilter _globalFilter;

        public PerformanceAggregation(GlobalFilter globalFilter)
        {
            _globalFilter = globalFilter;
        }

        public async Task<int> CountMilestoneDateDifferenceCondition(
            FilterDefinition<CargowiseUniversalShipment> filterDefinition,
            IMongoCollection<CargowiseUniversalShipment> _universalShipmentCollection,
            string condition,
            int? minDaysDifference = null,
            int? maxDaysDifference = null
        )
        {
            var totalCount = 0;
            BsonDocument[] pipeline;

            try
            {
                var serializer = BsonSerializer.SerializerRegistry.GetSerializer<CargowiseUniversalShipment>();
                var matchStage = filterDefinition.Render(serializer, BsonSerializer.SerializerRegistry);
                var matchStagePipeline = new BsonDocument[] { new BsonDocument("$match",matchStage) };
                if (minDaysDifference.HasValue || maxDaysDifference.HasValue) pipeline = matchStagePipeline.Concat(MilestoneDateDiff(condition,minDaysDifference, maxDaysDifference)).ToArray();
                else pipeline = matchStagePipeline.Concat(TotalMilestoneDelayed(condition)).ToArray();
                if (pipeline != null && pipeline.Length > 0)
                {
                    var result = await _universalShipmentCollection.AggregateAsync<BsonDocument>(pipeline);

                    await result.ForEachAsync(doc =>
                    {
                        totalCount = doc.GetValue("TotalCount", 0).AsInt32;
                    });
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("An error occurred while counting milestone date differences.", ex);
            }

            return totalCount;
        }


        //TransitTimeRouteGroup
        public async Task<List<object>> ActualTransitTimeGroup(
            FilterDefinition<CargowiseUniversalShipment> filterDefinition,
            IMongoCollection<CargowiseUniversalShipment> _universalShipmentCollection
        )
        {
            BsonDocument[] pipeline;
            List<object> ports = new List<object>();
            try
            {
                var serializer = BsonSerializer.SerializerRegistry.GetSerializer<CargowiseUniversalShipment>();
                var matchStage = filterDefinition.Render(serializer, BsonSerializer.SerializerRegistry);
                pipeline = new BsonDocument[]
                {
                    new BsonDocument("$match", matchStage),
                    new BsonDocument("$match",
                    new BsonDocument("UniversalShipmentData.Shipment.MilestoneCollection",
                    new BsonDocument("$all",
                    new BsonArray
                                {
                                    new BsonDocument("$elemMatch",
                                    new BsonDocument
                                        {
                                            { "EventCode", "DEP" },
                                            { "EstimatedDate",
                                    new BsonDocument("$ne", "") },
                                            { "ActualDate",
                                    new BsonDocument("$ne", "") }
                                        }),
                                    new BsonDocument("$elemMatch",
                                    new BsonDocument
                                        {
                                            { "EventCode", "ARV" },
                                            { "EstimatedDate",
                                    new BsonDocument("$ne", "") },
                                            { "ActualDate",
                                    new BsonDocument("$ne", "") }
                                        })
                                }))),
                    new BsonDocument("$match",
                    new BsonDocument
                        {
                            { "UniversalShipmentData.Shipment.PortOfLoading",
                    new BsonDocument("$ne", BsonNull.Value) },
                            { "UniversalShipmentData.Shipment.PortOfDischarge",
                    new BsonDocument("$ne", BsonNull.Value) }
                        }),
                    new BsonDocument("$project",
                    new BsonDocument
                        {
                            { "UniversalShipmentData.Shipment.PortOfLoading", 1 },
                            { "UniversalShipmentData.Shipment.PortOfDischarge", 1 },
                            { "UniversalShipmentData.Shipment.ServiceLevel", 1 },
                            { "UniversalShipmentData.Shipment.TransportMode", 1 },
                            { "UniversalShipmentData.Shipment.MilestoneCollection",
                    new BsonDocument("$map",
                    new BsonDocument
                                {
                                    { "input", "$UniversalShipmentData.Shipment.MilestoneCollection" },
                                    { "as", "items" },
                                    { "in",
                    new BsonDocument
                                    {
                                        { "Description", "$$items.Description" },
                                        { "EventCode", "$$items.EventCode" },
                                        { "Sequence", "$$items.Sequence" },
                                        { "ActualDate",
                    new BsonDocument("$cond",
                    new BsonDocument
                                            {
                                                { "if",
                    new BsonDocument("$eq",
                    new BsonArray
                                                    {
                                                        "$$items.ActualDate",
                                                        BsonNull.Value
                                                    }) },
                                                { "then", BsonNull.Value },
                                                { "else",
                    new BsonDocument("$dateFromString",
                    new BsonDocument
                                                    {
                                                        { "dateString", "$$items.ActualDate" },
                                                        { "onError", BsonNull.Value }
                                                    }) }
                                            }) }
                                    } }
                                }) }
                        }),
                    new BsonDocument("$project",
                    new BsonDocument
                        {
                            { "UniversalShipmentData.Shipment.PortOfLoading", 1 },
                            { "UniversalShipmentData.Shipment.PortOfDischarge", 1 },
                            { "UniversalShipmentData.Shipment.ServiceLevel", 1 },
                            { "UniversalShipmentData.Shipment.TransportMode", 1 },
                            { "UniversalShipmentData.Shipment.MilestoneCollection",
                    new BsonDocument("$sortArray",
                    new BsonDocument
                                {
                                    { "input", "$UniversalShipmentData.Shipment.MilestoneCollection" },
                                    { "sortBy",
                    new BsonDocument("Sequence", 1) }
                                }) }
                        }),
                    new BsonDocument("$project",
                    new BsonDocument
                        {
                            { "_id", 0 },
                            { "UniversalShipmentData.Shipment.PortOfLoading", 1 },
                            { "UniversalShipmentData.Shipment.PortOfDischarge", 1 },
                            { "UniversalShipmentData.Shipment.ServiceLevel", 1 },
                            { "UniversalShipmentData.Shipment.TransportMode", 1 },
                            { "UniversalShipmentData.Shipment.MilestoneCollection", 1 },
                            { "Days",
                    new BsonDocument("$cond",
                    new BsonDocument
                                {
                                    { "if",
                    new BsonDocument("$eq",
                    new BsonArray
                                        {
                                            new BsonDocument("$mod",
                                            new BsonArray
                                                {
                                                    new BsonDocument("$size", "$UniversalShipmentData.Shipment.MilestoneCollection"),
                                                    2
                                                }),
                                            0
                                        }) },
                                    { "then",
                    new BsonDocument("$sum",
                    new BsonDocument("$map",
                    new BsonDocument
                                            {
                                                { "input",
                    new BsonDocument("$range",
                    new BsonArray
                                                    {
                                                        0,
                                                        new BsonDocument("$subtract",
                                                        new BsonArray
                                                            {
                                                                new BsonDocument("$size", "$UniversalShipmentData.Shipment.MilestoneCollection"),
                                                                1
                                                            })
                                                    }) },
                                                { "as", "index" },
                                                { "in",
                    new BsonDocument("$toInt",
                    new BsonDocument("$divide",
                    new BsonArray
                                                        {
                                                            new BsonDocument("$subtract",
                                                            new BsonArray
                                                                {
                                                                    new BsonDocument("$arrayElemAt",
                                                                    new BsonArray
                                                                        {
                                                                            "$UniversalShipmentData.Shipment.MilestoneCollection.ActualDate",
                                                                            new BsonDocument("$add",
                                                                            new BsonArray
                                                                                {
                                                                                    "$$index",
                                                                                    1
                                                                                })
                                                                        }),
                                                                    new BsonDocument("$arrayElemAt",
                                                                    new BsonArray
                                                                        {
                                                                            "$UniversalShipmentData.Shipment.MilestoneCollection.ActualDate",
                                                                            "$$index"
                                                                        })
                                                                }),
                                                            1000 * 60 * 60 * 24
                                                        })) }
                                            })) },
                                    { "else",
                    new BsonDocument("$toInt",
                    new BsonDocument("$divide",
                    new BsonArray
                                            {
                                                new BsonDocument("$subtract",
                                                new BsonArray
                                                    {
                                                        new BsonDocument("$arrayElemAt",
                                                        new BsonArray
                                                            {
                                                                "$UniversalShipmentData.Shipment.MilestoneCollection.ActualDate",
                                                                1
                                                            }),
                                                        new BsonDocument("$arrayElemAt",
                                                        new BsonArray
                                                            {
                                                                "$UniversalShipmentData.Shipment.MilestoneCollection.ActualDate",
                                                                0
                                                            })
                                                    }),
                                                1000 * 60 * 60 * 24
                                            })) }
                                }) }
                        }),
                    new BsonDocument("$group",
                    new BsonDocument
                        {
                            { "_id",
                    new BsonDocument
                            {
                                { "PortOfLoading", "$UniversalShipmentData.Shipment.PortOfLoading.Code" },
                                { "PortOfDischarge", "$UniversalShipmentData.Shipment.PortOfDischarge.Code" },
                                { "TransportMode", "$UniversalShipmentData.Shipment.TransportMode.Code" },
                                { "ServiceLevel", "$UniversalShipmentData.Shipment.ServiceLevel" }
                            } },
                            { "TransitMin",
                    new BsonDocument("$min", "$Days") },
                            { "TransitMax",
                    new BsonDocument("$max", "$Days") },
                            { "TotalDays",
                    new BsonDocument("$sum", "$Days") },
                            { "ShipmentCount",
                    new BsonDocument("$count",
                    new BsonDocument()) }
                        }),
                    new BsonDocument("$match",
                    new BsonDocument
                        {
                            { "TransitMin",
                    new BsonDocument("$gte", 0) },
                            { "TransitMax",
                    new BsonDocument("$gte", 0) }
                        }),
                    new BsonDocument("$project",
                    new BsonDocument
                        {
                            { "_id", 0 },
                            { "PortOfLoading", "$_id.PortOfLoading" },
                            { "PortOfDischarge", "$_id.PortOfDischarge" },
                            { "TransportMode", "$_id.TransportMode" },
                            { "TransitMin", 1 },
                            { "TransitMax", 1 },
                            { "ShipmentCount", 1 }
                        })
                };
                if (pipeline != null && pipeline.Length > 0)
                {
                    var result = await _universalShipmentCollection.AggregateAsync<BsonDocument>(pipeline);

                    await result.ForEachAsync(doc =>
                    {
                        var transitCountResult = new
                        {
                            TransportMode = doc.GetValue("TransportMode", "").AsString,
                            PortOfLoading = doc.GetValue("PortOfLoading", "").AsString,
                            PortOfDischarge = doc.GetValue("PortOfDischarge", "").AsString,
                            TransitMin = doc.GetValue("TransitMin", "").AsInt32,
                            TransitMax = doc.GetValue("TransitMax", "").AsInt32,
                            ShipmentCount = doc.GetValue("ShipmentCount", "").AsInt32,
                        };
                        ports.Add(transitCountResult);
                    });
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("An error occurred while counting ports group.", ex);
            }
            return ports;
        }

        public async Task<List<object>> CountPortGroup(
            FilterDefinition<CargowiseUniversalShipment> filterDefinition,
            IMongoCollection<CargowiseUniversalShipment> _universalShipmentCollection,
            string condition
        )
        {
            BsonDocument[] pipeline;
            List<object> ports = new List<object>();
            try
            {
                var serializer = BsonSerializer.SerializerRegistry.GetSerializer<CargowiseUniversalShipment>();
                var matchStage = filterDefinition.Render(serializer, BsonSerializer.SerializerRegistry);
                var matchStagePipeline = new BsonDocument[] { new BsonDocument("$match", matchStage) };
                pipeline = matchStagePipeline.Concat(PerformanceByPorts(condition)).ToArray();
                if (pipeline != null && pipeline.Length > 0)
                {
                    var result = await _universalShipmentCollection.AggregateAsync<BsonDocument>(pipeline);

                    await result.ForEachAsync(doc =>
                    {
                        var portCountResult = new
                        {
                            Port = doc.GetValue("Port", "").AsString,
                            Count = doc.GetValue("TotalCount", 0).AsInt32
                        };
                        ports.Add(portCountResult);
                    });
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("An error occurred while counting ports group.", ex);
            }
            return ports;
        }

        public async Task<List<object>> CountRouteGroup(
            FilterDefinition<CargowiseUniversalShipment> filterDefinition,
            IMongoCollection<CargowiseUniversalShipment> _universalShipmentCollection,
            string condition
        )
        {
            BsonDocument[] pipeline;
            List<object> routes = new List<object>();
            try
            {
                var serializer = BsonSerializer.SerializerRegistry.GetSerializer<CargowiseUniversalShipment>();
                var matchStage = filterDefinition.Render(serializer, BsonSerializer.SerializerRegistry);
                var matchStagePipeline = new BsonDocument[] { new BsonDocument("$match", matchStage) };
                pipeline = matchStagePipeline.Concat(PerformanceByRoutes(condition)).ToArray();
                if (pipeline != null && pipeline.Length > 0)
                {
                    var result = await _universalShipmentCollection.AggregateAsync<BsonDocument>(pipeline);

                    await result.ForEachAsync(doc =>
                    {
                        var routeCountResult = new
                        {
                            PortOfOrigin = doc.GetValue("PortOfOrigin", "").AsString,
                            PortOfDestination = doc.GetValue("PortOfDestination", "").AsString,
                            Count = doc.GetValue("TotalCount", 0).AsInt32
                        };
                        routes.Add(routeCountResult);
                    });
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("An error occurred while counting routes group.", ex);
            }
            return routes;
        }


        private BsonDocument[] TotalMilestoneDelayed(string condition)
        {
            return new BsonDocument[]
            {
                new BsonDocument("$match",
                new BsonDocument("UniversalShipmentData.Shipment.MilestoneCollection",
                new BsonDocument("$elemMatch",
                new BsonDocument
                            {
                                { "Description", "Arrival at Final Discharge Port" },
                                { "ActualDate",
                new BsonDocument("$ne", "") },
                                { "EstimatedDate",
                new BsonDocument("$ne", "") }
                            }))),
                new BsonDocument("$addFields",
                new BsonDocument("ArvCondition",
                new BsonDocument("$filter",
                new BsonDocument
                            {
                                { "input", "$UniversalShipmentData.Shipment.MilestoneCollection" },
                                { "as", "milestone" },
                                { "cond",
                new BsonDocument("$and",
                new BsonArray
                                    {
                                        new BsonDocument("$eq",
                                        new BsonArray
                                            {
                                                "$$milestone.Description",
                                                "Arrival at Final Discharge Port"
                                            }),
                                        new BsonDocument("$"+condition.ToLower(),
                                        new BsonArray
                                            {
                                                new BsonDocument("$dateFromString",
                                                new BsonDocument("dateString", "$$milestone.ActualDate")),
                                                new BsonDocument("$dateFromString",
                                                new BsonDocument("dateString", "$$milestone.EstimatedDate"))
                                            })
                                    }) }
                            }))),
                new BsonDocument("$group",
                new BsonDocument
                    {
                        { "_id", BsonNull.Value },
                        { "TotalCount",
                new BsonDocument("$sum",
                new BsonDocument("$size", "$ArvCondition")) }
                    }),
                new BsonDocument("$project",
                new BsonDocument
                    {
                        { "_id", 0 },
                        { "TotalCount", 1 }
                    })
            };
        }
        private BsonDocument[] PerformanceByPorts( string condition)
        {
            return new BsonDocument[]
            {
                new BsonDocument("$match",
                new BsonDocument("UniversalShipmentData.Shipment.MilestoneCollection",
                new BsonDocument("$elemMatch",
                new BsonDocument
                            {
                                { "Description", "Arrival at Final Discharge Port" },
                                { "ActualDate",
                new BsonDocument("$ne", "") },
                                { "EstimatedDate",
                new BsonDocument("$ne", "") }
                            }))),
                new BsonDocument("$addFields",
                new BsonDocument("ArvCondition",
                new BsonDocument("$filter",
                new BsonDocument
                            {
                                { "input", "$UniversalShipmentData.Shipment.MilestoneCollection" },
                                { "as", "milestone" },
                                { "cond",
                new BsonDocument("$and",
                new BsonArray
                                    {
                                        new BsonDocument("$eq",
                                        new BsonArray
                                            {
                                                "$$milestone.Description",
                                                "Arrival at Final Discharge Port"
                                            }),
                                        new BsonDocument("$"+condition.ToLower(),
                                        new BsonArray
                                            {
                                                new BsonDocument("$dateFromString",
                                                new BsonDocument("dateString", "$$milestone.ActualDate")),
                                                new BsonDocument("$dateFromString",
                                                new BsonDocument("dateString", "$$milestone.EstimatedDate"))
                                            })
                                    }) }
                            }))),
                new BsonDocument("$project",
                new BsonDocument
                    {
                        { "UniversalShipmentData.Shipment.MilestoneCollection", 1 },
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
                                            "$UniversalShipmentData.Shipment.SubShipmentCollection.PortOfOrigin.Code"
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
                new BsonDocument("$group",
                new BsonDocument
                    {
                        { "_id", "$Ports" },
                        { "TotalCount",
                new BsonDocument("$sum", 1) }
                    }),
                new BsonDocument("$project",
                new BsonDocument
                    {
                        { "_id", 0 },
                        { "Port",
                new BsonDocument("$arrayElemAt",
                new BsonArray
                            {
                                "$_id",
                                0
                            }) },
                        { "TotalCount", 1 }
                    }),
                new BsonDocument("$sort", new BsonDocument("TotalCount", -1))
            };
        }
        private BsonDocument[] PerformanceByRoutes(string condition)
        {
            return new BsonDocument[]
            {
                new BsonDocument("$addFields",
                new BsonDocument("ArvCondition",
                new BsonDocument("$filter",
                new BsonDocument
                            {
                                { "input",
                new BsonDocument("$concatArrays",
                new BsonArray
                                    {
                                        "$UniversalShipmentData.Shipment.MilestoneCollection",
                                        "$UniversalShipmentData.Shipment.SubShipmentCollection.MilestoneCollection"
                                    }) },
                                { "as", "milestone" },
                                { "cond",
                new BsonDocument("$and",
                new BsonArray
                                    {
                                        new BsonDocument("$eq",
                                        new BsonArray
                                            {
                                                "$$milestone.Description",
                                                "Arrival at Final Discharge Port"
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
                                                ""
                                            }),
                                        // gt: late
                                        // lte: ontime
                                        new BsonDocument("$" + condition.ToLower(),
                                        new BsonArray
                                            {
                                                new BsonDocument("$toDate", "$$milestone.ActualDate"),
                                                new BsonDocument("$toDate", "$$milestone.EstimatedDate")
                                            })
                                    }) }
                            }))),
                new BsonDocument("$match",
                new BsonDocument("ArvCondition",
                new BsonDocument("$size", 1))),
                new BsonDocument("$group",
                new BsonDocument
                    {
                        { "_id",
                new BsonDocument
                        {
                            { "Origin",
                new BsonDocument("$ifNull",
                new BsonArray
                                {
                                    "$UniversalShipmentData.Shipment.PortOfOrigin.Code",
                                    new BsonDocument("$arrayElemAt",
                                    new BsonArray
                                        {
                                            "$UniversalShipmentData.Shipment.SubShipmentCollection.PortOfOrigin.Code",
                                            0
                                        })
                                }) },
                            { "Destination",
                new BsonDocument("$ifNull",
                new BsonArray
                                {
                                    "$UniversalShipmentData.Shipment.PortOfDestination.Code",
                                    new BsonDocument("$arrayElemAt",
                                    new BsonArray
                                        {
                                            "$UniversalShipmentData.Shipment.SubShipmentCollection.PortOfDestination.Code",
                                            0
                                        })
                                }) }
                        } },
                        { "TotalCount",
                new BsonDocument("$sum", 1) }
                    }),
                new BsonDocument("$project",
                new BsonDocument
                    {
                        { "_id", 0 },
                        { "PortOfOrigin", "$_id.Origin" },
                        { "PortOfDestination", "$_id.Destination" },
                        { "TotalCount", 1 }
                    }),
                new BsonDocument("$sort",
                new BsonDocument
                    {
                        { "TotalCount", -1 },
                        { "PortOfOrigin", 1 },
                        { "PortOfDestination", 1 }
                    })
            };
        }
        private BsonDocument[] MilestoneDateDiff( string condition, int? minDaysDifference = null ,
            int? maxDaysDifference = null)
        {
            var matchFilter = new BsonDocument();
            if (minDaysDifference.HasValue || maxDaysDifference.HasValue)
            {
                var rangeFilter = new BsonDocument();

                if (minDaysDifference.HasValue)
                {
                    rangeFilter.Add("$gte", minDaysDifference.Value);
                }
                if (maxDaysDifference.HasValue)
                {
                    rangeFilter.Add("$lt", maxDaysDifference.Value);
                }

                matchFilter.Add("DelayDays", rangeFilter);
            }

            var filter = matchFilter.ElementCount > 0
                ? new BsonDocument("$match", matchFilter)
                : new BsonDocument();

            return new BsonDocument[]
            {
                new BsonDocument("$match",
                new BsonDocument("UniversalShipmentData.Shipment.MilestoneCollection",
                new BsonDocument("$elemMatch",
                new BsonDocument
                            {
                                { "Description", "Arrival at Final Discharge Port" },
                                { "ActualDate",
                new BsonDocument("$ne", "") },
                                { "EstimatedDate",
                new BsonDocument("$ne", "") }
                            }))),
                new BsonDocument("$addFields",
                new BsonDocument("ArvCondition",
                new BsonDocument("$filter",
                new BsonDocument
                            {
                                { "input", "$UniversalShipmentData.Shipment.MilestoneCollection" },
                                { "as", "milestone" },
                                { "cond",
                new BsonDocument("$and",
                new BsonArray
                                    {
                                        new BsonDocument("$eq",
                                        new BsonArray
                                            {
                                                "$$milestone.Description",
                                                "Arrival at Final Discharge Port"
                                            }),
                                        //new BsonDocument("$"+condition.ToLower(),
                                        //new BsonArray
                                        //    {
                                        //        new BsonDocument("$dateFromString",
                                        //        new BsonDocument("dateString", "$$milestone.ActualDate")),
                                        //        new BsonDocument("$dateFromString",
                                        //        new BsonDocument("dateString", "$$milestone.EstimatedDate"))
                                        //    })
                                    }) }
                            }))),
                new BsonDocument("$unwind", "$ArvCondition"),
                new BsonDocument("$addFields",
                new BsonDocument("DelayDays",
                new BsonDocument("$dateDiff",
                new BsonDocument
                            {
                                { "startDate",
                new BsonDocument("$dateFromString",
                new BsonDocument("dateString", "$ArvCondition.EstimatedDate")) },
                                { "endDate",
                new BsonDocument("$dateFromString",
                new BsonDocument("dateString", "$ArvCondition.ActualDate")) },
                                { "unit", "day" }
                            }))),
                filter,
                new BsonDocument("$group",
                new BsonDocument
                    {
                        { "_id", BsonNull.Value },
                        { "TotalCount",
                new BsonDocument("$count", new BsonDocument()) }
                    })
            };
        }
    }
}
