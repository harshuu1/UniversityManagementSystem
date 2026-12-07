using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Dapper;
using Entities.Enums;
using Entities.Models.Auth;
using Entities.Models.FieldPermission;
using Entities.Models.Response;
using Interfaces;
using static DapperDB.DapperDbContext;

namespace Repositories
{
    public class FieldPermissionRepository(DbContext context, IUserInfo userInfo) : IFieldPermission
    {
        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;
        private static readonly ConcurrentDictionary<string, bool> _schemaInitialized = new(StringComparer.OrdinalIgnoreCase);

        public async Task EnsureFieldPermissionSchemaAsync()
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
IF OBJECT_ID('[{adminSchema}].[FieldRoleMapping]', 'U') IS NULL
BEGIN
    CREATE TABLE [{adminSchema}].[FieldRoleMapping] (
        [Id] INT NOT NULL PRIMARY KEY,
        [TableId] INT NOT NULL,
        [FormId] INT NULL,
        [FieldId] INT NOT NULL,
        [TableName] NVARCHAR(128) NOT NULL,
        [FieldName] NVARCHAR(128) NOT NULL,
        [RoleName] NVARCHAR(100) NOT NULL,
        [AccessLevel] NVARCHAR(20) NOT NULL DEFAULT 'Editable'
    );
    CREATE INDEX IX_FieldRoleMapping_Table_Role ON [{adminSchema}].[FieldRoleMapping]([TableName], [RoleName]);
END";
            await connection.ExecuteAsync(sql);
            _schemaInitialized.TryAdd(key, true);
        }

        public async Task<Dictionary<string, string>> GetFieldPermissionsForCurrentUserAsync(string tableName, int? formId = null)
        {
            var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            if (string.IsNullOrWhiteSpace(tableName))
                return result;

            using var connection = _context.CreateConnection();
            await EnsureSchemaInternalAsync(connection);

            var roleInfo = await GetCurrentRoleInfoAsync(connection);
            if (roleInfo == null || string.IsNullOrWhiteSpace(roleInfo.RoleName))
                return result;

            string adminSchema = DatabaseSchema.admin.ToString();
            var rows = (await connection.QueryAsync<FieldRoleMappingModel>($@"
                SELECT [Id], [TableId], [FormId], [FieldId], [TableName], [FieldName], [RoleName], [AccessLevel]
                FROM [{adminSchema}].[FieldRoleMapping]
                WHERE LOWER([TableName]) = LOWER(@TableName)
                  AND LOWER([RoleName]) = LOWER(@RoleName)
                  AND (@FormId IS NULL OR [FormId] IS NULL OR [FormId] = 0 OR [FormId] = @FormId)
                ORDER BY CASE WHEN [FormId] IS NOT NULL AND [FormId] > 0 THEN 1 ELSE 0 END ASC;",
                new { TableName = tableName.Trim(), RoleName = roleInfo.RoleName.Trim(), FormId = formId })).ToList();

            foreach (var row in rows)
            {
                if (!string.IsNullOrWhiteSpace(row.FieldName))
                {
                    result[row.FieldName.Trim()] = NormalizeLevel(row.AccessLevel);
                }
            }

            return result;
        }

        public async Task MaskHiddenFieldsAsync<T>(T? model, string tableName, int? formId = null)
        {
            if (model == null) return;
            var perms = await GetFieldPermissionsForCurrentUserAsync(tableName, formId);
            var hiddenFields = perms
                .Where(kv => string.Equals(kv.Value, FieldAccessLevel.Hidden, StringComparison.OrdinalIgnoreCase))
                .Select(kv => kv.Key)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            if (hiddenFields.Count == 0) return;
            MaskObject(model, hiddenFields);
        }

        public async Task MaskHiddenFieldsInListAsync<T>(IEnumerable<T>? items, string tableName, int? formId = null)
        {
            if (items == null) return;
            var perms = await GetFieldPermissionsForCurrentUserAsync(tableName, formId);
            var hiddenFields = perms
                .Where(kv => string.Equals(kv.Value, FieldAccessLevel.Hidden, StringComparison.OrdinalIgnoreCase))
                .Select(kv => kv.Key)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            if (hiddenFields.Count == 0) return;
            foreach (var item in items)
            {
                if (item != null) MaskObject(item, hiddenFields);
            }
        }

        public async Task MaskHiddenFieldsInResponseAsync(Response? response, string tableName, int? formId = null)
        {
            if (response?.Data == null) return;
            var perms = await GetFieldPermissionsForCurrentUserAsync(tableName, formId);
            var hiddenFields = perms
                .Where(kv => string.Equals(kv.Value, FieldAccessLevel.Hidden, StringComparison.OrdinalIgnoreCase))
                .Select(kv => kv.Key)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            if (hiddenFields.Count == 0) return;

            if (response.Data is IEnumerable enumerable)
            {
                foreach (var item in enumerable)
                {
                    if (item != null) MaskObject(item, hiddenFields);
                }
            }
            else
            {
                MaskObject(response.Data, hiddenFields);
            }
        }

        public async Task ApplyCreatePermissionsAsync<T>(T model, string tableName, int? formId = null)
        {
            if (model == null) return;
            var perms = await GetFieldPermissionsForCurrentUserAsync(tableName, formId);
            var restricted = perms
                .Where(kv => IsRestricted(kv.Value))
                .Select(kv => kv.Key)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            if (restricted.Count == 0) return;
            MaskObject(model, restricted);
        }

        public async Task ApplyUpdatePermissionsAsync<T>(T incomingModel, T? existingModel, string tableName, int? formId = null)
        {
            if (incomingModel == null) return;
            var perms = await GetFieldPermissionsForCurrentUserAsync(tableName, formId);
            var restricted = perms
                .Where(kv => IsRestricted(kv.Value))
                .Select(kv => kv.Key)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            if (restricted.Count == 0) return;

            var props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(p => p.CanRead && p.CanWrite && p.GetIndexParameters().Length == 0);

            foreach (var prop in props)
            {
                if (!MatchesField(prop.Name, restricted))
                    continue;

                if (existingModel != null)
                {
                    prop.SetValue(incomingModel, prop.GetValue(existingModel));
                }
                else
                {
                    prop.SetValue(incomingModel, prop.PropertyType.IsValueType ? Activator.CreateInstance(prop.PropertyType) : null);
                }
            }
        }

        private static bool IsRestricted(string level)
            => string.Equals(level, FieldAccessLevel.Hidden, StringComparison.OrdinalIgnoreCase)
            || string.Equals(level, FieldAccessLevel.ReadOnly, StringComparison.OrdinalIgnoreCase);

        private static string NormalizeLevel(string? level)
        {
            return (level ?? string.Empty).Trim().ToLowerInvariant() switch
            {
                "hidden" => FieldAccessLevel.Hidden,
                "readonly" or "read-only" or "read_only" => FieldAccessLevel.ReadOnly,
                _ => FieldAccessLevel.Editable
            };
        }

        private static bool MatchesField(string propertyOrColName, HashSet<string> targetFields)
        {
            if (targetFields.Contains(propertyOrColName))
                return true;

            // Also mask FK display alias properties such as FieldName_SourceTable
            foreach (var f in targetFields)
            {
                if (propertyOrColName.StartsWith(f + "_", StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            return false;
        }

        private static void MaskObject(object obj, HashSet<string> fields)
        {
            if (obj is IDictionary<string, object?> dict)
            {
                var keysToMask = dict.Keys.Where(k => MatchesField(k, fields)).ToList();
                foreach (var k in keysToMask)
                {
                    dict[k] = null;
                }
                return;
            }

            if (obj is IDictionary nonGenericDict)
            {
                var keysToMask = new List<object>();
                foreach (var key in nonGenericDict.Keys)
                {
                    if (key != null && MatchesField(key.ToString()!, fields))
                        keysToMask.Add(key);
                }
                foreach (var k in keysToMask)
                {
                    nonGenericDict[k] = null;
                }
                return;
            }

            var props = obj.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(p => p.CanWrite && p.GetIndexParameters().Length == 0);

            foreach (var prop in props)
            {
                if (MatchesField(prop.Name, fields))
                {
                    var defVal = prop.PropertyType.IsValueType ? Activator.CreateInstance(prop.PropertyType) : null;
                    prop.SetValue(obj, defVal);
                }
            }
        }

        private sealed class RoleLookup
        {
            public string? RoleName { get; set; }
            public bool IsAdministrator { get; set; }
        }

        private async Task<RoleLookup?> GetCurrentRoleInfoAsync(IDbConnection connection)
        {
            string adminSchema = DatabaseSchema.admin.ToString();
            if (_userInfo.UserId.HasValue && _userInfo.UserId.Value > 0)
            {
                var info = await connection.QueryFirstOrDefaultAsync<RoleLookup>($@"
                    SELECT R.[Name] AS RoleName, ISNULL(R.[IsAdministrator], 0) AS IsAdministrator
                    FROM [{adminSchema}].[AppUser] U
                    LEFT JOIN [{adminSchema}].[Role] R ON U.[RoleId] = R.[ID]
                    WHERE U.[ID] = @UserId;",
                    new { UserId = _userInfo.UserId.Value });
                if (info != null)
                    return info;
            }

            if (_userInfo.RoleId.HasValue && _userInfo.RoleId.Value > 0)
            {
                return await connection.QueryFirstOrDefaultAsync<RoleLookup>($@"
                    SELECT [Name] AS RoleName, ISNULL([IsAdministrator], 0) AS IsAdministrator
                    FROM [{adminSchema}].[Role]
                    WHERE [ID] = @RoleId;",
                    new { RoleId = _userInfo.RoleId.Value });
            }

            return null;
        }
    }
}
