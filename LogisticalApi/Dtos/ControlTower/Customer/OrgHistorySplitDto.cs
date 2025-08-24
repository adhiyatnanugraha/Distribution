public class OrgHistorySplitDto
{
    private int _ovShipment = 0;
    private double _ovRevenue = 0.0;
    private double _ovVolume = 0.0;
    private double _ovGp = 0.0;

    public OrgHistoryItemDto Current {get;set;}
    public OrgHistoryItemDto Previous {get;set;}
    public OrgHistoryItemDto Changes {get;set;}
    public int OverallShipment
    {
        get
        {
            return _ovShipment;
        }

        set
        {
            _ovShipment = value;
        }
    }
    public double OverallRevenue
    {
        get
        {
            return _ovRevenue;
        }

        set
        {
            _ovRevenue = value;
        }
    }
    public double OverallVolume
    {
        get
        {
            return _ovVolume;
        }

        set
        {
            _ovVolume = value;
        }
    }
    public double OverallGp
    {
        get
        {
            return _ovGp;
        }

        set
        {
            _ovGp = value;
        }
    }

}

public class OrgHistoryItemDto
{
    public OrgHistorySplitItem Local {get;set;}
    public OrgHistorySplitItem Nominator {get;set;}
}

public record OrgHistorySplitItem(string Period,string Status,int Shipment,double Revenue,double Volume, double Gp);




