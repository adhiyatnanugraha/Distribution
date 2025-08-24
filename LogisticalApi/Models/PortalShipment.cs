namespace LogisticalApi.Models
{
    public class PortalShipment
    {
        public Guid Id { get; set; }
        public string TransportMode { get; set; }
        public string Incoterm { get; set; }
        public string ServiceLevel { get; set; }
        public string Weight { get; set; }
        public string Volume { get; set; }
        public string Commodity { get; set; }
        public string Chargeable { get; set; }
        public string GoodsValue { get; set; }
        public string InsuranceValue { get; set; }

        // Pickup From 
        public string PCompany { get; set; }
        public string PAddress { get; set; }
        public string PPostalCode { get; set; }
        public string PCity { get; set; }
        public string POrigin { get; set; }
        public string PCountry { get; set; }
        public string PContact { get; set; }
        public string PPhone { get; set; }
        public string PFax { get; set; }
        public string PEmail { get; set; }

        //Deliver To 
        public string DCompany { get; set; }
        public string DAddress { get; set; }
        public string DPostalCode { get; set; }
        public string DCity { get; set; }
        public string DDestination { get; set; }
        public string DCountry { get; set; }
        public string DContact { get; set; }
        public string DPhone { get; set; }
        public string DFax { get; set; }
        public string DEmail { get; set; }
    }
}
