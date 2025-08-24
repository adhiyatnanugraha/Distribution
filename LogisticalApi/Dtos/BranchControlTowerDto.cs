
public class BranchCTDTO
{
    public Branch Branch {get;set;}
    public BranchPeriod Current {get;set;}
    public BranchPeriod Previous {get;set;}
    public BranchChanges Changes {get;set;}
}


public record Branch(string Code = "", string Name = "");
public record BranchPeriod(string Period = "", string Org = "", int Shipment = 0, double Revenue = 0.0, double Volume = 0.0, double Gp = 0.0);
public record BranchItemChanges(double Value = 0.0, double Percent = 0.0);

public class BranchChanges
{
    public BranchItemChanges Shipment {get;set;}
    public BranchItemChanges Revenue {get;set;}
    public BranchItemChanges Volume {get;set;}
    public BranchItemChanges Gp {get;set;}
}


