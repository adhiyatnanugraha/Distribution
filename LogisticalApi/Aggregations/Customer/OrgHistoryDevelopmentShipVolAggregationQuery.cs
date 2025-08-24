using CargowiseLibrary.UniversalShipment;
using LogisticalApi.Dtos;
using MongoDB.Bson;

public class OrgHistoryDevelopmentShipVolAggregationQuery : CustomerAggregationQuery
{
    private readonly string CONSIGNOR = "ConsignorDocumentaryAddress";
    private readonly string CONSIGNEE = "ConsigneeDocumentaryAddress";
    private const string PERIOD_CURRENT = "Current";
    private const string PERIOD_PREVIOUS = "Previous";
    private string _companyName = string.Empty;

    public OrgHistoryDevelopmentShipVolAggregationQuery(ControlTowerFilterDto? controlTowerfilter, DateType dateType,
    string countryCode, string startDate, string endDate,string companyName, string currencyCode) : 
    base(controlTowerfilter, dateType, countryCode, startDate, endDate,currencyCode)
    {
        this._companyName = companyName;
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

    private BsonDocument StageProjectionBase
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

    private BsonDocument StageMatchDebtor(string debtorCode)
    {
        return new BsonDocument("$match", 
                new BsonDocument("Debtor", debtorCode));
    }

    private BsonDocument StageGroupByPeriod(string period)
    {
        return new BsonDocument("$group", 
                new BsonDocument
                    {
                        { "_id", 
                        new BsonDocument
                        {
                            { "Period", "Current" }, 
                            { "Year", 
                                new BsonDocument("$year", "$DateFilter") }, 
                            { "Month", 
                                new BsonDocument("$month", "$DateFilter") }
                        } }, 
                        { "Shipment", 
                            new BsonDocument("$count", 
                            new BsonDocument()) }, 
                        { "Volume", 
                            new BsonDocument("$sum", 
                            new BsonDocument("$toDouble", "$Volume")) }
                    });
    }
    private BsonDocument StageProjectionWithLabel
    {
        get
        {
            return new BsonDocument("$project", 
                    new BsonDocument
                        {
                            { "_id", 0 }, 
                            { "Period", "$_id.Period" }, 
                            { "Label", 
                                new BsonDocument("$concat", 
                                new BsonArray
                                {
                                    new BsonDocument("$toString", "$_id.Year"),
                                    "-",
                                    new BsonDocument("$toString", "$_id.Month")
                                }) }, 
                            { "Shipment", 
                                    new BsonDocument("$toInt", 
                                    new BsonDocument("$ifNull", 
                                    new BsonArray
                                    {
                                        "$Shipment",
                                        0
                                    })) }, 
                            { "Revenue", 
                                    new BsonDocument("$toDouble", 
                                    new BsonDocument("$ifNull", 
                                    new BsonArray
                                    {
                                        "$Revenue",
                                        0
                                    })) }, 
                            { "Gp", 
                                    new BsonDocument("$toDouble", 
                                    new BsonDocument("$ifNull", 
                                    new BsonArray
                                    {
                                        "$Gp",
                                        0
                                    })) }, 
                            { "Volume", 
                                    new BsonDocument("$toDouble", 
                                    new BsonDocument("$ifNull", 
                                    new BsonArray
                                    {
                                        "$Volume",
                                        0
                                    })) }
                        });
        }
    }

     private BsonDocument UnionWith
    {
        get
        {
            return new BsonDocument("$unionWith",
                    new BsonDocument
                    {
                        { "coll", "UniversalShipments" },
                        { "pipeline",
                            new BsonArray( QueryUnionWith(PrevStartDate,PrevEndDate))
                        }
                    });
        }
    }

    private BsonDocument StageGroupAllItem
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
                                    { "Label", "$Label" }, 
                                    { "Shipment", "$Shipment" }, 
                                    { "Revenue", "$Revenue" }, 
                                    { "Gp", "$Gp" }, 
                                    { "Volume", "$Volume" }
                                }) }
                        });
        }
    }
    private BsonDocument StageProjectionCurrentPrevious
    {
        get
        {
            return new BsonDocument("$project", 
                    new BsonDocument
                        {
                            { "Currents", 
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
    private BsonDocument StageProjectionChanges
    {
        get
        {
            return new BsonDocument("$project", 
                    new BsonDocument
                        {
                            { "Currents", 1 }, 
                            { "Previous", 1 }, 
                            { "AvgShipment", 
                    new BsonDocument("$ifNull", 
                    new BsonArray
                                {
                                    new BsonDocument("$avg", "$Currents.Shipment"),
                                    0.0
                                }) }, 
                            { "AvgRevenue", 
                    new BsonDocument("$ifNull", 
                    new BsonArray
                                {
                                    new BsonDocument("$avg", "$Currents.Revenue"),
                                    0.0
                                }) }, 
                            { "AvgGp", 
                    new BsonDocument("$ifNull", 
                    new BsonArray
                                {
                                    new BsonDocument("$avg", "$Currents.Gp"),
                                    0.0
                                }) }, 
                            { "AvgVolume", 
                    new BsonDocument("$ifNull", 
                    new BsonArray
                                {
                                    new BsonDocument("$avg", "$Currents.Volume"),
                                    0.0
                                }) }, 
                            { "Changes", 
                    new BsonDocument
                            {
                                { "Shipment", 
                    new BsonDocument("$cond", 
                    new BsonDocument
                                    {
                                        { "if", 
                    new BsonDocument("$eq", 
                    new BsonArray
                                            {
                                                "$Currents.Shipment",
                                                new BsonArray()
                                            }) }, 
                                        { "then", 0 }, 
                                        { "else", 
                    new BsonDocument("$subtract", 
                    new BsonArray
                                            {
                                                new BsonDocument("$ifNull", 
                                                new BsonArray
                                                    {
                                                        new BsonDocument("$sum", "$Currents.Shipment"),
                                                        0
                                                    }),
                                                new BsonDocument("$ifNull", 
                                                new BsonArray
                                                    {
                                                        new BsonDocument("$sum", "$Previous.Shipment"),
                                                        0
                                                    })
                                            }) }
                                    }) }, 
                                { "Volume", 
                    new BsonDocument("$cond", 
                    new BsonDocument
                                    {
                                        { "if", 
                    new BsonDocument("$eq", 
                    new BsonArray
                                            {
                                                "$Currents.Volume",
                                                new BsonArray()
                                            }) }, 
                                        { "then", 0.0 }, 
                                        { "else", 
                    new BsonDocument("$subtract", 
                    new BsonArray
                                            {
                                                new BsonDocument("$ifNull", 
                                                new BsonArray
                                                    {
                                                        new BsonDocument("$sum", "$Currents.Volume"),
                                                        0.0
                                                    }),
                                                new BsonDocument("$ifNull", 
                                                new BsonArray
                                                    {
                                                        new BsonDocument("$sum", "$Previous.Volume"),
                                                        0.0
                                                    })
                                            }) }
                                    }) }, 
                                { "Revenue", 
                    new BsonDocument("$cond", 
                    new BsonDocument
                                    {
                                        { "if", 
                    new BsonDocument("$eq", 
                    new BsonArray
                                            {
                                                "$Currents.Revenue",
                                                new BsonArray()
                                            }) }, 
                                        { "then", 0.0 }, 
                                        { "else", 
                    new BsonDocument("$subtract", 
                    new BsonArray
                                            {
                                                new BsonDocument("$ifNull", 
                                                new BsonArray
                                                    {
                                                        new BsonDocument("$sum", "$Currents.Revenue"),
                                                        0.0
                                                    }),
                                                new BsonDocument("$ifNull", 
                                                new BsonArray
                                                    {
                                                        new BsonDocument("$sum", "$Previous.Revenue"),
                                                        0.0
                                                    })
                                            }) }
                                    }) }, 
                                { "Gp", 
                    new BsonDocument("$cond", 
                    new BsonDocument
                                    {
                                        { "if", 
                    new BsonDocument("$eq", 
                    new BsonArray
                                            {
                                                "$Currents.Gp",
                                                new BsonArray()
                                            }) }, 
                                        { "then", 0.0 }, 
                                        { "else", 
                    new BsonDocument("$subtract", 
                    new BsonArray
                                            {
                                                new BsonDocument("$ifNull", 
                                                new BsonArray
                                                    {
                                                        new BsonDocument("$sum", "$Currents.Gp"),
                                                        0.0
                                                    }),
                                                new BsonDocument("$ifNull", 
                                                new BsonArray
                                                    {
                                                        new BsonDocument("$sum", "$Previous.Gp"),
                                                        0.0
                                                    })
                                            }) }
                                    }) }
                            } }
                        });
        }
    }

    private List<BsonDocument> QueryUnionWith(DateTime startDate, DateTime endDate)
    {
        List<BsonDocument> listQuery = new List<BsonDocument>();

        listQuery.Add(StageInitialFilter);
        listQuery.Add(StageProjectionBase);
        listQuery.Add(StageProjectionWithFilter);
        listQuery.Add(StageAddField);
        listQuery.Add(StageMatchDateRange(startDate, endDate));

        listQuery.Add(StageUnwindDebtor);
        listQuery.Add(StageMatchDebtor(_companyName));
        listQuery.Add(StageGroupByPeriod(PERIOD_PREVIOUS));
        listQuery.Add(StageProjectionWithLabel);
        
        return listQuery;
    }

    override
    public List<BsonDocument> BuildQuery()
    {
        // current
        Pipeline.Add(StageInitialFilter);
        Pipeline.Add(StageProjectionBase);
        Pipeline.Add(StageProjectionWithFilter);
        Pipeline.Add(StageAddField);
        Pipeline.Add(StageMatchDateRange(StartDate, EndDate));
        Pipeline.Add(StageUnwindDebtor);
        Pipeline.Add(StageMatchDebtor(_companyName));
        Pipeline.Add(StageGroupByPeriod(PERIOD_CURRENT));
        Pipeline.Add(StageProjectionWithLabel);
        Pipeline.Add(UnionWith);
        Pipeline.Add(StageGroupAllItem);
        Pipeline.Add(StageProjectionCurrentPrevious);
        Pipeline.Add(StageProjectionChanges);

        return Pipeline;
    }

    #endregion






}