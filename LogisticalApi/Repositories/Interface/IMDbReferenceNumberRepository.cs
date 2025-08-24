using LogisticalApi.Models.ShipmentDetails;

namespace LogisticalApi.Repositories.Interface
{
    public interface IMDbReferenceNumberRepository
    {
        IEnumerable<ReferenceNumber> GetOneById(string ShipmentNo);
        IEnumerable<ReferenceNumber> CreateOne(ReferenceNumber referenceInput);
        ReferenceNumber DeleteAndCreateOneToDb(ReferenceNumber referenceInput);

    }
}
