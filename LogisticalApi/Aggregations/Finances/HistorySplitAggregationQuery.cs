using CargowiseLibrary.UniversalTransaction;
using LogisticalApi.Dtos;
using MongoDB.Bson;

public class HistorySplitAggregationQuery : ProfitAndLostAggregationQuery
{
    private const string CONTROLLINGAGENT = "ControllingAgent";
    private readonly string CONSIGNOR = "ConsignorDocumentaryAddress";
    private readonly string CONSIGNEE = "ConsigneeDocumentaryAddress";
    private const string PERIOD_CURRENT = "Current";
    private const string PERIOD_PREVIOUS = "Previous";
    private string _currencyCode = string.Empty;
    private string _accountCode = string.Empty;
    private string _countryCode = string.Empty;
    private ControlTowerFilterDto? _controlTowerfilter;
    private DateType _dateType;
    private DateTime _startDate;
    private DateTime _endDate;
    private List<BsonDocument> _pipeline;
    private List<string> glAccounts = new List<string>();
    public HistorySplitAggregationQuery(ControlTowerFilterDto? controlTowerfilter, DateType dateType,
    string countryCode, string startDate, string endDate,string currencyCode,string accountCode):
    base(controlTowerfilter,dateType,countryCode,startDate,endDate,currencyCode,accountCode) 
    {
        if(accountCode.Contains(','))
        {
            var arrayGl = accountCode.Split(',');
            foreach (var item in arrayGl)
            {
                glAccounts.Add(item);
            }
        }
        else
            glAccounts.Add(accountCode);

        this._currencyCode = currencyCode;
        // this._accountCode = accountCode;
        this._controlTowerfilter = controlTowerfilter;
        this._dateType = dateType;
        this._countryCode = countryCode;
        this._startDate = DateTime.Parse(startDate);
        this._endDate = DateTime.Parse(endDate);
        this._pipeline = new List<BsonDocument>();
    }

    public List<String> GlAccount
    {
        get
        {
            return glAccounts;
        }
    }
    public List<BsonDocument> Pipeline
    {
        get
        {
            return _pipeline;
        }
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
    public DateType DateType { get { return _dateType; } }
    public string Currency { get { return _currencyCode; } }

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
    
    private BsonDocument DomCondition(string country)
    {
        return new BsonDocument("$and",
                new BsonArray
                    {
                        new BsonDocument("$gt",
                        new BsonArray
                            {
                                new BsonDocument("$size",
                                new BsonDocument("$filter",
                                new BsonDocument
                                        {
                                            { "input", "$Shipments.OrganizationAddressCollection" },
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
                                            { "input", "$Shipments.OrganizationAddressCollection" },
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
                                                { "input", "$Shipments.OrganizationAddressCollection" },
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
                                                                                                { "input", "$Shipments.OrganizationAddressCollection" },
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
                                                                                                { "input", "$Shipments.OrganizationAddressCollection" },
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
    
    private BsonDocument ImportCondition(string country)
    {

        return new BsonDocument("$and",
                new BsonArray
                    {
                            new BsonDocument("$gt",
                            new BsonArray
                                {
                                    new BsonDocument("$size",
                                    new BsonDocument("$filter",
                                    new BsonDocument
                                            {
                                                { "input", "$Shipments.OrganizationAddressCollection" },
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
                                                { "input", "$Shipments.OrganizationAddressCollection" },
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
                                                { "input", "$Shipments.OrganizationAddressCollection" },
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
                                                                                                { "input", "$Shipments.OrganizationAddressCollection" },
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
    private BsonDocument ExportCondition(string country)
    {
        
            return new BsonDocument("$and",
                    new BsonArray
                        {
                            new BsonDocument("$gt",
                            new BsonArray
                                {
                                    new BsonDocument("$size",
                                    new BsonDocument("$filter",
                                    new BsonDocument
                                            {
                                                { "input", "$Shipments.OrganizationAddressCollection" },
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
                                                { "input", "$Shipments.OrganizationAddressCollection" },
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
                                                { "input", "$Shipments.OrganizationAddressCollection" },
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
                                                                                                { "input", "$Shipments.OrganizationAddressCollection" },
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

    private BsonDocument CrossCondition(string country)
    {
        
            return new BsonDocument("$and",
                    new BsonArray
                        {
                            new BsonDocument("$gt",
                            new BsonArray
                                {
                                    new BsonDocument("$size",
                                    new BsonDocument("$filter",
                                    new BsonDocument
                                            {
                                                { "input", "$Shipments.OrganizationAddressCollection" },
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
                                                { "input", "$Shipments.OrganizationAddressCollection" },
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
                                                { "input", "$Shipments.OrganizationAddressCollection" },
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
                                                                                                { "input", "$Shipments.OrganizationAddressCollection" },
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
                                                                                                { "input", "$Shipments.OrganizationAddressCollection" },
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
        if(shipmentEvent != null)
        {

                if (shipmentEvent.IMP)
                {
                    condition.Add(ImportCondition(CountryCode));
                }

                if (shipmentEvent.EXP)
                {
                    condition.Add(ExportCondition(CountryCode));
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

            return new BsonDocument("$or", new BsonArray(condition)) ;
        
    }

    
    private BsonDocument StageProjectionFilterEvent
    {
        get
        {
            return new BsonDocument("$project",
                    new BsonDocument
                        {
                            { "JobKey", 1 },
                            { "Key", 1 },
                            { "Shipments", 1 },
                            { "FilterEvent",
                                ConditionAgent(ControlTowerFilter.ShipmentEvent)
                            }
                        });
        }
    }
    
    private BsonDocument StageProjectionWithOrganization
    {
        get
        {
            return new BsonDocument("$project",
                    new BsonDocument
                        {
                            { "JobKey", 1 },
                            { "Key", 1 },
                            { "Shipments", 1 },
                            { "FilterEvent",1},
                            { "Organization",
                                new BsonDocument("$mergeObjects",
                                new BsonDocument("$filter",
                                    new BsonDocument {
                                        { "input", "$Shipments.OrganizationAddressCollection" },
                                        { "as", "item" },
                                        { "cond",
                                            new BsonDocument("$and",
                                            new BsonArray
                                            {
                                                new BsonDocument("$eq",
                                                    new BsonArray
                                                    {
                                                        "$$item.AddressType",
                                                        CONTROLLINGAGENT
                                                    }),
                                                new BsonDocument("$eq",
                                                new BsonArray
                                                    {
                                                        "$$item.Country.Code",
                                                        CountryCode
                                                    })
                                            })
                                        }
                                    }

                                    )
                                )

                            }
                        });
        }
    }

    private BsonDocument StageNotEmptyOrganization
    {
        get
        {
            return new BsonDocument("$match", 
                    new BsonDocument("Organization", 
                        new BsonDocument("$ne", new BsonDocument())
                    ));
        }
    }
   
    private BsonDocument StageProjectionWithStatus
    {
        get
        {
            return new BsonDocument("$project",
                    new BsonDocument
                        {
                            { "JobKey", 1 },
                            { "Key", 1 },
                            { "Shipments", 1 },
                            { "FilterEvent",1},
                            { "Status",
                                new BsonDocument("$cond",
                                new BsonDocument
                                {
                                    { "if",
                                        new BsonDocument("$eq",
                                        new BsonArray
                                        {
                                            "$Organization.Country.Code",
                                            CountryCode
                                        }) },
                                    { "then", "Local Control" },
                                    { "else", "Nominator" }
                                })
                            }
                        });
        }
    }
    private BsonDocument StageGroupPeriod(string period)
    {
        return new BsonDocument("$group", 
                new BsonDocument
                {
                    { "_id", 
                        new BsonDocument
                        {
                            { "Status", "$Status" }, 
                            { "Period", period }
                        } 
                    }, 
                    { "Value", 
                        new BsonDocument("$sum", 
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
                        { "Status", "$_id.Status" }, 
                        { "Currency", Currency },
                        { "Period", "$_id.Period" }, 
                        { "Value", 1 }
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
        listQuery.Add(StageMatchDateAndCurrency(StartDate,EndDate,Currency));
        listQuery.Add(StageProjectionWithOrganization);
        listQuery.Add(StageNotEmptyOrganization);
        listQuery.Add(StageProjectionWithStatus);
        listQuery.Add(StageGroupPeriod(PERIOD_PREVIOUS));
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
                                    { "Currency", "$Currency" }, 
                                    { "Period", "$Period" }, 
                                    { "Value", "$Value" },
                                    { "Status", "$Status" }
                                }) 
                            }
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
                            new BsonDocument
                            {
                                { "Local", 
                                new BsonDocument("$mergeObjects", 
                                new BsonDocument("$filter", 
                                new BsonDocument
                                        {
                                            { "input", "$Items" }, 
                                            { "as", "item" }, 
                                            { "cond", 
                                                new BsonDocument("$and", 
                                                new BsonArray
                                                {
                                                    new BsonDocument("$eq", 
                                                    new BsonArray
                                                        {
                                                            "$$item.Period",
                                                            "Current"
                                                        }),
                                                    new BsonDocument("$eq", 
                                                    new BsonArray
                                                        {
                                                            "$$item.Status",
                                                            "Local Control"
                                                        })
                                                }) }
                                        })) }, 
                                { "Nominator", 
                                        new BsonDocument("$mergeObjects", 
                                        new BsonDocument("$filter", 
                                        new BsonDocument
                                        {
                                            { "input", "$Items" }, 
                                            { "as", "item" }, 
                                            { "cond", 
                                                new BsonDocument("$and", 
                                                new BsonArray
                                                {
                                                    new BsonDocument("$eq", 
                                                    new BsonArray
                                                        {
                                                            "$$item.Period",
                                                            "Current"
                                                        }),
                                                    new BsonDocument("$eq", 
                                                    new BsonArray
                                                        {
                                                            "$$item.Status",
                                                            "Nominator"
                                                        })
                                                }) }
                                        })) }
                            } }, 
                            { "Previous", 
                            new BsonDocument
                            {
                                { "Local", 
                                        new BsonDocument("$mergeObjects", 
                                        new BsonDocument("$filter", 
                                        new BsonDocument
                                        {
                                            { "input", "$Items" }, 
                                            { "as", "item" }, 
                                            { "cond", 
                                                new BsonDocument("$and", 
                                                new BsonArray
                                                {
                                                    new BsonDocument("$eq", 
                                                    new BsonArray
                                                        {
                                                            "$$item.Period",
                                                            "Previous"
                                                        }),
                                                    new BsonDocument("$eq", 
                                                    new BsonArray
                                                        {
                                                            "$$item.Status",
                                                            "Local Control"
                                                        })
                                                }) }
                                        })) }, 
                                { "Nominator", 
                                        new BsonDocument("$mergeObjects", 
                                        new BsonDocument("$filter", 
                                        new BsonDocument
                                        {
                                            { "input", "$Items" }, 
                                            { "as", "item" }, 
                                            { "cond", 
                                                new BsonDocument("$and", 
                                                new BsonArray
                                                {
                                                    new BsonDocument("$eq", 
                                                    new BsonArray
                                                        {
                                                            "$$item.Period",
                                                            "Previous"
                                                        }),
                                                    new BsonDocument("$eq", 
                                                    new BsonArray
                                                        {
                                                            "$$item.Status",
                                                            "Nominator"
                                                        })
                                                }) }
                                        })) }
                            } }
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
                            { "Changes", 
                            new BsonDocument
                            {
                                { "LocalValue", 
                                        new BsonDocument("$toDouble", 
                                        new BsonDocument("$subtract", 
                                        new BsonArray
                                        {
                                            new BsonDocument("$ifNull", 
                                            new BsonArray
                                                {
                                                    "$Current.Local.Value",
                                                    0.0
                                                }),
                                            new BsonDocument("$ifNull", 
                                            new BsonArray
                                                {
                                                    "$Previous.Local.Value",
                                                    0.0
                                                })
                                        })) }, 
                                { "NominatorValue", 
                                        new BsonDocument("$toDouble", 
                                        new BsonDocument("$subtract", 
                                        new BsonArray
                                        {
                                            new BsonDocument("$ifNull", 
                                            new BsonArray
                                                {
                                                    "$Current.Nominator.Value",
                                                    0.0
                                                }),
                                            new BsonDocument("$ifNull", 
                                            new BsonArray
                                                {
                                                    "$Previous.Nominator.Value",
                                                    0.0
                                                })
                                        })) }
                            } }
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
        Pipeline.Add(StageMatchDateAndCurrency(StartDate,EndDate,Currency));
        Pipeline.Add(StageProjectionWithOrganization);
        Pipeline.Add(StageNotEmptyOrganization);
        Pipeline.Add(StageProjectionWithStatus);
        Pipeline.Add(StageGroupPeriod(PERIOD_CURRENT));
        Pipeline.Add(StageProjectionWithPeriod);
        Pipeline.Add(UnionWith(PrevStartDate,PrevEndDate));
        Pipeline.Add(StageGroupAll);
        Pipeline.Add(StageProjectionPeriod);
        Pipeline.Add(StageProjectionChanges);

        return Pipeline;
    }

    #endregion




}