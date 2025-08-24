namespace LogisticalApi.Helpers
{
    public static class UnitConverter
    {
        public static decimal ConvertToKg(decimal value, string unit)
        {
            Dictionary<string, decimal> conversionRates = new Dictionary<string, decimal>
            {
                { "DT", 100.0m },
                { "G", 0.001m },
                { "HG", 0.1m },
                { "KG", 1.0m },
                { "KT", 1000.0m },
                { "LB", 0.453592m },
                { "LT", 0.373242m },
                { "MC", 0.0002m },
                { "MG", 0.000001m },
                { "OT", 0.0311035m },
                { "OZ", 0.0283495m },
                { "T", 1000.0m },
                { "TL", 1016.05m },
                { "TN", 907.184m }
            };

            if (conversionRates.TryGetValue(unit.ToUpper(), out decimal factor))
            {
                return value * factor;
            }
            else
            {
                throw new ArgumentException("Invalid weight unit.");
            }
        }

        public static decimal ConvertToM3(decimal value, string unit)
        {
            Dictionary<string, decimal> conversionRates = new Dictionary<string, decimal>
            {
                { "CC", 0.000001m },
                { "CF", 0.0283168m },
                { "CI", 0.0000163871m },
                { "CY", 0.764555m },
                { "D3", 0.001m },
                { "GA", 0.00378541m },
                { "GI", 0.00454609m },
                { "L", 0.001m },
                { "M3", 1.0m },
                { "ML", 1000.0m },
                { "TE", 0.1m }
            };

            if (conversionRates.TryGetValue(unit.ToUpper(), out decimal factor))
            {
                return value * factor;
            }
            else
            {
                throw new ArgumentException("Invalid volume unit.");
            }
        }
    }
}
