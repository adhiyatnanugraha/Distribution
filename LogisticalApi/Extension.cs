using CargowiseLibrary.UniversalShipment;
using LogisticalApi.Dtos;
using LogisticalApi.Dtos.CargowiseData;
using LogisticalApi.Dtos.ContainerData;
using LogisticalApi.Dtos.LastMilestone;
using LogisticalApi.Dtos.OrderDto;
using LogisticalApi.Dtos.ProductLines;
using LogisticalApi.Dtos.SummaryShipment;
using LogisticalApi.Models;
using LogisticalApi.Models.CargowiseData;
using LogisticalApi.Models.ShipmentDetails;
using LogisticalApi.Repositories.MongoDb;

namespace LogisticalApi
{
    public static class Extension
    {

        public static ContainerDataDto ContainerDto(this ContainerShipmentDetail containerShipment)
        {

            ContainerDataDto result = new ContainerDataDto();

            foreach (Container containers in containerShipment.Container ?? Enumerable.Empty<Container>())
            {
                ContainerDataDto elementResult = new ContainerDataDto()
                {
                    ShipmentNo = containerShipment.ShipmentNo,
                    ContainerNo = containers.ContainerNumber,
                    SealNo = containers.Seal,
                    ContainerMode = containers.FCL_LCL_AIR.Code,
                    EmptyReturnedOn = containers.ContainerParkEmptyReturnGateIn,
                    TareWeight = containers.TareWeight.ToString(),
                    Weight = containers.GoodsWeight.ToString(),
                    DeliveryMode = containers.DeliveryMode,
                    DeliveryEst = containers.ArrivalEstimatedDelivery,
                    ReturnEst = containers.EmptyRequired,
                    ReturnAct = containers.ContainerParkEmptyReturnGateIn,
                    ContainerType = containers.ContainerType.Code,
                    Count = containers.ContainerCount.ToString(),
                };

                result = elementResult;
            }

            return result;
        }
        public static IEnumerable<Object> ConsoleContainers(this IEnumerable<ConsolContainer> uis)
        {
            return uis.Select(u => {
                return new
                {
                    u.ContainerNumber,
                    u.ContainerType,
                    u.TransportMode,
                    u.ATD,
                    u.ETD,
                    u.ETA,
                    u.ATA,
                    u.ContainerMilestone,
                    u.PortOfLoading,
                    u.PortOfDischarge,
                    u.ContainerMode,
                    u.Deliverymode,
                    u.ConsolNumber,
                    u.Seal,
                    u.VesselName,
                    u.VoyageFlightNo,
                    RelatedShipmentNumber = u.RelatedShipmentNumber.SelectMany(a => a),
                    u.LastMilestoneStatus,
                    u.FirstTransportLegLoadingPort,
                    u.LastTransportLegDischargePort
                };
            });
        }
        public static ProductLinesDto ProductLinesDtos(this GoodsPackDetail productLines)
        {
            List<ProductDetailDto> productDetailsDto = new List<ProductDetailDto>();


            foreach (PackingLine line in productLines?.GoodsPacks ?? Enumerable.Empty<PackingLine>())
            {

                ProductDetailDto productDetailDto = new ProductDetailDto()
                {
                    Pieces = line.PackQty.ToString(),
                    PackType = line.PackType.Description,
                    Length = line.Length.ToString(),
                    Width = line.Width.ToString(),
                    Height = line.Height.ToString(),
                    UD = line.LengthUnit.Code,
                    Weight = line.Weight.ToString(),
                    WeightUQ = line.WeightUnit.Code,
                    Volume = line.Volume.ToString(),
                    VolumeUQ = line.VolumeUnit.Code,
                    Description = line.GoodsDescription,
                    MarksAndNumbers = line.MarksAndNos,
                    LinePrice = line.LinePrice.ToString(),
                    Currency = productLines.CurrencyProduct,
                    Container = line.ContainerNumber,
                };
                productDetailsDto.Add(productDetailDto);
            }
            ProductLinesDto productLinesDto = new ProductLinesDto()
            {

                Shipment = productLines.ShipmentNo,
                PackLineDetail = productDetailsDto,

            };
            return productLinesDto;

        }
        public static List<MilestoneDto> MilestoneDto(this LastMilestonesDetail lastMilestoneDetail)
        {
            List<MilestoneDto> finalMilestoneDtos = new List<MilestoneDto>();

            foreach (ShipmentMilestones shipmentMilestones in lastMilestoneDetail?.Details ?? Enumerable.Empty<ShipmentMilestones>())
            {

                var milestoneDetail = shipmentMilestones.milestone;
                MilestoneDto milestoneDto = new MilestoneDto()
                {
                    ShipmentNo = lastMilestoneDetail.ShipmentNo,
                    Organization = lastMilestoneDetail.Organization,
                    parentNo = shipmentMilestones.MilestonesParentJob
                };
                var finalMilestoneDto = MilestoneDtoHelper(milestoneDetail, milestoneDto);
                finalMilestoneDtos.AddRange(finalMilestoneDto);
            }
            return finalMilestoneDtos;
        }
        public static List<MilestoneDto> MilestoneDtoHelper(CargowiseLibrary.UniversalShipment.Milestone[] milestone, MilestoneDto milestoneDto)
        {
            List<MilestoneDto> finalMilestoneDto = new();
            foreach (CargowiseLibrary.UniversalShipment.Milestone mailstoneContent in milestone ?? Enumerable.Empty<Milestone>())
            {
                MilestoneDto DtoFromMailstoneContent = new()
                {
                    ShipmentNo = milestoneDto.ShipmentNo,
                    Organization = milestoneDto.Organization,
                    parentNo = milestoneDto.parentNo,
                    Status = StatusTimeHelper(mailstoneContent.ActualDate, mailstoneContent.EstimatedDate),
                    Description = mailstoneContent.Description,
                    ActualDate = mailstoneContent.ActualDate,
                    EstimatedDate = mailstoneContent.EstimatedDate,
                };
                finalMilestoneDto.Add(DtoFromMailstoneContent);
            }
            return finalMilestoneDto;
        }
        public static string StatusTimeHelper(string DateActual, string DateEstimate)
        {
            DateTime now = DateTime.Now;
            DateTime dateActual = string.IsNullOrEmpty(DateActual) ? DateTime.MinValue : Convert.ToDateTime(DateActual);
            DateTime dateEstimate = string.IsNullOrEmpty(DateEstimate) ? DateTime.MinValue : Convert.ToDateTime(DateEstimate);
            string status = null;
            if (DateActual != null)
            {
                status = dateEstimate >= now ? "Pending" : "Overdue";
            }
            else
            {
                status = dateEstimate >= dateActual ? "Completed" : "Completed Late";
            }
            return status;
        }
        public static CargowiseNativeStaffCurrentStaffDto AsStaffCurrentStaffDto(this CargowiseNativeStaff cargowiseNativeStaff)
        {
            var activeBranch = cargowiseNativeStaff.UserRights.Branches
        .FirstOrDefault(b => b.Code == cargowiseNativeStaff.BranchActive);

            var moduleList = activeBranch?.ModuleAccessList ?? new List<ModuleAccess>();

            return new CargowiseNativeStaffCurrentStaffDto
            {
                Id = cargowiseNativeStaff.Id,
                ModuleAccessList = moduleList,
                FullName = cargowiseNativeStaff.FullName,
                Email = cargowiseNativeStaff.Email,
                DeletedAt = cargowiseNativeStaff.DeletedAt,
                SuspendedAt = cargowiseNativeStaff.SuspendedAt,
                Role = cargowiseNativeStaff.UserRights.Role.RoleType.ToString(),
                City = cargowiseNativeStaff.City,
                Country = cargowiseNativeStaff.Country,
                IsActive = cargowiseNativeStaff.IsActive


            };
        }
        public static CargowiseNativeStaffDto AsDto(this CargowiseNativeStaff cargowiseNativeStaff)
        {
            return new CargowiseNativeStaffDto
            {
                Id = cargowiseNativeStaff.Id,
                LastLogin = cargowiseNativeStaff.LastLogin,
                BranchActive = cargowiseNativeStaff.BranchActive,
                FullName = cargowiseNativeStaff.FullName,
                Email = cargowiseNativeStaff.Email,
                Role = cargowiseNativeStaff.UserRights.Role.RoleType.ToString()
            };
        }
        public static List<ModuleAccess> NewModuleSetting(this CargowiseNativeStaff cargowiseNativeStaff)
        {
            var activeBranch = cargowiseNativeStaff.UserRights.Branches
                .FirstOrDefault(b => b.Code == cargowiseNativeStaff.BranchActive);

            return activeBranch?.ModuleAccessList ?? new List<ModuleAccess>();
        }
        public static CargowiseNativeOrganizationDto AsDto(this CargowiseNativeOrganization cargowiseNativeOrganization)
        {
            return new CargowiseNativeOrganizationDto
            {
                Id = cargowiseNativeOrganization.Id,
                NativeOrganizationData = cargowiseNativeOrganization.NativeOrganizationData
            };
        }
        public static ResetPasswordDto AsDto(this ResetPassword resetPasswordData)
        {
            return new ResetPasswordDto
            {
                PasswordResetToken = resetPasswordData.PasswordResetToken,
                ResetTokenExpires = resetPasswordData.ResetTokenExpires
            };
        }
        public static CargowiseNativeUnlocoDto AsDto(this CargowiseNativeUnloco cargowiseNativeUnloco)
        {
            return new CargowiseNativeUnlocoDto
            {
                Id = cargowiseNativeUnloco.Id,
                NativeUnlocoData = cargowiseNativeUnloco.NativeUnlocoData
            };
        }
        public static CargowiseNativeVesselDto AsDto(this CargowiseNativeVessel cargowiseNativeVessel)
        {
            return new CargowiseNativeVesselDto
            {
                Id = cargowiseNativeVessel.Id,
                NativeVesselData = cargowiseNativeVessel.NativeVesselData
            };
        }
        public static OrderDetailDto OrderDetailDto(this OrderDetail orderDetailModel)
        {
            return new OrderDetailDto()
            {
                ShipmentNo = orderDetailModel.ShipmentNo,
                Orders = orderDetailModel.OrderLines
            };
        }
        public static StatusDataDto AsDto(this StatusData statusData)
        {
            return new StatusDataDto
            {
                Id = statusData.Id,
                HEXCODE = statusData.HEXCODE,
                NAME = statusData.NAME
            };
        }
        public static ReferenceDetailDto ReferenceDetailDto(this ReferenceNumber referenceNumber)
        {
            return new ReferenceDetailDto()
            {
                ShipmentNo = referenceNumber.ShipmentNo,
                ReferenceNumbers = referenceNumber.ReferenceDetails
            };
        }
        public static StatusDataDto CreateAsDto(this StatusData statusData)
        {
            return new StatusDataDto
            {
                HEXCODE = statusData.HEXCODE,
                NAME = statusData.NAME
            };
        }
        public static BookingShipmentDto AsDto(this CargowiseBookingShipment univ)
        {
            StatusDataDto statusData = new StatusDataDto();
            return new BookingShipmentDto
            {
                ShipmentNo = univ.DataSourceBookingKey,
                shipperRef = univ.ImportantShipment != null ? univ.ImportantShipment.ShipperRef : null,
                Etd = univ.ImportantShipment != null ? univ.ImportantShipment.ETD : null,
                ISOEtd = univ.ImportantShipment != null ? univ.ImportantShipment.ISOETD : DateTime.MinValue,
                Product = univ.UniversalShipmentData.Shipment.GoodsDescription,
                Pack = univ.ImportantShipment.PackQuantity,
                // ! PATH NYA BELUM KETEMU
                ProductCode = univ.ImportantShipment != null ? univ.ImportantShipment.ProductCode : null,
                JobNo = univ.DataSourceBookingKey,
                Origin = univ.ImportantShipment != null ? univ.ImportantShipment.Origin : null,
                Destination = univ.ImportantShipment != null ? univ.ImportantShipment.Destination : null,
                weight = univ.ImportantShipment.TotalWeight,
                Volume = univ.ImportantShipment.TotalVolume,
                Value = univ.ImportantShipment.GoodsValue,
                LastMilestoneDesc = univ.ImportantShipment.LastMilestoneDesc
            };

        }
        
        public static BookingShipmentDetailDto SummaryShipmentDetailAsDto(this CargowiseBookingShipment univ, string shipmentno)
        {

            return new BookingShipmentDetailDto
            {
                JobNo = univ.DataSourceBookingKey != null ? univ.DataSourceBookingKey : null,
                Consignor = univ.ImportantShipment?.Consignor,
                ConsignorContact = univ.ImportantShipment?.ConsignorNumber,
                Consignee = univ.ImportantShipment?.Consignee,
                ConsigneeContact = univ.ImportantShipment?.ConsigneeNumber,
                Origin = univ.ImportantShipment?.Origin,
                Destination = univ.ImportantShipment?.Destination,

                ETD = univ.ImportantShipment?.ETD,
                ISOETD = univ.ImportantShipment != null ? univ.ImportantShipment.ISOETD : DateTime.MinValue,
                ETA = univ.ImportantShipment?.ETA,
                ISOETA = univ.ImportantShipment != null ? univ.ImportantShipment.ISOETA : DateTime.MinValue,
                TransportMode = univ.ImportantShipment?.TransportMode,

                BookingDate = univ.ImportantShipment?.BookingDate,
                ISOBookingDate = univ.ImportantShipment != null ? univ.ImportantShipment.ISOBookingDate : DateTime.MinValue,

                ShipperRefNo = univ.ImportantShipment?.ShipperRef,

                GoodsDescription = univ.ImportantShipment?.Product,
                DetailedGoodsDescription = univ.ImportantShipment.Notes,
                InsuranceValue = univ.ImportantShipment?.InsuranceValue,
                WarehouseRec = univ.ImportantShipment?.ReceivedDate,

                ServiceLevel = univ.ImportantShipment?.ServiceLevel,
                Incoterm = univ.ImportantShipment?.Incoterm,
                AdditionalTerm = univ.ImportantShipment?.AdditionalTerms,
                ReleaseType = univ.ImportantShipment?.ReleaseType,
                OnBoard = univ.ImportantShipment?.OnBoard,
                ChargesApply = univ.ImportantShipment?.ChargesApply,
                PickupAgent = univ.ImportantShipment?.PickupAgent,
                DeliveryAgent = univ.ImportantShipment?.DeliveryAgent,
                PickupFrom = new string[]
                           {
                               univ.ImportantShipment?.Consignor,
                               univ.ImportantShipment?.ConsignorAdditionalAddress,
                               univ.ImportantShipment?.ConsignorAddress,
                               univ.ImportantShipment?.ConsignorAddress2,
                               univ.ImportantShipment?.ConsignorCity,
                               univ.ImportantShipment?.ConsignorState,
                               univ.ImportantShipment?.ConsignorPoBox
                           },
                DeliverTo = new string[]
                           {
                               univ.ImportantShipment?.Consignee,
                               univ.ImportantShipment?.ConsigneeAdditionalAddress,
                               univ.ImportantShipment?.ConsigneeAddress,
                               univ.ImportantShipment?.ConsigneeAddress2,
                               univ.ImportantShipment?.ConsigneeCity,
                               univ.ImportantShipment?.ConsigneeState,
                               univ.ImportantShipment?.ConsigneePoBox
                           },
                EstimatedPickup = univ.ImportantShipment?.PickupEst,
                ISOEstimatedPickup = univ.ImportantShipment != null ? univ.ImportantShipment.ISOPickupTime : DateTime.MinValue,
                PickupCartageAdvised = univ.ImportantShipment?.PickupeCartageAdvised,
                PickuRequiredBy = univ.ImportantShipment?.PickupRequired,

                EstimatedDelivery = univ.ImportantShipment?.DeliveryDate,
                ISOEstimatedDelivery = univ.ImportantShipment != null ? univ.ImportantShipment.ISODeliveryTime : DateTime.MinValue,
                DeliveryRequiredBy = univ.ImportantShipment?.DeliveryRequired,
                ReqBillingParty = univ.ImportantShipment?.SendersLocalClient,
                CustomsNo = univ.ImportantShipment?.ContainerNumber,
                MarksNumbers = univ.ImportantShipment?.Notes,
                SpecialInstructions = univ.ImportantShipment?.Notes,
                VesselName = univ.ImportantShipment?.Vessel,
                GoodsPickup = univ.ImportantShipment?.PickupGoods,
                CargowiseUniversalDocumentRequest = univ.cargowiseUniversalDocumentRequest != null ? univ.cargowiseUniversalDocumentRequest : null,
                GoodsDelivered = univ.ImportantShipment?.DeliveryGoods,
                VoyageFlight = univ.ImportantShipment?.VoyageFlightNo

            };
        }
    }
}
