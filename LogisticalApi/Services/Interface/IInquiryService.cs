using LogisticalApi.Models.Inquiry;

namespace LogisticalApi.Services.Interface
{
    public interface IInquiryService
    {
        IEnumerable<Inquiry> GetInquiry(DateTime? startDate = null, DateTime? endDate = null);
        Inquiry GetInquiryById(Guid id);
        Inquiry CreateInquiry(Inquiry item);
        Inquiry UpdateInquiry(Inquiry inquiry);
        bool DeleteInquiry(Guid Id);
    }
}
