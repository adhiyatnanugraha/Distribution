namespace LogisticalApi.Helpers
{
    public class DateHelper
    {
        /// <summary>
        /// Formats an ISO 8601 UTC date string (e.g., "2025-07-10T14:00:00Z")
        /// into a default readable format like "July 10, 2025 at 14:00 UTC".
        /// Returns "Not scheduled" for null/empty input,
        /// and "Invalid date" for improperly formatted strings.
        /// </summary>
        /// <param name="dateString">The ISO 8601 UTC date string.</param>
        /// <returns>A human-readable UTC date string or fallback message.</returns>
        public static string FormatToUtcDateString(string? dateString, string? dateFormat = "MMMM dd, yyyy 'at' HH:mm 'UTC'")
        {
            if (string.IsNullOrWhiteSpace(dateString))
                return "Not scheduled";

            if (DateTime.TryParse(dateString, null, System.Globalization.DateTimeStyles.AdjustToUniversal, out DateTime parsedDate))
                return parsedDate.ToString(dateFormat);

            return "Invalid date";
        }
    }
}
