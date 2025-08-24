using CargowiseLibrary.UniversalShipment;
using LogisticalApi.Dtos;
using MongoDB.Bson;

public class CustomerAggregationQuery
{
    private readonly string CONSIGNOR = "ConsignorDocumentaryAddress";
    private readonly string CONSIGNEE = "ConsigneeDocumentaryAddress";
    private string _countryCode = string.Empty;
    private string _currencyCode = string.Empty;
    private ControlTowerFilterDto? _controlTowerfilter;
    private DateType _dateType;
    private DateTime _startDate;
    private DateTime _endDate;
    private List<BsonDocument> _unionQueryList;
    private List<BsonDocument> _pipeline;

    public CustomerAggregationQuery(ControlTowerFilterDto? controlTowerfilter, DateType dateType, string countryCode
        , string startDate, string endDate, string currencyCode)
    {
        this._controlTowerfilter = controlTowerfilter;
        this._dateType = dateType;
        this._countryCode = countryCode;
        this._currencyCode = currencyCode;
        this._startDate = DateTime.Parse(startDate);
        this._endDate = DateTime.Parse(endDate);
        this._unionQueryList = new List<BsonDocument>();
        this._pipeline = new List<BsonDocument>();
    }

    public List<BsonDocument> Pipeline
    {
        get
        {
            return _pipeline;
        }
    }

    public List<BsonDocument> UnionQueryList
    {
        get
        {
            return _unionQueryList;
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
    public string Currency { get { return _currencyCode; } }
    public DateType DateType { get { return _dateType; } }

    #region filter by Shipment type {IMP, EXP, CROSS TRADE}

    public BsonDocument CondExpShipment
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
    public BsonDocument CondImpShipment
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
    public BsonDocument CondDomesticShipment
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
    public BsonDocument ConditionApply(List<BsonDocument> condition)
    {
        return new BsonDocument("$or", new BsonArray(condition));
    }
    public BsonDocument CondCrossTrade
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
    public BsonDocument? FilterDocument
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

                if (_controlTowerfilter.ShipmentEvent.Domestic)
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

    #endregion

    #region filter by Control Tower
    private BsonDocument FilterByTransportMode
    {
        get
        {
            return new BsonDocument("$match",
                new BsonDocument("TransportMode.Code",
                new BsonDocument("$eq", _controlTowerfilter.TransportMode.Trim()))
            );
        }
    }
    private BsonDocument FilterByContainerMode
    {
        get
        {
            return new BsonDocument("$match",
                new BsonDocument("ContainerMode.Code",
                new BsonDocument("$eq", _controlTowerfilter.ContainerMode.Trim()))
            );
        }
    }

    private BsonDocument FilterByCompanyName
    {
        get
        {
            return new BsonDocument("$match",
                new BsonDocument("Organization.CompanyName", _controlTowerfilter.Company.Trim())
            );
        }
    }
    #endregion

    #region main query
    public BsonDocument StageInitialFilter
    {
        get
        {
            return new BsonDocument("$match", 
                new BsonDocument("$and", 
                new BsonArray
                        {
                            new BsonDocument("UniversalShipmentData.Shipment.SubShipmentCollection.DateCollection", 
                            new BsonDocument("$elemMatch", 
                            new BsonDocument
                                    {
                                        { "Type", 5 }, 
                                        { "Value", 
                            new BsonDocument("$ne", "") }
                                    })),
                            new BsonDocument("UniversalShipmentData.Shipment.SubShipmentCollection.OrganizationAddressCollection", 
                            new BsonDocument("$elemMatch", 
                            new BsonDocument("$or", 
                            new BsonArray
                                        {
                                            new BsonDocument("AddressType", 
                                            new BsonDocument("$eq", CONSIGNEE)),
                                            new BsonDocument("AddressType", 
                                            new BsonDocument("$eq", CONSIGNOR))
                                        }))),
                            new BsonDocument("$and", 
                            new BsonArray
                                {
                                    new BsonDocument("UniversalShipmentData.Shipment.DataContext.Company.Country.Code", CountryCode),
                                    new BsonDocument("UniversalShipmentData.Shipment.SubShipmentCollection.JobCosting.Currency.Code", Currency),
                                    new BsonDocument("UniversalShipmentData.Shipment.SubShipmentCollection.JobCosting", 
                                    new BsonDocument("$ne", BsonNull.Value))
                                })
                        }));
        }
    }

    private BsonDocument ProjectionBase
    {
        get
        {
            return new BsonDocument("$project",
                    new BsonDocument
                        {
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
                                                        { "as", "itemCol" },
                                                        { "cond",
                                                            new BsonDocument("$and",
                                                            new BsonArray
                                                            {
                                                                new BsonDocument("$eq",
                                                                new BsonArray
                                                                {
                                                                    "$$itemCol.Type",
                                                                    DateType
                                                                }),
                                                                new BsonDocument("$ne",
                                                                new BsonArray
                                                                {
                                                                    "$$itemCol.Value",
                                                                    ""
                                                                }),
                                                                new BsonDocument("$ne",
                                                                new BsonArray
                                                                {
                                                                    "$$itemCol.Value",
                                                                     BsonNull.Value
                                                                })
                                                            
                                                            })
                                                        }
                                                    })
                                                }
                                            })
                                        },
                                        { "initialValue", new BsonArray() },
                                        { "in",
                                            new BsonDocument("$concatArrays",
                                            new BsonArray{ "$$value", "$$this"})
                                        }
                                    }))
                            },
                            { "JobCosting",
                                new BsonDocument("$mergeObjects", "$UniversalShipmentData.Shipment.SubShipmentCollection.JobCosting")
                            },
                            { "Volume", "$UniversalShipmentData.Shipment.TotalVolume" },
                            { "OrganizationAddressCollection",
                                new BsonDocument("$reduce",
                                new BsonDocument
                                {
                                    { "input", "$UniversalShipmentData.Shipment.SubShipmentCollection.OrganizationAddressCollection" },
                                    { "initialValue", new BsonArray() },
                                    { "in",
                                        new BsonDocument("$concatArrays",
                                        new BsonArray
                                        {
                                            "$$value",
                                            "$$this"
                                        }) }
                                })
                            },
                            { "TransportMode", "$UniversalShipmentData.Shipment.TransportMode" },
                            { "ContainerMode", "$UniversalShipmentData.Shipment.ContainerMode" }
                        });
        }
    }

    private BsonDocument AddNewFieldDate
    {
        get
        {
            return new BsonDocument("$addFields",
                    new BsonDocument("DateFilter",
                    new BsonDocument("$dateFromString",
                    new BsonDocument("dateString", "$DateCollection.Value"))));
        }
    }
    private BsonDocument FilterByRangeDate(DateTime startDate, DateTime endDate)
    {

        return new BsonDocument
            {
                {
                    "$match",
                        new BsonDocument("$and",
                             new BsonArray
                            {
                                new BsonDocument("DateFilter",
                                new BsonDocument("$ne", BsonNull.Value)),
                                new BsonDocument("DateFilter",
                                    new BsonDocument
                                    {
                                        { "$gte", startDate },
                                        { "$lte", endDate }
                                    })
                    })
                }
            };

    }

    private BsonDocument FilterByShipmentEvent
    {
        get
        {
            return new BsonDocument
            {
                {
                    "$project",
                        new BsonDocument
                            {
                                { "TransportMode", 1 },
                                { "ContainerMode", 1 },
                                { "Volume", 1 },
                                { "JobCosting", 1 },
                                { "DateCollection", 1 },
                                { "Organization",
                                    new BsonDocument("$filter",
                                    new BsonDocument
                                                {
                                                    { "input", "$OrganizationAddressCollection" },
                                                    { "as", "item" },
                                                    { "cond",
                                                        FilterDocument
                                                    }
                                                 })
                                },
                                { "ChargeLineCollection",
                                    new BsonDocument("$filter",
                                    new BsonDocument
                                    {
                                        { "input", "$JobCosting.ChargeLineCollection" },
                                        { "as", "item" },
                                        { "cond",
                                            new BsonDocument("$ne",
                                            new BsonArray
                                            {
                                                "$$item.Debtor.Key",
                                                " "
                                            })
                                        }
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
                                { "Debtor", 
                                    new BsonDocument("$reduce", 
                                    new BsonDocument
                                    {
                                        { "input", "$JobCosting.ChargeLineCollection.Debtor.Key" }, 
                                        { "initialValue", new BsonArray() }, 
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
                                                    }) 
                                                }, 
                                                { "then", "$$value" }, 
                                                { "else", 
                                                    new BsonDocument("$concatArrays", 
                                                    new BsonArray
                                                    {
                                                        "$$value",
                                                        new BsonArray{"$$this"}
                                                    }) 
                                                }
                                            }) 
                                        }
                                        }) 
                                },
                                { "Currency", "$JobCosting.Currency" }
                            }
                }
            };
        }
    }
    private BsonDocument FilterOrgNotNull
    {
        get
        {
            return new BsonDocument("$match", 
                    new BsonDocument("$and", 
                    new BsonArray
                    {
                        new BsonDocument("Organization", 
                        new BsonDocument("$size", 2)),
                        new BsonDocument("ChargeLineCollection", 
                        new BsonDocument("$ne", 
                        new BsonArray())),
                        new BsonDocument("Organization", 
                        new BsonDocument("$ne", 
                        new BsonArray()))
                    }));
        }
    }

    private BsonDocument StageProjectionWithChargeLine
    {
        get
        {
            return new BsonDocument("$project",
                    new BsonDocument
                        {
                            { "TransportMode", 1 },
                            { "ContainerMode", 1 },
                            { "Volume", 1 },
                            { "JobCosting", 1 },
                            { "DateCollection", 1 },
                            { "Organization", 1 },
                            { "ChargeLineCollection", 1 },
                            { "Debtor", 1 }, 
                            { "Revenue", "$SellLocalAmount" }, 
                            { "Cost", "$CostLocalAmount" }
                        });
        }
    }
    private BsonDocument UnwindOrganisation
    {
        get
        {
            return new BsonDocument("$unwind", 
                        new BsonDocument("path", "$Debtor"));
        }
    }
    private BsonDocument UnwindChargeLine
    {
        get
        {
            return new BsonDocument("$unwind",
                    new BsonDocument("path", "$ChargeLineCollection"));
        }
    }
    private BsonDocument GroupByCompany(string period)
    {

        return new BsonDocument("$group",
                new BsonDocument
                    {
                        { "_id",
                            new BsonDocument
                            {
                                { "Company", "$Debtor" },
                                { "Period", period }
                            }
                        },
                        { "Shipment",
                            new BsonDocument("$count",
                            new BsonDocument())
                        },
                        { "Revenue",
                            new BsonDocument("$sum",
                            new BsonDocument("$toDouble", "$Revenue")) },
                        { "Volume",
                            new BsonDocument("$sum",
                            new BsonDocument("$toDouble", "$Volume")) },
                        { "Gp",
                            new BsonDocument("$sum",
                            new BsonDocument("$toDouble",
                            new BsonDocument("$subtract",
                            new BsonArray
                            {
                                new BsonDocument("$toDouble", "$Revenue"),
                                new BsonDocument("$toDouble", "$Cost")
                            })))
                        }
                    });

    }
    private BsonDocument ProjectionFirstStage
    {
        get
        {
            return new BsonDocument
            {
                {
                    "$project",
                        new BsonDocument
                        {
                                { "_id", 0 },
                                { "Name", "$_id.Company" },
                                { "Period", "$_id.Period" },
                                { "Items",
                                    new BsonDocument
                                    {
                                        { "Shipment", "$Shipment" },
                                        { "Revenue", "$Revenue" },
                                        { "Volume", "$Volume" },
                                        { "Gp", "$Gp" }
                                    }
                                }
                        }
                }
            };
        }
    }
    private BsonDocument UnionWith
    {
        get
        {
            return new BsonDocument
            {
                {
                    "$unionWith",
                    new BsonDocument
                    {
                        { "coll", "UniversalShipments" },
                        { "pipeline",
                            UnionQuery(PrevStartDate,PrevEndDate)
                        }
                    }
                }
            };
        }
    }
    private BsonDocument GroupByCompanyName
    {
        get
        {
            return new BsonDocument
            {
                {
                    "$group",
                            new BsonDocument
                                {
                                    { "_id", "$Name" },
                                    { "Items",
                                     new BsonDocument("$push",
                                            new BsonDocument
                                            {
                                                { "Period", "$Period" },
                                                { "Shipment", "$Items.Shipment" },
                                                { "Revenue", "$Items.Revenue" },
                                                { "Volume", "$Items.Volume" },
                                                { "Gp", "$Items.Gp" }
                                            })
                                    }
                                }
                }
            };
        }
    }
    private BsonDocument ProjectionIntoCurrentAndPrev
    {
        get
        {
            return new BsonDocument
            {
                {
                    "$project",
                    new BsonDocument
                        {
                            { "_id", 0 },
                            { "Name", "$_id" },
                            { "Current",
                                new BsonDocument("$mergeObjects",
                                new BsonDocument("$filter",
                                new BsonDocument
                                {
                                    { "input", "$Items" },
                                    { "as", "current" },
                                    { "cond",
                                        new BsonDocument("$eq",
                                        new BsonArray
                                        {
                                            "$$current.Period",
                                            "Current"
                                        }) }
                                }))
                            },
                            { "Previous",
                                new BsonDocument("$mergeObjects",
                                new BsonDocument("$filter",
                                new BsonDocument
                                {
                                    { "input", "$Items" },
                                    { "as", "previous" },
                                    { "cond",
                                        new BsonDocument("$eq",
                                        new BsonArray
                                        {
                                            "$$previous.Period",
                                            "Previous"
                                        }) }
                                }))
                            }
                        }
                }
            };
        }
    }
    private BsonDocument ProjectionWithChanges
    {
        get
        {
            return new BsonDocument("$project",
    new BsonDocument
        {
            { "Name", 1 },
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
                    { "Percentage",
    new BsonDocument("$ifNull",
    new BsonArray
                        {
                            new BsonDocument("$cond",
                            new BsonDocument
                                {
                                    { "if",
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
                                            })
                                     },
                                    { "then", 0.0 },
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
                                                    100
                                                }) },
                                            { "else", 0.0 }
                                        }) }
                                }),
                            0.0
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
                    { "Percentage",
    new BsonDocument("$ifNull",
    new BsonArray
                        {
                            new BsonDocument("$cond",
                            new BsonDocument
                                {
                                    { "if",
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
                                            })
                                     },
                                    { "then", 0.0 },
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
                                                    100
                                                }) },
                                            { "else", 0.0 }
                                        }) }
                                }),
                            0.0
                        }) }
                } },
                { "Volume",
    new BsonDocument
                {
                    { "Value",
    new BsonDocument("$subtract",
    new BsonArray
                        {
                            new BsonDocument("$ifNull",
                            new BsonArray
                                {
                                    "$Current.Volume",
                                    0
                                }),
                            new BsonDocument("$ifNull",
                            new BsonArray
                                {
                                    "$Previous.Volume",
                                    0
                                })
                        }) },
                    { "Percentage",
    new BsonDocument("$ifNull",
    new BsonArray
                        {
                            new BsonDocument("$cond",
                            new BsonDocument
                                {
                                    { "if",
                                        new BsonDocument("$eq",
                                            new BsonArray
                                                {
                                                    new BsonDocument("$ifNull",
                                                    new BsonArray
                                                        {
                                                            "$Previous.Volume",
                                                            0
                                                        }),
                                                    0
                                                })
                                    },
                                    { "then", 0.0 },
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
                                                                    "$Previous.Volume",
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
                                                                    "$Current.Volume",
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
                                                                    "$Current.Volume",
                                                                    "$Previous.Volume"
                                                                }),
                                                            "$Previous.Volume"
                                                        }),
                                                    100
                                                }) },
                                            { "else", 0.0 }
                                        }) }
                                }),
                            0.0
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
                    { "Percentage",
    new BsonDocument("$ifNull",
    new BsonArray
                        {
                            new BsonDocument("$cond",
                            new BsonDocument
                                {
                                    { "if",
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
                                                })                                    
                                     },
                                    { "then", 0.0 },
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
                                                    100
                                                }) },
                                            { "else", 0.0 }
                                        }) }
                                }),
                            0.0
                        }) }
                } }
            } }
        });
        }
    }

    
    private BsonDocument SortByDataCategory(DataCategory? dataCategory)
    {
        var key = dataCategory switch
        {
            { Shipments: true } => "Current.Shipment",
            { Revenue: true } => "Current.Revenue",
            { GrossProfit: true } => "Current.Gp",
            _ => "Current.Volume"
        };

        var sortByKey = new BsonDocument("$sort", new BsonDocument
        {
            { key, -1 },
            { "Name", 1 }
        });

        return sortByKey;
    }

    public virtual List<BsonDocument> BuildQuery()
    {
        _pipeline.Add(StageInitialFilter);
        _pipeline.Add(ProjectionBase);
        _pipeline.Add(AddNewFieldDate);
        _pipeline.Add(FilterByRangeDate(StartDate, EndDate));
        _pipeline.Add(FilterByShipmentEvent);
        _pipeline.Add(FilterOrgNotNull);
        _pipeline.Add(StageProjectionWithChargeLine);

        if (!string.IsNullOrEmpty(ControlTowerFilter.TransportMode))
            _pipeline.Add(FilterByTransportMode);
        if (!string.IsNullOrEmpty(ControlTowerFilter.ContainerMode))
            _pipeline.Add(FilterByContainerMode);

        _pipeline.Add(UnwindOrganisation);
        // _pipeline.Add(UnwindChargeLine);

        if (!string.IsNullOrEmpty(ControlTowerFilter.Company))
            _pipeline.Add(FilterByCompanyName);

        _pipeline.Add(GroupByCompany("Current"));
        _pipeline.Add(ProjectionFirstStage);
        _pipeline.Add(UnionWith);
        _pipeline.Add(GroupByCompanyName);
        _pipeline.Add(ProjectionIntoCurrentAndPrev);
        _pipeline.Add(ProjectionWithChanges);
        _pipeline.Add(SortByDataCategory(ControlTowerFilter.DataCategory));

        return _pipeline;
    }
    #endregion

    #region UnionWith Pipeline

    private BsonArray UnionQuery(DateTime startDate, DateTime endDate)
    {

        _unionQueryList.Add(StageInitialFilter);
        _unionQueryList.Add(ProjectionBase);
        _unionQueryList.Add(AddNewFieldDate);
        _unionQueryList.Add(FilterByRangeDate(startDate, endDate));
        _unionQueryList.Add(FilterByShipmentEvent);
        _unionQueryList.Add(FilterOrgNotNull);
        _unionQueryList.Add(StageProjectionWithChargeLine);

        if (!string.IsNullOrEmpty(ControlTowerFilter.TransportMode))
            _unionQueryList.Add(FilterByTransportMode);
        if (!string.IsNullOrEmpty(ControlTowerFilter.ContainerMode))
            _unionQueryList.Add(FilterByContainerMode);

        _unionQueryList.Add(UnwindOrganisation);
        // _unionQueryList.Add(UnwindChargeLine);

        if (!string.IsNullOrEmpty(ControlTowerFilter.Company))
            _unionQueryList.Add(FilterByCompanyName);

        _unionQueryList.Add(GroupByCompany("Previous"));
        _unionQueryList.Add(ProjectionFirstStage);

        return new BsonArray(_unionQueryList);

    }
    #endregion


}