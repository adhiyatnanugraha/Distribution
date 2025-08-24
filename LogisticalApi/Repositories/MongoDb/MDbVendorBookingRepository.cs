using System.Text.RegularExpressions;
using CargowiseLibrary.UniversalShipment;
using LogisticalApi.Aggregations;
using LogisticalApi.Dtos;
using LogisticalApi.Dtos.BookingData;
using LogisticalApi.Dtos.Pagination;
using LogisticalApi.Helpers;
using LogisticalApi.Models;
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
    public class MDbVendorBookingRepository : IMDbVendorBookingRepository
    {
        private const string _collectionName = "VendorBooking";
        private readonly IMongoCollection<CargowiseBookingShipment> _vendorBookingCollection;
        private readonly IMongoCollection<CargowiseUniversalDocumentRequest> _universalDocumentRequestCollection;
        private readonly IMDbNativeOrganizationRepository _nativeOrganizationRepository;
        private readonly BookingAggregation _bookingAggregation;
        private readonly GlobalFilter _globalFilter;
        private readonly FilterDefinitionBuilder<CargowiseBookingShipment> _filterBuilder = Builders<CargowiseBookingShipment>.Filter;
        public MDbVendorBookingRepository(IMongoClient mongoClient, IOptions<AppSettings> appSettings,BookingAggregation bookingAggregation,GlobalFilter globalFilter, ShipmentAggregation shipmentAggregation,IMDbNativeOrganizationRepository organizationRepository,SubShipmentChecker subShipmentChecker, BookingShipmentChecker bookingShipmentChecker, MilestoneChecker milestoneChecker)

        {
            IMongoDatabase database = mongoClient.GetDatabase(appSettings.Value.DbName);
            _vendorBookingCollection = database.GetCollection<CargowiseBookingShipment>(_collectionName);
            _universalDocumentRequestCollection = database.GetCollection<CargowiseUniversalDocumentRequest>("UniversalDocument");
            _bookingAggregation = bookingAggregation;
            _globalFilter = globalFilter;
            _nativeOrganizationRepository = organizationRepository;
        }
        public CargowiseBookingShipment CreateVendorBooking(CargowiseBookingShipment univ)
        {
            _vendorBookingCollection.InsertOne(univ);
            return GetVendorBooking(univ.Id);
        }

        public FilterDefinition<CargowiseBookingShipment> checkFilter(FilterDefinition<CargowiseBookingShipment> filter, FilterBooking search)
        {
            List<FilterDefinition<CargowiseBookingShipment>> filters = new List<FilterDefinition<CargowiseBookingShipment>>() { filter };

            if (search.BookingNo != null)
            {
                var BookingNo = _filterBuilder.Regex(item => item.DataSourceBookingKey, new BsonRegularExpression(string.Format("/{0}/i", search.BookingNo)));
                filters.Add(BookingNo);
            }
            if (search.Description != null)
            {
                var Description = _filterBuilder.Regex(item => item.ImportantShipment.Product, new BsonRegularExpression(string.Format("/{0}/i", search.Description)));

                filters.Add(Description);
            }
            if (search.shipperRef != null)
            {
                var shipperRef = _filterBuilder.Regex(item => item.ImportantShipment.ShipperRef, new BsonRegularExpression(string.Format("/{0}/i", search.shipperRef)));

                filters.Add(shipperRef);
            }
            if (search.Origin != null)
            {
                var Origin = _filterBuilder.Regex(item => item.ImportantShipment.Origin, new BsonRegularExpression(string.Format("/{0}/i", search.Origin)));

                filters.Add(Origin);
            }
            if (search.Destination != null)
            {
                var Destination = _filterBuilder.Regex(item => item.ImportantShipment.Destination, new BsonRegularExpression(string.Format("/{0}/i", search.Destination)));

                filters.Add(Destination);
            }
            if (search.ETD != null)
            {
                var ETD = _filterBuilder.Regex(item => item.ImportantShipment.ETD, new BsonRegularExpression(string.Format("/{0}/i", search.ETD)));

                filters.Add(ETD);
            }
            if (search.ETA != null)
            {
                var ETA = _filterBuilder.Regex(item => item.ImportantShipment.ETA, new BsonRegularExpression(string.Format("/{0}/i", search.ETA)));

                filters.Add(ETA);
            }
            if (search.LastMilestoneDesc != null)
            {
                var LastMilestoneDesc = _filterBuilder.Regex(item => item.ImportantShipment.LastMilestoneDesc, new BsonRegularExpression(string.Format("/{0}/i", search.LastMilestoneDesc)));

                filters.Add(LastMilestoneDesc);
            }
            var result = _filterBuilder.And(filters);
            return result;
        }

        public IEnumerable<CargowiseBookingShipment> VendorBookingSearch(string search, string organization, string role)
        {
            var filter = _filterBuilder.Empty;


            // * SEARCH ANY COLUMN IN TABLE

            filter |= _filterBuilder.Regex(item => item.DataSourceBookingKey, new BsonRegularExpression(search, "i"));

            filter |= _filterBuilder.Regex(item => item.ImportantShipment.HouseBill, new BsonRegularExpression(search, "i"));
            filter |= _filterBuilder.Regex(item => item.ImportantShipment.ContainerNo, new BsonRegularExpression(search, "i"));
            filter |= _filterBuilder.Regex(item => item.ImportantShipment.ContainerType, new BsonRegularExpression(search, "i"));
            filter |= _filterBuilder.Regex(item => item.ImportantShipment.ShipperRef, new BsonRegularExpression(search, "i"));
            filter |= _filterBuilder.Regex(item => item.ImportantShipment.ETA, new BsonRegularExpression(search, "i"));
            filter |= _filterBuilder.Regex(item => item.ImportantShipment.ETD, new BsonRegularExpression(search, "i"));
            filter |= _filterBuilder.Regex(item => item.ImportantShipment.Product, new BsonRegularExpression(search, "i"));
            filter |= _filterBuilder.Regex(item => item.ImportantShipment.ProductCode, new BsonRegularExpression(search, "i"));
            filter |= _filterBuilder.Regex(item => item.ImportantShipment.Vessel, new BsonRegularExpression(search, "i"));
            filter |= _filterBuilder.Regex(item => item.ImportantShipment.Importer, new BsonRegularExpression(search, "i"));
            filter |= _filterBuilder.Regex(item => item.ImportantShipment.Origin, new BsonRegularExpression(search, "i"));
            filter |= _filterBuilder.Regex(item => item.ImportantShipment.Destination, new BsonRegularExpression(search, "i"));
            filter |= _filterBuilder.Regex(item => item.ImportantShipment.QP, new BsonRegularExpression(search, "i"));
            filter |= _filterBuilder.Regex(item => item.ImportantShipment.IFIP, new BsonRegularExpression(search, "i"));
            filter |= _filterBuilder.Regex(item => item.ImportantShipment.EidoCarrier, new BsonRegularExpression(search, "i"));

            var filtered = _vendorBookingCollection.Find(filter).ToList();

            var filteredList = filtered.Where(x => x.ImportantShipment.Importer == organization).ToList();
            return filteredList;
        }
        public IEnumerable<CargowiseBookingShipment> BookingTest(FilterBooking search, string organization, string role)
        {

            var filter = _filterBuilder.Empty;
            var checkedFilter = checkFilter(filter, search);

            List<CargowiseBookingShipment> filtered = new List<CargowiseBookingShipment>();

            filtered = _vendorBookingCollection.Find(checkedFilter).ToList();
            bool tellMe = filtered.Count() > 0;
            // if client match organization
            var filteredList = filtered.Where(x => x.ImportantShipment.Importer == organization).ToList();
            return filteredList;
        }
        public IEnumerable<CargowiseBookingShipment> VendorBookingFilter(List<FilterShipment> filterData, string organization, string role)
        {
            var filter = _filterBuilder.Empty;
            if (filterData != null)
            {
                foreach (var data in filterData)
                {
                    filter = FilterDataForBookingShipment(filter, data);
                }
            }

            var filtered = _vendorBookingCollection.Find(filter).ToList();

            var filteredList = filtered.Where(x => x.ImportantShipment.Importer == organization).ToList();
            return filteredList;
        }
        private FilterDefinition<CargowiseBookingShipment> FilterDataForBookingShipment(FilterDefinition<CargowiseBookingShipment> filter, FilterShipment data)
        {
            if (!string.IsNullOrEmpty(data.Value))
            {
                filter = CommonFilterForBookingShipment(filter, data);
            }

            if (data.FilterName == "Shipper Name")
            {

                //  * Importer
                if (!string.IsNullOrEmpty(data.Value))
                {
                    switch (data.FilterType)
                    {
                        case "exact":
                            filter &= _filterBuilder.Regex(item => item.ImportantShipment.Importer, new BsonRegularExpression("^" + data.Value + "$", "i"));
                            break;
                        case "starts with":
                            filter &= _filterBuilder.Regex(item => item.ImportantShipment.Importer, new BsonRegularExpression("^" + data.Value + ".*", "i"));
                            break;
                        case "contain":
                            filter &= _filterBuilder.Regex(item => item.ImportantShipment.Importer, new BsonRegularExpression(data.Value, "i"));
                            break;
                        case "not equal":
                            filter &= _filterBuilder.Regex(item => item.ImportantShipment.Importer, new BsonRegularExpression("^" + "(" + "?!" + data.Value + "$" + ")", "i"));
                            break;
                        case "not starting":
                            filter &= _filterBuilder.Regex(item => item.ImportantShipment.Importer, new BsonRegularExpression("^" + "(" + "?!" + data.Value + ".*" + ")", "i"));
                            break;
                        case "not contain":
                            filter &= _filterBuilder.Regex(item => item.ImportantShipment.Importer, new BsonRegularExpression("^" + "(" + "?!" + data.Value + ")", "i"));
                            break;
                        default:
                            // just ignore
                            break;
                    }
                }

                // * CONSIGNEE

                if (!string.IsNullOrEmpty(data.Value2))
                {
                    switch (data.FilterType)
                    {
                        case "exact":
                            filter &= _filterBuilder.Regex(item => item.ImportantShipment.Importer, new BsonRegularExpression("^" + data.Value + "$", "i"));
                            break;
                        case "starts with":
                            filter &= _filterBuilder.Regex(item => item.ImportantShipment.Importer, new BsonRegularExpression("^" + data.Value + ".*", "i"));
                            break;
                        case "contain":
                            filter &= _filterBuilder.Regex(item => item.ImportantShipment.Importer, new BsonRegularExpression(data.Value, "i"));
                            break;
                        case "not equal":
                            filter &= _filterBuilder.Regex(item => item.ImportantShipment.Importer, new BsonRegularExpression("^" + "(" + "?!" + data.Value + "$" + ")", "i"));
                            break;
                        case "not starting":
                            filter &= _filterBuilder.Regex(item => item.ImportantShipment.Importer, new BsonRegularExpression("^" + "(" + "?!" + data.Value + ".*" + ")", "i"));
                            break;
                        case "not contain":
                            filter &= _filterBuilder.Regex(item => item.ImportantShipment.Importer, new BsonRegularExpression("^" + "(" + "?!" + data.Value + ")", "i"));
                            break;
                        default:
                            // just ignore
                            break;
                    }
                }

            }

            return filter;
        }
        private FilterDefinition<CargowiseBookingShipment> CommonFilterForBookingShipment(FilterDefinition<CargowiseBookingShipment> filter, FilterShipment data)
        {
            var dataFilters = new[] {
                new MongoDbCommonFilter<CargowiseBookingShipment> {
                    FilterName = "Job No.",
                    Field = item => item.ImportantShipment.JobNumber
                },
                new MongoDbCommonFilter<CargowiseBookingShipment> {
                    FilterName = "Vessel",
                    Field = item => item.ImportantShipment.Vessel
                },
                new MongoDbCommonFilter<CargowiseBookingShipment> {
                    FilterName = "House Bill",
                    Field = item => item.ImportantShipment.HouseBill
                },
                new MongoDbCommonFilter<CargowiseBookingShipment> {
                    FilterName = "Container Number",
                    Field = item => item.ImportantShipment.ContainerNo
                },
                new MongoDbCommonFilter<CargowiseBookingShipment> {
                    FilterName = "Container Type",
                    Field = item => item.ImportantShipment.ContainerType
                },
                new MongoDbCommonFilter<CargowiseBookingShipment> {
                    FilterName = "Product Description",
                    Field = item => item.ImportantShipment.Product
                },
                new MongoDbCommonFilter<CargowiseBookingShipment> {
                    FilterName = "Product Code",
                    Field = item => item.ImportantShipment.ProductCode
                },
                new MongoDbCommonFilter<CargowiseBookingShipment> {
                    FilterName = "Shipper Ref",
                    Field = item => item.ImportantShipment.ShipperRef
                },
                new MongoDbCommonFilter<CargowiseBookingShipment> {
                    FilterName = "Order Number",
                    Field = item => item.ImportantShipment.OrderNumber
                },
                new MongoDbCommonFilter<CargowiseBookingShipment> {
                    FilterName = "Origin",
                    Field = item => item.ImportantShipment.Origin
                },
                new MongoDbCommonFilter<CargowiseBookingShipment> {
                    FilterName = "Destination",
                    Field = item => item.ImportantShipment.Destination
                },
                new MongoDbCommonFilter<CargowiseBookingShipment> {
                    FilterName = "Q.P.",
                    Field = item => item.ImportantShipment.QP
                },
                new MongoDbCommonFilter<CargowiseBookingShipment> {
                    FilterName = "IFIP",
                    Field = item => item.ImportantShipment.IFIP
                },
                new MongoDbCommonFilter<CargowiseBookingShipment> {
                    FilterName = "EIDO to Carrier",
                    Field = item => item.ImportantShipment.EidoCarrier
                }
            };

            foreach (var dataFilter in dataFilters)
            {
                if (dataFilter.FilterName != data.FilterName)
                {
                    continue;
                }

                filter = CommonFilter(filter, data, dataFilter);
            }

            filter = FilterEstimatedTimeRelatedForBookingShipment(filter, data);

            return filter;
        }
        private FilterDefinition<CargowiseBookingShipment> FilterEstimatedTimeRelatedForBookingShipment(FilterDefinition<CargowiseBookingShipment> filter, FilterShipment data)
        {
            if (data.FilterName == "ETD")
            {
                var dateToday = DateTime.Today;

                switch (data.FilterType)
                {
                    case "Today":
                        filter &= _filterBuilder.Eq(item => item.ImportantShipment.ETD, dateToday.ToString());
                        break;
                    case "This Week":
                        var sundayOfWeek = dateToday.AddDays(-(int)dateToday.DayOfWeek).ToString();
                        var saturdayOfWeek = dateToday.AddDays(-(int)dateToday.DayOfWeek + (int)DayOfWeek.Saturday).ToString();

                        filter &= _filterBuilder.Gte(item => item.ImportantShipment.ETD, sundayOfWeek.ToString());
                        filter &= _filterBuilder.Lte(item => item.ImportantShipment.ETD, saturdayOfWeek.ToString());
                        break;
                    case "Yesterday":
                        var yesterday = dateToday.AddDays(-1);
                        filter &= _filterBuilder.Eq(item => item.ImportantShipment.ETD, yesterday.ToString());
                        break;
                    case "Last Week":
                        var sundayOfLastWeek = dateToday.AddDays(-(int)dateToday.DayOfWeek - 6).ToString();
                        var saturdayOfLastWeek = dateToday.AddDays(-(int)dateToday.DayOfWeek + (int)DayOfWeek.Saturday - 6).ToString();

                        filter &= _filterBuilder.Gte(item => item.ImportantShipment.ETD, sundayOfLastWeek.ToString());
                        filter &= _filterBuilder.Lte(item => item.ImportantShipment.ETD, saturdayOfLastWeek.ToString());
                        break;
                    case "Last 7 Days":
                        var last7 = dateToday.AddDays(-7);

                        filter &= _filterBuilder.Gte(item => item.ImportantShipment.ETD, last7.ToString());
                        filter &= _filterBuilder.Lte(item => item.ImportantShipment.ETD, dateToday.ToString());
                        break;
                    case "Last 14 Days":
                        var last14 = dateToday.AddDays(-14);

                        filter &= _filterBuilder.Gte(item => item.ImportantShipment.ETD, last14.ToString());
                        filter &= _filterBuilder.Lte(item => item.ImportantShipment.ETD, dateToday.ToString());
                        break;
                    case "Last Month":
                        var lastMonth = dateToday.AddMonths(-1);

                        filter &= _filterBuilder.Gte(item => item.ImportantShipment.ETD, lastMonth.ToString());
                        filter &= _filterBuilder.Lte(item => item.ImportantShipment.ETD, dateToday.ToString());
                        break;
                    case "Last Calendar Month":
                        var month = new DateTime(dateToday.Year, dateToday.Month, 1);
                        var firstDayOfLastMonth = month.AddMonths(-1);
                        var lastDayOfLastMonth = month.AddDays(-1);

                        filter &= _filterBuilder.Gte(item => item.ImportantShipment.ETD, firstDayOfLastMonth.ToString());
                        filter &= _filterBuilder.Lte(item => item.ImportantShipment.ETD, lastDayOfLastMonth.ToString());
                        break;
                    case "Last 2 Mths.":
                        var last2month = dateToday.AddMonths(-2);

                        filter &= _filterBuilder.Gte(item => item.ImportantShipment.ETD, last2month.ToString());
                        filter &= _filterBuilder.Lte(item => item.ImportantShipment.ETD, dateToday.ToString());
                        break;
                    case "Last 3 Mths.":
                        var last3month = dateToday.AddMonths(-3);

                        filter &= _filterBuilder.Gte(item => item.ImportantShipment.ETD, last3month.ToString());
                        filter &= _filterBuilder.Lte(item => item.ImportantShipment.ETD, dateToday.ToString());
                        break;
                    case "Last 6 Mths.":
                        var last6month = dateToday.AddMonths(-6);

                        filter &= _filterBuilder.Gte(item => item.ImportantShipment.ETD, last6month.ToString());
                        filter &= _filterBuilder.Lte(item => item.ImportantShipment.ETD, dateToday.ToString());
                        break;
                    case "Last 12 Mths.":
                        var last12month = dateToday.AddMonths(-12);

                        filter &= _filterBuilder.Gte(item => item.ImportantShipment.ETD, last12month.ToString());
                        filter &= _filterBuilder.Lte(item => item.ImportantShipment.ETD, dateToday.ToString());
                        break;
                    case "In the Past":

                        filter &= _filterBuilder.Lt(item => item.ImportantShipment.ETD, dateToday.ToString());
                        break;
                    case "Tomorrow":
                        var tomorrow = dateToday.AddDays(1);
                        filter &= _filterBuilder.Eq(item => item.ImportantShipment.ETD, tomorrow.ToString());
                        break;
                    case "Next Week":
                        var sundayOfNextWeek = dateToday.AddDays(-(int)dateToday.DayOfWeek + 7).ToString();
                        var saturdayOfNextWeek = dateToday.AddDays(-(int)dateToday.DayOfWeek + (int)DayOfWeek.Saturday + 7).ToString();

                        filter &= _filterBuilder.Gte(item => item.ImportantShipment.ETD, sundayOfNextWeek.ToString());
                        filter &= _filterBuilder.Lte(item => item.ImportantShipment.ETD, saturdayOfNextWeek.ToString());
                        break;
                    case "Next 7 Days":
                        var next7 = dateToday.AddDays(7);

                        filter &= _filterBuilder.Gte(item => item.ImportantShipment.ETD, dateToday.ToString());
                        filter &= _filterBuilder.Lte(item => item.ImportantShipment.ETD, next7.ToString());
                        break;
                    case "Next 14 Days":
                        var next14 = dateToday.AddDays(14);

                        filter &= _filterBuilder.Gte(item => item.ImportantShipment.ETD, dateToday.ToString());
                        filter &= _filterBuilder.Lte(item => item.ImportantShipment.ETD, next14.ToString());
                        break;
                    case "Next Month":
                        var nextMonth = dateToday.AddMonths(1);

                        filter &= _filterBuilder.Gte(item => item.ImportantShipment.ETD, dateToday.ToString());
                        filter &= _filterBuilder.Lte(item => item.ImportantShipment.ETD, nextMonth.ToString());
                        break;
                    case "Next Calendar Month":
                        var monthNext = new DateTime(dateToday.Year, dateToday.Month + 2, 1);
                        var firstDayOfNextMonth = monthNext.AddMonths(-1);
                        var lastDayOfNextMonth = monthNext.AddDays(-1);

                        filter &= _filterBuilder.Gte(item => item.ImportantShipment.ETD, firstDayOfNextMonth.ToString());
                        filter &= _filterBuilder.Lte(item => item.ImportantShipment.ETD, lastDayOfNextMonth.ToString());
                        break;
                    case "Next 2 Mths.":
                        var next2month = dateToday.AddMonths(2);

                        filter &= _filterBuilder.Gte(item => item.ImportantShipment.ETD, dateToday.ToString());
                        filter &= _filterBuilder.Lte(item => item.ImportantShipment.ETD, next2month.ToString());
                        break;
                    case "Next 3 Mths.":
                        var next3month = dateToday.AddMonths(3);

                        filter &= _filterBuilder.Gte(item => item.ImportantShipment.ETD, dateToday.ToString());
                        filter &= _filterBuilder.Lte(item => item.ImportantShipment.ETD, next3month.ToString());
                        break;
                    case "Next 6 Mths.":
                        var next6month = dateToday.AddMonths(6);

                        filter &= _filterBuilder.Gte(item => item.ImportantShipment.ETD, dateToday.ToString());
                        filter &= _filterBuilder.Lte(item => item.ImportantShipment.ETD, next6month.ToString());
                        break;
                    case "Next 12 Mths.":
                        var next12month = dateToday.AddMonths(12);

                        filter &= _filterBuilder.Gte(item => item.ImportantShipment.ETD, dateToday.ToString());
                        filter &= _filterBuilder.Lte(item => item.ImportantShipment.ETD, next12month.ToString());
                        break;
                    case "In the Future":

                        filter &= _filterBuilder.Gt(item => item.ImportantShipment.ETD, dateToday.ToString());
                        break;
                    default:
                        // just ignore
                        break;
                }
            }
            if (data.FilterName == "ETA")
            {
                var dateToday = DateTime.Today;

                switch (data.FilterType)
                {
                    case "Today":
                        filter &= _filterBuilder.Eq(item => item.ImportantShipment.ETA, dateToday.ToString());
                        break;
                    case "This Week":
                        var sundayOfWeek = dateToday.AddDays(-(int)dateToday.DayOfWeek).ToString();
                        var saturdayOfWeek = dateToday.AddDays(-(int)dateToday.DayOfWeek + (int)DayOfWeek.Saturday).ToString();

                        filter &= _filterBuilder.Gte(item => item.ImportantShipment.ETA, sundayOfWeek.ToString());
                        filter &= _filterBuilder.Lte(item => item.ImportantShipment.ETA, saturdayOfWeek.ToString());
                        break;
                    case "Yesterday":
                        var yesterday = dateToday.AddDays(-1);
                        filter &= _filterBuilder.Eq(item => item.ImportantShipment.ETA, yesterday.ToString());
                        break;
                    case "Last Week":
                        var sundayOfLastWeek = dateToday.AddDays(-(int)dateToday.DayOfWeek - 6).ToString();
                        var saturdayOfLastWeek = dateToday.AddDays(-(int)dateToday.DayOfWeek + (int)DayOfWeek.Saturday - 6).ToString();

                        filter &= _filterBuilder.Gte(item => item.ImportantShipment.ETA, sundayOfLastWeek.ToString());
                        filter &= _filterBuilder.Lte(item => item.ImportantShipment.ETA, saturdayOfLastWeek.ToString());
                        break;
                    case "Last 7 Days":
                        var last7 = dateToday.AddDays(-7);

                        filter &= _filterBuilder.Gte(item => item.ImportantShipment.ETA, last7.ToString());
                        filter &= _filterBuilder.Lte(item => item.ImportantShipment.ETA, dateToday.ToString());
                        break;
                    case "Last 14 Days":
                        var last14 = dateToday.AddDays(-14);

                        filter &= _filterBuilder.Gte(item => item.ImportantShipment.ETA, last14.ToString());
                        filter &= _filterBuilder.Lte(item => item.ImportantShipment.ETA, dateToday.ToString());
                        break;
                    case "Last Month":
                        var lastMonth = dateToday.AddMonths(-1);

                        filter &= _filterBuilder.Gte(item => item.ImportantShipment.ETA, lastMonth.ToString());
                        filter &= _filterBuilder.Lte(item => item.ImportantShipment.ETA, dateToday.ToString());
                        break;
                    case "Last Calendar Month":
                        var month = new DateTime(dateToday.Year, dateToday.Month, 1);
                        var firstDayOfLastMonth = month.AddMonths(-1);
                        var lastDayOfLastMonth = month.AddDays(-1);

                        filter &= _filterBuilder.Gte(item => item.ImportantShipment.ETA, firstDayOfLastMonth.ToString());
                        filter &= _filterBuilder.Lte(item => item.ImportantShipment.ETA, lastDayOfLastMonth.ToString());
                        break;
                    case "Last 2 Mths.":
                        var last2month = dateToday.AddMonths(-2);

                        filter &= _filterBuilder.Gte(item => item.ImportantShipment.ETA, last2month.ToString());
                        filter &= _filterBuilder.Lte(item => item.ImportantShipment.ETA, dateToday.ToString());
                        break;
                    case "Last 3 Mths.":
                        var last3month = dateToday.AddMonths(-3);

                        filter &= _filterBuilder.Gte(item => item.ImportantShipment.ETA, last3month.ToString());
                        filter &= _filterBuilder.Lte(item => item.ImportantShipment.ETA, dateToday.ToString());
                        break;
                    case "Last 6 Mths.":
                        var last6month = dateToday.AddMonths(-6);

                        filter &= _filterBuilder.Gte(item => item.ImportantShipment.ETA, last6month.ToString());
                        filter &= _filterBuilder.Lte(item => item.ImportantShipment.ETA, dateToday.ToString());
                        break;
                    case "Last 12 Mths.":
                        var last12month = dateToday.AddMonths(-12);

                        filter &= _filterBuilder.Gte(item => item.ImportantShipment.ETA, last12month.ToString());
                        filter &= _filterBuilder.Lte(item => item.ImportantShipment.ETA, dateToday.ToString());
                        break;
                    case "In the Past":

                        filter &= _filterBuilder.Lt(item => item.ImportantShipment.ETA, dateToday.ToString());
                        break;
                    case "Tomorrow":
                        var tomorrow = dateToday.AddDays(1);
                        filter &= _filterBuilder.Eq(item => item.ImportantShipment.ETA, tomorrow.ToString());
                        break;
                    case "Next Week":
                        var sundayOfNextWeek = dateToday.AddDays(-(int)dateToday.DayOfWeek + 7).ToString();
                        var saturdayOfNextWeek = dateToday.AddDays(-(int)dateToday.DayOfWeek + (int)DayOfWeek.Saturday + 7).ToString();

                        filter &= _filterBuilder.Gte(item => item.ImportantShipment.ETA, sundayOfNextWeek.ToString());
                        filter &= _filterBuilder.Lte(item => item.ImportantShipment.ETA, saturdayOfNextWeek.ToString());
                        break;
                    case "Next 7 Days":
                        var next7 = dateToday.AddDays(7);

                        filter &= _filterBuilder.Gte(item => item.ImportantShipment.ETA, dateToday.ToString());
                        filter &= _filterBuilder.Lte(item => item.ImportantShipment.ETA, next7.ToString());
                        break;
                    case "Next 14 Days":
                        var next14 = dateToday.AddDays(14);

                        filter &= _filterBuilder.Gte(item => item.ImportantShipment.ETA, dateToday.ToString());
                        filter &= _filterBuilder.Lte(item => item.ImportantShipment.ETA, next14.ToString());
                        break;
                    case "Next Month":
                        var nextMonth = dateToday.AddMonths(1);

                        filter &= _filterBuilder.Gte(item => item.ImportantShipment.ETA, dateToday.ToString());
                        filter &= _filterBuilder.Lte(item => item.ImportantShipment.ETA, nextMonth.ToString());
                        break;
                    case "Next Calendar Month":
                        var monthNext = new DateTime(dateToday.Year, dateToday.Month + 2, 1);
                        var firstDayOfNextMonth = monthNext.AddMonths(-1);
                        var lastDayOfNextMonth = monthNext.AddDays(-1);

                        filter &= _filterBuilder.Gte(item => item.ImportantShipment.ETA, firstDayOfNextMonth.ToString());
                        filter &= _filterBuilder.Lte(item => item.ImportantShipment.ETA, lastDayOfNextMonth.ToString());
                        break;
                    case "Next 2 Mths.":
                        var next2month = dateToday.AddMonths(2);

                        filter &= _filterBuilder.Gte(item => item.ImportantShipment.ETA, dateToday.ToString());
                        filter &= _filterBuilder.Lte(item => item.ImportantShipment.ETA, next2month.ToString());
                        break;
                    case "Next 3 Mths.":
                        var next3month = dateToday.AddMonths(3);

                        filter &= _filterBuilder.Gte(item => item.ImportantShipment.ETA, dateToday.ToString());
                        filter &= _filterBuilder.Lte(item => item.ImportantShipment.ETA, next3month.ToString());
                        break;
                    case "Next 6 Mths.":
                        var next6month = dateToday.AddMonths(6);

                        filter &= _filterBuilder.Gte(item => item.ImportantShipment.ETA, dateToday.ToString());
                        filter &= _filterBuilder.Lte(item => item.ImportantShipment.ETA, next6month.ToString());
                        break;
                    case "Next 12 Mths.":
                        var next12month = dateToday.AddMonths(12);

                        filter &= _filterBuilder.Gte(item => item.ImportantShipment.ETA, dateToday.ToString());
                        filter &= _filterBuilder.Lte(item => item.ImportantShipment.ETA, next12month.ToString());
                        break;
                    case "In the Future":
                        filter &= _filterBuilder.Gt(item => item.ImportantShipment.ETA, dateToday.ToString());
                        break;
                    default:
                        // just ignore
                        break;
                }
            }

            return filter;
        }
        public IEnumerable<CargowiseBookingShipment> VendorBookingFilterSearch(List<FilterShipment> filterData, string search, string organization, string role)
        {
            var filter = _filterBuilder.Empty;

            if (filterData == null)
            {
                return _vendorBookingCollection.Find(new BsonDocument()).ToList();
            }

            if (!string.IsNullOrEmpty(search))
            {

                filter &= _filterBuilder.Regex(item => item.DataSourceBookingKey, new BsonRegularExpression(search, "i"));


                filter |= _filterBuilder.Regex(item => item.ImportantShipment.HouseBill, new BsonRegularExpression(search, "i"));
                filter |= _filterBuilder.Regex(item => item.ImportantShipment.ContainerNo, new BsonRegularExpression(search, "i"));
                filter |= _filterBuilder.Regex(item => item.ImportantShipment.ContainerType, new BsonRegularExpression(search, "i"));
                filter |= _filterBuilder.Regex(item => item.ImportantShipment.ShipperRef, new BsonRegularExpression(search, "i"));
                filter |= _filterBuilder.Regex(item => item.ImportantShipment.ETD, new BsonRegularExpression(search, "i"));
                filter |= _filterBuilder.Regex(item => item.ImportantShipment.ETD, new BsonRegularExpression(search, "i"));
                filter |= _filterBuilder.Regex(item => item.ImportantShipment.Product, new BsonRegularExpression(search, "i"));
                filter |= _filterBuilder.Regex(item => item.ImportantShipment.ProductCode, new BsonRegularExpression(search, "i"));


                filter |= _filterBuilder.Regex(item => item.ImportantShipment.Vessel, new BsonRegularExpression(search, "i"));
                filter |= _filterBuilder.Regex(item => item.ImportantShipment.Importer, new BsonRegularExpression(search, "i"));
                filter |= _filterBuilder.Regex(item => item.ImportantShipment.JobNumber, new BsonRegularExpression(search, "i"));
                filter |= _filterBuilder.Regex(item => item.ImportantShipment.Origin, new BsonRegularExpression(search, "i"));
                filter |= _filterBuilder.Regex(item => item.ImportantShipment.Destination, new BsonRegularExpression(search, "i"));
                filter |= _filterBuilder.Regex(item => item.ImportantShipment.QP, new BsonRegularExpression(search, "i"));
                filter |= _filterBuilder.Regex(item => item.ImportantShipment.IFIP, new BsonRegularExpression(search, "i"));
                filter |= _filterBuilder.Regex(item => item.ImportantShipment.EidoCarrier, new BsonRegularExpression(search, "i"));

            }

            foreach (var data in filterData)
            {
                filter = filterDataValue(filter, data);
            }

            var filtered = _vendorBookingCollection.Find(filter).ToList();

            var filteredList = filtered.Where(x => x.ImportantShipment.Importer == organization).ToList();
            return filteredList;
        }
        private FilterDefinition<CargowiseBookingShipment> filterDataValue(FilterDefinition<CargowiseBookingShipment> filter, FilterShipment data)
        {
            if (data.FilterName == "Shipper Name")
            {
                //  * Importer
                if (!string.IsNullOrEmpty(data.Value))
                {
                    switch (data.FilterType)
                    {
                        case "exact":
                            filter &= _filterBuilder.Regex(item => item.ImportantShipment.Importer, new BsonRegularExpression("^" + data.Value + "$", "i"));
                            break;
                        case "starts with":
                            filter &= _filterBuilder.Regex(item => item.ImportantShipment.Importer, new BsonRegularExpression("^" + data.Value + ".*", "i"));
                            break;
                        case "contain":
                            filter &= _filterBuilder.Regex(item => item.ImportantShipment.Importer, new BsonRegularExpression(data.Value, "i"));
                            break;
                        case "not equal":
                            filter &= _filterBuilder.Regex(item => item.ImportantShipment.Importer, new BsonRegularExpression("^" + "(" + "?!" + data.Value + "$" + ")", "i"));
                            break;
                        case "not starting":
                            filter &= _filterBuilder.Regex(item => item.ImportantShipment.Importer, new BsonRegularExpression("^" + "(" + "?!" + data.Value + ".*" + ")", "i"));
                            break;
                        case "not contain":
                            filter &= _filterBuilder.Regex(item => item.ImportantShipment.Importer, new BsonRegularExpression("^" + "(" + "?!" + data.Value + ")", "i"));
                            break;
                        default:
                            // just ignore
                            break;
                    }
                }

                // * CONSIGNEE

                if (!string.IsNullOrEmpty(data.Value2))
                {
                    switch (data.FilterType)
                    {
                        case "exact":
                            filter &= _filterBuilder.Regex(item => item.ImportantShipment.Importer, new BsonRegularExpression("^" + data.Value + "$", "i"));
                            break;
                        case "starts with":
                            filter &= _filterBuilder.Regex(item => item.ImportantShipment.Importer, new BsonRegularExpression("^" + data.Value + ".*", "i"));
                            break;
                        case "contain":
                            filter &= _filterBuilder.Regex(item => item.ImportantShipment.Importer, new BsonRegularExpression(data.Value, "i"));
                            break;
                        case "not equal":
                            filter &= _filterBuilder.Regex(item => item.ImportantShipment.Importer, new BsonRegularExpression("^" + "(" + "?!" + data.Value + "$" + ")", "i"));
                            break;
                        case "not starting":
                            filter &= _filterBuilder.Regex(item => item.ImportantShipment.Importer, new BsonRegularExpression("^" + "(" + "?!" + data.Value + ".*" + ")", "i"));
                            break;
                        case "not contain":
                            filter &= _filterBuilder.Regex(item => item.ImportantShipment.Importer, new BsonRegularExpression("^" + "(" + "?!" + data.Value + ")", "i"));
                            break;
                        default:
                            // just ignore
                            break;
                    }
                }

            }

            if (string.IsNullOrEmpty(data.Value))
            {
                return filter;
            }

            var dataFilters = new[] {
                    new MongoDbCommonFilter<CargowiseBookingShipment> {
                        FilterName = "Job No.",
                        Field = item => item.ImportantShipment.JobNumber
                    },
                    new MongoDbCommonFilter<CargowiseBookingShipment> {
                        FilterName = "Vessel",
                        Field = item => item.ImportantShipment.Vessel
                    },
                    new MongoDbCommonFilter<CargowiseBookingShipment> {
                        FilterName = "House Bill",
                        Field = item => item.ImportantShipment.HouseBill
                    },
                    new MongoDbCommonFilter<CargowiseBookingShipment> {
                        FilterName = "Container Number",
                        Field = item => item.ImportantShipment.ContainerNo
                    },
                    new MongoDbCommonFilter<CargowiseBookingShipment> {
                        FilterName = "Container Type",
                        Field = item => item.ImportantShipment.ContainerType
                    },
                    new MongoDbCommonFilter<CargowiseBookingShipment> {
                        FilterName = "Product Description",
                        Field = item => item.ImportantShipment.Product
                    },
                    new MongoDbCommonFilter<CargowiseBookingShipment> {
                        FilterName = "Product Code",
                        Field = item => item.ImportantShipment.ProductCode
                    },
                    new MongoDbCommonFilter<CargowiseBookingShipment> {
                        FilterName = "Shipper Ref",
                        Field = item => item.ImportantShipment.ShipperRef
                    },
                    new MongoDbCommonFilter<CargowiseBookingShipment> {
                        FilterName = "Order Number",
                        Field = item => item.ImportantShipment.OrderNumber
                    },
                    new MongoDbCommonFilter<CargowiseBookingShipment> {
                        FilterName = "Origin",
                        Field = item => item.ImportantShipment.Origin
                    },
                    new MongoDbCommonFilter<CargowiseBookingShipment> {
                        FilterName = "Destination",
                        Field = item => item.ImportantShipment.Destination
                    },
                    new MongoDbCommonFilter<CargowiseBookingShipment> {
                        FilterName = "Q.P.",
                        Field = item => item.ImportantShipment.QP
                    },
                    new MongoDbCommonFilter<CargowiseBookingShipment> {
                        FilterName = "IFIP",
                        Field = item => item.ImportantShipment.IFIP
                    },
                    new MongoDbCommonFilter<CargowiseBookingShipment> {
                        FilterName = "EIDO to Carrier",
                        Field = item => item.ImportantShipment.EidoCarrier
                    }
                };

            foreach (var dataFilter in dataFilters)
            {
                if (dataFilter.FilterName != data.FilterName)
                {
                    continue;
                }

                filter = CommonFilter(filter, data, dataFilter);
            }

            filter = FilterEstimatedTimeRelated(filter, data);
            return filter;
        }
        private FilterDefinition<CargowiseBookingShipment> FilterEstimatedTimeRelated(FilterDefinition<CargowiseBookingShipment> filter, FilterShipment data)
        {
            if (data.FilterName == "ETD")
            {
                var dateToday = DateTime.Today;

                switch (data.FilterType)
                {
                    case "Today":
                        filter &= _filterBuilder.Eq(item => item.ImportantShipment.ETD, dateToday.ToString());
                        break;
                    case "This Week":
                        var sundayOfWeek = dateToday.AddDays(-(int)dateToday.DayOfWeek).ToString();
                        var saturdayOfWeek = dateToday.AddDays(-(int)dateToday.DayOfWeek + (int)DayOfWeek.Saturday).ToString();

                        filter &= _filterBuilder.Gte(item => item.ImportantShipment.ETD, sundayOfWeek.ToString());
                        filter &= _filterBuilder.Lte(item => item.ImportantShipment.ETD, saturdayOfWeek.ToString());
                        break;
                    case "Yesterday":
                        var yesterday = dateToday.AddDays(-1);
                        filter &= _filterBuilder.Eq(item => item.ImportantShipment.ETD, yesterday.ToString());
                        break;
                    case "Last Week":
                        var sundayOfLastWeek = dateToday.AddDays(-(int)dateToday.DayOfWeek - 6).ToString();
                        var saturdayOfLastWeek = dateToday.AddDays(-(int)dateToday.DayOfWeek + (int)DayOfWeek.Saturday - 6).ToString();

                        filter &= _filterBuilder.Gte(item => item.ImportantShipment.ETD, sundayOfLastWeek.ToString());
                        filter &= _filterBuilder.Lte(item => item.ImportantShipment.ETD, saturdayOfLastWeek.ToString());
                        break;
                    case "Last 7 Days":
                        var last7 = dateToday.AddDays(-7);

                        filter &= _filterBuilder.Gte(item => item.ImportantShipment.ETD, last7.ToString());
                        filter &= _filterBuilder.Lte(item => item.ImportantShipment.ETD, dateToday.ToString());
                        break;
                    case "Last 14 Days":
                        var last14 = dateToday.AddDays(-14);

                        filter &= _filterBuilder.Gte(item => item.ImportantShipment.ETD, last14.ToString());
                        filter &= _filterBuilder.Lte(item => item.ImportantShipment.ETD, dateToday.ToString());
                        break;
                    case "Last Month":
                        var lastMonth = dateToday.AddMonths(-1);

                        filter &= _filterBuilder.Gte(item => item.ImportantShipment.ETD, lastMonth.ToString());
                        filter &= _filterBuilder.Lte(item => item.ImportantShipment.ETD, dateToday.ToString());
                        break;
                    case "Last Calendar Month":
                        var month = new DateTime(dateToday.Year, dateToday.Month, 1);
                        var firstDayOfLastMonth = month.AddMonths(-1);
                        var lastDayOfLastMonth = month.AddDays(-1);

                        filter &= _filterBuilder.Gte(item => item.ImportantShipment.ETD, firstDayOfLastMonth.ToString());
                        filter &= _filterBuilder.Lte(item => item.ImportantShipment.ETD, lastDayOfLastMonth.ToString());
                        break;
                    case "Last 2 Mths.":
                        var last2month = dateToday.AddMonths(-2);

                        filter &= _filterBuilder.Gte(item => item.ImportantShipment.ETD, last2month.ToString());
                        filter &= _filterBuilder.Lte(item => item.ImportantShipment.ETD, dateToday.ToString());
                        break;
                    case "Last 3 Mths.":
                        var last3month = dateToday.AddMonths(-3);

                        filter &= _filterBuilder.Gte(item => item.ImportantShipment.ETD, last3month.ToString());
                        filter &= _filterBuilder.Lte(item => item.ImportantShipment.ETD, dateToday.ToString());
                        break;
                    case "Last 6 Mths.":
                        var last6month = dateToday.AddMonths(-6);

                        filter &= _filterBuilder.Gte(item => item.ImportantShipment.ETD, last6month.ToString());
                        filter &= _filterBuilder.Lte(item => item.ImportantShipment.ETD, dateToday.ToString());
                        break;
                    case "Last 12 Mths.":
                        var last12month = dateToday.AddMonths(-12);

                        filter &= _filterBuilder.Gte(item => item.ImportantShipment.ETD, last12month.ToString());
                        filter &= _filterBuilder.Lte(item => item.ImportantShipment.ETD, dateToday.ToString());
                        break;
                    case "In the Past":
                        filter &= _filterBuilder.Lt(item => item.ImportantShipment.ETD, dateToday.ToString());
                        break;
                    case "Tomorrow":
                        var tomorrow = dateToday.AddDays(1);
                        filter &= _filterBuilder.Eq(item => item.ImportantShipment.ETD, tomorrow.ToString());
                        break;
                    case "Next Week":
                        var sundayOfNextWeek = dateToday.AddDays(-(int)dateToday.DayOfWeek + 7).ToString();
                        var saturdayOfNextWeek = dateToday.AddDays(-(int)dateToday.DayOfWeek + (int)DayOfWeek.Saturday + 7).ToString();

                        filter &= _filterBuilder.Gte(item => item.ImportantShipment.ETD, sundayOfNextWeek.ToString());
                        filter &= _filterBuilder.Lte(item => item.ImportantShipment.ETD, saturdayOfNextWeek.ToString());
                        break;
                    case "Next 7 Days":
                        var next7 = dateToday.AddDays(7);

                        filter &= _filterBuilder.Gte(item => item.ImportantShipment.ETD, dateToday.ToString());
                        filter &= _filterBuilder.Lte(item => item.ImportantShipment.ETD, next7.ToString());
                        break;
                    case "Next 14 Days":
                        var next14 = dateToday.AddDays(14);

                        filter &= _filterBuilder.Gte(item => item.ImportantShipment.ETD, dateToday.ToString());
                        filter &= _filterBuilder.Lte(item => item.ImportantShipment.ETD, next14.ToString());
                        break;
                    case "Next Month":
                        var nextMonth = dateToday.AddMonths(1);

                        filter &= _filterBuilder.Gte(item => item.ImportantShipment.ETD, dateToday.ToString());
                        filter &= _filterBuilder.Lte(item => item.ImportantShipment.ETD, nextMonth.ToString());
                        break;
                    case "Next Calendar Month":
                        var monthNext = new DateTime(dateToday.Year, dateToday.Month + 2, 1);
                        var firstDayOfNextMonth = monthNext.AddMonths(-1);
                        var lastDayOfNextMonth = monthNext.AddDays(-1);

                        filter &= _filterBuilder.Gte(item => item.ImportantShipment.ETD, firstDayOfNextMonth.ToString());
                        filter &= _filterBuilder.Lte(item => item.ImportantShipment.ETD, lastDayOfNextMonth.ToString());
                        break;
                    case "Next 2 Mths.":
                        var next2month = dateToday.AddMonths(2);

                        filter &= _filterBuilder.Gte(item => item.ImportantShipment.ETD, dateToday.ToString());
                        filter &= _filterBuilder.Lte(item => item.ImportantShipment.ETD, next2month.ToString());
                        break;
                    case "Next 3 Mths.":
                        var next3month = dateToday.AddMonths(3);

                        filter &= _filterBuilder.Gte(item => item.ImportantShipment.ETD, dateToday.ToString());
                        filter &= _filterBuilder.Lte(item => item.ImportantShipment.ETD, next3month.ToString());
                        break;
                    case "Next 6 Mths.":
                        var next6month = dateToday.AddMonths(6);

                        filter &= _filterBuilder.Gte(item => item.ImportantShipment.ETD, dateToday.ToString());
                        filter &= _filterBuilder.Lte(item => item.ImportantShipment.ETD, next6month.ToString());
                        break;
                    case "Next 12 Mths.":
                        var next12month = dateToday.AddMonths(12);

                        filter &= _filterBuilder.Gte(item => item.ImportantShipment.ETD, dateToday.ToString());
                        filter &= _filterBuilder.Lte(item => item.ImportantShipment.ETD, next12month.ToString());
                        break;
                    case "In the Future":
                        filter &= _filterBuilder.Gt(item => item.ImportantShipment.ETD, dateToday.ToString());
                        break;
                    default:
                        // just ignore
                        break;
                }
            }
            if (data.FilterName == "ETA")
            {
                var dateToday = DateTime.Today;

                switch (data.FilterType)
                {
                    case "Today":
                        filter &= _filterBuilder.Eq(item => item.ImportantShipment.ETA, dateToday.ToString());
                        break;
                    case "This Week":
                        var sundayOfWeek = dateToday.AddDays(-(int)dateToday.DayOfWeek).ToString();
                        var saturdayOfWeek = dateToday.AddDays(-(int)dateToday.DayOfWeek + (int)DayOfWeek.Saturday).ToString();

                        filter &= _filterBuilder.Gte(item => item.ImportantShipment.ETA, sundayOfWeek.ToString());
                        filter &= _filterBuilder.Lte(item => item.ImportantShipment.ETA, saturdayOfWeek.ToString());
                        break;
                    case "Yesterday":
                        var yesterday = dateToday.AddDays(-1);
                        filter &= _filterBuilder.Eq(item => item.ImportantShipment.ETA, yesterday.ToString());
                        break;
                    case "Last Week":
                        var sundayOfLastWeek = dateToday.AddDays(-(int)dateToday.DayOfWeek - 6).ToString();
                        var saturdayOfLastWeek = dateToday.AddDays(-(int)dateToday.DayOfWeek + (int)DayOfWeek.Saturday - 6).ToString();

                        filter &= _filterBuilder.Gte(item => item.ImportantShipment.ETA, sundayOfLastWeek.ToString());
                        filter &= _filterBuilder.Lte(item => item.ImportantShipment.ETA, saturdayOfLastWeek.ToString());
                        break;
                    case "Last 7 Days":
                        var last7 = dateToday.AddDays(-7);

                        filter &= _filterBuilder.Gte(item => item.ImportantShipment.ETA, last7.ToString());
                        filter &= _filterBuilder.Lte(item => item.ImportantShipment.ETA, dateToday.ToString());
                        break;
                    case "Last 14 Days":
                        var last14 = dateToday.AddDays(-14);

                        filter &= _filterBuilder.Gte(item => item.ImportantShipment.ETA, last14.ToString());
                        filter &= _filterBuilder.Lte(item => item.ImportantShipment.ETA, dateToday.ToString());
                        break;
                    case "Last Month":
                        var lastMonth = dateToday.AddMonths(-1);

                        filter &= _filterBuilder.Gte(item => item.ImportantShipment.ETA, lastMonth.ToString());
                        filter &= _filterBuilder.Lte(item => item.ImportantShipment.ETA, dateToday.ToString());
                        break;
                    case "Last Calendar Month":
                        var month = new DateTime(dateToday.Year, dateToday.Month, 1);
                        var firstDayOfLastMonth = month.AddMonths(-1);
                        var lastDayOfLastMonth = month.AddDays(-1);

                        filter &= _filterBuilder.Gte(item => item.ImportantShipment.ETA, firstDayOfLastMonth.ToString());
                        filter &= _filterBuilder.Lte(item => item.ImportantShipment.ETA, lastDayOfLastMonth.ToString());
                        break;
                    case "Last 2 Mths.":
                        var last2month = dateToday.AddMonths(-2);

                        filter &= _filterBuilder.Gte(item => item.ImportantShipment.ETA, last2month.ToString());
                        filter &= _filterBuilder.Lte(item => item.ImportantShipment.ETA, dateToday.ToString());
                        break;
                    case "Last 3 Mths.":
                        var last3month = dateToday.AddMonths(-3);

                        filter &= _filterBuilder.Gte(item => item.ImportantShipment.ETA, last3month.ToString());
                        filter &= _filterBuilder.Lte(item => item.ImportantShipment.ETA, dateToday.ToString());
                        break;
                    case "Last 6 Mths.":
                        var last6month = dateToday.AddMonths(-6);

                        filter &= _filterBuilder.Gte(item => item.ImportantShipment.ETA, last6month.ToString());
                        filter &= _filterBuilder.Lte(item => item.ImportantShipment.ETA, dateToday.ToString());
                        break;
                    case "Last 12 Mths.":
                        var last12month = dateToday.AddMonths(-12);

                        filter &= _filterBuilder.Gte(item => item.ImportantShipment.ETA, last12month.ToString());
                        filter &= _filterBuilder.Lte(item => item.ImportantShipment.ETA, dateToday.ToString());
                        break;
                    case "In the Past":

                        filter &= _filterBuilder.Lt(item => item.ImportantShipment.ETA, dateToday.ToString());
                        break;
                    case "Tomorrow":
                        var tomorrow = dateToday.AddDays(1);
                        filter &= _filterBuilder.Eq(item => item.ImportantShipment.ETA, tomorrow.ToString());
                        break;
                    case "Next Week":
                        var sundayOfNextWeek = dateToday.AddDays(-(int)dateToday.DayOfWeek + 7).ToString();
                        var saturdayOfNextWeek = dateToday.AddDays(-(int)dateToday.DayOfWeek + (int)DayOfWeek.Saturday + 7).ToString();

                        filter &= _filterBuilder.Gte(item => item.ImportantShipment.ETA, sundayOfNextWeek.ToString());
                        filter &= _filterBuilder.Lte(item => item.ImportantShipment.ETA, saturdayOfNextWeek.ToString());
                        break;
                    case "Next 7 Days":
                        var next7 = dateToday.AddDays(7);

                        filter &= _filterBuilder.Gte(item => item.ImportantShipment.ETA, dateToday.ToString());
                        filter &= _filterBuilder.Lte(item => item.ImportantShipment.ETA, next7.ToString());
                        break;
                    case "Next 14 Days":
                        var next14 = dateToday.AddDays(14);

                        filter &= _filterBuilder.Gte(item => item.ImportantShipment.ETA, dateToday.ToString());
                        filter &= _filterBuilder.Lte(item => item.ImportantShipment.ETA, next14.ToString());
                        break;
                    case "Next Month":
                        var nextMonth = dateToday.AddMonths(1);

                        filter &= _filterBuilder.Gte(item => item.ImportantShipment.ETA, dateToday.ToString());
                        filter &= _filterBuilder.Lte(item => item.ImportantShipment.ETA, nextMonth.ToString());
                        break;
                    case "Next Calendar Month":
                        var monthNext = new DateTime(dateToday.Year, dateToday.Month + 2, 1);
                        var firstDayOfNextMonth = monthNext.AddMonths(-1);
                        var lastDayOfNextMonth = monthNext.AddDays(-1);

                        filter &= _filterBuilder.Gte(item => item.ImportantShipment.ETA, firstDayOfNextMonth.ToString());
                        filter &= _filterBuilder.Lte(item => item.ImportantShipment.ETA, lastDayOfNextMonth.ToString());
                        break;
                    case "Next 2 Mths.":
                        var next2month = dateToday.AddMonths(2);

                        filter &= _filterBuilder.Gte(item => item.ImportantShipment.ETA, dateToday.ToString());
                        filter &= _filterBuilder.Lte(item => item.ImportantShipment.ETA, next2month.ToString());
                        break;
                    case "Next 3 Mths.":
                        var next3month = dateToday.AddMonths(3);

                        filter &= _filterBuilder.Gte(item => item.ImportantShipment.ETA, dateToday.ToString());
                        filter &= _filterBuilder.Lte(item => item.ImportantShipment.ETA, next3month.ToString());
                        break;
                    case "Next 6 Mths.":
                        var next6month = dateToday.AddMonths(6);

                        filter &= _filterBuilder.Gte(item => item.ImportantShipment.ETA, dateToday.ToString());
                        filter &= _filterBuilder.Lte(item => item.ImportantShipment.ETA, next6month.ToString());
                        break;
                    case "Next 12 Mths.":
                        var next12month = dateToday.AddMonths(12);

                        filter &= _filterBuilder.Gte(item => item.ImportantShipment.ETA, dateToday.ToString());
                        filter &= _filterBuilder.Lte(item => item.ImportantShipment.ETA, next12month.ToString());
                        break;
                    case "In the Future":
                        filter &= _filterBuilder.Gt(item => item.ImportantShipment.ETA, dateToday.ToString());
                        break;
                    default:
                        // just ignore
                        break;
                }
            }

            return filter;
        }
        private FilterDefinition<CargowiseBookingShipment> CommonFilter(FilterDefinition<CargowiseBookingShipment> filter, FilterShipment data, MongoDbCommonFilter<CargowiseBookingShipment> dataFilter)
        {
            switch (data.FilterType)
            {
                case "exact":
                    filter &= _filterBuilder.Regex(dataFilter.Field, new BsonRegularExpression("^" + data.Value + "$", "i"));
                    break;
                case "starts with":
                    filter &= _filterBuilder.Regex(dataFilter.Field, new BsonRegularExpression("^" + data.Value + ".*", "i"));
                    break;
                case "contain":
                    filter &= _filterBuilder.Regex(dataFilter.Field, new BsonRegularExpression(data.Value, "i"));
                    break;
                case "not equal":
                    filter &= _filterBuilder.Regex(dataFilter.Field, new BsonRegularExpression("^" + "(" + "?!" + data.Value + "$" + ")", "i"));
                    break;
                case "not starting":
                    filter &= _filterBuilder.Regex(dataFilter.Field, new BsonRegularExpression("^" + "(" + "?!" + data.Value + ".*" + ")", "i"));
                    break;
                case "not contain":
                    filter &= _filterBuilder.Regex(dataFilter.Field, new BsonRegularExpression("^" + "(" + "?!" + data.Value + ")", "i"));
                    break;
                default:
                    // just ignore
                    break;
            }

            return filter;
        }
        public List<CargowiseBookingShipment> VendorBookingSearchByDataSource(DataSource dataSource)
        {
            var filter = _filterBuilder.AnyEq(item => item.UniversalShipmentData.Shipment.DataContext.DataSourceCollection, dataSource);
            return _vendorBookingCollection.Find(filter).ToList();
        }
        public IEnumerable<CargowiseBookingShipment> GetVendorBookingRefresh()
        {
            return _vendorBookingCollection.Find(new BsonDocument()).ToList();
        }
        public async Task<IEnumerable<CargowiseBookingShipment>> GetVendorBooking(CurrentStaff staff,PaginationFilterDto validFilter,BookingFilterDto? bookingFilterDto)
        {
            var filter = _filterBuilder.And(
                    _filterBuilder.Ne(b => b.VendorField, null)
                );

            var bookingSubShipmentFilter = _globalFilter.BookingSubShipmentCondition(filter);
            string orgName = _nativeOrganizationRepository.GetNativeOrganizationByOrgCode(staff.OrgCode).NativeOrganizationData.FullName;

            // Filter by who create this booking
            var dataViewCondition = new[]
            {
                new BsonDocument("$match", new BsonDocument("CreatedBy", staff.Id.ToString())), // TODO: CHECK PER ORGANIZATION INSTEAD OF PER STAFF
            };

            filter = BuildBookingFilter(bookingFilterDto, filter);

            if (validFilter != null && validFilter.Status != null)
            {
                return await _bookingAggregation.GetVendorBookingByStatus(filter, dataViewCondition, bookingSubShipmentFilter, _vendorBookingCollection, validFilter.Status.ToLower(), (int)validFilter.PageNumber, bookingFilterDto?.IsGenerateReport == true ? int.MaxValue : (int)validFilter.PageSize);
            }
            var pipeline = new List<BsonDocument>();

            pipeline.AddRange(bookingSubShipmentFilter);
            pipeline.AddRange(dataViewCondition);

            var serializer = BsonSerializer.SerializerRegistry.GetSerializer<CargowiseBookingShipment>();
            var matchStage = filter.Render(serializer, BsonSerializer.SerializerRegistry);
            pipeline.Add(new BsonDocument("$match", matchStage));

            var pagination = _globalFilter.PaginationAggregation((int)validFilter.PageNumber, bookingFilterDto?.IsGenerateReport == true ? int.MaxValue: (int)validFilter.PageSize);
            pipeline.AddRange(pagination);
            var json = pipeline.ToJson();

            var bsonResults = await _vendorBookingCollection.Aggregate<BsonDocument>(pipeline).ToListAsync();
            var bookings = bsonResults.Select(doc => BsonSerializer.Deserialize<CargowiseBookingShipment>(doc));
            return bookings;

        }
        public IEnumerable<CargowiseBookingShipment> GetVendorBookingWithPagination(int skip, int limit)
        {
            return _vendorBookingCollection.Find(new BsonDocument()).Skip(skip).Limit(limit).ToList();
        }
        public CargowiseBookingShipment GetVendorBooking(Guid id)
        {
            var filter = _filterBuilder.Eq(item => item.Id, id);
            return _vendorBookingCollection.Find(filter).SingleOrDefault();
        }
        public async Task<CargowiseBookingShipment> GetVendorBookingByShipperRef(string shipperReference)
        {
            var filter = _filterBuilder.Eq(item => item.UniversalShipmentData.Shipment.BookingConfirmationReference, shipperReference);
            return await _vendorBookingCollection.Find(filter).FirstOrDefaultAsync();
        }

        public CargowiseBookingShipment GetVendorBookingByJobNo(string jobno)
        {
            //Filter 3 Months
            var now = DateTime.UtcNow.AddMonths(-3);

            var edocs = from edoc in _universalDocumentRequestCollection.AsQueryable()
                        where edoc.DataSourceCustomDeclarationKey == jobno
                        select new CargowiseUniversalDocumentRequest()
                        {
                            Id = edoc.Id,
                            DataSourceShipmentKey = edoc.DataSourceShipmentKey,
                            DataSourceConsolKey = edoc.DataSourceConsolKey,
                            DataSourceCustomDeclarationKey = edoc.DataSourceCustomDeclarationKey,
                            AttachedDocument = edoc.AttachedDocument,
                            AwsDocument = edoc.AwsDocument,
                            IsUploaded = edoc.IsUploaded,
                            UploadedTime = edoc.UploadedTime,
                            CreatedAt = edoc.CreatedAt,
                            UpdatedAt = edoc.UpdatedAt,
                            DeletedAt = edoc.DeletedAt,
                            CreatedBy = edoc.CreatedBy,
                            UpdatedBy = edoc.UpdatedBy,
                            DeletedBy = edoc.DeletedBy,

                        };
            var q = from shipment in _vendorBookingCollection.AsQueryable()
                    where shipment.DataSourceBookingKey == jobno
                    select new CargowiseBookingShipment()
                    {
                        Id = shipment.Id,
                        UniversalShipmentData = shipment.UniversalShipmentData,
                        ImportantShipment = shipment.ImportantShipment,
                        DataSourceBookingKey = shipment.DataSourceBookingKey,
                        CreatedAt = shipment.CreatedAt,
                        CreatedBy = shipment.CreatedBy,
                        UpdatedAt = shipment.UpdatedAt,
                        DeletedAt = shipment.DeletedAt,
                        UpdatedBy = shipment.UpdatedBy,
                        StatusId = shipment.StatusId,
                        DeletedBy = shipment.DeletedBy,

                    };
            var result = q.SingleOrDefault();
            if (edocs.Count() != 0 && result != null)
            {
                CargowiseUniversalDocumentRequest[] data = edocs.ToArray();

                result.cargowiseUniversalDocumentRequest = data;
                return result;
            }
            else
            {
                return result;
            }
        }
        public CargowiseBookingShipment UpdateVendorBooking(CargowiseBookingShipment univ)
        {
            var filter = _filterBuilder.Eq(existingUniversalShipment => existingUniversalShipment.DataSourceBookingKey, univ.DataSourceBookingKey);
            _vendorBookingCollection.ReplaceOne(filter, univ);
            return GetVendorBooking(univ.Id);
        }
        public CargowiseBookingShipment UpdateShippingInstruction(CargowiseBookingShipment univ)
        {
            var filter = _filterBuilder.Eq(existingUniversalShipment => existingUniversalShipment.DataSourceBookingKey, univ.DataSourceBookingKey);
            _vendorBookingCollection.ReplaceOne(filter, univ);
            return GetVendorBooking(univ.Id);
        }
        public CargowiseBookingShipment GetVendorBookingByDataSourceKey(string key)
        {
            var filterConsol = _filterBuilder.Eq(item => item.DataSourceBookingKey, key);
            return _vendorBookingCollection.Find(filterConsol).SingleOrDefault();
        }
        public CargowiseBookingShipment GetVendorBookingSearchByDataSource(DataSource dataSource)
        {
            var filter = _filterBuilder.AnyEq(item => item.UniversalShipmentData.Shipment.DataContext.DataSourceCollection, dataSource);
            return _vendorBookingCollection.Find(filter).SingleOrDefault();
        }

        public CargowiseBookingShipment GetVendorBookingByBookNo(string bookNo)
        {
            var filter = _filterBuilder.Eq(item => item.DataSourceBookingKey, bookNo);
            return _vendorBookingCollection.Find(filter).FirstOrDefault();
        }

        public async Task<string> GetVendorBookingDraftPrefixAsync(string key)
        {
            var filter = _filterBuilder.Regex(
                x => x.DataSourceBookingKey,
                new BsonRegularExpression("^" + Regex.Escape(key) + "-")
            );

            var matchedItems = await _vendorBookingCollection.Find(filter)
            .Project(x => x.DataSourceBookingKey)
            .ToListAsync();

            var maxSuffix = matchedItems
            .Select(k =>
            {
                var parts = k.Split('-');
                return parts.Length == 3 && int.TryParse(parts[2], out var num) ? num : 0;
            })
            .DefaultIfEmpty(0)
            .Max();

            var newSuffix = maxSuffix + 1;
            var newKey = $"{key}-{newSuffix:D3}";
            return newKey;
        }

        public async Task<int> GetTotalVendorBookingNumber(CurrentStaff staff, PaginationFilterDto? filterDto)
        {
            var filter = _filterBuilder.Empty;
            BsonDocument[] bookingSubShipmentFilter = _globalFilter.BookingSubShipmentCondition(filter);
            string orgName = _nativeOrganizationRepository.GetNativeOrganizationByOrgCode(staff.OrgCode).NativeOrganizationData.FullName;
            BsonDocument[] dataViewCondition = _globalFilter.DataViewCondition(orgName);
            if (filterDto.Search != null)
            {
                filter &= _filterBuilder.ElemMatch(
                            item => item.UniversalShipmentData.Shipment.DataContext.DataSourceCollection,
                            data => Regex.IsMatch(data.Key, filterDto.Search, RegexOptions.IgnoreCase)
                            );
            }
            var pipeline = new List<BsonDocument>();

            pipeline.AddRange(bookingSubShipmentFilter);
            pipeline.AddRange(dataViewCondition);

            var serializer = BsonSerializer.SerializerRegistry.GetSerializer<CargowiseBookingShipment>();
            var matchStage = filter.Render(serializer, BsonSerializer.SerializerRegistry);
            pipeline.Add(new BsonDocument("$match", matchStage));

            var countPipeline = new List<BsonDocument>(pipeline)
            {
                new BsonDocument("$count", "totalCount")
            };
            Console.WriteLine(countPipeline.ToJson());
            var countResult = await _vendorBookingCollection.Aggregate<BsonDocument>(countPipeline).FirstOrDefaultAsync();
            int totalCount = countResult != null ? countResult["totalCount"].AsInt32 : 0;

            return Convert.ToInt32(totalCount);
        }

        public bool DeleteVendorBooking(string bookId)
        {
            try
            {
                var filter = _filterBuilder.Eq(item => item.DataSourceBookingKey, bookId);
                _vendorBookingCollection.DeleteMany(filter);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool DeleteDraftByBookNo(string bookNo)
        {
            try
            {
                var filter = _filterBuilder.And(
                    _filterBuilder.Eq(item => item.DataSourceBookingKey, bookNo),
                    _filterBuilder.Eq(item => item.VendorField.Status, BookingStatus.Draft)
                );

                _vendorBookingCollection.DeleteOne(filter);
                return true;
            }
            catch
            {
                return false;
            }

        }
        public async Task<Dictionary<string, int>> GetStatusCounts(CurrentStaff staff, DashboardFilterDto dashboardFilter, BookingFilterDto? bookingFilterDto)
        {
            BsonDocument[] dashboard = null;
            if (dashboardFilter != null) dashboard = _globalFilter.ApplyFilter(dashboardFilter);
            string orgName = _nativeOrganizationRepository.GetNativeOrganizationByOrgCode(staff.OrgCode).NativeOrganizationData.FullName;

            var filter = BuildBookingFilter(bookingFilterDto, null);
            var serializer = BsonSerializer.SerializerRegistry.GetSerializer<CargowiseBookingShipment>();
            var matchStage = new BsonDocument("$match", filter.Render(serializer, BsonSerializer.SerializerRegistry));

            // Filter by who create this booking and vendorfield
            var dataViewCondition = new[]
            {
                new BsonDocument("$match", new BsonDocument("CreatedBy", staff.Id.ToString())),
                new BsonDocument("$match", new BsonDocument("VendorField", new BsonDocument("$ne", BsonNull.Value))),
                matchStage
            };

            var statusCounts = await _bookingAggregation.GetVendorBookingStatusCounts(dataViewCondition, _vendorBookingCollection, dashboard);
            return statusCounts;
        }
        public async Task<object> GetMilestoneStatusCounts(CurrentStaff staff, DashboardFilterDto dashboardFilter)
        {
            BsonDocument[] dashboard = null;
            if (dashboardFilter != null) dashboard = _globalFilter.ApplyFilter(dashboardFilter);
            string orgName = _nativeOrganizationRepository.GetNativeOrganizationByOrgCode(staff.OrgCode).NativeOrganizationData.FullName;
            
            // Filter by who create this booking and vendorfield
            var dataViewCondition = new[]
            {
                new BsonDocument("$match", new BsonDocument("CreatedBy", staff.Id.ToString())),
                new BsonDocument("$match", new BsonDocument("VendorField", new BsonDocument("$ne", BsonNull.Value))),
                new BsonDocument("$match", new BsonDocument("VendorField.isShippingInstruction", new BsonDocument("$eq", false)))
            };

            var statusCounts = await _bookingAggregation.GetVendorBookingStatusCounts(dataViewCondition, _vendorBookingCollection, dashboard);
            return statusCounts;
        }

        private FilterDefinition<CargowiseBookingShipment> BuildBookingFilter(BookingFilterDto? bookingFilterDto, FilterDefinition<CargowiseBookingShipment>? filterDefinition)
        {
            var filter = filterDefinition == null ? Builders<CargowiseBookingShipment>.Filter.Empty : filterDefinition;

            if (bookingFilterDto == null)
                return filter;

            // Consignee
            if (bookingFilterDto.Consignee?.Any() == true)
            {
                var consigneeFilters = bookingFilterDto.Consignee.Select(consignee =>
                    Builders<CargowiseBookingShipment>.Filter.ElemMatch(
                        x => x.UniversalShipmentData.Shipment.OrganizationAddressCollection,
                        Builders<OrganizationAddress>.Filter.And(
                            Builders<OrganizationAddress>.Filter.Eq(a => a.AddressType, "ConsigneeDocumentaryAddress"),
                            Builders<OrganizationAddress>.Filter.Regex(a => a.CompanyName, new BsonRegularExpression(consignee, "i"))
                        )
                    )
                ).ToList();

                filter &= Builders<CargowiseBookingShipment>.Filter.Or(consigneeFilters);
            }

            // Shipper
            if (bookingFilterDto.Shipper?.Any() == true)
            {
                var consignorFilters = bookingFilterDto.Shipper.Select(consignor =>
                    Builders<CargowiseBookingShipment>.Filter.ElemMatch(
                        x => x.UniversalShipmentData.Shipment.OrganizationAddressCollection,
                        Builders<OrganizationAddress>.Filter.And(
                            Builders<OrganizationAddress>.Filter.Eq(a => a.AddressType, "ConsignorDocumentaryAddress"),
                            Builders<OrganizationAddress>.Filter.Regex(a => a.CompanyName, new BsonRegularExpression(consignor, "i"))
                        )
                    )
                ).ToList();

                filter &= Builders<CargowiseBookingShipment>.Filter.Or(consignorFilters);
            }

            // Search (Booking No)
            if (bookingFilterDto.Search?.Any() == true)
            {
                var bookingNoFilters = bookingFilterDto.Search
                    .Where(bn => !string.IsNullOrWhiteSpace(bn))
                    .Select(bn => Builders<CargowiseBookingShipment>.Filter.Regex(
                        item => item.DataSourceBookingKey,
                        new BsonRegularExpression(bn, "i")))
                    .ToList();

                if (bookingNoFilters.Any())
                    filter &= Builders<CargowiseBookingShipment>.Filter.Or(bookingNoFilters);
            }

            // Origin
            if (bookingFilterDto.Origin?.Any() == true)
            {
                var originFilters = bookingFilterDto.Origin
                    .Select(origin => Builders<CargowiseBookingShipment>.Filter.Regex(
                        item => item.UniversalShipmentData.Shipment.PortOfOrigin.Code,
                        new BsonRegularExpression(origin, "i")))
                    .ToList();

                filter &= Builders<CargowiseBookingShipment>.Filter.Or(originFilters);
            }

            // Destination
            if (bookingFilterDto.Destination?.Any() == true)
            {
                var destinationFilters = bookingFilterDto.Destination
                    .Select(dest => Builders<CargowiseBookingShipment>.Filter.Regex(
                        item => item.UniversalShipmentData.Shipment.PortOfDestination.Code,
                        new BsonRegularExpression(dest, "i")))
                    .ToList();

                filter &= Builders<CargowiseBookingShipment>.Filter.Or(destinationFilters);
            }

            // ShipperRef
            if (bookingFilterDto.ShipperRef?.Any() == true)
            {
                var shipperRefFilters = bookingFilterDto.ShipperRef
                    .Select(sr => Builders<CargowiseBookingShipment>.Filter.Regex(
                        item => item.UniversalShipmentData.Shipment.BookingConfirmationReference,
                        new BsonRegularExpression(sr, "i")))
                    .ToList();

                filter &= Builders<CargowiseBookingShipment>.Filter.Or(shipperRefFilters);
            }

            // OrderNumber
            if (bookingFilterDto.OrderNumber?.Any() == true)
            {
                var orderNumberFilters = bookingFilterDto.OrderNumber.Select(orderNum =>
                    Builders<CargowiseBookingShipment>.Filter.ElemMatch(
                        x => x.UniversalShipmentData.Shipment.LocalProcessing.OrderNumberCollection,
                        Builders<ShipmentLocalProcessingOrderNumber>.Filter.Regex(
                            o => o.OrderReference, new BsonRegularExpression(orderNum, "i"))
                    )
                ).ToList();

                filter &= Builders<CargowiseBookingShipment>.Filter.Or(orderNumberFilters);
            }

            // GoodsDescription
            if (bookingFilterDto.GoodsDescription?.Any() == true)
            {
                var goodsFilters = bookingFilterDto.GoodsDescription.Select(term =>
                    Builders<CargowiseBookingShipment>.Filter.ElemMatch(
                        x => x.UniversalShipmentData.Shipment.NoteCollection.Note,
                        Builders<Note>.Filter.And(
                            Builders<Note>.Filter.Eq(n => n.Description, "Detailed Goods Description"),
                            Builders<Note>.Filter.Regex(n => n.NoteText, new BsonRegularExpression(term, "i"))
                        )
                    )
                ).ToList();

                filter &= Builders<CargowiseBookingShipment>.Filter.Or(goodsFilters);
            }

            // Pack (Range)
            if (bookingFilterDto.Pack?.Any() == true)
            {
                var packFilters = bookingFilterDto.Pack.Select(pack =>
                    Builders<CargowiseBookingShipment>.Filter.And(
                        Builders<CargowiseBookingShipment>.Filter.Gte(
                            x => x.UniversalShipmentData.Shipment.OuterPacks,
                            pack.Min
                        ),
                        Builders<CargowiseBookingShipment>.Filter.Lte(
                            x => x.UniversalShipmentData.Shipment.OuterPacks,
                            pack.Max
                        )
                    )
                ).ToList();

                filter &= Builders<CargowiseBookingShipment>.Filter.Or(packFilters);
            }

            // SubmittedDateTime (Range)
            if (bookingFilterDto.SubmittedDateTime?.Any() == true)
            {
                var dateFilters = bookingFilterDto.SubmittedDateTime.Select(date =>
                    Builders<CargowiseBookingShipment>.Filter.And(
                        Builders<CargowiseBookingShipment>.Filter.Gte(
                            x => x.CreatedAt,
                            date.Min
                        ),
                        Builders<CargowiseBookingShipment>.Filter.Lte(
                            x => x.CreatedAt,
                            date.Max
                        )
                    )
                ).ToList();

                filter &= Builders<CargowiseBookingShipment>.Filter.Or(dateFilters);
            }

            return filter;
        }

    }
}
