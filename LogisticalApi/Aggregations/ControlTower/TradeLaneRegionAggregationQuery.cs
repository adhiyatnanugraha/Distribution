using CargowiseLibrary.UniversalShipment;
using LogisticalApi.Dtos;
using MongoDB.Bson;

public class TradeLaneRegionAggregationQuery : SharedControlTowerAggregationQuery
{
    private readonly string CONSIGNOR = "ConsignorDocumentaryAddress";
    private readonly string CONSIGNEE = "ConsigneeDocumentaryAddress";
    private const string PERIOD_CURRENT = "Current";
    private const string PERIOD_PREVIOUS = "Previous";

    public TradeLaneRegionAggregationQuery(ControlTowerParameter parameter) :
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
                            { "VolumeUnit", "$Shipment.Shipment.VolumeUnit" },
                            { "OrgCountries", 
                                new BsonDocument
                                        {
                                            { "Domestic",
                                                new BsonDocument("$mergeObjects",
                                                new BsonDocument("$map",
                                                new BsonDocument
                                                    {
                                                        { "input",
                                                            new BsonDocument("$filter",
                                                            new BsonDocument
                                                            {
                                                                { "input", "$Shipment.OrganizationAddressCollection" },
                                                                { "as", "item" },
                                                                { "cond",
                                                                    new BsonDocument("$and",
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
                                                                    }) }
                                                            }) },
                                                        { "as", "mapItem" },
                                                        { "in", "$$mapItem.Country" }
                                                    })) },
                                            { "Import",
                                                new BsonDocument("$mergeObjects",
                                                new BsonDocument("$map",
                                                new BsonDocument
                                                    {
                                                        { "input",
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
                                                                                CountryCode
                                                                            })
                                                                    }) }
                                                            }) },
                                                        { "as", "mapItem" },
                                                        { "in", "$$mapItem.Country" }
                                                    })) },
                                            { "Export",
                                                    new BsonDocument("$mergeObjects",
                                                    new BsonDocument("$map",
                                                    new BsonDocument
                                                    {
                                                        { "input",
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
                                                                                CountryCode
                                                                            })
                                                                    }) }
                                                            }) },
                                                        { "as", "mapItem" },
                                                        { "in", "$$mapItem.Country" }
                                                    })) },
                                            { "CrossTrade",
                                                new BsonDocument("$mergeObjects",
                                                new BsonDocument("$arrayElemAt",
                                                new BsonArray
                                                {
                                                    new BsonDocument("$map",
                                                    new BsonDocument
                                                        {
                                                            { "input",
                                                                new BsonDocument("$cond",
                                                                new BsonArray
                                                                {
                                                                    new BsonDocument("$lt",
                                                                    new BsonArray
                                                                        {
                                                                            new BsonDocument("$size",
                                                                            new BsonDocument("$filter",
                                                                            new BsonDocument
                                                                                    {
                                                                                        { "input",
                                                                                            new BsonDocument("$filter",
                                                                                            new BsonDocument
                                                                                            {
                                                                                                { "input", "$Shipment.OrganizationAddressCollection" },
                                                                                                { "as", "item" },
                                                                                                { "cond",
                                                                                                    new BsonDocument("$or",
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
                                                                                                                "$$item.AddressType",
                                                                                                                CONSIGNOR
                                                                                                            })
                                                                                                    }) }
                                                                                            })
                                                                                        },
                                                                                        { "as", "filterItem" },
                                                                                        { "cond",
                                                                                            new BsonDocument("$ne",
                                                                                            new BsonArray
                                                                                            {
                                                                                                "$$filterItem.Country.Code",
                                                                                                CountryCode
                                                                                            }) }
                                                                                    })),
                                                                            2
                                                                        }),
                                                                    new BsonArray(),
                                                                    new BsonDocument("$filter",
                                                                    new BsonDocument
                                                                        {
                                                                            { "input",
                                                                                new BsonDocument("$filter",
                                                                                new BsonDocument
                                                                                {
                                                                                    { "input", "$Shipment.OrganizationAddressCollection" },
                                                                                    { "as", "item" },
                                                                                    { "cond",
                                                                                        new BsonDocument("$or",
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
                                                                                                    "$$item.AddressType",
                                                                                                    CONSIGNOR
                                                                                                })
                                                                                        }) }
                                                                                }) },
                                                                            { "as", "filterItem" },
                                                                            { "cond",
                                                                                new BsonDocument("$ne",
                                                                                new BsonArray
                                                                                {
                                                                                    "$$filterItem.Country.Code",
                                                                                    CountryCode
                                                                                })
                                                                            }
                                                                        })
                                                                })
                                                            },
                                                            { "as", "mapItem" },
                                                            { "in", "$$mapItem.Country" }
                                                        }),
                                                    0
                                                }))
                                            }
                                        } }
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
                            { "OrgCountries", 1 },
                            { "Country",
                                new BsonDocument("$cond",
                                new BsonDocument
                                {
                                    { "if",
                                        new BsonDocument("$ne",
                                        new BsonArray
                                        {
                                            "$OrgCountries.CrossTrade",
                                            new BsonDocument()
                                        }) },
                                    { "then", "$OrgCountries.CrossTrade" },
                                    { "else",
                                        new BsonDocument("$cond",
                                        new BsonArray
                                        {
                                            new BsonDocument("$ne",
                                            new BsonArray
                                                {
                                                    "$OrgCountries.Import",
                                                    new BsonDocument()
                                                }),
                                            "$OrgCountries.Import",
                                            "$OrgCountries.Export"
                                        })
                                    }
                                })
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

    private BsonDocument StageLookup
    {
        get
        {
            return new BsonDocument("$lookup", 
                    new BsonDocument
                        {
                            { "from", "Region" }, 
                            { "localField", "Country.Code" }, 
                            { "foreignField", "CountryCode" }, 
                            { "as", "Region" }
                        });
        }
    }

    private BsonDocument StageProjectionWithRegional
    {
        get
        {
            return new BsonDocument("$project", 
                    new BsonDocument
                    {
                        { "ShipmentKey", 1 }, 
                        { "Regional", 
                            new BsonDocument("$cond", 
                            new BsonArray
                            {
                                new BsonDocument("$eq", 
                                new BsonArray
                                    {
                                        new BsonDocument("$type", "$Region"),
                                        "array"
                                    }),
                                new BsonDocument("$mergeObjects", 
                                new BsonDocument("$filter", 
                                new BsonDocument
                                        {
                                            { "input", "$Region" },
                                            { "as", "item" },
                                            { "cond",
                                                new BsonDocument("$not",
                                                new BsonDocument("$regexMatch",
                                                new BsonDocument
                                                {
                                                    { "input", "$$item.RegionName" },
                                                    { "regex", "\\(RATE\\)" },
                                                    { "options", "i" }
                                                }))
                                            }
                                        })),
                                "$Region"
                            }) }, 
                        { "TranportMode", 1 }, 
                        { "ContainerMode", 1 }, 
                        { "Organization", 1 }, 
                        { "JobCosting", 1 }, 
                        { "Volume", 1 }
                    });
        }
    }

    protected BsonDocument StageGroupWithPeriod(string period)
    {
        return new BsonDocument("$group", 
                new BsonDocument
                    {
                        { "_id", new BsonDocument
                            {
                                { "Period", period },
                                { "Region", "$Regional.RegionName" }
                            }
                        },
                        { "Shipment",
                            new BsonDocument("$count",
                            new BsonDocument())
                        },
                        { "Revenue",
                            new BsonDocument("$sum",
                            new BsonDocument("$toDouble", "$JobCosting.TotalRevenue"))
                        },
                        { "Gp",
                            new BsonDocument("$sum",
                            new BsonDocument("$toDouble", "$JobCosting.TotalJobProfit"))
                        },
                        { "Volume",
                            new BsonDocument("$sum",
                            new BsonDocument("$toDouble", "$Volume"))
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
                            { "Period", "$_id.Period" },
                            { "Region", "$_id.Region" },
                            { "Shipment", "$Shipment" },
                            { "Revenue",
                                new BsonDocument("$round",
                                new BsonArray
                                {
                                    "$Revenue",
                                    2
                                })
                            },
                            { "Gp",
                                new BsonDocument("$round",
                                new BsonArray
                                            {
                                                "$Gp",
                                                2
                                            })
                            },
                            { "Volume",
                                new BsonDocument("$round",
                                new BsonArray
                                {
                                    "$Volume",
                                    2
                                })
                            }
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


        listQuery.Add(StageLookup);
        listQuery.Add(StageProjectionWithRegional);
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
        pipeline.Add(StageLookup);
        pipeline.Add(StageProjectionWithRegional);
        pipeline.Add(StageGroupWithPeriod("Current"));
        pipeline.Add(StageProjectionWithPeriod);
        pipeline.Add(UnionWith(PrevStartDate, PrevEndDate));
        // pipeline.Add(StageGroupAll);
        // pipeline.Add(StageProjectionCurrentAndPrevious);

        return pipeline;
    }

    #endregion






}