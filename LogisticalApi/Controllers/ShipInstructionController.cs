using LogisticalApi.Dtos;
using LogisticalApi.Dtos.BookingData;
using LogisticalApi.Dtos.Email;
using LogisticalApi.Dtos.Pagination;
using LogisticalApi.Helpers;
using LogisticalApi.Models;
using LogisticalApi.Models.CargowiseData;
using LogisticalApi.Models.Staff;
using LogisticalApi.Services;
using LogisticalApi.Services.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LogisticalApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ShipInstructionController : Controller
    {
        private readonly IUriService _iUriService;
        private readonly IShipInstructionService _shipInstructionService;
        private readonly IMailgunService _mailgunService;
        private ILogger<ShipInstructionController> _logger;
        private readonly PDFService _pdfService;
        private readonly CurrentStaffHelper _currentStaff;

        private AllResponseDto _response = new AllResponseDto();

        public ShipInstructionController(
            IUriService iUriService, 
            CurrentStaffHelper currentStaff, 
            IShipInstructionService shipInstructionService,
            ILogger<ShipInstructionController> logger,
            PDFService pdfService,
            IMailgunService mailgunService
            )
        {
            _iUriService = iUriService;
            _currentStaff = currentStaff;
            _shipInstructionService = shipInstructionService;
            _logger = logger;
            _mailgunService = mailgunService;
            _pdfService = pdfService;
        }

        //T: api/ShipInstruction
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetShippingInstructions([FromQuery] PaginationFilterDto filter, [FromQuery] BookingFilterDto? bookingFilter)
        {
            try
            {
                var staff = _currentStaff.GetCurrentUser();

                var route = Request.Path.Value;
                var validFilter = new PaginationFilterDto(filter.PageNumber, filter.PageSize);
                int number = validFilter.PageNumber.GetValueOrDefault(1);
                int page = validFilter.PageSize.GetValueOrDefault(50);
                IEnumerable<ShipInstruction> ShipInstruction = await _shipInstructionService.GetShippingInstructions(staff, filter, bookingFilter);

                int indexStart = ((number - 1) * page) + 1;
                int indexEnd = indexStart + ShipInstruction.Count() - 1;
                if (indexEnd == 0) indexStart = 0;
                int totalRecords = 0;
                var additionals = await _shipInstructionService.GetStatusCount(staff, null, bookingFilter);

                var groupedStatusCounts = additionals
                     .GroupBy(kvp => kvp.Key.ToLower())
                     .ToDictionary(
                         g => g.Key.ToLower(),
                         g => g.Sum(keyValuePair => keyValuePair.Value)
                     );

                if (!string.IsNullOrEmpty(filter.Status) && Enum.TryParse<BookingStatus>(filter.Status, true, out var status))
                {
                    totalRecords = groupedStatusCounts.GetValueOrDefault(filter.Status.ToLower(), 0);
                    if (totalRecords < filter.PageSize) indexEnd = totalRecords;
                }
                else
                {
                    totalRecords = additionals.Values.Sum();
                    if (totalRecords < filter.PageSize) indexEnd = totalRecords;
                }
                PagedResponseDto<List<ShipInstruction>> pagedReponse = PaginationHelper.CreatePagedReponse<ShipInstruction>(ShipInstruction.ToList(), groupedStatusCounts, validFilter, totalRecords, _iUriService, route, filter.Search, indexStart, indexEnd);

                return Ok(pagedReponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                Console.WriteLine(ex.StackTrace);
                Console.WriteLine(ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, _response);

            };
        }

        [HttpGet("{shipNo}")]
        [Authorize]
        public IActionResult GetShippingInstruction(string shipNo)
        {
            try
            {
                var shipment = _shipInstructionService.GetShipInstruction(shipNo);
                if (shipment is not null)
                {
                    _response.Data = shipment;
                    _response.IsSuccess = true;
                    _response.Message = "successfully retrieved data";

                    _logger.LogInformation(_response.Message);
                    return Ok(_response);
                }
                return NotFound();
            }
            catch (Exception e)
            {
                _logger.LogError(e, e.Message);
                _response.Message = e.Message;
                return StatusCode(StatusCodes.Status500InternalServerError, _response);
            }
        }

        [HttpGet("GetCountStatus")]
        [Authorize]
        public async Task<IActionResult> GetStatusCount([FromQuery] DashboardFilterDto dashboardFilter, [FromQuery] BookingFilterDto? bookingFilter)
        {
            try
            {
                var staff = _currentStaff.GetCurrentUser();
                var status = await _shipInstructionService.GetStatusCount(staff, dashboardFilter, bookingFilter);
                _response.Data = status;
                _response.IsSuccess = true;
                _response.Message = "successfully get booking status count";
                return Ok(_response);
            }
            catch (Exception e)
            {
                _logger.LogError(e, e.Message);
                _response.Message = e.Message;
                return StatusCode(StatusCodes.Status500InternalServerError, _response);
            }
        }

        [HttpPost("submit")]
        [Authorize]
        public async Task<IActionResult> SubmitShippingInstruction([FromBody] ShipInstructionCreate? shipInstruction)
        {
            try
            {
                _response.Message = "Can't Submit Data";
                var user = _currentStaff.GetCurrentUser();
                dynamic updatedBookingShipment = await _shipInstructionService.SubmitShippingInstruction(shipInstruction, user.Id);

                if (updatedBookingShipment != null)
                {
                    SendSubmittedShippingInstruction(_shipInstructionService.GetShipInstruction(shipInstruction?.BookingNo));

                    _response.Data = updatedBookingShipment;
                    _response.IsSuccess = true;
                    _response.Message = "success submit data";

                    return Ok(_response);
                }

                _logger.LogInformation(_response.Message);

                return UnprocessableEntity(_response);
            }
            catch (KeyNotFoundException ex)
            {
                _response = new AllResponseDto();
                _response.Message = ex.Message;
                return StatusCode(StatusCodes.Status404NotFound, _response);
            }
            catch (InvalidOperationException ex)
            {
                _response = new AllResponseDto();
                _response.Message = ex.Message;
                return StatusCode(StatusCodes.Status400BadRequest, _response);
            }
            catch (Exception e)
            {
                _logger.LogError(e, e.Message);
                _response.Message = e.Message;
                return StatusCode(StatusCodes.Status500InternalServerError, _response);
            }
        }

        [HttpPost("draft")]
        [Authorize]
        public async Task<IActionResult> DraftVendorBookingAsync([FromBody] ShipInstructionCreate form)
        {
            try
            {
                var user = _currentStaff.GetCurrentUser();
                CargowiseBookingShipment requestBooking = await _shipInstructionService.DraftShippingInstruction(form, user.Id);

                _response.Data = requestBooking;
                _response.IsSuccess = true;
                _response.Message = "success saved draft!";

                _logger.LogInformation(_response.Message);

                return Ok(_response);
            }
            catch (KeyNotFoundException e)
            {
                _response = new AllResponseDto { Message = e.Message };
                return StatusCode(StatusCodes.Status404NotFound, _response);
            }
            catch (Exception e)
            {
                _logger.LogError(e, e.Message);
                _response.Message = e.Message;
                return StatusCode(StatusCodes.Status500InternalServerError, _response);
            }

        }

        [HttpPost("verify-token/{shipmentNo}/{token}")]
        public async Task<IActionResult> CompleteShipInstructionByToken(string shipmentNo, string token)
        {
            try
            {
                // Decode token to get vendor info
                dynamic tokenData = _shipInstructionService.DecodeTokenWithVendorInfo(token);

                _shipInstructionService.SetShipInstructionToComplete(shipmentNo, token);

                await SendAcknowledgmentEmails(shipmentNo, tokenData);

                _response.Data = null;
                _response.IsSuccess = true;
                _response.Message = $"Shipping instruction ({shipmentNo ?? string.Empty}) marked as completed successfully.";
                return Ok(_response);
            }
            catch (InvalidOperationException ex)
            {
                _response.Data = null;
                _response.IsSuccess = false;
                _response.Message = ex.Message;

                return BadRequest(_response);
            }
            catch (KeyNotFoundException ex)
            {
                _response.Data = null;
                _response.IsSuccess = false;
                _response.Message = ex.Message;

                return NotFound(_response);
            }
            catch (UnauthorizedAccessException ex)
            {
                _response.Data = null;
                _response.IsSuccess = false;
                _response.Message = ex.Message;

                return Unauthorized(_response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);

                _response.Data = null;
                _response.IsSuccess = false;
                _response.Message = $"An error occurred while completing the shipping instruction ({shipmentNo}).";

                return StatusCode(StatusCodes.Status500InternalServerError, _response);
            }
        }

        private async Task SendAcknowledgmentEmails(string shipmentNo, dynamic tokenData)
        {
            try
            {
                // Get shipping instruction details
                var shipInstructionDetails = _shipInstructionService.GetShipInstruction(shipmentNo);

                if (shipInstructionDetails == null)
                {
                    _logger.LogWarning($"Could not find shipping instruction details for {shipmentNo}");
                    return;
                }

                // Extract vendor info from token
                string vendorEmail = tokenData.GetProperty("VendorEmail").GetString();
                string vendorName = tokenData.GetProperty("VendorName").GetString();
                string emailByBranch = shipInstructionDetails.VendorField?.EmailByBranch;

                // Generate PDF for attachment
                byte[] pdfBytes = new byte[0];
                try
                {
                    var consignee = shipInstructionDetails?.RelatedParties?.ConsigneeDocumentaryAddress?.Company ?? "N/A";
                    var consignor = shipInstructionDetails?.RelatedParties?.ConsignorDocumentaryAddress?.Company ?? "N/A";
                    var notifyParty = shipInstructionDetails?.RelatedParties?.NotifyPartiesAddress?.Company ?? "N/A";
                    var consigneePickupAddress = shipInstructionDetails?.RelatedParties?.ConsigneePickupAddress?.Company ?? "N/A";
                    var consignorPickupAddress = shipInstructionDetails?.RelatedParties?.ConsignorPickupAddress?.Company ?? "N/A";

                    int totalAddress = new object[] {
                consignee, consignor, notifyParty, consigneePickupAddress, consignorPickupAddress
            }.Count(x => x != null);

                    // Create temporary current staff object for PDF generation
                    var tempStaff = new CurrentStaff
                    {
                        Email = vendorEmail,
                        FullName = vendorName
                    };

                    string htmlContent = GenerateBookingHtmlFromTemplate(shipInstructionDetails, totalAddress, tempStaff);
                    string printby = GetPrintBy(vendorName);
                    pdfBytes = _pdfService.GeneratePdfFromHtml(htmlContent, printby);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to generate PDF for shipping instruction acknowledgment.");
                }

                // Prepare email data for vendor
                var vendorMailData = new SendMailgunDto()
                {
                    Email = vendorEmail,
                    FullName = vendorName,
                    MailType = "ShipInstructionAcknowledged",
                    BookingReference = shipInstructionDetails?.ShipInstructionNo ?? shipmentNo,
                    OriginPort = shipInstructionDetails?.DetailsOrigin?.OriginPort?.Description ?? "N/A",
                    DestinationPort = shipInstructionDetails?.DetailsDestination?.DestinationPort?.Description ?? "N/A",

                    Consignee = shipInstructionDetails?.RelatedParties?.ConsigneeDocumentaryAddress?.Company ?? "N/A",
                    Consignor = shipInstructionDetails?.RelatedParties?.ConsignorDocumentaryAddress?.Company ?? "N/A",
                    NotifyParty = shipInstructionDetails?.RelatedParties?.NotifyPartiesAddress?.Company ?? "N/A",

                    EstimatedDelivery = shipInstructionDetails?.DetailsDestination?.DeliveryRequiredBy ?? "N/A",
                    ContainerInfo = GetContainerInfo(shipInstructionDetails),

                    VendorEmail = vendorEmail,
                    VendorName = vendorName,
                    OperatorEmail = emailByBranch,
                    PdfAttachment = pdfBytes,
                    PdfFileName = $"final-shipping-instruction-{shipmentNo}.pdf"
                };

                // Prepare email data for operator
                var operatorMailData = new SendMailgunDto()
                {
                    Email = emailByBranch,
                    FullName = "IFB Operation Team",
                    MailType = "ShipInstructionAcknowledged",
                    BookingReference = shipInstructionDetails?.ShipInstructionNo ?? shipmentNo,
                    OriginPort = shipInstructionDetails?.DetailsOrigin?.OriginPort?.Description ?? "N/A",
                    DestinationPort = shipInstructionDetails?.DetailsDestination?.DestinationPort?.Description ?? "N/A",

                    Consignee = shipInstructionDetails?.RelatedParties?.ConsigneeDocumentaryAddress?.Company ?? "N/A",
                    Consignor = shipInstructionDetails?.RelatedParties?.ConsignorDocumentaryAddress?.Company ?? "N/A",
                    NotifyParty = shipInstructionDetails?.RelatedParties?.NotifyPartiesAddress?.Company ?? "N/A",

                    EstimatedDelivery = shipInstructionDetails?.DetailsDestination?.DeliveryRequiredBy ?? "N/A",
                    ContainerInfo = GetContainerInfo(shipInstructionDetails),

                    VendorEmail = vendorEmail,
                    VendorName = vendorName,
                    OperatorEmail = emailByBranch,
                    PdfAttachment = pdfBytes,
                    PdfFileName = $"final-shipping-instruction-{shipmentNo}.pdf"
                };

                // Send emails
                if (!string.IsNullOrEmpty(vendorEmail))
                {
                    _mailgunService.SendShipInstructionAcknowledgment(vendorMailData, isForVendor: true);
                }

                if (!string.IsNullOrEmpty(emailByBranch))
                {
                    _mailgunService.SendShipInstructionAcknowledgment(operatorMailData, isForVendor: false);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Failed to send acknowledgment emails for shipping instruction {shipmentNo}");
            }
        }

        private string GetPrintBy(string VendorName)
        {
            return $"PRINTED BY\n{VendorName ?? "System"}";
        }

        #region EmailFunction
        private string GenerateBookingHtmlFromTemplate(ShipInstructionDetails shipInstructionDetails, int totalAddresses, CurrentStaff currentStaff)
        {
            // Organization
            var consignee = shipInstructionDetails?.RelatedParties?.ConsigneeDocumentaryAddress;
            var consignor = shipInstructionDetails?.RelatedParties?.ConsignorDocumentaryAddress;
            var notifyParty = shipInstructionDetails?.RelatedParties?.NotifyPartiesAddress;
            var consigneePickupAddress = shipInstructionDetails?.RelatedParties?.ConsigneePickupAddress;
            var consignorPickupAddress = shipInstructionDetails?.RelatedParties?.ConsignorPickupAddress;

            // Other information
            var details = shipInstructionDetails?.ShipmentDetails.FirstOrDefault() ?? null;

            // Tentukan template berdasarkan total addresses
            string templateFileName = totalAddresses == 5 ? "ShippingInstruction-5.html" : "ShippingInstruction-3.html";

            // Read template from file
            string templatePath = Path.Combine(Directory.GetCurrentDirectory(), "Templates", templateFileName);
            if (!System.IO.File.Exists(templatePath))
            {
                throw new FileNotFoundException($"Template file not found at: {templatePath}");
            }

            string templateContent = System.IO.File.ReadAllText(templatePath);

            // Prepare container information for table
            string containerRows = "";
            string containerSummary = "";

            // Prepare container information for table
            if (shipInstructionDetails.DetailsContainers != null && shipInstructionDetails.DetailsContainers.Any())
            {
                var summaryList = shipInstructionDetails.DetailsContainers
                    .Select(c => $"{c.ContainerCount}x{c.ContainerTypeCode ?? ""}")
                    .Where(s => !string.IsNullOrEmpty(s.Replace("x", "")));
                containerSummary = string.Join(", ", summaryList);

                foreach (var container in shipInstructionDetails.DetailsContainers)
                {
                    containerRows += $@"
        <tr>
            <td style=""width:16.6666%; border:none; padding:6px 8px; text-align:left;"">{container?.ContainerNumber ?? ""}</td>
            <td style=""width:16.6666%; border:none; padding:6px 8px; text-align:left;"">{container?.ContainerTypeCode ?? ""}</td>
            <td style=""width:16.6666%; border:none; padding:6px 8px; text-align:left;"">{container?.ContainerCount}</td>
            <td style=""width:16.6666%; border:none; padding:6px 8px; text-align:left;"">{container?.SealNumber ?? ""}</td>
        </tr>";
                }
            }

            // Prepare packing information for table
            string packingRows = "";

            if (shipInstructionDetails?.DetailsPacklines != null && (shipInstructionDetails?.DetailsPacklines?.Any() ?? false))
            {
                foreach (var pack in shipInstructionDetails?.DetailsPacklines ?? Enumerable.Empty<ShipInstructionDetailsPacklines>())
                {
                    packingRows += $@"
        <tr>
            <td style=""""width:11.11%; border:none; padding:6px 8px; text-align:left;"""">{pack?.Packs ?? 0}</td>
            <td style=""""width:11.11%; border:none; padding:6px 8px; text-align:left;"""">{pack?.PackageTypeDescription ?? ""}</td>
            <td style=""""width:11.11%; border:none; padding:6px 8px; text-align:left;"""">{pack?.WeightMeasure?.Qty} {pack?.WeightMeasure?.UnitCode ?? ""}</td>
            <td style=""""width:11.11%; border:none; padding:6px 8px; text-align:left;"""">{pack?.VolumeMeasure?.Qty} {pack?.VolumeMeasure?.UnitCode ?? ""}</td>
            <td style=""""width:11.11%; border:none; padding:6px 8px; text-align:left;"""">{pack?.VolumeMeasure?.Qty} {pack?.VolumeMeasure?.UnitCode ?? ""}</td>
            <td style=""""width:11.11%; border:none; padding:6px 8px; text-align:left;"""">{pack?.LengthMeasure} {pack?.UnitDimension?.UnitCode ?? ""}</td>
            <td style=""""width:11.11%; border:none; padding:6px 8px; text-align:left;"""">{pack?.WidthMeasure}</td>
            <td style=""""width:11.11%; border:none; padding:6px 8px; text-align:left;"""">{pack?.HeightMeasure}</td>
            <td style=""""width:11.11%; border:none; padding:6px 8px; text-align:left;"""">{pack?.Commodity.Code ?? ""}</td>
        </tr>";

                }
            }

            // Jika menggunakan template pdf5.html, perlu handling khusus untuk 5 address
            if (totalAddresses == 5)
            {
                // Untuk template pdf5.html, ambil address yang berbeda
                templateContent = templateContent
                    // Header Information
                    .Replace("{{BOOKING_NO}}", shipInstructionDetails?.ShipInstructionNo)
                    .Replace("{{DATE}}", DateTime.Now.ToString("dd-MMM-yy HH:mm"))
                    .Replace("{{SHIPPER_REF}}", details?.ShippersRef ?? "")
                    .Replace("{{TRANSPORT_MODE_NAME}}", details?.TransportMode ?? "Sea Freight")
                    .Replace("{{CONTAINER_MODE_CODE}}", details?.ContainerModeCode ?? "FCL")

                    // Shipper Information (First shipper address)
                    .Replace("{{SHIPPER_ADDRESS}}", $"{consignor?.Company ?? ""}<br>{consignor?.Address1 ?? ""}<br>{consignor?.Address2 ?? ""}<br>{consignor?.City ?? ""}, {consignor?.State?.Description ?? ""}")

                    // Shipper Pickup Address (Second shipper address)
                    .Replace("{{SHIPPER_PICKUP_ADDRESS}}", consignorPickupAddress != null ?
                        $"{consignorPickupAddress.Company}<br>{consignorPickupAddress.Address1}<br>{consignorPickupAddress.Address2}<br>{consignorPickupAddress.City}, {consignorPickupAddress.State?.Description}" :
                        "Same as Shipper Address")

                    // Consignee Information (First consignee address)
                    .Replace("{{CONSIGNEE_ADDRESS}}", $"{consignee?.Company ?? ""}<br>{consignee?.Address1 ?? ""}<br>{consignee?.Address2 ?? ""}<br>{consignee?.City ?? ""}, {consignee?.State?.Description ?? ""}")

                    // Consignee Delivery Address (Second consignee address)
                    .Replace("{{CONSIGNEE_DELIVERY_ADDRESS}}", consigneePickupAddress != null ?
                        $"{consigneePickupAddress.Company}<br>{consigneePickupAddress.Address1}<br>{consigneePickupAddress.Address2}<br>{consigneePickupAddress.City}, {consigneePickupAddress.State?.Description}" :
                        "Same as Consignee Address")

                    // Notify Party Information
                    .Replace("{{NOTIFY_PARTY_ADDRESS}}", notifyParty != null ?
                        $"{notifyParty?.Company ?? ""}<br>{notifyParty?.Address1 ?? ""}<br>{notifyParty?.Address2 ?? ""}<br>{notifyParty?.City ?? ""}, {notifyParty?.State?.Description ?? ""}" :
                        "Same as Consignee")

                    // Routing Details
                    .Replace("{{MODE}}", details?.TransportMode ?? string.Empty)
                    .Replace("{{ORIGIN}}", shipInstructionDetails?.DetailsOrigin?.OriginPort?.Description ?? string.Empty)
                    .Replace("{{DESTINATION}}", shipInstructionDetails?.DetailsDestination?.DestinationPort?.Description ?? string.Empty)
                    .Replace("{{LOAD}}", shipInstructionDetails?.DetailsLoading.LoadingPort.Description ?? string.Empty)
                    .Replace("{{DISCH}}", shipInstructionDetails.DetailsDischarge.DischargePort.Description ?? string.Empty)
                    .Replace("{{ETD}}", DateHelper.FormatToUtcDateString(shipInstructionDetails?.DetailsDischarge?.DischargeRequiredBy) ?? string.Empty)
                    .Replace("{{ETA}}", DateHelper.FormatToUtcDateString(shipInstructionDetails?.DetailsLoading?.LoadingRequiredBy) ?? string.Empty)

                    // Charges Information
                    .Replace("{{PAYMENT_TERM}}", shipInstructionDetails?.DetailsCharges?.IncoTerm?.Description ?? string.Empty)
                    .Replace("{{ADDITIONAL_TERM}}", shipInstructionDetails?.DetailsCharges?.AdditionalTerms ?? string.Empty)
                    .Replace("{{GOODS_CURRENCY}}", shipInstructionDetails?.DetailsCharges?.GoodsValueCurrency + "-" + shipInstructionDetails?.DetailsCharges?.GoodsValueCurrency ?? string.Empty)
                    .Replace("{{GOODS_VALUE}}", shipInstructionDetails?.DetailsCharges?.GoodsValue?.ToString() ?? "0")
                    .Replace("{{INSURANCE_CURRENCY}}", shipInstructionDetails?.DetailsCharges?.InsuranceValueCurrencyCode + " - " + shipInstructionDetails?.DetailsCharges?.InsuranceValueCurrencyDescription ?? "")
                    .Replace("{{INSURANCE_VALUE}}", shipInstructionDetails?.DetailsCharges?.InsuranceValue.ToString() ?? "0")

                    // Container Information
                    .Replace("{{CONTAINER_SUMMARY}}", containerSummary)
                    .Replace("{{CONTAINER_ROWS}}", containerRows)

                    // Packing Information
                    .Replace("{{PACKING_ROWS}}", packingRows)

                    // Dangerous Good Description
                    .Replace("{{GOOD_DESCRIPTION}}", details?.GoodsDescription ?? "-")
                    .Replace("{{DG_SUBTANCE}}", "-")
                    .Replace("{{DG_NAME}}", "-")
                    .Replace("{{CLASS}}", "-")

                    // Footer Information
                    .Replace("{{PRINTED_BY}}", currentStaff?.FullName ?? "System")
                    .Replace("{{CURRENT_DATE}}", DateTime.Now.ToString("dd-MMM-yyyy"));
            }
            else
            {
                // Template pdf3.html - gunakan logic yang sudah ada
                templateContent = templateContent
                    // Header Information
                    .Replace("{{BOOKING_NO}}", shipInstructionDetails?.ShipInstructionNo)
                    .Replace("{{DATE}}", DateTime.Now.ToString("dd-MMM-yy HH:mm"))
                    .Replace("{{SHIPPER_REF}}", details?.ShippersRef ?? "")

                    // Consignor Information
                    .Replace("{{SHIPPER_ADDRESS}}", $"{consignor?.Company ?? ""}<br>{consignor?.Address1 ?? ""}<br>{consignor?.Address2 ?? ""}<br>{consignor?.City ?? ""}, {consignor?.State?.Description ?? ""}")

                    // Consignee Information
                    .Replace("{{CONSIGNEE_ADDRESS}}", $"{consignee?.Company ?? ""}<br>{consignee?.Address1 ?? ""}<br>{consignee?.Address2 ?? ""}<br>{consignee?.City ?? ""}, {consignee?.State?.Description ?? ""}")

                    // Notify Party Information
                    .Replace("{{NOTIFY_PARTY_ADDRESS}}", notifyParty != null ?
                        $"{notifyParty?.Company ?? ""}<br>{notifyParty?.Address1 ?? ""}<br>{notifyParty?.Address2 ?? ""}<br>{notifyParty?.City ?? ""}, {notifyParty?.State?.Description ?? ""}" :
                        "Same as Consignee")

                    // Shipment Details
                    .Replace("{{MODE}}", details?.TransportMode ?? string.Empty)
                    .Replace("{{ORIGIN}}", shipInstructionDetails?.DetailsOrigin?.OriginPort?.Description ?? string.Empty)
                    .Replace("{{DESTINATION}}", shipInstructionDetails?.DetailsDestination?.DestinationPort?.Description ?? string.Empty)
                    .Replace("{{LOAD}}", shipInstructionDetails.DetailsLoading.LoadingPort.Description ?? string.Empty)
                    .Replace("{{DISCH}}", shipInstructionDetails.DetailsDischarge.DischargePort.Description ?? string.Empty)
                    .Replace("{{ETD}}", DateHelper.FormatToUtcDateString(shipInstructionDetails?.DetailsDischarge?.DischargeRequiredBy) ?? string.Empty)
                    .Replace("{{ETA}}", DateHelper.FormatToUtcDateString(shipInstructionDetails?.DetailsLoading?.LoadingRequiredBy) ?? string.Empty)

                    // Charges Information
                    .Replace("{{PAYMENT_TERM}}", shipInstructionDetails?.DetailsCharges?.IncoTerm?.Description ?? string.Empty)
                    .Replace("{{ADDITIONAL_TERM}}", shipInstructionDetails?.DetailsCharges?.AdditionalTerms ?? string.Empty)
                    .Replace("{{GOODS_CURRENCY}}", shipInstructionDetails?.DetailsCharges?.GoodsValueCurrency + "-" + shipInstructionDetails?.DetailsCharges?.GoodsValueCurrency ?? string.Empty)
                    .Replace("{{GOODS_VALUE}}", shipInstructionDetails?.DetailsCharges?.GoodsValue?.ToString() ?? "0")
                    .Replace("{{INSURANCE_CURRENCY}}", shipInstructionDetails?.DetailsCharges?.InsuranceValueCurrencyCode + " - " + shipInstructionDetails?.DetailsCharges?.InsuranceValueCurrencyDescription ?? "")
                    .Replace("{{INSURANCE_VALUE}}", shipInstructionDetails?.DetailsCharges?.InsuranceValue.ToString() ?? "0")

                    // Container Information
                    .Replace("{{CONTAINER_SUMMARY}}", containerSummary)
                    .Replace("{{CONTAINER_ROWS}}", containerRows)

                    // Packing Information
                    .Replace("{{PACKING_ROWS}}", packingRows)

                    // Goods Description
                    .Replace("{{GOODS_DESCRIPTION}}", details?.GoodsDescription ?? "-")

                    // Footer Information
                    .Replace("{{PRINTED_BY}}", currentStaff?.FullName ?? "System")
                    .Replace("{{CURRENT_DATE}}", DateTime.Now.ToString("dd-MMM-yyyy"));
            }

            return templateContent;
        }

        private void SendSubmittedShippingInstruction(ShipInstructionDetails shipInstructionDetails)
        {
            // Get current user
            var user = _currentStaff.GetCurrentUser();

            // Target branch
            var targetBranchEmail = shipInstructionDetails.VendorField.EmailByBranch;

            // Organization
            var consignee = shipInstructionDetails?.RelatedParties?.ConsigneeDocumentaryAddress?.Company ?? "N/A";
            var consignor = shipInstructionDetails?.RelatedParties?.ConsignorDocumentaryAddress?.Company ?? "N/A";
            var notifyParty = shipInstructionDetails?.RelatedParties?.NotifyPartiesAddress?.Company ?? "N/A";
            var consigneePickupAddress = shipInstructionDetails?.RelatedParties?.ConsigneePickupAddress?.Company ?? "N/A";
            var consignorPickupAddress = shipInstructionDetails?.RelatedParties?.ConsignorPickupAddress?.Company ?? "N/A";

            // Container information
            string containerInfo = "N/A";

            if (shipInstructionDetails != null && shipInstructionDetails?.DetailsContainers?.Any() == true)
            {
                containerInfo = string.Join(", ",
                    shipInstructionDetails.DetailsContainers.Select(c =>
                        string.IsNullOrWhiteSpace(c.ContainerTypeCode)
                            ? $"{c.ContainerNumber}"
                            : $"{c.ContainerNumber} ({c.ContainerTypeCode})"
                    )
                );
            }

            // PDF here
            byte[] pdfBytes = new byte[0];

            try
            {
                int totalAddress = new object[] {
                    consignee, consignor, notifyParty, consigneePickupAddress, consignorPickupAddress
                }.Count(x => x != null);

                string htmlContent = GenerateBookingHtmlFromTemplate(shipInstructionDetails, totalAddress, user);
                string printby = GetPrintBy(shipInstructionDetails?.ShipmentDetails?.FirstOrDefault()?.VendorName);
                pdfBytes = _pdfService.GeneratePdfFromHtml(htmlContent, printby);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to generate PDF for booking.");
            }

            // Mail data
            var mailData = new SendMailgunDto()
            {
                Email = shipInstructionDetails?.VendorField?.EmailByBranch ?? string.Empty, // Email OPERATOR
                FullName = "IFB Operator",
                MailType = "ShipInstructionSubmitted",
                BookingReference = shipInstructionDetails?.ShipInstructionNo ?? "N/A",
                OriginPort = shipInstructionDetails?.DetailsOrigin?.OriginPort?.Description ?? "N/A",
                DestinationPort = shipInstructionDetails?.DetailsDestination?.DestinationPort?.Description ?? "N/A",

                Consignee = consignee,
                Consignor = consignor,
                NotifyParty = notifyParty,

                EstimatedDelivery = shipInstructionDetails?.DetailsDestination?.DeliveryRequiredBy ?? "N/A",
                ContainerInfo = containerInfo,

                VendorEmail = _currentStaff.GetCurrentUser().Email,
                VendorName = _currentStaff.GetCurrentUser().FullName,
                PdfAttachment = pdfBytes,

                Token = shipInstructionDetails?.VendorField.ResetToken ?? string.Empty
            };

            // Kirim ke operator menggunakan vendor sebagai sender
            _mailgunService.SendSubmittedShippingInstruction(mailData, user);
        }
        #endregion
        private string GetContainerInfo(ShipInstructionDetails shipInstructionDetails)
        {
            if (shipInstructionDetails?.DetailsContainers?.Any() == true)
            {
                return string.Join(", ",
                    shipInstructionDetails.DetailsContainers.Select(c =>
                        string.IsNullOrWhiteSpace(c.ContainerTypeCode)
                            ? $"{c.ContainerNumber}"
                            : $"{c.ContainerNumber} ({c.ContainerTypeCode})"
                    )
                );
            }
            return "N/A";
        }
    }
}
