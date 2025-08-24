using OfficeOpenXml;

namespace LogisticalApi.Helpers
{
    public class StateLookUp
    {
        /// <summary>
        /// Retrieves a dictionary of state code/description pairs for a given country or region from the Excel file.
        /// </summary>
        /// <param name="countryRegionKeyword">The country/region keyword to filter states.</param>
        /// <returns>A dictionary with state codes and descriptions that match the country/region.</returns>
        
        private static readonly string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Asset");

        public static Dictionary<string, string> GetStatesByCountryRegion(string? countryRegionKeyword)
        {
            var result = new Dictionary<string, string>();
            var statePath = Path.Combine(filePath, "state.xlsx");

            if (string.IsNullOrWhiteSpace(countryRegionKeyword) || !File.Exists(statePath) || countryRegionKeyword.Length != 2)
                return result;

            countryRegionKeyword = countryRegionKeyword.Trim();

            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using (var package = new ExcelPackage(new FileInfo(statePath)))
            {
                var worksheet = package.Workbook.Worksheets.First();
                int rowCount = worksheet.Dimension.Rows;

                for (int row = 2; row <= rowCount; row++) // Assuming row 1 is header
                {
                    string code = worksheet.Cells[row, 1].Text.Trim();
                    string description = worksheet.Cells[row, 2].Text.Trim();
                    string countryRegion = worksheet.Cells[row, 3].Text.Trim();

                    if (countryRegion.Equals(countryRegionKeyword, StringComparison.OrdinalIgnoreCase))
                    {
                        result[code] = description;
                    }
                }
            }

            return result;
        }
    }
}
