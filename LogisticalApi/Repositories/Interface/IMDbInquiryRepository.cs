using LogisticalApi.Models;
using LogisticalApi.Models.Inquiry;
using LogisticalApi.Models.Staff;
using System;
using System.Collections.Generic;

namespace LogisticalApi.Repositories.Interface
{
    public interface IMDbInquiryRepository
    {
        IEnumerable<Inquiry> GetInquiry(DateTime? startDate, DateTime? endDate);
        Inquiry GetInquiryById(Guid id);
        Inquiry CreateInquiry(Inquiry inquiry);
        Inquiry UpdateInquiry(Inquiry inquiry);
        bool DeleteInquiry(Guid id);
    }
}
