public class FinancePnLDto
    {
        public PnLValueDto Revenue {get;set;}
        public FinancePnLListDto Cost {get;set;}
        public FinancePnLListDto Gp {get;set;}
        public FinancePnLListDto Opex {get;set;}
        public PnLValueDto NetProfit {get;set;}

    }

    public class FinancePnLListDto
    {
        public PnLValueDto Value {get;set;}
        public List<PnLValueDto> Items {get;set;}
    }

    public class PnLValueDto
    {
        public PeriodItem Current { get; set; }
        public PeriodItem Previous { get; set; }
        public PeriodChangesItem Changes { get; set; }
    }

    public record PeriodItem(string Period = "", string Desc = "", string Currency = "", double Value = 0.0);
    public record PeriodChangesItem(double Value = 0.0, double Percent = 0.0);