namespace LogisticalApi.Models.Staff
{
    public class UserSettings
    {
        public VisualPreferences VisualPreferences { get; set; }
        public PortalPreferences PortalPreferences { get; set; }
    }

    public class VisualPreferences
    {
        public string PortalModes { get; set; } = "Light";
        public string Medium { get; set; } = "Medium";
        public string ColorPallete { get; set; } = "Default";
    }

    public class PortalPreferences
    {
        public string Language { get; set; } = "en-US";
        public string TimeZone { get; set; } = "UTC";
        public string UTC { get; set; } = "0";
        public string Notification { get; set; } = "Enabled";
        public string CurrencyDecimalPoint { get; set; } = ".";
        public DefaultWeightMeasure DefaultWeightMeasure { get; set; }

        public string WeightDecimalPoint { get; set; } = ".";
        public DefaultVolumeMeasure DefaultVolumeMeasure { get; set; }
        public string VolumeDecimalPoint { get; set; } = ".";
    }
    public class DefaultWeightMeasure
    {
        public string Code { get; set; } = "KG";
        public string Description { get; set; } = "Kilogram";
    }
    public class DefaultVolumeMeasure
    {
        public string Code { get; set; } = "M3";
        public string Description { get; set; } = "Cubic Meter";

    }
}