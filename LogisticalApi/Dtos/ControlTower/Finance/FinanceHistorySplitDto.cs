public class FinanceHistorySplitDto
    {
        public Double OverviewLocal { get; set; }
        public Double OverviewNominator { get; set; }
        public FinancePeriodHistorySplitDto Current { get; set; }
        public FinancePeriodHistorySplitDto Previous {get;set;}
        public FinanceChangesSplitValue Changes {get;set;}

    }
    

    public class FinancePeriodHistorySplitDto
    {
        public FinanceItemSplitValue Local {get;set;}
        public FinanceItemSplitValue Nominator {get;set;}

    }

    public record FinanceItemSplitValue(string Period = "", string Status = "", string Currency = "", double Value = 0.0);
    public record FinanceChangesSplitValue(string Currency = "", double LocalValue = 0.0,double NominatorValue = 0.0);
