
public class OverviewSplitHistoryControlTowerDto
{
    public List<SplitHistory> Datas { get; set; }
    // public HistorySplitRecord Changes { get; set; }
    public Changes Changes { get; set; }
}

public class SplitHistory
{
    public string Period { get; set; }
    public List<ItemSplit> Items { get; set; }

}

public record ItemSplit(string Category, int Shipment, double Revenue, double Volume, double Gp);
public record HistorySplitRecord(double Shipment = 0.0, double Revenue = 0.0, double Volume = 0.0, double Gp = 0.0);

public class Changes
{
    public HistorySplitRecord Local {get;set;}
    public HistorySplitRecord Nominator {get;set;}
}

