using CargowiseLibrary.UniversalShipment;
using LogisticalApi.Dtos;
using MongoDB.Bson;

public class OrgHistorySplitShipVolAggregationQuery : CustomerAggregationQuery
{
    private const string ADDRESS_TYPE_CONSIGNEE = "ConsigneePickupDeliveryAddress";
    private const string ADDRESS_TYPE_CONSIGNOR = "ConsignorPickupDeliveryAddress";
    private readonly string CONSIGNOR = "ConsignorDocumentaryAddress";
    private readonly string CONSIGNEE = "ConsigneeDocumentaryAddress";
    private const string ADDRESS_TYPE_CONTROLLINGAGENT = "ControllingAgent";
    private const string PERIOD_CURRENT = "Current";
    private const string PERIOD_PREVIOUS = "Previous";
    private string _debtorCode = string.Empty;
    private string _currencyCode = string.Empty;
    public OrgHistorySplitShipVolAggregationQuery(ControlTowerFilterDto? controlTowerfilter, DateType dateType,
    string countryCode, string startDate, string endDate, string debtorCode,string currencyCode) : 
    base(controlTowerfilter, dateType, countryCode, startDate, endDate,currencyCode)
    {
        this._debtorCode = debtorCode;
        this._currencyCode = currencyCode;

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

    private BsonDocument StageProjectionBase
    {
        get
        {
            return new BsonDocument("$project",
                    new BsonDocument
                        {
                            { "Organization",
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
                            { "ContainerMode", "$UniversalShipmentData.Shipment.ContainerMode" },
                            { "DateCollection",
                               new BsonDocument("$reduce", 
                                new BsonDocument
                                {
                                    { "input", "$UniversalShipmentData.Shipment.SubShipmentCollection.DateCollection" }, 
                                    { "initialValue", new BsonArray() }, 
                                    { "in", 
                                        new BsonDocument("$concatArrays", 
                                        new BsonArray
                                        {
                                            "$$value",
                                            "$$this"
                                        }) 
                                    }
                                }) 
                            },
                            { "JobCosting", 
                                new BsonDocument("$mergeObjects", "$UniversalShipmentData.Shipment.SubShipmentCollection.JobCosting") 
                            },
                            { "Volume", "$UniversalShipmentData.Shipment.TotalVolume" }
                        });
        }
    }

    private BsonDocument StageProjectionWithDate
    {
        get
        {
            return new BsonDocument("$project",
                    new BsonDocument
                        {
                            { "Organization", 1 },
                            { "ShipmentOrg",
                                new BsonDocument("$filter",
                                new BsonDocument
                                {
                                    { "input", "$Organization" },
                                    { "as", "item" },
                                    { "cond",
                                        FilterDocument 
                                    }
                                }) 
                            },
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
                            { "Volume", 1 }
                        });
        }
    }

    private BsonDocument StageMatchMandatoryNotNull
    {
        get
        {
            return new BsonDocument("$match", 
                    new BsonDocument("$and", 
                    new BsonArray
                    {
                        new BsonDocument("ShipmentOrg", 
                        new BsonDocument("$size", 2))
                    }));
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

    private BsonDocument StageMatchWithDate(DateTime startDate, DateTime endDate)
    {
        return new BsonDocument("$match",
                new BsonDocument("$and",
                new BsonArray
                {
                    new BsonDocument("DateFilter",
                    new BsonDocument("$ne", BsonNull.Value)),
                    new BsonDocument("DateFilter",
                    new BsonDocument
                        {
                            { "$gte",startDate },
                            { "$lte", endDate }
                        })
                }));
    }

    private BsonDocument StageProjectionDebtor
    {
        get
        {
            return new BsonDocument("$project", 
                    new BsonDocument
                        {
                            { "Organization", 1 },
                            { "ControllingAgent", 1 }, 
                            { "TransportMode", 1 }, 
                            { "ContainerMode", 1 }, 
                            { "JobCosting", 1 }, 
                            { "Volume", 1 }, 
                            { "ShipmentOrg", 1 }, 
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
                            { "Currency", 1 }
                        });
        }
    }
    private BsonDocument StageMatchNotEmptyDebtor
    {
        get
        {
            return new BsonDocument("$match", 
                    new BsonDocument("Debtor", 
                    new BsonDocument("$ne", 
                    new BsonArray())));
        }
    }    
    private BsonDocument StageUnwindDebtor
    {
        get
        {
            return new BsonDocument("$unwind", 
                    new BsonDocument("path", "$Debtor"));
        }
    }
    private BsonDocument StageMatchCurrencyDebtor
    {
        get
        {
            return  new BsonDocument("$match", 
                    new BsonDocument("Debtor", _debtorCode));
        }
    }
    private BsonDocument StageProjectionWithStatus
    {
        get
        {
            return new BsonDocument("$project", 
                new BsonDocument
                    {
                        { "Agent", 
                new BsonDocument("$mergeObjects", 
                new BsonDocument("$map", 
                new BsonDocument
                                {
                                    { "input", 
                new BsonDocument("$filter", 
                new BsonDocument
                                        {
                                            { "input", "$Organization" }, 
                                            { "as", "col" }, 
                                            { "cond", 
                new BsonDocument("$eq", 
                new BsonArray
                                                {
                                                    "$$col.AddressType",
                                                    "ControllingAgent"
                                                }) }
                                        }) }, 
                                    { "as", "item" }, 
                                    { "in", 
                                        new BsonDocument("$cond", 
                                        new BsonDocument
                                        {
                                            { "if", 
                                                new BsonDocument("$eq", 
                                                new BsonArray
                                                {
                                                    "$$item.Country.Code",
                                                    CountryCode
                                                }) 
                                            }, 
                                            { "then", 
                                                new BsonDocument("Status", "Local Control") }, 
                                            { "else", 
                                                new BsonDocument("Status", "Nominator") }
                                        }) }
                                })) }, 
                        { "TransportMode", 1 }, 
                        { "ContainerMode", 1 }, 
                        { "JobCosting", 1 }, 
                        { "Volume", 1 }, 
                        { "ControllingAgent", 1 }, 
                        { "Debtor", 1 }, 
                        { "Organization", 1 }, 
                        { "Currency", 1 }
                    }); 
        }
    }

    private BsonDocument StageGroupByPeriod(string period)
    {
        return new BsonDocument("$group", 
                new BsonDocument
                    {
                        { "_id", 
                            new BsonDocument
                            {
                                { "Period", period }, 
                                { "Agent", "$Agent.Status" }
                            } 
                        }, 
                        { "Shipment", 
                            new BsonDocument("$count", 
                            new BsonDocument()) }, 
                        { "Revenue", 
                            new BsonDocument("$sum", 
                            new BsonDocument("$toDouble", "$ChargeLineCollection.SellLocalAmount")) }, 
                        { "Gp", 
                            new BsonDocument("$sum", 
                            new BsonDocument("$subtract", 
                            new BsonArray
                            {
                                new BsonDocument("$toDouble", "$ChargeLineCollection.SellLocalAmount"),
                                new BsonDocument("$toDouble", "$ChargeLineCollection.CostLocalAmount")
                            })) 
                        }, 
                        { "Volume", 
                            new BsonDocument("$sum", 
                            new BsonDocument("$toDouble", "$Volume")) }
                    });

    }
    private BsonDocument UnionWith
    {
        get
        {
            return new BsonDocument("$unionWith",
                    new BsonDocument
                    {
                        { "coll", "UniversalShipments" },
                        { "pipeline",
                            new BsonArray( QueryUnionWith(PrevStartDate,PrevEndDate))
                        }
                    });
        }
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
                                    { "Debtor", "$_id.Debtor" }, 
                                    { "Agent", "$_id.Agent" }, 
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

    private BsonDocument StageProjectionCurrentPrevious
    {
        get
        {
            return new BsonDocument("$project", 
                    new BsonDocument
                        {
                            { "_id", 0 }, 
                            { "Currents", 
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
                                            PERIOD_CURRENT
                                        }) }
                                }) }, 
                            { "Previous", 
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
                                            PERIOD_PREVIOUS
                                        }) }
                                }) }
                        });
        }
    }

    private BsonDocument StageProjectionPeriodWithStatus
    {
        get
        {
            return  new BsonDocument("$project", 
                    new BsonDocument
                        {
                            { "Current", 
                    new BsonDocument
                            {
                                { "Local", 
                    new BsonDocument("$mergeObjects", 
                    new BsonDocument("$filter", 
                    new BsonDocument
                                        {
                                            { "input", "$Currents" }, 
                                            { "as", "item" }, 
                                            { "cond", 
                    new BsonDocument("$and", 
                    new BsonArray
                                                {
                                                    new BsonDocument("$eq", 
                                                    new BsonArray
                                                        {
                                                            "$$item.Period",
                                                            PERIOD_CURRENT
                                                        }),
                                                    new BsonDocument("$eq", 
                                                    new BsonArray
                                                        {
                                                            "$$item.Agent",
                                                            "Local Control"
                                                        })
                                                }) }
                                        })) }, 
                                { "Nominator", 
                    new BsonDocument("$mergeObjects", 
                    new BsonDocument("$filter", 
                    new BsonDocument
                                        {
                                            { "input", "$Currents" }, 
                                            { "as", "item" }, 
                                            { "cond", 
                    new BsonDocument("$and", 
                    new BsonArray
                                                {
                                                    new BsonDocument("$eq", 
                                                    new BsonArray
                                                        {
                                                            "$$item.Period",
                                                            PERIOD_CURRENT
                                                        }),
                                                    new BsonDocument("$eq", 
                                                    new BsonArray
                                                        {
                                                            "$$item.Agent",
                                                            "Nominator"
                                                        })
                                                }) }
                                        })) }
                            } }, 
                            { "Prev", 
                    new BsonDocument
                            {
                                { "Local", 
                    new BsonDocument("$mergeObjects", 
                    new BsonDocument("$filter", 
                    new BsonDocument
                                        {
                                            { "input", "$Previous" }, 
                                            { "as", "item" }, 
                                            { "cond", 
                    new BsonDocument("$and", 
                    new BsonArray
                                                {
                                                    new BsonDocument("$eq", 
                                                    new BsonArray
                                                        {
                                                            "$$item.Period",
                                                            PERIOD_PREVIOUS
                                                        }),
                                                    new BsonDocument("$eq", 
                                                    new BsonArray
                                                        {
                                                            "$$item.Agent",
                                                            "Local Control"
                                                        })
                                                }) }
                                        })) }, 
                                { "Nominator", 
                    new BsonDocument("$mergeObjects", 
                    new BsonDocument("$filter", 
                    new BsonDocument
                                        {
                                            { "input", "$Previous" }, 
                                            { "as", "item" }, 
                                            { "cond", 
                    new BsonDocument("$and", 
                    new BsonArray
                                                {
                                                    new BsonDocument("$eq", 
                                                    new BsonArray
                                                        {
                                                            "$$item.Period",
                                                            PERIOD_PREVIOUS
                                                        }),
                                                    new BsonDocument("$eq", 
                                                    new BsonArray
                                                        {
                                                            "$$item.Agent",
                                                            "Nominator"
                                                        })
                                                }) }
                                        })) }
                            } }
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
                            { "Prev", 1 }, 
                            { "Changes", 
                    new BsonDocument
                            {
                                { "Local", 
                    new BsonDocument
                                {
                                    { "Revenue", 
                    new BsonDocument("$toDouble", 
                    new BsonDocument("$subtract", 
                    new BsonArray
                                            {
                                                new BsonDocument("$ifNull", 
                                                new BsonArray
                                                    {
                                                        "$Current.Local.Revenue",
                                                        0.0
                                                    }),
                                                new BsonDocument("$ifNull", 
                                                new BsonArray
                                                    {
                                                        "$Prev.Local.Revenue",
                                                        0.0
                                                    })
                                            })) }, 
                                    { "Gp", 
                    new BsonDocument("$toDouble", 
                    new BsonDocument("$subtract", 
                    new BsonArray
                                            {
                                                new BsonDocument("$ifNull", 
                                                new BsonArray
                                                    {
                                                        "$Current.Local.Gp",
                                                        0.0
                                                    }),
                                                new BsonDocument("$ifNull", 
                                                new BsonArray
                                                    {
                                                        "$Prev.Local.Gp",
                                                        0.0
                                                    })
                                            })) }, 
                                    { "Volume", 
                    new BsonDocument("$toDouble", 
                    new BsonDocument("$subtract", 
                    new BsonArray
                                            {
                                                new BsonDocument("$ifNull", 
                                                new BsonArray
                                                    {
                                                        "$Current.Local.Volume",
                                                        0.0
                                                    }),
                                                new BsonDocument("$ifNull", 
                                                new BsonArray
                                                    {
                                                        "$Prev.Local.Volume",
                                                        0.0
                                                    })
                                            })) }, 
                                    { "Shipment", 
                    new BsonDocument("$toInt", 
                    new BsonDocument("$subtract", 
                    new BsonArray
                                            {
                                                new BsonDocument("$ifNull", 
                                                new BsonArray
                                                    {
                                                        "$Current.Local.Shipment",
                                                        0
                                                    }),
                                                new BsonDocument("$ifNull", 
                                                new BsonArray
                                                    {
                                                        "$Prev.Local.Shipment",
                                                        0
                                                    })
                                            })) }
                                } }, 
                                { "Nominator", 
                    new BsonDocument
                                {
                                    { "Revenue", 
                    new BsonDocument("$toDouble", 
                    new BsonDocument("$subtract", 
                    new BsonArray
                                            {
                                                new BsonDocument("$ifNull", 
                                                new BsonArray
                                                    {
                                                        "$Current.Nominator.Revenue",
                                                        0.0
                                                    }),
                                                new BsonDocument("$ifNull", 
                                                new BsonArray
                                                    {
                                                        "$Prev.Nominator.Revenue",
                                                        0.0
                                                    })
                                            })) }, 
                                    { "Gp", 
                    new BsonDocument("$toDouble", 
                    new BsonDocument("$subtract", 
                    new BsonArray
                                            {
                                                new BsonDocument("$ifNull", 
                                                new BsonArray
                                                    {
                                                        "$Current.Nominator.Gp",
                                                        0.0
                                                    }),
                                                new BsonDocument("$ifNull", 
                                                new BsonArray
                                                    {
                                                        "$Prev.Nominator.Gp",
                                                        0.0
                                                    })
                                            })) }, 
                                    { "Volume", 
                    new BsonDocument("$toDouble", 
                    new BsonDocument("$subtract", 
                    new BsonArray
                                            {
                                                new BsonDocument("$ifNull", 
                                                new BsonArray
                                                    {
                                                        "$Current.Nominator.Volume",
                                                        0.0
                                                    }),
                                                new BsonDocument("$ifNull", 
                                                new BsonArray
                                                    {
                                                        "$Prev.Nominator.Volume",
                                                        0.0
                                                    })
                                            })) }, 
                                    { "Shipment", 
                    new BsonDocument("$toInt", 
                    new BsonDocument("$subtract", 
                    new BsonArray
                                            {
                                                new BsonDocument("$ifNull", 
                                                new BsonArray
                                                    {
                                                        "$Current.Nominator.Shipment",
                                                        0
                                                    }),
                                                new BsonDocument("$ifNull", 
                                                new BsonArray
                                                    {
                                                        "$Prev.Nominator.Shipment",
                                                        0
                                                    })
                                            })) }
                                } }
                            } }
                        });
        }
    }

    private List<BsonDocument> QueryUnionWith(DateTime startDate, DateTime endDate)
    {
        List<BsonDocument> listQuery = new List<BsonDocument>();

        listQuery.Add(StageInitialFilter);
        listQuery.Add(StageProjectionBase);
        listQuery.Add(StageProjectionWithDate);
        listQuery.Add(StageMatchMandatoryNotNull);
        listQuery.Add(StageAddDateField);
        listQuery.Add(StageMatchWithDate(startDate, endDate));
        listQuery.Add(StageProjectionDebtor);
        listQuery.Add(StageMatchNotEmptyDebtor);
        listQuery.Add(StageUnwindDebtor);
        listQuery.Add(StageMatchCurrencyDebtor);
        listQuery.Add(StageProjectionWithStatus);

        if (!string.IsNullOrEmpty(ControlTowerFilter.Company))
        {
            Pipeline.Add(MatchByCompanyName);
        }
        if (!string.IsNullOrEmpty(ControlTowerFilter.TransportMode))
        {
            Pipeline.Add(MatchByTransportMode);
        }
        if (!string.IsNullOrEmpty(ControlTowerFilter.ContainerMode))
        {
            Pipeline.Add(MatchByContainerMode);
        }

        listQuery.Add(StageGroupByPeriod(PERIOD_PREVIOUS));

        return listQuery;
    }

    override
    public List<BsonDocument> BuildQuery()
    {
        Pipeline.Add(StageInitialFilter);
        Pipeline.Add(StageProjectionBase);
        Pipeline.Add(StageProjectionWithDate);
        Pipeline.Add(StageMatchMandatoryNotNull);
        Pipeline.Add(StageAddDateField);
        Pipeline.Add(StageMatchWithDate(StartDate, EndDate));
        Pipeline.Add(StageProjectionDebtor);
        Pipeline.Add(StageMatchNotEmptyDebtor);
        Pipeline.Add(StageUnwindDebtor);
        Pipeline.Add(StageMatchCurrencyDebtor);
        Pipeline.Add(StageProjectionWithStatus);
        if (!string.IsNullOrEmpty(ControlTowerFilter.Company))
        {
            Pipeline.Add(MatchByCompanyName);
        }
        if (!string.IsNullOrEmpty(ControlTowerFilter.TransportMode))
        {
            Pipeline.Add(MatchByTransportMode);
        }
        if (!string.IsNullOrEmpty(ControlTowerFilter.ContainerMode))
        {
            Pipeline.Add(MatchByContainerMode);
        }
       
        Pipeline.Add(StageGroupByPeriod(PERIOD_CURRENT));
        Pipeline.Add(UnionWith);
        Pipeline.Add(StageGroupAll);
        Pipeline.Add(StageProjectionCurrentPrevious);
        Pipeline.Add(StageProjectionPeriodWithStatus);
        Pipeline.Add(StageProjectionWithChanges);

        return Pipeline;
    }

    #endregion




}