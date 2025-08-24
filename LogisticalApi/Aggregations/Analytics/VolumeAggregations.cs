using LogisticalApi.Models.CargowiseData;
using MongoDB.Bson.Serialization;
using MongoDB.Bson;
using MongoDB.Driver;
using LogisticalApi.Dtos;
using System.Reactive;
using CargowiseLibrary.UniversalShipment;

namespace LogisticalApi.Aggregations.Analytics
{
    public class VolumeAggregations
    {
        private readonly GlobalFilter _globalFilter;

        public VolumeAggregations(GlobalFilter globalFilter)
        {
            _globalFilter = globalFilter;
        }

        public async Task<object> GetTotalMeasurePerTransport(
            IMongoCollection<CargowiseUniversalShipment> _universalShipmentCollection,
            BsonDocument[] subShipmentCondition,
            BsonDocument[] filterCondition,
            VolumeFilterDto volumeFilter
        )
        {
            bool isVolume = false;
            if (volumeFilter.MeasureCategory.ToLower() == "volume") isVolume = true;
            BsonDocument[] pipeline;
            object volume = new object();
            try
            {
                var volumeContext = GetVolumeContext(isVolume, volumeFilter.UnitMeasure.ToUpper());
                pipeline =  new BsonDocument[]
                {
                    new BsonDocument("$project",
                    new BsonDocument
                        {
                            { "TransportMode", "$Shipment.TransportMode.Code" },
                            { "TotalWeight",
                    new BsonDocument("$toDouble", "$Shipment.TotalWeight") },
                            { "WeightUnit", "$Shipment.TotalWeightUnit.Code" },
                            { "TotalVolume",
                    new BsonDocument("$toDouble", "$Shipment.TotalVolume") },
                            { "VolumeUnit", "$Shipment.TotalVolumeUnit.Code" },
                            { "ContainerMode", "$Shipment.ContainerMode.Code" }
                        })
                };
                subShipmentCondition = subShipmentCondition.Concat(filterCondition).ToArray();
                subShipmentCondition = subShipmentCondition.Concat(pipeline).ToArray();
                subShipmentCondition = subShipmentCondition.Concat(volumeContext).ToArray();
                
                pipeline = subShipmentCondition;
                var test = pipeline.ToJson();
                if (pipeline != null && pipeline.Length > 0)
                {
                    List<object> volumeList = new List<object>();
                    var result = await _universalShipmentCollection.AggregateAsync<BsonDocument>(pipeline);

                    await result.ForEachAsync(doc =>
                    {
                        var perTransportArray = doc.GetValue("PerTransport", new BsonArray()).AsBsonArray;

                        var perTransportList = perTransportArray.Select(transport => new
                        {
                            TransportMode = transport["_id"].AsString,
                            Total = transport["Total"].AsDouble,
                            Percentage = Math.Round(transport["Percentage"].AsDouble,2),
                            Unit = transport["Unit"].AsString
                        }).ToList();

                        volume = new
                        {
                            Total = doc.GetValue("Total", 0).AsDouble,
                            Measure = doc.GetValue("Measure", "").AsString,
                            PerTransport = perTransportList
                        };
                    });
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("An error occurred while counting ports group.", ex);
            }
            return volume;
        }

        public async Task<object> GetTotalMeasureTransportPerMonth(
            IMongoCollection<CargowiseUniversalShipment> _universalShipmentCollection,
            BsonDocument[] subShipmentCondition,
            BsonDocument[] filterCondition,
            VolumeFilterDto volumeFilter,
            string transportMode
        )
        {
            bool isVolume = false;
            if (volumeFilter.MeasureCategory.ToLower() == "volume") isVolume = true;
            BsonDocument[] pipeline;
            List<object> volumeList = new List<object>();
            List<object> containerList = new List<object>();
            try
            {
                var shipmentDateTypeMapping = new Dictionary<string, int>
                {
                    { "eta", (int)DateType.Arrival },
                    { "etd", (int)DateType.Departure }
                };
                if (!shipmentDateTypeMapping.TryGetValue(volumeFilter.ShipmentDateBy.ToLower(), out int shipmentDateType))
                {
                    throw new ArgumentException($"Invalid ShipmentDateBy: {volumeFilter.ShipmentDateBy}");
                }

                var volumeContext = GetPerMonthTransportContext(isVolume, volumeFilter.UnitMeasure.ToUpper(), transportMode.ToUpper());
                var containerCondition = ContainerContext(isVolume,volumeFilter.UnitMeasure.ToUpper(), transportMode.ToUpper());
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
                                                    shipmentDateType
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
                            { "TransportMode", "$Shipment.TransportMode.Code" },
                            { "TotalWeight",
                    new BsonDocument("$toDouble", "$Shipment.TotalWeight") },
                            { "WeightUnit", "$Shipment.TotalWeightUnit.Code" },
                            { "TotalVolume",
                    new BsonDocument("$toDouble", "$Shipment.TotalVolume") },
                            { "ContainerMode", "$Shipment.ContainerMode.Code" },
                            { "VolumeUnit", "$Shipment.TotalVolumeUnit.Code" },
                            { "Month",
                    new BsonDocument("$month",
                    new BsonDocument("$dateFromString",
                    new BsonDocument
                                    {
                                        { "dateString",
                    new BsonDocument("$arrayElemAt",
                    new BsonArray
                                            {
                                                "$Date.Value",
                                                0
                                            }) },
                                        { "format", "%Y-%m-%dT%H:%M:%S" }
                                    })) },
                            { "Year",
                    new BsonDocument("$year",
                    new BsonDocument("$dateFromString",
                    new BsonDocument
                                    {
                                        { "dateString",
                    new BsonDocument("$arrayElemAt",
                    new BsonArray
                                            {
                                                "$Date.Value",
                                                0
                                            }) },
                                        { "format", "%Y-%m-%dT%H:%M:%S" }
                                    })) }
                        })

                };
                subShipmentCondition = subShipmentCondition.Concat(filterCondition).ToArray();
                var subShipmentContainer = subShipmentCondition;
                subShipmentContainer = subShipmentContainer.Concat(pipeline).ToArray();
                subShipmentContainer = subShipmentContainer.Concat(containerCondition).ToArray();
                var pipelinePerContainer = subShipmentContainer;

                pipeline = pipeline.Concat(volumeContext).ToArray();
                subShipmentCondition = subShipmentCondition.Concat(pipeline).ToArray();
                var pipelinePerMonth = subShipmentCondition;
                var test = pipelinePerMonth.ToJson();
                if (pipelinePerMonth != null && pipelinePerMonth.Length > 0)
                {
                    var result = await _universalShipmentCollection.AggregateAsync<BsonDocument>(pipelinePerMonth);

                    await result.ForEachAsync(doc =>
                    {
                        var dateArray = doc.GetValue("_id", null).AsBsonDocument;

                        var perDate = new
                        {
                            Year = dateArray["Year"].AsInt32,
                            Month = dateArray["Month"].AsInt32,
                            Container = dateArray["Container"].AsString
                        };

                        volumeList.Add(new
                        {
                            Container = ((dynamic)perDate).Container,
                            Date = perDate,
                            Total = doc.GetValue("TotalPerMonth", 0).AsDouble,
                            Measure = doc.GetValue("Unit", "").AsString
                        });
                    });
                }
                if (pipelinePerContainer != null && pipelinePerContainer.Length > 0)
                {
                    var test2 = pipelinePerContainer.ToJson();
                    var result = await _universalShipmentCollection.AggregateAsync<BsonDocument>(pipelinePerContainer);

                    await result.ForEachAsync(doc =>
                    {
                        containerList.Add(new
                        {
                            ContainerMode = doc.GetValue("_id", "").AsString,
                            Total = doc.GetValue("TotalPerMode", 0).AsDouble,
                            Measure = doc.GetValue("Unit", "").AsString
                        });
                    });
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("An error occurred while counting ports group.", ex);
            }
            return new
            {
                TotalPerMonth = GetRangeOfMonth(volumeList,transportMode,volumeFilter.StartDate,volumeFilter.EndDate),
                TotalPerContainer = ContainerPerTransport(containerList,transportMode)
            };
        }

        private BsonDocument[] GetPerMonthTransportContext( bool isVolume, string unit, string transportMode)
        {
            if (isVolume)
            {
                return new BsonDocument[]
                {
                    new BsonDocument("$match",
                    new BsonDocument
                        {
                            { "VolumeUnit", unit },
                            { "TransportMode", transportMode }
                        }),
                    new BsonDocument("$group",
                    new BsonDocument
                        {
                            { "_id",
                    new BsonDocument
                            {
                                { "Year", "$Year" },
                                { "Month", "$Month" },
                                { "Container", "$ContainerMode" }
                            } },
                            { "TotalPerMonth",
                    new BsonDocument("$sum", "$TotalVolume") },
                            { "Unit",
                    new BsonDocument("$first", "$VolumeUnit") }
                        }),new BsonDocument("$match",
                    new BsonDocument("$or",
                    new BsonArray
                            {
                                new BsonDocument
                                {
                                    { "_id.TransportMode", "SEA" },
                                    { "_id.Container",
                                new BsonDocument("$in",
                                new BsonArray
                                        {
                                            "FCL",
                                            "LCL"
                                        }) }
                                },
                                new BsonDocument
                                {
                                    { "_id.TransportMode", "AIR" },
                                    { "_id.Container", "LSE" }
                                },
                                new BsonDocument
                                {
                                    { "_id.TransportMode", "ROA" },
                                    { "_id.Container",
                                new BsonDocument("$in",
                                new BsonArray
                                        {
                                            "FCL",
                                            "LCL",
                                            "FTL"
                                        }) }
                                },
                                new BsonDocument
                                {
                                    { "_id.TransportMode", "RAI" },
                                    { "_id.Container",
                                new BsonDocument("$in",
                                new BsonArray
                                        {
                                            "FCL",
                                            "LCL"
                                        }) }
                                },
                                new BsonDocument
                                {
                                    { "_id.TransportMode", "COU" },
                                    { "_id.Container",
                                new BsonDocument("$in",
                                new BsonArray
                                        {
                                            "COU"
                                        }) }
                                }
                            })),
                    new BsonDocument("$sort",
                    new BsonDocument
                        {
                            { "_id.Container", 1 },
                            { "_id.Month", 1 }
                        })
                };
            }
            else
            {
                return new BsonDocument[]
                {
                    new BsonDocument("$match",
                    new BsonDocument
                        {
                            { "WeightUnit", unit },
                            { "TransportMode", transportMode }
                        }),
                    new BsonDocument("$group",
                    new BsonDocument
                        {
                            { "_id",
                    new BsonDocument
                            {
                                { "Year", "$Year" },
                                { "Month", "$Month" },
                                { "Container", "$ContainerMode" }
                            } },
                            { "TotalPerMonth",
                    new BsonDocument("$sum", "$TotalWeight") },
                            { "Unit",
                    new BsonDocument("$first", "$WeightUnit") }
                        }),
                    new BsonDocument("$sort",
                    new BsonDocument
                        {
                            { "_id.Container", 1 },
                            { "_id.Month", 1 }
                        })
                };
            }
        }

        private BsonDocument[] ContainerContext(bool isVolume,string unit, string transportMode)
        {
            if (isVolume)
            {
                return new BsonDocument[] {
                new BsonDocument("$match",
                    new BsonDocument
                    {
                            { "VolumeUnit", unit },
                            { "TransportMode", transportMode }
                        }),
                new BsonDocument("$match",
                new BsonDocument
                    {
                        { "VolumeUnit", "M3" },
                        { "TransportMode", "SEA" }
                    }),
                new BsonDocument("$match",
                new BsonDocument("$or",
                new BsonArray
                        {

                            new BsonDocument
                            {
                                { "TransportMode", "SEA" },
                                { "ContainerMode",
                            new BsonDocument("$in",
                            new BsonArray
                                    {
                                        "FCL",
                                        "LCL"
                                    }) }
                            },
                            new BsonDocument
                            {
                                { "TransportMode", "AIR" },
                                { "ContainerMode", "LSE" }
                            },
                            new BsonDocument
                            {
                                { "TransportMode", "ROA" },
                                { "ContainerMode",
                            new BsonDocument("$in",
                            new BsonArray
                                    {
                                        "FCL",
                                        "LCL",
                                        "FTL"
                                    }) }
                            },
                            new BsonDocument
                            {
                                { "TransportMode", "RAI" },
                                { "ContainerMode",
                            new BsonDocument("$in",
                            new BsonArray
                                    {
                                        "FCL",
                                        "LCL"
                                    }) }
                            },
                            new BsonDocument
                            {
                                { "TransportMode", "COU" },
                                { "ContainerMode",
                            new BsonDocument("$in",
                            new BsonArray
                                    {
                                        "COU"
                                    }) }
                            }
                        })),
                new BsonDocument("$group",
                new BsonDocument
                    {
                        { "_id", "$ContainerMode" },
                        { "TotalPerMode",
                new BsonDocument("$sum", "$TotalVolume") },
                        { "Unit",
                new BsonDocument("$first", "$VolumeUnit") }
                })
            };
            }
            else
            {
                return new BsonDocument[] {
                new BsonDocument("$match",
                    new BsonDocument
                    {
                            { "WeightUnit", unit },
                            { "TransportMode", transportMode }
                        }),
                new BsonDocument("$group",
                new BsonDocument
                    {
                        { "_id", "$ContainerMode" },
                        { "TotalPerMode",
                new BsonDocument("$sum", "$TotalWeight") },
                        { "Unit",
                new BsonDocument("$first", "$WeightUnit") }
                })
            };
            }
            
        }
        private BsonDocument[] GetVolumeContext(bool isVolume, string unit)
        {
            if(isVolume)
            {
                return new BsonDocument[]
                {
                    new BsonDocument("$match",
                    new BsonDocument("VolumeUnit", unit)),
                    new BsonDocument("$group",
                    new BsonDocument
                        {
                            { "_id", "$TransportMode" },
                            { "ContainerMode",
                            new BsonDocument("$first", "$ContainerMode") },
                            { "Total",
                    new BsonDocument("$sum", "$TotalVolume") },
                            { "Unit",
                    new BsonDocument("$first", "$VolumeUnit") }
                        }),
                    
                    new BsonDocument("$match",
                    new BsonDocument("$or",
                    new BsonArray
                            {
                                new BsonDocument
                                {
                                    { "_id", "SEA" },
                                    { "ContainerMode",
                                new BsonDocument("$in",
                                new BsonArray
                                        {
                                            "FCL",
                                            "LCL"
                                        }) }
                                },
                                new BsonDocument
                                {
                                    { "_id", "AIR" },
                                    { "ContainerMode", "LSE" }
                                },
                                new BsonDocument
                                {
                                    { "_id", "ROA" },
                                    { "ContainerMode",
                                new BsonDocument("$in",
                                new BsonArray
                                        {
                                            "FCL",
                                            "LCL",
                                            "FTL"
                                        }) }
                                },
                                new BsonDocument
                                {
                                    { "_id", "RAI" },
                                    { "ContainerMode",
                                new BsonDocument("$in",
                                new BsonArray
                                        {
                                            "FCL",
                                            "LCL"
                                        }) }
                                },
                                new BsonDocument
                                {
                                    { "_id", "COU" },
                                    { "ContainerMode",
                                new BsonDocument("$in",
                                new BsonArray
                                        {
                                            "COU"
                                        }) }
                                }
                            })),
                    new BsonDocument("$group",
                    new BsonDocument
                        {
                            { "_id", BsonNull.Value },
                            { "Total",
                    new BsonDocument("$sum", "$Total") },
                            { "PerTransport",
                    new BsonDocument("$push",
                    new BsonDocument
                                {
                                    { "_id", "$_id" },
                                    { "Total", "$Total" },
                                    { "Unit", "$Unit" }
                                }) }
                        }),
                    new BsonDocument("$addFields",
                    new BsonDocument("PerTransport",
                    new BsonDocument("$map",
                    new BsonDocument
                                {
                                    { "input", "$PerTransport" },
                                    { "as", "transport" },
                                    { "in",
                    new BsonDocument
                                    {
                                        { "_id", "$$transport._id" },
                                        { "Total", "$$transport.Total" },
                                        { "Percentage",
                    new BsonDocument("$multiply",
                    new BsonArray
                                            {
                                                new BsonDocument("$divide",
                                                new BsonArray
                                                    {
                                                        "$$transport.Total",
                                                        "$Total"
                                                    }),
                                                100
                                            }) },
                                        { "Unit", "$$transport.Unit" }
                                    } }
                                }))),
                    new BsonDocument("$project",
                    new BsonDocument
                        {
                            { "_id", 0 },
                            { "Total", 1 },
                            { "Measure",
                    new BsonDocument("$first", "$PerTransport.Unit") },
                            { "PerTransport", 1 }
                        })
                };
            }
            else
            {
                return new BsonDocument[]
                {
                    new BsonDocument("$match",
                    new BsonDocument("WeightUnit", unit)),
                    new BsonDocument("$group",
                    new BsonDocument
                        {
                            { "_id", "$TransportMode" },
                            { "ContainerMode",
                            new BsonDocument("$first", "$ContainerMode") },
                            { "Total",
                    new BsonDocument("$sum", "$TotalWeight") },
                            { "Unit",
                    new BsonDocument("$first", "$WeightUnit") }
                        }),
                    new BsonDocument("$match",
                    new BsonDocument("$or",
                    new BsonArray
                            {
                                new BsonDocument
                                {
                                    { "_id", "SEA" },
                                    { "ContainerMode",
                                new BsonDocument("$in",
                                new BsonArray
                                        {
                                            "FCL",
                                            "LCL"
                                        }) }
                                },
                                new BsonDocument
                                {
                                    { "_id", "AIR" },
                                    { "ContainerMode", "LSE" }
                                },
                                new BsonDocument
                                {
                                    { "_id", "ROA" },
                                    { "ContainerMode",
                                new BsonDocument("$in",
                                new BsonArray
                                        {
                                            "FCL",
                                            "LCL",
                                            "FTL"
                                        }) }
                                },
                                new BsonDocument
                                {
                                    { "_id", "RAI" },
                                    { "ContainerMode",
                                new BsonDocument("$in",
                                new BsonArray
                                        {
                                            "FCL",
                                            "LCL"
                                        }) }
                                },
                                new BsonDocument
                                {
                                    { "_id", "COU" },
                                    { "ContainerMode",
                                new BsonDocument("$in",
                                new BsonArray
                                        {
                                            "COU"
                                        }) }
                                }
                            })),
                    new BsonDocument("$group",
                    new BsonDocument
                        {
                            { "_id", BsonNull.Value },
                            { "Total",
                    new BsonDocument("$sum", "$Total") },
                            { "PerTransport",
                    new BsonDocument("$push",
                    new BsonDocument
                                {
                                    { "_id", "$_id" },
                                    { "Total", "$Total" },
                                    { "Unit", "$Unit" }
                                }) }
                        }),
                    new BsonDocument("$addFields",
                    new BsonDocument("PerTransport",
                    new BsonDocument("$map",
                    new BsonDocument
                                {
                                    { "input", "$PerTransport" },
                                    { "as", "transport" },
                                    { "in",
                    new BsonDocument
                                    {
                                        { "_id", "$$transport._id" },
                                        { "Total", "$$transport.Total" },
                                        { "Percentage",
                    new BsonDocument("$multiply",
                    new BsonArray
                                            {
                                                new BsonDocument("$divide",
                                                new BsonArray
                                                    {
                                                        "$$transport.Total",
                                                        "$Total"
                                                    }),
                                                100
                                            }) },
                                        { "Unit", "$$transport.Unit" }
                                    } }
                                }))),
                    new BsonDocument("$project",
                    new BsonDocument
                        {
                            { "_id", 0 },
                            { "Total", 1 },
                            { "Measure",
                    new BsonDocument("$first", "$PerTransport.Unit") },
                            { "PerTransport", 1 }
                        })
                };
            }
        }

        



        private List<object> ContainerPerTransport(List<object> container, string transport)
        {
            if(transport.ToLower() == "sea")
            {
                container = container.Where(c =>
                    (c as dynamic).ContainerMode == "FCL" || (c as dynamic).ContainerMode == "LCL")
                    .ToList();
            }
            if(transport.ToLower() == "air")
            {
                container = container.Where(c =>
                    (c as dynamic).ContainerMode == "LSE")
                    .ToList();
            }
            if(transport.ToLower() == "roa")
            {
                container = container.Where(c =>
                    (c as dynamic).ContainerMode == "FCL" || (c as dynamic).ContainerMode == "LCL" || (c as dynamic).ContainerMode == "FTL")
                    .ToList();
            }
            if (transport.ToLower() == "rai")
            {
                container = container.Where(c =>
                    (c as dynamic).ContainerMode == "FCL" || (c as dynamic).ContainerMode == "LCL")
                    .ToList();
            }
            if (transport.ToLower() == "cou")
            {
                container = container.Where(c =>
                    (c as dynamic).ContainerMode == "FCL")
                    .ToList();
            }
            return container;
        }

        private List<object> GetRangeOfMonth(List<object> volumeList, string transport, string startDate, string endDate)
        {
            DateTime start = DateTime.Parse(startDate);
            DateTime end = DateTime.Parse(endDate);

            var result = new List<object>();

            var monthNames = new[] { "JAN", "FEB", "MAR", "APR", "MAY", "JUN", "JUL", "AUG", "SEP", "OCT", "NOV", "DEC" };

            List<string> allowedContainers = new List<string>();
            switch (transport.ToLower())
            {
                case "sea":
                    allowedContainers = new List<string> { "FCL", "LCL" };
                    break;
                case "air":
                    allowedContainers = new List<string> { "LSE" };
                    break;
                case "roa":
                    allowedContainers = new List<string> { "FCL", "LCL", "FTL" };
                    break;
                case "rai":
                    allowedContainers = new List<string> { "FCL", "LCL" };
                    break;
                case "cou":
                    allowedContainers = new List<string> { "FCL", "LCL", "FTL", "LSE" }; 
                    break;
            }

            for (var currentDate = new DateTime(start.Year, start.Month, 1);
            currentDate <= end;
            currentDate = currentDate.AddMonths(1)) 
            {
                foreach (var container in allowedContainers)
                {
                    var matchingVolume = volumeList.FirstOrDefault(v =>
                        ((dynamic)v).Date.Year == currentDate.Year &&
                        ((dynamic)v).Date.Month == currentDate.Month &&
                        ((dynamic)v).Container == container);

                    if (matchingVolume == null)
                    {
                        matchingVolume = new
                        {
                            Date = new
                            {
                                Year = currentDate.Year,
                                Month = currentDate.Month
                            },
                            Total = 0,
                            Measure = "M3",
                            Container = container
                        };
                    }
                    else if (transport.ToLower() == "cou")
                    {
                        ((dynamic)matchingVolume).Container = "Courier";
                    }

                    var monthAbbreviation = monthNames[currentDate.Month - 1];

                    var updatedVolume = new
                    {
                        Date = new
                        {
                            Year = currentDate.Year,
                            Month = monthAbbreviation
                        },
                        Total = ((dynamic)matchingVolume).Total,
                        Measure = ((dynamic)matchingVolume).Measure,
                        Container = ((dynamic)matchingVolume).Container
                    };

                    result.Add(updatedVolume);
                }
            }


            result = result
                .OrderBy(v => ((dynamic)v).Container)    
                .ThenBy(v => ((dynamic)v).Date.Year)       
                .ThenBy(v => Array.IndexOf(monthNames, ((dynamic)v).Date.Month)) 
                .ToList();

            return result;
        }



    }
}
