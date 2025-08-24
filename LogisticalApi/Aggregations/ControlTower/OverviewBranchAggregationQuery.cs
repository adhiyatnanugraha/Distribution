using CargowiseLibrary.UniversalShipment;
using LogisticalApi.Dtos;
using MongoDB.Bson;

public class OverviewBranchAggregationQuery : CustomerAggregationQuery
{

    private readonly string CONSIGNOR = "ConsignorDocumentaryAddress";
    private readonly string CONSIGNEE = "ConsigneeDocumentaryAddress";
    private string _currencyCode = string.Empty;
    public OverviewBranchAggregationQuery(ControlTowerFilterDto? controlTowerfilter, DateType dateType, string countryCode
        , string startDate, string endDate, string currencyCode) : 
        base(controlTowerfilter, dateType, countryCode, startDate, endDate,currencyCode)
    {
        this._currencyCode = currencyCode;
    }


    #region filter by Shipment type {IMP, EXP, CROSS TRADE}

    private BsonDocument CondExpShipment
    {
        get
        {
            return new BsonDocument("$or",
                    new BsonArray
                    {
                        new BsonDocument("$and",
                        new BsonArray
                            {
                                new BsonDocument("$eq",
                                new BsonArray
                                    {
                                        "$$item.AddressType",
                                        CONSIGNOR
                                    }),
                                new BsonDocument("$eq",
                                new BsonArray
                                    {
                                        "$$item.Country.Code",
                                        CountryCode
                                    })
                            }),
                        new BsonDocument("$and",
                        new BsonArray
                            {
                                new BsonDocument("$eq",
                                new BsonArray
                                    {
                                        "$$item.AddressType",
                                        CONSIGNEE
                                    }),
                                new BsonDocument("$ne",
                                new BsonArray
                                    {
                                        "$$item.Country.Code",
                                        CountryCode
                                    })
                            })
                    }
                ) ;
        }
    }
    private BsonDocument CondImpShipment
    {
        get
        {
            return new BsonDocument("$or",
                    new BsonArray
                    {
                        new BsonDocument("$and",
                        new BsonArray
                            {
                                new BsonDocument("$eq",
                                new BsonArray
                                    {
                                        "$$item.AddressType",
                                        CONSIGNEE
                                    }),
                                new BsonDocument("$eq",
                                new BsonArray
                                    {
                                        "$$item.Country.Code",
                                        CountryCode
                                    })
                            }),
                        new BsonDocument("$and",
                        new BsonArray
                            {
                                new BsonDocument("$eq",
                                new BsonArray
                                    {
                                        "$$item.AddressType",
                                        CONSIGNOR
                                    }),
                                new BsonDocument("$ne",
                                new BsonArray
                                    {
                                        "$$item.Country.Code",
                                        CountryCode
                                    })
                            })
                    }
                );
        }
    }
    private BsonDocument CondDomesticShipment
    {
        get
        {
            return new BsonDocument("$or",
                    new BsonArray
                    {
                        new BsonDocument("$and",
                        new BsonArray
                            {
                                new BsonDocument("$eq",
                                new BsonArray
                                    {
                                        "$$item.AddressType",
                                        CONSIGNEE
                                    }),
                                new BsonDocument("$eq",
                                new BsonArray
                                    {
                                        "$$item.Country.Code",
                                        CountryCode
                                    })
                            }),
                        new BsonDocument("$and",
                        new BsonArray
                            {
                                new BsonDocument("$eq",
                                new BsonArray
                                    {
                                        "$$item.AddressType",
                                        CONSIGNOR
                                    }),
                                new BsonDocument("$eq",
                                new BsonArray
                                    {
                                        "$$item.Country.Code",
                                        CountryCode
                                    })
                            })
                    }
                );
        }
    }
    private BsonDocument ConditionApply(List<BsonDocument> condition)
    {
        return new BsonDocument("$or", new BsonArray(condition));
    }
    private BsonDocument CondCrossTrade
    {
        get
        {
            return new BsonDocument("$or",
                        new BsonArray{
                                new BsonDocument("$and",
                                    new BsonArray{
                                        new BsonDocument("$eq",
                                            new BsonArray
                                            {
                                            "$$item.AddressType",
                                            CONSIGNOR
                                            }
                                        ),
                                        new BsonDocument("$ne",
                                            new BsonArray
                                            {
                                                "$$item.Country.Code",
                                                CountryCode
                                            }
                                        )
                                    }
                                ),
                                new BsonDocument("$and",
                                    new BsonArray{
                                        new BsonDocument("$eq",
                                            new BsonArray
                                            {
                                            "$$item.AddressType",
                                            CONSIGNEE
                                            }
                                        ),
                                        new BsonDocument("$ne",
                                            new BsonArray
                                            {
                                                "$$item.Country.Code",
                                                CountryCode
                                            }
                                        )
                                    }
                                )
                        }
                    );
        }
    }
    private BsonDocument? FilterDocument
    {
        get
        {
            BsonDocument? filterDocument = null;
            if (ControlTowerFilter.ShipmentEvent != null)
            {
                List<BsonDocument> condition = new List<BsonDocument>();

                if (ControlTowerFilter.ShipmentEvent.IMP)
                {
                    condition.Add(CondImpShipment);
                }

                if (ControlTowerFilter.ShipmentEvent.EXP)
                {
                    condition.Add(CondExpShipment);
                }

                if (ControlTowerFilter.ShipmentEvent.Domestic)
                {
                    condition.Add(CondDomesticShipment);
                }

                if (ControlTowerFilter.ShipmentEvent.CrossTrade)
                {
                    condition.Add(CondCrossTrade);
                }

                filterDocument = ConditionApply(condition);
            }

            return filterDocument;
        }
    }

    #endregion

    #region filter by Control Tower
    private BsonDocument FilterByTransportMode
    {
        get
        {
            return new BsonDocument("$match",
                new BsonDocument("TransportMode.Code",
                new BsonDocument("$eq", ControlTowerFilter.TransportMode.Trim()))
            );
        }
    }
    private BsonDocument FilterByContainerMode
    {
        get
        {
            return new BsonDocument("$match",
                new BsonDocument("ContainerMode.Code",
                new BsonDocument("$eq", ControlTowerFilter.ContainerMode.Trim()))
            );
        }
    }

    private BsonDocument FilterByCompanyName
    {
        get
        {
            return new BsonDocument("$match",
                new BsonDocument("Organization.CompanyName", ControlTowerFilter.Company.Trim())
            );
        }
    }
    #endregion

    #region main query
    
    private BsonDocument StageFilterMatchBranchNotNull
    {
        get{
            return new BsonDocument("$match", 
                    new BsonDocument("UniversalShipmentData.Shipment.EventBranchHomePort", 
                    new BsonDocument("$ne", BsonNull.Value)));
        }

    }
   
    private BsonDocument StageProjectionBase
    {
        get
        {
            return new BsonDocument("$project",
                    new BsonDocument
                        {   
                            { "Branch", "$UniversalShipmentData.Shipment.DataContext.EventBranch" },
                            { "Organization", 
                                new BsonDocument("$reduce", 
                                    new BsonDocument
                                    {
                                        { "input", "$UniversalShipmentData.Shipment.SubShipmentCollection.OrganizationAddressCollection" }, 
                                        { "initialValue", new BsonArray() }, 
                                        { "in", 
                                            new BsonDocument("$concatArrays", 
                                            new BsonArray
                                            {
                                                "$$value",
                                                "$$this"
                                            }) 
                                        }
                                    }) 
                            },
                            { "TransportMode", "$UniversalShipmentData.Shipment.TransportMode" },
                            { "ContainerMode", "$UniversalShipmentData.Shipment.ContainerMode" },
                            { "JobCosting", new BsonDocument("$mergeObjects", "$UniversalShipmentData.Shipment.SubShipmentCollection.JobCosting") },
                            { "TotalVolume", "$UniversalShipmentData.Shipment.TotalVolume" },
                            { "DateCollection", 
                                new BsonDocument("$reduce", 
                                new BsonDocument
                                {
                                    { "input", "$UniversalShipmentData.Shipment.SubShipmentCollection.DateCollection" }, 
                                    { "initialValue", new BsonArray() }, 
                                    { "in", 
                                        new BsonDocument("$concatArrays", 
                                        new BsonArray
                                        {
                                            "$$value",
                                            "$$this"
                                        }) 
                                    }
                                }) 
                                }
                        });
        }
    }

    private BsonDocument StageProjectionOrgDate
    {
        get
        {
            return new BsonDocument("$project",
                    new BsonDocument
                        {
                            { "Branch", 1 }, 
                            { "Organization",
                                new BsonDocument("$filter",
                                new BsonDocument
                                {
                                    { "input", "$Organization" },
                                    { "as", "item" },
                                    { "cond",
                                        FilterDocument
                                    }
                                }) },
                            { "TransportMode", 1 },
                            { "ContainerMode", 1 },
                            { "JobCosting", 1 },
                            { "TotalVolume", 1 },
                            { "DateCollection", 
                                new BsonDocument("$mergeObjects", 
                                new BsonDocument("$filter", 
                                new BsonDocument
                                {
                                    { "input", "$DateCollection" }, 
                                    { "as", "item" }, 
                                    { "cond", 
                                        new BsonDocument("$and", 
                                        new BsonArray
                                        {
                                            new BsonDocument("$ne", 
                                            new BsonArray
                                                {
                                                    "$$item.Value",
                                                    ""
                                                }),
                                            new BsonDocument("$eq", 
                                            new BsonArray
                                                {
                                                    "$$item.Type",
                                                    DateType
                                                })
                                        }) }
                                })) },
                            
                            
                            { "SellLocalAmount", 
                                new BsonDocument("$sum", 
                                new BsonDocument("$map", 
                                new BsonDocument
                                                {
                                                    { "input", "$JobCosting.ChargeLineCollection" }, 
                                                    { "as", "item" }, 
                                                    { "in", 
                                new BsonDocument("$toDouble", "$$item.SellLocalAmount") }
                                                })) 
                            }, 
                            { "CostLocalAmount", 
                                new BsonDocument("$sum", 
                                new BsonDocument("$map", 
                                new BsonDocument
                                {
                                    { "input", "$JobCosting.ChargeLineCollection" }, 
                                    { "as", "item" }, 
                                    { "in", 
                                        new BsonDocument("$toDouble", "$$item.CostLocalAmount") }
                                })) 
                            }, 
                            { "Currency", "$JobCosting.Currency" }
                        });
        }
    }

    private BsonDocument StageAddFieldDate
    {
        get
        {
            return new BsonDocument("$addFields",
                    new BsonDocument("DateFilter",
                    new BsonDocument("$dateFromString",
                    new BsonDocument("dateString", "$DateCollection.Value"))));
        }
    }
    private BsonDocument StageMatchRangeDate(DateTime starDate, DateTime endDate)
    {

        return new BsonDocument("$match",
                new BsonDocument("$and",
                new BsonArray
                        {
                            new BsonDocument("Organization", 
                            new BsonDocument("$size", 2)),
                            new BsonDocument("DateFilter",
                            new BsonDocument("$ne", BsonNull.Value)),
                            new BsonDocument("DateFilter",
                            new BsonDocument
                                {
                                    { "$gte", starDate },
                                    { "$lte", endDate }
                                })
                        }));

    }

    
    private BsonDocument StageGroupPeriod(string period)
    {
        return new BsonDocument("$group", 
                new BsonDocument
                    {
                        { "_id", 
                        new BsonDocument
                        {
                            { "Period", period }, 
                            { "Branch", "$Branch" }
                        } }, 
                        { "Revenue", 
                            new BsonDocument("$sum", 
                            new BsonDocument("$toDouble", "$SellLocalAmount")) }, 
                        { "Gp", 
                            new BsonDocument("$sum", 
                            new BsonDocument("$toDouble", 
                            new BsonDocument("$subtract", 
                            new BsonArray
                            {
                                new BsonDocument("$toDouble", "$SellLocalAmount"),
                                new BsonDocument("$toDouble", "$CostLocalAmount")
                            }))) }, 
                        { "Volume", 
                            new BsonDocument("$sum", 
                            new BsonDocument("$toDouble", "$TotalVolume")) }, 
                        { "Shipment", 
                            new BsonDocument("$count", 
                            new BsonDocument()) }
                    });

    }

    private BsonDocument StageProjectionPeriodOrg
    {
        get
        {
            return new BsonDocument("$project", 
                    new BsonDocument
                        {
                            { "_id", 0 }, 
                            { "Period", "$_id.Period" }, 
                            { "Org", "$_id.Branch.Code" }, 
                            { "Branch", "$_id.Branch" }, 
                            { "Revenue", "$Revenue" }, 
                            { "Gp", "$Gp" }, 
                            { "Volume", "$Volume" }, 
                            { "Shipment", "$Shipment" }
                        });
        }
    }

    private BsonDocument StageUnionWith(DateTime startDate, DateTime endDate)
    {

        return new BsonDocument("$unionWith",
            new BsonDocument
            {
                { "coll", "UniversalShipments" },
                { "pipeline",
                    new BsonArray(QueryUnionWith(startDate,endDate))
                }
            });

    }

    private List<BsonDocument> QueryUnionWith(DateTime startDate, DateTime endDate)
    {
        List<BsonDocument> listQuery = new List<BsonDocument>();

        listQuery.Add(StageInitialFilter);
        listQuery.Add(StageFilterMatchBranchNotNull);
        listQuery.Add(StageProjectionBase);
        listQuery.Add(StageProjectionOrgDate);
        listQuery.Add(StageAddFieldDate);
        listQuery.Add(StageMatchRangeDate(startDate, endDate));
        listQuery.Add(StageGroupPeriod("Previous"));
        listQuery.Add(StageProjectionPeriodOrg);

        return listQuery;
    }

    private BsonDocument StageGroupAll
    {
        get
        {
            return new BsonDocument("$group", 
                    new BsonDocument
                        {
                            { "_id", BsonNull.Value }, 
                            { "Items", 
                                new BsonDocument("$push", 
                                new BsonDocument
                                {
                                    { "Period", "$Period" }, 
                                    { "Org", "$Org" }, 
                                    { "Revenue", "$Revenue" }, 
                                    { "Branch", "$Branch" }, 
                                    { "Gp", "$Gp" }, 
                                    { "Volume", "$Volume" }, 
                                    { "Shipment", "$Shipment" }
                                }) }
                        });
        }
    }

    private BsonDocument StageProjectionPeriod
    {
        get
        {
            return new BsonDocument("$project", 
                    new BsonDocument
                        {
                            { "_id", 0 },
                            { "Current",

                                new BsonDocument("$filter",
                                new BsonDocument
                                    {
                                        { "input", "$Items" },
                                        { "as", "item" },
                                        { "cond",
                                            new BsonDocument("$eq",
                                            new BsonArray
                                            {
                                                "$$item.Period",
                                                "Current"
                                            }) }
                                    })

                            },
                            { "Previous",
                                    
                                    new BsonDocument("$filter",
                                    new BsonDocument
                                    {
                                        { "input", "$Items" },
                                        { "as", "item" },
                                        { "cond",
                                            new BsonDocument("$eq",
                                            new BsonArray
                                            {
                                                "$$item.Period",
                                                "Previous"
                                            })
                                        }
                                    })
                                
                            }
                        });
        }
    }
    private BsonDocument StageProjectionWithChanges
    {
        get{
            return new BsonDocument("$project", 
    new BsonDocument
        {
            { "Branch", "$Current.Branch" },
            { "Current", 1 },
            { "Previous", 1 },
            // { "Changes",
            //     new BsonDocument
            //             {
            //                 { "Shipment",
            //                     new BsonDocument
            //                 {
            //                     { "Value",
            //                         new BsonDocument("$subtract",
            //                         new BsonArray
            //                         {
            //                             new BsonDocument("$ifNull",
            //                             new BsonArray
            //                                 {
            //                                     "$Current.Shipment",
            //                                     0
            //                                 }),
            //                             new BsonDocument("$ifNull",
            //                             new BsonArray
            //                                 {
            //                                     "$Previous.Shipment",
            //                                     0
            //                                 })
            //                         }) },
            //                     { "Percent",
            //                         new BsonDocument("$cond",
            //                         new BsonDocument
            //                         {
            //                             { "if",
            //                                 new BsonDocument("$eq",
            //                                     new BsonArray
            //                                         {
            //                                             new BsonDocument("$ifNull",
            //                                             new BsonArray
            //                                                 {
            //                                                     "$Previous.Shipment",
            //                                                     0
            //                                                 }),
            //                                             0
            //                                         }) },
            //                             { "then", 0.0 },
            //                             { "else",
            //                                 new BsonDocument("$cond",
            //                                 new BsonDocument
            //                                 {
            //                                     { "if",
            //                                         new BsonDocument("$and",
            //                                         new BsonArray
            //                                         {
            //                                             new BsonDocument("$gt",
            //                                             new BsonArray
            //                                                 {
            //                                                     new BsonDocument("$ifNull",
            //                                                     new BsonArray
            //                                                         {
            //                                                             "$Previous.Shipment",
            //                                                             0
            //                                                         }),
            //                                                     0
            //                                                 }),
            //                                             new BsonDocument("$gt",
            //                                             new BsonArray
            //                                                 {
            //                                                     new BsonDocument("$ifNull",
            //                                                     new BsonArray
            //                                                         {
            //                                                             "$Current.Shipment",
            //                                                             0
            //                                                         }),
            //                                                     0
            //                                                 })
            //                                         }) },
            //                                     { "then",
            //                                         new BsonDocument("$multiply",
            //                                         new BsonArray
            //                                         {
            //                                             new BsonDocument("$divide",
            //                                             new BsonArray
            //                                                 {
            //                                                     new BsonDocument("$subtract",
            //                                                     new BsonArray
            //                                                         {
            //                                                             "$Current.Shipment",
            //                                                             "$Previous.Shipment"
            //                                                         }),
            //                                                     "$Previous.Shipment"
            //                                                 }),
            //                                             100
            //                                         }) },
            //                                     { "else", 0.0 }
            //                                 }) }
            //                         }) }
            //                 } },
            //                 { "Revenue",
            //                     new BsonDocument
            //                 {
            //                     { "Value",
            //                         new BsonDocument("$subtract",
            //                         new BsonArray
            //                         {
            //                             new BsonDocument("$ifNull",
            //                             new BsonArray
            //                                 {
            //                                     "$Current.Revenue",
            //                                     0
            //                                 }),
            //                             new BsonDocument("$ifNull",
            //                             new BsonArray
            //                                 {
            //                                     "$Previous.Revenue",
            //                                     0
            //                                 })
            //                         }) },
            //                     { "Percent",
            //                         new BsonDocument("$cond",
            //                         new BsonDocument
            //                         {
            //                             { "if",
            //                                 new BsonDocument("$eq",
            //                                     new BsonArray
            //                                         {
            //                                             new BsonDocument("$ifNull",
            //                                             new BsonArray
            //                                                 {
            //                                                     "$Previous.Revenue",
            //                                                     0
            //                                                 }),
            //                                             0
            //                                         })
            //                             },
            //                             { "then", 0.0 },
            //                             { "else",
            //                                 new BsonDocument("$cond",
            //                                 new BsonDocument
            //                                 {
            //                                     { "if",
            //                                         new BsonDocument("$and",
            //                                         new BsonArray
            //                                         {
            //                                             new BsonDocument("$gt",
            //                                             new BsonArray
            //                                                 {
            //                                                     new BsonDocument("$ifNull",
            //                                                     new BsonArray
            //                                                         {
            //                                                             "$Previous.Revenue",
            //                                                             0
            //                                                         }),
            //                                                     0
            //                                                 }),
            //                                             new BsonDocument("$gt",
            //                                             new BsonArray
            //                                                 {
            //                                                     new BsonDocument("$ifNull",
            //                                                     new BsonArray
            //                                                         {
            //                                                             "$Current.Revenue",
            //                                                             0
            //                                                         }),
            //                                                     0
            //                                                 })
            //                                         }) },
            //                                     { "then",
            //                                         new BsonDocument("$multiply",
            //                                         new BsonArray
            //                                         {
            //                                             new BsonDocument("$divide",
            //                                             new BsonArray
            //                                                 {
            //                                                     new BsonDocument("$subtract",
            //                                                     new BsonArray
            //                                                         {
            //                                                             "$Current.Revenue",
            //                                                             "$Previous.Revenue"
            //                                                         }),
            //                                                     "$Previous.Revenue"
            //                                                 }),
            //                                             100
            //                                         }) },
            //                                     { "else", 0.0 }
            //                                 }) }
            //                         }) }
            //                 } },
            //                 { "Gp",
            //     new BsonDocument
            //                 {
            //                     { "Value",
            //     new BsonDocument("$subtract",
            //     new BsonArray
            //                         {
            //                             new BsonDocument("$ifNull",
            //                             new BsonArray
            //                                 {
            //                                     "$Current.Gp",
            //                                     0
            //                                 }),
            //                             new BsonDocument("$ifNull",
            //                             new BsonArray
            //                                 {
            //                                     "$Previous.Gp",
            //                                     0
            //                                 })
            //                         }) },
            //                     { "Percent",
            //                         new BsonDocument("$cond",
            //                         new BsonDocument
            //                         {
            //                             { "if",
            //                                 new BsonDocument("$eq",
            //                                     new BsonArray
            //                                         {
            //                                             new BsonDocument("$ifNull",
            //                                             new BsonArray
            //                                                 {
            //                                                     "$Previous.Gp",
            //                                                     0
            //                                                 }),
            //                                             0
            //                                         }) },
            //                             { "then", 0.0 },
            //                             { "else",
            //                                 new BsonDocument("$cond",
            //                                 new BsonDocument
            //                                 {
            //                                     { "if",
            //                                         new BsonDocument("$and",
            //                                         new BsonArray
            //                                         {
            //                                             new BsonDocument("$gt",
            //                                             new BsonArray
            //                                                 {
            //                                                     new BsonDocument("$ifNull",
            //                                                     new BsonArray
            //                                                         {
            //                                                             "$Previous.Gp",
            //                                                             0
            //                                                         }),
            //                                                     0
            //                                                 }),
            //                                             new BsonDocument("$gt",
            //                                             new BsonArray
            //                                                 {
            //                                                     new BsonDocument("$ifNull",
            //                                                     new BsonArray
            //                                                         {
            //                                                             "$Current.Gp",
            //                                                             0
            //                                                         }),
            //                                                     0
            //                                                 })
            //                                         }) },
            //                                     { "then",
            //     new BsonDocument("$multiply",
            //     new BsonArray
            //                                         {
            //                                             new BsonDocument("$divide",
            //                                             new BsonArray
            //                                                 {
            //                                                     new BsonDocument("$subtract",
            //                                                     new BsonArray
            //                                                         {
            //                                                             "$Current.Gp",
            //                                                             "$Previous.Gp"
            //                                                         }),
            //                                                     "$Previous.Gp"
            //                                                 }),
            //                                             100
            //                                         }) },
            //                                     { "else", 0.0 }
            //                                 }) }
            //                         }) }
            //                 } },
            //                 { "Volume",
            //                 new BsonDocument
            //                 {
            //                     { "Value",
            //                         new BsonDocument("$subtract",
            //                         new BsonArray
            //                         {
            //                             new BsonDocument("$ifNull",
            //                             new BsonArray
            //                                 {
            //                                     "$Current.Volume",
            //                                     0
            //                                 }),
            //                             new BsonDocument("$ifNull",
            //                             new BsonArray
            //                                 {
            //                                     "$Previous.Volume",
            //                                     0
            //                                 })
            //                         }) },
            //                     { "Percent",
            //                         new BsonDocument("$cond",
            //                         new BsonDocument
            //                         {
            //                             { "if",
            //                                 new BsonDocument("$eq",
            //                                     new BsonArray
            //                                         {
            //                                             new BsonDocument("$ifNull",
            //                                             new BsonArray
            //                                                 {
            //                                                     "$Previous.Volume",
            //                                                     0
            //                                                 }),
            //                                             0
            //                                         })
            //                             },
            //                             { "then", 0.0 },
            //                             { "else",
            //                                 new BsonDocument("$cond",
            //                                 new BsonDocument
            //                                 {
            //                                     { "if",
            //                                         new BsonDocument("$and",
            //                                         new BsonArray
            //                                         {
            //                                             new BsonDocument("$gt",
            //                                             new BsonArray
            //                                                 {
            //                                                     new BsonDocument("$ifNull",
            //                                                     new BsonArray
            //                                                         {
            //                                                             "$Previous.Volume",
            //                                                             0
            //                                                         }),
            //                                                     0
            //                                                 }),
            //                                             new BsonDocument("$gt",
            //                                             new BsonArray
            //                                                 {
            //                                                     new BsonDocument("$ifNull",
            //                                                     new BsonArray
            //                                                         {
            //                                                             "$Current.Volume",
            //                                                             0
            //                                                         }),
            //                                                     0
            //                                                 })
            //                                         }) },
            //                                     { "then",
            //     new BsonDocument("$multiply",
            //     new BsonArray
            //                                         {
            //                                             new BsonDocument("$divide",
            //                                             new BsonArray
            //                                                 {
            //                                                     new BsonDocument("$subtract",
            //                                                     new BsonArray
            //                                                         {
            //                                                             "$Current.Volume",
            //                                                             "$Previous.Volume"
            //                                                         }),
            //                                                     "$Previous.Volume"
            //                                                 }),
            //                                             100
            //                                         }) },
            //                                     { "else", 0.0 }
            //                                 }) }
            //                         }) }
            //                 } }
            //             }
            // }
                    });
        }
    }
    private BsonDocument FilterByShipmentEvent
    {
        get
        {
            return new BsonDocument
            {
                {
                    "$project",
                        new BsonDocument
                            {
                                { "TransportMode", 1 },
                                { "ContainerMode", 1 },
                                { "Volume", 1 },
                                { "JobCosting", 1 },
                                { "DateCollection", 1 },
                                { "Organization",
                                    new BsonDocument("$filter",
                                    new BsonDocument
                                                {
                                                    { "input", "$OrganizationAddressCollection" },
                                                    { "as", "item" },
                                                    { "cond",
                                                        FilterDocument
                                                    }
                                                 })
                                }
                            }
                }
            };
        }
    }
    private BsonDocument FilterOrgNotNull
    {
        get
        {
            return new BsonDocument
            {
                {
                    "$match", new BsonDocument("Organization",
                                new BsonDocument("$ne",new BsonArray()))
                }
            };
        }
    }

    

    public virtual List<BsonDocument> BuildQuery()
    {
        Pipeline.Add(StageInitialFilter);
        Pipeline.Add(StageFilterMatchBranchNotNull);
        Pipeline.Add(StageProjectionBase);
        Pipeline.Add(StageProjectionOrgDate);
        Pipeline.Add(StageAddFieldDate);
        Pipeline.Add(StageMatchRangeDate(StartDate, EndDate));
        Pipeline.Add(StageGroupPeriod("Current"));
        Pipeline.Add(StageProjectionPeriodOrg);
        Pipeline.Add(StageUnionWith(PrevStartDate,PrevEndDate));
        Pipeline.Add(StageGroupAll);
        Pipeline.Add(StageProjectionPeriod);
        Pipeline.Add(StageProjectionWithChanges);

        return Pipeline;
    }
    #endregion

   


}