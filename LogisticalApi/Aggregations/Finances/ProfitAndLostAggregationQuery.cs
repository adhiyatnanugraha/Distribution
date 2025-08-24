using CargowiseLibrary.UniversalTransaction;
using LogisticalApi.Dtos;
using MongoDB.Bson;

public class ProfitAndLostAggregationQuery 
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
    public ProfitAndLostAggregationQuery(ControlTowerFilterDto? controlTowerfilter, DateType dateType,
    string countryCode, string startDate, string endDate,string currencyCode,string accountCode) 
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
            if (_controlTowerfilter.ShipmentEvent != null)
            {
                List<BsonDocument> condition = new List<BsonDocument>();

                if (_controlTowerfilter.ShipmentEvent.IMP)
                {
                    condition.Add(CondImpShipment);
                }

                if (_controlTowerfilter.ShipmentEvent.EXP)
                {
                    condition.Add(CondExpShipment);
                }

                if (ControlTowerFilter.ShipmentEvent.Domestic)
                {
                    condition.Add(CondDomesticShipment);
                }

                if (_controlTowerfilter.ShipmentEvent.CrossTrade)
                {
                    condition.Add(CondCrossTrade);
                }

                filterDocument = ConditionApply(condition);
            }

            return filterDocument;
        }
    }

    public BsonDocument FilterMatchesGLAccount(List<string> glAccounts)
    {
        List<BsonDocument> accountList = new List<BsonDocument>();
        foreach(var item in glAccounts)
        {
            var regMatch = new BsonDocument("$regexMatch", 
                        new BsonDocument
                        {
                            { "input", "$$account.GLAccount.AccountCode" }, 
                            { "regex", $"^{item}" }, 
                            { "options", "i" }
                        });

            accountList.Add(regMatch);
        }
        
        return new BsonDocument("$or", new BsonArray(accountList));
    }

    #endregion

    #region main query

    public BsonDocument StageInitializeFilterDocument
    {
        get
        {
            
            return new BsonDocument("$match", 
                    new BsonDocument("UniversalTransactionData.TransactionInfo.DataContext.Company.Country.Code", CountryCode));
        }
    }

    protected BsonDocument StageProjectionBase
    {
        get
        {
            return new BsonDocument("$project", 
                    new BsonDocument
                        {
                            { "JobKey",
                                new BsonDocument("$map",
                                new BsonDocument
                                {
                                    { "input",
                                        new BsonDocument("$filter",
                                            new BsonDocument
                                            {
                                                { "input", "$UniversalTransactionData.TransactionInfo.PostingJournalCollection" },
                                                { "as", "account" },
                                                { "cond",
                                                    FilterMatchesGLAccount(GlAccount)
                                                }
                                            })
                                    },
                                    { "as", "item" },
                                    { "in",
                                        new BsonDocument
                                        {
                                            { "Key", "$$item.Job" },
                                            { "GLAccount", "$$item.GLAccount" },
                                            { "JobRecognitionDate",
                                                new BsonDocument("$toDate", "$$item.JobRecognitionDate") },
                                            { "LocalAmount",
                                                new BsonDocument("$toDouble", "$$item.LocalAmount")
                                            },
                                            { "LocalCurrency", "$$item.LocalCurrency" }
                                        }
                                    }
                                }) },
                            { "Shipments",
                                new BsonDocument("$map",
                                new BsonDocument
                                {
                                    { "input", "$UniversalTransactionData.TransactionInfo.ShipmentCollection" },
                                    { "as", "shipment" },
                                    { "in",
                                        new BsonDocument
                                        {
                                            { "DataSourceCollection",
                                                new BsonDocument("$mergeObjects",
                                                new BsonDocument("$filter",
                                                new BsonDocument
                                                    {
                                                        { "input", "$$shipment.DataContext.DataSourceCollection" },
                                                        { "as", "itemKey" },
                                                        { "cond",
                                                            new BsonDocument("$eq",
                                                            new BsonArray
                                                            {
                                                                "$$itemKey.Type",
                                                                "ForwardingShipment"
                                                            }) }
                                                    }))
                                            },
                                            { "OrganizationAddressCollection",
                                                new BsonDocument("$cond",
                                                new BsonDocument
                                                {
                                                    { "if",
                                                        new BsonDocument("$eq",
                                                        new BsonArray
                                                        {
                                                            "$$shipment.SubShipmentCollection",
                                                            BsonNull.Value
                                                        })
                                                    },
                                                    { "then", "$$shipment.OrganizationAddressCollection" },
                                                    { "else",
                                                        new BsonDocument("$getField",
                                                        new BsonDocument
                                                        {
                                                            { "field", "OrganizationAddressCollection" },
                                                            { "input",
                                                                new BsonDocument("$arrayElemAt",
                                                                new BsonArray
                                                                {
                                                                    "$$shipment.SubShipmentCollection",
                                                                    0
                                                                }) }
                                                        }) }
                                                })
                                            },
                                            { "SubShipment", "$$shipment.SubShipmentCollection" }
                                        }
                                    }
                                })
                            }
                        });
        }
    }
    
    protected BsonDocument StageUnwindJobKey
    {
        get{
            return new BsonDocument("$unwind", 
                        new BsonDocument("path", "$JobKey"));   
        }
    }
    protected BsonDocument StageProjectionShipmentMatchingJobKey
    {
        get
        {
            return  new BsonDocument("$project", 
                        new BsonDocument
                            {
                                { "JobKey", 1 },
                                { "Key", "$JobKey.Key.Key" },
                                { "Shipments",
                                        new BsonDocument("$mergeObjects",
                                        new BsonDocument("$filter",
                                        new BsonDocument
                                        {
                                            { "input", "$Shipments" },
                                            { "as", "itemShipment" },
                                            { "cond",
                                                new BsonDocument("$eq",
                                                new BsonArray
                                                {
                                                    "$$itemShipment.DataSourceCollection.Key",
                                                    "$JobKey.Key.Key"
                                                }) }
                                        }))
                                },
                            });
        }
    }
    

    private BsonDocument DomCondition(string country)
    {
        return new BsonDocument("$and",
                new BsonArray
                    {
                        new BsonDocument("$ne",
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
                                                })
                                            }
                                        })
                                ,
                                new BsonArray()
                            }),
                        new BsonDocument("$ne",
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
                                new BsonArray()
                            })
                    });
        
    }
    
    private BsonDocument ImportCondition(string country)
    {

        return new BsonDocument("$and",
                new BsonArray
                    {
                            new BsonDocument("$ne",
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
                                                    })
                                                }
                                            }),
                                    new BsonArray()
                                }),
                            new BsonDocument("$ne",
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
                                            })
                                        ,
                                    new BsonArray()
                                })
                    });

    }
    private BsonDocument ExportCondition(string country)
    {
        
            return new BsonDocument("$and",
                    new BsonArray
                        {
                            new BsonDocument("$ne",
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
                                                    })
                                                }
                                            }),
                                    new BsonArray()
                                }),
                            new BsonDocument("$ne",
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
                                    new BsonArray()
                                })
                        });
        
    }

    private BsonDocument CrossCondition(string country)
    {
        
            return new BsonDocument("$and",
                    new BsonArray
                        {
                            new BsonDocument("$ne",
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
                                                    })
                                                }
                                            }),
                                    new BsonArray()
                                }),
                            new BsonDocument("$ne",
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
                                    new BsonArray()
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

    protected BsonDocument StageProjectionFilterEvent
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

    protected BsonDocument StageMatchDateAndCurrency(DateTime starDate, DateTime endDate, string currrency)
    {
        return new BsonDocument("$match", 
                new BsonDocument
                {
                    { "JobKey.JobRecognitionDate",
                        new BsonDocument
                        {
                            { "$gte", starDate },
                            { "$lte", endDate }
                        }
                    },
                    { "JobKey.LocalCurrency.Code", currrency },
                    { "FilterEvent", BsonBoolean.True },
                });
        
    }
    protected BsonDocument StageGroupPeriod(string period)
    {
        return new BsonDocument("$group", 
                new BsonDocument
                {
                    { "_id", 
                        new BsonDocument
                        {
                            { "Currency", "$Currency.Code" },
                            { "Period", period }
                        } 
                    }, 
                    { "Value", 
                        new BsonDocument("$sum", 
                        new BsonDocument("$toDouble", "$JobKey.LocalAmount")) 
                    }
                });
    }
    

    protected BsonDocument StageProjectionWithPeriod(string currency)
    {
        
            return new BsonDocument("$project", 
                    new BsonDocument
                    {
                        { "_id", 0 }, 
                        { "Currency", currency },
                        { "Period", "$_id.Period" }, 
                        { "Value", 1 }
                    });
        
    }

    private BsonDocument UnionWith(DateTime startDate, DateTime endDate,string currency)
    {

        return new BsonDocument("$unionWith",
                new BsonDocument
                {
                        { "coll", "UniversalTransaction" },
                        { "pipeline",
                            new BsonArray(QueryUnionWith(startDate,endDate,currency))
                        }
                });

    }
    private List<BsonDocument> QueryUnionWith(DateTime startDate, DateTime endDate,string currency)
    {
        List<BsonDocument> listQuery = new List<BsonDocument>();

        listQuery.Add(StageProjectionBase);
        listQuery.Add(StageUnwindJobKey);
        listQuery.Add(StageProjectionShipmentMatchingJobKey);
        listQuery.Add(StageProjectionFilterEvent);
        listQuery.Add(StageMatchDateAndCurrency(startDate,endDate,currency));
        listQuery.Add(StageGroupPeriod(PERIOD_PREVIOUS));
        listQuery.Add(StageProjectionWithPeriod(currency));
        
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
                                    { "Value", "$Value" }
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
                                new BsonDocument("$mergeObjects", 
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
                                    })) }, 
                            { "Previous", 
                                    new BsonDocument("$mergeObjects", 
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
                                    })) }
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
                                { "Value", 
                                        new BsonDocument("$toDouble", 
                                        new BsonDocument("$subtract", 
                                        new BsonArray
                                        {
                                            new BsonDocument("$ifNull", 
                                            new BsonArray
                                                {
                                                    "$Current.Value",
                                                    0.0
                                                }),
                                            new BsonDocument("$ifNull", 
                                            new BsonArray
                                                {
                                                    "$Previous.Value",
                                                    0.0
                                                })
                                        })) }, 
                                { "Percent", 
                                        new BsonDocument("$toDouble", 
                                        new BsonDocument("$cond", 
                                        new BsonDocument
                                        {
                                            { "if", 
                                                new BsonDocument("$gt", 
                                                new BsonArray
                                                {
                                                    "$Previous.Value",
                                                    0.0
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
                                                                    new BsonDocument("$ifNull", 
                                                                    new BsonArray
                                                                        {
                                                                            "$Current.Value",
                                                                            0.0
                                                                        }),
                                                                    "$Previous.Value"
                                                                }),
                                                            "$Previous.Value"
                                                        }),
                                                    100
                                                }) }, 
                                            { "else", 0.0 }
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
        Pipeline.Add(StageGroupPeriod(PERIOD_CURRENT));
        Pipeline.Add(StageProjectionWithPeriod(Currency));
        Pipeline.Add(UnionWith(PrevStartDate,PrevEndDate,Currency));
        Pipeline.Add(StageGroupAll);
        Pipeline.Add(StageProjectionPeriod);
        Pipeline.Add(StageProjectionChanges);

        return Pipeline;
    }

    #endregion




}