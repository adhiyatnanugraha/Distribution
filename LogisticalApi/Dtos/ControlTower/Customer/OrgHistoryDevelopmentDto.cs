
using CargowiseLibrary.UniversalShipment;

public class OrgHistoryDevelopmentDto
{
   private string _name = string.Empty;
   private double _avgCurrentRevenue = 0.0;
   private double _avgCurrentGp = 0.0;
   private double _avgCurrentShipment = 0.0;
   private double _avgCurrentWeight = 0.0;
   private double _avgCurrentVolume = 0.0;
   private List<PeriodHistItem> _currents;
   private List<PeriodHistItem> _previous;
   private PeriodHistItem _changes;


   public OrgHistoryDevelopmentDto()
   {
       this._currents = new List<PeriodHistItem>();
       this._previous = new List<PeriodHistItem>();
   }

   
    public string Name
    {
        get { return _name;}
        set { _name = value;}
    }

    public double AvgCurrentRevenue
    {
        get { return _avgCurrentRevenue;}
        set { _avgCurrentRevenue = Math.Round(value,2);}
    }
    public double AvgCurrentGp
    {
        get { return _avgCurrentGp;}
        set { _avgCurrentGp = Math.Round(value,2);}
    }
    public double AvgCurrentShipment
    {
        get { return _avgCurrentShipment;}
        set {  _avgCurrentShipment = Math.Round(value,2);}
    }
    public double AvgCurrentWeight
    {
        get { return _avgCurrentWeight;}
        set {  _avgCurrentWeight = Math.Round(value,2);}
    }
    public double AvgCurrentVolume
    {
        get { return _avgCurrentVolume;}
        set {  _avgCurrentVolume = Math.Round(value,2);}
    }

    public List<PeriodHistItem> Currents
    {
        get 
        { 
            return _currents;
        }
        set { _currents = value;}
    }
    public List<PeriodHistItem> Previous
    {
        get 
        { 
            return _previous;
        }
        set { _previous = value;}
    }
    public PeriodHistItem Changes
    {
        get 
        { 
            return _changes;
        }
        set { _changes = value;}
    }

    
   

}

public record PeriodHistItem(string Period="",string Label="",double Revenue=0.0,double Volume=0.0, double Gp=0.0,int Shipment=0);



