using DocumentFormat.OpenXml.Drawing.Charts;

public class FinanceAvgMonthlyDto
    {
        public List<MonthlyPeriodItem> Current { get; set; }
        public List<MonthlyPeriodItem> Previous { get; set; }
        public double TotalCurrentAvg {get;set;}
        public double TotalPreviousAvg {get;set;}

    }

    public record MonthlyPeriodItem(string Period = "", string Currency = "",string Label="", double Value = 0.0,double avg = 0.0);
    
    