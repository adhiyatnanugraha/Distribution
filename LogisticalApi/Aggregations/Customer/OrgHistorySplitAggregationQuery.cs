using CargowiseLibrary.UniversalShipment;
using DocumentFormat.OpenXml.Presentation;
using LogisticalApi.Dtos;
using MongoDB.Bson;

public class OrgHistorySplitAggregationQuery : OverallCustListRevGpAggregationQuery
{

    private readonly string CONSIGNOR = "ConsignorDocumentaryAddress";
    private readonly string CONSIGNEE = "ConsigneeDocumentaryAddress";
    private const string CONTROLLINGAGENT = "ControllingAgent";
    private const string PERIOD_CURRENT = "Current";
    private const string PERIOD_PREVIOUS = "Previous";
    private string _debtorCode = string.Empty;

    public OrgHistorySplitAggregationQuery(ControlTowerParameter parameter, string debtorCode) :
    base(parameter)
    {
        this._debtorCode = debtorCode;
    }

    public string Debtor
    {
        get { return _debtorCode; }
        set { _debtorCode = value; }
    }

    #region filter by Control Tower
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
                            }),
                        new BsonDocument("$gt",
                            new BsonArray
                                {
                                    new BsonDocument("$size",
                                        new BsonDocument("$filter", 
                                            new BsonDocument
                                            {
                                                { "input", "$Organization" },
                                                { "as", "agent" },
                                                { "cond",
                                                    new BsonDocument("$and",
                                                    new BsonArray
                                                    {
                                                        new BsonDocument("$eq",
                                                        new BsonArray
                                                            {
                                                                "$$agent.AddressType",
                                                                CONTROLLINGAGENT
                                                            }),
                                                        new BsonDocument("$eq",
                                                        new BsonArray
                                                            {
                                                                "$$agent.Country.Code",
                                                                new BsonDocument("$getField",
                                                                new BsonDocument
                                                                    {
                                                                        { "field", "Code" },
                                                                        { "input",
                                                                        new BsonDocument("$getField",
                                                                        new BsonDocument
                                                                            {
                                                                                { "field", "Country" },
                                                                                { "input",
                                                                                    new BsonDocument("$arrayElemAt",
                                                                                    new BsonArray
                                                                                    {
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
                                                                                                                CONSIGNEE
                                                                                                            }),
                                                                                                        new BsonDocument("$eq",
                                                                                                        new BsonArray
                                                                                                            {
                                                                                                                "$$item.Country.Code",
                                                                                                                country
                                                                                                            })
                                                                                                    }) }
                                                                                            }),
                                                                                        0
                                                                                    }) }
                                                                            }) }
                                                                    })
                                                            })
                                                    })
                                                }
                                            })
                                    ),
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
                            }),
                        new BsonDocument("$gt",
                            new BsonArray
                                {
                                    new BsonDocument("$size",
                                        new BsonDocument("$filter", 
                                            new BsonDocument
                                            {
                                                { "input", "$Organization" },
                                                { "as", "agent" },
                                                { "cond",
                                                    new BsonDocument("$and",
                                                    new BsonArray
                                                    {
                                                        new BsonDocument("$eq",
                                                        new BsonArray
                                                            {
                                                                "$$agent.AddressType",
                                                                CONTROLLINGAGENT
                                                            }),
                                                        new BsonDocument("$eq",
                                                        new BsonArray
                                                            {
                                                                "$$agent.Country.Code",
                                                                new BsonDocument("$getField",
                                                                new BsonDocument
                                                                    {
                                                                        { "field", "Code" },
                                                                        { "input",
                                                                        new BsonDocument("$getField",
                                                                        new BsonDocument
                                                                            {
                                                                                { "field", "Country" },
                                                                                { "input",
                                                                                    new BsonDocument("$arrayElemAt",
                                                                                    new BsonArray
                                                                                    {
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
                                                                                                                CONSIGNOR
                                                                                                            }),
                                                                                                        new BsonDocument("$eq",
                                                                                                        new BsonArray
                                                                                                            {
                                                                                                                "$$item.Country.Code",
                                                                                                                country
                                                                                                            })
                                                                                                    }) }
                                                                                            }),
                                                                                        0
                                                                                    }) }
                                                                            }) }
                                                                    })
                                                            })
                                                    })
                                                }
                                            })
                                    ),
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
                            }),
                        new BsonDocument("$gt",
                            new BsonArray
                                {
                                    new BsonDocument("$size",
                                        new BsonDocument("$filter", 
                                            new BsonDocument
                                            {
                                                { "input", "$Organization" },
                                                { "as", "agent" },
                                                { "cond",
                                                    new BsonDocument("$and",
                                                    new BsonArray
                                                    {
                                                        new BsonDocument("$eq",
                                                        new BsonArray
                                                            {
                                                                "$$agent.AddressType",
                                                                CONTROLLINGAGENT
                                                            }),
                                                        new BsonDocument("$or",
                                                        new BsonArray{
                                                            new BsonDocument("$eq",
                                                                new BsonArray
                                                            {
                                                                "$$agent.Country.Code",
                                                                new BsonDocument("$getField",
                                                                new BsonDocument
                                                                    {
                                                                        { "field", "Code" },
                                                                        { "input",
                                                                        new BsonDocument("$getField",
                                                                        new BsonDocument
                                                                            {
                                                                                { "field", "Country" },
                                                                                { "input",
                                                                                    new BsonDocument("$arrayElemAt",
                                                                                    new BsonArray
                                                                                    {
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
                                                                                                                CONSIGNEE
                                                                                                            }),
                                                                                                        new BsonDocument("$eq",
                                                                                                        new BsonArray
                                                                                                            {
                                                                                                                "$$item.Country.Code",
                                                                                                                country
                                                                                                            })
                                                                                                    }) }
                                                                                            }),
                                                                                        0
                                                                                    }) }
                                                                            })
                                                                        }
                                                                    })
                                                            }),
                                                             new BsonDocument("$eq",
                                                                new BsonArray
                                                            {
                                                                "$$agent.Country.Code",
                                                                new BsonDocument("$getField",
                                                                new BsonDocument
                                                                    {
                                                                        { "field", "Code" },
                                                                        { "input",
                                                                        new BsonDocument("$getField",
                                                                        new BsonDocument
                                                                            {
                                                                                { "field", "Country" },
                                                                                { "input",
                                                                                    new BsonDocument("$arrayElemAt",
                                                                                    new BsonArray
                                                                                    {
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
                                                                                                                CONSIGNOR
                                                                                                            }),
                                                                                                        new BsonDocument("$eq",
                                                                                                        new BsonArray
                                                                                                            {
                                                                                                                "$$item.Country.Code",
                                                                                                                country
                                                                                                            })
                                                                                                    }) }
                                                                                            }),
                                                                                        0
                                                                                    }) }
                                                                            })
                                                                        }
                                                                    })
                                                            })

                                                        }
                                                        )
                                                        
                                                    })
                                                }
                                            })
                                    ),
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
                            }),
                        new BsonDocument("$gt",
                            new BsonArray
                                {
                                    new BsonDocument("$size",
                                        new BsonDocument("$filter", 
                                            new BsonDocument
                                            {
                                                { "input", "$Organization" },
                                                { "as", "agent" },
                                                { "cond",
                                                    new BsonDocument("$and",
                                                    new BsonArray
                                                    {
                                                        new BsonDocument("$eq",
                                                        new BsonArray
                                                            {
                                                                "$$agent.AddressType",
                                                                CONTROLLINGAGENT
                                                            }),
                                                        new BsonDocument("$or",
                                                        new BsonArray{
                                                            new BsonDocument("$ne",
                                                                new BsonArray
                                                            {
                                                                "$$agent.Country.Code",
                                                                new BsonDocument("$getField",
                                                                new BsonDocument
                                                                    {
                                                                        { "field", "Code" },
                                                                        { "input",
                                                                        new BsonDocument("$getField",
                                                                        new BsonDocument
                                                                            {
                                                                                { "field", "Country" },
                                                                                { "input",
                                                                                    new BsonDocument("$arrayElemAt",
                                                                                    new BsonArray
                                                                                    {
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
                                                                                                                CONSIGNEE
                                                                                                            }),
                                                                                                        new BsonDocument("$eq",
                                                                                                        new BsonArray
                                                                                                            {
                                                                                                                "$$item.Country.Code",
                                                                                                                country
                                                                                                            })
                                                                                                    }) }
                                                                                            }),
                                                                                        0
                                                                                    }) }
                                                                            })
                                                                        }
                                                                    })
                                                            }),
                                                             new BsonDocument("$ne",
                                                                new BsonArray
                                                            {
                                                                "$$agent.Country.Code",
                                                                new BsonDocument("$getField",
                                                                new BsonDocument
                                                                    {
                                                                        { "field", "Code" },
                                                                        { "input",
                                                                        new BsonDocument("$getField",
                                                                        new BsonDocument
                                                                            {
                                                                                { "field", "Country" },
                                                                                { "input",
                                                                                    new BsonDocument("$arrayElemAt",
                                                                                    new BsonArray
                                                                                    {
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
                                                                                                                CONSIGNOR
                                                                                                            }),
                                                                                                        new BsonDocument("$eq",
                                                                                                        new BsonArray
                                                                                                            {
                                                                                                                "$$item.Country.Code",
                                                                                                                country
                                                                                                            })
                                                                                                    }) }
                                                                                            }),
                                                                                        0
                                                                                    }) }
                                                                            })
                                                                        }
                                                                    })
                                                            })

                                                        }
                                                        )
                                                        
                                                    })
                                                }
                                            })
                                    ),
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

    private BsonDocument StageProjectionWithFilter
    {
        get
        {
            return new BsonDocument("$project",
                    new BsonDocument
                        {
                            { "ShipmentKey", 1 },
                            { "Organization", 1 },
                            { "FilterShipmentEvent",ConditionAgent(ControlTowerFilter.ShipmentEvent)},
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
                            },
                            { "ControllingAgent", 
                                    new BsonDocument
                                        {
                                            { "Agents",
                                                new BsonDocument("$filter",
                                                new BsonDocument
                                                {
                                                    { "input", "$Organization" },
                                                    { "as", "item" },
                                                    { "cond",
                                                        new BsonDocument("$eq",
                                                        new BsonArray
                                                        {
                                                            "$$item.AddressType",
                                                            CONTROLLINGAGENT
                                                        })
                                                    }
                                                })
                                            },
                                            { "Status",
                                                new BsonDocument("$cond",
                                                new BsonArray
                                                {
                                                    new BsonDocument("$eq",
                                                    new BsonArray
                                                        {
                                                            new BsonDocument("$getField",
                                                            new BsonDocument
                                                                {
                                                                    { "field", "Code" },
                                                                    { "input",
                                                                        new BsonDocument("$getField",
                                                                        new BsonDocument
                                                                        {
                                                                            { "field", "Country" },
                                                                            { "input",
                                                                                new BsonDocument("$mergeObjects",
                                                                                new BsonDocument("$filter",
                                                                                new BsonDocument
                                                                                    {
                                                                                        { "input", "$Organization" },
                                                                                        { "as", "item" },
                                                                                        { "cond",
                                                                                            new BsonDocument("$eq",
                                                                                            new BsonArray
                                                                                            {
                                                                                                "$$item.AddressType",
                                                                                                CONTROLLINGAGENT
                                                                                            }) }
                                                                                    }))
                                                                            }
                                                                        })
                                                                    }
                                                                }),
                                                            CountryCode
                                                        }),
                                                    "Local",
                                                    "Nominator"
                                                }) }
                                        } }
                        });
        }
    }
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
                                { "Status", "$ControllingAgent.Status" }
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
                            { "Status", "$_id.Status" }, 
                            { "Revenue", "$Revenue" }, 
                            { "Gp", "$Gp" }, 
                            { "Volume", "$Volume" }, 
                            { "Shipment", "$Shipment" }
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
                                    { "Status", "$Status" },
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
                                                0.0
                                            })) },
                                    { "Gp",
                                            new BsonDocument("$toDouble",
                                            new BsonDocument("$ifNull",
                                            new BsonArray
                                            {
                                                "$Gp",
                                                0.0
                                            })) },
                                    { "Volume",
                                            new BsonDocument("$toDouble",
                                            new BsonDocument("$ifNull",
                                            new BsonArray
                                            {
                                                "$Volume",
                                                0.0
                                            })) }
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