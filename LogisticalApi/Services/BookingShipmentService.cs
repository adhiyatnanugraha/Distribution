using ControlGlobalApi.Services.Interface;
using LogisticalApi.Models;
using LogisticalApi.Models.CargowiseData;
using LogisticalApi.Models.Settings;
using LogisticalApi.Repositories.Interface;
using LogisticalApi.Services.Interface;
using Microsoft.Extensions.Options;
using System.Globalization;
using System.IO.Compression;
using System.Net.Http.Headers;
using System.Text;
using CargowiseLibrary.UniversalShipment;
using System.Xml.Linq;
using LogisticalApi.Dtos.Pagination;
using Newtonsoft.Json;
using CsvHelper;
using LogisticalApi.Models.LoglinesPreview;
using Microsoft.IdentityModel.Tokens;
using LogisticalApi.Helpers;
using LogisticalApi.Dtos;
using LogisticalApi.Dtos.LastMilestone;
using Renci.SshNet.Common;
using Renci.SshNet;
using System.Xml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using LogisticalApi.Models.Staff;
using LogisticalApi.Dtos.BookingData;
using System.Diagnostics;
using LogisticalApi.Services.Interface.INative;
using Microsoft.AspNetCore.Mvc;

namespace LogisticalApi.Services
{
    public class BookingShipmentService : IBookingShipmentService
    {
        private readonly AppSettings _appSettings;
        private readonly IMainService _mainService;
        private readonly IMDbNativeUnlocoRepository _unloco;
        private readonly SftpInboundSettings _sftpInboundSettings;
        private readonly IMDbBookingShipmentsRepository _bookingShipmentsRepository;
        private readonly IMDbBookingFormOptionsRepository _bookingFormOptionsRepository;
        private readonly IMDbNativeOrganizationRepository _nativeOrganizationRepository;
        private readonly IMDbNativeCompanyRepository _nativeCompanyRepository;
        private static readonly string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Asset");
        private readonly IMDbNativeStaffRepository _staffRepository;
        private readonly INativeCountryService _nativeCountryService;
        private readonly IMDbVendorBookingRepository _mDbVendorBookingRepository;
        private readonly SftpHelper _sftpHelper;
        private readonly ILogger<BookingShipmentService> _logger;
        public BookingShipmentService(
            IOptions<AppSettings> appSettings,
            IMainService mainService,
            IMDbNativeUnlocoRepository unloco,
            IOptions<SftpInboundSettings> sftpInboundSettings,
            IMDbBookingShipmentsRepository bookingShipmentsRepository,
            IMDbBookingFormOptionsRepository bookingFormOptionsRepository,
            IMDbNativeOrganizationRepository mDbNativeOrganizationRepository,
            IMDbNativeCompanyRepository mDbNativeCompanyRepository,
            IMDbNativeStaffRepository mDbNativeStaffRepository,
            IMDbVendorBookingRepository mDbVendorBookingRepository,
            INativeCountryService nativeCountryService,
            SftpHelper sftpHelper,
            ILogger<BookingShipmentService> logger
            )
        {
            _appSettings = appSettings.Value;
            _mainService = mainService;
            _unloco = unloco;
            _bookingShipmentsRepository = bookingShipmentsRepository;
            _bookingFormOptionsRepository = bookingFormOptionsRepository;
            _nativeOrganizationRepository = mDbNativeOrganizationRepository;
            _nativeCompanyRepository = mDbNativeCompanyRepository;
            _staffRepository = mDbNativeStaffRepository;
            _nativeCountryService = nativeCountryService;
            _mDbVendorBookingRepository = mDbVendorBookingRepository;
            _sftpInboundSettings = sftpInboundSettings.Value;
            _logger = logger;
            _sftpHelper = sftpHelper;
        }
        public async Task<IEnumerable<LoglinesBooking>> GetLoglinesBookings(CurrentStaff staff,PaginationFilterDto validFilter, BookingFilterDto? bookingFilter)
        {
            var shipments = await _bookingShipmentsRepository.GetBookingShipments(staff,validFilter,bookingFilter);
            List<LoglinesBooking> bookings = new List<LoglinesBooking>();
            foreach (var shipment in shipments)
            {
                var ship = shipment.UniversalShipmentData.Shipment;
                LoglinesBooking booking = new LoglinesBooking();
                booking.BookingNo = ship.DataContext.DataSourceCollection.FirstOrDefault(ds => ds.Type == "ForwardingBooking")?.Key ?? string.Empty;
                if (booking.BookingNo == null || booking.BookingNo == string.Empty) continue;
                var eventCode = ship?.MilestoneCollection?
                    .OrderByDescending(m => m.Sequence)
                    .FirstOrDefault()?.EventCode ?? "undefined";
                switch (eventCode.ToLower())
                {
                    case "dft":
                        booking.Status = "draft";
                        break;
                    case "dsn":
                        booking.Status = "submitted";
                        break;
                    default:
                        booking.Status = "others";
                        break;
                }
                booking.GoodsDescription = ship.GoodsDescription;
                booking.ShippersRef = ship.AgentsReference;
                booking.OriginPort = ship.PortOfOrigin?.Code ?? string.Empty + " - " + ship.PortOfOrigin?.Name ?? string.Empty;
                booking.DestinationPort = ship.PortOfDestination?.Code ?? string.Empty + " - " + ship.PortOfDestination?.Name ?? string.Empty;
                booking.Packs = ship.OuterPacks;
                booking.WeightMeasureKG = ship.TotalWeight.ToString() + " " + ship.TotalWeightUnit?.Code ?? string.Empty;
                booking.VolumeMeasureM3 = ship.TotalVolume.ToString() + " " + ship.TotalVolumeUnit?.Code ?? string.Empty;
                booking.MasterBill = ship.WayBillNumber;
                booking.LoadPortArrivalConsol = ship.PortOfOrigin?.Code ?? string.Empty + " - " + ship.PortOfOrigin?.Name ?? string.Empty;
                booking.DischargePortArrivalConsol = ship.PortOfDischarge?.Code ?? string.Empty + " - " + ship.PortOfDischarge?.Name ?? string.Empty;
                booking.ConsignorName = ship.OrganizationAddressCollection?.FirstOrDefault(oa => oa.AddressType == "ConsignorDocumentaryAddress")?.CompanyName ?? string.Empty;
                booking.ConsigneeName = ship.OrganizationAddressCollection?.FirstOrDefault(oa => oa.AddressType == "ConsigneeDocumentaryAddress")?.CompanyName ?? string.Empty;
                booking.DatesIssueDate = ship.DateCollection?.FirstOrDefault(d => d.Type.ToString() == "BookingConfirmed")?.Value ?? string.Empty;
                booking.ETDArrivalConsol = ship.LocalProcessing?.EstimatedDelivery ?? string.Empty;
                booking.ETDInternationalArrivalConsol = ship.LocalProcessing?.EstimatedDelivery ?? string.Empty;
                booking.SystemLastEdit = ship.DataContext.TriggerDate;
                booking.FlagsCanceledStatus = ship.IsCancelled;
                booking.FlagsDirect = ship.IsDirectBooking;



                bookings.Add(booking);
            }
            return bookings;
        }

        public async Task<CargowiseBookingShipment> DraftBookingShipment(LoglinesBookingCreate book, Guid user)
        {
            try
            {
                var staff = _staffRepository.GetNativeStaff(user);

                CargowiseBookingShipment booking = BookingShipmentMapping(book, user);

                CargowiseBookingShipment existingDraft = null;

                if (!string.IsNullOrEmpty(book.DraftNo))
                {
                    existingDraft = _bookingShipmentsRepository.GetBookingShipmentByDataSourceKey(book.DraftNo);
                }

                if (existingDraft != null && existingDraft.DataSourceBookingKey.StartsWith("D-"))
                {
                    existingDraft.UniversalShipmentData = booking.UniversalShipmentData;
                    existingDraft.UpdatedAt = DateTime.Now;
                    existingDraft.UpdatedBy = staff?.Id ?? Guid.Empty;

                    _bookingShipmentsRepository.UpdateBookingShipment(existingDraft);

                    _logger.LogInformation($"Successfully updated draft for Draft NO {existingDraft.DataSourceBookingKey}");
                    return existingDraft;
                }
                else
                {
                    DateTime date = DateTime.Now;
                    string day = date.Day.ToString();
                    string month = date.Month.ToString();
                    string year = date.Year.ToString();

                    string draftNo = $"D-{day + month + year}";
                    string newDraftNo = await _bookingShipmentsRepository.GetBookingShipmentDraftPrefixAsync(draftNo);

                    Milestone milestone = new Milestone()
                    {
                        EventCode = "DFT",
                        Description = "Draft"
                    };
                    Milestone[] milestoneCollection = new Milestone[1];
                    milestoneCollection[0] = milestone;
                    booking.UniversalShipmentData.Shipment.MilestoneCollection = milestoneCollection;

                    CargowiseBookingShipment newDraft = new CargowiseBookingShipment();

                    if (newDraftNo != null)
                    {
                        if (staff == null) _logger.LogWarning($"Unknown user has created a booking, with key: {newDraftNo}. Please review it to see whether it's intended.");

                        newDraft = new CargowiseBookingShipment
                        {
                            Id = Guid.NewGuid(),
                            UniversalShipmentData = booking.UniversalShipmentData,
                            DataSourceBookingKey = newDraftNo,
                            CreatedAt = DateTime.Now,
                            UpdatedAt = DateTime.Now,
                            CreatedBy = staff?.Id ?? Guid.Empty,
                            UpdatedBy = staff?.Id ?? Guid.Empty
                        };
                        _bookingShipmentsRepository.CreateBookingShipment(newDraft);

                        _logger.LogInformation($"Successfully saved draft for Draft NO {newDraft.DataSourceBookingKey}");
                    }

                    return newDraft;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                throw new Exception(ex.ToString());
            }
        }

        public CargowiseBookingShipment BookingShipmentMapping(LoglinesBookingCreate book, Guid userId)
        {
            var staff = _staffRepository.GetNativeStaff(userId);
            string userOrg = staff.Organization.Code;

            var nativeCompany = _nativeCompanyRepository.GetNativeCompanyByOrganizationCode(userOrg);

            string companyCode = nativeCompany.NativeCompanyData.Code;
            string countryCode = nativeCompany.NativeCompanyData.CountryCode.Code;
            string branchCode = nativeCompany.NativeCompanyData.GlbBranchCollection
                                    .FirstOrDefault(branch => branch.OrgProxy.Code == userOrg)?.Code
                ?? throw new InvalidOperationException($"No branch found for org code '{userOrg}'. Please contact your system administrator.");

            var nativeCountry = _nativeCountryService.GetNativeCountry(countryCode);
            if (nativeCountry == null)
            {
                nativeCountry = _nativeCountryService.GenerateCountryData(countryCode);
            }

            return BookingShipmentMappingInternal(book, staff, companyCode, countryCode, branchCode, nativeCountry);
        }

        private CargowiseBookingShipment BookingShipmentMappingInternal(LoglinesBookingCreate book, CargowiseNativeStaff staff,
    string companyCode, string countryCode, string branchCode, object nativeCountry)
        {
            CargowiseBookingShipment booking = new CargowiseBookingShipment();
            Shipment ship = new Shipment();

            var newDataTarget = new DataTarget();
            newDataTarget.Type = "ForwardingBooking";
            var dataTargetCollection = new DataTarget[1];
            dataTargetCollection[0] = newDataTarget;

            var branch = new CargowiseLibrary.UniversalShipment.Branch
            {
                Code = branchCode
            };

            var dataContext = new DataContext
            {
                DataTargetCollection = dataTargetCollection,
                Company = new Company
                {
                    Code = companyCode,
                    Country = new Country
                    {
                        Code = countryCode,
                        Name = nativeCountry.ToString()
                    },
                    Name = staff.Organization.Name
                },
                EnterpriseID = _appSettings.CWEnterpriseID,
                ServerID = _appSettings.CWServer,
            };

            CodeDescriptionPair transportMode = new CodeDescriptionPair();
            transportMode.Code = book.TransportModeCode;
            transportMode.Description = book.TransportModeDesc;

            int totalAddresses = book.ShipperAddress.Count() + book.ConsigneeAddress.Count();
            OrganizationAddress[] organizationAddresses = new OrganizationAddress[totalAddresses];
            int i = 0;

            foreach (var org in book.ShipperAddress)
            {
                OrganizationAddress organization = new OrganizationAddress();
                organization.CompanyName = org.Company;
                organization.Address1 = org.Address1;
                organization.Address2 = org.Address2;
                organization.City = org.City;
                OrganizationAddressState state = new OrganizationAddressState()
                {
                    Description = org.State.Description,
                    Value = org.State.Value
                };
                organization.State = state;
                organization.Postcode = org.PostCode;

                Country country = new Country();
                country.Code = org.CountryCode;
                country.Name = org.CountryName;
                organization.Country = country;

                organization.Contact = org.ContactName;
                organization.Phone = org.ContactMobileNumber;
                organization.Fax = org.ContactPhoneNumber;
                organization.Email = org.ContactEmailAddress;
                organization.AddressType = org.AddressType;

                organizationAddresses[i] = organization;
                i++;
            }

            foreach (var org in book.ConsigneeAddress)
            {
                OrganizationAddress organization = new OrganizationAddress();
                organization.CompanyName = org.Company;
                organization.Address1 = org.Address1;
                organization.Address2 = org.Address2;
                organization.City = org.City;
                OrganizationAddressState state = new OrganizationAddressState()
                {
                    Description = org.State?.Description ?? string.Empty,
                    Value = org.State?.Value ?? string.Empty
                };
                organization.State = state;
                organization.Postcode = org.PostCode;

                Country country = new Country();
                country.Code = org.CountryCode;
                country.Name = org.CountryName;
                organization.Country = country;

                organization.Contact = org.ContactName;
                organization.Phone = org.ContactMobileNumber;
                organization.Fax = org.ContactPhoneNumber;
                organization.Email = org.ContactEmailAddress;
                organization.AddressType = org.AddressType;

                organizationAddresses[i] = organization;
                i++;
            }

            UNLOCO unloco = new UNLOCO();
            unloco.Code = book.OriginPortCode;
            unloco.Name = book.OriginPortName;
            ship.PortOfOrigin = unloco;

            unloco = new UNLOCO();
            unloco.Code = book.DestinationPortCode;
            unloco.Name = book.DestinationPortName;
            ship.PortOfDestination = unloco;

            ShipmentLocalProcessing shipmentLocalProcessing = new ShipmentLocalProcessing();
            shipmentLocalProcessing.PickupRequiredBy = book.PickupRequiredBy;
            shipmentLocalProcessing.DeliveryRequiredBy = book.DeliveryRequiredBy;
            shipmentLocalProcessing.EstimatedDelivery = book.EstimatedDelivery;
            shipmentLocalProcessing.EstimatedPickup = book.EstimatedPickup;

            CodeDescriptionPair codeDescriptionPair = new CodeDescriptionPair();
            codeDescriptionPair.Code = book.PickupEquipmentNeededCode;
            codeDescriptionPair.Description = book.PickupEquipmentNeededDescription;
            shipmentLocalProcessing.FCLPickupEquipmentNeeded = codeDescriptionPair;

            codeDescriptionPair = new CodeDescriptionPair();
            codeDescriptionPair.Code = book.DeliveryEquipmentNeededCode;
            codeDescriptionPair.Description = book.DeliveryEquipmentNeededDescription;
            shipmentLocalProcessing.FCLDeliveryEquipmentNeeded = codeDescriptionPair;

            codeDescriptionPair = new CodeDescriptionPair();
            codeDescriptionPair.Code = book.ChargesApplyCode;
            codeDescriptionPair.Description = book.ChargesApplyDescription;
            var chargeApply = codeDescriptionPair;

            var detail = book.LoglinesBookingCreateBookingDetails;

            ServiceLevel serviceLevel = new ServiceLevel();
            serviceLevel.Code = detail?.ServiceLevelCode ?? string.Empty;
            serviceLevel.Description = detail?.ServiceLevelDescription ?? string.Empty;

            IncoTerm incoTerm = new IncoTerm();
            incoTerm.Code = detail?.IncoTermCode ?? string.Empty;
            incoTerm.Description = detail?.IncoTermDescription ?? string.Empty;

            Currency currency = new Currency();
            currency.Code = detail?.GoodsValueCurrencyCode ?? string.Empty;
            currency.Description = detail?.GoodsValueCurrencyDescription ?? string.Empty;
            ship.GoodsValueCurrency = currency;

            currency = new Currency();
            currency.Code = detail?.InsuranceValueCurrencyCode ?? string.Empty;
            currency.Description = detail?.InsuranceValueCurrencyDescription ?? string.Empty;

            PackingLine[] packingLine = new PackingLine[book.loglinesBookingCreatePacklines?.Count() ?? 0];
            ShipmentPackingLineCollection shipmentPackingline = new ShipmentPackingLineCollection();
            if (book.loglinesBookingCreatePacklines != null)
            {
                i = 0;
                foreach (var packs in book.loglinesBookingCreatePacklines)
                {
                    PackingLine pl = new PackingLine();
                    pl.PackQty = packs.Packs;
                    pl.PackQtySpecified = true;

                    PackageType packageType = new PackageType();
                    packageType.Code = packs.PackageTypeCode;
                    packageType.Description = packs.PackageTypeDescription;
                    pl.PackType = packageType;

                    UnitOfLength uol = new UnitOfLength();
                    pl.Length = packs.LengthMeasure;
                    pl.LengthSpecified = true;
                    uol.Code = packs.LengthMeasureUnitCode;
                    uol.Description = packs.LengthMeasureUnitDescription;
                    pl.LengthUnit = uol;

                    pl.Width = packs.WidthMeasure;
                    pl.WidthSpecified = true;
                    pl.Height = packs.HeightMeasure;
                    pl.HeightSpecified = true;

                    UnitOfWeight uow = new UnitOfWeight();
                    pl.Weight = packs.WeightMeasure;
                    pl.WeightSpecified = true;
                    uow.Code = packs.WeightMeasureUnitCode;
                    uow.Description = packs.WeightMeasureUnitDescription;
                    pl.WeightUnit = uow;

                    UnitOfVolume volume = new UnitOfVolume();
                    pl.Volume = packs.VolumeMeasure;
                    pl.VolumeSpecified = true;
                    volume.Code = packs.VolumeMeasureUnitCode;
                    volume.Description = packs.VolumeMeasureUnitDescription;
                    pl.VolumeUnit = volume;

                    pl.GoodsDescription = packs.GoodsDescription;
                    pl.RequiresTemperatureControl = packs.RequiresTemperatureControl;
                    pl.LastKnownCFSStatusDate = packs.DatesLastKnownTransitWarehouseStatusDateTime;
                    pl.OutturnedHeight = packs.MeasurementOutturnHeightMeasure;
                    pl.OutturnedLength = packs.MeasurementOutturnLengthMeasure;
                    pl.OutturnedVolume = packs.MeasurementOutturnVolumeMeasure;
                    pl.OutturnedWeight = packs.MeasurementOutturnWeightMeasure;
                    pl.OutturnedWidth = packs.MeasurementOutturnWidthMeasure;
                    pl.OutturnDamagedQty = packs.NumericDamagedPackages;
                    pl.EndItemNo = packs.NumericEndPackNumber;
                    pl.ItemNo = packs.NumericItemNo;
                    pl.LinePrice = packs.NumericLinePrice;
                    pl.LinePriceCurrency = packs.PriceLineCurrency;
                    pl.LinePriceSpecified = true;
                    pl.LoadingMeters = packs.NumericLoadMet;
                    pl.OutturnQty = packs.NumericOutturnedPackages;
                    pl.ContainerPackingOrder = packs.NumericPackingOrder;
                    pl.OutturnPillagedQty = packs.NumericPillagedPackages;
                    pl.RequiredTemperatureMaximum = packs.NumericRequiredTemperatureMaximum;
                    pl.RequiredTemperatureMinimum = packs.NumericRequiredTemperatureMinimum;

                    pl.OutturnedHeightSpecified = true;
                    pl.OutturnedVolumeSpecified = true;
                    pl.OutturnedLengthSpecified = true;
                    pl.OutturnedWeightSpecified = true;
                    pl.OutturnedWidthSpecified = true;
                    pl.OutturnDamagedQtySpecified = true;
                    pl.LinePriceSpecified = true;
                    pl.LoadingMetersSpecified = true;
                    pl.OutturnQtySpecified = true;
                    pl.ContainerPackingOrderSpecified = true;
                    pl.OutturnPillagedQtySpecified = true;

                    pl.ExportReferenceNumber = packs.TextExportReferenceNumber;
                    pl.HarmonisedCode = packs.TextHarmonizedCode;
                    pl.ImportReferenceNumber = packs.TextImportReferenceNumber;
                    pl.OutturnComment = packs.TextOutturnComment;
                    pl.PackingLineID = packs.TextPackLineId;
                    pl.ReferenceNumber = packs.TextReferenceNumber;

                    pl.MarksAndNos = packs.MarksAndNumbers ?? string.Empty;
                    pl.HarmonisedCode = packs.HarmonisedCode.ToString() ?? string.Empty;
                    packingLine[i] = pl;

                    i++;
                }
            }
            shipmentPackingline.PackingLine = packingLine;
            shipmentPackingline.Content = CollectionContent.Complete;

            Container[] containerArray = new Container[book.loglinesContainerCollection?.Count() ?? 0];
            ShipmentContainerCollection containerCollection = new ShipmentContainerCollection();
            if (book.loglinesContainerCollection != null)
            {
                i = 0;
                foreach (var container in book.loglinesContainerCollection)
                {
                    Container cont = new Container();
                    cont.ContainerCount = container.ContainerCount;
                    ContainerContainerTypeCategory containerTypeCategory = new ContainerContainerTypeCategory()
                    {
                        Code = container.ContainerType?.Category?.Code ?? string.Empty,
                        Description = container.ContainerType?.Category?.Description ?? string.Empty
                    };
                    ContainerContainerType containerType = new ContainerContainerType()
                    {
                        Code = container.ContainerType?.Code ?? string.Empty,
                        Category = containerTypeCategory,
                        Description = container.ContainerType?.Description ?? string.Empty
                    };
                    cont.ContainerType = containerType;
                    cont.ContainerNumber = container.ContainerNumber;

                    containerArray[i] = cont;
                    i++;
                }
            }
            containerCollection.Container = containerArray;

            var NoteContextMarks = new NoteContext()
            {
                Code = "AAA",
                Description = "Module: A - All, Direction: A - All, Freight: A - All "
            };

            var MarksAndNumbers = new Note()
            {
                NoteText = book.LoglinesBookingCreateBookingDetails?.MarksAndNumbers ?? string.Empty,
                Description = "Marks & Numbers",
                NoteContext = NoteContextMarks
            };
            var GoodsAndDescription = new Note()
            {
                NoteText = detail?.GoodsDescription ?? string.Empty,
                Description = "Detailed Goods Description",
                NoteContext = NoteContextMarks
            };

            var Notes = new Note[2];
            Notes[0] = MarksAndNumbers;
            Notes[1] = GoodsAndDescription;

            var NoteCollection = new ShipmentNoteCollection()
            {
                Note = Notes
            };

            ship.DataContext = dataContext;
            ship.Branch = branch;
            ship.OrganizationAddressCollection = organizationAddresses;
            ship.TransportMode = transportMode;
            ship.LocalProcessing = shipmentLocalProcessing;
            ship.AdditionalTerms = detail?.AdditionalTerms ?? string.Empty;
            ship.MarksAndNumbers = detail?.MarksAndNumbers ?? string.Empty;
            ship.GoodsValue = (decimal)(detail?.GoodsValue ?? 0);
            ship.GoodsValueSpecified = true;
            ship.NoteCollection = NoteCollection;
            ship.InsuranceValueCurrency = currency;
            ship.InsuranceValueSpecified = true;
            ship.InsuranceValue = (decimal)(detail?.InsuranceValue ?? 0);
            ship.ShipperCODAmount = 0;
            ship.ShipperCODAmountSpecified = true;
            ship.ShipmentIncoTerm = incoTerm;
            ship.ServiceLevel = serviceLevel;
            ship.AgentsReference = string.Empty; //Shipper's Ref 
            ship.OuterPacks = detail?.Packs ?? 0;
            PackageType outerPacksPackageType = new PackageType { Code = detail?.OuterPacksUnitCode ?? string.Empty, Description = detail?.OuterPacksUnitDescription ?? string.Empty };
            ship.OuterPacksPackageType = outerPacksPackageType;
            ship.TotalWeight = detail?.WeightMeasure ?? 0;
            UnitOfWeight totalWeightUnit = new UnitOfWeight { Code = detail?.WeightMeasureUnitCode ?? string.Empty, Description = detail?.WeightMeasureUnitDescription ?? string.Empty };
            ship.TotalWeightUnit = totalWeightUnit;
            ship.TotalVolume = detail?.VolumeMeasure ?? 0;
            UnitOfVolume totalVolumeUnit = new UnitOfVolume { Code = detail?.VolumeMeasureUnitCode ?? string.Empty, Description = detail?.VolumeMeasureUnitDescription ?? string.Empty };
            ship.TotalVolumeUnit = totalVolumeUnit;
            ship.HBLAWBChargesDisplay = chargeApply;
            ship.PackingLineCollection = shipmentPackingline;
            ship.ContainerCollection = containerCollection;
            ContainerMode containerMode = new ContainerMode() { Description = book.ContainerMode, Code = book.ContainerModeCode };
            ship.ContainerMode = containerMode;

            UniversalShipmentData universalShipmentData = new UniversalShipmentData();
            universalShipmentData.Shipment = ship;
            booking.UniversalShipmentData = universalShipmentData;

            return booking;
        }
        public LoglinesBookingDetails GetLoglinesBooking(string bookingNo)
        {
            LoglinesBookingDetails booking = new LoglinesBookingDetails();

            var shipment = _bookingShipmentsRepository.GetBookingShipmentByDataSourceKey(bookingNo);

            if (shipment == null)
            {
                return new LoglinesBookingDetails();
            }

            var ship = shipment.UniversalShipmentData.Shipment;

            LoglinesBookingDetailsOrigin origin = new LoglinesBookingDetailsOrigin();
            CodeDescriptionPair portOrigin = new CodeDescriptionPair()
            {
                Code = ship.PortOfOrigin?.Code ?? ship.OrganizationAddressCollection
                .FirstOrDefault(s => s.AddressType == "ConsignorPickupDeliveryAddress")?.Port?.Code ?? string.Empty,
                Description = ship.PortOfOrigin?.Name ?? ship.OrganizationAddressCollection.FirstOrDefault(s => s.AddressType == "ConsignorPickupDeliveryAddress")?
                .Port?.Name ?? string.Empty
            };
            origin.OriginPort = portOrigin;
            CodeDescriptionPair pickupEquipmentNeeded = new CodeDescriptionPair()
            {
               Code = ship.LocalProcessing?.FCLPickupEquipmentNeeded?.Code ?? string.Empty,
               Description = ship.LocalProcessing?.FCLPickupEquipmentNeeded?.Description ?? string.Empty
            };
            origin.PickupEquipmentNeeded = pickupEquipmentNeeded;
            origin.EstimatedPickup = ship.LocalProcessing?.EstimatedPickup ?? string.Empty;
            origin.PickupRequiredBy = ship.LocalProcessing?.PickupRequiredBy ?? string.Empty;

            booking.DetailsOrigin = origin;

            LoglinesBookingDetailsDestination destination = new LoglinesBookingDetailsDestination();
            CodeDescriptionPair destinationPort = new CodeDescriptionPair()
            {
                Code = ship.PortOfDestination?.Code ?? ship.OrganizationAddressCollection
                .FirstOrDefault(s => s.AddressType == "ConsigneePickupDeliveryAddress")?.Port?.Code ?? string.Empty,
                Description = ship.PortOfDestination?.Name ?? ship.OrganizationAddressCollection.FirstOrDefault(s => s.AddressType == "ConsigneePickupDeliveryAddress")?
                .Port?.Name ?? string.Empty
            };
            destination.DestinationPort = destinationPort;

            CodeDescriptionPair deliveryEquipmentNEeded = new CodeDescriptionPair()
            {
                Code = ship.LocalProcessing?.FCLDeliveryEquipmentNeeded?.Code ?? string.Empty,
                Description = ship.LocalProcessing?.FCLDeliveryEquipmentNeeded?.Description ?? string.Empty
            };
            destination.DeliveryEquipmentNeeded = deliveryEquipmentNEeded;

            destination.DeliveryRequiredBy = ship.LocalProcessing?.DeliveryRequiredBy ?? string.Empty;
            destination.EstimatedDelivery = ship.LocalProcessing?.EstimatedDelivery ?? string.Empty;

            booking.DetailsDestination = destination;

            List<LoglinesBookingDetailsShipmentDetails> shipmentDetails = new List<LoglinesBookingDetailsShipmentDetails>();
            if (ship.PackingLineCollection.PackingLine != null && ship.PackingLineCollection.PackingLine.Count() != 0)
            {
                LoglinesBookingDetailsShipmentDetails shipmentDetail = new LoglinesBookingDetailsShipmentDetails();
                shipmentDetail.ShippersRef = ship.AgentsReference ?? string.Empty;
                shipmentDetail.HouseBill = ship.HouseBillOfLadingType?.Code + "-" + ship.HouseBillOfLadingType?.Description ?? string.Empty;
                shipmentDetail.TransportMode = ship.TransportMode?.Description ?? string.Empty;
                shipmentDetail.TransportModeCode = ship.TransportMode?.Code ?? string.Empty;
                shipmentDetail.ContainerMode = ship.ContainerMode?.Description ?? string.Empty;
                shipmentDetail.ContainerModeCode = ship.ContainerMode?.Code ?? string.Empty;
                string goodsDescription = string.Empty;
                if (ship.NoteCollection != null && ship.NoteCollection.Note != null) {
                    goodsDescription = ship.NoteCollection.Note
                        .FirstOrDefault(note => note.Description == "Detailed Goods Description")?.NoteText ?? string.Empty;
                }
                shipmentDetail.GoodsDescription = goodsDescription;
                shipmentDetail.ServiceLevelCode = ship.ServiceLevel?.Code ?? string.Empty;
                shipmentDetail.ServiceLevelDescription = ship.ServiceLevel?.Description ?? string.Empty;
                shipmentDetail.Packs = ship.OuterPacks;
                shipmentDetail.OuterPacksUnitCode = ship.OuterPacksPackageType?.Code ?? string.Empty;
                shipmentDetail.OuterPacksUnitDescription = ship.OuterPacksPackageType?.Description ?? string.Empty;
                shipmentDetail.WeightMeasure = ship.TotalWeight.ToString();
                shipmentDetail.WeightMeasureUnit = ship.TotalWeightUnit?.Code ?? string.Empty;
                shipmentDetail.VolumeMeasure = ship.TotalVolume.ToString();
                shipmentDetail.VolumeMeasureUnit = ship.TotalVolumeUnit?.Code ?? string.Empty;
                shipmentDetail.MarksAndNumbers = ship.MarksAndNumbers ?? string.Empty;
                shipmentDetail.ChargeableWeightVolume = ship.ActualChargeable;
                shipmentDetails.Add(shipmentDetail);
            }
            else
            {
                LoglinesBookingDetailsShipmentDetails shipmentDetail = new LoglinesBookingDetailsShipmentDetails();
                shipmentDetail.ShippersRef = ship.AgentsReference ?? string.Empty;
                shipmentDetail.HouseBill = ship.HouseBillOfLadingType?.Code + "-" + ship.HouseBillOfLadingType?.Description ?? string.Empty;
                shipmentDetail.TransportMode = ship.TransportMode?.Description ?? string.Empty;
                shipmentDetail.TransportModeCode = ship.TransportMode?.Code ?? string.Empty;
                shipmentDetail.ContainerMode = ship.ContainerMode?.Description ?? string.Empty;
                shipmentDetail.ContainerModeCode = ship.ContainerMode?.Code ?? string.Empty;
                string goodsDescription = string.Empty;
                if (ship.NoteCollection != null && ship.NoteCollection.Note != null)
                {
                    goodsDescription = ship.NoteCollection.Note
                        .FirstOrDefault(note => note.Description == "Detailed Goods Description")?.NoteText ?? string.Empty;
                }
                shipmentDetail.GoodsDescription = goodsDescription;
                shipmentDetail.ServiceLevelCode = ship.ServiceLevel?.Code ?? string.Empty;
                shipmentDetail.ServiceLevelDescription = ship.ServiceLevel?.Description ?? string.Empty;
                shipmentDetail.OuterPacksUnitCode = string.Empty;
                shipmentDetail.OuterPacksUnitDescription = string.Empty;
                shipmentDetail.WeightMeasure = string.Empty;
                shipmentDetail.WeightMeasureUnit = string.Empty;
                shipmentDetail.VolumeMeasure = string.Empty;
                shipmentDetail.VolumeMeasureUnit = string.Empty;
                shipmentDetail.MarksAndNumbers = ship.MarksAndNumbers ?? string.Empty;
                shipmentDetail.ChargeableWeightVolume = ship.ActualChargeable;
                shipmentDetails.Add(shipmentDetail);
            }

            booking.ShipmentDetails = shipmentDetails;

            LoglinesBookingDetailsCharges detailsCharges = new LoglinesBookingDetailsCharges();
            CodeDescriptionPair incoTerm = new CodeDescriptionPair()
            {
                Code = ship.ShipmentIncoTerm?.Code ?? string.Empty,
                Description = ship.ShipmentIncoTerm?.Description ?? string.Empty
            };
            detailsCharges.IncoTerm = incoTerm;
            detailsCharges.GoodsValue = ship.GoodsValue;
            detailsCharges.GoodsValueCurrency = ship.GoodsValueCurrency?.Code ?? string.Empty;
            detailsCharges.GoodsValueCurrencyDescription = ship.GoodsValueCurrency?.Description ?? string.Empty;
            detailsCharges.InsuranceValue = ship.InsuranceValue;
            detailsCharges.InsuranceValueCurrencyCode = ship.InsuranceValueCurrency?.Code ?? string.Empty;
            detailsCharges.InsuranceValueCurrencyDescription = ship.InsuranceValueCurrency?.Description ?? string.Empty;

            CodeDescriptionPair chargeApply = new CodeDescriptionPair()
            {
                Code = ship.HBLAWBChargesDisplay?.Code ?? string.Empty,
                Description = ship.HBLAWBChargesDisplay?.Description ?? string.Empty
            };
            detailsCharges.ChargeApply = chargeApply;
            detailsCharges.AdditionalTerms = ship.AdditionalTerms;

            booking.DetailsCharges = detailsCharges;

            List<LoglinesBookingDetailsContainers> detailsContainers = new List<LoglinesBookingDetailsContainers>();
            if (ship.ContainerCollection != null)
            {
                foreach (var cont in ship.ContainerCollection.Container)
                {
                    LoglinesBookingDetailsContainers container = new LoglinesBookingDetailsContainers();
                    container.ContainerCount = cont.ContainerCount;
                    container.ContainerTypeCode = cont.ContainerType?.Code ?? string.Empty;
                    container.ContainerTypeDescription = cont.ContainerType?.Description ?? string.Empty;
                    container.TextSpotRateAutoratingMode = ship.AWBServiceLevel?.Code ?? string.Empty;
                    container.ContainerNumber = cont.ContainerNumber;
                    detailsContainers.Add(container);
                }
            }

            booking.DetailsContainers = detailsContainers;

            List<LoglinesBookingDetailsPacklines> detailsPacklines = new List<LoglinesBookingDetailsPacklines>();
            if (ship.PackingLineCollection.PackingLine != null)
            {
                foreach (var pack in ship.PackingLineCollection.PackingLine)
                {
                    LoglinesBookingDetailsPacklines packline = new LoglinesBookingDetailsPacklines();
                    packline.Packs = pack.PackQty;
                    Measure weightMeasure = new Measure()
                    {
                        Qty = pack.Weight.ToString(),
                        UnitCode = pack.WeightUnit?.Code ?? string.Empty,
                        UnitDescription = pack.WeightUnit?.Description ?? string.Empty
                    };
                    packline.WeightMeasure = weightMeasure;
                    packline.GoodsDescription = pack.GoodsDescription;
                    packline.LengthMeasure = pack.Length.ToString();
                    packline.WidthMeasure = pack.Width.ToString();
                    packline.HeightMeasure = pack.Height.ToString();

                    Measure unitDemension = new Measure()
                    {
                        Qty = null,
                        UnitCode = pack.LengthUnit?.Code ?? string.Empty,
                        UnitDescription = pack.LengthUnit?.Description ?? string.Empty
                    };
                    packline.UnitDimension = unitDemension;

                    Measure volumeMeasure = new Measure()
                    {
                        Qty = pack.Volume.ToString(),
                        UnitCode = pack.VolumeUnit?.Code ?? string.Empty,
                        UnitDescription = pack.VolumeUnit?.Description ?? string.Empty
                    };
                    packline.VolumeMeasure = volumeMeasure;
                    packline.MarksAndNumbers = pack.MarksAndNos.ToString() ?? string.Empty;
                    packline.PackageTypeCode = pack.PackType.Code.ToString() ?? string.Empty;
                    packline.PackageTypeDescription = pack.PackType.Description.ToString() ?? string.Empty;
                    packline.HarmonisedCode = pack.HarmonisedCode.ToString() ?? string.Empty;
                    packline.NumericLinePrice = pack.LinePrice;
                    packline.PriceLineCurrency = pack.LinePriceCurrency;

                    detailsPacklines.Add(packline);
                }
            }

            booking.DetailsPacklines = detailsPacklines;

            LoglinesBookingAddress detailsConsigor = new LoglinesBookingAddress();
            var orgConsignor = ship.OrganizationAddressCollection?.FirstOrDefault(o => o.AddressType.ToLower() == "ConsignorPickupDeliveryAddress".ToLower());
            if (orgConsignor != null)
            {
                detailsConsigor.Company = orgConsignor.CompanyName;
                detailsConsigor.Address1 = orgConsignor.Address1;
                detailsConsigor.Address2 = orgConsignor.Address2;
                detailsConsigor.City = orgConsignor.City;
                detailsConsigor.State = orgConsignor.State;
                detailsConsigor.PostCode = orgConsignor.Postcode;
                detailsConsigor.CountryName = orgConsignor.Country?.Name;
                detailsConsigor.CountryCode = orgConsignor.Country?.Code;
                detailsConsigor.ContactName = orgConsignor.Contact;
                detailsConsigor.ContactPhoneNumber = orgConsignor.Phone;
                detailsConsigor.ContactMobileNumber = orgConsignor.Mobile;
                detailsConsigor.ContactEmailAddress = orgConsignor.Email;

            }
            LoglinesBookingAddress detailsConsigorDocumentary = new LoglinesBookingAddress();
            orgConsignor = ship.OrganizationAddressCollection?.FirstOrDefault(o => o.AddressType.ToLower() == "ConsignorDocumentaryAddress".ToLower());
            if (orgConsignor != null)
            {
                detailsConsigorDocumentary.Company = orgConsignor.CompanyName;
                detailsConsigorDocumentary.Address1 = orgConsignor.Address1;
                detailsConsigorDocumentary.Address2 = orgConsignor.Address2;
                detailsConsigorDocumentary.City = orgConsignor.City;
                detailsConsigorDocumentary.State = orgConsignor.State;
                detailsConsigorDocumentary.PostCode = orgConsignor.Postcode;
                detailsConsigorDocumentary.CountryName = orgConsignor.Country?.Name;
                detailsConsigorDocumentary.CountryCode = orgConsignor.Country?.Code;
                detailsConsigorDocumentary.ContactName = orgConsignor.Contact;
                detailsConsigorDocumentary.ContactPhoneNumber = orgConsignor.Phone;
                detailsConsigorDocumentary.ContactMobileNumber = orgConsignor.Mobile;
                detailsConsigorDocumentary.ContactEmailAddress = orgConsignor.Email;

            }

            LoglinesBookingAddress detailsConsigee = new LoglinesBookingAddress();
            var orgConsignee = ship.OrganizationAddressCollection?.FirstOrDefault(o => o.AddressType.ToLower() == "ConsigneePickupDeliveryAddress".ToLower());
            if (orgConsignee != null)
            {
                detailsConsigee.Company = orgConsignee.CompanyName;
                detailsConsigee.Address1 = orgConsignee.Address1;
                detailsConsigee.Address2 = orgConsignee.Address2;
                detailsConsigee.City = orgConsignee.City;
                detailsConsigee.State = orgConsignee.State;
                detailsConsigee.PostCode = orgConsignee.Postcode;
                detailsConsigee.CountryName = orgConsignee.Country?.Name;
                detailsConsigee.CountryCode = orgConsignee.Country?.Code;
                detailsConsigee.ContactName = orgConsignee.Contact;
                detailsConsigee.ContactPhoneNumber = orgConsignee.Phone;
                detailsConsigee.ContactMobileNumber = orgConsignee.Mobile;
                detailsConsigee.ContactEmailAddress = orgConsignee.Email;
            }
            LoglinesBookingAddress detailsConsigeeDocumentary = new LoglinesBookingAddress();
            orgConsignee = ship.OrganizationAddressCollection?.FirstOrDefault(o => o.AddressType.ToLower() == "ConsigneeDocumentaryAddress".ToLower());
            if (orgConsignee != null)
            {
                detailsConsigeeDocumentary.Company = orgConsignee.CompanyName;
                detailsConsigeeDocumentary.Address1 = orgConsignee.Address1;
                detailsConsigeeDocumentary.Address2 = orgConsignee.Address2;
                detailsConsigeeDocumentary.City = orgConsignee.City;
                detailsConsigeeDocumentary.State = orgConsignee.State;
                detailsConsigeeDocumentary.PostCode = orgConsignee.Postcode;
                detailsConsigeeDocumentary.CountryName = orgConsignee.Country?.Name;
                detailsConsigeeDocumentary.CountryCode = orgConsignee.Country?.Code;
                detailsConsigeeDocumentary.ContactName = orgConsignee.Contact;
                detailsConsigeeDocumentary.ContactPhoneNumber = orgConsignee.Phone;
                detailsConsigeeDocumentary.ContactMobileNumber = orgConsignee.Mobile;
                detailsConsigeeDocumentary.ContactEmailAddress = orgConsignee.Email;
            }

            var relatedParties = new LoglinesBookingDetailsRelatedParties
            {
                ConsigneePickupAddress = detailsConsigee,
                ConsigneeDocumentaryAddress = detailsConsigeeDocumentary,
                ConsignorPickupAddress = detailsConsigor,
                ConsignorDocumentaryAddress = detailsConsigorDocumentary
            };
            booking.RelatedParties = relatedParties;

            // milestones
            List<LoglinesMilestoneDto> milestones = new List<LoglinesMilestoneDto>();
            Milestone[]? milestoneCollection = ship.MilestoneCollection;
            if (milestoneCollection != null)
            {
                foreach (var milestone in milestoneCollection)
                {
                    LoglinesMilestoneDto _milestone = new LoglinesMilestoneDto();
                    DateTime today = DateTime.Today;
                    DateTime? estimated = null;
                    DateTime? _actualDate = null;

                    if (DateTime.TryParse(milestone.EstimatedDate, out DateTime estimatedDate))
                    {
                        estimated = estimatedDate;
                    }
                    if (DateTime.TryParse(milestone.ActualDate, out DateTime actualDate))
                    {
                        _actualDate = actualDate;
                    }

                    if (estimated == null && _actualDate == null)
                    {
                        continue;
                    }
                    _milestone.Estimated = estimated;
                    _milestone.ActualDate = _actualDate;
                    _milestone.Description = milestone.Description;

                    // logic status
                    if (estimated < today && _actualDate == null)
                    {
                        _milestone.Status = "Delayed";
                    }
                    else if (_actualDate <= estimated)
                    {
                        _milestone.Status = "Completed";
                    }
                    else if (_actualDate > estimated)
                    {
                        _milestone.Status = "Completed Late";
                    }
                    milestones.Add(_milestone);
                }
            }
            booking.Milestones = milestones;

            return booking;
        }


        public object RequestBookingFromCW(List<string> bookingList, string? cwCompanyCode = null)
        {
            object bookingCollection;;
            string ftpInboundDir = _sftpInboundSettings.BookingInboundDir;
            List<object> bookingErrList = new List<object>();
            string bookNo;
            int success = 0;
            int error = 0;
            int bookCount = 1;
            string xmlContent = null;
            Stopwatch totalStopwatch = new Stopwatch();
            totalStopwatch.Start();
            try
            {
                foreach(string book in bookingList)
                {
                    var uri = _appSettings.CWApi;
                    var user = _appSettings.CWUsername;
                    var pass = _appSettings.CWPassword;
                    var xmlText = @"<UniversalShipmentRequest xmlns=""http://www.cargowise.com/Schemas/Universal/2011/11"" version=""1.1"">
                          <ShipmentRequest>
                            <DataContext>
                              <DataTargetCollection>
                                <DataTarget>
                                  <Type>ForwardingBooking</Type>
                                  <Key>" + book + @"</Key>
                                </DataTarget>
                              </DataTargetCollection>

                              <Company>
                                <Code>" + (cwCompanyCode ?? _appSettings.CWCompanyCode) + @"</Code>
                              </Company>
                              <EnterpriseID>" + _appSettings.CWEnterpriseID + @"</EnterpriseID>
                              <ServerID>" + _appSettings.CWServer + @"</ServerID>
                            </DataContext>
                          </ShipmentRequest>
                        </UniversalShipmentRequest>";
                    var url = new Uri(uri);
                    var client = new HttpXmlClient(url, true, user, pass);
                    using (var sourceStream = new MemoryStream(Encoding.UTF8.GetBytes(xmlText)))
                    {
                        try
                        {
                            var response = client.Post(sourceStream);
                            var responseStatus = response.StatusCode;
                            if (response.Content != null)
                            {
                                var streams = response.Content.ReadAsStreamAsync().Result;
                                if (response.Content.Headers.ContentEncoding.Contains("gzip", StringComparer.InvariantCultureIgnoreCase))
                                {
                                    streams = new GZipStream(streams, CompressionMode.Decompress);
                                }
                                var reader = new StreamReader(streams);
                                xmlContent = reader.ReadToEnd();
                                var doc = _mainService.XmlDoc(xmlContent);
                                XmlNodeList universalShipmentElements = doc.GetElementsByTagName("UniversalShipment");
                                string filename = $"{book}.xml";
                                if (universalShipmentElements.Count > 0)
                                {
                                    foreach (XmlElement element in universalShipmentElements)
                                    {
                                        UniversalShipmentData universalShipmentData = _mainService.LoadUniversalShipmentFromXMLString(element.OuterXml);
                                        CargowiseLibrary.UniversalShipment.Branch eventBranch = new CargowiseLibrary.UniversalShipment.Branch();
                                        eventBranch.Code = _appSettings.CWBranchCode;
                                        eventBranch.Name = BranchLookup.GetBranchName(_appSettings.CWBranchCode);
                                        universalShipmentData.Shipment.DataContext.EventBranch = eventBranch;

                                        bookNo = universalShipmentData.Shipment.DataContext?.DataSourceCollection?.FirstOrDefault(s => s.Type == "ForwardingBooking")?.Key;

                                        if (bookNo != null)
                                        {
                                            var existingBooking = _bookingShipmentsRepository.GetBookingShipmentByBookNo(bookNo);

                                            if (existingBooking != null)
                                            {
                                                existingBooking.UniversalShipmentData = universalShipmentData;
                                                existingBooking.DataSourceBookingKey = bookNo;
                                                _bookingShipmentsRepository.UpdateBookingShipment(existingBooking);
                                            }
                                            else
                                            {
                                                var newShipment = new CargowiseBookingShipment
                                                {
                                                    Id = Guid.NewGuid(),
                                                    UniversalShipmentData = universalShipmentData,
                                                    DataSourceBookingKey = bookNo,
                                                    CreatedAt = DateTime.Now,
                                                    UpdatedAt = DateTime.Now
                                                };
                                                _bookingShipmentsRepository.CreateBookingShipment(newShipment);
                                            }

                                            _logger.LogInformation($"Successfully saved data for Booking NO {bookNo}");
                                        }
                                    }
                                }
                                else
                                {
                                    bookingErrList = _sftpHelper.HandleFileErrorLocal("Booking", ftpInboundDir, totalStopwatch.ElapsedMilliseconds,bookCount,bookingErrList, "XML is not type of Forwarding Booking", xmlContent, null, book);
                                    bookCount++;
                                    error++;
                                    continue;
                                }
                                _sftpHelper.MoveFileToCompletedLocal("Booking", ftpInboundDir, totalStopwatch.ElapsedMilliseconds, bookCount, xmlContent, null, book);
                                bookCount++;
                                success++;
                            }
                        }
                        catch (Exception ex)
                        {
                            error++;
                            bookingErrList = _sftpHelper.HandleFileErrorLocal("Booking", ftpInboundDir, totalStopwatch.ElapsedMilliseconds, bookCount, bookingErrList, $"Error saving data for Booking NO {book ?? "Unknown"}: {ex.Message}", xmlContent, null, book);
                            bookCount++;
                        }
                    }
                }
                
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error connecting to SFTP server: {ex.Message}");
                throw;
            }
            List<object> errResult = bookingErrList
            .OfType<Tuple<string, string>>()
            .Select(err => (object)new
            {
                DataContext = err.Item1,
                ErrorMsg = err.Item2
            }).ToList();

            _sftpHelper.LogXMLErrors(bookingErrList, ftpInboundDir);

            totalStopwatch.Stop();
            double seconds = totalStopwatch.ElapsedMilliseconds / 1000.0;
            string timeUsed = null;
            if (seconds < 60)
                timeUsed = $"{seconds:F1} s"; // 
            else if (seconds < 3600)
                timeUsed = $"{seconds / 60:F1} min";
            else
                timeUsed = $"{seconds / 3600:F1} h";


            bookingCollection = new
            {
                Success = success,
                TotalTimeUsed = timeUsed,
                Error = error,
                ErrorLogPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "log", "error_xml_log", ftpInboundDir)
            };

            return bookingCollection;
        }

        public object GetBookingShipmentXMLData()
        {
            object bookingCollection;

            string ftpHostName = _sftpInboundSettings.Host;
            int ftpPortNumber = _sftpInboundSettings.Port;
            string ftpUserName = _sftpInboundSettings.Username;
            string ftpPassword = _sftpInboundSettings.Password;
            string ftpInboundDir = _sftpInboundSettings.BookingInboundDir;
            List<object> bookingErrList = new List<object>();
            int success = 0;
            int error = 0;

            try
            {
                using var sftpClient = new SftpClient(ftpHostName, ftpPortNumber, ftpUserName, ftpPassword);
                sftpClient.HostKeyReceived += (s, e) => e.CanTrust = true;
                sftpClient.Connect();

                var filesInbound = sftpClient.ListDirectory($"/Inbound/{ftpInboundDir}");

                foreach (var fileInfo in filesInbound)
                {
                    if (fileInfo.IsDirectory) continue;

                    string bookNo = null;

                    try
                    {
                        using var fileStream = sftpClient.OpenRead(fileInfo.FullName);
                        using var reader = new StreamReader(fileStream);
                        string xmlText = reader.ReadToEnd();

                        var doc = _mainService.XmlDoc(xmlText);
                        XmlNodeList universalShipmentElements = doc.GetElementsByTagName("UniversalShipment");

                        if (universalShipmentElements.Count > 0)
                        {
                            foreach (XmlElement element in universalShipmentElements)
                            {
                                UniversalShipmentData universalShipmentData = _mainService.LoadUniversalShipmentFromXMLString(element.OuterXml);

                                bookNo = universalShipmentData.Shipment.DataContext?.DataSourceCollection?.FirstOrDefault(s => s.Type == "ForwardingBooking")?.Key;

                                if (bookNo != null)
                                {
                                    var existingBooking = _bookingShipmentsRepository.GetBookingShipmentByDataSourceKey(bookNo);
                                    var existingVendorBooking = _mDbVendorBookingRepository.GetVendorBookingByBookNo(bookNo);
                                    if(existingVendorBooking != null)
                                    {
                                        existingVendorBooking.UniversalShipmentData = universalShipmentData;
                                        _mDbVendorBookingRepository.UpdateVendorBooking(existingBooking);
                                    }
                                    if (existingBooking != null)
                                    {
                                        existingBooking.UniversalShipmentData = universalShipmentData;
                                        UpdateBookingShipment(existingBooking);
                                    }
                                    else
                                    {
                                        var newShipment = new CargowiseBookingShipment
                                        {
                                            Id = Guid.NewGuid(),
                                            UniversalShipmentData = universalShipmentData,
                                            DataSourceBookingKey = bookNo,
                                            CreatedAt = DateTime.Now,
                                            UpdatedAt = DateTime.Now
                                        };
                                        _bookingShipmentsRepository.CreateBookingShipment(newShipment);
                                    }

                                    Console.WriteLine($"Successfully saved data for Booking No {bookNo}");
                                    _logger.LogInformation($"Successfully saved data for Booking No {bookNo}");
                                }
                            }
                        }
                        else
                        {
                            reader.Dispose();
                            bookingErrList = _sftpHelper.HandleFileError(sftpClient, ftpInboundDir, bookingErrList, "File is not type of Forwarding Booking", null, fileInfo, null);
                            error++;
                            continue;
                        }
                        reader.Dispose();
                        _sftpHelper.MoveFileToCompleted(sftpClient, ftpInboundDir, null, fileInfo);
                        success++;
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error saving data for Booking No {bookNo ?? "Unknown"}");
                        error++;
                        bookingErrList = _sftpHelper.HandleFileError(sftpClient, ftpInboundDir, bookingErrList, $"Error saving data for Booking No {bookNo ?? "Unknown"}: {ex.Message}", null, fileInfo, null);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error connecting to SFTP server: {ex.Message}");
                throw;
            }
            List<object> errResult = bookingErrList
            .OfType<Tuple<string, string>>()
            .Select(err => (object)new
            {
                DataContext = err.Item1,
                ErrorMsg = err.Item2
            }).ToList();

            _sftpHelper.LogXMLErrors(bookingErrList, ftpInboundDir);

            bookingCollection = new
            {
                Success = success,
                Error = error,
                ErrorList = errResult
            };

            return bookingCollection;
        }

        public object CreateBookingShipment(LoglinesBookingCreate book, Guid user)
        {
            try
            {
                var staff = _staffRepository.GetNativeStaff(user);
                string userOrg = staff.BranchActive; // e.g. IFBINTHKG

                var nativeCompany = _nativeCompanyRepository.GetNativeCompanyByOrganizationCode(userOrg);

                string companyCode = nativeCompany.NativeCompanyData.Code;
                string countryCode = nativeCompany.NativeCompanyData.CountryCode.Code;
                string branchCode = nativeCompany.NativeCompanyData.GlbBranchCollection
                                        .FirstOrDefault(branch => branch.OrgProxy.Code == userOrg)?.Code
                    ?? throw new InvalidOperationException($"No branch found for org code '{userOrg}'. Please contact your system administrator.");

                var nativeCountry = _nativeCountryService.GetNativeCountry(countryCode);
                if (nativeCountry == null) 
                    nativeCountry = _nativeCountryService.GenerateCountryData(countryCode);

                CargowiseBookingShipment booking = new CargowiseBookingShipment();
                Shipment ship = new Shipment();

                var newDataTarget = new DataTarget();

                newDataTarget.Type = "ForwardingBooking";
                var dataTargetCollection = new DataTarget[1];
                dataTargetCollection[0] = newDataTarget;

                var branch = new CargowiseLibrary.UniversalShipment.Branch
                {
                    Code = branchCode
                };

                var dataContext = new DataContext
                {
                    DataTargetCollection = dataTargetCollection,
                    Company = new Company
                    {
                        Code = companyCode,
                        Country = new Country
                        {
                            Code = countryCode,
                            Name = nativeCountry.NativeCountryData.Desc
                        },
                        Name = staff.BranchActive
                    },
                    EnterpriseID = _appSettings.CWEnterpriseID,
                    ServerID = _appSettings.CWServer,
                    //EventBranch = branch
                };

                CodeDescriptionPair transportMode = new CodeDescriptionPair();
                transportMode.Code = book.TransportModeCode;
                transportMode.Description = book.TransportModeDesc;

                int totalAddresses = book.ShipperAddress.Count() + book.ConsigneeAddress.Count();
                OrganizationAddress[] organizationAddresses = new OrganizationAddress[totalAddresses];
                int i = 0;
                foreach (var org in book.ShipperAddress)
                {

                    OrganizationAddress organization = new OrganizationAddress();
                    organization.CompanyName = org.Company;
                    organization.Address1 = org.Address1;
                    organization.Address2 = org.Address2;
                    organization.City = org.City;
                    OrganizationAddressState state = new OrganizationAddressState()
                    {
                        Description = org.State.Description,
                        Value = org.State.Value
                    };
                    organization.State = state;
                    organization.Postcode = org.PostCode;

                    Country country = new Country();
                    country.Code = org.CountryCode;
                    country.Name = org.CountryName;
                    organization.Country = country;

                    organization.Contact = org.ContactName;
                    organization.Phone = org.ContactMobileNumber;
                    organization.Fax = org.ContactPhoneNumber;
                    organization.Email = org.ContactEmailAddress;
                    organization.AddressType = org.AddressType;

                    organizationAddresses[i] = organization;
                    i++;

                }
                foreach (var org in book.ConsigneeAddress)
                {
                    OrganizationAddress organization = new OrganizationAddress();
                    organization.CompanyName = org.Company;
                    organization.Address1 = org.Address1;
                    organization.Address2 = org.Address2;
                    organization.City = org.City;
                    OrganizationAddressState state = new OrganizationAddressState()
                    {
                        Description = org.State?.Description ?? string.Empty,
                        Value = org.State?.Value ?? string.Empty
                    };
                    organization.State = state;
                    organization.Postcode = org.PostCode;

                    Country country = new Country();
                    country.Code = org.CountryCode;
                    country.Name = org.CountryName;
                    organization.Country = country;

                    organization.Contact = org.ContactName;
                    organization.Phone = org.ContactMobileNumber;
                    organization.Fax = org.ContactPhoneNumber;
                    organization.Email = org.ContactEmailAddress;
                    organization.AddressType = org.AddressType;

                    organizationAddresses[i] = organization;
                    i++;

                }
                UNLOCO unloco = new UNLOCO();
                unloco.Code = book.OriginPortCode;
                unloco.Name = book.OriginPortName;
                ship.PortOfOrigin = unloco;

                unloco = new UNLOCO();
                unloco.Code = book.DestinationPortCode;
                unloco.Name = book.DestinationPortName;
                ship.PortOfDestination = unloco;




                ShipmentLocalProcessing shipmentLocalProcessing = new ShipmentLocalProcessing();
                shipmentLocalProcessing.PickupRequiredBy = book.PickupRequiredBy;
                shipmentLocalProcessing.DeliveryRequiredBy = book.DeliveryRequiredBy;
                shipmentLocalProcessing.EstimatedDelivery = book.EstimatedDelivery;
                shipmentLocalProcessing.EstimatedPickup = book.EstimatedPickup;

                CodeDescriptionPair codeDescriptionPair = new CodeDescriptionPair();
                codeDescriptionPair.Code = book.PickupEquipmentNeededCode;
                codeDescriptionPair.Description = book.PickupEquipmentNeededDescription;
                shipmentLocalProcessing.FCLPickupEquipmentNeeded = codeDescriptionPair;

                codeDescriptionPair = new CodeDescriptionPair();
                codeDescriptionPair.Code = book.DeliveryEquipmentNeededCode;
                codeDescriptionPair.Description = book.DeliveryEquipmentNeededDescription;
                shipmentLocalProcessing.FCLDeliveryEquipmentNeeded = codeDescriptionPair;


                codeDescriptionPair = new CodeDescriptionPair();
                codeDescriptionPair.Code = book.ChargesApplyCode;
                codeDescriptionPair.Description = book.ChargesApplyDescription;
                var chargeApply = codeDescriptionPair;


                var detail = book.LoglinesBookingCreateBookingDetails;



                ServiceLevel serviceLevel = new ServiceLevel();
                serviceLevel.Code = detail?.ServiceLevelCode ?? string.Empty;
                serviceLevel.Description = detail?.ServiceLevelDescription ?? string.Empty;


                IncoTerm incoTerm = new IncoTerm();
                incoTerm.Code = detail?.IncoTermCode ?? string.Empty;
                incoTerm.Description = detail?.IncoTermDescription ?? string.Empty;




                Currency currency = new Currency();
                currency.Code = detail?.GoodsValueCurrencyCode ?? string.Empty;
                currency.Description = detail?.GoodsValueCurrencyDescription ?? string.Empty;
                ship.GoodsValueCurrency = currency;

                currency = new Currency();

                currency.Code = detail?.InsuranceValueCurrencyCode ?? string.Empty;
                currency.Description = detail?.InsuranceValueCurrencyDescription ?? string.Empty;


                PackingLine[] packingLine = new PackingLine[book.loglinesBookingCreatePacklines?.Count() ?? 0];
                ShipmentPackingLineCollection shipmentPackingline = new ShipmentPackingLineCollection();
                if (book.loglinesBookingCreatePacklines != null)
                {
                    i = 0;
                    foreach (var packs in book.loglinesBookingCreatePacklines)
                    {

                        PackingLine pl = new PackingLine();
                        pl.PackQty = packs.Packs;
                        pl.PackQtySpecified = true;

                        PackageType packageType = new PackageType();
                        packageType.Code = packs.PackageTypeCode;
                        packageType.Description = packs.PackageTypeDescription;
                        pl.PackType = packageType;

                        UnitOfLength uol = new UnitOfLength();
                        pl.Length = packs.LengthMeasure;
                        pl.LengthSpecified = true;
                        uol.Code = packs.LengthMeasureUnitCode;
                        uol.Description = packs.LengthMeasureUnitDescription;
                        pl.LengthUnit = uol;


                        pl.Width = packs.WidthMeasure;
                        pl.WidthSpecified = true;
                        pl.Height = packs.HeightMeasure;
                        pl.HeightSpecified = true;

                        UnitOfWeight uow = new UnitOfWeight();
                        pl.Weight = packs.WeightMeasure;
                        pl.WeightSpecified = true;
                        uow.Code = packs.WeightMeasureUnitCode;
                        uow.Description = packs.WeightMeasureUnitDescription;
                        pl.WeightUnit = uow;

                        UnitOfVolume volume = new UnitOfVolume();
                        pl.Volume = packs.VolumeMeasure;
                        pl.VolumeSpecified = true;
                        volume.Code = packs.VolumeMeasureUnitCode;
                        volume.Description = packs.VolumeMeasureUnitDescription;
                        pl.VolumeUnit = volume;

                        pl.GoodsDescription = packs.GoodsDescription;
                        pl.RequiresTemperatureControl = packs.RequiresTemperatureControl;
                        pl.LastKnownCFSStatusDate = packs.DatesLastKnownTransitWarehouseStatusDateTime;
                        pl.OutturnedHeight = packs.MeasurementOutturnHeightMeasure;
                        pl.OutturnedLength = packs.MeasurementOutturnLengthMeasure;
                        pl.OutturnedVolume = packs.MeasurementOutturnVolumeMeasure;
                        pl.OutturnedWeight = packs.MeasurementOutturnWeightMeasure;
                        pl.OutturnedWidth = packs.MeasurementOutturnWidthMeasure;
                        pl.OutturnDamagedQty = packs.NumericDamagedPackages;
                        pl.EndItemNo = packs.NumericEndPackNumber;
                        pl.ItemNo = packs.NumericItemNo;
                        pl.LinePrice = packs.NumericLinePrice;
                        pl.LinePriceCurrency = packs.PriceLineCurrency;
                        pl.LinePriceSpecified = true;
                        pl.LoadingMeters = packs.NumericLoadMet;
                        pl.OutturnQty = packs.NumericOutturnedPackages;
                        pl.ContainerPackingOrder = packs.NumericPackingOrder;
                        pl.OutturnPillagedQty = packs.NumericPillagedPackages;
                        pl.RequiredTemperatureMaximum = packs.NumericRequiredTemperatureMaximum;
                        pl.RequiredTemperatureMinimum = packs.NumericRequiredTemperatureMinimum;

                        pl.OutturnedHeightSpecified = true;
                        pl.OutturnedVolumeSpecified = true;
                        pl.OutturnedLengthSpecified = true;
                        pl.OutturnedWeightSpecified = true;
                        pl.OutturnedWidthSpecified = true;
                        pl.OutturnDamagedQtySpecified = true;
                        pl.LinePriceSpecified = true;
                        pl.LoadingMetersSpecified = true;
                        pl.OutturnQtySpecified = true;
                        pl.ContainerPackingOrderSpecified = true;
                        pl.OutturnPillagedQtySpecified = true;


                        pl.ExportReferenceNumber = packs.TextExportReferenceNumber;
                        pl.HarmonisedCode = packs.TextHarmonizedCode;
                        pl.ImportReferenceNumber = packs.TextImportReferenceNumber;

                        pl.OutturnComment = packs.TextOutturnComment;
                        pl.PackingLineID = packs.TextPackLineId;
                        pl.ReferenceNumber = packs.TextReferenceNumber;

                        pl.MarksAndNos = packs.MarksAndNumbers ?? string.Empty;
                        pl.HarmonisedCode = packs.HarmonisedCode.ToString() ?? string.Empty;
                        packingLine[i] = pl;

                        i++;
                    }

                }
                shipmentPackingline.PackingLine = packingLine;
                shipmentPackingline.Content = CollectionContent.Complete;
                Container[] containerArray = new Container[book.loglinesContainerCollection?.Count() ?? 0];
                ShipmentContainerCollection containerCollection = new ShipmentContainerCollection();
                if (book.loglinesContainerCollection != null)
                {
                    i = 0;
                    foreach (var container in book.loglinesContainerCollection)
                    {
                        Container cont = new Container();
                        cont.ContainerCount = container.ContainerCount;
                        ContainerContainerTypeCategory containerTypeCategory = new ContainerContainerTypeCategory()
                        {
                            Code = container.ContainerType?.Category?.Code ?? string.Empty,
                            Description = container.ContainerType?.Category?.Description ?? string.Empty
                        };
                        ContainerContainerType containerType = new ContainerContainerType()
                        {
                            Code = container.ContainerType?.Code ?? string.Empty,
                            Category = containerTypeCategory,
                            Description = container.ContainerType?.Description ?? string.Empty

                        };
                        cont.ContainerType = containerType;
                        cont.ContainerNumber = container.ContainerNumber;

                        containerArray[i] = cont;
                        i++;
                    }
                }
                containerCollection.Container = containerArray;

                var NoteContextMarks = new NoteContext()
                {
                    Code = "AAA",
                    Description = "Module: A - All, Direction: A - All, Freight: A - All "
                };

                //var NoteSpecialInstructions = new NoteContext()
                //{
                //    //Code = book?.SpecialInstructionCode ?? string.Empty,
                //    Description = "Module: A - All, Direction: A - All, Freight: A - All "
                //};

                var MarksAndNumbers = new Note()
                {
                    NoteText = book.LoglinesBookingCreateBookingDetails?.MarksAndNumbers ?? string.Empty,
                    Description = "Marks & Numbers",
                    NoteContext = NoteContextMarks
                };
                var GoodsAndDescription = new Note()
                {
                    NoteText = detail?.GoodsDescription ?? string.Empty,
                    Description = "Detailed Goods Description",
                    NoteContext = NoteContextMarks
                };
                //var SpecialInstructions = new Note()
                //{
                //    NoteContext = NoteSpecialInstructions,
                //    //Description = NoteSpecialInstructions.Description,
                //    NoteText = book.SpecialInstruction ?? string.Empty
                //};

                var Notes = new Note[2];
                Notes[0] = MarksAndNumbers;
                Notes[1] = GoodsAndDescription;
                //Notes[1] = SpecialInstructions;

                var NoteCollection = new ShipmentNoteCollection()
                {
                    Note = Notes
                };

                ship.DataContext = dataContext;
                ship.Branch = branch;
                ship.OrganizationAddressCollection = organizationAddresses;
                ship.TransportMode = transportMode;
                ship.LocalProcessing = shipmentLocalProcessing;
                ship.AdditionalTerms = detail?.AdditionalTerms ?? string.Empty;
                ship.MarksAndNumbers = detail?.MarksAndNumbers ?? string.Empty;
                ship.GoodsValue = (decimal)(detail?.GoodsValue ?? 0);
                ship.GoodsValueSpecified = true;
                ship.NoteCollection = NoteCollection;
                ship.InsuranceValueCurrency = currency;
                ship.InsuranceValueSpecified = true;
                ship.InsuranceValue = (decimal)(detail?.InsuranceValue ?? 0);
                ship.ShipperCODAmount = 0;
                ship.ShipperCODAmountSpecified = true;
                ship.ShipmentIncoTerm = incoTerm;
                ship.ServiceLevel = serviceLevel;
                ship.AgentsReference = string.Empty; //Shipper's Ref 
                ship.OuterPacks = detail?.Packs ?? 0;
                PackageType outerPacksPackageType = new PackageType { Code = detail?.OuterPacksUnitCode ?? string.Empty, Description = detail?.OuterPacksUnitDescription ?? string.Empty };
                ship.OuterPacksPackageType = outerPacksPackageType;
                ship.TotalWeight = detail?.WeightMeasure ?? 0;
                UnitOfWeight totalWeightUnit = new UnitOfWeight { Code = detail?.WeightMeasureUnitCode ?? string.Empty, Description = detail?.WeightMeasureUnitDescription ?? string.Empty };
                ship.TotalWeightUnit = totalWeightUnit;
                ship.TotalVolume = detail?.VolumeMeasure ?? 0;
                UnitOfVolume totalVolumeUnit = new UnitOfVolume { Code = detail?.VolumeMeasureUnitCode ?? string.Empty, Description = detail?.VolumeMeasureUnitDescription ?? string.Empty };
                ship.TotalVolumeUnit = totalVolumeUnit;
                ship.HBLAWBChargesDisplay = chargeApply;
                //ship.ReleaseType = releaseType;
                //ship.ShippedOnBoard = shippedOnBoard;
                ship.PackingLineCollection = shipmentPackingline;
                ship.ContainerCollection = containerCollection;
                ContainerMode containerMode = new ContainerMode() { Description = book.ContainerMode, Code = book.ContainerModeCode };
                ship.ContainerMode = containerMode;
                UniversalShipmentData universalShipmentData = new UniversalShipmentData();
                universalShipmentData.Shipment = ship;
                booking.UniversalShipmentData = universalShipmentData;

                var result = UploadToCargowise(booking.UniversalShipmentData, companyCode);

                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                return "Error:" + ex.ToString();
            }
        }

        static string ExtractMessage(string fullMessage)
        {
            int startIndex = fullMessage.IndexOf("Warning") >= 0 ? fullMessage.IndexOf("Warning") : fullMessage.IndexOf("Error");
            return fullMessage.Substring(startIndex);
        }
        public IEnumerable<CargowiseBookingShipment> UniversalShipmentSearch(string dataSource, string organization, string role)
        {
            return _bookingShipmentsRepository.BookingShipmentSearch(dataSource, organization, role);

        }
        public async Task<object> GetBookingMilestone(CurrentStaff staff, string shipmentId)
        {
            var staffData = _staffRepository.GetNativeStaff(staff.Id);
            string userOrg = staffData.BranchActive;

            var nativeCompany = _nativeCompanyRepository.GetNativeCompanyByOrganizationCode(userOrg);

            string companyCode = nativeCompany.NativeCompanyData.Code;
            return await _bookingShipmentsRepository.GetMilestoneBookings(staff, shipmentId, companyCode);
        }
        public IEnumerable<CargowiseBookingShipment> UniversalShipmentFilter(List<FilterShipment> filter, string organization, string role)
        {
            return _bookingShipmentsRepository.BookingShipmentFilter(filter, organization, role);

        }
        public IEnumerable<CargowiseBookingShipment> UniversalShipmentFilterSearch(List<FilterShipment> filter, string search, string organization, string role)
        {
            return _bookingShipmentsRepository.BookingShipmentFilterSearch(filter, search, organization, role);

        }
        public CargowiseBookingShipment GetUniversalShipment(string shipmentno)
        {
            return _bookingShipmentsRepository.GetBookingShipmentByJobNo(shipmentno);

        }

        public CargowiseBookingShipment UpdateBookingShipment(CargowiseBookingShipment univ)
        {
            return _bookingShipmentsRepository.UpdateBookingShipment(univ);
        }
        public LoglinesBookingDetails UpdateBookingShipment(UpdateBookingDto updateBooking, CurrentStaff currentStaff)
        {
            CargowiseBookingShipment booking = _bookingShipmentsRepository.GetBookingShipmentByBookNo(updateBooking.BookingDetails.BookingNo);
            DataContext dataContext = new DataContext();
            var bookingContext = booking.UniversalShipmentData.Shipment.DataContext;
            dataContext.Company = bookingContext.Company;
            dataContext.EventBranch = bookingContext.EventBranch;
            dataContext.DataProvider = bookingContext.DataProvider;
            dataContext.EnterpriseID = bookingContext.EnterpriseID;
            dataContext.EventDepartment = bookingContext.EventDepartment;
            dataContext.EventUser = bookingContext.EventUser;
            dataContext.ServerID = bookingContext.ServerID;
            dataContext.RecipientRoleCollection = bookingContext.RecipientRoleCollection;

            CodeDescriptionPair eventType = new CodeDescriptionPair()
            {
                Code = "EDT",
                Description = "Edited a record"
            };
            dataContext.EventType = eventType;

            DataTarget[] dataTargets = new DataTarget[1];
            dataTargets[0] = new DataTarget()
            {
                Type = "ForwardingBooking",
                Key = booking.DataSourceBookingKey
            };
            dataContext.DataTargetCollection = dataTargets;

            booking.UniversalShipmentData.Shipment.DataContext = dataContext;
            booking.UpdatedAt = DateTime.Now;
            booking.UpdatedBy = currentStaff.Id;
            booking.DocumentUpdatedAt = DateTime.Now;
            var userOrg = _nativeOrganizationRepository.GetNativeOrganizationByOrgCode(currentStaff.OrgCode);
            string companyCode = string.Empty;
            CargowiseNativeCountry nativeCountry = new CargowiseNativeCountry();
            var countryCode = userOrg.NativeOrganizationData.OrgAddressCollection.First().CountryCode.Code;
            nativeCountry = _nativeCountryService.GetNativeCountry(countryCode);
            if (nativeCountry == null) nativeCountry = _nativeCountryService.GenerateCountryData(countryCode);

            companyCode = nativeCountry.NativeCountryData.IsoAlpha3Code;
            Shipment shipment = booking.UniversalShipmentData.Shipment;

            UpdateDetailsBooking details = updateBooking.BookingDetails;
            shipment.AgentsReference = details.ShipperRef ?? shipment.AgentsReference;
            shipment.ServiceLevel = details.ServiceLevel ?? shipment.ServiceLevel;
            shipment.OuterPacks = details.OuterPacks ?? shipment.OuterPacks;
            shipment.OuterPacksPackageType = details.OuterPacksUnit ?? shipment.OuterPacksPackageType;
            shipment.TotalWeight = details.WeightMeasure ?? shipment.TotalWeight;
            shipment.TotalWeightUnit = details.WeightMeasureUnit ?? shipment.TotalWeightUnit;
            shipment.TotalVolume = details.VolumeMeasure ?? shipment.TotalVolume;
            shipment.TotalVolumeUnit = details.VolumeMeasureUnit ?? shipment.TotalVolumeUnit;
            shipment.PortOfOrigin = details.OriginPort ?? shipment.PortOfOrigin;
            shipment.PortOfDestination = details.DestinationPort ?? shipment.PortOfDestination;

            ShipmentLocalProcessing local = shipment.LocalProcessing;

            local.PickupRequiredBy = details.PickupRequiredBy ?? local.PickupRequiredBy;
            local.EstimatedPickup = details.EstimatedPickup ?? local.EstimatedPickup;
            local.PickupEquipmentNeeded = details.PickupEquipmentNeeded ?? local.PickupEquipmentNeeded;
            local.DeliveryRequiredBy = details.DeliveryRequiredBy ?? local.DeliveryRequiredBy;
            local.EstimatedDelivery = details.EstimatedDelivery ?? local.EstimatedDelivery;
            local.DeliveryEquipmentNeeded = details.DeliveryEquipmentNeeded ?? local.DeliveryEquipmentNeeded;
            shipment.LocalProcessing = local;

            shipment.ShipmentIncoTerm = details.IncoTerm ?? shipment.ShipmentIncoTerm;
            shipment.GoodsValue = details.GoodsValue ?? shipment.GoodsValue;
            shipment.GoodsValueCurrency = details.GoodsCurrency ?? shipment.GoodsValueCurrency;
            shipment.InsuranceValue = details.InsuranceValue ?? shipment.InsuranceValue;
            shipment.InsuranceValueCurrency = details.InsuranceCurrency ?? shipment.InsuranceValueCurrency;
            shipment.HBLAWBChargesDisplay = details.ChargeApply ?? shipment.HBLAWBChargesDisplay;

            shipment.MarksAndNumbers = details.MarksAndNumbers ?? shipment.MarksAndNumbers;
            shipment.GoodsDescription = details.GoodsDescription ?? shipment.GoodsDescription;

            UpdateRelatedPartiesBooking relatedParties = updateBooking.RelatedParties;
            OrganizationAddress[] organizationAddresses = shipment.OrganizationAddressCollection;

            OrganizationAddress consignorPickupDeliveryAddress = organizationAddresses.FirstOrDefault(o => o.AddressType == "ConsignorPickupDeliveryAddress")!;
            OrganizationAddress shipmentOrgAddress = shipment.OrganizationAddressCollection.FirstOrDefault(o => o.AddressType == "ConsignorPickupDeliveryAddress")!;
            shipmentOrgAddress.CompanyName = consignorPickupDeliveryAddress.CompanyName;
            shipmentOrgAddress.Address1 = consignorPickupDeliveryAddress.Address1;
            shipmentOrgAddress.Address2 = consignorPickupDeliveryAddress.Address2;
            shipmentOrgAddress.City = consignorPickupDeliveryAddress.City;
            shipmentOrgAddress.State = consignorPickupDeliveryAddress.State;
            shipmentOrgAddress.Postcode = consignorPickupDeliveryAddress.Postcode;
            shipmentOrgAddress.Country = consignorPickupDeliveryAddress.Country;
            shipmentOrgAddress.Contact = consignorPickupDeliveryAddress.Contact;
            shipmentOrgAddress.Phone = consignorPickupDeliveryAddress.Phone;
            shipmentOrgAddress.Fax = consignorPickupDeliveryAddress.Fax;
            shipmentOrgAddress.Email = consignorPickupDeliveryAddress.Email;
            int addressIndex = shipment.OrganizationAddressCollection
                        .Select((item, i) => new { item, i })
                        .FirstOrDefault(x => x.item.AddressType == "ConsignorPickupDeliveryAddress")?.i ?? -1;
            shipment.OrganizationAddressCollection[addressIndex] = consignorPickupDeliveryAddress;

            OrganizationAddress consignorDocumentaryAddress = organizationAddresses.FirstOrDefault(o => o.AddressType == "ConsignorDocumentaryAddress")!;
            shipmentOrgAddress = shipment.OrganizationAddressCollection.FirstOrDefault(o => o.AddressType == "ConsignorDocumentaryAddress")!;
            shipmentOrgAddress.CompanyName = consignorDocumentaryAddress.CompanyName;
            shipmentOrgAddress.Address1 = consignorDocumentaryAddress.Address1;
            shipmentOrgAddress.Address2 = consignorDocumentaryAddress.Address2;
            shipmentOrgAddress.City = consignorDocumentaryAddress.City;
            shipmentOrgAddress.State = consignorDocumentaryAddress.State;
            shipmentOrgAddress.Postcode = consignorDocumentaryAddress.Postcode;
            shipmentOrgAddress.Country = consignorDocumentaryAddress.Country;
            shipmentOrgAddress.Contact = consignorDocumentaryAddress.Contact;
            shipmentOrgAddress.Phone = consignorDocumentaryAddress.Phone;
            shipmentOrgAddress.Fax = consignorDocumentaryAddress.Fax;
            shipmentOrgAddress.Email = consignorDocumentaryAddress.Email;
            addressIndex = shipment.OrganizationAddressCollection
                        .Select((item, i) => new { item, i })
                        .FirstOrDefault(x => x.item.AddressType == "ConsignorDocumentaryAddress")?.i ?? -1;
            shipment.OrganizationAddressCollection[addressIndex] = consignorDocumentaryAddress;

            OrganizationAddress consigneePickupDeliveryAddress = organizationAddresses.FirstOrDefault(o => o.AddressType == "ConsigneePickupDeliveryAddress")!;
            shipmentOrgAddress = shipment.OrganizationAddressCollection.FirstOrDefault(o => o.AddressType == "ConsigneePickupDeliveryAddress")!;
            shipmentOrgAddress.CompanyName = consigneePickupDeliveryAddress.CompanyName;
            shipmentOrgAddress.Address1 = consigneePickupDeliveryAddress.Address1;
            shipmentOrgAddress.Address2 = consigneePickupDeliveryAddress.Address2;
            shipmentOrgAddress.City = consigneePickupDeliveryAddress.City;
            shipmentOrgAddress.State = consigneePickupDeliveryAddress.State;
            shipmentOrgAddress.Postcode = consigneePickupDeliveryAddress.Postcode;
            shipmentOrgAddress.Country = consigneePickupDeliveryAddress.Country;
            shipmentOrgAddress.Contact = consigneePickupDeliveryAddress.Contact;
            shipmentOrgAddress.Phone = consigneePickupDeliveryAddress.Phone;
            shipmentOrgAddress.Fax = consigneePickupDeliveryAddress.Fax;
            shipmentOrgAddress.Email = consigneePickupDeliveryAddress.Email;
            addressIndex = shipment.OrganizationAddressCollection
                        .Select((item, i) => new { item, i })
                        .FirstOrDefault(x => x.item.AddressType == "ConsigneePickupDeliveryAddress")?.i ?? -1;
            shipment.OrganizationAddressCollection[addressIndex] = consigneePickupDeliveryAddress;

            OrganizationAddress consigneeDocumentaryAddress = organizationAddresses.FirstOrDefault(o => o.AddressType == "ConsigneeDocumentaryAddress")!;
            shipmentOrgAddress = shipment.OrganizationAddressCollection.FirstOrDefault(o => o.AddressType == "ConsigneeDocumentaryAddress")!;
            shipmentOrgAddress.CompanyName = consigneeDocumentaryAddress.CompanyName;
            shipmentOrgAddress.Address1 = consigneeDocumentaryAddress.Address1;
            shipmentOrgAddress.Address2 = consigneeDocumentaryAddress.Address2;
            shipmentOrgAddress.City = consigneeDocumentaryAddress.City;
            shipmentOrgAddress.State = consigneeDocumentaryAddress.State;
            shipmentOrgAddress.Postcode = consigneeDocumentaryAddress.Postcode;
            shipmentOrgAddress.Country = consigneeDocumentaryAddress.Country;
            shipmentOrgAddress.Contact = consigneeDocumentaryAddress.Contact;
            shipmentOrgAddress.Phone = consigneeDocumentaryAddress.Phone;
            shipmentOrgAddress.Fax = consigneeDocumentaryAddress.Fax;
            shipmentOrgAddress.Email = consigneeDocumentaryAddress.Email;
            addressIndex = shipment.OrganizationAddressCollection
                        .Select((item, i) => new { item, i })
                        .FirstOrDefault(x => x.item.AddressType == "ConsigneeDocumentaryAddress")?.i ?? -1;
            shipment.OrganizationAddressCollection[addressIndex] = consigneeDocumentaryAddress;

            
            PackingLine[] bookingPackline = shipment.PackingLineCollection?.PackingLine;
            IEnumerable<UpdateBookingDetailsPacklines> packs = updateBooking.Packlines;
            int i = 0;
            if (packs != null)
            {
                foreach (var pack in packs)
                {
                    PackingLine pl = new PackingLine();
                    int indexPack = -1;
                    if(bookingPackline != null)
                    {
                        indexPack = bookingPackline.Select((item, i) => new { item, i })
                            .FirstOrDefault(x => x.item.PackingLineID == pack.PackingLineID)?.i ?? -1;
                        if (indexPack > -1) pl = bookingPackline[indexPack];
                    }
                    
                    pl.PackQty = pack.Packs ?? pl.PackQty;
                    pl.Weight = pack.WeightMeasureKG ?? pl.Weight;
                    pl.WeightUnit = pack.WeightMeasureUnit ?? pl.WeightUnit;
                    pl.GoodsDescription = pack.GoodsDescription ?? pl.GoodsDescription;
                    pl.Length = pack.Length ?? pl.Length;
                    pl.LengthUnit = pack.LengthMeasureUnit ?? pl.LengthUnit;
                    pl.Width = pack.Width ?? pl.Width;
                    pl.Height = pack.Height ?? pl.Height;
                    pl.Volume = pack.VolumeMeasureM3 ?? pl.Volume;
                    pl.VolumeUnit = pack.VolumeMeasureUnit ?? pl.VolumeUnit;
                    pl.LinePrice = pack.NumericLinePrice ?? pl.LinePrice;
                    pl.LinePriceCurrency = pack.PriceLineCurrency ?? pl.LinePriceCurrency;
                    pl.MarksAndNos = pack.MarksAndNumbers ?? pl.MarksAndNos;
                    pl.HarmonisedCode = pack.HarmonisedCode ?? pl.HarmonisedCode;
                    pl.PackType = pack.PackageType ?? pl.PackType;
                    pl.PackQtySpecified = true;
                    pl.LengthSpecified = true;
                    pl.WidthSpecified = true;
                    pl.HeightSpecified = true;
                    pl.WeightSpecified = true;
                    pl.VolumeSpecified = true;
                    pl.OutturnedHeightSpecified = true;
                    pl.OutturnedVolumeSpecified = true;
                    pl.OutturnedLengthSpecified = true;
                    pl.OutturnedWeightSpecified = true;
                    pl.OutturnedWidthSpecified = true;
                    pl.OutturnDamagedQtySpecified = true;
                    pl.LinePriceSpecified = true;
                    pl.LoadingMetersSpecified = true;
                    pl.OutturnQtySpecified = true;
                    pl.ContainerPackingOrderSpecified = true;
                    pl.OutturnPillagedQtySpecified = true;

                    if (indexPack > -1) bookingPackline[indexPack] = pl;
                    else bookingPackline[i] = pl;

                    i++;
                }
                i = 0;
                shipment.PackingLineCollection.PackingLine = bookingPackline;
            }
            
            

            Container[] containerCollection = shipment.ContainerCollection?.Container;
            IEnumerable<UpdateContainerBooking> containers = updateBooking.Containers;
            if(containers != null)
            {
                foreach (UpdateContainerBooking cont in containers)
                {
                    Container container = new Container();
                    var indexCont = -1;
                    if (containerCollection != null)
                    {
                        indexCont = containerCollection.Select((item, i) => new { item, i })
                            .FirstOrDefault(x => x.item.ContainerNumber == cont.ContainerNumber)?.i ?? -1;
                        if (indexCont > -1) container = containerCollection[indexCont];
                    }
                    
                    container.ContainerNumber = cont.ContainerNumber ?? container.ContainerNumber;
                    container.ContainerType = cont.ContainerType ?? container.ContainerType;
                    container.ContainerCount = cont.ContainerCount ?? container.ContainerCount;

                    if (indexCont > -1) containerCollection[indexCont] = container;
                    else containerCollection[i] = container;
                    i++;
                }
                i = 0;
                shipment.ContainerCollection.Container = containerCollection;
            }
            

            booking.UniversalShipmentData.Shipment = shipment;

            var upload =(dynamic) UploadToCargowise(booking.UniversalShipmentData, companyCode);
            if (upload.Error) throw new Exception(upload.ErrorMsg ?? "Booking failed due to an unknown error.");
            _bookingShipmentsRepository.UpdateBookingShipment(booking);
            LoglinesBookingDetails loglinesBooking = GetLoglinesBooking(booking.DataSourceBookingKey);
            return loglinesBooking;
        }
        /*public LoglinesBookingDetails UpdateBookingShipment(UpdateBookingDto updateBooking, CurrentStaff currentStaff)
        {
            CargowiseBookingShipment booking = _bookingShipmentsRepository.GetBookingShipmentByBookNo(updateBooking.BookingDetails.BookingNo);
            booking.UpdatedAt = DateTime.Now;
            booking.UpdatedBy = currentStaff.Id;
            booking.DocumentUpdatedAt = DateTime.Now;
            var userOrg = _nativeOrganizationRepository.GetNativeOrganizationByOrgCode(currentStaff.OrgCode);
            string companyCode = string.Empty;
            CargowiseNativeCountry nativeCountry = new CargowiseNativeCountry();
            var countryCode = userOrg.NativeOrganizationData.OrgAddressCollection.First().CountryCode.Code;
            nativeCountry = _nativeCountryService.GetNativeCountry(countryCode);
            if (nativeCountry == null) nativeCountry = _nativeCountryService.GenerateCountryData(countryCode);

            companyCode = nativeCountry.NativeCountryData.IsoAlpha3Code;
            Shipment shipment = booking.UniversalShipmentData.Shipment;

            UpdateDetailsBooking details = updateBooking.BookingDetails;
            shipment.AgentsReference = details.ShipperRef ?? shipment.AgentsReference;
            shipment.ServiceLevel = details.ServiceLevel ?? shipment.ServiceLevel;
            shipment.OuterPacks = details.OuterPacks ?? shipment.OuterPacks;
            shipment.OuterPacksPackageType = details.OuterPacksUnit ?? shipment.OuterPacksPackageType;
            shipment.TotalWeight = details.WeightMeasure ?? shipment.TotalWeight;
            shipment.TotalWeightUnit = details.WeightMeasureUnit ?? shipment.TotalWeightUnit;
            shipment.TotalVolume = details.VolumeMeasure ?? shipment.TotalVolume;
            shipment.TotalVolumeUnit = details.VolumeMeasureUnit ?? shipment.TotalVolumeUnit;
            shipment.PortOfOrigin = details.OriginPort ?? shipment.PortOfOrigin;
            shipment.PortOfDestination = details.DestinationPort ?? shipment.PortOfDestination;

            ShipmentLocalProcessing local = shipment.LocalProcessing;

            local.PickupRequiredBy = details.PickupRequiredBy ?? local.PickupRequiredBy;
            local.EstimatedPickup = details.EstimatedPickup ?? local.EstimatedPickup;
            local.PickupEquipmentNeeded = details.PickupEquipmentNeeded ?? local.PickupEquipmentNeeded;
            local.DeliveryRequiredBy = details.DeliveryRequiredBy ?? local.DeliveryRequiredBy;
            local.EstimatedDelivery = details.EstimatedDelivery ?? local.EstimatedDelivery;
            local.DeliveryEquipmentNeeded = details.DeliveryEquipmentNeeded ?? local.DeliveryEquipmentNeeded;
            shipment.LocalProcessing = local;

            shipment.ShipmentIncoTerm = details.IncoTerm ?? shipment.ShipmentIncoTerm;
            shipment.GoodsValue = details.GoodsValue ?? shipment.GoodsValue;
            shipment.GoodsValueCurrency = details.GoodsCurrency ?? shipment.GoodsValueCurrency;
            shipment.InsuranceValue = details.InsuranceValue ?? shipment.InsuranceValue;
            shipment.InsuranceValueCurrency = details.InsuranceCurrency ?? shipment.InsuranceValueCurrency;
            shipment.HBLAWBChargesDisplay = details.ChargeApply ?? shipment.HBLAWBChargesDisplay;

            shipment.MarksAndNumbers = details.MarksAndNumbers ?? shipment.MarksAndNumbers;
            shipment.GoodsDescription = details.GoodsDescription ?? shipment.GoodsDescription;

            UpdateRelatedPartiesBooking relatedParties = updateBooking.RelatedPartites;
            OrganizationAddress[] organizationAddresses = shipment.OrganizationAddressCollection;

            OrganizationAddress consignorPickupDeliveryAddress = organizationAddresses.FirstOrDefault(o => o.AddressType == "ConsignorPickupDeliveryAddress")!;
            OrganizationAddress shipmentOrgAddress = shipment.OrganizationAddressCollection.FirstOrDefault(o => o.AddressType == "ConsignorPickupDeliveryAddress")!;
            shipmentOrgAddress.CompanyName = consignorPickupDeliveryAddress.CompanyName;
            shipmentOrgAddress.Address1 = consignorPickupDeliveryAddress.Address1;
            shipmentOrgAddress.Address2 = consignorPickupDeliveryAddress.Address2;
            shipmentOrgAddress.City = consignorPickupDeliveryAddress.City;
            shipmentOrgAddress.State = consignorPickupDeliveryAddress.State;
            shipmentOrgAddress.Postcode = consignorPickupDeliveryAddress.Postcode;
            shipmentOrgAddress.Country = consignorPickupDeliveryAddress.Country;
            shipmentOrgAddress.Contact = consignorPickupDeliveryAddress.Contact;
            shipmentOrgAddress.Phone = consignorPickupDeliveryAddress.Phone;
            shipmentOrgAddress.Fax = consignorPickupDeliveryAddress.Fax;
            shipmentOrgAddress.Email = consignorPickupDeliveryAddress.Email;
            int addressIndex = shipment.OrganizationAddressCollection
                        .Select((item, i) => new { item, i })
                        .FirstOrDefault(x => x.item.AddressType == "ConsignorPickupDeliveryAddress")?.i ?? -1;
            shipment.OrganizationAddressCollection[addressIndex] = consignorPickupDeliveryAddress;

            OrganizationAddress consignorDocumentaryAddress = organizationAddresses.FirstOrDefault(o => o.AddressType == "ConsignorDocumentaryAddress")!;
            shipmentOrgAddress = shipment.OrganizationAddressCollection.FirstOrDefault(o => o.AddressType == "ConsignorDocumentaryAddress")!;
            shipmentOrgAddress.CompanyName = consignorDocumentaryAddress.CompanyName;
            shipmentOrgAddress.Address1 = consignorDocumentaryAddress.Address1;
            shipmentOrgAddress.Address2 = consignorDocumentaryAddress.Address2;
            shipmentOrgAddress.City = consignorDocumentaryAddress.City;
            shipmentOrgAddress.State = consignorDocumentaryAddress.State;
            shipmentOrgAddress.Postcode = consignorDocumentaryAddress.Postcode;
            shipmentOrgAddress.Country = consignorDocumentaryAddress.Country;
            shipmentOrgAddress.Contact = consignorDocumentaryAddress.Contact;
            shipmentOrgAddress.Phone = consignorDocumentaryAddress.Phone;
            shipmentOrgAddress.Fax = consignorDocumentaryAddress.Fax;
            shipmentOrgAddress.Email = consignorDocumentaryAddress.Email;
            addressIndex = shipment.OrganizationAddressCollection
                        .Select((item, i) => new { item, i })
                        .FirstOrDefault(x => x.item.AddressType == "ConsignorDocumentaryAddress")?.i ?? -1;
            shipment.OrganizationAddressCollection[addressIndex] = consignorDocumentaryAddress;

            OrganizationAddress consigneePickupDeliveryAddress = organizationAddresses.FirstOrDefault(o => o.AddressType == "ConsigneePickupDeliveryAddress")!;
            shipmentOrgAddress = shipment.OrganizationAddressCollection.FirstOrDefault(o => o.AddressType == "ConsigneePickupDeliveryAddress")!;
            shipmentOrgAddress.CompanyName = consigneePickupDeliveryAddress.CompanyName;
            shipmentOrgAddress.Address1 = consigneePickupDeliveryAddress.Address1;
            shipmentOrgAddress.Address2 = consigneePickupDeliveryAddress.Address2;
            shipmentOrgAddress.City = consigneePickupDeliveryAddress.City;
            shipmentOrgAddress.State = consigneePickupDeliveryAddress.State;
            shipmentOrgAddress.Postcode = consigneePickupDeliveryAddress.Postcode;
            shipmentOrgAddress.Country = consigneePickupDeliveryAddress.Country;
            shipmentOrgAddress.Contact = consigneePickupDeliveryAddress.Contact;
            shipmentOrgAddress.Phone = consigneePickupDeliveryAddress.Phone;
            shipmentOrgAddress.Fax = consigneePickupDeliveryAddress.Fax;
            shipmentOrgAddress.Email = consigneePickupDeliveryAddress.Email;
            addressIndex = shipment.OrganizationAddressCollection
                        .Select((item, i) => new { item, i })
                        .FirstOrDefault(x => x.item.AddressType == "ConsigneePickupDeliveryAddress")?.i ?? -1;
            shipment.OrganizationAddressCollection[addressIndex] = consigneePickupDeliveryAddress;

            OrganizationAddress consigneeDocumentaryAddress = organizationAddresses.FirstOrDefault(o => o.AddressType == "ConsigneeDocumentaryAddress")!;
            shipmentOrgAddress = shipment.OrganizationAddressCollection.FirstOrDefault(o => o.AddressType == "ConsigneeDocumentaryAddress")!;
            shipmentOrgAddress.CompanyName = consigneeDocumentaryAddress.CompanyName;
            shipmentOrgAddress.Address1 = consigneeDocumentaryAddress.Address1;
            shipmentOrgAddress.Address2 = consigneeDocumentaryAddress.Address2;
            shipmentOrgAddress.City = consigneeDocumentaryAddress.City;
            shipmentOrgAddress.State = consigneeDocumentaryAddress.State;
            shipmentOrgAddress.Postcode = consigneeDocumentaryAddress.Postcode;
            shipmentOrgAddress.Country = consigneeDocumentaryAddress.Country;
            shipmentOrgAddress.Contact = consigneeDocumentaryAddress.Contact;
            shipmentOrgAddress.Phone = consigneeDocumentaryAddress.Phone;
            shipmentOrgAddress.Fax = consigneeDocumentaryAddress.Fax;
            shipmentOrgAddress.Email = consigneeDocumentaryAddress.Email;
            addressIndex = shipment.OrganizationAddressCollection
                        .Select((item, i) => new { item, i })
                        .FirstOrDefault(x => x.item.AddressType == "ConsigneeDocumentaryAddress")?.i ?? -1;
            shipment.OrganizationAddressCollection[addressIndex] = consigneeDocumentaryAddress;


            PackingLine[] bookingPackline = shipment.PackingLineCollection?.PackingLine;
            IEnumerable<UpdateBookingDetailsPacklines> packs = updateBooking.Packlines;
            int i = 0;
            if (packs != null)
            {
                foreach (var pack in packs)
                {
                    PackingLine pl = new PackingLine();
                    int indexPack = -1;
                    if (bookingPackline != null)
                    {
                        indexPack = bookingPackline.Select((item, i) => new { item, i })
                            .FirstOrDefault(x => x.item.PackingLineID == pack.PackingLineID)?.i ?? -1;
                        if (indexPack > -1) pl = bookingPackline[indexPack];
                    }

                    pl.PackQty = pack.Packs ?? pl.PackQty;
                    pl.Weight = pack.WeightMeasureKG ?? pl.Weight;
                    pl.WeightUnit = pack.WeightMeasureUnit ?? pl.WeightUnit;
                    pl.GoodsDescription = pack.GoodsDescription ?? pl.GoodsDescription;
                    pl.Length = pack.Length ?? pl.Length;
                    pl.LengthUnit = pack.LengthMeasureUnit ?? pl.LengthUnit;
                    pl.Width = pack.Width ?? pl.Width;
                    pl.Height = pack.Height ?? pl.Height;
                    pl.Volume = pack.VolumeMeasureM3 ?? pl.Volume;
                    pl.VolumeUnit = pack.VolumeMeasureUnit ?? pl.VolumeUnit;
                    pl.LinePrice = pack.NumericLinePrice ?? pl.LinePrice;
                    pl.LinePriceCurrency = pack.PriceLineCurrency ?? pl.LinePriceCurrency;
                    pl.MarksAndNos = pack.MarksAndNumbers ?? pl.MarksAndNos;
                    pl.HarmonisedCode = pack.TariffNumber ?? pl.HarmonisedCode;
                    pl.PackType = pack.PackageType ?? pl.PackType;
                    pl.PackQtySpecified = true;
                    pl.LengthSpecified = true;
                    pl.WidthSpecified = true;
                    pl.HeightSpecified = true;
                    pl.WeightSpecified = true;
                    pl.VolumeSpecified = true;
                    pl.OutturnedHeightSpecified = true;
                    pl.OutturnedVolumeSpecified = true;
                    pl.OutturnedLengthSpecified = true;
                    pl.OutturnedWeightSpecified = true;
                    pl.OutturnedWidthSpecified = true;
                    pl.OutturnDamagedQtySpecified = true;
                    pl.LinePriceSpecified = true;
                    pl.LoadingMetersSpecified = true;
                    pl.OutturnQtySpecified = true;
                    pl.ContainerPackingOrderSpecified = true;
                    pl.OutturnPillagedQtySpecified = true;

                    if (indexPack > -1) bookingPackline[indexPack] = pl;
                    else bookingPackline[i] = pl;

                    i++;
                }
                i = 0;
                shipment.PackingLineCollection.PackingLine = bookingPackline;
            }




            Container[] containerCollection = shipment.ContainerCollection?.Container;
            IEnumerable<UpdateContainerBooking> containers = updateBooking.Containers;
            if (containers != null)
            {
                foreach (UpdateContainerBooking cont in containers)
                {
                    Container container = new Container();
                    var indexCont = -1;
                    if (containerCollection != null)
                    {
                        indexCont = containerCollection.Select((item, i) => new { item, i })
                            .FirstOrDefault(x => x.item.ContainerNumber == cont.ContainerNumber)?.i ?? -1;
                        if (indexCont > -1) container = containerCollection[indexCont];
                    }

                    container.ContainerNumber = cont.ContainerNumber ?? container.ContainerNumber;
                    container.ContainerType = cont.ContainerType ?? container.ContainerType;
                    container.ContainerCount = cont.ContainerCount ?? container.ContainerCount;

                    if (indexCont > -1) containerCollection[indexCont] = container;
                    else containerCollection[i] = container;
                    i++;
                }
                i = 0;
                shipment.ContainerCollection.Container = containerCollection;
            }


            booking.UniversalShipmentData.Shipment = shipment;
            var upload = (dynamic)UploadToCargowise(booking.UniversalShipmentData, companyCode);
            if (upload.Error) throw new Exception(upload.ErrorMsg ?? "Booking failed due to an unknown error.");
            _bookingShipmentsRepository.UpdateBookingShipment(booking);
            LoglinesBookingDetails loglinesBooking = GetLoglinesBooking(booking.DataSourceBookingKey);
            return loglinesBooking;
        }*/
        public IEnumerable<CargowiseBookingShipment> UniversalShipmentSearch(FilterBooking dataSource, string organization, string role)
        {
            return _bookingShipmentsRepository.BookingTest(dataSource, organization, role);
        }

        private object UploadToCargowise(UniversalShipmentData booking,string companyCode)
        {
            var content = _mainService.ToXML(booking);

            using (var sourceStream = new MemoryStream(Encoding.UTF8.GetBytes(content)))
            {
                var response = Post(sourceStream);
                var responseStatus = response.StatusCode;

                //NLog.Logger((responseStatus == HttpStatusCode.OK ? "Response Received" : "ERROR RESPONSE RECEIVED") + ", Status:- " + (int)responseStatus + " - " + response.ReasonPhrase);

                if (response.Content != null)
                {
                    Stream stream = response.Content.ReadAsStreamAsync().Result;

                    if (response.Content.Headers.ContentEncoding.Contains("gzip", StringComparer.InvariantCultureIgnoreCase))
                    {
                        stream = new GZipStream(stream, CompressionMode.Decompress, false);
                    }

                    using (var reader = new StreamReader(stream))
                    {
                        var responseContent = reader.ReadToEnd();
                        var universalResponse = _mainService.LoadUniversalResponseDataFromXMLString(responseContent);
                        if (universalResponse.Status == "PRS")
                        {
                            var xdoc = XDocument.Parse(universalResponse.Data.OuterXml);
                            IEnumerable<dynamic> messages = xdoc.Descendants()
                                      .SelectMany(e => e.Value.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries))
                                      .Where(line => line.Contains("Warning") || line.Contains("Error"))
                                      .Select(line => ExtractMessage(line.Trim()))
                                      .Distinct()  // Ensure uniqueness
                                      .ToList();


                            XNamespace ns = "http://www.cargowise.com/Schemas/Universal/2011/11";
                            var dataSourceElement = xdoc.Descendants(ns + "DataSource").FirstOrDefault();
                            if (dataSourceElement != null)
                            {
                                string type = dataSourceElement.Element(ns + "Type")?.Value;
                                string key = dataSourceElement.Element(ns + "Key")?.Value;

                                if (type == "ForwardingBooking")
                                    RequestBookingFromCW(new List<string> { key }, companyCode);
                                else return new { Error = false, Message = messages };
                                return new { Key = key, Error = false, Message = messages };
                            }
                            else
                            {
                                // Extract FailureReason context value
                                var failureReason = xdoc.Descendants(ns + "Context")
                                                        .Where(c => (string)c.Element(ns + "Type") == "FailureReason")
                                                        .Select(c => (string)c.Element(ns + "Value"))
                                                        .FirstOrDefault();

                                _logger.LogWarning($"Unable to upload booking: {failureReason}");
                                return new { Error = true, Message = "Unable to request booking to CargoWise. Please contact your system administrator." };
                            }

                        }
                    }
                }
            }
            return new { Error = true, Message = "No data to be processed" };
        }
        private HttpResponseMessage Post(Stream content)
        {
            return Request(HttpMethod.Post, content);
        }
        private HttpResponseMessage Request(HttpMethod method, Stream content)
        {
            var requestUri = new Uri(_appSettings.CWApi);
            var requestCompressedResponse = true;
            var username = _appSettings.CWUsername;
            var password = _appSettings.CWPassword;

            using var client = new HttpClient() { Timeout = TimeSpan.FromSeconds(250) };
            var request = new HttpRequestMessage(method, requestUri);
            request.Content = new StreamContent(content);
            request.Content.Headers.ContentType = MediaTypeHeaderValue.Parse("text/xml; charset=utf-8");
            if (requestCompressedResponse)
            {
                request.Headers.AcceptEncoding.Add(new StringWithQualityHeaderValue("gzip"));
            }
            var authorization = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(Encoding.GetEncoding("iso-8859-1").GetBytes(string.Format("{0}:{1}", username, password))));
            request.Headers.Authorization = authorization;

            var send = client.SendAsync(request);
            return send.Result;
        }
        public IEnumerable<BookingFormOptions> getBookingFormOptions()
        {
            return _bookingFormOptionsRepository.GetBookingFormOptions();
        }
        public async Task<int> GetTotalBookingNumber(CurrentStaff staff, PaginationFilterDto? filter)
        {
            return await _bookingShipmentsRepository.GetTotalBookingNumber(staff,filter);
        }


        public Object GetCreateBookingMetadata(string? mode, string? countrySearch, string? originSearch, string? destinationSearch, string? currencySearch, string? companySearch, string? containerSearch)
        {
            // Get Dropdown Data
            var dropdownFile = Path.Combine(filePath, "BookingShipmentDropdown.json");
            var json = System.IO.File.ReadAllText(dropdownFile);
            var dropdownData = JsonConvert.DeserializeObject<LoglinesBookingCreateDropdown>(json);


            if (mode == null)
            {
                return new
                {
                    TransportMode = FilterList(dropdownData.TransportMode),
                    VolumeMeasure = FilterList(dropdownData.VolumeMeasure),
                    WeightMeasure = FilterList(dropdownData.WeightMeasure)
                };
            }

            string sanitizedMode = mode.Replace(" ", "").ToLower();

            // Filter dropdown data by mode
            var filteredData = new
            {
                PickupEquipmentNeeded = FilterListByMode(dropdownData.PickupEquipmentNeeded, sanitizedMode),
                DeliveryEquipmentNeeded = FilterListByMode(dropdownData.DeliveryEquipmentNeeded, sanitizedMode),
                TransportMode = FilterListByMode(dropdownData.TransportMode, sanitizedMode),
                ServiceLevel = FilterListByMode(dropdownData.ServiceLevel, sanitizedMode),
                PacksUnit = FilterListByMode(dropdownData.PacksUnit, sanitizedMode),
                ChargesApply = FilterListByMode(dropdownData.ChargesApply, sanitizedMode),
                WeightMeasure = FilterListByMode(dropdownData.WeightMeasure, sanitizedMode),
                VolumeMeasure = FilterListByMode(dropdownData.VolumeMeasure, sanitizedMode),
                LengthWidthHeightMeasure = FilterListByMode(dropdownData.LengthWidthHeightMeasure, sanitizedMode),
                INCOterm = FilterListByMode(dropdownData.INCOterm, sanitizedMode)
            };

            // Get UNLOCO data
            var unlocoPath = Path.Combine(filePath, "2024-1 UNLOCODE CodeList.csv");
            List<LoglinesUNLOCO> unlocos;
            using (var reader = new StreamReader(unlocoPath))
            using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
            {
                unlocos = csv.GetRecords<LoglinesUNLOCO>().ToList();
            }

            // Get Currency
            var currencyPath = Path.Combine(filePath, "currency.csv");
            List<LoglinesCurrency> currencyList;
            using (var reader = new StreamReader(currencyPath))
            using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
            {
                currencyList = csv.GetRecords<LoglinesCurrency>().ToList();
            }
            var country = unlocos.Where(u => u.Location.IsNullOrEmpty()).Where(u => string.IsNullOrEmpty(u.Change)).ToList();
            var port = unlocos.Where(u => !string.IsNullOrEmpty(u.Location)).ToList();
            port.ForEach(u =>
            {
                u.Location = u.Country + u.Location;
            });

            // Get ContainerMode data
            var containerPath = Path.Combine(filePath, "Container List-CargoWise One Export - 20240812150741 - 853.csv");
            List<ContainerModeMetadata> containerModeList = new List<ContainerModeMetadata>();
            using (var reader = new StreamReader(containerPath))
            using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
            {
                containerModeList = csv.GetRecords<ContainerModeMetadata>().ToList();
            }



            var origin = port;
            var destination = port;
            if (countrySearch != null)
            {
                country = country.Where(c => c.Country.ToLower().Contains(countrySearch.ToLower())
                || c.Name.ToLower().Contains(countrySearch.ToLower())).ToList();
            }
            if (originSearch != null)
            {
                origin = origin.Where(o => o.Name.ToLower().Contains(originSearch.ToLower())
                || o.Location.ToLower().Contains(originSearch.ToLower())).ToList();
            }
            if (destinationSearch != null)
            {
                destination = destination.Where(d => d.Name.ToLower().Contains(destinationSearch.ToLower())
                || d.Location.ToLower().Contains(destinationSearch.ToLower())).ToList();
            }
            if (currencySearch != null)
            {
                currencyList = currencyList.Where(c => c.Title.ToLower().Contains(currencySearch.ToLower())
                || c.Code.ToLower().Contains(currencySearch.ToLower())).ToList();
            }
            if (containerSearch != null)
            {
                containerModeList = containerModeList
                    .Where(c => c.Description.Contains(containerSearch, StringComparison.OrdinalIgnoreCase) ||
                                c.Code.Contains(containerSearch, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }
            //if (!sanitizedMode.IsNullOrEmpty())
            //{
            //    containerModeList = containerModeList
            //        .Where(c => c.Mode.Equals(sanitizedMode.ToUpper(), StringComparison.OrdinalIgnoreCase))
            //        .ToList();
            //}

            var cwCompanies = _nativeOrganizationRepository.GetNativeOrganizationsMetaData(companySearch);
            List<OrganizationMetadata> consignee = new List<OrganizationMetadata>();
            List<OrganizationMetadata> consignor = new List<OrganizationMetadata>();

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

                comp.CountryCode = org.OrgAddressCollection[0].CountryCode.Code ?? string.Empty;
                var countryName = country?.FirstOrDefault(c => c.Country.ToLower() == comp.CountryCode.ToLower())?.Name ?? string.Empty;
                comp.CountryName = countryName;

                comp.PostCode = org.OrgAddressCollection[0].PostCode ?? string.Empty;

                if(cw.NativeOrganizationData.IsConsignor) consignee.Add(comp);
                if(cw.NativeOrganizationData.IsConsignee) consignor.Add(comp);
            }


            var metadata = new
            {
                dropdownData = filteredData,
                countries = country?.Take(5),
                origins = origin.Take(5),
                destinations = destination.Take(5),
                currency = currencyList.Take(5),
                consignee = consignee.Take(5),
                consignor = consignor.Take(5),
                containerModes = containerModeList.Take(5)
            };

            return metadata;
        }

        public Object GetContactOfCompany(string pk)
        {
            var company = _nativeOrganizationRepository.GetNativeOrganization(pk);
            List<ContactMetadata> loglinesBookingAddress = new List<ContactMetadata>();
            CargowiseLibrary.NativeOrganization.NativeOrganizationOrgContact[] contacts = company.NativeOrganizationData.OrgContactCollection;
            if (contacts == null) return null;
            for (var i = 0; i <= contacts.Length - 1; i++)
            {
                ContactMetadata address = new ContactMetadata();
                address.ContactName = contacts[i].ContactName;
                address.ContactEmailAddress = contacts[i].Email;
                address.ContactMobileNumber = contacts[i].Mobile;
                address.ContactPhoneNumber = contacts[i].Phone;

                loglinesBookingAddress.Add(address);
            }
            var metadata = new
            {
                contact = loglinesBookingAddress
            };
            return metadata;
        }

        private List<object> FilterListByMode(List<ItemMode> list, string mode)
        {
            return list.Where(item => item.Modes.Any(m => m.Replace(" ", "").ToLower() == mode.ToLower()))
                       .Select(item => new { item.Item, item.Value })
                       .Cast<object>()
                       .ToList();
        }
        private List<object> FilterList(List<ItemMode> list)
        {
            return list.Select(item => new { item.Item, item.Value })
                       .Cast<object>()
                       .ToList();
        }

        public async Task<Dictionary<string, int>> GetStatusCounts(CurrentStaff staff, DashboardFilterDto dashboardFilter)
        {
            return await _bookingShipmentsRepository.GetStatusCounts(staff,dashboardFilter);
        }
        public async Task<object> GetMilestoneStatusCounts(CurrentStaff staff, DashboardFilterDto dashboardFilter)
        {
            return await _bookingShipmentsRepository.GetMilestoneStatusCounts(staff, dashboardFilter);
        }

        private string GetCellValue(Cell cell, WorkbookPart workbookPart)
        {
            string value = cell.CellValue?.InnerText;
            if (cell.DataType != null && cell.DataType.Value == CellValues.SharedString)
            {
                return workbookPart.SharedStringTablePart.SharedStringTable.ChildElements[Int32.Parse(value)].InnerText;
            }
            return value;
        }
    }
}
