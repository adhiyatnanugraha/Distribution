using CargowiseLibrary.UniversalShipment;
using LogisticalApi.Dtos;
using MongoDB.Bson;

public class OverviewAgentAggregationQuery : CustomerAggregationQuery
{
    private readonly string CONTROLLING_AGENT = "ControllingAgent";

    public OverviewAgentAggregationQuery(ControlTowerFilterDto? controlTowerfilter, DateType dateType, string countryCode
        , string startDate, string endDate, string currencyCode) :
        base(controlTowerfilter, dateType, countryCode, startDate, endDate, currencyCode)
    {
        
    }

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
                                                            new BsonDocument("$eq", 
                                                            new BsonArray
                                                            {
                                                                "$$itemCol.Type",
                                                                DateType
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

    private BsonDocument StageUnwindShipmentOrg
    {
        get
        {
            return new BsonDocument("$unwind",
                    new BsonDocument("path", "$ShipmentOrganization"));
        }
    }

    private BsonDocument StageGroupByAgentAndPeriod(string period)
    {
        
            return new BsonDocument("$group",
                    new BsonDocument
                    {
                        { "_id", new BsonDocument
                            {
                                { "Company", "$AgentOrganization.CompanyName" },
                                { "Period", period }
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
                        { "Volume",
                            new BsonDocument("$sum",
                            new BsonDocument("$toDouble", "$Volume"))
                        },
                        { "Gp",
                            new BsonDocument("$sum",
                            new BsonDocument("$toDouble", "$JobCosting.TotalJobProfit")) }
                    });
        
    }

    private BsonDocument StageProjectionAgentPeriod
    {
        get
        {
            return new BsonDocument("$project",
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

        if (!string.IsNullOrEmpty(ControlTowerFilter.TransportMode))
            listQuery.Add(FilterByTransportMode);
        if (!string.IsNullOrEmpty(ControlTowerFilter.ContainerMode))
            listQuery.Add(FilterByContainerMode);
        if (!string.IsNullOrEmpty(ControlTowerFilter.Company))
            listQuery.Add(FilterByCompanyName);

        // listQuery.Add(StageUnwindShipmentOrg);
        listQuery.Add(StageGroupByAgentAndPeriod("Previous"));
        listQuery.Add(StageProjectionAgentPeriod);

        return listQuery;
    }

    private BsonDocument StageGroupByAgentAddItems
    {
        get
        {
            return new BsonDocument("$group",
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
                                }) }
                 });
        }
    }

    private BsonDocument StageProjectionCurrentAndPrevious
    {
        get
        {
            return new BsonDocument("$project",
                    new BsonDocument
                    {
                        { "_id", 0 },
                        { "Name", "$_id" },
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

    private BsonDocument StageProjectionNameAndPeriod
    {
        get
        {
            return new BsonDocument("$project",
                    new BsonDocument
                        {
                            { "Name", "$Name" },
                            { "Current",
                                new BsonDocument("$cond",
                                    new BsonDocument
                                    {
                                        { "if",
                                            new BsonDocument("$eq",
                                            new BsonArray
                                            {
                                                "$Current",
                                                new BsonArray()
                                            })
                                        },
                                        { "then",
                                            new BsonDocument
                                            {
                                                { "Shipment", 0 },
                                                { "Revenue", 0.0 },
                                                { "Volume", 0.0 },
                                                { "Gp", 0.0 }
                                            }
                                        },
                                        { "else",new BsonDocument("$mergeObjects", "$Current") }
                                    }
                                )
                            },
                            { "Previous",
                                new BsonDocument("$cond",
                                    new BsonDocument
                                    {
                                        { "if",
                                            new BsonDocument("$eq",
                                            new BsonArray
                                            {
                                                "$Previous",
                                                new BsonArray()
                                            })
                                        },
                                        { "then",
                                            new BsonDocument
                                            {
                                                { "Shipment", 0 },
                                                { "Revenue", 0.0 },
                                                { "Volume", 0.0 },
                                                { "Gp", 0.0 }
                                            }
                                        },
                                        { "else", new BsonDocument("$mergeObjects", "$Previous") }
                                            })
                            }
                        });
        }
    }

    private BsonDocument StageProjectionItemsChanges
    {
        get
        {
            return new BsonDocument
            {
                {
                    "$project",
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
                                                    "$Current.Shipment",
                                                    "$Previous.Shipment"
                                                })
                                            },
                                            { "Percentage",
                                                new BsonDocument("$ifNull",
                                                    new BsonArray{
                                                        new BsonDocument("$cond",
                                                           new BsonDocument
                                                           {
                                                                {
                                                                    "if",
                                                                    new BsonDocument("$eq",
                                                                        new BsonArray{
                                                                            "$Previous.Shipment",
                                                                            0.0
                                                                        }
                                                                    )
                                                                },
                                                                {
                                                                    "then",
                                                                    0.00
                                                                },
                                                                {
                                                                    "else",
                                                                    new BsonDocument("$multiply",
                                                                        new BsonArray
                                                                        {
                                                                            new BsonDocument("$divide",
                                                                                new BsonArray
                                                                                    {
                                                                                        new BsonDocument("$subtract",
                                                                                            new BsonArray { "$Current.Shipment","$Previous.Shipment"}),
                                                                                        "$Previous.Shipment"
                                                                                    }),
                                                                            100
                                                                        })
                                                                }
                                                           }
                                                        ),
                                                        0.0
                                                    }
                                                )

                                            }
                                        }
                                    },
                                    { "Revenue",
                                        new BsonDocument
                                        {
                                            { "Value",
                                                new BsonDocument("$subtract",
                                                new BsonArray
                                                {
                                                    "$Current.Revenue",
                                                    "$Previous.Revenue"
                                                })
                                            },
                                            { "Percentage",
                                                new BsonDocument("$ifNull",
                                                    new BsonArray{
                                                        new BsonDocument("$cond",
                                                            new BsonDocument{
                                                                {
                                                                    "if",
                                                                    new BsonDocument("$eq",
                                                                        new BsonArray{
                                                                            "$Previous.Revenue",
                                                                            0.0
                                                                        }
                                                                    )
                                                                },
                                                                {
                                                                    "then",
                                                                    0.00
                                                                },
                                                                {
                                                                    "else",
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
                                                                    })
                                                                }
                                                            }
                                                        ),
                                                        0.0
                                                    }
                                                )
                                            }
                                        }
                                    },
                                    { "Volume",
                                            new BsonDocument
                                            {
                                                { "Value",
                                                    new BsonDocument("$subtract",
                                                    new BsonArray
                                                    {
                                                        "$Current.Volume",
                                                        "$Previous.Volume"
                                                    })
                                                },
                                                { "Percentage",
                                                    new BsonDocument("$ifNull",
                                                        new BsonArray{
                                                            new BsonDocument("$cond",
                                                                new BsonDocument
                                                                {
                                                                    {
                                                                        "if",
                                                                        new BsonDocument("$eq",
                                                                            new BsonArray{
                                                                               "$Previous.Volume",
                                                                               0.0
                                                                            }
                                                                        )
                                                                    },
                                                                    {
                                                                        "then", 0.00
                                                                    },
                                                                    {
                                                                        "else",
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
                                                                            })
                                                                    }
                                                                }
                                                            )
                                                            ,
                                                            0.0
                                                        }
                                                    )

                                                }
                                            }
                                    },
                                    { "Gp",
                                        new BsonDocument
                                        {
                                            { "Value",
                                                new BsonDocument("$subtract",
                                                    new BsonArray
                                                    {
                                                        "$Current.Gp",
                                                        "$Previous.Gp"
                                                    })
                                            },
                                            { "Percentage",
                                                new BsonDocument("$ifNull",
                                                    new BsonArray {
                                                        new BsonDocument("$cond",
                                                            new BsonDocument{
                                                                {
                                                                    "if",
                                                                    new BsonDocument("$eq",
                                                                        new BsonArray{
                                                                            "$Previous.Gp",
                                                                            0.0
                                                                        }
                                                                    )
                                                                },
                                                                {
                                                                    "then", 0.00
                                                                },
                                                                {
                                                                    "else",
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
                                                                        })
                                                                }
                                                            }
                                                        ),
                                                        0.0
                                                    }
                                                )
                                            }
                                        }
                                    }
                                }
                            }
                        }
                }
            };
        }
    }

    private BsonDocument StageSorting
    {
        get{
            var key = ControlTowerFilter.DataCategory switch
            {
                { Shipments: true } => "Current.Shipment",
                { Revenue: true } => "Current.Revenue",
                { GrossProfit: true } => "Current.Gp",
                _ => "Current.Volume"
            };

            return new BsonDocument("$sort", new BsonDocument
            {
                { key, -1 },
                { "Name", 1 }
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

        if (!string.IsNullOrEmpty(ControlTowerFilter.TransportMode))
            Pipeline.Add(FilterByTransportMode);
        if (!string.IsNullOrEmpty(ControlTowerFilter.ContainerMode))
            Pipeline.Add(FilterByContainerMode);
        if (!string.IsNullOrEmpty(ControlTowerFilter.Company))
            Pipeline.Add(FilterByCompanyName);

        // Pipeline.Add(StageUnwindShipmentOrg);
        Pipeline.Add(StageGroupByAgentAndPeriod("Current"));
        Pipeline.Add(StageProjectionAgentPeriod);
        Pipeline.Add(StageUnionWith(PrevStartDate,PrevEndDate));
        Pipeline.Add(StageGroupByAgentAddItems);
        Pipeline.Add(StageProjectionCurrentAndPrevious);
        Pipeline.Add(StageProjectionNameAndPeriod);
        Pipeline.Add(StageProjectionItemsChanges);
        Pipeline.Add(StageSorting);

        return Pipeline;
    }
    #endregion




}