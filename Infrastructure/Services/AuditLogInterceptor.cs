using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using Entities.Enums;
using Entities.Models.Audit;
using Entities.Models.Auth;
using Interfaces;
using Microsoft.AspNetCore.Http;
using static DapperDB.DapperDbContext;

namespace Services
{
    public class AuditLogInterceptor : IAuditLogInterceptor
    {
        private readonly DbContext _context;
        private readonly IUserInfo _userInfo;
        private readonly IHttpContextAccessor? _httpContextAccessor;
        private static readonly ConcurrentDictionary<string, bool> _schemaInitialized = new(StringComparer.OrdinalIgnoreCase);

        private static readonly HashSet<string> _ignoredFields = new(StringComparer.OrdinalIgnoreCase)
        {
            "ID",
            "CREATEDBY",
            "CREATEDDATE",
            "MODIFIEDBY",
            "MODIFIEDDATE",
            "FormId",
            "FormEventId",
            "FormEventName",
            "ChangeReason",
            "PlantId",
            "IsDeleted"
        };

        public AuditLogInterceptor(DbContext context, IUserInfo userInfo, IHttpContextAccessor? httpContextAccessor = null)
        {
            _context = context;
            _userInfo = userInfo;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task EnsureAuditSchemaAsync()
        {
            using var connection = _context.CreateConnection();
            await EnsureSchemaInternalAsync(connection);
        }

        private static async Task EnsureSchemaInternalAsync(IDbConnection connection)
        {
            var key = connection.ConnectionString ?? string.Empty;
            if (_schemaInitialized.ContainsKey(key))
                return;

            string adminSchema = DatabaseSchema.admin.ToString();
            string sql = $@"
IF OBJECT_ID('[{adminSchema}].[AuditDeltaLog]', 'U') IS NULL
BEGIN
    CREATE TABLE [{adminSchema}].[AuditDeltaLog] (
        [Id] BIGINT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [TableName] NVARCHAR(128) NOT NULL,
        [RecordId] NVARCHAR(64) NOT NULL,
        [Operation] NVARCHAR(20) NOT NULL,
        [FieldName] NVARCHAR(128) NOT NULL,
        [OldValue] NVARCHAR(MAX) NULL,
        [NewValue] NVARCHAR(MAX) NULL,
        [ChangeReason] NVARCHAR(500) NULL,
        [ChangedByUserId] INT NULL,
        [ChangedByUserName] NVARCHAR(200) NULL,
        [ChangedByEmail] NVARCHAR(256) NULL,
        [ChangedByRoleName] NVARCHAR(100) NULL,
        [IpAddress] NVARCHAR(64) NULL,
        [ChangedAtUtc] DATETIME2(3) NOT NULL DEFAULT SYSUTCDATETIME(),
        [RecordHash] NVARCHAR(64) NULL
    );

    CREATE INDEX [IX_AuditDeltaLog_Table_Record]
        ON [{adminSchema}].[AuditDeltaLog]([TableName], [RecordId], [ChangedAtUtc] DESC);
END

IF OBJECT_ID('[{adminSchema}].[TR_AuditDeltaLog_Immutable]', 'TR') IS NULL
BEGIN
    EXEC(N'
        CREATE TRIGGER [{adminSchema}].[TR_AuditDeltaLog_Immutable]
        ON [{adminSchema}].[AuditDeltaLog]
        INSTEAD OF UPDATE, DELETE
        AS
        BEGIN
            SET NOCOUNT ON;
            RAISERROR(''21 CFR Part 11: AuditDeltaLog is immutable and cannot be modified or deleted.'', 16, 1);
            ROLLBACK TRANSACTION;
        END
    ');
END";

            await connection.ExecuteAsync(sql);
            _schemaInitialized.TryAdd(key, true);
        }

        private static async Task<bool> IsTableAuditEnabledAsync(IDbConnection connection, string tableName)
        {
            string cfgSchema = DatabaseSchema.config.ToString();
            string sql = $@"
IF OBJECT_ID('[{cfgSchema}].[ClientForm]', 'U') IS NULL OR COL_LENGTH('[{cfgSchema}].[ClientForm]', 'IsAuditEnabled') IS NULL
    SELECT CAST(1 AS BIT);
ELSE IF OBJECT_ID('[{cfgSchema}].[TableDefination]', 'U') IS NOT NULL
    SELECT CAST(CASE WHEN EXISTS (
        SELECT 1
        FROM [{cfgSchema}].[ClientForm] CF
        INNER JOIN [{cfgSchema}].[TableDefination] CT ON CF.TableId = CT.ID
        WHERE CT.Name = @TableName AND ISNULL(CF.IsAuditEnabled, 0) = 1
    ) THEN 1 ELSE 0 END AS BIT);
ELSE
    SELECT CAST(1 AS BIT);";

            return await connection.ExecuteScalarAsync<bool>(sql, new { TableName = tableName.Trim() });
        }

        public Task LogCreateAsync(string tableName, int recordId, object? newEntity, string? changeReason = null)
            => recordId > 0
                ? LogCreateAsync(tableName, recordId.ToString(CultureInfo.InvariantCulture), newEntity, changeReason)
                : Task.CompletedTask;

        public async Task LogCreateAsync(string tableName, string recordId, object? newEntity, string? changeReason = null)
        {
            if (string.IsNullOrWhiteSpace(tableName) || string.IsNullOrWhiteSpace(recordId) || newEntity == null)
                return;

            var deltas = ComputeFieldDeltas(null, newEntity);
            if (deltas.Count == 0)
                return;

            var reason = ResolveChangeReason(changeReason, newEntity);
            await WriteDeltasAsync(tableName, recordId, "INSERT", deltas, reason);
        }

        public Task LogUpdateDeltaAsync(string tableName, int recordId, object? oldEntity, object? newEntity, string? changeReason = null)
            => recordId > 0
                ? LogUpdateDeltaAsync(tableName, recordId.ToString(CultureInfo.InvariantCulture), oldEntity, newEntity, changeReason)
                : Task.CompletedTask;

        public async Task LogUpdateDeltaAsync(string tableName, string recordId, object? oldEntity, object? newEntity, string? changeReason = null)
        {
            if (string.IsNullOrWhiteSpace(tableName) || string.IsNullOrWhiteSpace(recordId) || newEntity == null)
                return;

            var deltas = ComputeFieldDeltas(oldEntity, newEntity);
            if (deltas.Count == 0)
                return;

            var reason = ResolveChangeReason(changeReason, newEntity);
            await WriteDeltasAsync(tableName, recordId, "UPDATE", deltas, reason);
        }

        public Task LogDeleteAsync(string tableName, int recordId, object? oldEntity, string? changeReason = null)
            => recordId > 0
                ? LogDeleteAsync(tableName, recordId.ToString(CultureInfo.InvariantCulture), oldEntity, changeReason)
                : Task.CompletedTask;

        public async Task LogDeleteAsync(string tableName, string recordId, object? oldEntity, string? changeReason = null)
        {
            if (string.IsNullOrWhiteSpace(tableName) || string.IsNullOrWhiteSpace(recordId))
                return;

            var deltas = oldEntity != null
                ? ComputeFieldDeltas(oldEntity, null)
                : new List<AuditFieldDelta> { new AuditFieldDelta { FieldName = "Record", OldValue = recordId, NewValue = null } };

            if (deltas.Count == 0)
                return;

            var reason = ResolveChangeReason(changeReason, null);
            await WriteDeltasAsync(tableName, recordId, "DELETE", deltas, reason);
        }

        public async Task<List<AuditDeltaLogModel>> GetHistoryAsync(string tableName, string recordId)
        {
            if (string.IsNullOrWhiteSpace(tableName) || string.IsNullOrWhiteSpace(recordId))
                return new List<AuditDeltaLogModel>();

            using var connection = _context.CreateConnection();
            await EnsureSchemaInternalAsync(connection);

            string adminSchema = DatabaseSchema.admin.ToString();
            string sql = $@"
SELECT [Id], [TableName], [RecordId], [Operation], [FieldName], [OldValue], [NewValue],
       [ChangeReason], [ChangedByUserId], [ChangedByUserName], [ChangedByEmail],
       [ChangedByRoleName], [IpAddress], [ChangedAtUtc], [RecordHash]
FROM [{adminSchema}].[AuditDeltaLog]
WHERE [TableName] = @TableName AND [RecordId] = @RecordId
ORDER BY [ChangedAtUtc] DESC, [Id] DESC;";

            var rows = await connection.QueryAsync<AuditDeltaLogModel>(sql, new
            {
                TableName = tableName.Trim(),
                RecordId = recordId.Trim()
            });

            return rows.ToList();
        }

        private async Task WriteDeltasAsync(string tableName, string recordId, string operation, List<AuditFieldDelta> deltas, string? changeReason)
        {
            using var connection = _context.CreateConnection();
            if (!await IsTableAuditEnabledAsync(connection, tableName))
                return;

            await EnsureSchemaInternalAsync(connection);

            var utcNow = DateTime.UtcNow;
            utcNow = new DateTime(utcNow.Year, utcNow.Month, utcNow.Day, utcNow.Hour, utcNow.Minute, utcNow.Second, utcNow.Millisecond, DateTimeKind.Utc);

            var userId = _userInfo.UserId > 0 ? _userInfo.UserId : (int?)null;
            var fullName = $"{_userInfo.FirstName} {_userInfo.LastName}".Trim();
            if (string.IsNullOrWhiteSpace(fullName))
                fullName = _userInfo.Email;
            var email = _userInfo.Email;
            var roleName = ResolveRoleName();
            var ipAddress = ResolveIpAddress();
            var recordIdStr = recordId.Trim();

            string adminSchema = DatabaseSchema.admin.ToString();
            string sql = $@"
INSERT INTO [{adminSchema}].[AuditDeltaLog]
    ([TableName], [RecordId], [Operation], [FieldName], [OldValue], [NewValue],
     [ChangeReason], [ChangedByUserId], [ChangedByUserName], [ChangedByEmail],
     [ChangedByRoleName], [IpAddress], [ChangedAtUtc], [RecordHash])
VALUES
    (@TableName, @RecordId, @Operation, @FieldName, @OldValue, @NewValue,
     @ChangeReason, @ChangedByUserId, @ChangedByUserName, @ChangedByEmail,
     @ChangedByRoleName, @IpAddress, @ChangedAtUtc, @RecordHash);";

            var rows = deltas.Select(d => new
            {
                TableName = tableName.Trim(),
                RecordId = recordIdStr,
                Operation = operation,
                d.FieldName,
                d.OldValue,
                d.NewValue,
                ChangeReason = changeReason,
                ChangedByUserId = userId,
                ChangedByUserName = string.IsNullOrWhiteSpace(fullName) ? null : fullName,
                ChangedByEmail = string.IsNullOrWhiteSpace(email) ? null : email,
                ChangedByRoleName = roleName,
                IpAddress = ipAddress,
                ChangedAtUtc = utcNow,
                RecordHash = ComputeRecordHash(tableName.Trim(), recordIdStr, operation, d.FieldName, d.OldValue, d.NewValue, changeReason, userId, utcNow)
            }).ToList();

            await connection.ExecuteAsync(sql, rows);
        }

        public static List<AuditFieldDelta> ComputeFieldDeltas(object? oldEntity, object? newEntity)
        {
            var deltas = new List<AuditFieldDelta>();
            if (oldEntity == null && newEntity == null)
                return deltas;

            var oldProps = GetAuditableProperties(oldEntity);
            var newProps = GetAuditableProperties(newEntity);
            var allNames = new HashSet<string>(oldProps.Keys, StringComparer.OrdinalIgnoreCase);
            foreach (var key in newProps.Keys)
                allNames.Add(key);

            foreach (var name in allNames)
            {
                oldProps.TryGetValue(name, out var oldVal);
                newProps.TryGetValue(name, out var newVal);

                var oldStr = NormalizeValue(oldVal);
                var newStr = NormalizeValue(newVal);

                if (string.Equals(oldStr, newStr, StringComparison.Ordinal))
                    continue;

                if (oldEntity == null && newStr == null)
                    continue;
                if (newEntity == null && oldStr == null)
                    continue;

                deltas.Add(new AuditFieldDelta
                {
                    FieldName = name,
                    OldValue = oldStr,
                    NewValue = newStr
                });
            }

            return deltas;
        }

        private static Dictionary<string, object?> GetAuditableProperties(object? entity)
        {
            var result = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
            if (entity == null)
                return result;

            foreach (var prop in entity.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance))
            {
                if (!prop.CanRead)
                    continue;
                if (_ignoredFields.Contains(prop.Name))
                    continue;
                if (prop.Name.EndsWith("_Item", StringComparison.OrdinalIgnoreCase) ||
                    prop.Name.EndsWith("_Ids", StringComparison.OrdinalIgnoreCase))
                    continue;

                var propType = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;
                if (propType != typeof(string) && typeof(IEnumerable).IsAssignableFrom(propType))
                    continue;

                result[prop.Name] = prop.GetValue(entity);
            }

            return result;
        }

        public static string? NormalizeValue(object? value)
        {
            if (value == null || value is DBNull)
                return null;

            switch (value)
            {
                case string s:
                    return string.IsNullOrWhiteSpace(s) ? null : s.Trim();
                case bool b:
                    return b ? "true" : "false";
                case decimal d:
                    return NormalizeDecimal(d);
                case double dbl:
                    if (double.IsNaN(dbl) || double.IsInfinity(dbl))
                        return dbl.ToString(CultureInfo.InvariantCulture);
                    return NormalizeDecimal(Convert.ToDecimal(dbl, CultureInfo.InvariantCulture));
                case float flt:
                    if (float.IsNaN(flt) || float.IsInfinity(flt))
                        return flt.ToString(CultureInfo.InvariantCulture);
                    return NormalizeDecimal(Convert.ToDecimal(flt, CultureInfo.InvariantCulture));
                case DateTime dt:
                    return dt.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
                case DateTimeOffset dto:
                    return dto.UtcDateTime.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
                default:
                    return Convert.ToString(value, CultureInfo.InvariantCulture);
            }
        }

        private static string NormalizeDecimal(decimal d)
        {
            return (d / 1.0000000000000000000000000000m).ToString(CultureInfo.InvariantCulture);
        }

        public static string ComputeRecordHash(
            string tableName,
            string recordId,
            string operation,
            string fieldName,
            string? oldValue,
            string? newValue,
            string? changeReason,
            int? userId,
            DateTime changedAtUtc)
        {
            var payload = $"{tableName}|{recordId}|{operation}|{fieldName}|{oldValue ?? "<NULL>"}|{newValue ?? "<NULL>"}|{changeReason ?? ""}|{userId?.ToString(CultureInfo.InvariantCulture) ?? ""}|{changedAtUtc:yyyy-MM-ddTHH:mm:ss.fffZ}";
            var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(payload));
            return Convert.ToHexString(bytes);
        }

        private string? ResolveChangeReason(string? explicitReason, object? entity)
        {
            if (!string.IsNullOrWhiteSpace(explicitReason))
                return explicitReason.Trim();

            if (entity != null)
            {
                var prop = entity.GetType().GetProperty("ChangeReason", BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
                if (prop != null && prop.CanRead)
                {
                    var val = prop.GetValue(entity)?.ToString();
                    if (!string.IsNullOrWhiteSpace(val))
                        return val.Trim();
                }
            }

            var header = _httpContextAccessor?.HttpContext?.Request?.Headers["X-Change-Reason"].FirstOrDefault();
            if (!string.IsNullOrWhiteSpace(header))
                return header.Trim();

            return null;
        }

        private string? ResolveRoleName()
        {
            var user = _httpContextAccessor?.HttpContext?.User;
            if (user != null)
            {
                var role = user.FindFirst("RoleName")?.Value
                    ?? user.FindFirst(ClaimTypes.Role)?.Value
                    ?? user.FindFirst("role")?.Value;
                if (!string.IsNullOrWhiteSpace(role))
                    return role.Trim();
            }

            return _userInfo.RoleId > 0 ? $"RoleId:{_userInfo.RoleId}" : null;
        }

        private string? ResolveIpAddress()
        {
            var ctx = _httpContextAccessor?.HttpContext;
            if (ctx == null)
                return null;

            var forwarded = ctx.Request?.Headers["X-Forwarded-For"].FirstOrDefault();
            if (!string.IsNullOrWhiteSpace(forwarded))
                return forwarded.Split(',')[0].Trim();

            return ctx.Connection?.RemoteIpAddress?.ToString();
        }
    }
}
