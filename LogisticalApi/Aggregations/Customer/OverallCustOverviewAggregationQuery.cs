using CargowiseLibrary.UniversalShipment;
using LogisticalApi.Dtos;
using MongoDB.Bson;

public class OverallCustOverviewAggregationQuery : CustomerAggregationQuery
{
    private readonly string CONSIGNOR = "ConsignorDocumentaryAddress";
    private readonly string CONSIGNEE = "ConsigneeDocumentaryAddress";
    private const string PERIOD_CURRENT = "Current";
    private const string PERIOD_PREVIOUS = "Previous";

    public OverallCustOverviewAggregationQuery(ControlTowerFilterDto? controlTowerFilter, DateType dateType, string countryCode, string start, string end, string currencyCode) : 
    base(controlTowerFilter, dateType, countryCode, start, end,currencyCode)
    {

    }

    #region filter by Shipment type {IMP, EXP, CROSS TRADE}

    public BsonDocument CondExpShipment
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
                );
        }
    }
    public BsonDocument CondImpShipment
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
    public BsonDocument CondDomesticShipment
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
    public BsonDocument ConditionApply(List<BsonDocument> condition)
    {
        return new BsonDocument("$or", new BsonArray(condition));
    }
    public BsonDocument CondCrossTrade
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
    public BsonDocument? FilterDocument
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
                new BsonDocument("$eq", string.IsNullOrEmpty(ControlTowerFilter.TransportMode) ? string.Empty : ControlTowerFilter.TransportMode.Trim()))
            );
        }
    }
    private BsonDocument FilterByContainerMode
    {
        get
        {
            return new BsonDocument("$match",
                new BsonDocument("ContainerMode.Code",
                new BsonDocument("$eq", string.IsNullOrEmpty(ControlTowerFilter.ContainerMode) ? string.Empty : ControlTowerFilter.ContainerMode.Trim()))
            );
        }
    }

    private BsonDocument FilterByCompanyName
    {
        get
        {
            return new BsonDocument("$match",
                new BsonDocument("Organization.CompanyName", string.IsNullOrEmpty(ControlTowerFilter.Company) ? string.Empty : ControlTowerFilter.Company.Trim())
            );
        }
    }
    #endregion

    #region main query

    private BsonDocument StageBaseProjection
    {
        get
        {
            return new BsonDocument("$project", 
                    new BsonDocument
                        {
                            { "ShipmentKey", 
                                new BsonDocument("$mergeObjects", 
                                new BsonDocument("$map", 
                                new BsonDocument
                                    {
                                        { "input", 
                                            new BsonDocument("$filter", 
                                            new BsonDocument
                                            {
                                                { "input", "$UniversalShipmentData.Shipment.DataContext.DataSourceCollection" }, 
                                                { "as", "item" }, 
                                                { "cond", 
                                                    new BsonDocument("$eq", 
                                                    new BsonArray
                                                    {
                                                        "$$item.Type",
                                                        "ForwardingShipment"
                                                    }) }
                                            }) }, 
                                        { "as", "itemCol" }, 
                                        { "in", 
                                            new BsonDocument("Key", "$$itemCol.Key") }
                                    })) }, 
                            { "Organization", 
                                new BsonDocument("$reduce", 
                                new BsonDocument
                                {
                                    { "input", "$UniversalShipmentData.Shipment.SubShipmentCollection.OrganizationAddressCollection" }, 
                                    { "initialValue", 
                                        new BsonArray() }, 
                                    { "in", 
                                        new BsonDocument("$concatArrays", 
                                        new BsonArray
                                        {
                                            "$$value",
                                            "$$this"
                                        }) }
                                }) }, 
                            { "TransportMode", "$UniversalShipmentData.Shipment.TransportMode" }, 
                            { "ContainerMode", "$UniversalShipmentData.Shipment.ContainerMode" }, 
                            { "DateCollection", 
                                new BsonDocument("$reduce", 
                                new BsonDocument
                                {
                                    { "input", "$UniversalShipmentData.Shipment.SubShipmentCollection.DateCollection" }, 
                                    { "initialValue", 
                                        new BsonArray() }, 
                                    { "in", 
                                        new BsonDocument("$concatArrays", 
                                        new BsonArray
                                        {
                                            "$$value",
                                            "$$this"
                                        }) }
                                }) }, 
                            { "JobCosting", 
                            new BsonDocument("$mergeObjects", "$UniversalShipmentData.Shipment.SubShipmentCollection.JobCosting") }, 
                            { "Volume", "$UniversalShipmentData.Shipment.TotalVolume" }, 
                            { "VolumeUnit", "$UniversalShipmentData.Shipment.TotalVolumeUnit.Code" }
                        });
        }
    }

    private BsonDocument StageProjectionWithFilter
    {
        get
        {
            return new BsonDocument("$project", 
                    new BsonDocument
                        {
                            { "ShipmentKey", "$ShipmentKey.Key" }, 
                            { "Organization", 
                                new BsonDocument("$filter", 
                                new BsonDocument
                                {
                                    { "input", "$Organization" }, 
                                    { "as", "item" }, 
                                    { "cond", FilterDocument }
                                }) }, 
                            { "TransportMode", 1 }, 
                            { "ContainerMode", 1 }, 
                            { "JobCosting", 1 }, 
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
                            { "Currency", "$JobCosting.Currency" }, 
                            { "Volume", 1 }, 
                            { "VolumeUnit", 1 }, 
                            { "Debtor", 
                                 new BsonDocument("$setUnion", "$JobCosting.ChargeLineCollection.Debtor.Key") }, 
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
                                    })) }
                        });
        }
    }


    private BsonDocument StageAddField
    {
        get
        {
            return new BsonDocument("$addFields",
                    new BsonDocument("DateFilter",
                    new BsonDocument("$dateFromString",
                    new BsonDocument("dateString", "$DateCollection.Value"))));
        }
    }

    private BsonDocument StageMatchDateRange(DateTime startDate, DateTime endDate)
    {

        return new BsonDocument("$match",
                new BsonDocument("$and",
                new BsonArray
                {
                    new BsonDocument("Organization", 
                        new BsonDocument("$size", 2)),
                    new BsonDocument("DateFilter",
                    new BsonDocument
                        {
                            { "$gte", startDate },
                            { "$lte", endDate }
                        })
                }));
    }

    private BsonDocument StageGroupByPeriod(string period)
    {

        return new BsonDocument("$group", 
                new BsonDocument
                    {
                        { "_id", 
                        new BsonDocument
                        {
                            { "Period", period }, 
                            { "Unit", "$VolumeUnit" }
                        } }, 
                        { "Volume", 
                            new BsonDocument("$sum", 
                            new BsonDocument("$toDouble", "$Volume")) }, 
                        { "Revenue", 
                            new BsonDocument("$sum", "$SellLocalAmount") }, 
                        { "Cost", 
                            new BsonDocument("$sum", "$CostLocalAmount") }, 
                        { "Gp", 
                            new BsonDocument("$sum", 
                            new BsonDocument("$subtract", 
                            new BsonArray
                                {
                                    "$SellLocalAmount",
                                    "$CostLocalAmount"
                                })) 
                        }, 
                        { "Shipment", 
                            new BsonDocument("$count", 
                            new BsonDocument()) 
                        }
                    });

    }


    // filter by company
    private BsonDocument MatchByCompanyName
    {
        get
        {
            return new BsonDocument("$match",
                    new BsonDocument("Organization.CompanyName", ControlTowerFilter.Company));
        }
    }

    private BsonDocument MatchByTransportMode
    {
        get
        {
            return new BsonDocument("$match",
                    new BsonDocument("TransportMode.Code", ControlTowerFilter.TransportMode));
        }
    }

    private BsonDocument MatchByContainerMode
    {
        get
        {
            return new BsonDocument("$match",
                    new BsonDocument("ContainerMode.Code", ControlTowerFilter.ContainerMode));
        }
    }

    override
    public List<BsonDocument> BuildQuery()
    {
        Pipeline.Add(StageInitialFilter);
        Pipeline.Add(StageBaseProjection);
        Pipeline.Add(StageProjectionWithFilter);
        
        if (!string.IsNullOrEmpty(ControlTowerFilter.Company))
        {
            Pipeline.Add(MatchByCompanyName);
        }
        if (!string.IsNullOrEmpty(ControlTowerFilter.TransportMode))
        {
            Pipeline.Add(MatchByTransportMode);
        }
        if (!string.IsNullOrEmpty(ControlTowerFilter.ContainerMode))
        {
            Pipeline.Add(MatchByContainerMode);
        }
        Pipeline.Add(StageAddField);
        Pipeline.Add(StageMatchDateRange(StartDate, EndDate));
        Pipeline.Add(StageGroupByPeriod(PERIOD_CURRENT));

        return Pipeline;
    }

    #endregion






}