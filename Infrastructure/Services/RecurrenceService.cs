using System;
using System.Linq;
using System.Text;

namespace Services
{
    public interface IRecurrenceService
    {
        string GenerateRecurrenceRuleForProcess(DateTime? startDate, DateTime? endDate, string recurrenceRule);
    }

    public class RecurrenceService : IRecurrenceService
    {
        public string GenerateRecurrenceRuleForProcess(DateTime? startDate, DateTime? endDate, string recurrenceRule)
        {
            if (!startDate.HasValue)
                return string.Empty;

            // Extract UNTIL from RRULE
            DateTime? untilDate = ExtractUntilFromRule(recurrenceRule);

            // If endDate not provided → use UNTIL only
            if (!endDate.HasValue)
                endDate = untilDate;

            var sb = new StringBuilder();

            // DTSTART (always needed)
            sb.AppendLine($"DTSTART:{FormatDateTimeToICalendar(startDate.Value)}");

            // DTEND (only when available)
            if (endDate.HasValue)
            {
                sb.AppendLine($"DTEND:{FormatDateTimeToICalendar(endDate.Value)}");
            }

            // Clean RRULE (remove UNTIL)
            if (!string.IsNullOrWhiteSpace(recurrenceRule))
            {
                recurrenceRule = RemoveUntilFromRule(recurrenceRule);
                sb.AppendLine($"RRULE:{recurrenceRule}");
            }

            return sb.ToString().TrimEnd();
        }

        // Extract UNTIL= value
        private DateTime? ExtractUntilFromRule(string rule)
        {
            if (string.IsNullOrWhiteSpace(rule))
                return null;

            var parts = rule.Split(';');
            var untilPart = parts.FirstOrDefault(
                p => p.StartsWith("UNTIL=", StringComparison.OrdinalIgnoreCase)
            );

            if (untilPart == null)
                return null;

            string untilValue = untilPart.Substring("UNTIL=".Length);

            if (DateTime.TryParseExact(
                    untilValue,
                    "yyyyMMdd'T'HHmmss'Z'",
                    null,
                    System.Globalization.DateTimeStyles.AssumeUniversal,
                    out DateTime dt))
            {
                return dt.ToUniversalTime();
            }

            return null;
        }

        // Remove UNTIL from rule
        private string RemoveUntilFromRule(string rule)
        {
            var parts = rule.Split(';');
            var filtered = parts.Where(p => !p.StartsWith("UNTIL=", StringComparison.OrdinalIgnoreCase));
            return string.Join(";", filtered);
        }

        // Format as iCalendar UTC
        private string FormatDateTimeToICalendar(DateTime dateTime)
        {
            var utc = dateTime.Kind == DateTimeKind.Utc ? dateTime : dateTime.ToUniversalTime();
            return utc.ToString("yyyyMMdd'T'HHmmss'Z'");
        }
    }
}