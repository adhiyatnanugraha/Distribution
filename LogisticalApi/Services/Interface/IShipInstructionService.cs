using LogisticalApi.Dtos;
using LogisticalApi.Dtos.BookingData;
using LogisticalApi.Dtos.Pagination;
using LogisticalApi.Models;
using LogisticalApi.Models.CargowiseData;
using LogisticalApi.Models.Staff;

namespace LogisticalApi.Services.Interface
{
    public interface IShipInstructionService
    {
        Task<IEnumerable<ShipInstruction>> GetShippingInstructions(CurrentStaff staff, PaginationFilterDto validFilter, BookingFilterDto? bookingFilter);
        ShipInstructionDetails GetShipInstruction(string shipNo);
        Task<Dictionary<string, int>> GetStatusCount(CurrentStaff staff, DashboardFilterDto? dashboardFilter, BookingFilterDto? bookingFilterDto);
        CargowiseBookingShipment UpdateShippingInstruction(CargowiseBookingShipment univ);
        Task<CargowiseBookingShipment> DraftShippingInstruction(ShipInstructionCreate book, Guid user);
        Task<object> SubmitShippingInstruction(ShipInstructionCreate booking, Guid user);
        bool SetShipInstructionToComplete(string shipmentNo, string token);
        dynamic DecodeTokenWithVendorInfo(string token);
    }
}
