using CargowiseLibrary.UniversalShipment;
using LogisticalApi.Dtos;
using MongoDB.Bson;

public class AgentHistorySplitAggregationQuery : CustomerAggregationQuery
{
    const string ADDRESSTYPE = "ControllingAgent";
    private readonly string CONSIGNOR = "ConsignorDocumentaryAddress";
    private readonly string CONSIGNEE = "ConsigneeDocumentaryAddress";
    private string _agentName = string.Empty;
    public AgentHistorySplitAggregationQuery(ControlTowerFilterDto? controlTowerfilter, DateType dateType, string countryCode
        , string startDate, string endDate,string agentName,string currency) : 
        base(controlTowerfilter, dateType, countryCode, startDate, endDate,currency)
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

    private BsonDocument StageFirstFilterDocument
    {
        get
        {
            return new BsonDocument("$match", 
            new BsonDocument("$and", 
            new BsonArray
            {
                new BsonDocument("UniversalShipmentData.Shipment.DateCollection", 
                new BsonDocument("$elemMatch", 
                new BsonDocument
                        {
                            { "Type", DateType }, 
                            { "Value", new BsonDocument("$ne", "") }
                        })),
                            new BsonDocument("UniversalShipmentData.Shipment.SubShipmentCollection.OrganizationAddressCollection", 
                            new BsonDocument("$elemMatch", 
                            new BsonDocument("$or", 
                            new BsonArray
                            {
                                new BsonDocument("AddressType", 
                                new BsonDocument("$eq", CONSIGNOR)),
                                new BsonDocument("AddressType", 
                                new BsonDocument("$eq", CONSIGNEE))
                            }))),
                new BsonDocument("$and", 
                new BsonArray
                    {
                        new BsonDocument("UniversalShipmentData.Shipment.JobCosting", 
                        new BsonDocument("$ne", BsonNull.Value)),
                        new BsonDocument("UniversalShipmentData.Shipment.JobCosting.Currency.Code", Currency)
                    })
            }));
        }
    }

 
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
                                                                    })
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
                            { "TransportMode", "$UniversalShipmentData.Shipment.TransportMode" }, 
                            { "ContainerMode", "$UniversalShipmentData.Shipment.ContainerMode" }, 
                            { "JobCosting",
                                new BsonDocument("$mergeObjects", "$UniversalShipmentData.Shipment.SubShipmentCollection.JobCosting")
                            }, 
                            { "TotalVolume", "$UniversalShipmentData.Shipment.TotalVolume" }, 
                            { "TotalVolumeUnit", "$UniversalShipmentData.Shipment.TotalVolumeUnit" }, 
                            { "TotalWeight", "$UniversalShipmentData.Shipment.TotalWeight" }, 
                            { "TotalWeightUnit", "$UniversalShipmentData.Shipment.TotalWeightUnit" }, 
                            { "DataProvider", "$UniversalShipmentData.Shipment.DataContext.DataProvider" }, 
                            { "Branch", 
                                new BsonDocument
                                        {
                                            { "Code", "$UniversalShipmentData.Shipment.DataContext.Company.Code" }, 
                                            { "CompanyName", "$UniversalShipmentData.Shipment.DataContext.Company.Name" }, 
                                            { "Country", "$UniversalShipmentData.Shipment.DataContext.Company.Country" }
                                        } }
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
                                new BsonDocument()) }, 
                            { "ShipmentOrganization", 
                                new BsonDocument("$ne", 
                                new BsonArray()) }
                        });
        }
    }
     
    private BsonDocument StageMatchDateRange 
    {
        get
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
                                        { "$gte", StartDate }, 
                                        { "$lte", EndDate}
                                    })
                            }));
        }
    }
    private BsonDocument StageUnwindShipment
    {
        get
        {
            return new BsonDocument("$unwind", 
                    new BsonDocument("path", "$ShipmentOrganization"));
        }
    }
     
    private BsonDocument StageUnwindOrg
    {
        get
        {
            return new BsonDocument("$unwind", 
                    new BsonDocument("path", "$Organization"));
        }
    }
     
    private BsonDocument StageMatchAgentName 
    {
        get
        {
            return new BsonDocument("$match", 
                new BsonDocument("Organization.CompanyName", _agentName));
        }
    }
    
    private BsonDocument StageProjectionAgentEqCountryBranch
    {
        get
        {
            return new BsonDocument("$project", 
                    new BsonDocument
                        {
                            { "JobCosting", 1 }, 
                            { "TotalVolume", 1 }, 
                            { "TotalVolumeUnit", 1 }, 
                            { "TotalWeight", 1 }, 
                            { "TotalWeightUnit", 1 }, 
                            { "DataProvider", 1 }, 
                            { "Branch", 1 }, 
                            { "TransportMode", 1 }, 
                            { "ContainerMode", 1 }, 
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
                                }) }
                        });
        }
    }
    
    private BsonDocument StageGroupPeriod
    {
        get{
            return new BsonDocument("$group", 
                    new BsonDocument
                    {
                        { "_id", 
                            new BsonDocument
                                    {
                                        { "Category", "$OrgCategory" }, 
                                        { "Period", "Current" }
                                    } }, 
                                    { "Shipment", 
                                        new BsonDocument("$count", 
                                        new BsonDocument()) }, 
                                    { "Revenue", 
                                        new BsonDocument("$sum", 
                                        new BsonDocument("$toDouble", "$JobCosting.TotalRevenue")) }, 
                                    { "Gp", 
                                        new BsonDocument("$sum", 
                                        new BsonDocument("$toDouble", "$JobCosting.TotalJobProfit")) }, 
                                    { "Volume", 
                                        new BsonDocument("$sum", 
                                        new BsonDocument("$toDouble", "$TotalVolume")) }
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
     
    private BsonDocument StageUnionWith
    {
        get
        {
            return new BsonDocument("$unionWith", 
                    new BsonDocument
                        {
                            { "coll", "UniversalShipments" }, 
                            { "pipeline", UnionQuery }
                        });
            }
    }
     
    
    override
    public List<BsonDocument> BuildQuery()
    {
        Pipeline.Add(StageInitialFilter);
        Pipeline.Add(StageProjectionBase);
        Pipeline.Add(StageAddDateField);
        Pipeline.Add(StageMatchNotNullOrg);
        Pipeline.Add(StageMatchDateRange);

        if(!string.IsNullOrEmpty(ControlTowerFilter.TransportMode))
            Pipeline.Add(FilterByTransportMode);
        if(!string.IsNullOrEmpty(ControlTowerFilter.ContainerMode))
            Pipeline.Add(FilterByContainerMode);

        Pipeline.Add(StageUnwindShipment);
        Pipeline.Add(StageUnwindOrg);
        Pipeline.Add(StageMatchAgentName);
        Pipeline.Add(StageProjectionAgentEqCountryBranch);
        Pipeline.Add(StageGroupPeriod);
        Pipeline.Add(StageProjectionPeriod);
        Pipeline.Add(StageGroupPeriodShipment);
        Pipeline.Add(StageProjectionWithData);
        Pipeline.Add(StageUnionWith);

        return Pipeline;
    }
    #endregion

    #region union with pipeline
    private BsonDocument StageMatchPrevDateRange 
    {
        get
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
                                { "$gte", PrevStartDate }, 
                                { "$lte", PrevEndDate}
                            })
                    }));
        }
    }

    private BsonDocument StageGroupPrevPeriod
    {
        get{
            return new BsonDocument("$group", 
                    new BsonDocument
                    {
                        { "_id", 
                            new BsonDocument
                                    {
                                        { "Category", "$OrgCategory" }, 
                                        { "Period", "Previous" }
                                    } }, 
                                    { "Shipment", 
                                        new BsonDocument("$count", 
                                        new BsonDocument()) }, 
                                    { "Revenue", 
                                        new BsonDocument("$sum", 
                                        new BsonDocument("$toDouble", "$JobCosting.TotalRevenue")) }, 
                                    { "Gp", 
                                        new BsonDocument("$sum", 
                                        new BsonDocument("$toDouble", "$JobCosting.TotalJobProfit")) }, 
                                    { "Volume", 
                                        new BsonDocument("$sum", 
                                        new BsonDocument("$toDouble", "$TotalVolume")) }
                    });
        }
    }

    private BsonDocument StageGroupPrevPeriodShipment
    {
        get
        {
            return new BsonDocument("$group", 
                    new BsonDocument
                    {
                        { "_id", "$Period" }, 
                        { "Previous", 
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
    private BsonArray UnionQuery
    {
        get
        {
            UnionQueryList.Add(StageInitialFilter);
            UnionQueryList.Add(StageProjectionBase);
            UnionQueryList.Add(StageAddDateField);
            UnionQueryList.Add(StageMatchNotNullOrg);
            UnionQueryList.Add(StageMatchPrevDateRange);

            if(!string.IsNullOrEmpty(ControlTowerFilter.TransportMode))
                UnionQueryList.Add(FilterByTransportMode);
            if(!string.IsNullOrEmpty(ControlTowerFilter.ContainerMode))
                UnionQueryList.Add(FilterByContainerMode);
                
            UnionQueryList.Add(StageUnwindShipment);
            UnionQueryList.Add(StageUnwindOrg);
            UnionQueryList.Add(StageMatchAgentName);
            UnionQueryList.Add(StageProjectionAgentEqCountryBranch);
            UnionQueryList.Add(StageGroupPrevPeriod);
            UnionQueryList.Add(StageProjectionPeriod);
            UnionQueryList.Add(StageGroupPrevPeriodShipment);
            UnionQueryList.Add(StageProjectionWithData);

            return new BsonArray(UnionQueryList);
        }
    }

    #endregion


}