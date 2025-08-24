using CargowiseLibrary.UniversalShipment;
using LogisticalApi.Dtos;
using MongoDB.Bson;

public class ControlTowerOverviewAggregationQuery
{
    private string _countryCode = string.Empty;
    private string _currencyCode = string.Empty;
    private ControlTowerFilterDto? _controlTowerfilter;
    private DateType _dateType;
    private DateTime _startDate;
    private DateTime _endDate;
    private List<BsonDocument> _pipeline;
    public ControlTowerOverviewAggregationQuery(ControlTowerFilterDto? controlTowerfilter, DateType dateType, string countryCode
        , string startDate, string endDate, string currencyCode) 
    {
        this._controlTowerfilter = controlTowerfilter;
        this._dateType = dateType;
        this._countryCode = countryCode;
        this._currencyCode = currencyCode;
        this._startDate = DateTime.Parse(startDate);
        this._endDate = DateTime.Parse(endDate);
        this._pipeline = new List<BsonDocument>();
    }

    public ControlTowerFilterDto ControlTowerFilter
    {
        get
        {
            if (_controlTowerfilter != null)
                return _controlTowerfilter;
            else
            {
                // default value if filter empty
                _controlTowerfilter = new ControlTowerFilterDto();
                _controlTowerfilter.ShipmentEvent = new ShipmentEvent { IMP = true };
                _controlTowerfilter.Company = string.Empty;
                _controlTowerfilter.ContainerMode = string.Empty;
                _controlTowerfilter.TransportMode = string.Empty;
                return _controlTowerfilter;
            }

        }
    }

    public List<BsonDocument> Pipeline
    {
        get
        {
            return _pipeline;
        }
    }

    public DateTime StartDate
    {
        get
        {
            return _startDate;
        }
    }

    public DateTime EndDate
    {
        get
        {
            return _endDate;
        }
    }

    public DateTime PrevStartDate
    {
        get
        {
            DateTime prevStartDate = _startDate.AddYears(-1);
            return prevStartDate;
        }
    }

    public DateTime PrevEndDate
    {
        get
        {
            DateTime prevEndDate = _endDate.AddYears(-1);
            return prevEndDate;
        }
    }


    public string CountryCode { get { return _countryCode; } }
    public string Currency { get { return _currencyCode; } }
    public DateType DateType { get { return _dateType; } }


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
    public BsonDocument StageInitialFilter
    {
        get{
            return new BsonDocument("$match", 
                    new BsonDocument("$and", 
                    new BsonArray
                    {
                        new BsonDocument("UniversalShipmentData.Shipment.SubShipmentCollection.DateCollection", 
                        new BsonDocument("$elemMatch", 
                        new BsonDocument
                                {
                                    { "Type", DateType }, 
                                    { "Value", new BsonDocument("$ne", "") }
                                })),
                        new BsonDocument("UniversalShipmentData.Shipment.DataContext.Company.Country.Code", CountryCode),
                        new BsonDocument("UniversalShipmentData.Shipment.SubShipmentCollection.JobCosting.Currency.Code", Currency)
                    }));
        }
    }
    private BsonDocument StageProjectionBase
    {
        get
        {
            return  new BsonDocument("$project", 
                    new BsonDocument
                        {
                            { "JobCosting", 
                                new BsonDocument("$mergeObjects", "$UniversalShipmentData.Shipment.SubShipmentCollection.JobCosting") }, 
                            { "DateCollection", 
                                new BsonDocument("$mergeObjects", 
                                new BsonDocument("$reduce", 
                                new BsonDocument
                                    {
                                        { "input", 
                                            new BsonDocument("$map", 
                                            new BsonDocument
                                            {
                                                { "input", "$UniversalShipmentData.Shipment.SubShipmentCollection.DateCollection" }, 
                                                { "as", "item" }, 
                                                { "in", 
                                                    new BsonDocument("$filter", 
                                                    new BsonDocument
                                                    {
                                                        { "input", "$$item" }, 
                                                        { "as", "itemColumn" }, 
                                                        { "cond", 
                                                            new BsonDocument("$eq", 
                                                            new BsonArray
                                                            {
                                                                "$$itemColumn.Type",
                                                                DateType
                                                            }) }
                                                    }) }
                                            }) }, 
                                        { "initialValue", new BsonArray() }, 
                                        { "in", 
                                            new BsonDocument("$concatArrays", 
                                            new BsonArray
                                            {
                                                "$$value",
                                                "$$this"
                                            }) }
                                    })) }
                        });
        }
    }

    private BsonDocument StageAddDateFilter
    {
        get
        {
            return new BsonDocument("$addFields", 
                    new BsonDocument("DateFilter", 
                    new BsonDocument("$dateFromString", 
                    new BsonDocument("dateString", "$DateCollection.Value"))));
        }
    }

    private BsonDocument StageProjectionWithAmount
    {
        get
        {
            return new BsonDocument("$project", 
                    new BsonDocument
                        {
                            { "JobCosting", 1 }, 
                            { "ChargeLineCollection", "$JobCosting.ChargeLineCollection" }, 
                            { "SellLocalAmount", 
                                new BsonDocument("$sum", 
                                new BsonDocument("$map", 
                                new BsonDocument
                                    {
                                        { "input", "$JobCosting.ChargeLineCollection" }, 
                                        { "as", "item" }, 
                                        { "in", 
                                            new BsonDocument("$toDouble", "$$item.SellLocalAmount") }
                                    })) }, 
                            { "CostLocalAmount", 
                                    new BsonDocument("$sum", 
                                    new BsonDocument("$map", 
                                    new BsonDocument
                                    {
                                        { "input", "$JobCosting.ChargeLineCollection" }, 
                                        { "as", "item" }, 
                                        { "in", 
                                        new BsonDocument("$toDouble", "$$item.CostLocalAmount") }
                                    })) }, 
                            { "DateFilter", 1 }
                        });
        }
    }

    private BsonDocument StageFilterByRangeDate(DateTime startDate, DateTime endDate)
    {
        return new BsonDocument("$match", 
                new BsonDocument("DateFilter", 
                new BsonDocument
                {
                    { "$gte", startDate }, 
                    { "$lte", endDate }
                }
            ));

    }

    private BsonDocument StageGroupPeriod(string period)
    {
        return new BsonDocument("$group", 
                new BsonDocument
                    {
                        { "_id", period }, 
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
                        { "Shipment", new BsonDocument("$count", new BsonDocument()) }
                    });
        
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
        listQuery.Add(StageProjectionBase);
        listQuery.Add(StageAddDateFilter);
        listQuery.Add(StageProjectionWithAmount);
        listQuery.Add(StageFilterByRangeDate(startDate, endDate));
        listQuery.Add(StageGroupPeriod("Previous"));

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
                            { "items", 
                                new BsonDocument("$push", 
                                new BsonDocument
                                {
                                    { "Period", "$_id" }, 
                                    { "Revenue", "$Revenue" }, 
                                    { "Cost", "$Cost" }, 
                                    { "Gp", "$Gp" }, 
                                    { "Shipment", "$Shipment" }
                                }) 
                            }
                        });
        }
    }

    private BsonDocument StageProjectionWithPeriod
    {
        get
        {
            return new BsonDocument("$project", 
    new BsonDocument
        {
            { "_id", 0 }, 
            { "Current", 
                new BsonDocument("$mergeObjects", 
                new BsonDocument("$filter", 
                new BsonDocument
                {
                    { "input", "$items" }, 
                    { "as", "item" }, 
                    { "cond", 
                        new BsonDocument("$eq", 
                        new BsonArray
                        {
                            "$$item.Period",
                            "Current"
                        }) }
                })) 
            }, 
            { "Previous", 
                new BsonDocument("$mergeObjects", 
                new BsonDocument("$filter", 
                new BsonDocument
                {
                    { "input", "$items" }, 
                    { "as", "item" }, 
                    { "cond", 
                        new BsonDocument("$eq", 
                        new BsonArray
                        {
                            "$$item.Period",
                            "Previous"
                        }) }
                })) 
            }
        });
        }
    }

    private BsonDocument StageProjectionWithChanges
    {
        get
        {
            return new BsonDocument("$project", 
    new BsonDocument
        {
            { "Current", 1 }, 
            { "Previous", 1 }, 
            { "Change", 
    new BsonDocument
            {
                { "Shipment", 
    new BsonDocument
                {
                    { "Value", 
    new BsonDocument("$subtract", 
    new BsonArray
                        {
                            new BsonDocument("$ifNull", 
                            new BsonArray
                                {
                                    "$Current.Shipment",
                                    0
                                }),
                            new BsonDocument("$ifNull", 
                            new BsonArray
                                {
                                    "$Previous.Shipment",
                                    0
                                })
                        }) }, 
                    { "Percent", 
    new BsonDocument("$cond", 
    new BsonDocument
                        {
                            { "if", 
    new BsonDocument("$and", 
    new BsonArray
                                {
                                    new BsonDocument("$eq", 
                                    new BsonArray
                                        {
                                            new BsonDocument("$ifNull", 
                                            new BsonArray
                                                {
                                                    "$Previous.Shipment",
                                                    0
                                                }),
                                            0
                                        }),
                                    new BsonDocument("$gt", 
                                    new BsonArray
                                        {
                                            new BsonDocument("$ifNull", 
                                            new BsonArray
                                                {
                                                    "$Current.Shipment",
                                                    0
                                                }),
                                            0
                                        })
                                }) }, 
                            { "then", 100.0 }, 
                            { "else", 
    new BsonDocument("$cond", 
    new BsonDocument
                                {
                                    { "if", 
    new BsonDocument("$and", 
    new BsonArray
                                        {
                                            new BsonDocument("$gt", 
                                            new BsonArray
                                                {
                                                    new BsonDocument("$ifNull", 
                                                    new BsonArray
                                                        {
                                                            "$Previous.Shipment",
                                                            0
                                                        }),
                                                    0
                                                }),
                                            new BsonDocument("$gt", 
                                            new BsonArray
                                                {
                                                    new BsonDocument("$ifNull", 
                                                    new BsonArray
                                                        {
                                                            "$Current.Shipment",
                                                            0
                                                        }),
                                                    0
                                                })
                                        }) }, 
                                    { "then", 
    new BsonDocument("$multiply", 
    new BsonArray
                                        {
                                            new BsonDocument("$divide", 
                                            new BsonArray
                                                {
                                                    new BsonDocument("$subtract", 
                                                    new BsonArray
                                                        {
                                                            "$Current.Shipment",
                                                            "$Previous.Shipment"
                                                        }),
                                                    "$Previous.Shipment"
                                                }),
                                            100.0
                                        }) }, 
                                    { "else", 0.0 }
                                }) }
                        }) }
                } }, 
                { "Revenue", 
    new BsonDocument
                {
                    { "Value", 
    new BsonDocument("$subtract", 
    new BsonArray
                        {
                            new BsonDocument("$ifNull", 
                            new BsonArray
                                {
                                    "$Current.Revenue",
                                    0
                                }),
                            new BsonDocument("$ifNull", 
                            new BsonArray
                                {
                                    "$Previous.Revenue",
                                    0
                                })
                        }) }, 
                    { "Percent", 
    new BsonDocument("$cond", 
    new BsonDocument
                        {
                            { "if", 
    new BsonDocument("$and", 
    new BsonArray
                                {
                                    new BsonDocument("$eq", 
                                    new BsonArray
                                        {
                                            new BsonDocument("$ifNull", 
                                            new BsonArray
                                                {
                                                    "$Previous.Revenue",
                                                    0
                                                }),
                                            0
                                        }),
                                    new BsonDocument("$gt", 
                                    new BsonArray
                                        {
                                            new BsonDocument("$ifNull", 
                                            new BsonArray
                                                {
                                                    "$Current.Revenue",
                                                    0
                                                }),
                                            0
                                        })
                                }) }, 
                            { "then", 100.0 }, 
                            { "else", 
    new BsonDocument("$cond", 
    new BsonDocument
                                {
                                    { "if", 
    new BsonDocument("$and", 
    new BsonArray
                                        {
                                            new BsonDocument("$gt", 
                                            new BsonArray
                                                {
                                                    new BsonDocument("$ifNull", 
                                                    new BsonArray
                                                        {
                                                            "$Previous.Revenue",
                                                            0
                                                        }),
                                                    0
                                                }),
                                            new BsonDocument("$gt", 
                                            new BsonArray
                                                {
                                                    new BsonDocument("$ifNull", 
                                                    new BsonArray
                                                        {
                                                            "$Current.Revenue",
                                                            0
                                                        }),
                                                    0
                                                })
                                        }) }, 
                                    { "then", 
    new BsonDocument("$multiply", 
    new BsonArray
                                        {
                                            new BsonDocument("$divide", 
                                            new BsonArray
                                                {
                                                    new BsonDocument("$subtract", 
                                                    new BsonArray
                                                        {
                                                            "$Current.Revenue",
                                                            "$Previous.Revenue"
                                                        }),
                                                    "$Previous.Revenue"
                                                }),
                                            100.0
                                        }) }, 
                                    { "else", 0.0 }
                                }) }
                        }) }
                } }, 
                { "Gp", 
    new BsonDocument
                {
                    { "Value", 
    new BsonDocument("$subtract", 
    new BsonArray
                        {
                            new BsonDocument("$ifNull", 
                            new BsonArray
                                {
                                    "$Current.Gp",
                                    0
                                }),
                            new BsonDocument("$ifNull", 
                            new BsonArray
                                {
                                    "$Previous.Gp",
                                    0
                                })
                        }) }, 
                    { "Percent", 
    new BsonDocument("$cond", 
    new BsonDocument
                        {
                            { "if", 
    new BsonDocument("$and", 
    new BsonArray
                                {
                                    new BsonDocument("$eq", 
                                    new BsonArray
                                        {
                                            new BsonDocument("$ifNull", 
                                            new BsonArray
                                                {
                                                    "$Previous.Gp",
                                                    0
                                                }),
                                            0
                                        }),
                                    new BsonDocument("$gt", 
                                    new BsonArray
                                        {
                                            new BsonDocument("$ifNull", 
                                            new BsonArray
                                                {
                                                    "$Current.Gp",
                                                    0
                                                }),
                                            0
                                        })
                                }) }, 
                            { "then", 100.0 }, 
                            { "else", 
    new BsonDocument("$cond", 
    new BsonDocument
                                {
                                    { "if", 
    new BsonDocument("$and", 
    new BsonArray
                                        {
                                            new BsonDocument("$gt", 
                                            new BsonArray
                                                {
                                                    new BsonDocument("$ifNull", 
                                                    new BsonArray
                                                        {
                                                            "$Previous.Gp",
                                                            0
                                                        }),
                                                    0
                                                }),
                                            new BsonDocument("$gt", 
                                            new BsonArray
                                                {
                                                    new BsonDocument("$ifNull", 
                                                    new BsonArray
                                                        {
                                                            "$Current.Gp",
                                                            0
                                                        }),
                                                    0
                                                })
                                        }) }, 
                                    { "then", 
    new BsonDocument("$multiply", 
    new BsonArray
                                        {
                                            new BsonDocument("$divide", 
                                            new BsonArray
                                                {
                                                    new BsonDocument("$subtract", 
                                                    new BsonArray
                                                        {
                                                            "$Current.Gp",
                                                            "$Previous.Gp"
                                                        }),
                                                    "$Previous.Gp"
                                                }),
                                            100.0
                                        }) }, 
                                    { "else", 0.0 }
                                }) }
                        }) }
                } }
            } }
        });
        }
    }

    private BsonDocument StageSorting
    {
        get{
            var key = ControlTowerFilter.DataCategory switch
            {
                { Shipments: true } => "Current.Shipment",
                { Revenue: true } => "Current.Revenue",
                { GrossProfit: true } => "Current.Gp",
                _ => "Current.Volume"
            };

            return new BsonDocument("$sort", new BsonDocument
            {
                { key, -1 },
                { "Name", 1 }
            });
        }
    }
    public List<BsonDocument> BuildQuery()
    {
        Pipeline.Add(StageInitialFilter);
        Pipeline.Add(StageProjectionBase);
        Pipeline.Add(StageAddDateFilter);
        Pipeline.Add(StageProjectionWithAmount);
        Pipeline.Add(StageFilterByRangeDate(StartDate, EndDate));
        Pipeline.Add(StageGroupPeriod("Current"));
        Pipeline.Add(StageUnionWith(PrevStartDate,PrevEndDate));
        Pipeline.Add(StageGroupAll);
        Pipeline.Add(StageProjectionWithPeriod);
        Pipeline.Add(StageProjectionWithChanges);

        return Pipeline;
    }
    #endregion




}