using System.Reflection.Emit;
using CargowiseLibrary.UniversalShipment;
using DocumentFormat.OpenXml.Drawing.Diagrams;
using LogisticalApi.Aggregations;
using LogisticalApi.Aggregations.Analytics;
using LogisticalApi.Aggregations.ControlTower;
using LogisticalApi.Dtos;
using LogisticalApi.Dtos.ContainerData;
using LogisticalApi.Dtos.Pagination;
using LogisticalApi.Helpers;
using LogisticalApi.Models.CargowiseData;
using LogisticalApi.Models.Settings;
using LogisticalApi.Models.Staff;
using LogisticalApi.Repositories.Interface;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;


namespace LogisticalApi.Repositories.MongoDb
{
    public class MDbUniversalShipmentsRepository : IMDbUniversalShipmentsRepository
    {
        private const string _collectionName = "UniversalShipments";
        private readonly IMongoCollection<CargowiseUniversalShipment> _universalShipmentCollection;
        private readonly GlobalFilter _globalFilter;
        private readonly SubShipmentChecker _subShipmentChecker;
        private readonly VolumeAggregations _volumeAggregations;
        private readonly ShipmentAggregation _shipmentAggregation;
        private readonly CostAggregations _costAggregations;
        private readonly TradeLaneAggregation _tradeLaneAggregations;
        private readonly IMDbNativeOrganizationRepository _organizationRepository;
        private readonly PerformanceAggregation _performanceAggregations;
        private readonly SalesAggregation _salesAggregations;
        private readonly ControlTowerFinanceRepository _controlTowerFinanceRepository;

        private readonly FilterDefinitionBuilder<CargowiseUniversalShipment> _filterBuilder = Builders<CargowiseUniversalShipment>.Filter;
        public MDbUniversalShipmentsRepository(IMongoClient mongoClient, IOptions<AppSettings> appSettings, SubShipmentChecker subShipmentChecker, MilestoneChecker milestoneChecker, VolumeAggregations volumeAggregations, ShipmentAggregation shipmentAggregation, CostAggregations costAggregations, TradeLaneAggregation tradeLaneAggregations, PerformanceAggregation performanceAggregation, GlobalFilter globalFilter, SalesAggregation salesAggregations, ControlTowerFinanceRepository controlTowerFinanceRepository, IMDbNativeOrganizationRepository organizationRepository)
        {
            IMongoDatabase database = mongoClient.GetDatabase(appSettings.Value.DbName);
            _universalShipmentCollection = database.GetCollection<CargowiseUniversalShipment>(_collectionName);
            _subShipmentChecker = subShipmentChecker;
            _volumeAggregations = volumeAggregations;
            _shipmentAggregation = shipmentAggregation;
            _costAggregations = costAggregations;
            _tradeLaneAggregations = tradeLaneAggregations;
            _performanceAggregations = performanceAggregation;
            _globalFilter = globalFilter;
            _salesAggregations = salesAggregations;
            _controlTowerFinanceRepository = controlTowerFinanceRepository;
            _organizationRepository = organizationRepository;
        }
        public async Task<IEnumerable<CargowiseUniversalShipment>> GetUniversalShipments(CurrentStaff staff, PaginationFilterDto filterCommon, DashboardFilterDto dashboardFilter, ShipmentFilterDetailDto shipmentFilterDetail)
        {
            var filter = _filterBuilder.Empty;


            if (dashboardFilter != null &&
                dashboardFilter.TransportModeCode != null ||
                dashboardFilter.StartMonth != null ||
                dashboardFilter.EndMonth != null ||
                dashboardFilter.ShipmentDateBy != null) filter = _globalFilter.ApplyDashboardFilter(_filterBuilder, filter, dashboardFilter);
            if (filterCommon.Search != null) filter &= _filterBuilder.And(
                        _globalFilter.CheckObjectShipmentEqualCondition(_filterBuilder, "DataContext.DataSourceCollection.Type", "ForwardingShipment"),
                        _globalFilter.CheckObjectShipmentContainCondition(_filterBuilder, "DataContext.DataSourceCollection.Key", filterCommon.Search)
                    );
            string orgName = _organizationRepository.GetNativeOrganizationByOrgCode(staff.OrgCode).NativeOrganizationData.FullName;
            BsonDocument[] subShipmentFilter = _globalFilter.SubShipmentCondition(orgName);

            // Filter origin and destination port
            if (shipmentFilterDetail?.Origin?.Count > 0)
            {
                var originEqFilters = shipmentFilterDetail.Origin
                    .Where(port => !string.IsNullOrWhiteSpace(port)) // filter out empty/null/whitespace
                    .Select(port => new BsonDocument("Shipment.PortOfOrigin.Code",
                        new BsonDocument("$eq", port)))
                    .ToList();

                if (originEqFilters?.Count > 0)
                {
                    subShipmentFilter = subShipmentFilter.Append(
                        new BsonDocument("$match", new BsonDocument("$or", new BsonArray(originEqFilters)))
                    ).ToArray();
                }
            }

            if (shipmentFilterDetail?.Destination?.Count > 0)
            {
                var destinationEqFilters = shipmentFilterDetail.Destination
                    .Where(port => !string.IsNullOrWhiteSpace(port)) // filter out empty/null/whitespace
                    .Select(port => new BsonDocument("Shipment.PortOfDestination.Code",
                        new BsonDocument("$eq", port)))
                    .ToList();

                if (destinationEqFilters?.Count > 0)
                {
                    subShipmentFilter = subShipmentFilter.Append(
                       new BsonDocument("$match", new BsonDocument("$or", new BsonArray(destinationEqFilters)))
                    ).ToArray();
                }
            }

            if (filterCommon != null && filterCommon.Status != null)
            {
                return await _shipmentAggregation.GetShipmentByStatus(filter, subShipmentFilter, _universalShipmentCollection, filterCommon.Status.ToLower(), (int)filterCommon.PageNumber, (int)filterCommon.PageSize);
            }
            var pipeline = new List<BsonDocument>();

            pipeline.AddRange(subShipmentFilter);

            var serializer = BsonSerializer.SerializerRegistry.GetSerializer<CargowiseUniversalShipment>();
            var matchStage = filter.Render(serializer, BsonSerializer.SerializerRegistry);
            pipeline.Add(new BsonDocument("$match", matchStage));

            DateType dateType = dashboardFilter.ShipmentDateBy switch
            {
                "eta" => DateType.Arrival,
                "etd" => DateType.Departure,
                _ => DateType.Arrival
            };

            pipeline.AddRange(_globalFilter.SortByDate(dateType));
            var pagination = _globalFilter.PaginationAggregation((int)filterCommon.PageNumber, (int)filterCommon.PageSize);
            pipeline.AddRange(pagination);

            var bsonResults = await _universalShipmentCollection.Aggregate<BsonDocument>(pipeline).ToListAsync();
            var shipments = bsonResults.Select(doc => BsonSerializer.Deserialize<CargowiseUniversalShipment>(doc));
            return shipments;

        }

        public async Task<Dictionary<string, int>> GetStatusCounts(CurrentStaff staff, PaginationFilterDto filterCommon, DashboardFilterDto dashboardFilter)
        {
            var filter = _filterBuilder.Empty;
            string orgName = _organizationRepository.GetNativeOrganizationByOrgCode(staff.OrgCode).NativeOrganizationData.FullName;
            var subShipmentFilter = _globalFilter.SubShipmentCondition(orgName);
            BsonDocument[] dashboardCondition = Array.Empty<BsonDocument>();
            if (dashboardFilter != null &&
                dashboardFilter?.TransportModeCode != null ||
                dashboardFilter?.StartMonth != null ||
                dashboardFilter?.EndMonth != null ||
                dashboardFilter?.ShipmentDateBy != null) dashboardCondition = _globalFilter.ApplyFilter(dashboardFilter);

            if (filterCommon.Search != null) filter &= _filterBuilder.And(
                        _globalFilter.CheckObjectShipmentEqualCondition(_filterBuilder, "DataContext.DataSourceCollection.Type", "ForwardingShipment"),
                        _globalFilter.CheckObjectShipmentContainCondition(_filterBuilder, "DataContext.DataSourceCollection.Key", filterCommon.Search)
                    );

            var result = await _shipmentAggregation.GetShipmentMilestoneStatusCounts(filter, dashboardCondition, subShipmentFilter, _universalShipmentCollection);

            return result;
        }

        public async Task<object> GetMilestoneStatusCounts(DashboardFilterDto dashboardFilter, CurrentStaff staff)
        {
            BsonDocument[] filter = null;
            if (dashboardFilter != null &&
                dashboardFilter.TransportModeCode != null ||
                dashboardFilter.StartMonth != null ||
                dashboardFilter.EndMonth != null ||
                dashboardFilter.ShipmentDateBy != null) filter = _globalFilter.ApplyFilter(dashboardFilter);
            string orgName = _organizationRepository.GetNativeOrganizationByOrgCode(staff.OrgCode).NativeOrganizationData.FullName;
            var dataViewCondition = _globalFilter.SubShipmentCondition(orgName);
            // var pipeline = _milestoneChecker.PipelineGetMilestoneStatusCounts(
            //     filter.Render(_universalShipmentCollection.DocumentSerializer, _universalShipmentCollection.Settings.SerializerRegistry));
            var statusCounts = await _shipmentAggregation.GetMilestoneStatusCounts(_universalShipmentCollection, filter, dataViewCondition);
            return statusCounts;
        }

        public async Task<object> GetShipmentInvoicePermonth(DashboardFilterDto dashboardFilter, String currencyCode, CurrentStaff staff)
        {
            var filter = _filterBuilder.Empty;
            BsonDocument[] dashboardCondition = Array.Empty<BsonDocument>();
            if (dashboardFilter != null &&
                dashboardFilter.TransportModeCode != null ||
                dashboardFilter.StartMonth != null ||
                dashboardFilter.EndMonth != null ||
                dashboardFilter.ShipmentDateBy != null) dashboardCondition = _globalFilter.ApplyFilter(dashboardFilter);
            var orgName = _organizationRepository.GetNativeOrganizationByOrgCode(staff.OrgCode).NativeOrganizationData.FullName;
            var invoiceResult = await _shipmentAggregation.GetTotalShipmentsbyInvoicePaid(filter, _universalShipmentCollection, dashboardFilter, dashboardCondition, currencyCode, orgName);
            return invoiceResult;
        }

        public async Task<object> GetOpenInvoice(DashboardFilterDto dashboardFilter, DateTime? overrideRefDate, CurrentStaff staff)
        {
            var filter = _filterBuilder.Empty;
            BsonDocument[] dashboardCondition = Array.Empty<BsonDocument>();
            if (dashboardFilter != null &&
                dashboardFilter.TransportModeCode != null ||
                dashboardFilter.StartMonth != null ||
                dashboardFilter.EndMonth != null ||
                dashboardFilter.ShipmentDateBy != null) dashboardCondition = _globalFilter.ApplyFilter(dashboardFilter);
            var orgName = _organizationRepository.GetNativeOrganizationByOrgCode(staff.OrgCode).NativeOrganizationData.FullName;
            var invoiceResult = await _shipmentAggregation.GetInvoicePaid(filter, _universalShipmentCollection, dashboardFilter, dashboardCondition, overrideRefDate, orgName);
            return invoiceResult;
        }

        public CargowiseUniversalShipment CreateUniversalShipment(CargowiseUniversalShipment univ)
        {
            _universalShipmentCollection.InsertOne(univ);
            return this.GetUniversalShipment(univ.Id);
        }

        public UNLOCO GetEventBranchByShipmentNo(string shipmentNo)
        {
            var filter = _filterBuilder.ElemMatch(
                            item => item.UniversalShipmentData.Shipment.DataContext.DataSourceCollection,
                            data => data.Key == shipmentNo
                            );
            var shipment = _universalShipmentCollection.Find(filter).SingleOrDefault();
            return shipment.UniversalShipmentData.Shipment.EventBranchHomePort;
        }
        public CargowiseUniversalShipment UpdateUniversalShipment(CargowiseUniversalShipment univ)
        {
            var filter = _filterBuilder.Eq(existingUniversalShipment => existingUniversalShipment.Id, univ.Id);
            _universalShipmentCollection.ReplaceOne(filter, univ);
            return this.GetUniversalShipment(univ.Id);
        }
        public CargowiseUniversalShipment GetUniversalShipment(Guid id)
        {
            var filter = _filterBuilder.Eq(item => item.Id, id);
            return _universalShipmentCollection.Find(filter).SingleOrDefault();
        }
        public CargowiseUniversalShipment GetUniversalShipmentByShipmentNo(string shipmentNo)
        {
            var filter = _filterBuilder.Eq(
                item => item.DataSourceShipmentKey,
                shipmentNo
            );

            return _universalShipmentCollection.Find(filter).FirstOrDefault();
        }

        public CargowiseUniversalShipment GetUniversalShipmentByShipmentNoAndEventBranch(string shipmentNo, string eventBranchCode)
        {
            var filter = _filterBuilder.Where(
                 data => data.DataSourceShipmentKey == shipmentNo &&
                         data.UniversalShipmentData.Shipment.DataContext.EventBranch.Code == eventBranchCode
             );

            return _universalShipmentCollection.Find(filter).FirstOrDefault();
        }

        public IEnumerable<CargowiseUniversalShipment> GetContainers(PaginationFilterDto paginationFilter, ContainerFilterSummaryDto? summaryFilter)
        {
            var filter = _filterBuilder.Where(c => c.UniversalShipmentData.Shipment.ContainerCollection != null);

            if (!string.IsNullOrEmpty(paginationFilter?.Search)) filter &= _subShipmentChecker.CheckObjectShipmentContainCondition(_filterBuilder, "ContainerCollection.Container.ContainerNumber", paginationFilter?.Search);
            if (!string.IsNullOrEmpty(summaryFilter?.Status))
            {
                var status = summaryFilter.Status.ToUpper();
                if (status == "LAND")
                {
                    var landFilter = Builders<CargowiseUniversalShipment>.Filter.In(
                        i => i.UniversalShipmentData.Shipment.TransportMode.Code,
                        new[] { "ROA", "COU", "RAI" }
                    );
                    filter &= landFilter;
                }
                else
                {
                    filter &= Builders<CargowiseUniversalShipment>.Filter.Eq(
                        i => i.UniversalShipmentData.Shipment.TransportMode.Code,
                        status
                    );
                }
            }
            return _universalShipmentCollection.Find(filter)
                               .Skip((paginationFilter.PageNumber - 1) * paginationFilter.PageSize)
                               .Limit(paginationFilter.PageSize)
                               .ToList();
        }

        public IEnumerable<dynamic> GetStatusCountByTransportMode(PaginationFilterDto? filterDto)
        {
            var filter = _filterBuilder.Where(c => c.UniversalShipmentData.Shipment.ContainerCollection != null);
            if (filterDto != null && !string.IsNullOrEmpty(filterDto?.Search)) filter &= _subShipmentChecker.CheckObjectShipmentContainCondition(_filterBuilder, "ContainerCollection.Container.ContainerNumber", filterDto?.Search);
            var statusCounts = _universalShipmentCollection.Aggregate()
                .Match(filter)
                .Group(
                    s => s.UniversalShipmentData.Shipment.TransportMode.Code,
                    g => new
                    {
                        Status = g.Key,
                        Count = g.Sum(u => 1)
                    })
                .ToList();

            var landCount = statusCounts.Where(sc => sc.Status == "ROA" || sc.Status == "COU" || sc.Status == "RAI")
                                        .Sum(sc => sc.Count);

            statusCounts = statusCounts.Where(sc => sc.Status != "ROA" && sc.Status != "COU" && sc.Status != "RAI").ToList();

            statusCounts.Add(new { Status = "LAND", Count = landCount });

            var totalCount = statusCounts.Sum(gr => gr.Count);

            statusCounts.Add(new { Status = "All", Count = totalCount });

            return statusCounts;
        }
        public CargowiseUniversalShipment GetShipmentByContainerNumber(string containerNumber)
        {
            var filter = Builders<CargowiseUniversalShipment>.Filter.ElemMatch(
                item => item.UniversalShipmentData.Shipment.ContainerCollection.Container,
                container => container.ContainerNumber == containerNumber);

            return _universalShipmentCollection.Find(filter).FirstOrDefault();
        }
        public async Task<int> GetTotalShipmentNumber(CurrentStaff staff, DashboardFilterDto? dashboardFilter, PaginationFilterDto? filterDto)
        {
            var filter = _filterBuilder.Empty;
            if (dashboardFilter != null &&
                dashboardFilter.TransportModeCode != null ||
                dashboardFilter.StartMonth != null ||
                dashboardFilter.EndMonth != null ||
                dashboardFilter.ShipmentDateBy != null) filter = _globalFilter.ApplyDashboardFilter(_filterBuilder, filter, dashboardFilter);

            string orgName = _organizationRepository.GetNativeOrganizationByOrgCode(staff.OrgCode).NativeOrganizationData.FullName;
            BsonDocument[] subShipmentFilter = _globalFilter.SubShipmentCondition(orgName);
            var pipeline = new List<BsonDocument>();

            pipeline.AddRange(subShipmentFilter);
            var bsonFilter = filter.ToBsonDocument();
            if (filter != FilterDefinition<CargowiseUniversalShipment>.Empty)
            {
                pipeline.Add(new BsonDocument("$match", bsonFilter));
            }
            if (filterDto != null && !string.IsNullOrEmpty(filterDto?.Search)) pipeline.Add(new BsonDocument("$match",
                new BsonDocument
                    {
                        { "Shipment.DataContext.DataSourceCollection.Type", "ForwardingShipment" },
                        { "Shipment.DataContext.Key", filterDto.Search }
                    }));

            var countPipeline = new List<BsonDocument>(pipeline)
            {
                new BsonDocument("$count", "totalCount")
            };

            var countResult = await _universalShipmentCollection.Aggregate<BsonDocument>(countPipeline).FirstOrDefaultAsync();
            int totalCount = countResult != null ? countResult["totalCount"].AsInt32 : 0;

            return Convert.ToInt32(totalCount);
        }

        public List<string> GetAllShipmentNos()
        {
            var filter = _filterBuilder.Empty;
            var shipments = _universalShipmentCollection.Find(filter).ToList();

            var shipmentIds = shipments
                .SelectMany(ship => ship.UniversalShipmentData.Shipment?.DataContext?.DataSourceCollection?
                    .Where(dc => dc.Type?.ToLower() == "forwardingshipment")
                    .Select(dc => dc.Key) ?? Enumerable.Empty<string>())
                .ToList();

            return shipmentIds;
        }

        public object GetCountContainerTransportMode(DashboardFilterDto dashboardFilter)
        {
            var filter = _filterBuilder.Empty;
            if (dashboardFilter != null &&
                dashboardFilter.TransportModeCode != null ||
                dashboardFilter.StartMonth != null ||
                dashboardFilter.EndMonth != null ||
                dashboardFilter.ShipmentDateBy != null) filter = _subShipmentChecker.ApplyDashboardFilter(_filterBuilder, filter, dashboardFilter);

            var fclFilter = _filterBuilder.And(
                filter,
                _subShipmentChecker.CheckObjectShipmentEqualCondition(_filterBuilder, "ContainerMode.Code", "FCL")
            );

            var lclFilter = _filterBuilder.And(
                filter,
                _subShipmentChecker.CheckObjectShipmentEqualCondition(_filterBuilder, "ContainerMode.Code", "LCL")
            );

            var looseFilter = _filterBuilder.And(
                filter,
                _subShipmentChecker.CheckObjectShipmentEqualCondition(_filterBuilder, "ContainerMode.Code", "LSE")
            );

            var ftlFilter = _filterBuilder.And(
                filter,
                _subShipmentChecker.CheckObjectShipmentEqualCondition(_filterBuilder, "ContainerMode.Code", "FTL")
            );

            var courierFilter = _filterBuilder.And(
                filter,
                _subShipmentChecker.CheckObjectShipmentEqualCondition(_filterBuilder, "TransportMode.Code", "COU")
            );

            var fclRoaCount = _filterBuilder.And(
                filter,
                fclFilter,
                _subShipmentChecker.CheckObjectShipmentEqualCondition(_filterBuilder, "TransportMode.Code", "ROA")
            );

            var fclSeaCount = _filterBuilder.And(
                fclFilter,
                _subShipmentChecker.CheckObjectShipmentEqualCondition(_filterBuilder, "TransportMode.Code", "SEA")
            );

            var fclRailCount = _filterBuilder.And(
                filter,
                fclFilter,
                _subShipmentChecker.CheckObjectShipmentEqualCondition(_filterBuilder, "TransportMode.Code", "RAI")
            );

            var lclRoaCount = _filterBuilder.And(
                filter,
                lclFilter,
                _subShipmentChecker.CheckObjectShipmentEqualCondition(_filterBuilder, "TransportMode.Code", "ROA")
            );

            var lclSeaCount = _filterBuilder.And(
                filter,
                lclFilter,
                _subShipmentChecker.CheckObjectShipmentEqualCondition(_filterBuilder, "TransportMode.Code", "SEA")
            );

            var lclRailCount = _filterBuilder.And(
                filter,
                lclFilter,
                _subShipmentChecker.CheckObjectShipmentEqualCondition(_filterBuilder, "TransportMode.Code", "RAI")
            );



            var lclValue = new
            {
                sea = CountDocument(lclSeaCount),
                road = CountDocument(lclRoaCount),
                rail = CountDocument(lclRailCount)
            };
            var fclValue = new
            {
                sea = CountDocument(fclSeaCount),
                road = CountDocument(fclRoaCount),
                rail = CountDocument(fclRailCount)
            };
            var containerModeValue = new
            {
                fcl = CountDocument(fclFilter),
                lcl = CountDocument(lclFilter),
                loose = CountDocument(looseFilter),
                ftl = CountDocument(ftlFilter),
                courier = CountDocument(courierFilter)
            };

            var count = new
            {
                fclShipment = fclValue,
                lclShipment = lclValue,
                container = containerModeValue
            };
            return count;
        }

        public async Task<object> GetMilestoneShipments(CurrentStaff staff, string shipmentId, string companyCode)
        {
            string orgName = _organizationRepository.GetNativeOrganizationByOrgCode(staff.OrgCode).NativeOrganizationData.FullName;
            var subShipmentCondition = _globalFilter.SubShipmentCondition(orgName);
            var milestone = await _shipmentAggregation.GetMilestoneConcat(_universalShipmentCollection, subShipmentCondition, shipmentId,  companyCode);
            return milestone;
        }
        private int CountDocument(FilterDefinition<CargowiseUniversalShipment> filter)
        {
            int count = (int)_universalShipmentCollection.CountDocuments(filter);
            return count;
        }

        public async Task<object> GetTotalVolumeByTransportMode(CurrentStaff staff, VolumeFilterDto volumeFilter)
        {
            BsonDocument[] pipeline = Array.Empty<BsonDocument>();
            if (volumeFilter != null) pipeline = _globalFilter.ApplyFilter(null, volumeFilter);
            string orgName = _organizationRepository.GetNativeOrganizationByOrgCode(staff.OrgCode).NativeOrganizationData.FullName;
            var subShipmentCondition = _globalFilter.SubShipmentCondition(orgName);
            var volumePerTransport = await _volumeAggregations.GetTotalMeasurePerTransport(_universalShipmentCollection, subShipmentCondition, pipeline, volumeFilter);

            return volumePerTransport;
        }

        public async Task<object> GetVolumeByTransportMode(VolumeFilterDto volumeFilter, string transportMode, CurrentStaff staff)
        {
            BsonDocument[] pipeline = Array.Empty<BsonDocument>();
            if (volumeFilter != null) pipeline = _globalFilter.ApplyFilter(null, volumeFilter);
            string orgName = _organizationRepository.GetNativeOrganizationByOrgCode(staff.OrgCode).NativeOrganizationData.FullName;
            var subShipmentCondition = _globalFilter.SubShipmentCondition(orgName);
            var volume = await _volumeAggregations.GetTotalMeasureTransportPerMonth(_universalShipmentCollection, subShipmentCondition, pipeline, volumeFilter, transportMode);

            return volume;
        }

        public async Task<object> GetShipmentPerformanceStatus(PerformanceFilterDto performanceFilter)
        {
            object result = null;
            var filter = _filterBuilder.Empty;
            if (performanceFilter != null)
            {
                filter &= _globalFilter.ApplyPerformanceFilter(_filterBuilder, filter, performanceFilter);
                result = await _subShipmentChecker.CountMilestoneDateDifferenceCondition(filter, _universalShipmentCollection);
            }

            return result;
        }



        public async Task<object> GetMonthlyDelayedShipment(PerformanceFilterDto performanceFilter)
        {
            var filter = _filterBuilder.Empty;
            List<object> monthlyDelayed = new List<object>();
            object totalData = new object();
            if (performanceFilter != null)
            {
                filter = _subShipmentChecker.ApplyPerformanceFilter(_filterBuilder, filter, performanceFilter);
                monthlyDelayed = await _subShipmentChecker.GetMonthlyDelayAverage(filter, _universalShipmentCollection, performanceFilter.StartDate, performanceFilter.EndDate);

                // Count average delayed
                double totalDelay = 0.0;

                foreach (var item in monthlyDelayed.Cast<dynamic>()) totalDelay += (double)item.AverageDelay;

                totalData = new
                {
                    totalDelayed = Math.Round(
                        totalDelay / (monthlyDelayed.Count > 0 ? (double)monthlyDelayed.Count : 1), 2)
                };
            }

            return new
            {
                TotalData = totalData,
                MonthlyData = monthlyDelayed
            };
        }

        public async Task<object> GetPortsGroup(PerformanceFilterDto performanceFilter)
        {
            var filter = _filterBuilder.Empty;
            object portsGroup = new object();
            if (performanceFilter != null)
            {
                filter = _globalFilter.ApplyPerformanceFilter(_filterBuilder, filter, performanceFilter);
                var onTime = await _performanceAggregations.CountPortGroup(filter, _universalShipmentCollection, "lte");
                var delayed = await _performanceAggregations.CountPortGroup(filter, _universalShipmentCollection, "gt");

                portsGroup = new
                {
                    OnTime = onTime,
                    Delayed = delayed
                };
            }
            return portsGroup;
        }

        public async Task<object> GetRoutesGroup(PerformanceFilterDto performanceFilter)
        {
            var filter = _filterBuilder.Empty;
            object routesGroup = new object();
            if (performanceFilter != null)
            {
                filter = _globalFilter.ApplyPerformanceFilter(_filterBuilder, filter, performanceFilter);
                var onTime = await _performanceAggregations.CountRouteGroup(filter, _universalShipmentCollection, "lte");
                var delayed = await _performanceAggregations.CountRouteGroup(filter, _universalShipmentCollection, "gt");

                routesGroup = new
                {
                    OnTime = onTime,
                    Delayed = delayed
                };
            }
            return routesGroup;
        }

        public async Task<object> GetTotalShipmentTransitTime(PerformanceFilterDto performanceFilter)
        {
            var filter = _filterBuilder.Empty;
            object transitGroup = new object();
            if (performanceFilter != null)
            {
                filter = _globalFilter.ApplyPerformanceFilter(_filterBuilder, filter, performanceFilter);

                transitGroup = await _subShipmentChecker.CountShipmentTransitTime(filter, _universalShipmentCollection);
            }
            return transitGroup;
        }

        public async Task<object> GetShipmentTransitTimeByPorts(PerformanceFilterDto performanceFilter)
        {
            var filter = _filterBuilder.Empty;
            object transitGroup = new object();
            if (performanceFilter != null)
            {
                filter = _globalFilter.ApplyPerformanceFilter(_filterBuilder, filter, performanceFilter);

                transitGroup = await _subShipmentChecker.CountShipmentTransitTimeByPorts(filter, _universalShipmentCollection);
            }
            return transitGroup;
        }
        public async Task<object> GetShipmentTransitTimeByRoutes(PerformanceFilterDto performanceFilter)
        {
            var filter = _filterBuilder.Empty;
            object transitGroup = new object();
            if (performanceFilter != null)
            {
                filter = _globalFilter.ApplyPerformanceFilter(_filterBuilder, filter, performanceFilter);

                transitGroup = await _subShipmentChecker.CountShipmentTransitTimeByRoutes(filter, _universalShipmentCollection);
            }
            return transitGroup;
        }

        public async Task<object> GetShipmentTransitRecordedByModes(PerformanceFilterDto performanceFilter)
        {
            var filter = _filterBuilder.Empty;
            object transitGroup = new object();
            if (performanceFilter != null)
            {
                filter = _globalFilter.ApplyPerformanceFilter(_filterBuilder, filter, performanceFilter);

                transitGroup = await _subShipmentChecker.CountShipmentTransitRecordedByModes(filter, _universalShipmentCollection);
            }
            return transitGroup;
        }

        public async Task<object> GetTotalCostByModes(PerformanceFilterDto performanceFilter, string currency)
        {
            var filter = _filterBuilder.Empty;
            object transitGroup = new object();
            if (performanceFilter != null)
            {
                filter = _globalFilter.ApplyPerformanceFilter(_filterBuilder, filter, performanceFilter);

                transitGroup = await _costAggregations.TotalCostByModes(filter, _universalShipmentCollection, currency);
            }
            return transitGroup;
        }

        public async Task<object> GetMonthlyTotalCost(PerformanceFilterDto performanceFilter, string currency)
        {
            var filter = _filterBuilder.Empty;
            object transitGroup = new object();
            if (performanceFilter != null)
            {
                filter = _globalFilter.ApplyPerformanceFilter(_filterBuilder, filter, performanceFilter);
                DateType dateType = DateType.Arrival;
                if (performanceFilter.ShipmentDateBy.ToLower() == "eta") dateType = DateType.Arrival;
                if (performanceFilter.ShipmentDateBy.ToLower() == "etd") dateType = DateType.Departure;

                transitGroup = await _costAggregations.GetMonthlyCost(filter, _universalShipmentCollection, currency, performanceFilter.StartDate, performanceFilter.EndDate, dateType, true);
            }
            return transitGroup;
        }

        public async Task<object> GetPortCharges(PerformanceFilterDto performanceFilter, string currency)
        {
            var filter = _filterBuilder.Empty;
            object transitGroup = new object();
            if (performanceFilter != null)
            {
                filter = _globalFilter.ApplyPerformanceFilter(_filterBuilder, filter, performanceFilter);
                DateType dateType = DateType.Arrival;
                if (performanceFilter.ShipmentDateBy.ToLower() == "eta") dateType = DateType.Arrival;
                if (performanceFilter.ShipmentDateBy.ToLower() == "etd") dateType = DateType.Departure;

                transitGroup = await _costAggregations.PortCharges(filter, _universalShipmentCollection, currency);
            }
            return transitGroup;
        }

        public async Task<object> GetTotalCostByPort(PerformanceFilterDto performanceFilter, string currency)
        {
            var filter = _filterBuilder.Empty;
            object transitGroup = new object();
            if (performanceFilter != null)
            {
                filter = _globalFilter.ApplyPerformanceFilter(_filterBuilder, filter, performanceFilter);
                DateType dateType = DateType.Arrival;
                if (performanceFilter.ShipmentDateBy.ToLower() == "eta") dateType = DateType.Arrival;
                if (performanceFilter.ShipmentDateBy.ToLower() == "etd") dateType = DateType.Departure;

                transitGroup = await _costAggregations.TotalCostByPort(filter, _universalShipmentCollection, currency);
            }
            return transitGroup;
        }
        public async Task<object> GetTotalCostByRoute(PerformanceFilterDto performanceFilter, string currency)
        {
            var filter = _filterBuilder.Empty;
            object transitGroup = new object();
            if (performanceFilter != null)
            {
                filter = _globalFilter.ApplyPerformanceFilter(_filterBuilder, filter, performanceFilter);
                DateType dateType = DateType.Arrival;
                if (performanceFilter.ShipmentDateBy.ToLower() == "eta") dateType = DateType.Arrival;
                if (performanceFilter.ShipmentDateBy.ToLower() == "etd") dateType = DateType.Departure;

                transitGroup = await _costAggregations.TotalCostByRoute(filter, _universalShipmentCollection, currency);
            }
            return transitGroup;
        }

        public async Task<object> GetPortRouteCountDayRange(PerformanceFilterDto performanceFilter)
        {
            var filter = _filterBuilder.Empty;
            object transitGroup = new object();
            if (performanceFilter != null)
            {
                filter = _globalFilter.ApplyPerformanceFilter(_filterBuilder, filter, performanceFilter);
                DateType dateType = DateType.Arrival;
                if (performanceFilter.ShipmentDateBy.ToLower() == "eta") dateType = DateType.Arrival;
                if (performanceFilter.ShipmentDateBy.ToLower() == "etd") dateType = DateType.Departure;

                transitGroup = await _subShipmentChecker.CountDaysPortsRouteGrouping(filter, _universalShipmentCollection);
            }
            return transitGroup;
        }

        public async Task<object> GetTransitTimeRouteGroup(PerformanceFilterDto performanceFilter)
        {
            var filter = _filterBuilder.Empty;
            object transitGroup = new object();
            if (performanceFilter != null)
            {
                filter = _globalFilter.ApplyPerformanceFilter(_filterBuilder, filter, performanceFilter);
                DateType dateType = DateType.Arrival;
                if (performanceFilter.ShipmentDateBy.ToLower() == "eta") dateType = DateType.Arrival;
                if (performanceFilter.ShipmentDateBy.ToLower() == "etd") dateType = DateType.Departure;

                transitGroup = await _performanceAggregations.ActualTransitTimeGroup(filter, _universalShipmentCollection);
            }
            return transitGroup;
        }





        ////
        /// control tower
        /// 

        public async Task<object> GetRelatedKeyFigure(ControlTowerFilterDto? controlTowerFilter, DateType dateType, string countryCode, string currencyCode, string start, string end)
        {
            object data = new object();
            data = await _subShipmentChecker.GetRelatedKeyFigures(_universalShipmentCollection, controlTowerFilter, dateType, start, end, countryCode, currencyCode);
            return data;
        }
        public async Task<HistoryDevelopmentDto> GetCountriesHistoryDev(ControlTowerFilterDto? controlTowerFilter,
        DateType dateType, string countryName, string start, string end, string countryCode, string currencyCode)
        {
            HistoryDevelopmentDto resultDto = await _tradeLaneAggregations.GetHistoryDevelopmentByCountries(controlTowerFilter,
        dateType, countryName, start, end, countryCode, currencyCode);

            return resultDto;

        }

        public async Task<HistoryDevelopmentDto> GetPortHistoryDev(ControlTowerFilterDto? controlTowerFilter,
        DateType dateType, string portName, string start, string end, string countryCode, string currencyCode)
        {
            HistoryDevelopmentDto resultDto = await _tradeLaneAggregations.GetHistoryDevelopmentByPort(controlTowerFilter,
        dateType, portName, start, end, countryCode, currencyCode);

            return resultDto;

        }

        public async Task<HistoryDevelopmentDto> GetLaneHistoryDev(ControlTowerFilterDto? controlTowerFilter,
   DateType dateType, string laneName, string start, string end, string countryCode, string currencyCode)
        {
            HistoryDevelopmentDto resultDto = await _tradeLaneAggregations.GetHistoryDevelopmentByLane(controlTowerFilter,
        dateType, laneName, start, end, countryCode, currencyCode);

            return resultDto;

        }

        public async Task<List<CountryCTDTO>> GetCountry(ControlTowerFilterDto? controlTowerFilter, DateType dateType, string countryCode, string currencyCode, string start, string end)
        {
            List<CountryCTDTO> resultDto = await _tradeLaneAggregations.GetCountry(controlTowerFilter,
        dateType, countryCode, currencyCode, start, end);

            return resultDto;
        }

        public async Task<List<PortCTDTO>> GetPort(ControlTowerFilterDto? controlTowerFilter, DateType dateType, string countryCode, string currencyCode, string start, string end)
        {
            List<PortCTDTO> resultDto = await _tradeLaneAggregations.GetPort(controlTowerFilter,
        dateType, countryCode, currencyCode, start, end);

            return resultDto;
        }

        public async Task<List<LaneCTDTO>> GetLane(ControlTowerFilterDto? controlTowerFilter, DateType dateType, string countryCode, string currencyCode, string start, string end)
        {
            List<LaneCTDTO> resultDto = await _tradeLaneAggregations.GetLane(controlTowerFilter,
        dateType, countryCode, currencyCode, start, end);

            return resultDto;
        }


        public async Task<List<SalesCTDTO>> GetSales(ControlTowerFilterDto? controlTowerFilter, DateType dateType, string countryCode, string start, string end, string currencyCode)
        {
            List<SalesCTDTO> resultDto = await _salesAggregations.GetSales(controlTowerFilter,
        dateType, countryCode, start, end, currencyCode);

            return resultDto;
        }

        public async Task<List<SalesCTDTO>> GetSalesOrg(ControlTowerFilterDto? controlTowerFilter, DateType dateType, string countryCode, string start, string end, string currencyCode)
        {
            List<SalesCTDTO> resultDto = await _salesAggregations.GetSalesOrg(controlTowerFilter,
        dateType, countryCode, start, end, currencyCode);

            return resultDto;
        }

        public async Task<HistoryDevelopmentDto> GetSalesHistoryDev(ControlTowerFilterDto? controlTowerFilter,
    DateType dateType, string salesStaffName, string start, string end, string countryCode, string currencyCode)
        {
            HistoryDevelopmentDto resultDto = await _salesAggregations.GetHistoryDevelopmentBySales(controlTowerFilter,
        dateType, salesStaffName, start, end, countryCode, currencyCode);

            return resultDto;
        }

        public async Task<HistoryDevelopmentDto> GetSalesOrgHistoryDev(ControlTowerFilterDto? controlTowerFilter,
 DateType dateType, string salesOrgName, string start, string end, string countryCode, string currencyCode)
        {
            HistoryDevelopmentDto resultDto = await _salesAggregations.GetHistoryDevelopmentBySalesOrg(controlTowerFilter,
        dateType, salesOrgName, start, end, countryCode, currencyCode);

            return resultDto;
        }

        public async Task<OverallSalesDto> GetOverallSales(ControlTowerFilterDto? controlTowerFilter, DateType dateType, string start, string end, string countryCode, string currencyCode)
        {
            OverallSalesDto resultDto = await _salesAggregations.GetOverallSales(controlTowerFilter,
        dateType, start, end, countryCode, currencyCode);

            return resultDto;
        }

        public async Task<OverallSalesDto> GetOverallSales(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter, string countryCode, string currencyCode)
        {
            OverallSalesDto resultDto = await _salesAggregations.GetOverallSales(controlTowerFilter,performanceFilter ,countryCode, currencyCode);
            return resultDto;
        }
        public async Task<OverallSalesDto> GetOverallSalesOrg(ControlTowerFilterDto? controlTowerFilter, DateType dateType, string start, string end, string countryCode, string currencyCode)
        {
            OverallSalesDto resultDto = await _salesAggregations.GetOverallSalesOrg(controlTowerFilter,
        dateType, start, end, countryCode, currencyCode);

            return resultDto;
        }
        public async Task<HistorySplitDto> GetHistorySplitBySalesStaff(ControlTowerFilterDto? controlTowerFilter,
        DateType dateType, string salesStaffName, string countryCode, string start, string end, string currencyCode
    )
        {
            HistorySplitDto resultDto = await _salesAggregations.GetHistorySplitBySalesStaff(controlTowerFilter, dateType, salesStaffName, countryCode, start, end, currencyCode);

            return resultDto;
        }

        public async Task<HistorySplitDto> GetHistorySplitBySalesOrg(ControlTowerFilterDto? controlTowerFilter,
      DateType dateType, string salesOrgName, string countryCode, string start, string end, string currencyCode
  )
        {
            HistorySplitDto resultDto = await _salesAggregations.GetHistorySplitBySalesOrg(controlTowerFilter, dateType, salesOrgName, countryCode, start, end, currencyCode);

            return resultDto;
        }

        public async Task<List<CustomerCTDTO>> GetCustomer(ControlTowerFilterDto? controlTowerFilter, DateType dateType, string countryCode, string start, string end, string currency)
        {
            CustomerAggregationQuery aggregationQuery = new CustomerAggregationQuery(controlTowerFilter, dateType, countryCode, start, end, currency);
            var results = await _universalShipmentCollection.AggregateAsync<BsonDocument>(aggregationQuery.BuildQuery());
            var listCustomerDTO = new List<CustomerCTDTO>();

            await results.ForEachAsync(result =>
            {
                var document = result.AsBsonDocument;
                double currentShipment = 0; ;
                double currentRevenue = 0.0;
                double currentVolume = 0.0;
                double currentGp = 0.0;

                var current = document.GetValue("Current", null);
                if (current != null)
                {
                    var currentDoc = current.AsBsonDocument;

                    currentShipment = currentDoc.GetValue("Shipment", 0).AsInt32;
                    currentRevenue = currentDoc.GetValue("Revenue", 0.0).AsDouble;
                    currentVolume = currentDoc.GetValue("Volume", 0.0).AsDouble;
                    currentGp = currentDoc.GetValue("Gp", 0.0).AsDouble;
                }

                var change = result.GetValue("Change", null);
                var changeStatus = new ChangesDto();
                if (change != null)
                {
                    var itemDoc = change.AsBsonDocument;
                    var changeShipment = itemDoc.GetValue("Shipment", null);
                    if (changeShipment != null)
                    {
                        var shipmentDoc = changeShipment.AsBsonDocument;
                        double shipmentVal = shipmentDoc.GetValue("Value", 0).AsInt32;
                        double shipmentPercent = shipmentDoc.GetValue("Percentage", 0.0).AsDouble;
                        changeStatus.Shipment = new PercentageValue(shipmentVal, shipmentPercent);
                    }

                    var changeRevenue = itemDoc.GetValue("Revenue", null);
                    if (changeRevenue != null)
                    {
                        var revDoc = changeRevenue.AsBsonDocument;
                        double revVal = revDoc.GetValue("Value", 0.0).AsDouble;
                        double revPercent = revDoc.GetValue("Percentage", 0.0).AsDouble;
                        changeStatus.Revenue = new PercentageValue(revVal, revPercent);
                    }

                    var changeVolume = itemDoc.GetValue("Volume", null);
                    if (changeVolume != null)
                    {
                        var volDoc = changeVolume.AsBsonDocument;
                        double volVal = volDoc.GetValue("Value", 0.0).AsDouble;
                        double volPercent = volDoc.GetValue("Percentage", 0.0).AsDouble;
                        changeStatus.Volume = new PercentageValue(volVal, volPercent);
                    }

                    var changeGp = itemDoc.GetValue("Gp", null);
                    if (changeGp != null)
                    {
                        var gpDoc = changeGp.AsBsonDocument;
                        double gpVal = gpDoc.GetValue("Value", 0.0).AsDouble;
                        double gpPercent = gpDoc.GetValue("Percentage", 0.0).AsDouble;
                        changeStatus.Gp = new PercentageValue(gpVal, gpPercent);
                    }

                }

                CustomerCTDTO customerCTDTO = new CustomerCTDTO();
                customerCTDTO.Name = result.GetValue("Name").AsString;
                customerCTDTO.Changes = changeStatus;
                customerCTDTO.Current = new PeriodStatus(currentShipment, currentRevenue, currentVolume, currentGp);

                double prevShipment = 0;
                double prevRevenue = 0.0;
                double prevVolume = 0.0;
                double prevGp = 0.0;

                var prevElement = result.GetValue("Previous", null);
                if (prevElement != null)
                {
                    var prev = prevElement.AsBsonDocument;

                    prevShipment = prev.GetValue("Shipment", 0).AsInt32;
                    prevRevenue = prev.GetValue("Revenue", 0.0).AsDouble;
                    prevVolume = prev.GetValue("Volume", 0.0).AsDouble;
                    prevGp = prev.GetValue("Gp", 0.0).AsDouble;

                }

                customerCTDTO.Previous = new PeriodStatus(prevShipment, prevRevenue, prevVolume, prevGp);

                listCustomerDTO.Add(customerCTDTO);
            });

            return listCustomerDTO;
        }

        public async Task<List<BranchCTDTO>> GetBranch(ControlTowerFilterDto? controlTowerFilter,
        DateType dateType, string countryCode, string start, string end, string currency)
        {
            OverviewBranchAggregationQuery pipeline = new OverviewBranchAggregationQuery(controlTowerFilter, dateType, countryCode, start, end, currency);
            var results = await _universalShipmentCollection.AggregateAsync<BsonDocument>(pipeline.BuildQuery());
            var listBranch = new List<BranchCTDTO>();
            var branchDTO = new BranchCTDTO();
            branchDTO.Current = new BranchPeriod("Current", string.Empty);
            branchDTO.Previous = new BranchPeriod("Previous", string.Empty);
            branchDTO.Changes = new BranchChanges
            {
                Gp = new BranchItemChanges(),
                Revenue = new BranchItemChanges(),
                Volume = new BranchItemChanges(),
                Shipment = new BranchItemChanges()
            };

            await results.ForEachAsync(result =>
            {
                var document = result.AsBsonDocument;
                var currents = document.GetValue("Current", null);
                var previous = document.GetValue("Previous", null);
                if (currents != null)
                {
                    var currentDoc = currents.AsBsonArray;
                    foreach (var current in currentDoc)
                    {
                        var currentDocItem = current.AsBsonDocument;
                        var period = currentDocItem.GetValue("Period", "").AsString;
                        var org = currentDocItem.GetValue("Org", "").AsString;
                        var shipment = currentDocItem.GetValue("Shipment", 0).AsInt32;
                        var gp = currentDocItem.GetValue("Gp", 0.0).AsDouble;
                        var revenue = currentDocItem.GetValue("Revenue", 0.0).AsDouble;
                        var volume = currentDocItem.GetValue("Volume", 0.0).AsDouble;
                        var currentBranch = new BranchPeriod(period, org, shipment, revenue, volume, gp);

                        var bDto = new BranchCTDTO();
                        bDto.Current = currentBranch;


                        if (previous != null)
                        {
                            var previousDoc = previous.AsBsonArray;
                            foreach (var previousItem in previousDoc)
                            {
                                var previousDocItem = previousItem.AsBsonDocument;
                                var prevorg = previousDocItem.GetValue("Org", "").AsString;
                                if (org.Equals(prevorg))
                                {
                                    var prevPeriod = previousDocItem.GetValue("Period", "").AsString;
                                    var prevShipment = previousDocItem.GetValue("Shipment", 0).AsInt32;
                                    var prevGp = previousDocItem.GetValue("Gp", 0.0).AsDouble;
                                    var prevRevenue = previousDocItem.GetValue("Revenue", 0.0).AsDouble;
                                    var prevVolume = previousDocItem.GetValue("Volume", 0.0).AsDouble;

                                    var previousBranch = new BranchPeriod(prevPeriod, prevorg, prevShipment, prevRevenue, prevVolume, prevGp);
                                    bDto.Previous = previousBranch;

                                }


                            }

                        }

                        var branch = document.GetValue("Branch", null);
                        if (branch != null)
                        {
                            var branchDoc = branch.AsBsonArray;
                            foreach (var branchItem in branchDoc)
                            {
                                if (branchItem != null)
                                {
                                    var branchItemDoc = branchItem.AsBsonDocument;
                                    var code = branchItemDoc.GetValue("Code", 0).AsString;
                                    if (code.Equals(org))
                                    {
                                        var name = branchItemDoc.GetValue("Name", 0.0).AsString;
                                        bDto.Branch = new Branch(code, name);

                                    }
                                }
                            }

                        }

                        listBranch.Add(bDto);
                    }
                }



                // var changes = document.GetValue("Changes", null);
                // if (changes != null)
                // {
                //     var changesDoc = changes.AsBsonDocument;
                //     var changesItem = new BranchChanges();
                //     var shipment = changesDoc.GetValue("Shipment", null);
                //     if (shipment != null)
                //     {
                //         var shipmentDoc = shipment.AsBsonDocument;
                //         var value = shipmentDoc.GetValue("Value", 0).AsInt32;
                //         var percent = shipmentDoc.GetValue("Percent", 0.0).AsDouble;
                //         changesItem.Shipment = new BranchItemChanges(value, percent);
                //     }

                //     var revenue = changesDoc.GetValue("Revenue", null);
                //     if (revenue != null)
                //     {
                //         var revenueDoc = revenue.AsBsonDocument;
                //         var value = revenueDoc.GetValue("Value", 0.0).AsDouble;
                //         var percent = revenueDoc.GetValue("Percent", 0.0).AsDouble;
                //         changesItem.Revenue = new BranchItemChanges(value, percent);
                //     }

                //     var volume = changesDoc.GetValue("Volume", null);
                //     if (volume != null)
                //     {
                //         var volumeDoc = volume.AsBsonDocument;
                //         var value = volumeDoc.GetValue("Value", 0.0).AsDouble;
                //         var percent = volumeDoc.GetValue("Percent", 0.0).AsDouble;
                //         changesItem.Volume = new BranchItemChanges(value, percent);
                //     }

                //     var gp = changesDoc.GetValue("Gp", null);
                //     if (gp != null)
                //     {
                //         var gpDoc = gp.AsBsonDocument;
                //         var value = gpDoc.GetValue("Value", 0.0).AsDouble;
                //         var percent = gpDoc.GetValue("Percent", 0.0).AsDouble;
                //         changesItem.Gp = new BranchItemChanges(value, percent);
                //     }

                //     branchDTO.Changes = changesItem;
                // }




            });


            listBranch.ForEach(item =>
            {
                var changesItem = new BranchChanges();
                // shipment
                if (item.Current != null)
                {
                    var shipmentValue = item.Current.Shipment - (item.Previous != null ? item.Previous.Shipment : 0);
                    var shipmentPercent = (item.Previous != null ? item.Previous.Shipment : 0) <= 0 ? 0.0 : (shipmentValue / item.Previous.Shipment) * 100;
                    changesItem.Shipment = new BranchItemChanges(shipmentValue, shipmentPercent);


                    // revenue
                    var revenueValue = item.Current.Revenue - (item.Previous != null ? item.Previous.Revenue : 0.0);
                    var revenuePercent = (item.Previous != null ? item.Previous.Revenue : 0) <= 0 ? 0.0 : (revenueValue / item.Previous.Revenue) * 100;
                    changesItem.Revenue = new BranchItemChanges(revenueValue, revenuePercent);

                    // volume
                    var volumeValue = item.Current.Volume - (item.Previous != null ? item.Previous.Volume : 0.0);
                    var volumePercent = (item.Previous != null ? item.Previous.Volume : 0.0) <= 0 ? 0.0 : (volumeValue / item.Previous.Volume) * 100;
                    changesItem.Volume = new BranchItemChanges(volumeValue, volumePercent);

                    // gp
                    var gpValue = item.Current.Gp - (item.Previous != null ? item.Previous.Gp : 0.0);
                    var gpPercent = (item.Previous != null ? item.Previous.Gp : 0.0) <= 0 ? 0.0 : (gpValue / item.Previous.Gp) * 100;
                    changesItem.Gp = new BranchItemChanges(gpValue, gpPercent);


                    item.Changes = changesItem;
                }
            });

            return listBranch;
        }

        public async Task<List<AgentCTDTO>> GetAgent(ControlTowerFilterDto? controlTowerFilter, DateType dateType,
        string countryCode, string start, string end, string currency)
        {
            OverviewAgentAggregationQuery pipeline = new OverviewAgentAggregationQuery(controlTowerFilter, dateType, countryCode, start, end, currency);
            var results = await _universalShipmentCollection.AggregateAsync<BsonDocument>(pipeline.BuildQuery());
            var listAgentDTO = new List<AgentCTDTO>();

            await results.ForEachAsync(result =>
            {
                var currentElement = result.GetValue("Current", null).AsBsonDocument;
                var change = result.GetValue("Change").AsBsonDocument;

                var changeShipment = change.GetValue("Shipment").AsBsonDocument;
                var changeRevenue = change.GetValue("Revenue").AsBsonDocument;
                var changeVolume = change.GetValue("Volume").AsBsonDocument;
                var changeGp = change.GetValue("Gp").AsBsonDocument;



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

                AgentCTDTO agentCTDTO = new AgentCTDTO();
                agentCTDTO.Name = result.GetValue("Name").AsString;
                agentCTDTO.Changes = changeStatus;

                if (currentElement != null)
                {
                    var current = currentElement.AsBsonDocument;
                    double shipment = current.GetValue("Shipment", 0).AsInt32;
                    double revenue = current.GetValue("Revenue", 0.0).AsDouble;
                    double volume = current.GetValue("Volume", 0.0).AsDouble;
                    double gp = current.GetValue("Gp", 0.0).AsDouble;
                    agentCTDTO.Current = new PeriodStatus(shipment, revenue, volume, gp);
                }

                var prevElement = result.GetValue("Previous", null).AsBsonDocument;
                if (prevElement != null)
                {
                    var prev = prevElement.AsBsonDocument;
                    double prevShipment = prev.GetValue("Shipment").AsInt32;
                    double prevRevenue = prev.GetValue("Revenue").AsDouble;
                    double prevVolume = prev.GetValue("Volume").AsDouble;
                    double prevGp = prev.GetValue("Gp").AsDouble;
                    agentCTDTO.Previous = new PeriodStatus(prevShipment, prevRevenue, prevVolume, prevGp);
                }

                listAgentDTO.Add(agentCTDTO);
            });

            return listAgentDTO;
        }

        public async Task<CustomerHistoryDevelopmentDto> GetCustHistoryDev(ControlTowerFilterDto? controlTowerFilter,
        DateType dateType, string countryCode, string start, string end, string companyName, string currency)
        {
            DateTime startDate = DateTime.Parse(start);
            DateTime endDate = DateTime.Parse(end);
            DateTime prevStartDate = startDate.AddYears(-1);
            DateTime prevEndDate = endDate.AddYears(-1);

            OverviewCustomerHistoryAggregationQuery pipeline = new OverviewCustomerHistoryAggregationQuery(controlTowerFilter, dateType, countryCode
            , start, end, companyName, currency);
            var results = await _universalShipmentCollection.AggregateAsync<BsonDocument>(pipeline.BuildQuery());
            CustomerHistoryDevelopmentDto response = new CustomerHistoryDevelopmentDto();
            int ovShipment = 0;
            double ovRevenue = 0.0;
            double ovGp = 0.0;
            double ovVolume = 0.0;


            await results.ForEachAsync(result =>
            {
                var currentElement = result.GetValue("Current", null);
                var prevElement = result.GetValue("Previous", null);

                if (currentElement != null)
                {
                    var current = currentElement.AsBsonDocument;
                    string period = current.GetValue("Period", string.Empty).AsString;
                    var itemArray = current.GetValue("Items", null);

                    PeriodHistory currentPeriod = new PeriodHistory();
                    currentPeriod.Period = period;

                    if (itemArray != null)
                    {
                        var items = itemArray.AsBsonArray;
                        List<ItemHistory> listItems = new List<ItemHistory>();
                        foreach (var item in items)
                        {
                            var elemen = item.AsBsonDocument;
                            string label = elemen.GetValue("Label", string.Empty).AsString;
                            var shipment = elemen.GetValue("Shipment", 0).AsInt32;
                            var volume = elemen.GetValue("Volume", 0.0).AsDouble;
                            var gp = elemen.GetValue("Gp", 0.0).AsDouble;
                            var rev = elemen.GetValue("Revenue", 0.0).AsDouble;

                            ItemHistory itemHistory = new ItemHistory(label, shipment, rev, volume, gp);
                            listItems.Add(itemHistory);
                        }

                        var allShipment = 0;
                        var allRevenue = 0.0;
                        var allGp = 0.0;
                        var allVolume = 0.0;

                        if (listItems.Count > 0)
                        {
                            allShipment = listItems.Sum(x => x.Shipment);
                            allRevenue = listItems.Sum(x => x.Revenue);
                            allGp = listItems.Sum(x => x.Gp);
                            allVolume = listItems.Sum(x => x.Volume);

                            ovShipment = allShipment / listItems.Count;
                            ovRevenue = allRevenue / listItems.Count;
                            ovVolume = allVolume / listItems.Count;
                            ovGp = allGp / listItems.Count;

                        }

                        currentPeriod.Items = listItems;
                    }

                    response.Current = currentPeriod;
                    response.AvgGp = ovGp;
                    response.AvgRevenue = ovRevenue;
                    response.AvgShipment = ovShipment;
                    response.AvgVolume = ovVolume;
                }

                if (prevElement != null)
                {
                    var previous = prevElement.AsBsonDocument;
                    string period = previous.GetValue("Period", string.Empty).AsString;
                    var itemArray = previous.GetValue("Items", null);

                    PeriodHistory prevPeriod = new PeriodHistory();
                    prevPeriod.Period = period;

                    if (itemArray != null)
                    {
                        var items = itemArray.AsBsonArray;
                        List<ItemHistory> listItems = new List<ItemHistory>();

                        foreach (var item in items)
                        {
                            var elemen = item.AsBsonDocument;
                            string label = elemen.GetValue("Label", string.Empty).AsString;
                            var shipment = elemen.GetValue("Shipment", 0).AsInt32;
                            var volume = elemen.GetValue("Volume", 0.0).AsDouble;
                            var gp = elemen.GetValue("Gp", 0.0).AsDouble;
                            var rev = elemen.GetValue("Revenue", 0.0).AsDouble;

                            ItemHistory itemHistory = new ItemHistory(label, shipment, rev, volume, gp);
                            listItems.Add(itemHistory);
                        }

                        prevPeriod.Items = listItems;
                    }

                    response.Previous = prevPeriod;
                }

            });

            return response;
        }

        public async Task<BranchHistoryDevelopmentDto> GetBranchHistoryDev(ControlTowerFilterDto? controlTowerFilter,
        DateType dateType, string countryCode, string start, string end, string branch, string currency)
        {
            OverviewBranchHistoryAggregationQuery pipeline = new OverviewBranchHistoryAggregationQuery(controlTowerFilter, dateType
            , countryCode, start, end, currency, branch);

            var results = await _universalShipmentCollection.AggregateAsync<BsonDocument>(pipeline.BuildQuery());
            BranchHistoryDevelopmentDto branchHistoryDevelopmentDto = new BranchHistoryDevelopmentDto();

            await results.ForEachAsync(result =>
            {
                var currentAvgRev = 0.0;
                var currentAvgGp = 0.0;
                var currentAvgVolume = 0.0;
                var currentAvgShipment = 0.0;

                var prevAvgRev = 0.0;
                var prevAvgGp = 0.0;
                var prevAvgVolume = 0.0;
                var prevAvgShipment = 0.0;

                var document = result.AsBsonDocument;
                var currents = document.GetValue("Currents", null);
                var previous = document.GetValue("Previous", null);
                var listCurrents = new List<BranchItemPeriod>();
                var listPrevs = new List<BranchItemPeriod>();
                string currentPeriod = string.Empty;
                string previousPeriod = string.Empty;
                BranchHistoryPeriod branchHistoryPeriodCurrent = new BranchHistoryPeriod();
                BranchHistoryPeriod branchHistoryPeriodPrevious = new BranchHistoryPeriod();

                if (currents != null)
                {
                    var items = currents.AsBsonArray;
                    foreach (var item in items)
                    {
                        var itemDoc = item.AsBsonDocument;
                        currentPeriod = itemDoc.GetValue("Period", "").AsString;
                        var label = itemDoc.GetValue("Label", "").AsString;
                        var revenue = itemDoc.GetValue("Revenue", 0.0).AsDouble;
                        var gp = itemDoc.GetValue("Gp", 0.0).AsDouble;
                        var volume = itemDoc.GetValue("Volume", 0.0).AsDouble;
                        var shipment = itemDoc.GetValue("Shipment", 0).AsInt32;

                        var itemModel = new BranchItemPeriod(currentPeriod, label, shipment, revenue, volume, gp);
                        listCurrents.Add(itemModel);
                    }

                    var currentsRev = items.Where(x => x != null).Select(x =>
                     {
                         var xDoc = x.AsBsonDocument;
                         return xDoc.GetValue("Revenue", 0.0).AsDouble;
                     }).Sum();

                    var currentsGp = items.Where(x => x != null).Select(x =>
                     {
                         var xDoc = x.AsBsonDocument;
                         return xDoc.GetValue("Gp", 0.0).AsDouble;
                     }).Sum();

                    var currentsVol = items.Where(x => x != null).Select(x =>
                    {
                        var xDoc = x.AsBsonDocument;
                        return xDoc.GetValue("Volume", 0.0).AsDouble;
                    }).Sum();

                    var currentsShipment = items.Where(x => x != null).Select(x =>
                    {
                        var xDoc = x.AsBsonDocument;
                        return xDoc.GetValue("Shipment", 0.0).AsInt32;
                    }).Sum();

                    currentAvgRev = (items.Count > 0) ? currentsRev / items.Count : 0.0;
                    currentAvgGp = (items.Count > 0) ? currentsGp / items.Count : 0.0;
                    currentAvgVolume = (items.Count > 0) ? currentsVol / items.Count : 0.0;
                    currentAvgShipment = (items.Count > 0) ? (double)currentsShipment / items.Count : 0.0;

                    branchHistoryPeriodCurrent.Items = listCurrents;
                    branchHistoryPeriodCurrent.Period = currentPeriod;
                }

                if (previous != null)
                {
                    var items = previous.AsBsonArray;
                    foreach (var item in items)
                    {
                        var itemDoc = item.AsBsonDocument;
                        previousPeriod = itemDoc.GetValue("Period", "").AsString;
                        var label = itemDoc.GetValue("Label", "").AsString;
                        var revenue = itemDoc.GetValue("Revenue", 0.0).AsDouble;
                        var gp = itemDoc.GetValue("Gp", 0.0).AsDouble;
                        var volume = itemDoc.GetValue("Volume", 0.0).AsDouble;
                        var shipment = itemDoc.GetValue("Shipment", 0).AsInt32;

                        var itemModel = new BranchItemPeriod(previousPeriod, label, shipment, revenue, volume, gp);
                        listPrevs.Add(itemModel);
                    }

                    var prevRev = items.Where(x => x != null).Select(x =>
                     {
                         var xDoc = x.AsBsonDocument;
                         return xDoc.GetValue("Revenue", 0.0).AsDouble;
                     }).Sum();

                    var prevGp = items.Where(x => x != null).Select(x =>
                     {
                         var xDoc = x.AsBsonDocument;
                         return xDoc.GetValue("Gp", 0.0).AsDouble;
                     }).Sum();

                    var prevVol = items.Where(x => x != null).Select(x =>
                    {
                        var xDoc = x.AsBsonDocument;
                        return xDoc.GetValue("Volume", 0.0).AsDouble;
                    }).Sum();

                    var prevShipment = items.Where(x => x != null).Select(x =>
                    {
                        var xDoc = x.AsBsonDocument;
                        return xDoc.GetValue("Shipment", 0.0).AsInt32;
                    }).Sum();

                    prevAvgRev = (items.Count > 0) ? prevRev / items.Count : 0.0;
                    prevAvgGp = (items.Count > 0) ? prevGp / items.Count : 0.0;
                    prevAvgVolume = (items.Count > 0) ? prevVol / items.Count : 0.0;
                    prevAvgShipment = (items.Count > 0) ? (double)prevShipment / items.Count : 0.0;

                    branchHistoryPeriodPrevious.Period = previousPeriod;
                    branchHistoryPeriodPrevious.Items = listPrevs;
                }

                var changeShipment = currentAvgShipment - prevAvgShipment;
                var changeRev = currentAvgRev - prevAvgRev;
                var changeVolume = currentAvgVolume - prevAvgVolume;
                var changeGp = currentAvgGp - prevAvgGp;

                branchHistoryDevelopmentDto.Changes = new BranchItemChangesPeriod(changeShipment, changeRev, changeVolume, changeGp);

                branchHistoryDevelopmentDto.AvgGp = currentAvgGp;
                branchHistoryDevelopmentDto.AvgRevenue = currentAvgRev;
                branchHistoryDevelopmentDto.AvgShipment = currentAvgShipment;
                branchHistoryDevelopmentDto.AvgVolume = currentAvgVolume;
                branchHistoryDevelopmentDto.Current = branchHistoryPeriodCurrent;
                branchHistoryDevelopmentDto.Previous = branchHistoryPeriodPrevious;

            });

            return branchHistoryDevelopmentDto;
        }

        public async Task<AgentHistoryDevelopmentDto> GetAgentHistoryDev(ControlTowerFilterDto? controlTowerFilter,
        DateType dateType, string countryCode, string start, string end, string agentName, string currency)
        {
            OverviewAgentHistoryAggregationQuery pipeline = new OverviewAgentHistoryAggregationQuery(controlTowerFilter, dateType, countryCode, start, end, currency, agentName);
            var results = await _universalShipmentCollection.AggregateAsync<BsonDocument>(pipeline.BuildQuery());
            AgentHistoryDevelopmentDto response = new AgentHistoryDevelopmentDto();
            int ovShipment = 0;
            double ovRevenue = 0.0;
            double ovGp = 0.0;
            double ovVolume = 0.0;

            await results.ForEachAsync(result =>
            {
                var currentElement = result.GetValue("Current", null);
                var prevElement = result.GetValue("Previous", null);

                if (currentElement != null)
                {
                    var current = currentElement.AsBsonDocument;
                    string period = current.GetValue("Period", "Current").AsString;
                    var itemArray = current.GetValue("Items", null);

                    PeriodHistory currentPeriod = new PeriodHistory();
                    currentPeriod.Period = period;

                    if (itemArray != null)
                    {
                        int counter = 0;
                        int counterShipment = 0;
                        double counterRevenue = 0.0;
                        double counterGp = 0.0;
                        double counterVolume = 0.0;

                        var items = itemArray.AsBsonArray;
                        List<ItemHistory> listItems = new List<ItemHistory>();
                        foreach (var item in items)
                        {
                            var elemen = item.AsBsonDocument;
                            string label = elemen.GetValue("Label", string.Empty).AsString;
                            var shipment = elemen.GetValue("Shipment", 0).AsInt32;
                            var volume = elemen.GetValue("Volume", 0.0).AsDouble;
                            var gp = elemen.GetValue("Gp", 0.0).AsDouble;
                            var rev = elemen.GetValue("Revenue", 0.0).AsDouble;

                            counterShipment += shipment;
                            counterRevenue += rev;
                            counterGp += gp;
                            counterVolume += volume;

                            ItemHistory itemHistory = new ItemHistory(label, shipment, rev, volume, gp);
                            listItems.Add(itemHistory);
                            counter += 1;
                        }

                        currentPeriod.Items = listItems;

                        ovShipment = counterShipment / counter;
                        ovRevenue = counterRevenue / counter;
                        ovVolume = counterVolume / counter;
                        ovGp = counterGp / counter;
                        currentPeriod.Items = listItems;
                    }

                    response.Current = currentPeriod;
                    response.AvgGp = ovGp;
                    response.AvgRevenue = ovRevenue;
                    response.AvgShipment = ovShipment;
                    response.AvgVolume = ovVolume;
                }

                if (prevElement != null)
                {
                    var previous = prevElement.AsBsonDocument;
                    string period = previous.GetValue("Period", "Previous").AsString;
                    var itemArray = previous.GetValue("Items", null);

                    PeriodHistory prevPeriod = new PeriodHistory();
                    prevPeriod.Period = period;

                    if (itemArray != null)
                    {
                        var items = itemArray.AsBsonArray;
                        List<ItemHistory> listItems = new List<ItemHistory>();

                        foreach (var item in items)
                        {
                            var elemen = item.AsBsonDocument;
                            string label = elemen.GetValue("Label", string.Empty).AsString;
                            var shipment = elemen.GetValue("Shipment", 0).AsInt32;
                            var volume = elemen.GetValue("Volume", 0.0).AsDouble;
                            var gp = elemen.GetValue("Gp", 0.0).AsDouble;
                            var rev = elemen.GetValue("Revenue", 0.0).AsDouble;

                            ItemHistory itemHistory = new ItemHistory(label, shipment, rev, volume, gp);
                            listItems.Add(itemHistory);
                        }

                        prevPeriod.Items = listItems;
                    }

                    response.Previous = prevPeriod;
                }

            });


            return response;
        }

        public async Task<OverviewSplitHistoryControlTowerDto> GetAgentHistorySplit(ControlTowerFilterDto? controlTowerFilter, DateType dateType, string countryCode,
        string start, string end, string agentName, string currency)
        {

            AgentHistorySplitAggregationQuery pipeline = new AgentHistorySplitAggregationQuery(controlTowerFilter,
                                                                dateType, countryCode, start, end, agentName, currency);

            var results = await _universalShipmentCollection.AggregateAsync<BsonDocument>(pipeline.BuildQuery());
            OverviewSplitHistoryControlTowerDto overviewSplitHistoryControlTowerDto = new OverviewSplitHistoryControlTowerDto();
            List<SplitHistory> listHistory = new List<SplitHistory>();

            await results.ForEachAsync(result =>
            {
                var itemDoc = result.AsBsonDocument;
                if (itemDoc != null)
                {
                    SplitHistory splitHistory = new SplitHistory();
                    var period = itemDoc.GetValue("Period", string.Empty).AsString;
                    var datas = itemDoc.GetValue("Data", null);
                    List<ItemSplit> itemsHistory = new List<ItemSplit>();
                    if (datas != null)
                    {
                        var items = datas.AsBsonArray;
                        foreach (var itemData in items)
                        {
                            var elemen = itemData.AsBsonDocument;
                            string category = elemen.GetValue("Category", string.Empty).AsString;
                            var shipment = elemen.GetValue("Shipment", 0).AsInt32;
                            var volume = elemen.GetValue("Volume", 0.0).AsDouble;
                            var gp = elemen.GetValue("Gp", 0.0).AsDouble;


                            var rev = elemen.GetValue("Revenue", 0.0).AsDouble;
                            itemsHistory.Add(new ItemSplit(category, shipment, rev, volume, gp));
                        }
                    }
                    splitHistory.Period = period;
                    splitHistory.Items = itemsHistory;

                    listHistory.Add(splitHistory);
                }

            });

            overviewSplitHistoryControlTowerDto.Datas = listHistory;

            return overviewSplitHistoryControlTowerDto;
        }

        public async Task<OverviewSplitHistoryControlTowerDto> GetBranchHistorySplit(ControlTowerFilterDto? controlTowerFilter
        , DateType dateType, string start, string end, string branchName, string countryCode, string currency)
        {
            BranchHistorySplitAggregationQuery pipeline = new BranchHistorySplitAggregationQuery(controlTowerFilter,
                                                                dateType, countryCode, start, end, branchName, currency);

            var results = await _universalShipmentCollection.AggregateAsync<BsonDocument>(pipeline.BuildQuery());
            OverviewSplitHistoryControlTowerDto overviewSplitHistoryControlTowerDto = new OverviewSplitHistoryControlTowerDto();
            List<SplitHistory> listHistory = new List<SplitHistory>();

            await results.ForEachAsync(result =>
            {
                var itemDoc = result.AsBsonDocument;
                if (itemDoc != null)
                {
                    SplitHistory splitHistory = new SplitHistory();
                    var period = itemDoc.GetValue("Period", string.Empty).AsString;
                    var datas = itemDoc.GetValue("Data", null);
                    List<ItemSplit> itemsHistory = new List<ItemSplit>();
                    if (datas != null)
                    {
                        var items = datas.AsBsonArray;
                        foreach (var itemData in items)
                        {
                            var elemen = itemData.AsBsonDocument;
                            string category = elemen.GetValue("Category", string.Empty).AsString;
                            var shipment = elemen.GetValue("Shipment", 0).AsInt32;
                            var volume = elemen.GetValue("Volume", 0.0).AsDouble;
                            var gp = elemen.GetValue("Gp", 0.0).AsDouble;


                            var rev = elemen.GetValue("Revenue", 0.0).AsDouble;
                            itemsHistory.Add(new ItemSplit(category, shipment, rev, volume, gp));
                        }
                    }
                    splitHistory.Period = period;
                    splitHistory.Items = itemsHistory;

                    listHistory.Add(splitHistory);
                }

            });


            var currentRevLocal = 0.0;
            var currentGpLocal = 0.0;
            var currentVolLocal = 0.0;
            var currentShipLocal = 0.0;

            var currentRevNom = 0.0;
            var currentGpNom = 0.0;
            var currentVolNom = 0.0;
            var currentShipNom = 0.0;

            var prevRevLocal = 0.0;
            var prevGpLocal = 0.0;
            var prevVolLocal = 0.0;
            var prevShipLocal = 0.0;

            var prevRevNom = 0.0;
            var prevGpNom = 0.0;
            var prevVolNom = 0.0;
            var prevShipNom = 0.0;

            var currents = listHistory.Where(x => x.Period.Equals("Current"))
                                  .Select(x => x.Items).FirstOrDefault();

            var prevs = listHistory.Where(x => x.Period.Equals("Previous"))
                                  .Select(x => x.Items).FirstOrDefault();

            if (currents != null)
            {
                currentRevLocal = currents.Where(x => x.Category.Equals("Local Control")).Select(x => x.Revenue).FirstOrDefault(0.0);
                currentGpLocal = currents.Where(x => x.Category.Equals("Local Control")).Select(x => x.Gp).FirstOrDefault(0.0);
                currentVolLocal = currents.Where(x => x.Category.Equals("Local Control")).Select(x => x.Volume).FirstOrDefault(0.0);
                currentShipLocal = currents.Where(x => x.Category.Equals("Local Control")).Select(x => x.Shipment).FirstOrDefault(0);

                currentRevNom = currents.Where(x => x.Category.Equals("Nominator")).Select(x => x.Revenue).FirstOrDefault(0.0);
                currentGpNom = currents.Where(x => x.Category.Equals("Nominator")).Select(x => x.Gp).FirstOrDefault(0.0);
                currentVolNom = currents.Where(x => x.Category.Equals("Nominator")).Select(x => x.Volume).FirstOrDefault(0.0);
                currentShipNom = currents.Where(x => x.Category.Equals("Nominator")).Select(x => x.Shipment).FirstOrDefault(0);
            }

            if (prevs != null)
            {
                prevRevLocal = prevs.Where(x => x.Category.Equals("Local Control")).Select(x => x.Revenue).FirstOrDefault(0.0);
                prevGpLocal = prevs.Where(x => x.Category.Equals("Local Control")).Select(x => x.Gp).FirstOrDefault(0.0);
                prevVolLocal = prevs.Where(x => x.Category.Equals("Local Control")).Select(x => x.Volume).FirstOrDefault(0.0);
                prevShipLocal = prevs.Where(x => x.Category.Equals("Local Control")).Select(x => x.Shipment).FirstOrDefault(0);

                prevRevNom = prevs.Where(x => x.Category.Equals("Nominator")).Select(x => x.Revenue).FirstOrDefault(0.0);
                prevGpNom = prevs.Where(x => x.Category.Equals("Nominator")).Select(x => x.Gp).FirstOrDefault(0.0);
                prevVolNom = prevs.Where(x => x.Category.Equals("Nominator")).Select(x => x.Volume).FirstOrDefault(0.0);
                prevShipNom = prevs.Where(x => x.Category.Equals("Nominator")).Select(x => x.Shipment).FirstOrDefault(0);
            }

            var rev = currentRevLocal - prevRevLocal;
            var gp = currentGpLocal - prevGpLocal;
            var vol = currentVolLocal - prevVolLocal;
            var ship = currentShipLocal - prevShipLocal;

            var revNom = currentRevNom - prevRevNom;
            var gpNom = currentGpNom - prevGpNom;
            var volNom = currentVolNom - prevVolNom;
            var shipNom = currentShipNom - prevShipNom;

            Changes changes = new Changes();
            changes.Local = new HistorySplitRecord(ship, rev, vol, gp);
            changes.Nominator = new HistorySplitRecord(shipNom, revNom, volNom, gpNom);

            overviewSplitHistoryControlTowerDto.Datas = listHistory;
            overviewSplitHistoryControlTowerDto.Changes = changes;

            return overviewSplitHistoryControlTowerDto;

        }

        public async Task<OverviewSplitHistoryControlTowerDto> GetCustHistorySplit(ControlTowerFilterDto? controlTowerFilter
        , DateType dateType, string start, string end, string custName, string countryCode, string currency)
        {
            CustHistorySplitAggregationQuery pipeline = new CustHistorySplitAggregationQuery(controlTowerFilter,
                                                                 dateType, countryCode, start, end, custName, currency);
            var results = await _universalShipmentCollection.AggregateAsync<BsonDocument>(pipeline.BuildQuery());
            OverviewSplitHistoryControlTowerDto overviewSplitHistoryControlTowerDto = new OverviewSplitHistoryControlTowerDto();
            List<SplitHistory> listHistory = new List<SplitHistory>();

            await results.ForEachAsync(result =>
            {
                var itemDoc = result.AsBsonDocument;
                if (itemDoc != null)
                {
                    SplitHistory splitHistory = new SplitHistory();
                    var period = itemDoc.GetValue("Period", string.Empty).AsString;
                    var datas = itemDoc.GetValue("Data", null);
                    List<ItemSplit> itemsHistory = new List<ItemSplit>();
                    if (datas != null)
                    {
                        var items = datas.AsBsonArray;
                        foreach (var itemData in items)
                        {
                            var elemen = itemData.AsBsonDocument;
                            string category = elemen.GetValue("Category", string.Empty).AsString;
                            var shipment = elemen.GetValue("Shipment", 0).AsInt32;
                            var volume = elemen.GetValue("Volume", 0.0).AsDouble;
                            var gp = elemen.GetValue("Gp", 0.0).AsDouble;


                            var rev = elemen.GetValue("Revenue", 0.0).AsDouble;
                            itemsHistory.Add(new ItemSplit(category, shipment, rev, volume, gp));
                        }
                    }
                    splitHistory.Period = period;
                    splitHistory.Items = itemsHistory;

                    listHistory.Add(splitHistory);
                }

            });

            if (listHistory.Count > 0)
            {
                string local = "Local Control";
                string nominator = "Nominator";
                var shipmentCurrent = 0;
                var revenueCurrent = 0.0;
                var gpCurrent = 0.0;
                var volumeCurrent = 0.0;

                var shipmentNomCurrent = 0;
                var revenueNomCurrent = 0.0;
                var gpNomCurrent = 0.0;
                var volumeNomCurrent = 0.0;

                var shipmentPrev = 0;
                var revenuePrev = 0.0;
                var gpPrev = 0.0;
                var volumePrev = 0.0;

                var shipmentNomPrev = 0;
                var revenueNomPrev = 0.0;
                var gpNomPrev = 0.0;
                var volumeNomPrev = 0.0;

                var listItemCurrent = listHistory.Where(x => x.Items.Count > 0 && x.Period.Equals("Current"));
                if (listItemCurrent.Count() > 0)
                {
                    var items = listItemCurrent.Select(x => x.Items).FirstOrDefault();
                    if (items != null)
                    {
                        shipmentCurrent = items.Where(x => x.Category.Equals(local)).Select(x => x.Shipment).Sum();
                        revenueCurrent = items.Where(x => x.Category.Equals(local)).Select(x => x.Revenue).Sum();
                        gpCurrent = items.Where(x => x.Category.Equals(local)).Select(x => x.Gp).Sum();
                        volumeCurrent = items.Where(x => x.Category.Equals(local)).Select(x => x.Volume).Sum();

                        shipmentNomCurrent = items.Where(x => x.Category.Equals(nominator)).Select(x => x.Shipment).Sum();
                        revenueNomCurrent = items.Where(x => x.Category.Equals(nominator)).Select(x => x.Revenue).Sum();
                        gpNomCurrent = items.Where(x => x.Category.Equals(nominator)).Select(x => x.Gp).Sum();
                        volumeNomCurrent = items.Where(x => x.Category.Equals(nominator)).Select(x => x.Volume).Sum();
                    }
                }

                var listItemPrevious = listHistory.Where(x => x.Items.Count > 0 && x.Period.Equals("Previous"));
                if (listItemPrevious.Count() > 0)
                {
                    var items = listItemPrevious.Select(x => x.Items).FirstOrDefault();
                    if (items != null)
                    {

                        shipmentPrev = items.Where(x => x.Category.Equals(local)).Select(x => x.Shipment).Sum();
                        revenuePrev = items.Where(x => x.Category.Equals(local)).Select(x => x.Revenue).Sum();
                        gpPrev = items.Where(x => x.Category.Equals(local)).Select(x => x.Gp).Sum();
                        volumePrev = items.Where(x => x.Category.Equals(local)).Select(x => x.Volume).Sum();

                        shipmentNomPrev = items.Where(x => x.Category.Equals(nominator)).Select(x => x.Shipment).Sum();
                        revenueNomPrev = items.Where(x => x.Category.Equals(nominator)).Select(x => x.Revenue).Sum();
                        gpNomPrev = items.Where(x => x.Category.Equals(nominator)).Select(x => x.Gp).Sum();
                        volumeNomPrev = items.Where(x => x.Category.Equals(nominator)).Select(x => x.Volume).Sum();
                    }
                }

                var localShipment = shipmentCurrent - shipmentPrev;
                var localRev = revenueCurrent - revenuePrev;
                var localGp = gpCurrent - gpPrev;
                var localVolume = volumeCurrent - volumePrev;

                var nomShipment = shipmentNomCurrent - shipmentNomPrev;
                var nomRev = revenueNomCurrent - revenueNomPrev;
                var nomGp = gpNomCurrent - gpNomPrev;
                var nomVolume = volumeNomCurrent - volumeNomPrev;

                Changes changes = new Changes();
                changes.Local = new HistorySplitRecord(localShipment, localRev, localVolume, localGp);
                changes.Nominator = new HistorySplitRecord(nomShipment, nomRev, nomVolume, nomGp);

                overviewSplitHistoryControlTowerDto.Changes = changes;
            }

            overviewSplitHistoryControlTowerDto.Datas = listHistory;

            return overviewSplitHistoryControlTowerDto;
        }


        public async Task<TradeLanesCarrierDto> GetTradeLanesCarrier(ControlTowerFilterDto? controlTowerFilter, DateType dateType, string start, string end, string countryCode, string currencyCode)
        {
            TradeLanesCarrierDto resultDto = await _tradeLaneAggregations.GetCarrierAggregation(controlTowerFilter, dateType, start, end, countryCode, currencyCode);

            return resultDto;
        }

        public async Task<HistorySplitDto> GetTradeLanesHistorySplitByCountry(ControlTowerFilterDto? controlTowerFilter,
            DateType dateType, string countryName, string countryCode, string currencyCode, string start, string end
        )
        {
            HistorySplitDto resultDto = await _tradeLaneAggregations.GetHistorySplitByCountry(controlTowerFilter, dateType, countryName, countryCode, currencyCode, start, end);

            return resultDto;
        }

        public async Task<HistorySplitDto> GetTradeLanesHistorySplitByPort(ControlTowerFilterDto? controlTowerFilter,
            DateType dateType, string portName, string countryCode, string currencyCode, string start, string end
        )
        {
            HistorySplitDto resultDto = await _tradeLaneAggregations.GetHistorySplitByPort(controlTowerFilter, dateType, portName, countryCode, currencyCode, start, end);

            return resultDto;
        }

        public async Task<HistorySplitDto> GetTradeLanesHistorySplitByLanes(ControlTowerFilterDto? controlTowerFilter,
            DateType dateType, string regionName, string countryCode, string currencyCode, string start, string end
        )
        {
            HistorySplitDto resultDto = await _tradeLaneAggregations.GetHistorySplitByLanes(controlTowerFilter, dateType, regionName, countryCode, currencyCode, start, end);

            return resultDto;
        }

        public async Task<OverallCustomer> GetCTCustomerOverallValue(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter, string currencyCode, string countryCode)
        {
            ControlTowerCustomerRepository controlTowerCustomerRepository = new ControlTowerCustomerRepository(_universalShipmentCollection);
            var result = await controlTowerCustomerRepository.GetOverallCustomer(controlTowerFilter, performanceFilter, currencyCode, countryCode);
            return result;
        }

        public async Task<TradeLanesRegionDto> GetTradeLanesRegion(ControlTowerFilterDto? controlTowerFilter, DateType dateType, string countryCode, string currencyCode, string start, string end)
        {
            TradeLanesRegionDto resultDto = await _tradeLaneAggregations.GetRegionAggregation(controlTowerFilter, dateType, countryCode, currencyCode, start, end);

            return resultDto;
        }

        public async Task<OrgHistorySplitDto> GetCTCustomerOrgHistorySplit(ControlTowerFilterDto? controlTowerFilter, DateType dateType, string start, string end, string companyName, string countryCode, string currencyCode)
        {
            ControlTowerCustomerRepository controlTowerCustomerRepository = new ControlTowerCustomerRepository(_universalShipmentCollection);
            var result = await controlTowerCustomerRepository.GetOrgHistorySplit(controlTowerFilter, dateType, start, end, companyName, countryCode, currencyCode);
            return result;
        }

        public async Task<FinanceOutstandingDto> GetCTFinanceOutstandingInvoices(ControlTowerFilterDto? controlTowerFilter, DateType dateType, string start, string end, string dateDource, string countryCode, string currencyCode)
        {
            var result = await _controlTowerFinanceRepository.GetFinanceInvoiceOutstanding(controlTowerFilter, dateType, start, end, dateDource, countryCode, currencyCode);
            return result;
        }

        public async Task<object> GetRelatedKeyFigure(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter, string countryCode, string currencyCode)
        {
            object data = new object();
            data = await _subShipmentChecker.GetRelatedKeyFigures(_universalShipmentCollection, controlTowerFilter, performanceFilter, countryCode, currencyCode);
            return data;
        }

        public async Task<List<SalesCTDTO>> GetSales(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter, string countryCode, string currencyCode)
        {
            List<SalesCTDTO> resultDto = await _salesAggregations.GetSales(controlTowerFilter,performanceFilter, countryCode, currencyCode);

            return resultDto;
        }

        public async Task<HistoryDevelopmentDto> GetSalesHistoryDev(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter, string salesStaffName, string countryCode, string currencyCode)
        {
            return await _salesAggregations.GetSalesHistoryDev(controlTowerFilter, performanceFilter, salesStaffName, countryCode, currencyCode);
        }

        public async Task<OrgHistoryDevelopmentDto> GetCTCustomerOrgHistoryValue(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter, string companyName, string country, string currency)
        {
            ControlTowerCustomerRepository controlTowerCustomerRepository = new ControlTowerCustomerRepository(_universalShipmentCollection);
            var result = await controlTowerCustomerRepository.GetCompanyHistoryDevelopment(controlTowerFilter,performanceFilter, companyName, country, currency);
            return result;
        }

        public async Task<OrgHistorySplitDto> GetCTCustomerOrgHistorySplit(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter, string companyName, string countryCode, string currencyCode)
        {
            ControlTowerCustomerRepository controlTowerCustomerRepository = new ControlTowerCustomerRepository(_universalShipmentCollection);
            var result = await controlTowerCustomerRepository.GetOrgHistorySplit(controlTowerFilter,performanceFilter, companyName, countryCode, currencyCode);
            return result;
        }

        public async Task<HistorySplitDto> GetHistorySplitBySalesStaff(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter, string salesStaffName, string countryCode, string currencyCode)
        {
            return await _salesAggregations.GetHistorySplitBySalesStaff(controlTowerFilter, performanceFilter, salesStaffName, countryCode, currencyCode);
        }

        public async Task<List<object>> GetAllContainers()
        {
            return await _shipmentAggregation.GetAllContainerNumbers(_universalShipmentCollection);
        }

        public async Task<TradeLanesRegionDto> GetTradeLanesRegion(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter, string countryCode, string currencyCode)
        {
            return await _tradeLaneAggregations.GetRegionAggregation(controlTowerFilter, performanceFilter, countryCode, currencyCode);
        }
    }
}
