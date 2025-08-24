using CargowiseLibrary.UniversalShipment;
using LogisticalApi.Dtos;
using MongoDB.Bson;

public class BranchHistorySplitAggregationQuery : CustomerAggregationQuery
{
    const string ADDRESSTYPE = "ControllingAgent";
    private readonly string CONSIGNOR = "ConsignorDocumentaryAddress";
    private readonly string CONSIGNEE = "ConsigneeDocumentaryAddress";
    private string _branchName = string.Empty;
    public BranchHistorySplitAggregationQuery(ControlTowerFilterDto? controlTowerfilter, DateType dateType, string countryCode
        , string startDate, string endDate,string branchName,string currency) : 
        base(controlTowerfilter, dateType, countryCode, startDate, endDate,currency)
    {
        this._branchName = branchName;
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
    private BsonDocument CondBothImpExp
    {
        get
        {
            List<BsonDocument> bothImpExp = new List<BsonDocument>
        {
            CondImpShipment,
            CondExpShipment
        };

            return new BsonDocument("$or", new BsonArray(bothImpExp));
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

    private BsonDocument ConditionApply(List<BsonDocument> condition)
    {
        return new BsonDocument("$or", new BsonArray(condition));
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
    #endregion

    #region main query

    
    private BsonDocument StageProjectionBase
    {
        get
        {
            return new BsonDocument("$project", 
                    new BsonDocument
                        {
                            { "Branch", "$UniversalShipmentData.Shipment.DataContext.EventBranch" }, 
                            { "Organization", 
                                new BsonDocument("$mergeObjects", 
                                new BsonDocument("$reduce", 
                                new BsonDocument
                                    {
                                        { "input", 
                                            new BsonDocument("$map", 
                                            new BsonDocument
                                            {
                                                { "input", "$UniversalShipmentData.Shipment.SubShipmentCollection.OrganizationAddressCollection" }, 
                                                { "as", "itemMap" }, 
                                                { "in", 
                                                    new BsonDocument("$filter", 
                                                    new BsonDocument
                                                    {
                                                        { "input", "$$itemMap" }, 
                                                        { "as", "item" }, 
                                                        { "cond", 
                                                            new BsonDocument("$eq", 
                                                            new BsonArray
                                                            {
                                                                "$$item.AddressType",
                                                                ADDRESSTYPE
                                                            }) }
                                                    }) }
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
                                    })) 
                            }, 
                            { "ShipmentOrganization", 
                                new BsonDocument("$reduce",
                                    new BsonDocument
                                    {
                                        { "input",
                                            new BsonDocument("$map",
                                            new BsonDocument
                                            {
                                                { "input", "$UniversalShipmentData.Shipment.SubShipmentCollection.OrganizationAddressCollection" },
                                                { "as", "itemMap" },
                                                { "in",
                                                    new BsonDocument("$filter",
                                                        new BsonDocument
                                                        {
                                                            { "input", "$$itemMap" },
                                                            { "as", "item" },
                                                            { "cond",
                                                                FilterDocument
                                                            }
                                                        }
                                                    )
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
                             }, 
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
                                            new BsonArray{ "$$value", "$$this"})
                                        }
                                    }))         
                            }, 
                            { "TransportMode", "$UniversalShipmentData.Shipment.TransportMode" }, 
                            { "ContainerMode", "$UniversalShipmentData.Shipment.ContainerMode" }, 
                            { "JobCosting",
                                new BsonDocument("$mergeObjects", "$UniversalShipmentData.Shipment.SubShipmentCollection.JobCosting")
                            }, 
                            { "TotalVolume", "$UniversalShipmentData.Shipment.TotalVolume" }
                        });
        }        
    }
     
   private BsonDocument StageAddDateField 
   {
     get{
        return new BsonDocument("$addFields", 
                new BsonDocument("DateFilter", 
                new BsonDocument("$dateFromString", 
                new BsonDocument("dateString", "$DateCollection.Value"))));
     }
   }
    
    private BsonDocument StageMatchNotNullOrg
    {
        get
        {
            return new BsonDocument("$match", 
                    new BsonDocument
                        {
                            { "Organization", 
                                new BsonDocument("$ne", 
                                new BsonArray()) }, 
                            { "DateCollection", 
                                new BsonDocument("$ne", 
                                new BsonDocument()) 
                            }, 
                            { "ShipmentOrganization", 
                                new BsonDocument("$size", 2) }
                        });
        }
    }
     
    private BsonDocument StageMatchDateRange(DateTime startDate,DateTime endDate)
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
                                { "$lte", endDate}
                            })
                    }));
        
    }
       
    private BsonDocument StageProjectionAgentEqCountryBranch
    {
        get
        {
            return new BsonDocument("$project", 
                    new BsonDocument
                        {
                            { "Branch", 1 },
                            { "JobCosting", 1 }, 
                            { "TotalVolume", 1 }, 
                            { "TransportMode", 1 }, 
                            { "ContainerMode", 1 },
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
                                                        "$$item.key",
                                                        ""
                                                    }) }
                                            }) }, 
                            { "OrganizationType", 
                            new BsonDocument
                            {
                                { "AddressType", "$Organization.AddressType" }, 
                                { "Country", "$Organization.Country" }, 
                                { "CompanyName", "$Organization.CompanyName" }
                            } }, 
                            { "ShipmentType", 
                    new BsonDocument
                            {
                                { "AddressType", "$ShipmentOrganization.AddressType" }, 
                                { "Country", "$ShipmentOrganization.Country" }, 
                                { "CompanyName", "$ShipmentOrganization.CompanyName" }
                            } }, 
                            { "OrgCategory", 
                    new BsonDocument("$cond", 
                    new BsonDocument
                                {
                                    { "if", 
                    new BsonDocument("$eq", 
                    new BsonArray
                                        {
                                            "$Organization.Country.Code",
                                            "$ShipmentOrganization.Country.Code"
                                        }) }, 
                                    { "then", "Local Control" }, 
                                    { "else", "Nominator" }
                                }) },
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
                                                            }) 
                                                        }
                                                    }) }
                                            }) }, 
                                        { "AgentStatus", 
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

    private BsonDocument StageMatchWithBranchName
    {
        get
        {
            return new BsonDocument("$match", 
                    new BsonDocument("Branch.Code", _branchName));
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
                                        { "Category", "$AgentStatus" }, 
                                        { "Period", period}
                                    } }, 
                                    { "Shipment", 
                                        new BsonDocument("$count", 
                                        new BsonDocument()) }, 
                                    { "Revenue", 
                                        new BsonDocument("$sum", 
                                        new BsonDocument("$toDouble", "$SellLocalAmount")) }, 
                                    { "Gp", 
                                        new BsonDocument("$sum", 
                                        new BsonDocument("$subtract", 
                                        new BsonArray
                                            {
                                                new BsonDocument("$toDouble", "$SellLocalAmount"),
                                                new BsonDocument("$toDouble", "$CostLocalAmount")
                                            })) 
                                    }, 
                                    { "Volume", 
                                        new BsonDocument("$sum", 
                                        new BsonDocument("$toDouble", "$TotalVolume")) }
                    });
        
    }
    
    private BsonDocument StageProjectionPeriod  
    {
        get
        {
            return new BsonDocument("$project", 
                    new BsonDocument
                        {
                            { "Period", "$_id.Period" }, 
                            { "Category", "$_id.Category" }, 
                            { "Shipment", 1 }, 
                            { "Revenue", 
                                new BsonDocument("$cond", 
                                new BsonDocument
                                {
                                    { "if", 
                                new BsonDocument("$lt", 
                                new BsonArray
                                        {
                                            "$Revenue",
                                            1
                                        }) }, 
                                    { "then", 
                                new BsonDocument("$toDouble", 0) }, 
                                                { "else", "$Revenue" }
                                            }) }, 
                            { "Gp", 
                                new BsonDocument("$cond", 
                                new BsonDocument
                                {
                                    { "if", 
                                        new BsonDocument("$lt", 
                                        new BsonArray
                                        {
                                            "$Gp",
                                            1
                                        }) }, 
                                    { "then", 
                                        new BsonDocument("$toDouble", 0) }, 
                                    { "else", "$Gp" }
                                }) 
                            }, 
                            { "Volume", 
                                new BsonDocument("$cond", 
                                new BsonDocument
                                {
                                    { "if", 
                                        new BsonDocument("$lt", 
                                        new BsonArray
                                        {
                                            "$Volume",
                                            1
                                        }) }, 
                                    { "then", 
                                     new BsonDocument("$toDouble", 0) }, 
                                    { "else", "$Volume" }
                                }) }, 
                            { "_id", 0 }
                        });
        }
    }

    private BsonDocument StageGroupPeriodShipment{
        get
        {
            return new BsonDocument("$group", 
                            new BsonDocument
                        {
                            { "_id", "$Period" }, 
                            { "Current", 
                                new BsonDocument("$push", 
                                new BsonDocument
                                {
                                    { "Category", "$Category" }, 
                                    { "Shipment", "$Shipment" }, 
                                    { "Revenue", "$Revenue" }, 
                                    { "Gp", "$Gp" }, 
                                    { "Volume", "$Volume" }
                                }) }
                        });
        }
    }
    
    private BsonDocument StageProjectionWithData
    {
        get{
            return new BsonDocument("$project", 
                    new BsonDocument
                        {
                            { "_id", 0 }, 
                            { "Period", "$_id" }, 
                            { "Data", "$Current" }
                        });
        }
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

    private List<BsonDocument> QueryUnionWith(DateTime startDate, DateTime endDate)
    {
        List<BsonDocument> listQuery = new List<BsonDocument>();

        listQuery.Add(StageInitialFilter);
        listQuery.Add(StageProjectionBase);

        if (!string.IsNullOrEmpty(ControlTowerFilter.TransportMode))
            Pipeline.Add(FilterByTransportMode);
        if (!string.IsNullOrEmpty(ControlTowerFilter.ContainerMode))
            Pipeline.Add(FilterByContainerMode);

        listQuery.Add(StageAddDateField);
        listQuery.Add(StageMatchNotNullOrg);
        listQuery.Add(StageMatchDateRange(startDate,endDate));
        listQuery.Add(StageProjectionAgentEqCountryBranch);
        listQuery.Add(StageMatchWithBranchName);
        listQuery.Add(StageGroupPeriod("Previous"));
        listQuery.Add(StageProjectionPeriod);
        listQuery.Add(StageGroupPeriodShipment);
        listQuery.Add(StageProjectionWithData);

        return listQuery;
    }
     
    
    override
    public List<BsonDocument> BuildQuery()
    {
        Pipeline.Add(StageInitialFilter);
        Pipeline.Add(StageProjectionBase);

        if (!string.IsNullOrEmpty(ControlTowerFilter.TransportMode))
            Pipeline.Add(FilterByTransportMode);
        if (!string.IsNullOrEmpty(ControlTowerFilter.ContainerMode))
            Pipeline.Add(FilterByContainerMode);

        Pipeline.Add(StageAddDateField);
        Pipeline.Add(StageMatchNotNullOrg);
        Pipeline.Add(StageMatchDateRange(StartDate,EndDate));
        Pipeline.Add(StageProjectionAgentEqCountryBranch);
        Pipeline.Add(StageMatchWithBranchName);
        Pipeline.Add(StageGroupPeriod("Current"));
        Pipeline.Add(StageProjectionPeriod);
        Pipeline.Add(StageGroupPeriodShipment);
        Pipeline.Add(StageProjectionWithData);
        Pipeline.Add(UnionWith);

        return Pipeline;
    }
    #endregion

}