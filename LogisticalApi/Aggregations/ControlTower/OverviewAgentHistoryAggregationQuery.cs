using CargowiseLibrary.UniversalShipment;
using LogisticalApi.Dtos;
using MongoDB.Bson;

public class OverviewAgentHistoryAggregationQuery : CustomerAggregationQuery
{
    private readonly string CONTROLLING_AGENT = "ControllingAgent";
    private readonly string CONSIGNOR = "ConsignorDocumentaryAddress";
    private readonly string CONSIGNEE = "ConsigneeDocumentaryAddress";
    private string _agentName = "";

    public OverviewAgentHistoryAggregationQuery(ControlTowerFilterDto? controlTowerfilter, DateType dateType, string countryCode
        , string startDate, string endDate, string currencyCode, string agentName) :
        base(controlTowerfilter, dateType, countryCode, startDate, endDate, currencyCode)
    {
        this._agentName = agentName;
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

    private BsonDocument ImpConditionAgent(string country)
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
                                            { "input", InputSubShipmentOrg }, 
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
                                            { "input", InputSubShipmentOrg }, 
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
    private BsonDocument ExpConditionAgent(string country)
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
                                            { "input", InputSubShipmentOrg }, 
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
                                            { "input", InputSubShipmentOrg }, 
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

    private BsonDocument DomConditionAgent(string country)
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
                                            { "input", InputSubShipmentOrg }, 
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
                                            { "input", InputSubShipmentOrg }, 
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
   
   private BsonDocument CrossConditionAgent(string country)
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
                                            { "input", InputSubShipmentOrg }, 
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
                                            { "input", InputSubShipmentOrg }, 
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
        if(shipmentEvent != null)
        {

                if (shipmentEvent.IMP)
                {
                    condition.Add(ImpConditionAgent(CountryCode));
                }

                if (shipmentEvent.EXP)
                {
                    condition.Add(ExpConditionAgent(CountryCode));
                }

                if (shipmentEvent.Domestic)
                {
                    condition.Add(DomConditionAgent(CountryCode));
                }

                if (shipmentEvent.CrossTrade)
                {
                    condition.Add(CrossConditionAgent(CountryCode));
                }
        }

            return new BsonDocument("$or", new BsonArray(condition)) ;
        
    }

    private BsonDocument FilterControllingAgent
    {
        get
        {
            return new BsonDocument("$cond", 
                    new BsonDocument
                                {
                                    { "if", 
                                       ConditionAgent(ControlTowerFilter.ShipmentEvent)
                            }, 
                                    { "then", 
                    new BsonDocument("$mergeObjects", 
                    new BsonDocument("$filter", 
                    new BsonDocument
                                            {
                                                { "input", InputSubShipmentOrg }, 
                                                { "as", "col" }, 
                                                { "cond", 
                    new BsonDocument("$eq", 
                    new BsonArray
                                                    {
                                                        "$$col.AddressType",
                                                        "ControllingAgent"
                                                    }) }
                                            })) }, 
                                    { "else", new BsonDocument() }
                                });
        }
    }

    private BsonDocument InputSubShipmentOrg
    {
        get{
            return new BsonDocument("$reduce", 
                    new BsonDocument
                                    {
                                        { "input", "$UniversalShipmentData.Shipment.SubShipmentCollection.OrganizationAddressCollection" }, 
                                        { "initialValue", 
                    new BsonArray() }, 
                                        { "in", 
                    new BsonDocument("$concatArrays", 
                    new BsonArray
                                            {
                                                "$$value",
                                                "$$this"
                                            }) }
                                    });
        }
    }

    private BsonDocument StageProjectionBase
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
                                            new BsonArray
                                            {
                                                "$$value",
                                                "$$this"
                                            }) 
                                        }
                                    })
                                ) 
                            },
                            { "JobCosting", 
                                new BsonDocument("$mergeObjects", "$UniversalShipmentData.Shipment.SubShipmentCollection.JobCosting") },
                            { "Volume", "$UniversalShipmentData.Shipment.TotalVolume" },
                            { "AgentOrganization", FilterControllingAgent},
                            { "ShipmentOrganization",
                                ConditionAgent(ControlTowerFilter.ShipmentEvent)    
                            },
                            { "TransportMode", "$UniversalShipmentData.Shipment.TransportMode" },
                            { "ContainerMode", "$UniversalShipmentData.Shipment.ContainerMode" }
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

    private BsonDocument StageFilterAgentShipmentNotEmpty
    {
        get
        {
            return new BsonDocument("$match",
                    new BsonDocument("$and",
                    new BsonArray
                    {
                        new BsonDocument("ShipmentOrganization",true),
                        new BsonDocument("AgentOrganization",
                        new BsonDocument("$ne",
                        new BsonDocument()))
                    }));
        }
    }

    private BsonDocument StageFilterByRangeDate(DateTime startDate, DateTime endDate)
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
                            { "$gte", startDate },
                            { "$lte", endDate }
                        }
                    )
                }));

    }

    
    
    private BsonDocument StageMatchAgentName
    {
        get
        {
            return new BsonDocument("$match",
                            new BsonDocument("AgentOrganization.CompanyName", _agentName));
        }
    }

    private BsonDocument StageUnwind
    {
        get
        {
            return new BsonDocument("$unwind",
                    new BsonDocument("path", "$ShipmentOrganization"));
        }
    }

    private BsonDocument StageGroupByMonthYearAndPeriod
    {
        get
        {
            return new BsonDocument("$group",
                    new BsonDocument
                    {
                                { "_id",
                                    new BsonDocument
                                    {
                                        { "Year", new BsonDocument("$year", "$DateFilter") },
                                        { "Month", new BsonDocument("$month", "$DateFilter") },
                                        { "Period", "Current" }
                                    }
                                },
                                { "Shipment",
                                    new BsonDocument("$count", new BsonDocument())
                                },
                                { "Revenue",
                                    new BsonDocument("$sum",
                                    new BsonDocument("$toDouble", "$JobCosting.TotalRevenue"))
                                },
                                { "Volume",
                                    new BsonDocument("$sum",
                                    new BsonDocument("$toDouble", "$Volume")) },
                                { "Gp",
                                    new BsonDocument("$sum",
                                    new BsonDocument("$toDouble", "$JobCosting.TotalJobProfit")) }
                    });

        }
    }
    private BsonDocument StageProjectionPeriodMonthYear
    {
        get
        {
            return new BsonDocument("$project",
                   new BsonDocument
                       {
                            { "_id", 0 },
                            { "Period", "$_id.Period" },
                            { "Label",
                                new BsonDocument("$concat",
                                new BsonArray
                                {
                                    new BsonDocument("$toString", "$_id.Year"),
                                    "-",
                                    new BsonDocument("$toString", "$_id.Month")
                                })
                            },
                            { "Shipment", 1 },
                            { "Volume", 1 },
                            { "Gp", 1 },
                            { "Revenue", 1 }
                       });
        }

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
        listQuery.Add(StageFilterAgentShipmentNotEmpty);
        listQuery.Add(StageFilterByRangeDate(startDate, endDate));
        listQuery.Add(StageMatchAgentName);
        // listQuery.Add(StageUnwind);
        listQuery.Add(StageGroupByMonthYearAndPeriod);
        listQuery.Add(StageProjectionPeriodMonthYear);

        return listQuery;
    }

    private BsonDocument StageGroupByPeriod
    {
        get
        {
            return new BsonDocument("$group",
                    new BsonDocument
                    {
                        { "_id", "$Period" },
                        { "Items",
                            new BsonDocument("$push",
                            new BsonDocument
                            {
                                { "Label", "$Label" },
                                { "Shipment", "$Shipment" },
                                { "Volume", "$Volume" },
                                { "Gp", "$Gp" },
                                { "Revenue", "$Revenue" }
                            })
                        }
                    });
        }
    }

    private BsonDocument StageGroupAllItem
    {
        get
        {
            return new BsonDocument("$group",
                    new BsonDocument
                    {
                        { "_id", BsonNull.Value },
                        { "Data",
                            new BsonDocument("$push",
                            new BsonDocument
                            {
                                { "Period", "$_id" },
                                { "Items", "$Items" }
                            })
                        }
                    });
        }
    }

    private BsonDocument StageProjectionFinal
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
                                { "input", "$Data" },
                                { "as", "item" },
                                { "cond",
                                    new BsonDocument("$eq",
                                    new BsonArray
                                    {
                                        "$$item.Period",
                                        "Current"
                                    })
                                }
                            }))
                        },
                        { "Previous",
                            new BsonDocument("$mergeObjects",
                            new BsonDocument("$filter",
                            new BsonDocument
                            {
                                { "input", "$Data" },
                                { "as", "item" },
                                { "cond",
                                        new BsonDocument("$eq",
                                        new BsonArray
                                        {
                                            "$$item.Period",
                                            "Previous"
                                        })
                                }
                            }))
                        }
                    });
        }
    }

    override
    public List<BsonDocument> BuildQuery()
    {
        Pipeline.Add(StageInitialFilter);
        Pipeline.Add(StageProjectionBase);
        Pipeline.Add(StageAddDateFilter);
        Pipeline.Add(StageFilterAgentShipmentNotEmpty);
        Pipeline.Add(StageFilterByRangeDate(StartDate, EndDate));
        Pipeline.Add(StageMatchAgentName);
        // Pipeline.Add(StageUnwind);
        Pipeline.Add(StageGroupByMonthYearAndPeriod);
        Pipeline.Add(StageProjectionPeriodMonthYear);
        Pipeline.Add(StageUnionWith(PrevStartDate, PrevEndDate));
        Pipeline.Add(StageGroupByPeriod);
        Pipeline.Add(StageGroupAllItem);
        Pipeline.Add(StageProjectionFinal);

        return Pipeline;
    }
    #endregion




}