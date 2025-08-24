namespace LogisticalApi.Dtos
{
    public class InvoicePaid
    {
        public int TotalOpenInvoice { get; set; } = 0;
        private decimal _totalOpenInvoiceAmount = 0.00m;
        public decimal TotalOpenInvoiceAmount
        {
            get => _totalOpenInvoiceAmount;
            set => _totalOpenInvoiceAmount = Math.Round(value, 2);
        }
        public InvoiceDetail WithinPaymentTerm { get; set; } = new InvoiceDetail();
        public InvoiceDetail OneWeek { get; set; } = new InvoiceDetail();
        public InvoiceDetail TwoWeek { get; set; } = new InvoiceDetail();
        public InvoiceDetail OneMonth { get; set; } = new InvoiceDetail();
        public InvoiceDetail TwoMonth { get; set; } = new InvoiceDetail();
        public InvoiceDetail ThreeMonth { get; set; } = new InvoiceDetail();
    }

    public class InvoiceDetail
    {
        private decimal _amount = 0.00m;
        private decimal _percent = 0.00m;

        public decimal Amount
        {
            get => _amount;
            set => _amount = Math.Round(value, 2);
        }

        public decimal Percent
        {
            get => _percent;
            set => _percent = Math.Round(value, 2);
        }
    }
}
