using CargowiseLibrary.UniversalShipment;
using DocumentFormat.OpenXml.Presentation;
using LogisticalApi.Dtos;
using MongoDB.Bson;

public class SalesOverallBarAggregationQuery : SharedControlTowerAggregationQuery
{
    private readonly string CONSIGNOR = "ConsignorDocumentaryAddress";
    private readonly string CONSIGNEE = "ConsigneeDocumentaryAddress";
    private const string PERIOD_CURRENT = "Current";
    private const string PERIOD_PREVIOUS = "Previous";


    public SalesOverallBarAggregationQuery(ControlTowerParameter parameter) :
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
                                            { "input", "$Shipment.OrganizationAddressCollection" },
                                            { "as", "item" },
                                            { "cond",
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
                                            { "input", "$Shipment.OrganizationAddressCollection" },
                                            { "as", "item" },
                                            { "cond",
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
                                            { "input", "$Shipment.OrganizationAddressCollection" },
                                            { "as", "item" },
                                            { "cond",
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
                                            { "input", "$Shipment.OrganizationAddressCollection" },
                                            { "as", "item" },
                                            { "cond",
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
                                            { "input", "$Shipment.OrganizationAddressCollection" },
                                            { "as", "item" },
                                            { "cond",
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
                                            { "input", "$Shipment.OrganizationAddressCollection" },
                                            { "as", "item" },
                                            { "cond",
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
                                            { "input", "$Shipment.OrganizationAddressCollection" },
                                            { "as", "item" },
                                            { "cond",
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
                                            { "input", "$Shipment.OrganizationAddressCollection" },
                                            { "as", "item" },
                                            { "cond",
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

    private BsonDocument StageProjectionWithFilter
    {
        get
        {
            return new BsonDocument("$project",
                        new BsonDocument
                            {
                                { "Shipment.DataSourceCollection", 1 },
                                { "Shipment.JobCosting", 1 },
                                { "Shipment.OrganizationAddressCollection", 1 },
                                { "Shipment.SubShipment", 1 },
                                { "Shipment.Shipment", 1 },
                                { "Shipment.DateCollection",
                                    new BsonDocument("$dateFromString",
                                    new BsonDocument("dateString",
                                    new BsonDocument("$getField",
                                    new BsonDocument
                                            {
                                                { "field", "Value" },
                                                { "input",
                                                    new BsonDocument("$arrayElemAt",
                                                    new BsonArray
                                                    {
                                                        new BsonDocument("$filter",
                                                        new BsonDocument
                                                            {
                                                                { "input", "$Shipment.DateCollection" },
                                                                { "as", "item" },
                                                                { "cond",
                                                                    new BsonDocument("$and",
                                                                    new BsonArray
                                                                    {
                                                                        new BsonDocument("$eq",
                                                                        new BsonArray
                                                                            {
                                                                                "$$item.Type",
                                                                                DateType
                                                                            }),
                                                                        new BsonDocument("$ne",
                                                                        new BsonArray
                                                                            {
                                                                                "$$item.Value",
                                                                                ""
                                                                            })
                                                                    }) }
                                                            }),
                                                        0
                                                    }) }
                                            }))) },
                                { "ShipmentNo", "$Shipment.DataSourceCollection.Key" },
                                { "SubShipmentNo",
                                    new BsonDocument("$getField",
                                    new BsonDocument
                                    {
                                        { "field", "Key" },
                                        { "input",
                                            new BsonDocument("$arrayElemAt",
                                            new BsonArray
                                            {
                                                new BsonDocument("$filter",
                                                new BsonDocument
                                                    {
                                                        { "input", "$Shipment.SubShipment.DataContext.DataSourceCollection" },
                                                        { "as", "subshipment" },
                                                        { "cond",
                                                            new BsonDocument("$eq",
                                                            new BsonArray
                                                            {
                                                                "$$subshipment.Key",
                                                                "$Shipment.DataSourceCollection.Key"
                                                            }) }
                                                    }),
                                                0
                                            }) }
                                    }) },
                                { "FilterEvent",
                                    ConditionAgent(ControlTowerFilter.ShipmentEvent)
                                },
                                { "Shipment.SalesStaff","$Shipment.JobCosting.SalesStaff"},
                                { "Shipment.Branch","$Shipment.JobCosting.Branch"}
                            });
        }
    }

    private BsonDocument StageMatchDateRange(DateTime startDate, DateTime endDate)
    {

        return new BsonDocument("$match",
                new BsonDocument
                {
                    { "Shipment.DateCollection",
                        new BsonDocument
                        {
                            { "$gte", startDate },
                            { "$lte", endDate }
                        }
                    },
                    { "Shipment.JobCosting.Currency.Code", Currency },
                    { "FilterEvent", true }
                }
            );
    }

    private BsonDocument StageGroupWithPeriod(string period)
    {
        return new BsonDocument("$group",
                new BsonDocument
                    {
                        { "_id", new BsonDocument
                            {
                                { "Period", period },
                                { "SalesStaff", "$Shipment.SalesStaff" },
                                { "Unit", "$Shipment.Shipment.VolumeUnit.Code" }
                            }
                        },
                        { "TotalShipment",
                            new BsonDocument("$count",
                            new BsonDocument())
                        },
                        { "TotalRevenue",
                            new BsonDocument("$sum",
                            new BsonDocument("$toDouble", "$Shipment.JobCosting.TotalRevenue"))
                        },
                        { "TotalGp",
                            new BsonDocument("$sum",
                            new BsonDocument("$toDouble", "$Shipment.JobCosting.TotalJobProfit"))
                        },
                        { "TotalVolume",
                            new BsonDocument("$sum",
                            new BsonDocument("$toDouble", "$Shipment.Shipment.TotalVolume"))
                        },
                        { "TotalWeight",
                            new BsonDocument("$sum",
                            new BsonDocument("$toDouble", "$Shipment.Shipment.TotalWeight"))
                        }
                    });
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


    private List<BsonDocument> QueryUnionWith(DateTime startDate, DateTime endDate)
    {
        List<BsonDocument> listQuery = new List<BsonDocument>();

        listQuery.Add(StageInitialFilter);
        listQuery.Add(StageProjectionBase);
        listQuery.Add(StageProjectionWithFilter);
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

        listQuery.Add(StageGroupWithPeriod(PERIOD_PREVIOUS));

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
                                    { "Period", "$_id" },
                                    { "Shipment", "$TotalShipment" },
                                    { "Revenue", "$TotalRevenue" },
                                    { "Gp", "$TotalGp" },
                                    { "Volume", "$TotalVolume" },
                                    { "Weight", "$TotalWeight" }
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
                                new BsonDocument("$ifNull",
                                new BsonArray
                                {
                                    new BsonDocument("$arrayElemAt",
                                    new BsonArray
                                        {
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
                                                }),
                                            0
                                        }),
                                    new BsonDocument()
                                }) },
                            { "Previous",
                                new BsonDocument("$ifNull",
                                new BsonArray
                                {
                                    new BsonDocument("$arrayElemAt",
                                    new BsonArray
                                        {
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
                                                }),
                                            0
                                        }),
                                    new BsonDocument()
                                }) }
                        });
        }
    }

    private BsonDocument StageSort
    {
        get
        {
            var sorting = ControlTowerFilter.DataCategory switch
            {
                { Revenue: true } => "TotalRevenue",
                { Shipments: true } => "TotalShipment",
                { GrossProfit: true } => "TotalGp",
                { Volume: true } => "TotalVolume",
                _ => "TotalShipment" // Default case
            };

            return new BsonDocument("$sort",
                    new BsonDocument(sorting, -1));
        }

    }
    public List<BsonDocument> BuildQuery()
    {

        List<BsonDocument> pipeline = new List<BsonDocument>();
        pipeline.Add(StageInitialFilter);
        pipeline.Add(StageProjectionBase);
        pipeline.Add(StageProjectionWithFilter);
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

        pipeline.Add(StageGroupWithPeriod(PERIOD_CURRENT));
        pipeline.Add(StageSort);
        // pipeline.Add(UnionWith(PrevStartDate, PrevEndDate));
        // pipeline.Add(StageGroupAll);
        // pipeline.Add(StageProjectionAll);

        return pipeline;
    }

    #endregion






}