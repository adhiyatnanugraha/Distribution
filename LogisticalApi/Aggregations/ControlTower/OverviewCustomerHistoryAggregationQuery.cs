using Amazon.S3.Internal;
using CargowiseLibrary.UniversalShipment;
using LogisticalApi.Dtos;
using MongoDB.Bson;

public class OverviewCustomerHistoryAggregationQuery : CustomerAggregationQuery
{
    private const string ADDRESS_TYPE_CONSIGNEE = "ConsigneeDocumentaryAddress";
    private const string ADDRESS_TYPE_CONSIGNOR = "ConsignorDocumentaryAddress";
    private const string PERIOD_CURRENT = "Current";
    private const string PERIOD_PREVIOUS = "Previous";
    private string _companyName = string.Empty;

    public OverviewCustomerHistoryAggregationQuery(ControlTowerFilterDto? controlTowerfilter, DateType dateType,
    string countryCode, string startDate, string endDate, string companyName, string currency) :
    base(controlTowerfilter, dateType, countryCode, startDate, endDate, currency)
    {
        this._companyName = companyName;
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
                                        ADDRESS_TYPE_CONSIGNOR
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
                                        ADDRESS_TYPE_CONSIGNEE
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
                                       ADDRESS_TYPE_CONSIGNEE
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
                                        ADDRESS_TYPE_CONSIGNOR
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
                                        ADDRESS_TYPE_CONSIGNEE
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
                                        ADDRESS_TYPE_CONSIGNOR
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
                                ADDRESS_TYPE_CONSIGNOR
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
                                ADDRESS_TYPE_CONSIGNEE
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
                new BsonDocument("$eq", string.IsNullOrEmpty(ControlTowerFilter.TransportMode) ? string.Empty : ControlTowerFilter.TransportMode.Trim()))
            );
        }
    }
    private BsonDocument FilterByContainerMode
    {
        get
        {
            return new BsonDocument("$match",
                new BsonDocument("ContainerMode.Code",
                new BsonDocument("$eq", string.IsNullOrEmpty(ControlTowerFilter.ContainerMode) ? string.Empty : ControlTowerFilter.ContainerMode.Trim()))
            );
        }
    }

    private BsonDocument FilterByCompanyName
    {
        get
        {
            return new BsonDocument("$match",
                new BsonDocument("Organization.CompanyName", string.IsNullOrEmpty(ControlTowerFilter.Company) ? string.Empty : ControlTowerFilter.Company.Trim())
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
                            }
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

    private BsonDocument StageMatchByDateRange(DateTime startDate, DateTime endDate)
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


    private BsonDocument StageProjectionDebtor
    {
        get{
        return new BsonDocument("$project",
                new BsonDocument
                    {
                            { "Volume", 1 },
                            { "JobCosting", 1 },
                            { "DateCollection", 1 },
                            { "DateFilter", 1 },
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
                            { "Currency", "$JobCosting.Currency" },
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
                                }
                    });
        }

    }

    private BsonDocument StageMatchOrgNotEmpty
    {
        get
        {
            return new BsonDocument("$match",
                    new BsonDocument("$and",
                    new BsonArray
                    {
                        new BsonDocument("ChargeLineCollection",
                        new BsonDocument("$ne",
                        new BsonArray())),
                        new BsonDocument("Organization",
                        new BsonDocument("$size",2)
                        )
                    }));
        }
    }

    private BsonDocument UnwindChargeLine
    {
        get
        {
            return new BsonDocument("$unwind",
                    new BsonDocument("path", "$Debtor"));
        }
    }

    private BsonDocument StageMatchWithCompany(string companyName)
    {
        return new BsonDocument("$match",
                new BsonDocument("Debtor", companyName));

    }

    private BsonDocument StageGroupSumCategory(string period)
    {

        return new BsonDocument("$group",
                new BsonDocument
                    {
                                    { "_id",
                            new BsonDocument
                                    {
                                        { "Year",
                            new BsonDocument("$year", "$DateFilter") },
                                        { "Month",
                            new BsonDocument("$month", "$DateFilter") },
                                        { "Period", period }
                                    } },
                                    { "Shipment",
                            new BsonDocument("$count",
                            new BsonDocument()) },
                                    { "Revenue",
                            new BsonDocument("$sum",
                            new BsonDocument("$toDouble", "$SellLocalAmount")) },
                                    { "Volume",
                            new BsonDocument("$sum",
                            new BsonDocument("$toDouble", "$Volume")) },
                                    { "Gp",
                            new BsonDocument("$sum",
                            new BsonDocument("$toDouble",
                            new BsonDocument("$subtract",
                            new BsonArray
                            {
                                new BsonDocument("$toDouble", "$SellLocalAmount"),
                                new BsonDocument("$toDouble", "$CostLocalAmount")
                            })))
                        }
                    });

    }


    private BsonDocument StageProjectionWithLabel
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
                                }) },
                            { "Shipment", 1 },
                            { "Volume", 1 },
                            { "Gp", 1 },
                            { "Revenue", 1 }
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
                                                }) }
                                });
        }
    }


    private BsonDocument StageGroupingAll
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
                                            }) }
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
                                                                PERIOD_CURRENT
                                                            }) }
                                                    })) },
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
                                                                PERIOD_PREVIOUS
                                                            }) }
                                                    })) }
                                });
        }
    }




    private List<BsonDocument> QueryUnionWith(DateTime startDate, DateTime endDate)
    {
        List<BsonDocument> listQuery = new List<BsonDocument>();

        listQuery.Add(StageInitialFilter);
        listQuery.Add(StageProjectionBase);
        listQuery.Add(StageAddDateFilter);
        listQuery.Add(StageMatchByDateRange(startDate, endDate));
        listQuery.Add(StageProjectionDebtor);
        listQuery.Add(StageMatchOrgNotEmpty);
        listQuery.Add(UnwindChargeLine);
        listQuery.Add(StageMatchWithCompany(_companyName));
        listQuery.Add(StageGroupSumCategory(PERIOD_PREVIOUS));
        listQuery.Add(StageProjectionWithLabel);


        return listQuery;
    }

    override
    public List<BsonDocument> BuildQuery()
    {

        Pipeline.Add(StageInitialFilter);
        Pipeline.Add(StageProjectionBase);
        Pipeline.Add(StageAddDateFilter);

        Pipeline.Add(StageMatchByDateRange(StartDate, EndDate));
        Pipeline.Add(StageProjectionDebtor);
        Pipeline.Add(StageMatchOrgNotEmpty);
        Pipeline.Add(UnwindChargeLine);
        Pipeline.Add(StageMatchWithCompany(_companyName));
        Pipeline.Add(StageGroupSumCategory(PERIOD_CURRENT));
        Pipeline.Add(StageProjectionWithLabel);
        Pipeline.Add(UnionWith);
        Pipeline.Add(StageGroupByPeriod);
        Pipeline.Add(StageGroupingAll);
        Pipeline.Add(StageProjectionFinal);

        return Pipeline;
    }

    #endregion




}