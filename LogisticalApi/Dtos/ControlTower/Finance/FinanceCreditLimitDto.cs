public class FinanceCreditLimitDto
{
    public List<OrgCreditLimit> Items { get; set; }

}

public record OrgCreditLimit(string Org = "", double CreditLimit = 0.0, string Currency = "");