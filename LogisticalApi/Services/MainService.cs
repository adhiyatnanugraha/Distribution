using System.Xml;
using System.Xml.Serialization;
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
using LogisticalApi.Services.Interface;

namespace LogisticalApi.Services
{
    public class MainService : IMainService
    {
        public XmlNamespaceManager XmlNamespace(XmlDocument xmlDocument)
        {
            XmlNamespaceManager ns = new(xmlDocument.NameTable);
            ns.AddNamespace("msbld", "http://www.cargowise.com/Schemas/Universal/2011/11");
            return ns;
        }
        public XmlDocument XmlDoc(string xmlText)
        {
            XmlDocument doc = new();
            doc.LoadXml(xmlText);
            return doc;
        }
        public string ToXML(object ob)
        {
            using (var stringwriter = new StringWriter())
            {
                var serializer = new XmlSerializer(ob.GetType());
                serializer.Serialize(stringwriter, ob);
                return stringwriter.ToString();
            }
        }

        public UniversalResponseData LoadUniversalResponseDataFromXMLString(string xmlText)
        {
            using (var stringReader = new StringReader(xmlText))
            {
                var serializer = new XmlSerializer(typeof(UniversalResponseData));
                return serializer.Deserialize(stringReader) as UniversalResponseData;
            }
        }

        public UniversalShipmentData LoadUniversalShipmentFromXMLString(string xmlText)
        {
            using (var stringReader = new StringReader(xmlText))
            {
                var serializer = new XmlSerializer(typeof(UniversalShipmentData));
                return serializer.Deserialize(stringReader) as UniversalShipmentData;
            }
        }

        public VesselData LoadNativeVesselFromXMLString(string xmlText)
        {
            using (var stringReader = new StringReader(xmlText))
            {
                var serializer = new XmlSerializer(typeof(VesselData));
                return serializer.Deserialize(stringReader) as VesselData;
            }
        }

        public StaffData LoadNativeStaffFromXMLString(string xmlText)
        {
            using (var stringReader = new StringReader(xmlText))
            {
                var serializer = new XmlSerializer(typeof(StaffData));
                return serializer.Deserialize(stringReader) as StaffData;
            }
        }
        
        public OrganizationData LoadNativeOrganizationFromXMLString(string xmlText)
        {
            using (var stringReader = new StringReader(xmlText))
            {
                var serializer = new XmlSerializer(typeof(OrganizationData));
                return serializer.Deserialize(stringReader) as OrganizationData;
            }
        }

        public CompanyData LoadNativeCompanyFromXMLString(string xmlText)
        {
            using (var stringReader = new StringReader(xmlText))
            {
                var serializer = new XmlSerializer(typeof(CompanyData));
                return serializer.Deserialize(stringReader) as CompanyData;
            }
        }

        public UniversalTransactionData LoadUniversalTransactionFromXMLString(string xmlText)
        {
            using (var stringReader = new StringReader(xmlText))
            {
                var serializer =  new XmlSerializer(typeof(UniversalTransactionData));
                return serializer.Deserialize(stringReader) as UniversalTransactionData;
            }
        }

        public UniversalTransactionBatchData LoadUniversalTransactionBatchFromXMLString(string xmlText)
        {
            using (var stringReader = new StringReader(xmlText))
            {
                var serializer = new XmlSerializer(typeof(UniversalTransactionBatchData));
                return serializer.Deserialize(stringReader) as UniversalTransactionBatchData;
            }
        }

        public UNLOCOData LoadNativeUnlocoFromXMLString(string xmlText)
        {
            using (var stringReader = new StringReader(xmlText))
            {
                var serializer = new XmlSerializer(typeof(UNLOCOData));
                return serializer.Deserialize(stringReader) as UNLOCOData;
            }
        }

        public CountryData LoadNativeCountryFromXMLString(string xmlText)
        {
            using (var stringReader = new StringReader(xmlText))
            {
                var serializer = new XmlSerializer(typeof(CountryData));
                return serializer.Deserialize(stringReader) as CountryData;
            }
        }

        public UniversalEventData UniversalEventDataFromXmlString(string outerXml)
        {
            if (outerXml == null || outerXml.Contains("Warning - Data source was found, but no eDocs were found matching the filters specified."))
            {
                return null;
            }
            using (var stringReader = new StringReader(outerXml))
            {
                var serializer = new XmlSerializer(typeof(UniversalEventData));
                return serializer.Deserialize(stringReader) as UniversalEventData;
            }
        }
    }
}
