using CargowiseLibrary.UniversalShipment;
using LogisticalApi.Dtos;
using MongoDB.Bson;

public class OverviewBranchHistoryAggregationQuery : CustomerAggregationQuery
{

    private readonly string CONSIGNOR = "ConsignorDocumentaryAddress";
    private readonly string CONSIGNEE = "ConsigneeDocumentaryAddress";
    private string _branch = "";

    public OverviewBranchHistoryAggregationQuery(ControlTowerFilterDto? controlTowerfilter, DateType dateType, string countryCode
        , string startDate, string endDate, string currencyCode, string branch) :
        base(controlTowerfilter, dateType, countryCode, startDate, endDate, currencyCode)
    {
        this._branch = branch;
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
                                }) },
                            { "TransportMode", "$UniversalShipmentData.Shipment.TransportMode" },
                            { "ContainerMode", "$UniversalShipmentData.Shipment.ContainerMode" },
                            { "JobCosting",
                                new BsonDocument("$mergeObjects", "$UniversalShipmentData.Shipment.SubShipmentCollection.JobCosting")
                            },
                            { "TotalVolume", "$UniversalShipmentData.Shipment.TotalVolume" },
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
                            { "Branch", "$UniversalShipmentData.Shipment.DataContext.EventBranch" }

                        });
        }
    }

    private BsonDocument StageProjectionOrgDate
    {
        get
        {
            return new BsonDocument("$project",
                    new BsonDocument
                        {
                            { "Organization",
                    new BsonDocument("$filter",
                    new BsonDocument
                                {
                                    { "input", "$Organization" },
                                    { "as", "item" },
                                    { "cond",
                                        FilterDocument
                                    }
                                }) },
                            { "TransportMode", 1 },
                            { "ContainerMode", 1 },
                            { "JobCosting", 1 },
                            { "TotalVolume", 1 },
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
                                                        })
                                                    }
                                                })) },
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
                                            }) },
                                        { "Branch", 1 }
                        });
        }
    }

    private BsonDocument StageMatchJobCosting
    {
        get
        {
            return new BsonDocument("$match",
                    new BsonDocument("$and",
                    new BsonArray
                    {
                        new BsonDocument("Organization",
                        new BsonDocument("$size", 2)),
                        new BsonDocument("JobCosting",
                        new BsonDocument("$ne", BsonNull.Value)),
                        new BsonDocument("DateCollection",
                        new BsonDocument("$ne",
                        new BsonArray()))
                    }));
        }
    }

    private BsonDocument StageAddFieldDate
    {
        get
        {
            return new BsonDocument("$addFields",
                    new BsonDocument("DateFilter",
                    new BsonDocument("$dateFromString",
                    new BsonDocument("dateString", "$DateCollection.Value"))));
        }
    }
    private BsonDocument StageMatchRangeDate(DateTime starDate, DateTime endDate)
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
                                    { "$gte", starDate },
                                    { "$lte", endDate }
                                })
                        }));

    }

    private BsonDocument StageProjectionChargeLineCollection
    {
        get
        {
            return new BsonDocument("$project",
                    new BsonDocument
                        {
                            { "Branch", 1 },
                            { "SellLocalAmount", 1 },
                            { "CostLocalAmount", 1 },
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
                                        }) }
                                }) },
                            { "TransportMode", 1 },
                            { "ContainerMode", 1 },
                            { "TotalVolume", 1 },
                            { "DateFilter", 1 },
                            { "Organization", 1 },
                            { "Currency", "$JobCosting.Currency" }
                        });
        }
    }

    private BsonDocument StageMatchWithCurrency
    {
        get
        {
            return new BsonDocument("$match",
                    new BsonDocument("$and",
                    new BsonArray
                            {
                            new BsonDocument("Organization",
                            new BsonDocument("$ne",
                            new BsonArray())),
                            new BsonDocument("ChargeLineCollection",
                            new BsonDocument("$ne",
                            new BsonArray()))
                            }));
        }

    }

    private BsonDocument StageMatchBranchName(string branch)
    {

        return new BsonDocument("$match",
                new BsonDocument("Branch.Code", branch));

    }

    private BsonDocument StageGroupPeriod(string period)
    {
        return new BsonDocument("$group",
                new BsonDocument
                    {
                        { "_id",
                            new BsonDocument
                            {
                                { "Period", period },
                                { "Month",
                                    new BsonDocument("$month", "$DateFilter") },
                                { "Year",
                                    new BsonDocument("$year", "$DateFilter") }
                            }
                        },
                        { "Revenue",
                            new BsonDocument("$sum",
                            new BsonDocument("$toDouble", "$SellLocalAmount")) },
                        { "Gp", 
                            new BsonDocument("$sum", 
                            new BsonDocument("$toDouble", 
                            new BsonDocument("$subtract", 
                            new BsonArray
                                {
                                    new BsonDocument("$toDouble", "$SellLocalAmount"),
                                    new BsonDocument("$toDouble", "$CostLocalAmount")
                                }))) 
                        },
                        { "Volume",
                            new BsonDocument("$sum",
                            new BsonDocument("$toDouble", "$TotalVolume")) },
                        { "Shipment",
                            new BsonDocument("$count",
                            new BsonDocument())
                        }
                    });

    }

    private BsonDocument StageProjectionPeriodOrg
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
                            { "Revenue", "$Revenue" },
                            { "Gp", "$Gp" },
                            { "Volume", "$Volume" },
                            { "Shipment", "$Shipment" }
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
        listQuery.Add(StageProjectionOrgDate);
        listQuery.Add(StageMatchJobCosting);
        listQuery.Add(StageAddFieldDate);
        listQuery.Add(StageMatchRangeDate(startDate, endDate));
        listQuery.Add(StageProjectionChargeLineCollection);
        listQuery.Add(StageMatchWithCurrency);
        listQuery.Add(StageMatchBranchName(_branch));
        listQuery.Add(StageGroupPeriod("Previous"));
        listQuery.Add(StageProjectionPeriodOrg);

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
                                    { "Label", "$Label" },
                                    { "Revenue", "$Revenue" },
                                    { "Gp", "$Gp" },
                                    { "Volume", "$Volume" },
                                    { "Shipment", "$Shipment" }
                                }) }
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
                            { "Currents",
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
                                }
                            }
                }
            };
        }
    }
    private BsonDocument FilterOrgNotNull
    {
        get
        {
            return new BsonDocument
            {
                {
                    "$match", new BsonDocument("Organization",
                                new BsonDocument("$ne",new BsonArray()))
                }
            };
        }
    }

    private BsonDocument SortByDataCategory(DataCategory? dataCategory)
    {
        var key = dataCategory switch
        {
            { Shipments: true } => "Shipment",
            { Revenue: true } => "Revenue",
            { GrossProfit: true } => "Gp",
            _ => "Volume"
        };

        return new BsonDocument("$set",
                new BsonDocument
                    {
                        { "Currents",
                                        new BsonDocument("$sortArray",
                                        new BsonDocument
                                        {
                                            { "input", "$Currents" },
                                            { "sortBy",
                                                new BsonDocument
                                                {
                                                    { key, -1 }
                                                }
                                            }
                                        })
                        },
                        { "Previous",
                            new BsonDocument("$sortArray",
                            new BsonDocument {
                            { "input", "$Previous" },
                            { "sortBy",
                            new BsonDocument
                                {
                                    { key, -1 }
                                }
                            }
                                        })
                        }

                    });
    }

    public virtual List<BsonDocument> BuildQuery()
    {
        Pipeline.Add(StageInitialFilter);
        Pipeline.Add(StageProjectionBase);
        Pipeline.Add(StageProjectionOrgDate);
        Pipeline.Add(StageMatchJobCosting);
        Pipeline.Add(StageAddFieldDate);
        Pipeline.Add(StageMatchRangeDate(StartDate, EndDate));
        Pipeline.Add(StageProjectionChargeLineCollection);
        Pipeline.Add(StageMatchWithCurrency);
        Pipeline.Add(StageMatchBranchName(_branch));
        Pipeline.Add(StageGroupPeriod("Current"));
        Pipeline.Add(StageProjectionPeriodOrg);
        Pipeline.Add(StageUnionWith(PrevStartDate, PrevEndDate));
        Pipeline.Add(StageGroupAll);
        Pipeline.Add(StageProjectionPeriod);

        return Pipeline;
    }
    #endregion




}