using System.ComponentModel.DataAnnotations;

namespace LogisticalApi.Dtos.SummaryShipment
{
    public class UpdateStatusSummaryShipmentDto
    {
        public string StatusId { get; set; }
        public string JobNo { get; set; }

    }
}
