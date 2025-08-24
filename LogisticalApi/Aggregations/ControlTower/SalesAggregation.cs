using LogisticalApi.Models.CargowiseData;
using MongoDB.Bson;
using MongoDB.Driver;
using LogisticalApi.Dtos;
using CargowiseLibrary.UniversalShipment;
using LogisticalApi.Models.Settings;
using Microsoft.Extensions.Options;
using System.Collections;
using System.Globalization;
using LogisticalApi.Helpers;
using System.Drawing.Drawing2D;
using DocumentFormat.OpenXml.Vml;
using DocumentFormat.OpenXml.Office2013.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using System.Xml.Linq;
using DocumentFormat.OpenXml.Drawing.Charts;
using DocumentFormat.OpenXml.Drawing;
using System.Text.RegularExpressions;

namespace LogisticalApi.Aggregations.ControlTower
{
    public class SalesAggregation
    {

        private readonly IMongoCollection<CargowiseUniversalShipment> _universalShipmentCollection;
        private const string _collectionName = "UniversalShipments";
        public SalesAggregation(IMongoClient mongoClient, IOptions<AppSettings> appSettings)
        {
            IMongoDatabase database = mongoClient.GetDatabase(appSettings.Value.DbName);
            _universalShipmentCollection = database.GetCollection<CargowiseUniversalShipment>(_collectionName);
        }




        // HELPER METHOD
        #region Stage 1-9
        private BsonDocument[] ShipmentPreparationStages(ControlTowerFilterDto? controlTowerFilterDto, DateType dateType, string start, string end, String loginCode, string currencyCode)
        {
            return ShipmentPreparationStages(controlTowerFilterDto, dateType, start, end, loginCode, currencyCode, null);
        }
        private BsonDocument[] ShipmentPreparationStages(ControlTowerFilterDto? controlTowerFilterDto, DateType dateType, string start, string end, String loginCode, string currencyCode, BsonDocument[]? extraShipmentFields)
        {
            const string CONSIGNOR = "ConsignorDocumentaryAddress";
            const string CONSIGNEE = "ConsigneeDocumentaryAddress";
            // Handle dates
            DateTime startDate = DateTime.Parse(start).Date; // Set to start of the day (00:00)
            DateTime endDate = DateTime.Parse(end).Date.AddDays(1).AddTicks(-1); // Set to end of the day (23:59:59)
            DateTime prevStartDate = startDate.AddYears(-1);
            DateTime prevEndDate = endDate.AddYears(-1);

            // Handle ShipmentEvent filter
            BsonArray shipmentEventArray = new BsonArray();
            BsonArray shipmentEventConditions = new BsonArray();

            if (controlTowerFilterDto?.ShipmentEvent?.IMP == true)
            {
                shipmentEventArray.Add("IMP");
                shipmentEventConditions.Add(
                    new BsonDocument("$expr", new BsonDocument("$eq", new BsonArray { "$Shipment.ConsigneeDocumentaryAddress.Country.Code", loginCode }))
                );
            }
            if (controlTowerFilterDto?.ShipmentEvent?.EXP == true)
            {
                shipmentEventArray.Add("EXP");
                shipmentEventConditions.Add(
                    new BsonDocument("$expr", new BsonDocument("$eq", new BsonArray { "$Shipment.ConsignorDocumentaryAddress.Country.Code", loginCode }))
                );
            }
            if (controlTowerFilterDto?.ShipmentEvent?.CrossTrade == true)
            {
                shipmentEventArray.Add("CROSS");
                shipmentEventConditions.Add(
                    new BsonDocument(
                                "$expr",
                                new BsonDocument(
                                    "$and",
                                    new BsonArray
                                    {
                                        new BsonDocument("$ne", new BsonArray { "$Shipment.ConsigneeDocumentaryAddress.Country.Code", loginCode }),
                                        new BsonDocument("$ne", new BsonArray { "$Shipment.ConsignorDocumentaryAddress.Country.Code", loginCode }),
                                    }
                                )
                            )
                );
            }
            if (controlTowerFilterDto?.ShipmentEvent?.Domestic == true)
            {
                shipmentEventArray.Add("DOMESTIC");
                shipmentEventConditions.Add(
                    new BsonDocument(
                                "$expr",
                                new BsonDocument(
                                    "$and",
                                    new BsonArray
                                    {
                                        new BsonDocument("$eq", new BsonArray { "$Shipment.ConsigneeDocumentaryAddress.Country.Code", loginCode }),
                                        new BsonDocument("$eq", new BsonArray { "$Shipment.ConsignorDocumentaryAddress.Country.Code", loginCode }),
                                    }
                                )
                            )
                );
            }

            BsonArray filteredOrg = new BsonArray();

            if (string.IsNullOrEmpty(controlTowerFilterDto?.Company))
            {
                filteredOrg = new BsonArray
                {
                    new BsonDocument("AddressType", CONSIGNOR),
                    new BsonDocument("AddressType", CONSIGNEE)
                };
            }
            else
            {
                filteredOrg = new BsonArray
                {
                    new BsonDocument
                    {
                        { "AddressType", "ConsignorDocumentaryAddress" },
                        { "CompanyName", controlTowerFilterDto?.Company }
                    },
                    new BsonDocument
                    {
                        { "AddressType", "ConsigneeDocumentaryAddress" },
                        { "CompanyName", controlTowerFilterDto?.Company }
                    }
                };
            }

            // stage 0
            BsonDocument initialFilterStage = new BsonDocument("$match",
    new BsonDocument("$and",
    new BsonArray
            {
                new BsonDocument("$or",
                new BsonArray
                    {
                        new BsonDocument("UniversalShipmentData.Shipment.DateCollection",
                        new BsonDocument("$elemMatch",
                        new BsonDocument
                                {
                                    { "Type", dateType },
                                    { "Value",
                        new BsonDocument("$ne", "") }
                                })),
                        new BsonDocument("UniversalShipmentData.Shipment.SubShipmentCollection",
                        new BsonDocument("$elemMatch",
                        new BsonDocument("DateCollection",
                        new BsonDocument("$elemMatch",
                        new BsonDocument
                                        {
                                            { "Type", dateType },
                                            { "Value",
                        new BsonDocument("$ne", "") }
                                        }))))
                    }),
                new BsonDocument("$or",
                new BsonArray
                    {
                        new BsonDocument("UniversalShipmentData.Shipment.SubShipmentCollection",
                        new BsonDocument("$elemMatch",
                        new BsonDocument("OrganizationAddressCollection",
                        new BsonDocument("$elemMatch",
                        new BsonDocument("$or",
                        filteredOrg))))),
                        new BsonDocument("UniversalShipmentData.Shipment.OrganizationAddressCollection",
                        new BsonDocument("$elemMatch",
                        new BsonDocument("$or",
                        filteredOrg)))
                    }),
                new BsonDocument("$or",
                new BsonArray
                    {
                        new BsonDocument("UniversalShipmentData.Shipment.JobCosting.Currency.Code", currencyCode),
                        new BsonDocument("UniversalShipmentData.Shipment.SubShipmentCollection.JobCosting.Currency.Code", currencyCode)
                    })
            }));

            // Stage 1
            BsonDocument addShipmentForwarding = new BsonDocument(
                "$addFields",
                new BsonDocument(
                    "shipmentForwarding",
                    new BsonDocument(
                        "$filter",
                        new BsonDocument
                        {
                        { "input", "$UniversalShipmentData.Shipment.DataContext.DataSourceCollection" },
                        { "as", "shipmentData" },
                        { "cond", new BsonDocument("$eq", new BsonArray { "$$shipmentData.Type", "ForwardingShipment" }) },
                        }
                    )
                )
            );

            // Stage 2
            BsonDocument addMatchingSubShipments = new BsonDocument(
                "$addFields",
                new BsonDocument(
                    "matchingSubShipments",
                    new BsonDocument(
                        "$filter",
                        new BsonDocument
                        {
                        { "input", "$UniversalShipmentData.Shipment.SubShipmentCollection" },
                        { "as", "subShipment" },
                        {
                            "cond",
                            new BsonDocument(
                                "$and",
                                new BsonArray
                                {
                                    new BsonDocument(
                                        "$anyElementTrue",
                                        new BsonDocument(
                                            "$map",
                                            new BsonDocument
                                            {
                                                { "input", "$$subShipment.DataContext.DataSourceCollection" },
                                                { "as", "dataSource" },
                                                {
                                                    "in",
                                                    new BsonDocument(
                                                        "$and",
                                                        new BsonArray
                                                        {
                                                            new BsonDocument("$eq", new BsonArray { "$$dataSource.Type", "ForwardingShipment" }),
                                                            new BsonDocument(
                                                                "$eq",
                                                                new BsonArray { "$$dataSource.Key", new BsonDocument("$arrayElemAt", new BsonArray { "$shipmentForwarding.Key", 0 }) }
                                                            ),
                                                        }
                                                    )
                                                },
                                            }
                                        )
                                    ),
                                }
                            )
                        },
                        }
                    )
                )
            );

            // Stage 3
            BsonDocument addShipment = new BsonDocument(
                "$addFields",
                new BsonDocument(
                    "Shipment",
                    new BsonDocument(
                        "$cond",
                        new BsonDocument
                        {
                        { "if", new BsonDocument("$gt", new BsonArray { new BsonDocument("$size", new BsonDocument("$ifNull", new BsonArray { "$matchingSubShipments", new BsonArray() })), 0 }) },
                        { "then", new BsonDocument("$arrayElemAt", new BsonArray { "$matchingSubShipments", 0 }) },
                        { "else", "$UniversalShipmentData.Shipment" },
                        }
                    )
                )
            );

            // stage projection base
            BsonDocument projectionBase = new BsonDocument("$project", new BsonDocument("Shipment", "$UniversalShipmentData.Shipment"));

            // Stage 4
            //var matchShipmentFilters = new BsonDocument(
            //    "$match",
            //    new BsonDocument
            //    {
            //    { "Shipment.DateCollection", new BsonDocument("$elemMatch", new BsonDocument { { "Type", dateType }, { "Value", new BsonDocument("$ne", "") } }) },
            //    { "Shipment.JobCosting", new BsonDocument("$ne", BsonNull.Value) },
            //    }
            //);

            // Stage 5
            var projectShipmentDocuments = new BsonDocument
                {
                { "Shipment.TransportMode", 1 },
                { "Shipment.ContainerMode", 1 },
                { "Shipment.TotalVolume", 1 },
                { "Shipment.TotalVolumeUnit", 1 },
                { "Shipment.SalesStaff", "$Shipment.JobCosting.SalesStaff" },
                { "Shipment.Branch", "$Shipment.JobCosting.Branch" },
                { "Shipment.Currency", "$Shipment.JobCosting.Currency" },
                { "Shipment.TotalGP", "$Shipment.JobCosting.TotalJobProfit" },
                { "Shipment.TotalRevenue", "$Shipment.JobCosting.TotalRevenue" },
                {
                    "Shipment.Date",
                    new BsonDocument(
                        "$let",
                        new BsonDocument
                        {
                            {
                                "vars",
                                new BsonDocument(
                                    "filteredDate",
                                    new BsonDocument(
                                        "$arrayElemAt",
                                        new BsonArray
                                        {
                                            new BsonDocument(
                                                "$filter",
                                                new BsonDocument
                                                {
                                                    { "input", "$Shipment.DateCollection" },
                                                    { "as", "item" },
                                                    { "cond", new BsonDocument("$eq", new BsonArray { "$$item.Type", dateType }) },
                                                }
                                            ),
                                            0,
                                        }
                                    )
                                )
                            },
                            { "in", new BsonDocument("$dateFromString", new BsonDocument("dateString", "$$filteredDate.Value")) },
                        }
                    )
                },
                {
                    "Shipment.ConsigneeDocumentaryAddress",
                    new BsonDocument(
                        "$arrayElemAt",
                        new BsonArray
                        {
                            new BsonDocument(
                                "$filter",
                                new BsonDocument
                                {
                                    { "input", "$Shipment.OrganizationAddressCollection" },
                                    { "as", "address" },
                                    { "cond", new BsonDocument("$and", new BsonArray { new BsonDocument("$eq", new BsonArray { "$$address.AddressType", "ConsigneeDocumentaryAddress" }) }) },
                                }
                            ),
                            0,
                        }
                    )
                },
                {
                    "Shipment.ConsignorDocumentaryAddress",
                    new BsonDocument(
                        "$arrayElemAt",
                        new BsonArray
                        {
                            new BsonDocument(
                                "$filter",
                                new BsonDocument
                                {
                                    { "input", "$Shipment.OrganizationAddressCollection" },
                                    { "as", "address" },
                                    { "cond", new BsonDocument("$and", new BsonArray { new BsonDocument("$eq", new BsonArray { "$$address.AddressType", "ConsignorDocumentaryAddress" }) }) },
                                }
                            ),
                            0,
                        }
                    )
                },
                };

            // Add extraShipmentFields dynamically to projectShipmentDocuments
            if (extraShipmentFields != null)
            {
                foreach (var extraElement in extraShipmentFields)
                {
                    foreach (var item in extraElement)
                    {
                        projectShipmentDocuments.Add(item.Name, item.Value);
                    }
                }
            }

            var projectShipmentFields = new BsonDocument(
                "$project",
                projectShipmentDocuments
            );

            // Stage 6
            var matchConditions = new BsonDocument();

            if (!string.IsNullOrEmpty(controlTowerFilterDto?.ContainerMode?.ToString()))
            {
                matchConditions.Add("Shipment.ContainerMode.Code", controlTowerFilterDto.ContainerMode.ToString());
            }

            if (!string.IsNullOrEmpty(controlTowerFilterDto?.TransportMode?.ToString()))
            {
                matchConditions.Add("Shipment.TransportMode.Code", controlTowerFilterDto.TransportMode.ToString());
            }

            if (shipmentEventConditions != null && shipmentEventConditions.Count > 0)
            {
                matchConditions.Add("$and", new BsonArray { new BsonDocument("$or", shipmentEventConditions), new BsonDocument("$or", new BsonArray { new BsonDocument("Shipment.Date", new BsonDocument { { "$gte", startDate }, { "$lte", endDate } }), new BsonDocument("Shipment.Date", new BsonDocument { { "$gte", prevStartDate }, { "$lte", prevEndDate } }) }) });
            }
            else
            {
                matchConditions.Add("$and", new BsonArray { new BsonDocument("$or", new BsonArray { new BsonDocument("Shipment.Date", new BsonDocument { { "$gte", startDate }, { "$lte", endDate } }), new BsonDocument("Shipment.Date", new BsonDocument { { "$gte", prevStartDate }, { "$lte", prevEndDate } }) }) });
            }

            var matchTransportAndCountry = new BsonDocument("$match", matchConditions);

            // Stage 7
            var addShipmentTypeFlags = new BsonDocument(
                "$addFields",
                new BsonDocument
                {
                {
                    "isIMP",
                    new BsonDocument(
                        "$and",
                        new BsonArray
                        {
                            new BsonDocument("$eq", new BsonArray { "$Shipment.ConsigneeDocumentaryAddress.Country.Code", loginCode }),
                            new BsonDocument("$ne", new BsonArray { "$Shipment.ConsignorDocumentaryAddress.Country.Code", loginCode }),
                        }
                    )
                },
                {
                    "isEXP",
                    new BsonDocument(
                        "$and",
                        new BsonArray
                        {
                            new BsonDocument("$ne", new BsonArray { "$Shipment.ConsigneeDocumentaryAddress.Country.Code", loginCode }),
                            new BsonDocument("$eq", new BsonArray { "$Shipment.ConsignorDocumentaryAddress.Country.Code", loginCode }),
                        }
                    )
                },
                {
                    "isCROSS",
                    new BsonDocument(
                        "$and",
                        new BsonArray
                        {
                            new BsonDocument("$ne", new BsonArray { "$Shipment.ConsigneeDocumentaryAddress.Country.Code", loginCode }),
                            new BsonDocument("$ne", new BsonArray { "$Shipment.ConsignorDocumentaryAddress.Country.Code", loginCode }),
                        }
                    )
                },
                {
                    "isDOMESTIC",
                    new BsonDocument(
                        "$and",
                        new BsonArray
                        {
                            new BsonDocument("$eq", new BsonArray { "$Shipment.ConsigneeDocumentaryAddress.Country.Code", loginCode }),
                            new BsonDocument("$eq", new BsonArray { "$Shipment.ConsignorDocumentaryAddress.Country.Code", loginCode }),
                        }
                    )
                },
                }
            );

            // Stage 8
            var addShipmentPeriodAndCase = new BsonDocument(
                "$addFields",
                new BsonDocument
                {
                {
                    "Shipment.Period",
                    new BsonDocument(
                        "$cond",
                        new BsonDocument
                        {
                            {
                                "if",
                                new BsonDocument(
                                    "$and",
                                    new BsonArray { new BsonDocument("$gte", new BsonArray { "$Shipment.Date", startDate }), new BsonDocument("$lte", new BsonArray { "$Shipment.Date", endDate }) }
                                )
                            },
                            { "then", "current" },
                            {
                                "else",
                                new BsonDocument(
                                    "$cond",
                                    new BsonDocument
                                    {
                                        {
                                            "if",
                                            new BsonDocument(
                                                "$and",
                                                new BsonArray
                                                {
                                                    new BsonDocument("$gte", new BsonArray { "$Shipment.Date", prevStartDate }),
                                                    new BsonDocument("$lte", new BsonArray { "$Shipment.Date", prevEndDate }),
                                                }
                                            )
                                        },
                                        { "then", "previous" },
                                        { "else", BsonNull.Value },
                                    }
                                )
                            },
                        }
                    )
                },
                {
                    "Case",
                    new BsonDocument(
                        "$cond",
                        new BsonDocument
                        {
                            {
                                "if",
                                new BsonDocument(
                                    "$or",
                                    new BsonArray
                                    {
                                        new BsonDocument(
                                            "$and",
                                            new BsonArray { new BsonDocument("$in", new BsonArray { "IMP", shipmentEventArray }), new BsonDocument("$eq", new BsonArray { "$isIMP", true }) }
                                        ),
                                        new BsonDocument(
                                            "$and",
                                            new BsonArray { new BsonDocument("$in", new BsonArray { "EXP", shipmentEventArray }), new BsonDocument("$eq", new BsonArray { "$isEXP", true }) }
                                        ),
                                        new BsonDocument(
                                            "$and",
                                            new BsonArray { new BsonDocument("$in", new BsonArray { "CROSS", shipmentEventArray }), new BsonDocument("$eq", new BsonArray { "$isCROSS", true }) }
                                        ),
                                        new BsonDocument(
                                            "$and",
                                            new BsonArray { new BsonDocument("$in", new BsonArray { "DOMESTIC", shipmentEventArray }), new BsonDocument("$eq", new BsonArray { "$isDOMESTIC", true }) }
                                        ),
                                    }
                                )
                            },
                            {
                                "then",
                                new BsonDocument(
                                    "$cond",
                                    new BsonDocument
                                    {
                                        { "if", new BsonDocument("$eq", new BsonArray { "$isDOMESTIC", true }) },
                                        {
                                            "then",
                                            new BsonDocument { { "Type", "DOMESTIC" }, { "Address", "$Shipment.ConsignorDocumentaryAddress" } }
                                        },
                                        {
                                            "else",
                                            new BsonDocument(
                                                "$cond",
                                                new BsonDocument
                                                {
                                                    { "if", new BsonDocument("$eq", new BsonArray { "$isIMP", true }) },
                                                    {
                                                        "then",
                                                        new BsonDocument { { "Type", "IMP" }, { "Address", "$Shipment.ConsignorDocumentaryAddress" } }
                                                    },
                                                    {
                                                        "else",
                                                        new BsonDocument(
                                                            "$cond",
                                                            new BsonDocument
                                                            {
                                                                { "if", new BsonDocument("$eq", new BsonArray { "$isEXP", true }) },
                                                                {
                                                                    "then",
                                                                    new BsonDocument { { "Type", "EXP" }, { "Address", "$Shipment.ConsigneeDocumentaryAddress" } }
                                                                },
                                                                {
                                                                    "else",
                                                                    new BsonDocument(
                                                                        "$cond",
                                                                        new BsonDocument
                                                                        {
                                                                            { "if", new BsonDocument("$eq", new BsonArray { "$isCROSS", true }) },
                                                                            {
                                                                                "then",
                                                                                new BsonDocument { { "Type", "CROSS" }, { "Address", "$Shipment.ConsigneeDocumentaryAddress" } }
                                                                            },
                                                                            { "else", BsonNull.Value },
                                                                        }
                                                                    )
                                                                },
                                                            }
                                                        )
                                                    },
                                                }
                                            )
                                        },
                                    }
                                )
                            },
                            { "else", BsonNull.Value },
                        }
                    )
                },
                }
            );

            var domCondition = new BsonDocument("$and",
                                new BsonArray
                                    {
                                        new BsonDocument("$eq",
                                        new BsonArray
                                            {
                                                "$Shipment.ConsigneeDocumentaryAddress.Country.Code",
                                                loginCode
                                            }),
                                        new BsonDocument("$eq",
                                        new BsonArray
                                            {
                                                "$Shipment.ConsignorDocumentaryAddress.Country.Code",
                                                loginCode
                                            })
                                    });

            var impCondition = new BsonDocument("$and",
                                new BsonArray
                                    {
                                        new BsonDocument("$eq",
                                        new BsonArray
                                            {
                                                "$Shipment.ConsigneeDocumentaryAddress.Country.Code",
                                                loginCode
                                            }),
                                        new BsonDocument("$ne",
                                        new BsonArray
                                            {
                                                "$Shipment.ConsignorDocumentaryAddress.Country.Code",
                                                loginCode
                                            })
                                    });

            var expCondition = new BsonDocument("$and",
                               new BsonArray
                                   {
                                        new BsonDocument("$ne",
                                        new BsonArray
                                            {
                                                "$Shipment.ConsigneeDocumentaryAddress.Country.Code",
                                                loginCode
                                            }),
                                        new BsonDocument("$eq",
                                        new BsonArray
                                            {
                                                "$Shipment.ConsignorDocumentaryAddress.Country.Code",
                                                loginCode
                                            })
                                   });

            var crossCondition = new BsonDocument("$and",
                                new BsonArray
                                    {
                                        new BsonDocument("$ne",
                                        new BsonArray
                                            {
                                                "$Shipment.ConsigneeDocumentaryAddress.Country.Code",
                                                loginCode
                                            }),
                                        new BsonDocument("$ne",
                                        new BsonArray
                                            {
                                                "$Shipment.ConsignorDocumentaryAddress.Country.Code",
                                                loginCode
                                            })
                                    });

            List<BsonDocument> condition = new List<BsonDocument>();

            if (controlTowerFilterDto.ShipmentEvent.Domestic)
            {
                condition.Add(domCondition);
            }

            if (controlTowerFilterDto.ShipmentEvent.IMP)
            {
                condition.Add(impCondition);
            }

            if (controlTowerFilterDto.ShipmentEvent.EXP)
            {
                condition.Add(expCondition);
            }

            if (controlTowerFilterDto.ShipmentEvent.CrossTrade)
            {
                condition.Add(crossCondition);
            }

            var applyMultipleCondition = new BsonDocument("$or",
                new BsonArray(condition)
            );

            // Stage 9
            var filterValidCases = new BsonDocument("$match",
                    new BsonDocument("$expr", applyMultipleCondition)
            );

            // Stage 10
            //var filterValidSalesStaff = new BsonDocument("$match", new BsonDocument { { "Shipment.SalesStaff", new BsonDocument("$ne", BsonNull.Value) } });

            // Stage 11
            var matchCurrencyCode = new BsonDocument("$match",
                new BsonDocument("Shipment.Currency.Code", currencyCode));

            return new BsonDocument[]
            {
                initialFilterStage,
                addShipmentForwarding,
                addMatchingSubShipments,
                addShipment,
                //projectionBase,
                //matchShipmentFilters, 
                projectShipmentFields, matchTransportAndCountry,
                addShipmentTypeFlags, addShipmentPeriodAndCase, filterValidCases, matchCurrencyCode
            };
        }
        #endregion




        public async Task<List<SalesCTDTO>> GetSales(
       ControlTowerFilterDto? controlTowerFilter,
       DateType dateType,
       string countryCode,
       string start,
       string end,
       string currencyCode

   )
        {
            DateTime startDate = DateTime.Parse(start);
            DateTime endDate = DateTime.Parse(end).AddDays(1).AddTicks(-1); // Set to end of the day (23:59:59);
            DateTime prevStartDate = startDate.AddYears(-1);
            DateTime prevEndDate = endDate.AddYears(-1);
            var listSalesDto = new List<SalesCTDTO>();
            try
            {
                #region Get Sales Query
                var groupMetrics = new BsonDocument("$facet",
  new BsonDocument
      {
            { "overallResults",
    new BsonArray
            {
                new BsonDocument("$group",
                new BsonDocument
                    {
                        { "_id", BsonNull.Value },
                        { "CurrentVolume",
                new BsonDocument("$sum",
                new BsonDocument("$cond",
                new BsonArray
                                {
                                    new BsonDocument("$eq",
                                    new BsonArray
                                        {
                                            "$Shipment.Period",
                                            "current"
                                        }),
                                    new BsonDocument("$toDouble",
                                    new BsonDocument("$ifNull",
                                    new BsonArray
                                            {
                                                "$Shipment.TotalVolume",
                                                0
                                            })),
                                    0.0
                                })) },
                        { "CurrentRevenue",
                new BsonDocument("$sum",
                new BsonDocument("$cond",
                new BsonArray
                                {
                                    new BsonDocument("$eq",
                                    new BsonArray
                                        {
                                            "$Shipment.Period",
                                            "current"
                                        }),
                                    new BsonDocument("$toDouble",
                                    new BsonDocument("$ifNull",
                                    new BsonArray
                                            {
                                                "$Shipment.TotalRevenue",
                                                0
                                            })),
                                    0.0
                                })) },
                        { "CurrentGP",
                new BsonDocument("$sum",
                new BsonDocument("$cond",
                new BsonArray
                                {
                                    new BsonDocument("$eq",
                                    new BsonArray
                                        {
                                            "$Shipment.Period",
                                            "current"
                                        }),
                                    new BsonDocument("$toDouble",
                                    new BsonDocument("$ifNull",
                                    new BsonArray
                                            {
                                                "$Shipment.TotalGP",
                                                0
                                            })),
                                    0.0
                                })) },
                        { "CurrentShipment",
                new BsonDocument("$sum",
                new BsonDocument("$cond",
                new BsonArray
                                {
                                    new BsonDocument("$eq",
                                    new BsonArray
                                        {
                                            "$Shipment.Period",
                                            "current"
                                        }),
                                    1,
                                    0
                                })) },
                        { "PreviousVolume",
                new BsonDocument("$sum",
                new BsonDocument("$cond",
                new BsonArray
                                {
                                    new BsonDocument("$eq",
                                    new BsonArray
                                        {
                                            "$Shipment.Period",
                                            "previous"
                                        }),
                                    new BsonDocument("$toDouble",
                                    new BsonDocument("$ifNull",
                                    new BsonArray
                                            {
                                                "$Shipment.TotalVolume",
                                                0
                                            })),
                                    0.0
                                })) },
                        { "PreviousRevenue",
                new BsonDocument("$sum",
                new BsonDocument("$cond",
                new BsonArray
                                {
                                    new BsonDocument("$eq",
                                    new BsonArray
                                        {
                                            "$Shipment.Period",
                                            "previous"
                                        }),
                                    new BsonDocument("$toDouble",
                                    new BsonDocument("$ifNull",
                                    new BsonArray
                                            {
                                                "$Shipment.TotalRevenue",
                                                0
                                            })),
                                    0.0
                                })) },
                        { "PreviousGP",
                new BsonDocument("$sum",
                new BsonDocument("$cond",
                new BsonArray
                                {
                                    new BsonDocument("$eq",
                                    new BsonArray
                                        {
                                            "$Shipment.Period",
                                            "previous"
                                        }),
                                    new BsonDocument("$toDouble",
                                    new BsonDocument("$ifNull",
                                    new BsonArray
                                            {
                                                "$Shipment.TotalGP",
                                                0
                                            })),
                                    0.0
                                })) },
                        { "PreviousShipment",
                new BsonDocument("$sum",
                new BsonDocument("$cond",
                new BsonArray
                                {
                                    new BsonDocument("$eq",
                                    new BsonArray
                                        {
                                            "$Shipment.Period",
                                            "previous"
                                        }),
                                    1,
                                    0
                                })) }
                    })
            } },
            { "groupedResults",
    new BsonArray
            {
                new BsonDocument("$group",
                new BsonDocument
                    {
                        { "_id", "$Shipment.SalesStaff.Name" },
                        { "CurrentVolume",
                new BsonDocument("$sum",
                new BsonDocument("$cond",
                new BsonArray
                                {
                                    new BsonDocument("$eq",
                                    new BsonArray
                                        {
                                            "$Shipment.Period",
                                            "current"
                                        }),
                                    new BsonDocument("$toDouble",
                                    new BsonDocument("$ifNull",
                                    new BsonArray
                                            {
                                                "$Shipment.TotalVolume",
                                                0
                                            })),
                                    0.0
                                })) },
                        { "CurrentRevenue",
                new BsonDocument("$sum",
                new BsonDocument("$cond",
                new BsonArray
                                {
                                    new BsonDocument("$eq",
                                    new BsonArray
                                        {
                                            "$Shipment.Period",
                                            "current"
                                        }),
                                    new BsonDocument("$toDouble",
                                    new BsonDocument("$ifNull",
                                    new BsonArray
                                            {
                                                "$Shipment.TotalRevenue",
                                                0
                                            })),
                                    0.0
                                })) },
                        { "CurrentGP",
                new BsonDocument("$sum",
                new BsonDocument("$cond",
                new BsonArray
                                {
                                    new BsonDocument("$eq",
                                    new BsonArray
                                        {
                                            "$Shipment.Period",
                                            "current"
                                        }),
                                    new BsonDocument("$toDouble",
                                    new BsonDocument("$ifNull",
                                    new BsonArray
                                            {
                                                "$Shipment.TotalGP",
                                                0
                                            })),
                                    0.0
                                })) },
                        { "CurrentShipment",
                new BsonDocument("$sum",
                new BsonDocument("$cond",
                new BsonArray
                                {
                                    new BsonDocument("$eq",
                                    new BsonArray
                                        {
                                            "$Shipment.Period",
                                            "current"
                                        }),
                                    1,
                                    0
                                })) },
                        { "PreviousVolume",
                new BsonDocument("$sum",
                new BsonDocument("$cond",
                new BsonArray
                                {
                                    new BsonDocument("$eq",
                                    new BsonArray
                                        {
                                            "$Shipment.Period",
                                            "previous"
                                        }),
                                    new BsonDocument("$toDouble",
                                    new BsonDocument("$ifNull",
                                    new BsonArray
                                            {
                                                "$Shipment.TotalVolume",
                                                0
                                            })),
                                    0.0
                                })) },
                        { "PreviousRevenue",
                new BsonDocument("$sum",
                new BsonDocument("$cond",
                new BsonArray
                                {
                                    new BsonDocument("$eq",
                                    new BsonArray
                                        {
                                            "$Shipment.Period",
                                            "previous"
                                        }),
                                    new BsonDocument("$toDouble",
                                    new BsonDocument("$ifNull",
                                    new BsonArray
                                            {
                                                "$Shipment.TotalRevenue",
                                                0
                                            })),
                                    0.0
                                })) },
                        { "PreviousGP",
                new BsonDocument("$sum",
                new BsonDocument("$cond",
                new BsonArray
                                {
                                    new BsonDocument("$eq",
                                    new BsonArray
                                        {
                                            "$Shipment.Period",
                                            "previous"
                                        }),
                                    new BsonDocument("$toDouble",
                                    new BsonDocument("$ifNull",
                                    new BsonArray
                                            {
                                                "$Shipment.TotalGP",
                                                0
                                            })),
                                    0.0
                                })) },
                        { "PreviousShipment",
                new BsonDocument("$sum",
                new BsonDocument("$cond",
                new BsonArray
                                {
                                    new BsonDocument("$eq",
                                    new BsonArray
                                        {
                                            "$Shipment.Period",
                                            "previous"
                                        }),
                                    1,
                                    0
                                })) }
                    })
            } }
      });

                var unwindGroupedResults = new BsonDocument("$unwind",
                 new BsonDocument("path", "$groupedResults"));

                var unwindOverallResults = new BsonDocument("$unwind",
                 new BsonDocument("path", "$overallResults"));

                var addDifferences = new BsonDocument("$addFields",
                 new BsonDocument
                     {
            { "groupedResults.VolumeDifference",
    new BsonDocument("$subtract",
    new BsonArray
                {
                    "$groupedResults.CurrentVolume",
                    "$groupedResults.PreviousVolume"
                }) },
            { "groupedResults.RevenueDifference",
    new BsonDocument("$subtract",
    new BsonArray
                {
                    "$groupedResults.CurrentRevenue",
                    "$groupedResults.PreviousRevenue"
                }) },
            { "groupedResults.GrossProfitDifference",
    new BsonDocument("$subtract",
    new BsonArray
                {
                    "$groupedResults.CurrentGP",
                    "$groupedResults.PreviousGP"
                }) },
            { "groupedResults.ShipmentDifference",
    new BsonDocument("$subtract",
    new BsonArray
                {
                    "$groupedResults.CurrentShipment",
                    "$groupedResults.PreviousShipment"
                }) }
                     });


                var key = controlTowerFilter?.DataCategory switch
                {
                    { Shipments: true } => "groupedResults.CurrentShipment",
                    { Revenue: true } => "groupedResults.CurrentRevenue",
                    { GrossProfit: true } => "groupedResults.CurrentGP",
                    _ => "groupedResults.CurrentVolume"
                };

                var sortByKey = new BsonDocument("$sort", new BsonDocument(key, -1));

                var pipeline = ShipmentPreparationStages(controlTowerFilter, dateType, start, end, countryCode, currencyCode).Append(groupMetrics).Append(unwindGroupedResults).Append(unwindOverallResults).Append(addDifferences).Append(sortByKey);

                // var json = pipeline.ToJson().ToString();

                #endregion
                #region Results Mapping
                var results = await _universalShipmentCollection.AggregateAsync<BsonDocument>(pipeline.ToArray());

                await results.ForEachAsync(result =>
                {
                    SalesCTDTO salesDto = new SalesCTDTO();
                    double currentOverallRevenue = 0.0;
                    double currentOverallGp = 0.0;
                    double currentOverallVolume = 0.0;
                    double currentOverallShipment = 0;

                    double previousOverallRevenue = 0.0;
                    double previousOverallGp = 0.0;
                    double previousOverallVolume = 0.0;
                    double previousOverallShipment = 0;

                    var overallDoc = result.GetValue("overallResults", null);
                    if (overallDoc != null)
                    {
                        var overallResult = overallDoc.AsBsonDocument;
                        currentOverallRevenue = overallResult.GetValue("CurrentRevenue", 0.0).AsDouble;
                        currentOverallGp = overallResult.GetValue("CurrentGP", 0.0).AsDouble;
                        currentOverallVolume = overallResult.GetValue("CurrentVolume", 0.0).AsDouble;
                        currentOverallShipment = overallResult.GetValue("CurrentShipment", 0).AsInt32;


                        previousOverallRevenue = overallResult.GetValue("PreviousRevenue", 0.0).AsDouble;
                        previousOverallGp = overallResult.GetValue("PreviousGP", 0.0).AsDouble;
                        previousOverallVolume = overallResult.GetValue("PreviousVolume", 0.0).AsDouble;
                        previousOverallShipment = overallResult.GetValue("PreviousShipment", 0).AsInt32;

                    }
                    var groupedDoc = result.GetValue("groupedResults", null);
                    if (groupedDoc != null)
                    {
                        var groupedResult = groupedDoc.AsBsonDocument;

                        var name = groupedResult.GetValue("_id", "UNKNOWN") is MongoDB.Bson.BsonString bsonStr ? bsonStr.AsString : "UNKNOWN";
                        salesDto.Name = name;

                        var currentRevenue = groupedResult.GetValue("CurrentRevenue", 0.0).AsDouble;
                        var currentGp = groupedResult.GetValue("CurrentGP", 0.0).AsDouble;
                        var currentVolume = groupedResult.GetValue("CurrentVolume", 0.0).AsDouble;
                        var currentShipment = groupedResult.GetValue("CurrentShipment", 0).AsInt32;
                        salesDto.Current = new PeriodStatus(currentShipment, currentRevenue, currentVolume, currentGp);

                        var previousRevenue = groupedResult.GetValue("PreviousRevenue", 0.0).AsDouble;
                        var previousGp = groupedResult.GetValue("PreviousGP", 0.0).AsDouble;
                        var previousVolume = groupedResult.GetValue("PreviousVolume", 0.0).AsDouble;
                        var previousShipment = groupedResult.GetValue("PreviousShipment", 0).AsInt32;
                        salesDto.Previous = new PeriodStatus(previousShipment, previousRevenue, previousVolume, previousGp);

                        Int32 changeShipment = groupedResult.GetValue("ShipmentDifference", 0).AsInt32;
                        double changeRevenue = groupedResult.GetValue("RevenueDifference", 0.0).AsDouble;
                        double changeVolume = groupedResult.GetValue("VolumeDifference", 0.0).AsDouble;
                        double changeGp = groupedResult.GetValue("GrossProfitDifference", 0.0).AsDouble;


                        double shipmentDifPercentage =
                            salesDto.Previous.Shipment == 0
                                ? 0
                                : (changeShipment) * 100 / (salesDto.Previous.Shipment);
                        double revenueDifPercentage =
                            salesDto.Previous.Revenue == 0
                                ? 0
                                : (changeRevenue) * 100 / (salesDto.Previous.Revenue);
                        double volumeDifPercentage =
                            salesDto.Previous.Volume == 0
                                ? 0
                                : (changeVolume) * 100 / (salesDto.Previous.Volume);
                        double gpDifPercentage =
                            salesDto.Previous.Gp == 0
                                ? 0
                                : (changeGp) * 100 / (salesDto.Previous.Gp);

                        salesDto.Changes = new ChangesDto(
                            new PercentageValue(changeShipment, shipmentDifPercentage), // Shipment
                            new PercentageValue(changeRevenue, revenueDifPercentage), // Revenue
                            new PercentageValue(changeVolume, volumeDifPercentage), // Volume
                            new PercentageValue(changeGp, gpDifPercentage) // GP
                        );




                    }
                    salesDto.RevPercentage =
                     currentOverallRevenue == 0
                         ? 0
                         : (salesDto.Current.Revenue) * 100 / (currentOverallRevenue);



                    salesDto.GpPercentage =
                         currentOverallGp == 0
                             ? 0
                             : (salesDto.Current.Gp / currentOverallRevenue) * 100;

                    salesDto.VolPercentage =
                 currentOverallVolume == 0
                     ? 0
                     : (salesDto.Current.Volume) * 100 / (currentOverallVolume);

                    salesDto.AvgGpPerShipment =
                 salesDto.Current.Shipment == 0
                     ? 0
                     : (salesDto.Current.Gp) / (salesDto.Current.Shipment);





                    listSalesDto.Add(salesDto);

                });
                #endregion
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("An error occurred while getting by Sales.", ex);
            }
            return listSalesDto;
        }


        public async Task<List<SalesCTDTO>> GetSalesOrg(
       ControlTowerFilterDto? controlTowerFilter,
       DateType dateType,
       string countryCode,
       string start,
       string end,
       string currencyCode

   )
        {
            DateTime startDate = DateTime.Parse(start);
            DateTime endDate = DateTime.Parse(end).AddDays(1).AddTicks(-1); // Set to end of the day (23:59:59);
            DateTime prevStartDate = startDate.AddYears(-1);
            DateTime prevEndDate = endDate.AddYears(-1);
            var listSalesDto = new List<SalesCTDTO>();
            try
            {
                #region Get Sales Org Query
                var groupMetrics = new BsonDocument("$facet",
  new BsonDocument
      {
            { "overallResults",
    new BsonArray
            {
                new BsonDocument("$group",
                new BsonDocument
                    {
                        { "_id", BsonNull.Value },
                        { "CurrentVolume",
                new BsonDocument("$sum",
                new BsonDocument("$cond",
                new BsonArray
                                {
                                    new BsonDocument("$eq",
                                    new BsonArray
                                        {
                                            "$Shipment.Period",
                                            "current"
                                        }),
                                    new BsonDocument("$toDouble",
                                    new BsonDocument("$ifNull",
                                    new BsonArray
                                            {
                                                "$Shipment.TotalVolume",
                                                0
                                            })),
                                    0.0
                                })) },
                        { "CurrentRevenue",
                new BsonDocument("$sum",
                new BsonDocument("$cond",
                new BsonArray
                                {
                                    new BsonDocument("$eq",
                                    new BsonArray
                                        {
                                            "$Shipment.Period",
                                            "current"
                                        }),
                                    new BsonDocument("$toDouble",
                                    new BsonDocument("$ifNull",
                                    new BsonArray
                                            {
                                                "$Shipment.TotalRevenue",
                                                0
                                            })),
                                    0.0
                                })) },
                        { "CurrentGP",
                new BsonDocument("$sum",
                new BsonDocument("$cond",
                new BsonArray
                                {
                                    new BsonDocument("$eq",
                                    new BsonArray
                                        {
                                            "$Shipment.Period",
                                            "current"
                                        }),
                                    new BsonDocument("$toDouble",
                                    new BsonDocument("$ifNull",
                                    new BsonArray
                                            {
                                                "$Shipment.TotalGP",
                                                0
                                            })),
                                    0.0
                                })) },
                        { "CurrentShipment",
                new BsonDocument("$sum",
                new BsonDocument("$cond",
                new BsonArray
                                {
                                    new BsonDocument("$eq",
                                    new BsonArray
                                        {
                                            "$Shipment.Period",
                                            "current"
                                        }),
                                    1,
                                    0
                                })) },
                        { "PreviousVolume",
                new BsonDocument("$sum",
                new BsonDocument("$cond",
                new BsonArray
                                {
                                    new BsonDocument("$eq",
                                    new BsonArray
                                        {
                                            "$Shipment.Period",
                                            "previous"
                                        }),
                                    new BsonDocument("$toDouble",
                                    new BsonDocument("$ifNull",
                                    new BsonArray
                                            {
                                                "$Shipment.TotalVolume",
                                                0
                                            })),
                                    0.0
                                })) },
                        { "PreviousRevenue",
                new BsonDocument("$sum",
                new BsonDocument("$cond",
                new BsonArray
                                {
                                    new BsonDocument("$eq",
                                    new BsonArray
                                        {
                                            "$Shipment.Period",
                                            "previous"
                                        }),
                                    new BsonDocument("$toDouble",
                                    new BsonDocument("$ifNull",
                                    new BsonArray
                                            {
                                                "$Shipment.TotalRevenue",
                                                0
                                            })),
                                    0.0
                                })) },
                        { "PreviousGP",
                new BsonDocument("$sum",
                new BsonDocument("$cond",
                new BsonArray
                                {
                                    new BsonDocument("$eq",
                                    new BsonArray
                                        {
                                            "$Shipment.Period",
                                            "previous"
                                        }),
                                    new BsonDocument("$toDouble",
                                    new BsonDocument("$ifNull",
                                    new BsonArray
                                            {
                                                "$Shipment.TotalGP",
                                                0
                                            })),
                                    0.0
                                })) },
                        { "PreviousShipment",
                new BsonDocument("$sum",
                new BsonDocument("$cond",
                new BsonArray
                                {
                                    new BsonDocument("$eq",
                                    new BsonArray
                                        {
                                            "$Shipment.Period",
                                            "previous"
                                        }),
                                    1,
                                    0
                                })) }
                    })
            } },
            { "groupedResults",
    new BsonArray
            {
                new BsonDocument("$group",
                new BsonDocument
                    {
                        { "_id", "$Shipment.Branch.Name" },
                        { "CurrentVolume",
                new BsonDocument("$sum",
                new BsonDocument("$cond",
                new BsonArray
                                {
                                    new BsonDocument("$eq",
                                    new BsonArray
                                        {
                                            "$Shipment.Period",
                                            "current"
                                        }),
                                    new BsonDocument("$toDouble",
                                    new BsonDocument("$ifNull",
                                    new BsonArray
                                            {
                                                "$Shipment.TotalVolume",
                                                0
                                            })),
                                    0.0
                                })) },
                        { "CurrentRevenue",
                new BsonDocument("$sum",
                new BsonDocument("$cond",
                new BsonArray
                                {
                                    new BsonDocument("$eq",
                                    new BsonArray
                                        {
                                            "$Shipment.Period",
                                            "current"
                                        }),
                                    new BsonDocument("$toDouble",
                                    new BsonDocument("$ifNull",
                                    new BsonArray
                                            {
                                                "$Shipment.TotalRevenue",
                                                0
                                            })),
                                    0.0
                                })) },
                        { "CurrentGP",
                new BsonDocument("$sum",
                new BsonDocument("$cond",
                new BsonArray
                                {
                                    new BsonDocument("$eq",
                                    new BsonArray
                                        {
                                            "$Shipment.Period",
                                            "current"
                                        }),
                                    new BsonDocument("$toDouble",
                                    new BsonDocument("$ifNull",
                                    new BsonArray
                                            {
                                                "$Shipment.TotalGP",
                                                0
                                            })),
                                    0.0
                                })) },
                        { "CurrentShipment",
                new BsonDocument("$sum",
                new BsonDocument("$cond",
                new BsonArray
                                {
                                    new BsonDocument("$eq",
                                    new BsonArray
                                        {
                                            "$Shipment.Period",
                                            "current"
                                        }),
                                    1,
                                    0
                                })) },
                        { "PreviousVolume",
                new BsonDocument("$sum",
                new BsonDocument("$cond",
                new BsonArray
                                {
                                    new BsonDocument("$eq",
                                    new BsonArray
                                        {
                                            "$Shipment.Period",
                                            "previous"
                                        }),
                                    new BsonDocument("$toDouble",
                                    new BsonDocument("$ifNull",
                                    new BsonArray
                                            {
                                                "$Shipment.TotalVolume",
                                                0
                                            })),
                                    0.0
                                })) },
                        { "PreviousRevenue",
                new BsonDocument("$sum",
                new BsonDocument("$cond",
                new BsonArray
                                {
                                    new BsonDocument("$eq",
                                    new BsonArray
                                        {
                                            "$Shipment.Period",
                                            "previous"
                                        }),
                                    new BsonDocument("$toDouble",
                                    new BsonDocument("$ifNull",
                                    new BsonArray
                                            {
                                                "$Shipment.TotalRevenue",
                                                0
                                            })),
                                    0.0
                                })) },
                        { "PreviousGP",
                new BsonDocument("$sum",
                new BsonDocument("$cond",
                new BsonArray
                                {
                                    new BsonDocument("$eq",
                                    new BsonArray
                                        {
                                            "$Shipment.Period",
                                            "previous"
                                        }),
                                    new BsonDocument("$toDouble",
                                    new BsonDocument("$ifNull",
                                    new BsonArray
                                            {
                                                "$Shipment.TotalGP",
                                                0
                                            })),
                                    0.0
                                })) },
                        { "PreviousShipment",
                new BsonDocument("$sum",
                new BsonDocument("$cond",
                new BsonArray
                                {
                                    new BsonDocument("$eq",
                                    new BsonArray
                                        {
                                            "$Shipment.Period",
                                            "previous"
                                        }),
                                    1,
                                    0
                                })) }
                    })
            } }
      });

                var unwindGroupedResults = new BsonDocument("$unwind",
                 new BsonDocument("path", "$groupedResults"));

                var unwindOverallResults = new BsonDocument("$unwind",
                 new BsonDocument("path", "$overallResults"));

                var addDifferences = new BsonDocument("$addFields",
                 new BsonDocument
                     {
            { "groupedResults.VolumeDifference",
    new BsonDocument("$subtract",
    new BsonArray
                {
                    "$groupedResults.CurrentVolume",
                    "$groupedResults.PreviousVolume"
                }) },
            { "groupedResults.RevenueDifference",
    new BsonDocument("$subtract",
    new BsonArray
                {
                    "$groupedResults.CurrentRevenue",
                    "$groupedResults.PreviousRevenue"
                }) },
            { "groupedResults.GrossProfitDifference",
    new BsonDocument("$subtract",
    new BsonArray
                {
                    "$groupedResults.CurrentGP",
                    "$groupedResults.PreviousGP"
                }) },
            { "groupedResults.ShipmentDifference",
    new BsonDocument("$subtract",
    new BsonArray
                {
                    "$groupedResults.CurrentShipment",
                    "$groupedResults.PreviousShipment"
                }) }
                     });

                var key = controlTowerFilter?.DataCategory switch
                {
                    { Shipments: true } => "groupedResults.CurrentShipment",
                    { Revenue: true } => "groupedResults.CurrentRevenue",
                    { GrossProfit: true } => "groupedResults.CurrentGP",
                    _ => "groupedResults.CurrentVolume"
                };


                var sortByKey = new BsonDocument("$sort", new BsonDocument(key, -1));

                var pipeline = ShipmentPreparationStages(controlTowerFilter, dateType, start, end, countryCode, currencyCode).Append(groupMetrics).Append(unwindGroupedResults).Append(unwindOverallResults).Append(addDifferences).Append(sortByKey);


                #endregion
                #region Results Mapping
                var results = await _universalShipmentCollection.AggregateAsync<BsonDocument>(pipeline.ToArray());

                await results.ForEachAsync(result =>
                {
                    SalesCTDTO salesDto = new SalesCTDTO();
                    double currentOverallRevenue = 0.0;
                    double currentOverallGp = 0.0;
                    double currentOverallVolume = 0.0;
                    double currentOverallShipment = 0;

                    double previousOverallRevenue = 0.0;
                    double previousOverallGp = 0.0;
                    double previousOverallVolume = 0.0;
                    double previousOverallShipment = 0;

                    var overallDoc = result.GetValue("overallResults", null);
                    if (overallDoc != null)
                    {
                        var overallResult = overallDoc.AsBsonDocument;
                        currentOverallRevenue = overallResult.GetValue("CurrentRevenue", 0.0).AsDouble;
                        currentOverallGp = overallResult.GetValue("CurrentGP", 0.0).AsDouble;
                        currentOverallVolume = overallResult.GetValue("CurrentVolume", 0.0).AsDouble;
                        currentOverallShipment = overallResult.GetValue("CurrentShipment", 0).AsInt32;


                        previousOverallRevenue = overallResult.GetValue("PreviousRevenue", 0.0).AsDouble;
                        previousOverallGp = overallResult.GetValue("PreviousGP", 0.0).AsDouble;
                        previousOverallVolume = overallResult.GetValue("PreviousVolume", 0.0).AsDouble;
                        previousOverallShipment = overallResult.GetValue("PreviousShipment", 0).AsInt32;

                    }
                    var groupedDoc = result.GetValue("groupedResults", null);
                    if (groupedDoc != null)
                    {
                        var groupedResult = groupedDoc.AsBsonDocument;
                        salesDto.Name = groupedResult.GetValue("_id").AsString;
                        var currentRevenue = groupedResult.GetValue("CurrentRevenue", 0.0).AsDouble;
                        var currentGp = groupedResult.GetValue("CurrentGP", 0.0).AsDouble;
                        var currentVolume = groupedResult.GetValue("CurrentVolume", 0.0).AsDouble;
                        var currentShipment = groupedResult.GetValue("CurrentShipment", 0).AsInt32;
                        salesDto.Current = new PeriodStatus(currentShipment, currentRevenue, currentVolume, currentGp);

                        var previousRevenue = groupedResult.GetValue("PreviousRevenue", 0.0).AsDouble;
                        var previousGp = groupedResult.GetValue("PreviousGP", 0.0).AsDouble;
                        var previousVolume = groupedResult.GetValue("PreviousVolume", 0.0).AsDouble;
                        var previousShipment = groupedResult.GetValue("PreviousShipment", 0).AsInt32;
                        salesDto.Previous = new PeriodStatus(previousShipment, previousRevenue, previousVolume, previousGp);

                        Int32 changeShipment = groupedResult.GetValue("ShipmentDifference", 0).AsInt32;
                        double changeRevenue = groupedResult.GetValue("RevenueDifference", 0.0).AsDouble;
                        double changeVolume = groupedResult.GetValue("VolumeDifference", 0.0).AsDouble;
                        double changeGp = groupedResult.GetValue("GrossProfitDifference", 0.0).AsDouble;


                        double shipmentDifPercentage =
                            salesDto.Previous.Shipment == 0
                                ? 0
                                : (changeShipment) * 100 / (salesDto.Previous.Shipment);
                        double revenueDifPercentage =
                            salesDto.Previous.Revenue == 0
                                ? 0
                                : (changeRevenue) * 100 / (salesDto.Previous.Revenue);
                        double volumeDifPercentage =
                            salesDto.Previous.Volume == 0
                                ? 0
                                : (changeVolume) * 100 / (salesDto.Previous.Volume);
                        double gpDifPercentage =
                            salesDto.Previous.Gp == 0
                                ? 0
                                : (changeGp) * 100 / (salesDto.Previous.Gp);

                        salesDto.Changes = new ChangesDto(
                            new PercentageValue(changeShipment, shipmentDifPercentage), // Shipment
                            new PercentageValue(changeRevenue, revenueDifPercentage), // Revenue
                            new PercentageValue(changeVolume, volumeDifPercentage), // Volume
                            new PercentageValue(changeGp, gpDifPercentage) // GP
                        );




                    }
                    salesDto.RevPercentage =
                     currentOverallRevenue == 0
                         ? 0
                         : (salesDto.Current.Revenue) * 100 / (currentOverallRevenue);



                    salesDto.GpPercentage =
                         currentOverallGp == 0
                             ? 0
                             : (salesDto.Current.Gp) * 100 / (currentOverallGp);

                    salesDto.VolPercentage =
                 currentOverallVolume == 0
                     ? 0
                     : (salesDto.Current.Volume) * 100 / (currentOverallVolume);

                    salesDto.AvgGpPerShipment =
                 salesDto.Current.Shipment == 0
                     ? 0
                     : (salesDto.Current.Gp) / (salesDto.Current.Shipment);





                    listSalesDto.Add(salesDto);

                });
                #endregion
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("An error occurred while getting by Sales Org.", ex);
            }
            return listSalesDto;
        }

        #region TODO Get Overall Sales

        public async Task<OverallSalesDto> GetOverallSales(
            ControlTowerFilterDto? controlTowerFilter,
            DateType dateType,
            string start,
            string end,
            string countryCode,
            string currencyCode
        )
        {
            DateTime startDate = DateTime.Parse(start);
            DateTime endDate = DateTime.Parse(end).AddDays(1).AddTicks(-1); // Set to end of the day (23:59:59);
            DateTime prevStartDate = startDate.AddYears(-1);
            DateTime prevEndDate = endDate.AddYears(-1);
            OverallSalesDto overallSalesDto = new OverallSalesDto();

            try
            {
                #region Query 


                var groupMetrics = new BsonDocument("$group",
   new BsonDocument
       {
             { "_id",
    new BsonDocument
            {
                { "Currency", "$Shipment.Currency.Code" },
                { "SalesStaff", "$Shipment.SalesStaff.Name" },
                { "Unit", "$Shipment.TotalVolumeUnit.Code" }
            } },
            { "CurrentVolume",
    new BsonDocument("$sum",
    new BsonDocument("$cond",
    new BsonArray
                    {
                        new BsonDocument("$eq",
                        new BsonArray
                            {
                                "$Shipment.Period",
                                "current"
                            }),
                        new BsonDocument("$toDecimal",
                        new BsonDocument("$ifNull",
                        new BsonArray
                                {
                                    "$Shipment.TotalVolume",
                                    0
                                })),
                        0.0
                    })) },
            { "CurrentRevenue",
    new BsonDocument("$sum",
    new BsonDocument("$cond",
    new BsonArray
                    {
                        new BsonDocument("$eq",
                        new BsonArray
                            {
                                "$Shipment.Period",
                                "current"
                            }),
                        new BsonDocument("$toDecimal",
                        new BsonDocument("$ifNull",
                        new BsonArray
                                {
                                    "$Shipment.TotalRevenue",
                                    0
                                })),
                        0.0
                    })) },
            { "CurrentGP",
    new BsonDocument("$sum",
    new BsonDocument("$cond",
    new BsonArray
                    {
                        new BsonDocument("$eq",
                        new BsonArray
                            {
                                "$Shipment.Period",
                                "current"
                            }),
                        new BsonDocument("$toDecimal",
                        new BsonDocument("$ifNull",
                        new BsonArray
                                {
                                    "$Shipment.TotalGP",
                                    0
                                })),
                        0.0
                    })) },
            { "CurrentShipment",
    new BsonDocument("$sum",
    new BsonDocument("$cond",
    new BsonArray
                    {
                        new BsonDocument("$eq",
                        new BsonArray
                            {
                                "$Shipment.Period",
                                "current"
                            }),
                        1,
                        0
                    })) },
            { "PreviousVolume",
    new BsonDocument("$sum",
    new BsonDocument("$cond",
    new BsonArray
                    {
                        new BsonDocument("$eq",
                        new BsonArray
                            {
                                "$Shipment.Period",
                                "previous"
                            }),
                        new BsonDocument("$toDecimal",
                        new BsonDocument("$ifNull",
                        new BsonArray
                                {
                                    "$Shipment.TotalVolume",
                                    0
                                })),
                        0.0
                    })) },
            { "PreviousRevenue",
    new BsonDocument("$sum",
    new BsonDocument("$cond",
    new BsonArray
                    {
                        new BsonDocument("$eq",
                        new BsonArray
                            {
                                "$Shipment.Period",
                                "previous"
                            }),
                        new BsonDocument("$toDecimal",
                        new BsonDocument("$ifNull",
                        new BsonArray
                                {
                                    "$Shipment.TotalRevenue",
                                    0
                                })),
                        0.0
                    })) },
            { "PreviousGP",
    new BsonDocument("$sum",
    new BsonDocument("$cond",
    new BsonArray
                    {
                        new BsonDocument("$eq",
                        new BsonArray
                            {
                                "$Shipment.Period",
                                "previous"
                            }),
                        new BsonDocument("$toDecimal",
                        new BsonDocument("$ifNull",
                        new BsonArray
                                {
                                    "$Shipment.TotalGP",
                                    0
                                })),
                        0.0
                    })) },
            { "PreviousShipment",
    new BsonDocument("$sum",
    new BsonDocument("$cond",
    new BsonArray
                    {
                        new BsonDocument("$eq",
                        new BsonArray
                            {
                                "$Shipment.Period",
                                "previous"
                            }),
                        1,
                        0
                    })) }
       });

                String key = "CurrentShipment";

                if (controlTowerFilter.DataCategory != null)
                {
                    if (controlTowerFilter.DataCategory.Revenue)
                    {
                        key = "CurrentRevenue";
                    }
                    else if (controlTowerFilter.DataCategory.GrossProfit)
                    {
                        key = "CurrentGP";
                    }
                    else if (controlTowerFilter.DataCategory.Volume)
                    {
                        key = "CurrentVolume";
                    }
                }

                var sortByEvent = new BsonDocument("$sort",
                new BsonDocument(key, -1));


                var groupTop7 = new BsonDocument("$facet",
                new BsonDocument
                    {
            { "overallResults",
    new BsonArray
            {
                new BsonDocument("$group",
                new BsonDocument
                    {
                        { "_id",
                            new BsonDocument
                            {
                                { "Currency", "$_id.Currency" },
                                { "Unit", "$_id.Unit" }
                            }
                        },
                        { "CurrentVolume",
                new BsonDocument("$sum",
                new BsonDocument("$toDecimal",
                new BsonDocument("$ifNull",
                new BsonArray
                                    {
                                        "$CurrentVolume",
                                        0.0
                                    }))) },
                        { "CurrentRevenue",
                new BsonDocument("$sum",
                new BsonDocument("$toDecimal",
                new BsonDocument("$ifNull",
                new BsonArray
                                    {
                                        "$CurrentRevenue",
                                        0.0
                                    }))) },
                        { "CurrentGP",
                new BsonDocument("$sum",
                new BsonDocument("$toDecimal",
                new BsonDocument("$ifNull",
                new BsonArray
                                    {
                                        "$CurrentGP",
                                        0.0
                                    }))) },
                        { "CurrentShipment",
                new BsonDocument("$sum", "$CurrentShipment") },
                        { "PreviousVolume",
                new BsonDocument("$sum",
                new BsonDocument("$toDecimal",
                new BsonDocument("$ifNull",
                new BsonArray
                                    {
                                        "$PreviousVolume",
                                        0.0
                                    }))) },
                        { "PreviousRevenue",
                new BsonDocument("$sum",
                new BsonDocument("$toDecimal",
                new BsonDocument("$ifNull",
                new BsonArray
                                    {
                                        "$PreviousRevenue",
                                        0.0
                                    }))) },
                        { "PreviousGP",
                new BsonDocument("$sum",
                new BsonDocument("$toDecimal",
                new BsonDocument("$ifNull",
                new BsonArray
                                    {
                                        "$PreviousGP",
                                        0.0
                                    }))) },
                        { "PreviousShipment",
                new BsonDocument("$sum", "$PreviousShipment") }
                    })
            } },
            { "topResults",
    new BsonArray
            {
                new BsonDocument("$limit", 7)
            } },
            { "others",
    new BsonArray
            {
                new BsonDocument("$skip", 7),
                 new BsonDocument("$group",
                new BsonDocument
                    {
                        { "_id",
                new BsonDocument("SalesStaff", "Others") },
                        { "CurrentVolume",
                new BsonDocument("$sum",
                new BsonDocument("$toDecimal",
                new BsonDocument("$ifNull",
                new BsonArray
                                    {
                                        "$CurrentVolume",
                                        0.0
                                    }))) },
                        { "CurrentRevenue",
                new BsonDocument("$sum",
                new BsonDocument("$toDecimal",
                new BsonDocument("$ifNull",
                new BsonArray
                                    {
                                        "$CurrentRevenue",
                                        0.0
                                    }))) },
                        { "CurrentGP",
                new BsonDocument("$sum",
                new BsonDocument("$toDecimal",
                new BsonDocument("$ifNull",
                new BsonArray
                                    {
                                        "$CurrentGP",
                                        0.0
                                    }))) },
                        { "CurrentShipment",
                new BsonDocument("$sum", "$CurrentShipment") },
                        { "PreviousVolume",
                new BsonDocument("$sum",
                new BsonDocument("$toDecimal",
                new BsonDocument("$ifNull",
                new BsonArray
                                    {
                                        "$PreviousGP",
                                        0.0
                                    }))) },
                        { "PreviousRevenue",
                new BsonDocument("$sum",
                new BsonDocument("$toDecimal",
                new BsonDocument("$ifNull",
                new BsonArray
                                    {
                                        "$PreviousRevenue",
                                        0.0
                                    }))) },
                        { "PreviousGP",
                new BsonDocument("$sum",
                new BsonDocument("$toDecimal",
                new BsonDocument("$ifNull",
                new BsonArray
                                    {
                                        "$PreviousGP",
                                        0.0
                                    }))) },
                        { "PreviousShipment",
                new BsonDocument("$sum", "$PreviousShipment") }
                    })
            } }
                    });

                var unwindResults = new BsonDocument("$unwind",
                new BsonDocument("path", "$overallResults"));

                var addDifferences = new BsonDocument("$addFields",
                 new BsonDocument
                     {
            { "overallResults.VolumeDifference",
    new BsonDocument("$subtract",
    new BsonArray
                {
                    "$overallResults.CurrentVolume",
                    "$overallResults.PreviousVolume"
                }) },
            { "overallResults.RevenueDifference",
    new BsonDocument("$subtract",
    new BsonArray
                {
                    "$overallResults.CurrentRevenue",
                    "$overallResults.PreviousRevenue"
                }) },
            { "overallResults.GrossProfitDifference",
    new BsonDocument("$subtract",
    new BsonArray
                {
                    "$overallResults.CurrentGP",
                    "$overallResults.PreviousGP"
                }) },
            { "overallResults.ShipmentDifference",
    new BsonDocument("$subtract",
    new BsonArray
                {
                    "$overallResults.CurrentShipment",
                    "$overallResults.PreviousShipment"
                }) }
                     });

                var projectResults = new BsonDocument("$project",
                new BsonDocument
                    {
             { "Currency", "$overallResults._id.Currency" },
            { "UnitVolume", "$overallResults._id.Unit" },
            { "CurrentVolume", "$overallResults.CurrentVolume" },
            { "CurrentRevenue", "$overallResults.CurrentRevenue" },
            { "CurrentGP", "$overallResults.CurrentGP" },
            { "CurrentShipment", "$overallResults.CurrentShipment" },
            { "PreviousVolume", "$overallResults.PreviousVolume" },
            { "PreviousRevenue", "$overallResults.PreviousRevenue" },
            { "PreviousGP", "$overallResults.PreviousGP" },
            { "PreviousShipment", "$overallResults.PreviousShipment" },
            { "VolumeDifference", "$overallResults.VolumeDifference" },
            { "RevenueDifference", "$overallResults.RevenueDifference" },
            { "GrossProfitDifference", "$overallResults.GrossProfitDifference" },
            { "ShipmentDifference", "$overallResults.ShipmentDifference" },
            { "QueryResults",
    new BsonDocument("$map",
    new BsonDocument
                {
                    { "input",
    new BsonDocument("$concatArrays",
    new BsonArray
                        {
                            "$topResults",
                            "$others"
                        }) },
                    { "as", "result" },
                    { "in",
    new BsonDocument
                    {
                        { "_id", "$$result._id.SalesStaff" },
                        { "CurrentVolume", "$$result.CurrentVolume" },
                        { "CurrentRevenue", "$$result.CurrentRevenue" },
                        { "CurrentGP", "$$result.CurrentGP" },
                        { "CurrentShipment", "$$result.CurrentShipment" },
                        { "PreviousVolume", "$$result.PreviousVolume" },
                        { "PreviousRevenue", "$$result.PreviousRevenue" },
                        { "PreviousGP", "$$result.PreviousGP" },
                        { "PreviousShipment", "$$result.PreviousShipment" }
                    } }
                }) }
                    });



                var pipeline = ShipmentPreparationStages(controlTowerFilter, dateType, start, end, countryCode, currencyCode)
                    .Append(groupMetrics)
                    .Append(sortByEvent)
                    .Append(groupTop7)
                    .Append(unwindResults)
                    .Append(addDifferences)
                    .Append(projectResults);

                #endregion
                #region Mapping
                var results = await _universalShipmentCollection.AggregateAsync<BsonDocument>(pipeline.ToArray());

                await results.ForEachAsync(result =>
                {
                    // Extract top-level fields from the BSON document
                    overallSalesDto.Currency = result.GetValue("Currency").ToString();
                    overallSalesDto.UnitVolume = result.GetValue("UnitVolume").ToString();
                    var overallShipment = result.GetValue("CurrentShipment").ToInt32();
                    var overallRevenue = result.GetValue("CurrentRevenue").ToDouble();
                    var overallGP = result.GetValue("CurrentGP").ToDouble();
                    var overallVolume = result.GetValue("CurrentVolume").ToDouble();


                    overallSalesDto.OverallShipment = overallShipment;
                    overallSalesDto.OverallRevenue = overallRevenue;
                    overallSalesDto.OverallGP = overallGP;
                    overallSalesDto.OverallVolume = overallVolume;

                    overallSalesDto.ShipmentDiff = overallSalesDto.OverallShipment - result.GetValue("PreviousShipment").ToDouble();
                    overallSalesDto.RevenueDiff = overallSalesDto.OverallRevenue - result.GetValue("PreviousRevenue").ToDouble();
                    overallSalesDto.GPDiff = overallSalesDto.OverallGP - result.GetValue("PreviousGP").ToDouble();
                    overallSalesDto.VolumeDiff = overallSalesDto.OverallVolume - result.GetValue("PreviousVolume").ToDouble();

                    // Map the single QueryResultDto
                    if (result.Contains("QueryResults") && result["QueryResults"].AsBsonArray.Count > 0)
                    {
                        var queryResult = result["QueryResults"].AsBsonArray;

                        double overallValue = controlTowerFilter.DataCategory switch
                        {
                            { Revenue: true } => overallRevenue,
                            { GrossProfit: true } => overallRevenue,
                            { Volume: true } => overallVolume,
                            _ => overallShipment // Default case
                        };

                        foreach (BsonDocument item in queryResult)
                        {
                            overallSalesDto.QueryResults.Add(new SalesQueryResultDto
                            {
                                Id = item.GetValue("_id", "UNKNOWN").ToString(),
                                Percentage = overallValue == 0
                                    ? 0
                                    : item[key].ToDouble() * 100 / overallValue
                            });
                        }
                    }
                });

                #endregion
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("An error occurred while getting Overall Sales.", ex);
            }
            return overallSalesDto;
        }

        public async Task<OverallSalesDto> GetOverallSalesOrg(
        ControlTowerFilterDto? controlTowerFilter,
        DateType dateType,
        string start,
        string end,
        string countryCode,
        string currencyCode
    )
        {
            DateTime startDate = DateTime.Parse(start);
            DateTime endDate = DateTime.Parse(end).AddDays(1).AddTicks(-1); // Set to end of the day (23:59:59);
            DateTime prevStartDate = startDate.AddYears(-1);
            DateTime prevEndDate = endDate.AddYears(-1);
            OverallSalesDto overallSalesDto = new OverallSalesDto();

            try
            {
                #region Query 


                var groupMetrics = new BsonDocument("$group",
   new BsonDocument
       {
             { "_id",
    new BsonDocument
            {
                { "Currency", "$Shipment.Currency.Code" },
                { "Branch", "$Shipment.Branch.Name" }
            } },
            { "CurrentVolume",
    new BsonDocument("$sum",
    new BsonDocument("$cond",
    new BsonArray
                    {
                        new BsonDocument("$eq",
                        new BsonArray
                            {
                                "$Shipment.Period",
                                "current"
                            }),
                        new BsonDocument("$toDecimal",
                        new BsonDocument("$ifNull",
                        new BsonArray
                                {
                                    "$Shipment.TotalVolume",
                                    0
                                })),
                        0.0
                    })) },
            { "CurrentRevenue",
    new BsonDocument("$sum",
    new BsonDocument("$cond",
    new BsonArray
                    {
                        new BsonDocument("$eq",
                        new BsonArray
                            {
                                "$Shipment.Period",
                                "current"
                            }),
                        new BsonDocument("$toDecimal",
                        new BsonDocument("$ifNull",
                        new BsonArray
                                {
                                    "$Shipment.TotalRevenue",
                                    0
                                })),
                        0.0
                    })) },
            { "CurrentGP",
    new BsonDocument("$sum",
    new BsonDocument("$cond",
    new BsonArray
                    {
                        new BsonDocument("$eq",
                        new BsonArray
                            {
                                "$Shipment.Period",
                                "current"
                            }),
                        new BsonDocument("$toDecimal",
                        new BsonDocument("$ifNull",
                        new BsonArray
                                {
                                    "$Shipment.TotalGP",
                                    0
                                })),
                        0.0
                    })) },
            { "CurrentShipment",
    new BsonDocument("$sum",
    new BsonDocument("$cond",
    new BsonArray
                    {
                        new BsonDocument("$eq",
                        new BsonArray
                            {
                                "$Shipment.Period",
                                "current"
                            }),
                        1,
                        0
                    })) },
            { "PreviousVolume",
    new BsonDocument("$sum",
    new BsonDocument("$cond",
    new BsonArray
                    {
                        new BsonDocument("$eq",
                        new BsonArray
                            {
                                "$Shipment.Period",
                                "previous"
                            }),
                        new BsonDocument("$toDecimal",
                        new BsonDocument("$ifNull",
                        new BsonArray
                                {
                                    "$Shipment.TotalVolume",
                                    0
                                })),
                        0.0
                    })) },
            { "PreviousRevenue",
    new BsonDocument("$sum",
    new BsonDocument("$cond",
    new BsonArray
                    {
                        new BsonDocument("$eq",
                        new BsonArray
                            {
                                "$Shipment.Period",
                                "previous"
                            }),
                        new BsonDocument("$toDecimal",
                        new BsonDocument("$ifNull",
                        new BsonArray
                                {
                                    "$Shipment.TotalRevenue",
                                    0
                                })),
                        0.0
                    })) },
            { "PreviousGP",
    new BsonDocument("$sum",
    new BsonDocument("$cond",
    new BsonArray
                    {
                        new BsonDocument("$eq",
                        new BsonArray
                            {
                                "$Shipment.Period",
                                "previous"
                            }),
                        new BsonDocument("$toDecimal",
                        new BsonDocument("$ifNull",
                        new BsonArray
                                {
                                    "$Shipment.TotalGP",
                                    0
                                })),
                        0.0
                    })) },
            { "PreviousShipment",
    new BsonDocument("$sum",
    new BsonDocument("$cond",
    new BsonArray
                    {
                        new BsonDocument("$eq",
                        new BsonArray
                            {
                                "$Shipment.Period",
                                "previous"
                            }),
                        1,
                        0
                    })) }
       });

                String key = "CurrentShipment";

                if (controlTowerFilter.DataCategory != null)
                {
                    if (controlTowerFilter.DataCategory.Revenue)
                    {
                        key = "CurrentRevenue";
                    }
                    else if (controlTowerFilter.DataCategory.GrossProfit)
                    {
                        key = "CurrentGP";
                    }
                    else if (controlTowerFilter.DataCategory.Volume)
                    {
                        key = "CurrentVolume";
                    }
                }

                var sortByEvent = new BsonDocument("$sort",
                new BsonDocument(key, -1));

                var groupTop7 = new BsonDocument("$facet",
                new BsonDocument
                    {
            { "overallResults",
    new BsonArray
            {
                new BsonDocument("$group",
                new BsonDocument
                    {
                        { "_id", "$_id.Currency" },
                        { "CurrentVolume",
                new BsonDocument("$sum",
                new BsonDocument("$toDecimal",
                new BsonDocument("$ifNull",
                new BsonArray
                                    {
                                        "$CurrentVolume",
                                        0.0
                                    }))) },
                        { "CurrentRevenue",
                new BsonDocument("$sum",
                new BsonDocument("$toDecimal",
                new BsonDocument("$ifNull",
                new BsonArray
                                    {
                                        "$CurrentRevenue",
                                        0.0
                                    }))) },
                        { "CurrentGP",
                new BsonDocument("$sum",
                new BsonDocument("$toDecimal",
                new BsonDocument("$ifNull",
                new BsonArray
                                    {
                                        "$CurrentGP",
                                        0.0
                                    }))) },
                        { "CurrentShipment",
                new BsonDocument("$sum", "$CurrentShipment") },
                        { "PreviousVolume",
                new BsonDocument("$sum",
                new BsonDocument("$toDecimal",
                new BsonDocument("$ifNull",
                new BsonArray
                                    {
                                        "$PreviousVolume",
                                        0.0
                                    }))) },
                        { "PreviousRevenue",
                new BsonDocument("$sum",
                new BsonDocument("$toDecimal",
                new BsonDocument("$ifNull",
                new BsonArray
                                    {
                                        "$PreviousRevenue",
                                        0.0
                                    }))) },
                        { "PreviousGP",
                new BsonDocument("$sum",
                new BsonDocument("$toDecimal",
                new BsonDocument("$ifNull",
                new BsonArray
                                    {
                                        "$PreviousGP",
                                        0.0
                                    }))) },
                        { "PreviousShipment",
                new BsonDocument("$sum", "$PreviousShipment") }
                    })
            } },
            { "topResults",
    new BsonArray
            {
                new BsonDocument("$limit", 7)
            } },
            { "others",
    new BsonArray
            {
                new BsonDocument("$skip", 7),
                  new BsonDocument("$group",
                new BsonDocument
                    {
                        { "_id",
                new BsonDocument("Branch", "Others") },
                        { "CurrentVolume",
                new BsonDocument("$sum",
                new BsonDocument("$toDecimal",
                new BsonDocument("$ifNull",
                new BsonArray
                                    {
                                        "$CurrentVolume",
                                        0.0
                                    }))) },
                        { "CurrentRevenue",
                new BsonDocument("$sum",
                new BsonDocument("$toDecimal",
                new BsonDocument("$ifNull",
                new BsonArray
                                    {
                                        "$CurrentRevenue",
                                        0.0
                                    }))) },
                        { "CurrentGP",
                new BsonDocument("$sum",
                new BsonDocument("$toDecimal",
                new BsonDocument("$ifNull",
                new BsonArray
                                    {
                                        "$CurrentGP",
                                        0.0
                                    }))) },
                        { "CurrentShipment",
                new BsonDocument("$sum", "$CurrentShipment") },
                        { "PreviousVolume",
                new BsonDocument("$sum",
                new BsonDocument("$toDecimal",
                new BsonDocument("$ifNull",
                new BsonArray
                                    {
                                        "$PreviousGP",
                                        0.0
                                    }))) },
                        { "PreviousRevenue",
                new BsonDocument("$sum",
                new BsonDocument("$toDecimal",
                new BsonDocument("$ifNull",
                new BsonArray
                                    {
                                        "$PreviousRevenue",
                                        0.0
                                    }))) },
                        { "PreviousGP",
                new BsonDocument("$sum",
                new BsonDocument("$toDecimal",
                new BsonDocument("$ifNull",
                new BsonArray
                                    {
                                        "$PreviousGP",
                                        0.0
                                    }))) },
                        { "PreviousShipment",
                new BsonDocument("$sum", "$PreviousShipment") }
                    })
            } }
                    });

                var unwindResults = new BsonDocument("$unwind",
                new BsonDocument("path", "$overallResults"));

                var addDifferences = new BsonDocument("$addFields",
                 new BsonDocument
                     {
            { "overallResults.VolumeDifference",
    new BsonDocument("$subtract",
    new BsonArray
                {
                    "$overallResults.CurrentVolume",
                    "$overallResults.PreviousVolume"
                }) },
            { "overallResults.RevenueDifference",
    new BsonDocument("$subtract",
    new BsonArray
                {
                    "$overallResults.CurrentRevenue",
                    "$overallResults.PreviousRevenue"
                }) },
            { "overallResults.GrossProfitDifference",
    new BsonDocument("$subtract",
    new BsonArray
                {
                    "$overallResults.CurrentGP",
                    "$overallResults.PreviousGP"
                }) },
            { "overallResults.ShipmentDifference",
    new BsonDocument("$subtract",
    new BsonArray
                {
                    "$overallResults.CurrentShipment",
                    "$overallResults.PreviousShipment"
                }) }
                     });

                var projectResults = new BsonDocument("$project",
                new BsonDocument
                    {
             { "Currency", "$overallResults._id" },
            { "CurrentVolume", "$overallResults.CurrentVolume" },
            { "CurrentRevenue", "$overallResults.CurrentRevenue" },
            { "CurrentGP", "$overallResults.CurrentGP" },
            { "CurrentShipment", "$overallResults.CurrentShipment" },
            { "PreviousVolume", "$overallResults.PreviousVolume" },
            { "PreviousRevenue", "$overallResults.PreviousRevenue" },
            { "PreviousGP", "$overallResults.PreviousGP" },
            { "PreviousShipment", "$overallResults.PreviousShipment" },
            { "VolumeDifference", "$overallResults.VolumeDifference" },
            { "RevenueDifference", "$overallResults.RevenueDifference" },
            { "GrossProfitDifference", "$overallResults.GrossProfitDifference" },
            { "ShipmentDifference", "$overallResults.ShipmentDifference" },
            { "QueryResults",
    new BsonDocument("$map",
    new BsonDocument
                {
                    { "input",
    new BsonDocument("$concatArrays",
    new BsonArray
                        {
                            "$topResults",
                            "$others"
                        }) },
                    { "as", "result" },
                    { "in",
    new BsonDocument
                    {
                        { "_id", "$$result._id.Branch" },
                        { "CurrentVolume", "$$result.CurrentVolume" },
                        { "CurrentRevenue", "$$result.CurrentRevenue" },
                        { "CurrentGP", "$$result.CurrentGP" },
                        { "CurrentShipment", "$$result.CurrentShipment" },
                        { "PreviousVolume", "$$result.PreviousVolume" },
                        { "PreviousRevenue", "$$result.PreviousRevenue" },
                        { "PreviousGP", "$$result.PreviousGP" },
                        { "PreviousShipment", "$$result.PreviousShipment" }
                    } }
                }) }
                    });

                var pipeline = ShipmentPreparationStages(controlTowerFilter, dateType, start, end, countryCode, currencyCode)
                    .Append(groupMetrics)
                    .Append(sortByEvent)
                    .Append(groupTop7)
                    .Append(unwindResults)
                    .Append(addDifferences)
                    .Append(projectResults);



                #endregion
                #region Mapping
                var results = await _universalShipmentCollection.AggregateAsync<BsonDocument>(pipeline.ToArray());

                await results.ForEachAsync(result =>
                {
                    // Extract top-level fields from the BSON document
                    overallSalesDto.Currency = result.GetValue("Currency").ToString();
                    var overallShipment = result.GetValue("CurrentShipment").ToInt32();
                    var overallRevenue = result.GetValue("CurrentRevenue").ToDouble();
                    var overallGP = result.GetValue("CurrentGP").ToDouble();
                    var overallVolume = result.GetValue("CurrentVolume").ToDouble();


                    overallSalesDto.OverallShipment = overallShipment;
                    overallSalesDto.OverallRevenue = overallRevenue;
                    overallSalesDto.OverallGP = overallGP;

                    overallSalesDto.ShipmentDiff = overallSalesDto.OverallShipment - result.GetValue("PreviousShipment").ToDouble();
                    overallSalesDto.RevenueDiff = overallSalesDto.OverallRevenue - result.GetValue("PreviousRevenue").ToDouble();
                    overallSalesDto.GPDiff = overallSalesDto.OverallGP - result.GetValue("PreviousGP").ToDouble();

                    // Map the single QueryResultDto
                    if (result.Contains("QueryResults") && result["QueryResults"].AsBsonArray.Count > 0)
                    {
                        var queryResult = result["QueryResults"].AsBsonArray;

                        string key = controlTowerFilter.DataCategory != null
                        ? controlTowerFilter.DataCategory.Revenue ? "CurrentRevenue"
                        : controlTowerFilter.DataCategory.GrossProfit ? "CurrentGP"
                        : controlTowerFilter.DataCategory.Volume ? "CurrentVolume"
                        : "CurrentShipment" // Default case for shipment
                        : "CurrentShipment"; // Default if DataCategory is null

                        double overallValue = key switch
                        {
                            "CurrentRevenue" => overallRevenue,
                            "CurrentGP" => overallGP,
                            "CurrentVolume" => overallVolume,
                            _ => overallShipment
                        };

                        foreach (BsonDocument item in queryResult)
                        {
                            overallSalesDto.QueryResults.Add(new SalesQueryResultDto
                            {
                                Id = item.GetValue("_id", "UNKNOWN").ToString(),
                                Percentage = overallValue == 0
                                    ? 0
                                    : item[key].ToDouble() * 100 / overallValue
                            });
                        }
                    }
                });

                #endregion
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("An error occurred while getting Overall Sales.", ex);
            }
            return overallSalesDto;
        }
        #endregion

        public async Task<OverallSalesDto> GetOverallSales(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter, string countryCode, string currencyCode)
        {
            OverallSalesDto data = new OverallSalesDto();

            var result = await Task.WhenAll(
                SalesOverallValue(controlTowerFilter, performanceFilter, countryCode, currencyCode),
                SalesOverallBar(controlTowerFilter, performanceFilter, countryCode, currencyCode)
            );
            var ovrlValue = result[0];
            var ovrlBarValue = result[1];
            data.Currency = ovrlValue.Currency;
            data.OverallShipment = ovrlValue.OverallShipment;
            data.OverallRevenue = ovrlValue.OverallRevenue;
            data.OverallGP = ovrlValue.OverallGP;
            data.OverallVolume = ovrlValue.OverallVolume;
            data.ShipmentDiff = ovrlValue.ShipmentDiff;
            data.RevenueDiff = ovrlValue.RevenueDiff;
            data.GPDiff = ovrlValue.GPDiff;
            data.VolumeDiff = ovrlValue.VolumeDiff;
            data.UnitVolume = ovrlBarValue.UnitVolume;

            if (ovrlBarValue.QueryResults.Count > 0)
            {
                var sizeBar = ovrlBarValue.QueryResults.Count < 6 ? ovrlBarValue.QueryResults.Count : 6;
                var listTop5 = ovrlBarValue.QueryResults.GetRange(0, sizeBar);

                listTop5.ForEach(item =>
                {
                    if (controlTowerFilter.DataCategory.Shipments)
                        item.Percentage = ((Double)item.Shipment / (double)data.OverallShipment) * 100;

                    if (controlTowerFilter.DataCategory.Revenue)
                        item.Percentage = item.Revenue / data.OverallRevenue * 100;

                    if (controlTowerFilter.DataCategory.GrossProfit)
                        item.Percentage = item.Gp / data.OverallRevenue * 100;

                    if (controlTowerFilter.DataCategory.Volume)
                        item.Percentage = item.Volume / data.OverallVolume * 100;
                }
                );

                listTop5.OrderByDescending(x => x.Percentage).ToList();

                if (sizeBar >= 6)
                {
                    var others = ovrlBarValue.QueryResults.Skip(6).ToList();
                    if (controlTowerFilter.DataCategory.Shipments)
                        listTop5.Add(new SalesQueryResultDto
                        {
                            Id = "Others",
                            Shipment = others.Select(x => x.Shipment).Sum(),
                            Percentage = data.OverallShipment > 0 ? ((Double)others.Select(x => x.Shipment).Sum() / (Double)data.OverallShipment) * 100 : 0.0
                        });
                    if (controlTowerFilter.DataCategory.Revenue)
                        listTop5.Add(new SalesQueryResultDto
                        {
                            Id = "Others",
                            Revenue = others.Select(x => x.Revenue).Sum(),
                            Percentage = data.OverallRevenue > 0 ? (others.Select(x => x.Revenue).Sum() / data.OverallRevenue) * 100 : 0.0
                        });
                    if (controlTowerFilter.DataCategory.GrossProfit)
                        listTop5.Add(new SalesQueryResultDto
                        {
                            Id = "Others",
                            Gp = others.Select(x => x.Gp).Sum(),
                            Percentage = data.OverallRevenue > 0 ? (others.Select(x => x.Gp).Sum() / data.OverallRevenue) * 100 : 0.0
                        });
                    if (controlTowerFilter.DataCategory.Volume)
                        listTop5.Add(new SalesQueryResultDto
                        {
                            Id = "Others",
                            Volume = others.Select(x => x.Volume).Sum(),
                            Percentage = data.OverallVolume > 0 ? (others.Select(x => x.Volume).Sum() / data.OverallVolume) * 100 : 0.0
                        });
                }


                data.QueryResults = listTop5;
            }


            return data; // Assuming you want to return the first result, adjust as needed
        }

        private async Task<OverallSalesDto> SalesOverallValue(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter, string countryCode, string currencyCode)
        {
            OverallSalesDto data = new OverallSalesDto();
            ControlTowerParameter parameter = new ControlTowerParameter(controlTowerFilter, performanceFilter, countryCode, currencyCode);
            SalesOverallAggregationQuery query = new SalesOverallAggregationQuery(parameter);
            var results = await _universalShipmentCollection.AggregateAsync<BsonDocument>(query.BuildQuery());
            await results.ForEachAsync(document =>
             {
                 data.Currency = currencyCode;
                 var itemdoc = document.AsBsonDocument;
                 if (itemdoc != null)
                 {
                     var currentDoc = itemdoc.GetValue("Current", null).AsBsonDocument;
                     if (currentDoc != null)
                     {
                         var gp = currentDoc.GetValue("Gp", 0.0).ToDouble();
                         var revenue = currentDoc.GetValue("Revenue", 0.0).ToDouble();
                         var volume = currentDoc.GetValue("Volume", 0.0).ToDouble();
                         var shipment = currentDoc.GetValue("Shipment", 0).ToInt32();
                         data.OverallGP = gp;
                         data.OverallRevenue = revenue;
                         data.OverallVolume = volume;
                         data.OverallShipment = shipment;
                     }

                     var prevDoc = itemdoc.GetValue("Previous", null).AsBsonDocument;
                     if (prevDoc != null)
                     {
                         var gp = prevDoc.GetValue("Gp", 0.0).ToDouble();
                         var revenue = prevDoc.GetValue("Revenue", 0.0).ToDouble();
                         var volume = prevDoc.GetValue("Volume", 0.0).ToDouble();
                         var shipment = prevDoc.GetValue("Shipment", 0).ToInt32();
                         data.RevenueDiff = data.OverallRevenue > 0 ? (data.OverallRevenue - revenue) : 0.0;
                         data.GPDiff = data.OverallGP > 0 ? (data.OverallGP - gp) : 0.0;
                         data.VolumeDiff = data.OverallVolume > 0 ? (data.OverallVolume - volume) : 0.0;
                         data.ShipmentDiff = data.OverallShipment > 0 ? (data.OverallShipment - shipment) : 0;
                     }

                 }
             });

            return data;
        }

        private async Task<OverallSalesDto> SalesOverallBar(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter, string countryCode, string currencyCode)
        {
            OverallSalesDto data = new OverallSalesDto();
            ControlTowerParameter parameter = new ControlTowerParameter(controlTowerFilter, performanceFilter, countryCode, currencyCode);
            SalesOverallBarAggregationQuery query = new SalesOverallBarAggregationQuery(parameter);
            var results = await _universalShipmentCollection.AggregateAsync<BsonDocument>(query.BuildQuery());

            data.QueryResults = new List<SalesQueryResultDto>();

            await results.ForEachAsync(document =>
             {
                 SalesQueryResultDto salesQueryResult = new SalesQueryResultDto();
                 var itemDoc = document.AsBsonDocument;
                 var _id = itemDoc.GetValue("_id", null).AsBsonDocument;
                 var salesStaff = _id.GetValue("SalesStaff", null);
                 if (salesStaff != BsonNull.Value)
                 {
                     var sales = salesStaff.AsBsonDocument;
                     var name = sales.GetValue("Name", "").ToString();
                     salesQueryResult.Id = name;

                 }
                 else { salesQueryResult.Id = "-"; }

                 var unit = _id.GetValue("Unit", "").AsString;

                 var shipment = itemDoc.GetValue("TotalShipment", 0).AsInt32;
                 var revenue = itemDoc.GetValue("TotalRevenue", 0.0).AsDouble;
                 var gp = itemDoc.GetValue("TotalGp", 0.0).AsDouble;
                 var volume = itemDoc.GetValue("TotalVolume", 0.0).AsDouble;

                 salesQueryResult.Shipment = shipment;
                 salesQueryResult.Revenue = revenue;
                 salesQueryResult.Gp = gp;
                 salesQueryResult.Volume = volume;
                 data.UnitVolume = unit;
                 data.QueryResults.Add(salesQueryResult);

             });

            return data;
        }

        #region Get HistoryDev by sales
        public async Task<HistoryDevelopmentDto> GetHistoryDevelopmentBySales(
     ControlTowerFilterDto? controlTowerFilter,
     DateType dateType,
     string salesStaffName,
     string start,
     string end,
     string countryCode,
      string currencyCode
 )
        {
            DateTime startDate = DateTime.Parse(start);
            DateTime endDate = DateTime.Parse(end).AddDays(1).AddTicks(-1); // Set to end of the day (23:59:59);
            DateTime prevStartDate = startDate.AddYears(-1);
            DateTime prevEndDate = endDate.AddYears(-1);
            HistoryDevelopmentDto historyDevelopmentDto = new HistoryDevelopmentDto();

            try
            {

                var addMonthYear = new BsonDocument("$addFields",
   new BsonDocument
       {
            { "Year",
    new BsonDocument("$dateToString",
    new BsonDocument
                {
                    { "format", "%Y" },
                    { "date", "$Shipment.Date" }
                }) },
            { "Month",
    new BsonDocument("$dateToString",
    new BsonDocument
                {
                    { "format", "%m" },
                    { "date", "$Shipment.Date" }
                }) }
       });

                var groupMetrics = new BsonDocument("$group",
                new BsonDocument
                    {
            { "_id",
    new BsonDocument
            {
                { "Year", "$Year" },
                { "Month", "$Month" },
                { "SalesStaff", "$Shipment.SalesStaff.Name" }
            } },
            { "totalCurrentRevenue",
    new BsonDocument("$sum",
    new BsonDocument("$cond",
    new BsonArray
                    {
                        new BsonDocument("$eq",
                        new BsonArray
                            {
                                "$Shipment.Period",
                                "current"
                            }),
                        new BsonDocument("$toDouble",
                        new BsonDocument("$ifNull",
                        new BsonArray
                                {
                                    "$Shipment.TotalRevenue",
                                    0
                                })),
                        0.0
                    })) },
            { "totalCurrentGp",
    new BsonDocument("$sum",
    new BsonDocument("$cond",
    new BsonArray
                    {
                        new BsonDocument("$eq",
                        new BsonArray
                            {
                                "$Shipment.Period",
                                "current"
                            }),
                        new BsonDocument("$toDouble",
                        new BsonDocument("$ifNull",
                        new BsonArray
                                {
                                    "$Shipment.TotalGP",
                                    0
                                })),
                        0.0
                    })) },
            { "totalCurrentVolume",
    new BsonDocument("$sum",
    new BsonDocument("$cond",
    new BsonArray
                    {
                        new BsonDocument("$eq",
                        new BsonArray
                            {
                                "$Shipment.Period",
                                "current"
                            }),
                        new BsonDocument("$toDouble",
                        new BsonDocument("$ifNull",
                        new BsonArray
                                {
                                    "$Shipment.TotalVolume",
                                    0
                                })),
                        0.0
                    })) },
            { "totalCurrentShipment",
    new BsonDocument("$sum",
    new BsonDocument("$cond",
    new BsonArray
                    {
                        new BsonDocument("$eq",
                        new BsonArray
                            {
                                "$Shipment.Period",
                                "current"
                            }),
                        1,
                        0
                    })) },
            { "totalPreviousRevenue",
    new BsonDocument("$sum",
    new BsonDocument("$cond",
    new BsonArray
                    {
                        new BsonDocument("$eq",
                        new BsonArray
                            {
                                "$Shipment.Period",
                                "previous"
                            }),
                        new BsonDocument("$toDouble",
                        new BsonDocument("$ifNull",
                        new BsonArray
                                {
                                    "$Shipment.TotalRevenue",
                                    0
                                })),
                        0.0
                    })) },
            { "totalPreviousGp",
    new BsonDocument("$sum",
    new BsonDocument("$cond",
    new BsonArray
                    {
                        new BsonDocument("$eq",
                        new BsonArray
                            {
                                "$Shipment.Period",
                                "previous"
                            }),
                        new BsonDocument("$toDouble",
                        new BsonDocument("$ifNull",
                        new BsonArray
                                {
                                    "$Shipment.TotalGP",
                                    0
                                })),
                        0.0
                    })) },
            { "totalPreviousVolume",
    new BsonDocument("$sum",
    new BsonDocument("$cond",
    new BsonArray
                    {
                        new BsonDocument("$eq",
                        new BsonArray
                            {
                                "$Shipment.Period",
                                "previous"
                            }),
                        new BsonDocument("$toDouble",
                        new BsonDocument("$ifNull",
                        new BsonArray
                                {
                                    "$Shipment.TotalVolume",
                                    0
                                })),
                        0.0
                    })) },
            { "totalPreviousShipment",
    new BsonDocument("$sum",
    new BsonDocument("$cond",
    new BsonArray
                    {
                        new BsonDocument("$eq",
                        new BsonArray
                            {
                                "$Shipment.Period",
                                "previous"
                            }),
                        1,
                        0
                    })) }
                    });

                var groupMonthYear = new BsonDocument("$group",
                 new BsonDocument
                     {
            { "_id",
    new BsonDocument("SalesStaff", "$_id.SalesStaff") },
            { "Data",
    new BsonDocument("$push",
    new BsonDocument
                {
                    { "Year", "$_id.Year" },
                    { "Month", "$_id.Month" },
                    { "Current",
    new BsonDocument
                    {
                        { "Revenue", "$totalCurrentRevenue" },
                        { "Gp", "$totalCurrentGp" },
                        { "Weight", "$totalCurrentWeight" },
                        { "Volume", "$totalCurrentVolume" },
                        { "Shipment", "$totalCurrentShipment" }
                    } },
                    { "Previous",
    new BsonDocument
                    {
                        { "Revenue", "$totalPreviousRevenue" },
                        { "Gp", "$totalPreviousGp" },
                        { "Weight", "$totalPreviousWeight" },
                        { "Volume", "$totalPreviousVolume" },
                        { "Shipment", "$totalPreviousShipment" }
                    } }
                }) }
                     });

                var finalResults = new BsonDocument("$project",
                 new BsonDocument
                     {
            { "_id",
    new BsonDocument
            {
                { "SalesStaff", "$_id.SalesStaff" },
                { "avgCurrentRevenue",
    new BsonDocument("$avg", "$Data.Current.Revenue") },
                { "avgCurrentGp",
    new BsonDocument("$avg", "$Data.Current.Gp") },
                { "avgCurrentShipment",
    new BsonDocument("$avg", "$Data.Current.Shipment") },
                { "avgCurrentWeight",
    new BsonDocument("$avg", "$Data.Current.Weight") },
                { "avgCurrentVolume",
    new BsonDocument("$avg", "$Data.Current.Volume") },
                { "avgPreviousRevenue",
    new BsonDocument("$avg", "$Data.Previous.Revenue") },
                { "avgPreviousGp",
    new BsonDocument("$avg", "$Data.Previous.Gp") },
                { "avgPreviousShipment",
    new BsonDocument("$avg", "$Data.Previous.Shipment") },
                { "avgPreviousWeight",
    new BsonDocument("$avg", "$Data.Previous.Weight") },
                { "avgPreviousVolume",
    new BsonDocument("$avg", "$Data.Previous.Volume") }
            } },
            { "Data", "$Data" }
                     });

                var matchName = new BsonDocument("$match",
                     new BsonDocument("_id.SalesStaff", salesStaffName?.ToLower() == "unknown" ? BsonNull.Value : salesStaffName));

                var pipeline = ShipmentPreparationStages(controlTowerFilter, dateType, start, end, countryCode, currencyCode)
                    .Append(addMonthYear)
                    .Append(groupMetrics)
                    .Append(groupMonthYear)
                    .Append(finalResults)
                    .Append(matchName);

                var results = await _universalShipmentCollection.AggregateAsync<BsonDocument>(pipeline.ToArray());

                await results.ForEachAsync(result =>
                {
                    var id = result.GetValue("_id", null);
                    var data = result.GetValue("Data", null);
                    ItemID itemID = new ItemID();
                    var listItemData = new List<ItemData>();

                    if (id != null)
                    {
                        var item = id.AsBsonDocument;
                        string name = item.GetValue("SalesStaff", "UNKNOWN") is MongoDB.Bson.BsonString bsonStr ? bsonStr.AsString : "UNKNOWN";
                        double avgCurrentRevenue = item.GetValue("avgCurrentRevenue", 0.0).AsDouble;
                        double avgCurrentGp = item.GetValue("avgCurrentGp", 0.0).AsDouble;
                        double avgCurrentShipment = item.GetValue("avgCurrentShipment", 0.0).AsDouble;
                        double avgCurrentVolume = item.GetValue("avgCurrentVolume", 0.0).AsDouble;

                        itemID.Name = name;
                        itemID.AvgCurrentGp = avgCurrentGp;
                        itemID.AvgCurrentRevenue = avgCurrentRevenue;
                        itemID.AvgCurrentShipment = avgCurrentShipment;
                        itemID.AvgCurrentVolume = avgCurrentVolume;
                        itemID.AvgGpDiff = avgCurrentGp - item.GetValue("avgPreviousGp", 0.0).AsDouble;
                        itemID.AvgRevenueDiff = avgCurrentRevenue - item.GetValue("avgPreviousRevenue", 0.0).AsDouble;
                        itemID.AvgShipmentDiff = avgCurrentShipment - item.GetValue("avgPreviousShipment", 0.0).AsDouble;
                        itemID.AvgVolumeDiff = avgCurrentVolume - item.GetValue("avgPreviousVolume", 0.0).AsDouble;

                    }

                    if (data != null)
                    {
                        var items = data.AsBsonArray;
                        foreach (var item in items)
                        {
                            ItemData itemData = new ItemData();

                            var element = item.AsBsonDocument;
                            var year = element.GetValue("Year", string.Empty).AsString;
                            var month = element.GetValue("Month", string.Empty).AsString;
                            var currentDoc = element.GetValue("Current", null);
                            var prevDoc = element.GetValue("Previous", null);

                            itemData.Year = year;
                            itemData.Month = month;

                            if (currentDoc != null)
                            {
                                var currentItem = currentDoc.AsBsonDocument;
                                var revenue = currentItem.GetValue("Revenue", 0.0).AsDouble;
                                var gp = currentItem.GetValue("Gp", 0.0).AsDouble;
                                var volume = currentItem.GetValue("Volume", 0.0).AsDouble;
                                var shipment = currentItem.GetValue("Shipment", 0.0).AsInt32;
                                var current = new ItemPeriod(shipment, revenue, volume, gp);
                                itemData.Current = current;
                            }

                            if (prevDoc != null)
                            {
                                var prevItem = prevDoc.AsBsonDocument;
                                var prevRevenue = prevItem.GetValue("Revenue", 0.0).AsDouble;
                                var prevGp = prevItem.GetValue("Gp", 0.0).AsDouble;
                                var prevVolume = prevItem.GetValue("Volume", 0.0).AsDouble;
                                var prevShipment = prevItem.GetValue("Shipment", 0.0).AsInt32;
                                var previous = new ItemPeriod(prevShipment, prevRevenue, prevVolume, prevGp);
                                itemData.Previous = previous;
                            }

                            listItemData.Add(itemData);
                        }
                    }

                    historyDevelopmentDto.ItemId = itemID;
                    historyDevelopmentDto.Data = listItemData;
                });
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("An error occurred while counting History Development by Sales.", ex);
            }
            return historyDevelopmentDto;
        }

        public async Task<HistoryDevelopmentDto> GetHistoryDevelopmentBySalesOrg(
 ControlTowerFilterDto? controlTowerFilter,
 DateType dateType,
 string salesOrgName,
 string start,
 string end,
 string countryCode,
 string currencyCode
)
        {
            DateTime startDate = DateTime.Parse(start);
            DateTime endDate = DateTime.Parse(end).AddDays(1).AddTicks(-1); // Set to end of the day (23:59:59);
            DateTime prevStartDate = startDate.AddYears(-1);
            DateTime prevEndDate = endDate.AddYears(-1);
            HistoryDevelopmentDto historyDevelopmentDto = new HistoryDevelopmentDto();

            try
            {

                var addMonthYear = new BsonDocument("$addFields",
   new BsonDocument
       {
            { "Year",
    new BsonDocument("$dateToString",
    new BsonDocument
                {
                    { "format", "%Y" },
                    { "date", "$Shipment.Date" }
                }) },
            { "Month",
    new BsonDocument("$dateToString",
    new BsonDocument
                {
                    { "format", "%m" },
                    { "date", "$Shipment.Date" }
                }) }
       });

                var groupMetrics = new BsonDocument("$group",
                new BsonDocument
                    {
            { "_id",
    new BsonDocument
            {
                { "Year", "$Year" },
                { "Month", "$Month" },
                { "Branch", "$Shipment.Branch.Name" }
            } },
            { "totalCurrentRevenue",
    new BsonDocument("$sum",
    new BsonDocument("$cond",
    new BsonArray
                    {
                        new BsonDocument("$eq",
                        new BsonArray
                            {
                                "$Shipment.Period",
                                "current"
                            }),
                        new BsonDocument("$toDouble",
                        new BsonDocument("$ifNull",
                        new BsonArray
                                {
                                    "$Shipment.TotalRevenue",
                                    0
                                })),
                        0.0
                    })) },
            { "totalCurrentGp",
    new BsonDocument("$sum",
    new BsonDocument("$cond",
    new BsonArray
                    {
                        new BsonDocument("$eq",
                        new BsonArray
                            {
                                "$Shipment.Period",
                                "current"
                            }),
                        new BsonDocument("$toDouble",
                        new BsonDocument("$ifNull",
                        new BsonArray
                                {
                                    "$Shipment.TotalGP",
                                    0
                                })),
                        0.0
                    })) },
            { "totalCurrentVolume",
    new BsonDocument("$sum",
    new BsonDocument("$cond",
    new BsonArray
                    {
                        new BsonDocument("$eq",
                        new BsonArray
                            {
                                "$Shipment.Period",
                                "current"
                            }),
                        new BsonDocument("$toDouble",
                        new BsonDocument("$ifNull",
                        new BsonArray
                                {
                                    "$Shipment.TotalVolume",
                                    0
                                })),
                        0.0
                    })) },
            { "totalCurrentShipment",
    new BsonDocument("$sum",
    new BsonDocument("$cond",
    new BsonArray
                    {
                        new BsonDocument("$eq",
                        new BsonArray
                            {
                                "$Shipment.Period",
                                "current"
                            }),
                        1,
                        0
                    })) },
            { "totalPreviousRevenue",
    new BsonDocument("$sum",
    new BsonDocument("$cond",
    new BsonArray
                    {
                        new BsonDocument("$eq",
                        new BsonArray
                            {
                                "$Shipment.Period",
                                "previous"
                            }),
                        new BsonDocument("$toDouble",
                        new BsonDocument("$ifNull",
                        new BsonArray
                                {
                                    "$Shipment.TotalRevenue",
                                    0
                                })),
                        0.0
                    })) },
            { "totalPreviousGp",
    new BsonDocument("$sum",
    new BsonDocument("$cond",
    new BsonArray
                    {
                        new BsonDocument("$eq",
                        new BsonArray
                            {
                                "$Shipment.Period",
                                "previous"
                            }),
                        new BsonDocument("$toDouble",
                        new BsonDocument("$ifNull",
                        new BsonArray
                                {
                                    "$Shipment.TotalGP",
                                    0
                                })),
                        0.0
                    })) },
            { "totalPreviousVolume",
    new BsonDocument("$sum",
    new BsonDocument("$cond",
    new BsonArray
                    {
                        new BsonDocument("$eq",
                        new BsonArray
                            {
                                "$Shipment.Period",
                                "previous"
                            }),
                        new BsonDocument("$toDouble",
                        new BsonDocument("$ifNull",
                        new BsonArray
                                {
                                    "$Shipment.TotalVolume",
                                    0
                                })),
                        0.0
                    })) },
            { "totalPreviousShipment",
    new BsonDocument("$sum",
    new BsonDocument("$cond",
    new BsonArray
                    {
                        new BsonDocument("$eq",
                        new BsonArray
                            {
                                "$Shipment.Period",
                                "previous"
                            }),
                        1,
                        0
                    })) }
                    });

                var groupMonthYear = new BsonDocument("$group",
                 new BsonDocument
                     {
            { "_id",
    new BsonDocument("Branch", "$_id.Branch") },
            { "Data",
    new BsonDocument("$push",
    new BsonDocument
                {
                    { "Year", "$_id.Year" },
                    { "Month", "$_id.Month" },
                    { "Current",
    new BsonDocument
                    {
                        { "Revenue", "$totalCurrentRevenue" },
                        { "Gp", "$totalCurrentGp" },
                        { "Weight", "$totalCurrentWeight" },
                        { "Volume", "$totalCurrentVolume" },
                        { "Shipment", "$totalCurrentShipment" }
                    } },
                    { "Previous",
    new BsonDocument
                    {
                        { "Revenue", "$totalPreviousRevenue" },
                        { "Gp", "$totalPreviousGp" },
                        { "Weight", "$totalPreviousWeight" },
                        { "Volume", "$totalPreviousVolume" },
                        { "Shipment", "$totalPreviousShipment" }
                    } }
                }) }
                     });

                var finalResults = new BsonDocument("$project",
                 new BsonDocument
                     {
            { "_id",
    new BsonDocument
            {
                { "Branch", "$_id.Branch" },
                { "avgCurrentRevenue",
    new BsonDocument("$avg", "$Data.Current.Revenue") },
                { "avgCurrentGp",
    new BsonDocument("$avg", "$Data.Current.Gp") },
                { "avgCurrentShipment",
    new BsonDocument("$avg", "$Data.Current.Shipment") },
                { "avgCurrentWeight",
    new BsonDocument("$avg", "$Data.Current.Weight") },
                { "avgCurrentVolume",
    new BsonDocument("$avg", "$Data.Current.Volume") },
                { "avgPreviousRevenue",
    new BsonDocument("$avg", "$Data.Previous.Revenue") },
                { "avgPreviousGp",
    new BsonDocument("$avg", "$Data.Previous.Gp") },
                { "avgPreviousShipment",
    new BsonDocument("$avg", "$Data.Previous.Shipment") },
                { "avgPreviousWeight",
    new BsonDocument("$avg", "$Data.Previous.Weight") },
                { "avgPreviousVolume",
    new BsonDocument("$avg", "$Data.Previous.Volume") }
            } },
            { "Data", "$Data" }
                     });

                var matchName = new BsonDocument("$match",
                 new BsonDocument("_id.Branch", salesOrgName));

                var pipeline = ShipmentPreparationStages(controlTowerFilter, dateType, start, end, countryCode, currencyCode)
                    .Append(addMonthYear)
                    .Append(groupMetrics)
                    .Append(groupMonthYear)
                    .Append(finalResults)
                    .Append(matchName);

                var results = await _universalShipmentCollection.AggregateAsync<BsonDocument>(pipeline.ToArray());

                await results.ForEachAsync(result =>
                {
                    var id = result.GetValue("_id", null);
                    var data = result.GetValue("Data", null);
                    ItemID itemID = new ItemID();
                    var listItemData = new List<ItemData>();

                    if (id != null)
                    {
                        var item = id.AsBsonDocument;
                        string name = item.GetValue("Branch", string.Empty).AsString;
                        double avgCurrentRevenue = item.GetValue("avgCurrentRevenue", 0.0).AsDouble;
                        double avgCurrentGp = item.GetValue("avgCurrentGp", 0.0).AsDouble;
                        double avgCurrentShipment = item.GetValue("avgCurrentShipment", 0.0).AsDouble;
                        double avgCurrentVolume = item.GetValue("avgCurrentVolume", 0.0).AsDouble;

                        itemID.Name = name;
                        itemID.AvgCurrentGp = avgCurrentGp;
                        itemID.AvgCurrentRevenue = avgCurrentRevenue;
                        itemID.AvgCurrentShipment = avgCurrentShipment;
                        itemID.AvgCurrentVolume = avgCurrentVolume;
                        itemID.AvgGpDiff = avgCurrentGp - item.GetValue("avgPreviousGp", 0.0).AsDouble;
                        itemID.AvgRevenueDiff = avgCurrentRevenue - item.GetValue("avgPreviousRevenue", 0.0).AsDouble;
                        itemID.AvgShipmentDiff = avgCurrentShipment - item.GetValue("avgPreviousShipment", 0.0).AsDouble;
                        itemID.AvgVolumeDiff = avgCurrentVolume - item.GetValue("avgPreviousVolume", 0.0).AsDouble;

                    }

                    if (data != null)
                    {
                        var items = data.AsBsonArray;
                        foreach (var item in items)
                        {
                            ItemData itemData = new ItemData();

                            var element = item.AsBsonDocument;
                            var year = element.GetValue("Year", string.Empty).AsString;
                            var month = element.GetValue("Month", string.Empty).AsString;
                            var currentDoc = element.GetValue("Current", null);
                            var prevDoc = element.GetValue("Previous", null);

                            itemData.Year = year;
                            itemData.Month = month;

                            if (currentDoc != null)
                            {
                                var currentItem = currentDoc.AsBsonDocument;
                                var revenue = currentItem.GetValue("Revenue", 0.0).AsDouble;
                                var gp = currentItem.GetValue("Gp", 0.0).AsDouble;
                                var volume = currentItem.GetValue("Volume", 0.0).AsDouble;
                                var shipment = currentItem.GetValue("Shipment", 0.0).AsInt32;
                                var current = new ItemPeriod(shipment, revenue, volume, gp);
                                itemData.Current = current;
                            }

                            if (prevDoc != null)
                            {
                                var prevItem = prevDoc.AsBsonDocument;
                                var prevRevenue = prevItem.GetValue("Revenue", 0.0).AsDouble;
                                var prevGp = prevItem.GetValue("Gp", 0.0).AsDouble;
                                var prevVolume = prevItem.GetValue("Volume", 0.0).AsDouble;
                                var prevShipment = prevItem.GetValue("Shipment", 0.0).AsInt32;
                                var previous = new ItemPeriod(prevShipment, prevRevenue, prevVolume, prevGp);
                                itemData.Previous = previous;
                            }

                            listItemData.Add(itemData);
                        }
                    }

                    historyDevelopmentDto.ItemId = itemID;
                    historyDevelopmentDto.Data = listItemData;
                });
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("An error occurred while counting History Development by Sales by Org.", ex);
            }
            return historyDevelopmentDto;
        }
        #endregion



        #region History Split

        private BsonDocument[] StaffOrgHistorySplitAggregationFilter(Type type, String filterValue, String loginCode)
        {
            String groupByKey;

            switch (type)
            {
                case Type.Staff:
                    groupByKey = "Shipment.SalesStaff.Name";
                    break;
                default:
                    groupByKey = "Shipment.Branch.Name";
                    break;
            }

            // Stage 9
            var filterValidCases = new BsonDocument(
                "$match",
                new BsonDocument
                {
                    { groupByKey, filterValue?.ToLower() == "unknown" ? BsonNull.Value : filterValue },
                }
            );

            // Stage 10
            var addAgent = new BsonDocument(
                "$addFields",
                new BsonDocument
                {
                {
                    "LocalAgent",
                    new BsonDocument(
                        "$switch",
                        new BsonDocument
                        {
                            {
                                "branches",
                                new BsonArray
                                {
                                    new BsonDocument
                                    {
                                        {
                                            "case",
                                            new BsonDocument(
                                                "$and",
                                                new BsonArray
                                                {
                                                    new BsonDocument(
                                                        "$or",
                                                        new BsonArray
                                                        {
                                                            new BsonDocument(
                                                                "$eq",
                                                                new BsonArray
                                                                {
                                                                    "$Case.Type",
                                                                    "EXP",
                                                                }
                                                            ),
                                                            new BsonDocument(
                                                                "$eq",
                                                                new BsonArray
                                                                {
                                                                    "$Case.Type",
                                                                    "CROSS",
                                                                }
                                                            ),
                                                            new BsonDocument(
                                                                "$eq",
                                                                new BsonArray
                                                                {
                                                                    "$Case.Type",
                                                                    "DOMESTIC",
                                                                }
                                                            ),
                                                        }
                                                    ),
                                                    new BsonDocument(
                                                        "$eq",
                                                        new BsonArray
                                                        {
                                                            new BsonDocument(
                                                                "$ifNull",
                                                                new BsonArray
                                                                {
                                                                    "$Shipment.ControllingAgent.Country.Code",
                                                                    new BsonDocument(
                                                                        "$ifNull",
                                                                        new BsonArray
                                                                        {
                                                                            "$Shipment.SendersLocalClient.Country.Code",
                                                                            "$Shipment.ConsignorDocumentaryAddress.Country.Code",
                                                                        }
                                                                    ),
                                                                }
                                                            ),
                                                            loginCode,
                                                        }
                                                    ),
                                                }
                                            )
                                        },
                                        { "then", true },
                                    },
                                    new BsonDocument
                                    {
                                        {
                                            "case",
                                            new BsonDocument(
                                                "$and",
                                                new BsonArray
                                                {
                                                    new BsonDocument(
                                                        "$eq",
                                                        new BsonArray { "$Case.Type", "IMP" }
                                                    ),
                                                    new BsonDocument(
                                                        "$eq",
                                                        new BsonArray
                                                        {
                                                            new BsonDocument(
                                                                "$ifNull",
                                                                new BsonArray
                                                                {
                                                                    "$Shipment.ControllingAgent.Country.Code",
                                                                    new BsonDocument(
                                                                        "$ifNull",
                                                                        new BsonArray
                                                                        {
                                                                            "$Shipment.SendersLocalClient.Country.Code",
                                                                            "$Shipment.ConsigneeDocumentaryAddress.Country.Code",
                                                                        }
                                                                    ),
                                                                }
                                                            ),
                                                            loginCode,
                                                        }
                                                    ),
                                                }
                                            )
                                        },
                                        { "then", true },
                                    },
                                }
                            },
                            { "default", false },
                        }
                    )
                },
                {
                    "Nomination",
                    new BsonDocument(
                        "$switch",
                        new BsonDocument
                        {
                            {
                                "branches",
                                new BsonArray
                                {
                                    new BsonDocument
                                    {
                                        {
                                            "case",
                                            new BsonDocument(
                                                "$and",
                                                new BsonArray
                                                {
                                                    new BsonDocument(
                                                        "$or",
                                                        new BsonArray
                                                        {
                                                            new BsonDocument(
                                                                "$eq",
                                                                new BsonArray
                                                                {
                                                                    "$Case.Type",
                                                                    "EXP",
                                                                }
                                                            ),
                                                            new BsonDocument(
                                                                "$eq",
                                                                new BsonArray
                                                                {
                                                                    "$Case.Type",
                                                                    "CROSS",
                                                                }
                                                            ),
                                                            new BsonDocument(
                                                                "$eq",
                                                                new BsonArray
                                                                {
                                                                    "$Case.Type",
                                                                    "DOMESTIC",
                                                                }
                                                            ),
                                                        }
                                                    ),
                                                    new BsonDocument(
                                                        "$ne",
                                                        new BsonArray
                                                        {
                                                            new BsonDocument(
                                                                "$ifNull",
                                                                new BsonArray
                                                                {
                                                                    "$Shipment.ControllingAgent.Country.Code",
                                                                    new BsonDocument(
                                                                        "$ifNull",
                                                                        new BsonArray
                                                                        {
                                                                            "$Shipment.SendersLocalClient.Country.Code",
                                                                            "$Shipment.ConsigneeDocumentaryAddress.Country.Code",
                                                                        }
                                                                    ),
                                                                }
                                                            ),
                                                            loginCode,
                                                        }
                                                    ),
                                                }
                                            )
                                        },
                                        { "then", true },
                                    },
                                    new BsonDocument
                                    {
                                        {
                                            "case",
                                            new BsonDocument(
                                                "$and",
                                                new BsonArray
                                                {
                                                    new BsonDocument(
                                                        "$eq",
                                                        new BsonArray { "$Case.Type", "IMP" }
                                                    ),
                                                    new BsonDocument(
                                                        "$ne",
                                                        new BsonArray
                                                        {
                                                            new BsonDocument(
                                                                "$ifNull",
                                                                new BsonArray
                                                                {
                                                                    "$Shipment.ControllingAgent.Country.Code",
                                                                    new BsonDocument(
                                                                        "$ifNull",
                                                                        new BsonArray
                                                                        {
                                                                            "$Shipment.SendersLocalClient.Country.Code",
                                                                            "$Shipment.ConsignorDocumentaryAddress.Country.Code",
                                                                        }
                                                                    ),
                                                                }
                                                            ),
                                                            loginCode,
                                                        }
                                                    ),
                                                }
                                            )
                                        },
                                        { "then", true },
                                    },
                                }
                            },
                            { "default", false },
                        }
                    )
                },
                }
            );

            // Stage 11
            var facetByAgent = new BsonDocument(
                "$facet",
                new BsonDocument
                {
                {
                    "Nomination",
                    new BsonArray
                    {
                        new BsonDocument("$match", new BsonDocument("Nomination", true)),
                        new BsonDocument(
                            "$group",
                            new BsonDocument
                            {
                                { "_id", BsonNull.Value },
                                {
                                    "CurrentVolume",
                                    new BsonDocument(
                                        "$sum",
                                        new BsonDocument(
                                            "$cond",
                                            new BsonArray
                                            {
                                                new BsonDocument(
                                                    "$eq",
                                                    new BsonArray { "$Shipment.Period", "current" }
                                                ),
                                                new BsonDocument(
                                                    "$toDecimal",
                                                    new BsonDocument(
                                                        "$ifNull",
                                                        new BsonArray { "$Shipment.TotalVolume", 0 }
                                                    )
                                                ),
                                                0,
                                            }
                                        )
                                    )
                                },
                                {
                                    "CurrentRevenue",
                                    new BsonDocument(
                                        "$sum",
                                        new BsonDocument(
                                            "$cond",
                                            new BsonArray
                                            {
                                                new BsonDocument(
                                                    "$eq",
                                                    new BsonArray { "$Shipment.Period", "current" }
                                                ),
                                                new BsonDocument(
                                                    "$toDecimal",
                                                    new BsonDocument(
                                                        "$ifNull",
                                                        new BsonArray
                                                        {
                                                            "$Shipment.TotalRevenue",
                                                            0,
                                                        }
                                                    )
                                                ),
                                                0,
                                            }
                                        )
                                    )
                                },
                                {
                                    "CurrentGP",
                                    new BsonDocument(
                                        "$sum",
                                        new BsonDocument(
                                            "$cond",
                                            new BsonArray
                                            {
                                                new BsonDocument(
                                                    "$eq",
                                                    new BsonArray { "$Shipment.Period", "current" }
                                                ),
                                                new BsonDocument(
                                                    "$toDecimal",
                                                    new BsonDocument(
                                                        "$ifNull",
                                                        new BsonArray { "$Shipment.TotalGP", 0 }
                                                    )
                                                ),
                                                0,
                                            }
                                        )
                                    )
                                },
                                {
                                    "CurrentShipment",
                                    new BsonDocument(
                                        "$sum",
                                        new BsonDocument(
                                            "$cond",
                                            new BsonArray
                                            {
                                                new BsonDocument(
                                                    "$eq",
                                                    new BsonArray { "$Shipment.Period", "current" }
                                                ),
                                                1,
                                                0,
                                            }
                                        )
                                    )
                                },
                                {
                                    "PreviousVolume",
                                    new BsonDocument(
                                        "$sum",
                                        new BsonDocument(
                                            "$cond",
                                            new BsonArray
                                            {
                                                new BsonDocument(
                                                    "$eq",
                                                    new BsonArray { "$Shipment.Period", "previous" }
                                                ),
                                                new BsonDocument(
                                                    "$toDecimal",
                                                    new BsonDocument(
                                                        "$ifNull",
                                                        new BsonArray { "$Shipment.TotalVolume", 0 }
                                                    )
                                                ),
                                                0,
                                            }
                                        )
                                    )
                                },
                                {
                                    "PreviousRevenue",
                                    new BsonDocument(
                                        "$sum",
                                        new BsonDocument(
                                            "$cond",
                                            new BsonArray
                                            {
                                                new BsonDocument(
                                                    "$eq",
                                                    new BsonArray { "$Shipment.Period", "previous" }
                                                ),
                                                new BsonDocument(
                                                    "$toDecimal",
                                                    new BsonDocument(
                                                        "$ifNull",
                                                        new BsonArray
                                                        {
                                                            "$Shipment.TotalRevenue",
                                                            0,
                                                        }
                                                    )
                                                ),
                                                0,
                                            }
                                        )
                                    )
                                },
                                {
                                    "PreviousGP",
                                    new BsonDocument(
                                        "$sum",
                                        new BsonDocument(
                                            "$cond",
                                            new BsonArray
                                            {
                                                new BsonDocument(
                                                    "$eq",
                                                    new BsonArray { "$Shipment.Period", "previous" }
                                                ),
                                                new BsonDocument(
                                                    "$toDecimal",
                                                    new BsonDocument(
                                                        "$ifNull",
                                                        new BsonArray { "$Shipment.TotalGP", 0 }
                                                    )
                                                ),
                                                0,
                                            }
                                        )
                                    )
                                },
                                {
                                    "PreviousShipment",
                                    new BsonDocument(
                                        "$sum",
                                        new BsonDocument(
                                            "$cond",
                                            new BsonArray
                                            {
                                                new BsonDocument(
                                                    "$eq",
                                                    new BsonArray { "$Shipment.Period", "previous" }
                                                ),
                                                1,
                                                0,
                                            }
                                        )
                                    )
                                },
                            }
                        ),
                    }
                },
                {
                    "LocalAgent",
                    new BsonArray
                    {
                        new BsonDocument("$match", new BsonDocument("LocalAgent", true)),
                        new BsonDocument(
                            "$group",
                            new BsonDocument
                            {
                                { "_id", BsonNull.Value },
                                {
                                    "CurrentVolume",
                                    new BsonDocument(
                                        "$sum",
                                        new BsonDocument(
                                            "$cond",
                                            new BsonArray
                                            {
                                                new BsonDocument(
                                                    "$eq",
                                                    new BsonArray { "$Shipment.Period", "current" }
                                                ),
                                                new BsonDocument(
                                                    "$toDecimal",
                                                    new BsonDocument(
                                                        "$ifNull",
                                                        new BsonArray { "$Shipment.TotalVolume", 0 }
                                                    )
                                                ),
                                                0,
                                            }
                                        )
                                    )
                                },
                                {
                                    "CurrentRevenue",
                                    new BsonDocument(
                                        "$sum",
                                        new BsonDocument(
                                            "$cond",
                                            new BsonArray
                                            {
                                                new BsonDocument(
                                                    "$eq",
                                                    new BsonArray { "$Shipment.Period", "current" }
                                                ),
                                                new BsonDocument(
                                                    "$toDecimal",
                                                    new BsonDocument(
                                                        "$ifNull",
                                                        new BsonArray
                                                        {
                                                            "$Shipment.TotalRevenue",
                                                            0,
                                                        }
                                                    )
                                                ),
                                                0,
                                            }
                                        )
                                    )
                                },
                                {
                                    "CurrentGP",
                                    new BsonDocument(
                                        "$sum",
                                        new BsonDocument(
                                            "$cond",
                                            new BsonArray
                                            {
                                                new BsonDocument(
                                                    "$eq",
                                                    new BsonArray { "$Shipment.Period", "current" }
                                                ),
                                                new BsonDocument(
                                                    "$toDecimal",
                                                    new BsonDocument(
                                                        "$ifNull",
                                                        new BsonArray { "$Shipment.TotalGP", 0 }
                                                    )
                                                ),
                                                0,
                                            }
                                        )
                                    )
                                },
                                {
                                    "CurrentShipment",
                                    new BsonDocument(
                                        "$sum",
                                        new BsonDocument(
                                            "$cond",
                                            new BsonArray
                                            {
                                                new BsonDocument(
                                                    "$eq",
                                                    new BsonArray { "$Shipment.Period", "current" }
                                                ),
                                                1,
                                                0,
                                            }
                                        )
                                    )
                                },
                                {
                                    "PreviousVolume",
                                    new BsonDocument(
                                        "$sum",
                                        new BsonDocument(
                                            "$cond",
                                            new BsonArray
                                            {
                                                new BsonDocument(
                                                    "$eq",
                                                    new BsonArray { "$Shipment.Period", "previous" }
                                                ),
                                                new BsonDocument(
                                                    "$toDecimal",
                                                    new BsonDocument(
                                                        "$ifNull",
                                                        new BsonArray { "$Shipment.TotalVolume", 0 }
                                                    )
                                                ),
                                                0,
                                            }
                                        )
                                    )
                                },
                                {
                                    "PreviousRevenue",
                                    new BsonDocument(
                                        "$sum",
                                        new BsonDocument(
                                            "$cond",
                                            new BsonArray
                                            {
                                                new BsonDocument(
                                                    "$eq",
                                                    new BsonArray { "$Shipment.Period", "previous" }
                                                ),
                                                new BsonDocument(
                                                    "$toDecimal",
                                                    new BsonDocument(
                                                        "$ifNull",
                                                        new BsonArray
                                                        {
                                                            "$Shipment.TotalRevenue",
                                                            0,
                                                        }
                                                    )
                                                ),
                                                0,
                                            }
                                        )
                                    )
                                },
                                {
                                    "PreviousGP",
                                    new BsonDocument(
                                        "$sum",
                                        new BsonDocument(
                                            "$cond",
                                            new BsonArray
                                            {
                                                new BsonDocument(
                                                    "$eq",
                                                    new BsonArray { "$Shipment.Period", "previous" }
                                                ),
                                                new BsonDocument(
                                                    "$toDecimal",
                                                    new BsonDocument(
                                                        "$ifNull",
                                                        new BsonArray { "$Shipment.TotalGP", 0 }
                                                    )
                                                ),
                                                0,
                                            }
                                        )
                                    )
                                },
                                {
                                    "PreviousShipment",
                                    new BsonDocument(
                                        "$sum",
                                        new BsonDocument(
                                            "$cond",
                                            new BsonArray
                                            {
                                                new BsonDocument(
                                                    "$eq",
                                                    new BsonArray { "$Shipment.Period", "previous" }
                                                ),
                                                1,
                                                0,
                                            }
                                        )
                                    )
                                },
                            }
                        ),
                    }
                },
                }
            );

            // Stage 12
            var projectFinalOutput = new BsonDocument(
                "$project",
                new BsonDocument
                {
                {
                    "CurrentPeriod",
                    new BsonDocument
                    {
                        {
                            "Nomination",
                            new BsonDocument
                            {
                                {
                                    "TotalVolume",
                                    new BsonDocument(
                                        "$arrayElemAt",
                                        new BsonArray { "$Nomination.CurrentVolume", 0 }
                                    )
                                },
                                {
                                    "TotalRevenue",
                                    new BsonDocument(
                                        "$arrayElemAt",
                                        new BsonArray { "$Nomination.CurrentRevenue", 0 }
                                    )
                                },
                                {
                                    "TotalGP",
                                    new BsonDocument(
                                        "$arrayElemAt",
                                        new BsonArray { "$Nomination.CurrentGP", 0 }
                                    )
                                },
                                {
                                    "TotalShipment",
                                    new BsonDocument(
                                        "$arrayElemAt",
                                        new BsonArray { "$Nomination.CurrentShipment", 0 }
                                    )
                                },
                            }
                        },
                        {
                            "LocalAgent",
                            new BsonDocument
                            {
                                {
                                    "TotalVolume",
                                    new BsonDocument(
                                        "$arrayElemAt",
                                        new BsonArray { "$LocalAgent.CurrentVolume", 0 }
                                    )
                                },
                                {
                                    "TotalRevenue",
                                    new BsonDocument(
                                        "$arrayElemAt",
                                        new BsonArray { "$LocalAgent.CurrentRevenue", 0 }
                                    )
                                },
                                {
                                    "TotalGP",
                                    new BsonDocument(
                                        "$arrayElemAt",
                                        new BsonArray { "$LocalAgent.CurrentGP", 0 }
                                    )
                                },
                                {
                                    "TotalShipment",
                                    new BsonDocument(
                                        "$arrayElemAt",
                                        new BsonArray { "$LocalAgent.CurrentShipment", 0 }
                                    )
                                },
                            }
                        },
                    }
                },
                {
                    "PreviousPeriod",
                    new BsonDocument
                    {
                        {
                            "Nomination",
                            new BsonDocument
                            {
                                {
                                    "TotalVolume",
                                    new BsonDocument(
                                        "$arrayElemAt",
                                        new BsonArray { "$Nomination.PreviousVolume", 0 }
                                    )
                                },
                                {
                                    "TotalRevenue",
                                    new BsonDocument(
                                        "$arrayElemAt",
                                        new BsonArray { "$Nomination.PreviousRevenue", 0 }
                                    )
                                },
                                {
                                    "TotalGP",
                                    new BsonDocument(
                                        "$arrayElemAt",
                                        new BsonArray { "$Nomination.PreviousGP", 0 }
                                    )
                                },
                                {
                                    "TotalShipment",
                                    new BsonDocument(
                                        "$arrayElemAt",
                                        new BsonArray { "$Nomination.PreviousShipment", 0 }
                                    )
                                },
                            }
                        },
                        {
                            "LocalAgent",
                            new BsonDocument
                            {
                                {
                                    "TotalVolume",
                                    new BsonDocument(
                                        "$arrayElemAt",
                                        new BsonArray { "$LocalAgent.PreviousVolume", 0 }
                                    )
                                },
                                {
                                    "TotalRevenue",
                                    new BsonDocument(
                                        "$arrayElemAt",
                                        new BsonArray { "$LocalAgent.PreviousRevenue", 0 }
                                    )
                                },
                                {
                                    "TotalGP",
                                    new BsonDocument(
                                        "$arrayElemAt",
                                        new BsonArray { "$LocalAgent.PreviousGP", 0 }
                                    )
                                },
                                {
                                    "TotalShipment",
                                    new BsonDocument(
                                        "$arrayElemAt",
                                        new BsonArray { "$LocalAgent.PreviousShipment", 0 }
                                    )
                                },
                            }
                        },
                    }
                },
                }
            );

            return new BsonDocument[] { filterValidCases,
                addAgent, facetByAgent, projectFinalOutput
            };
        }
        private HistorySplitDto MapHistorySplit(BsonDocument result)
        {
            HistorySplitDto historySplitDto = new HistorySplitDto();

            // Map LastPeriod
            var previousPeriodDoc = result.GetValue("PreviousPeriod", null)?.AsBsonDocument;
            var previousPeriodLocalAgent = previousPeriodDoc?.GetValue("LocalAgent", null)?.AsBsonDocument;
            var lastPeriodNomination = previousPeriodDoc?.GetValue("Nomination", null)?.AsBsonDocument;

            if (previousPeriodLocalAgent != null)
            {
                historySplitDto.LastPeriod.LocalAgent = new PeriodData
                {
                    TotalShipment = previousPeriodLocalAgent.GetValue("TotalShipment", 0).ToInt32(),
                    TotalGP = previousPeriodLocalAgent.GetValue("TotalGP", 0).ToDecimal(),
                    TotalRevenue = previousPeriodLocalAgent.GetValue("TotalRevenue", 0).ToDecimal(),
                    TotalVolume = previousPeriodLocalAgent.GetValue("TotalVolume", 0).ToDecimal(),
                };
            }

            if (lastPeriodNomination != null)
            {
                historySplitDto.LastPeriod.Nomination = new PeriodData
                {
                    TotalShipment = lastPeriodNomination.GetValue("TotalShipment", 0).ToInt32(),
                    TotalGP = lastPeriodNomination.GetValue("TotalGP", 0).ToDecimal(),
                    TotalRevenue = lastPeriodNomination.GetValue("TotalRevenue", 0).ToDecimal(),
                    TotalVolume = lastPeriodNomination.GetValue("TotalVolume", 0).ToDecimal(),
                };
            }

            // Map CurrentPeriod
            var currentPeriodDoc = result.GetValue("CurrentPeriod", null)?.AsBsonDocument;
            var currentPeriodLocalAgent = currentPeriodDoc?.GetValue("LocalAgent", null)?.AsBsonDocument;
            var currentPeriodNomination = currentPeriodDoc?.GetValue("Nomination", null)?.AsBsonDocument;

            if (currentPeriodLocalAgent != null)
            {
                historySplitDto.CurrentPeriod.LocalAgent = new PeriodData
                {
                    TotalShipment = currentPeriodLocalAgent.GetValue("TotalShipment", 0).ToInt32(),
                    TotalGP = currentPeriodLocalAgent.GetValue("TotalGP", 0).ToDecimal(),
                    TotalRevenue = currentPeriodLocalAgent.GetValue("TotalRevenue", 0).ToDecimal(),
                    TotalVolume = currentPeriodLocalAgent.GetValue("TotalVolume", 0).ToDecimal(),
                };
            }

            if (currentPeriodNomination != null)
            {
                historySplitDto.CurrentPeriod.Nomination = new PeriodData
                {
                    TotalShipment = currentPeriodNomination.GetValue("TotalShipment", 0).ToInt32(),
                    TotalGP = currentPeriodNomination.GetValue("TotalGP", 0).ToDecimal(),
                    TotalRevenue = currentPeriodNomination.GetValue("TotalRevenue", 0).ToDecimal(),
                    TotalVolume = currentPeriodNomination.GetValue("TotalVolume", 0).ToDecimal(),
                };
            }

            // Compute grand totals
            historySplitDto.Summary.Nomination.TotalShipment = historySplitDto.CurrentPeriod.Nomination.TotalShipment + historySplitDto.LastPeriod.Nomination.TotalShipment;
            historySplitDto.Summary.Nomination.TotalVolume = historySplitDto.CurrentPeriod.Nomination.TotalVolume + historySplitDto.LastPeriod.Nomination.TotalVolume;
            historySplitDto.Summary.Nomination.TotalRevenue = historySplitDto.CurrentPeriod.Nomination.TotalRevenue + historySplitDto.LastPeriod.Nomination.TotalRevenue;
            historySplitDto.Summary.Nomination.TotalGP = historySplitDto.CurrentPeriod.Nomination.TotalGP + historySplitDto.LastPeriod.Nomination.TotalGP;

            historySplitDto.Summary.LocalAgent.TotalShipment = historySplitDto.CurrentPeriod.LocalAgent.TotalShipment + historySplitDto.LastPeriod.LocalAgent.TotalShipment;
            historySplitDto.Summary.LocalAgent.TotalVolume = historySplitDto.CurrentPeriod.LocalAgent.TotalVolume + historySplitDto.LastPeriod.LocalAgent.TotalVolume;
            historySplitDto.Summary.LocalAgent.TotalRevenue = historySplitDto.CurrentPeriod.LocalAgent.TotalRevenue + historySplitDto.LastPeriod.LocalAgent.TotalRevenue;
            historySplitDto.Summary.LocalAgent.TotalGP = historySplitDto.CurrentPeriod.LocalAgent.TotalGP + historySplitDto.LastPeriod.LocalAgent.TotalGP;

            // DIFFERENCE
            historySplitDto.Difference.Nomination.TotalShipment = historySplitDto.CurrentPeriod.Nomination.TotalShipment - historySplitDto.LastPeriod.Nomination.TotalShipment;
            historySplitDto.Difference.Nomination.TotalVolume = historySplitDto.CurrentPeriod.Nomination.TotalVolume - historySplitDto.LastPeriod.Nomination.TotalVolume;
            historySplitDto.Difference.Nomination.TotalRevenue = historySplitDto.CurrentPeriod.Nomination.TotalRevenue - historySplitDto.LastPeriod.Nomination.TotalRevenue;
            historySplitDto.Difference.Nomination.TotalGP = historySplitDto.CurrentPeriod.Nomination.TotalGP - historySplitDto.LastPeriod.Nomination.TotalGP;

            historySplitDto.Difference.LocalAgent.TotalShipment = historySplitDto.CurrentPeriod.LocalAgent.TotalShipment - historySplitDto.LastPeriod.LocalAgent.TotalShipment;
            historySplitDto.Difference.LocalAgent.TotalVolume = historySplitDto.CurrentPeriod.LocalAgent.TotalVolume - historySplitDto.LastPeriod.LocalAgent.TotalVolume;
            historySplitDto.Difference.LocalAgent.TotalRevenue = historySplitDto.CurrentPeriod.LocalAgent.TotalRevenue - historySplitDto.LastPeriod.LocalAgent.TotalRevenue;
            historySplitDto.Difference.LocalAgent.TotalGP = historySplitDto.CurrentPeriod.LocalAgent.TotalGP - historySplitDto.LastPeriod.LocalAgent.TotalGP;

            return historySplitDto;
        }
        public async Task<HistorySplitDto> GetHistorySplitBySalesStaff(
            ControlTowerFilterDto? controlTowerFilter,
            DateType dateType,
            string salesStaffName,
            string countryCode,
            string start,
            string end,
             string currencyCode
        )
        {
            HistorySplitDto historySplitDto = new HistorySplitDto();

            try
            {
                // Extra fields
                var extraElements = new BsonDocument[]
                {
                new BsonDocument(
                    "Shipment.ControllingAgent",
                    new BsonDocument(
                        "$arrayElemAt",
                        new BsonArray
                        {
                            new BsonDocument(
                                "$filter",
                                new BsonDocument
                                {
                                    { "input", "$Shipment.OrganizationAddressCollection" },
                                    { "as", "address" },
                                    { "cond", new BsonDocument("$and", new BsonArray { new BsonDocument("$eq", new BsonArray { "$$address.AddressType", "ControllingAgent" }) }) },
                                }
                            ),
                            0,
                        }
                    )
                ),
                new BsonDocument(
                    "Shipment.SendersLocalClient",
                    new BsonDocument(
                        "$arrayElemAt",
                        new BsonArray
                        {
                            new BsonDocument(
                                "$filter",
                                new BsonDocument
                                {
                                    { "input", "$Shipment.OrganizationAddressCollection" },
                                    { "as", "address" },
                                    { "cond", new BsonDocument("$and", new BsonArray { new BsonDocument("$eq", new BsonArray { "$$address.AddressType", "SendersLocalClient" }) }) },
                                }
                            ),
                            0,
                        }
                    )
                ),
                };

                var pipeline = ShipmentPreparationStages(controlTowerFilter, dateType, start, end, countryCode, currencyCode, extraElements)
                    .Concat(StaffOrgHistorySplitAggregationFilter(Type.Staff, salesStaffName, countryCode))
                    .ToArray();

                // var json = pipeline.ToJson();

                var results = await _universalShipmentCollection.AggregateAsync<BsonDocument>(pipeline);

                await results.ForEachAsync(result =>
                {
                    historySplitDto = MapHistorySplit(result);
                });
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("An error occurred while getting history split by sales.", ex);
            }

            return historySplitDto;
        }
        public async Task<HistorySplitDto> GetHistorySplitBySalesOrg(
       ControlTowerFilterDto? controlTowerFilter,
       DateType dateType,
       string salesOrgName,
       string countryCode,
       string start,
       string end,
       string currencyCode
   )
        {
            HistorySplitDto historySplitDto = new HistorySplitDto();

            try
            {
                // Extra fields
                var extraElements = new BsonDocument[]
                {
                new BsonDocument(
                    "Shipment.ControllingAgent",
                    new BsonDocument(
                        "$arrayElemAt",
                        new BsonArray
                        {
                            new BsonDocument(
                                "$filter",
                                new BsonDocument
                                {
                                    { "input", "$Shipment.OrganizationAddressCollection" },
                                    { "as", "address" },
                                    { "cond", new BsonDocument("$and", new BsonArray { new BsonDocument("$eq", new BsonArray { "$$address.AddressType", "ControllingAgent" }) }) },
                                }
                            ),
                            0,
                        }
                    )
                ),
                new BsonDocument(
                    "Shipment.SendersLocalClient",
                    new BsonDocument(
                        "$arrayElemAt",
                        new BsonArray
                        {
                            new BsonDocument(
                                "$filter",
                                new BsonDocument
                                {
                                    { "input", "$Shipment.OrganizationAddressCollection" },
                                    { "as", "address" },
                                    { "cond", new BsonDocument("$and", new BsonArray { new BsonDocument("$eq", new BsonArray { "$$address.AddressType", "SendersLocalClient" }) }) },
                                }
                            ),
                            0,
                        }
                    )
                ),
                };

                var pipeline = ShipmentPreparationStages(controlTowerFilter, dateType, start, end, countryCode, currencyCode, extraElements)
                    .Concat(StaffOrgHistorySplitAggregationFilter(Type.Org, salesOrgName, countryCode))
                    .ToArray();

                var results = await _universalShipmentCollection.AggregateAsync<BsonDocument>(pipeline);

                await results.ForEachAsync(result =>
                {
                    historySplitDto = MapHistorySplit(result);
                });
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("An error occurred while getting history split by sales Org.", ex);
            }

            return historySplitDto;
        }
        private enum Type
        {
            Staff, Org,
        }

        #endregion

        public async Task<List<SalesCTDTO>> GetSales(
       ControlTowerFilterDto? controlTowerFilter,
       PerformanceFilterDto performanceFilter,
       string countryCode,
       string currencyCode
        )
        {
            List<SalesCTDTO> salesList = new List<SalesCTDTO>();
            ControlTowerParameter parameter = new ControlTowerParameter(controlTowerFilter, performanceFilter, countryCode, currencyCode);
            SalesListAggregationQuery query = new SalesListAggregationQuery(parameter);

            var salesOvrl = await SalesOverallValue(controlTowerFilter, performanceFilter, countryCode, currencyCode);

            salesList = await GetSalesList(controlTowerFilter, performanceFilter, countryCode, currencyCode);

            salesList.ForEach(item =>
            {
                item.GpPercentage = item.Current.Gp > 0
                    ? Math.Round((item.Current.Gp / salesOvrl.OverallRevenue) * 100, 2)
                    : 0.0;

                item.RevPercentage = item.Current.Revenue > 0
                    ? Math.Round((item.Current.Revenue / salesOvrl.OverallRevenue) * 100, 2)
                    : 0.0;

                item.VolPercentage = item.Current.Volume > 0
                    ? Math.Round((item.Current.Volume / salesOvrl.OverallVolume) * 100, 2)
                    : 0.0;

                item.AvgGpPerShipment = item.Current.Shipment > 0
                    ? Math.Round(item.Current.Gp / item.Current.Shipment, 2)
                    : 0.0;
            });

            var salesListOrdered = new List<SalesCTDTO>();

            if (controlTowerFilter.DataCategory.Revenue)
                salesListOrdered = salesList.Where(x => x.Current != null).OrderByDescending(x => x.Current.Revenue).ToList();
            else if (controlTowerFilter.DataCategory.GrossProfit)
                salesListOrdered = salesList.Where(x => x.Current != null).OrderByDescending(x => x.Current.Gp).ToList();
            else if (controlTowerFilter.DataCategory.Volume)
                salesListOrdered = salesList.Where(x => x.Current != null).OrderByDescending(x => x.Current.Volume).ToList();
            else
                salesListOrdered = salesList.Where(x => x.Current != null).OrderByDescending(x => x.Current.Shipment).ToList();

            return salesListOrdered.Count() > 0 ? salesListOrdered : salesList;
        }

        private async Task<List<SalesCTDTO>> GetSalesList(
       ControlTowerFilterDto? controlTowerFilter,
       PerformanceFilterDto performanceFilter,
       string countryCode,
       string currencyCode
        )
        {
            List<SalesCTDTO> salesList = new List<SalesCTDTO>();
            ControlTowerParameter parameter = new ControlTowerParameter(controlTowerFilter, performanceFilter, countryCode, currencyCode);
            SalesListAggregationQuery query = new SalesListAggregationQuery(parameter);
            var result = await _universalShipmentCollection.AggregateAsync<BsonDocument>(query.BuildQuery());
            await result.ForEachAsync(doc =>
            {
                SalesCTDTO sales = new SalesCTDTO();

                var itemDoc = doc.AsBsonDocument;
                var salesDoc = itemDoc.GetValue("Sales", null);
                var name = string.Empty;
                if (salesDoc != BsonNull.Value)
                {
                    name = salesDoc.AsBsonDocument.GetValue("Name", string.Empty).AsString;
                }

                var shipment = itemDoc.GetValue("Shipment", 0).ToInt32();
                var revenue = itemDoc.GetValue("Revenue", 0.0).ToDouble();
                var volume = itemDoc.GetValue("Volume", 0.0).ToDouble();
                var gp = itemDoc.GetValue("Gp", 0.0).ToDouble();

                var period = itemDoc.GetValue("Period", string.Empty).AsString;
                if (period.ToLower().Equals("current"))
                    sales.Current = new PeriodStatus(shipment, revenue, volume, gp);
                else
                    sales.Previous = new PeriodStatus(shipment, revenue, volume, gp);

                sales.Name = string.IsNullOrEmpty(name) ? "-" : name;

                salesList.Add(sales);
            });

            salesList.ForEach(item =>
            {
                var shipmentDif = item.Current.Shipment - item.Previous.Shipment;
                var shipmentpercent = item.Previous.Shipment > 0 ? (shipmentDif / item.Previous.Shipment) * 100 : 0.0;

                var revDif = item.Current.Revenue - item.Previous.Revenue;
                var revpercent = item.Previous.Revenue > 0 ? (revDif / item.Previous.Revenue) * 100 : 0.0;

                var volDif = item.Current.Volume - item.Previous.Volume;
                var volpercent = item.Previous.Volume > 0 ? (volDif / item.Previous.Volume) * 100 : 0.0;

                var gpDif = item.Current.Gp - item.Previous.Gp;
                var gppercent = item.Previous.Gp > 0 ? (gpDif / item.Previous.Gp) * 100 : 0.0;

                item.Changes = new ChangesDto(
                    new PercentageValue(shipmentDif, shipmentpercent),
                    new PercentageValue(revDif, revpercent),
                    new PercentageValue(volDif, volpercent),
                    new PercentageValue(gpDif, gppercent)
                );
            });

            return salesList;
        }


        public async Task<HistoryDevelopmentDto> GetSalesHistoryDev(ControlTowerFilterDto controlTowerFilterDto, PerformanceFilterDto performanceFilter, string salesName, string countryCode, string currencyCode)
        {
            HistoryDevelopmentDto resultDto = new HistoryDevelopmentDto();

            ControlTowerParameter parameters = new ControlTowerParameter(controlTowerFilterDto, performanceFilter, countryCode, currencyCode);
            SalesHistoryDevAggregationQuery pipeline = new SalesHistoryDevAggregationQuery(parameters, salesName);

            var result = await _universalShipmentCollection.AggregateAsync<BsonDocument>(pipeline.BuildQuery());
            resultDto.Data = new List<ItemData>();

            await result.ForEachAsync(doc =>
            {
                var itemDoc = doc.AsBsonDocument;
                var period = itemDoc.GetValue("Period", string.Empty).AsString;
                var year = itemDoc.GetValue("Year", 0).AsInt32;
                var month = itemDoc.GetValue("Month", 0).AsInt32;
                var unit = itemDoc.GetValue("Unit", string.Empty).AsString;
                var shipment = itemDoc.GetValue("Shipment", 0).AsInt32;
                var revenue = itemDoc.GetValue("Revenue", 0.0).AsDouble;
                var gp = itemDoc.GetValue("Gp", 0.0).AsDouble;
                var volume = itemDoc.GetValue("Volume", 0.0).AsDouble;

                var item = new ItemData();
                item.Year = year.ToString();
                item.Month = month.ToString();
                item.Current = new ItemPeriod(0, 0.0, 0.0, 0.0);
                item.Previous = new ItemPeriod(0, 0.0, 0.0, 0.0);


                if (period.ToLower().Equals("current"))
                {
                    item.Current = new ItemPeriod(shipment, revenue, volume, gp);
                }
                else
                {
                    item.Previous = new ItemPeriod(shipment, revenue, volume, gp);
                }

                resultDto.Data.Add(item);
            });

            if (resultDto.Data.Count > 0)
            {
                var totalCurrentRev = resultDto.Data.Where(x => x.Current != null).Select(x => x.Current.Revenue).Sum();
                var totalCurrentGp = resultDto.Data.Where(x => x.Current != null).Select(x => x.Current.Gp).Sum();
                var totalCurrentShipment = resultDto.Data.Where(x => x.Current != null).Select(x => x.Current.Shipment).Sum();
                var totalCurrentVolume = resultDto.Data.Where(x => x.Current != null).Sum(x => x.Current.Volume);

                var totalPrevRev = resultDto.Data.Where(x => x.Previous != null).Select(x => x.Previous.Revenue).Sum();
                var totalPrevGp = resultDto.Data.Where(x => x.Previous != null).Select(x => x.Previous.Gp).Sum();
                var totalPrevShipment = resultDto.Data.Where(x => x.Previous != null).Select(x => x.Previous.Shipment).Sum();
                var totalPrevVolume = resultDto.Data.Where(x => x.Previous != null).Select(x => x.Previous.Volume).Sum();

                resultDto.ItemId = new ItemID();
                resultDto.ItemId.Name = salesName;
                resultDto.ItemId.AvgCurrentRevenue = Math.Round(totalCurrentRev / resultDto.Data.Count(), 2);
                resultDto.ItemId.AvgCurrentGp = Math.Round(totalCurrentGp / resultDto.Data.Count(), 2);
                resultDto.ItemId.AvgCurrentShipment = totalCurrentShipment / resultDto.Data.Count();
                resultDto.ItemId.AvgCurrentVolume = Math.Round(totalCurrentVolume / resultDto.Data.Count(), 2);

                resultDto.ItemId.AvgRevenueDiff = Math.Round((totalCurrentRev - totalPrevRev) / resultDto.Data.Count(), 2);
                resultDto.ItemId.AvgGpDiff = Math.Round((totalCurrentGp - totalPrevGp) / resultDto.Data.Count(), 0);
                resultDto.ItemId.AvgShipmentDiff = (totalCurrentShipment - totalPrevShipment) / resultDto.Data.Count();
                resultDto.ItemId.AvgVolumeDiff = Math.Round((totalCurrentVolume - totalPrevVolume) / resultDto.Data.Count(), 2);
            }


            return resultDto;
        }

        public async Task<HistorySplitDto> GetHistorySplitBySalesStaff(
            ControlTowerFilterDto? controlTowerFilter,
            PerformanceFilterDto performanceFilter,
            string salesStaffName,
            string countryCode,
             string currencyCode
        )
        {
            HistorySplitDto historySplitDto = new HistorySplitDto();

            try
            {
               ControlTowerParameter parameters = new ControlTowerParameter(controlTowerFilter, performanceFilter, countryCode, currencyCode);
                SalesHistorySplitAggregationQuery pipeline = new SalesHistorySplitAggregationQuery(parameters, salesStaffName);
                var results = await _universalShipmentCollection.AggregateAsync<BsonDocument>(pipeline.BuildQuery());

                await results.ForEachAsync(result =>
                {
                    historySplitDto = MapHistorySplit(result);
                });
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("An error occurred while getting history split by sales.", ex);
            }

            return historySplitDto;
        }
       
    }


}
