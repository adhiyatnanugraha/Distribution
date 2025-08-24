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
using Microsoft.IdentityModel.Tokens;
using LogisticalApi.Helpers;
using LogisticalApi.Dtos;
using LogisticalApi.Dtos.LastMilestone;
using Renci.SshNet.Common;
using Renci.SshNet;
using System.Xml;
using LogisticalApi.Services.Universal;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using LogisticalApi.Models.Staff;
using LogisticalApi.Dtos.BookingData;
using System.Diagnostics;
using System.Linq;
using LogisticalApi.Services.Interface.INative;
using LogisticalApi.Models.LoglinesPreview;
using LogisticalApi.Services.Interface.IUniversal;
using System.Security.Cryptography;

namespace LogisticalApi.Services
{
    public class VendorBookingService : IVendorBookingService
    {
        private readonly AppSettings _appSettings;
        private readonly IMainService _mainService;
        private readonly IMDbNativeUnlocoRepository _unloco;
        private readonly SftpInboundSettings _sftpInboundSettings;
        private readonly IMDbVendorBookingRepository _vendorBookingRepository;
        private readonly IMDbShipInstructionRepository _shipInstructionRepository;
        private readonly IMDbBookingFormOptionsRepository _bookingFormOptionsRepository;
        private readonly IMDbNativeOrganizationRepository _nativeOrganizationRepository;
        private readonly IMDbNativeCompanyRepository _nativeCompanyRepository;
        private static readonly string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Asset");
        private readonly IMDbNativeStaffRepository _staffRepository;
        private readonly INativeCountryService _nativeCountryService;
        private readonly IUniversalDocumentRequestService _universalDocumentRequestService;
        private readonly SftpHelper _sftpHelper;
        private readonly CurrentStaffHelper _currentStaffHelper;
        private readonly ILogger<VendorBookingService> _logger;
        public VendorBookingService(
            IOptions<AppSettings> appSettings,
            IMainService mainService,
            IMDbNativeUnlocoRepository unloco,
            IOptions<SftpInboundSettings> sftpInboundSettings,
            IMDbVendorBookingRepository vendorBookingRepository,
            IMDbShipInstructionRepository shipInstructionRepository,
            IMDbBookingFormOptionsRepository bookingFormOptionsRepository,
            IMDbNativeOrganizationRepository mDbNativeOrganizationRepository,
            IMDbNativeCompanyRepository nativeCompanyRepository,
            IMDbNativeStaffRepository mDbNativeStaffRepository,
            INativeCountryService nativeCountryService,
            IUniversalDocumentRequestService universalDocumentRequestService,
            CurrentStaffHelper currentStaffHelper,
            SftpHelper sftpHelper,
            ILogger<VendorBookingService> logger
            )
        {
            _appSettings = appSettings.Value;
            _mainService = mainService;
            _unloco = unloco;
            _vendorBookingRepository = vendorBookingRepository;
            _shipInstructionRepository = shipInstructionRepository;
            _bookingFormOptionsRepository = bookingFormOptionsRepository;
            _nativeOrganizationRepository = mDbNativeOrganizationRepository;
            _staffRepository = mDbNativeStaffRepository;
            _nativeCompanyRepository = nativeCompanyRepository;
            _nativeCountryService = nativeCountryService;
            _sftpInboundSettings = sftpInboundSettings.Value;
            _universalDocumentRequestService = universalDocumentRequestService;
            _currentStaffHelper = currentStaffHelper;
            _logger = logger;
            _sftpHelper = sftpHelper;
        }
        public async Task<IEnumerable<VendorBooking>> GetVendorBookings(CurrentStaff staff, PaginationFilterDto validFilter, BookingFilterDto? bookingFilter)
        {
            var shipments = await _vendorBookingRepository.GetVendorBooking(staff, validFilter, bookingFilter);
            List<VendorBooking> bookings = new List<VendorBooking>();
            foreach (var shipment in shipments)
            {

                var ship = shipment.UniversalShipmentData.Shipment;
                VendorBooking booking = new VendorBooking();
                booking.BookingNo = shipment.DataSourceBookingKey;
                if (booking.BookingNo == null || booking.BookingNo == string.Empty) continue;

                booking.SubmitedDate = shipment.CreatedAt.ToString("dd/MM/yyyy");
                booking.Status = shipment.VendorField.Status.ToString();
                booking.GoodsDescription = String.Empty;
                if (ship.NoteCollection != null && ship.NoteCollection.Note != null)
                {
                    booking.GoodsDescription = ship.NoteCollection.Note
                        .FirstOrDefault(note => note.Description == "Detailed Goods Description")?.NoteText ?? string.Empty;
                }
                booking.ShippersRef = ship.AgentsReference ?? ship.BookingConfirmationReference;
                booking.OriginPort = ship.PortOfOrigin?.Code ?? string.Empty + " - " + ship.PortOfOrigin?.Name ?? string.Empty;
                booking.DestinationPort = ship.PortOfDestination?.Code ?? string.Empty + " - " + ship.PortOfDestination?.Name ?? string.Empty;
                booking.Packs = ship.OuterPacks;
                booking.WeightMeasureKG = ship.TotalWeight.ToString() + " " + ship.TotalWeightUnit?.Code ?? string.Empty;
                booking.VolumeMeasureM3 = ship.TotalVolume.ToString() + " " + ship.TotalVolumeUnit?.Code ?? string.Empty;
                booking.MasterBill = ship.WayBillNumber;
                booking.LoadPortArrivalConsol = ship.PortOfOrigin?.Code ?? string.Empty + " - " + ship.PortOfOrigin?.Name ?? string.Empty;
                booking.DischargePortArrivalConsol = ship.PortOfDischarge?.Code ?? string.Empty + " - " + ship.PortOfDischarge?.Name ?? string.Empty;
                booking.TransportModeCode = ship.TransportMode?.Code ?? string.Empty;
                booking.TransportModeDescription = ship.TransportMode?.Description ?? string.Empty;
                booking.ConsignorName = ship.OrganizationAddressCollection?.FirstOrDefault(oa => oa.AddressType == "ConsignorDocumentaryAddress")?.CompanyName ?? string.Empty;
                booking.ConsigneeName = ship.OrganizationAddressCollection?.FirstOrDefault(oa => oa.AddressType == "ConsigneeDocumentaryAddress")?.CompanyName ?? string.Empty;
                booking.NotifyParties = ship.OrganizationAddressCollection?.FirstOrDefault(oa => oa.AddressType == "NotifyParty")?.CompanyName ?? string.Empty;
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

        public VendorBookingDetails GetVendorBooking(string bookingNo)
        {
            VendorBookingDetails booking = new VendorBookingDetails();

            var shipment = _vendorBookingRepository.GetVendorBookingByDataSourceKey(bookingNo);

            if (shipment == null)
            {
                return new VendorBookingDetails();
            }

            var ship = shipment.UniversalShipmentData.Shipment;

            VendorBookingDetailsOrigin origin = new VendorBookingDetailsOrigin();
            var consignorAddress = ship.OrganizationAddressCollection?
                .FirstOrDefault(s => s.AddressType == "ConsignorPickupDeliveryAddress");
            CodeDescriptionPair portOrigin = new CodeDescriptionPair()
            {
                Code = ship.PortOfOrigin?.Code ?? consignorAddress?.Port?.Code ?? string.Empty,
                Description = ship.PortOfOrigin?.Name ?? consignorAddress?.Port?.Name ?? string.Empty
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

            VendorBookingDetailsDestination destination = new VendorBookingDetailsDestination();
            var consigneeAddress = ship.OrganizationAddressCollection?
                .FirstOrDefault(s => s.AddressType == "ConsigneePickupDeliveryAddress");

            CodeDescriptionPair destinationPort = new CodeDescriptionPair()
            {
                Code = ship.PortOfDestination?.Code ?? consigneeAddress?.Port?.Code ?? string.Empty,
                Description = ship.PortOfDestination?.Name ?? consigneeAddress?.Port?.Name ?? string.Empty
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

            VendorBookingDetailsLoading loading = new VendorBookingDetailsLoading();
            CodeDescriptionPair portLoading = new CodeDescriptionPair()
            {
                Code = ship.PortOfLoading?.Code ?? ship.OrganizationAddressCollection
                .FirstOrDefault(s => s.AddressType == "ConsignorPickupDeliveryAddress")?.Port?.Code ?? string.Empty,
                Description = ship.PortOfLoading?.Name ?? ship.OrganizationAddressCollection.FirstOrDefault(s => s.AddressType == "ConsignorPickupDeliveryAddress")?
                .Port?.Name ?? string.Empty
            };
            loading.LoadingPort = portLoading;
            CodeDescriptionPair LoadingEquipmentNeeded = new CodeDescriptionPair()
            {
                Code = ship.LocalProcessing?.FCLPickupEquipmentNeeded?.Code ?? string.Empty,
                Description = ship.LocalProcessing?.FCLPickupEquipmentNeeded?.Description ?? string.Empty
            };
            loading.LoadingEquipmentNeeded = pickupEquipmentNeeded;
            loading.EstimatedLoading = ship.LocalProcessing?.EstimatedPickup ?? string.Empty;
            loading.LoadingRequiredBy = ship.LocalProcessing?.PickupRequiredBy ?? string.Empty;

            booking.DetailsLoading = loading;

            VendorBookingDetailsDischarge discharge = new VendorBookingDetailsDischarge();
            CodeDescriptionPair portDischarge = new CodeDescriptionPair()
            {
                Code = ship.PortOfDischarge?.Code ?? ship.OrganizationAddressCollection
                .FirstOrDefault(s => s.AddressType == "ConsigneePickupDeliveryAddress")?.Port?.Code ?? string.Empty,
                Description = ship.PortOfDischarge?.Name ?? ship.OrganizationAddressCollection.FirstOrDefault(s => s.AddressType == "ConsigneePickupDeliveryAddress")?
                .Port?.Name ?? string.Empty
            };
            discharge.DischargePort = portDischarge;
            CodeDescriptionPair DischargeEquipmentNeeded = new CodeDescriptionPair()
            {
                Code = ship.LocalProcessing?.FCLDeliveryEquipmentNeeded?.Code ?? string.Empty,
                Description = ship.LocalProcessing?.FCLDeliveryEquipmentNeeded?.Description ?? string.Empty
            };
            discharge.DischargeEquipmentNeeded = pickupEquipmentNeeded;
            discharge.EstimatedDischarge = ship.LocalProcessing?.EstimatedDelivery ?? string.Empty;
            discharge.DischargeRequiredBy = ship.LocalProcessing?.DeliveryRequiredBy ?? string.Empty;

            booking.DetailsDischarge = discharge;

            List<VendorBookingDetailsShipmentDetails> shipmentDetails = new List<VendorBookingDetailsShipmentDetails>();
            VendorBookingDetailsShipmentDetails shipmentDetail = new VendorBookingDetailsShipmentDetails();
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
            shipmentDetail.Packs = ship.OuterPacks;
            shipmentDetail.OuterPacksUnitCode = ship.OuterPacksPackageType?.Code ?? string.Empty;
            shipmentDetail.OuterPacksUnitDescription = ship.OuterPacksPackageType?.Description ?? string.Empty;
            shipmentDetail.WeightMeasure = ship.TotalWeight.ToString();
            shipmentDetail.WeightMeasureUnit = ship.TotalWeightUnit?.Code ?? string.Empty;
            shipmentDetail.VolumeMeasure = ship.TotalVolume.ToString();
            shipmentDetail.VolumeMeasureUnit = ship.TotalVolumeUnit?.Code ?? string.Empty;

            string MarksAndNumbers = string.Empty;
            if (ship.NoteCollection != null && ship.NoteCollection.Note != null)
            {
                MarksAndNumbers = ship.NoteCollection.Note
                    .FirstOrDefault(note => note.Description == "Marks & Numbers")?.NoteText ?? string.Empty;
            }
            shipmentDetail.MarksAndNumbers = MarksAndNumbers;

            shipmentDetail.ChargeableMeasure = ship.ActualChargeable;
            shipmentDetail.SubmitedDate = shipment.CreatedAt.ToString("dd/MM/yyyy");

            shipmentDetail.OrderReferences = ship.LocalProcessing?.OrderNumberCollection?
                .Where(order => order?.OrderReference != null)
                .Select(order => order.OrderReference.ToString())
                .ToList() ?? new List<string>(); ;

            shipmentDetails.Add(shipmentDetail);

            booking.ShipmentDetails = shipmentDetails;

            List<CargowiseBookingShipment> shipmentsList = new List<CargowiseBookingShipment>();

            VendorBookingDetailsCharges detailsCharges = new VendorBookingDetailsCharges();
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

            List<VendorBookingDetailsContainers> detailsContainers = new List<VendorBookingDetailsContainers>();
            if (ship.ContainerCollection != null)
            {
                foreach (var cont in ship.ContainerCollection.Container)
                {
                    VendorBookingDetailsContainers container = new VendorBookingDetailsContainers();
                    container.ContainerCount = cont.ContainerCount;
                    container.ContainerTypeCode = cont.ContainerType?.Code ?? string.Empty;
                    container.ContainerTypeDescription = cont.ContainerType?.Description ?? string.Empty;
                    container.TextSpotRateAutoratingMode = ship.AWBServiceLevel?.Code ?? string.Empty;
                    container.ContainerNumber = cont.ContainerNumber;
                    detailsContainers.Add(container);
                }
            }

            booking.DetailsContainers = detailsContainers;

            List<VendorBookingDetailsPacklines> detailsPacklines = new List<VendorBookingDetailsPacklines>();
            if (ship.PackingLineCollection.PackingLine != null)
            {
                foreach (var pack in ship.PackingLineCollection.PackingLine)
                {
                    VendorBookingDetailsPacklines packline = new VendorBookingDetailsPacklines();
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
                        Qty = pack?.Length.ToString() ?? string.Empty,
                        UnitCode = pack?.LengthUnit?.Code ?? string.Empty,
                        UnitDescription = pack?.LengthUnit?.Description ?? string.Empty
                    };
                    packline.UnitDimension = unitDemension;

                    Measure volumeMeasure = new Measure()
                    {
                        Qty = pack.Volume.ToString(),
                        UnitCode = pack.VolumeUnit?.Code ?? string.Empty,
                        UnitDescription = pack.VolumeUnit?.Description ?? string.Empty
                    };
                    packline.VolumeMeasure = volumeMeasure;
                    packline.MarksAndNumbers = pack.MarksAndNos?.ToString() ?? string.Empty;
                    packline.PackageTypeCode = pack.PackType?.Code.ToString() ?? string.Empty;
                    packline.PackageTypeDescription = pack.PackType?.Description.ToString() ?? string.Empty;
                    packline.HarmonisedCode = pack.HarmonisedCode.ToString() ?? string.Empty;
                    packline.NumericLinePrice = pack.LinePrice;
                    packline.PriceLineCurrency = pack.LinePriceCurrency;
                    packline.Commodity = pack.Commodity ?? new Commodity();

                    detailsPacklines.Add(packline);
                }
            }

            booking.DetailsPacklines = detailsPacklines;

            var consignorPickup = new VendorBookingAddress();
            var consignorPickupOrg = ship.OrganizationAddressCollection?
                .FirstOrDefault(o => o.AddressType.Equals("ConsignorPickupDeliveryAddress", StringComparison.OrdinalIgnoreCase));
            if (consignorPickupOrg != null)
            {
                consignorPickup.Company = consignorPickupOrg.CompanyName;
                consignorPickup.Address1 = consignorPickupOrg.Address1;
                consignorPickup.Address2 = consignorPickupOrg.Address2;
                consignorPickup.AddressType = consignorPickupOrg.AddressType;
                consignorPickup.City = consignorPickupOrg.City;
                consignorPickup.State = consignorPickupOrg.State;
                consignorPickup.PostCode = consignorPickupOrg.Postcode;
                consignorPickup.CountryName = consignorPickupOrg.Country?.Name;
                consignorPickup.CountryCode = consignorPickupOrg.Country?.Code;
                consignorPickup.ContactName = consignorPickupOrg.Contact;
                consignorPickup.ContactPhoneNumber = consignorPickupOrg.Phone;
                consignorPickup.ContactMobileNumber = consignorPickupOrg.Mobile;
                consignorPickup.ContactEmailAddress = consignorPickupOrg.Email;
                consignorPickup.Unloco = consignorPickupOrg.Port;
                consignorPickup.EoriNumber = consignorPickupOrg.RegistrationNumberCollection?
                    .FirstOrDefault(n => n?.Type?.Code?.Equals("eor", StringComparison.OrdinalIgnoreCase) == true)?.Value ?? string.Empty;

            }

            var consignorDoc = new VendorBookingAddress();
            var consignorDocOrg = ship.OrganizationAddressCollection?
                .FirstOrDefault(o => o.AddressType.Equals("ConsignorDocumentaryAddress", StringComparison.OrdinalIgnoreCase));
            if (consignorDocOrg != null)
            {
                consignorDoc.Company = consignorDocOrg.CompanyName;
                consignorDoc.Address1 = consignorDocOrg.Address1;
                consignorDoc.Address2 = consignorDocOrg.Address2;
                consignorDoc.AddressType = consignorDocOrg.AddressType;
                consignorDoc.City = consignorDocOrg.City;
                consignorDoc.State = consignorDocOrg.State;
                consignorDoc.PostCode = consignorDocOrg.Postcode;
                consignorDoc.CountryName = consignorDocOrg.Country?.Name;
                consignorDoc.CountryCode = consignorDocOrg.Country?.Code;
                consignorDoc.ContactName = consignorDocOrg.Contact;
                consignorDoc.ContactPhoneNumber = consignorDocOrg.Phone;
                consignorDoc.ContactMobileNumber = consignorDocOrg.Mobile;
                consignorDoc.ContactEmailAddress = consignorDocOrg.Email;
                consignorDoc.Unloco = consignorDocOrg.Port;
                consignorDoc.EoriNumber = consignorDocOrg.RegistrationNumberCollection?
                    .FirstOrDefault(n => n?.Type?.Code?.Equals("eor", StringComparison.OrdinalIgnoreCase) == true)?.Value ?? string.Empty;
            }

            var consigneePickup = new VendorBookingAddress();
            var consigneePickupOrg = ship.OrganizationAddressCollection?
                .FirstOrDefault(o => o.AddressType.Equals("ConsigneePickupDeliveryAddress", StringComparison.OrdinalIgnoreCase));
            if (consigneePickupOrg != null)
            {
                consigneePickup.Company = consigneePickupOrg.CompanyName;
                consigneePickup.Address1 = consigneePickupOrg.Address1;
                consigneePickup.Address2 = consigneePickupOrg.Address2;
                consigneePickup.AddressType = consigneePickupOrg.AddressType;
                consigneePickup.City = consigneePickupOrg.City;
                consigneePickup.State = consigneePickupOrg.State;
                consigneePickup.PostCode = consigneePickupOrg.Postcode;
                consigneePickup.CountryName = consigneePickupOrg.Country?.Name;
                consigneePickup.CountryCode = consigneePickupOrg.Country?.Code;
                consigneePickup.ContactName = consigneePickupOrg.Contact;
                consigneePickup.ContactPhoneNumber = consigneePickupOrg.Phone;
                consigneePickup.ContactMobileNumber = consigneePickupOrg.Mobile;
                consigneePickup.ContactEmailAddress = consigneePickupOrg.Email;
                consigneePickup.Unloco = consigneePickupOrg.Port;
                consigneePickup.EoriNumber = consigneePickupOrg.RegistrationNumberCollection?
                    .FirstOrDefault(n => n?.Type?.Code?.Equals("eor", StringComparison.OrdinalIgnoreCase) == true)?.Value ?? string.Empty;
            }

            var consigneeDoc = new VendorBookingAddress();
            var consigneeDocOrg = ship.OrganizationAddressCollection?
                .FirstOrDefault(o => o.AddressType.Equals("ConsigneeDocumentaryAddress", StringComparison.OrdinalIgnoreCase));
            if (consigneeDocOrg != null)
            {
                consigneeDoc.Company = consigneeDocOrg.CompanyName;
                consigneeDoc.Address1 = consigneeDocOrg.Address1;
                consigneeDoc.Address2 = consigneeDocOrg.Address2;
                consigneeDoc.AddressType = consigneeDocOrg.AddressType;
                consigneeDoc.City = consigneeDocOrg.City;
                consigneeDoc.State = consigneeDocOrg.State;
                consigneeDoc.PostCode = consigneeDocOrg.Postcode;
                consigneeDoc.CountryName = consigneeDocOrg.Country?.Name;
                consigneeDoc.CountryCode = consigneeDocOrg.Country?.Code;
                consigneeDoc.ContactName = consigneeDocOrg.Contact;
                consigneeDoc.ContactPhoneNumber = consigneeDocOrg.Phone;
                consigneeDoc.ContactMobileNumber = consigneeDocOrg.Mobile;
                consigneeDoc.ContactEmailAddress = consigneeDocOrg.Email;
                consigneeDoc.Unloco = consigneeDocOrg.Port;
                consigneeDoc.EoriNumber = consigneeDocOrg.RegistrationNumberCollection?
                    .FirstOrDefault(n => n?.Type?.Code?.Equals("eor", StringComparison.OrdinalIgnoreCase) == true)?.Value ?? string.Empty;
            }

            var notifyParty = new VendorBookingAddress();
            var notifyPartyOrg = ship.OrganizationAddressCollection?
                .FirstOrDefault(o => o.AddressType.Equals("NotifyParty", StringComparison.OrdinalIgnoreCase));
            if (notifyPartyOrg != null)
            {
                notifyParty.Company = notifyPartyOrg.CompanyName;
                notifyParty.Address1 = notifyPartyOrg.Address1;
                notifyParty.Address2 = notifyPartyOrg.Address2;
                notifyParty.AddressType = notifyPartyOrg.AddressType;
                notifyParty.City = notifyPartyOrg.City;
                notifyParty.State = notifyPartyOrg.State;
                notifyParty.PostCode = notifyPartyOrg.Postcode;
                notifyParty.CountryName = notifyPartyOrg.Country?.Name;
                notifyParty.CountryCode = notifyPartyOrg.Country?.Code;
                notifyParty.ContactName = notifyPartyOrg.Contact;
                notifyParty.ContactPhoneNumber = notifyPartyOrg.Phone;
                notifyParty.ContactMobileNumber = notifyPartyOrg.Mobile;
                notifyParty.ContactEmailAddress = notifyPartyOrg.Email;
                notifyParty.Unloco = notifyPartyOrg.Port;
                notifyParty.EoriNumber = notifyPartyOrg.RegistrationNumberCollection?
                    .FirstOrDefault(n => n?.Type?.Code?.Equals("eor", StringComparison.OrdinalIgnoreCase) == true)?.Value ?? string.Empty;
            }

            var relatedParties = new VendorBookingDetailsRelatedParties
            {
                ConsigneePickupAddress = consigneePickup,
                ConsigneeDocumentaryAddress = consigneeDoc,
                ConsignorPickupAddress = consignorPickup,
                ConsignorDocumentaryAddress = consignorDoc,
                NotifyPartiesAddress = notifyParty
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

            booking.VendorField = shipment.VendorField;

            return booking;
        }


        public object RequestBookingFromCW(List<string> bookingList, string? cwCompanyCode = null, VendorField vendorField = null)
        {
            object bookingCollection;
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
                foreach (string book in bookingList)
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

                                        bookNo = universalShipmentData.Shipment.DataContext?.DataSourceCollection?.FirstOrDefault(s => s.Type == "ForwardingBooking")?.Key;

                                        if (bookNo != null)
                                        {
                                            var existingBooking = _vendorBookingRepository.GetVendorBookingByBookNo(bookNo);

                                            if (existingBooking != null)
                                            {
                                                existingBooking.UniversalShipmentData = universalShipmentData;
                                                existingBooking.DataSourceBookingKey = bookNo;
                                                _vendorBookingRepository.UpdateVendorBooking(existingBooking);
                                            }
                                            else
                                            {
                                                // Check who create the file, system (which shouldn't be possible) or someone who logged in.
                                                var staff = _currentStaffHelper.GetCurrentUser();

                                                if (staff == null) _logger.LogWarning($"Unknown user has created a booking, with key: {bookNo}. Please review it to see whether it's intended.");

                                                var newShipment = new CargowiseBookingShipment
                                                {
                                                    Id = Guid.NewGuid(),
                                                    UniversalShipmentData = universalShipmentData,
                                                    VendorField = vendorField,
                                                    DataSourceBookingKey = bookNo,
                                                    CreatedAt = DateTime.Now,
                                                    UpdatedAt = DateTime.Now,
                                                    CreatedBy = staff?.Id ?? Guid.Empty,
                                                    UpdatedBy = staff?.Id ?? Guid.Empty
                                                };
                                                _vendorBookingRepository.CreateVendorBooking(newShipment);
                                            }

                                            _logger.LogInformation($"Successfully saved data for Booking NO {bookNo}");
                                        }
                                    }
                                }
                                else
                                {
                                    bookingErrList = _sftpHelper.HandleFileErrorLocal("Booking", ftpInboundDir, totalStopwatch.ElapsedMilliseconds, bookCount, bookingErrList, "XML is not type of Vendor Booking", xmlContent, null, book);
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
                                    var existingBooking = _vendorBookingRepository.GetVendorBookingByDataSourceKey(bookNo);

                                    if (existingBooking != null)
                                    {
                                        existingBooking.UniversalShipmentData = universalShipmentData;
                                        UpdateVendorBooking(existingBooking);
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
                                        _vendorBookingRepository.CreateVendorBooking(newShipment);
                                    }

                                    Console.WriteLine($"Successfully saved data for Booking No {bookNo}");
                                    _logger.LogInformation($"Successfully saved data for Booking No {bookNo}");
                                }
                            }
                        }
                        else
                        {
                            reader.Dispose();
                            bookingErrList = _sftpHelper.HandleFileError(sftpClient, ftpInboundDir, bookingErrList, "File is not type of Vendor Booking", null, fileInfo, null);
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

        public async Task<object> CreateVendorBooking(VendorBookingCreate book, Guid user)
        {
            try
            {
                var staff = _staffRepository.GetNativeStaff(user);
                var userOrg = staff.BranchActive;

                CargowiseBookingShipment booking = BookingMapping(book, staff);
                booking.VendorField.Status = BookingStatus.SIRequired;

                if (!string.IsNullOrWhiteSpace(book.VendorBookingCreateBookingDetails?.ShippersRef))
                {
                    // Check whether there's existing Shipper Ref
                    CargowiseBookingShipment shipperRefBooking = await _vendorBookingRepository.GetVendorBookingByShipperRef(booking.UniversalShipmentData.Shipment.BookingConfirmationReference);

                    /*
                     * Case 1: DRAFT, then SUBMIT. Check whether there is a Shipper Ref where BOOKING STATUS is not DRAFT.
                     * Case 2: SUBMIT WITHOUT DRAFT. Check whether there is a Shipper Ref where BOOKING STATUS is not DRAFT.
                     */
                    if (shipperRefBooking != null && shipperRefBooking.VendorField.Status != BookingStatus.Draft)
                    {
                        throw new InvalidOperationException("There is existing Shipper Reference booking. Please try again.");
                    }
                }

                // Upload to CargoWise
                dynamic result = UploadToCargowise(booking.UniversalShipmentData, booking.VendorField);

                // Convert to SI immediately
                var keyProp = result.GetType().GetProperty("Key");

                if (keyProp != null)
                {
                    var keyValue = keyProp.GetValue(result);
                    if (keyValue != null)
                    {
                        // Remove old draft
                        if (!String.IsNullOrEmpty(book?.DraftNo))
                        {
                            _universalDocumentRequestService.MoveEDocsToCargowise(book?.DraftNo, result.Key);
                            _vendorBookingRepository.DeleteDraftByBookNo(book.DraftNo);
                        }

                        // Use keyValue
                        ConvertToSI(keyValue);
                    }
                } else
                {
                    throw new Exception("Unable to save to CargoWise. Please contact your system administrator.");
                }

                return result;
            }
            catch (InvalidOperationException ex)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                throw new Exception($"Error: {ex.Message}");
            }

        }
        public object SubmitDraftVendorBooking(string draftNo, Guid user)
        {
            try
            {
                var staff = _staffRepository.GetNativeStaff(user);

                var userOrg = staff.BranchActive;

                var nativeCompany = _nativeCompanyRepository.GetNativeCompanyByOrganizationCode(userOrg);

                string companyCode = nativeCompany.NativeCompanyData.Code;
                string countryCode = nativeCompany.NativeCompanyData.CountryCode.Code;
                string branchCode = nativeCompany.NativeCompanyData.GlbBranchCollection
                                        .FirstOrDefault(branch => branch.OrgProxy.Code == userOrg)?.Code
                    ?? throw new InvalidOperationException($"No branch found for org code '{userOrg}'. Please contact your system administrator.");

                var nativeCountry = _nativeCountryService.GetNativeCountry(countryCode);
                if (nativeCountry == null)
                    nativeCountry = _nativeCountryService.GenerateCountryData(countryCode);
                CargowiseBookingShipment draft = _vendorBookingRepository.GetVendorBookingByBookNo(draftNo);
                Milestone milestone = new Milestone()
                {
                    EventCode = "BKD",
                    Description = "Booked",
                    Sequence = 1,
                    ActualDate = DateTime.UtcNow.ToString("yyyy-MM-dd'T'HH:mm:ss.ff")
                };
                Milestone[] milestoneCollection = new Milestone[1];
                milestoneCollection[0] = milestone;
                draft.UniversalShipmentData.Shipment.MilestoneCollection = milestoneCollection;
                dynamic result = UploadToCargowise(draft.UniversalShipmentData, draft.VendorField);
                _vendorBookingRepository.DeleteVendorBooking(draftNo);
                // Get new job key, then move edocs
                _universalDocumentRequestService.MoveEDocsToCargowise(draftNo, result.Key);

                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                return "Error:" + ex.ToString();
            }
        }
        public async Task<CargowiseBookingShipment> DraftVendorBooking(VendorBookingCreate book, Guid user)
        {
            try
            {
                var staff = _staffRepository.GetNativeStaff(user);

                CargowiseBookingShipment booking = BookingMapping(book, staff);

                CargowiseBookingShipment existingDraft = null;

                if (!string.IsNullOrEmpty(book.DraftNo))
                {
                    existingDraft = _vendorBookingRepository.GetVendorBookingByDataSourceKey(book.DraftNo);
                }

                if (existingDraft != null && existingDraft.DataSourceBookingKey.StartsWith("D-"))
                {
                    existingDraft.UniversalShipmentData = booking.UniversalShipmentData;
                    existingDraft.VendorField = new VendorField
                    {
                        EmailByBranch = book.EmailByBranch ?? string.Empty,
                        WoodenPackage = book.VendorBookingCreateBookingDetails.WoodenPackage,
                        DangerousGoods = book.VendorBookingCreateBookingDetails.DangerousGoods?.ToString() ?? string.Empty,
                        Battery = book.VendorBookingCreateBookingDetails.Battery,
                        Status = BookingStatus.Draft,
                        BranchCode = book?.VendorBookingCreateBookingDetails?.BranchCode ?? String.Empty,
                        BranchName = BranchLookup.GetBranchName(book?.VendorBookingCreateBookingDetails?.BranchCode ?? String.Empty)
                    };
                    existingDraft.UpdatedAt = DateTime.Now;
                    existingDraft.UpdatedBy = staff?.Id ?? Guid.Empty;

                    _vendorBookingRepository.UpdateVendorBooking(existingDraft);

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
                    string newDraftNo = await _vendorBookingRepository.GetVendorBookingDraftPrefixAsync(draftNo);
                    Milestone milestone = new Milestone()
                    {
                        EventCode = "DFT",
                        Description = "Draft"
                    };
                    Milestone[] milestoneCollection = new Milestone[1];
                    milestoneCollection[0] = milestone;
                    booking.UniversalShipmentData.Shipment.MilestoneCollection = milestoneCollection;
                    CargowiseBookingShipment newDraft = new CargowiseBookingShipment();
                    booking.VendorField = new VendorField
                    {
                        EmailByBranch = book.EmailByBranch ?? string.Empty,
                        WoodenPackage = book.VendorBookingCreateBookingDetails.WoodenPackage,
                        DangerousGoods = book.VendorBookingCreateBookingDetails.DangerousGoods?.ToString() ?? string.Empty,
                        Battery = book.VendorBookingCreateBookingDetails.Battery,
                        BranchCode = book?.VendorBookingCreateBookingDetails?.BranchCode ?? String.Empty,
                        BranchName = BranchLookup.GetBranchName(book?.VendorBookingCreateBookingDetails?.BranchCode ?? String.Empty)
                    };
                    if (newDraftNo != null)
                    {
                        // Check who create the file, system (which shouldn't be possible) or someone who logged in.
                        if (staff == null) _logger.LogWarning($"Unknown user has created a booking, with key: {newDraftNo}. Please review it to see whether it's intended.");

                        newDraft = new CargowiseBookingShipment
                        {
                            Id = Guid.NewGuid(),
                            UniversalShipmentData = booking.UniversalShipmentData,
                            VendorField = booking.VendorField,
                            DataSourceBookingKey = newDraftNo,
                            CreatedAt = DateTime.Now,
                            UpdatedAt = DateTime.Now,
                            CreatedBy = staff?.Id ?? Guid.Empty,
                            UpdatedBy = staff?.Id ?? Guid.Empty
                        };
                        _vendorBookingRepository.CreateVendorBooking(newDraft);

                        _logger.LogInformation($"Successfully saved draft for Draft NO {newDraft}");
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
        public bool UpdateBookingMilestone(Guid user, string bookingNo, string eventCode, string description)
        {
            try
            {
                var staff = _staffRepository.GetNativeStaff(user);

                var userOrg = staff.BranchActive;
                var nativeCompany = _nativeCompanyRepository.GetNativeCompanyByOrganizationCode(userOrg);
                string companyCode = nativeCompany.NativeCompanyData.Code;

                CargowiseBookingShipment booking = _vendorBookingRepository.GetVendorBookingByBookNo(bookingNo);
                if (booking == null)
                {
                    return false;
                }

                // Buat milestone baru
                Milestone milestone = new Milestone()
                {
                    EventCode = "EDT",
                    Description = "Edited a record",
                    Sequence = GetNextMilestoneSequence(booking.UniversalShipmentData.Shipment.MilestoneCollection),
                    ActualDate = DateTime.UtcNow.ToString("yyyy-MM-dd'T'HH:mm:ss.ff")
                };
                Milestone[] milestoneCollection = new Milestone[1];
                milestoneCollection[0] = milestone;

                // Update ke Cargowise
                dynamic result = UploadToCargowise(booking.UniversalShipmentData, booking.VendorField);

                return result != null && !result.ToString().StartsWith("Error");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error updating milestone for booking {bookingNo}: {ex.Message}");
                return false;
            }
        }

        private int GetNextMilestoneSequence(Milestone[] milestones)
        {
            if (milestones == null || milestones.Length == 0)
                return 1;

            return milestones.Max(m => m.Sequence) + 1;
        }
        static string ExtractMessage(string fullMessage)
        {
            int startIndex = fullMessage.IndexOf("Warning") >= 0 ? fullMessage.IndexOf("Warning") : fullMessage.IndexOf("Error");
            return fullMessage.Substring(startIndex);
        }
        public IEnumerable<CargowiseBookingShipment> UniversalShipmentSearch(string dataSource, string organization, string role)
        {
            return _vendorBookingRepository.VendorBookingSearch(dataSource, organization, role);

        }
        public IEnumerable<CargowiseBookingShipment> UniversalShipmentFilter(List<FilterShipment> filter, string organization, string role)
        {
            return _vendorBookingRepository.VendorBookingFilter(filter, organization, role);

        }
        public IEnumerable<CargowiseBookingShipment> UniversalShipmentFilterSearch(List<FilterShipment> filter, string search, string organization, string role)
        {
            return _vendorBookingRepository.VendorBookingFilterSearch(filter, search, organization, role);

        }
        public CargowiseBookingShipment GetUniversalShipment(string shipmentno)
        {
            return _vendorBookingRepository.GetVendorBookingByJobNo(shipmentno);

        }

        public CargowiseBookingShipment UpdateVendorBooking(CargowiseBookingShipment univ)
        {
            return _vendorBookingRepository.UpdateVendorBooking(univ);
        }
        public VendorBookingDetails UpdateVendorBooking(UpdateBookingDto updateBooking, CurrentStaff currentStaff, bool isDraft)
        {
            CargowiseBookingShipment booking = _vendorBookingRepository.GetVendorBookingByBookNo(updateBooking.BookingDetails.BookingNo);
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
            shipment.BookingConfirmationReference = details.ShipperRef ?? shipment.AgentsReference;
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

            OrganizationAddress shipmentOrgAddress = shipment.OrganizationAddressCollection.FirstOrDefault(o => o.AddressType == "ConsignorPickupDeliveryAddress")!;
            shipmentOrgAddress.CompanyName = relatedParties.ConsignorPickupAddress.CompanyName;
            shipmentOrgAddress.Address1 = relatedParties.ConsignorPickupAddress.Address1;
            shipmentOrgAddress.Address2 = relatedParties.ConsignorPickupAddress.Address2;
            shipmentOrgAddress.City = relatedParties.ConsignorPickupAddress.City;
            if (!string.IsNullOrEmpty(relatedParties.ConsignorPickupAddress.State))
            {
                OrganizationAddressState state = new OrganizationAddressState()
                {
                    Description = relatedParties.ConsignorPickupAddress.State,
                    Value = relatedParties.ConsignorPickupAddress.State
                };
                shipmentOrgAddress.State = state;
            }
            shipmentOrgAddress.Postcode = relatedParties.ConsignorPickupAddress.PostCode;
            Country country = new Country();
            country.Code = relatedParties.ConsignorPickupAddress.Country;
            country.Name = relatedParties.ConsignorPickupAddress.Country;
            shipmentOrgAddress.Contact = relatedParties.ConsignorPickupAddress.Contact;
            shipmentOrgAddress.Phone = relatedParties.ConsignorPickupAddress.Phone;
            shipmentOrgAddress.Fax = relatedParties.ConsignorPickupAddress.Fax;
            shipmentOrgAddress.Email = relatedParties.ConsignorPickupAddress.EmailAddress;
            int addressIndex = shipment.OrganizationAddressCollection
                        .Select((item, i) => new { item, i })
                        .FirstOrDefault(x => x.item.AddressType == "ConsignorPickupDeliveryAddress")?.i ?? -1;
            shipment.OrganizationAddressCollection[addressIndex] = shipmentOrgAddress;

            shipmentOrgAddress = shipment.OrganizationAddressCollection.FirstOrDefault(o => o.AddressType == "ConsignorDocumentaryAddress")!;
            shipmentOrgAddress.CompanyName = relatedParties.ConsignorDocumentaryAddress.CompanyName;
            shipmentOrgAddress.Address1 = relatedParties.ConsignorDocumentaryAddress.Address1;
            shipmentOrgAddress.Address2 = relatedParties.ConsignorDocumentaryAddress.Address2;
            shipmentOrgAddress.City = relatedParties.ConsignorDocumentaryAddress.City;
            if (!string.IsNullOrEmpty(relatedParties.ConsignorDocumentaryAddress.State))
            {
                OrganizationAddressState state = new OrganizationAddressState()
                {
                    Description = relatedParties.ConsignorDocumentaryAddress.State,
                    Value = relatedParties.ConsignorDocumentaryAddress.State
                };
                shipmentOrgAddress.State = state;
            }
            shipmentOrgAddress.Postcode = relatedParties.ConsignorDocumentaryAddress.PostCode;
            country.Code = relatedParties.ConsignorDocumentaryAddress.Country;
            country.Name = relatedParties.ConsignorDocumentaryAddress.Country;
            shipmentOrgAddress.Contact = relatedParties.ConsignorDocumentaryAddress.Contact;
            shipmentOrgAddress.Phone = relatedParties.ConsignorDocumentaryAddress.Phone;
            shipmentOrgAddress.Fax = relatedParties.ConsignorDocumentaryAddress.Fax;
            shipmentOrgAddress.Email = relatedParties.ConsignorDocumentaryAddress.EmailAddress;
            addressIndex = shipment.OrganizationAddressCollection
                        .Select((item, i) => new { item, i })
                        .FirstOrDefault(x => x.item.AddressType == "ConsignorDocumentaryAddress")?.i ?? -1;
            shipment.OrganizationAddressCollection[addressIndex] = shipmentOrgAddress;

            shipmentOrgAddress = shipment.OrganizationAddressCollection.FirstOrDefault(o => o.AddressType == "ConsigneePickupDeliveryAddress")!;
            shipmentOrgAddress.CompanyName = relatedParties.ConsigneeDeliveryAddress.CompanyName;
            shipmentOrgAddress.Address1 = relatedParties.ConsigneeDeliveryAddress.Address1;
            shipmentOrgAddress.Address2 = relatedParties.ConsigneeDeliveryAddress.Address2;
            shipmentOrgAddress.City = relatedParties.ConsigneeDeliveryAddress.City;
            if (!string.IsNullOrEmpty(relatedParties.ConsigneeDeliveryAddress.State))
            {
                OrganizationAddressState state = new OrganizationAddressState()
                {
                    Description = relatedParties.ConsigneeDeliveryAddress.State,
                    Value = relatedParties.ConsigneeDeliveryAddress.State
                };
                shipmentOrgAddress.State = state;
            }
            shipmentOrgAddress.Postcode = relatedParties.ConsigneeDeliveryAddress.PostCode;
            country.Code = relatedParties.ConsigneeDeliveryAddress.Country;
            country.Name = relatedParties.ConsigneeDeliveryAddress.Country;
            shipmentOrgAddress.Contact = relatedParties.ConsigneeDeliveryAddress.Contact;
            shipmentOrgAddress.Phone = relatedParties.ConsigneeDeliveryAddress.Phone;
            shipmentOrgAddress.Fax = relatedParties.ConsigneeDeliveryAddress.Fax;
            shipmentOrgAddress.Email = relatedParties.ConsigneeDeliveryAddress.EmailAddress;
            addressIndex = shipment.OrganizationAddressCollection
                        .Select((item, i) => new { item, i })
                        .FirstOrDefault(x => x.item.AddressType == "ConsigneePickupDeliveryAddress")?.i ?? -1;
            shipment.OrganizationAddressCollection[addressIndex] = shipmentOrgAddress;

            shipmentOrgAddress = shipment.OrganizationAddressCollection.FirstOrDefault(o => o.AddressType == "ConsigneeDocumentaryAddress")!;
            shipmentOrgAddress.CompanyName = relatedParties.ConsigneeDocumentaryAddress.CompanyName;
            shipmentOrgAddress.Address1 = relatedParties.ConsigneeDocumentaryAddress.Address1;
            shipmentOrgAddress.Address2 = relatedParties.ConsigneeDocumentaryAddress.Address2;
            shipmentOrgAddress.City = relatedParties.ConsigneeDocumentaryAddress.City;
            if (!string.IsNullOrEmpty(relatedParties.ConsigneeDocumentaryAddress.State))
            {
                OrganizationAddressState state = new OrganizationAddressState()
                {
                    Description = relatedParties.ConsigneeDocumentaryAddress.State,
                    Value = relatedParties.ConsigneeDocumentaryAddress.State
                };
                shipmentOrgAddress.State = state;
            }
            shipmentOrgAddress.Postcode = relatedParties.ConsigneeDocumentaryAddress.PostCode;
            country.Code = relatedParties.ConsigneeDocumentaryAddress.Country;
            country.Name = relatedParties.ConsigneeDocumentaryAddress.Country;
            shipmentOrgAddress.Contact = relatedParties.ConsigneeDocumentaryAddress.Contact;
            shipmentOrgAddress.Phone = relatedParties.ConsigneeDocumentaryAddress.Phone;
            shipmentOrgAddress.Fax = relatedParties.ConsigneeDocumentaryAddress.Fax;
            shipmentOrgAddress.Email = relatedParties.ConsigneeDocumentaryAddress.EmailAddress;
            addressIndex = shipment.OrganizationAddressCollection
                        .Select((item, i) => new { item, i })
                        .FirstOrDefault(x => x.item.AddressType == "ConsigneeDocumentaryAddress")?.i ?? -1;
            shipment.OrganizationAddressCollection[addressIndex] = shipmentOrgAddress;

            // Add milestones
            Milestone milestone = new Milestone()
            {
                EventCode = "BKD",
                Description = "Booked",
                Sequence = 1,
                ActualDate = DateTime.UtcNow.ToString("yyyy-MM-dd'T'HH:mm:ss.ff")
            };
            Milestone[] milestoneCollection = new Milestone[1];
            milestoneCollection[0] = milestone;
            shipment.MilestoneCollection = milestoneCollection;

            booking.UniversalShipmentData.Shipment = shipment;
            booking.VendorField = new VendorField
            {
                EmailByBranch = updateBooking.BookingDetails.EmailByBranch ?? string.Empty,
                WoodenPackage = updateBooking.BookingDetails.WoodenPackage,
                DangerousGoods = updateBooking.BookingDetails.DangerousGoods,
                Battery = updateBooking.BookingDetails.Battery,
            };
            if (isDraft == false)
            {
                var upload = (dynamic)UploadToCargowise(booking.UniversalShipmentData, booking.VendorField);
                if (upload.Error) throw new Exception(upload.ErrorMsg ?? "Booking failed due to an unknown error.");
            }

            _vendorBookingRepository.UpdateVendorBooking(booking);
            VendorBookingDetails VendorBooking = GetVendorBooking(booking.DataSourceBookingKey);
            return VendorBooking;
        }
        public IEnumerable<CargowiseBookingShipment> UniversalShipmentSearch(FilterBooking dataSource, string organization, string role)
        {
            return _vendorBookingRepository.BookingTest(dataSource, organization, role);
        }

        private object UploadToCargowise(UniversalShipmentData booking, VendorField vendorField)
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
                                    RequestBookingFromCW(new List<string> { key }, booking.Shipment.DataContext.Company.Code, vendorField);
                                else return new { Error = false, Message = messages };
                                return new { Key = key, Error = false, Message = messages };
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
        public async Task<int> GetTotalVendorBookingNumber(CurrentStaff staff, PaginationFilterDto? filter)
        {
            return await _vendorBookingRepository.GetTotalVendorBookingNumber(staff, filter);
        }


        public Object GetCreateBookingMetadata(string? mode, string? countrySearch, string? originSearch, string? destinationSearch, string? currencySearch, string? companySearch, string? containerSearch)
        {
            // Get Dropdown Data
            var dropdownFile = Path.Combine(filePath, "BookingShipmentDropdown.json");
            var json = System.IO.File.ReadAllText(dropdownFile);
            var dropdownData = JsonConvert.DeserializeObject<VendorBookingCreateDropdown>(json);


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
                INCOterm = FilterListByMode(dropdownData.INCOterm, sanitizedMode),
                Commodity = FilterListByMode(dropdownData.Commodity, sanitizedMode),
                PaymentTerm = FilterListByMode(dropdownData.PaymentTerm, sanitizedMode)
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
            List<OrganizationMetadata> notifyParty = new List<OrganizationMetadata>();
            List<OrganizationMetadata> consigneePickupDeliveryAddress = new List<OrganizationMetadata>();
            List<OrganizationMetadata> consignorPickupDeliveryAddress = new List<OrganizationMetadata>();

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
                comp.EoriNumber = org.OrgCusCodeCollection?
                        .FirstOrDefault(number => number?.CodeType?.ToString().ToLower() == "eor")?
                        .CustomsRegNo ?? string.Empty;
                comp.Unloco = new CargowiseLibrary.NativeOrganization.UNLOCO
                {
                    Code = org.ClosestPort.Code,
                    Name = string.Empty
                };

                OrganizationMetadata CreateMetadata(string addressType) => new OrganizationMetadata
                {
                    Id = org.PK,
                    Address1 = comp.Address1,
                    Address2 = comp.Address2,
                    City = comp.City,
                    Company = comp.Company,
                    State = comp.State,
                    CountryCode = comp.CountryCode,
                    CountryName = comp.CountryName,
                    PostCode = comp.PostCode,
                    AddressType = addressType,
                    EoriNumber = comp.EoriNumber,
                    Unloco = comp.Unloco
                };

                // Add metadata to respective lists
                if (org.IsConsignor)
                    consignor.Add(CreateMetadata("ConsignorDocumentaryAddress"));

                if (org.IsConsignee)
                    consignee.Add(CreateMetadata("ConsigneeDocumentaryAddress"));

                notifyParty.Add(CreateMetadata("NotifyParty"));
                consignorPickupDeliveryAddress.Add(CreateMetadata("ConsignorPickupDeliveryAddress"));
                consigneePickupDeliveryAddress.Add(CreateMetadata("ConsigneePickupDeliveryAddress"));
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
                consignorPickupDeliveryAddress = consignorPickupDeliveryAddress.Take(5),
                consigneePickupDeliveryAddress = consigneePickupDeliveryAddress.Take(5),
                notifyParty = notifyParty.Take(5),
                containerModes = containerModeList.Take(10)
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

        // TODO: MOVE TO SI*
        public bool ConvertToSI(string bookingNo)
        {
            try
            {
                CargowiseBookingShipment vendorBooking = _vendorBookingRepository.GetVendorBookingByBookNo(bookingNo);

                // Save a copy to Shipping Instruction
                _shipInstructionRepository.CreateShipInstruction(vendorBooking);

                _vendorBookingRepository.UpdateVendorBooking(vendorBooking);
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to convert Vendor Booking to Shipping Instruction \n" + ex.Message);
            }

            return true;
        }
        public bool UpdateStatus(string bookingNo)
        {
            try
            {
                CargowiseBookingShipment vendorBooking = _vendorBookingRepository.GetVendorBookingByBookNo(bookingNo);
                vendorBooking.VendorField!.isEdit = true;
                vendorBooking.VendorField!.EditDesc = "Required To Edit";
                _vendorBookingRepository.UpdateVendorBooking(vendorBooking);

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to update vendor booking status \n" + ex.Message);
            }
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

        public async Task<Dictionary<string, int>> GetStatusCounts(CurrentStaff staff, DashboardFilterDto dashboardFilter, BookingFilterDto? bookingFilter)
        {
            return await _vendorBookingRepository.GetStatusCounts(staff, dashboardFilter, bookingFilter);
        }
        public async Task<object> GetMilestoneStatusCounts(CurrentStaff staff, DashboardFilterDto dashboardFilter)
        {
            return await _vendorBookingRepository.GetMilestoneStatusCounts(staff, dashboardFilter);
        }

        private CargowiseBookingShipment BookingMapping(VendorBookingCreate book, CargowiseNativeStaff staff)
        {
            // Branch code
            var branchCode = book.VendorBookingCreateBookingDetails?.BranchCode ?? string.Empty;

            var nativeCompany = _nativeCompanyRepository.GetNativeCompanyByBranchCode(branchCode);
            string companyCode = nativeCompany?.NativeCompanyData?.Code ?? string.Empty;
            string countryCode = nativeCompany?.NativeCompanyData?.CountryCode?.Code ?? string.Empty;

            var nativeCountry = _nativeCountryService.GetNativeCountry(countryCode);
            if (nativeCountry == null)
            {
                nativeCountry = _nativeCountryService.GenerateCountryData(countryCode);
            }

            string countryName = nativeCountry?.NativeCountryData?.Desc ?? string.Empty;

            CargowiseBookingShipment booking = new CargowiseBookingShipment();
            Shipment ship = new Shipment();

            var newDataTarget = new DataTarget();

            newDataTarget.Type = "ForwardingBooking";
            var dataTargetCollection = new DataTarget[1];
            dataTargetCollection[0] = newDataTarget;

            var branch = new CargowiseLibrary.UniversalShipment.Branch
            {
                Code = branchCode ?? ""
            };

            var dataContext = new DataContext
            {
                DataTargetCollection = dataTargetCollection,
                Company = new Company
                {
                    // CODE
                    Code = companyCode,
                    Country = new Country
                    {
                        Code = countryCode,
                        Name = countryName
                    },
                    //Name = staff.Organization.Name
                },
                EnterpriseID = _appSettings.CWEnterpriseID,
                ServerID = _appSettings.CWServer,
            };


            CodeDescriptionPair transportMode = new CodeDescriptionPair();
            transportMode.Code = book.TransportModeCode;
            transportMode.Description = book.TransportModeDesc;


            int totalAddresses = book.ShipperAddress.Count() + book.ConsigneeAddress.Count() + book.NotifyPartiesAddress.Count();
            OrganizationAddress[] organizationAddresses = new OrganizationAddress[totalAddresses];
            int i = 0;
            foreach (var org in book.ShipperAddress)
            {

                OrganizationAddress organization = new OrganizationAddress();
                organization.CompanyName = org.Company;
                organization.Address1 = org.Address1;
                organization.Address2 = org.Address2;
                organization.AddressType = org.AddressType;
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
                organization.Phone = org.ContactPhoneNumber;
                //organization.Fax = org;
                organization.Email = org.ContactEmailAddress;

                organizationAddresses[i] = organization;
                i++;

            }
            foreach (var org in book.ConsigneeAddress)
            {
                OrganizationAddress organization = new OrganizationAddress();
                organization.CompanyName = org.Company;
                organization.Address1 = org.Address1;
                organization.Address2 = org.Address2;
                organization.AddressType = org.AddressType;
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
                organization.Phone = org.ContactPhoneNumber;
                //organization.Fax = org.ContactPhoneNumber;
                organization.Email = org.ContactEmailAddress;

                organizationAddresses[i] = organization;
                i++;

            }
            foreach (var org in book.NotifyPartiesAddress)
            {
                if (org.Company == string.Empty) continue;
                OrganizationAddress organization = new OrganizationAddress();
                organization.CompanyName = org.Company;
                organization.Address1 = org.Address1;
                organization.Address2 = org.Address2;
                organization.City = org.City;
                organization.AddressType = "NotifyParty";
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
                organization.Phone = org.ContactPhoneNumber;
                //organization.Fax = org.ContactPhoneNumber;
                organization.Email = org.ContactEmailAddress;

                organizationAddresses[i] = organization;
                i++;
            }

            organizationAddresses = organizationAddresses.Where(address => address != null).ToArray();

            //filter empty addresstype
            foreach (var address in organizationAddresses)
            {
                if (address.AddressType.Trim().IsNullOrEmpty())
                {
                    throw new ArgumentNullException($"There is empty address type for {address.CompanyName}. Please contact system administrator.");
                }
            }

            UNLOCO unloco = new UNLOCO();
            unloco.Code = book.OriginPortCode;
            unloco.Name = book.OriginPortName;
            ship.PortOfOrigin = unloco;

            unloco = new UNLOCO();
            unloco.Code = book.DestinationPortCode;
            unloco.Name = book.DestinationPortName;
            ship.PortOfDestination = unloco;

            unloco = new UNLOCO();
            unloco.Code = book.PortOfLoadingCode;
            unloco.Name = book.PortOfLoadingName;
            ship.PortOfLoading = unloco;

            unloco = new UNLOCO();
            unloco.Code = book.PortOfDischargeCode;
            unloco.Name = book.PortOfDischargeName;
            ship.PortOfDischarge = unloco;

            ShipmentLocalProcessing shipmentLocalProcessing = new ShipmentLocalProcessing();
            shipmentLocalProcessing.PickupRequiredBy = book.PickupRequiredBy;
            shipmentLocalProcessing.DeliveryRequiredBy = book.DeliveryRequiredBy;
            shipmentLocalProcessing.EstimatedDelivery = book.EstimatedDelivery;
            shipmentLocalProcessing.EstimatedPickup = book.EstimatedPickup;

            /*
                * Order Reference
                * Order reference behave like a list: e.g. T0001,T00002,T00003.
                * Hence we need to split by comma, then convert to list
                */
            var orderNumbers = book.OrderReferences ?? new List<string>();
            var shipmentLocalProcessingOrderNumbers = new List<ShipmentLocalProcessingOrderNumber>();

            foreach (var orderNumber in orderNumbers)
            {
                var shipmentLocalProcessingOrderNumber = new ShipmentLocalProcessingOrderNumber()
                {
                    OrderReference = orderNumber.Trim()
                };
                shipmentLocalProcessingOrderNumbers.Add(shipmentLocalProcessingOrderNumber);
            }

            shipmentLocalProcessing.OrderNumberCollection = shipmentLocalProcessingOrderNumbers.ToArray();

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


            var detail = book.VendorBookingCreateBookingDetails;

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


            PackingLine[] packingLine = new PackingLine[book.vendorBookingCreatePacklines?.Count() ?? 0];
            ShipmentPackingLineCollection shipmentPackingline = new ShipmentPackingLineCollection();
            if (book.vendorBookingCreatePacklines != null)
            {
                i = 0;
                foreach (var packs in book.vendorBookingCreatePacklines)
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
                    pl.ImportReferenceNumber = packs.TextImportReferenceNumber;

                    pl.OutturnComment = packs.TextOutturnComment;
                    pl.PackingLineID = packs.TextPackLineId;
                    pl.ReferenceNumber = packs.TextReferenceNumber;

                    pl.MarksAndNos = packs.MarksAndNumbers ?? string.Empty;
                    pl.HarmonisedCode = packs.TextHarmonizedCode?.ToString() ?? string.Empty;
                    pl.Commodity = new Commodity
                    {
                        Code = packs?.Commodity?.Code ?? string.Empty,
                        Description = packs?.Commodity?.Description ?? string.Empty
                    };

                    packingLine[i] = pl;

                    i++;
                }

            }
            shipmentPackingline.PackingLine = packingLine;
            shipmentPackingline.Content = CollectionContent.Complete;
            Container[] containerArray = new Container[book.vendorContainerCollection?.Count() ?? 0];
            ShipmentContainerCollection containerCollection = new ShipmentContainerCollection();
            if (book.vendorContainerCollection != null)
            {
                i = 0;
                foreach (var container in book.vendorContainerCollection)
                {
                    Container cont = new Container();
                    cont.ContainerCount = container.ContainerCount;
                    ContainerContainerType containerType = new ContainerContainerType()
                    {
                        Code = container.ContainerType?.Code ?? string.Empty,
                        Description = container.ContainerType?.Description ?? string.Empty

                    };
                    cont.ContainerType = containerType;
                    cont.ContainerNumber = container?.ContainerNumber ?? string.Empty;
                    cont.Seal = container?.SealNumber ?? string.Empty;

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
                NoteText = book.VendorBookingCreateBookingDetails?.MarksAndNumbers ?? string.Empty,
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
            ship.Branch = new CargowiseLibrary.UniversalShipment.Branch
            {
                Code = branchCode ?? ""
            };
            ship.OrganizationAddressCollection = organizationAddresses;
            ship.TransportMode = transportMode;
            ship.LocalProcessing = shipmentLocalProcessing;
            ship.AdditionalTerms = detail?.AdditionalTerms ?? string.Empty;
            ship.MarksAndNumbers = detail?.MarksAndNumbers ?? string.Empty;
            ship.GoodsValue = (decimal)(detail?.GoodsValue ?? 0);
            ship.GoodsValueCurrency = currency;
            ship.GoodsValueSpecified = true;
            ship.NoteCollection = NoteCollection;
            ship.InsuranceValueCurrency = currency;
            ship.InsuranceValueSpecified = true;
            ship.InsuranceValue = (decimal)(detail?.InsuranceValue ?? 0);
            ship.ActualChargeable = detail?.ChargeableMeasure ?? 0;
            ship.ActualChargeableSpecified = true;
            ship.ShipperCODAmount = 0;
            ship.ShipperCODAmountSpecified = true;
            ship.ShipmentIncoTerm = incoTerm;
            ship.ServiceLevel = serviceLevel;
            ship.AgentsReference = string.IsNullOrEmpty(detail?.ShippersRef) ? null : detail.ShippersRef; //Shipper's Ref 
            ship.BookingConfirmationReference = detail?.ShippersRef ?? String.Empty;
            ship.OuterPacks = detail?.Packs ?? 0;
            ship.OuterPacksSpecified = true;
            PackageType outerPacksPackageType = new PackageType { Code = detail?.OuterPacksUnitCode ?? string.Empty, Description = detail?.OuterPacksUnitDescription ?? string.Empty };
            ship.OuterPacksPackageType = outerPacksPackageType;
            ship.TotalWeight = detail?.WeightMeasure ?? 0;
            ship.TotalWeightSpecified = true;
            UnitOfWeight totalWeightUnit = new UnitOfWeight { Code = detail?.WeightMeasureUnitCode ?? string.Empty, Description = detail?.WeightMeasureUnitDescription ?? string.Empty };
            ship.TotalWeightUnit = totalWeightUnit;
            ship.TotalVolume = detail?.VolumeMeasure ?? 0;
            ship.TotalVolumeSpecified = true;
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
            booking.VendorField = new VendorField
            {
                EmailByBranch = book?.EmailByBranch ?? string.Empty,
                WoodenPackage = book.VendorBookingCreateBookingDetails.WoodenPackage,
                DangerousGoods = book.VendorBookingCreateBookingDetails.DangerousGoods.ToString(),
                Battery = book.VendorBookingCreateBookingDetails.Battery,
                isEdit = false,
                EditDesc = string.Empty,
                BranchCode = book?.VendorBookingCreateBookingDetails?.BranchCode ?? String.Empty,
                BranchName = BranchLookup.GetBranchName(book?.VendorBookingCreateBookingDetails?.BranchCode ?? String.Empty)
            };


            return booking;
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
        private DateTime? TryParseDate(string date)
        {
            return DateTime.TryParse(date, out var parsed) ? parsed : (DateTime?)null;
        }
    }
}
