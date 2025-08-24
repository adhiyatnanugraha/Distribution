using ControlGlobalApi.Services.Interface;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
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
using System.Text;
using CargowiseLibrary.UniversalShipment;
using System.Collections.Generic;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.ComponentModel;
using System.Text.RegularExpressions;

namespace LogisticalApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VendorBookingController : Controller
    {
        private readonly IUriService _iUriService;
        private readonly IVendorBookingService _vendorBookingService;
        private ILogger<VendorBookingController> _logger;
        private readonly CurrentStaffHelper _currentStaff;
        private readonly IEmailService _emailService;
        private readonly PDFService _pdfService;
        private readonly IMailgunService _mailgunService;
        private AllResponseDto _response = new AllResponseDto();
        public VendorBookingController(
            IUriService iUriService,
            CurrentStaffHelper currentStaff,
            IVendorBookingService vendorBookingService,
            ILogger<VendorBookingController> logger,
            IMailgunService mailgunService,
            PDFService pDFService,
            IEmailService emailService
            )
        {
            _iUriService = iUriService;
            _vendorBookingService = vendorBookingService;
            _currentStaff = currentStaff;
            _logger = logger;
            _mailgunService = mailgunService;
            _pdfService = pDFService;
            _emailService = emailService;
        }
        
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetVendorBookings([FromQuery] PaginationFilterDto filter, [FromQuery] BookingFilterDto? bookingFilter)
        {
            try
            {
                var staff = _currentStaff.GetCurrentUser();

                var route = Request.Path.Value;
                var validFilter = new PaginationFilterDto(filter.PageNumber, filter.PageSize);
                int number = validFilter.PageNumber.GetValueOrDefault(1);
                int page = validFilter.PageSize.GetValueOrDefault(50);
                IEnumerable<VendorBooking> VendorBooking = await _vendorBookingService.GetVendorBookings(staff, filter, bookingFilter);

                int indexStart = ((number - 1) * page) + 1;
                int indexEnd = indexStart + VendorBooking.Count() - 1;
                if (indexEnd == 0) indexStart = 0;
                int totalRecords = 0;
                var additionals = await _vendorBookingService.GetStatusCounts(staff, null, bookingFilter);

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

                PagedResponseDto<List<VendorBooking>> pagedReponse = PaginationHelper.CreatePagedReponse<VendorBooking>(VendorBooking.ToList(), groupedStatusCounts, validFilter, totalRecords, _iUriService, route, filter.Search, indexStart, indexEnd);

                return Ok(pagedReponse);
            }
            catch (Exception e)
            {
                _logger.LogError(e, e.Message);
                _response.Message = e.Message;
                return StatusCode(StatusCodes.Status500InternalServerError, _response);
            };

        }

        [HttpGet("GetCountStatus")]
        [Authorize]
        public async Task<IActionResult> GetStatusCount([FromQuery] DashboardFilterDto dashboardFilter, [FromQuery] BookingFilterDto? bookingFilter)
        {
            try
            {
                var staff = _currentStaff.GetCurrentUser();
                var status = await _vendorBookingService.GetStatusCounts(staff, dashboardFilter, bookingFilter);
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

        [HttpGet("GetBookingMilestones")]
        [Authorize]
        public async Task<IActionResult> GetShipmentMilestone([FromQuery] DashboardFilterDto dashboardFilter, [FromQuery] BookingFilterDto? bookingFilter)
        {
            try
            {
                var staff = _currentStaff.GetCurrentUser();
                var status = await _vendorBookingService.GetStatusCounts(staff, dashboardFilter, bookingFilter);
                var validStatuses = new HashSet<string> { "draft", "submitted", "others" };

                var statusMap = new Dictionary<string, string>
                {
                    { "draft", "DFT" },
                    { "submitted", "DSN" },
                    { "submitted", "BKD"}
                };
                var stats = new
                {
                    Draft = status.TryGetValue("DFT", out var draft) ? draft : 0,
                    Submitted = (status.TryGetValue("DSN", out var submitted) ? submitted : 0) + (status.TryGetValue("BKD", out var booked) ? booked : 0),
                    Others = status
                            .Where(kv => kv.Key != "DFT" && kv.Key != "DSN" && kv.Key != "BKD")
                            .Sum(kv => kv.Value)

                };
                _response.Data = stats;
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

        [HttpGet("{bookNo}")]
        [Authorize]
        public IActionResult GetBookingShipment(string bookNo)
        {
            try
            {
                var shipment = _vendorBookingService.GetVendorBooking(bookNo);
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

        [HttpPost("GetDataFromCW")]
        public IActionResult GetDataFromCW(IFormFile file)
        {
            var response = new AllResponseDto();
            try
            {
                object book = null;
                List<string> bookNo = new List<string>();
                using (var stream = file.OpenReadStream())
                {
                    using (SpreadsheetDocument document = SpreadsheetDocument.Open(stream, false))
                    {

                        WorkbookPart workbookPart = document.WorkbookPart;
                        Sheet sheet = workbookPart.Workbook.Sheets.GetFirstChild<Sheet>();
                        WorksheetPart worksheetPart = (WorksheetPart)workbookPart.GetPartById(sheet.Id);
                        SheetData sheetData = worksheetPart.Worksheet.Elements<SheetData>().First();
                        foreach (Row row in sheetData.Elements<Row>())
                        {
                            foreach (Cell cell in row.Elements<Cell>())
                            {
                                bookNo.Add(GetCellValue(cell, workbookPart));
                            }
                        }
                    }
                }
                book = _vendorBookingService.RequestBookingFromCW(bookNo, null);

                if (book == null)
                {
                    response.IsSuccess = false;
                    response.Message = "Booking number is not available.";
                    return Ok(response);
                }
                response.Data = book;
                response.IsSuccess = true;
                response.Message = "Successfully retrieved Booking data";
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                response.Message = ex.Message;
                return StatusCode(StatusCodes.Status500InternalServerError, response);
            }
        }

        [HttpGet("ReadXML")]
        public IActionResult GetBookingShipmentXMLData()
        {
            try
            {
                object bookings = _vendorBookingService.GetBookingShipmentXMLData();
                _response.Data = bookings;
                _response.IsSuccess = true;
                _response.Message = "Successfully Generate Bookings Data";
                return Ok(_response);
            }
            catch (Exception e)
            {
                _logger.LogError(e, e.Message);
                _response.Message = e.Message;
                return StatusCode(StatusCodes.Status500InternalServerError, _response);
            }
        }

        [HttpPut("{bookingNo}")]
        [Authorize]
        public IActionResult UpdateVendorBooking([FromBody] UpdateBookingDto? updateBookingShipment, bool isDraft)
        {
            try
            {
                _response.Message = "Can't Update Data";
                var user = _currentStaff.GetCurrentUser();
                var updatedBookingShipment = _vendorBookingService.UpdateVendorBooking(updateBookingShipment, user, isDraft);
                if (updatedBookingShipment is not null)
                {
                    _response.Data = updatedBookingShipment;
                    _response.IsSuccess = true;
                    _response.Message = "success upadated data";
                    return Ok(_response);
                }

                _logger.LogInformation(_response.Message);

                return UnprocessableEntity(_response);
            }
            catch (Exception e)
            {
                _logger.LogError(e, e.Message);
                _response.Message = e.Message;
                return StatusCode(StatusCodes.Status500InternalServerError, _response);
            }
        }


        [HttpPost("create")]
        [Authorize]
        public async Task<IActionResult> CreateVendorBooking([FromBody] VendorBookingCreate form)
        {
            try
            {
                var user = _currentStaff.GetCurrentUser();

                form.VendorEmail = !string.IsNullOrEmpty(user.Email) ? user.Email : "dev@onebyone.io";
                form.VendorName = !string.IsNullOrEmpty(user.FullName) ? user.FullName : "Vendor";

                dynamic requestBooking = await _vendorBookingService.CreateVendorBooking(form, user.Id);

                if (!string.IsNullOrEmpty(form.EmailByBranch))
                {
                    // Get consignee, consignor, and notify party from the addresses
                    var consignee = form.ConsigneeAddress.FirstOrDefault()?.Company ?? "N/A";
                    var consignor = form.ShipperAddress.FirstOrDefault()?.Company ?? "N/A";
                    var notifyParty = form.NotifyPartiesAddress.FirstOrDefault()?.Company ?? "N/A";

                    // Format container information if available
                    string containerInfo = "N/A";
                    if (form.vendorContainerCollection != null && form.vendorContainerCollection.Any())
                    {
                        containerInfo = string.Join(", ",
                            form.vendorContainerCollection.Select(c =>
                                $"{c.ContainerNumber} ({c.ContainerType?.Code})"));
                    }

                    byte[] pdfBytes = null;
                    try
                    {

                        int totalAddress = form.ShipperAddress.Count() + form.ConsigneeAddress.Count() + form.NotifyPartiesAddress.Count();

                        //Get branch code from VendorBookingCreateBookingDetails
                        string branchCode = form.VendorBookingCreateBookingDetails?.BranchCode ?? "N/A";
                        // Use template-based HTML generation
                        string htmlContent = GenerateBookingHtmlFromTemplate(form, requestBooking?.Key ?? string.Empty, totalAddress, branchCode);
                        string printby = GetPrintBy(form.VendorName);
                        pdfBytes = _pdfService.GeneratePdfFromHtml(htmlContent, printby, $"Booking_{requestBooking?.Key ?? string.Empty}" );
                    }
                    catch (Exception pdfEx)
                    {
                        _logger.LogError(pdfEx, "Failed to generate PDF for booking");
                        // Continue without PDF if generation fails
                    }

                    var mailData = new SendMailgunDto()
                    {
                        Email = form.EmailByBranch, // Email OPERATOR
                        FullName = "IFB Operator",
                        MailType = "VendorBookingNotification",
                        BookingReference = requestBooking?.Key?.ToString() ?? "N/A",
                        OriginPort = form.OriginPortName ?? "N/A",
                        DestinationPort = form.DestinationPortName ?? "N/A",
                        BranchCode = form.VendorBookingCreateBookingDetails?.BranchCode ?? "N/A",
                        Consignee = consignee,
                        Consignor = consignor,
                        NotifyParty = notifyParty,
                        EstimatedDelivery = form.DeliveryRequiredBy ?? "N/A",
                        ContainerInfo = containerInfo,
                        VendorEmail = form.VendorEmail,
                        VendorName = form.VendorName,
                        PdfAttachment = pdfBytes
                    };

                    // Kirim ke operator menggunakan vendor sebagai sender
                    _mailgunService.SendBookingConfirmation(mailData, user);
                }

                _response.Data = requestBooking;
                _response.IsSuccess = true;
                _response.Message = "success created data";

                _logger.LogInformation(_response.Message);

                return Ok(_response);
            }
            catch (Exception e)
            {
                _logger.LogError(e, e.Message);
                _response.Message = e.Message;
                return StatusCode(StatusCodes.Status500InternalServerError, _response);
            }
        }
        private string GetPrintBy(string VendorName)
        {
            return $"PRINTED BY\n{VendorName ?? "System"}";
        }
        private string GetHeaderImageBase64(string branchCode)
        {
            try
            {
                string imagePath = string.Empty;

                // Cek apakah branch code ada di folder Branch
                string branchImagePath = Path.Combine(Directory.GetCurrentDirectory(), "Asset", "Letterhead", "Branch", $"{branchCode.ToUpper()}.png");

                if (System.IO.File.Exists(branchImagePath))
                {
                    imagePath = branchImagePath;
                    _logger.LogInformation($"Using branch letterhead for: {branchCode}");
                }
                else
                {
                    // Jika tidak ada, cek di folder Company
                    string companyImagePath = Path.Combine(Directory.GetCurrentDirectory(), "Asset", "Letterhead", "Company", $"{branchCode.ToUpper()}.png");
                    if (System.IO.File.Exists(companyImagePath))
                    {
                        imagePath = companyImagePath;
                        _logger.LogInformation($"Using company letterhead for: {branchCode}");
                    }
                    else
                    {
                        // Jika tidak ada di kedua folder, gunakan default HKS.png
                        _logger.LogWarning($"Letterhead not found for branch code: {branchCode}. Using default HKS.png");
                        imagePath = Path.Combine(Directory.GetCurrentDirectory(), "Asset", "Letterhead", "Company", "HKS.png");

                        // Final check untuk memastikan default image ada
                        if (!System.IO.File.Exists(imagePath))
                        {
                            _logger.LogError($"Default header image (HKS.png) not found at: {imagePath}");
                            return string.Empty;
                        }
                    }
                }

                // Convert image to base64
                byte[] imageBytes = System.IO.File.ReadAllBytes(imagePath);
                string base64String = Convert.ToBase64String(imageBytes);

                // Detect image type berdasarkan extension
                string extension = Path.GetExtension(imagePath).ToLower();
                string mimeType = extension switch
                {
                    ".png" => "image/png",
                    ".jpg" or ".jpeg" => "image/jpeg",
                    ".gif" => "image/gif",
                    ".bmp" => "image/bmp",
                    _ => "image/png" // default
                };

                return $"data:{mimeType};base64,{base64String}";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error loading header image for branch: {branchCode}");
                return string.Empty;
            }

        }
        private string GenerateBookingHtmlFromTemplate(VendorBookingCreate form, string bookingReference, int totalAddresses, string branchCode)
        {
            var consignee = form.ConsigneeAddress.FirstOrDefault();
            var consignor = form.ShipperAddress.FirstOrDefault();
            var notifyParty = form.NotifyPartiesAddress.FirstOrDefault();
            var details = form.VendorBookingCreateBookingDetails;

            // Tentukan template berdasarkan total addresses
            string templateFileName = totalAddresses == 5 ? "BookingConfirmation-5.html" : "BookingConfirmation-3.html";

            // Read template from file
            string templatePath = Path.Combine(Directory.GetCurrentDirectory(), "Templates", templateFileName);
            if (!System.IO.File.Exists(templatePath))
            {
                throw new FileNotFoundException($"Template file not found at: {templatePath}");
            }

            string templateContent = System.IO.File.ReadAllText(templatePath);

            string headerImageBase64 = GetHeaderImageBase64(branchCode);

            string containerRows = "";
            string containerSummary = "";

            // Prepare container information for table
            if (form.vendorContainerCollection != null && form.vendorContainerCollection.Any())
            {
                var summaryList = form.vendorContainerCollection
                    .Select(c => $"{c.ContainerCount}x{c.ContainerType?.Code ?? ""}")
                    .Where(s => !string.IsNullOrEmpty(s.Replace("x", "")));
                containerSummary = string.Join(", ", summaryList);

                foreach (var container in form.vendorContainerCollection)
                {
                    containerRows += $@"
        <tr>
            <td style=""width:16.6666%; border:none; padding:6px 8px; text-align:left;"">{container?.ContainerNumber ?? ""}</td>
            <td style=""width:16.6666%; border:none; padding:6px 8px; text-align:left;"">{container?.ContainerType?.Code ?? ""}</td>
            <td style=""width:16.6666%; border:none; padding:6px 8px; text-align:left;"">{container?.ContainerCount}</td>
            <td style=""width:16.6666%; border:none; padding:6px 8px; text-align:left;"">{container?.SealNumber ?? ""}</td>
        </tr>";
                }
            }

            // Prepare packing information for table
            string packingRows = "";
            if (form.vendorBookingCreatePacklines != null && form.vendorBookingCreatePacklines.Any())
            {
                foreach (var pack in form.vendorBookingCreatePacklines)
                {
                    packingRows += $@"
<tr>
    <td style=""width:11.11%; border:none; padding:6px 8px; text-align:left;"">{pack?.Packs ?? 0}</td>
    <td style=""width:11.11%; border:none; padding:6px 8px; text-align:left;"">{pack?.PackageTypeDescription ?? ""}</td>
    <td style=""width:11.11%; border:none; padding:6px 8px; text-align:left;"">{pack?.WeightMeasure ?? 0} {pack?.WeightMeasureUnitDescription ?? ""}</td>
    <td style=""width:11.11%; border:none; padding:6px 8px; text-align:left;"">{pack?.WeightMeasure ?? 0} {pack?.WeightMeasureUnitDescription ?? ""}</td>
    <td style=""width:11.11%; border:none; padding:6px 8px; text-align:left;"">{pack?.VolumeMeasure ?? 0} {pack?.VolumeMeasureUnitDescription ?? ""}</td>
    <td style=""width:11.11%; border:none; padding:6px 8px; text-align:left;"">{pack?.LengthMeasure ?? 0} {pack?.LengthMeasureUnitDescription ?? ""}</td>
    <td style=""width:11.11%; border:none; padding:6px 8px; text-align:left;"">{pack?.WidthMeasure ?? 0}</td>
    <td style=""width:11.11%; border:none; padding:6px 8px; text-align:left;"">{pack?.HeightMeasure ?? 0}</td>
    <td style=""width:11.11%; border:none; padding:6px 8px; text-align:left;"">{pack?.Commodity?.Code ?? ""}</td>
</tr>";
                }
            }

            templateContent = templateContent.Replace("{{HEADER_IMAGE_BASE64}}", headerImageBase64);

            // Jika menggunakan template "BookingConfirmation-5.html", perlu handling khusus untuk 5 address
            if (totalAddresses == 5)
            {
                // Untuk template pdf5.html, ambil address yang berbeda
                var shipperTrading = form.ShipperAddress.Skip(1).FirstOrDefault(); // Shipper Trading Address
                var consigneeDelivery = form.ConsigneeAddress.Skip(1).FirstOrDefault(); // Consignee Delivery Address

                templateContent = templateContent
                    // Header Information
                    .Replace("{{BOOKING_NO}}", bookingReference)
                    .Replace("{{DATE}}", DateTime.Now.ToString("dd-MMM-yy HH:mm"))
                    .Replace("{{SHIPPER_REF}}", details?.ShippersRef ?? "")
                    .Replace("{{TRANSPORT_MODE_NAME}}", form?.TransportModeDesc ?? "Sea Freight")
                    .Replace("{{CONTAINER_MODE_CODE}}", form?.ContainerModeCode ?? "FCL")

                    // Consignor Information
                    .Replace("{{CONSIGNOR_COMPANY}}", consignor?.Company ?? "")
                    .Replace("{{CONSIGNOR_ADDRESS}}", $"{consignor?.Address1 ?? ""} {consignor?.Address2 ?? ""}")
                    .Replace("{{CONSIGNOR_CITY}}", $"{consignor?.City ?? ""}, {consignor?.State?.Description ?? ""}")

                    // Shipper Information (First shipper address)
                    .Replace("{{SHIPPER_ADDRESS}}", $"{consignor?.Company ?? ""}<br>{consignor?.Address1 ?? ""}<br>{consignor?.Address2 ?? ""}<br>{consignor?.City ?? ""}, {consignor?.State?.Description ?? ""}")

                    // Shipper Pickup Address (Second shipper address)
                    .Replace("{{SHIPPER_PICKUP_ADDRESS}}", shipperTrading != null ?
                        $"{shipperTrading.Company}<br>{shipperTrading.Address1}<br>{shipperTrading.Address2}<br>{shipperTrading.City}, {shipperTrading.State?.Description}" :
                        "Same as Shipper Address")

                    // Consignee Information (First consignee address)
                    .Replace("{{CONSIGNEE_ADDRESS}}", $"{consignee?.Company ?? ""}<br>{consignee?.Address1 ?? ""}<br>{consignee?.Address2 ?? ""}<br>{consignee?.City ?? ""}, {consignee?.State?.Description ?? ""}")

                    // Consignee Delivery Address (Second consignee address)
                    .Replace("{{CONSIGNEE_DELIVERY_ADDRESS}}", consigneeDelivery != null ?
                        $"{consigneeDelivery.Company}<br>{consigneeDelivery.Address1}<br>{consigneeDelivery.Address2}<br>{consigneeDelivery.City}, {consigneeDelivery.State?.Description}" :
                        "Same as Consignee Address")

                    // Notify Party Information
                    .Replace("{{NOTIFY_PARTY_ADDRESS}}", notifyParty != null ?
                        $"{notifyParty?.Company ?? ""}<br>{notifyParty?.Address1 ?? ""}<br>{notifyParty?.Address2 ?? ""}<br>{notifyParty?.City ?? ""}, {notifyParty?.State?.Description ?? ""}" :
                        "Same as Consignee")

                    // Routing Information
                    .Replace("{{MODE}}", form.TransportModeDesc ?? "SEA")
                    .Replace("{{ORIGIN}}", form.OriginPortName ?? "")
                    .Replace("{{DESTINATION}}", form.DestinationPortName ?? "")
                    .Replace("{{LOAD}}", form.PortOfLoadingName ?? "")
                    .Replace("{{DISCH}}", form?.PortOfDischargeName ?? "")
                    .Replace("{{ETD}}", DateHelper.FormatToUtcDateString(form.PickupRequiredBy) ?? string.Empty)
                    .Replace("{{ETA}}", DateHelper.FormatToUtcDateString(form.DeliveryRequiredBy) ?? string.Empty)

                    // Charges Information
                    .Replace("{{PAYMENT_TERM}}", details?.IncoTermCode ?? "PPD - Prepaid")
                    .Replace("{{ADDITIONAL_TERM}}", details?.AdditionalTerms ?? "N")
                    .Replace("{{GOODS_CURRENCY}}", details?.GoodsValueCurrencyDescription ?? "")
                    .Replace("{{GOODS_VALUE}}", details?.GoodsValue.ToString() ?? "0")
                    .Replace("{{INSURANCE_CURRENCY}}", details?.InsuranceValueCurrencyCode ?? "")
                    .Replace("{{INSURANCE_VALUE}}", details?.InsuranceValue.ToString() ?? "0")

                    // Container Information
                    .Replace("{{CONTAINER_SUMMARY}}", containerSummary)
                    .Replace("{{CONTAINER_ROWS}}", containerRows)

                    // Packing Information
                    .Replace("{{PACKING_ROWS}}", packingRows)

                    // Dangerous Goods Information
                    .Replace("{{GOOD_DESCRIPTION}}", details?.GoodsDescription ?? "-")
                    .Replace("{{DG_SUBTANCE}}", "-")
                    .Replace("{{DG_NAME}}", "-")
                    .Replace("{{CLASS}}", "-")

                    // Footer Information
                    .Replace("{{PRINTED_BY}}", form.VendorName ?? "System")
                    .Replace("{{CURRENT_DATE}}", DateTime.Now.ToString("dd-MMM-yyyy"));
            }
            else
            {
                // Template "BookingConfirmation-3.html" - gunakan logic yang sudah ada
                templateContent = templateContent
                    // Header Information
                    .Replace("{{BOOKING_NO}}", bookingReference)
                    .Replace("{{DATE}}", DateTime.Now.ToString("dd-MMM-yy HH:mm"))
                    .Replace("{{SHIPPER_REF}}", details?.ShippersRef ?? "")
                    .Replace("{{TRANSPORT_MODE_NAME}}", form?.TransportModeDesc ?? "Sea Freight")
                    .Replace("{{CONTAINER_MODE_CODE}}", form?.ContainerModeCode ?? "FCL")

                    // Consignor Information
                    .Replace("{{CONSIGNOR_COMPANY}}", consignor?.Company ?? "")
                    .Replace("{{CONSIGNOR_ADDRESS}}", $"{consignor?.Address1 ?? ""} {consignor?.Address2 ?? ""}")
                    .Replace("{{CONSIGNOR_CITY}}", $"{consignor?.City ?? ""}, {consignor?.State?.Description ?? ""}")

                    // Shipper Information
                    .Replace("{{SHIPPER_ADDRESS}}", $"{consignor?.Company ?? ""}<br>{consignor?.Address1 ?? ""}<br>{consignor?.Address2 ?? ""}<br>{consignor?.City ?? ""}, {consignor?.State?.Description ?? ""}")

                    // Consignee Information
                    .Replace("{{CONSIGNEE_ADDRESS}}", $"{consignee?.Company ?? ""}<br>{consignee?.Address1 ?? ""}<br>{consignee?.Address2 ?? ""}<br>{consignee?.City ?? ""}, {consignee?.State?.Description ?? ""}")

                    // Notify Party Information
                    .Replace("{{NOTIFY_PARTY_ADDRESS}}", notifyParty != null ? $"{notifyParty?.Company ?? ""}<br>{notifyParty?.Address1 ?? ""}<br>{notifyParty?.Address2 ?? ""}<br>{notifyParty?.City ?? ""}, {notifyParty?.State?.Description ?? ""}" : "")

                    // Routing Information
                    .Replace("{{MODE}}", form.TransportModeDesc ?? "SEA")
                    .Replace("{{ORIGIN}}", form.OriginPortName ?? "")
                    .Replace("{{DESTINATION}}", form.DestinationPortName ?? "")
                    .Replace("{{LOAD}}", form.PortOfLoadingName ?? "")
                    .Replace("{{DISCH}}", form?.PortOfDischargeName ?? "")
                    .Replace("{{ETD}}", DateHelper.FormatToUtcDateString(form.PickupRequiredBy) ?? string.Empty)
                    .Replace("{{ETA}}", DateHelper.FormatToUtcDateString(form.DeliveryRequiredBy) ?? string.Empty)

                    // Charges Information
                    .Replace("{{PAYMENT_TERM}}", details?.IncoTermCode ?? "PPD - Prepaid")
                    .Replace("{{ADDITIONAL_TERM}}", details?.AdditionalTerms ?? "N")
                    .Replace("{{GOODS_CURRENCY}}", details?.GoodsValueCurrencyDescription ?? "")
                    .Replace("{{GOODS_VALUE}}", details?.GoodsValue.ToString() ?? "0")
                    .Replace("{{INSURANCE_CURRENCY}}", details?.InsuranceValueCurrencyCode ?? "")
                    .Replace("{{INSURANCE_VALUE}}", details?.InsuranceValue.ToString() ?? "0")

                    // Container Information
                    .Replace("{{CONTAINER_SUMMARY}}", containerSummary)
                    .Replace("{{CONTAINER_ROWS}}", containerRows)

                    // Packing Information
                    .Replace("{{PACKING_ROWS}}", packingRows)

                    // Goods Description
                    .Replace("{{GOODS_DESCRIPTION}}", details?.GoodsDescription ?? "-")

                    // Footer Information
                    .Replace("{{PRINTED_BY}}", form.VendorName ?? "System")
                    .Replace("{{CURRENT_DATE}}", DateTime.Now.ToString("dd-MMM-yyyy"));
            }

            return templateContent;
        }

        [HttpPost("draft")]
        [Authorize]
        public async Task<IActionResult> DraftVendorBookingAsync([FromBody] VendorBookingCreate form)
        {
            try
            {
                var user = _currentStaff.GetCurrentUser();
                CargowiseBookingShipment requestBooking = await _vendorBookingService.DraftVendorBooking(form, user.Id);

                _response.Data = requestBooking;
                _response.IsSuccess = true;
                _response.Message = "success created draft!";

                _logger.LogInformation(_response.Message);

                return Ok(_response);
            }
            catch (Exception e)
            {
                _logger.LogError(e, e.Message);
                _response.Message = e.Message;
                return StatusCode(StatusCodes.Status500InternalServerError, _response);
            }

        }

        [HttpPost("submit-draft")]
        [Authorize]
        public IActionResult SubmitDraftVendorBooking(string draftNo)
        {
            try
            {
                var user = _currentStaff.GetCurrentUser();
                dynamic requestBooking = _vendorBookingService.SubmitDraftVendorBooking(draftNo, user.Id);

                if (requestBooking.Message is List<string> errors && errors.Any())
                {
                    var errorBuilder = new StringBuilder();
                    foreach (var error in errors)
                    {
                        errorBuilder.AppendLine(error);
                    }
                    throw new Exception(errorBuilder.ToString());
                }

                _response.Data = requestBooking;
                _response.IsSuccess = true;
                _response.Message = "success created data";

                _logger.LogInformation(_response.Message);

                return Ok(_response);
            }
            catch (Exception e)
            {
                _logger.LogError(e, e.Message);
                _response.Message = e.Message;
                return StatusCode(StatusCodes.Status500InternalServerError, _response);
            }

        }

        [HttpPost("copy/{bookingNo}")]
        [Authorize]
        public async Task<IActionResult> CopyVendorBooking(string bookingNo)
        {
            try
            {
                var user = _currentStaff.GetCurrentUser();

                // Get existing booking data
                var existingBooking = _vendorBookingService.GetVendorBooking(bookingNo);
                if (existingBooking == null)
                {
                    throw new Exception($"Booking with number {bookingNo} not found");
                }

                // Create new booking data from existing one
                var newBookingData = MapToVendorBookingCreate(existingBooking, user);

                // Create the new booking
                dynamic requestBooking = await _vendorBookingService.CreateVendorBooking(newBookingData, user.Id);

                //if (requestBooking.Message is List<string> errors && errors.Any())
                //{
                //    var errorBuilder = new StringBuilder();
                //    foreach (var error in errors)
                //    {
                //        errorBuilder.AppendLine(error);
                //    }
                //    throw new Exception(errorBuilder.ToString());
                

                // Send email notification if email is provided
                if (!string.IsNullOrEmpty(existingBooking.VendorField.EmailByBranch))
                {
                    SendBookingNotification(newBookingData, requestBooking, user);
                }

                _response.Data = requestBooking;
                _response.IsSuccess = true;
                _response.Message = "Booking copied and created successfully";

                _logger.LogInformation($"Booking {bookingNo} copied successfully. New booking: {requestBooking?.Key}");

                return Ok(_response);
            }
            catch (Exception e)
            {
                _logger.LogError(e, $"Error copying booking {bookingNo}: {e.Message}");
                _response.Message = e.Message;
                return StatusCode(StatusCodes.Status500InternalServerError, _response);
            }
        }
        // Fixed MapToVendorBookingCreate method
        private VendorBookingCreate MapToVendorBookingCreate(VendorBookingDetails existingBooking, CurrentStaff user)
        {
            _logger.LogInformation($"DEBUG - Consignor AddressType: '{existingBooking.RelatedParties?.ConsignorPickupAddress?.AddressType}'");
            _logger.LogInformation($"DEBUG - Consignee AddressType: '{existingBooking.RelatedParties?.ConsigneePickupAddress?.AddressType}'");
            _logger.LogInformation($"DEBUG - NotifyParty AddressType: '{existingBooking.RelatedParties?.NotifyPartiesAddress?.AddressType}'");
            
            var newBooking = new VendorBookingCreate
            {

                // Use new values from copy request or keep existing ones
                EstimatedDelivery = existingBooking.DetailsDestination?.EstimatedDelivery,
                EstimatedPickup = existingBooking.DetailsOrigin?.EstimatedPickup,
                PickupRequiredBy = existingBooking.DetailsOrigin?.PickupRequiredBy,
                DeliveryRequiredBy = existingBooking.DetailsDestination?.DeliveryRequiredBy,

                // Set vendor information
                VendorEmail = (!string.IsNullOrEmpty(user.Email) ? user.Email : "dev@onebyone.io"),
                VendorName = (!string.IsNullOrEmpty(user.FullName) ? user.FullName : "Vendor"),
                EmailByBranch = existingBooking.VendorField.EmailByBranch,


                // Copy existing data
                TransportModeCode = existingBooking.ShipmentDetails?.FirstOrDefault()?.TransportModeCode,
                TransportModeDesc = existingBooking.ShipmentDetails?.FirstOrDefault()?.TransportMode,
                ContainerMode = existingBooking.ShipmentDetails?.FirstOrDefault()?.ContainerMode,
                ContainerModeCode = existingBooking.ShipmentDetails?.FirstOrDefault()?.ContainerModeCode,

                // Port information
                OriginPortCode = existingBooking.DetailsOrigin?.OriginPort?.Code,
                OriginPortName = existingBooking.DetailsOrigin?.OriginPort?.Description,
                PortOfLoadingCode = existingBooking.DetailsLoading?.LoadingPort?.Code,
                PortOfLoadingName = existingBooking.DetailsLoading?.LoadingPort?.Description,
                PortOfDischargeCode = existingBooking.DetailsDischarge?.DischargePort?.Code,
                PortOfDischargeName = existingBooking.DetailsDischarge?.DischargePort?.Description,
                DestinationPortCode = existingBooking.DetailsDestination?.DestinationPort?.Code,
                DestinationPortName = existingBooking.DetailsDestination?.DestinationPort?.Description,

                // Equipment information
                PickupEquipmentNeededCode = existingBooking.DetailsOrigin?.PickupEquipmentNeeded?.Code,
                PickupEquipmentNeededDescription = existingBooking.DetailsOrigin?.PickupEquipmentNeeded?.Description,
                DeliveryEquipmentNeededCode = existingBooking.DetailsDestination?.DeliveryEquipmentNeeded?.Code,
                DeliveryEquipmentNeededDescription = existingBooking.DetailsDestination?.DeliveryEquipmentNeeded?.Description,

                // Charges information
                ChargesApplyCode = existingBooking.DetailsCharges?.ChargeApply?.Code,
                ChargesApplyDescription = existingBooking.DetailsCharges?.ChargeApply?.Description,

                // Copy addresses - FIXED ADDRESS TYPES
                ShipperAddress = MapAddressesWithOriginalType(existingBooking.RelatedParties?.ConsignorDocumentaryAddress),
                ConsigneeAddress = MapAddressesWithOriginalType(existingBooking.RelatedParties?.ConsigneeDocumentaryAddress),
                NotifyPartiesAddress = MapAddressesWithOriginalType(existingBooking.RelatedParties?.NotifyPartiesAddress),

                // Copy booking details
                VendorBookingCreateBookingDetails = MapBookingDetails(existingBooking),

                // Copy pack lines
                vendorBookingCreatePacklines = MapPacklines(existingBooking.DetailsPacklines),

                // Copy containers
                vendorContainerCollection = MapContainers(existingBooking.DetailsContainers)
            };
            return newBooking;
        }
        private IEnumerable<VendorBookingAddress> MapAddressesWithOriginalType(VendorBookingAddress existingAddress)
        {
            if (existingAddress == null)
                return new List<VendorBookingAddress>();
            return new List<VendorBookingAddress>
            {
                new VendorBookingAddress
                {
                    Company = existingAddress.Company,
                    Address1 = existingAddress.Address1,
                    Address2 = existingAddress.Address2,
                    AddressType = existingAddress.AddressType, // Use EXACT original AddressType
                    City = existingAddress.City,
                    State = existingAddress.State,
                    PostCode = existingAddress.PostCode,
                    CountryCode = existingAddress.CountryCode,
                    CountryName = existingAddress.CountryName,
                    ContactName = existingAddress.ContactName,
                    ContactPhoneNumber = existingAddress.ContactPhoneNumber,
                    ContactMobileNumber = existingAddress.ContactMobileNumber,
                    ContactEmailAddress = existingAddress.ContactEmailAddress
                }
            };
        }
        private VendorBookingCreateBookingDetails MapBookingDetails(VendorBookingDetails existingBooking)
        {
            var shipmentDetail = existingBooking.ShipmentDetails?.FirstOrDefault();
            var charges = existingBooking.DetailsCharges;

            if (shipmentDetail == null)
                return null;

            return new VendorBookingCreateBookingDetails
            {
                ServiceLevelCode = shipmentDetail.ServiceLevelCode,
                ServiceLevelDescription = shipmentDetail.ServiceLevelDescription,
                IncoTermCode = charges?.IncoTerm?.Code,
                IncoTermDescription = charges?.IncoTerm?.Description,
                AdditionalTerms = charges?.AdditionalTerms,
                GoodsDescription = shipmentDetail.GoodsDescription,
                MarksAndNumbers = shipmentDetail.MarksAndNumbers,
                GoodsValue = charges?.GoodsValue ?? 0,
                GoodsValueCurrencyCode = charges?.GoodsValueCurrency,
                GoodsValueCurrencyDescription = charges?.GoodsValueCurrencyDescription,
                InsuranceValue = charges?.InsuranceValue ?? 0,
                InsuranceValueCurrencyCode = charges?.InsuranceValueCurrencyCode,
                InsuranceValueCurrencyDescription = charges?.InsuranceValueCurrencyDescription,
                BranchCode = existingBooking.VendorField.BranchCode,
                DangerousGoods = existingBooking.VendorField.DangerousGoods,
                WoodenPackage = existingBooking.VendorField.WoodenPackage,
                Battery = existingBooking.VendorField.Battery,

                // SAFE CONVERSIONS
                Packs = SafeConvertToInt(shipmentDetail.Packs),
                OuterPacksUnitCode = shipmentDetail.OuterPacksUnitCode,
                OuterPacksUnitDescription = shipmentDetail.OuterPacksUnitDescription,
                VolumeMeasure = SafeConvertToDecimal(shipmentDetail.VolumeMeasure),
                VolumeMeasureUnitCode = shipmentDetail.VolumeMeasureUnit,
                VolumeMeasureUnitDescription = shipmentDetail.VolumeMeasureUnit,
                WeightMeasure = SafeConvertToDecimal(shipmentDetail.WeightMeasure),
                WeightMeasureUnitCode = shipmentDetail.WeightMeasureUnit,
                WeightMeasureUnitDescription = shipmentDetail.WeightMeasureUnit,
            };
        }
        private IEnumerable<VendorBookingCreatePacklines> MapPacklines(IEnumerable<VendorBookingDetailsPacklines> existingPacklines)
        {
            if (existingPacklines == null)
                return new List<VendorBookingCreatePacklines>();

            return existingPacklines.Select(p => new VendorBookingCreatePacklines
            {
                Packs = p.Packs,
                PackageTypeCode = p.PackageTypeCode,
                PackageTypeDescription = p.PackageTypeDescription,

                // SAFE CONVERSIONS
                LengthMeasure = SafeConvertToDecimal(p.LengthMeasure),
                LengthMeasureUnitCode = p.UnitDimension?.UnitCode,
                LengthMeasureUnitDescription = p.UnitDimension?.UnitDescription,
                WidthMeasure = SafeConvertToDecimal(p.WidthMeasure),
                HeightMeasure = SafeConvertToDecimal(p.HeightMeasure),
                WeightMeasure = SafeConvertToDecimal(p.WeightMeasure?.Qty),
                WeightMeasureUnitCode = p.WeightMeasure?.UnitCode,
                WeightMeasureUnitDescription = p.WeightMeasure?.UnitDescription,
                VolumeMeasure = SafeConvertToDecimal(p.VolumeMeasure?.Qty),
                VolumeMeasureUnitCode = p.VolumeMeasure?.UnitCode,
                VolumeMeasureUnitDescription = p.VolumeMeasure?.UnitDescription,
                GoodsDescription = p.GoodsDescription,
                MarksAndNumbers = p.MarksAndNumbers,
                HarmonisedCode = p.HarmonisedCode
            });
        }
        private IEnumerable<VendorBookingContainerCollection> MapContainers(IEnumerable<VendorBookingDetailsContainers> existingContainers)
        {
            if (existingContainers == null)
                return new List<VendorBookingContainerCollection>();

            return existingContainers.Select(c => new VendorBookingContainerCollection
            {
                ContainerCount = c.ContainerCount,
                ContainerType = new ContainerContainerType
                {
                    Code = c.ContainerTypeCode,
                    Description = c.ContainerTypeDescription
                },
                ContainerNumber = c.ContainerNumber
            });
        }
        private void SendBookingNotification(VendorBookingCreate form, dynamic requestBooking, CurrentStaff user)
        {
            var consignee = form.ConsigneeAddress?.FirstOrDefault()?.Company ?? "N/A";
            var consignor = form.ShipperAddress?.FirstOrDefault()?.Company ?? "N/A";
            var notifyParty = form.NotifyPartiesAddress?.FirstOrDefault()?.Company ?? "N/A";

            string containerInfo = "N/A";
            if (form.vendorContainerCollection != null && form.vendorContainerCollection.Any())
            {
                containerInfo = string.Join(", ",
                    form.vendorContainerCollection.Select(c =>
                        $"{c.ContainerNumber} ({c.ContainerType?.Description})"));
            }

            byte[] pdfBytes = null;
            try
            {
                int totalAddresses = form.ShipperAddress.Count() + form.ConsigneeAddress.Count() + form.NotifyPartiesAddress.Count();
                string branchCode = form.VendorBookingCreateBookingDetails?.BranchCode ?? "N/A";
                // Use template-based HTML generation
                string htmlContent = GenerateBookingHtmlFromTemplate(form, requestBooking?.Key ?? string.Empty, totalAddresses, branchCode);
                string printby = GetPrintBy(form.VendorName);
                pdfBytes = _pdfService.GeneratePdfFromHtml(htmlContent, printby, $"Booking_{requestBooking?.Key ?? string.Empty}");
            }
            catch (Exception pdfEx)
            {
                _logger.LogError(pdfEx, "Failed to generate PDF for booking");
                // Continue without PDF if generation fails
            }

            var mailData = new SendMailgunDto()
            {
                Email = form.EmailByBranch,
                FullName = "IFB Operator",
                MailType = "VendorBookingNotification",
                BookingReference = requestBooking?.Key?.ToString() ?? "N/A",
                OriginPort = form.OriginPortName ?? "N/A",
                DestinationPort = form.DestinationPortName ?? "N/A",
                BranchCode = form.VendorBookingCreateBookingDetails?.BranchCode ?? "N/A",
                Consignee = consignee,
                Consignor = consignor,
                NotifyParty = notifyParty,
                EstimatedDelivery = form.EstimatedDelivery ?? "N/A",
                ContainerInfo = containerInfo,
                VendorEmail = form.VendorEmail,
                VendorName = form.VendorName,
                PdfAttachment = pdfBytes
            };

            _mailgunService.SendBookingConfirmation(mailData, user);
        }

        private async Task<byte[]> GenerateExcelReport(List<VendorBooking> vendorBookings)
        {
            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("Vendor Booking Report");

                if (vendorBookings.Any())
                {
                    worksheet.Cells["A1"].LoadFromCollection(vendorBookings, true);

                    var headerRow = 1;
                    var totalColumns = worksheet.Dimension.End.Column;

                    using(var headerRange = worksheet.Cells[headerRow, 1, headerRow, totalColumns])
                    {
                        headerRange.Style.Font.Bold = true;
                        headerRange.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        headerRange.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightBlue);
                        headerRange.Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        headerRange.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    }

                    for (int i = 1; i <= totalColumns; i++)
                    {
                        var originalHeader = worksheet.Cells[headerRow, i].Text;
                        var imporveHeader = ConvertPascalCaseToTitle(originalHeader);
                        worksheet.Cells[headerRow, i].Value = imporveHeader;
                    }

                    var dataRange = worksheet.Cells[1, 1, worksheet.Dimension.End.Row, totalColumns];
                    dataRange.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                    dataRange.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                    dataRange.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                    dataRange.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;

                    worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

                    var summaryStartRow = worksheet.Dimension.End.Row + 2;

                    worksheet.Cells[summaryStartRow, 1].Value = $"Total Records: {vendorBookings.Count}";
                    worksheet.Cells[summaryStartRow, 1].Style.Font.Bold = true;

                    worksheet.Cells[summaryStartRow + 1, 1].Value = $"Generated on: {DateTime.Now:dd-MMM-yyyy HH:mm}";
                    worksheet.Cells[summaryStartRow + 1, 1].Style.Font.Bold = true;

                    var statusCounts = vendorBookings
                        .GroupBy(b => b.Status)
                        .ToDictionary(d => d.Key, d => d.Count());
                    if (statusCounts.Any())
                    {
                        worksheet.Cells[summaryStartRow + 3, 1].Value = "Status Summary";
                        worksheet.Cells[summaryStartRow + 3, 1].Style.Font.Bold = true;

                        int row = summaryStartRow + 4;
                        foreach (var statusCount in statusCounts)
                        {
                            worksheet.Cells[row, 1].Value = $"{statusCount.Key}: {statusCount.Value}";
                            row++;
                        }
                    }
                }
                else
                {
                    // Handle empty data
                    worksheet.Cells["A1"].Value = "No data available";
                    worksheet.Cells["A1"].Style.Font.Bold = true;
                }

                return await Task.FromResult(package.GetAsByteArray());
            }
        }

        private string ConvertPascalCaseToTitle(string input)
        {
            if (string.IsNullOrEmpty(input))
                return input;

            var specialCases = new Dictionary<string, string>
            {
                { "BookingNo", "Booking Number" },
                { "SubmittedDate", "Submitted Date" }
            };

            if (specialCases.ContainsKey(input))
                return specialCases[input];

            var result = Regex.Replace(input, "([a-z])([A-Z])", "$1 $2");

            result = Regex.Replace(result, "([A-Z])([A-Z][a-z])", "$1 $2");

            return result;
        }

        [HttpGet("list")]
        [Authorize]
        public IActionResult getFormOptions()
        {
            try
            {
                var getListBooking = _vendorBookingService.getBookingFormOptions();
                _response.Data = getListBooking;
                _response.IsSuccess = true;
                _response.Message = "success fetching data";

                _logger.LogInformation(_response.Message);

                return Ok(_response);
            }
            catch (Exception e)
            {
                _logger.LogError(e, e.Message);
                _response.Message = e.Message;
                return StatusCode(StatusCodes.Status500InternalServerError, _response);
            }
        }

        [HttpGet("GetMetadata")]
        [Authorize]
        public IActionResult ReceiveDropdownData(string? mode, string? country, string? origin, string? destination, string? currency, string? company, string? container)
        {
            try
            {
                var metadata = _vendorBookingService.GetCreateBookingMetadata(mode, country, origin, destination, currency, company, container);

                return Ok(metadata);
            }
            catch (Exception e)
            {
                _logger.LogError(e, e.Message);
                _response.Message = e.Message;
                return StatusCode(StatusCodes.Status500InternalServerError, _response);
            }

        }

        [HttpGet("GetContactMetadata")]
        [Authorize]
        public IActionResult ReceiveDropdownContactData(string? idCompany)
        {
            try
            {
                var metadata = _vendorBookingService.GetContactOfCompany(idCompany);

                return Ok(metadata);
            }
            catch (Exception e)
            {
                _logger.LogError(e, e.Message);
                _response.Message = e.Message;
                return StatusCode(StatusCodes.Status500InternalServerError, _response);
            }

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
        private decimal SafeConvertToDecimal(object value)
        {
            if (value == null) return 0;

            if (decimal.TryParse(value.ToString(), out decimal result))
                return result;

            return 0;
        }

        private int SafeConvertToInt(object value)
        {
            if (value == null) return 0;

            if (int.TryParse(value.ToString(), out int result))
                return result;

            return 0;
        }

        [HttpPost("generate")]
        public IActionResult GeneratePdf([FromForm] string HtmlContent, string printby, string headerImagePath)
        {
            if (string.IsNullOrWhiteSpace(HtmlContent))
            {
                return BadRequest("HTML content must not be empty.");
            }

            try
            {
                byte[] pdfBytes = _pdfService.GeneratePdfFromHtml(HtmlContent, printby, headerImagePath);

                return File(pdfBytes, "application/pdf", $"Document.pdf");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"PDF generation failed: {ex.Message}");
            }
        }
    }
}
    
