using CargowiseLibrary.UniversalShipment;
using LogisticalApi.Dtos;
using MongoDB.Bson;

public class OverallContactAggregationQuery : CustomerAggregationQuery
{
    private const string ADDRESS_TYPE_CONSIGNEE = "ConsigneePickupDeliveryAddress";
    private const string ADDRESS_TYPE_CONSIGNOR = "ConsignorPickupDeliveryAddress";
    private const string PERIOD_CURRENT = "Current";
    private const string PERIOD_PREVIOUS = "Previous";
    public OverallContactAggregationQuery(ControlTowerFilterDto? controlTowerfilter, DateType dateType,
    string countryCode, string startDate, string endDate) : 
    base(controlTowerfilter, dateType, countryCode, startDate, endDate,string.Empty)
    {

    }

    #region filter by Shipment type {IMP, EXP, CROSS TRADE}

    private BsonDocument CondExpShipment
    {
        get
        {
            return new BsonDocument("$eq",
                    new BsonArray
                    {
                        "$$organization.AddressType",
                        ADDRESS_TYPE_CONSIGNOR
                    }
                );
        }
    }
    private BsonDocument CondImpShipment
    {
        get
        {
            return new BsonDocument("$eq",
                    new BsonArray
                    {
                    "$$organization.AddressType",
                    ADDRESS_TYPE_CONSIGNEE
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
    private BsonDocument CondCrossTrade
    {
        get
        {
            return new BsonDocument("$or",
                        new BsonArray{
                            new BsonDocument("$ne",
                                new BsonArray
                                {
                                "$$organization.AddressType",
                                ADDRESS_TYPE_CONSIGNOR
                                }
                            ),
                            new BsonDocument("$ne",
                                new BsonArray
                                {
                                "$$organization.AddressType",
                                ADDRESS_TYPE_CONSIGNEE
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
                if (ControlTowerFilter.ShipmentEvent.IMP && ControlTowerFilter.ShipmentEvent.EXP)
                {
                    filterDocument = CondBothImpExp;
                }
                else if (ControlTowerFilter.ShipmentEvent.CrossTrade)
                {
                    filterDocument = CondCrossTrade;
                }
                else if (ControlTowerFilter.ShipmentEvent.EXP)
                {
                    filterDocument = CondExpShipment;
                }
                else
                {
                    filterDocument = CondImpShipment;
                }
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

    private BsonDocument StageBaseProjection
    {
        get
        {
            return new BsonDocument("$project",
                        new BsonDocument
                            {
                            { "Organization",
                                new BsonDocument("$ifNull",
                                new BsonArray
                                {
                                    "$UniversalShipmentData.Shipment.OrganizationAddressCollection",
                                    "$UniversalShipmentData.Shipment.SubShipmentCollection.OrganizationAddressCollection"
                                }) },
                            { "TransportMode", "$UniversalShipmentData.Shipment.TransportMode" },
                            { "ContainerMode", "$UniversalShipmentData.Shipment.ContainerMode" },
                            { "JobCosting",
                                new BsonDocument("$ifNull",
                                new BsonArray
                                {
                                    "$UniversalShipmentData.Shipment.JobCosting",
                                    "$UniversalShipmentData.Shipment.SubShipmentCollection.JobCosting"
                                }) },
                            { "TotalVolume", "$UniversalShipmentData.Shipment.TotalVolume" },
                            { "DateCollection",
                                new BsonDocument("$ifNull",
                                new BsonArray
                                {
                                    "$UniversalShipmentData.Shipment.DateCollection",
                                    "$UniversalShipmentData.Shipment.SubShipmentCollection.DateCollection"
                                }) }
                            });
        }
    }

    private BsonDocument StageProjectionOrgAndDate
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
                                        { "as", "organization" },
                                        { "cond",
                                            FilterDocument
                                        }
                                    }) },
                                { "TransportMode", 1 },
                                { "ContainerMode", 1 },
                                { "JobCosting", 1 },
                                { "TotalVolume", 1 },
                                { "DateCollection",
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
                                    }) }
                            });
        }
    }

    private BsonDocument StageUnwindJobCosting
    {
        get
        {
            return new BsonDocument("$unwind", new BsonDocument("path", "$JobCosting"));
        }
    }

    private BsonDocument StageMatchNotEmptyMandatory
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
                        new BsonDocument("JobCosting",
                        new BsonDocument("$ne", BsonNull.Value)),
                        new BsonDocument("DateCollection",
                        new BsonDocument("$ne",
                        new BsonArray()))
                    }));
        }
    }

    private BsonDocument StageUnwindDateCollection
    {
        get
        {
            return new BsonDocument("$unwind",
                    new BsonDocument("path", "$DateCollection"));
        }
    }

    private BsonDocument StageAddField
    {
        get
        {
            return new BsonDocument("$addFields",
                    new BsonDocument("DateFilter",
                    new BsonDocument("$dateFromString",
                    new BsonDocument("dateString", "$DateCollection.Value"))));
        }
    }

    private BsonDocument StageMatchDateRange(DateTime startDate, DateTime endDate)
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
                        })
                }));

    }

    private BsonDocument StageUnwindOrg
    {
        get
        {
            return new BsonDocument("$unwind", new BsonDocument("path", "$Organization"));
        }
    }

    // filter by company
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

    private BsonDocument StageLookupWithNativeOrg
    {
        get
        {
            return new BsonDocument("$lookup",
                    new BsonDocument
                    {
                    { "from", "NativeOrganizations" },
                    { "localField", "Organization.OrganizationCode" },
                    { "foreignField", "NativeOrganizationData.Code" },
                    { "as", "NativeOrg" }
                    });
        }

    }

    private BsonDocument StageMatchNotEmptyNativeOrg
    {
        get
        {
            return new BsonDocument("$match",
                    new BsonDocument("NativeOrg",
                    new BsonDocument("$ne",
                    new BsonArray()))
                    );
        }
    }

    private BsonDocument StageUnwindNativeOrg
    {
        get
        {
            return new BsonDocument("$unwind",
                    new BsonDocument("path", "$NativeOrg"));
        }
    }

    private BsonDocument StageMatchNativeOrgIsConsignee
    {
        get
        {
            return new BsonDocument("$match",
                    new BsonDocument("NativeOrg.NativeOrganizationData.IsConsignee", true)
                    );
        }
    }

    private BsonDocument StageProjectionWithNativeOrg
    {
        get
        {
            return new BsonDocument("$project",
                    new BsonDocument
                    {
                    { "Organization", 1 },
                    { "TransportMode", 1 },
                    { "ContainerMode", 1 },
                    { "JobCosting", 1 },
                    { "TotalVolume", 1 },
                    { "NativeOrg", "$NativeOrg.NativeOrganizationData" },
                    { "ContactOrg", "$NativeOrg.NativeOrganizationData.OrgContactCollection" }
                    });
        }
    }

    private BsonDocument StageUnwindContactOrg
    {
        get
        {
            return new BsonDocument("$unwind",
                    new BsonDocument("path", "$ContactOrg"));
        }
    }

    private BsonDocument StageGroupByCurrency
    {
        get
        {
            return new BsonDocument("$group",
                    new BsonDocument
                    {
                    { "_id", "$JobCosting.Currency.Code" },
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

    private BsonDocument StageProjectionShipment
    {
        get
        {
            return new BsonDocument("$project",
                    new BsonDocument
                    {
                    { "_id", 0 },
                    { "Period", "Overall" },
                    { "Currency", "$_id" },
                    { "Shipment", "$Shipment" },
                    { "Revenue", "$Revenue" },
                    { "Gp", "$Gp" },
                    { "Volume", "$Volume" }
                    });
        }
    }

    private BsonDocument StageGroupByPeriodCurrencyContactName(string period)
    {
        return new BsonDocument("$group",
                    new BsonDocument
                    {
                    { "_id",
                        new BsonDocument
                        {
                            { "Period", period },
                            { "Currency", "$JobCosting.Currency.Code" },
                            { "ContactOrg", "$ContactOrg.ContactName" }
                        }
                    },
                    { "Shipment",
                        new BsonDocument("$count",
                        new BsonDocument())
                    },
                    { "Revenue",
                        new BsonDocument("$sum",
                        new BsonDocument("$toDouble", "$JobCosting.TotalRevenue")) },
                    { "Gp",
                        new BsonDocument("$sum",
                        new BsonDocument("$toDouble", "$JobCosting.TotalJobProfit")) },
                    { "Volume",
                        new BsonDocument("$sum",
                        new BsonDocument("$toDouble", "$TotalVolume"))
                    }
                    });
    }

    private BsonDocument StageProjectionPeriodWithShipment
    {
        get
        {
            return new BsonDocument("$project",
                    new BsonDocument
                    {
                    { "_id", 0 },
                    { "ContactOrg", "$_id.ContactOrg" }, 
                    { "Period", "$_id.Period" },
                    { "Currency",
                        new BsonDocument("$ifNull",
                        new BsonArray
                        {
                            "$_id.Currency",
                            false
                        })
                    },
                    { "Shipment", "$Shipment" },
                    { "Revenue", "$Revenue" },
                    { "Gp", "$Gp" },
                    { "Volume", "$Volume" }
                    });
        }
    }

    private BsonDocument StageGroupOverall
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
                                { "Overall", "$Overall" },
                                { "ContactOrg", "$ContactOrg" },
                                { "Period", "$Period" },
                                { "Currency", "$Currency" },
                                { "Shipment", "$Shipment" },
                                { "Revenue", "$Revenue" },
                                { "Gp", "$Gp" },
                                { "Volume", "$Volume" }
                            })
                        }
                        });
        }
    }

    private BsonDocument StageProjectOverallAndCurrent
    {
        get
        {
            return new BsonDocument("$project",
                    new BsonDocument
                    {
                    { "_id", 0 },
                    { "Overall",
                        new BsonDocument("$mergeObjects",
                        new BsonDocument("$filter",
                        new BsonDocument
                            {
                                { "input", "$Items" },
                                { "as", "items" },
                                { "cond",
                                new BsonDocument("$eq",
                                new BsonArray
                                    {
                                        "$$items.Period",
                                        "Overall"
                                    }) }
                            })) },
                    { "Currents",
                        new BsonDocument("$filter",
                        new BsonDocument
                        {
                            { "input", "$Items" },
                            { "as", "items" },
                            { "cond",
                                new BsonDocument("$eq",
                                new BsonArray
                                {
                                    "$$items.Period",
                                    PERIOD_CURRENT
                                }) }
                        }) }
                    });
        }
    }

    private BsonDocument StageUnwindCurrent
    {
        get
        {
            return new BsonDocument("$unwind",
                    new BsonDocument("path", "$Currents"));
        }
    }

    private BsonDocument StageProjectionCurrentShipment
    {
        get
        {
            return new BsonDocument("$project",
                    new BsonDocument
                    {
                    { "Overall", 1 },
                    { "ContactOrg", "$Currents.ContactOrg" },
                    { "Currency", "$Overall.Currency" },
                    { "Current",
                    new BsonDocument
                    {
                        { "Period", "$Currents.Period" },
                        { "Shipment", "$Currents.Shipment" },
                        { "Revenue", "$Currents.Revenue" },
                        { "Gp", "$Currents.Gp" },
                        { "Volume", "$Currents.Volume" },
                        { "Percentage",
                        new BsonDocument
                        {
                            { "Revenue",
                                new BsonDocument("$multiply",
                                new BsonArray
                                {
                                    new BsonDocument("$divide",
                                    new BsonArray
                                        {
                                            "$Currents.Revenue",
                                            "$Overall.Revenue"
                                        }),
                                    100
                                }) },
                            { "Gp",
                                new BsonDocument("$multiply",
                                new BsonArray
                                {
                                    new BsonDocument("$divide",
                                    new BsonArray
                                        {
                                            "$Currents.Gp",
                                            "$Overall.Gp"
                                        }),
                                    100
                                }) },
                            { "Volume",
                                new BsonDocument("$multiply",
                                new BsonArray
                                {
                                    new BsonDocument("$divide",
                                    new BsonArray
                                        {
                                            "$Currents.Gp",
                                            "$Overall.Gp"
                                        }),
                                    100
                                }) }
                        } },
                        { "AvgGpShipment",
                            new BsonDocument("$cond",
                            new BsonDocument
                            {
                                { "if",
                                    new BsonDocument("$lte",
                                    new BsonArray
                                    {
                                        "$Currents.Shipment",
                                        0
                                    }) },
                                { "then",
                                    new BsonDocument("$toDouble", "$Currents.Gp") },
                                { "else",
                                        new BsonDocument("$toDouble",
                                        new BsonDocument("$divide",
                                        new BsonArray
                                        {
                                            "$Currents.Gp",
                                            "$Currents.Shipment"
                                        }))
                                }
                            })
                        }
                    } }
                    });
        }
    }
    private List<BsonDocument> QueryUnionCurrentPeriod(string period, DateTime startDate, DateTime endDate)
    {
        List<BsonDocument> listQuery = new List<BsonDocument>();

        listQuery.Add(StageBaseProjection);
        listQuery.Add(StageProjectionOrgAndDate);
        listQuery.Add(StageUnwindJobCosting);
        listQuery.Add(StageMatchNotEmptyMandatory);
        listQuery.Add(StageUnwindDateCollection);
        listQuery.Add(StageAddField);
        listQuery.Add(StageMatchDateRange(startDate, endDate));
        listQuery.Add(StageUnwindOrg);

        if (!string.IsNullOrEmpty(ControlTowerFilter.Company))
        {
            listQuery.Add(MatchByCompanyName);
        }

        if (!string.IsNullOrEmpty(ControlTowerFilter.TransportMode))
        {
            listQuery.Add(MatchByTransportMode);
        }

        if (!string.IsNullOrEmpty(ControlTowerFilter.ContainerMode))
        {
            listQuery.Add(MatchByContainerMode);
        }
        listQuery.Add(StageLookupWithNativeOrg);
        listQuery.Add(StageMatchNotEmptyNativeOrg);
        listQuery.Add(StageUnwindNativeOrg);
        listQuery.Add(StageMatchNativeOrgIsConsignee);
        listQuery.Add(StageProjectionWithNativeOrg);
        listQuery.Add(StageUnwindContactOrg);
        listQuery.Add(StageGroupByPeriodCurrencyContactName(period));
        listQuery.Add(StageProjectionPeriodWithShipment);

        return listQuery;
    }

    private List<BsonDocument> QueryUnionPreviousPeriod(string period, DateTime startDate, DateTime endDate)
    {
        List<BsonDocument> listQuery = new List<BsonDocument>();

        listQuery.Add(StageBaseProjection);
        listQuery.Add(StageProjectionOrgAndDate);
        listQuery.Add(StageUnwindJobCosting);
        listQuery.Add(StageMatchNotEmptyMandatory);
        listQuery.Add(StageUnwindDateCollection);
        listQuery.Add(StageAddField);
        listQuery.Add(StageMatchDateRange(startDate, endDate));
        listQuery.Add(StageUnwindOrg);

        if (!string.IsNullOrEmpty(ControlTowerFilter.Company))
        {
            listQuery.Add(MatchByCompanyName);
        }

        if (!string.IsNullOrEmpty(ControlTowerFilter.TransportMode))
        {
            listQuery.Add(MatchByTransportMode);
        }

        if (!string.IsNullOrEmpty(ControlTowerFilter.ContainerMode))
        {
            listQuery.Add(MatchByContainerMode);
        }
        listQuery.Add(StageLookupWithNativeOrg);
        listQuery.Add(StageMatchNotEmptyNativeOrg);
        listQuery.Add(StageUnwindNativeOrg);
        listQuery.Add(StageMatchNativeOrgIsConsignee);
        listQuery.Add(StageProjectionWithNativeOrg);
        listQuery.Add(StageGroupByPeriodCurrencyContactName(period));
        listQuery.Add(StageProjectionPeriodWithShipment);

        return listQuery;
    }

    private BsonDocument UnionWithCurrentPeriod
    {
        get
        {
            return new BsonDocument("$unionWith",
                    new BsonDocument
                    {
                        { "coll", "UniversalShipments" },
                        { "pipeline",
                            new BsonArray(QueryUnionCurrentPeriod(PERIOD_CURRENT,StartDate,EndDate))
                        }
                    });
        }
    }

    private BsonDocument UnionWithPreviousPeriod
    {
        get
        {
            return new BsonDocument("$unionWith",
        new BsonDocument
            {
            { "coll", "UniversalShipments" },
            { "pipeline",
                new BsonArray(QueryUnionPreviousPeriod(PERIOD_PREVIOUS,PrevStartDate,PrevEndDate))
            }
            });
        }
    }

    private BsonDocument StageGroupByContactAndShipment
    {
        get
        {
            return new BsonDocument("$group",
                    new BsonDocument
                    {
                    { "_id", "$ContactOrg" },
                    { "Items",
                        new BsonDocument("$push",
                        new BsonDocument
                        {
                            { "Current", "$Current" },
                            { "Overall", "$Overall" },
                            { "Period", "$Period" },
                            { "Shipment", "$Shipment" },
                            { "Revenue", "$Revenue" },
                            { "Volume", "$Volume" },
                            { "Gp", "$Gp" }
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
                    { "ContactOrg", "$_id" },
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
                                    PERIOD_PREVIOUS
                                }) }
                        })) },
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
                                    "$$current.Current.Period",
                                    PERIOD_CURRENT
                                }) }
                        })) }
                    });
        }
    }

    private BsonDocument StageProjectOverallOrgCurrentPrev
    {
        get
        {
            return new BsonDocument("$project",
                    new BsonDocument
                    {
                    { "ContactOrg", 1 },
                    { "Previous", 1 },
                    { "Overall", "$Current.Overall" },
                    { "Current", "$Current.Current" }
                    });
        }
    }

    private BsonDocument StageProjectWithChanges
    {
        get
        {
            return new BsonDocument("$project",
                    new BsonDocument
                        {
                        { "ContactOrg", 1 },
                        { "Overall", 1 },
                        { "Current", 1 },
                        { "Previous", 1 },
                        { "Changes",
                        new BsonDocument
                        {
                            { "Shipment",
                            new BsonDocument
                            {
                                { "Value",
                                new BsonDocument("$toInt",
                                new BsonDocument("$subtract",
                                new BsonArray
                                        {
                                            "$Current.Shipment",
                                            "$Previous.Shipment"
                                        })) },
                                { "Percentage",
                                    new BsonDocument("$cond",
                                    new BsonDocument
                                    {
                                        { "if",
                                        new BsonDocument("$lte",
                                        new BsonArray
                                            {
                                                "$Previous.Shipment",
                                                0
                                            }) },
                                        { "then",
                                            new BsonDocument("$cond",
                                            new BsonDocument
                                            {
                                                { "if",
                                                    new BsonDocument("$eq",
                                                    new BsonArray
                                                    {
                                                        "$Current.Shipment",
                                                        0
                                                    }) },
                                                { "then",
                                                    new BsonDocument("$toInt", 0) },
                                                { "else",
                                                    new BsonDocument("$toInt", 100) }
                                            })
                                        },
                                        { "else",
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
                                            }) }
                                    }) }
                            } },
                            { "Revenue",
                            new BsonDocument
                            {
                                { "Value",
                                new BsonDocument("$toDouble",
                                new BsonDocument("$subtract",
                                new BsonArray
                                        {
                                            "$Current.Revenue",
                                            "$Previous.Revenue"
                                        })) },
                                { "Percentage",
                                new BsonDocument("$cond",
                                new BsonDocument
                                    {
                                        { "if",
                                        new BsonDocument("$lte",
                                        new BsonArray
                                            {
                                                "$Previous.Revenue",
                                                0
                                            }) },
                                        { "then",
                                        new BsonDocument("$cond",
                                        new BsonDocument
                                            {
                                                { "if",
                                                    new BsonDocument("$eq",
                                                    new BsonArray
                                                    {
                                                        "$Current.Revenue",
                                                        0
                                                    }) },
                                                { "then",
                                                    new BsonDocument("$toDouble", 0) },
                                                { "else",
                                                    new BsonDocument("$toDouble", 100) }
                                            }) },
                                        { "else",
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
                                            }) }
                                    }) }
                            } },
                            { "Gp",
                            new BsonDocument
                            {
                                { "Value",
                                new BsonDocument("$toDouble",
                                new BsonDocument("$subtract",
                                new BsonArray
                                        {
                                            "$Current.Gp",
                                            "$Previous.Gp"
                                        })) },
                                { "Percentage",
                                new BsonDocument("$cond",
                                new BsonDocument
                                    {
                                        { "if",
                                        new BsonDocument("$lte",
                                        new BsonArray
                                            {
                                                "$Previous.Gp",
                                                0
                                            }) },
                                        { "then",
                                            new BsonDocument("$cond",
                                            new BsonDocument
                                            {
                                                { "if",
                                                    new BsonDocument("$eq",
                                                    new BsonArray
                                                    {
                                                        "$Current.Gp",
                                                        0
                                                    }) },
                                                { "then",
                                                    new BsonDocument("$toDouble", 0) },
                                                { "else",
                                                    new BsonDocument("$toDouble", 100) }
                                            }) },
                                        { "else",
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
                                            }) }
                                    }) }
                            } },
                            { "Volume",
                            new BsonDocument
                            {
                                { "Value",
                                        new BsonDocument("$toDouble",
                                        new BsonDocument("$subtract",
                                        new BsonArray
                                        {
                                            "$Current.Volume",
                                            "$Previous.Volume"
                                        })) },
                                { "Percentage",
                                    new BsonDocument("$cond",
                                    new BsonDocument
                                    {
                                        { "if",
                                            new BsonDocument("$lte",
                                            new BsonArray
                                            {
                                                "$Previous.Volume",
                                                0
                                            }) },
                                        { "then",
                                            new BsonDocument("$cond",
                                            new BsonDocument
                                            {
                                                { "if",
                                                    new BsonDocument("$eq",
                                                    new BsonArray
                                                    {
                                                        "$Current.Volume",
                                                        0
                                                    }) },
                                                { "then",
                                                     new BsonDocument("$toDouble", 0) },
                                                { "else",
                                                     new BsonDocument("$toDouble", 100) }
                                            }) },
                                        { "else",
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
                                            }) }
                                    }) }
                            } }
                        } }
                        });
        }
    }



    override
    public List<BsonDocument> BuildQuery()
    {

        Pipeline.Add(StageBaseProjection);
        Pipeline.Add(StageProjectionOrgAndDate);
        Pipeline.Add(StageUnwindJobCosting);
        Pipeline.Add(StageMatchNotEmptyMandatory);
        Pipeline.Add(StageUnwindDateCollection);
        Pipeline.Add(StageAddField);
        Pipeline.Add(StageMatchDateRange(StartDate, EndDate));
        Pipeline.Add(StageUnwindOrg);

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
        Pipeline.Add(StageLookupWithNativeOrg);
        Pipeline.Add(StageMatchNotEmptyNativeOrg);
        Pipeline.Add(StageUnwindNativeOrg);
        Pipeline.Add(StageMatchNativeOrgIsConsignee);
        Pipeline.Add(StageProjectionWithNativeOrg);
        Pipeline.Add(StageGroupByCurrency);
        Pipeline.Add(StageProjectionShipment);
        Pipeline.Add(UnionWithCurrentPeriod);
        Pipeline.Add(StageGroupOverall);
        Pipeline.Add(StageProjectOverallAndCurrent);
        Pipeline.Add(StageUnwindCurrent);
        Pipeline.Add(StageProjectionCurrentShipment);
        Pipeline.Add(UnionWithPreviousPeriod);
        Pipeline.Add(StageGroupByContactAndShipment);
        Pipeline.Add(StageProjectionCurrentAndPrevious);
        Pipeline.Add(StageProjectOverallOrgCurrentPrev);
        Pipeline.Add(StageProjectWithChanges);

        return Pipeline;
    }

    #endregion




}