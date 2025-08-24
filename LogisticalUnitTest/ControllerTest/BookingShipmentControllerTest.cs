using LogisticalApi.Controllers;
using LogisticalApi.Dtos.Auth;
using Microsoft.Extensions.Logging;
using FakeItEasy;
using LogisticalApi.Services.Interface;
using Microsoft.AspNetCore.Mvc;
using FluentAssertions;
using ControlGlobalApi.Services.Interface;
using LogisticalApi.Models.Staff;
using LogisticalApi.Dtos.Pagination;
using LogisticalApi.Models;

namespace LogisticalUnitTest.ControllerTest
{
    public class BookingShipmentControllerTest
    {
        private readonly IUriService _uriService;
        private readonly IBookingShipmentService _bookingShipmentService;
        private readonly ILogger<BookingShipmentController> _logger;
        private readonly CurrentStaff _currentStaff;

        public BookingShipmentControllerTest()
        {
            _uriService = A.Fake<IUriService>();
            _bookingShipmentService = A.Fake<IBookingShipmentService>();
            _logger = A.Fake<ILogger<BookingShipmentController>>();
            _currentStaff = A.Fake<CurrentStaff>();
        }

        [Test]

        public void GetBookingShipments_ReturnOK()
        {
            var filter = A.Fake<PaginationFilterDto>();
            var search = A.Fake<FilterBooking>();
            string orderBy = A.Fake<string>();
            string orderType = A.Fake<string>();
            string route = A.Fake<string>();                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                            

        }
    }
}
