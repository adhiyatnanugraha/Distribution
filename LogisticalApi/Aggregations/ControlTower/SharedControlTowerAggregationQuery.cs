using CargowiseLibrary.UniversalShipment;
using LogisticalApi.Dtos;
using MongoDB.Bson;

public class SharedControlTowerAggregationQuery
{
    
    private ControlTowerParameter _controlTowerParameter;
    public SharedControlTowerAggregationQuery(ControlTowerParameter parameter)
    {
        this._controlTowerParameter = parameter;
    }

    public ControlTowerFilterDto ControlTowerFilter
    {
        get
        {   
            if (_controlTowerParameter.ControlTowerFilter != null)
            {
                // if filter not empty, return the filter
                return _controlTowerParameter.ControlTowerFilter;
            }
            else{
                ControlTowerFilterDto? _controlTowerfilter = _controlTowerParameter.ControlTowerFilter;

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
            return _controlTowerParameter.StartDate;
        }
    }

    public DateTime EndDate
    {
        get
        {
            return _controlTowerParameter.EndDate;
        }
    }

    public DateTime PrevStartDate
    {
        get
        {
            DateTime prevStartDate = this.StartDate.AddYears(-1);
            return prevStartDate;
        }
    }

    public DateTime PrevEndDate
    {
        get
        {
            DateTime prevEndDate = this.EndDate.AddYears(-1);
            return prevEndDate;
        }
    }


    public string CountryCode { get { return _controlTowerParameter.CountryCode; } }
    public string Currency { get { return _controlTowerParameter.CurrencyCode; } }
    public DateType DateType { get { return _controlTowerParameter.DateType; } }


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
    public BsonDocument StageInitialFilter
    {
        get{
            return new BsonDocument("$match", 
                    new BsonDocument("UniversalShipmentData.Shipment.DataContext.Company.Country.Code", CountryCode));
        }
    }
    public BsonDocument StageProjectionBase
    {
        get
        {
            return  new BsonDocument("$project", 
                        new BsonDocument("Shipment", 
                        new BsonDocument
                                {
                                    { "DataSourceCollection",
                                        new BsonDocument("$arrayElemAt",
                                        new BsonArray
                                        {
                                            new BsonDocument("$filter",
                                            new BsonDocument
                                                {
                                                    { "input", "$UniversalShipmentData.Shipment.DataContext.DataSourceCollection" },
                                                    { "as", "itemKey" },
                                                    { "cond",
                                                        new BsonDocument("$eq",
                                                        new BsonArray
                                                        {
                                                            "$$itemKey.Type",
                                                            "ForwardingShipment"
                                                        }) }
                                                }),
                                            0
                                        }) },
                                    { "OrganizationAddressCollection",
                                        new BsonDocument("$cond",
                                        new BsonDocument
                                        {
                                            { "if",
                                                new BsonDocument("$eq",
                                                new BsonArray
                                                {
                                                    "$UniversalShipmentData.Shipment.SubShipmentCollection",
                                                    BsonNull.Value
                                                }) },
                                            { "then", "$UniversalShipmentData.Shipment.OrganizationAddressCollection" },
                                            { "else",
                                                new BsonDocument("$arrayElemAt",
                                                new BsonArray
                                                {
                                                    "$UniversalShipmentData.Shipment.SubShipmentCollection.OrganizationAddressCollection",
                                                    0
                                                }) }
                                        }) },
                                    { "JobCosting",
                                        new BsonDocument("$cond",
                                        new BsonDocument
                                        {
                                            { "if",
                                                new BsonDocument("$eq",
                                                new BsonArray
                                                {
                                                    "$UniversalShipmentData.Shipment.SubShipmentCollection",
                                                    BsonNull.Value
                                                }) },
                                            { "then", "$UniversalShipmentData.Shipment.JobCosting" },
                                            { "else",
                                                new BsonDocument("$arrayElemAt",
                                                new BsonArray
                                                {
                                                    "$UniversalShipmentData.Shipment.SubShipmentCollection.JobCosting",
                                                    0
                                                }) }
                                        }) },
                                    { "DateCollection",
                                        new BsonDocument("$cond",
                                        new BsonDocument
                                        {
                                            { "if",
                                                new BsonDocument("$eq",
                                                new BsonArray
                                                {
                                                    "$UniversalShipmentData.Shipment.SubShipmentCollection",
                                                    BsonNull.Value
                                                }) },
                                            { "then", "$UniversalShipmentData.Shipment.DateCollection" },
                                            { "else",
                                                new BsonDocument("$arrayElemAt",
                                                new BsonArray
                                                {
                                                    "$UniversalShipmentData.Shipment.SubShipmentCollection.DateCollection",
                                                    0
                                                }) }
                                        }) },
                                    { "SubShipmentRaw", "$UniversalShipmentData.Shipment.SubShipmentCollection" },
                                    { "SubShipment",
                                        new BsonDocument("$arrayElemAt",
                                        new BsonArray
                                        {
                                            "$UniversalShipmentData.Shipment.SubShipmentCollection",
                                            0
                                        }) },
                                    { "Shipment",
                                        new BsonDocument
                                        {
                                            { "TotalWeight", "$UniversalShipmentData.Shipment.TotalWeight" },
                                            { "TotalVolume", "$UniversalShipmentData.Shipment.TotalVolume" },
                                            { "VolumeUnit", "$UniversalShipmentData.Shipment.TotalVolumeUnit" },
                                            { "TransportMode", "$UniversalShipmentData.Shipment.TransportMode" },
                                            { "ContainerMode", "$UniversalShipmentData.Shipment.ContainerMode" }
                                        }
                                    }
                                }));
        }
    }

    
    #endregion




}