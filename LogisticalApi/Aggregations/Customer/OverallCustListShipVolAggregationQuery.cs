using CargowiseLibrary.UniversalShipment;
using LogisticalApi.Dtos;
using MongoDB.Bson;

public class OverallCustListShipVolAggregationQuery : CustomerAggregationQuery
{
    private readonly string CONSIGNOR = "ConsignorDocumentaryAddress";
    private readonly string CONSIGNEE = "ConsigneeDocumentaryAddress";
    private const string PERIOD_CURRENT = "Current";
    private const string PERIOD_PREVIOUS = "Previous";

    public OverallCustListShipVolAggregationQuery(ControlTowerFilterDto? controlTowerfilter, DateType dateType,
    string countryCode, string startDate, string endDate, string currencyCode) : 
    base(controlTowerfilter, dateType, countryCode, startDate, endDate,currencyCode)
    {
        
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
                                }) 
                            }, 
                            { "TransportMode", 1 }, 
                            { "ContainerMode", 1 }, 
                            { "JobCosting", 1 }, 
                            { "ChargeLineCollection", "$JobCosting.ChargeLineCollection" }, 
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
                    new BsonDocument("$reduce", 
                    new BsonDocument
                                {
                                    { "input", "$JobCosting.ChargeLineCollection.Debtor.Key" }, 
                                    { "initialValue", 
                    new BsonArray() }, 
                                    { "in", 
                    new BsonDocument("$cond", 
                    new BsonDocument
                                        {
                                            { "if", 
                    new BsonDocument("$in", 
                    new BsonArray
                                                {
                                                    "$$this",
                                                    "$$value"
                                                }) }, 
                                            { "then", "$$value" }, 
                                            { "else", 
                    new BsonDocument("$concatArrays", 
                    new BsonArray
                                                {
                                                    "$$value",
                                                    new BsonArray
                                                    {
                                                        "$$this"
                                                    }
                                                }) }
                                        }) }
                                }) }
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
                            { "$gte", startDate}, 
                            { "$lte", endDate }
                        })
                }));
    }

    private BsonDocument StageUnwindDebtor
    {
        get{
            return new BsonDocument("$unwind", 
                    new BsonDocument("path", "$Debtor"));
        }
    }

    private BsonDocument StageGroupWithPeriod(string period)
    {
        return new BsonDocument("$group", 
                new BsonDocument
                    {
                        { "_id", 
                             new BsonDocument
                            {
                                { "Period", period }, 
                                { "Debtor", "$Debtor" }
                            } 
                        }, 
                        { "Shipment", 
                            new BsonDocument("$count", 
                            new BsonDocument()) 
                        }, 
                        { "Volume", 
                            new BsonDocument("$sum", 
                            new BsonDocument("$toDouble", "$Volume")) }, 
                        { "VolumeUnit", 
                            new BsonDocument("$push", 
                            new BsonDocument("Volume", "$VolumeUnit")) }
                    });
    }
    private BsonDocument StageProjectionWithUnit
    {
        get
        {
            return new BsonDocument("$project", 
                    new BsonDocument
                        {
                            { "_id", 0 }, 
                            { "Period", "$_id.Period" }, 
                            { "Debtor", "$_id.Debtor" }, 
                            { "Shipment", "$Shipment" }, 
                            { "Volume", "$Volume" }, 
                            { "Unit", 
                    new BsonDocument("$mergeObjects", "$VolumeUnit") }
                        });
        }
    }
    
    
    private BsonDocument UnionWith(DateTime startDate, DateTime endDate)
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
                                    { "Debtor", "$Debtor" }, 
                                    { "Shipment", "$Shipment" }, 
                                    { "Volume", "$Volume" }, 
                                    { "Unit", "$Unit" }
                                }) }
                        });
        }
    }

    private BsonDocument StageProjectionCurrentAndPrevious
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
                                }) }, 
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
                                        }) }
                                }) }
                        });
        }
    }

    private List<BsonDocument> QueryUnionWith(DateTime startDate, DateTime endDate)
    {
        List<BsonDocument> listQuery = new List<BsonDocument>();

        listQuery.Add(StageInitialFilter);
        listQuery.Add(StageBaseProjection);
        listQuery.Add(StageProjectionWithFilter);
        listQuery.Add(StageAddField);
        listQuery.Add(StageMatchDateRange(startDate, endDate));
        if (!string.IsNullOrEmpty(ControlTowerFilter.Company))
        {
            listQuery.Add(MatchByCompanyName);
        }
        if (!string.IsNullOrEmpty(ControlTowerFilter.TransportMode))
        {
            listQuery.Add(MatchByTransportMode);
        }
        if (!string.IsNullOrEmpty(ControlTowerFilter.ContainerMode))
        {
            listQuery.Add(MatchByContainerMode);
        }
        listQuery.Add(StageUnwindDebtor);
        listQuery.Add(StageGroupWithPeriod("Previous"));
        listQuery.Add(StageProjectionWithUnit);

        return listQuery;
    }

    override
    public List<BsonDocument> BuildQuery()
    {

        Pipeline.Add(StageInitialFilter);
        Pipeline.Add(StageBaseProjection);
        Pipeline.Add(StageProjectionWithFilter);
        Pipeline.Add(StageAddField);
        Pipeline.Add(StageMatchDateRange(StartDate, EndDate));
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
        Pipeline.Add(StageUnwindDebtor);
        Pipeline.Add(StageGroupWithPeriod("Current"));
        Pipeline.Add(StageProjectionWithUnit);
        Pipeline.Add(UnionWith(PrevStartDate,PrevEndDate));
        Pipeline.Add(StageGroupAll);
        Pipeline.Add(StageProjectionCurrentAndPrevious);

        return Pipeline;
    }

    #endregion






}