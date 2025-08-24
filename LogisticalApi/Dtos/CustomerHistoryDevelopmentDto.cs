
public class CustomerHistoryDevelopmentDto
{
    public int AvgShipment {get;set;} 
    public double AvgRevenue {get;set;} 
    public double AvgVolume {get;set;} 
    public double AvgGp {get;set;} 
    public PeriodHistory Current { get; set; }
    public PeriodHistory Previous { get; set; }

}

public class PeriodHistory
{
    public string Period { get; set; }
    public List<ItemHistory> Items {get;set;}

}


public record ItemHistory(string label,int Shipment, double Revenue, double Volume, double Gp);



