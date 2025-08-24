
public class BranchHistoryDevelopmentDto
{
    public double AvgRevenue { get; set; }
    public double AvgGp { get; set; }
    public double AvgShipment { get; set; }
    public double AvgVolume { get; set; }

    public BranchHistoryPeriod? Current { get; set; }
    public BranchHistoryPeriod? Previous { get; set; }
    public BranchItemChangesPeriod Changes { get; set; }

}

public class BranchHistoryPeriod
{
    private string _period = string.Empty;
    private List<BranchItemPeriod> _items;

    public BranchHistoryPeriod()
    {
        if (this._items == null)
        {
            this._items = new List<BranchItemPeriod>();
        }
    }

    public BranchHistoryPeriod(string period, List<BranchItemPeriod> items):this()
    {
        this._period = period;
        this._items = items;
    }

    public string Period { get { return _period; } set { _period = value; } }
    public List<BranchItemPeriod> Items { get; set; }
}


public record BranchItemPeriod(string Period = "", string Label = "", int Shipment = 0, double Revenue = 0.0, double Volume = 0.0, double Gp = 0.0);
public record BranchItemChangesPeriod(double Shipment = 0.0, double Revenue = 0.0, double Volume = 0.0, double Gp = 0.0);
public record ItemPeriod(int Shipment, double Revenue, double Volume, double Gp);



