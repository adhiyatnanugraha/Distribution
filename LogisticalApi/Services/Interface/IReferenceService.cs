
using LogisticalApi.Models;
using LogisticalApi.Models.ShipmentDetails;
using System;
using System.Collections.Generic;

namespace LogisticalApi.Services.Interface
{
    public interface IReferenceService
    {
        IEnumerable<ReferenceNumber> GetOneByShipmentId(string ShipmentNo);
    }
}

