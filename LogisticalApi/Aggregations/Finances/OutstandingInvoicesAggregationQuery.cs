using CargowiseLibrary.UniversalShipment;
using LogisticalApi.Dtos;
using MongoDB.Bson;

public class OutstandingInvoicesAggregationQuery : CustomerAggregationQuery
{
    private readonly string CONSIGNOR = "ConsignorDocumentaryAddress";
    private readonly string CONSIGNEE = "ConsigneeDocumentaryAddress";
    private const string PERIOD_CURRENT = "Current";
    private const string PERIOD_PREVIOUS = "Previous";
    private DateTime _dateSource;
    private string _currencyCode = string.Empty;
    public OutstandingInvoicesAggregationQuery(ControlTowerFilterDto? controlTowerfilter, DateType dateType,
    string countryCode, string startDate, string endDate, string dateSource, string currencyCode) :
    base(controlTowerfilter, dateType, countryCode, startDate, endDate, currencyCode)
    {
        this._dateSource = DateTime.Parse(dateSource);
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
                            new BsonDocument("UniversalShipmentData.Shipment.OrganizationAddressCollection",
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
                            }
                        });
        }
    }

    private BsonDocument StageProjectionDateOrg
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
                                { "ChargeLineCollection", "$JobCosting.ChargeLineCollection" }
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
                        new BsonDocument("Organization",
                        new BsonDocument("$ne",
                        new BsonArray())),
                        new BsonDocument("DateCollection",
                        new BsonDocument("$ne",
                        new BsonDocument())),
                        new BsonDocument("JobCosting",
                        new BsonDocument("$ne", BsonNull.Value)),
                        new BsonDocument("ChargeLineCollection",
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

    private BsonDocument StageMatchDateRangeFilter(DateTime startdate, DateTime endDate)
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
                            { "$gte", startdate },
                            { "$lte", endDate }
                        })
                }));
    }

    private BsonDocument StageUnwindOrganization
    {
        get
        {
            return new BsonDocument("$unwind",
                    new BsonDocument("path", "$Organization"));
        }
    }
    private BsonDocument StageUnwindChargeLineCollection
    {
        get
        {
            return new BsonDocument("$unwind",
                    new BsonDocument("path", "$ChargeLineCollection"));
        }
    }
    private BsonDocument StageMatchChargeLineCollectionAndCurrency
    {
        get
        {
            return new BsonDocument("$match",
                    new BsonDocument("$and",
                    new BsonArray
                            {
                                new BsonDocument("ChargeLineCollection.SellPostedTransaction.DueDate",
                                new BsonDocument("$ne", "")),
                                new BsonDocument("Currency.Code", Currency)
                            }));
        }
    }

    private BsonDocument StageProjectionWithSellPostedTransaction
    {
        get
        {
            return new BsonDocument("$project",
                    new BsonDocument
                        {
                            { "DateCollection", 1 },
                            { "JobCosting", 1 },
                            { "Organization", 1 },
                            { "DateFilter", 1 },
                            { "ChargeLineCollection", 1 },
                            { "Currency", 1 },
                            { "SellPostedTransaction",
                            new BsonDocument
                            {
                                { "DueDate",
                                    new BsonDocument("$toDate", "$ChargeLineCollection.SellPostedTransaction.DueDate") },
                                { "FullyPaidDate", "$ChargeLineCollection.SellPostedTransaction.FullyPaidDate" },
                                { "OutstandingAmount",
                                    new BsonDocument("$ifNull",
                                    new BsonArray
                                    {
                                        new BsonDocument("$toDouble", "$ChargeLineCollection.SellPostedTransaction.OutstandingAmount"),
                                        0.0
                                    }) },
                                { "Number", "$ChargeLineCollection.SellPostedTransaction.Number" }
                            } }
                        });
        }
    }

    private BsonDocument StageProjectionWithDayDifference(DateTime dateSource)
    {
        return new BsonDocument("$project",
                new BsonDocument
                    {
                        { "DateCollection", 1 },
                        { "JobCosting", 1 },
                        { "Organization", 1 },
                        { "DateFilter", 1 },
                        { "Currency", 1 },
                        { "SellPostedTransaction", 1 },
                        { "IsPaid",
                            new BsonDocument("$cond",
                            new BsonDocument
                            {
                                { "if",
                                    new BsonDocument("$eq",
                                    new BsonArray
                                    {
                                        "$SellPostedTransaction.FullyPaidDate",
                                        ""
                                    }) },
                                { "then", false },
                                { "else", true }
                            }) },
                        { "DaysDifference",
                            new BsonDocument("$dateDiff",
                            new BsonDocument
                            {
                                { "startDate", "$SellPostedTransaction.DueDate" },
                                { "endDate",dateSource},
                                { "unit", "day" }
                            }) }
                    });

    }

    private BsonDocument StageMatchIsPaidFalse
    {
        get
        {
            return new BsonDocument("$match",
                    new BsonDocument("IsPaid", false));
        }
    }

    private BsonDocument StageProjectionWithOutstanding
    {
        get
        {
            return new BsonDocument("$project",
                        new BsonDocument
                        {
                        { "DateCollection", 1 },
                        { "JobCosting", 1 },
                        { "Organization", 1 },
                        { "DateFilter", 1 },
                        { "Currency", 1 },
                        { "SellPostedTransaction", 1 },
                        { "DaysDifference", 1 },
                        { "Label",
                            new BsonDocument("$cond",
                            new BsonDocument
                            {
                                { "if",
                                    new BsonDocument("$gte",
                                    new BsonArray
                                    {
                                        "$DaysDifference",
                                        90
                                    }) },
                                { "then", "6 month" },
                                { "else",
                                    new BsonDocument("$cond",
                                    new BsonDocument
                                    {
                                        { "if",
                                            new BsonDocument("$and",
                                            new BsonArray
                                            {
                                                new BsonDocument("$gte",
                                                new BsonArray
                                                    {
                                                        "$DaysDifference",
                                                        30
                                                    }),
                                                new BsonDocument("$lt",
                                                new BsonArray
                                                    {
                                                        "$DaysDifference",
                                                        90
                                                    })
                                            }) },
                                        { "then", "3 month" },
                                        { "else",
                                            new BsonDocument("$cond",
                                            new BsonDocument
                                            {
                                                { "if",
                                                    new BsonDocument("$and",
                                                    new BsonArray
                                                    {
                                                        new BsonDocument("$gte",
                                                        new BsonArray
                                                            {
                                                                "$DaysDifference",
                                                                14
                                                            }),
                                                        new BsonDocument("$lt",
                                                        new BsonArray
                                                            {
                                                                "$DaysDifference",
                                                                30
                                                            })
                                                    }) },
                                                { "then", "1 month" },
                                                { "else",
                                                    new BsonDocument("$cond",
                                                    new BsonDocument
                                                    {
                                                        { "if",
                                                            new BsonDocument("$and",
                                                            new BsonArray
                                                            {
                                                                new BsonDocument("$gte",
                                                                new BsonArray
                                                                    {
                                                                        "$DaysDifference",
                                                                        7
                                                                    }),
                                                                new BsonDocument("$lt",
                                                                new BsonArray
                                                                    {
                                                                        "$DaysDifference",
                                                                        14
                                                                    })
                                                            }) },
                                                        { "then", "2 week" },
                                                        { "else",
                                                            new BsonDocument("$cond",
                                                            new BsonDocument
                                                            {
                                                                { "if",
                                                                    new BsonDocument("$and",
                                                                    new BsonArray
                                                                    {
                                                                        new BsonDocument("$gte",
                                                                        new BsonArray
                                                                            {
                                                                                "$DaysDifference",
                                                                                1
                                                                            }),
                                                                        new BsonDocument("$lt",
                                                                        new BsonArray
                                                                            {
                                                                                "$DaysDifference",
                                                                                7
                                                                            })
                                                                    }) },
                                                                { "then", "1 week" },
                                                                { "else",
                                                                    new BsonDocument("$cond",
                                                                    new BsonDocument
                                                                    {
                                                                        { "if",
                                                                            new BsonDocument("$lt",
                                                                            new BsonArray
                                                                            {
                                                                                "$DaysDifference",
                                                                                1
                                                                            }) },
                                                                        { "then", "within term" },
                                                                        { "else", "No Label" }
                                                                    }) }
                                                            }) }
                                                    }) }
                                            }) }
                                    }) }
                            }) }
                        });
        }
    }

    private BsonDocument StageGroupByOutstanding
    {
        get
        {
            return new BsonDocument("$group",
                    new BsonDocument
                        {
                            { "_id",
                            new BsonDocument
                            {
                                { "Label", "$Label" },
                                { "Currency", "$Currency" }
                            } },
                            { "Amount",
                                new BsonDocument("$sum", "$SellPostedTransaction.OutstandingAmount")
                            },
                            { "Shipment",
                                new BsonDocument("$count",
                                new BsonDocument())
                            }
                        });
        }
    }

    private BsonDocument StageProjectionAmountShipment
    {
        get
        {
            return new BsonDocument("$project",
                    new BsonDocument
                    {
                        { "_id", 0 },
                        { "Name", "$_id.Label" },
                        { "Currency", "$_id.Currency.Code" },
                        { "Amount", "$Amount" },
                        { "Shipment", "$Shipment" }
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
                            { "ShipmentOverall",
                                new BsonDocument("$sum", "$Shipment") },
                            { "AmountOverall",
                                new BsonDocument("$sum", "$Amount") },
                            { "Items",
                                new BsonDocument("$push",
                                new BsonDocument
                                {
                                    { "Name", "$Name" },
                                    { "Currency", "$Currency" },
                                    { "Amount", "$Amount" },
                                    { "Shipment", "$Shipment" }
                                })
                            }
                        });
        }
    }
    private BsonDocument StageUnwindItems
    {
        get
        {
            return new BsonDocument("$unwind",
                    new BsonDocument("path", "$Items"));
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
                        { "ShipmentOverall", 1 },
                        { "AmountOverall", 1 },
                        { "Name", "$Items.Name" },
                        { "Currency", "$Items.Currency" },
                        { "Amount",
                            new BsonDocument("$toDouble", "$Items.Amount") },
                        { "Shipment",
                            new BsonDocument("$toInt", "$Items.Shipment") },
                        { "Percent",
                            new BsonDocument("$toDouble",
                            new BsonDocument("$multiply",
                            new BsonArray
                                {
                                    new BsonDocument("$divide",
                                    new BsonArray
                                        {
                                            "$Items.Amount",
                                            "$AmountOverall"
                                        }),
                                    100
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
        Pipeline.Add(StageProjectionDateOrg);
        Pipeline.Add(StageMatchMandatoryNotNull);
        Pipeline.Add(StageAddFieldDate);
        Pipeline.Add(StageMatchDateRangeFilter(StartDate, EndDate));
        Pipeline.Add(StageUnwindOrganization);
        Pipeline.Add(StageUnwindChargeLineCollection);
        Pipeline.Add(StageMatchChargeLineCollectionAndCurrency);
        Pipeline.Add(StageProjectionWithSellPostedTransaction);
        Pipeline.Add(StageProjectionWithDayDifference(_dateSource));
        Pipeline.Add(StageMatchIsPaidFalse);
        Pipeline.Add(StageProjectionWithOutstanding);
        Pipeline.Add(StageGroupByOutstanding);
        Pipeline.Add(StageProjectionAmountShipment);
        Pipeline.Add(StageGroupAll);
        Pipeline.Add(StageUnwindItems);
        Pipeline.Add(StageProjectionFinal);

        return Pipeline;
    }

    #endregion




}