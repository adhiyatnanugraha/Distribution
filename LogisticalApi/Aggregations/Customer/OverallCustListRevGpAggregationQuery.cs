using CargowiseLibrary.UniversalShipment;
using LogisticalApi.Dtos;
using MongoDB.Bson;

public class OverallCustListRevGpAggregationQuery : SharedControlTowerAggregationQuery
{
    private readonly string CONSIGNOR = "ConsignorDocumentaryAddress";
    private readonly string CONSIGNEE = "ConsigneeDocumentaryAddress";
    private const string PERIOD_CURRENT = "Current";
    private const string PERIOD_PREVIOUS = "Previous";

    public OverallCustListRevGpAggregationQuery(ControlTowerParameter parameter) :
    base(parameter)
    {

    }

    #region filter by Shipment type {IMP, EXP, CROSS TRADE}

    private BsonDocument ImpCondition(string country)
    {

        return new BsonDocument("$and", new BsonArray
                    {
                        new BsonDocument("$gt",
                        new BsonArray
                            {
                                new BsonDocument("$size",
                                new BsonDocument("$filter",
                                    new BsonDocument
                                        {
                                            { "input", "$Organization" },
                                            { "as", "item" },
                                            { "cond",
                                                new BsonDocument("$and",
                                                new BsonArray
                                                {
                                                    new BsonDocument("$eq",
                                                    new BsonArray
                                                        {
                                                            "$$item.AddressType",
                                                            "ConsigneeDocumentaryAddress"
                                                        }),
                                                    new BsonDocument("$eq",
                                                    new BsonArray
                                                        {
                                                            "$$item.Country.Code",
                                                            country
                                                        })
                                                })
                                            }
                                        })),
                                0
                            }),
                        new BsonDocument("$gt",
                        new BsonArray
                            {
                                new BsonDocument("$size",
                                new BsonDocument("$filter",
                                new BsonDocument
                                        {
                                            { "input", "$Organization" },
                                            { "as", "item" },
                                            { "cond",
                                new BsonDocument("$and",
                                new BsonArray
                                                {
                                                    new BsonDocument("$eq",
                                                    new BsonArray
                                                        {
                                                            "$$item.AddressType",
                                                            "ConsignorDocumentaryAddress"
                                                        }),
                                                    new BsonDocument("$ne",
                                                    new BsonArray
                                                        {
                                                            "$$item.Country.Code",
                                                            country
                                                        })
                                                }) }
                                        })),
                                0
                            })
                    });

    }
    private BsonDocument ExpCondition(string country)
    {

        return new BsonDocument("$and", new BsonArray
                    {
                        new BsonDocument("$gt",
                        new BsonArray
                            {
                                new BsonDocument("$size",
                                new BsonDocument("$filter",
                                    new BsonDocument
                                        {
                                            { "input", "$Organization" },
                                            { "as", "item" },
                                            { "cond",
                                                new BsonDocument("$and",
                                                new BsonArray
                                                {
                                                    new BsonDocument("$eq",
                                                    new BsonArray
                                                        {
                                                            "$$item.AddressType",
                                                            "ConsigneeDocumentaryAddress"
                                                        }),
                                                    new BsonDocument("$ne",
                                                    new BsonArray
                                                        {
                                                            "$$item.Country.Code",
                                                            country
                                                        })
                                                })
                                            }
                                        })),
                                0
                            }),
                        new BsonDocument("$gt",
                        new BsonArray
                            {
                                new BsonDocument("$size",
                                new BsonDocument("$filter",
                                new BsonDocument
                                        {
                                            { "input", "$Organization" },
                                            { "as", "item" },
                                            { "cond",
                                new BsonDocument("$and",
                                new BsonArray
                                                {
                                                    new BsonDocument("$eq",
                                                    new BsonArray
                                                        {
                                                            "$$item.AddressType",
                                                            "ConsignorDocumentaryAddress"
                                                        }),
                                                    new BsonDocument("$eq",
                                                    new BsonArray
                                                        {
                                                            "$$item.Country.Code",
                                                            country
                                                        })
                                                }) }
                                        })),
                                0
                            })
                    });

    }

    private BsonDocument DomCondition(string country)
    {

        return new BsonDocument("$and", new BsonArray
                    {
                        new BsonDocument("$gt",
                        new BsonArray
                            {
                                new BsonDocument("$size",
                                new BsonDocument("$filter",
                                    new BsonDocument
                                        {
                                            { "input", "$Organization" },
                                            { "as", "item" },
                                            { "cond",
                                                new BsonDocument("$and",
                                                new BsonArray
                                                {
                                                    new BsonDocument("$eq",
                                                    new BsonArray
                                                        {
                                                            "$$item.AddressType",
                                                            "ConsigneeDocumentaryAddress"
                                                        }),
                                                    new BsonDocument("$eq",
                                                    new BsonArray
                                                        {
                                                            "$$item.Country.Code",
                                                            country
                                                        })
                                                })
                                            }
                                        })),
                                0
                            }),
                        new BsonDocument("$gt",
                        new BsonArray
                            {
                                new BsonDocument("$size",
                                new BsonDocument("$filter",
                                new BsonDocument
                                        {
                                            { "input", "$Organization" },
                                            { "as", "item" },
                                            { "cond",
                                new BsonDocument("$and",
                                new BsonArray
                                                {
                                                    new BsonDocument("$eq",
                                                    new BsonArray
                                                        {
                                                            "$$item.AddressType",
                                                            "ConsignorDocumentaryAddress"
                                                        }),
                                                    new BsonDocument("$eq",
                                                    new BsonArray
                                                        {
                                                            "$$item.Country.Code",
                                                            country
                                                        })
                                                }) }
                                        })),
                                0
                            })
                    });

    }

    private BsonDocument CrossCondition(string country)
    {

        return new BsonDocument("$and", new BsonArray
                    {
                        new BsonDocument("$gt",
                        new BsonArray
                            {
                                new BsonDocument("$size",
                                new BsonDocument("$filter",
                                    new BsonDocument
                                        {
                                            { "input", "$Organization" },
                                            { "as", "item" },
                                            { "cond",
                                                new BsonDocument("$and",
                                                new BsonArray
                                                {
                                                    new BsonDocument("$eq",
                                                    new BsonArray
                                                        {
                                                            "$$item.AddressType",
                                                            "ConsigneeDocumentaryAddress"
                                                        }),
                                                    new BsonDocument("$ne",
                                                    new BsonArray
                                                        {
                                                            "$$item.Country.Code",
                                                            country
                                                        })
                                                })
                                            }
                                        })),
                                0
                            }),
                        new BsonDocument("$gt",
                        new BsonArray
                            {
                                new BsonDocument("$size",
                                new BsonDocument("$filter",
                                new BsonDocument
                                        {
                                            { "input", "$Organization" },
                                            { "as", "item" },
                                            { "cond",
                                new BsonDocument("$and",
                                new BsonArray
                                                {
                                                    new BsonDocument("$eq",
                                                    new BsonArray
                                                        {
                                                            "$$item.AddressType",
                                                            "ConsignorDocumentaryAddress"
                                                        }),
                                                    new BsonDocument("$ne",
                                                    new BsonArray
                                                        {
                                                            "$$item.Country.Code",
                                                            country
                                                        })
                                                }) }
                                        })),
                                0
                            })
                    });

    }

    public BsonDocument ApplyMultiFilterAgent(List<BsonDocument> condition)
    {
        return new BsonDocument("$or", new BsonArray(condition));
    }
    private BsonDocument ConditionAgent(ShipmentEvent shipmentEvent)
    {
        List<BsonDocument> condition = new List<BsonDocument>();
        if (shipmentEvent != null)
        {

            if (shipmentEvent.IMP)
            {
                condition.Add(ImpCondition(CountryCode));
            }

            if (shipmentEvent.EXP)
            {
                condition.Add(ExpCondition(CountryCode));
            }

            if (shipmentEvent.Domestic)
            {
                condition.Add(DomCondition(CountryCode));
            }

            if (shipmentEvent.CrossTrade)
            {
                condition.Add(CrossCondition(CountryCode));
            }
        }

        return new BsonDocument("$or", new BsonArray(condition));

    }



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

    protected BsonDocument StageProjectionBaseCustomer
    {
        get
        {
            return new BsonDocument("$project",
                    new BsonDocument
                        {
                            { "ShipmentKey", "$Shipment.DataSourceCollection.Key" },
                            { "Organization", "$Shipment.OrganizationAddressCollection" },
                            { "TransportMode", "$Shipment.Shipment.TransportMode" },
                            { "ContainerMode", "$Shipment.Shipment.ContainerMode" },
                            { "DateCollection", "$Shipment.DateCollection" },
                            { "JobCosting", "$Shipment.JobCosting" },
                            { "Volume", "$Shipment.Shipment.TotalVolume" },
                            { "VolumeUnit", "$Shipment.Shipment.VolumeUnit" }
                        });
        }
    }

    protected BsonDocument StageProjectionWithFilter
    {
        get
        {
            return new BsonDocument("$project",
                    new BsonDocument
                        {
                            { "ShipmentKey", 1 },
                            {"FilterShipmentEvent",ConditionAgent(ControlTowerFilter.ShipmentEvent)},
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
                                            })
                                },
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
                            }
                        });
        }
    }

    protected BsonDocument StageAddField
    {
        get
        {
            return new BsonDocument("$addFields",
                    new BsonDocument("DateFilter",
                    new BsonDocument("$dateFromString",
                    new BsonDocument("dateString", "$DateCollection.Value"))));
        }
    }

    protected BsonDocument StageMatchDateRange(DateTime startDate, DateTime endDate)
    {

        return new BsonDocument("$match",
                new BsonDocument("$and",
                new BsonArray
                {
                    new BsonDocument("FilterShipmentEvent", true),
                    new BsonDocument("DateFilter",
                    new BsonDocument
                        {
                            { "$gte", startDate},
                            { "$lte", endDate }
                        })
                }));
    }


    protected BsonDocument StageGroupWithPeriod(string period)
    {
        return new BsonDocument("$group",
                new BsonDocument
                    {
                        { "_id",
                            new BsonDocument
                            {
                                { "Period", period },
                                { "Debtor", "$Debtor" },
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
    protected BsonDocument StageProjectionWithPeriod
    {
        get
        {
            return new BsonDocument("$project",
                    new BsonDocument
                        {
                            { "_id", 0 },
                            { "Period", "$_id.Period" },
                            { "Debtor",
                                new BsonDocument("$ifNull",
                                new BsonArray
                                            {
                                                "$_id.Debtor",
                                                new BsonArray()
                                            }) },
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
                            new BsonArray(QueryUnionWith(startDate,endDate))
                        }
                });

    }


    protected BsonDocument StageGroupAll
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
                                    { "Revenue",
                                        new BsonDocument("$toDouble", "$Revenue") },
                                    { "Gp",
                                        new BsonDocument("$toDouble", "$Gp") },
                                    { "Shipment", "$Shipment" },
                                    { "Volume",
                                        new BsonDocument("$toDouble", "$Volume") },
                                    { "VolumeUnit", "$VolumeUnit" }
                                }) }
                        });
        }
    }

    protected BsonDocument StageProjectionCurrentAndPrevious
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
        listQuery.Add(StageProjectionBase);
        listQuery.Add(StageProjectionBaseCustomer);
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

        listQuery.Add(StageGroupWithPeriod("Previous"));
        listQuery.Add(StageProjectionWithPeriod);

        return listQuery;
    }
    public List<BsonDocument> BuildQuery()
    {

        List<BsonDocument> pipeline = new List<BsonDocument>();
        pipeline.Add(StageInitialFilter);
        pipeline.Add(StageProjectionBase);
        pipeline.Add(StageProjectionBaseCustomer);
        pipeline.Add(StageProjectionWithFilter);
        pipeline.Add(StageAddField);
        pipeline.Add(StageMatchDateRange(StartDate, EndDate));
        if (!string.IsNullOrEmpty(ControlTowerFilter.Company))
        {
            pipeline.Add(MatchByCompanyName);
        }
        if (!string.IsNullOrEmpty(ControlTowerFilter.TransportMode))
        {
            pipeline.Add(MatchByTransportMode);
        }
        if (!string.IsNullOrEmpty(ControlTowerFilter.ContainerMode))
        {
            pipeline.Add(MatchByContainerMode);
        }
        pipeline.Add(StageGroupWithPeriod("Current"));
        pipeline.Add(StageProjectionWithPeriod);
        pipeline.Add(UnionWith(PrevStartDate, PrevEndDate));
        pipeline.Add(StageGroupAll);
        pipeline.Add(StageProjectionCurrentAndPrevious);

        return pipeline;
    }

    #endregion






}