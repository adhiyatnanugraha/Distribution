
using CargowiseLibrary.UniversalShipment;

public class CustomerOverallDto
{
    public string Name { get; set; }
    public OverallCustomer Overall { get; set; }
    public PeriodShipment Previous { get; set; }
    public CurrentPeriod Current { get; set; }
    public ChangesPeriod Changes { get; set; }

}

public class PeriodShipment
{
    private string _period = string.Empty;
    private int _shipment = 0;
    private double _revenue = 0.0;
    private double _volume = 0.0;
    private double _gp = 0.0;
    public PeriodShipment(string period, int shipment, double revenue, double volume, double gp)
    {
        this._period = period;
        this._shipment = shipment;
        this._revenue = revenue;
        this._volume = volume;
        this._gp = gp;
    }
    public string Period { get { return _period; } }
    public int Shipment { get { return _shipment; } }
    public double Revenue { get { return _revenue; } }
    public double Volume { get { return _volume; } }
    public double Gp { get { return _gp; } }
}

public class OverallCustomer 
{
    public CustOverallOrgShipmentDto Shipment {get;set;}
    public CustOverallOrgRevGpDto Charge {get;set;}
    public List<ItemListOrgChargeDto> ListOrganization {get;set;}
}

public class CurrentPeriod : PeriodShipment
{
    private double _avgGpShipment = 0.0;
    private CurrentPercentage _currentPercentage;
    public CurrentPeriod(CurrentPercentage currentPercentage, double avgGpShipment, string period, int shipment, double revenue, double volume, double gp) : base(period, shipment, revenue, volume, gp)
    {
        this._avgGpShipment = avgGpShipment;
        this._currentPercentage = currentPercentage;
    }

    public double AvgGpShipment { get { return _avgGpShipment; } }
    public CurrentPercentage CurrentPercentage { get { return _currentPercentage; } }
}

public class ChangesPeriod
{
    public ChangesPercentage Shipment { get; set; }
    public ChangesPercentage Revenue { get; set; }
    public ChangesPercentage Volume { get; set; }
    public ChangesPercentage Gp { get; set; }
}

public record CurrentPercentage(double Revenue, double Volume, double Gp);

public class ChangesPercentage
{
    private double _value = 0.0;
    private double _percent = 0.0;

    public ChangesPercentage(){}
    public ChangesPercentage(double value,double percent)
    {
        this._value = value;
        this._percent = percent;
    }
    
   public double Value
    {
        get { return _value; }  
        set
        {
            if (value >= 0)  
                _value = value;
        }
    }

    public double Percent
    {
        get { return _percent; }  
        set
        {
            if (value >= 0)  
                _percent = value;
        }
    }
    

}

public record OverallShipment(string Period="",int TotalShipment = 0);
public record OverallRevGp(string Period="",double TotalRev=0.0,double TotalGp=0.0,double TotalVolume=0.0);
public record PeriodCharge(string Period="",double Revenue=0.0,double Gp=0.0,double volume=0.0,int shipment=0,string VolumeUnit="");

public class CustOverallOrgShipmentDto
{
    public OverallShipment Current {get;set;}    
    public OverallShipment Changes {get;set;}    
}
public class CustOverallOrgRevGpDto
{
    public string Currency {get;set;}
    public string VolumeUnit {get;set;}
    public OverallRevGp Current {get;set;}    
    public OverallRevGp Previous {get;set;}    
    public OverallRevGp Changes {get;set;}    
}
public class ItemListOrgChargeDto
{
    public string Currency {get;set;}
    public string Name {get;set;}
    public double RevenuePercentage {get;set;}
    public double GpPercentage {get;set;}
    public double VolumePercentage {get;set;}
    public double ShipmentPercentage {get;set;}
    public double AvgPerShipment {get;set;}
    public PeriodCharge Current {get;set;}    
    public PeriodCharge Previous {get;set;}    
    public ChangesPeriod Changes {get;set;}    
}


public class CustomerChargeLine
{
    public string Key {get;set;}
    public double SellLocalAmount {get;set;}
    public double CostLocalAmount {get;set;}
    public double Gp {get;set;}
    public int Shipment {get;set;}
}