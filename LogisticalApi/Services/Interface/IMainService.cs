using CargowiseLibrary.NativeCompany;
using CargowiseLibrary.NativeOrganization;
using CargowiseLibrary.NativeStaff;
using CargowiseLibrary.NativeUnloco;
using CargowiseLibrary.NativeVessel;
using CargowiseLibrary.UniversalEvent;
using CargowiseLibrary.UniversalResponse;
using CargowiseLibrary.UniversalShipment;
using CargowiseLibrary.UniversalTransaction;
using CargowiseLibrary.UniversalTransactionBatch;
using CargowiseLibrary.NativeCountry;
using System.Xml;

namespace LogisticalApi.Services.Interface
{
    public interface IMainService
    {
        public XmlNamespaceManager XmlNamespace(XmlDocument xmlDocument);
        public XmlDocument XmlDoc(string xmlText);
        public string ToXML(object ob);
        public UniversalResponseData LoadUniversalResponseDataFromXMLString(string xmlText);
        public UniversalShipmentData LoadUniversalShipmentFromXMLString(string xmlText);
        public UniversalTransactionData LoadUniversalTransactionFromXMLString(string xmlText);
        public UniversalTransactionBatchData LoadUniversalTransactionBatchFromXMLString(string xmlText);
        public VesselData LoadNativeVesselFromXMLString(string xmlText);
        public StaffData LoadNativeStaffFromXMLString(string xmlText);
        public OrganizationData LoadNativeOrganizationFromXMLString(string xmlText);
        public CompanyData LoadNativeCompanyFromXMLString(string xmlText);
        public UNLOCOData LoadNativeUnlocoFromXMLString(string xmlText);
        public CountryData LoadNativeCountryFromXMLString(string xmlText);
        public UniversalEventData UniversalEventDataFromXmlString(string outerXml);
    }
}
