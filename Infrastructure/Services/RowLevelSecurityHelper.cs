using System;
using System.Data;
using System.Reflection;
using System.Threading.Tasks;
using Dapper;
using Entities.Enums;
using Entities.Models.Auth;

namespace Services
{
    /// <summary>
    /// Enforces Multi-Plant Row-Level Security (WHERE PlantId = @UserPlantId) across
    /// generated repositories and grid queries.
    /// </summary>
    public static class RowLevelSecurityHelper
    {
        public static async Task<int?> GetRestrictedPlantIdAsync(IDbConnection connection, IUserInfo? userInfo)
        {
            if (userInfo == null || !userInfo.UserId.HasValue || userInfo.UserId.Value <= 0)
                return null;

            if (userInfo.IsAdministrator)
                return null;

            if (userInfo.PlantId.HasValue && userInfo.PlantId.Value > 0)
                return userInfo.PlantId.Value;

            try
            {
                string adminSchema = DatabaseSchema.admin.ToString();
                var row = await connection.QueryFirstOrDefaultAsync<(int? PlantId, bool IsAdministrator)>($@"
                    IF COL_LENGTH('[{adminSchema}].[AppUser]', 'PlantId') IS NOT NULL
                    BEGIN
                        SELECT U.[PlantId], ISNULL(R.[IsAdministrator], 0) AS IsAdministrator
                        FROM [{adminSchema}].[AppUser] U
                        LEFT JOIN [{adminSchema}].[Role] R ON U.[RoleId] = R.[ID]
                        WHERE U.[ID] = @UserId;
                    END",
                    new { UserId = userInfo.UserId.Value });

                if (row.IsAdministrator)
                    return null;

                return row.PlantId.HasValue && row.PlantId.Value > 0 ? row.PlantId.Value : null;
            }
            catch
            {
                return null;
            }
        }

        public static string AppendPlantWhere(string sql, string tableAlias, int? plantId, string columnName = "PlantId")
        {
            if (!plantId.HasValue || plantId.Value <= 0 || string.IsNullOrWhiteSpace(sql))
                return sql;

            string predicate = string.IsNullOrWhiteSpace(tableAlias)
                ? $"[{columnName}] = @UserPlantId"
                : $"[{tableAlias}].[{columnName}] = @UserPlantId";

            int orderIdx = sql.LastIndexOf("ORDER BY", StringComparison.OrdinalIgnoreCase);
            string head = orderIdx >= 0 ? sql.Substring(0, orderIdx).TrimEnd() : sql.TrimEnd();
            string tail = orderIdx >= 0 ? " " + sql.Substring(orderIdx) : string.Empty;

            bool hasTrailingSemi = head.EndsWith(";", StringComparison.Ordinal);
            if (hasTrailingSemi)
                head = head.Substring(0, head.Length - 1).TrimEnd();

            bool hasWhere = head.IndexOf(" WHERE ", StringComparison.OrdinalIgnoreCase) >= 0
                         || head.IndexOf("\nWHERE ", StringComparison.OrdinalIgnoreCase) >= 0
                         || head.IndexOf("\r\nWHERE ", StringComparison.OrdinalIgnoreCase) >= 0;

            string connector = hasWhere ? " AND " : " WHERE ";
            string result = head + connector + predicate + tail;
            if (hasTrailingSemi && orderIdx < 0)
                result += ";";
            return result;
        }

        public static DynamicParameters BuildQueryParams(object? baseParams, int? plantId)
        {
            var dp = new DynamicParameters(baseParams);
            dp.Add("UserPlantId", plantId);
            return dp;
        }

        public static void StampPlantId<T>(T model, int? plantId, string columnName = "PlantId")
        {
            if (model == null || !plantId.HasValue || plantId.Value <= 0)
                return;

            var prop = typeof(T).GetProperty(
                columnName,
                BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);

            if (prop == null || !prop.CanWrite)
                return;

            var targetType = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;
            if (targetType == typeof(int))
                prop.SetValue(model, plantId.Value);
            else if (targetType == typeof(long))
                prop.SetValue(model, (long)plantId.Value);
        }
    }
}
