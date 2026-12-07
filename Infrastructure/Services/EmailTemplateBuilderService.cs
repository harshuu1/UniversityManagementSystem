using System.Globalization;
using System.Net;
using System.Text.RegularExpressions;
using Dapper;
using Interfaces;
using static DapperDB.DapperDbContext;

namespace Services
{
    public record LookupField(string SourceTable, string TextField);
    public class EmailTemplateBuilderService(DapperDB.DapperDbContext.DbContext context, MailMethodService mailMethodService,
        IPredefinedQuery predefinedQueryRepository)
    {
        private readonly DbContext _context = context;
        private readonly MailMethodService _mailMethodService = mailMethodService;
        private readonly IPredefinedQuery _predefinedQueryRepo = predefinedQueryRepository;

        public async Task<string> BuildAsync(int templateId, string tableName, long recordId, Dictionary<string, string>? parentTables = null, Dictionary<string, LookupField>? fieldLookups = null, long? childRecordId = null)
        {
            var (body, templateType, queryName, detailQueryNames) = await _mailMethodService.GetTemplateInfoAsync(templateId);

            if (string.IsNullOrWhiteSpace(body)) return string.Empty;

            body = WebUtility.HtmlDecode(body);

            //  PREDEFINED QUERY
            if (templateType == "PredefinedQuery" && !string.IsNullOrWhiteSpace(queryName))
            {
                var headerRows = (await _predefinedQueryRepo.ExecuteQueryAllRecords(queryName, recordId)).ToList();
                if (headerRows.Count == 0) return string.Empty;
                bool hasDetailQueries = detailQueryNames != null && detailQueryNames.Count > 0;

                // Header Query 
                if (!hasDetailQueries)
                {
                    body = InjectRowsIntoTable(body, queryName, headerRows);
                    body = Regex.Replace(body, @"<<[^>]+>>", "");
                    return body;
                }

                // Header + Detail  
                else
                {
                    body = InjectRowsIntoTable(body, queryName, headerRows);

                    foreach (var detailQueryName in detailQueryNames)
                    {
                        List<dynamic> allChildRows;

                        bool childHasWhere = await QueryHasWhereClauseAsync(detailQueryName);
                        if (childHasWhere)
                        {
                            allChildRows = (await _predefinedQueryRepo
                                .ExecuteQueryAllRecords(detailQueryName, recordId)).ToList();
                        }
                        else
                        {
                            bool isUnrelated = await IsUnrelatedTableAsync(detailQueryName);
                            if (isUnrelated)
                            {
                                allChildRows = (await _predefinedQueryRepo
                                    .ExecuteQueryAllRecords(detailQueryName, recordId)).ToList();
                            }
                            else
                            {
                                allChildRows = new List<dynamic>();
                                bool headerHasId = HeaderHasIdColumn(headerRows);
                                if (headerHasId)
                                {
                                    foreach (var headerRow in headerRows)
                                    {
                                        var headerDict = (IDictionary<string, object>)headerRow;
                                        var headerIdKey = headerDict.Keys
                                            .FirstOrDefault(k => string.Equals(k, "ID", StringComparison.OrdinalIgnoreCase));
                                        if (headerIdKey == null || headerDict[headerIdKey] == null) continue;
                                        long headerId = Convert.ToInt64(headerDict[headerIdKey]);
                                        var childRows = (await _predefinedQueryRepo
                                            .ExecuteChildQueryRecords(detailQueryName, headerId)).ToList();
                                        allChildRows.AddRange(childRows);
                                    }
                                }
                                else
                                {
                                    allChildRows = (await _predefinedQueryRepo
                                        .ExecuteQueryAllRecords(detailQueryName, recordId)).ToList();
                                }
                            }
                        }
                        body = InjectRowsIntoTable(body, detailQueryName, allChildRows);
                    }

                    body = Regex.Replace(body, @"<<[^>]+>>", "");
                    return body;
                }
            }
            // ENTITY
            using var connection = _context.CreateConnection();
            long entityRecordId = childRecordId ?? recordId;

            var mainData = await connection.QuerySingleOrDefaultAsync<dynamic>(
                $"SELECT * FROM [app].[{tableName}] WHERE Id=@Id",
                new { Id = entityRecordId });

            if (mainData is IDictionary<string, object> dict && fieldLookups != null)
            {
                foreach (var lookup in fieldLookups)
                {
                    if (lookup.Value is null) continue;
                    if (dict.TryGetValue(lookup.Key, out object? rawId) && rawId != null)
                    {
                        if (!int.TryParse(rawId.ToString(), out int idValue)) continue;
                        var label = connection.QuerySingleOrDefault<string>(
                            $"SELECT [{lookup.Value.TextField}] FROM [app].[{lookup.Value.SourceTable}] WHERE Id = @Id",
                            new { Id = idValue });
                        if (!string.IsNullOrEmpty(label))
                            dict[lookup.Key] = label;
                    }
                }
            }

            if (mainData != null) ReplaceTokens(ref body, mainData, tableName);

            if (parentTables != null)
            {
                foreach (var parent in parentTables)
                {
                    var parentData = await connection.QuerySingleOrDefaultAsync<dynamic>(
                        $@"SELECT P.* FROM [app].[{parent.Key}] P
                           JOIN [app].[{tableName}] C ON C.{parent.Value} = P.ID
                           WHERE C.ID = @Id",
                        new { Id = entityRecordId });
                    if (parentData != null) ReplaceTokens(ref body, parentData, parent.Key);
                }
            }
            body = Regex.Replace(body, @"<<[^>]+>>", "");
            return body;
        }

        private async Task<bool> QueryHasWhereClauseAsync(string queryName)
        {
            var testResult = (await _predefinedQueryRepo.ExecuteChildQueryRecords(queryName, -999)).ToList();
            return testResult.Count > 0;
        }

        private async Task<bool> IsUnrelatedTableAsync(string queryName)
        {
            var sampleRows = (await _predefinedQueryRepo.ExecuteQueryAllRecords(queryName)).ToList();
            if (sampleRows.Count == 0) return true;
            var sampleRow = sampleRows[0] as IDictionary<string, object>;
            if (sampleRow == null) return true;
            var fkColumn = sampleRow.Keys.FirstOrDefault(k =>
                k.EndsWith("Id", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(k, "ID", StringComparison.OrdinalIgnoreCase));
            return string.IsNullOrEmpty(fkColumn);
        }

        private static bool HeaderHasIdColumn(List<dynamic> headerRows)
        {
            if (headerRows.Count == 0) return false;
            var firstRow = headerRows[0] as IDictionary<string, object>;
            if (firstRow == null) return false;
            return firstRow.Keys.Any(k => string.Equals(k, "ID", StringComparison.OrdinalIgnoreCase));
        }

        private static string InjectRowsIntoTable(string templateBody, string prefix, List<dynamic> dataRows)
        {
            string escapedPrefix = Regex.Escape(prefix);
            var trPattern = new Regex(
                $@"(<tr\b[^>]*>(?:(?!<\/tr>).)*?<<{escapedPrefix}\.[A-Za-z0-9_]+>>(?:(?!<\/tr>).)*?<\/tr>)",
                RegexOptions.Singleline | RegexOptions.IgnoreCase);

            var trMatches = trPattern.Matches(templateBody);
            if (trMatches.Count == 0) return templateBody;

            string recordTemplate = string.Concat(trMatches.Cast<Match>().Select(m => m.Value));
            string placeholderKey = $"<<INJECT_{prefix}>>";
            string result = templateBody;
            result = result.Replace(trMatches[0].Value, placeholderKey);
            for (int i = 1; i < trMatches.Count; i++)
                result = result.Replace(trMatches[i].Value, "");

            var renderedRows = new System.Text.StringBuilder();
            foreach (var row in dataRows)
            {
                string block = recordTemplate;
                ReplaceTokens(ref block, row, prefix);
                block = Regex.Replace(block, $@"<<{escapedPrefix}\.[^>]+>>", "");
                renderedRows.Append(block);
            }

            return result.Replace(placeholderKey, renderedRows.ToString());
        }
        private static string FormatNumericValue(object value)
        {
            return value switch
            {
                decimal dec => dec % 1 == 0 ? ((long)dec).ToString() : dec.ToString("N2", CultureInfo.InvariantCulture),
                double dbl => dbl % 1 == 0 ? ((long)dbl).ToString() : dbl.ToString("N2", CultureInfo.InvariantCulture),
                float flt => flt % 1 == 0 ? ((long)flt).ToString() : flt.ToString("N2", CultureInfo.InvariantCulture),
                _ => Convert.ToString(value, CultureInfo.InvariantCulture) ?? ""
            };
        }

        private static void ReplaceTokens(ref string body, dynamic obj, string prefix)
        {
            if (obj == null) return;
            var dict = (IDictionary<string, object>)obj;
            // range slider
            var keys = dict.Keys.ToList();
            foreach (var key in keys)
            {
                if (key.EndsWith("Min", StringComparison.OrdinalIgnoreCase))
                {
                    string baseName = key[..^3];
                    string? maxKey = keys.FirstOrDefault(k =>
                        k.Equals(baseName + "Max", StringComparison.OrdinalIgnoreCase));
                    if (maxKey != null && !dict.ContainsKey(baseName))
                    {
                        string minFormatted = FormatNumericValue(dict[key]);
                        string maxFormatted = FormatNumericValue(dict[maxKey]);
                        dict[baseName] = $"{minFormatted} - {maxFormatted}";
                    }
                }
            }
            string pattern = $@"<<{Regex.Escape(prefix)}\.([A-Za-z0-9_]+)>>";
            body = Regex.Replace(body, pattern, match =>
            {
                var fieldName = match.Groups[1].Value;
                var matchedKey = dict.Keys.FirstOrDefault(k => string.Equals(k, fieldName, StringComparison.OrdinalIgnoreCase));
                if (matchedKey == null || dict[matchedKey] == null) return "";
                var value = dict[matchedKey];
                return value switch
                {
                    DateTime dt =>
                        fieldName.Contains("time", StringComparison.OrdinalIgnoreCase)
                            ? dt.ToLocalTime().ToString("MM/dd/yyyy hh:mm tt", CultureInfo.InvariantCulture)
                            : dt.ToLocalTime().ToString("MM/dd/yyyy", CultureInfo.InvariantCulture),
                    decimal dec =>
                     fieldName.Contains("currency", StringComparison.OrdinalIgnoreCase)
                         ? dec.ToString("C4", CultureInfo.GetCultureInfo("en-US"))
                         : fieldName.Contains("exact", StringComparison.OrdinalIgnoreCase) ||
                           fieldName.Contains("approximate", StringComparison.OrdinalIgnoreCase)
                             ? dec.ToString("N2", CultureInfo.InvariantCulture)
                             : dec % 1 == 0
                                 ? ((long)dec).ToString()
                                 : dec.ToString("N2", CultureInfo.InvariantCulture),
                    double dbl =>
                        fieldName.Contains("exact", StringComparison.OrdinalIgnoreCase) ||
                        fieldName.Contains("approximate", StringComparison.OrdinalIgnoreCase)
                            ? dbl.ToString("N2", CultureInfo.InvariantCulture)
                            : dbl % 1 == 0
                                ? ((long)dbl).ToString()
                                : dbl.ToString("N2", CultureInfo.InvariantCulture),
                    TimeSpan ts =>
                        $"{(int)ts.TotalHours:D2} Hours : {ts.Minutes:D2} Minutes : {ts.Seconds:D2} Seconds",
                    _ => Convert.ToString(value, CultureInfo.InvariantCulture) ?? ""
                };
            });
        }
    }
}