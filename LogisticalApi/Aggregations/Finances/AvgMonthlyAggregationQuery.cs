using CargowiseLibrary.UniversalTransaction;
using LogisticalApi.Dtos;
using MongoDB.Bson;
using NLog.LayoutRenderers;

public class AvgMonthlyAggregationQuery : ProfitAndLostAggregationQuery
{
    private readonly string CONSIGNOR = "ConsignorDocumentaryAddress";
    private readonly string CONSIGNEE = "ConsigneeDocumentaryAddress";
    private const string PERIOD_CURRENT = "Current";
    private const string PERIOD_PREVIOUS = "Previous";
    private DateTime _dateSource;
    private string _currencyCode = string.Empty;
    private string _accountCode = string.Empty;
    private string _countryCode = string.Empty;
    private ControlTowerFilterDto? _controlTowerfilter;
    private DateType _dateType;
    private DateTime _startDate;
    private DateTime _endDate;
    private List<BsonDocument> _pipeline;
    private List<string> glAccounts = new List<string>();
    public AvgMonthlyAggregationQuery(ControlTowerFilterDto? controlTowerfilter, DateType dateType,
    string countryCode, string startDate, string endDate, string currencyCode, string accountCode)
    : base(controlTowerfilter, dateType, countryCode, startDate, endDate, currencyCode, accountCode)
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

    #region main query

    
   private BsonDocument StageGroupPeriod(string period)
    {
        return new BsonDocument("$group",
                new BsonDocument
                    {
                        { "_id",
                            new BsonDocument
                                {
                                    { "Month",
                                    new BsonDocument("$month", "$JobKey.JobRecognitionDate") },
                                    { "Year",
                                    new BsonDocument("$year", "$JobKey.JobRecognitionDate") },
                                    { "Period", period }
                                }
                        },
                        { "Value",
                            new BsonDocument("$sum",
                                new BsonDocument("$toDouble", "$JobKey.LocalAmount"))
                        },
                        { "Avg",
                            new BsonDocument("$avg",
                                new BsonDocument("$toDouble", "$JobKey.LocalAmount"))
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
                            { "Label",
                                new BsonDocument("$concat",
                                new BsonArray
                                {
                                    new BsonDocument("$toString", "$_id.Year"),
                                    "-",
                                    new BsonDocument("$toString", "$_id.Month")
                                }) },
                            { "Currency", Currency },
                            { "Period", "$_id.Period" },
                            { "Value", 1 },
                            { "Avg", 1 }
                        });
        }
    }
    private BsonDocument UnionWith(DateTime startDate, DateTime endDate)
    {

        return new BsonDocument("$unionWith",
                new BsonDocument
                {
                        { "coll", "UniversalTransaction" },
                        { "pipeline",
                            new BsonArray(QueryUnionWith(startDate,endDate))
                        }
                });

    }
    private List<BsonDocument> QueryUnionWith(DateTime startDate, DateTime endDate)
    {
        List<BsonDocument> listQuery = new List<BsonDocument>();

        listQuery.Add(StageInitializeFilterDocument);
        listQuery.Add(StageProjectionBase);
        listQuery.Add(StageUnwindJobKey);
        listQuery.Add(StageProjectionShipmentMatchingJobKey);
        listQuery.Add(StageProjectionFilterEvent);
        listQuery.Add(StageMatchDateAndCurrency(startDate,endDate, Currency));
        listQuery.Add(this.StageGroupPeriod(PERIOD_CURRENT));
        listQuery.Add(this.StageProjectionWithPeriod);
        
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
                                    { "Currency", "$Currency" },
                                    { "Period", "$Period" },
                                    { "Value", "$Value" },
                                    { "Label", "$Label" },
                                    { "Avg", "$Avg" }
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
                            { "Current", 1 },
                            { "Previous", 1 },
                            { "TotalCurrentAvg",
                                new BsonDocument("$toDouble",
                                new BsonDocument("$sum",
                                new BsonDocument("$ifNull",
                                new BsonArray
                                {
                                    "$Current.Avg",
                                    0.0
                                }))) },
                            { "TotalPreviousAvg",
                                new BsonDocument("$toDouble",
                                new BsonDocument("$sum",
                                new BsonDocument("$ifNull",
                                new BsonArray
                                {
                                    "$Previous.Avg",
                                    0.0
                                }))) }
                        });
        }
    }
    
    public List<BsonDocument> BuildQuery()
    {

        Pipeline.Add(StageInitializeFilterDocument);
        Pipeline.Add(StageProjectionBase);
        Pipeline.Add(StageUnwindJobKey);
        Pipeline.Add(StageProjectionShipmentMatchingJobKey);
        Pipeline.Add(StageProjectionFilterEvent);
        Pipeline.Add(StageMatchDateAndCurrency(StartDate,EndDate, Currency));
        Pipeline.Add(this.StageGroupPeriod(PERIOD_CURRENT));
        Pipeline.Add(this.StageProjectionWithPeriod);

        Pipeline.Add(UnionWith(PrevStartDate, PrevEndDate));
        Pipeline.Add(StageGroupAll);
        Pipeline.Add(StageProjectionPeriod);
        Pipeline.Add(StageProjectionChanges);

        return Pipeline;
    }

    #endregion




}