using CargowiseLibrary.UniversalShipment;
using LogisticalApi.Dtos;
using LogisticalApi.Models.CargowiseData;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;
using DocumentFormat.OpenXml.Office2013.Excel;
using System.Security.AccessControl;
using System.Collections.Generic;
using LogisticalApi.Models;
using DocumentFormat.OpenXml.Bibliography;
using System.Dynamic;
using Stripe;
using System.Globalization;

namespace LogisticalApi.Helpers
{
    public class SubShipmentChecker
    {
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

        public async Task<MilestoneDateDifferenceDto> CountMilestoneDateDifferenceCondition(
            FilterDefinition<CargowiseUniversalShipment> filterDefinition,
            IMongoCollection<CargowiseUniversalShipment> _universalShipmentCollection
        )
        {
            MilestoneDateDifferenceDto data = new MilestoneDateDifferenceDto();
            BsonDocument[] pipeline;

            try
            {
                var serializer = BsonSerializer.SerializerRegistry.GetSerializer<CargowiseUniversalShipment>();
                var matchStage = filterDefinition.Render(serializer, BsonSerializer.SerializerRegistry);
                pipeline = new BsonDocument[]
                {
                    new BsonDocument("$match", matchStage),
                    MatchMilestoneCondition("Arrival at Final Discharge Port"),
                    AddFilteredMilestoneDateFilter(),
                    new BsonDocument("$unwind", "$ArvCondition"),
                    AddDelayedDifferences(),
                    GroupByTotal()
                };

                if (pipeline != null && pipeline.Length > 0)
                {
                    var result = await _universalShipmentCollection.AggregateAsync<BsonDocument>(pipeline);

                    await result.ForEachAsync(doc =>
                    {
                        var totalShipment = doc.GetValue("totalShipment", 0).ToInt32();
                        var totalDelayed = doc.GetValue("totalDelayed", 0).ToInt32();
                        var onTime = doc.GetValue("onTime", 0).ToInt32();
                        var oneTwoDays = doc.GetValue("oneTwoDays", 0).ToInt32();
                        var threeSevenDays = doc.GetValue("threeSevenDays", 0).ToInt32();
                        var sevenFourteenDays = doc.GetValue("sevenFourteenDays", 0).ToInt32();
                        var fourteenThirtyOneDays = doc.GetValue("fourteenThirtyOneDays", 0).ToInt32();
                        var moreThanAMonth = doc.GetValue("moreThanAMonth", 0).ToInt32();

                        data.TotalShipment = totalShipment;
                        data.TotalDelayed = totalDelayed;

                        data.OnTime.Value = onTime;
                        data.OnTime.Persentage = onTime * 100m / totalShipment;

                        data.OneTwoDays.Value = oneTwoDays;
                        data.OneTwoDays.Persentage = oneTwoDays * 100m / totalShipment;

                        data.ThreeSevenDays.Value = threeSevenDays;
                        data.ThreeSevenDays.Persentage = threeSevenDays * 100m / totalShipment;

                        data.SevenFourteenDays.Value = sevenFourteenDays;
                        data.SevenFourteenDays.Persentage = sevenFourteenDays * 100m / totalShipment;

                        data.FourteenThirtyOneDays.Value = fourteenThirtyOneDays;
                        data.FourteenThirtyOneDays.Persentage = fourteenThirtyOneDays * 100m / totalShipment;

                        data.MorethanAMonth.Value = moreThanAMonth;
                        data.MorethanAMonth.Persentage = moreThanAMonth * 100m / totalShipment;
                    });
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("An error occurred while counting milestone date differences.", ex);
            }

            return data;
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
                pipeline = new BsonDocument[]
                {
                    new BsonDocument("$match", matchStage),
                    MatchMilestoneCondition("Arrival at Final Discharge Port"),
                    AddFilteredMilestoneDateFilter(condition),
                    PortGrouping(),
                    new BsonDocument("$unwind", "$Ports"),
                    GroupCount("Ports"),
                    ProjectTotalPortCount()
                };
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

        public async Task<List<object>> CountShipmentTransitTime(
            FilterDefinition<CargowiseUniversalShipment> filterDefinition,
            IMongoCollection<CargowiseUniversalShipment> _universalShipmentCollection
        )
        {
            BsonDocument[] pipeline;
            List<object> transit = new List<object>();
            try
            {
                var serializer = BsonSerializer.SerializerRegistry.GetSerializer<CargowiseUniversalShipment>();
                var matchStage = filterDefinition.Render(serializer, BsonSerializer.SerializerRegistry);
                pipeline = new BsonDocument[]
                {
                    new BsonDocument("$match", matchStage),
                    MatchMilestoneCondition("Arrival at Final Discharge Port"),
                    MatchMilestoneCondition("Departure from First Load Port"),
                    new BsonDocument("$project", new BsonDocument
                    {
                        { "Milestones", new BsonDocument
                            {
                                { "Dep", new BsonDocument("$arrayElemAt", new BsonArray
                                    {
                                        new BsonDocument("$filter", new BsonDocument
                                        {
                                            { "input", "$UniversalShipmentData.Shipment.MilestoneCollection" },
                                            { "as", "item" },
                                            { "cond", new BsonDocument("$eq", new BsonArray
                                                {
                                                    "$$item.Description",
                                                    "Departure from First Load Port"
                                                })
                                            }
                                        }),
                                        0
                                    })
                                },
                                { "Arv", new BsonDocument("$arrayElemAt", new BsonArray
                                    {
                                        new BsonDocument("$filter", new BsonDocument
                                        {
                                            { "input", "$UniversalShipmentData.Shipment.MilestoneCollection" },
                                            { "as", "item" },
                                            { "cond", new BsonDocument("$eq", new BsonArray
                                                {
                                                    "$$item.Description",
                                                    "Arrival at Final Discharge Port"
                                                })
                                            }
                                        }),
                                        -1
                                    })
                                }
                            }
                        }
                    }),
                    new BsonDocument("$match", new BsonDocument
                    {
                        { "Milestones.Dep.ActualDate", new BsonDocument("$ne", "") },
                        { "Milestones.Dep.EstimatedDate", new BsonDocument("$ne", "") },
                        { "Milestones.Arv.ActualDate", new BsonDocument("$ne", "") },
                        { "Milestones.Arv.EstimatedDate", new BsonDocument("$ne", "") }
                    }),
                    new BsonDocument("$project", new BsonDocument
                    {
                        { "PlannedTransitTime", new BsonDocument("$dateDiff", new BsonDocument
                            {
                                { "startDate", new BsonDocument("$dateFromString", new BsonDocument("dateString", "$Milestones.Dep.EstimatedDate")) },
                                { "endDate", new BsonDocument("$dateFromString", new BsonDocument("dateString", "$Milestones.Arv.EstimatedDate")) },
                                { "unit", "day" }
                            })
                        },
                        { "ActualTransitTime", new BsonDocument("$dateDiff", new BsonDocument
                            {
                                { "startDate", new BsonDocument("$dateFromString", new BsonDocument("dateString", "$Milestones.Dep.ActualDate")) },
                                { "endDate", new BsonDocument("$dateFromString", new BsonDocument("dateString", "$Milestones.Arv.ActualDate")) },
                                { "unit", "day" }
                            })
                        }
                    }),
                    new BsonDocument("$group", new BsonDocument
                    {
                        { "_id", BsonNull.Value }, // Grouping all documents together
                        { "totalPlanned", new BsonDocument("$sum", "$PlannedTransitTime") },
                        { "totalActual", new BsonDocument("$sum", "$ActualTransitTime") },
                        { "averagePlanned", new BsonDocument("$avg", "$PlannedTransitTime") },
                        { "averageActual", new BsonDocument("$avg", "$ActualTransitTime") }
                    })
                };
                if (pipeline != null && pipeline.Length > 0)
                {
                    var result = await _universalShipmentCollection.AggregateAsync<BsonDocument>(pipeline);

                    await result.ForEachAsync(doc =>
                    {
                        var transitCountResult = new
                        {
                            TotalPlaned = doc.GetValue("totalPlanned", 0).AsInt64,
                            TotalActual = doc.GetValue("totalActual", 0).AsInt64,
                            AvgPlanned = doc.GetValue("averagePlanned", 0).AsDouble,
                            AvgActual = doc.GetValue("averageActual", 0).AsDouble

                        };
                        transit.Add(transitCountResult);
                    });
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("An error occurred while counting ports group.", ex);
            }
            return transit;
        }

        public async Task<List<object>> CountDaysPortsRouteGrouping(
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
                    new BsonDocument("$project",
                    new BsonDocument
                        {
                            { "Milestones",
                    new BsonDocument("$ifNull",
                    new BsonArray
                                {
                                    "$UniversalShipmentData.Shipment.MilestoneCollection",
                                    "$UniversalShipmentData.Shipment.SubShipmentCollection.MilestoneCollection"
                                }) },
                            { "PortOfOrigin",
                    new BsonDocument("$ifNull",
                    new BsonArray
                                {
                                    "$UniversalShipmentData.Shipment.PortOfOrigin.Code",
                                    "$UniversalShipmentData.Shipment.SubShipmentCollection.PortOfOrigin.Code"
                                }) },
                            { "PortOfDestination",
                    new BsonDocument("$ifNull",
                    new BsonArray
                                {
                                    "$UniversalShipmentData.Shipment.PortOfDestination.Code",
                                    "$UniversalShipmentData.Shipment.SubShipmentCollection.PortOfDestination.Code"
                                }) },
                            { "ContainerMode",
                    new BsonDocument("$ifNull",
                    new BsonArray
                                {
                                    "$UniversalShipmentData.Shipment.ContainerMode.Code",
                                    "$UniversalShipmentData.Shipment.SubShipmentCollection.ContainerMode.Code"
                                }) },
                            { "TransportMode",
                    new BsonDocument("$ifNull",
                    new BsonArray
                                {
                                    "$UniversalShipmentData.Shipment.TransportMode.Code",
                                    "$UniversalShipmentData.Shipment.SubShipmentCollection.TransportMode.Code"
                                }) }
                        }),
                    new BsonDocument("$addFields",
                    new BsonDocument
                        {
                            { "TransitDuration",
                    new BsonDocument("$let",
                    new BsonDocument
                                {
                                    { "vars",
                    new BsonDocument
                                    {
                                        { "dep",
                    new BsonDocument("$arrayElemAt",
                    new BsonArray
                                            {
                                                new BsonDocument("$filter",
                                                new BsonDocument
                                                    {
                                                        { "input", "$Milestones" },
                                                        { "as", "milestone" },
                                                        { "cond",
                                                new BsonDocument("$eq",
                                                new BsonArray
                                                            {
                                                                "$$milestone.EventCode",
                                                                "DEP"
                                                            }) }
                                                    }),
                                                0
                                            }) },
                                        { "arv",
                    new BsonDocument("$arrayElemAt",
                    new BsonArray
                                            {
                                                new BsonDocument("$filter",
                                                new BsonDocument
                                                    {
                                                        { "input", "$Milestones" },
                                                        { "as", "milestone" },
                                                        { "cond",
                                                new BsonDocument("$eq",
                                                new BsonArray
                                                            {
                                                                "$$milestone.EventCode",
                                                                "ARV"
                                                            }) }
                                                    }),
                                                0
                                            }) }
                                    } },
                                    { "in",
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
                                                            "$$dep.ActualDate",
                                                            BsonNull.Value
                                                        }),
                                                    new BsonDocument("$ne",
                                                    new BsonArray
                                                        {
                                                            "$$dep.ActualDate",
                                                            ""
                                                        }),
                                                    new BsonDocument("$ne",
                                                    new BsonArray
                                                        {
                                                            "$$arv.ActualDate",
                                                            BsonNull.Value
                                                        }),
                                                    new BsonDocument("$ne",
                                                    new BsonArray
                                                        {
                                                            "$$arv.ActualDate",
                                                            ""
                                                        })
                                                }) },
                                            { "then",
                    new BsonDocument("$round",
                    new BsonArray
                                                {
                                                    new BsonDocument("$divide",
                                                    new BsonArray
                                                        {
                                                            new BsonDocument("$subtract",
                                                            new BsonArray
                                                                {
                                                                    new BsonDocument("$dateFromString",
                                                                    new BsonDocument("dateString", "$$arv.ActualDate")),
                                                                    new BsonDocument("$dateFromString",
                                                                    new BsonDocument("dateString", "$$dep.ActualDate"))
                                                                }),
                                                            1000 * 60 * 60 * 24
                                                        }),
                                                    0
                                                }) },
                                            { "else", BsonNull.Value }
                                        }) }
                                }) },
                            { "LoadingDuration",
                    new BsonDocument("$let",
                    new BsonDocument
                                {
                                    { "vars",
                    new BsonDocument
                                    {
                                        { "estGin",
                    new BsonDocument("$arrayElemAt",
                    new BsonArray
                                            {
                                                new BsonDocument("$filter",
                                                new BsonDocument
                                                    {
                                                        { "input", "$Milestones" },
                                                        { "as", "milestone" },
                                                        { "cond",
                                                new BsonDocument("$or",
                                                new BsonArray
                                                            {
                                                                new BsonDocument("$eq",
                                                                new BsonArray
                                                                    {
                                                                        "$$milestone.EventCode",
                                                                        "EST"
                                                                    }),
                                                                new BsonDocument("$eq",
                                                                new BsonArray
                                                                    {
                                                                        "$$milestone.EventCode",
                                                                        "GIN"
                                                                    })
                                                            }) }
                                                    }),
                                                0
                                            }) },
                                        { "flo",
                    new BsonDocument("$arrayElemAt",
                    new BsonArray
                                            {
                                                new BsonDocument("$filter",
                                                new BsonDocument
                                                    {
                                                        { "input", "$Milestones" },
                                                        { "as", "milestone" },
                                                        { "cond",
                                                new BsonDocument("$eq",
                                                new BsonArray
                                                            {
                                                                "$$milestone.EventCode",
                                                                "FLO"
                                                            }) }
                                                    }),
                                                0
                                            }) }
                                    } },
                                    { "in",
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
                                                            "$$estGin.ActualDate",
                                                            BsonNull.Value
                                                        }),
                                                    new BsonDocument("$ne",
                                                    new BsonArray
                                                        {
                                                            "$$estGin.ActualDate",
                                                            ""
                                                        }),
                                                    new BsonDocument("$ne",
                                                    new BsonArray
                                                        {
                                                            "$$flo.ActualDate",
                                                            BsonNull.Value
                                                        }),
                                                    new BsonDocument("$ne",
                                                    new BsonArray
                                                        {
                                                            "$$flo.ActualDate",
                                                            ""
                                                        })
                                                }) },
                                            { "then",
                    new BsonDocument("$round",
                    new BsonArray
                                                {
                                                    new BsonDocument("$divide",
                                                    new BsonArray
                                                        {
                                                            new BsonDocument("$subtract",
                                                            new BsonArray
                                                                {
                                                                    new BsonDocument("$dateFromString",
                                                                    new BsonDocument("dateString", "$$flo.ActualDate")),
                                                                    new BsonDocument("$dateFromString",
                                                                    new BsonDocument("dateString", "$$estGin.ActualDate"))
                                                                }),
                                                            1000 * 60 * 60 * 24
                                                        }),
                                                    0
                                                }) },
                                            { "else", BsonNull.Value }
                                        }) }
                                }) },
                            { "DischargeDuration",
                    new BsonDocument("$let",
                    new BsonDocument
                                {
                                    { "vars",
                    new BsonDocument
                                    {
                                        { "fulGou",
                    new BsonDocument("$arrayElemAt",
                    new BsonArray
                                            {
                                                new BsonDocument("$filter",
                                                new BsonDocument
                                                    {
                                                        { "input", "$Milestones" },
                                                        { "as", "milestone" },
                                                        { "cond",
                                                new BsonDocument("$or",
                                                new BsonArray
                                                            {
                                                                new BsonDocument("$eq",
                                                                new BsonArray
                                                                    {
                                                                        "$$milestone.EventCode",
                                                                        "FUL"
                                                                    }),
                                                                new BsonDocument("$eq",
                                                                new BsonArray
                                                                    {
                                                                        "$$milestone.EventCode",
                                                                        "GOU"
                                                                    })
                                                            }) }
                                                    }),
                                                0
                                            }) },
                                        { "dhr",
                    new BsonDocument("$arrayElemAt",
                    new BsonArray
                                            {
                                                new BsonDocument("$filter",
                                                new BsonDocument
                                                    {
                                                        { "input", "$Milestones" },
                                                        { "as", "milestone" },
                                                        { "cond",
                                                new BsonDocument("$eq",
                                                new BsonArray
                                                            {
                                                                "$$milestone.EventCode",
                                                                "DHR"
                                                            }) }
                                                    }),
                                                0
                                            }) }
                                    } },
                                    { "in",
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
                                                            "$$fulGou.ActualDate",
                                                            BsonNull.Value
                                                        }),
                                                    new BsonDocument("$ne",
                                                    new BsonArray
                                                        {
                                                            "$$fulGou.ActualDate",
                                                            ""
                                                        }),
                                                    new BsonDocument("$ne",
                                                    new BsonArray
                                                        {
                                                            "$$dhr.ActualDate",
                                                            BsonNull.Value
                                                        }),
                                                    new BsonDocument("$ne",
                                                    new BsonArray
                                                        {
                                                            "$$dhr.ActualDate",
                                                            ""
                                                        })
                                                }) },
                                            { "then",
                    new BsonDocument("$round",
                    new BsonArray
                                                {
                                                    new BsonDocument("$divide",
                                                    new BsonArray
                                                        {
                                                            new BsonDocument("$subtract",
                                                            new BsonArray
                                                                {
                                                                    new BsonDocument("$dateFromString",
                                                                    new BsonDocument("dateString", "$$dhr.ActualDate")),
                                                                    new BsonDocument("$dateFromString",
                                                                    new BsonDocument("dateString", "$$fulGou.ActualDate"))
                                                                }),
                                                            1000 * 60 * 60 * 24
                                                        }),
                                                    0
                                                }) },
                                            { "else", BsonNull.Value }
                                        }) }
                                }) }
                        }),
                    new BsonDocument("$match",
                    new BsonDocument("$or",
                    new BsonArray
                            {
                                new BsonDocument("TransitDuration",
                                new BsonDocument("$ne", BsonNull.Value)),
                                new BsonDocument("LoadingDuration",
                                new BsonDocument("$ne", BsonNull.Value)),
                                new BsonDocument("DischargeDuration",
                                new BsonDocument("$ne", BsonNull.Value))
                            })),
                    new BsonDocument("$group",
                    new BsonDocument
                        {
                            { "_id",
                    new BsonDocument
                            {
                                { "PortOfOrigin", "$PortOfOrigin" },
                                { "PortOfDestination", "$PortOfDestination" },
                                { "ContainerMode", "$ContainerMode" },
                                { "TransportMode", "$TransportMode" }
                            } },
                            { "shipmentCount",
                    new BsonDocument("$sum", 1) },
                            { "TransitDuration",
                    new BsonDocument("$push", "$TransitDuration") },
                            { "LoadingDuration",
                    new BsonDocument("$push", "$LoadingDuration") },
                            { "DischargeDuration",
                    new BsonDocument("$push", "$DischargeDuration") }
                        }),
                    new BsonDocument("$addFields",
                    new BsonDocument
                        {
                            { "TransitDuration",
                    new BsonDocument
                            {
                                { "min",
                    new BsonDocument("$min", "$TransitDuration") },
                                { "max",
                    new BsonDocument("$max", "$TransitDuration") }
                            } },
                            { "LoadingDuration",
                    new BsonDocument
                            {
                                { "min",
                    new BsonDocument("$min", "$LoadingDuration") },
                                { "max",
                    new BsonDocument("$max", "$LoadingDuration") }
                            } },
                            { "DischargeDuration",
                    new BsonDocument
                            {
                                { "min",
                    new BsonDocument("$min", "$DischargeDuration") },
                                { "max",
                    new BsonDocument("$max", "$DischargeDuration") }
                            } },
                            { "TotalDays",
                    new BsonDocument
                            {
                                { "min",
                    new BsonDocument("$min",
                    new BsonDocument("$add",
                    new BsonArray
                                        {
                                            new BsonDocument("$ifNull",
                                            new BsonArray
                                                {
                                                    new BsonDocument("$min", "$TransitDuration"),
                                                    0
                                                }),
                                            new BsonDocument("$ifNull",
                                            new BsonArray
                                                {
                                                    new BsonDocument("$min", "$LoadingDuration"),
                                                    0
                                                }),
                                            new BsonDocument("$ifNull",
                                            new BsonArray
                                                {
                                                    new BsonDocument("$min", "$DischargeDuration"),
                                                    0
                                                })
                                        })) },
                                { "max",
                    new BsonDocument("$max",
                    new BsonDocument("$add",
                    new BsonArray
                                        {
                                            new BsonDocument("$ifNull",
                                            new BsonArray
                                                {
                                                    new BsonDocument("$max", "$TransitDuration"),
                                                    0
                                                }),
                                            new BsonDocument("$ifNull",
                                            new BsonArray
                                                {
                                                    new BsonDocument("$max", "$LoadingDuration"),
                                                    0
                                                }),
                                            new BsonDocument("$ifNull",
                                            new BsonArray
                                                {
                                                    new BsonDocument("$max", "$DischargeDuration"),
                                                    0
                                                })
                                        })) }
                            } }
                        })
                };
                if (pipeline != null && pipeline.Length > 0)
                {
                    var result = await _universalShipmentCollection.AggregateAsync<BsonDocument>(pipeline);

                    await result.ForEachAsync(doc =>
                    {
                        var id = doc.GetValue("_id", null)?.AsBsonDocument; // Menggunakan null conditional operator
                        var transportMode = id?.GetValue("TransportMode", BsonNull.Value).AsString; // Memastikan id tidak null
                        var containerMode = id?.GetValue("ContainerMode", BsonNull.Value).AsString; // Memastikan id tidak null

                        // Ambil PortOfOrigin dan PortOfDestination
                        var portOfOrigin = id?.GetValue("PortOfOrigin", BsonNull.Value);
                        var portOfDestination = id?.GetValue("PortOfDestination", BsonNull.Value);

                        // Cek apakah PortOfOrigin adalah array dan ambil nilai pertama jika ada
                        string portOfOriginValue = portOfOrigin is BsonArray originArray && originArray.Count > 0
                            ? originArray[0].AsString
                            : portOfOrigin?.AsString; // Jika bukan array, coba ambil langsung sebagai string

                        // Cek apakah PortOfDestination adalah array dan ambil nilai pertama jika ada
                        string portOfDestinationValue = portOfDestination is BsonArray destinationArray && destinationArray.Count > 0
                            ? destinationArray[0].AsString
                            : portOfDestination?.AsString;

                        // Mengambil TransitDuration, LoadingDuration, dan DischargeDuration
                        var transitDuration = doc.GetValue("TransitDuration", new BsonArray()).AsBsonArray;
                        var loadingDuration = doc.GetValue("LoadingDuration", new BsonArray()).AsBsonArray;
                        var dischargeDuration = doc.GetValue("DischargeDuration", new BsonArray()).AsBsonArray;
                        var totalDays = doc.GetValue("TotalDays", BsonNull.Value).AsBsonDocument;
                        var shipmentCount = doc.GetValue("shipmentCount", 0).AsInt32;

                        // Mengambil nilai min dan max dari TransitDuration
                        var transitMin = transitDuration.Count > 0 && transitDuration[0].AsBsonDocument["min"] != BsonNull.Value
                            ? transitDuration[0].AsBsonDocument["min"].AsDouble
                            : (double?)null;

                        var transitMax = transitDuration.Count > 0 && transitDuration[0].AsBsonDocument["max"] != BsonNull.Value
                            ? transitDuration[0].AsBsonDocument["max"].AsDouble
                            : (double?)null;

                        // Mengambil nilai min dan max dari LoadingDuration
                        var loadingMin = loadingDuration.Count > 0 && loadingDuration[0].AsBsonDocument["min"] != BsonNull.Value
                            ? loadingDuration[0].AsBsonDocument["min"].AsDouble
                            : (double?)null;

                        var loadingMax = loadingDuration.Count > 0 && loadingDuration[0].AsBsonDocument["max"] != BsonNull.Value
                            ? loadingDuration[0].AsBsonDocument["max"].AsDouble
                            : (double?)null;

                        // Mengambil nilai min dan max dari DischargeDuration
                        var dischargeMin = dischargeDuration.Count > 0 && dischargeDuration[0].AsBsonDocument["min"] != BsonNull.Value
                            ? dischargeDuration[0].AsBsonDocument["min"].AsDouble
                            : (double?)null;

                        var dischargeMax = dischargeDuration.Count > 0 && dischargeDuration[0].AsBsonDocument["max"] != BsonNull.Value
                            ? dischargeDuration[0].AsBsonDocument["max"].AsDouble
                            : (double?)null;

                        // Mengambil nilai min dan max dari TotalDays
                        var totalMin = totalDays != null && totalDays["min"] != BsonNull.Value
                            ? totalDays["min"].AsDouble
                            : (double?)null;

                        var totalMax = totalDays != null && totalDays["max"] != BsonNull.Value
                            ? totalDays["max"].AsDouble
                            : (double?)null;



                        var port = new
                        {
                            TransportMode = transportMode,
                            ContainerMode = containerMode,
                            PortOfOrigin = portOfOriginValue,
                            PortOfDestination = portOfDestinationValue,
                            TotalShipment = shipmentCount,
                            TransitDuration = new
                            {
                                Min = transitMin,
                                Max = transitMax
                            },
                            LoadingDuration = new
                            {
                                Min = loadingMin,
                                Max = loadingMax
                            },
                            DischargeDuration = new
                            {
                                Min = dischargeMin,
                                Max = dischargeMax
                            },
                            TotalDays = new
                            {
                                Min = totalMin,
                                Max = totalMax
                            }
                        };
                        ports.Add(port);
                    });

                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("An error occurred while counting ports group.", ex);
            }
            return ports;
        }

        public async Task<List<object>> CountShipmentTransitTimeByPorts(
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
                var pipelineJson = matchStage.ToJson();

                pipeline = new BsonDocument[]
                {
                    new BsonDocument("$match", matchStage),
                    MatchMilestoneCondition("Arrival at Final Discharge Port"),
                    MatchMilestoneCondition("Departure from First Load Port"),
                    PortGrouping(),
                    new BsonDocument("$unwind", "$Ports"),
                    new BsonDocument("$unwind", "$Ports"),
                    new BsonDocument("$project", new BsonDocument
                    {
                        { "Ports", 1 },
                        { "Milestones", new BsonDocument
                            {
                                { "Dep", new BsonDocument("$arrayElemAt", new BsonArray
                                    {
                                        new BsonDocument("$filter", new BsonDocument
                                        {
                                            { "input", "$UniversalShipmentData.Shipment.MilestoneCollection" },
                                            { "as", "item" },
                                            { "cond", new BsonDocument("$eq", new BsonArray { "$$item.EventCode", "DEP" }) }
                                        }),
                                        0
                                    })
                                },
                                { "Arv", new BsonDocument("$arrayElemAt", new BsonArray
                                    {
                                        new BsonDocument("$filter", new BsonDocument
                                        {
                                            { "input", "$UniversalShipmentData.Shipment.MilestoneCollection" },
                                            { "as", "item" },
                                            { "cond", new BsonDocument("$eq", new BsonArray { "$$item.EventCode", "ARV" }) }
                                        }),
                                        -1
                                    })
                                }
                            }
                        }
                    }),
                    new BsonDocument("$match", new BsonDocument
                    {
                        { "Milestones.Dep.ActualDate", new BsonDocument("$ne", "") },
                        { "Milestones.Dep.EstimatedDate", new BsonDocument("$ne", "") },
                        { "Milestones.Arv.ActualDate", new BsonDocument("$ne", "") },
                        { "Milestones.Arv.EstimatedDate", new BsonDocument("$ne", "") }
                    }),
                    new BsonDocument("$project", new BsonDocument
                    {
                        { "_id", 0 },
                        { "Ports", 1 },
                        { "PlannedTransitTime", new BsonDocument("$cond", new BsonDocument
                            {
                                { "if", new BsonDocument("$lte", new BsonArray
                                    {
                                        "$Milestones.Dep.EstimatedDate",
                                        "$Milestones.Arv.EstimatedDate"
                                    })
                                },
                                { "then", new BsonDocument("$dateDiff", new BsonDocument
                                    {
                                        { "startDate", new BsonDocument("$dateFromString", new BsonDocument("dateString", "$Milestones.Dep.EstimatedDate")) },
                                        { "endDate", new BsonDocument("$dateFromString", new BsonDocument("dateString", "$Milestones.Arv.EstimatedDate")) },
                                        { "unit", "day" }
                                    })
                                },
                                { "else", BsonNull.Value }
                            })
                        },
                        { "ActualTransitTime", new BsonDocument("$cond", new BsonDocument
                            {
                                { "if", new BsonDocument("$lte", new BsonArray
                                    {
                                        "$Milestones.Dep.ActualDate",
                                        "$Milestones.Arv.ActualDate"
                                    })
                                },
                                { "then", new BsonDocument("$dateDiff", new BsonDocument
                                    {
                                        { "startDate", new BsonDocument("$dateFromString", new BsonDocument("dateString", "$Milestones.Dep.ActualDate")) },
                                        { "endDate", new BsonDocument("$dateFromString", new BsonDocument("dateString", "$Milestones.Arv.ActualDate")) },
                                        { "unit", "day" }
                                    })
                                },
                                { "else", BsonNull.Value }
                            })
                        }
                    }),
                    new BsonDocument("$group", new BsonDocument
                    {
                        { "_id", "$Ports" }, // Group by Ports
                        { "PlannedTransitTime", new BsonDocument("$sum", "$PlannedTransitTime") }, // Sum of PlannedTransitTime
                        { "ActualTransitTime", new BsonDocument("$sum", "$ActualTransitTime") },    // Sum of ActualTransitTime
                        { "ShipmentCount", new BsonDocument("$count", new BsonDocument()) }
                    }),
                    new BsonDocument("$sort", new BsonDocument("ShipmentCount", -1))
                };
                if (pipeline != null && pipeline.Length > 0)
                {
                    var result = await _universalShipmentCollection.AggregateAsync<BsonDocument>(pipeline);

                    await result.ForEachAsync(doc =>
                    {
                        var plannedTransitTimeBson = doc.GetValue("PlannedTransitTime", BsonNull.Value);
                        var actualTransitTimeBson = doc.GetValue("ActualTransitTime", BsonNull.Value);

                        long plannedTransitTime = plannedTransitTimeBson.IsBsonNull ? 0 : plannedTransitTimeBson.ToInt64();
                        long actualTransitTime = actualTransitTimeBson.IsBsonNull ? 0 : actualTransitTimeBson.ToInt64();

                        var transitCountResult = new
                        {
                            Ports = doc.GetValue("_id", "").AsString,
                            PlannedTransitTime = plannedTransitTime,
                            ActualTransitTime = actualTransitTime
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
        public async Task<List<object>> CountShipmentTransitTimeByRoutes(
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
                var pipelineJson = matchStage.ToJson();

                pipeline = new BsonDocument[]
                {
                    new BsonDocument("$match", matchStage),

                    MatchMilestoneCondition("Arrival at Final Discharge Port"),
                    MatchMilestoneCondition("Departure from First Load Port"),

                    new BsonDocument("$project", new BsonDocument
                    {
                        { "_id", new BsonDocument
                            {
                                { "Origin", new BsonDocument("$ifNull", new BsonArray
                                    {
                                        "$UniversalShipmentData.Shipment.PortOfOrigin.Code",
                                        new BsonDocument("$arrayElemAt", new BsonArray
                                        {
                                            "$UniversalShipmentData.Shipment.SubShipmentCollection.PortOfOrigin.Code", 0
                                        })
                                    }) },
                                { "Destination", new BsonDocument("$ifNull", new BsonArray
                                    {
                                        "$UniversalShipmentData.Shipment.PortOfDestination.Code",
                                        new BsonDocument("$arrayElemAt", new BsonArray
                                        {
                                            "$UniversalShipmentData.Shipment.SubShipmentCollection.PortOfDestination.Code", 0
                                        })
                                    }) }
                            }
                        },
                        { "Milestones", new BsonDocument
                            {
                                { "Dep", new BsonDocument("$arrayElemAt", new BsonArray
                                    {
                                        new BsonDocument("$filter", new BsonDocument
                                        {
                                            { "input", "$UniversalShipmentData.Shipment.MilestoneCollection" },
                                            { "as", "item" },
                                            { "cond", new BsonDocument("$eq", new BsonArray
                                                {
                                                    "$$item.EventCode", "DEP"
                                                })
                                            }
                                        }), 0
                                    }) },
                                { "Arv", new BsonDocument("$arrayElemAt", new BsonArray
                                    {
                                        new BsonDocument("$filter", new BsonDocument
                                        {
                                            { "input", "$UniversalShipmentData.Shipment.MilestoneCollection" },
                                            { "as", "item" },
                                            { "cond", new BsonDocument("$eq", new BsonArray
                                                {
                                                    "$$item.EventCode", "ARV"
                                                })
                                            }
                                        }), -1
                                    }) }
                            }
                        }
                    }),

                    new BsonDocument("$match", new BsonDocument
                    {
                        { "Milestones.Dep.ActualDate", new BsonDocument("$ne", "") },
                        { "Milestones.Dep.EstimatedDate", new BsonDocument("$ne", "") },
                        { "Milestones.Arv.ActualDate", new BsonDocument("$ne", "") },
                        { "Milestones.Arv.EstimatedDate", new BsonDocument("$ne", "") }
                    }),

                    new BsonDocument("$project", new BsonDocument
                    {
                        { "PlannedTransitTime", new BsonDocument("$cond", new BsonDocument
                            {
                                { "if", new BsonDocument("$lte", new BsonArray
                                    {
                                        "$Milestones.Dep.EstimatedDate", "$Milestones.Arv.EstimatedDate"
                                    }) },
                                { "then", new BsonDocument("$dateDiff", new BsonDocument
                                    {
                                        { "startDate", new BsonDocument("$dateFromString", new BsonDocument("dateString", "$Milestones.Dep.EstimatedDate")) },
                                        { "endDate", new BsonDocument("$dateFromString", new BsonDocument("dateString", "$Milestones.Arv.EstimatedDate")) },
                                        { "unit", "day" }
                                    })
                                },
                                { "else", BsonNull.Value }
                            })
                        },
                        { "ActualTransitTime", new BsonDocument("$cond", new BsonDocument
                            {
                                { "if", new BsonDocument("$lte", new BsonArray
                                    {
                                        "$Milestones.Dep.ActualDate", "$Milestones.Arv.ActualDate"
                                    }) },
                                { "then", new BsonDocument("$dateDiff", new BsonDocument
                                    {
                                        { "startDate", new BsonDocument("$dateFromString", new BsonDocument("dateString", "$Milestones.Dep.ActualDate")) },
                                        { "endDate", new BsonDocument("$dateFromString", new BsonDocument("dateString", "$Milestones.Arv.ActualDate")) },
                                        { "unit", "day" }
                                    })
                                },
                                { "else", BsonNull.Value }
                            })
                        }
                    }),

                    new BsonDocument("$group", new BsonDocument
                    {
                        { "_id", "$_id" },
                        { "PlannedTransitTime", new BsonDocument("$avg", "$PlannedTransitTime") },
                        { "ActualTransitTime", new BsonDocument("$avg", "$ActualTransitTime") },
                        { "ShipmentCount", new BsonDocument("$count", new BsonDocument()) }
                    }),

                    new BsonDocument("$sort", new BsonDocument
                    {
                        { "ActualTransitTime", -1 },
                        { "PlannedTransitTime", -1 }
                    })
                };

                if (pipeline != null && pipeline.Length > 0)
                {
                    var result = await _universalShipmentCollection.AggregateAsync<BsonDocument>(pipeline);

                    await result.ForEachAsync(doc =>
                    {
                        var plannedTransitTimeBson = doc.GetValue("PlannedTransitTime", BsonNull.Value);
                        var actualTransitTimeBson = doc.GetValue("ActualTransitTime", BsonNull.Value);

                        long plannedTransitTime = plannedTransitTimeBson.IsBsonNull ? 0 : plannedTransitTimeBson.ToInt64();
                        long actualTransitTime = actualTransitTimeBson.IsBsonNull ? 0 : actualTransitTimeBson.ToInt64();

                        var id = doc.GetValue("_id", BsonNull.Value).AsBsonDocument;

                        var transitCountResult = new
                        {
                            PortOfOrigin = id.GetValue("Origin", "-").AsString,
                            PortOfDestination = id.GetValue("Destination", "-").AsString,
                            PlannedTransitTime = plannedTransitTime,
                            ActualTransitTime = actualTransitTime
                        };

                        ports.Add(transitCountResult);
                    });
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("An error occurred while counting routes group.", ex);
            }
            return ports;
        }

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

        public async Task<List<object>> CountShipmentTransitRecordedByModes(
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
                    MatchMilestoneCondition("Arrival at Final Discharge Port"),
                    MatchMilestoneCondition("Departure from First Load Port"),
                    new BsonDocument("$group", new BsonDocument
                    {
                        { "_id", "$UniversalShipmentData.Shipment.TransportMode.Code" },
                        { "ShipmentCount", new BsonDocument("$count", new BsonDocument()) }
                    })
                };
                if (pipeline != null && pipeline.Length > 0)
                {
                    var result = await _universalShipmentCollection.AggregateAsync<BsonDocument>(pipeline);

                    await result.ForEachAsync(doc =>
                    {

                        var transitCountResult = new
                        {
                            Mode = doc.GetValue("_id", "").AsString,
                            ShipmentCount = doc.GetValue("ShipmentCount", 0).AsInt32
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

        public async Task<List<object>> GetMonthlyDelayAverage(
        FilterDefinition<CargowiseUniversalShipment> filterDefinition,
        IMongoCollection<CargowiseUniversalShipment> _universalShipmentCollection,
        string startDate,
        string endDate
        )
        {
            var format = "yyyy-MM-dd";
            var culture = CultureInfo.InvariantCulture;
            List<dynamic> months = new List<dynamic>();
            if (DateTime.TryParseExact(startDate, format, culture, DateTimeStyles.None, out var start) &&
                DateTime.TryParseExact(endDate, format, culture, DateTimeStyles.None, out var end))
            {

                int totalMonths = ((end.Year - start.Year) * 12) + end.Month - start.Month + 1;

                months = Enumerable.Range(0, totalMonths)
                .Select(m => start.AddMonths(m))
                .Select(d => new { d.Year, d.Month })
                .ToList<dynamic>();

            }
            else
            {
                throw new FormatException("Invalid date format. Please use yyyy-MM-dd.");
            }
            List<object> delayedData = new List<object>();
            var monthYears = months.Select(m => $"{m.Year}-{m.Month:00}").ToList();

            var serializer = BsonSerializer.SerializerRegistry.GetSerializer<CargowiseUniversalShipment>();
            var matchStage = filterDefinition.Render(serializer, BsonSerializer.SerializerRegistry);
            var pipeline = new BsonDocument[]
            {
                new BsonDocument("$match", matchStage),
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
                                        new BsonDocument("$gt",
                                        new BsonArray
                                            {
                                                new BsonDocument("$dateFromString",
                                                new BsonDocument("dateString", "$$milestone.ActualDate")),
                                                new BsonDocument("$dateFromString",
                                                new BsonDocument("dateString", "$$milestone.EstimatedDate"))
                                            })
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
                new BsonDocument("$addFields",
                new BsonDocument
                    {
                        { "MonthYear",
                new BsonDocument("$dateToString",
                new BsonDocument
                            {
                                { "format", "%Y-%m" },
                                { "date",
                new BsonDocument("$dateFromString",
                new BsonDocument("dateString", "$ArvCondition.ActualDate")) }
                            }) },
                        { "PreviousPeriod",
                new BsonDocument("$dateToString",
                new BsonDocument
                            {
                                { "format", "%Y-%m" },
                                { "date",
                new BsonDocument("$dateAdd",
                new BsonDocument
                                    {
                                        { "startDate",
                new BsonDocument("$dateFromString",
                new BsonDocument("dateString", "$ArvCondition.ActualDate")) },
                                        { "unit", "year" },
                                        { "amount", -1 }
                                    }) }
                            }) }
                    }),
                new BsonDocument("$group",
                new BsonDocument
                    {
                        { "_id", "$MonthYear" },
                        { "AverageDelay",
                new BsonDocument("$avg", "$DelayDays") },
                        { "PreviousPeriod",
                new BsonDocument("$first", "$PreviousPeriod") }
                    }),
                new BsonDocument("$lookup",
                new BsonDocument
                    {
                        { "from", "UniversalShipment" },
                        { "let",
                new BsonDocument("prevPeriod", "$PreviousPeriod") },
                        { "pipeline",
                new BsonArray
                        {
                            new BsonDocument("$addFields",
                            new BsonDocument("MonthYear",
                            new BsonDocument("$dateToString",
                            new BsonDocument
                                        {
                                            { "format", "%Y-%m" },
                                            { "date",
                            new BsonDocument("$dateFromString",
                            new BsonDocument("dateString", "$UniversalShipmentData.Shipment.MilestoneCollection.ActualDate")) }
                                        }))),
                            new BsonDocument("$match",
                            new BsonDocument("$expr",
                            new BsonDocument("$eq",
                            new BsonArray
                                        {
                                            "$MonthYear",
                                            "$$prevPeriod"
                                        }))),
                            new BsonDocument("$group",
                            new BsonDocument
                                {
                                    { "_id", "$MonthYear" },
                                    { "PreviousAverageDelay",
                            new BsonDocument("$avg", "$DelayDays") }
                                })
                        } },
                        { "as", "PreviousData" }
                    }),
                new BsonDocument("$unwind",
                new BsonDocument
                    {
                        { "path", "$PreviousData" },
                        { "preserveNullAndEmptyArrays", true }
                    }),
                new BsonDocument("$addFields",
                new BsonDocument("PreviousAverageDelay",
                new BsonDocument("$ifNull",
                new BsonArray
                            {
                                "$PreviousData.PreviousAverageDelay",
                                0
                            }))),
                new BsonDocument("$project",
                new BsonDocument
                    {
                        { "_id", 1 },
                        { "AverageDelay",
                new BsonDocument("$round",
                new BsonArray
                            {
                                "$AverageDelay",
                                2
                            }) },
                        { "PreviousPeriod", 1 },
                        { "PreviousAverageDelay",
                new BsonDocument("$round",
                new BsonArray
                            {
                                "$PreviousAverageDelay",
                                2
                            }) }
                    }),
                new BsonDocument("$sort",
                new BsonDocument("_id", 1))
            };
            var result = await _universalShipmentCollection.AggregateAsync<BsonDocument>(pipeline);
            var dataByMonth = new Dictionary<string, BsonDocument>();

            await result.ForEachAsync(doc =>
            {
                var monthYear = doc["_id"].AsString;
                dataByMonth[monthYear] = doc;
            });

            foreach (var monthYear in monthYears)
            {
                var previousPeriod = $"{int.Parse(monthYear.Split('-')[0]) - 1}-{monthYear.Split('-')[1]}";

                if (dataByMonth.ContainsKey(monthYear))
                {
                    var doc = dataByMonth[monthYear];
                    var avgDelay = doc.GetValue("AverageDelay", 0).AsBsonValue;
                    var pvsDelay = doc.GetValue("PreviousAverageDelay", 0).AsBsonValue;
                    delayedData.Add(new
                    {
                        CurrentPeriod = monthYear,
                        PreviousPeriod = previousPeriod,
                        AverageDelay = avgDelay.AsDouble,
                        PreviousAverageDelay = pvsDelay.AsInt32
                    });
                }
                else
                {
                    delayedData.Add(new
                    {
                        CurrentPeriod = monthYear,
                        PreviousPeriod = previousPeriod,
                        AverageDelay = 0,
                        PreviousAverageDelay = 0
                    });
                }
            }

            return delayedData;
        }

        public async Task<object> GetRelatedKeyFigures(
            IMongoCollection<CargowiseUniversalShipment> _universalShipmentCollection,
            ControlTowerFilterDto? controlTowerFilterDto,
            DateType type,
            string start,
            string end,
            string countryCode,
            string currencyCode
        )
        {
            OverviewRelatedKeyFigureDto data = new OverviewRelatedKeyFigureDto();

            var pipeline = ShipmentPreparationStages(controlTowerFilterDto, type, start, end, countryCode, currencyCode).Concat(RelatedKeyFigures()).ToArray();
            var result = await _universalShipmentCollection.AggregateAsync<BsonDocument>(pipeline);

            await result.ForEachAsync(doc =>
            {
                // Get unit
                var id = doc.GetValue("_id").AsBsonDocument;
                var weightUnit = id != null ? id.GetValue("WeightUnit").AsString : "";
                var volumeUnit = id != null ? id.GetValue("VolumeUnit").AsString : "";
                var transportMode = id != null ? id.GetValue("TransportMode").AsString.ToUpper() : "";
                var containerMode = id != null ? id.GetValue("ContainerMode").AsString.ToUpper() : "";

                // Get current values
                var currentVolume = doc.GetValue("CurrentVolume", 0.0m).ToDecimal();
                var currentRevenue = doc.GetValue("CurrentRevenue", 0.0m).ToDecimal();
                var currentGP = doc.GetValue("CurrentGP", 0.0m).ToDecimal();
                var currentShipment = doc.GetValue("CurrentShipment", 0).ToInt32();
                var currentWeight = doc.GetValue("CurrentWeight", 0.0m).ToDecimal();

                // Get previous values
                var previousVolume = doc.GetValue("PreviousVolume", 0.0m).ToDecimal();
                var previousRevenue = doc.GetValue("PreviousRevenue", 0.0m).ToDecimal();
                var previousGP = doc.GetValue("PreviousGP", 0.0m).ToDecimal();
                var previousShipment = doc.GetValue("PreviousShipment", 0).ToInt32();
                var previousWeight = doc.GetValue("PreviousWeight", 0.0m).ToDecimal();

                // Convert to standard units (KGS & M3)
                currentVolume = UnitConverter.ConvertToM3(currentVolume, volumeUnit);
                currentWeight = UnitConverter.ConvertToKg(currentWeight, weightUnit);
                previousVolume = UnitConverter.ConvertToM3(previousVolume, volumeUnit);
                previousWeight = UnitConverter.ConvertToKg(previousWeight, weightUnit);

                // General
                data.Current.Revenue += currentRevenue;
                data.Current.GP += currentGP;
                data.Current.Shipment += currentShipment;
                data.Current.GPMargin = data.Current.Revenue > 0 ? (data.Current.GP / data.Current.Revenue) * 100 : 0;

                data.Previous.Revenue += previousRevenue;
                data.Previous.GP += previousRevenue;
                data.Previous.Shipment += previousShipment;
                data.Previous.GPMargin = data.Previous.Revenue > 0 ? (data.Previous.GP / data.Previous.Revenue) * 100 : 0;

                data.Change.Revenue = data.Current.Revenue - data.Previous.Revenue;
                data.Change.GP = data.Current.GP - data.Previous.GP;
                data.Change.Shipment = data.Current.Shipment - data.Previous.Shipment;
                data.Change.GPMargin = data.Previous.GPMargin > 0 ? ((data.Current.GPMargin - data.Previous.GPMargin) / data.Previous.GPMargin) * 100 : 0;

                // Check between transport and container mode
                if (transportMode == "SEA")
                {
                    if (containerMode == "FCL")
                    {
                        data.Current.VolumeSeaFCL += currentVolume;
                        data.Previous.VolumeSeaFCL += previousVolume;
                        data.Change.VolumeSeaFCL = data.Current.VolumeSeaFCL - data.Previous.VolumeSeaFCL;
                    }
                    else if (containerMode == "LCL")
                    {
                        data.Current.VolumeSeaLCL += currentVolume;
                        data.Previous.VolumeSeaLCL += previousVolume;
                        data.Change.VolumeSeaLCL = data.Current.VolumeSeaLCL - data.Previous.VolumeSeaLCL;
                    }
                }
                else if (transportMode == "RAI")
                {
                    if (containerMode == "FCL")
                    {
                        data.Current.VolumeRaiFCL += currentVolume;
                        data.Previous.VolumeRaiFCL += previousVolume;
                        data.Change.VolumeRaiFCL = data.Current.VolumeRaiFCL - data.Previous.VolumeRaiFCL;
                    }
                    else if (containerMode == "LCL")
                    {
                        data.Current.VolumeRaiLCL += currentVolume;
                        data.Previous.VolumeRaiLCL += previousVolume;
                        data.Change.VolumeRaiLCL = data.Current.VolumeRaiLCL - data.Previous.VolumeRaiLCL;
                    }
                }
                else if (transportMode == "ROA")
                {
                    data.Current.VolumeRoad += currentVolume;
                    data.Previous.VolumeRoad += previousVolume;
                    data.Change.VolumeRoad = data.Current.VolumeRoad - data.Previous.VolumeRoad;
                }
                else if (transportMode == "AIR")
                {
                    data.Current.WeightAir += currentWeight;
                    data.Previous.WeightAir += previousWeight;
                    data.Change.WeightAir = data.Current.WeightAir - data.Previous.WeightAir;
                }
            });

            return data;
        }

        public async Task<object> GetRelatedKeyFigures(
            IMongoCollection<CargowiseUniversalShipment> _universalShipmentCollection,
            ControlTowerFilterDto? controlTowerFilterDto,
            PerformanceFilterDto performanceFilterDto,
            string countryCode,
            string currencyCode
        )
        {
            ControlTowerParameter parameter = new ControlTowerParameter(controlTowerFilterDto, performanceFilterDto, countryCode, currencyCode);

            OverviewRelatedKeyFigureDto data = new OverviewRelatedKeyFigureDto();

            // var pipeline = ShipmentPreparationStages(controlTowerFilterDto, parameter.DateType, performanceFilterDto.StartDate, performanceFilterDto.EndDate, countryCode, currencyCode).Concat(RelatedKeyFigures()).ToArray();
            // var result = await _universalShipmentCollection.AggregateAsync<BsonDocument>(pipeline);

            // await result.ForEachAsync(doc =>
            // {
            //     // Get unit
            //     var id = doc.GetValue("_id").AsBsonDocument;
            //     var weightUnit = id != null ? id.GetValue("WeightUnit").AsString : "";
            //     var volumeUnit = id != null ? id.GetValue("VolumeUnit").AsString : "";
            //     var transportMode = id != null ? id.GetValue("TransportMode").AsString.ToUpper() : "";
            //     var containerMode = id != null ? id.GetValue("ContainerMode").AsString.ToUpper() : "";

            //     // Get current values
            //     var currentVolume = doc.GetValue("CurrentVolume", 0.0m).ToDecimal();
            //     var currentRevenue = doc.GetValue("CurrentRevenue", 0.0m).ToDecimal();
            //     var currentGP = doc.GetValue("CurrentGP", 0.0m).ToDecimal();
            //     var currentShipment = doc.GetValue("CurrentShipment", 0).ToInt32();
            //     var currentWeight = doc.GetValue("CurrentWeight", 0.0m).ToDecimal();

            //     // Get previous values
            //     var previousVolume = doc.GetValue("PreviousVolume", 0.0m).ToDecimal();
            //     var previousRevenue = doc.GetValue("PreviousRevenue", 0.0m).ToDecimal();
            //     var previousGP = doc.GetValue("PreviousGP", 0.0m).ToDecimal();
            //     var previousShipment = doc.GetValue("PreviousShipment", 0).ToInt32();
            //     var previousWeight = doc.GetValue("PreviousWeight", 0.0m).ToDecimal();

            //     // Convert to standard units (KGS & M3)
            //     currentVolume = UnitConverter.ConvertToM3(currentVolume, volumeUnit);
            //     currentWeight = UnitConverter.ConvertToKg(currentWeight, weightUnit);
            //     previousVolume = UnitConverter.ConvertToM3(previousVolume, volumeUnit);
            //     previousWeight = UnitConverter.ConvertToKg(previousWeight, weightUnit);

            //     // General
            //     data.Current.Revenue += currentRevenue;
            //     data.Current.GP += currentGP;
            //     data.Current.Shipment += currentShipment;
            //     data.Current.GPMargin = data.Current.Revenue > 0 ? (data.Current.GP / data.Current.Revenue) * 100 : 0;

            //     data.Previous.Revenue += previousRevenue;
            //     data.Previous.GP += previousRevenue;
            //     data.Previous.Shipment += previousShipment;
            //     data.Previous.GPMargin = data.Previous.Revenue > 0 ? (data.Previous.GP / data.Previous.Revenue) * 100 : 0;

            //     data.Change.Revenue = data.Current.Revenue - data.Previous.Revenue;
            //     data.Change.GP = data.Current.GP - data.Previous.GP;
            //     data.Change.Shipment = data.Current.Shipment - data.Previous.Shipment;
            //     data.Change.GPMargin = data.Previous.GPMargin > 0 ? ((data.Current.GPMargin - data.Previous.GPMargin) / data.Previous.GPMargin) * 100 : 0;

            //     // Check between transport and container mode
            //     if (transportMode == "SEA")
            //     {
            //         if (containerMode == "FCL")
            //         {
            //             data.Current.VolumeSeaFCL += currentVolume;
            //             data.Previous.VolumeSeaFCL += previousVolume;
            //             data.Change.VolumeSeaFCL = data.Current.VolumeSeaFCL - data.Previous.VolumeSeaFCL;
            //         }
            //         else if (containerMode == "LCL")
            //         {
            //             data.Current.VolumeSeaLCL += currentVolume;
            //             data.Previous.VolumeSeaLCL += previousVolume;
            //             data.Change.VolumeSeaLCL = data.Current.VolumeSeaLCL - data.Previous.VolumeSeaLCL;
            //         }
            //     }
            //     else if (transportMode == "RAI")
            //     {
            //         if (containerMode == "FCL")
            //         {
            //             data.Current.VolumeRaiFCL += currentVolume;
            //             data.Previous.VolumeRaiFCL += previousVolume;
            //             data.Change.VolumeRaiFCL = data.Current.VolumeRaiFCL - data.Previous.VolumeRaiFCL;
            //         }
            //         else if (containerMode == "LCL")
            //         {
            //             data.Current.VolumeRaiLCL += currentVolume;
            //             data.Previous.VolumeRaiLCL += previousVolume;
            //             data.Change.VolumeRaiLCL = data.Current.VolumeRaiLCL - data.Previous.VolumeRaiLCL;
            //         }
            //     }
            //     else if (transportMode == "ROA")
            //     {
            //         data.Current.VolumeRoad += currentVolume;
            //         data.Previous.VolumeRoad += previousVolume;
            //         data.Change.VolumeRoad = data.Current.VolumeRoad - data.Previous.VolumeRoad;
            //     }
            //     else if (transportMode == "AIR")
            //     {
            //         data.Current.WeightAir += currentWeight;
            //         data.Previous.WeightAir += previousWeight;
            //         data.Change.WeightAir = data.Current.WeightAir - data.Previous.WeightAir;
            //     }
            // });
            var response = await Task.WhenAll(GetShipmentRevGp(_universalShipmentCollection, parameter),
                                                GetVolume(_universalShipmentCollection, parameter)
                                );

            var shipment = (OverviewRelatedKeyFigureDto)response[0];
            var volume = (OverviewRelatedKeyFigureDto)response[1];
            // shipment
            data.Current.Revenue = shipment.Current.Revenue;
            data.Current.GP = shipment.Current.GP;
            data.Current.Shipment = shipment.Current.Shipment;
            data.Current.GPMargin = shipment.Current.GPMargin;

            data.Previous.Revenue = shipment.Previous.Revenue;
            data.Previous.GP = shipment.Previous.GP;
            data.Previous.Shipment = shipment.Previous.Shipment;
            data.Previous.GPMargin = shipment.Previous.GPMargin;

            // volume
            data.Current.VolumeRaiFCL = volume.Current.VolumeRaiFCL;
            data.Current.VolumeRaiLCL = volume.Current.VolumeRaiLCL;
            data.Current.VolumeRoad = volume.Current.VolumeRoad;
            data.Current.VolumeSeaFCL = volume.Current.VolumeSeaFCL;
            data.Current.VolumeSeaLCL = volume.Current.VolumeSeaLCL;
            data.Current.WeightAir = volume.Current.WeightAir;
            data.Previous.VolumeRaiFCL = volume.Previous.VolumeRaiFCL;
            data.Previous.VolumeRaiLCL = volume.Previous.VolumeRaiLCL;
            data.Previous.VolumeRoad = volume.Previous.VolumeRoad;
            data.Previous.VolumeSeaFCL = volume.Previous.VolumeSeaFCL;
            data.Previous.VolumeSeaLCL = volume.Previous.VolumeSeaLCL;
            data.Previous.WeightAir = volume.Previous.WeightAir;

            // changes
            data.Change.Revenue = data.Current.Revenue - data.Previous.Revenue;
            data.Change.RevenuePercent = data.Previous.Revenue > 0 ? (data.Change.Revenue / data.Previous.Revenue) * 100 : 0;
            data.Change.GP = data.Current.GP - data.Previous.GP;
            data.Change.GPPercent = data.Previous.GP > 0 ? (data.Change.GP / data.Previous.GP) * 100 : 0;
            data.Change.Shipment = data.Current.Shipment - data.Previous.Shipment;
            data.Change.ShipmentPercent = data.Previous.Shipment > 0 ? ((Decimal)data.Change.Shipment / (Decimal)data.Previous.Shipment) * 100 : 0;
            data.Change.GPMargin = data.Previous.GPMargin > 0 ? ((data.Current.GPMargin - data.Previous.GPMargin) / data.Previous.GPMargin) * 100 : 0;
            data.Change.GPMarginPercent = data.Previous.GPMargin > 0 ? (data.Change.GPMargin / data.Previous.GPMargin) * 100 : 0;
            data.Change.VolumeSeaFCL = data.Current.VolumeSeaFCL - data.Previous.VolumeSeaFCL;
            data.Change.VolumeSeaFCLPercent = data.Previous.VolumeSeaFCL > 0 ? (data.Change.VolumeSeaFCL / data.Previous.VolumeSeaFCL) * 100 : 0;
            data.Change.VolumeSeaLCL = data.Current.VolumeSeaLCL - data.Previous.VolumeSeaLCL;
            data.Change.VolumeSeaLCLPercent = data.Previous.VolumeSeaLCL > 0 ? (data.Change.VolumeSeaLCL / data.Previous.VolumeSeaLCL) * 100 : 0;
            data.Change.VolumeRaiFCL = data.Current.VolumeRaiFCL - data.Previous.VolumeRaiFCL;
            data.Change.VolumeRaiFCLPercent = data.Previous.VolumeRaiFCL > 0 ? (data.Change.VolumeRaiFCL / data.Previous.VolumeRaiFCL) * 100 : 0;
            data.Change.VolumeRaiLCL = data.Current.VolumeRaiLCL - data.Previous.VolumeRaiLCL;
            data.Change.VolumeRaiLCLPercent = data.Previous.VolumeRaiLCL > 0 ? (data.Change.VolumeRaiLCL / data.Previous.VolumeRaiLCL) * 100 : 0;
            data.Change.VolumeRoad = data.Current.VolumeRoad - data.Previous.VolumeRoad;
            data.Change.VolumeRoadPercent = data.Previous.VolumeRoad > 0 ? (data.Change.VolumeRoad / data.Previous.VolumeRoad) * 100 : 0;
            data.Change.WeightAir = data.Current.WeightAir - data.Previous.WeightAir;
            data.Change.WeightAirPercent = data.Previous.WeightAir > 0 ? (data.Change.WeightAir / data.Previous.WeightAir) * 100 : 0;

            return data;
        }

        public async Task<object> GetShipmentRevGp(IMongoCollection<CargowiseUniversalShipment> _universalShipmentCollection,
        ControlTowerParameter parameter)
        {
            OverviewRelatedKeyFigureDto data = new OverviewRelatedKeyFigureDto();
            OverviewRelatedKeyAggregationQuery query = new OverviewRelatedKeyAggregationQuery(parameter);

            var result = await _universalShipmentCollection.AggregateAsync<BsonDocument>(query.BuildQuery());

            await result.ForEachAsync(item =>
            {
                var doc = item.AsBsonDocument;
                var currentDoc = doc.GetValue("Current", null).AsBsonDocument;
                var prevDoc = doc.GetValue("Previous", null).AsBsonDocument;
                if (currentDoc != null)
                {
                    data.Current.Revenue += currentDoc.GetValue("Revenue", 0.0).ToDecimal();
                    data.Current.GP += currentDoc.GetValue("Gp", 0.0m).ToDecimal();
                    data.Current.Shipment += currentDoc.GetValue("Shipment", 0).ToInt32();
                    data.Current.GPMargin = data.Current.Revenue > 0 ? (data.Current.GP / data.Current.Revenue) * 100 : 0;
                }

                if (prevDoc != null)
                {
                    data.Previous.Revenue += prevDoc.GetValue("Revenue", 0.0).ToDecimal();
                    data.Previous.GP += prevDoc.GetValue("Gp", 0.0m).ToDecimal();
                    data.Previous.Shipment += prevDoc.GetValue("Shipment", 0).ToInt32();
                    data.Previous.GPMargin = data.Previous.Revenue > 0 ? (data.Previous.GP / data.Previous.Revenue) * 100 : 0;
                }
            });

            return data;
        }

        public async Task<object> GetVolume(IMongoCollection<CargowiseUniversalShipment> _universalShipmentCollection,
        ControlTowerParameter parameter)
        {
            OverviewRelatedKeyFigureDto data = new OverviewRelatedKeyFigureDto();
            OverviewRelatedKeyVolumeAggregationQuery query = new OverviewRelatedKeyVolumeAggregationQuery(parameter);

            var result = await _universalShipmentCollection.AggregateAsync<BsonDocument>(query.BuildQuery());

            await result.ForEachAsync(item =>
            {
                var doc = item.AsBsonDocument;
                var currentDoc = doc.GetValue("Current").AsBsonArray;
                var prevDoc = doc.GetValue("Previous").AsBsonArray;
                if (currentDoc != null)
                {
                    var volumeSeaFCL = currentDoc.Values.Where(x =>
                     {
                         var itemDoc = x.AsBsonDocument;
                         var transport = itemDoc.GetValue("TransportMode", "").AsBsonDocument;
                         var container = itemDoc.GetValue("ContainerMode", "").AsBsonDocument;

                         var transportCode = transport.GetValue("Code", "").AsString;
                         var containerCode = container.GetValue("Code", "").AsString;

                         return transportCode.ToLower().Equals("sea") && containerCode.ToLower().Equals("fcl");
                     }
                     ).Select(x =>
                     {
                         var itemDoc = x.AsBsonDocument;
                         var vol = itemDoc.GetValue("Volume", 0.0m).ToDecimal();
                         return vol;
                     }).Sum();

                    var volumeSeaLcl = currentDoc.Values.Where(x =>
                    {
                        var itemDoc = x.AsBsonDocument;
                        var transport = itemDoc.GetValue("TransportMode", "").AsBsonDocument;
                        var container = itemDoc.GetValue("ContainerMode", "").AsBsonDocument;

                        var transportCode = transport.GetValue("Code", "").AsString;
                        var containerCode = container.GetValue("Code", "").AsString;

                        return transportCode.ToLower().Equals("sea") && containerCode.ToLower().Equals("lcl");
                    }
                    ).Select(x =>
                    {
                        var itemDoc = x.AsBsonDocument;
                        var vol = itemDoc.GetValue("Volume", 0.0m).ToDecimal();
                        return vol;
                    }).Sum();

                    var volumeRailFCL = currentDoc.Values.Where(x =>
                     {
                         var itemDoc = x.AsBsonDocument;
                         var transport = itemDoc.GetValue("TransportMode", "").AsBsonDocument;
                         var container = itemDoc.GetValue("ContainerMode", "").AsBsonDocument;

                         var transportCode = transport.GetValue("Code", "").AsString;
                         var containerCode = container.GetValue("Code", "").AsString;

                         return transportCode.ToLower().Equals("rai") && containerCode.ToLower().Equals("fcl");
                     }
                     ).Select(x =>
                     {
                         var itemDoc = x.AsBsonDocument;
                         var vol = itemDoc.GetValue("Volume", 0.0m).ToDecimal();
                         return vol;
                     }).Sum();

                    var volumeRailLcl = currentDoc.Values.Where(x =>
                    {
                        var itemDoc = x.AsBsonDocument;
                        var transport = itemDoc.GetValue("TransportMode", "").AsBsonDocument;
                        var container = itemDoc.GetValue("ContainerMode", "").AsBsonDocument;

                        var transportCode = transport.GetValue("Code", "").AsString;
                        var containerCode = container.GetValue("Code", "").AsString;

                        return transportCode.ToLower().Equals("rai") && containerCode.ToLower().Equals("lcl");
                    }
                    ).Select(x =>
                    {
                        var itemDoc = x.AsBsonDocument;
                        var vol = itemDoc.GetValue("Volume", 0.0m).ToDecimal();
                        return vol;
                    }).Sum();

                    var volumeRoa = currentDoc.Values.Where(x =>
                    {
                        var itemDoc = x.AsBsonDocument;
                        var transport = itemDoc.GetValue("TransportMode", "").AsBsonDocument;
                        var container = itemDoc.GetValue("ContainerMode", "").AsBsonDocument;

                        var transportCode = transport.GetValue("Code", "").AsString;
                        var containerCode = container.GetValue("Code", "").AsString;

                        return transportCode.ToLower().Equals("roa");
                    }
                    ).Select(x =>
                    {
                        var itemDoc = x.AsBsonDocument;
                        var vol = itemDoc.GetValue("Volume", 0.0m).ToDecimal();
                        return vol;
                    }).Sum();

                    var weightAir = currentDoc.Values.Where(x =>
                    {
                        var itemDoc = x.AsBsonDocument;
                        var transport = itemDoc.GetValue("TransportMode", "").AsBsonDocument;
                        var container = itemDoc.GetValue("ContainerMode", "").AsBsonDocument;

                        var transportCode = transport.GetValue("Code", "").AsString;
                        var containerCode = container.GetValue("Code", "").AsString;

                        return transportCode.ToLower().Equals("air");
                    }
                    ).Select(x =>
                    {
                        var itemDoc = x.AsBsonDocument;
                        var weight = itemDoc.GetValue("Weight", 0.0m).ToDecimal();
                        return weight;
                    }).Sum();

                    var cleanSeafcl = volumeSeaFCL / 33.2m;
                    var cleanRailfcl = volumeRailFCL / 33.2m;

                    var weightForAir = UnitConverter.ConvertToKg(weightAir, "KG");

                    data.Current.VolumeSeaFCL += cleanSeafcl;
                    data.Current.VolumeSeaLCL += volumeSeaLcl;
                    data.Current.VolumeRaiFCL += cleanRailfcl;
                    data.Current.VolumeRaiLCL += volumeRailLcl;
                    data.Current.VolumeRoad += volumeRoa;
                    data.Current.WeightAir += weightForAir;
                }

                if (prevDoc != null)
                {
                    var volumeSeaFCL = prevDoc.Values.Where(x =>
                     {
                         var itemDoc = x.AsBsonDocument;
                         var transport = itemDoc.GetValue("TransportMode", "").AsBsonDocument;
                         var container = itemDoc.GetValue("ContainerMode", "").AsBsonDocument;

                         var transportCode = transport.GetValue("Code", "").AsString;
                         var containerCode = container.GetValue("Code", "").AsString;

                         return transportCode.ToLower().Equals("sea") && containerCode.ToLower().Equals("fcl");
                     }
                     ).Select(x =>
                     {
                         var itemDoc = x.AsBsonDocument;
                         var vol = itemDoc.GetValue("Volume", 0.0m).ToDecimal();
                         return vol;
                     }).Sum();

                    var volumeSeaLcl = prevDoc.Values.Where(x =>
                    {
                        var itemDoc = x.AsBsonDocument;
                        var transport = itemDoc.GetValue("TransportMode", "").AsBsonDocument;
                        var container = itemDoc.GetValue("ContainerMode", "").AsBsonDocument;

                        var transportCode = transport.GetValue("Code", "").AsString;
                        var containerCode = container.GetValue("Code", "").AsString;

                        return transportCode.ToLower().Equals("sea") && containerCode.ToLower().Equals("lcl");
                    }
                    ).Select(x =>
                    {
                        var itemDoc = x.AsBsonDocument;
                        var vol = itemDoc.GetValue("Volume", 0.0m).ToDecimal();
                        return vol;
                    }).Sum();

                    var volumeRailFCL = prevDoc.Values.Where(x =>
                     {
                         var itemDoc = x.AsBsonDocument;
                         var transport = itemDoc.GetValue("TransportMode", "").AsBsonDocument;
                         var container = itemDoc.GetValue("ContainerMode", "").AsBsonDocument;

                         var transportCode = transport.GetValue("Code", "").AsString;
                         var containerCode = container.GetValue("Code", "").AsString;

                         return transportCode.ToLower().Equals("rai") && containerCode.ToLower().Equals("fcl");
                     }
                     ).Select(x =>
                     {
                         var itemDoc = x.AsBsonDocument;
                         var vol = itemDoc.GetValue("Volume", 0.0m).ToDecimal();
                         return vol;
                     }).Sum();

                    var volumeRailLcl = prevDoc.Values.Where(x =>
                    {
                        var itemDoc = x.AsBsonDocument;
                        var transport = itemDoc.GetValue("TransportMode", "").AsBsonDocument;
                        var container = itemDoc.GetValue("ContainerMode", "").AsBsonDocument;

                        var transportCode = transport.GetValue("Code", "").AsString;
                        var containerCode = container.GetValue("Code", "").AsString;

                        return transportCode.ToLower().Equals("rai") && containerCode.ToLower().Equals("lcl");
                    }
                    ).Select(x =>
                    {
                        var itemDoc = x.AsBsonDocument;
                        var vol = itemDoc.GetValue("Volume", 0.0m).ToDecimal();
                        return vol;
                    }).Sum();

                    var volumeRoa = prevDoc.Values.Where(x =>
                    {
                        var itemDoc = x.AsBsonDocument;
                        var transport = itemDoc.GetValue("TransportMode", "").AsBsonDocument;
                        var container = itemDoc.GetValue("ContainerMode", "").AsBsonDocument;

                        var transportCode = transport.GetValue("Code", "").AsString;
                        var containerCode = container.GetValue("Code", "").AsString;

                        return transportCode.ToLower().Equals("roa");
                    }
                    ).Select(x =>
                    {
                        var itemDoc = x.AsBsonDocument;
                        var vol = itemDoc.GetValue("Volume", 0.0m).ToDecimal();
                        return vol;
                    }).Sum();

                    var weightAir = prevDoc.Values.Where(x =>
                    {
                        var itemDoc = x.AsBsonDocument;
                        var transport = itemDoc.GetValue("TransportMode", "").AsBsonDocument;
                        var container = itemDoc.GetValue("ContainerMode", "").AsBsonDocument;

                        var transportCode = transport.GetValue("Code", "").AsString;
                        var containerCode = container.GetValue("Code", "").AsString;

                        return transportCode.ToLower().Equals("air");
                    }
                    ).Select(x =>
                    {
                        var itemDoc = x.AsBsonDocument;
                        var weight = itemDoc.GetValue("Weight", 0.0m).ToDecimal();
                        return weight;
                    }).Sum();

                    var cleanSeafcl = volumeSeaFCL / 33.2m;
                    var cleanRailfcl = volumeRailFCL / 33.2m;

                    var weightForAir = UnitConverter.ConvertToKg(weightAir, "KG");

                    data.Previous.VolumeSeaFCL += cleanSeafcl;
                    data.Previous.VolumeSeaLCL += volumeSeaLcl;
                    data.Previous.VolumeRaiFCL += cleanRailfcl;
                    data.Previous.VolumeRaiLCL += volumeRailLcl;
                    data.Previous.VolumeRoad += volumeRoa;
                    data.Previous.WeightAir += weightForAir;
                }
            });

            return data;
        }




        public async Task<object> GetTotalDelaysOntime(
            FilterDefinition<CargowiseUniversalShipment> filterDefinition,
        IMongoCollection<CargowiseUniversalShipment> _universalShipmentCollection
        )
        {
            var serializer = BsonSerializer.SerializerRegistry.GetSerializer<CargowiseUniversalShipment>();
            var matchStage = filterDefinition.Render(serializer, BsonSerializer.SerializerRegistry);
            var pipeline = new BsonDocument[]
            {
                new BsonDocument("$match", matchStage),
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
                                        new BsonDocument("$gt",
                                        new BsonArray
                                            {
                                                new BsonDocument("$dateFromString",
                                                new BsonDocument("dateString", "$$milestone.ActualDate")),
                                                new BsonDocument("$dateFromString",
                                                new BsonDocument("dateString", "$$milestone.EstimatedDate"))
                                            })
                                    }) }
                            }))),
                new BsonDocument("$unwind", "$ArvCondition"),
                new BsonDocument("$addFields",
                new BsonDocument
                    {
                        { "Delay",
                new BsonDocument("$cond",
                new BsonDocument
                            {
                                { "if",
                new BsonDocument("$gt",
                new BsonArray
                                    {
                                        new BsonDocument("$dateFromString",
                                        new BsonDocument("dateString", "$ArvCondition.ActualDate")),
                                        new BsonDocument("$dateFromString",
                                        new BsonDocument("dateString", "$ArvCondition.EstimatedDate"))
                                    }) },
                                { "then", 1 },
                                { "else", 0 }
                            }) },
                        { "OnTime",
                new BsonDocument("$cond",
                new BsonDocument
                            {
                                { "if",
                new BsonDocument("$lte",
                new BsonArray
                                    {
                                        new BsonDocument("$dateFromString",
                                        new BsonDocument("dateString", "$ArvCondition.ActualDate")),
                                        new BsonDocument("$dateFromString",
                                        new BsonDocument("dateString", "$ArvCondition.EstimatedDate"))
                                    }) },
                                { "then", 1 },
                                { "else", 0 }
                            }) }
                    }),
                new BsonDocument("$group",
                new BsonDocument
                    {
                        { "_id", BsonNull.Value },
                        { "Delay",
                new BsonDocument("$sum", "$Delay") },
                        { "OnTime",
                new BsonDocument("$first", "$OnTime") }
                    })
            };

            var result = await _universalShipmentCollection.AggregateAsync<BsonDocument>(pipeline);

            object shipment = new object();
            await result.ForEachAsync(doc =>
            {
                shipment = new
                {
                    TotalDelayed = doc.GetValue("Delay", 0).AsInt32,
                    TotalOnTime = doc.GetValue("OnTime", 0).AsInt32
                };
            });

            return shipment;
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



        private BsonDocument MatchMilestoneCondition(string description)
        {
            return new BsonDocument("$match", new BsonDocument
            {
                { "UniversalShipmentData.Shipment.MilestoneCollection", new BsonDocument("$elemMatch", new BsonDocument
                    {
                        { "Description", $"{description}" },
                        { "ActualDate", new BsonDocument("$ne", "") },
                        { "EstimatedDate", new BsonDocument("$ne", "") }
                    })
                }
            });
        }
        private BsonDocument AddFilteredMilestoneDateFilter(string condition)
        {
            var pipeline = new BsonDocument();
            var comparisonOperators = new Dictionary<string, string>
            {
                { "gt", "$gt" },
                { "gte", "$gte" },
                { "lt", "$lt" },
                { "lte", "$lte" },
            };

            if (comparisonOperators.ContainsKey(condition))
            {
                pipeline = new BsonDocument(
                    "$addFields",
                    new BsonDocument
                    {
                        {
                            "ArvCondition",
                            new BsonDocument(
                                "$filter",
                                new BsonDocument
                                {
                                    { "input", "$UniversalShipmentData.Shipment.MilestoneCollection" },
                                    { "as", "milestone" },
                                    {
                                        "cond",
                                        new BsonDocument(
                                            "$and",
                                            new BsonArray
                                            {
                                                new BsonDocument("$eq", new BsonArray { "$$milestone.Description", "Arrival at Final Discharge Port" }),
                                                new BsonDocument(comparisonOperators[condition], new BsonArray { new BsonDocument("$dateTrunc", new BsonDocument { { "date", new BsonDocument("$dateFromString", new BsonDocument { { "dateString", "$$milestone.ActualDate" } }) }, { "unit", "day" } }), new BsonDocument("$dateTrunc", new BsonDocument { { "date", new BsonDocument("$dateFromString", new BsonDocument { { "dateString", "$$milestone.EstimatedDate" } }) }, { "unit", "day" } }) }),
                                            }
                                        )
                                    },
                                }
                            )
                        },
                    }
                );
            }

            return pipeline;
        }
        private BsonDocument AddFilteredMilestoneDateFilter()
        {
            var pipeline = new BsonDocument(
                    "$addFields",
                    new BsonDocument
                    {
                        {
                            "ArvCondition",
                            new BsonDocument(
                                "$filter",
                                new BsonDocument
                                {
                                    { "input", "$UniversalShipmentData.Shipment.MilestoneCollection" },
                                    { "as", "milestone" },
                                    {
                                        "cond",
                                        new BsonDocument(
                                            "$and",
                                            new BsonArray
                                            {
                                                new BsonDocument("$eq", new BsonArray { "$$milestone.Description", "Arrival at Final Discharge Port" }),
                                            }
                                        )
                                    },
                                }
                            )
                        },
                    }
                );

            return pipeline;
        }
        private BsonDocument PortGrouping()
        {
            return new BsonDocument("$project", new BsonDocument
            {
                {"UniversalShipmentData.Shipment.MilestoneCollection", 1 },
                { "Ports", new BsonDocument("$setUnion", new BsonArray
                    {
                        new BsonArray
                        {
                            new BsonDocument("$ifNull", new BsonArray
                            {
                                "$UniversalShipmentData.Shipment.PortOfOrigin.Code",
                                "$UniversalShipmentData.Shipment.SubShipmentCollection.PortOfOrigin.Code"
                            })
                        },
                        new BsonArray
                        {
                            new BsonDocument("$ifNull", new BsonArray
                            {
                                "$UniversalShipmentData.Shipment.PortOfDestination.Code",
                                "$UniversalShipmentData.Shipment.SubShipmentCollection.PortOfDestination.Code"
                            })
                        }
                    })
                }
            });
        }

        private BsonDocument MilestoneGrouping()
        {
            return new BsonDocument("$project", new BsonDocument
            {
                { "Milestones", new BsonDocument
                    {
                        { "Dep", new BsonDocument("$arrayElemAt", new BsonArray
                            {
                                new BsonDocument("$filter", new BsonDocument
                                {
                                    { "input", "$UniversalShipmentData.Shipment.MilestoneCollection" },
                                    { "as", "item" },
                                    { "cond", new BsonDocument("$eq", new BsonArray
                                        {
                                            "$$item.Description",
                                            "Departure from First Load Port"
                                        })
                                    }
                                }),
                                0
                            })
                        },
                        { "Arv", new BsonDocument("$arrayElemAt", new BsonArray
                            {
                                new BsonDocument("$filter", new BsonDocument
                                {
                                    { "input", "$UniversalShipmentData.Shipment.MilestoneCollection" },
                                    { "as", "item" },
                                    { "cond", new BsonDocument("$eq", new BsonArray
                                        {
                                            "$$item.Description",
                                            "Arrival at Final Discharge Port"
                                        })
                                    }
                                }),
                                -1
                            })
                        }
                    }
                }
            });
        }

        private BsonDocument GroupCount(string groupName)
        {
            return new BsonDocument("$group", new BsonDocument
            {
                {"_id" , $"${groupName}" },
                {"TotalCount", new BsonDocument("$sum" , 1) }
            });
        }
        private BsonDocument AddDelayedDifferences()
        {
            return new BsonDocument("$addFields", new BsonDocument
            {
                { "DelaySeconds", new BsonDocument("$dateDiff", new BsonDocument
                    {
                        { "startDate", new BsonDocument("$dateFromString", new BsonDocument { { "dateString", "$ArvCondition.EstimatedDate" } }) },
                        { "endDate", new BsonDocument("$dateFromString", new BsonDocument { { "dateString", "$ArvCondition.ActualDate" } }) },
                        { "unit", "second" }
                    })
                }
            });
        }
        private BsonDocument EnsureDelayDaysAsArray()
        {
            return new BsonDocument("$addFields", new BsonDocument
            {
                { "DelaySeconds", new BsonDocument("$cond", new BsonArray
                    {
                        new BsonDocument("$isArray", "$DelaySeconds"),
                        "$DelaySeconds",
                        new BsonArray { "$DelaySeconds" }
                    })
                }
            });
        }

        private BsonDocument GroupByTotal()
        {
            return new BsonDocument(
                "$group",
                new BsonDocument
                {
                { "_id", BsonNull.Value },
                { "totalShipment", new BsonDocument("$sum", 1) },
                { "totalDelayed", new BsonDocument("$sum", new BsonDocument("$cond", new BsonArray { new BsonDocument("$gt", new BsonArray { "$DelaySeconds", new BsonDocument("$multiply", new BsonArray { 24, 3600 }) }), 1, 0 })) },
                { "onTime", new BsonDocument("$sum", new BsonDocument("$cond", new BsonArray { new BsonDocument("$lte", new BsonArray { "$DelaySeconds", new BsonDocument("$multiply", new BsonArray { 24, 3600 }) }), 1, 0 })) },
                { "oneTwoDays", new BsonDocument("$sum", new BsonDocument("$cond", new BsonArray { new BsonDocument("$and", new BsonArray { new BsonDocument("$gt", new BsonArray { "$DelaySeconds", new BsonDocument("$multiply", new BsonArray { 24, 3600 }) }), new BsonDocument("$lte", new BsonArray { "$DelaySeconds", new BsonDocument("$multiply", new BsonArray { 2, 24, 3600 }) }) }), 1, 0 })) },
                { "threeSevenDays", new BsonDocument("$sum", new BsonDocument("$cond", new BsonArray { new BsonDocument("$and", new BsonArray { new BsonDocument("$gt", new BsonArray { "$DelaySeconds", new BsonDocument("$multiply", new BsonArray { 2, 24, 3600 }) }), new BsonDocument("$lte", new BsonArray { "$DelaySeconds", new BsonDocument("$multiply", new BsonArray { 7, 24, 3600 }) }) }), 1, 0 })) },
                { "sevenFourteenDays", new BsonDocument("$sum", new BsonDocument("$cond", new BsonArray { new BsonDocument("$and", new BsonArray { new BsonDocument("$gt", new BsonArray { "$DelaySeconds", new BsonDocument("$multiply", new BsonArray { 7, 24, 3600 }) }), new BsonDocument("$lte", new BsonArray { "$DelaySeconds", new BsonDocument("$multiply", new BsonArray { 14, 24, 3600 }) }) }), 1, 0 })) },
                { "fourteenThirtyOneDays", new BsonDocument("$sum", new BsonDocument("$cond", new BsonArray { new BsonDocument("$and", new BsonArray { new BsonDocument("$gt", new BsonArray { "$DelaySeconds", new BsonDocument("$multiply", new BsonArray { 14, 24, 3600 }) }), new BsonDocument("$lte", new BsonArray { "$DelaySeconds", new BsonDocument("$multiply", new BsonArray { 31, 24, 3600 }) }) }), 1, 0 })) },
                { "moreThanAMonth", new BsonDocument("$sum", new BsonDocument("$cond", new BsonArray { new BsonDocument("$gt", new BsonArray { "$DelaySeconds", new BsonDocument("$multiply", new BsonArray { 31, 24, 3600 }) }), 1, 0 })) },
                }
            );
        }

        private BsonDocument FilterDifferencesByRange(int minDaysDifference, int maxDaysDifference)
        {
            return new BsonDocument("$addFields", new BsonDocument
            {
                { "FilteredDifferences", new BsonDocument("$filter", new BsonDocument
                    {
                        { "input", "$DelayDays" },
                        { "as", "diff" },
                        { "cond", new BsonDocument("$and", new BsonArray
                            {
                                new BsonDocument("$gte", new BsonArray { "$$diff", minDaysDifference }),
                                new BsonDocument("$lte", new BsonArray { "$$diff", maxDaysDifference })
                            })
                        }
                    })
                }
            });
        }

        private BsonDocument GroupByTotalCount(string filterCondition)
        {
            return new BsonDocument("$group", new BsonDocument
            {
                { "_id", BsonNull.Value },
                { "TotalCount", new BsonDocument("$sum", new BsonDocument("$size", $"${filterCondition}")) }
            });
        }

        private BsonDocument ProjectTotalCount()
        {
            return new BsonDocument("$project", new BsonDocument
            {
                { "_id", 0 },
                { "TotalCount", 1 }
            });
        }
        private BsonDocument ProjectTotalPortCount()
        {
            return new BsonDocument("$project", new BsonDocument
            {
                { "_id", 0 },
                {"Port", new BsonDocument("$arrayElemAt", new BsonArray
                    {
                        "$_id",
                        0
                    }) },
                { "TotalCount", 1 }
            });
        }

        private BsonDocument MonthYearFormat()
        {
            return new BsonDocument("$addFields", new BsonDocument
            {
                {
                    "MonthYear", new BsonDocument("$dateToString", new BsonDocument
                    {
                        { "format", "%Y-%m" },
                        { "date", new BsonDocument("$dateFromString", new BsonDocument
                            {
                                { "dateString", "$ArvCondition.ActualDate" }
                            })
                        }
                    })
                }
            });
        }

        private BsonDocument AverageDelay()
        {
            return new BsonDocument("$group", new BsonDocument
            {
                { "_id", "$MonthYear" },
                { "AverageDelay", new BsonDocument("$avg", "$DelayDays") }
            });
        }

        private BsonDocument AverageDelayRounded()
        {
            return new BsonDocument("$addFields", new BsonDocument
            {
                { "AverageDelay", new BsonDocument("$round", new BsonArray
                    {
                        "$AverageDelay",
                        0
                    })
                }
            });
        }
        private BsonDocument SortElement(string objectName)
        {
            return new BsonDocument("$sort", new BsonDocument
            {
                { $"{objectName}", 1 }
            });
        }
        private string GetMonthName(int month)
        {
            var monthNames = new[] { "JAN", "FEB", "MAR", "APR", "MAY", "JUN", "JUL", "AUG", "SEP", "OCT", "NOV", "DEC" };
            return month >= 1 && month <= 12 ? monthNames[month - 1] : "Unknown";
        }

        private BsonDocument[] ShipmentPreparationStages(ControlTowerFilterDto? controlTowerFilterDto, DateType dateType, string start, string end, String loginCode, string currencyCode, bool filterByShipmentEvent = false, BsonDocument[]? extraShipmentFields = null)
        {
            // Handle dates
            DateTime startDate = DateTime.Parse(start).Date; // Set to start of the day (00:00)
            DateTime endDate = DateTime.Parse(end).Date.AddDays(1).AddTicks(-1); // Set to end of the day (23:59:59)
            DateTime prevStartDate = startDate.AddYears(-1);
            DateTime prevEndDate = endDate.AddYears(-1);

            // Handle ShipmentEvent filter
            BsonArray shipmentEventArray = new BsonArray();
            BsonArray shipmentEventConditions = new BsonArray();

            string CONSIGNOR = "ConsignorPickupDeliveryAddress";
            string CONSIGNEE = "ConsigneePickupDeliveryAddress";

            if (controlTowerFilterDto?.ShipmentEvent?.IMP == true)
            {
                shipmentEventArray.Add("IMP");
                shipmentEventConditions.Add(
                    new BsonDocument("$expr", new BsonDocument("$eq", new BsonArray { "$Shipment.ConsigneePickupDeliveryAddress.Country.Code", loginCode }))
                );
            }
            if (controlTowerFilterDto?.ShipmentEvent?.EXP == true)
            {
                shipmentEventArray.Add("EXP");
                shipmentEventConditions.Add(
                    new BsonDocument("$expr", new BsonDocument("$eq", new BsonArray { "$Shipment.ConsignorPickupDeliveryAddress.Country.Code", loginCode }))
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
                                        new BsonDocument("$ne", new BsonArray { "$Shipment.ConsigneePickupDeliveryAddress.Country.Code", loginCode }),
                                        new BsonDocument("$ne", new BsonArray { "$Shipment.ConsignorPickupDeliveryAddress.Country.Code", loginCode }),
                                    }
                                )
                            )
                );
            }

            // stage 0
            BsonDocument initialFilterStage = new BsonDocument("$match",
                                            new BsonDocument("$and",
                                            new BsonArray
                                                    {
                                                        new BsonDocument("UniversalShipmentData.Shipment.SubShipmentCollection.DateCollection",
                                                        new BsonDocument("$elemMatch",
                                                        new BsonDocument
                                                                {
                                                                    { "Type", dateType },
                                                                    { "Value", new BsonDocument("$ne", "") }
                                                                })),
                                                        new BsonDocument("UniversalShipmentData.Shipment.SubShipmentCollection.OrganizationAddressCollection",
                                                        new BsonDocument("$elemMatch",
                                                        new BsonDocument("$or",
                                                                    new BsonArray
                                                                    {
                                                                        new BsonDocument("AddressType",
                                                                        new BsonDocument("$eq", CONSIGNOR)),
                                                                        new BsonDocument("AddressType",
                                                                        new BsonDocument("$eq", CONSIGNEE))
                                                                    }))),
                                                        new BsonDocument("$and",
                                                        new BsonArray
                                                            {
                                                                new BsonDocument("UniversalShipmentData.Shipment.SubShipmentCollection.JobCosting.Currency.Code", currencyCode),
                                                                new BsonDocument("UniversalShipmentData.Shipment.SubShipmentCollection.JobCosting",
                                                                new BsonDocument("$ne", BsonNull.Value))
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

            // Stage 4
            var matchShipmentFilters = new BsonDocument(
                "$match",
                new BsonDocument
                {
                { "Shipment.DateCollection", new BsonDocument("$elemMatch", new BsonDocument { { "Type", dateType }, { "Value", new BsonDocument("$ne", "") } }) },
                { "Shipment.JobCosting", new BsonDocument("$ne", BsonNull.Value) },
                }
            );

            // Check if currencyCode is not null
            if (!String.IsNullOrEmpty(currencyCode))
            {
                matchShipmentFilters["$match"].AsBsonDocument.Add(
                    "Shipment.JobCosting.Currency.Code", currencyCode
                );
            }

            // Stage 5
            var projectShipmentDocuments = new BsonDocument
                {
                { "Shipment.TransportMode", 1 },
                { "Shipment.ContainerMode", 1 },
                { "Shipment.TotalVolume", 1 },
                { "Shipment.TotalVolumeUnit", 1 },
                { "Shipment.TotalWeight", 1 },
                { "Shipment.TotalWeightUnit", 1 },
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
                    "Shipment.ConsigneePickupDeliveryAddress",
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
                                    { "cond", new BsonDocument("$and", new BsonArray { new BsonDocument("$eq", new BsonArray { "$$address.AddressType", "ConsigneePickupDeliveryAddress" }) }) },
                                }
                            ),
                            0,
                        }
                    )
                },
                {
                    "Shipment.ConsignorPickupDeliveryAddress",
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
                                    { "cond", new BsonDocument("$and", new BsonArray { new BsonDocument("$eq", new BsonArray { "$$address.AddressType", "ConsignorPickupDeliveryAddress" }) }) },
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

            if (filterByShipmentEvent && shipmentEventConditions != null && shipmentEventConditions.Count > 0)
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
                { "isIMP", new BsonDocument("$eq", new BsonArray { "$Shipment.ConsigneePickupDeliveryAddress.Country.Code", loginCode }) },
                { "isEXP", new BsonDocument("$eq", new BsonArray { "$Shipment.ConsignorPickupDeliveryAddress.Country.Code", loginCode }) },
                {
                    "isCROSS",
                    new BsonDocument(
                        "$and",
                        new BsonArray
                        {
                            new BsonDocument("$ne", new BsonArray { "$Shipment.ConsigneePickupDeliveryAddress.Country.Code", loginCode }),
                            new BsonDocument("$ne", new BsonArray { "$Shipment.ConsignorPickupDeliveryAddress.Country.Code", loginCode }),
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
                                    }
                                )
                            },
                            {
                                "then",
                                new BsonDocument(
                                    "$cond",
                                    new BsonDocument
                                    {
                                        { "if", new BsonDocument("$eq", new BsonArray { "$isIMP", true }) },
                                        {
                                            "then",
                                            new BsonDocument { { "Type", "IMP" }, { "Address", "$Shipment.ConsignorPickupDeliveryAddress" } }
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
                                                        new BsonDocument { { "Type", "EXP" }, { "Address", "$Shipment.ConsigneePickupDeliveryAddress" } }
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
                                                                    new BsonDocument { { "Type", "CROSS" }, { "Address", "$Shipment.ConsigneePickupDeliveryAddress" } }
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
                            { "else", BsonNull.Value },
                        }
                    )
                },
                }
            );

            var addShipmentPeriod = new BsonDocument(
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
                    }
                }
            );

            // Stage 9
            var filterValidCases = new BsonDocument("$match", new BsonDocument { { "Case", new BsonDocument("$ne", BsonNull.Value) }, { "Case.Address", new BsonDocument("$ne", BsonNull.Value) } });

            var finalResult = new List<BsonDocument>();

            finalResult.Add(initialFilterStage);
            finalResult.Add(addShipmentForwarding);
            finalResult.Add(addMatchingSubShipments);
            finalResult.Add(addShipment);
            finalResult.Add(matchShipmentFilters);
            finalResult.Add(projectShipmentFields);
            finalResult.Add(matchTransportAndCountry);

            if (filterByShipmentEvent) finalResult.Add(addShipmentTypeFlags);
            if (filterByShipmentEvent) { finalResult.Add(addShipmentPeriodAndCase); } else { finalResult.Add(addShipmentPeriod); }

            if (filterByShipmentEvent) finalResult.Add(filterValidCases);

            return finalResult.ToArray(); // Convert back to an array if needed

        }

        private BsonDocument[] RelatedKeyFigures()
        {
            // Stage 10
            var groupValue = new BsonDocument(
                "$group",
                new BsonDocument
                {
                {
                    "_id",
                    new BsonDocument {
                        { "WeightUnit", "$Shipment.TotalWeightUnit.Code" },
                        { "VolumeUnit", "$Shipment.TotalVolumeUnit.Code" },
                        { "TransportMode", "$Shipment.TransportMode.Code" },
                        { "ContainerMode", "$Shipment.ContainerMode.Code" },
                    }
                },
                { "CurrentVolume", new BsonDocument("$sum", new BsonDocument("$cond", new BsonArray { new BsonDocument("$eq", new BsonArray { "$Shipment.Period", "current" }), new BsonDocument("$toDecimal", new BsonDocument("$ifNull", new BsonArray { "$Shipment.TotalVolume", 0 })), 0.0 })) },
                { "CurrentRevenue", new BsonDocument("$sum", new BsonDocument("$cond", new BsonArray { new BsonDocument("$eq", new BsonArray { "$Shipment.Period", "current" }), new BsonDocument("$toDecimal", new BsonDocument("$ifNull", new BsonArray { "$Shipment.TotalRevenue", 0 })), 0.0 })) },
                { "CurrentGP", new BsonDocument("$sum", new BsonDocument("$cond", new BsonArray { new BsonDocument("$eq", new BsonArray { "$Shipment.Period", "current" }), new BsonDocument("$toDecimal", new BsonDocument("$ifNull", new BsonArray { "$Shipment.TotalGP", 0 })), 0.0 })) },
                { "CurrentShipment", new BsonDocument("$sum", new BsonDocument("$cond", new BsonArray { new BsonDocument("$eq", new BsonArray { "$Shipment.Period", "current" }), 1, 0 })) },
                { "CurrentWeight", new BsonDocument("$sum", new BsonDocument("$cond", new BsonArray { new BsonDocument("$eq", new BsonArray { "$Shipment.Period", "current" }), new BsonDocument("$toDecimal", new BsonDocument("$ifNull", new BsonArray { "$Shipment.TotalWeight", 0 })), 0.0 })) },
                { "PreviousVolume", new BsonDocument("$sum", new BsonDocument("$cond", new BsonArray { new BsonDocument("$eq", new BsonArray { "$Shipment.Period", "previous" }), new BsonDocument("$toDecimal", new BsonDocument("$ifNull", new BsonArray { "$Shipment.TotalVolume", 0 })), 0.0 })) },
                { "PreviousRevenue", new BsonDocument("$sum", new BsonDocument("$cond", new BsonArray { new BsonDocument("$eq", new BsonArray { "$Shipment.Period", "previous" }), new BsonDocument("$toDecimal", new BsonDocument("$ifNull", new BsonArray { "$Shipment.TotalRevenue", 0 })), 0.0 })) },
                { "PreviousGP", new BsonDocument("$sum", new BsonDocument("$cond", new BsonArray { new BsonDocument("$eq", new BsonArray { "$Shipment.Period", "previous" }), new BsonDocument("$toDecimal", new BsonDocument("$ifNull", new BsonArray { "$Shipment.TotalGP", 0 })), 0.0 })) },
                { "PreviousShipment", new BsonDocument("$sum", new BsonDocument("$cond", new BsonArray { new BsonDocument("$eq", new BsonArray { "$Shipment.Period", "previous" }), 1, 0 })) },
                { "PreviousWeight", new BsonDocument("$sum", new BsonDocument("$cond", new BsonArray { new BsonDocument("$eq", new BsonArray { "$Shipment.Period", "previous" }), new BsonDocument("$toDecimal", new BsonDocument("$ifNull", new BsonArray { "$Shipment.TotalWeight", 0 })), 0.0 })) },
                }
            );

            return new BsonDocument[] { groupValue };
        }
    }
}
