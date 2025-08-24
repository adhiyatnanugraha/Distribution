using CargowiseLibrary.NativeCompany;
using LogisticalApi.Models.CargowiseData;

namespace LogisticalApi.Dtos
{
    public class CargowiseNativeCompanySimplifiedDto
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public string Address1 { get; set; }
        public string Address2 { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string PostCode { get; set; }
        public string CountryCode { get; set; }
        public string CountryName { get; set; }
        public string Phone { get; set; }
        public string Fax { get; set; }
        public string Email { get; set; }
        public string LocalCurrencyCode { get; set; }
    }
}
