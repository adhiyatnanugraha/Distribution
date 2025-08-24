
public class CustomerCTDTO
{
    public string? Name { get; set; }
    public PeriodStatus Current { get; set; } = new PeriodStatus(0, 0, 0, 0);
    public PeriodStatus Previous { get; set; } = new PeriodStatus(0, 0, 0, 0);
    public ChangesDto Changes { get; set; } = new ChangesDto();
}

public class ChangesDto
{
    public PercentageValue Shipment { get; set; } = new PercentageValue(0, 0);
    public PercentageValue Revenue { get; set; } = new PercentageValue(0, 0);
    public PercentageValue Volume { get; set; } = new PercentageValue(0, 0);
    public PercentageValue Gp { get; set; } = new PercentageValue(0, 0);
    public ChangesDto(PercentageValue shipment, PercentageValue revenue, PercentageValue volume, PercentageValue gp)
    {
        Shipment = shipment;
        Revenue = revenue;
        Volume = volume;
        Gp = gp;
    }

    public ChangesDto() { }
}

public record PeriodStatus(double Shipment, double Revenue, double Volume, double Gp);

public record PercentageValue(double Value, double Percentage);