using LogisticalApi.Models;

namespace LogisticalApi.Dtos.BookingData
{
    public class ReferenceDto
    {
        public string Country { get; set; }
        public Dropdown NumberType { get; set; }
        public string Number { get; set; }
        public string TypeDescription { get; set; }
        public string IssueDate { get; set; }
        public string Information { get; set; }
    }

}
