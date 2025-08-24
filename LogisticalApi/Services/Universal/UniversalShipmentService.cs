using CargowiseLibrary.UniversalShipment;
using LogisticalApi.Models;
using LogisticalApi.Models.CargowiseData;
using LogisticalApi.Repositories.Interface;
using LogisticalApi.Services.Interface;
using MongoDB.Driver.Linq;
using LogisticalApi.Dtos.Pagination;
using LogisticalApi.Dtos;
using MongoDB.Driver;
using Renci.SshNet;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using System.Text;
using LogisticalApi.Helpers;
using System.IO.Compression;
using System.Xml.Linq;
using LogisticalApi.Models.Settings;
using Microsoft.Extensions.Options;
using Renci.SshNet.Common;
using System.Xml;
using System.Runtime.Intrinsics.X86;
using LogisticalApi.Dtos.LastMilestone;
using Stripe;
using System.IO;
using Google.Apis.Calendar.v3.Data;
using Renci.SshNet.Sftp;
using DocumentFormat.OpenXml.Bibliography;
using Org.BouncyCastle.Asn1.Cmp;
using LogisticalApi.Models.Staff;
using System.Diagnostics;
using System.Linq;
using DocumentFormat.OpenXml;

namespace LogisticalApi.Services.Universal
{
    public class UniversalShipmentService : IUniversalShipmentService
    {
        private readonly IMDbUniversalShipmentsRepository _universalShipmentsRepository;
        private readonly SftpInboundSettings _sftpInboundSettings;
        private readonly IMainService _mainService;
        private readonly ILogger<UniversalShipmentService> _logger;
        private readonly IMDbVendorBookingRepository _mDbVendorBookingRepository;
        private readonly IContainerService _containerService;
        private readonly AppSettings _appSettings;
        private readonly SftpHelper _sftpHelper;
        private readonly IMDbNativeStaffRepository _staffRepository;
        private readonly IMDbNativeCompanyRepository _nativeCompanyRepository;

        public UniversalShipmentService(
            IOptions<AppSettings> appSettings,
            IMDbUniversalShipmentsRepository universalShipmentsRepository,
            IMDbFileUploadRepository fileUploadRepository,
            IOptions<SftpInboundSettings> sftpInboundSettings,
            IMainService mainService,
            IMDbVendorBookingRepository mDbVendorBookingRepository,
            IContainerService containerService,
            IMDbNativeStaffRepository staffRepository,
            IMDbNativeCompanyRepository nativeCompanyRepository,
            ILogger<UniversalShipmentService> logger,
            SftpHelper sftpHelper
            )

        {
            _appSettings = appSettings.Value;
            _universalShipmentsRepository = universalShipmentsRepository;
            _sftpInboundSettings = sftpInboundSettings.Value;
            _mainService = mainService;
            _mDbVendorBookingRepository = mDbVendorBookingRepository;
            _containerService = containerService;
            _staffRepository = staffRepository;
            _nativeCompanyRepository = nativeCompanyRepository;
            _logger = logger;
            _sftpHelper = sftpHelper;
        }

        public async Task<IEnumerable<LoglinesShipment>> GetUniversalShipments(CurrentStaff staff, PaginationFilterDto? filter, DashboardFilterDto? dashboardFilter, ShipmentFilterDetailDto? shipmentFilterDetail)
        {
            List<LoglinesShipment> loglinesShipments = new List<LoglinesShipment>();

            IEnumerable<CargowiseUniversalShipment> Shipments = await _universalShipmentsRepository.GetUniversalShipments(staff, filter, dashboardFilter, shipmentFilterDetail);

            foreach (var ship in Shipments)
            {
                LoglinesShipment shipment = new LoglinesShipment();
                Shipment cw = ship.UniversalShipmentData.Shipment;

                shipment.ShipmentID = cw?.DataContext?.DataSourceCollection?
                        .Where(dc => dc.Type?.ToLower() == "forwardingshipment")
                        .Select(dc => dc.Key)
                        .FirstOrDefault() ?? string.Empty;
                var subShipment = cw?.SubShipmentCollection?
                        .FirstOrDefault(s => s.DataContext?.DataSourceCollection?
                        .Any(si => si.Type?.ToLower() == "forwardingshipment" && si.Key == shipment.ShipmentID) == true);

                //if (subShipment == null) continue;
                shipment.ShipperRef = subShipment?.AgentsReference ?? cw?.AgentsReference ?? string.Empty;
                shipment.ConsignorName = subShipment?.OrganizationAddressCollection?
                  .Where(oa => oa.AddressType.ToLower() == "consignorpickupdeliveryaddress")
                  .Select(oa => oa.CompanyName)
                  .FirstOrDefault() ?? cw?.OrganizationAddressCollection?
                  .Where(oa => oa.AddressType.ToLower() == "consignorpickupdeliveryaddress")
                  .Select(oa => oa.CompanyName)
                  .FirstOrDefault() ?? string.Empty;
                shipment.Exception = subShipment?.ExceptionCollection?
                    .OrderByDescending(e => e.Date)
                    .FirstOrDefault()?.Type ??
                    cw.ExceptionCollection?
                    .OrderByDescending(e => e.Date)
                    .FirstOrDefault()?.Type ?? string.Empty;
                shipment.ActualDate = subShipment?.DateCollection?
                    .FirstOrDefault(dc => dc.Type == DateType.Departure)?.Value ??
                    cw?.DateCollection?
                    .FirstOrDefault(dc => dc.Type == DateType.Departure)?.Value ?? string.Empty;

                var topMilestone = (subShipment?.MilestoneCollection ?? Enumerable.Empty<Milestone>())
                    .Concat(cw?.MilestoneCollection ?? Enumerable.Empty<Milestone>())
                    .Select(m => new
                    {
                        Milestone = m,
                        ActualDate = TryParseDate(m.ActualDate),
                        EstimatedDate = TryParseDate(m.EstimatedDate),
                        Sequence = m.Sequence
                    })
                    .OrderByDescending(x => x.ActualDate.HasValue || x.EstimatedDate.HasValue) // prioritize milestones with dates
                    .ThenByDescending(x => x.ActualDate.HasValue) // then prioritize actual dates over estimated
                    .ThenByDescending(x => x.ActualDate ?? x.EstimatedDate) // then sort by date
                    .ThenBy(x => x.Sequence) // finally fallback to sequence if dates are missing
                    .Select(x => x.Milestone)
                    .FirstOrDefault();

                shipment.EventCode = topMilestone?.EventCode ?? "undefined";
                shipment.EventDescription = topMilestone?.Description ?? "undefined";

                var dateType = MilestoneDateType.Undefined;

                if (topMilestone != null)
                {
                    dateType = !string.IsNullOrEmpty(topMilestone.ActualDate) ? MilestoneDateType.Actual :
                               !string.IsNullOrEmpty(topMilestone.EstimatedDate) ? MilestoneDateType.Estimated :
                               MilestoneDateType.Undefined;
                }

                shipment.Status = EventStatusLookup.GetStatus(shipment.EventCode ?? "");

                shipment.MilestoneDateType = dateType;
                shipment.TextConsignee = subShipment?.OrganizationAddressCollection?.FirstOrDefault(oc => oc.AddressType.ToLower() == "consigneepickupdeliveryaddress")?.CompanyName ?? cw?.OrganizationAddressCollection?.FirstOrDefault(oc => oc.AddressType == "consigneepickupdeliveryaddress")?.CompanyName ?? string.Empty;
                shipment.OriginPortCode = subShipment?.PortOfOrigin?.Code ?? cw?.PortOfOrigin?.Code ?? string.Empty;
                shipment.OriginPortName = subShipment?.PortOfOrigin?.Name ?? cw?.PortOfOrigin?.Name ?? string.Empty;
                shipment.DatesETDShipment = subShipment?.DateCollection?.FirstOrDefault(dc => dc.Type == DateType.Departure)?.Value ?? cw?.DateCollection?.FirstOrDefault(dc => dc.Type == DateType.Departure)?.Value ?? string.Empty;
                shipment.DestinationPortCode = subShipment?.PortOfDestination?.Code ?? cw?.PortOfDestination?.Code ?? string.Empty;
                shipment.DestinationPortName = subShipment?.PortOfDestination?.Name ?? cw?.PortOfDestination?.Name ?? string.Empty;
                shipment.DatesETAShipment = subShipment?.DateCollection?.FirstOrDefault(dc => dc.Type == DateType.Arrival)?.Value ?? cw?.DateCollection?.FirstOrDefault(dc => dc.Type == DateType.Arrival)?.Value ?? string.Empty;
                shipment.NumericTotalNumberOfOuterPacks = subShipment?.OuterPacks ?? cw?.OuterPacks ?? 0;
                shipment.TextOuterPacksUnitCode = subShipment?.OuterPacksPackageType?.Code ?? cw?.OuterPacksPackageType?.Code ?? string.Empty;
                shipment.TextOuterPacksUnitDesc = subShipment?.OuterPacksPackageType?.Description ?? cw?.OuterPacksPackageType?.Description ?? string.Empty;
                shipment.WeightMeasure = subShipment?.TotalWeight ?? cw.TotalWeight;
                shipment.WeightUnitCode = subShipment?.TotalWeightUnit?.Code ?? cw?.TotalWeightUnit?.Code ?? string.Empty;
                shipment.WeightUnitDesc = subShipment?.TotalWeightUnit?.Description ?? cw?.TotalWeightUnit?.Description ?? string.Empty;
                shipment.VolumeMeasure = subShipment?.TotalVolume ?? cw.TotalVolume;
                shipment.VolumeUnitCode = subShipment?.TotalVolumeUnit.Code ?? cw?.TotalVolumeUnit?.Code ?? string.Empty;
                shipment.VolumeUnitDesc = subShipment?.TotalVolumeUnit.Description ?? cw?.TotalVolumeUnit?.Description ?? string.Empty;
                shipment.TextOrderReferences = subShipment?.LocalProcessing?.OrderNumberCollection?.FirstOrDefault(on => on.Sequence == 1)?.OrderReference ?? cw?.LocalProcessing?.OrderNumberCollection?.FirstOrDefault(on => on.Sequence == 1)?.OrderReference ?? string.Empty;

                shipment.ETDArrivalConsol = subShipment?.DateCollection?.FirstOrDefault(d => d.Type == DateType.Departure)?.Value ?? cw?.DateCollection?.FirstOrDefault(d => d.Type == DateType.Departure)?.Value ?? string.Empty;
                shipment.ETDInternationalArrivalConsol = shipment.ETDArrivalConsol ?? string.Empty;
                shipment.ETAArrivalConsol = subShipment?.DateCollection?.FirstOrDefault(d => d.Type == DateType.Arrival)?.Value ?? cw?.DateCollection?.FirstOrDefault(d => d.Type == DateType.Arrival)?.Value ?? string.Empty;
                shipment.ETAInternationalArrivalConsol = shipment.ETAArrivalConsol ?? string.Empty;
                shipment.Packs = cw.TotalNoOfPacks;
                shipment.GoodsDescription = subShipment?.GoodsDescription ?? cw.GoodsDescription ?? string.Empty;
                shipment.LoadPortCodeArrivalConsol = subShipment?.PortOfLoading?.Code ?? cw?.PortOfLoading?.Code ?? string.Empty;
                shipment.LoadPortArrivalConsol = subShipment?.PortOfLoading?.Name ?? cw?.PortOfLoading?.Name ?? string.Empty;
                shipment.DischargePortCodeArrivalConsol = subShipment?.PortOfDischarge?.Code ?? cw?.PortOfDischarge?.Code ?? string.Empty;
                shipment.DischargePortArrivalConsol = subShipment?.PortOfDischarge?.Name ?? cw?.PortOfDischarge?.Name ?? string.Empty;
                //shipment.ActualTimeOfDeparture = cw.TransportLegCollection.TransportLeg.FirstOrDefault(tl => tl.)
                shipment.VoyageFlightTruckJourney = subShipment?.VoyageFlightNo ?? cw?.VoyageFlightNo ?? string.Empty;
                //shipment.CarrierArrivalConsol = subShipment?.TransportLegCollection.TransportLeg.FirstOrDefault(tl => tl.)
                //shipment.CarrierInternationalArrivalConsol
                //shipment.ArrivalCTO = subShipment?.ContainerCollection.Container.FirstOrDefault(cc => cc.ar)
                //shipment.InternationalArrivalCTO
                shipment.TransportModeCode = subShipment?.TransportMode?.Code ?? cw?.TransportMode?.Code ?? string.Empty;
                shipment.TransportModeDescription = subShipment?.TransportMode?.Description ?? cw?.TransportMode?.Description ?? string.Empty;
                shipment.FlagBooking = subShipment?.IsBooking ?? cw?.IsBooking ?? false;
                shipment.FlagCanceledStatus = subShipment?.IsCancelled ?? cw?.IsCancelled ?? false;
                shipment.FlagDirect = subShipment?.IsDirectBooking ?? cw?.IsDirectBooking ?? false;
                shipment.FlagIsCFSRegistered = subShipment?.IsCFSRegistered ?? cw?.IsCFSRegistered ?? false;
                shipment.FlagIsHighRisk = subShipment?.IsHighRisk ?? cw?.IsHighRisk ?? false;
                shipment.FlagIsNeutralMaster = subShipment?.IsNeutralMaster?.Value ?? cw?.IsNeutralMaster?.Value ?? false;
                shipment.FlagIsShipping = subShipment?.IsShipping ?? cw?.IsShipping ?? false;
                shipment.FlagIsSplitShipment = subShipment?.IsSplitShipment ?? cw?.IsSplitShipment ?? false;
                shipment.DatesBookedDate = subShipment?.DateCollection?.FirstOrDefault(dc => dc.Type == DateType.BookingConfirmed)?.Value ?? cw?.DateCollection?.FirstOrDefault(dc => dc.Type == DateType.BookingConfirmed)?.Value ?? string.Empty;
                shipment.DatesExportReceivingDepotDispatchRequested = subShipment?.DateCollection?.FirstOrDefault(dc => dc.Type == DateType.PickupDispatchRequested)?.Value ?? cw?.DateCollection?.FirstOrDefault(dc => dc.Type == DateType.PickupDispatchRequested)?.Value ?? string.Empty;
                shipment.DatesExportReceivingDepotReceiptRequested = subShipment?.DateCollection?.FirstOrDefault(dc => dc.Type == DateType.PickupReceiptRequested)?.Value ?? cw?.DateCollection?.FirstOrDefault(dc => dc.Type == DateType.PickupReceiptRequested)?.Value ?? string.Empty;
                shipment.DatesImportReleaseDepotDispatchRequested = subShipment?.DateCollection?.FirstOrDefault(dc => dc.Type == DateType.DeliveryDispatchRequested)?.Value ?? cw?.DateCollection?.FirstOrDefault(dc => dc.Type == DateType.DeliveryDispatchRequested)?.Value ?? string.Empty;
                shipment.DatesImportReleaseDepotReceiptRequested = subShipment?.DateCollection?.FirstOrDefault(dc => dc.Type == DateType.DeliveryReceiptRequested)?.Value ?? cw?.DateCollection?.FirstOrDefault(dc => dc.Type == DateType.DeliveryReceiptRequested)?.Value ?? string.Empty;
                shipment.DatesIssueDate = subShipment?.DateCollection?.FirstOrDefault(dc => dc.Type == DateType.BillIssued)?.Value ?? cw?.DateCollection?.FirstOrDefault(dc => dc.Type == DateType.BillIssued)?.Value ?? string.Empty;
                shipment.DatesOnBoardDate = subShipment?.DateCollection?.FirstOrDefault(dc => dc.Type == DateType.ShippedOnBoard)?.Value ?? cw?.DateCollection?.FirstOrDefault(dc => dc.Type == DateType.ShippedOnBoard)?.Value ?? string.Empty;
                shipment.NumericCopyBills = subShipment?.NoCopyBills ?? cw?.NoCopyBills ?? 0;
                shipment.NumericGoodsValue = subShipment?.GoodsValue ?? cw?.GoodsValue ?? 0m;
                shipment.NumericInsuranceValue = subShipment?.InsuranceValue ?? cw?.InsuranceValue ?? 0m;
                shipment.NumericOriginalBills = subShipment?.NoOriginalBills ?? cw?.NoOriginalBills ?? 0;
                shipment.NumericPackingOrder = subShipment?.PackingOrder ?? cw?.PackingOrder ?? 0;
                shipment.NumericShipperCODAmount = subShipment?.ShipperCODAmount ?? cw?.ShipperCODAmount ?? 0m;
                shipment.TextChargesApply = subShipment?.ActualChargeable ?? cw?.ActualChargeable ?? 0m;
                shipment.TextConsigneeDeliveryAddress = subShipment?.OrganizationAddressCollection?.FirstOrDefault(oc => oc.AddressType == "ConsigneePickupDeliveryAddress")?.Address1 ?? cw?.OrganizationAddressCollection?.FirstOrDefault(oc => oc.AddressType == "ConsigneePickupDeliveryAddress")?.Address1 ?? string.Empty;
                shipment.TextConsignor = subShipment?.OrganizationAddressCollection?.FirstOrDefault(oc => oc.AddressType == "ConsignorDocumentaryAddress")?.CompanyName ?? cw?.OrganizationAddressCollection?.FirstOrDefault(oc => oc.AddressType == "ConsignorDocumentaryAddress")?.CompanyName ?? string.Empty;
                shipment.TextConsignorPickupAddress = subShipment?.OrganizationAddressCollection?.FirstOrDefault(oc => oc.AddressType == "ConsignorPickupDeliveryAddress")?.Address1 ?? cw?.OrganizationAddressCollection?.FirstOrDefault(oc => oc.AddressType == "ConsignorPickupDeliveryAddress")?.Address1 ?? string.Empty;
                shipment.TextContainerMode = subShipment?.ContainerMode?.Description ?? cw?.ContainerMode.Description ?? string.Empty;
                shipment.TextGoodsValueCurrency = subShipment?.GoodsValueCurrency?.Description ?? cw?.GoodsValueCurrency?.Description ?? string.Empty;
                shipment.TextINCOTerm = subShipment?.ShipmentIncoTerm?.Description ?? cw?.ShipmentIncoTerm?.Description ?? string.Empty;
                shipment.TextInsuranceValueCurrency = subShipment?.InsuranceValueCurrency?.Code ?? cw?.InsuranceValueCurrency?.Code ?? string.Empty;
                shipment.TextServiceLevel = subShipment?.ServiceLevel?.Code ?? cw?.ServiceLevel?.Code ?? string.Empty;
                shipment.TextShipmentType = subShipment?.ShipmentType?.Code ?? cw?.ShipmentType?.Code ?? string.Empty;
                shipment.TextShippedOnBoardType = subShipment?.ShippedOnBoard.Code ?? cw?.ShippedOnBoard?.Code ?? string.Empty;
                shipment.TextShippingPaymentTerms = subShipment?.ShipmentIncoTerm?.Code ?? cw?.ShipmentIncoTerm?.Code ?? string.Empty;
                shipment.TextTransportMode = subShipment?.TransportMode.Description ?? cw?.TransportMode?.Description ?? string.Empty;
                shipment.TextAutoratingMode1 = subShipment?.ServiceLevel?.Code ?? cw?.ServiceLevel?.Code ?? string.Empty;
                shipment.TextAutoratingMode2 = subShipment?.ServiceLevel?.Code ?? cw?.ServiceLevel?.Code ?? string.Empty;
                shipment.TextAutoratingMode3 = subShipment?.ServiceLevel?.Code ?? cw?.ServiceLevel?.Code ?? string.Empty;
                shipment.TextCommunityTransitStatus = subShipment?.CommunityTransitStatus.Code ?? cw?.CommunityTransitStatus?.Code ?? string.Empty;
                shipment.TextConsigneeCode = subShipment?.OrganizationAddressCollection?.FirstOrDefault(oc => oc.AddressType == "ConsigneeDocumentaryAddress")?.OrganizationCode ?? cw?.OrganizationAddressCollection?.FirstOrDefault(oc => oc.AddressType == "ConsigneeDocumentaryAddress")?.OrganizationCode ?? string.Empty;
                shipment.TextConsigneeName = subShipment?.OrganizationAddressCollection?.FirstOrDefault(oc => oc.AddressType == "ConsigneeDocumentaryAddress")?.CompanyName ?? cw?.OrganizationAddressCollection?.FirstOrDefault(oc => oc.AddressType == "ConsigneeDocumentaryAddress")?.CompanyName ?? string.Empty;
                shipment.TextConsignorCode = subShipment?.OrganizationAddressCollection?.FirstOrDefault(oc => oc.AddressType == "ConsignorDocumentaryAddress")?.OrganizationCode ?? cw?.OrganizationAddressCollection?.FirstOrDefault(oc => oc.AddressType == "ConsignorDocumentaryAddress")?.OrganizationCode ?? string.Empty;
                shipment.TextConsignor = subShipment?.OrganizationAddressCollection?.FirstOrDefault(oc => oc.AddressType == "ConsignorDocumentaryAddress")?.CompanyName ?? cw?.OrganizationAddressCollection?.FirstOrDefault(oc => oc.AddressType == "ConsignorDocumentaryAddress")?.CompanyName ?? string.Empty;
                shipment.TextDomesticPaymentTerms = subShipment?.ShipmentIncoTerm?.Code ?? cw?.ShipmentIncoTerm?.Code ?? string.Empty;
                shipment.TextHouseBill = subShipment?.WayBillNumber ?? cw?.WayBillNumber ?? string.Empty;
                shipment.TextHouseBillType = subShipment?.HouseBillOfLadingType?.Code ?? cw?.HouseBillOfLadingType?.Code ?? string.Empty;
                shipment.TextInterimReceipt = subShipment?.InterimReceiptNumber ?? cw?.InterimReceiptNumber ?? string.Empty;
                shipment.TextOwnersRef = subShipment?.OwnerRef ?? cw?.OwnerRef ?? string.Empty;
                shipment.TextPickupAddressCode = subShipment?.OrganizationAddressCollection?.FirstOrDefault(address => address.AddressType == "ConsignorPickupDeliveryAddress")?.OrganizationCode ?? cw?.OrganizationAddressCollection?.FirstOrDefault(address => address.AddressType == "ConsignorPickupDeliveryAddress")?.OrganizationCode ?? string.Empty;
                shipment.TextPickupAddressName = subShipment?.OrganizationAddressCollection?.FirstOrDefault(address => address.AddressType == "ConsignorPickupDeliveryAddress")?.CompanyName ?? cw?.OrganizationAddressCollection?.FirstOrDefault(address => address.AddressType == "ConsignorPickupDeliveryAddress")?.CompanyName ?? string.Empty;
                shipment.TextReleaseType = subShipment?.ReleaseType.Code ?? cw?.ReleaseType.Code ?? string.Empty;
                shipment.TextScreening = subShipment?.ScreeningStatus.Code ?? cw?.ScreeningStatus.Code ?? string.Empty;
                shipment.TextWarehouseLocation = subShipment?.WarehouseLocation ?? cw?.WarehouseLocation ?? string.Empty;

                LoglinesShipmentAction action = new LoglinesShipmentAction();
                //action.Container
                //action.Filters
                //action.NewBooking
                //action.ViewDetails
                //action.BookAgain
                //action.ViewRelatedEDocs
                //action.DownloadEDocs
                //action.ViewTrack
                //action.ViewEDocs
                //action.ViewMessages
                //action.ViewNotes
                //action.ViewDocuments
                //action.ViewMilestone
                //action.ViewEvent
                //action.ExportToExcel
                //action.ConfigureColumns
                shipment.Actions = action;

                LoglinesShipmentActionContainer actionContainer = new LoglinesShipmentActionContainer();
                //actionContainer.Container
                //actionContainer.ContainerType
                //actionContainer.ContainerMode
                //actionContainer.ContainerID
                //actionContainer.Weight
                //actionContainer.Carrier
                //actionContainer.Vessel
                //actionContainer.VoyageFlightNoTruckRef
                //actionContainer.GrossWeightVerificationMethod
                //actionContainer.LastEditTime
                //actionContainer.TrackingHistoryMilestone
                action.ActionContainer = actionContainer;


                loglinesShipments.Add(shipment);
            }


            return loglinesShipments;
        }

        public LoglinesShipmentDetails GetLogisticalShipment(string shipmentNo)
        {
            LoglinesShipmentDetails details = new LoglinesShipmentDetails();
            LoglinesShipment shipmentSummary = new LoglinesShipment();
            CargowiseUniversalShipment cwShipment = _universalShipmentsRepository.GetUniversalShipmentByShipmentNo(shipmentNo);

            Shipment cw = cwShipment.UniversalShipmentData.Shipment;

            var subShipment = cw?.SubShipmentCollection?.FirstOrDefault(s => s.DataContext?.DataSourceCollection?
                        .Where(dc => dc.Type?.ToLower() == "forwardingshipment")
                        .Select(dc => dc.Key)
                        .FirstOrDefault() == shipmentNo);
            var shipId = cw?.DataContext?.DataSourceCollection?
                    .Where(dc => dc.Type?.ToLower() == "forwardingshipment")
                    .Select(dc => dc.Key)
                    .FirstOrDefault() ?? string.Empty;
            details.HouseBill = subShipment?.WayBillNumber ?? cw?.WayBillNumber ?? string.Empty;
            details.ShippersRef = cw?.AgentsReference ?? subShipment?.AgentsReference ?? string.Empty;
            details.OrderRef = subShipment?.LocalProcessing?.OrderNumberCollection?.FirstOrDefault(on => on.Sequence == 1)?.OrderReference ?? cw?.LocalProcessing?.OrderNumberCollection?.FirstOrDefault(on => on.Sequence == 1)?.OrderReference ?? string.Empty;
            details.TransportMode = cw?.TransportMode?.Code + ", " + cw?.TransportMode?.Description ?? subShipment?.TransportMode?.Code + " - " + subShipment?.TransportMode.Description ?? string.Empty;
            details.ContainerMode = cw?.ContainerMode?.Code + ",  " + cw?.ContainerMode?.Description ?? subShipment?.ContainerMode?.Code + " - " + subShipment?.ContainerMode.Description ?? string.Empty;
            details.ServiceLevelCode = subShipment?.ServiceLevel?.Code ?? cw?.ServiceLevel?.Code ?? string.Empty;
            details.ServiceLevelDescription = subShipment?.ServiceLevel?.Description ?? cw?.ServiceLevel?.Description ?? string.Empty;
            details.GoodsDescription = subShipment?.GoodsDescription ?? cw?.GoodsDescription ?? string.Empty;
            details.Packs = subShipment?.OuterPacks ?? cw?.OuterPacks ?? 0;
            details.OuterPacksUnitCode = subShipment?.OuterPacksPackageType?.Code ?? cw?.OuterPacksPackageType?.Code ?? string.Empty;
            details.OuterPacksUnitDescription = subShipment?.OuterPacksPackageType?.Description ?? cw?.OuterPacksPackageType?.Description ?? string.Empty;
            details.TotalWeight = subShipment?.TotalWeight ?? cw?.TotalWeight ?? 0;
            details.TotalWeightUnit = subShipment?.TotalWeightUnit?.Code ?? cw?.TotalWeightUnit?.Code ?? string.Empty;
            details.TotalVolume = subShipment?.TotalVolume ?? cw?.TotalVolume ?? 0;
            details.TotalVolumeUnit = subShipment?.TotalVolumeUnit?.Code ?? cw?.TotalVolumeUnit?.Code ?? string.Empty;
            //details.ChargeableWeightOrVolume = cw?.DocumentedChargeable ?? subShipment?.ActualChargeable ?? 0m;

            LoglinesShipmentCharges charges = new LoglinesShipmentCharges();
            charges.INCOTerm = subShipment?.ShipmentIncoTerm?.Description ?? cw?.ShipmentIncoTerm?.Description ?? string.Empty;
            charges.GoodsValue = subShipment?.GoodsValue ?? cw?.GoodsValue ?? 0m;
            charges.GoodsValueCurrencyCode = subShipment?.GoodsValueCurrency?.Code ?? cw?.GoodsValueCurrency?.Code ?? string.Empty;
            charges.GoodsValueCurrencyDescription = subShipment?.GoodsValueCurrency?.Description ?? cw?.GoodsValueCurrency?.Description ?? string.Empty;
            charges.AdditionalTerms = subShipment?.AdditionalTerms ?? cw?.AdditionalTerms ?? string.Empty;
            charges.InsuranceValue = subShipment?.InsuranceValue ?? cw?.InsuranceValue ?? 0m;
            charges.InsuranceValueCurrencyCode = subShipment?.InsuranceValueCurrency?.Code ?? cw?.InsuranceValueCurrency?.Code ?? string.Empty;
            charges.InsuranceValueCurrencyDescription = subShipment?.InsuranceValueCurrency?.Description ?? cw?.InsuranceValueCurrency?.Description ?? string.Empty;
            charges.ChargesApply = subShipment?.HBLAWBChargesDisplay?.Description ?? cw?.HBLAWBChargesDisplay?.Description ?? string.Empty;
            details.Charges = charges;

            LoglinesShipmentOrigin origin = new LoglinesShipmentOrigin();
            origin.PortName = subShipment?.PortOfOrigin?.Name ?? cw?.PortOfOrigin?.Name ?? string.Empty;
            origin.ETDShipment = subShipment?.DateCollection?.FirstOrDefault(dc => dc.Type == DateType.Departure)?.Value ?? cw?.DateCollection?.FirstOrDefault(dc => dc.Type == DateType.Departure)?.Value ?? string.Empty;
            origin.EstimatedPickup = subShipment?.LocalProcessing?.EstimatedPickup ?? cw?.LocalProcessing?.EstimatedPickup ?? string.Empty;
            origin.PicRequiredBy = subShipment?.LocalProcessing?.PickupRequiredBy ?? cw?.LocalProcessing?.PickupRequiredBy ?? string.Empty;
            origin.PickupTrnAdvised = subShipment?.LocalProcessing?.PickupCartageAdvised ?? cw?.LocalProcessing?.PickupCartageAdvised ?? string.Empty;
            //origin.ActualPickup = subShipment?.TransportLegCollection.TransportLeg.FirstOrDefault()?.ActualDeparture ?? cw?.TransportLegCollection?.TransportLeg.FirstOrDefault()?.ActualDeparture ?? string.Empty;
            details.Origin = origin;

            LoglinesShipmentDestination destination = new LoglinesShipmentDestination();
            destination.PortName = subShipment?.PortOfDestination?.Name ?? cw?.PortOfDestination?.Name ?? string.Empty;
            destination.ETAShipment = subShipment?.DateCollection?.FirstOrDefault(dc => dc.Type == DateType.Arrival)?.Value ?? cw?.DateCollection?.FirstOrDefault(dc => dc.Type == DateType.Arrival)?.Value ?? string.Empty;
            destination.EstimatedDelivery = subShipment?.LocalProcessing?.EstimatedDelivery ?? cw?.LocalProcessing?.EstimatedDelivery ?? string.Empty;
            destination.DlvRequiredBy = subShipment?.LocalProcessing?.DeliveryRequiredBy ?? cw?.LocalProcessing?.DeliveryRequiredBy ?? string.Empty;
            destination.DeliveryPortTransportAdvised = subShipment?.LocalProcessing?.DeliveryCartageAdvised ?? cw?.LocalProcessing?.DeliveryCartageAdvised ?? string.Empty;
            //destination.DeliveryDate = subShipment?.TransportLegCollection.TransportLeg.LastOrDefault()?.ActualArrival ?? cw?.TransportLegCollection?.TransportLeg.LastOrDefault()?.ActualArrival ?? string.Empty;
            details.Destination = destination;

            LoglinesShipmentDetailsNotes notes = new LoglinesShipmentDetailsNotes();
            notes.SpecialInstructions = cw?.NoteCollection?.Note.FirstOrDefault(nt => nt.Description == "Special Instructions")?.NoteText ?? string.Empty;
            notes.DetailedGoodsDesc = cw?.NoteCollection?.Note.FirstOrDefault(nt => nt.Description == "Detailed Goods Description")?.NoteText ?? string.Empty;
            notes.MarksAndNumbers = cw?.NoteCollection?.Note.FirstOrDefault(nt => nt.Description == "Marks &amp; Numbers")?.NoteText ?? string.Empty;
            details.Notes = notes;

            LoglinesShipmentAddress consignorPickupAddress = new LoglinesShipmentAddress();
            var consignorPickupDeliveryAddressOrg = subShipment?.OrganizationAddressCollection.FirstOrDefault(oa => oa.AddressType == "ConsignorPickupDeliveryAddress") ?? cw?.OrganizationAddressCollection.FirstOrDefault(oa => oa.AddressType == "ConsignorPickupDeliveryAddress");
            consignorPickupAddress.Company = consignorPickupDeliveryAddressOrg?.CompanyName ?? string.Empty;
            consignorPickupAddress.Address1 = consignorPickupDeliveryAddressOrg?.Address1 ?? string.Empty;
            consignorPickupAddress.Address2 = consignorPickupDeliveryAddressOrg?.Address2 ?? string.Empty;
            consignorPickupAddress.City = consignorPickupDeliveryAddressOrg?.City ?? string.Empty;
            consignorPickupAddress.State = consignorPickupDeliveryAddressOrg?.State;
            consignorPickupAddress.PostCode = consignorPickupDeliveryAddressOrg?.Postcode ?? string.Empty;
            consignorPickupAddress.CountryCode = consignorPickupDeliveryAddressOrg?.Country.Code ?? string.Empty;
            consignorPickupAddress.CountryName = consignorPickupDeliveryAddressOrg?.Country.Name ?? string.Empty;
            consignorPickupAddress.ContactName = consignorPickupDeliveryAddressOrg?.Contact ?? string.Empty;
            consignorPickupAddress.ContactPhoneNumber = consignorPickupDeliveryAddressOrg?.Phone ?? string.Empty;
            consignorPickupAddress.ContactMobileNumber = consignorPickupDeliveryAddressOrg?.Mobile ?? string.Empty;
            consignorPickupAddress.ContactEmailAddress = consignorPickupDeliveryAddressOrg?.Email ?? string.Empty;
            details.ConsignorPickupAddress = consignorPickupAddress;

            LoglinesShipmentAddress consignorDocumentaryAddress = new LoglinesShipmentAddress();
            var consignorDocumentaryAddressOrg = subShipment?.OrganizationAddressCollection.FirstOrDefault(oa => oa.AddressType == "ConsignorDocumentaryAddress") ?? cw?.OrganizationAddressCollection.FirstOrDefault(oa => oa.AddressType == "ConsignorDocumentaryAddress");
            consignorDocumentaryAddress.Company = consignorDocumentaryAddressOrg?.CompanyName ?? string.Empty;
            consignorDocumentaryAddress.Address1 = consignorDocumentaryAddressOrg?.Address1 ?? string.Empty;
            consignorDocumentaryAddress.Address2 = consignorDocumentaryAddressOrg?.Address2 ?? string.Empty;
            consignorDocumentaryAddress.City = consignorDocumentaryAddressOrg?.City ?? string.Empty;
            consignorDocumentaryAddress.State = consignorDocumentaryAddressOrg?.State;
            consignorDocumentaryAddress.PostCode = consignorDocumentaryAddressOrg?.Postcode ?? string.Empty;
            consignorDocumentaryAddress.CountryCode = consignorDocumentaryAddressOrg?.Country.Code ?? string.Empty;
            consignorDocumentaryAddress.CountryName = consignorDocumentaryAddressOrg?.Country.Name ?? string.Empty;
            consignorDocumentaryAddress.ContactName = consignorDocumentaryAddressOrg?.Contact ?? string.Empty;
            consignorDocumentaryAddress.ContactPhoneNumber = consignorDocumentaryAddressOrg?.Phone ?? string.Empty;
            consignorDocumentaryAddress.ContactMobileNumber = consignorDocumentaryAddressOrg?.Mobile ?? string.Empty;
            consignorDocumentaryAddress.ContactEmailAddress = consignorDocumentaryAddressOrg?.Email ?? string.Empty;
            details.ConsignorDocumentaryAddress = consignorDocumentaryAddress;

            LoglinesShipmentAddress consigneePickupAddress = new LoglinesShipmentAddress();
            var ConsigneePickupDeliveryAddressOrg = subShipment?.OrganizationAddressCollection?.FirstOrDefault(oa => oa.AddressType == "ConsigneePickupDeliveryAddress") ?? cw?.OrganizationAddressCollection.FirstOrDefault(oa => oa.AddressType == "ConsigneePickupDeliveryAddress");
            consigneePickupAddress.Company = ConsigneePickupDeliveryAddressOrg?.CompanyName ?? string.Empty;
            consigneePickupAddress.Address1 = ConsigneePickupDeliveryAddressOrg?.Address1 ?? string.Empty;
            consigneePickupAddress.Address2 = ConsigneePickupDeliveryAddressOrg?.Address2 ?? string.Empty;
            consigneePickupAddress.City = ConsigneePickupDeliveryAddressOrg?.City ?? string.Empty;
            consigneePickupAddress.State = ConsigneePickupDeliveryAddressOrg?.State;
            consigneePickupAddress.PostCode = ConsigneePickupDeliveryAddressOrg?.Postcode ?? string.Empty;
            consigneePickupAddress.CountryCode = ConsigneePickupDeliveryAddressOrg?.Country.Code ?? string.Empty;
            consigneePickupAddress.CountryName = ConsigneePickupDeliveryAddressOrg?.Country.Name ?? string.Empty;
            consigneePickupAddress.ContactName = ConsigneePickupDeliveryAddressOrg?.Contact ?? string.Empty;
            consigneePickupAddress.ContactPhoneNumber = ConsigneePickupDeliveryAddressOrg?.Phone ?? string.Empty;
            consigneePickupAddress.ContactMobileNumber = ConsigneePickupDeliveryAddressOrg?.Mobile ?? string.Empty;
            consigneePickupAddress.ContactEmailAddress = ConsigneePickupDeliveryAddressOrg?.Email ?? string.Empty;
            details.ConsigneePickupAddress = consigneePickupAddress;

            LoglinesShipmentAddress consigneeDocumentaryAddress = new LoglinesShipmentAddress();
            var ConsigneeDocumentaryAddressOrg = subShipment?.OrganizationAddressCollection?.FirstOrDefault(oa => oa.AddressType == "ConsigneeDocumentaryAddress") ?? cw?.OrganizationAddressCollection.FirstOrDefault(oa => oa.AddressType == "ConsigneeDocumentaryAddress");
            consigneeDocumentaryAddress.Company = ConsigneeDocumentaryAddressOrg?.CompanyName ?? string.Empty;
            consigneeDocumentaryAddress.Address1 = ConsigneeDocumentaryAddressOrg?.Address1 ?? string.Empty;
            consigneeDocumentaryAddress.Address2 = ConsigneeDocumentaryAddressOrg?.Address2 ?? string.Empty;
            consigneeDocumentaryAddress.City = ConsigneeDocumentaryAddressOrg?.City ?? string.Empty;
            consigneeDocumentaryAddress.State = ConsigneeDocumentaryAddressOrg?.State;
            consigneeDocumentaryAddress.PostCode = ConsigneeDocumentaryAddressOrg?.Postcode ?? string.Empty;
            consigneeDocumentaryAddress.CountryCode = ConsigneeDocumentaryAddressOrg?.Country.Code ?? string.Empty;
            consigneeDocumentaryAddress.CountryName = ConsigneeDocumentaryAddressOrg?.Country.Name ?? string.Empty;
            consigneeDocumentaryAddress.ContactName = ConsigneeDocumentaryAddressOrg?.Contact ?? string.Empty;
            consigneeDocumentaryAddress.ContactPhoneNumber = ConsigneeDocumentaryAddressOrg?.Phone ?? string.Empty;
            consigneeDocumentaryAddress.ContactMobileNumber = ConsigneeDocumentaryAddressOrg?.Mobile ?? string.Empty;
            consigneeDocumentaryAddress.ContactEmailAddress = ConsigneeDocumentaryAddressOrg?.Email ?? string.Empty;
            details.ConsigneeDocumentaryAddress = consigneeDocumentaryAddress;

            List<LoglinesShipmentPackLines> loglinesShipmentPackLines = new List<LoglinesShipmentPackLines>();
            PackingLine[]? packLinesCollection = subShipment?.PackingLineCollection?.PackingLine ?? cw?.PackingLineCollection?.PackingLine ?? null;
            if (packLinesCollection != null)
            {
                foreach (var pack in packLinesCollection)
                {
                    LoglinesShipmentPackLines packLines = new LoglinesShipmentPackLines();
                    packLines.OrderNumber = subShipment?.LocalProcessing?.OrderNumberCollection?.FirstOrDefault(on => on.Sequence == 1)?.OrderReference ?? cw?.LocalProcessing?.OrderNumberCollection?.FirstOrDefault(on => on.Sequence == 1)?.OrderReference ?? string.Empty;
                    packLines.PackedQuantity = pack?.PackQty ?? 0L;
                    packLines.PackTypeCode = pack?.PackType.Code ?? string.Empty;
                    packLines.PackTypeDesc = pack?.PackType.Description ?? string.Empty;
                    packLines.Length = pack?.Length ?? 0m;
                    packLines.Width = pack?.Width ?? 0m;
                    packLines.Height = pack?.Height ?? 0m;
                    packLines.UDCode = pack?.LengthUnit.Code ?? string.Empty;
                    packLines.UDDesc = pack?.LengthUnit.Description ?? string.Empty;
                    packLines.Weight = pack?.Weight ?? 0m;
                    packLines.UQWeightCode = pack?.WeightUnit.Code ?? string.Empty;
                    packLines.UQWeightDesc = pack?.WeightUnit.Description ?? string.Empty;
                    packLines.Volume = pack?.Volume ?? 0m;
                    packLines.UQVolumeCode = pack?.VolumeUnit.Code ?? string.Empty;
                    packLines.UQVolumeDesc = pack?.VolumeUnit.Description ?? string.Empty;
                    packLines.Description = pack?.GoodsDescription ?? string.Empty;
                    packLines.MarksAndNumbers = pack?.MarksAndNos ?? string.Empty;
                    packLines.LinePrice = pack?.LinePrice ?? 0m;
                    packLines.Currency = subShipment?.GoodsValueCurrency;
                    packLines.TariffNo = pack?.HarmonisedCode ?? string.Empty;
                    packLines.ContainerNo = pack?.ContainerNumber ?? string.Empty;
                    loglinesShipmentPackLines.Add(packLines);
                }
            }
            details.PackLines = loglinesShipmentPackLines;

            List<LoglinesShipmentOrders> loglinesShipmentOrders = new List<LoglinesShipmentOrders>();
            Shipment[]? relatedShipmentCollection = subShipment?.RelatedShipmentCollection ?? cw?.RelatedShipmentCollection ?? null;
            if (relatedShipmentCollection != null)
            {
                foreach (var relatedShipment in relatedShipmentCollection)
                {
                    LoglinesShipmentOrders order = new LoglinesShipmentOrders();
                    order.OrderNo = relatedShipment?.Order.OrderNumber ?? string.Empty;
                    order.SplitNumber = relatedShipment?.Order.OrderNumberSplit ?? (byte)0;
                    order.TransportMode = relatedShipment?.TransportMode.Code ?? string.Empty;
                    order.Supplier = relatedShipment?.OrganizationAddressCollection?.FirstOrDefault(oa => oa.AddressType == "GoodsAvailableAt")?.CompanyName ?? string.Empty;
                    order.Buyer = relatedShipment?.OrganizationAddressCollection?.FirstOrDefault(oa => oa.AddressType == "GoodsDeliveredTo")?.CompanyName ?? string.Empty;
                    order.Status = relatedShipment?.Order.Status.Description ?? string.Empty;
                    order.OrderDate = relatedShipment?.DateCollection?.FirstOrDefault(od => od.Type == DateType.OrderDate)?.Value ?? string.Empty;
                    order.Origin = relatedShipment?.OrganizationAddressCollection?.FirstOrDefault(oa => oa.AddressType == "GoodsAvailableAt")?.Country.Name ?? string.Empty;
                    order.Destination = relatedShipment?.OrganizationAddressCollection?.FirstOrDefault(oa => oa.AddressType == "GoodsDeliveredTo")?.Country.Name ?? string.Empty;
                    order.PacksValue = relatedShipment?.OuterPacks;
                    order.PacksCode = relatedShipment?.OuterPacksPackageType.Code ?? string.Empty;
                    loglinesShipmentOrders.Add(order);
                }
            }
            details.Orders = loglinesShipmentOrders;

            List<LoglinesShipmentTracking> loglinesShipmentTrackingList = new List<LoglinesShipmentTracking>();
            Container[]? containerCollection = subShipment?.ContainerCollection?.Container ?? cw?.ContainerCollection?.Container ?? null;
            if (containerCollection != null)
            {
                foreach (var container in containerCollection)
                {
                    LoglinesShipmentTracking loglinesShipmentTracking = new LoglinesShipmentTracking();
                    loglinesShipmentTracking.ContainerNo = container.ContainerNumber ?? string.Empty;
                    loglinesShipmentTracking.ContainerType = container?.ContainerType.Code ?? string.Empty;
                    loglinesShipmentTracking.ContainerMode = container?.FCL_LCL_AIR.Description ?? string.Empty;
                    loglinesShipmentTracking.DeliveryMode = container?.DeliveryMode ?? string.Empty;
                    loglinesShipmentTracking.RelatedShipmentNumbers = cw?.DataContext?.DataSourceCollection?
                        .Where(dc => dc.Type?.ToLower() == "forwardingshipment" && containerCollection?.FirstOrDefault()?.ContainerNumber == loglinesShipmentTracking.ContainerNo)
                        .Select(dc => dc.Key)
                        .ToList() ?? new List<string>();
                    loglinesShipmentTracking.ConsolNo = cw?.DataContext?.DataSourceCollection?
                            .Where(dc => dc.Type?.ToLower() == "forwardingconsol")
                            .Select(dc => dc.Key)
                            .FirstOrDefault() ?? string.Empty;
                    loglinesShipmentTracking.SealNo = container?.Seal ?? string.Empty;
                    loglinesShipmentTracking.VesselName = subShipment?.TransportLegCollection?.TransportLeg.FirstOrDefault(tl => tl.LegType == TransportLegLegType.Main)?.VesselName ?? string.Empty;
                    loglinesShipmentTracking.VoyageNo = subShipment?.TransportLegCollection?.TransportLeg.FirstOrDefault(tl => tl.LegType == TransportLegLegType.Main)?.VoyageFlightNo ?? string.Empty;
                    loglinesShipmentTracking.EmptyReturnedOn = container?.EmptyReturnedBy ?? string.Empty;
                    loglinesShipmentTracking.ContainerETD = subShipment?.TransportLegCollection?.TransportLeg.FirstOrDefault(tl => tl.LegType == TransportLegLegType.Main)?.EstimatedDeparture ?? string.Empty;
                    loglinesShipmentTracking.ContainerETA = subShipment?.TransportLegCollection?.TransportLeg.FirstOrDefault(tl => tl.LegType == TransportLegLegType.Main)?.EstimatedArrival ?? string.Empty;
                    loglinesShipmentTracking.ContainerActualDeparture = subShipment?.TransportLegCollection?.TransportLeg.FirstOrDefault(tl => tl.LegType == TransportLegLegType.Main)?.ActualDeparture ?? string.Empty;
                    loglinesShipmentTracking.ContainerActualArrival = subShipment?.TransportLegCollection?.TransportLeg.FirstOrDefault(tl => tl.LegType == TransportLegLegType.Main)?.ActualArrival ?? string.Empty;
                    loglinesShipmentTracking.PortOfLoadingCode = subShipment?.TransportLegCollection?.TransportLeg.FirstOrDefault(tl => tl.LegType == TransportLegLegType.Main)?.PortOfLoading.Code ?? string.Empty;
                    loglinesShipmentTracking.PortOfLoadingDesc = subShipment?.TransportLegCollection?.TransportLeg.FirstOrDefault(tl => tl.LegType == TransportLegLegType.Main)?.PortOfLoading.Name ?? string.Empty;
                    loglinesShipmentTracking.PortOfDischargeCode = subShipment?.TransportLegCollection?.TransportLeg.FirstOrDefault(tl => tl.LegType == TransportLegLegType.Main)?.PortOfDischarge.Code ?? string.Empty;
                    loglinesShipmentTracking.PortOfDischargeDesc = subShipment?.TransportLegCollection?.TransportLeg.FirstOrDefault(tl => tl.LegType == TransportLegLegType.Main)?.PortOfDischarge.Name ?? string.Empty;
                    loglinesShipmentTracking.Weight = container?.GrossWeight ?? 0;
                    loglinesShipmentTrackingList.Add(loglinesShipmentTracking);
                }
            }
            details.ShipmentTracking = loglinesShipmentTrackingList;

            // milestones
            List<LoglinesMilestoneDto> milestones = new List<LoglinesMilestoneDto>();
            Milestone[]? milestoneCollection = cw.MilestoneCollection;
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
            details.Milestones = milestones;




            return details;
        }
        public CargowiseUniversalShipment CreateUniversalShipment(CargowiseUniversalShipment CargowiseUniversalShipment)
        {
            var universalShipment = _universalShipmentsRepository.CreateUniversalShipment(CargowiseUniversalShipment);
            return universalShipment;
        }

        public CargowiseUniversalShipment UpdateUniversalShipment(CargowiseUniversalShipment CargowiseUniversalShipment)
        {
            var universalShipment = _universalShipmentsRepository.UpdateUniversalShipment(CargowiseUniversalShipment);
            return universalShipment;
        }

        public object RequestShipmentsFromCW(List<string> shipmentNo)
        {
            var companyCode = _appSettings.CWCompanyCode;
            var branchCode = _appSettings.CWBranchCode;

            return RequestShipmentsFromCW(shipmentNo, companyCode, branchCode);
        }
        public object RequestShipmentsFromCW(List<string> shipmentNo, string companyCode, string branchCode)
        {
            object shipmentCollection;
            string ftpInboundDir = _sftpInboundSettings.ShipmentInboundDir;
            List<object> shipmentErrList = new List<object>();
            int success = 0;
            int error = 0;
            string shipmentId = null;
            string xmlContent = null;
            List<object> containerCollection = new List<object>();
            var containerNumbersSet = new HashSet<string>();
            int shipmentCount = 1;
            Stopwatch totalStopwatch = new Stopwatch();
            totalStopwatch.Start();
            try
            {
                foreach (var shipment in shipmentNo)
                {
                    var uri = _appSettings.CWApi;
                    var user = _appSettings.CWUsername;
                    var pass = _appSettings.CWPassword;
                    var xmlText = @"<UniversalShipmentRequest xmlns=""http://www.cargowise.com/Schemas/Universal/2011/11"" version=""1.1"">
                        <ShipmentRequest>
                        <DataContext>
                            <DataTargetCollection>
                            <DataTarget>
                                <Type>ForwardingShipment</Type>
                                <Key>" + shipment + @"</Key>
                            </DataTarget>
                            </DataTargetCollection>

                            <Company>
                            <Code>" + companyCode?.Trim() + @"</Code>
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

                                using var reader = new StreamReader(streams);
                                string readXML = reader.ReadToEnd();
                                xmlContent = readXML;
                                string filename = $"{shipment}.xml";
                                XDocument xmlDoc = XDocument.Parse(readXML);

                                XNamespace ns = "http://www.cargowise.com/Schemas/Universal/2011/11";

                                var universalShipmentElement = xmlDoc.Root.Element(ns + "Data").Element(ns + "UniversalShipment");



                                if (universalShipmentElement != null)
                                {

                                    string universalShipmentXml = universalShipmentElement.ToString();
                                    var doc = _mainService.XmlDoc(readXML);

                                    XmlNodeList UniversalShipmentEl = doc.GetElementsByTagName("UniversalShipment");

                                    if (UniversalShipmentEl.Count > 0)
                                    {
                                        foreach (XmlElement element in UniversalShipmentEl)
                                        {
                                            UniversalShipmentData universalShipmentData = _mainService.LoadUniversalShipmentFromXMLString(element.OuterXml);
                                            CargowiseLibrary.UniversalShipment.Branch eventBranch = new CargowiseLibrary.UniversalShipment.Branch();
                                            eventBranch.Code = branchCode ?? string.Empty;
                                            eventBranch.Name = BranchLookup.GetBranchName(branchCode);
                                            universalShipmentData.Shipment.DataContext.EventBranch = eventBranch;

                                            string shipNo = null;

                                            // PATTERN 1: Standalone Shipment
                                            // - Shipment's ForwardingShipment DataSourceCollection contains **1 key**
                                            //     This key matches the current shipment (e.g., "S000099").
                                            // - SubShipmentCollection contains the same key (e.g., "S000099").
                                            //
                                            // PATTERN 2: Sub-shipment of a Master Shipment
                                            // - Shipment's ForwardingShipment DataSourceCollection contains **2 keys**
                                            //     First key: master shipment (e.g., "S000001")
                                            //     Second key: current sub-shipment (e.g., "S000099").
                                            // - SubShipmentCollection includes only the sub-shipment key (e.g., "S000099"), not the master key.
                                            //
                                            // Use this logic to distinguish whether the current shipment is standalone or part of a consolidated shipment.

                                            // Get all ForwardingShipment keys from main shipment
                                            var forwardingShipmentKeys = universalShipmentData.Shipment.DataContext?.DataSourceCollection?
                                                .Where(ds => ds.Type == "ForwardingShipment")
                                                .Select(ds => ds.Key)
                                                .ToList();

                                            // Pattern 1: Only one key
                                            if (forwardingShipmentKeys?.Count == 1)
                                            {
                                                shipNo = forwardingShipmentKeys.First();
                                            }
                                            else if (forwardingShipmentKeys?.Count > 1)
                                            {
                                                // Pattern 2: multiple keys, find sub-shipment key in SubShipmentCollection
                                                var subshipmentKeys = universalShipmentData.Shipment.SubShipmentCollection?
                                                    .SelectMany(sub => sub.DataContext?.DataSourceCollection ?? Enumerable.Empty<DataSource>())
                                                    .Where(ds => ds.Type == "ForwardingShipment")
                                                    .Select(ds => ds.Key)
                                                    .Distinct()
                                                    .ToList();

                                                shipNo = forwardingShipmentKeys.Intersect(subshipmentKeys ?? new List<string>()).FirstOrDefault();
                                            }

                                            if (shipNo != null)
                                            {
                                                CargowiseUniversalShipment cwShipment = _universalShipmentsRepository.GetUniversalShipmentByShipmentNoAndEventBranch(shipNo, eventBranch.Code);

                                                // Check whether the shipment number and branch already stored or not, if yes then update the shipment.
                                                if (cwShipment != null)
                                                {
                                                    cwShipment.UniversalShipmentData = universalShipmentData;
                                                    cwShipment.SftpFileName = "-";
                                                    UpdateUniversalShipment(cwShipment);
                                                    continue;
                                                }

                                                if (universalShipmentData.Shipment.ContainerCollection?.Container?.Length != 0)
                                                {
                                                    foreach (var container in universalShipmentData.Shipment.ContainerCollection?.Container ?? Array.Empty<Container>())
                                                    {
                                                        if (containerNumbersSet.Add(container.ContainerNumber))
                                                        {
                                                            containerCollection.Add(new
                                                            {
                                                                ContainerNumber = container.ContainerNumber,
                                                                Server = _appSettings.CWServer,
                                                                EnterpriseId = _appSettings.CWEnterpriseID,
                                                                CompanyCode = _appSettings.CWCompanyCode,
                                                            });
                                                        }
                                                    }
                                                }

                                                cwShipment = new CargowiseUniversalShipment();
                                                cwShipment.Id = new Guid();
                                                cwShipment.UniversalShipmentData = universalShipmentData;
                                                cwShipment.DataSourceShipmentKey = shipNo;
                                                cwShipment.CreatedAt = DateTime.Now;
                                                cwShipment.SftpFileName = "-";
                                                CreateUniversalShipment(cwShipment);
                                                shipmentId = cwShipment.DataSourceShipmentKey;
                                            }
                                            _logger.LogInformation($"Successfully saved data for shipment ID {shipment}");

                                        }
                                    }
                                    else
                                    {
                                        shipmentErrList = _sftpHelper.HandleFileErrorLocal("Shipment", ftpInboundDir, totalStopwatch.ElapsedMilliseconds, shipmentCount, shipmentErrList, "XML is not type of Forwarding Shipment", xmlContent, null, shipment);
                                        error++;
                                        shipmentCount++;
                                        continue;
                                    }

                                    _sftpHelper.MoveFileToCompletedLocal("Shipment", ftpInboundDir, totalStopwatch.ElapsedMilliseconds, shipmentCount, xmlContent, null, shipment);
                                    shipmentCount++;
                                    success++;
                                }

                                _containerService.GetContainerFromCW(containerCollection);
                            }
                        }
                        catch (Exception ex)
                        {
                            error++;
                            shipmentCount++;
                            shipmentErrList = _sftpHelper.HandleFileErrorLocal("Shipment", ftpInboundDir, totalStopwatch.ElapsedMilliseconds, shipmentCount, shipmentErrList, $"Error saving data for shipment ID {shipment ?? "Unknown"}: {ex.Message}", xmlContent, null, shipment);
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                _logger.LogError($"Error connecting to SFTP server: {ex.Message}");
                throw;
            }

            List<object> errResult = shipmentErrList
            .OfType<Tuple<string, string>>()
            .Select(err => (object)new
            {
                DataContext = err.Item1,
                ErrorMsg = err.Item2
            }).ToList();

            _sftpHelper.LogXMLErrorsLocal(shipmentErrList, ftpInboundDir);

            totalStopwatch.Stop();
            double seconds = totalStopwatch.ElapsedMilliseconds / 1000.0;
            string timeUsed = null;
            if (seconds < 60)
                timeUsed = $"{seconds:F1} s"; // 
            else if (seconds < 3600)
                timeUsed = $"{seconds / 60:F1} min";
            else
                timeUsed = $"{seconds / 3600:F1} h";

            shipmentCollection = new
            {
                Success = success,
                TotalTimeUsed = timeUsed,
                Error = error,
                ErrorLogPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "log", "error_xml_log", ftpInboundDir)
            };
            return shipmentCollection;
        }

        public object GetUniversalShipmentXMLData()
        {
            object shipmentCollection;

            string ftpHostName = _sftpInboundSettings.Host;
            int ftpPortNumber = _sftpInboundSettings.Port;
            string ftpUserName = _sftpInboundSettings.Username;
            string ftpPassword = _sftpInboundSettings.Password;
            string ftpInboundDir = _sftpInboundSettings.ShipmentInboundDir;
            List<object> shipmentErrList = new List<object>();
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

                    string shipmentNo = null;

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

                                shipmentNo = universalShipmentData.Shipment.DataContext?.DataSourceCollection?.FirstOrDefault(s => s.Type == "ForwardingShipment")?.Key;

                                if (shipmentNo != null)
                                {
                                    var existingShipment = _universalShipmentsRepository.GetUniversalShipmentByShipmentNo(shipmentNo);
                                    var existingSI = _mDbVendorBookingRepository.GetVendorBookingByBookNo(shipmentNo);
                                    if (existingSI != null)
                                    {
                                        _mDbVendorBookingRepository.DeleteVendorBooking(shipmentNo);
                                    }
                                    if (existingShipment != null)
                                    {
                                        existingShipment.UniversalShipmentData = universalShipmentData;
                                        existingShipment.SftpFileName = fileInfo.FullName;
                                        UpdateUniversalShipment(existingShipment);
                                    }
                                    else
                                    {
                                        var newShipment = new CargowiseUniversalShipment
                                        {
                                            Id = Guid.NewGuid(),
                                            UniversalShipmentData = universalShipmentData,
                                            CreatedAt = DateTime.Now,
                                            UpdatedAt = DateTime.Now,
                                            SftpFileName = fileInfo.FullName
                                        };
                                        CreateUniversalShipment(newShipment);
                                    }

                                    Console.WriteLine($"Successfully saved data for shipment ID {shipmentNo}");
                                    _logger.LogInformation($"Successfully saved data for shipment ID {shipmentNo}");
                                }
                            }
                        }
                        else
                        {
                            reader.Dispose();
                            shipmentErrList = _sftpHelper.HandleFileError(sftpClient, ftpInboundDir, shipmentErrList, "File is not type of Forwarding Shipment", null, fileInfo, null);
                            error++;
                            continue;
                        }
                        reader.Dispose();
                        _sftpHelper.MoveFileToCompleted(sftpClient, ftpInboundDir, null, fileInfo);
                        success++;
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error saving data for shipment ID {shipmentNo ?? "Unknown"}");
                        error++;
                        shipmentErrList = _sftpHelper.HandleFileError(sftpClient, ftpInboundDir, shipmentErrList, $"Error saving data for shipment ID {shipmentNo ?? "Unknown"}: {ex.Message}", null, fileInfo, null);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error connecting to SFTP server: {ex.Message}");
                throw;
            }
            List<object> errResult = shipmentErrList
            .OfType<Tuple<string, string>>()
            .Select(err => (object)new
            {
                DataContext = err.Item1,
                ErrorMsg = err.Item2
            }).ToList();

            _sftpHelper.LogXMLErrors(shipmentErrList, ftpInboundDir);

            shipmentCollection = new
            {
                Success = success,
                Error = error,
                ErrorList = errResult
            };

            return shipmentCollection;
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

        public async Task<int> GetTotalShipmentNumber(CurrentStaff staff, DashboardFilterDto? dashboardFilter, PaginationFilterDto filterDto)
        {
            return await _universalShipmentsRepository.GetTotalShipmentNumber(staff, dashboardFilter, filterDto);
        }

        public List<string> GetAllShipmentNos()
        {
            return _universalShipmentsRepository.GetAllShipmentNos();
        }

        public async Task<Dictionary<string, int>> GetStatusCounts(CurrentStaff staff, PaginationFilterDto filterCommon, DashboardFilterDto dashboardFilter)
        {
            return await _universalShipmentsRepository.GetStatusCounts(staff, filterCommon, dashboardFilter);
        }
        public async Task<object> GetMilestoneStatusCounts(DashboardFilterDto dashboardFilter, CurrentStaff staff)

        {
            return await _universalShipmentsRepository.GetMilestoneStatusCounts(dashboardFilter, staff);
        }

        public async Task<object> GetShipmentInvoicePermonth(DashboardFilterDto dashboardFilter, String currencyCode, CurrentStaff staff)
        {
            return await _universalShipmentsRepository.GetShipmentInvoicePermonth(dashboardFilter, currencyCode, staff);
        }
        public async Task<object> GetOpenInvoice(DashboardFilterDto dashboardFilter, DateTime? overrideRefDate, CurrentStaff staff)
        {
            return await _universalShipmentsRepository.GetOpenInvoice(dashboardFilter, overrideRefDate, staff);
        }

        public object GetContainerTransportCount(DashboardFilterDto dashboardFilter)
        {
            return _universalShipmentsRepository.GetCountContainerTransportMode(dashboardFilter);
        }

        private DateTime? TryParseDate(string date)
        {
            return DateTime.TryParse(date, out var parsed) ? parsed : (DateTime?)null;
        }

        public async Task<object> GetShipmentMilestone(CurrentStaff staff, string shipmentId)
        {
            var staffData = _staffRepository.GetNativeStaff(staff.Id);
            string userOrg = staffData.BranchActive; 

            var nativeCompany = _nativeCompanyRepository.GetNativeCompanyByOrganizationCode(userOrg);

            string companyCode = nativeCompany.NativeCompanyData.Code;
            return await _universalShipmentsRepository.GetMilestoneShipments(staff, shipmentId, companyCode);
        }

        
    }
}
