using Amazon.S3.Model;
using CargowiseLibrary.UniversalShipment;
using LogisticalApi.Dtos;
using MongoDB.Bson;

public class OrgHistoryDevelopmentAggregationQuery : OverallCustListRevGpAggregationQuery
{
    private readonly string CONSIGNOR = "ConsignorDocumentaryAddress";
    private readonly string CONSIGNEE = "ConsigneeDocumentaryAddress";
    private const string PERIOD_CURRENT = "Current";
    private const string PERIOD_PREVIOUS = "Previous";
    private string _companyName = string.Empty;
    public OrgHistoryDevelopmentAggregationQuery(ControlTowerParameter parameter, string companyName) :
    base(parameter)
    {
        this._companyName = companyName;
    }

    public string Debtor
    {
        get { return _companyName; }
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
                );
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

    private BsonDocument StageMatchDebtor
    {
        get
        {
            return new BsonDocument("$match", new BsonDocument("Debtor", Debtor));
        }
    }


    private BsonDocument StageAddDateField
    {
        get
        {
            return new BsonDocument("$addFields",
                    new BsonDocument("DateFilter",
                    new BsonDocument("$dateFromString",
                    new BsonDocument("dateString", "$DateCollection.Value"))));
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
                                { "Year",
                                    new BsonDocument("$year", "$DateFilter") },
                                { "Month",
                                    new BsonDocument("$month", "$DateFilter") },
                                { "Unit", "$VolumeUnit" }
                            }
                        },
                        { "Revenue",
                            new BsonDocument("$sum", "$SellLocalAmount") },
                        { "Gp",
                            new BsonDocument("$sum",
                            new BsonDocument("$subtract",
                                new BsonArray
                                {
                                    "$SellLocalAmount",
                                    "$CostLocalAmount"
                                }))
                        },
                        { "Volume",
                            new BsonDocument("$sum",
                            new BsonDocument("$toDouble", "$Volume"))
                        },
                        { "Shipment",
                            new BsonDocument("$count",
                            new BsonDocument())
                        }
                    });
    }

    private BsonDocument StageProjectionWithPeriod
    {
        get
        {
            return new BsonDocument("$project", 
                    new BsonDocument
                        {
                            { "_id", 0 }, 
                            { "Period", "$_id.Period" }, 
                            { "Year", "$_id.Year" }, 
                            { "Month", "$_id.Month" }, 
                            { "Revenue", "$Revenue" }, 
                            { "Gp", "$Gp" }, 
                            { "Volume", "$Volume" }, 
                            { "Shipment", "$Shipment" }, 
                            { "VolumeUnit", "$_id.Unit" }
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
                            new BsonArray( QueryUnionWith(startDate,endDate))
                        }
                });

    }


    private List<BsonDocument> QueryUnionWith(DateTime startDate, DateTime endDate)
    {
        List<BsonDocument> listQuery = new List<BsonDocument>();
        listQuery.Add(StageInitialFilter);
        listQuery.Add(StageProjectionBase);
        listQuery.Add(StageProjectionBaseCustomer);
        listQuery.Add(StageProjectionWithFilter);
        listQuery.Add(StageMatchDebtor);
        listQuery.Add(StageAddDateField);
        listQuery.Add(StageMatchDateRange(startDate, endDate));
        listQuery.Add(StageGroupWithPeriod(PERIOD_PREVIOUS));
        listQuery.Add(StageProjectionWithPeriod);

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
                                    { "Year", "$Year" }, 
                                    { "Month", "$Month" }, 
                                    { "Revenue", "$Revenue" }, 
                                    { "Gp", "$Gp" }, 
                                    { "Volume", "$Volume" }, 
                                    { "Shipment", "$Shipment" }, 
                                    { "VolumeUnit", "$VolumeUnit" }
                                }) }
                        });
        }
    }

    private BsonDocument StageProjectionAll
    {
        get
        {
            return new BsonDocument("$project", 
                    new BsonDocument
                        {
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
    public List<BsonDocument> BuildQuery()
    {
        List<BsonDocument> pipeline = new List<BsonDocument>();
        pipeline.Add(StageInitialFilter);
        pipeline.Add(StageProjectionBase);
        pipeline.Add(StageProjectionBaseCustomer);
        pipeline.Add(StageProjectionWithFilter);
        pipeline.Add(StageMatchDebtor);
        pipeline.Add(StageAddDateField);
        pipeline.Add(StageMatchDateRange(StartDate, EndDate));
        pipeline.Add(StageGroupWithPeriod(PERIOD_CURRENT));
        pipeline.Add(StageProjectionWithPeriod);
        pipeline.Add(UnionWith(PrevStartDate, PrevEndDate));
        pipeline.Add(StageGroupAll);
        pipeline.Add(StageProjectionAll);


        return pipeline;
    }

    #endregion




}