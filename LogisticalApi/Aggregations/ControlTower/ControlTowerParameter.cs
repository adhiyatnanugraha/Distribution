using CargowiseLibrary.UniversalShipment;
using LogisticalApi.Dtos;

public class ControlTowerParameter
{
    private ControlTowerFilterDto? _controlTowerFilter;
    private string _countryCode;
    private string _currencyCode;
    private DateType _dateType;
    private DateTime _startDate;
    private DateTime _endDate;
    public ControlTowerParameter(ControlTowerFilterDto? controlTowerFilter,PerformanceFilterDto performanceFilter,string countryCode, string currencyCode)
    {
        _controlTowerFilter = controlTowerFilter;
        _countryCode = countryCode;
        _currencyCode = currencyCode;
        
        if (!string.IsNullOrEmpty(performanceFilter.ShipmentDateBy)
            && performanceFilter.ShipmentDateBy.ToLower().Equals("etd"))
        {
            _dateType = DateType.Departure;
        }else
        {
            _dateType = DateType.Arrival;
        }

        _startDate = DateTime.Parse(performanceFilter.StartDate);
        _endDate = DateTime.Parse(performanceFilter.EndDate);
        
    }
    public ControlTowerFilterDto? ControlTowerFilter { get{ return _controlTowerFilter;} }
    public DateType DateType { get { return _dateType; } }
    public DateTime StartDate { get { return _startDate; } }
    public DateTime EndDate { get { return _endDate; } }
    public string CountryCode { get{return _countryCode;} }
    public string CurrencyCode { get { return _currencyCode; } }
}