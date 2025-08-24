using CargowiseLibrary.NativeOrganization;
using LogisticalApi.Dtos;
using LogisticalApi.Dtos.Pagination;
using LogisticalApi.Helpers;
using LogisticalApi.Models.CargowiseData;
using LogisticalApi.Models.Settings;
using LogisticalApi.Repositories.Interface;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;
using System.Reactive;
using UNLOCO = CargowiseLibrary.UniversalShipment.UNLOCO;

namespace LogisticalApi.Repositories.MongoDb
{
    public class MDbConsolRepository:IMDbConsolRepository
    {
        private string _collectionName = "ContainerCollection";
        private readonly IMongoCollection<CargowiseUniversalShipment> _consolCollection;

        private readonly FilterDefinitionBuilder<CargowiseUniversalShipment> _filterBuilder = Builders<CargowiseUniversalShipment>.Filter;
        public MDbConsolRepository(IMongoClient mongoClient, IOptions<AppSettings> appSettings)
        {
            IMongoDatabase database = mongoClient.GetDatabase(appSettings.Value.DbName);

            _collectionName = $"{_collectionName}_{appSettings.Value.CWCompanyCode}_{appSettings.Value.CWBranchCode}";

            _consolCollection = database.GetCollection<CargowiseUniversalShipment>(_collectionName);
        }

        public CargowiseUniversalShipment CreateConsol(CargowiseUniversalShipment CargowiseUniversalShipment)
        {
            _consolCollection.InsertOne(CargowiseUniversalShipment);
            return this.GetConsol(CargowiseUniversalShipment.Id);
        }

        public CargowiseUniversalShipment GetConsol(Guid id)
        {
            var filter = _filterBuilder.Eq(item => item.Id, id);
            return _consolCollection.Find(filter).SingleOrDefault();
        }

        public CargowiseUniversalShipment GetConsolByConsolNo(string consolNo)
        {
            var filter = _filterBuilder.And(
                    _filterBuilder.Eq("UniversalShipmentData.Shipment.DataContext.DataSourceCollection.Type", "ForwardingConsol"),
                    _filterBuilder.Eq("UniversalShipmentData.Shipment.DataContext.DataSourceCollection.Key", consolNo)
                );
            return _consolCollection.Find(filter).SingleOrDefault();
        }
        public CargowiseUniversalShipment GetConsolByConsolNoAndEventBranch(string consolNo, string eventBranchCode)
        {
            var filter = _filterBuilder.And(
                    _filterBuilder.Eq("UniversalShipmentData.Shipment.DataContext.DataSourceCollection.Type", "ForwardingConsol"),
                    _filterBuilder.Eq("UniversalShipmentData.Shipment.DataContext.DataSourceCollection.Key", consolNo),
                    _filterBuilder.Eq("UniversalShipmentData.Shipment.DataContext.EventBranch.Code", eventBranchCode)
                );
            return _consolCollection.Find(filter).SingleOrDefault();
        }
        public UNLOCO GetEventBranchByConsolNo(string consolNo)
        {
            var filter = _filterBuilder.And(
                    _filterBuilder.Eq("UniversalShipmentData.Shipment.DataContext.DataSourceCollection.Type", "ForwardingConsol"),
                    _filterBuilder.Eq("UniversalShipmentData.Shipment.DataContext.DataSourceCollection.Key", consolNo)
                );
            var consol = _consolCollection.Find(filter).SingleOrDefault();
            return consol.UniversalShipmentData.Shipment.EventBranchHomePort;
        }
        public CargowiseUniversalShipment UpdateConsol(CargowiseUniversalShipment CargowiseUniversalShipment)
        {
            var filter = _filterBuilder.Eq(existingUniversalShipment => existingUniversalShipment.Id, CargowiseUniversalShipment.Id);
            _consolCollection.ReplaceOne(filter, CargowiseUniversalShipment);
            return this.GetConsol(CargowiseUniversalShipment.Id);
        }

        public async Task<IEnumerable<ConsolContainer>> GetCcs(PaginationFilterDto filter, ContainerFilterDto container)
        {
            int indexStart = (((filter?.PageNumber ?? 1) - 1) * (filter?.PageSize ?? 50));

            // Handle transport code for others
            BsonDocument transportModeFilter = new BsonDocument();
            var matchStage = new BsonDocument("$match", new BsonDocument());

            if (!string.IsNullOrEmpty(container.ContainerStatus))
            {
                if (container.ContainerStatus == "OTHERS")
                {
                    string[] viewedTransportModes = { "SEA", "AIR", "ROA" };
                    transportModeFilter = new BsonDocument("$nin", new BsonArray(viewedTransportModes));
                }
                else
                {
                    transportModeFilter = new BsonDocument("$eq", container.ContainerStatus);
                }

                matchStage = new BsonDocument("$match",
                    new BsonDocument("UniversalShipmentData.Shipment.TransportMode.Code", transportModeFilter));
            }

            var ags = new BsonDocument[] {
                new BsonDocument("$unwind",
                new BsonDocument
                    {
                        { "path", "$UniversalShipmentData.Shipment.ContainerCollection.Container" },
                        { "includeArrayIndex", "string" },
                        { "preserveNullAndEmptyArrays", false }
                    }),
                matchStage,
                new BsonDocument("$match",
                new BsonDocument("UniversalShipmentData.Shipment.ContainerCollection.Container.ContainerNumber",
                new BsonDocument
                        {
                            { "$regex", container?.ContainerNumber ?? "" },
                            { "$options", "i" }
                        })),
                new BsonDocument("$skip", indexStart),
                new BsonDocument("$limit", (filter?.PageSize ?? 50)),
                new BsonDocument("$addFields",
                new BsonDocument("c_c",
                new BsonDocument("$arrayElemAt",
                new BsonArray
                            {
                                new BsonDocument("$filter",
                                new BsonDocument
                                    {
                                        { "input", "$UniversalShipmentData.Shipment.DataContext.DataSourceCollection" },
                                        { "as", "c_cv" },
                                        { "cond",
                                new BsonDocument("$eq",
                                new BsonArray
                                            {
                                                "$$c_cv.Type",
                                                "ForwardingConsol"
                                            }) }
                                    }),
                                0
                            }))),
                new BsonDocument("$addFields",
                new BsonDocument("c_c",
                new BsonDocument("$ifNull",
                new BsonArray
                            {
                                "$c_c",
                                BsonNull.Value
                            }))),
                //new BsonDocument("$addFields",
                //new BsonDocument("c_tl",
                //new BsonDocument("$arrayElemAt",
                //new BsonArray
                //            {
                //                new BsonDocument("$filter",
                //                new BsonDocument
                //                    {
                //                        { "input", "$UniversalShipmentData.Shipment.TransportLegCollection.TransportLeg" },
                //                        { "as", "c_cv" },
                //                        { "cond",
                //                new BsonDocument("$eq",
                //                new BsonArray
                //                            {
                //                                "$$c_cv.LegType",
                //                                3
                //                            }) }
                //                    }),
                //                0
                //            }))),
                //new BsonDocument("$addFields",
                //new BsonDocument("c_tl",
                //new BsonDocument("$ifNull",
                //new BsonArray
                //            {
                //                "$c_tl",
                //                BsonNull.Value
                //            }))),
                new BsonDocument("$addFields",
                new BsonDocument("c_sort_milestones",
                new BsonDocument("$map",
                new BsonDocument
                            {
                                { "input", "$UniversalShipmentData.Shipment.MilestoneCollection" },
                                { "as", "milestone" },
                                { "in",
                new BsonDocument("$mergeObjects",
                new BsonArray
                                    {
                                        "$$milestone",
                                        new BsonDocument("SortDate",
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
                                                }))
                                    }) }
                            }))),
                new BsonDocument("$addFields",
                new BsonDocument("c_sort_milestones",
                new BsonDocument("$sortArray",
                new BsonDocument
                            {
                                { "input", "$c_sort_milestones" },
                                { "sortBy",
                new BsonDocument
                                {
                                    { "SortDate", -1 },
                                    { "Sequence", -1 }
                                } }
                            }))),
                new BsonDocument("$addFields",
                    new BsonDocument("FirstTransportLegLoadingPort",
                        new BsonDocument("$getField",
                            new BsonDocument
                            {
                                { "field", "PortOfLoading" },
                                { "input", new BsonDocument(
                                    "$first", new BsonDocument(
                                        "$sortArray", new BsonDocument
                                        {
                                            { "input", "$UniversalShipmentData.Shipment.TransportLegCollection.TransportLeg" },
                                            { "sortBy", new BsonDocument("LegOrder", 1) }
                                        }
                                    )
                                )}
                            }
                        )
                    )
                ),
                new BsonDocument("$addFields",
                    new BsonDocument("LastTransportLegDischargePort",
                        new BsonDocument("$getField",
                            new BsonDocument
                            {
                                { "field", "PortOfDischarge" },
                                { "input", new BsonDocument(
                                    "$first", new BsonDocument(
                                        "$sortArray", new BsonDocument
                                        {
                                            { "input", "$UniversalShipmentData.Shipment.TransportLegCollection.TransportLeg" },
                                            { "sortBy", new BsonDocument("LegOrder", -1) }
                                        }
                                    )
                                )}
                            }
                        )
                    )
                ),
                new BsonDocument("$project",
                new BsonDocument
                    {
                        { "ContainerNumber", "$UniversalShipmentData.Shipment.ContainerCollection.Container.ContainerNumber" },
                        { "ContainerType", "$UniversalShipmentData.Shipment.ContainerCollection.Container.ContainerType" },
                        { "TransportMode", "$UniversalShipmentData.Shipment.TransportMode" },
                        { "ATD", "$c_tl.ActualArrival" },
                        { "ATA", "$c_tl.ActualDeparture" },
                        { "ETD", "$c_tl.EstimatedArrival" },
                        { "ETA", "$c_tl.EstimatedDeparture" },
                        { "ContainerMilestone", "$c_sort_milestones" },
                        { "PortOfLoading", "$UniversalShipmentData.Shipment.PortOfLoading" },
                        { "PortOfDischarge", "$UniversalShipmentData.Shipment.PortOfDischarge" },
                        { "ContainerMode", "$UniversalShipmentData.Shipment.ContainerMode" },
                        { "Deliverymode", "$UniversalShipmentData.Shipment.ContainerCollection.Container.DeliveryMode" },
                        { "ConsolNumber", "$c_c.Key" },
                        { "Seal", "$UniversalShipmentData.Shipment.ContainerCollection.Container.Seal" },
                        { "VesselName", "$UniversalShipmentData.Shipment.VesselName" },
                        { "VoyageFlightNo", "$UniversalShipmentData.Shipment.VoyageFlightNo" },
                        { "RelatedShipment", "$UniversalShipmentData.Shipment.SubShipmentCollection.DataContext.DataSourceCollection.Key" },
                        { "FirstTransportLegLoadingPort", 1 },
                        { "LastTransportLegDischargePort", 1 }
                    })
            };

            var result = await _consolCollection.Aggregate<BsonDocument>(ags).ToListAsync();
            var result2 = result.Select(bson => BsonSerializer.Deserialize<ConsolContainer>(bson))
                .ToList();

            return result2;
        }

        public int GetCcTotal(PaginationFilterDto filter, ContainerFilterDto container)
        {
            // Handle transport code for others
            BsonDocument transportModeFilter = new BsonDocument();
            var matchStage = new BsonDocument("$match", new BsonDocument());

            if (!string.IsNullOrEmpty(container.ContainerStatus))
            {
                if (container.ContainerStatus == "OTHERS")
                {
                    string[] viewedTransportModes = { "SEA", "AIR", "ROA" };
                    transportModeFilter = new BsonDocument("$nin", new BsonArray(viewedTransportModes));
                }
                else
                {
                    transportModeFilter = new BsonDocument("$eq", container.ContainerStatus);
                }

                matchStage = new BsonDocument("$match",
                    new BsonDocument("UniversalShipmentData.Shipment.TransportMode.Code", transportModeFilter));
            }

            var ags = new BsonDocument[] {
                new BsonDocument("$unwind",
                new BsonDocument
                    {
                        { "path", "$UniversalShipmentData.Shipment.ContainerCollection.Container" },
                        { "includeArrayIndex", "string" },
                        { "preserveNullAndEmptyArrays", false }
                    }),
                matchStage,
                new BsonDocument("$match",
                new BsonDocument("UniversalShipmentData.Shipment.ContainerCollection.Container.ContainerNumber",
                new BsonDocument
                        {
                            { "$regex", container?.ContainerNumber ?? "" },
                            { "$options", "i" }
                        })),
                new BsonDocument("$count", "c_t")
            };

            var result = _consolCollection.Aggregate<BsonDocument>(ags).FirstOrDefault();

            return result?["c_t"].AsInt32 ?? 0;
        }

        public Dictionary<string, int> GetCcStats(PaginationFilterDto filter, ContainerFilterDto container)
        {
            var ags = new BsonDocument[] {
                new BsonDocument("$unwind",
                new BsonDocument
                    {
                        { "path", "$UniversalShipmentData.Shipment.ContainerCollection.Container" },
                        { "includeArrayIndex", "string" },
                        { "preserveNullAndEmptyArrays", false }
                    }),
                new BsonDocument("$match",
                new BsonDocument("UniversalShipmentData.Shipment.ContainerCollection.Container.ContainerNumber",
                new BsonDocument
                        {
                            { "$regex", container?.ContainerNumber ?? "" },
                            { "$options", "i" }
                        })),

                new BsonDocument("$group",
                new BsonDocument
                    {
                        { "_id", "$UniversalShipmentData.Shipment.TransportMode.Code" },
                        { "count",
                new BsonDocument("$sum", 1) }
                    }),
                new BsonDocument("$group",
                new BsonDocument
                    {
                        { "_id", BsonNull.Value },
                        { "statuses",
                new BsonDocument("$push",
                new BsonDocument
                            {
                                { "status", "$_id" },
                                { "count", "$count" }
                            }) },
                        { "totalCount",
                new BsonDocument("$sum", "$count") }
                    }),
                new BsonDocument("$project",
                new BsonDocument
                    {
                        { "statuses", "$statuses" },
                        { "totalCount", 1 },
                        { "_id", 0 }
                    }),
            };

            var result = _consolCollection.Aggregate<BsonDocument>(ags).FirstOrDefault();

            var statResult = new Dictionary<string, int>();

            if (result != null)
            {
                statResult.Add("All", result?["totalCount"].AsInt32 ?? 0);
                var statuses = result?["statuses"].AsBsonArray ?? new BsonArray();
                foreach (var status in statuses)
                {
                    statResult.Add(status?["status"].AsString ?? "", status?["count"].AsInt32 ?? 0);
                }
            }

            return statResult;
        }

    }
}
