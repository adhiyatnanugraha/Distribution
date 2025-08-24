using System.Globalization;
using CsvHelper;
using LogisticalApi.Dtos;
using LogisticalApi.Dtos.Pagination;
using LogisticalApi.Helpers;
using LogisticalApi.Models.CargowiseData;
using LogisticalApi.Models.LoglinesPreview;
using LogisticalApi.Repositories.Interface;
using LogisticalApi.Services.Interface.IGlobalFunction;
using Newtonsoft.Json;

namespace LogisticalApi.Services.GlobalFunction
{
    public class MetadataService : IMetadataService
    {
        private readonly IMDbNativeOrganizationRepository _nativeOrganizationRepository;
        private readonly IMDbNativeCompanyRepository _nativeCompanyRepository;
        private readonly IMDbNativeCountryRepository _nativeCountryRepository;

        private static readonly string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Asset");
        public MetadataService(
            IMDbNativeOrganizationRepository nativeOrganizationRepository,
            IMDbNativeCompanyRepository nativeCompanyRepository,
            IMDbNativeCountryRepository nativeCountryRepository
        )
        {
            _nativeOrganizationRepository = nativeOrganizationRepository;
            _nativeCompanyRepository = nativeCompanyRepository;
            _nativeCountryRepository = nativeCountryRepository;
        }

        public IEnumerable<BranchMetadata> GetBranch(string? branch)
        {
            var cwCompanies = _nativeCompanyRepository.GetNativeCompanyGlbBranchesByKeyword(branch);
            var companies = _nativeCompanyRepository.GetNativeCompanyByBranchCode(branch);

            if (cwCompanies == null) return null;
            var companyName = companies?.NativeCompanyData?.Name ?? string.Empty;
            var organizationMetadata = cwCompanies.Select(cw => new BranchMetadata
            {
                Id = cw.PK,
                BranchName = cw.BranchName ?? string.Empty,
                BranchCode = cw.Code ?? string.Empty,
                OrganizationCode = cw.OrgProxy.Code,
                Address1 = cw.Address1 ?? string.Empty,
                Address2 = cw.Address2 ?? string.Empty,
                City = cw.City ?? string.Empty,
                CountryCode = cw.CountryCode.Code ?? string.Empty,
                CountryName = GetCountryById(cw.CountryCode.Code) ?? string.Empty, // TEMPORARILY
                PostCode = cw.PostCode ?? string.Empty,
                State = cw.State ?? string.Empty,
                CompanyName = companyName
            }).ToList();

            return organizationMetadata;
        }


        // Pseudocode:
        // - For each org in cwOrg:
        //   - Find the first address in OrgAddressCollection where any capability in OrgAddressCapabilityCollection
        //     has IsMainAddress == true and AddressType == "OFC"
        //   - If found, use this address to populate BranchMetadata fields

        public IEnumerable<BranchMetadata> GetBranchOrg(string? branch)
        {
            var cwOrg = _nativeOrganizationRepository.GetNativeOrganizationsSearch(branch);

            if (cwOrg == null) return null;

            var organizationMetadata = new List<BranchMetadata>();

            foreach (var org in cwOrg)
            {
                if (org?.NativeOrganizationData == null)
                    continue;

                var mainOfficeAddress = org.NativeOrganizationData.OrgAddressCollection?
                    .FirstOrDefault(addr =>
                        addr?.OrgAddressCapabilityCollection != null &&
                        addr.OrgAddressCapabilityCollection.Any(cap =>
                            cap != null && cap.IsMainAddress == true && cap.AddressType == "OFC"
                        )
                    );

                string companyName = string.Empty;
                try
                {
                    var company = _nativeCompanyRepository.GetNativeCompanyByBranchCode(org.NativeOrganizationData.Code);
                    companyName = company?.NativeCompanyData?.Name ?? string.Empty;
                }
                catch
                {
                    companyName = string.Empty;
                }

                if (mainOfficeAddress != null)
                {
                    organizationMetadata.Add(new BranchMetadata
                    {
                        Id = org.NativeOrganizationData.PK ?? string.Empty,
                        BranchName = org.NativeOrganizationData.FullName ?? string.Empty,
                        BranchCode = org.NativeOrganizationData.Code ?? string.Empty,
                        CompanyName = companyName,
                        Address1 = mainOfficeAddress.Address1 ?? string.Empty,
                        Address2 = mainOfficeAddress.Address2 ?? string.Empty,
                        PostCode = mainOfficeAddress.PostCode ?? string.Empty,
                        CountryCode = mainOfficeAddress.CountryCode?.Code ?? string.Empty,
                        CountryName = GetCountryById(mainOfficeAddress.CountryCode?.Code ?? string.Empty) ?? string.Empty,
                        City = mainOfficeAddress.City ?? string.Empty,
                        State = mainOfficeAddress.State ?? string.Empty,
                        OrganizationCode = org.NativeOrganizationData.Code ?? string.Empty
                    });
                }
            }

            return organizationMetadata;
        }

        public IEnumerable<ContactDto> GetBranchEmailAddress(string? branch)
        {
            if (string.IsNullOrWhiteSpace(branch))
                return Enumerable.Empty<ContactDto>();

            var dropdownFile = Path.Combine(filePath, "EmailAddressByBranch.json");

            if (!File.Exists(dropdownFile))
                return Enumerable.Empty<ContactDto>();

            try
            {
                var json = File.ReadAllText(dropdownFile);
                var dropdownData = JsonConvert.DeserializeObject<Dictionary<string, List<ContactDto>>>(json);

                return dropdownData?.GetValueOrDefault(branch) ?? Enumerable.Empty<ContactDto>();
            }
            catch
            {
                return Enumerable.Empty<ContactDto>();
            }
        }

        public object GetConsigneeConsignor(string? companySearch)
        {
            var cwCompanies = _nativeOrganizationRepository.GetNativeOrganizationsMetaData(companySearch);
            List<OrganizationMetadata> consignee = new List<OrganizationMetadata>();
            List<OrganizationMetadata> consignor = new List<OrganizationMetadata>();
            var countries = GetCountries(null);
            foreach (var cw in cwCompanies)
            {
                OrganizationMetadata comp = new OrganizationMetadata();
                var org = cw.NativeOrganizationData;
                comp.Id = org.PK;
                comp.Address1 = org.OrgAddressCollection[0].Address1 ?? string.Empty;
                comp.Address2 = org.OrgAddressCollection[0].Address2 ?? string.Empty;
                comp.City = org.OrgAddressCollection[0].City ?? string.Empty;
                comp.Company = org.FullName ?? string.Empty;
                comp.State = org.OrgAddressCollection[0].State;
                var countryId = org.OrgAddressCollection[0].CountryCode.Code ?? string.Empty;
                comp.CountryCode = countryId;
                comp.CountryName = GetCountryById(countryId);

                comp.PostCode = org.OrgAddressCollection[0].PostCode ?? string.Empty;

                if (cw.NativeOrganizationData.IsConsignor) consignee.Add(comp);
                if (cw.NativeOrganizationData.IsConsignee) consignor.Add(comp);
            }
            return new
            {
                consignee = consignee,
                consignor = consignor
            };
        }

        public IEnumerable<string> GetCountries(string? country)
        {
            IEnumerable<LoglinesUNLOCO> unlocos = GetUNLOCOS();
            List<string> countries = new List<string>();
            countries = unlocos
                        .Where(u => string.IsNullOrEmpty(u.Location))
                        .Where(u => string.IsNullOrEmpty(u.Change))
                        .Select(u => u.Name.ToLower())
                        .ToList();

            if (!string.IsNullOrEmpty(country))
            {
                string countryLower = country.ToLower();
                countries = countries.Where(c => c.Contains(countryLower)).ToList();
            }
            TextInfo textInfo = CultureInfo.CurrentCulture.TextInfo;
            countries = countries.Select(c => textInfo.ToTitleCase(c)).ToList();
            return countries.Take(5);
        }
        public IEnumerable<CargowiseNativeCountrySimplifiedDto> GetCountry(PaginationFilterDto paginationFilterDto)
        {
            var countries = CountryLookup.GetCountriesByFilter(paginationFilterDto.Search);
            List<CargowiseNativeCountrySimplifiedDto> c = new List<CargowiseNativeCountrySimplifiedDto>();

            foreach (var country in countries)
            {
                CargowiseNativeCountrySimplifiedDto cargowiseNativeCountrySimplifiedDto = new CargowiseNativeCountrySimplifiedDto()
                {
                    CountryName = country.Value,
                    CountryCode = country.Key,
                };

                c.Add(cargowiseNativeCountrySimplifiedDto);
            }

            return c;
        }

        public IEnumerable<CargowiseNativeStateSimplifiedDto> GetStates(PaginationFilterDto paginationFilterDto)
        {
            var states = StateLookUp.GetStatesByCountryRegion(paginationFilterDto.Search);
            List<CargowiseNativeStateSimplifiedDto> c = new List<CargowiseNativeStateSimplifiedDto>();

            foreach (var state in states)
            {
                CargowiseNativeStateSimplifiedDto cargowiseNativeStateSimplifiedDto = new CargowiseNativeStateSimplifiedDto()
                {
                    StateCode = state.Key,
                    StateName = state.Value,
                };

                c.Add(cargowiseNativeStateSimplifiedDto);
            }

            return c;
        }

        public IEnumerable<LoglinesCurrency> GetCurrency(string? currency)
        {
            var currencyPath = Path.Combine(filePath, "currency.csv");
            List<LoglinesCurrency> currencyList;
            using (var reader = new StreamReader(currencyPath))
            using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
            {
                currencyList = csv.GetRecords<LoglinesCurrency>().ToList();
            }

            if (!string.IsNullOrWhiteSpace(currency))
            {
                currencyList = currencyList
                    .Where(c => !string.IsNullOrEmpty(c.Code) && c.Code.Contains(currency, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            return currencyList;
        }


        public object GetPort(string? origin, string? destination)
        {
            var unlocos = GetUNLOCOS();
            var port = unlocos.Where(u => !string.IsNullOrEmpty(u.Location)).ToList();
            port.ForEach(u =>
            {
                u.Location = u.Country + u.Location;
            });
            var origins = port;
            var destinations = port;
            if (origin != null)
            {
                origins = origins.Where(o => o.Name.ToLower().Contains(origin.ToLower())
                || o.Location.ToLower().Contains(origin.ToLower())).ToList();
            }
            if (destination != null)
            {
                destinations = destinations.Where(d => d.Name.ToLower().Contains(destination.ToLower())
                || d.Location.ToLower().Contains(destination.ToLower())).ToList();
            }

            return new
            {
                Origin = origins,
                Destination = destinations,
            };
        }
        public object GetPort(string? port)
        {
            if (string.IsNullOrWhiteSpace(port) || port.Length < 2)
            {
                port = "AA";
            }

            var ports = GetUNLOCOS()
                .Where(u => !string.IsNullOrWhiteSpace(u.Location))
                .Select(u =>
                {
                    u.Location = u.Country + u.Location;
                    return u;
                })
                .Where(
                    u => u.Location.StartsWith(port, StringComparison.OrdinalIgnoreCase) ||
                         u.Name.StartsWith(port, StringComparison.OrdinalIgnoreCase)
                )
                .ToList();

            return ports;
        }

        public object GetContainerMode(string? containerSearch, string? transportMode)
        {
            var containerPath = Path.Combine(filePath, "Container List-CargoWise One Export - 20240812150741 - 853.csv");
            List<ContainerModeMetadata> containerModeList = new List<ContainerModeMetadata>();
            using (var reader = new StreamReader(containerPath))
            using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
            {
                containerModeList = csv.GetRecords<ContainerModeMetadata>().ToList();
            }

            if (!String.IsNullOrEmpty(transportMode?.Trim()))
            {
                containerModeList = containerModeList.Where(c => c.Mode.Equals(transportMode, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            if (!String.IsNullOrEmpty(containerSearch))
            {
                containerModeList = containerModeList.Where(c => c.Description.ToLower().Contains(containerSearch.ToLower())
                || c.Code.ToLower().Contains(containerSearch.ToLower())).ToList();
            }
            return containerModeList.Take(10);
        }
        public string GetCountryById(string countryId)
        {
            var unlocos = GetUNLOCOS();
            return unlocos.Where(u => string.IsNullOrEmpty(u.Location)).FirstOrDefault(c => c.Country.ToLower().Contains(countryId.ToLower())).Name ?? null;

        }

        private List<LoglinesUNLOCO> GetUNLOCOS()
        {
            var unlocoPath = Path.Combine(filePath, "2024-1 UNLOCODE CodeList.csv");
            List<LoglinesUNLOCO> unlocos;
            using (var reader = new StreamReader(unlocoPath))
            using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
            {
                unlocos = csv.GetRecords<LoglinesUNLOCO>().ToList();
            }
            return unlocos;
        }

        public object GetDocumentType(string? type)
        {
            var codes = DocumentCodeLookup.Search(type);
            return codes;
        }
    }
}
