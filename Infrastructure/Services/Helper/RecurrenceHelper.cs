using System.Globalization;

namespace Services.Helper
{
    public class RecurrenceHelper
    {
        public static bool OccursOnDate(DateTime startDate, string rrule, DateTime date)
        {
            if (string.IsNullOrWhiteSpace(rrule))
                return false;

            var ruleParts = rrule
                .Split(';')
                .Select(p => p.Split('='))
                .ToDictionary(p => p[0], p => p[1]);

            string freq = ruleParts.ContainsKey("FREQ") ? ruleParts["FREQ"] : "";
            int interval = ruleParts.ContainsKey("INTERVAL") ? int.Parse(ruleParts["INTERVAL"]) : 1;

            // --------- Read UNTIL (End Date) ----------
            DateTime? until = null;
            if (ruleParts.ContainsKey("UNTIL"))
            {
                var untilStr = ruleParts["UNTIL"];
                string[] formats = { "yyyyMMdd", "yyyyMMddTHHmmssZ", "yyyyMMddTHHmmss" };

                if (DateTime.TryParseExact(
                        untilStr,
                        formats,
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal,
                        out var untilDate))
                {
                    until = untilDate.Date;
                }
            }

            // --------- Read BYDAY (for weekly/monthly) ----------
            List<DayOfWeek> byDays = new();
            if (ruleParts.ContainsKey("BYDAY"))
            {
                var days = ruleParts["BYDAY"].Split(',');
                foreach (var d in days)
                    byDays.Add(KendoRecurrenceConvertDay(d));
            }

            // --------- Date Normalization ----------
            startDate = startDate.Date;
            date = date.Date;

            if (date < startDate)
                return false;

            if (until.HasValue && date > until.Value)
                return false;

            // ---------- Apply recurrence logic ----------
            switch (freq)
            {
                case "DAILY":
                    return (date - startDate).TotalDays % interval == 0;

                case "WEEKLY":
                    int totalDays = (int)(date - startDate).TotalDays;
                    int weeksPassed = totalDays / 7;

                    if (weeksPassed % interval != 0)
                        return false;

                    if (byDays.Any() && !byDays.Contains(date.DayOfWeek))
                        return false;

                    return true;

                case "MONTHLY":
                    // First check if this month is on the correct interval from start
                    int monthDiff = MonthsBetween(startDate, date);
                    if (monthDiff < 0 || monthDiff % interval != 0)
                        return false;

                    // 1) Pattern: specific day of month (BYMONTHDAY)
                    if (ruleParts.ContainsKey("BYMONTHDAY"))
                    {
                        int dayOfMonth = int.Parse(ruleParts["BYMONTHDAY"]);
                        return date.Day == dayOfMonth;
                    }

                    // 2) Pattern: first/second/last Monday, etc. (BYDAY with numeric prefix)
                    if (ruleParts.ContainsKey("BYDAY"))
                    {
                        var token = ruleParts["BYDAY"];
                        int pos = 0;
                        string dayCode = token;

                        // Detect numeric prefix (like 1TU, -1FR)
                        if (token.Length > 2 && int.TryParse(token[..^2], out int parsed))
                        {
                            pos = parsed;
                            dayCode = token[^2..];
                        }

                        var targetDay = KendoRecurrenceConvertDay(dayCode);
                        int daysInMonth = DateTime.DaysInMonth(date.Year, date.Month);

                        var allDays = Enumerable.Range(1, daysInMonth)
                            .Select(d => new DateTime(date.Year, date.Month, d))
                            .Where(d => d.DayOfWeek == targetDay)
                            .ToList();

                        DateTime? matchDay = null;

                        if (pos > 0 && allDays.Count >= pos)
                            matchDay = allDays[pos - 1]; // e.g. first or second Monday
                        else if (pos < 0 && allDays.Count >= Math.Abs(pos))
                            matchDay = allDays[^Math.Abs(pos)]; // e.g. last Monday
                        else if (pos == 0 && allDays.Any())
                            // No prefix: means "every Monday" style — rare for monthly, but safe fallback
                            matchDay = allDays.FirstOrDefault();

                        return matchDay.HasValue && date == matchDay.Value.Date;
                    }

                    // 3) Fallback: no BYMONTHDAY or BYDAY specified → same day-of-month as start
                    return date.Day == startDate.Day;

                case "YEARLY":
                    {
                        // 1) Check year interval (same idea as monthDiff)
                        int yearDiff = date.Year - startDate.Year;
                        if (yearDiff < 0 || yearDiff % interval != 0)
                            return false;

                        // 2) Check target month
                        int targetMonth = ruleParts.ContainsKey("BYMONTH")
                            ? int.Parse(ruleParts["BYMONTH"])
                            : startDate.Month;

                        if (date.Month != targetMonth)
                            return false;

                        // 3) Pattern: specific day of month (BYMONTHDAY)
                        if (ruleParts.ContainsKey("BYMONTHDAY"))
                        {
                            int dayOfMonth = int.Parse(ruleParts["BYMONTHDAY"]);
                            return date.Day == dayOfMonth;
                        }

                        // 4) Pattern: first/second/last weekday of month (BYDAY)
                        if (ruleParts.ContainsKey("BYDAY"))
                        {
                            var token = ruleParts["BYDAY"];
                            int pos = 0;
                            string dayCode = token;

                            // Detect numeric prefix (1TH, -1MO, etc.)
                            if (token.Length > 2 && int.TryParse(token[..^2], out int parsed))
                            {
                                pos = parsed;
                                dayCode = token[^2..];
                            }

                            var targetDay = KendoRecurrenceConvertDay(dayCode);
                            int daysInMonth = DateTime.DaysInMonth(date.Year, date.Month);

                            var allDays = Enumerable.Range(1, daysInMonth).Select(d => new DateTime(date.Year, date.Month, d)).Where(d => d.DayOfWeek == targetDay).ToList();

                            DateTime? matchDay = null;

                            if (pos > 0 && allDays.Count >= pos)
                                matchDay = allDays[pos - 1];        // first / second weekday
                            else if (pos < 0 && allDays.Count >= Math.Abs(pos))
                                matchDay = allDays[^Math.Abs(pos)]; // last weekday

                            return matchDay.HasValue && date.Date == matchDay.Value.Date;
                        }
                        // 5) Fallback: same month/day as start date
                        return date.Month == startDate.Month &&
                               date.Day == startDate.Day;
                    }
                default:
                    return false;               
            }
        }

        private static int MonthsBetween(DateTime from, DateTime to)
        {
            return (to.Year - from.Year) * 12 + (to.Month - from.Month);
        }

        private static DayOfWeek KendoRecurrenceConvertDay(string code)
        {
            // Remove numeric prefixes like 1MO, -1SU, etc.
            code = new string(code.Where(char.IsLetter).ToArray()).ToUpper();

            return code switch
            {
                "SU" => DayOfWeek.Sunday,
                "MO" => DayOfWeek.Monday,
                "TU" => DayOfWeek.Tuesday,
                "WE" => DayOfWeek.Wednesday,
                "TH" => DayOfWeek.Thursday,
                "FR" => DayOfWeek.Friday,
                "SA" => DayOfWeek.Saturday,
                _ => throw new Exception("Invalid BYDAY code")
            };
        }
    }
}
