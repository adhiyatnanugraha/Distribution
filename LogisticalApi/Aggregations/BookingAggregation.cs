using LogisticalApi.Models.CargowiseData;
using MongoDB.Bson.Serialization;
using MongoDB.Bson;
using MongoDB.Driver;
using LogisticalApi.Helpers;

namespace LogisticalApi.Aggregations
{
    public class BookingAggregation
    {
        private readonly GlobalFilter _globalFilter;

        public BookingAggregation(GlobalFilter globalFilter)
        {
            _globalFilter = globalFilter;
        }

        public async Task<IEnumerable<CargowiseBookingShipment>> GetBookingShipmentByStatus(
        FilterDefinition<CargowiseBookingShipment> filterDefinition,
        BsonDocument[] dataViewCondition,
        BsonDocument[] subShipmentCondition,
        IMongoCollection<CargowiseBookingShipment> _bookingShipmentCollection,
        string status,
        int page,
        int pageSize
        )
        {
            try
            {
                var serializer = BsonSerializer.SerializerRegistry.GetSerializer<CargowiseBookingShipment>();
                var matchStage = filterDefinition.Render(serializer, BsonSerializer.SerializerRegistry);
                var pipeline = new List<BsonDocument>();

                pipeline.AddRange(dataViewCondition);
                pipeline.AddRange(subShipmentCondition);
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

                if (matchStage != null && matchStage.ElementCount > 0)
                    pipeline.Add(new BsonDocument("$match", matchStage));

                var result = await _bookingShipmentCollection.Aggregate<BsonDocument>(pipeline).ToListAsync();
                return result.Select(doc => BsonSerializer.Deserialize<CargowiseBookingShipment>(doc)).ToList();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error occurred while retrieving shipment data.", ex);
            }
        }

        public async Task<Dictionary<string, int>> GetBookingShipmentMilestoneStatusCounts(
            BsonDocument[] dataViewCondition,
            IMongoCollection<CargowiseBookingShipment> _bookingShipmentCollection,
            BsonDocument[] dashboardCondition = null
        )
        {
            try
            {
                var statusCounts = new Dictionary<string, int>();
                var pipeline = new List<BsonDocument>();
                pipeline.AddRange(dataViewCondition);
                if (dashboardCondition != null) pipeline.AddRange(dashboardCondition);
                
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
                    var result = _bookingShipmentCollection.Aggregate<BsonDocument>(pipeline).ToList();

                    statusCounts = result.ToDictionary(
                        doc => doc["_id"].IsBsonNull ? "undefined" : doc["_id"].AsString,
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
            catch (Exception ex)
            {
                throw new InvalidOperationException();
            }

        }

        public async Task<object> GetMilestoneConcat(
            IMongoCollection<CargowiseBookingShipment> _bookingShipmentCollection,
            BsonDocument[] subShipmentCondition,
            string shipmentId,
            string companyCode
        )
        {
            List<object> shipmentMilestoneCollcetion = new List<object>();
            List<object> consolMilestoneCollcetion = new List<object>();
            List<object> containerMilestoneCollcetion = new List<object>();
            string shipmentNo = null;
            string consolNo = null;
            object milestones = new object();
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
                        { "ShipmentNumber", "$DataSourceBookingKey" },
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
            var test = pipelineUnion.ToJson();
            if (pipelineUnion != null && pipelineUnion.Length > 0)
            {
                var result = await _bookingShipmentCollection.AggregateAsync<BsonDocument>(pipelineUnion);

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
                        BookingNumber = shipmentNo,
                        BookingMilestone = shipmentMilestoneCollcetion
                    };
                    var consolMilestone = new
                    {
                        ConsolNumber = consolNo,
                        ConsolMilestone = consolMilestoneCollcetion
                    };
                    milestones = new
                    {
                        Booking = shipmentMilestone,
                        Consol = consolMilestone,
                        ContainerMilestone = containerMilestoneCollcetion
                    };
                });


            }
            return milestones;
        }
        public async Task<IEnumerable<CargowiseBookingShipment>> GetVendorBookingByStatus(
        FilterDefinition<CargowiseBookingShipment> filterDefinition,
        BsonDocument[] dataViewCondition,
        BsonDocument[] subShipmentCondition,
        IMongoCollection<CargowiseBookingShipment> _bookingShipmentCollection,
        string status,
        int page,
        int pageSize
        )
        {
            try
            {
                var serializer = BsonSerializer.SerializerRegistry.GetSerializer<CargowiseBookingShipment>();
                var matchStage = filterDefinition.Render(serializer, BsonSerializer.SerializerRegistry);
                var pipeline = new List<BsonDocument>();

                pipeline.AddRange(dataViewCondition);
                pipeline.AddRange(subShipmentCondition);
                pipeline.AddRange(new List<BsonDocument>
                {
                     new BsonDocument(
                        "$match",
                        status.ToLower() == "all" || string.IsNullOrEmpty(status)
                            ? new BsonDocument()
                            : new BsonDocument(
                                "VendorField.Status",
                                new BsonDocument("$regex", status).Add("$options", "i")
                            )
                    ),
                    new BsonDocument("$sort", new BsonDocument("CreatedAt", -1)),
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

                if (matchStage != null && matchStage.ElementCount > 0)
                    pipeline.Add(new BsonDocument("$match", matchStage));

                var result = await _bookingShipmentCollection.Aggregate<BsonDocument>(pipeline).ToListAsync();
                return result.Select(doc => BsonSerializer.Deserialize<CargowiseBookingShipment>(doc)).ToList();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error occurred while retrieving shipment data.", ex);
            }
        }

        public async Task<Dictionary<string, int>> GetVendorBookingStatusCounts(
    BsonDocument[] dataViewCondition,
    IMongoCollection<CargowiseBookingShipment> _bookingShipmentCollection,
    BsonDocument[] dashboardCondition = null
)
        {
            try
            {
                var statusCounts = new Dictionary<string, int>();
                var pipeline = new List<BsonDocument>();
                pipeline.AddRange(dataViewCondition);
                if (dashboardCondition != null) pipeline.AddRange(dashboardCondition);

                pipeline.AddRange(new List<BsonDocument>
                {
                    new BsonDocument("$group",
                    new BsonDocument
                        {
                            { "_id", "$VendorField.Status" },
                            { "Count",
                    new BsonDocument("$sum", 1) }
                        }),
                    new BsonDocument("$sort",
                    new BsonDocument("Count", -1))
                });

                if (pipeline != null)
                {
                    var result = _bookingShipmentCollection.Aggregate<BsonDocument>(pipeline).ToList();

                    statusCounts = result.ToDictionary(
                        doc => doc["_id"].IsBsonNull ? "undefined" : doc["_id"].AsString,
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
            catch (Exception ex)
            {
                throw new InvalidOperationException();
            }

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
    }
}
