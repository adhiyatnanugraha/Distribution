using LogisticalApi.Models.Inquiry;
using LogisticalApi.Repositories.Interface;
using LogisticalApi.Services.Interface;
using System;
using System.Collections.Generic;

namespace LogisticalApi.Services
{


    public class InquiryService : IInquiryService
    {
        
        private readonly IMDbInquiryRepository repository;

        public InquiryService(IMDbInquiryRepository repository)
        {
            this.repository = repository;
        }

        public IEnumerable<Inquiry> GetInquiry(DateTime? startDate, DateTime? endDate)
        {
          	return repository.GetInquiry(startDate, endDate);
        }
        public Inquiry GetInquiryById(Guid id)
        {
          	return repository.GetInquiryById(id);
        }
		public Inquiry CreateInquiry(Inquiry inquiry)
		{
			return repository.CreateInquiry(inquiry);
		}
		public Inquiry UpdateInquiry(Inquiry inquiry)
		{
			return repository.UpdateInquiry(inquiry);
		}
        public bool DeleteInquiry(Guid Id)
		{
			return repository.DeleteInquiry(Id);
		}
  }
}
