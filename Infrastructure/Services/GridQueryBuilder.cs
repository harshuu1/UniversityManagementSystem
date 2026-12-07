using Entities.Models.Request;

namespace Services
{
    public static class GridQueryBuilder
    {
        public static string BuildGetAllQuery(Request request, string baseSql, string countSql, string? orderBy = null, string? tableAlias = null, Dictionary<string, string>? fieldMappings = null, string? securityWhere = null)
        {
            bool baseHasWhere = baseSql.Contains(" where ", StringComparison.OrdinalIgnoreCase);
            var clauses = new List<string>();
            if (!string.IsNullOrWhiteSpace(securityWhere))
            {
                clauses.Add($"({securityWhere})");
            }
            if (request.Filter != null)
            {
                var filter = new Filter().BuildWhereClause(request.Filter, tableAlias, fieldMappings);
                if (!string.IsNullOrWhiteSpace(filter))
                {
                    clauses.Add($"({filter})");
                }
            }

            string whereClause = clauses.Count > 0
                ? (baseHasWhere ? " AND " : " WHERE ") + string.Join(" AND ", clauses)
                : "";

            // Dynamically constructs the SQL ORDER BY clause using request sorting, field mappings, table aliases, and sensible fallbacks.
            string finalOrderBy =
                request.Sort?.Any() == true
                    ? string.Join(", ", request.Sort.Select(s =>
                    {
                        string field = !string.IsNullOrWhiteSpace(s.Field) && fieldMappings != null && fieldMappings.TryGetValue(s.Field, out var mapped)
                            ? mapped : !string.IsNullOrWhiteSpace(tableAlias) && !string.IsNullOrWhiteSpace(s.Field)
                                ? $"{tableAlias}.{s.Field}" : s.Field ?? "Id";
                        string dir = s.Dir?.ToLower() == "desc" ? "DESC" : "ASC";
                        return $"{field} {dir}";
                    }))
                    : !string.IsNullOrWhiteSpace(orderBy)
                        ? orderBy
                        : !string.IsNullOrWhiteSpace(tableAlias)
                            ? $"{tableAlias}.Id"
                            : "Id";

            var sql = $@" {baseSql} {whereClause} ORDER BY {finalOrderBy} OFFSET @skip ROWS FETCH NEXT @take ROWS ONLY;

            {countSql} {whereClause}; ";

            return sql;
        }
    }
}
