using LogisticalApi.Services.Interface.IUniversal;
using LogisticalApi.Models.ShipmentDetails;
using LogisticalApi.Repositories.Interface;
using LogisticalApi.Models.CargowiseData;
using CargowiseLibrary.UniversalShipment;

namespace LogisticalApi.Services.Universal
{
    public class UniversalShipmentDetailsService : IUniversalShipmentDetailsService
    {
        private readonly IMDbOrderDetailsRepository _orderRepository;
        private readonly IMDbContainerDetailRepository _containerRepository;
        private readonly IMDbProductLinesRepository _productLinesRepository;
        private readonly IMDbLastMilestoneDetailRepository _milestoneRepository;
        private readonly IMDbTransportDetailRepository _transportRepository;
        private readonly IMDbReferenceNumberRepository _referenceRepository;

        public UniversalShipmentDetailsService
        (
            IMDbOrderDetailsRepository orderDetailsRepository,
            IMDbContainerDetailRepository containerRepo,
            IMDbProductLinesRepository productLinesRepo,
            IMDbLastMilestoneDetailRepository milestoneRepo,
            IMDbTransportDetailRepository transportRepo,
            IMDbReferenceNumberRepository referenceRepo)
        {
            _orderRepository = orderDetailsRepository;
            _containerRepository = containerRepo;
            _productLinesRepository = productLinesRepo;
            _milestoneRepository = milestoneRepo;
            _transportRepository = transportRepo;
            _referenceRepository = referenceRepo;
        }

        public Shipment[] checkShipmentCollection(Shipment[] shipmentsCollection)
        {
            if (shipmentsCollection != null)
            {
                return shipmentsCollection;
            }
            else
            {
                return null;
            }
        }
        public DateTime dateTimeByCriteria(Date[] dateCollection, string criteria)
        {
            DateTime resultDate = DateTime.MinValue;
            foreach (Date item in dateCollection ?? Enumerable.Empty<Date>())
            {
                if (item.Type.ToString() == criteria)
                {
                    var stringifiedDate = item.Value ?? null;
                    resultDate = DateTime.TryParse(stringifiedDate, out resultDate) ? resultDate : DateTime.MinValue;
                }

            }
            return resultDate;

        }
        public string CompanyNameByAddressType(OrganizationAddress[] organizationAddressCollection, string AddressType)
        {
            string result = null;
            foreach (OrganizationAddress item in organizationAddressCollection ?? Enumerable.Empty<OrganizationAddress>())
            {
                if (item.AddressType == AddressType)
                {
                    result = item.CompanyName ?? null;
                }

            }
            return result;
        }
        private string ConvertEmptyStringToNull(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return null;
            }
            return value;
        }

        public OrderDetail createOrderDetail(CargowiseUniversalShipment universalShipment)
        {
            OrderDetail orderDetailModel = new();
            List<OrderLineDetails> orderLineDetails = new();

            orderDetailModel.ShipmentNo = universalShipment.DataSourceCustomDeclarationKey ?? universalShipment.DataSourceShipmentKey ?? universalShipment.DataSourceConsolKey;
            orderDetailModel.Organization = universalShipment.ImportantShipment.Importer;
            Shipment[] checkedSubshipment = checkShipmentCollection(universalShipment.UniversalShipmentData.Shipment.SubShipmentCollection);
            foreach (Shipment subshipment in checkedSubshipment ?? Enumerable.Empty<Shipment>())
            {
                Shipment[] checkedRelatedShipment = checkShipmentCollection(subshipment.RelatedShipmentCollection);
                var orderLines = CreateOrderLines(checkedRelatedShipment, subshipment);
                orderLineDetails.AddRange(orderLines);
            }
            orderDetailModel.OrderLines = orderLineDetails;
            orderDetailModel.CreatedAt = DateTime.Now;
            orderDetailModel.Id = new Guid();
            orderDetailModel.UnivShipment_id = universalShipment.Id.ToString();

            return _orderRepository.CreateAndUpdateOneOnDB(orderDetailModel);
        }
        public List<OrderLineDetails> CreateOrderLines(Shipment[] relatedShipments, Shipment subshipment)
        {
            List<OrderLineDetails> orderLines = new List<OrderLineDetails>();
            if (relatedShipments != null)
            {
                foreach (Shipment relatedhipment in relatedShipments)
                {

                    OrderLineDetails orderLineDetail = new OrderLineDetails();

                    orderLineDetail.OrderNumber = relatedhipment.DataContext?.DataSourceCollection?[0].Key;
                    orderLineDetail.SplitNumber = relatedhipment.Order?.OrderNumberSplit.ToString();
                    orderLineDetail.TransportMode = relatedhipment.TransportMode?.Code;
                    orderLineDetail.Status = relatedhipment.Order?.Status?.Description;
                    orderLineDetail.OrderDate = dateTimeByCriteria(relatedhipment.DateCollection, "OrderDate");
                    orderLineDetail.Supplier = CompanyNameByAddressType(relatedhipment.OrganizationAddressCollection, "ConsignorDocumentaryAddress");
                    orderLineDetail.Buyer = CompanyNameByAddressType(relatedhipment.OrganizationAddressCollection, "ConsigneePickupDeliveryAddress");
                    orderLineDetail.Origin = relatedhipment.PortOfOrigin?.Code.ToString();
                    orderLineDetail.Destination = relatedhipment.PortOfDestination?.Code.ToString();

                    var orderPacks = relatedhipment.OuterPacks.ToString();
                    var orderPacksCode = relatedhipment.OuterPacksPackageType?.Code;
                    orderLineDetail.Packs = orderPacks + " " + orderPacksCode;

                    var totalVolume = subshipment.TotalVolume.ToString();
                    var totalVolumeUnit = subshipment.TotalVolumeUnit?.Code;
                    orderLineDetail.Volume = totalVolume + " " + totalVolumeUnit;

                    var totalWeight = subshipment.TotalWeight.ToString();
                    var totalWeightUnit = subshipment.TotalWeightUnit?.Code;
                    orderLineDetail.Weight = totalWeight + " " + totalWeightUnit;

                    orderLines.Add(orderLineDetail);
                }
            }
            return orderLines;
        }
        /// <summary>
        /// ===========CreateContainer==================================================================
        /// </summary>
        /// <param name="universalShipment"></param>
        /// <returns></returns>
        public ContainerShipmentDetail CreateContainerDetail(CargowiseUniversalShipment universalShipment)
        {
            List<Container> containers = new List<Container>();
            foreach (Container container in universalShipment.UniversalShipmentData.Shipment.ContainerCollection?.Container ?? Enumerable.Empty<Container>())
            {
                containers.Add(container);
            }

            var subShipments = universalShipment.UniversalShipmentData.Shipment.SubShipmentCollection;
            Shipment[] checkedSubShipment = checkShipmentCollection(subShipments);

            foreach (Shipment subShipment in checkedSubShipment ?? Enumerable.Empty<Shipment>())
            {
                var containerCollection = subShipment.ContainerCollection;
                var checkSubShipmentContainerCollection = CheckSubShipmentContainerCollection(containerCollection, subShipment, universalShipment.DataSourceCustomDeclarationKey);
                containers.AddRange(checkSubShipmentContainerCollection);
            }

            ContainerShipmentDetail containerShipmentDetail = new()
            {
                Id = new Guid(),
                ShipmentNo = universalShipment.DataSourceCustomDeclarationKey ?? universalShipment.DataSourceShipmentKey ?? universalShipment.DataSourceConsolKey,
                Organization = universalShipment.ImportantShipment.Importer,
                UnivShipment_Id = universalShipment.Id.ToString(),
                Container = containers,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now,
            };
            return _containerRepository.CreateContainerShipment(containerShipmentDetail);
        }
        public List<Container> CheckSubShipmentContainerCollection(ShipmentContainerCollection containerCollection, Shipment subShipment, string mainKey)
        {
            List<Container> containers = new();
            string key = null;
            foreach (DataSource dataSource in subShipment?.DataContext?.DataSourceCollection ?? Enumerable.Empty<DataSource>())
            {
                switch (dataSource.Type)
                {
                    case "ForwardingConsol":
                        key = dataSource.Key;
                        break;
                    case "ForwardingShipment":
                        key = dataSource.Key;
                        break;
                    case "CustomsDeclaration":
                        key = dataSource.Key;
                        break;
                    case "ForwardingBooking":
                        key = dataSource.Key;
                        break;
                    default:
                        key = null;
                        break;
                }
            }
            if (containerCollection != null && mainKey != key)
            {
                foreach (Container container in containerCollection.Container ?? Enumerable.Empty<Container>())
                {
                    containers.Add(container);
                }
                return containers;
            }

            return containers;
        }
        /// <summary>
        /// ===========Create ProductLines =====
        /// </summary>
        /// <param name="universalShipment"></param>
        /// <returns></returns>
        public GoodsPackDetail CreateProductLines(CargowiseUniversalShipment universalShipment)
        {
            List<PackingLine> packingLines = new List<PackingLine>();
            foreach (PackingLine line in universalShipment.UniversalShipmentData.Shipment.PackingLineCollection?.PackingLine ?? Enumerable.Empty<PackingLine>())
            {
                packingLines.Add(line);
            }

            var checkedPackingLineSubshipment = CheckPackingLineSubShipment(universalShipment.UniversalShipmentData.Shipment.SubShipmentCollection);
            packingLines.AddRange(checkedPackingLineSubshipment);

            GoodsPackDetail productLines = new GoodsPackDetail()
            {
                Id = new Guid(),
                ShipmentNo = universalShipment.DataSourceCustomDeclarationKey ?? universalShipment.DataSourceShipmentKey ?? universalShipment.DataSourceConsolKey,
                UnivShipment_id = universalShipment.Id.ToString(),
                GoodsPacks = packingLines,
                CurrencyProduct = universalShipment.UniversalShipmentData.Shipment.FreightRateCurrency?.Code ?? null,
                Organization = universalShipment.ImportantShipment.Importer,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now,
            };

            return _productLinesRepository.CreateAndUpdateProductLinesOnDB(productLines);
        }
        public List<PackingLine> CheckPackingLineSubShipment(Shipment[] subShipments)
        {
            List<PackingLine> packingLine = new();
            if (subShipments != null)
            {
                foreach (Shipment subShipment in subShipments)
                {
                    var packingLineCollection = subShipment.PackingLineCollection;
                    var checkedSubShipmentPackingLineCollection = CheckSubShipmentPackingLineCollection(packingLineCollection);
                    packingLine.AddRange(checkedSubShipmentPackingLineCollection);
                }
                return packingLine;
            }

            return packingLine;
        }
        public List<PackingLine> CheckSubShipmentPackingLineCollection(ShipmentPackingLineCollection packingLineCollection)
        {
            List<PackingLine> packingLine = new();
            if (packingLineCollection != null)
            {
                foreach (PackingLine line in packingLineCollection.PackingLine ?? Enumerable.Empty<PackingLine>())
                {
                    packingLine.Add(line);
                }
                return packingLine;
            }

            return packingLine;
        }
        /// <summary>
        /// ==========================Create Milestone=====
        /// </summary>
        /// <param name="universalShipment"></param>
        /// <returns></returns>
        public LastMilestonesDetail CreateMilestoneDetail(CargowiseUniversalShipment universalShipment)
        {
            List<ShipmentMilestones> details = new();
            ShipmentMilestones milestoneDetail = new()
            {
                MilestonesParentJob = universalShipment.DataSourceConsolKey,
                milestone = universalShipment.UniversalShipmentData.Shipment.MilestoneCollection
            };
            details.Add(milestoneDetail);
            var subShipments = universalShipment.UniversalShipmentData.Shipment.SubShipmentCollection;
            var checkedSubShipmentMilestone = CheckSubShipmentMilestone(subShipments);
            details.AddRange(checkedSubShipmentMilestone);

            LastMilestonesDetail lastMilestonesDetail = new()
            {
                Id = new Guid(),
                ShipmentNo = universalShipment.DataSourceCustomDeclarationKey ?? universalShipment.DataSourceShipmentKey ?? universalShipment.DataSourceConsolKey,
                UnivShipment_id = universalShipment.Id.ToString(),
                Organization = universalShipment.ImportantShipment.Importer,
                Details = details,
                LastMilestonesCreated = DateTime.Now,
                LastMilestonesUpdated = DateTime.Now,
                isDeleted = false

            };
            return _milestoneRepository.CreateAndUpdateMilestoneDetailOnDB(lastMilestonesDetail);
        }
        public List<ShipmentMilestones> CheckSubShipmentMilestone(Shipment[] subShipments)
        {
            List<ShipmentMilestones> details = new();
            if (subShipments != null)
            {
                foreach (Shipment subShipment in subShipments)
                {
                    ShipmentMilestones milestoneDetail = new()
                    {
                        MilestonesParentJob = subShipment.DataContext?.DataSourceCollection?[0].Key,
                        milestone = subShipment.MilestoneCollection
                    };
                    details.Add(milestoneDetail);

                    var parentShipments = subShipment.ParentShipmentCollection;
                    var checkedParentShipmentMilestone = CheckParentShipmentMilestone(parentShipments);
                    details.AddRange(checkedParentShipmentMilestone);
                }
                return details;
            }

            return details;
        }
        public List<ShipmentMilestones> CheckParentShipmentMilestone(Shipment[] parentShipments)
        {
            List<ShipmentMilestones> details = new();
            if (parentShipments != null)
            {
                foreach (Shipment parentShipment in parentShipments)
                {
                    ShipmentMilestones milestoneDetail = new()
                    {
                        MilestonesParentJob = parentShipment.DataContext?.DataSourceCollection?[0].Key,
                        milestone = parentShipment.MilestoneCollection
                    };
                    details.Add(milestoneDetail);

                }
                return details;
            }

            return details;
        }

        /// <summary>
        /// ======================Create TransportDetail Collection====
        /// </summary>
        /// <param name="universalShipment"></param>
        /// <returns></returns>
        ///
        public TransportDetail CreateTransportDetail(CargowiseUniversalShipment universalShipment)
        {
            ShipmentTransport transport = new();
            List<ShipmentTransport> listedTransport = new();
            foreach (TransportLeg transportLeg in universalShipment?.UniversalShipmentData.Shipment.TransportLegCollection?.TransportLeg ?? Enumerable.Empty<TransportLeg>())
            {
                transport.TransportLeg = transportLeg.LegOrder.ToString();
                transport.TransportMode = transportLeg.TransportMode.ToString();
                transport.TransportType = transportLeg.LegType.ToString();
                transport.TransportParent = universalShipment.DataSourceConsolKey;
                transport.TransportBill = universalShipment.UniversalShipmentData.Shipment.WayBillNumber;
                transport.TransportVessel = transportLeg.VesselName;
                transport.TransportVoyage = transportLeg.VoyageFlightNo;
                transport.TransportLoad = transportLeg.PortOfLoading?.Name;
                transport.TransportDischarge = transportLeg.PortOfDischarge?.Name;

                var actualDeparture = ConvertEmptyStringToNull(transportLeg.ActualDeparture);
                var actualArrival = ConvertEmptyStringToNull(transportLeg.ActualArrival);
                transport.TransportDeparture = actualDeparture ?? transportLeg.EstimatedDeparture;
                transport.TransportArrival = actualArrival ?? transportLeg.EstimatedArrival;
                transport.TransportCarrier = transportLeg?.Carrier?.OrganizationCode;
                listedTransport.Add(transport);
            }

            var checkedSubShupmentTransportLeg = CheckSubShipmentTransportLeg(universalShipment?.UniversalShipmentData);
            listedTransport.AddRange(checkedSubShupmentTransportLeg);

            TransportDetail transportDetail = new();
            transportDetail.Id = new Guid();
            transportDetail.ShipmentNo = universalShipment.DataSourceCustomDeclarationKey ?? universalShipment.DataSourceShipmentKey ?? universalShipment.DataSourceConsolKey;
            transportDetail.Organization = universalShipment.ImportantShipment.Importer;
            transportDetail.UnivShipment_id = universalShipment.Id.ToString();
            transportDetail.transport = listedTransport;
            transportDetail.CreatedAt = DateTime.Now;
            transportDetail.UpdatedAt = DateTime.Now;
            return _transportRepository.CreateAndUpdateTransportDetailOnDB(transportDetail);

        }
        public Dictionary<string, string> KeyValueParents(Shipment[] ParentShipmentCollection)
        {
            var keyValueParents = new Dictionary<string, string>();
            foreach (Shipment ParentShipment in ParentShipmentCollection ?? Enumerable.Empty<Shipment>())
            {
                foreach (TransportLeg transportLeg in ParentShipment.TransportLegCollection?.TransportLeg ?? Enumerable.Empty<TransportLeg>())
                {
                    var key = transportLeg.VoyageFlightNo;
                    var value = ParentShipment.DataContext.DataSourceCollection[0].Key;
                    keyValueParents.Add(key, value);
                }
            }
            return keyValueParents;
        }
        public List<ShipmentTransport> CheckSubShipmentTransportLeg(UniversalShipmentData universalShipment)
        {
            List<ShipmentTransport> listedTransport = new();
            Shipment shipment = universalShipment?.Shipment;
            foreach (Shipment subShipment in shipment.SubShipmentCollection ?? Enumerable.Empty<Shipment>())
            {
                var parentkeys = KeyValueParents(subShipment.ParentShipmentCollection);

                foreach (TransportLeg transportLeg in subShipment.TransportLegCollection?.TransportLeg ?? Enumerable.Empty<TransportLeg>())
                {
                    ShipmentTransport transport = new();

                    transport.TransportLeg = transportLeg.LegOrder.ToString();
                    transport.TransportMode = transportLeg.TransportMode.ToString();
                    transport.TransportType = transportLeg.LegType.ToString();
                    transport.TransportVessel = transportLeg.VesselName;
                    transport.TransportVoyage = transportLeg.VoyageFlightNo;
                    transport.TransportLoad = transportLeg.PortOfLoading?.Name;
                    transport.TransportDischarge = transportLeg.PortOfDischarge?.Name;

                    var actualDeparture = ConvertEmptyStringToNull(transportLeg.ActualDeparture);
                    var actualArrival = ConvertEmptyStringToNull(transportLeg.ActualArrival);
                    transport.TransportDeparture = actualDeparture ?? transportLeg.EstimatedDeparture;
                    transport.TransportArrival = actualArrival ?? transportLeg.EstimatedArrival;
                    transport.TransportCarrier = transportLeg.Carrier?.OrganizationCode;

                    string checkedParent = CheckTransportLegParent(parentkeys, transportLeg.VoyageFlightNo);
                    string checkedBill = CheckTransportBill(checkedParent, subShipment.DataContext?.DataSourceCollection?[0].Key, subShipment.WayBillNumber);
                    transport.TransportParent = checkedParent ?? subShipment.DataContext?.DataSourceCollection?[0].Key;
                    transport.TransportBill = checkedBill;

                    listedTransport.Add(transport);
                }
            }

            return listedTransport;
        }
        public string CheckTransportLegParent(Dictionary<string, string> KeyValueParent, string key)
        {
            string checkedParent;
            if (KeyValueParent.TryGetValue(key, out checkedParent))
            {
                checkedParent = KeyValueParent[key];
            }
            else
            {
                checkedParent = null;
            }
            return checkedParent;
        }
        public string CheckTransportBill(string checkedParent, string key, string bill)
        {
            string checkedBill;
            if (checkedParent == key)
            {
                checkedBill = bill;
            }
            else
            {
                checkedBill = null;
            }
            return checkedBill;
        }
        /// <summary>
        /// =====================Reference Details========================
        /// </summary>
        /// <param name="universalShipment"></param>
        /// <returns></returns>
        public ReferenceNumber CreateReferenceNumber(CargowiseUniversalShipment universalShipment)
        {
            ReferenceNumber result = new();
            List<ReferenceDetails> referenceDetails = new List<ReferenceDetails>();
            var countryId = universalShipment.UniversalShipmentData.Shipment.DataContext?.Company?.Country?.Code;

            //===========take reference from shipment
            var convertedUnivShipment = ConvertAdditionalReferenceToReferenceDetail(universalShipment.UniversalShipmentData.Shipment.AdditionalReferenceCollection, countryId);
            referenceDetails.AddRange(convertedUnivShipment);

            //===========take reference from subshipment
            var checkedSubShipment = checkShipmentCollection(universalShipment.UniversalShipmentData.Shipment.SubShipmentCollection);
            foreach (Shipment subShipment in checkedSubShipment ?? Enumerable.Empty<Shipment>())
            {
                var convertedSubShipment = ConvertAdditionalReferenceToReferenceDetail(subShipment.AdditionalReferenceCollection, countryId);
                referenceDetails.AddRange(convertedSubShipment);
            };

            result.ShipmentNo = universalShipment.DataSourceCustomDeclarationKey ?? universalShipment.DataSourceShipmentKey ?? universalShipment.DataSourceConsolKey;
            result.UnivShipment_id = universalShipment.Id.ToString();
            result.Organization = universalShipment.ImportantShipment.Importer;
            result.ReferenceDetails = referenceDetails;
            result.CreatedAt = DateTime.Now;
            result.UpdatedAt = DateTime.Now;
            result.IsDeleted = false;

            return _referenceRepository.DeleteAndCreateOneToDb(result);
        }
        public List<ReferenceDetails> ConvertAdditionalReferenceToReferenceDetail(ShipmentAdditionalReferenceCollection additionalReferences, string CountryId)
        {
            List<ReferenceDetails> result = new List<ReferenceDetails>();
            foreach (AdditionalReference additionalReference in additionalReferences?.AdditionalReference ?? Enumerable.Empty<AdditionalReference>())
            {
                ReferenceDetails referenceDetails = new ReferenceDetails()
                {
                    Country = CountryId,
                    Number = additionalReference.ReferenceNumber,
                    TypeDescription = additionalReference.Type?.Code,
                    NumberType = additionalReference.Type?.Description
                };

                result.Add(referenceDetails);
            }

            return result;
        }
        //===============================================================================BOOKING DETAILS==========================================================================================
        //===============================================================================BOOKING DETAILS==========================================================================================
        //===============================================================================BOOKING DETAILS==========================================================================================
        //===============================================================================BOOKING DETAILS==========================================================================================
        /// <summary>
        /// ======================Create Order Detail====================
        /// </summary>
        /// <param name="universalShipment"></param>
        /// <returns></returns>
        public OrderDetail createOrderDetail(CargowiseBookingShipment bookingShipment)
        {
            OrderDetail orderDetailModel = new();
            List<OrderLineDetails> orderLineDetails = new();

            orderDetailModel.ShipmentNo = bookingShipment.DataSourceBookingKey;
            orderDetailModel.Organization = bookingShipment.ImportantShipment.Importer;
            Shipment[] checkedSubshipment = checkShipmentCollection(bookingShipment.UniversalShipmentData.Shipment.SubShipmentCollection);
            foreach (Shipment subshipment in checkedSubshipment ?? Enumerable.Empty<Shipment>())
            {
                Shipment[] checkedRelatedShipment = checkShipmentCollection(subshipment.RelatedShipmentCollection);
                var orderLines = CreateOrderLines(checkedRelatedShipment, subshipment);
                orderLineDetails.AddRange(orderLines);
            }
            orderDetailModel.OrderLines = orderLineDetails;
            orderDetailModel.CreatedAt = DateTime.Now;
            orderDetailModel.Id = new Guid();
            orderDetailModel.UnivShipment_id = bookingShipment.Id.ToString();

            return _orderRepository.CreateAndUpdateOneOnDB(orderDetailModel);
        }
        /// <summary>
        /// ===========CreateContainer==================================================================
        /// </summary>
        /// <param name="universalShipment"></param>
        /// <returns></returns>
        public ContainerShipmentDetail CreateContainerDetail(CargowiseBookingShipment bookingShipment)
        {
            List<Container> containers = new List<Container>();
            foreach (Container container in bookingShipment.UniversalShipmentData.Shipment.ContainerCollection?.Container ?? Enumerable.Empty<Container>())
            {
                containers.Add(container);
            }

            var subShipments = bookingShipment.UniversalShipmentData.Shipment.SubShipmentCollection;
            Shipment[] checkedSubShipment = checkShipmentCollection(subShipments);

            foreach (Shipment subShipment in checkedSubShipment ?? Enumerable.Empty<Shipment>())
            {
                var containerCollection = subShipment.ContainerCollection;
                var checkSubShipmentContainerCollection = CheckSubShipmentContainerCollection(containerCollection, subShipment, bookingShipment.DataSourceBookingKey);
                containers.AddRange(checkSubShipmentContainerCollection);
            }

            ContainerShipmentDetail containerShipmentDetail = new()
            {
                Id = new Guid(),
                ShipmentNo = bookingShipment.DataSourceBookingKey,
                Organization = bookingShipment.ImportantShipment.Importer,
                UnivShipment_Id = bookingShipment.Id.ToString(),
                Container = containers,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now,
            };
            return _containerRepository.CreateContainerShipment(containerShipmentDetail);
        }
        /// <summary>
        /// ===========Create ProductLines =====
        /// </summary>
        /// <param name="universalShipment"></param>
        /// <returns></returns>
        public GoodsPackDetail CreateProductLines(CargowiseBookingShipment bookingShipment)
        {
            List<PackingLine> packingLines = new List<PackingLine>();
            foreach (PackingLine line in bookingShipment.UniversalShipmentData.Shipment.PackingLineCollection?.PackingLine ?? Enumerable.Empty<PackingLine>())
            {
                packingLines.Add(line);
            }

            var checkedPackingLineSubshipment = CheckPackingLineSubShipment(bookingShipment.UniversalShipmentData.Shipment.SubShipmentCollection);
            packingLines.AddRange(checkedPackingLineSubshipment);

            GoodsPackDetail productLines = new GoodsPackDetail()
            {
                Id = new Guid(),
                ShipmentNo = bookingShipment.DataSourceBookingKey,
                UnivShipment_id = bookingShipment.Id.ToString(),
                GoodsPacks = packingLines,
                CurrencyProduct = bookingShipment.UniversalShipmentData.Shipment.FreightRateCurrency?.Code ?? null,
                Organization = bookingShipment.ImportantShipment.Importer,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now,
            };

            return _productLinesRepository.CreateAndUpdateProductLinesOnDB(productLines);
        }
        /// <summary>
        /// ==========================Create Milestone=====
        /// </summary>
        /// <param name="universalShipment"></param>
        /// <returns></returns>
        public LastMilestonesDetail CreateMilestoneDetail(CargowiseBookingShipment bookingShipment)
        {
            List<ShipmentMilestones> details = new();
            ShipmentMilestones milestoneDetail = new()
            {
                MilestonesParentJob = bookingShipment.DataSourceBookingKey,
                milestone = bookingShipment.UniversalShipmentData.Shipment.MilestoneCollection
            };
            details.Add(milestoneDetail);
            var subShipments = bookingShipment.UniversalShipmentData.Shipment.SubShipmentCollection;
            var checkedSubShipmentMilestone = CheckSubShipmentMilestone(subShipments);
            details.AddRange(checkedSubShipmentMilestone);

            LastMilestonesDetail lastMilestonesDetail = new()
            {
                Id = new Guid(),
                ShipmentNo = bookingShipment.DataSourceBookingKey,
                UnivShipment_id = bookingShipment.Id.ToString(),
                Organization = bookingShipment.ImportantShipment.Importer,
                Details = details,
                LastMilestonesCreated = DateTime.Now,
                LastMilestonesUpdated = DateTime.Now,
                isDeleted = false

            };
            return _milestoneRepository.CreateAndUpdateMilestoneDetailOnDB(lastMilestonesDetail);
        }
        /// <summary>
        /// ======================Create TransportDetail Collection====
        /// </summary>
        /// <param name="universalShipment"></param>
        /// <returns></returns>
        ///
        public TransportDetail CreateTransportDetail(CargowiseBookingShipment bookingShipment)
        {
            ShipmentTransport transport = new();
            List<ShipmentTransport> listedTransport = new();
            foreach (TransportLeg transportLeg in bookingShipment?.UniversalShipmentData.Shipment.TransportLegCollection?.TransportLeg ?? Enumerable.Empty<TransportLeg>())
            {
                transport.TransportLeg = transportLeg.LegOrder.ToString();
                transport.TransportMode = transportLeg.TransportMode.ToString();
                transport.TransportType = transportLeg.LegType.ToString();
                transport.TransportParent = bookingShipment.DataSourceBookingKey;
                transport.TransportBill = bookingShipment.UniversalShipmentData.Shipment.WayBillNumber;
                transport.TransportVessel = transportLeg.VesselName;
                transport.TransportVoyage = transportLeg.VoyageFlightNo;
                transport.TransportLoad = transportLeg.PortOfLoading?.Name;
                transport.TransportDischarge = transportLeg.PortOfDischarge?.Name;

                var actualDeparture = ConvertEmptyStringToNull(transportLeg.ActualDeparture);
                var actualArrival = ConvertEmptyStringToNull(transportLeg.ActualArrival);
                transport.TransportDeparture = actualDeparture ?? transportLeg.EstimatedDeparture;
                transport.TransportArrival = actualArrival ?? transportLeg.EstimatedArrival;
                transport.TransportCarrier = transportLeg?.Carrier?.OrganizationCode;
                listedTransport.Add(transport);
            }

            var checkedSubShupmentTransportLeg = CheckSubShipmentTransportLeg(bookingShipment?.UniversalShipmentData);
            listedTransport.AddRange(checkedSubShupmentTransportLeg);

            TransportDetail transportDetail = new();
            transportDetail.Id = new Guid();
            transportDetail.ShipmentNo = bookingShipment.DataSourceBookingKey;
            transportDetail.Organization = bookingShipment.ImportantShipment.Importer;
            transportDetail.UnivShipment_id = bookingShipment.Id.ToString();
            transportDetail.transport = listedTransport;
            transportDetail.CreatedAt = DateTime.Now;
            transportDetail.UpdatedAt = DateTime.Now;
            return _transportRepository.CreateAndUpdateTransportDetailOnDB(transportDetail);

        }
        /// <summary>
        /// =====================Reference Details========================
        /// </summary>
        /// <param name="universalShipment"></param>
        /// <returns></returns>
        public ReferenceNumber CreateReferenceNumber(CargowiseBookingShipment bookingShipment)
        {
            ReferenceNumber result = new();
            List<ReferenceDetails> referenceDetails = new List<ReferenceDetails>();
            var countryId = bookingShipment.UniversalShipmentData.Shipment.DataContext?.Company?.Country?.Code;

            //===========take reference from shipment
            var convertedUnivShipment = ConvertAdditionalReferenceToReferenceDetail(bookingShipment.UniversalShipmentData.Shipment.AdditionalReferenceCollection, countryId);
            referenceDetails.AddRange(convertedUnivShipment);

            //===========take reference from subshipment
            var checkedSubShipment = checkShipmentCollection(bookingShipment.UniversalShipmentData.Shipment.SubShipmentCollection);
            foreach (Shipment subShipment in checkedSubShipment ?? Enumerable.Empty<Shipment>())
            {
                var convertedSubShipment = ConvertAdditionalReferenceToReferenceDetail(subShipment.AdditionalReferenceCollection, countryId);
                referenceDetails.AddRange(convertedSubShipment);
            };

            result.ShipmentNo = bookingShipment.DataSourceBookingKey;
            result.UnivShipment_id = bookingShipment.Id.ToString();
            result.Organization = bookingShipment.ImportantShipment.Importer;
            result.ReferenceDetails = referenceDetails;
            result.CreatedAt = DateTime.Now;
            result.UpdatedAt = DateTime.Now;
            result.IsDeleted = false;

            return _referenceRepository.DeleteAndCreateOneToDb(result);
        }
    }
}
