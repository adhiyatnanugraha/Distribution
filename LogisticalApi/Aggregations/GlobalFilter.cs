using CargowiseLibrary.UniversalShipment;
using DocumentFormat.OpenXml.Wordprocessing;
using LogisticalApi.Dtos;
using LogisticalApi.Models.CargowiseData;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;

namespace LogisticalApi.Aggregations
{
    public class GlobalFilter
    {
        public FilterDefinition<CargowiseUniversalShipment> CheckMaxValShipmentCondition(IMongoCollection<CargowiseUniversalShipment> _universalShipmentCollection, FilterDefinitionBuilder<CargowiseUniversalShipment> filterBuilder, string basePath)
        {
            var shipmentPipeline = new[]
            {
                new BsonDocument("$sort", new BsonDocument
                {
                    { "UniversalShipmentData.Shipment." + basePath, -1 }
                }),

                new BsonDocument("$limit", 1)
            };

            var subShipmentPipeline = new[]
            {
                new BsonDocument("$sort", new BsonDocument
                {
                    { "UniversalShipmentData.Shipment.SubShipmentCollection" + basePath, -1 }
                }),

                new BsonDocument("$limit", 1)
            };
            var shipmentFilter = _universalShipmentCollection.Aggregate<BsonDocument>(shipmentPipeline).FirstOrDefault();
            var subShipmentFilter = _universalShipmentCollection.Aggregate<BsonDocument>(subShipmentPipeline).FirstOrDefault();


            return ConditionBuilder(basePath, filterBuilder, shipmentFilter, subShipmentFilter);
        }
        public FilterDefinition<CargowiseUniversalShipment> CheckObjectShipmentEqualCondition(FilterDefinitionBuilder<CargowiseUniversalShipment> filterBuilder, string path, string value)
        {
            var shipmentFilter = filterBuilder.Eq($"UniversalShipmentData.Shipment.{path}", value);
            var subShipmentFilter = filterBuilder.Eq($"UniversalShipmentData.Shipment.SubShipmentCollection.{path}", value);

            return ConditionBuilder(path, filterBuilder, shipmentFilter, subShipmentFilter);
        }
        public FilterDefinition<CargowiseUniversalShipment> CheckObjectShipmentNotEqualCondition(FilterDefinitionBuilder<CargowiseUniversalShipment> filterBuilder, string path, string value)
        {
            var shipmentFilter = filterBuilder.Ne($"UniversalShipmentData.Shipment.{path}", value);
            var subShipmentFilter = filterBuilder.Ne($"UniversalShipmentData.Shipment.SubShipmentCollection.{path}", value);

            return ConditionBuilder(path, filterBuilder, shipmentFilter, subShipmentFilter);
        }
        public FilterDefinition<CargowiseUniversalShipment> CheckObjectShipmentContainCondition(FilterDefinitionBuilder<CargowiseUniversalShipment> filterBuilder, string path, string value)
        {
            var shipmentFilter = filterBuilder.Regex($"UniversalShipmentData.Shipment.{path}", new BsonRegularExpression(value, "i"));
            var subShipmentFilter = filterBuilder.Regex($"UniversalShipmentData.Shipment.SubShipmentCollection.{path}", new BsonRegularExpression(value, "i"));

            return ConditionBuilder(path, filterBuilder, shipmentFilter, subShipmentFilter);
        }
        public FilterDefinition<CargowiseUniversalShipment> CheckBetweenObjectShipmentEqualCondition(FilterDefinitionBuilder<CargowiseUniversalShipment> filterBuilder, string basePath, string firstPath, string secondPath)
        {
            var shipmentFilter = filterBuilder.Eq($"UniversalShipmentData.Shipment.{basePath}.{firstPath}", $"UniversalShipmentData.Shipment.{basePath}.{secondPath}");
            var subShipmentFilter = filterBuilder.Eq($"UniversalShipmentData.Shipment.SubShipmentCollection.{basePath}.{firstPath}", $"UniversalShipmentData.Shipment.SubShipmentCollection.{basePath}.{secondPath}");

            return ConditionBuilder(basePath, filterBuilder, shipmentFilter, subShipmentFilter);
        }
        public FilterDefinition<CargowiseUniversalShipment> CheckBetweenObjectShipmentGreaterThanCondition(FilterDefinitionBuilder<CargowiseUniversalShipment> filterBuilder, string basePath, string firstPath, string secondPath)
        {
            var shipmentFilter = filterBuilder.Gt($"UniversalShipmentData.Shipment.{basePath}.{firstPath}", $"UniversalShipmentData.Shipment.{basePath}.{secondPath}");
            var subShipmentFilter = filterBuilder.Gt($"UniversalShipmentData.Shipment.SubShipmentCollection.{basePath}.{firstPath}", $"UniversalShipmentData.Shipment.SubShipmentCollection.{basePath}.{secondPath}");

            return ConditionBuilder(basePath, filterBuilder, shipmentFilter, subShipmentFilter);
        }
        public FilterDefinition<CargowiseUniversalShipment> CheckBetweenObjectShipmentGreaterThanEqualCondition(FilterDefinitionBuilder<CargowiseUniversalShipment> filterBuilder, string basePath, string firstPath, string secondPath)
        {
            var shipmentFilter = filterBuilder.Gte($"UniversalShipmentData.Shipment.{basePath}.{firstPath}", $"UniversalShipmentData.Shipment.{basePath}.{secondPath}");
            var subShipmentFilter = filterBuilder.Gte($"UniversalShipmentData.Shipment.SubShipmentCollection.{basePath}.{firstPath}", $"UniversalShipmentData.Shipment.SubShipmentCollection.{basePath}.{secondPath}");

            return ConditionBuilder(basePath, filterBuilder, shipmentFilter, subShipmentFilter);
        }
        public FilterDefinition<CargowiseUniversalShipment> CheckBetweenObjectShipmentLessThanCondition(FilterDefinitionBuilder<CargowiseUniversalShipment> filterBuilder, string basePath, string firstPath, string secondPath)
        {
            var shipmentFilter = filterBuilder.Lt($"UniversalShipmentData.Shipment.{basePath}.{firstPath}", $"UniversalShipmentData.Shipment.{basePath}.{secondPath}");
            var subShipmentFilter = filterBuilder.Lt($"UniversalShipmentData.Shipment.SubShipmentCollection.{basePath}.{firstPath}", $"UniversalShipmentData.Shipment.SubShipmentCollection.{basePath}.{secondPath}");

            return ConditionBuilder(basePath, filterBuilder, shipmentFilter, subShipmentFilter);
        }

        public FilterDefinition<CargowiseUniversalShipment> CheckBetweenObjectShipmentLessThanEqualCondition(FilterDefinitionBuilder<CargowiseUniversalShipment> filterBuilder, string basePath, string firstPath, string secondPath)
        {
            var shipmentFilter = filterBuilder.Lte($"UniversalShipmentData.Shipment.{basePath}.{firstPath}", $"UniversalShipmentData.Shipment.{basePath}.{secondPath}");
            var subShipmentFilter = filterBuilder.Lte($"UniversalShipmentData.Shipment.SubShipmentCollection.{basePath}.{firstPath}", $"UniversalShipmentData.Shipment.SubShipmentCollection.{basePath}.{secondPath}");

            return ConditionBuilder(basePath, filterBuilder, shipmentFilter, subShipmentFilter);
        }

        public FilterDefinition<CargowiseUniversalShipment> ApplyVolumeFilter(FilterDefinitionBuilder<CargowiseUniversalShipment> filterBuilder, FilterDefinition<CargowiseUniversalShipment> filter, VolumeFilterDto volumeFilter)
        {
            if (volumeFilter != null)
            {
                if (!string.IsNullOrEmpty(volumeFilter.ShipmentDateBy))
                {
                    var startDate = new DateTime(DateTime.Parse(volumeFilter.StartDate).Year, DateTime.Parse(volumeFilter.StartDate).Month, 1);
                    var endDate = new DateTime(DateTime.Parse(volumeFilter.EndDate).Year, DateTime.Parse(volumeFilter.EndDate).Month, DateTime.DaysInMonth(DateTime.Parse(volumeFilter.EndDate).Year, DateTime.Parse(volumeFilter.EndDate).Month));
                    string startDateStr = startDate.ToString("yyyy-MM-ddTHH:mm:ss");
                    string endDateStr = endDate.ToString("yyyy-MM-ddTHH:mm:ss");

                    if (volumeFilter.ShipmentDateBy.ToLower() == "eta") filter &= CreateDateFilter(filterBuilder, startDateStr, endDateStr, true, DateType.Arrival);
                    if (volumeFilter.ShipmentDateBy.ToLower() == "etd") filter &= CreateDateFilter(filterBuilder, startDateStr, endDateStr, true, DateType.Departure);
                }
                if (!string.IsNullOrEmpty(volumeFilter.MeasureCategory))
                {
                    if (volumeFilter.MeasureCategory.ToLower() == "volume")
                    {
                        filter &= CheckObjectShipmentEqualCondition(filterBuilder, "TotalVolumeUnit.Code", volumeFilter.UnitMeasure.ToUpper());
                    }
                    if (volumeFilter.MeasureCategory.ToLower() == "weight")
                    {
                        filter &= CheckObjectShipmentEqualCondition(filterBuilder, "TotalWeightUnit.Code", volumeFilter.UnitMeasure.ToUpper());
                    }
                }
            }
            return filter;
        }

        public FilterDefinition<CargowiseUniversalShipment> ApplyDashboardFilter(FilterDefinitionBuilder<CargowiseUniversalShipment> filterBuilder, FilterDefinition<CargowiseUniversalShipment> filter, DashboardFilterDto dashboardFilter)
        {
            if (dashboardFilter != null)
            {

                if (!string.IsNullOrEmpty(dashboardFilter.TransportModeCode))
                {
                    var transportFilter = CheckObjectShipmentEqualCondition(filterBuilder, "TransportMode.Code", dashboardFilter.TransportModeCode.ToUpper());

                    filter &= transportFilter;


                }
                if (!string.IsNullOrEmpty(dashboardFilter.ShipmentDateBy))
                {
                    var startDate = new DateTime(DateTime.Parse(dashboardFilter.StartMonth).Year, DateTime.Parse(dashboardFilter.StartMonth).Month, 1);
                    var endDate = new DateTime(DateTime.Parse(dashboardFilter.EndMonth).Year, DateTime.Parse(dashboardFilter.EndMonth).Month, DateTime.DaysInMonth(DateTime.Parse(dashboardFilter.EndMonth).Year, DateTime.Parse(dashboardFilter.EndMonth).Month));
                    string startDateStr = startDate.ToString("yyyy-MM-ddTHH:mm:ss");
                    string endDateStr = endDate.ToString("yyyy-MM-ddTHH:mm:ss");

                    if (dashboardFilter.ShipmentDateBy.ToLower() == "eta") filter &= CreateDateFilter(filterBuilder, startDateStr, endDateStr, true, DateType.Arrival);
                    if (dashboardFilter.ShipmentDateBy.ToLower() == "etd") filter &= CreateDateFilter(filterBuilder, startDateStr, endDateStr, true, DateType.Departure);
                }
            }
            return filter;
        }

        public BsonDocument[] ApplyFilter(DashboardFilterDto? dashboardFilter = null, VolumeFilterDto? volumeFilter = null)
        {
            var pipeline = new List<BsonDocument>();
            if (dashboardFilter != null)
            {
                if (!string.IsNullOrEmpty(dashboardFilter?.TransportModeCode))
                {
                    pipeline.AddRange(new List<BsonDocument>
                    {
                        new BsonDocument("$match",
                        new BsonDocument("Shipment.TransportMode.Code", dashboardFilter.TransportModeCode.ToUpper()))
                    });
                }
                if (!string.IsNullOrEmpty(dashboardFilter?.ShipmentDateBy))
                {
                    var startDate = new DateTime(DateTime.Parse(dashboardFilter.StartMonth).Year, DateTime.Parse(dashboardFilter.StartMonth).Month, 1);
                    var endDate = new DateTime(DateTime.Parse(dashboardFilter.EndMonth).Year, DateTime.Parse(dashboardFilter.EndMonth).Month, DateTime.DaysInMonth(DateTime.Parse(dashboardFilter.EndMonth).Year, DateTime.Parse(dashboardFilter.EndMonth).Month));
                    string startDateStr = startDate.ToString("yyyy-MM-ddTHH:mm:ss");
                    string endDateStr = endDate.ToString("yyyy-MM-ddTHH:mm:ss");

                    var shipmentDateTypeMapping = new Dictionary<string, int>
                    {
                        { "eta", (int)DateType.Arrival },
                        { "etd", (int)DateType.Departure }
                    };

                    if (!shipmentDateTypeMapping.TryGetValue(dashboardFilter.ShipmentDateBy.ToLower(), out int shipmentDateType))
                    {
                        throw new ArgumentException($"Invalid ShipmentDateBy: {dashboardFilter.ShipmentDateBy}");
                    }

                    pipeline.AddRange(new List<BsonDocument>
                    {
                        new BsonDocument("$match",
                            new BsonDocument("Shipment.DateCollection",
                                new BsonDocument("$elemMatch",
                                    new BsonDocument
                                    {
                                        { "IsEstimate", true },
                                        { "Type", shipmentDateType },  
                                        { "Value",
                                            new BsonDocument
                                            {
                                                { "$gte", startDateStr },
                                                { "$lte", endDateStr }
                                            }
                                        }
                                    }
                                )
                            )
                        )
                    });
                }
            }
            else if(volumeFilter != null)
            {
                if (!string.IsNullOrEmpty(volumeFilter?.ShipmentDateBy))
                {
                    var startDate = new DateTime(DateTime.Parse(volumeFilter.StartDate).Year, DateTime.Parse(volumeFilter.StartDate).Month, 1);
                    var endDate = new DateTime(DateTime.Parse(volumeFilter.EndDate).Year, DateTime.Parse(volumeFilter.EndDate).Month, DateTime.DaysInMonth(DateTime.Parse(volumeFilter.EndDate).Year, DateTime.Parse(volumeFilter.EndDate).Month));
                    string startDateStr = startDate.ToString("yyyy-MM-ddTHH:mm:ss");
                    string endDateStr = endDate.ToString("yyyy-MM-ddTHH:mm:ss");

                    var shipmentDateTypeMapping = new Dictionary<string, int>
                    {
                        { "eta", (int)DateType.Arrival },
                        { "etd", (int)DateType.Departure }
                    };

                    if (!shipmentDateTypeMapping.TryGetValue(volumeFilter.ShipmentDateBy.ToLower(), out int shipmentDateType))
                    {
                        throw new ArgumentException($"Invalid ShipmentDateBy: {volumeFilter.ShipmentDateBy}");
                    }

                    pipeline.AddRange(new List<BsonDocument>
                    {
                        new BsonDocument("$match",
                            new BsonDocument("Shipment.DateCollection",
                                new BsonDocument("$elemMatch",
                                    new BsonDocument
                                    {
                                        { "IsEstimate", true },
                                        { "Type", shipmentDateType },
                                        { "Value",
                                            new BsonDocument
                                            {
                                                { "$gte", startDateStr },
                                                { "$lte", endDateStr }
                                            }
                                        }
                                    }
                                )
                            )
                        )
                    });
                }
                if(volumeFilter?.MeasureCategory != null)
                {
                    if (volumeFilter.MeasureCategory.ToLower() is "volume" or "weight")
                    {
                        var field = volumeFilter.MeasureCategory.ToLower() == "volume"
                            ? "Shipment.TotalVolumeUnit.Code"
                            : "Shipment.TotalWeightUnit.Code";

                        pipeline.Add(new BsonDocument("$match",
                            new BsonDocument(field, volumeFilter.UnitMeasure.ToUpper())));
                    }

                }
            }
            return pipeline.ToArray();
        }

        public FilterDefinition<CargowiseUniversalShipment> ApplyPerformanceFilter(FilterDefinitionBuilder<CargowiseUniversalShipment> filterBuilder, FilterDefinition<CargowiseUniversalShipment> filter, PerformanceFilterDto performanceFilter)
        {
            if (performanceFilter != null)
            {
                if (!string.IsNullOrEmpty(performanceFilter.ShipmentDateBy))
                {
                    var startDate = new DateTime(DateTime.Parse(performanceFilter.StartDate).Year, DateTime.Parse(performanceFilter.StartDate).Month, 1);
                    var endDate = new DateTime(DateTime.Parse(performanceFilter.EndDate).Year, DateTime.Parse(performanceFilter.EndDate).Month, DateTime.DaysInMonth(DateTime.Parse(performanceFilter.EndDate).Year, DateTime.Parse(performanceFilter.EndDate).Month));
                    string startDateStr = startDate.ToString("yyyy-MM-ddTHH:mm:ss");
                    string endDateStr = endDate.ToString("yyyy-MM-ddTHH:mm:ss");

                    if (performanceFilter.ShipmentDateBy.ToLower() == "eta") filter &= CreateDateFilter(filterBuilder, startDateStr, endDateStr, true, DateType.Arrival);
                    if (performanceFilter.ShipmentDateBy.ToLower() == "etd") filter &= CreateDateFilter(filterBuilder, startDateStr, endDateStr, true, DateType.Departure);
                }
            }
            return filter;
        }

        public FilterDefinition<CargowiseUniversalShipment> ApplyControlTowerFilter(FilterDefinitionBuilder<CargowiseUniversalShipment> filterBuilder, FilterDefinition<CargowiseUniversalShipment> filter, ControlTowerFilterDto controlTowerFilter)
        {
            if (controlTowerFilter != null)
            {
                if (string.IsNullOrEmpty(controlTowerFilter.TransportMode))
                {
                    filter &= CheckObjectShipmentEqualCondition(filterBuilder, "TransportMode", controlTowerFilter.TransportMode);
                }
                if (string.IsNullOrEmpty(controlTowerFilter.ContainerMode))
                {
                    filter &= CheckObjectShipmentEqualCondition(filterBuilder, "ContainerMode", controlTowerFilter.ContainerMode);
                }
                if (string.IsNullOrEmpty(controlTowerFilter.Company))
                {
                    filter &= CheckObjectShipmentEqualCondition(filterBuilder, "DataContext.Company.Name", controlTowerFilter.Company);
                }
            }
            return filter;
        }

        public FilterDefinition<CargowiseUniversalShipment> CreateDateFilter(FilterDefinitionBuilder<CargowiseUniversalShipment> _filterBuilder, string startDateStr, string endDateStr, bool isEstimate, DateType dateType)
        {
            var shipmentDateFilter = _filterBuilder.ElemMatch<Date>(
                                "UniversalShipmentData.Shipment.DateCollection",
                                Builders<Date>.Filter.And(
                Builders<Date>.Filter.Eq(d => d.IsEstimate, isEstimate),
                Builders<Date>.Filter.Eq(d => d.Type, dateType),
                Builders<Date>.Filter.Gte(d => d.Value, startDateStr),
                Builders<Date>.Filter.Lte(d => d.Value, endDateStr)

                        ));
            var subShipmentDateFilter = _filterBuilder.ElemMatch<Date>(
                    "UniversalShipmentData.Shipment.SubShipmentCollection.DateCollection",
                    Builders<Date>.Filter.And(
                Builders<Date>.Filter.Eq(d => d.IsEstimate, isEstimate),
                Builders<Date>.Filter.Eq(d => d.Type, dateType),
                Builders<Date>.Filter.Gte(d => d.Value, startDateStr),
                Builders<Date>.Filter.Lte(d => d.Value, endDateStr)

            ));

            return ConditionBuilder(
                                "DateCollection",
                                _filterBuilder,
                                shipmentDateFilter,
                                subShipmentDateFilter
                            );
        }

        private FilterDefinition<CargowiseUniversalShipment> CheckSubShipmentObjectEmptyCondition(FilterDefinitionBuilder<CargowiseUniversalShipment> filterBuilder, string path)
        {
            return filterBuilder.Or(
                filterBuilder.Eq($"UniversalShipmentData.Shipment.SubShipmentCollection.{path}", BsonNull.Value),
                filterBuilder.Exists($"UniversalShipmentData.Shipment.SubShipmentCollection.{path}", false)
            );
        }

        private FilterDefinition<CargowiseUniversalShipment> ConditionBuilder(string path, FilterDefinitionBuilder<CargowiseUniversalShipment> filterBuilder, FilterDefinition<CargowiseUniversalShipment> shipmentFilter, FilterDefinition<CargowiseUniversalShipment> subShipmentFilter)
        {
            var subShipmentObjectEmptyCondition = CheckSubShipmentObjectEmptyCondition(filterBuilder, path);
            return filterBuilder.Or(
                            filterBuilder.And(subShipmentObjectEmptyCondition, shipmentFilter),
                            filterBuilder.And(
                                filterBuilder.Not(subShipmentObjectEmptyCondition),
                                subShipmentFilter)
                        );
        }

        public BsonDocument[] SubShipmentCondition(string orgName)
        {
            return new BsonDocument[]
            {
                new BsonDocument("$match",
                new BsonDocument("$or",
                new BsonArray
                        {
                            new BsonDocument("UniversalShipmentData.Shipment.DataContext.Company.Name", orgName),
                            new BsonDocument("$or",
                            new BsonArray
                                {
                                    new BsonDocument("UniversalShipmentData.Shipment.OrganizationAddressCollection",
                                    new BsonDocument("$elemMatch",
                                    new BsonDocument
                                            {
                                                { "AddressType",
                                    new BsonDocument("$in",
                                    new BsonArray
                                                    {
                                                        "SendersLocalClient",
                                                        "SendingForwarderAddress",
                                                        "ReceivingForwarderAddress",
                                                        "SenderOverseasAgent",
                                                        "DeliveryAgent"
                                                    }) },
                                                { "CompanyName", orgName }
                                            })),
                                    new BsonDocument("UniversalShipmentData.Shipment.SubShipmentCollection",
                                    new BsonDocument("$elemMatch",
                                    new BsonDocument("OrganizationAddressCollection",
                                    new BsonDocument("$elemMatch",
                                    new BsonDocument
                                                    {
                                                        { "AddressType",
                                    new BsonDocument("$in",
                                    new BsonArray
                                                            {
                                                                "SendersLocalClient",
                                                                "SendingForwarderAddress",
                                                                "ReceivingForwarderAddress",
                                                                "SenderOverseasAgent",
                                                                "DeliveryAgent"
                                                            }) },
                                                        { "CompanyName", orgName }
                                                    }))))
                                })
                        })),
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
                                        })) }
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
                                { "then", "$matchingSubShipments" },
                                { "else", "$UniversalShipmentData.Shipment" }
                            }))),
                new BsonDocument("$unwind",
                new BsonDocument("path", "$Shipment"))
                
            };
        }

        public BsonDocument[] BookingSubShipmentCondition(FilterDefinition<CargowiseBookingShipment> filterDefinition)
        {
            return new BsonDocument[]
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
                                { "then", "$matchingSubShipments" },
                                { "else", "$UniversalShipmentData.Shipment" }
                            })))
            };
        }

        public BsonDocument[] PaginationAggregation(int pageNumber, int pageSize)
        {
            return new BsonDocument[]
            {
                new BsonDocument("$skip", (pageNumber - 1) * pageSize),
                new BsonDocument("$limit", pageSize),
            };
        }
        public BsonDocument[] DataViewCondition (string orgName)
        {
            return new BsonDocument[]
            {
                new BsonDocument("$match",
                new BsonDocument("$or",
                new BsonArray
                {
                    new BsonDocument("UniversalShipmentData.Shipment.DataContext.Company.Name", orgName),
                    new BsonDocument("$and",
                    new BsonArray
                        {
                            new BsonDocument("Shipment.OrganizationAddressCollection.AddressType", "SendersLocalClient"),
                            new BsonDocument("Shipment.OrganizationAddressCollection.CompanyName", orgName)
                        }),
                    new BsonDocument("$and",
                    new BsonArray
                        {
                            new BsonDocument("Shipment.OrganizationAddressCollection.AddressType", "SendingForwarderAddress"),
                            new BsonDocument("Shipment.OrganizationAddressCollection.CompanyName", orgName)
                        }),
                    new BsonDocument("$and",
                    new BsonArray
                        {
                            new BsonDocument("Shipment.OrganizationAddressCollection.AddressType", "ReceivingForwarderAddress"),
                            new BsonDocument("Shipment.OrganizationAddressCollection.CompanyName", orgName)
                        }),
                    new BsonDocument("$and",
                    new BsonArray
                        {
                            new BsonDocument("Shipment.OrganizationAddressCollection.AddressType", "SenderOverseasAgent"),
                            new BsonDocument("Shipment.OrganizationAddressCollection.CompanyName", orgName)
                        }),
                    new BsonDocument("$and",
                    new BsonArray
                        {
                            new BsonDocument("Shipment.OrganizationAddressCollection.AddressType", "DeliveryAgent"),
                            new BsonDocument("Shipment.OrganizationAddressCollection.CompanyName", orgName)
                        })
                }))
            };
        }

        public BsonDocument[] SortByDate(DateType dateType)
        {
            return new BsonDocument[]
            {
                new BsonDocument("$addFields", new BsonDocument("refDate",
                    new BsonDocument("$let", new BsonDocument
                    {
                        { "vars", new BsonDocument("match", new BsonDocument("$first", new BsonDocument("$filter", new BsonDocument
                        {
                            { "input", "$Shipment.DateCollection" },
                            { "as", "item" },
                            { "cond", new BsonDocument("$eq", new BsonArray { "$$item.Type", dateType }) }
                        }))) },
                        { "in", "$$match.Value" }
                    }))
                ),
                new BsonDocument("$sort", new BsonDocument { { "refDate", -1 }, { "DataSourceShipmentKey", -1 } })
            };
        }
    }
}
