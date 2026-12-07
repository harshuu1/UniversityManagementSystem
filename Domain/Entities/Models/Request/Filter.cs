using Newtonsoft.Json;

namespace Entities.Models.Request
{
    public class Filter
    {
        [JsonProperty("logic")]
        public string? Logic { get; set; }

        [JsonProperty("field")]
        public string? Field { get; set; }

        [JsonProperty("operator")]
        public string? Operator { get; set; }

        [JsonProperty("value")]
        public object? Value { get; set; }

        [JsonProperty("filters")]
        public List<Filter>? Filters { get; set; }

        public bool IsDescriptor => Field != null && Operator != null;

        public static readonly IDictionary<string, string> Operators = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "eq", "=" },
            { "neq", "!=" },
            { "lt", "<" },
            { "lte", "<=" },
            { "gt", ">" },
            { "gte", ">=" },
            { "startswith", "LIKE" },
            { "endswith", "LIKE" },
            { "contains", "LIKE" },
            { "doesnotcontain", "NOT LIKE" },
            { "isnull", "IS NULL" },
            { "isnotnull", "IS NOT NULL" },
            { "isempty", "= ''" },
            { "isnotempty", "IS NOT NULL" },
            { "hasnovalue", "!=" },
            { "hasvalue", "=" },
            { "in", "IN" },
            { "between", "BETWEEN" }
        };

        public static readonly string[] StringOperators = new[]
        {
            "startswith", "endswith", "contains", "doesnotcontain"
        };

        public IList<Filter> All()
        {
            var filters = new List<Filter>();
            Collect(filters);
            return filters;
        }

        private void Collect(IList<Filter> filters)
        {
            if (Filters?.Any() == true)
            {
                foreach (var filter in Filters)
                {
                    filter.Collect(filters);
                }
            }
            else
            {
                filters.Add(this);
            }
        }

            public string BuildWhereClause(Filter filter,string? tableAlias = null, Dictionary<string, string>? fieldMappings = null)
        {
            if (filter == null) return string.Empty;
            if (fieldMappings != null && fieldMappings.Count > 0)
            {
                ApplyFieldMapping(filter, fieldMappings);
            }
            if (filter.Filters?.Any() == true)
            {
                var filterExpressions = filter.Filters
                    .Select(f => BuildWhereClause(f, tableAlias))
                    .Where(expression => !string.IsNullOrWhiteSpace(expression));
                return $"({string.Join($" {filter.Logic?.ToUpper() ?? "AND"} ", filterExpressions)})";
            }

            if (filter.IsDescriptor)
            {
                string? field = !string.IsNullOrWhiteSpace(filter.Field) ? filter.Field!.Contains(".") ? filter.Field : !string.IsNullOrWhiteSpace(tableAlias) ? $"{tableAlias}.{filter.Field}" : filter.Field : null;

                string opKey = filter.Operator?.ToLower() ?? "eq";
                string sqlOperator = Operators.ContainsKey(opKey) ? Operators[opKey] : "=";

                var unaryOps = new[]
                {
                        "isnull", "isnotnull", "isempty", "isnotempty"
                    };

                if (unaryOps.Contains(opKey))
                {
                    if (opKey == "hasvalue")
                        return $"{field} = ''";
                    if (opKey == "hasnovalue")
                        return $"{field} != ''";

                    if (sqlOperator.Contains("{0}"))
                        return string.Format(sqlOperator, field);
                    return $"{field} {sqlOperator}";
                }

                if (StringOperators.Contains(opKey))
                {
                    string value = filter.Value?.ToString()?.Replace("'", "''") ?? "";
                    return opKey switch
                    {
                        "startswith" => $"{field} LIKE '{value}%'",
                        "endswith" => $"{field} LIKE '%{value}'",
                        "contains" => $"{field} LIKE '%{value}%'",
                        "doesnotcontain" => $"{field} NOT LIKE '%{value}%'",
                        _ => ""
                    };
                }

                if (opKey == "in" && filter.Value is IEnumerable<object> values)
                {
                    string inClause = string.Join(", ",values.Select(v => $"'{(v?.ToString() ?? string.Empty).Replace("'", "''")}'"));

                    return $"{field} IN ({inClause})";
                }

                if (decimal.TryParse(filter.Value?.ToString(),
                    System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture,
                    out var decimalValue))
                {
                    return $"{field} {sqlOperator} {decimalValue}";
                }

                if (TimeSpan.TryParse(filter.Value?.ToString(), out var timeValue))
                {
                    var timeString = timeValue.ToString(@"hh\:mm\:ss");

                    return opKey switch
                    {
                        "eq" => $"{field} = '{timeString}'",
                        "neq" => $"{field} <> '{timeString}'",
                        "gt" => $"{field} > '{timeString}'",
                        "gte" => $"{field} >= '{timeString}'",
                        "lt" => $"{field} < '{timeString}'",
                        "lte" => $"{field} <= '{timeString}'",
                        _ => $"{field} = '{timeString}'"
                    };
                }


                if (DateTime.TryParse(filter.Value?.ToString(), out var dateValue))
                {
                    //  CASE 1: Handle pure DATE (time = 00:00:00)
                    string raw = filter.Value?.ToString()?.Trim() ?? "";
                    bool hasTime = raw.Contains(":");
                    var istZoneDate = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
                    if (!hasTime)
                    {
                        string formattedDate = dateValue.ToString("yyyy-MM-dd");
                        return opKey switch
                        {
                            "eq" => $"{field} = '{formattedDate}'",
                            "neq" => $"{field} <> '{formattedDate}'",
                            "gt" => $"{field} > '{formattedDate}'",
                            "gte" => $"{field} >= '{formattedDate}'",
                            "lt" => $"{field} < '{formattedDate}'",
                            "lte" => $"{field} <= '{formattedDate}'",
                            _ => $"{field} = '{formattedDate}'"
                        };
                    }

                    //  CASE 2: Handle DATETIME (convert to UTC & use range)
                    var istZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
                    var utcDateTime = TimeZoneInfo.ConvertTimeToUtc(dateValue, istZone);
                    string from = utcDateTime.ToString("yyyy-MM-dd HH:mm:ss");
                    string to = utcDateTime.ToString("yyyy-MM-dd HH:mm:ss");

                    return opKey switch
                    {
                        "eq" => $"{field} >= '{from}' AND {field} < '{to}'",
                        "neq" => $"NOT ({field} >= '{from}' AND {field} < '{to}')",
                        "gt" => $"{field} > '{from}'",
                        "gte" => $"{field} >= '{from}'",
                        "lt" => $"{field} < '{from}'",
                        "lte" => $"{field} <= '{to}'",
                        _ => $"{field} = '{from}'"
                    };
                }

                if (sqlOperator.Contains("NULL"))
                {
                    return $"{field} {sqlOperator}";
                }
                string safeValue = filter.Value?.ToString()?.Replace("'", "''") ?? "";
                return $"{field} {sqlOperator} '{safeValue}'";
            }

            return string.Empty;
        }


        public static void ApplyFieldMapping(Filter rootFilter, Dictionary<string, string> map)
        {
            if (rootFilter == null) return;

            var stack = new List<Filter> { rootFilter };

            for (int i = 0; i < stack.Count; i++)
            {
                var current = stack[i];
                if ((current.Filters == null || !current.Filters.Any()) &&
                    current.IsDescriptor && !string.IsNullOrEmpty(current.Field))
                {
                    var key = map.Keys.FirstOrDefault(k => string.Equals(k, current.Field, StringComparison.OrdinalIgnoreCase));
                    if (key != null)
                    {
                        current.Field = map[key];
                    }
                }

                if (current.Filters != null)
                    stack.AddRange(current.Filters);
            }
        }
        //public string BuildWhereClause(Filter filter)
        //{
        //    if (filter.Filters?.Any() == true)
        //    {
        //        var filterExpressions = filter.Filters
        //            .Select(BuildWhereClause)
        //            .Where(expression => !string.IsNullOrEmpty(expression));

        //        return $"({string.Join($" {filter.Logic.ToUpper()} ", filterExpressions)})";
        //    }

        //    if (filter.IsDescriptor)
        //    {
        //        string sqlOperator;
        //        if (Operators.ContainsKey(filter.Operator.ToLower()))
        //        {
        //            sqlOperator = Operators[filter.Operator.ToLower()];
        //        }
        //        else
        //        {
        //            sqlOperator = "=";  // Default to equality
        //        }

        //        // Handle the 'LIKE' operator for strings
        //        if (StringOperators.Contains(filter.Operator.ToLower()))
        //        {
        //            string value = filter.Value.ToString().Replace("'", "''");  // Escape single quotes
        //            if (filter.Operator.Equals("startswith", StringComparison.OrdinalIgnoreCase))
        //            {
        //                return $"{filter.Field} LIKE '{value}%'";
        //            }
        //            else if (filter.Operator.Equals("endswith", StringComparison.OrdinalIgnoreCase))
        //            {
        //                return $"{filter.Field} LIKE '%{value}'";
        //            }
        //            else if (filter.Operator.Equals("contains", StringComparison.OrdinalIgnoreCase))
        //            {
        //                return $"{filter.Field} LIKE '%{value}%'";
        //            }
        //            else if (filter.Operator.Equals("doesnotcontain", StringComparison.OrdinalIgnoreCase))
        //            {
        //                return $"{filter.Field} NOT LIKE '%{value}%'";
        //            }
        //        }

        //        // Handle 'IN' operator for arrays
        //        if (filter.Operator.Equals("in", StringComparison.OrdinalIgnoreCase) && filter.Value is IEnumerable<object> values)
        //        {
        //            string inClause = string.Join(", ", values.Select(v => $"'{v}'"));
        //            return $"{filter.Field} IN ({inClause})";
        //        }

        //        // Handle 'BETWEEN' operator for range filters
        //        if (filter.Operator.Equals("between", StringComparison.OrdinalIgnoreCase) && filter.Value is IEnumerable<object> rangeValues && rangeValues.Count() == 2)
        //        {
        //            var rangeArray = rangeValues.ToArray();

        //            // Ensure both values are date type and format them as strings if necessary
        //            DateTime startDate = DateTime.Parse(rangeArray[0].ToString());
        //            DateTime endDate = DateTime.Parse(rangeArray[1].ToString());

        //            return $"{filter.Field} BETWEEN '{startDate:yyyy-MM-dd}' AND '{endDate:yyyy-MM-dd}'";
        //        }

        //        // Handle default operator behavior (eq, neq, lt, etc.)
        //        return $"{filter.Field} {sqlOperator} '{filter.Value}'";
        //    }

        //    return string.Empty;
        //}

    }
}

