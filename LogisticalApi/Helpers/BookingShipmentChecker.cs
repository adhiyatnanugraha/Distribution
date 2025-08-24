using CargowiseLibrary.UniversalShipment;
using LogisticalApi.Dtos;
using LogisticalApi.Models.CargowiseData;
using MongoDB.Bson;
using MongoDB.Driver;

namespace LogisticalApi.Helpers
{
    public class BookingShipmentChecker
    {
        public FilterDefinition<CargowiseBookingShipment> CheckObjectShipmentEqualCondition(FilterDefinitionBuilder<CargowiseBookingShipment> filterBuilder, string path, string value)
        {
            var shipmentFilter = filterBuilder.Eq($"UniversalShipmentData.Shipment.{path}", value);
            var subShipmentFilter = filterBuilder.Eq($"UniversalShipmentData.Shipment.SubShipmentCollection.{path}", value);

            return ConditionBuilder(path, filterBuilder, shipmentFilter, subShipmentFilter);
        }
        public FilterDefinition<CargowiseBookingShipment> CheckObjectShipmentContainCondition(FilterDefinitionBuilder<CargowiseBookingShipment> filterBuilder, string path, string value)
        {
            var shipmentFilter = filterBuilder.Regex($"UniversalShipmentData.Shipment.{path}", new BsonRegularExpression(value, "i"));
            var subShipmentFilter = filterBuilder.Regex($"UniversalShipmentData.Shipment.SubShipmentCollection.{path}", new BsonRegularExpression(value, "i"));

            return ConditionBuilder(path, filterBuilder, shipmentFilter, subShipmentFilter);
        }
        public FilterDefinition<CargowiseBookingShipment> CreateDateFilter(FilterDefinitionBuilder<CargowiseBookingShipment> _filterBuilder, string startDateStr, string endDateStr, bool isEstimate, DateType dateType)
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

        public FilterDefinition<CargowiseBookingShipment> ApplyFilter(FilterDefinitionBuilder<CargowiseBookingShipment> filterBuilder, FilterDefinition<CargowiseBookingShipment> filter, DashboardFilterDto dashboardFilter)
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

        private FilterDefinition<CargowiseBookingShipment> CheckSubShipmentObjectEmptyCondition(FilterDefinitionBuilder<CargowiseBookingShipment> filterBuilder, string path)
        {
            return filterBuilder.Or(
                filterBuilder.Eq($"UniversalShipmentData.Shipment.SubShipmentCollection.{path}", BsonNull.Value),
                filterBuilder.Exists($"UniversalShipmentData.Shipment.SubShipmentCollection.{path}", false)
            );
        }


        private FilterDefinition<CargowiseBookingShipment> ConditionBuilder(string path, FilterDefinitionBuilder<CargowiseBookingShipment> filterBuilder, FilterDefinition<CargowiseBookingShipment> shipmentFilter, FilterDefinition<CargowiseBookingShipment> subShipmentFilter)
        {
            var subShipmentObjectEmptyCondition = CheckSubShipmentObjectEmptyCondition(filterBuilder, path);
            return filterBuilder.Or(
                            filterBuilder.And(subShipmentObjectEmptyCondition, shipmentFilter),
                            filterBuilder.And(
                                filterBuilder.Not(subShipmentObjectEmptyCondition),
                                subShipmentFilter)
                        );
        }
    }
}
