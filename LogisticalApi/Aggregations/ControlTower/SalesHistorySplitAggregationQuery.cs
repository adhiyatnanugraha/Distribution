using CargowiseLibrary.UniversalShipment;
using DocumentFormat.OpenXml.Presentation;
using LogisticalApi.Dtos;
using MongoDB.Bson;

public class SalesHistorySplitAggregationQuery : SalesListAggregationQuery
{
    private readonly string CONSIGNOR = "ConsignorDocumentaryAddress";
    private readonly string CONSIGNEE = "ConsigneeDocumentaryAddress";
    private readonly string CONTROLLINGAGENT = "ControllingAgent";
    private const string PERIOD_CURRENT = "Current";
    private const string PERIOD_PREVIOUS = "Previous";

    private string _salesName;
    public string SalesName
    {
        get { return _salesName; }
        set { _salesName = value; }
    }

    public SalesHistorySplitAggregationQuery(ControlTowerParameter parameter, string sales) :
    base(parameter)
    {
        this._salesName = sales;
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
                            }),
                        new BsonDocument("$gt",
                            new BsonArray
                                {
                                    new BsonDocument("$size",
                                        new BsonDocument("$filter", 
                                            new BsonDocument
                                            {
                                                { "input", "$Shipment.OrganizationAddressCollection" },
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
                            }),
                        new BsonDocument("$gt",
                            new BsonArray
                                {
                                    new BsonDocument("$size",
                                        new BsonDocument("$filter", 
                                            new BsonDocument
                                            {
                                                { "input", "$Shipment.OrganizationAddressCollection" },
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
                            }),
                        new BsonDocument("$gt",
                            new BsonArray
                                {
                                    new BsonDocument("$size",
                                        new BsonDocument("$filter", 
                                            new BsonDocument
                                            {
                                                { "input", "$Shipment.OrganizationAddressCollection" },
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
                                                { "input", "$Shipment.OrganizationAddressCollection" },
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
                                { "Shipment.Branch","$Shipment.JobCosting.Branch"},
                                { "ControllingAgent", 
                                    new BsonDocument
                                        {
                                            { "Agents",
                                                new BsonDocument("$filter",
                                                new BsonDocument
                                                {
                                                    { "input", "$Shipment.OrganizationAddressCollection" },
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
                                                                                        { "input", "$Shipment.OrganizationAddressCollection" },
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

    private BsonDocument StageMatchSalesName
    {
        get
        {
            return new BsonDocument("$match", new BsonDocument("Shipment.SalesStaff.Name", SalesName));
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
                                { "Status", "$ControllingAgent.Status" },
                                // { "Unit", "$Shipment.Shipment.VolumeUnit.Code" }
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
        listQuery.Add(StageMatchSalesName);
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
                                    { "Period", "$_id.Period" }, 
                                    { "Status", "$_id.Status" }, 
                                    { "Shipment", "$TotalShipment" }, 
                                    { "Revenue", "$TotalRevenue" }, 
                                    { "Gp", "$TotalGp" }, 
                                    { "Volume", "$TotalVolume" }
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
                            { "CurrentPeriod", 
                                new BsonDocument
                            {
                                { "LocalAgent", 
                                    new BsonDocument("$cond", 
                                    new BsonArray
                                    {
                                        new BsonDocument("$eq", 
                                        new BsonArray
                                            {
                                                new BsonDocument("$filter", 
                                                new BsonDocument
                                                    {
                                                        { "input", "$Items" }, 
                                                        { "as", "filterItem" }, 
                                                        { "cond", 
                                                            new BsonDocument("$and", 
                                                            new BsonArray
                                                            {
                                                                new BsonDocument("$eq", 
                                                                new BsonArray
                                                                    {
                                                                        "$$filterItem.Period",
                                                                        "Current"
                                                                    }),
                                                                new BsonDocument("$eq", 
                                                                new BsonArray
                                                                    {
                                                                        "$$filterItem.Status",
                                                                        "Local"
                                                                    })
                                                            }) }
                                                    }),
                                                new BsonArray()
                                            }),
                                        new BsonDocument
                                        {
                                            { "TotalShipment", 0 }, 
                                            { "TotalRevenue", 0.0 }, 
                                            { "TotalGP", 0.0 }, 
                                            { "TotalVolume", 0.0 }
                                        },
                                        new BsonDocument("$mergeObjects", 
                                        new BsonDocument("$map", 
                                        new BsonDocument
                                                {
                                                    { "input", 
                                        new BsonDocument("$filter", 
                                        new BsonDocument
                                                        {
                                                            { "input", "$Items" }, 
                                                            { "as", "filterItem" }, 
                                                            { "cond", 
                                        new BsonDocument("$and", 
                                        new BsonArray
                                                                {
                                                                    new BsonDocument("$eq", 
                                                                    new BsonArray
                                                                        {
                                                                            "$$filterItem.Period",
                                                                            "Current"
                                                                        }),
                                                                    new BsonDocument("$eq", 
                                                                    new BsonArray
                                                                        {
                                                                            "$$filterItem.Status",
                                                                            "Local"
                                                                        })
                                                                }) }
                                                        }) }, 
                                                    { "as", "item" }, 
                                                    { "in", 
                                        new BsonDocument
                                                    {
                                                        { "TotalShipment", "$$item.Shipment" }, 
                                                        { "TotalRevenue", 
                                        new BsonDocument("$round", 
                                        new BsonArray
                                                            {
                                                                "$$item.Revenue",
                                                                2
                                                            }) }, 
                                                        { "TotalGP", 
                                        new BsonDocument("$round", 
                                        new BsonArray
                                                            {
                                                                "$$item.Gp",
                                                                2
                                                            }) }, 
                                                        { "TotalVolume", 
                                        new BsonDocument("$round", 
                                        new BsonArray
                                                            {
                                                                "$$item.Volume",
                                                                2
                                                            }) }
                                                    } }
                                                }))
                                    }) }, 
                                { "Nomination", 
                                    new BsonDocument("$cond", 
                                    new BsonArray
                                    {
                                        new BsonDocument("$eq", 
                                        new BsonArray
                                            {
                                                new BsonDocument("$filter", 
                                                new BsonDocument
                                                    {
                                                        { "input", "$Items" }, 
                                                        { "as", "filterItem" }, 
                                                        { "cond", 
                                                new BsonDocument("$and", 
                                                new BsonArray
                                                            {
                                                                new BsonDocument("$eq", 
                                                                new BsonArray
                                                                    {
                                                                        "$$filterItem.Period",
                                                                        "Current"
                                                                    }),
                                                                new BsonDocument("$eq", 
                                                                new BsonArray
                                                                    {
                                                                        "$$filterItem.Status",
                                                                        "Nominator"
                                                                    })
                                                            }) }
                                                    }),
                                                new BsonArray()
                                            }),
                                        new BsonDocument
                                        {
                                            { "TotalShipment", 0 }, 
                                            { "TotalRevenue", 0.0 }, 
                                            { "TotalGP", 0.0 }, 
                                            { "TotalVolume", 0.0 }
                                        },
                                        new BsonDocument("$mergeObjects", 
                                        new BsonDocument("$map", 
                                        new BsonDocument
                                                {
                                                    { "input", 
                                        new BsonDocument("$filter", 
                                        new BsonDocument
                                                        {
                                                            { "input", "$Items" }, 
                                                            { "as", "filterItem" }, 
                                                            { "cond", 
                                        new BsonDocument("$and", 
                                        new BsonArray
                                                                {
                                                                    new BsonDocument("$eq", 
                                                                    new BsonArray
                                                                        {
                                                                            "$$filterItem.Period",
                                                                            "Current"
                                                                        }),
                                                                    new BsonDocument("$eq", 
                                                                    new BsonArray
                                                                        {
                                                                            "$$filterItem.Status",
                                                                            "Nominator"
                                                                        })
                                                                }) }
                                                        }) }, 
                                                    { "as", "item" }, 
                                                    { "in", 
                                        new BsonDocument
                                                    {
                                                        { "TotalShipment", "$$item.Shipment" }, 
                                                        { "TotalRevenue", 
                                                            new BsonDocument("$round", 
                                                            new BsonArray
                                                            {
                                                                "$$item.Revenue",
                                                                2
                                                            }) }, 
                                                        { "TotalGP", 
                                                            new BsonDocument("$round", 
                                                            new BsonArray
                                                            {
                                                                "$$item.Gp",
                                                                2
                                                            }) }, 
                                                        { "TotalVolume", 
                                                            new BsonDocument("$round", 
                                                            new BsonArray
                                                            {
                                                                "$$item.Volume",
                                                                2
                                                            }) }
                                                    } }
                                                }))
                                    }) }
                            } }, 
                            { "PreviousPeriod", 
                                new BsonDocument
                            {
                                { "LocalAgent", 
                                    new BsonDocument("$cond", 
                                    new BsonArray
                                    {
                                        new BsonDocument("$eq", 
                                        new BsonArray
                                            {
                                                new BsonDocument("$filter", 
                                                new BsonDocument
                                                    {
                                                        { "input", "$Items" }, 
                                                        { "as", "filterItem" }, 
                                                        { "cond", 
                                                            new BsonDocument("$and", 
                                                            new BsonArray
                                                            {
                                                                new BsonDocument("$eq", 
                                                                new BsonArray
                                                                    {
                                                                        "$$filterItem.Period",
                                                                        "Previous"
                                                                    }),
                                                                new BsonDocument("$eq", 
                                                                new BsonArray
                                                                    {
                                                                        "$$filterItem.Status",
                                                                        "Local"
                                                                    })
                                                            }) }
                                                    }),
                                                new BsonArray()
                                            }),
                                        new BsonDocument
                                        {
                                            { "TotalShipment", 0 }, 
                                            { "TotalRevenue", 0.0 }, 
                                            { "TotalGP", 0.0 }, 
                                            { "TotalVolume", 0.0 }
                                        },
                                        new BsonDocument("$mergeObjects", 
                                        new BsonDocument("$map", 
                                        new BsonDocument
                                                {
                                                    { "input", 
                                                        new BsonDocument("$filter", 
                                                        new BsonDocument
                                                        {
                                                            { "input", "$Items" }, 
                                                            { "as", "filterItem" }, 
                                                            { "cond", 
                                                                new BsonDocument("$and", 
                                                                new BsonArray
                                                                {
                                                                    new BsonDocument("$eq", 
                                                                    new BsonArray
                                                                        {
                                                                            "$$filterItem.Period",
                                                                            "Previous"
                                                                        }),
                                                                    new BsonDocument("$eq", 
                                                                    new BsonArray
                                                                        {
                                                                            "$$filterItem.Status",
                                                                            "Local"
                                                                        })
                                                                }) }
                                                        }) }, 
                                                    { "as", "item" }, 
                                                    { "in", 
                                                     new BsonDocument
                                                    {
                                                        { "TotalShipment", "$$item.Shipment" }, 
                                                        { "TotalRevenue", 
                                                            new BsonDocument("$round", 
                                                            new BsonArray
                                                            {
                                                                "$$item.Revenue",
                                                                2
                                                            }) }, 
                                                        { "TotalGP", 
                                                            new BsonDocument("$round", 
                                                            new BsonArray
                                                            {
                                                                "$$item.Gp",
                                                                2
                                                            }) }, 
                                                        { "TotalVolume", 
                                                            new BsonDocument("$round", 
                                                            new BsonArray
                                                            {
                                                                "$$item.Volume",
                                                                2
                                                            }) }
                                                    } }
                                                }))
                                    }) }, 
                                { "Nomination", 
                                    new BsonDocument("$cond", 
                                    new BsonArray
                                    {
                                        new BsonDocument("$eq", 
                                        new BsonArray
                                            {
                                                new BsonDocument("$filter", 
                                                new BsonDocument
                                                    {
                                                        { "input", "$Items" }, 
                                                        { "as", "filterItem" }, 
                                                        { "cond", 
                                                new BsonDocument("$and", 
                                                new BsonArray
                                                            {
                                                                new BsonDocument("$eq", 
                                                                new BsonArray
                                                                    {
                                                                        "$$filterItem.Period",
                                                                        "Previous"
                                                                    }),
                                                                new BsonDocument("$eq", 
                                                                new BsonArray
                                                                    {
                                                                        "$$filterItem.Status",
                                                                        "Nominator"
                                                                    })
                                                            }) }
                                                    }),
                                                new BsonArray()
                                            }),
                                        new BsonDocument
                                        {
                                            { "TotalShipment", 0 }, 
                                            { "TotalRevenue", 0.0 }, 
                                            { "TotalGP", 0.0 }, 
                                            { "TotalVolume", 0.0 }
                                        },
                                        new BsonDocument("$mergeObjects", 
                                        new BsonDocument("$map", 
                                        new BsonDocument
                                                {
                                                    { "input", 
                                        new BsonDocument("$filter", 
                                        new BsonDocument
                                                        {
                                                            { "input", "$Items" }, 
                                                            { "as", "filterItem" }, 
                                                            { "cond", 
                                        new BsonDocument("$and", 
                                        new BsonArray
                                                                {
                                                                    new BsonDocument("$eq", 
                                                                    new BsonArray
                                                                        {
                                                                            "$$filterItem.Period",
                                                                            "Previous"
                                                                        }),
                                                                    new BsonDocument("$eq", 
                                                                    new BsonArray
                                                                        {
                                                                            "$$filterItem.Status",
                                                                            "Nominator"
                                                                        })
                                                                }) }
                                                        }) }, 
                                                    { "as", "item" }, 
                                                    { "in", 
                                        new BsonDocument
                                                    {
                                                        { "TotalShipment", "$$item.Shipment" }, 
                                                        { "TotalRevenue", 
                                        new BsonDocument("$round", 
                                        new BsonArray
                                                            {
                                                                "$$item.Revenue",
                                                                2
                                                            }) }, 
                                                        { "TotalGP", 
                                        new BsonDocument("$round", 
                                        new BsonArray
                                                            {
                                                                "$$item.Gp",
                                                                2
                                                            }) }, 
                                                        { "TotalVolume", 
                                        new BsonDocument("$round", 
                                        new BsonArray
                                                            {
                                                                "$$item.Volume",
                                                                2
                                                            }) }
                                                    } }
                                                }))
                                    }) }
                            } }
                        });
        }
    }

    
    public List<BsonDocument> BuildQuery()
    {

        List<BsonDocument> pipeline = new List<BsonDocument>();
        pipeline.Add(StageInitialFilter);
        pipeline.Add(StageProjectionBase);
        pipeline.Add(StageProjectionWithFilter);
        pipeline.Add(StageMatchSalesName);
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
        pipeline.Add(UnionWith(PrevStartDate, PrevEndDate));
        pipeline.Add(StageGroupAll);
        pipeline.Add(StageProjectionAll);
        

        return pipeline;
    }

    #endregion






}