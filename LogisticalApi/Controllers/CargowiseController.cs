using CargowiseLibrary.UniversalShipment;
using LogisticalApi.Dtos;
using LogisticalApi.Models;
using LogisticalApi.Models.CargowiseData;
using LogisticalApi.Services.Interface;
using LogisticalApi.Services.Interface.INative;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Xml;

namespace LogisticalApi.Controllers
{
    public class CargowiseController : Controller
    {
        private readonly ILogger<CargowiseController> logger;
        private AllResponseDto _response = new AllResponseDto();
        private readonly IUniversalShipmentService universalShipmentService;
        private readonly INativeStaffService nativeStaffService;
        private readonly INativeVesselService nativeVesselService;
        private readonly INativeOrganizationService nativeOrganizationService;
        private readonly INativeUnlocoService nativeUnlocoService;
        private readonly INativeCountryService nativeCountryService;
        private readonly IMainService mainService;
        public CargowiseController(
            ILogger<CargowiseController> logger,
            IUniversalShipmentService universalShipmentService,
            INativeStaffService nativeStaffService,
            INativeVesselService nativeVesselService,
            INativeOrganizationService nativeOrganizationService,
            INativeUnlocoService nativeUnlocoService,
            INativeCountryService nativeCountryService,
            IMainService mainService)
        {
            this.universalShipmentService = universalShipmentService;
            this.nativeStaffService = nativeStaffService;
            this.mainService = mainService;
            this.nativeVesselService = nativeVesselService;
            this.nativeOrganizationService = nativeOrganizationService;
            this.nativeUnlocoService = nativeUnlocoService;
            this.nativeCountryService = nativeCountryService;
            this.logger = logger;
        }

        

        // POST api/<CargowiseController>
        [HttpPost("NativeStaff/Xml")]
        [Consumes("application/xml")]
        [Produces("application/xml")]
        public async Task<IActionResult> PostStaffXml()
        {
            try
            {
                string xml;
                using (StreamReader reader = new(Request.Body, Encoding.UTF8))
                {
                    xml = await reader.ReadToEndAsync();
                }

                if (xml != null)
                {
                    XmlDocument doc = new();
                    doc.LoadXml(xml);

                    XmlElement root = doc.DocumentElement;
                    XmlNodeList staffXml = root.GetElementsByTagName("Staff");
                    if (staffXml.Count > 0)
                    {
                        var cargowiseNativeStaffs = new List<CargowiseNativeStaff>();
                        foreach (XmlNode staff in staffXml)
                        {
                            var nativeStaff = mainService.LoadNativeStaffFromXMLString(staff.OuterXml);

                            var split = nativeStaff.GlbStaff.LoginName.Split(".");
                            var newNativeStaff = new CargowiseNativeStaff
                            {
                                Id = new Guid(nativeStaff.GlbStaff.PK),
                                // PortalLogin = nativeStaff.GlbStaff.LoginName.ToLower(),
                                Password = split[1].ToLower() + "123",
                                CreatedAt = DateTime.Now 
                            };
                            var nativeStaffRepository = nativeStaffService.CreateOrUpdateNativeStaff(newNativeStaff);
                            cargowiseNativeStaffs.Add(nativeStaffRepository);
                        }
                        this.logger.LogInformation(StatusCodes.Status200OK.ToString());
                        return Ok();
                    }
                    this.logger.LogError("No Element Staff Found");
                    return BadRequest("No Element Staff Found");
                }
                this.logger.LogError("Invalid Xml File");
                return BadRequest("Invalid Xml File");
            }
            catch (Exception e)
            {
                this.logger.LogError(e.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, e.Message);
            }
        }

        // POST api/<CargowiseController>
        [HttpPost("NativeVessel/Xml")]
        [Consumes("application/xml")]
        [Produces("application/xml")]
        public async Task<IActionResult> PostVesselXml()
        {
            try
            {
                string xml;
                using (StreamReader reader = new(Request.Body, Encoding.UTF8))
                {
                    xml = await reader.ReadToEndAsync();
                }

                if (xml != null)
                {
                    XmlDocument doc = new();
                    doc.LoadXml(xml);

                    XmlElement root = doc.DocumentElement;
                    XmlNodeList vesselXml = root.GetElementsByTagName("Vessel");
                    if (vesselXml.Count > 0)
                    {
                        var nativeVessels = new List<CargowiseNativeVessel>();
                        foreach (XmlElement ve in vesselXml)
                        {
                            var nativeVessel = mainService.LoadNativeVesselFromXMLString(ve.OuterXml);
                            var newNativeVessel = new CargowiseNativeVessel
                            {
                                Id = new Guid(nativeVessel.RefVessel.PK),
                                NativeVesselData = nativeVessel.RefVessel
                            };
                            var nativeVesselRepository = nativeVesselService.CreateOrUpdateNativeVessel(newNativeVessel);
                            nativeVessels.Add(nativeVesselRepository);
                        }
                        this.logger.LogInformation(StatusCodes.Status200OK.ToString());
                        return Ok();
                    }
                    this.logger.LogError("No Element Vessel Found");
                    return BadRequest("No Element Vessel Found");
                }
                this.logger.LogError("Invalid Xml File");
                return BadRequest("Invalid Xml File");
            }
            catch (Exception e)
            {
                this.logger.LogError(e.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, e.Message);
            }
        }

        // POST api/<CargowiseController>
        [HttpPost("NativeOrganization/Xml")]
        [Produces("application/xml")]
        [Consumes("application/xml")]
        public async Task<IActionResult> PostOrganizationXml()
        {
            try
            {
                string xml;
                using (StreamReader reader = new(Request.Body, Encoding.UTF8))
                {
                    xml = await reader.ReadToEndAsync();
                }

                if (xml != null)
                {
                    XmlDocument doc = new();
                    doc.LoadXml(xml);

                    XmlElement root = doc.DocumentElement;
                    XmlNodeList organizationXml = root.GetElementsByTagName("Organization");
                    if (organizationXml.Count > 0)
                    {
                        var nativeOrganizations = new List<CargowiseNativeOrganization>();
                        foreach (XmlNode organizationNode in organizationXml)
                        {
                            var nativeOrganization = mainService.LoadNativeOrganizationFromXMLString(organizationNode.OuterXml);
                            var newNativeOrganization = new CargowiseNativeOrganization
                            {
                                Id = new Guid(nativeOrganization.OrgHeader.PK),
                                NativeOrganizationData = nativeOrganization.OrgHeader
                            };
                            var nativeVOrganizationRepository = nativeOrganizationService.CreateOrUpdateNativeOrganization(newNativeOrganization);
                            nativeOrganizations.Add(nativeVOrganizationRepository);
                        }
                        this.logger.LogInformation(StatusCodes.Status200OK.ToString());
                        return Ok();
                    }
                    this.logger.LogError("No Element Organization Found");
                    return BadRequest("No Element Organization Found");
                }
                this.logger.LogError("Invalid Xml File");
                return BadRequest("Invalid Xml File");
            }
            catch (Exception e)
            {
                this.logger.LogError(e.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, e.Message);
            }
        }

        // POST api/<CargowiseController>
        [HttpPost("NativeUnloco/Xml")]
        [Produces("application/xml")]
        [Consumes("application/xml")]
        public async Task<IActionResult> PostUnlocoXml()
        {
            try
            {
                string xml;
                using (StreamReader reader = new(Request.Body, Encoding.UTF8))
                {
                    xml = await reader.ReadToEndAsync();
                }

                if (xml != null)
                {
                    XmlDocument doc = new();
                    doc.LoadXml(xml);

                    XmlElement root = doc.DocumentElement;
                    XmlNodeList unlocoXml = root.GetElementsByTagName("UNLOCO");
                    if (unlocoXml.Count > 0)
                    {
                        var nativeUnlocos = new List<CargowiseNativeUnloco>();
                        foreach (XmlNode node in unlocoXml)
                        {
                            var nativeUnloco = mainService.LoadNativeUnlocoFromXMLString(node.OuterXml);
                            var newNativeUnloco = new CargowiseNativeUnloco
                            {
                                Id = new Guid(nativeUnloco.RefUNLOCO.PK),
                                NativeUnlocoData = nativeUnloco.RefUNLOCO
                            };
                            var nativeUnlocoRepository = nativeUnlocoService.CreateOrUpdateNativeUnloco(newNativeUnloco);
                            nativeUnlocos.Add(nativeUnlocoRepository);
                        }
                        this.logger.LogInformation(StatusCodes.Status200OK.ToString());
                        return Ok();
                    }
                    this.logger.LogError("No Element Unloco Found");
                    return BadRequest("No Element Unloco Found");
                }
                this.logger.LogError("Invalid Xml File");
                return BadRequest("Invalid Xml File");
            }
            catch (Exception e)
            {
                this.logger.LogError(e.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, e.Message);
            }
        }

        // POST api/<CargowiseController>
        [RequestFormLimits(ValueLengthLimit = int.MaxValue, MultipartBodyLengthLimit = int.MaxValue)]
        [DisableRequestSizeLimit]
        [HttpPost("NativeCountry/Xml")]
        [Consumes("application/xml")]
        [Produces("application/xml")]
        public async Task<IActionResult> PostCountryXml()
        {
            try
            {
                string xml;
                using (StreamReader reader = new(Request.Body, Encoding.UTF8))
                {
                    xml = await reader.ReadToEndAsync();
                }

                if (xml == null)
                {
                    return BadRequest("Invalid Xml File");
                }

                XmlDocument doc = new XmlDocument();
                doc.LoadXml(xml);

                XmlElement root = doc.DocumentElement;
                XmlNodeList CountryXml = root.GetElementsByTagName("Country");

                if (CountryXml.Count < 1)
                {
                    return BadRequest("No Element Country Found");
                }

                var nativeCountrys = new List<CargowiseNativeCountry>();
                foreach (XmlNode CountryXmlNode in CountryXml)
                {
                    var nativeCountry = mainService.LoadNativeCountryFromXMLString(CountryXmlNode.OuterXml);

                    if (nativeCountry.RefCountry != null)
                    {
                        var nativeCountryStates = nativeCountry.RefCountry.RefCountryStatesCollection;
                        nativeCountry.RefCountry.RefCountryStatesCollection = null;
                        var newNativeCountry = new CargowiseNativeCountry
                        {
                            Id = new Guid(nativeCountry.RefCountry.PK),
                            NativeCountryData = nativeCountry.RefCountry
                        };

                        foreach (var nativeCountryState in nativeCountryStates)
                        {
                            var newNativeCountryState = new CargowiseNativeCountryState
                            {
                                Id = new Guid(nativeCountryState.PK),
                                NativeCountryRefCountryStatesData = nativeCountryState,
                                CargowiseNativeCountryId = new Guid(nativeCountry.RefCountry.PK),
                            };
                            nativeCountryService.CreateOrUpdateNativeCountryState(newNativeCountryState);
                        }

                        var nativeCountryRepository = nativeCountryService.CreateOrUpdateNativeCountry(newNativeCountry);
                        nativeCountrys.Add(nativeCountryRepository);
                    }
                }
                this.logger.LogInformation(StatusCodes.Status200OK.ToString());
                return Ok();

            }
            catch (Exception e)
            {
                this.logger.LogError(e.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, e.Message);
            }
        }

        
    }
}
