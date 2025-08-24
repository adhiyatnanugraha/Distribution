using CargowiseLibrary.UniversalShipment;
using LogisticalApi.Dtos;
using LogisticalApi.Dtos.BookingData;
using LogisticalApi.Dtos.LastMilestone;
using LogisticalApi.Dtos.Pagination;
using LogisticalApi.Helpers;
using LogisticalApi.Models;
using LogisticalApi.Models.CargowiseData;
using LogisticalApi.Models.Settings;
using LogisticalApi.Models.Staff;
using LogisticalApi.Repositories.Interface;
using LogisticalApi.Services.Interface;
using LogisticalApi.Services.Interface.INative;
using Microsoft.Extensions.Options;
using Renci.SshNet;
using System.Diagnostics;
using System.IO.Compression;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Xml;

namespace LogisticalApi.Services
{
    public class ShipInstructionService : IShipInstructionService
    {
        private readonly AppSettings _appSettings;
        private readonly IMainService _mainService;
        private readonly IMDbNativeUnlocoRepository _unloco;
        private readonly SftpInboundSettings _sftpInboundSettings;
        private readonly IMDbShipInstructionRepository _shipInstructionRepository;
        private readonly IMDbUniversalShipmentsRepository _universalShipmentsRepository;
        private readonly IMDbBookingFormOptionsRepository _bookingFormOptionsRepository;
        private readonly IMDbNativeOrganizationRepository _nativeOrganizationRepository;
        private readonly IUniversalShipmentService _universalShipmentService;
        private readonly IMDbNativeCompanyRepository _nativeCompanyRepository;
        private static readonly string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Asset");
        private readonly IMDbNativeStaffRepository _staffRepository;
        private readonly INativeCountryService _nativeCountryService;
        private readonly SftpHelper _sftpHelper;
        private readonly ILogger<ShipInstructionService> _logger;
        public ShipInstructionService(
            IOptions<AppSettings> appSettings,
            IMainService mainService,
            IMDbNativeUnlocoRepository unloco,
            IOptions<SftpInboundSettings> sftpInboundSettings,
            IMDbShipInstructionRepository shipInstructionRepository,
            IMDbBookingFormOptionsRepository bookingFormOptionsRepository,
            IMDbNativeOrganizationRepository mDbNativeOrganizationRepository,
            IMDbNativeCompanyRepository nativeCompanyRepository,
            IMDbNativeStaffRepository mDbNativeStaffRepository,
            INativeCountryService nativeCountryService,
            IMDbUniversalShipmentsRepository universalShipmentsRepository,
            IUniversalShipmentService universalShipmentService,
            SftpHelper sftpHelper,
            ILogger<ShipInstructionService> logger
            )
        {
            _appSettings = appSettings.Value;
            _mainService = mainService;
            _unloco = unloco;
            _shipInstructionRepository = shipInstructionRepository;
            _bookingFormOptionsRepository = bookingFormOptionsRepository;
            _nativeOrganizationRepository = mDbNativeOrganizationRepository;
            _staffRepository = mDbNativeStaffRepository;
            _nativeCountryService = nativeCountryService;
            _sftpInboundSettings = sftpInboundSettings.Value;
            _nativeCompanyRepository = nativeCompanyRepository;
            _universalShipmentsRepository = universalShipmentsRepository;
            _universalShipmentService = universalShipmentService;
            _logger = logger;
            _sftpHelper = sftpHelper;
        }
        public async Task<IEnumerable<ShipInstruction>> GetShippingInstructions(CurrentStaff staff, PaginationFilterDto filter, BookingFilterDto? bookingFilter)
        {
            var shipments = await _shipInstructionRepository.GetShipInstruction(staff, filter, bookingFilter);

            List<ShipInstruction> shipInstructions = new List<ShipInstruction>();
            foreach (var shipment in shipments)
            {
                var ship = shipment.UniversalShipmentData.Shipment;
                ShipInstruction shipping = new ShipInstruction();
                shipping.BookingNo = shipment.DataSourceBookingKey;
                if (shipping.BookingNo == null || shipping.BookingNo == string.Empty) continue;

                shipping.Status = shipment.VendorField.Status.ToString();
                shipping.GoodsDescription = ship.GoodsDescription;
                shipping.ShippersRef = ship.AgentsReference;
                shipping.OriginPort = ship.PortOfOrigin?.Code ?? string.Empty + " - " + ship.PortOfOrigin?.Name ?? string.Empty;
                shipping.DestinationPort = ship.PortOfDestination?.Code ?? string.Empty + " - " + ship.PortOfDestination?.Name ?? string.Empty;
                shipping.Packs = ship.OuterPacks;
                shipping.WeightMeasureKG = ship.TotalWeight.ToString() + " " + ship.TotalWeightUnit?.Code ?? string.Empty;
                shipping.VolumeMeasureM3 = ship.TotalVolume.ToString() + " " + ship.TotalVolumeUnit?.Code ?? string.Empty;
                shipping.MasterBill = ship.WayBillNumber;
                shipping.LoadPortArrivalConsol = ship.PortOfOrigin?.Code ?? string.Empty + " - " + ship.PortOfOrigin?.Name ?? string.Empty;
                shipping.DischargePortArrivalConsol = ship.PortOfDischarge?.Code ?? string.Empty + " - " + ship.PortOfDischarge?.Name ?? string.Empty;
                shipping.TransportModeCode = ship.TransportMode?.Code ?? string.Empty;
                shipping.TransportModeDescription = ship.TransportMode?.Description ?? string.Empty;
                shipping.ConsignorName = ship.OrganizationAddressCollection?.FirstOrDefault(oa => oa.AddressType == "ConsignorDocumentaryAddress")?.CompanyName ?? string.Empty;
                shipping.ConsigneeName = ship.OrganizationAddressCollection?.FirstOrDefault(oa => oa.AddressType == "ConsigneeDocumentaryAddress")?.CompanyName ?? string.Empty;
                shipping.NotifyParties = ship.OrganizationAddressCollection?.FirstOrDefault(oa => oa.AddressType == "NotifyParty")?.CompanyName ?? string.Empty;
                shipping.DatesIssueDate = ship.DateCollection?.FirstOrDefault(d => d.Type.ToString() == "BookingConfirmed")?.Value ?? string.Empty;
                shipping.ETDArrivalConsol = ship.LocalProcessing?.EstimatedDelivery ?? string.Empty;
                shipping.ETDInternationalArrivalConsol = ship.LocalProcessing?.EstimatedDelivery ?? string.Empty;
                shipping.SystemLastEdit = ship.DataContext.TriggerDate;
                shipping.FlagsCanceledStatus = ship.IsCancelled;
                shipping.FlagsDirect = ship.IsDirectBooking;

                shipInstructions.Add(shipping);
            }
            return shipInstructions;
        }

        public ShipInstructionDetails GetShipInstruction(string bookingNo)
        {
            ShipInstructionDetails shipInstruction = new ShipInstructionDetails();

            var shipment = _shipInstructionRepository.GetShipInstructionByDataSourceKey(bookingNo);

            if (shipment == null)
            {
                return new ShipInstructionDetails();
            }

            var ship = shipment.UniversalShipmentData.Shipment;

            ShipInstructionDetailsOrigin origin = new ShipInstructionDetailsOrigin();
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

            shipInstruction.DetailsOrigin = origin;

            ShipInstructionDetailsDestination destination = new ShipInstructionDetailsDestination();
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

            shipInstruction.DetailsDestination = destination;

            ShipInstructionDetailsLoading loading = new ShipInstructionDetailsLoading();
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

            shipInstruction.DetailsLoading = loading;

            ShipInstructionDetailsDischarge discharge = new ShipInstructionDetailsDischarge();
            CodeDescriptionPair portDischarge = new CodeDescriptionPair()
            {
                Code = ship.PortOfLoading?.Code ?? ship.OrganizationAddressCollection
                .FirstOrDefault(s => s.AddressType == "ConsigneePickupDeliveryAddress")?.Port?.Code ?? string.Empty,
                Description = ship.PortOfLoading?.Name ?? ship.OrganizationAddressCollection.FirstOrDefault(s => s.AddressType == "ConsigneePickupDeliveryAddress")?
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

            shipInstruction.DetailsDischarge = discharge;

            List<ShipInstructionDetailsShipmentDetails> shipmentDetails = new List<ShipInstructionDetailsShipmentDetails>();
            ShipInstructionDetailsShipmentDetails shipmentDetail = new ShipInstructionDetailsShipmentDetails();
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

            shipmentDetail.OrderReferences = ship.LocalProcessing?.OrderNumberCollection?
                .Where(order => order?.OrderReference != null)
                .Select(order => order.OrderReference.ToString())
                .ToList() ?? new List<string>();

            string MarksAndNumbers = string.Empty;
            if (ship.NoteCollection != null && ship.NoteCollection.Note != null)
            {
                MarksAndNumbers = ship.NoteCollection.Note
                    .FirstOrDefault(note => note.Description == "Marks & Numbers")?.NoteText ?? string.Empty;
            }
            shipmentDetail.MarksAndNumbers = MarksAndNumbers;

            shipmentDetail.ChargeableMeasure = ship.ActualChargeable;
            shipmentDetail.SubmitedDate = shipment.CreatedAt.ToString("dd/MM/yyyy");

            shipmentDetails.Add(shipmentDetail);

            shipInstruction.ShipmentDetails = shipmentDetails;

            List<CargowiseBookingShipment> shipmentsList = new List<CargowiseBookingShipment>();

            ShipInstructionDetailsCharges detailsCharges = new ShipInstructionDetailsCharges();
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

            shipInstruction.DetailsCharges = detailsCharges;

            List<ShipInstructionDetailsContainers> detailsContainers = new List<ShipInstructionDetailsContainers>();
            if (ship.ContainerCollection != null)
            {
                foreach (var cont in ship.ContainerCollection.Container)
                {
                    ShipInstructionDetailsContainers container = new ShipInstructionDetailsContainers();
                    container.ContainerCount = cont.ContainerCount;
                    container.ContainerTypeCode = cont.ContainerType?.Code ?? string.Empty;
                    container.ContainerTypeDescription = cont.ContainerType?.Description ?? string.Empty;
                    container.TextSpotRateAutoratingMode = ship.AWBServiceLevel?.Code ?? string.Empty;
                    container.ContainerNumber = cont.ContainerNumber;
                    container.SealNumber = cont.Seal ?? string.Empty;
                    detailsContainers.Add(container);
                }
            }

            shipInstruction.DetailsContainers = detailsContainers;

            List<ShipInstructionDetailsPacklines> detailsPacklines = new List<ShipInstructionDetailsPacklines>();
            if (ship.PackingLineCollection.PackingLine != null)
            {
                foreach (var pack in ship.PackingLineCollection.PackingLine)
                {
                    ShipInstructionDetailsPacklines packline = new ShipInstructionDetailsPacklines();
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
                    packline.PackageTypeDescription = pack.PackType?.Description?.ToString() ?? string.Empty;
                    packline.HarmonisedCode = pack.HarmonisedCode.ToString() ?? string.Empty;
                    packline.NumericLinePrice = pack.LinePrice;
                    packline.PriceLineCurrency = pack.LinePriceCurrency;
                    packline.Commodity = pack.Commodity ?? new Commodity();

                    detailsPacklines.Add(packline);
                }
            }

            shipInstruction.DetailsPacklines = detailsPacklines;

            var consignorPickup = new ShipInstructionAddress();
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

            var consignorDoc = new ShipInstructionAddress();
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

            var consigneePickup = new ShipInstructionAddress();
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

            var consigneeDoc = new ShipInstructionAddress();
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

            var notifyParty = new ShipInstructionAddress();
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

            var relatedParties = new ShipInstructionDetailsRelatedParties
            {
                ConsigneePickupAddress = consigneePickup,
                ConsigneeDocumentaryAddress = consigneeDoc,
                ConsignorPickupAddress = consignorPickup,
                ConsignorDocumentaryAddress = consignorDoc,
                NotifyPartiesAddress = notifyParty
            };

            shipInstruction.RelatedParties = relatedParties;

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
            shipInstruction.Milestones = milestones;

            shipInstruction.VendorField = shipment.VendorField;
            shipInstruction.ShipInstructionNo = bookingNo;

            return shipInstruction;
        }
        static string ExtractMessage(string fullMessage)
        {
            int startIndex = fullMessage.IndexOf("Warning") >= 0 ? fullMessage.IndexOf("Warning") : fullMessage.IndexOf("Error");
            return fullMessage.Substring(startIndex);
        }
        public IEnumerable<CargowiseBookingShipment> UniversalShipmentSearch(string dataSource, string organization, string role)
        {
            return _shipInstructionRepository.ShipInstructionSearch(dataSource, organization, role);

        }
        public IEnumerable<CargowiseBookingShipment> UniversalShipmentFilter(List<FilterShipment> filter, string organization, string role)
        {
            return _shipInstructionRepository.ShipInstructionFilter(filter, organization, role);

        }
        public IEnumerable<CargowiseBookingShipment> UniversalShipmentFilterSearch(List<FilterShipment> filter, string search, string organization, string role)
        {
            return _shipInstructionRepository.ShipInstructionFilterSearch(filter, search, organization, role);

        }
        public CargowiseBookingShipment GetUniversalShipment(string shipmentno)
        {
            return _shipInstructionRepository.GetShipInstructionByJobNo(shipmentno);

        }
        public CargowiseBookingShipment UpdateShippingInstruction(CargowiseBookingShipment univ)
        {
            return _shipInstructionRepository.UpdateShipInstruction(univ);
        }

        public async Task<CargowiseBookingShipment> DraftShippingInstruction(ShipInstructionCreate book, Guid user)
        {
            try
            {
                if (string.IsNullOrEmpty(book?.BookingNo))
                {
                    throw new KeyNotFoundException($"Booking number is missing.");
                }

                CargowiseBookingShipment existingDraft = _shipInstructionRepository
                    .GetShipInstructionByBookNo(book.BookingNo);

                if (existingDraft != null)
                {
                    var staff = _staffRepository.GetNativeStaff(user);

                    CargowiseBookingShipment booking = BookingMapping(book, staff, existingDraft);
                    booking.VendorField.Status = BookingStatus.Draft;

                    booking.UpdatedAt = DateTime.Now;
                    booking.UpdatedBy = staff?.Id ?? Guid.Empty;

                    booking = _shipInstructionRepository.UpdateShipInstruction(booking);

                    _logger.LogInformation($"Successfully updated draft for Booking NO {booking.DataSourceBookingKey}");
                    return booking;
                }
                else
                {
                    throw new KeyNotFoundException($"There is no shipping instruction found for: {book.BookingNo}");
                }
            }
            catch (KeyNotFoundException ex)
            {
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                throw new Exception(ex.ToString());
            }
        }

        public IEnumerable<CargowiseBookingShipment> UniversalShipmentSearch(FilterBooking dataSource, string organization, string role)
        {
            return _shipInstructionRepository.BookingTest(dataSource, organization, role);
        }
        public async Task<Dictionary<string, int>> GetStatusCount(CurrentStaff staff, DashboardFilterDto dashboardFilter, BookingFilterDto? bookingFilterDto)
        {
            return await _shipInstructionRepository.GetStatusCounts(staff, dashboardFilter, bookingFilterDto);
        }
        public async Task<int> GetTotalShippingNumber(CurrentStaff staff, PaginationFilterDto? filter)
        {
            return await _shipInstructionRepository.GetTotalShipInstructionNumber(staff, filter);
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
                                    var existingBooking = _shipInstructionRepository.GetShipInstructionByDataSourceKey(bookNo);

                                    if (existingBooking != null)
                                    {
                                        existingBooking.UniversalShipmentData = universalShipmentData;
                                        UpdateShippingInstruction(existingBooking);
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
                                        _shipInstructionRepository.CreateShipInstruction(newShipment);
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
        public object RequestBookingFromCW(List<string> bookingList, string? cwCompanyCode = null)
        {
            object bookingCollection; ;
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
                                            var existingBooking = _shipInstructionRepository.GetShipInstructionByBookNo(bookNo);

                                            if (existingBooking != null)
                                            {
                                                existingBooking.UniversalShipmentData = universalShipmentData;
                                                existingBooking.DataSourceBookingKey = bookNo;
                                                _shipInstructionRepository.UpdateShipInstruction(existingBooking);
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
                                                _shipInstructionRepository.CreateShipInstruction(newShipment);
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
        private CargowiseBookingShipment BookingMapping(ShipInstructionCreate book, CargowiseNativeStaff staff, CargowiseBookingShipment savedBooking)
        {
            CargowiseBookingShipment booking = savedBooking;
            Shipment ship = booking.UniversalShipmentData.Shipment ?? new Shipment();

            UNLOCO portOfLoading = new UNLOCO();
            portOfLoading.Code = book.PortOfLoadingCode;
            portOfLoading.Name = book.PortOfLoadingName;
            ship.PortOfLoading = portOfLoading;

            UNLOCO portOfDischarge = new UNLOCO();
            portOfDischarge.Code = book.PortOfDischargeCode;
            portOfDischarge.Name = book.PortOfDischargeName;
            ship.PortOfDischarge = portOfDischarge;

            var detail = book.ShipInstructionCreateBookingDetails;

            ServiceLevel serviceLevel = new ServiceLevel();
            serviceLevel.Code = detail?.ServiceLevelCode ?? string.Empty;
            serviceLevel.Description = detail?.ServiceLevelDescription ?? string.Empty;

            IncoTerm incoTerm = new IncoTerm();
            incoTerm.Code = detail?.IncoTermCode ?? string.Empty;
            incoTerm.Description = detail?.IncoTermDescription ?? string.Empty;

            Currency goodsValueCurrency = new Currency();
            goodsValueCurrency.Code = detail?.GoodsValueCurrencyCode ?? string.Empty;
            goodsValueCurrency.Description = detail?.GoodsValueCurrencyDescription ?? string.Empty;
            ship.GoodsValueCurrency = goodsValueCurrency;
            ship.GoodsValueSpecified = true;

            Currency insuranceValueCurrency = new Currency();
            insuranceValueCurrency.Code = detail?.InsuranceValueCurrencyCode ?? string.Empty;
            insuranceValueCurrency.Description = detail?.InsuranceValueCurrencyDescription ?? string.Empty;
            ship.InsuranceValueCurrency = insuranceValueCurrency;
            ship.InsuranceValueSpecified = true;

            PackingLine[] packingLine = new PackingLine[book.shipInstructionCreatePacklines?.Count() ?? 0];
            ShipmentPackingLineCollection shipmentPackingline = new ShipmentPackingLineCollection();
            int i = 0;
            if (book.shipInstructionCreatePacklines != null)
            {
                i = 0;
                foreach (var packs in book.shipInstructionCreatePacklines)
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
                    pl.HarmonisedCode = packs.HarmonisedCode?.ToString() ?? string.Empty;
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

            Container[] containerArray = new Container[book.shipInstructionContainerCollection?.Count() ?? 0];
            ShipmentContainerCollection containerCollection = new ShipmentContainerCollection();
            if (book.shipInstructionContainerCollection != null)
            {
                i = 0;
                foreach (var container in book.shipInstructionContainerCollection)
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

            // Notes
            var NoteContextMarks = new NoteContext()
            {
                Code = "AAA",
                Description = "Module: A - All, Direction: A - All, Freight: A - All "
            };

            var MarksAndNumbers = new Note()
            {
                NoteText = detail?.MarksAndNumbers ?? string.Empty,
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

            /*
             * Order Reference
             * Order reference behave like a list: e.g. T0001,T00002,T00003.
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

            var shipmentLocalProcessing = new ShipmentLocalProcessing()
            {
                OrderNumberCollection = shipmentLocalProcessingOrderNumbers.ToArray()
            };

            ship.LocalProcessing = shipmentLocalProcessing;
            ship.AdditionalTerms = detail?.AdditionalTerms ?? string.Empty;
            ship.MarksAndNumbers = detail?.MarksAndNumbers ?? string.Empty;
            ship.GoodsDescription = detail?.GoodsDescription ?? string.Empty;

            ship.GoodsValue = (decimal)(detail?.GoodsValue ?? 0);
            ship.GoodsValueSpecified = true;

            ship.NoteCollection = NoteCollection;
            ship.InsuranceValueSpecified = true;
            ship.InsuranceValue = (decimal)(detail?.InsuranceValue ?? 0);
            ship.ActualChargeable = detail?.ChargeableMeasure ?? 0;
            ship.ActualChargeableSpecified = true;
            ship.ShipperCODAmount = 0;
            ship.ShipperCODAmountSpecified = true;
            ship.ShipmentIncoTerm = incoTerm;
            ship.ServiceLevel = serviceLevel;
            ship.AgentsReference = detail?.ShippersRef ?? String.Empty; //Shipper's Ref 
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
            ship.PackingLineCollection = shipmentPackingline;
            ship.ContainerCollection = containerCollection;
            
            UniversalShipmentData universalShipmentData = new UniversalShipmentData();
            universalShipmentData.Shipment = ship;
            booking.UniversalShipmentData = universalShipmentData;

            // Update vendorfield
            VendorField vendorField = savedBooking.VendorField;
            vendorField.EmailByBranch = book?.EmailByBranch ?? string.Empty;
            booking.VendorField = vendorField;

            return booking;
        }

        private ShipInstructionToCargowiseUniversalShipmentDataDto MapShipmentAndConsolFromBooking(CargowiseBookingShipment booking, string shipmentKey, string consolKey)
        {
            // Booking information
            var bookingShipment = booking.UniversalShipmentData.Shipment;

            /*
             * Create shipment
             */
            ShipInstructionToCargowiseShipmentDto shipment = new ShipInstructionToCargowiseShipmentDto();

            shipment.BookingConfirmationReference = bookingShipment.BookingConfirmationReference; // Shipper ref
            shipment.ServiceLevel = bookingShipment.ServiceLevel;

            shipment.TotalWeight = bookingShipment.TotalWeight;
            shipment.TotalWeightUnit = bookingShipment.TotalWeightUnit;

            shipment.TotalVolume = bookingShipment.TotalVolume;
            shipment.TotalVolumeUnit = bookingShipment.TotalVolumeUnit;

            shipment.ActualChargeable = bookingShipment.ActualChargeable;

            shipment.ShipmentIncoTerm = bookingShipment.ShipmentIncoTerm;
            shipment.AdditionalTerms = bookingShipment.AdditionalTerms;

            shipment.GoodsValue = bookingShipment.GoodsValue;
            shipment.GoodsValueCurrency = bookingShipment.GoodsValueCurrency;

            shipment.InsuranceValue = bookingShipment.InsuranceValue;
            shipment.InsuranceValueCurrency = bookingShipment.InsuranceValueCurrency;

            shipment.MarksAndNumbers = bookingShipment.MarksAndNumbers;
            shipment.GoodsDescription = bookingShipment.GoodsDescription;

            shipment.NoteCollection = bookingShipment.NoteCollection;
            shipment.PackingLineCollection = bookingShipment.PackingLineCollection;

            shipment.LocalProcessing = new ShipInstructionToCargowiseLocalProcessing
            {
                OrderNumberCollection = bookingShipment.LocalProcessing.OrderNumberCollection
            };

            shipment.DataContext = new DataContext
            {
                DataTargetCollection = new DataTarget[]
                {
                    new DataTarget
                    {
                        Type = "ForwardingShipment",
                        Key = shipmentKey
                    }
                }
            };

            // Create consolidation
            ShipInstructionToCargowiseShipmentDto consol = new ShipInstructionToCargowiseShipmentDto();

            consol.OuterPacks = bookingShipment.OuterPacks;

            consol.ContainerCollection = bookingShipment.ContainerCollection;
            consol.SubShipmentCollection = new ShipInstructionToCargowiseShipmentDto[] { shipment };

            consol.PortOfLoading = bookingShipment.PortOfLoading;
            consol.PortOfDischarge = bookingShipment.PortOfDischarge;

            consol.DataContext = new DataContext
            {
                DataTargetCollection = new DataTarget[]
                {
                    new DataTarget
                    {
                        Type = "ForwardingConsol",
                        Key = consolKey
                    }
                }
            };

            ShipInstructionToCargowiseUniversalShipmentDataDto shipInstructionToCargowiseDto = new ShipInstructionToCargowiseUniversalShipmentDataDto()
            {
                Shipment = consol
            };

            return shipInstructionToCargowiseDto;
        }

        private CargowiseBookingShipment MapBookingFromShipmentAndConsol(
            CargowiseUniversalShipment shipmentData,
            CargowiseBookingShipment existingBooking)
        {
            var consol = shipmentData.UniversalShipmentData.Shipment;
            var shipment = consol.SubShipmentCollection?.FirstOrDefault();

            if (shipment == null)
                throw new InvalidOperationException("SubShipment is missing in the shipment data.");

            var bookingShipment = existingBooking.UniversalShipmentData?.Shipment;

            if (bookingShipment == null)
                throw new InvalidOperationException("Existing booking does not contain a shipment object.");

            // Map shipment-level values
            bookingShipment.BookingConfirmationReference = shipment.BookingConfirmationReference;
            bookingShipment.ServiceLevel = shipment.ServiceLevel;

            bookingShipment.TotalWeight = shipment.TotalWeight;
            bookingShipment.TotalWeightUnit = shipment.TotalWeightUnit;

            bookingShipment.TotalVolume = shipment.TotalVolume;
            bookingShipment.TotalVolumeUnit = shipment.TotalVolumeUnit;

            bookingShipment.ActualChargeable = shipment.ActualChargeable;

            bookingShipment.ShipmentIncoTerm = shipment.ShipmentIncoTerm;
            bookingShipment.AdditionalTerms = shipment.AdditionalTerms;

            bookingShipment.GoodsValue = shipment.GoodsValue;
            bookingShipment.GoodsValueCurrency = shipment.GoodsValueCurrency;

            bookingShipment.InsuranceValue = shipment.InsuranceValue;
            bookingShipment.InsuranceValueCurrency = shipment.InsuranceValueCurrency;

            bookingShipment.MarksAndNumbers = shipment.MarksAndNumbers;
            bookingShipment.GoodsDescription = shipment.GoodsDescription;

            bookingShipment.NoteCollection = shipment.NoteCollection;
            bookingShipment.PackingLineCollection = shipment.PackingLineCollection;
            bookingShipment.LocalProcessing = shipment.LocalProcessing;

            // Map consol-level values
            bookingShipment.OuterPacks = consol.OuterPacks;
            bookingShipment.ContainerCollection = consol.ContainerCollection;

            bookingShipment.PortOfLoading = consol.PortOfLoading;
            bookingShipment.PortOfDischarge = consol.PortOfDischarge;

            existingBooking.UniversalShipmentData = new UniversalShipmentData()
            {
                Shipment = bookingShipment
            };

            return existingBooking;
        }

        public async Task<object> SubmitShippingInstruction(ShipInstructionCreate book, Guid user)
        {
            try
            {
                var staff = _staffRepository.GetNativeStaff(user);
                var userOrg = staff.BranchActive;

                CargowiseBookingShipment existingDraft = _shipInstructionRepository.GetShipInstructionByBookNo(book.BookingNo);

                if (existingDraft == null)
                {
                    throw new KeyNotFoundException($"There is no shipping instruction found for: {book.BookingNo}");
                }

                // If the status is not SIRequired or Draft, then return error
                if (existingDraft.VendorField.Status != BookingStatus.SIRequired && existingDraft.VendorField.Status != BookingStatus.Draft)
                {
                    throw new InvalidOperationException($"This booking is already {existingDraft.VendorField.Status.ToString()}.");
                }

                if (!string.IsNullOrWhiteSpace(book.ShipInstructionCreateBookingDetails?.ShippersRef))
                {
                    // Check whether there's existing Shipper Ref
                    CargowiseBookingShipment shipperRefBooking = await _shipInstructionRepository
                        .GetShipInstructionByShipperRef(book.ShipInstructionCreateBookingDetails.ShippersRef);

                    /*
                     * Case 1: DRAFT, then SUBMIT. Check whether there is a Shipper Ref where BOOKING STATUS is not DRAFT.
                     * Case 2: SUBMIT WITHOUT DRAFT. Check whether there is a Shipper Ref where BOOKING STATUS is not DRAFT.
                     */
                    if (shipperRefBooking != null && shipperRefBooking.DataSourceBookingKey != book.BookingNo)
                    {
                        throw new InvalidOperationException(
                            $"There is existing Shipper Reference booking ({shipperRefBooking.DataSourceBookingKey}). Please try again.");
                    }
                }

                // Check whether shipment exists (already created)
                CargowiseUniversalShipment existingShipment = _universalShipmentsRepository.GetUniversalShipmentByShipmentNo(book?.BookingNo ?? string.Empty);
                
                // If null, perhaps didn't in the scheduler timespan, so try to get it.
                if (existingShipment == null)
                {
                    // Get companyCode & branchCode
                    var branchCode = existingDraft.VendorField.BranchCode;
                    var companyCode = _nativeCompanyRepository.GetNativeCompanyByBranchCode(branchCode)?.NativeCompanyData.Code;

                    // Request the shipment if not exist
                    dynamic res = _universalShipmentService.RequestShipmentsFromCW(new List<string> { book?.BookingNo }, companyCode, branchCode);

                    if (res?.Error != null && res.Error > 0)
                    {
                        throw new InvalidOperationException("This shipping instruction hasn't been converted to a consolidation in CargoWise. Please contact the IFB Team to proceed. Please save it as a draft for now.");
                    }

                    existingShipment = _universalShipmentsRepository.GetUniversalShipmentByShipmentNo(book?.BookingNo ?? string.Empty);
                    
                    // If still doesn't exist, then throw error
                    if (existingShipment == null) throw new KeyNotFoundException($"There is no shipment under the number: {book?.BookingNo ?? string.Empty}");
                }

                var dataSourceCollection = existingShipment.UniversalShipmentData.Shipment.DataContext.DataSourceCollection;

                bool hasForwarding = dataSourceCollection.Any(ds => ds.Type == "ForwardingConsol");
                bool hasForwardingShipment = dataSourceCollection.Any(ds => ds.Type == "ForwardingShipment");

                // If both not exist, then we can't continue to update the data to CargoWise.
                if (!hasForwarding || !hasForwardingShipment)
                {
                    throw new KeyNotFoundException("Missing required DataSource type(s): " +
                        (hasForwarding ? "" : "ForwardingConsol") +
                        (hasForwardingShipment ? "" : "ForwardingShipment"));
                }

                // Get keys
                var shipmentKey = dataSourceCollection.Where(ds => ds.Type == "ForwardingShipment").First().Key;
                var consolKey = dataSourceCollection.Where(ds => ds.Type == "ForwardingConsol").First().Key;

                // Save it to Cargowise
                CargowiseBookingShipment booking = BookingMapping(book, staff, existingDraft);
                booking.VendorField.Status = BookingStatus.Submitted;
                booking.VendorField.ResetToken = CreateRandomTokenWithVendorInfo(staff.Email, staff.FullName);
                booking.VendorField.ResetTokenExpiry = null;

                ShipInstructionToCargowiseUniversalShipmentDataDto cargowiseUniversalShipment = MapShipmentAndConsolFromBooking(booking, shipmentKey, consolKey);

                // Upload to CargoWise
                dynamic result = UploadToCargowise(cargowiseUniversalShipment, booking.VendorField);
                return result;
            }
            catch (Exception ex) when (ex is KeyNotFoundException || ex is InvalidOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                throw new Exception($"Error: {ex.Message}");
            }
        }

        public bool SetShipInstructionToComplete(string shipmentNo, string token)
        {
            try
            {
                CargowiseBookingShipment existingShipInstruction = _shipInstructionRepository.GetShipInstructionByBookNo(shipmentNo);

                if (existingShipInstruction == null)
                {
                    throw new KeyNotFoundException($"No shipping instruction found for shipment number: {shipmentNo}");
                }

                // Token validation
                var existingToken = existingShipInstruction?.VendorField?.ResetToken ?? string.Empty;
                var expiryDate = existingShipInstruction?.VendorField?.ResetTokenExpiry;

                bool isTokenInvalid = string.IsNullOrWhiteSpace(existingToken) ||
                                      !existingToken.Equals(token, StringComparison.OrdinalIgnoreCase);

                // Only check expiry if expiryDate has a value
                bool isTokenExpired = expiryDate.HasValue && expiryDate.Value < DateTime.UtcNow;

                if (isTokenInvalid || isTokenExpired)
                {
                    throw new UnauthorizedAccessException("The provided token is invalid or has expired.");
                }

                // Set status
                if (existingShipInstruction?.VendorField.Status != BookingStatus.Submitted)
                {
                    throw new InvalidOperationException($"Shipping instruction '{shipmentNo}' has not been submitted.");
                }

                existingShipInstruction.VendorField.Status = BookingStatus.Completed;
                existingShipInstruction.VendorField.ResetToken = null;
                existingShipInstruction.VendorField.ResetTokenExpiry = null;

                existingShipInstruction = _shipInstructionRepository.UpdateShipInstruction(existingShipInstruction);

                return true;
            }
            catch (Exception ex) when (ex is InvalidOperationException || ex is UnauthorizedAccessException || ex is KeyNotFoundException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error occurred while completing shipping instruction.");
                throw new Exception($"Error: {ex.Message}");
            }
        }

        #region PRIVATE FUNCTION
        private object UploadToCargowise(ShipInstructionToCargowiseUniversalShipmentDataDto booking, VendorField vendorField)
        {
            // Shipment number
            var shipmentKey = booking.Shipment?.SubShipmentCollection?
                .FirstOrDefault()?
                .DataContext?.DataTargetCollection?
                .FirstOrDefault(item => item.Type == "ForwardingShipment")?.Key
                    ?? throw new InvalidOperationException("Shipment Key not found: 'ForwardingShipment' target missing.");

            // Content
            var content = _mainService.ToXML(booking);

            using (var sourceStream = new MemoryStream(Encoding.UTF8.GetBytes(content)))
            {
                var response = Post(sourceStream);
                var responseStatus = response.StatusCode;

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
                            // Get universal event data
                            CargowiseLibrary.UniversalEvent.UniversalEventData universalEvent = _mainService.UniversalEventDataFromXmlString(universalResponse?.Data?.OuterXml ?? string.Empty);
                            CargowiseLibrary.UniversalEvent.Context[] contextCollection = universalEvent.Event.ContextCollection;

                            var processingStatusCode = contextCollection.FirstOrDefault(context => context.Type?.Value?.ToString() == "ProcessingStatusCode");
                            var processingLogs = contextCollection.FirstOrDefault(context => context.Type?.Value?.ToString() == "ProcessingLog");

                            // Your logic here
                            IEnumerable<string> messages = processingLogs?.Value
                                .Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries)
                                .Where(line => line.Contains("Warning") || line.Contains("Error"))
                                .Select(line => ExtractMessage(line.Trim()))
                                .Distinct()
                                .ToList() ?? Enumerable.Empty<string>();

                            if (processingStatusCode?.Value != null && (processingStatusCode.Value.Contains("PRS") || processingStatusCode.Value.Contains("WAR")))
                            {
                                // Request the shipment from CW to update the data
                                _universalShipmentService.RequestShipmentsFromCW(new List<string> { shipmentKey });

                                // Get existing data
                                CargowiseUniversalShipment cargowiseUniversalShipment = _universalShipmentsRepository.GetUniversalShipmentByShipmentNo(shipmentKey);
                                CargowiseBookingShipment existingShipInstruction = _shipInstructionRepository.GetShipInstructionByBookNo(shipmentKey);

                                // Map to ship instruction
                                existingShipInstruction = MapBookingFromShipmentAndConsol(cargowiseUniversalShipment, existingShipInstruction);
                                existingShipInstruction.VendorField = vendorField;

                                // Update to shipping instruction
                                _shipInstructionRepository.UpdateShipInstruction(existingShipInstruction);

                                return new { Key = shipmentKey, Error = false, Message = messages };
                            }
                            else
                            {
                                return new { Error = true, Message = messages };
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

        private DateTime? TryParseDate(string date)
        {
            return DateTime.TryParse(date, out var parsed) ? parsed : (DateTime?)null;
        }

        private string CreateRandomTokenWithVendorInfo(string vendorEmail, string vendorName)
        {
            var tokenData = new
            {
                Token = Convert.ToHexString(RandomNumberGenerator.GetBytes(64)),
                VendorEmail = vendorEmail,
                VendorName = vendorName,
                CreatedAt = DateTime.UtcNow
            };

            // Encode token data as JSON then Base64
            string jsonToken = JsonSerializer.Serialize(tokenData);
            return Convert.ToBase64String(Encoding.UTF8.GetBytes(jsonToken));
        }

        public dynamic DecodeTokenWithVendorInfo(string token)
        {
            try
            {
                byte[] decodedBytes = Convert.FromBase64String(token);
                string jsonToken = Encoding.UTF8.GetString(decodedBytes);
                return JsonSerializer.Deserialize<dynamic>(jsonToken);
            }
            catch
            {
                throw new UnauthorizedAccessException("Invalid token format.");
            }
        }
        #endregion
    }
}
