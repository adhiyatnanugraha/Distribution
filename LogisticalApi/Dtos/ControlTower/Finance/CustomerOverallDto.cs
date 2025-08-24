
public class FinanceOutstandingDto
{
    private int _shipment = 0;
    private double _amount = 0.0;
    public int ShipmentOverall
    {
        get
        {
            return _shipment;
        }

        set
        {
            _shipment = value;
        }
    }
    public double AmountOverall 
    { 
        get
        {
            return _amount;
        }

        set
        {
            _amount = value;
        }
    }
   
    public Dictionary<string,OutstandingDto> Items {get;set;}
    
}

public record OutstandingDto(string Name="",string Currency = "",int shipment=0,double Amount=0.0,double Percent=0.0);




